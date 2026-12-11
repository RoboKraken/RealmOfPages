using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace realm_of_pages;

public sealed class ReadingCalendar(IConfiguration configuration)
{
    private readonly TimeZoneInfo _zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest");

    public DateOnly Today => configuration.GetValue<DateOnly?>("Demo:Date")
        ?? DateOnly.FromDateTime(LocalNow.DateTime);
    private DateTimeOffset LocalNow => TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, _zone);
    public int Hour => configuration.GetValue<DateOnly?>("Demo:Date").HasValue ? 12 : LocalNow.Hour;

    public static DateOnly WeekOf(DateOnly day) => day.AddDays(-(((int)day.DayOfWeek + 6) % 7));
}

public static class Progression
{
    public static int BookXp(Book book) =>
        (int)Math.Round(book.BaseXp * book.Complexity.Coefficient, MidpointRounding.AwayFromZero);

    public static (int Level, int Xp, int Threshold, string Title) At(int total)
    {
        var level = 1;
        var threshold = 200;
        while (total >= threshold)
        {
            total -= threshold;
            level++;
            threshold += 200;
        }

        return (level, total, threshold, level switch
        {
            < 5 => "Cititor în devenire",
            5 => "Ucenic al Paginilor",
            _ => "Explorator al Paginilor"
        });
    }

    public static int? Award(Account account, int xp)
    {
        var before = At(account.TotalXp).Level;
        account.TotalXp += xp;
        var after = At(account.TotalXp).Level;
        return after > before ? after : null;
    }
}

public static class DemoData
{
    public static async Task InitializeAsync(RealmDb db, IConfiguration configuration)
    {
        await db.Database.EnsureCreatedAsync();
        await RealmSchema.UpgradeAsync(db);
        if (!await db.Complexities.AnyAsync())
        {
            var easy = new Complexity { Name = "Scăzută", Coefficient = 1m };
            var medium = new Complexity { Name = "Medie", Coefficient = 1.25m };
            var high = new Complexity { Name = "Ridicată", Coefficient = 1.5m };
            var classics = new Genre { Name = "Literatură clasică" };
            var psychological = new Genre { Name = "Roman psihologic", Parent = classics, RequiredXp = 100 };
            db.Complexities.AddRange(easy, medium, high);
            db.Books.AddRange(
                new Book { Title = "Crimă și pedeapsă", Author = "F. M. Dostoievski", Pages = 560, BaseXp = 100, Complexity = high, Genre = classics },
                new Book { Title = "Micul prinț", Author = "Antoine de Saint-Exupéry", Pages = 96, BaseXp = 30, Complexity = easy, Genre = classics },
                new Book { Title = "Metamorfoza", Author = "Franz Kafka", Pages = 112, BaseXp = 40, Complexity = medium, Genre = classics },
                new Book { Title = "Mândrie și prejudecată", Author = "Jane Austen", Pages = 352, BaseXp = 80, Complexity = medium, Genre = classics });
            db.Genres.AddRange(psychological, new Genre { Name = "Literatură contemporană" });
            await db.SaveChangesAsync();
        }

        var adminPassword = configuration["Setup:AdminPassword"];
        if (!string.IsNullOrWhiteSpace(adminPassword) && !await db.Accounts.AnyAsync(x => x.Role == Roles.Admin))
        {
            db.Accounts.Add(CreateAccount("administrator", Roles.Admin, adminPassword));
            await db.SaveChangesAsync();
        }
    }

    public static async Task ResetAsync(RealmDb db, ReadingCalendar calendar)
    {
        var demoReaders = await db.Accounts.Where(x => x.Username == "cititor1" || x.Username == "cititor").ToListAsync();
        var moderator = await db.Accounts.SingleOrDefaultAsync(x => x.Username == "moderator");
        var admin = await db.Accounts.SingleOrDefaultAsync(x => x.Username == "administrator");
        var friend = await db.Accounts.SingleOrDefaultAsync(x => x.Username == "cititor2");
        db.Accounts.RemoveRange(demoReaders);
        if (moderator is not null) db.Accounts.Remove(moderator);
        if (admin is not null) db.Accounts.Remove(admin);
        if (friend is not null) db.Accounts.Remove(friend);
        await db.SaveChangesAsync();

        var reader = CreateAccount("cititor1", Roles.Reader, "cititor1");
        reader.TotalXp = 2800;
        db.Accounts.AddRange(reader, CreateAccount("moderator", Roles.Moderator, "moderator"),
            CreateAccount("administrator", Roles.Admin, "administrator"),
            CreateAccount("cititor2", Roles.Reader, "cititor2"));
        var today = calendar.Today;
        for (var offset = 1; offset <= 7; offset++)
            db.ReadingDays.Add(new ReadingDay { Account = reader, Day = today.AddDays(-offset) });

        string[] demoTitles = ["Crimă și pedeapsă", "Micul prinț", "Metamorfoza"];
        var books = await db.Books.Include(x => x.Complexity).Where(x => demoTitles.Contains(x.Title)).ToListAsync();
        foreach (var book in books)
        {
            var inProgress = book.Title == "Crimă și pedeapsă";
            db.Readings.Add(new Reading
            {
                Account = reader,
                Book = book,
                Pages = inProgress ? 400 : book.Pages,
                EarnedXp = inProgress ? 0 : Progression.BookXp(book),
                StartedOn = today.AddDays(-7),
                FinishedOn = inProgress ? null : today.AddDays(book.Title == "Micul prinț" ? -2 : -1)
            });
        }

        var high = await db.Complexities.SingleAsync(x => x.Name == "Ridicată");
        high.Coefficient = 1.5m;
        const string weeklyTitle = "O săptămână de lectură";
        var weekly = await db.Challenges.FirstOrDefaultAsync(x => x.Title == weeklyTitle);
        if (weekly is null)
        {
            weekly = new Challenge { Title = weeklyTitle, Target = 4, Xp = 75 };
            db.Challenges.Add(weekly);
        }
        weekly.Starts = ReadingCalendar.WeekOf(today);
        weekly.Ends = weekly.Starts.AddDays(6);
        await db.SaveChangesAsync();
    }

    public static Account CreateAccount(string username, string role, string password)
    {
        var account = new Account { Username = username, Role = role };
        account.PasswordHash = new PasswordHasher<Account>().HashPassword(account, password);
        return account;
    }
}
