using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using realm_of_pages;
using realm_of_pages.Components;

var resetDemo = args.Contains("--reset-demo");
var builder = WebApplication.CreateBuilder(args.Where(x => x != "--reset-demo").ToArray());
var demoEnabled = builder.Environment.IsDevelopment() && builder.Configuration.GetValue<bool>("Demo:Enabled");
var connection = (demoEnabled ? builder.Configuration.GetConnectionString("Demo") : null)
    ?? builder.Configuration.GetConnectionString("Realm")
    ?? throw new InvalidOperationException("Configurează ConnectionStrings:Realm pentru o bază PostgreSQL dedicată aplicației.");

builder.Services.AddDbContext<RealmDb>(options => options.UseNpgsql(connection));
builder.Services.AddSingleton<ReadingCalendar>();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddAuthentication("Cookies").AddCookie(options =>
{
    options.Cookie.Name = "RealmOfPages.Session";
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Events.OnValidatePrincipal = async context =>
    {
        var db = context.HttpContext.RequestServices.GetRequiredService<RealmDb>();
        var id = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        var account = int.TryParse(id, out var key)
            ? await db.Accounts.AsNoTracking().SingleOrDefaultAsync(a => a.Id == key)
            : null;
        if (account is null || account.Blocked)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync();
        }
        else if (context.Principal?.FindFirstValue(ClaimTypes.Role) != account.Role)
        {
            context.ReplacePrincipal(RealmApi.Principal(account));
            context.ShouldRenew = true;
        }
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();
var calendar = app.Services.GetRequiredService<ReadingCalendar>();
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RealmDb>();
    if (resetDemo && (!demoEnabled
        || (int)calendar.Today.DayOfWeek is < 3 or > 5))
        throw new InvalidOperationException("Resetarea necesită Development, Demo:Enabled și o dată Demo:Date de miercuri, joi sau vineri.");

    await DemoData.InitializeAsync(db, app.Configuration);
    if (resetDemo)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        await DemoData.ResetAsync(db, calendar);
        await transaction.CommitAsync();
        Console.WriteLine("Conturile demo au fost resetate.");
        return;
    }
}

app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.Headers.CacheControl = "no-store";
        if (!HttpMethods.IsGet(context.Request.Method) && context.Request.Headers["X-Realm-Request"] != "1")
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }
    }
    await next();
});
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRealmApi();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
