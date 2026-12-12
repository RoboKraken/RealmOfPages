namespace realm_of_pages.Components;

public partial class Realm
{
    private int? reviewContestId;
    private CommunityView? community;
    private ModeratorContests? contestManagement;
    private string contestTitle = "", contestDescription = "", contestPrizeTitle = "", contestPrizeType = "Tichet eveniment";
    private int contestTarget = 3;
    private int? contestGenreId;
    private DateOnly contestStarts, contestEnds;
    private AdminBook? editedBook;
    private SocialView? social;
    private List<PostView> groupPosts = [];
    private int? openedGroupId, groupGenreId;
    private string friendName = "", groupName = "", groupDescription = "", postText = "";

    private Task ToggleLike(PublishedReview review) => Run(async () =>
    {
        await Request<object>($"reader/likes/{review.Id}", "PUT", new { enabled = !review.Liked });
        reader = await Request<ReaderView>("reader");
    });

    private Task AddFriend() => Run(async () =>
    {
        await Request<object>("reader/friends", "POST", new { username = friendName });
        friendName = "";
        social = await Request<SocialView>("reader/social");
        Show("Cererea de prietenie a fost înregistrată.");
    });

    private Task UpdateFriend(FriendView friend, bool enabled) => Run(async () =>
    {
        await Request<object>($"reader/friends/{friend.Id}", "PUT", new { enabled });
        social = await Request<SocialView>("reader/social");
    });

    private Task CreateGroup() => Run(async () =>
    {
        await Request<object>("reader/groups", "POST", new { name = groupName, description = groupDescription, genreId = groupGenreId });
        groupName = groupDescription = "";
        groupGenreId = null;
        social = await Request<SocialView>("reader/social");
        Show("Grupul a fost creat.");
    });

    private Task UpdateMembership(GroupView group, bool enabled) => Run(async () =>
    {
        await Request<object>($"reader/groups/{group.Id}/membership", "PUT", new { enabled });
        social = await Request<SocialView>("reader/social");
        if (!enabled && openedGroupId == group.Id)
            openedGroupId = null;
    });

    private Task OpenGroup(int id) => Run(async () =>
    {
        groupPosts = await Request<List<PostView>>($"reader/groups/{id}/posts") ?? [];
        openedGroupId = id;
        postText = "";
    });

    private Task SendPost(int id) => Run(async () =>
    {
        await Request<object>($"reader/groups/{id}/posts", "POST", new { content = postText });
        postText = "";
        groupPosts = await Request<List<PostView>>($"reader/groups/{id}/posts") ?? [];
    });

    private Task SaveContest() => Run(async () =>
    {
        await Request<object>("moderation/contests", "POST", new
        {
            title = contestTitle, description = contestDescription, genreId = contestGenreId,
            target = contestTarget, starts = contestStarts, ends = contestEnds,
            prizeType = contestPrizeType, prizeTitle = contestPrizeTitle
        });
        contestTitle = contestDescription = contestPrizeTitle = "";
        await Reload();
        Show("Concursul a fost publicat.");
    });

    private Task RedeemPrize(Guid code) => Run(async () =>
    {
        await Request<object>($"moderation/prizes/{code}/redeem", "POST");
        await Reload();
        Show("Premiul a fost marcat ca utilizat.");
    });

    private void EditBook(AdminBook? book)
    {
        editedBook = book is null
            ? new AdminBook { ComplexityId = admin?.Complexities.FirstOrDefault()?.Id ?? 0 }
            : book with { };
    }

    private Task SaveBook(AdminBook book) => Run(async () =>
    {
        var adding = book.Id == 0;
        await Request<object>(adding ? "admin/books" : $"admin/books/{book.Id}", adding ? "POST" : "PUT", book);
        editedBook = null;
        await Reload();
        Show("Cartea a fost salvată.");
    });

    private Task DeleteBook(int id) => Run(async () =>
    {
        await Request<object>($"admin/books/{id}", "DELETE");
        editedBook = null;
        await Reload();
        Show("Cartea a fost ștearsă.");
    });

    private Task SavePolicy(RealmSettings settings) => Run(async () =>
    {
        await Request<object>("admin/settings", "PUT", new { settings.FreezeAfterDays, settings.RecoveryDays });
        await Reload();
        Show("Regulile pentru inactivitate au fost actualizate.");
    });

    private sealed record ReaderAchievement(string Code, DateOnly AwardedOn);
    private sealed record PostView(string Username, string Content, DateTimeOffset CreatedAt);
    private sealed record FriendView(int Id, string Username, bool Accepted, bool Incoming, int? Level, string? Reading);
    private sealed record GroupView(int Id, string Name, string Description, string? Genre, bool Joined, int Members);
    private sealed record ReceivedLike(string Username, string Title, DateTimeOffset CreatedAt);
    private sealed record SocialView(List<FriendView> Friends, List<ReceivedLike> Received, List<GroupView> Groups, List<Genre> Genres);
    private sealed record LeaderboardRow(string Username, int Xp);
    private sealed record XpHistory(DateOnly Day, int Amount, string Source);
    private sealed record ContestView(int Id, string Title, string Description, int? GenreId, string? Genre,
        DateOnly Starts, DateOnly Ends, int Target, string PrizeType, string PrizeTitle, int Approved);
    private sealed record PrizeView(string Title, string PrizeType, string PrizeTitle, Guid Code, DateOnly AwardedOn,
        bool Redeemed, string? Reader);
    private sealed record CommunityView(DateOnly Month, List<LeaderboardRow> Leaderboard, List<ContestView> Contests,
        List<PrizeView> Prizes, List<XpHistory> History);
    private sealed record ModeratorContests(List<ContestView> Contests, List<Genre> Genres, List<PrizeView> Prizes);
    private sealed record AdminBook
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public int Pages { get; set; } = 100;
        public int? BaseXp { get; set; }
        public int ComplexityId { get; set; }
        public int? GenreId { get; set; }
    }
}
