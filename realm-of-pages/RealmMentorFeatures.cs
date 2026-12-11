using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace realm_of_pages;

public static partial class RealmApi
{
    private static void MapMentorFeatures(RouteGroupBuilder reader, RouteGroupBuilder moderator, RouteGroupBuilder admin)
    {
        reader.MapGet("/extras", async (ClaimsPrincipal user, ReadingCalendar calendar, RealmDb db) =>
        {
            var id = AccountId(user);
            return Results.Ok(new
            {
                suggestions = await db.BookSuggestions.Where(x => x.AccountId == id).OrderByDescending(x => x.Id)
                    .Select(x => new { x.Id, x.Title, x.Author, x.Pages, x.Approved, x.BadgeAwarded, x.XpAwarded }).ToListAsync(),
                recommendations = await db.Recommendations.Where(x => x.ReaderId == id || x.SenderId == id)
                    .OrderByDescending(x => x.Id).Select(x => new { x.Id, x.BookId, x.Book.Title,
                        x.Sender.Username, Recipient = x.Reader.Username, Incoming = x.ReaderId == id, x.Accepted, x.Completed }).ToListAsync(),
                events = await db.ReadingEvents.Where(x => x.Day >= calendar.Today ||
                        db.EventSeats.Any(seat => seat.EventId == x.Id && seat.AccountId == id)).OrderBy(x => x.Day)
                    .Select(x => new { x.Id, x.Title, x.Description, x.Day, x.Capacity, x.Xp, x.Badge,
                        Occupied = db.EventSeats.Count(s => s.EventId == x.Id),
                        Joined = db.EventSeats.Any(s => s.EventId == x.Id && s.AccountId == id) }).ToListAsync()
            });
        });

        reader.MapPost("/suggestions", (SuggestionInput input, ClaimsPrincipal user, RealmDb db) => WriteAsync(db, async () =>
        {
            var title = input.Title?.Trim();
            var author = input.Author?.Trim();
            if (title is null || title.Length is < 1 or > 200 || author is null || author.Length is < 1 or > 160
                || input.Pages is < 1 or > 20000)
                return Bad("Verifică titlul, autorul și numărul de pagini.");
            if (await BookExistsAsync(db, title, author))
                return Bad("Cartea este deja în bibliotecă.");

            var id = AccountId(user);
            if (await db.BookSuggestions.AnyAsync(x => x.AccountId == id && !x.Approved &&
                x.Title.ToLower() == title.ToLower() && x.Author.ToLower() == author.ToLower()))
                return Bad("Ai trimis deja o cerere pentru această carte.");
            db.BookSuggestions.Add(new BookSuggestion { AccountId = id, Title = title, Author = author, Pages = input.Pages });
            return Results.Ok();
        }));

        admin.MapGet("/suggestions", async (RealmDb db) => await db.BookSuggestions.Where(x => !x.Approved)
            .OrderBy(x => x.Id).Select(x => new { x.Id, x.Title, x.Author, x.Pages, x.Approved, x.Account.Username }).ToListAsync());
        admin.MapPost("/suggestions/{id:int}/approve", (int id, BookInput input, ReadingCalendar calendar, RealmDb db) => WriteAsync(db, async () =>
        {
            var suggestion = await db.BookSuggestions.Include(x => x.Account).SingleOrDefaultAsync(x => x.Id == id);
            if (suggestion is null)
                return Results.NotFound();
            if (suggestion.Approved)
                return Bad("Cererea a fost deja aprobată.");
            var title = input.Title?.Trim();
            var author = input.Author?.Trim();
            if (title is null || title.Length is < 1 or > 200 || author is null || author.Length is < 1 or > 160
                || input.Pages is < 1 or > 20000)
                return Bad("Verifică titlul, autorul și numărul de pagini.");
            int? level = null;
            if (!await BookExistsAsync(db, title, author))
            {
                var result = await SaveBookAsync(null, input, db);
                if (result is IStatusCodeHttpResult { StatusCode: >= 400 })
                    return result;
                suggestion.BadgeAwarded = await RealmRewards.AddAchievementAsync(db, suggestion.Account, LibraryBadge, calendar.Today);
                suggestion.XpAwarded = LibraryXp;
                level = RealmRewards.Credit(db, suggestion.Account, LibraryXp, calendar.Today, $"Carte adăugată în bibliotecă: {title}");
            }

            suggestion.Approved = true;
            suggestion.Title = title;
            suggestion.Author = author;
            suggestion.Pages = input.Pages;
            db.Notices.Add(new Notice { AccountId = suggestion.AccountId, Level = level,
                Message = $"Propunerea ta a fost aprobată! „{title}” este disponibilă în bibliotecă." +
                    (suggestion.XpAwarded > 0 ? $" +{suggestion.XpAwarded} XP." : "") +
                    (suggestion.BadgeAwarded ? $" Insignă: {LibraryBadge}." : "") });
            return Results.Ok(new { suggestion.BadgeAwarded, suggestion.XpAwarded });
        }));

        reader.MapPost("/recommendations", (RecommendationInput input, ClaimsPrincipal user, RealmDb db) => WriteAsync(db, async () =>
        {
            var sender = AccountId(user);
            var (first, second) = OrderedPair(sender, input.ReaderId);
            if (sender == input.ReaderId ||
                !await db.Friendships.AnyAsync(x => x.FirstId == first && x.SecondId == second && x.Accepted) ||
                !await db.Accounts.AnyAsync(x => x.Id == input.ReaderId && !x.Blocked && x.Role == Roles.Reader))
                return Bad("Poți recomanda cărți doar prietenilor activi.");
            var reading = await db.Readings.Include(x => x.Book).SingleOrDefaultAsync(x => x.AccountId == sender && x.BookId == input.BookId);
            if (reading?.FinishedOn is null)
                return Bad("Poți recomanda o carte după ce o termini.");
            if (await db.Readings.AnyAsync(x => x.AccountId == input.ReaderId && x.BookId == input.BookId && x.FinishedOn != null))
                return Bad("Prietenul tău a terminat deja cartea.");
            if (await db.Recommendations.AnyAsync(x => x.ReaderId == input.ReaderId && x.BookId == input.BookId))
                return Bad("Prietenul tău a primit deja o recomandare pentru această carte.");

            db.Recommendations.Add(new BookRecommendation { SenderId = sender, ReaderId = input.ReaderId, BookId = input.BookId });
            db.Notices.Add(new Notice { AccountId = input.ReaderId, Message = $"{user.Identity!.Name} ți-a recomandat „{reading.Book.Title}”. Primești +50 XP când o termini." });
            return Results.Ok();
        }));

        reader.MapPost("/recommendations/{id:int}/accept", (int id, ClaimsPrincipal user, RealmDb db) => WriteAsync(db, async () =>
        {
            var accountId = AccountId(user);
            var entry = await db.Recommendations.Include(x => x.Book).SingleOrDefaultAsync(x => x.Id == id && x.ReaderId == accountId);
            if (entry is null)
                return Results.NotFound();
            var reading = await db.Readings.FindAsync(accountId, entry.BookId);
            if (reading?.FinishedOn is not null)
                return Bad("Ai terminat deja această carte.");
            if (reading is null)
            {
                if (entry.Book.GenreId is int genreId && !GenreUnlocked(genreId, await GenreProgressAsync(db, accountId)))
                    return Bad("Deblochează genul înainte să accepți cartea recomandată.");
                db.Readings.Add(new Reading { AccountId = accountId, BookId = entry.BookId });
            }
            entry.Accepted = true;
            return Results.Ok();
        }));

        moderator.MapGet("/events", async (RealmDb db) => await db.ReadingEvents.OrderByDescending(x => x.Day)
            .Select(x => new { x.Id, x.Title, x.Description, x.Day, x.Capacity, x.Xp, x.Badge, Occupied = db.EventSeats.Count(s => s.EventId == x.Id) }).ToListAsync());
        moderator.MapPost("/events", (EventInput input, ReadingCalendar calendar, RealmDb db) => WriteAsync(db, () =>
        {
            var title = input.Title?.Trim();
            var description = input.Description?.Trim();
            var badge = input.Badge?.Trim();
            if (title is null || title.Length is < 3 or > 150 || description is null || description.Length is < 5 or > 3000 ||
                input.Day < calendar.Today || input.Capacity is < 1 or > 10000 || input.Xp is < 1 or > 1000 ||
                badge is null || badge.Length is < 2 or > 100)
                return Task.FromResult(Bad("Verifică detaliile evenimentului, insigna și recompensa XP."));
            db.ReadingEvents.Add(new ReadingEvent { Title = title, Description = description, Day = input.Day,
                Capacity = input.Capacity, Xp = input.Xp, Badge = badge });
            return Task.FromResult(Results.Ok());
        }));
        reader.MapPost("/events/{id:int}/join", (int id, ClaimsPrincipal user, ReadingCalendar calendar, RealmDb db) => WriteAsync(db, async () =>
        {
            var item = await db.ReadingEvents.FindAsync(id);
            if (item is null || item.Day < calendar.Today)
                return Results.NotFound();
            var accountId = AccountId(user);
            if (await db.EventSeats.FindAsync(id, accountId) is not null)
                return Results.Ok();
            if (await db.EventSeats.CountAsync(x => x.EventId == id) >= item.Capacity)
                return Bad("Toate locurile au fost ocupate.");
            db.EventSeats.Add(new EventSeat { EventId = id, AccountId = accountId });
            var account = await db.Accounts.SingleAsync(x => x.Id == accountId);
            var level = item.Xp > 0 ? RealmRewards.Credit(db, account, item.Xp, calendar.Today, $"Eveniment: {item.Title}") : null;
            if (!string.IsNullOrEmpty(item.Badge))
                await RealmRewards.AddAchievementAsync(db, account, item.Badge, calendar.Today);
            var reward = item.Xp > 0 ? $" +{item.Xp} XP · Insignă: {item.Badge}." : "";
            db.Notices.Add(new Notice { AccountId = accountId, Level = level, Message = $"Participarea la „{item.Title}” a fost confirmată.{reward}" });
            return Results.Ok(new { item.Xp, item.Badge, Level = level });
        }));
    }

