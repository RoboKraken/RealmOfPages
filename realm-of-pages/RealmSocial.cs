using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace realm_of_pages;

public static partial class RealmApi
{
    private static void MapSocialFeatures(RouteGroupBuilder reader)
    {
        reader.MapGet("/social", async (ClaimsPrincipal user, RealmDb db) =>
        {
            var id = AccountId(user);
            var contacts = await db.Friendships.Where(f => f.FirstId == id || f.SecondId == id)
                .Select(f => new { OtherId = f.FirstId == id ? f.SecondId : f.FirstId, f.Accepted, Incoming = f.RequestedBy != id })
                .ToListAsync();
            var contactIds = contacts.Select(x => x.OtherId).ToArray();
            var accounts = await db.Accounts.Where(a => contactIds.Contains(a.Id) && !a.Blocked && a.Role == Roles.Reader)
                .Select(a => new { a.Id, a.Username, a.TotalXp }).ToDictionaryAsync(a => a.Id);
            var currentBooks = await db.Readings.Where(r => contactIds.Contains(r.AccountId) && r.Pages > 0 && r.FinishedOn == null)
                .OrderByDescending(r => r.StartedOn).Select(r => new { r.AccountId, r.Book.Title }).ToListAsync();

            return Results.Ok(new
            {
                friends = contacts.Where(c => accounts.ContainsKey(c.OtherId)).Select(c => new
                {
                    id = c.OtherId, accounts[c.OtherId].Username, c.Accepted, c.Incoming,
                    level = c.Accepted ? Progression.At(accounts[c.OtherId].TotalXp).Level : (int?)null,
                    reading = c.Accepted ? currentBooks.FirstOrDefault(r => r.AccountId == c.OtherId)?.Title : null
                }),
                received = await db.ReviewLikes.Where(x => x.Review.AccountId == id && x.Review.Status == "Approved" && !x.Account.Blocked)
                    .OrderByDescending(x => x.CreatedAt).Take(20)
                    .Select(x => new { x.Account.Username, x.Review.Book.Title, x.CreatedAt }).ToListAsync(),
                groups = await db.Groups.OrderBy(x => x.Name).Select(x => new
                {
                    x.Id, x.Name, x.Description, Genre = x.Genre == null ? null : x.Genre.Name,
                    joined = db.GroupMembers.Any(m => m.GroupId == x.Id && m.AccountId == id),
                    members = db.GroupMembers.Count(m => m.GroupId == x.Id && !m.Account.Blocked)
                }).ToListAsync(),
                genres = await db.Genres.OrderBy(x => x.Name).ToListAsync()
            });
        });

        reader.MapPut("/likes/{reviewId:int}", (int reviewId, Toggle input, ClaimsPrincipal user, RealmDb db) => WriteAsync(db, async () =>
        {
            var id = AccountId(user);
            var review = await db.Reviews.Include(x => x.Account).SingleOrDefaultAsync(x => x.Id == reviewId);
            if (review is null || review.Status != "Approved" || review.Account.Blocked)
                return Results.NotFound();
            if (review.AccountId == id)
                return Bad("Poți aprecia recenziile altor cititori.");
            var like = await db.ReviewLikes.FindAsync(reviewId, id);
            if (input.Enabled && like is null)
                db.ReviewLikes.Add(new ReviewLike { ReviewId = reviewId, AccountId = id, CreatedAt = DateTimeOffset.UtcNow });
            if (!input.Enabled && like is not null)
                db.ReviewLikes.Remove(like);
            return Results.Ok();
        }));

        reader.MapPost("/friends", (FriendInput input, ClaimsPrincipal user, RealmDb db) => WriteAsync(db, async () =>
        {
            var id = AccountId(user);
            var name = input.Username?.Trim().ToLowerInvariant();
            var account = await db.Accounts.SingleOrDefaultAsync(a => a.Username == name && !a.Blocked && a.Role == Roles.Reader);
            if (account is null || account.Id == id)
                return Bad("Introdu numele altui cititor activ.");
            var (first, second) = OrderedPair(id, account.Id);
            var friend = await db.Friendships.FindAsync(first, second);
            if (friend is null)
                db.Friendships.Add(new Friendship { FirstId = first, SecondId = second, RequestedBy = id });
            else if (friend.RequestedBy != id)
                friend.Accepted = true;
            return Results.Ok();
        }));

        reader.MapPut("/friends/{other:int}", (int other, Toggle input, ClaimsPrincipal user, RealmDb db) => WriteAsync(db, async () =>
        {
            var id = AccountId(user);
            var (first, second) = OrderedPair(id, other);
            var friend = await db.Friendships.FindAsync(first, second);
            if (friend is null)
                return Results.NotFound();
            if (!input.Enabled)
                db.Friendships.Remove(friend);
            else if (friend.RequestedBy != id)
                friend.Accepted = true;
            else
                return Bad("Celălalt cititor trebuie să accepte cererea.");
            return Results.Ok();
        }));

        reader.MapPost("/groups", (GroupInput input, ClaimsPrincipal user, RealmDb db) => WriteAsync(db, async () =>
        {
            var name = input.Name?.Trim();
            var description = input.Description?.Trim();
            if (name is null || name.Length is < 3 or > 100 || description is null || description.Length is < 5 or > 2000)
                return Bad("Verifică numele și descrierea grupului.");
            if (input.GenreId is int genre && !await db.Genres.AnyAsync(x => x.Id == genre))
                return Bad("Genul nu există.");
            db.GroupMembers.Add(new GroupMember
            {
                AccountId = AccountId(user),
                Group = new ReadingGroup { Name = name, Description = description, GenreId = input.GenreId }
            });
            return Results.Ok();
        }));

        reader.MapPut("/groups/{groupId:int}/membership", (int groupId, Toggle input, ClaimsPrincipal user, RealmDb db) =>
            WriteAsync(db, async () =>
            {
                var id = AccountId(user);
                if (!await db.Groups.AnyAsync(x => x.Id == groupId))
                    return Results.NotFound();
                var member = await db.GroupMembers.FindAsync(groupId, id);
                if (input.Enabled && member is null)
                    db.GroupMembers.Add(new GroupMember { GroupId = groupId, AccountId = id });
                if (!input.Enabled && member is not null)
                    db.GroupMembers.Remove(member);
                return Results.Ok();
            }));

        reader.MapGet("/groups/{groupId:int}/posts", async (int groupId, ClaimsPrincipal user, RealmDb db) =>
        {
            if (!await db.GroupMembers.AnyAsync(x => x.GroupId == groupId && x.AccountId == AccountId(user)))
                return Results.NotFound();
            return Results.Ok(await db.GroupPosts.Where(x => x.GroupId == groupId && !x.Account.Blocked)
                .OrderByDescending(x => x.Id).Take(50).Select(x => new { x.Account.Username, x.Content, x.CreatedAt }).ToListAsync());
        });

        reader.MapPost("/groups/{groupId:int}/posts", (int groupId, GroupPostInput input, ClaimsPrincipal user, RealmDb db) =>
            WriteAsync(db, async () =>
            {
                var id = AccountId(user);
                if (!await db.GroupMembers.AnyAsync(x => x.GroupId == groupId && x.AccountId == id))
                    return Results.NotFound();
                var content = input.Content?.Trim();
                if (content is null || content.Length is < 1 or > 3000)
                    return Bad("Introdu un mesaj de maximum 3.000 de caractere.");
                db.GroupPosts.Add(new GroupPost { GroupId = groupId, AccountId = id, Content = content, CreatedAt = DateTimeOffset.UtcNow });
                return Results.Ok();
            }));
    }

    private static (int First, int Second) OrderedPair(int a, int b) => (Math.Min(a, b), Math.Max(a, b));
    public sealed record Toggle(bool Enabled);
    public sealed record FriendInput(string? Username);
    public sealed record GroupInput(string? Name, string? Description, int? GenreId);
    public sealed record GroupPostInput(string? Content);
}

public sealed class ReviewLike
{
    public int ReviewId { get; set; }
    public Review Review { get; set; } = null!;
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class Friendship
{
    public int FirstId { get; set; }
    public Account First { get; set; } = null!;
    public int SecondId { get; set; }
    public Account Second { get; set; } = null!;
    public int RequestedBy { get; set; }
    public bool Accepted { get; set; }
}

public sealed class ReadingGroup
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int? GenreId { get; set; }
    public Genre? Genre { get; set; }
}

public sealed class GroupMember
{
    public int GroupId { get; set; }
    public ReadingGroup Group { get; set; } = null!;
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
}

public sealed class GroupPost
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public ReadingGroup Group { get; set; } = null!;
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public string Content { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
}
