using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Ur101AuthState;

// Uses the actual ASP.NET Core cookie handler with in-memory contexts and an ephemeral key.
// No network, database, real account, passwords, hashes, cookie bytes, or claims are printed.
var state = new SyntheticState { IssueState = 2 };
using var baseline = CreateServices(state, revalidate: false);
using var candidate = CreateServices(state, revalidate: true);
var assertions = 0;
void Check(bool condition, string message)
{
    assertions++;
    if (!condition) throw new InvalidOperationException(message);
}

foreach (var sample in new (int? State, bool Expected)[] { (-1, false), (0, false), (1, false), (2, true), (3, false), (null, false) })
    Check(CandidatePolicy.IsActive(sample.State) == sample.Expected, "state mapping failed");

var baselineCookie = await SignInAsync(baseline);
Check(await IsAuthenticatedAsync(baseline, baselineCookie), "baseline cookie should authenticate initially");
state.IssueState = -1;
Check(await IsAuthenticatedAsync(baseline, baselineCookie), "baseline cookie unexpectedly revalidated state");

state.IssueState = 2;
var candidateCookie = await SignInAsync(candidate);
Check(await IsAuthenticatedAsync(candidate, candidateCookie), "candidate active cookie should authenticate");
foreach (var inactive in new int?[] { -1, 0, 1, null, 3 })
{
    state.IssueState = inactive;
    Check(!await IsAuthenticatedAsync(candidate, candidateCookie), "candidate accepted inactive/deleted state");
}
state.IssueState = 2;
Check(await IsAuthenticatedAsync(candidate, candidateCookie), "candidate old cookie should work again after reactivation absent session versioning");
await SignOutAsync(candidate, candidateCookie);
Check(await IsAuthenticatedAsync(candidate, candidateCookie), "cookie replay after client sign-out needs server-side revocation");
state.FailRead = true;
Check(!await IsAuthenticatedAsync(candidate, candidateCookie), "candidate should fail closed when lookup fails");
state.FailRead = false;
Check(await IsAuthenticatedAsync(candidate, candidateCookie), "candidate active cookie should authenticate when lookup recovers");

Console.WriteLine($"PASS: {assertions} synthetic assertions; no credentials or tokens emitted.");

static ServiceProvider CreateServices(SyntheticState state, bool revalidate)
{
    var services = new ServiceCollection();
    services.AddLogging(builder => builder.SetMinimumLevel(LogLevel.None));
    services.AddSingleton<IDataProtectionProvider>(new EphemeralDataProtectionProvider());
    services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
    {
        options.Cookie.Name = "isolated-test-cookie";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        if (revalidate)
        {
            options.Events.OnValidatePrincipal = context =>
            {
                // A real implementation must use exact identity and a scoped, bounded lookup.
                if (state.FailRead || !CandidatePolicy.IsActive(state.IssueState)) context.RejectPrincipal();
                return Task.CompletedTask;
            };
        }
    });
    return services.BuildServiceProvider();
}

static DefaultHttpContext Context(IServiceProvider provider, string? cookie = null)
{
    var context = new DefaultHttpContext { RequestServices = provider };
    context.Request.Scheme = "http";
    context.Request.Host = new HostString("localhost");
    context.Response.Body = new MemoryStream();
    if (cookie is not null) context.Request.Headers.Cookie = cookie;
    return context;
}

static async Task<string> SignInAsync(IServiceProvider provider)
{
    using var scope = provider.CreateScope();
    var context = Context(scope.ServiceProvider);
    var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "SYNTHETIC") }, CookieAuthenticationDefaults.AuthenticationScheme);
    await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), new AuthenticationProperties { AllowRefresh = true, IsPersistent = false });
    return context.Response.Headers.SetCookie.ToString().Split(';', 2)[0];
}

static async Task<bool> IsAuthenticatedAsync(IServiceProvider provider, string cookie)
{
    using var scope = provider.CreateScope();
    var result = await Context(scope.ServiceProvider, cookie).AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return result.Succeeded;
}

static async Task SignOutAsync(IServiceProvider provider, string cookie)
{
    using var scope = provider.CreateScope();
    await Context(scope.ServiceProvider, cookie).SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
}

sealed class SyntheticState
{
    public int? IssueState { get; set; }
    public bool FailRead { get; set; }
}