    private static Task<bool> BookExistsAsync(RealmDb db, string title, string author) =>
        db.Books.AnyAsync(x => x.Title.ToLower() == title.ToLower() && x.Author.ToLower() == author.ToLower());

    private static async Task<(int Xp, int? Level)> RewardRecommendationAsync(RealmDb db, Reading reading, DateOnly today)
    {
        var entry = await db.Recommendations.Include(x => x.Sender).SingleOrDefaultAsync(x =>
            x.ReaderId == reading.AccountId && x.BookId == reading.BookId && x.Accepted && !x.Completed);
        if (entry is null)
            return (0, null);

        entry.Completed = true;
        var level = RealmRewards.Credit(db, reading.Account, 50, today, "Carte recomandată terminată");
        var senderLevel = RealmRewards.Credit(db, entry.Sender, 100, today, "Recomandare urmată");
        await RealmRewards.AddAchievementAsync(db, reading.Account, "Cititor la recomandare", today);
        await RealmRewards.AddAchievementAsync(db, entry.Sender, "Ambasador al lecturii", today);
        db.Notices.AddRange(
            new Notice { AccountId = reading.AccountId, Message = $"Ai terminat „{reading.Book.Title}” la recomandarea unui prieten! +50 XP" },
            new Notice { AccountId = entry.SenderId, Level = senderLevel, Message = $"{reading.Account.Username} a terminat „{reading.Book.Title}”, cartea recomandată de tine! +100 XP" });
        return (50, level);
    }

    public sealed record SuggestionInput(string? Title, string? Author, int Pages);
    public const string LibraryBadge = "Explorator al Bibliotecii";
    public const int LibraryXp = 50;
    public sealed record RecommendationInput(int ReaderId, int BookId);
    public sealed record EventInput(string? Title, string? Description, DateOnly Day, int Capacity, int Xp, string? Badge);
}

public sealed class BookSuggestion
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int Pages { get; set; }
    public bool Approved { get; set; }
    public bool BadgeAwarded { get; set; }
    public int XpAwarded { get; set; }
}

public sealed class BookRecommendation
{
    public int Id { get; set; }
    public int SenderId { get; set; }
    public Account Sender { get; set; } = null!;
    public int ReaderId { get; set; }
    public Account Reader { get; set; } = null!;
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public bool Completed { get; set; }
    public bool Accepted { get; set; }
}

public sealed class ReadingEvent
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public DateOnly Day { get; set; }
    public int Capacity { get; set; }
    public int Xp { get; set; }
    public string Badge { get; set; } = "";
}

public sealed class EventSeat
{
    public int EventId { get; set; }
    public ReadingEvent Event { get; set; } = null!;
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
}
