using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace realm_of_pages;

public static partial class RealmApi
{
    public static void MapRealmApi(this WebApplication app)
    {
        var api = app.MapGroup("/api");
        api.MapGet("/session", (ClaimsPrincipal user) => user.Identity?.IsAuthenticated == true
            ? Results.Ok(new { username = user.Identity.Name, role = user.FindFirstValue(ClaimTypes.Role) })
            : Results.Unauthorized());
        api.MapPost("/login", LoginAsync);
        api.MapPost("/register", (Credentials input, RealmDb db) => WriteAsync(db, async () =>
        {
            var name = input.Username?.Trim().ToLowerInvariant();
            var email = input.Email?.Trim().ToLowerInvariant();
            if (name is null || name.Length is < 3 or > 40 || !name.All(c => char.IsLetterOrDigit(c) || c is '.' or '_' or '-')
                || input.Password is null || input.Password.Length is < 10 or > 128)
                return Bad("Alege un nume de 3–40 de caractere și o parolă de 10–128 de caractere.");
            if (email is null || email.Length > 100 || !System.Net.Mail.MailAddress.TryCreate(email, out var address)
                || address.Address != email || !email.Contains('@'))
                return Bad("Introdu o adresă de email validă.");
            if (await db.Accounts.AnyAsync(x => x.Username == name || x.Email == email))
                return Results.Conflict(new { message = "Numele sau adresa de email este deja folosită." });

            var account = DemoData.CreateAccount(name, Roles.Reader, input.Password);
            account.Email = email;
            db.Accounts.Add(account);
            return Results.Ok();
        }));
        api.MapPost("/logout", async (HttpContext context) =>
        {
            await context.SignOutAsync();
            return Results.Ok();
        });

        var reader = api.MapGroup("/reader").RequireAuthorization(policy => policy.RequireRole(Roles.Reader));
        reader.MapGet("/", DashboardAsync);
        reader.MapPost("/journal/{bookId:int}", (int bookId, ClaimsPrincipal user, RealmDb db) =>
            WriteAsync(db, async () =>
            {
                var id = AccountId(user);
                var book = await db.Books.FindAsync(bookId);
                if (book is null)
                    return Results.NotFound();
                if (await db.Readings.AnyAsync(x => x.AccountId == id && x.BookId == bookId))
                    return Results.Ok();
                if (book.GenreId is int genreId && !GenreUnlocked(genreId, await GenreProgressAsync(db, id)))
                    return Bad("Deblochează genul din harta de progres înainte de a adăuga cartea.");
                db.Readings.Add(new Reading { AccountId = id, BookId = bookId });
                return Results.Ok();
            }));
        reader.MapPut("/journal/{bookId:int}", (int bookId, PagesInput input, ClaimsPrincipal user, ReadingCalendar calendar, RealmDb db) =>
            WriteAsync(db, () => UpdatePagesAsync(bookId, input, AccountId(user), calendar, db)));
        reader.MapPost("/reviews/{bookId:int}", (int bookId, ReviewInput input, ClaimsPrincipal user, ReadingCalendar calendar, RealmDb db) =>
            WriteAsync(db, () => SubmitReviewAsync(bookId, input, AccountId(user), calendar.Today, db)));
        MapReaderFeatures(reader);
        MapSocialFeatures(reader);
        reader.MapPost("/level-animation", (ClaimsPrincipal user, RealmDb db) =>
            WriteAsync(db, async () =>
            {
                var id = AccountId(user);
                var pending = db.Notices.Where(x => x.AccountId == id && x.Level != null && !x.LevelAnimationShown && !x.Seen);
                var level = await pending.OrderByDescending(x => x.Id).Select(x => x.Level).FirstOrDefaultAsync();
                if (level.HasValue)
                    await pending.ExecuteUpdateAsync(items => items.SetProperty(x => x.LevelAnimationShown, true));
                return Results.Ok(new { level });
            }));
        reader.MapPost("/notices/{noticeId:int}/read", (int noticeId, ClaimsPrincipal user, RealmDb db) =>
            WriteAsync(db, async () =>
            {
                var notice = await db.Notices.SingleOrDefaultAsync(x => x.Id == noticeId && x.AccountId == AccountId(user));
                if (notice is null)
                    return Results.NotFound();
                notice.Seen = true;
                return Results.Ok();
            }));

        var moderator = api.MapGroup("/moderation").RequireAuthorization(policy => policy.RequireRole(Roles.Moderator));
        moderator.MapGet("/reviews", async (RealmDb db) => await db.Reviews.Where(x => x.Status == "Pending")
            .OrderByDescending(x => x.Id)
            .Select(x => new { x.Id, x.Book.Title, Author = x.Account.Username, x.Content, Complexity = x.Book.Complexity.Name,
                Contest = x.Contest == null ? null : x.Contest.Title })
            .ToListAsync());
        moderator.MapPost("/reviews/{reviewId:int}", (int reviewId, Decision input, ClaimsPrincipal user, ReadingCalendar calendar, RealmDb db) =>
            WriteAsync(db, () => ModerateAsync(reviewId, input, AccountId(user), calendar.Today, db)));
        MapContestManagement(moderator);
        moderator.MapGet("/challenges", async (RealmDb db) => await db.Challenges.OrderByDescending(x => x.Id).ToListAsync());
        moderator.MapPost("/challenges", (ChallengeInput input, RealmDb db) => WriteAsync(db, () =>
        {
            var title = input.Title?.Trim();
            if (title is null || title.Length is < 3 or > 150 || input.Target is < 1 or > 100 ||
                input.Xp is < 1 or > 1000 || input.Ends < input.Starts || input.Starts == default)
                return Task.FromResult(Bad("Verifică numele, intervalul, ținta și recompensa provocării."));

            db.Challenges.Add(new Challenge
            {
                Title = title, Target = input.Target, Xp = input.Xp, Starts = input.Starts, Ends = input.Ends
            });
            return Task.FromResult(Results.Ok());
        }));

        var admin = api.MapGroup("/admin").RequireAuthorization(policy => policy.RequireRole(Roles.Admin));
        MapCatalogManagement(admin);
        MapMentorFeatures(reader, moderator, admin);
        admin.MapGet("/", async (RealmDb db) => Results.Ok(new
        {
            users = await db.Accounts.OrderBy(x => x.Username).Select(x => new { x.Id, x.Username, x.Role, x.Blocked }).ToListAsync(),
            genres = await db.Genres.OrderBy(x => x.Name).ToListAsync(),
            complexities = await db.Complexities.OrderBy(x => x.Id).ToListAsync(),
            settings = await db.Settings.SingleAsync(),
            books = await db.Books.OrderBy(x => x.Title)
                .Select(x => new { x.Id, x.Title, x.Author, x.Pages, x.BaseXp, x.GenreId, x.ComplexityId }).ToListAsync()
        }));
        admin.MapPut("/users/{id:int}", (int id, AccountInput input, ClaimsPrincipal user, RealmDb db) =>
            WriteAsync(db, async () =>
            {
                if (!Roles.All.Contains(input.Role))
                    return Bad("Rol invalid.");
                if (id == AccountId(user) && (input.Blocked || input.Role != Roles.Admin))
                    return Bad("Nu îți poți bloca propriul cont sau schimba propriul rol.");
                var account = await db.Accounts.FindAsync(id);
                if (account is null)
                    return Results.NotFound();
                account.Role = input.Role!;
                account.Blocked = input.Blocked;
                return Results.Ok();
            }));
        admin.MapPut("/complexities/{id:int}", (int id, CoefficientInput input, RealmDb db) =>
            WriteAsync(db, async () =>
            {
                if (input.Coefficient is < 0.1m or > 10m)
                    return Bad("Coeficientul trebuie să fie între 0,1 și 10.");
                var complexity = await db.Complexities.FindAsync(id);
                if (complexity is null)
                    return Results.NotFound();
                complexity.Coefficient = input.Coefficient;
                return Results.Ok();
            }));
        admin.MapPost("/genres", (GenreInput input, RealmDb db) => WriteAsync(db, () => SaveGenreAsync(null, input, db)));
        admin.MapPut("/genres/{id:int}", (int id, GenreInput input, RealmDb db) =>
            WriteAsync(db, () => SaveGenreAsync(id, input, db)));
        admin.MapDelete("/genres/{id:int}", (int id, RealmDb db) => WriteAsync(db, async () =>
        {
            var genre = await db.Genres.FindAsync(id);
            if (genre is null)
                return Results.NotFound();
            if (await db.Genres.AnyAsync(x => x.ParentId == id))
                return Bad("Mută mai întâi subgenurile acestui gen.");
            if (await db.Contests.AnyAsync(x => x.GenreId == id))
                return Bad("Genul este asociat unui concurs.");
            if (await db.Books.AnyAsync(x => x.GenreId == id))
                return Bad("Mută mai întâi cărțile din acest gen.");
            db.Genres.Remove(genre);
            return Results.Ok();
        }));
    }

