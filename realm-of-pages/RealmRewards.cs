using Microsoft.EntityFrameworkCore;

namespace realm_of_pages;

public sealed class Contest
{
    public int Id { get; set; }
    public int? ModeratorId { get; set; }
    public Account? Moderator { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int? GenreId { get; set; }
    public Genre? Genre { get; set; }
    public int Target { get; set; }
    public DateOnly Starts { get; set; }
    public DateOnly Ends { get; set; }
    public string PrizeType { get; set; } = "";
    public string PrizeTitle { get; set; } = "";
}

public sealed class ContestPrize
{
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public int ContestId { get; set; }
    public Contest Contest { get; set; } = null!;
    public DateOnly AwardedOn { get; set; }
    public Guid Code { get; set; } = Guid.NewGuid();
    public bool Redeemed { get; set; }
}

public sealed class Achievement
{
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public string Code { get; set; } = "";
    public DateOnly AwardedOn { get; set; }
}

public sealed class XpEntry
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public DateOnly Day { get; set; }
    public int Amount { get; set; }
    public string Source { get; set; } = "";
}

public sealed class RealmSettings
{
    public int Id { get; set; }
    public int FreezeAfterDays { get; set; } = 14;
    public int RecoveryDays { get; set; } = 2;
}

public static class RealmRewards
{
    public static int? Credit(RealmDb db, Account account, int xp, DateOnly day, string source)
    {
        db.XpEntries.Add(new XpEntry { Account = account, Amount = xp, Day = day, Source = source });
        return Progression.Award(account, xp);
    }

    public static async Task<bool> AddAchievementAsync(RealmDb db, Account account, string name, DateOnly day)
    {
        if (await db.Achievements.AnyAsync(x => x.AccountId == account.Id && x.Code == name))
            return false;

        db.Achievements.Add(new Achievement { Account = account, Code = name, AwardedOn = day });
        db.Notices.Add(new Notice { Account = account, Message = $"Insignă nouă! {name}" });
        return true;
    }

    public static int RunLength(HashSet<DateOnly> days, DateOnly from)
    {
        var count = 0;
        while (days.Contains(from.AddDays(-count)))
            count++;
        return count;
    }

    public static bool Frozen(DateOnly today, DateOnly? latest, RealmSettings policy, DateOnly? frozenSince) =>
        frozenSince.HasValue || (latest.HasValue && today.DayNumber - latest.Value.DayNumber >= policy.FreezeAfterDays);

    public static async Task CheckContestAsync(RealmDb db, Review review, DateOnly today)
    {
        if (review.Contest is not { } contest)
            return;

        var qualifying = 1 + await db.Reviews.CountAsync(x => x.AccountId == review.AccountId
            && x.ContestId == contest.Id && x.Status == "Approved" && x.Id != review.Id);
        if (qualifying < contest.Target || await db.ContestPrizes.AnyAsync(x => x.AccountId == review.AccountId && x.ContestId == contest.Id))
            return;

        db.ContestPrizes.Add(new ContestPrize { Account = review.Account, Contest = contest, AwardedOn = today });
        db.Notices.Add(new Notice { Account = review.Account, Message = $"Premiu câștigat la {contest.Title}: {contest.PrizeTitle}!" });
    }
}
