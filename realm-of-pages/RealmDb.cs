using Microsoft.EntityFrameworkCore;

namespace realm_of_pages;

public sealed class RealmDb(DbContextOptions<RealmDb> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Reading> Readings => Set<Reading>();
    public DbSet<ReadingDay> ReadingDays => Set<ReadingDay>();
    public DbSet<WeeklyBadge> Badges => Set<WeeklyBadge>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Notice> Notices => Set<Notice>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Complexity> Complexities => Set<Complexity>();
    public DbSet<Challenge> Challenges => Set<Challenge>();
    public DbSet<ChallengeReward> ChallengeRewards => Set<ChallengeReward>();
    public DbSet<Contest> Contests => Set<Contest>();
    public DbSet<ContestPrize> ContestPrizes => Set<ContestPrize>();
    public DbSet<Achievement> Achievements => Set<Achievement>();
    public DbSet<XpEntry> XpEntries => Set<XpEntry>();
    public DbSet<RealmSettings> Settings => Set<RealmSettings>();
    public DbSet<ReviewLike> ReviewLikes => Set<ReviewLike>();
    public DbSet<Friendship> Friendships => Set<Friendship>();
    public DbSet<ReadingGroup> Groups => Set<ReadingGroup>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
    public DbSet<GroupPost> GroupPosts => Set<GroupPost>();
    public DbSet<BookSuggestion> BookSuggestions => Set<BookSuggestion>();
    public DbSet<BookRecommendation> Recommendations => Set<BookRecommendation>();
    public DbSet<ReadingEvent> ReadingEvents => Set<ReadingEvent>();
    public DbSet<EventSeat> EventSeats => Set<EventSeat>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Account>().HasIndex(x => x.Username).IsUnique();
        model.Entity<Account>().HasIndex(x => x.Email).IsUnique();
        model.Entity<Reading>().HasKey(x => new { x.AccountId, x.BookId });
        model.Entity<ReadingDay>().HasKey(x => new { x.AccountId, x.Day });
        model.Entity<WeeklyBadge>().HasKey(x => new { x.AccountId, x.Week });
        model.Entity<Review>().HasIndex(x => new { x.AccountId, x.BookId }).IsUnique();
        model.Entity<ChallengeReward>().HasKey(x => new { x.AccountId, x.ChallengeId });
        model.Entity<Genre>().HasIndex(x => x.Name).IsUnique();
        model.Entity<Genre>().HasOne(x => x.Parent).WithMany().HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);
        model.Entity<Book>().HasOne(x => x.Genre).WithMany().HasForeignKey(x => x.GenreId)
            .OnDelete(DeleteBehavior.SetNull);
        model.Entity<ContestPrize>().HasKey(x => new { x.AccountId, x.ContestId });
        model.Entity<Achievement>().HasKey(x => new { x.AccountId, x.Code });
        model.Entity<XpEntry>().HasIndex(x => new { x.Day, x.AccountId });
        model.Entity<Contest>().HasOne(x => x.Genre).WithMany().HasForeignKey(x => x.GenreId)
            .OnDelete(DeleteBehavior.Restrict);
        model.Entity<Contest>().HasOne(x => x.Moderator).WithMany().HasForeignKey(x => x.ModeratorId)
            .OnDelete(DeleteBehavior.SetNull);
        model.Entity<Review>().HasOne(x => x.Contest).WithMany().HasForeignKey(x => x.ContestId)
            .OnDelete(DeleteBehavior.Restrict);
        model.Entity<ReviewLike>().HasKey(x => new { x.ReviewId, x.AccountId });
        model.Entity<Friendship>().HasKey(x => new { x.FirstId, x.SecondId });
        model.Entity<Friendship>().HasOne(x => x.First).WithMany().HasForeignKey(x => x.FirstId);
        model.Entity<Friendship>().HasOne(x => x.Second).WithMany().HasForeignKey(x => x.SecondId);
        model.Entity<GroupMember>().HasKey(x => new { x.GroupId, x.AccountId });
        model.Entity<EventSeat>().HasKey(x => new { x.EventId, x.AccountId });
        model.Entity<BookRecommendation>().HasIndex(x => new { x.ReaderId, x.BookId }).IsUnique();
        model.Entity<BookRecommendation>().HasOne(x => x.Reader).WithMany().HasForeignKey(x => x.ReaderId);
        model.Entity<BookRecommendation>().HasOne(x => x.Sender).WithMany().HasForeignKey(x => x.SenderId);
        model.Entity<ReadingGroup>().HasOne(x => x.Genre).WithMany().HasForeignKey(x => x.GenreId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public static class Roles
{
    public const string Reader = "Cititor";
    public const string Moderator = "Moderator";
    public const string Admin = "Administrator";
    public static string[] All { get; } = [Reader, Moderator, Admin];
}

public sealed class Account
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string? Email { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = Roles.Reader;
    public bool Blocked { get; set; }
    public int TotalXp { get; set; }
    public DateOnly? BonusesFrozenSince { get; set; }
}

public sealed class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int Pages { get; set; }
    public int BaseXp { get; set; }
    public int? GenreId { get; set; }
    public Genre? Genre { get; set; }
    public int ComplexityId { get; set; }
    public Complexity Complexity { get; set; } = null!;
}

public sealed class Reading
{
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int Pages { get; set; }
    public DateOnly? FinishedOn { get; set; }
    public int EarnedXp { get; set; }
    public DateOnly? StartedOn { get; set; }
}

public sealed class ReadingDay
{
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public DateOnly Day { get; set; }
}

public sealed class WeeklyBadge
{
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public DateOnly Week { get; set; }
}

public sealed class Review
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public string Content { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public string? Reason { get; set; }
    public int? ModeratorId { get; set; }
    public int? ContestId { get; set; }
    public Contest? Contest { get; set; }
}

public sealed class Notice
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public string Message { get; set; } = "";
    public int? Level { get; set; }
    public bool Seen { get; set; }
    public bool LevelAnimationShown { get; set; }
}

public sealed class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int? ParentId { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Genre? Parent { get; set; }
    public int RequiredXp { get; set; }
}

public sealed class Complexity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Coefficient { get; set; }
}

public sealed class Challenge
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Target { get; set; }
    public int Xp { get; set; }
    public DateOnly Starts { get; set; }
    public DateOnly Ends { get; set; }
}

public sealed class ChallengeReward
{
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public int ChallengeId { get; set; }
    public Challenge Challenge { get; set; } = null!;
}