    private static int AccountId(ClaimsPrincipal user) => int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private static IResult Bad(string message) => Results.BadRequest(new { message });

    internal static ClaimsPrincipal Principal(Account account) => new(new ClaimsIdentity(
        [new(ClaimTypes.NameIdentifier, account.Id.ToString()), new(ClaimTypes.Name, account.Username),
         new(ClaimTypes.Role, account.Role)], "Cookies"));

    private static async Task<IResult> LoginAsync(Credentials input, HttpContext context, RealmDb db)
    {
        if (input.Username is null || input.Password is null || input.Password.Length > 128)
            return Bad("Completează numele de utilizator și parola.");

        var name = input.Username.Trim().ToLowerInvariant();
        var account = await db.Accounts.SingleOrDefaultAsync(x => x.Username == name || x.Email == name);
        if (account is null || account.Blocked || new PasswordHasher<Account>()
            .VerifyHashedPassword(account, account.PasswordHash, input.Password) == PasswordVerificationResult.Failed)
            return Results.Json(new { message = "Date de autentificare invalide sau cont blocat." }, statusCode: 401);

        await context.SignInAsync(Principal(account));
        return Results.Ok();
    }

    internal static async Task<IResult> WriteAsync(RealmDb db, Func<Task<IResult>> action)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var result = await action();
            if (result is IStatusCodeHttpResult { StatusCode: >= 400 })
                return result;

            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            return result;
        }
        catch (Exception exception) when ((exception as PostgresException ?? exception.InnerException as PostgresException)
            is { SqlState: PostgresErrorCodes.SerializationFailure or PostgresErrorCodes.UniqueViolation or PostgresErrorCodes.DeadlockDetected })
        {
            return Results.Conflict(new { message = "Datele s-au schimbat între timp. Reîncarcă pagina și încearcă din nou." });
        }
    }

    private static async Task<IResult> DashboardAsync(ClaimsPrincipal user, RealmDb db, ReadingCalendar calendar)
    {
        var id = AccountId(user);
        var account = await db.Accounts.SingleAsync(x => x.Id == id);
        var today = calendar.Today;
        var cursor = today;
        var days = (await db.ReadingDays.Where(x => x.AccountId == id && x.Day <= today)
            .Select(x => x.Day).ToListAsync()).ToHashSet();
        if (!days.Contains(cursor))
            cursor = cursor.AddDays(-1);
        var streak = RealmRewards.RunLength(days, cursor);
        var policy = await db.Settings.SingleAsync();
        var bonusesFrozen = RealmRewards.Frozen(today, days.Count == 0 ? null : days.Max(), policy, account.BonusesFrozenSince);

        var (level, xp, threshold, title) = Progression.At(account.TotalXp);
        var genres = await GenreProgressAsync(db, id);
        var catalog = await db.Books.Where(book => !db.Readings.Any(x => x.AccountId == id && x.BookId == book.Id))
            .OrderBy(x => x.Title).Select(x => new { x.Id, x.Title, x.Author, x.GenreId, x.BaseXp, x.Complexity.Coefficient }).ToListAsync();

        return Results.Ok(new
        {
            level, xp, threshold, title, streak, bonusesFrozen, policy.RecoveryDays,
            genres = genres.Values.Select(x => new { x.Id, x.Name, x.ParentId, x.RequiredXp, x.Xp, Unlocked = GenreUnlocked(x.Id, genres) }),
            journal = await db.Readings.Where(x => x.AccountId == id).OrderBy(x => x.FinishedOn != null).ThenBy(x => x.BookId)
                .Select(x => new { Id = x.BookId, x.Book.Title, x.Book.Author, x.Pages, TotalPages = x.Book.Pages,
                    Complexity = x.Book.Complexity.Name, x.Book.Complexity.Coefficient, x.Book.BaseXp, Finished = x.FinishedOn != null,
                    x.StartedOn, x.FinishedOn, x.Book.GenreId, x.EarnedXp })
                .ToListAsync(),
            catalog = catalog.Select(x => new { x.Id, x.Title, x.Author, x.GenreId,
                Xp = (int)Math.Round(x.BaseXp * x.Coefficient, MidpointRounding.AwayFromZero),
                Unlocked = x.GenreId is not int genreId || GenreUnlocked(genreId, genres) }),
            reviews = await db.Reviews.Where(x => x.AccountId == id).OrderByDescending(x => x.Id)
                .Select(x => new { Id = x.BookId, x.Book.Title, x.Content, x.Status, x.Reason,
                    Contest = x.Contest == null ? null : x.Contest.Title }).ToListAsync(),
            published = await db.Reviews.Where(x => x.Status == "Approved" && !x.Account.Blocked).OrderByDescending(x => x.Id).Take(30)
                .Select(x => new { x.Id, x.Book.Title, Author = x.Account.Username, x.Content,
                    Likes = db.ReviewLikes.Count(l => l.ReviewId == x.Id),
                    Liked = db.ReviewLikes.Any(l => l.ReviewId == x.Id && l.AccountId == id) }).ToListAsync(),
            notices = await db.Notices.Where(x => x.AccountId == id).OrderByDescending(x => x.Id)
                .Select(x => new { x.Id, x.Message, x.Level, x.Seen }).ToListAsync(),
            badges = await db.Badges.Where(x => x.AccountId == id).OrderByDescending(x => x.Week).Select(x => x.Week).ToListAsync(),
            achievements = await db.Achievements.Where(x => x.AccountId == id).OrderByDescending(x => x.AwardedOn)
                .Select(x => new { x.Code, x.AwardedOn }).ToListAsync(),
            challenges = await db.Challenges.Where(x => x.Starts <= today && today <= x.Ends)
                .OrderBy(x => x.Ends).Select(x => new { x.Id, x.Title, x.Target, x.Xp, x.Ends,
                    Done = db.Readings.Count(r => r.AccountId == id && r.FinishedOn >= x.Starts && r.FinishedOn <= x.Ends),
                    Rewarded = db.ChallengeRewards.Any(r => r.AccountId == id && r.ChallengeId == x.Id) }).ToListAsync()
        });
    }

    private static Task<Dictionary<int, GenreProgress>> GenreProgressAsync(RealmDb db, int accountId) =>
        db.Genres.OrderBy(x => x.Name).Select(x => new GenreProgress(x.Id, x.Name, x.ParentId, x.RequiredXp,
            db.Readings.Where(r => r.AccountId == accountId && r.Book.GenreId == x.Id).Sum(r => r.EarnedXp)))
            .ToDictionaryAsync(x => x.Id);

    private static bool GenreUnlocked(int genreId, Dictionary<int, GenreProgress> genres)
    {
        var genre = genres[genreId];
        while (genre.ParentId is int parentId)
        {
            var parent = genres[parentId];
            if (parent.Xp < genre.RequiredXp)
                return false;
            genre = parent;
        }
        return true;
    }

    private sealed record GenreProgress(int Id, string Name, int? ParentId, int RequiredXp, int Xp);

    private static async Task<IResult> UpdatePagesAsync(int bookId, PagesInput input, int accountId, ReadingCalendar calendar, RealmDb db)
    {
        var today = calendar.Today;
        var reading = await db.Readings.Include(x => x.Account).Include(x => x.Book).ThenInclude(x => x.Complexity)
            .SingleOrDefaultAsync(x => x.BookId == bookId && x.AccountId == accountId);
        if (reading is null)
            return Results.NotFound();
        if (input.Pages < reading.Pages || input.Pages > reading.Book.Pages)
            return Bad("Numărul total de pagini citite trebuie să fie între progresul curent și lungimea cărții.");
        if (input.Pages == reading.Pages)
            return Results.Ok(new { xp = 0, badge = false, level = (int?)null });

        reading.Pages = input.Pages;
        reading.StartedOn ??= today;
        var policy = await db.Settings.SingleAsync();
        var recent = (await db.ReadingDays.Where(x => x.AccountId == accountId && x.Day <= today)
            .Select(x => x.Day).ToListAsync()).ToHashSet();
        if (RealmRewards.Frozen(today, recent.Count == 0 ? null : recent.Max(), policy, reading.Account.BonusesFrozenSince))
            reading.Account.BonusesFrozenSince ??= today;
        if (recent.Add(today))
            db.ReadingDays.Add(new ReadingDay { AccountId = accountId, Day = today });
        if (reading.Account.BonusesFrozenSince is { } frozenSince
            && RealmRewards.RunLength(recent, today) >= policy.RecoveryDays
            && today.DayNumber - frozenSince.DayNumber + 1 >= policy.RecoveryDays)
        {
            reading.Account.BonusesFrozenSince = null;
            db.Notices.Add(new Notice { AccountId = accountId, Message = "Bonusurile provocărilor au fost deblocate." });
        }

        if (calendar.Hour >= 22 || calendar.Hour < 5)
            await RealmRewards.AddAchievementAsync(db, reading.Account, "Pasăre de noapte", today);

        var xp = 0;
        int? level = null;
        var badge = false;
        var completed = reading.Pages == reading.Book.Pages;
        var otherFinished = db.Readings.Where(x => x.AccountId == accountId && x.BookId != bookId);
        if (completed)
        {
            reading.FinishedOn = today;
            reading.EarnedXp = xp = Progression.BookXp(reading.Book);
            level = RealmRewards.Credit(db, reading.Account, xp, today, "Carte terminată");
            var recommendation = await RewardRecommendationAsync(db, reading, today);
            xp += recommendation.Xp;
            level = recommendation.Level ?? level;
            var week = ReadingCalendar.WeekOf(today);
            badge = await otherFinished.CountAsync(x => x.FinishedOn >= week && x.FinishedOn <= today) >= 2 &&
                !await db.Badges.AnyAsync(x => x.AccountId == accountId && x.Week == week);
            if (badge)
            {
                db.Badges.Add(new WeeklyBadge { AccountId = accountId, Week = week });
                db.Notices.Add(new Notice { AccountId = accountId, Message = "Insignă nouă! Ai terminat trei cărți în aceeași săptămână." });
            }
            if (reading.Book.Pages >= 150 && today.DayNumber - reading.StartedOn.Value.DayNumber < 3)
                await RealmRewards.AddAchievementAsync(db, reading.Account, "Jaguarul", today);
        }

        if (reading.Account.BonusesFrozenSince is null)
        {
            var challenges = await db.Challenges.Where(x => x.Starts <= today &&
                !db.ChallengeRewards.Any(r => r.AccountId == accountId && r.ChallengeId == x.Id)).ToListAsync();
            foreach (var challenge in challenges)
            {
                var count = await otherFinished.CountAsync(x => x.FinishedOn >= challenge.Starts && x.FinishedOn <= challenge.Ends);
                if (completed && today <= challenge.Ends)
                    count++;
                if (count < challenge.Target)
                    continue;

                db.ChallengeRewards.Add(new ChallengeReward { AccountId = accountId, ChallengeId = challenge.Id });
                level = RealmRewards.Credit(db, reading.Account, challenge.Xp, today, "Provocare de lectură") ?? level;
                db.Notices.Add(new Notice { AccountId = accountId, Message = $"Provocare completă: {challenge.Title}! +{challenge.Xp} XP" });
                xp += challenge.Xp;
            }
        }

        return Results.Ok(new { xp, badge, level });
    }

    private static async Task<IResult> SubmitReviewAsync(int bookId, ReviewInput input, int accountId, DateOnly today, RealmDb db)
    {
        var content = input.Content?.Trim();
        if (string.IsNullOrEmpty(content))
            return Bad("Scrie textul recenziei.");
        if (content.Length > 10000)
            return Bad("Recenzia poate avea cel mult 10.000 de caractere.");
        var reading = await db.Readings.Include(x => x.Book).SingleOrDefaultAsync(x => x.BookId == bookId && x.AccountId == accountId);
        if (reading?.FinishedOn is null)
            return Bad("Poți trimite o recenzie după ce ai terminat cartea.");
        if (input.ContestId is int contestId)
        {
            var contest = await db.Contests.FindAsync(contestId);
            if (contest is null || today < contest.Starts || today > contest.Ends ||
                (contest.GenreId is not null && contest.GenreId != reading.Book.GenreId))
                return Bad("Alege un concurs activ compatibil cu genul cărții.");
        }

        var review = await db.Reviews.SingleOrDefaultAsync(x => x.BookId == bookId && x.AccountId == accountId);
        if (review is null)
            db.Reviews.Add(new Review { AccountId = accountId, BookId = bookId, Content = content, ContestId = input.ContestId });
        else if (review.Status == "Rejected")
        {
            review.Content = content;
            review.Status = "Pending";
            review.Reason = null;
            review.ModeratorId = null;
            review.ContestId = input.ContestId;
        }
        else
            return Results.Conflict(new { message = "Ai deja o recenzie trimisă pentru această carte." });

        return Results.Ok();
    }

    private static async Task<IResult> ModerateAsync(int reviewId, Decision input, int moderatorId, DateOnly today, RealmDb db)
    {
        var review = await db.Reviews.Include(x => x.Account).Include(x => x.Contest).SingleOrDefaultAsync(x => x.Id == reviewId);
        if (review is null)
            return Results.NotFound();
        if (review.Status != "Pending")
            return Results.Conflict(new { message = "Recenzia a fost deja moderată." });
        var reason = input.Reason?.Trim();
        if (!input.Approve && (reason is null || reason.Length is < 1 or > 1000))
            return Bad("Introdu un motiv de respingere de maximum 1.000 de caractere.");

        review.Status = input.Approve ? "Approved" : "Rejected";
        review.Reason = input.Approve ? null : reason;
        review.ModeratorId = moderatorId;
        var level = input.Approve ? RealmRewards.Credit(db, review.Account, 50, today, "Recenzie validată") : null;
        if (input.Approve)
            await RealmRewards.CheckContestAsync(db, review, today);
        db.Notices.Add(new Notice
        {
            AccountId = review.AccountId,
            Message = input.Approve ? "Recenzia ta a fost validată! +50 XP" : "Recenzia ta a fost respinsă.",
            Level = level
        });
        return Results.Ok();
    }

    private static async Task<IResult> SaveGenreAsync(int? id, GenreInput input, RealmDb db)
    {
        var name = input.Name?.Trim();
        if (name is null || name.Length is < 2 or > 100 || input.RequiredXp is < 0 or > 1000000)
            return Bad("Verifică numele și pragul XP al genului.");

        var genres = await db.Genres.ToDictionaryAsync(x => x.Id);
        if (genres.Values.Any(x => x.Id != id && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
            return Bad("Genul există deja.");
        for (var parentId = input.ParentId; parentId.HasValue;)
        {
            if (parentId == id || !genres.TryGetValue(parentId.Value, out var parent))
                return Bad("Alege un părinte existent care nu formează un ciclu.");
            parentId = parent.ParentId;
        }

        if (id is not null && !genres.ContainsKey(id.Value))
            return Results.NotFound();
        var genre = id is null ? new Genre() : genres[id.Value];
        genre.Name = name;
        genre.ParentId = input.ParentId;
        genre.RequiredXp = input.RequiredXp;
        if (id is null)
            db.Genres.Add(genre);
        return Results.Ok();
    }

    public sealed record Credentials(string? Username, string? Password, string? Email);
    public sealed record PagesInput(int Pages);
    public sealed record ReviewInput(string? Content, int? ContestId);
    public sealed record Decision(bool Approve, string? Reason);
    public sealed record AccountInput(string? Role, bool Blocked);
    public sealed record CoefficientInput(decimal Coefficient);
    public sealed record GenreInput(string? Name, int? ParentId, int RequiredXp);
    public sealed record ChallengeInput(string? Title, int Target, int Xp, DateOnly Starts, DateOnly Ends);
}
