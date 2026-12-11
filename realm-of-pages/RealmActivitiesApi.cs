using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace realm_of_pages;

public static partial class RealmApi
{
    private static void MapReaderFeatures(RouteGroupBuilder reader)
    {
        reader.MapGet("/community", async (ClaimsPrincipal user, ReadingCalendar calendar, RealmDb db) =>
        {
            var id = AccountId(user);
            var today = calendar.Today;
            var month = new DateOnly(today.Year, today.Month, 1);
            return Results.Ok(new
            {
                month,
                leaderboard = await db.XpEntries.Where(x => x.Day >= month && x.Day <= today
                        && !x.Account.Blocked && x.Account.Role == Roles.Reader)
                    .GroupBy(x => new { x.AccountId, x.Account.Username })
                    .Select(group => new { group.Key.Username, Xp = group.Sum(x => x.Amount) })
                    .OrderByDescending(x => x.Xp).ThenBy(x => x.Username).Take(50).ToListAsync(),
                contests = await db.Contests.Where(x => x.Starts <= today && today <= x.Ends).OrderBy(x => x.Ends)
                    .Select(x => new { x.Id, x.Title, x.Description, x.GenreId, Genre = x.Genre == null ? null : x.Genre.Name,
                        x.Starts, x.Ends, x.Target, x.PrizeType, x.PrizeTitle,
                        Approved = db.Reviews.Count(r => r.ContestId == x.Id && r.AccountId == id && r.Status == "Approved") })
                    .ToListAsync(),
                prizes = await db.ContestPrizes.Where(x => x.AccountId == id).OrderByDescending(x => x.AwardedOn)
                    .Select(x => new { x.Contest.Title, x.Contest.PrizeType, x.Contest.PrizeTitle, x.Code, x.AwardedOn, x.Redeemed })
                    .ToListAsync(),
                history = await db.XpEntries.Where(x => x.AccountId == id).OrderByDescending(x => x.Id).Take(100)
                    .Select(x => new { x.Day, x.Amount, x.Source }).ToListAsync()
            });
        });
    }

    private static void MapContestManagement(RouteGroupBuilder moderator)
    {
        moderator.MapGet("/contests", async (RealmDb db) => Results.Ok(new
        {
            contests = await db.Contests.OrderByDescending(x => x.Id)
                .Select(x => new { x.Id, x.Title, x.Description, x.Target, x.Starts, x.Ends, x.PrizeType, x.PrizeTitle,
                    Genre = x.Genre == null ? null : x.Genre.Name }).ToListAsync(),
            genres = await db.Genres.OrderBy(x => x.Name).ToListAsync(),
            prizes = await db.ContestPrizes.OrderByDescending(x => x.AwardedOn)
                .Select(x => new { x.Contest.Title, x.Contest.PrizeType, x.Contest.PrizeTitle, x.Code, x.Redeemed,
                    x.AwardedOn, Reader = x.Account.Username }).ToListAsync()
        }));
        moderator.MapPost("/contests", (ContestInput input, ClaimsPrincipal user, RealmDb db) => WriteAsync(db, async () =>
        {
            var title = input.Title?.Trim();
            var description = input.Description?.Trim();
            var prizeTitle = input.PrizeTitle?.Trim();
            if (title is null || title.Length is < 3 or > 150 || description is null || description.Length is < 5 or > 3000
                || prizeTitle is null || prizeTitle.Length is < 3 or > 150 || !PrizeTypes.Contains(input.PrizeType)
                || input.Starts == default || input.Ends < input.Starts || input.Target is < 1 or > 100)
                return Bad("Verifică perioada, ținta, descrierea și premiul concursului.");
            if (input.GenreId is int genreId && !await db.Genres.AnyAsync(x => x.Id == genreId))
                return Bad("Genul nu există.");

            db.Contests.Add(new Contest
            {
                Title = title, Description = description, GenreId = input.GenreId, ModeratorId = AccountId(user),
                Starts = input.Starts, Ends = input.Ends, Target = input.Target, PrizeType = input.PrizeType!, PrizeTitle = prizeTitle
            });
            return Results.Ok();
        }));
        moderator.MapPost("/prizes/{code:guid}/redeem", (Guid code, RealmDb db) => WriteAsync(db, async () =>
        {
            var prize = await db.ContestPrizes.Include(x => x.Contest).SingleOrDefaultAsync(x => x.Code == code);
            if (prize is null)
                return Results.NotFound();
            if (prize.Contest.PrizeType == "Insignă specială")
                return Bad("Insigna specială este acordată direct în profil.");
            prize.Redeemed = true;
            return Results.Ok();
        }));
    }

