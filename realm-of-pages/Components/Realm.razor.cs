using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace realm_of_pages.Components;

public partial class Realm
{
    [Inject] private IJSRuntime JS { get; set; } = null!;
    [Inject] private ReadingCalendar Calendar { get; set; } = null!;
    [Inject] private IConfiguration Configuration { get; set; } = null!;
    [Inject] private IWebHostEnvironment HostEnvironment { get; set; } = null!;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static readonly string[] ReaderTabs = ["Panou", "Jurnal", "Bibliotecă", "Istoric", "Profil", "Concursuri", "Clasament", "Comunitate"];

    private bool loading = true, busy, register;
    private string username = "", password = "", page = "Panou", search = "", reviewText = "", challengeTitle = "";
    private string email = "";
    private bool DemoEnabled => HostEnvironment.IsDevelopment() && Configuration.GetValue<bool>("Demo:Enabled");
    private int? reviewBook, rejectReview, unseenLevel;
    private bool checkLevelAnimation;
    private int? journalGenreId;
    private string? feedback, error;
    private int feedbackVersion;
    private int challengeTarget = 3, challengeXp = 75;
    private DateOnly challengeStarts, challengeEnds;
    private Session? session;
    private ReaderView? reader;
    private AdminView? admin;
    private List<QueueReview> queue = [];
    private List<Challenge> challenges = [];
    private Genre newGenre = new();

