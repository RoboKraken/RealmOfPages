namespace realm_of_pages.Components;

public partial class Realm
{
    private ReaderExtras? extras;
    private List<SuggestionView> pendingSuggestions = [];
    private List<EventView> plannedEvents = [];
    private string suggestionTitle = "", suggestionAuthor = "", eventTitle = "", eventDescription = "", eventBadge = "";
    private int suggestionPages = 100, eventCapacity = 100, eventXp = 50;
    private DateOnly eventDay;
    private int? recommendedBookId, recommendedFriendId;

    private Task SuggestBook() => Run(async () =>
    {
        await Request<object>("reader/suggestions", "POST", new
        {
            title = suggestionTitle, author = suggestionAuthor, pages = suggestionPages
        });
        suggestionTitle = suggestionAuthor = "";
        extras = await Request<ReaderExtras>("reader/extras");
        Show("Propunerea a fost trimisă administratorului.");
    });

    private Task ApproveSuggestion(SuggestionView suggestion) => Run(async () =>
    {
        var reward = await Request<SuggestionView>($"admin/suggestions/{suggestion.Id}/approve", "POST", new
        {
            suggestion.Title, suggestion.Author, suggestion.Pages, suggestion.GenreId, suggestion.ComplexityId
        });
        await Reload();
        var xp = reward is { XpAwarded: > 0 } ? $" · +{reward.XpAwarded} XP" : "";
        var badge = reward?.BadgeAwarded == true ? $" · Insignă: {RealmApi.LibraryBadge}" : "";
        Show($"Propunerea a fost aprobată. Cititorul a primit o notificare.{xp}{badge}");
    });

    private Task RecommendBook() => Run(async () =>
    {
        if (recommendedBookId is not int bookId || recommendedFriendId is not int readerId)
            return;
        await Request<object>("reader/recommendations", "POST", new { readerId, bookId });
        recommendedBookId = recommendedFriendId = null;
        extras = await Request<ReaderExtras>("reader/extras");
        Show("Recomandarea a fost trimisă.");
    });

    private Task AcceptRecommendation(RecommendationView recommendation) => Run(async () =>
    {
        await Request<object>($"reader/recommendations/{recommendation.Id}/accept", "POST");
        await Reload();
        OpenRecommendedReading(recommendation);
        Show("Cartea recomandată este în jurnal. Primești +50 XP și insigna Cititor la recomandare când o termini.");
    });

    private void OpenRecommendedReading(RecommendationView recommendation)
    {
        journalGenreId = null;
        search = recommendation.Title;
        page = "Jurnal";
    }

    private Task PublishEvent() => Run(async () =>
    {
        await Request<object>("moderation/events", "POST", new
        {
            title = eventTitle, description = eventDescription, day = eventDay, capacity = eventCapacity,
            xp = eventXp, badge = eventBadge
        });
        plannedEvents = await Request<List<EventView>>("moderation/events") ?? [];
        eventTitle = eventDescription = eventBadge = "";
        Show("Evenimentul a fost publicat.");
    });

    private Task JoinEvent(EventView item) => Run(async () =>
    {
        var reward = await Request<EventReward>($"reader/events/{item.Id}/join", "POST");
        await Reload();
        Show(reward is { Xp: > 0 }
            ? $"Participarea ta a fost confirmată. +{reward.Xp} XP · Insignă: {reward.Badge}"
            : "Participarea ta a fost confirmată.");
    });

    private sealed record ReaderExtras(List<SuggestionView> Suggestions, List<RecommendationView> Recommendations, List<EventView> Events);
    private sealed record RecommendationView(int Id, int BookId, string Title, string Username, string Recipient, bool Incoming, bool Accepted, bool Completed);
    private sealed record EventView(int Id, string Title, string Description, DateOnly Day, int Capacity, int Occupied, bool Joined, int Xp, string Badge);
    private sealed record EventReward(int Xp, string? Badge, int? Level);
    private sealed class SuggestionView
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public int Pages { get; set; }
        public string Username { get; set; } = "";
        public bool Approved { get; set; }
        public bool BadgeAwarded { get; set; }
        public int XpAwarded { get; set; }
        public int? GenreId { get; set; }
        public int ComplexityId { get; set; }
    }
}