    private static void MapCatalogManagement(RouteGroupBuilder admin)
    {
        admin.MapPost("/books", (BookInput input, RealmDb db) => WriteAsync(db, () => SaveBookAsync(null, input, db)));
        admin.MapPut("/books/{id:int}", (int id, BookInput input, RealmDb db) => WriteAsync(db, () => SaveBookAsync(id, input, db)));
        admin.MapDelete("/books/{id:int}", (int id, RealmDb db) => WriteAsync(db, async () =>
        {
            var book = await db.Books.FindAsync(id);
            if (book is null)
                return Results.NotFound();
            if (await db.Readings.AnyAsync(x => x.BookId == id))
                return Bad("Cartea are lecturi înregistrate și nu poate fi ștearsă.");
            db.Books.Remove(book);
            return Results.Ok();
        }));
        admin.MapPut("/settings", (PolicyInput input, RealmDb db) => WriteAsync(db, async () =>
        {
            if (input.FreezeAfterDays is < 2 or > 365 || input.RecoveryDays < 1 || input.RecoveryDays > input.FreezeAfterDays)
                return Bad("Folosește un prag de 2–365 de zile și o recuperare între o zi și pragul ales.");
            var settings = await db.Settings.SingleAsync();
            settings.FreezeAfterDays = input.FreezeAfterDays;
            settings.RecoveryDays = input.RecoveryDays;
            return Results.Ok();
        }));
    }

    private static async Task<IResult> SaveBookAsync(int? id, BookInput input, RealmDb db)
    {
        var title = input.Title?.Trim();
        var author = input.Author?.Trim();
        if (title is null || title.Length is < 1 or > 200 || author is null || author.Length is < 1 or > 160
            || input.Pages is < 1 or > 20000 || input.BaseXp is < 1 or > 20000)
            return Bad("Verifică titlul, autorul, paginile și XP-ul de bază.");
        if (!await db.Complexities.AnyAsync(x => x.Id == input.ComplexityId)
            || (input.GenreId.HasValue && !await db.Genres.AnyAsync(x => x.Id == input.GenreId)))
            return Bad("Alege un gen și o complexitate valide.");

        var book = id is null ? new Book() : await db.Books.FindAsync(id.Value);
        if (book is null)
            return Results.NotFound();
        if (id.HasValue && (book.Pages != input.Pages || book.GenreId != input.GenreId) &&
            await db.Readings.AnyAsync(x => x.BookId == id))
            return Bad("Paginile și genul unei cărți cu lecturi înregistrate sunt fixe.");

        book.Title = title;
        book.Author = author;
        book.Pages = input.Pages;
        book.BaseXp = input.BaseXp ?? Math.Max(1, (int)Math.Round(input.Pages * 100m / 560m, MidpointRounding.AwayFromZero));
        book.GenreId = input.GenreId;
        book.ComplexityId = input.ComplexityId;
        if (id is null)
            db.Books.Add(book);
        return Results.Ok();
    }

    public static IReadOnlyList<string> PrizeTypes { get; } = ["Tichet eveniment", "Voucher", "Insignă specială"];
    public sealed record ContestInput(string? Title, string? Description, int? GenreId, int Target,
        DateOnly Starts, DateOnly Ends, string? PrizeType, string? PrizeTitle);
    public sealed record BookInput(string? Title, string? Author, int Pages, int? BaseXp, int? GenreId, int ComplexityId);
    public sealed record PolicyInput(int FreezeAfterDays, int RecoveryDays);
}