    protected override void OnInitialized()
    {
        challengeStarts = Calendar.Today;
        challengeEnds = challengeStarts.AddDays(7);
        contestStarts = challengeStarts;
        eventDay = Calendar.Today.AddDays(1);
        contestEnds = challengeEnds;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await Run(LoadSession);
            loading = false;
            StateHasChanged();
        }
        else if (!busy && checkLevelAnimation && session?.Role == Roles.Reader && page == "Panou")
        {
            checkLevelAnimation = false;
            try
            {
                var result = await Request<LevelAnimation>("reader/level-animation", "POST");
                if (result?.Level is int level && page == "Panou")
                {
                    unseenLevel = level;
                    StateHasChanged();
                }
            }
            catch (Exception exception) when (exception is RequestError or JSException)
            {
                // A failed request can be retried on the next reader refresh.
            }
        }
    }

    private async Task Run(Func<Task> action)
    {
        if (busy)
            return;
        busy = true;
        error = null;
        feedback = null;
        try
        {
            await action();
        }
        catch (RequestError exception)
        {
            error = exception.Message;
            if (exception.Status is 401 or 403 && session is not null)
            {
                session = null;
                reader = null;
                admin = null;
            }
        }
        catch (JSException)
        {
            error = "Conexiunea cu aplicația a eșuat. Încearcă din nou.";
        }
        finally
        {
            busy = false;
        }
    }

    private async Task<T?> Request<T>(string path, string method = "GET", object? payload = null, bool allowAnonymous = false)
    {
        var reply = await JS.InvokeAsync<ApiReply>("realmRequest", "/api/" + path, method, payload);
        if (reply.Status == 401 && allowAnonymous)
            return default;
        if (reply.Status is < 200 or >= 300)
        {
            var message = reply.Data.ValueKind == JsonValueKind.Object && reply.Data.TryGetProperty("message", out var detail)
                ? detail.GetString()
                : null;
            throw new RequestError(reply.Status, message ?? "Cererea a eșuat. Verifică accesul sau încearcă din nou.");
        }
        return reply.Data.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
            ? default
            : reply.Data.Deserialize<T>(Json);
    }

    private async Task LoadSession()
    {
        session = await Request<Session>("session", allowAnonymous: true);
        page = "Panou";
        search = "";
        journalGenreId = null;
        reviewBook = null;
        reviewText = "";
        rejectReview = null;
        unseenLevel = null;
        checkLevelAnimation = false;
        reader = null;
        admin = null;
        queue = [];
        challenges = [];
        newGenre = new();
        community = null;
        social = null;
        openedGroupId = null;
        groupPosts = [];
        friendName = groupName = groupDescription = postText = "";
        contestManagement = null;
        reviewContestId = null;
        editedBook = null;
        extras = null;
        plannedEvents = [];
        pendingSuggestions = [];
        recommendedBookId = recommendedFriendId = null;
        await Reload();
    }

    private async Task Reload()
    {
        switch (session?.Role)
        {
            case Roles.Reader:
                reader = await Request<ReaderView>("reader");
                community = await Request<CommunityView>("reader/community");
                social = await Request<SocialView>("reader/social");
                extras = await Request<ReaderExtras>("reader/extras");
                if (reader is not null)
                {
                    foreach (var book in reader.Journal)
                        book.DraftPages = book.Pages;
                    checkLevelAnimation = true;
                }
                break;
            case Roles.Moderator:
                queue = await Request<List<QueueReview>>("moderation/reviews") ?? [];
                challenges = await Request<List<Challenge>>("moderation/challenges") ?? [];
                contestManagement = await Request<ModeratorContests>("moderation/contests");
                plannedEvents = await Request<List<EventView>>("moderation/events") ?? [];
                break;
            case Roles.Admin:
                admin = await Request<AdminView>("admin");
                pendingSuggestions = await Request<List<SuggestionView>>("admin/suggestions") ?? [];
                foreach (var suggestion in pendingSuggestions)
                    suggestion.ComplexityId = admin?.Complexities.FirstOrDefault(x => x.Name == "Medie")?.Id
                        ?? admin?.Complexities.FirstOrDefault()?.Id ?? 0;
                break;
        }
    }

    // The level-up band stays until the reader closes it, even across tabs.
    private void NavigateReader(string tab)
    {
        page = tab;
        search = string.Empty;
        journalGenreId = null;
    }

    private void OpenJournalFor(string title)
    {
        NavigateReader("Jurnal");
        search = title;
    }

    private void ToggleRegister()
    {
        register = !register;
        error = null;
        password = "";
    }

    private Task Authenticate() => Run(async () =>
    {
        var credentials = new { username, password, email = register ? email : null };
        if (register)
            await Request<object>("register", "POST", credentials);
        await Request<object>("login", "POST", credentials);
        password = "";
        email = "";
        register = false;
        await LoadSession();
    });

    private void SelectDemo(string name)
    {
        username = name;
        password = name;
    }

    private Task Logout() => Run(async () =>
    {
        await Request<object>("logout", "POST");
        username = "";
        await LoadSession();
    });

    private void Show(string message)
    {
        feedback = message;
        feedbackVersion++;
    }

    private bool Matches(string title, string author) =>
        CultureInfo.GetCultureInfo("ro-RO").CompareInfo.IndexOf(title + " " + author, search.Trim(),
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    private Task AddBook(int id) => Run(async () =>
    {
        await Request<object>($"reader/journal/{id}", "POST");
        await Reload();
        page = "Jurnal";
        Show("Cartea a fost adăugată în jurnal.");
    });

    private Task SavePages(JournalBook book) => Run(async () =>
    {
        var previousBadges = reader?.Achievements.Select(x => x.Code).ToHashSet() ?? [];
        var result = await Request<PageResult>($"reader/journal/{book.Id}", "PUT", new { pages = book.DraftPages });
        await Reload();
        var newBadges = reader?.Achievements.Where(x => !previousBadges.Contains(x.Code)).Select(x => x.Code).ToList() ?? [];
        if (result?.Badge == true)
            newBadges.Add("Trei cărți într-o săptămână");
        var badges = newBadges.Count > 0 ? $" · Insigne: {string.Join(", ", newBadges)}" : "";
        if (result?.Xp > 0)
        {
            if (reader?.Journal.Any(x => x.Id == book.Id && x.Finished) == true)
                page = "Istoric";
            // Finishing a book levels up without a level notice, so arm the Panou band here;
            // it plays when the reader returns to Panou and stays until closed.
            if (result.Level is int reached)
                unseenLevel = reached;
            var level = result.Level is int unlocked ? $" · Level Up! Nivel {unlocked}" : "";
            Show($"+{result.Xp} XP{badges}{level}");
        }
        else
            Show($"Progresul a fost salvat.{badges}");
    });

    private void OpenReview(int id)
    {
        reviewBook = id;
        reviewContestId = null;
        reviewText = reader?.Reviews.FirstOrDefault(x => x.Id == id)?.Content ?? "";
    }

    private Task SubmitReview(int id) => Run(async () =>
    {
        await Request<object>($"reader/reviews/{id}", "POST", new { content = reviewText, contestId = reviewContestId });
        await Reload();
        reviewBook = null;
        reviewText = "";
        page = "Profil";
        Show("Recenzia a fost trimisă spre moderare.");
    });

    private Task MarkRead(int id) => Run(async () =>
    {
        await Request<object>($"reader/notices/{id}/read", "POST");
        await Reload();
    });

    private Task Moderate(QueueReview review, bool approve) => Run(async () =>
    {
        await Request<object>($"moderation/reviews/{review.Id}", "POST", new { approve, reason = review.Reason });
        rejectReview = null;
        await Reload();
        Show(approve ? "Recenzia a fost aprobată." : "Recenzia a fost respinsă.");
    });

    private Task CreateChallenge() => Run(async () =>
    {
        await Request<object>("moderation/challenges", "POST", new
        {
            title = challengeTitle, target = challengeTarget, xp = challengeXp, starts = challengeStarts, ends = challengeEnds
        });
        challengeTitle = "";
        await Reload();
        Show("Provocarea a fost publicată.");
    });

    private Task SaveUser(AdminAccount user) => Run(async () =>
    {
        await Request<object>($"admin/users/{user.Id}", "PUT", new { user.Role, user.Blocked });
        await Reload();
        Show("Contul a fost actualizat.");
    });

    private Task SaveCoefficient(Complexity complexity) => Run(async () =>
    {
        await Request<object>($"admin/complexities/{complexity.Id}", "PUT", new { complexity.Coefficient });
        await Reload();
        Show("Coeficientul a fost actualizat.");
    });

    private Task SaveGenre(Genre genre) => Run(async () =>
    {
        var adding = genre.Id == 0;
        var path = adding ? "admin/genres" : $"admin/genres/{genre.Id}";
        await Request<object>(path, adding ? "POST" : "PUT", new { genre.Name, genre.ParentId, genre.RequiredXp });
        if (adding)
            newGenre = new();
        await Reload();
        Show("Genul a fost salvat.");
    });

    private Task DeleteGenre(int id) => Run(async () =>
    {
        await Request<object>($"admin/genres/{id}", "DELETE");
        await Reload();
        Show("Genul a fost șters.");
    });

    private static string ReviewStatus(string status) => status switch
    {
        "Pending" => "În așteptare… +50 XP bonus la validare",
        "Approved" => "Validată · +50 XP primite",
        _ => "Respinsă"
    };

    private static IEnumerable<(ReaderGenre Genre, int Depth)> GenreTree(List<ReaderGenre> genres, int? parent = null, int depth = 0)
    {
        foreach (var genre in genres.Where(x => x.ParentId == parent))
        {
            yield return (genre, depth);
            foreach (var child in GenreTree(genres, genre.Id, depth + 1))
                yield return child;
        }
    }

    private sealed class RequestError(int status, string message) : Exception(message)
    {
        public int Status { get; } = status;
    }

    private sealed record ApiReply(int Status, JsonElement Data);
    private sealed record Session(string Username, string Role);
    private sealed record PageResult(int Xp, bool Badge, int? Level);
    private sealed record LevelAnimation(int? Level);
    private sealed record CatalogBook(int Id, string Title, string Author, int? GenreId, bool Unlocked, int Xp);
    private sealed record JournalBook(int Id, string Title, string Author, int Pages, int TotalPages, string Complexity,
        decimal Coefficient, bool Finished, DateOnly? StartedOn, DateOnly? FinishedOn, int? GenreId, int EarnedXp, int BaseXp)
    {
        public int DraftPages { get; set; }
        public int CompletionXp => (int)Math.Round(BaseXp * Coefficient, MidpointRounding.AwayFromZero);
    }
    private sealed record ReaderReview(int Id, string Title, string Content, string Status, string? Reason, string? Contest);
    private sealed record PublishedReview(int Id, string Title, string Author, string Content, int Likes, bool Liked);
    private sealed record ReaderGenre(int Id, string Name, int? ParentId, int RequiredXp, int Xp, bool Unlocked);
    private sealed record ReaderNotice(int Id, string Message, int? Level, bool Seen);
    private sealed record ReaderChallenge(string Title, int Target, int Xp, DateOnly Ends, int Done, bool Rewarded);
    private sealed record ReaderView(int Level, int Xp, int Threshold, string Title, int Streak, List<JournalBook> Journal,
        List<CatalogBook> Catalog, List<ReaderReview> Reviews, List<ReaderNotice> Notices, List<DateOnly> Badges,
        List<ReaderChallenge> Challenges, List<ReaderGenre> Genres, List<PublishedReview> Published,
        bool BonusesFrozen, int RecoveryDays, List<ReaderAchievement> Achievements);
    private sealed record QueueReview(int Id, string Title, string Author, string Content, string Complexity, string? Contest)
    {
        public string? Reason { get; set; }
    }
    private sealed class AdminAccount
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Role { get; set; } = "";
        public bool Blocked { get; set; }
    }
    private sealed record AdminView(List<AdminAccount> Users, List<Genre> Genres, List<Complexity> Complexities,
        RealmSettings Settings, List<AdminBook> Books);
}
