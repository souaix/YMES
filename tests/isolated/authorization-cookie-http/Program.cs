using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using YMes.Api.Equipment;

var missing = await TestHost.StartAsync(registerGate: false);
var available = await TestHost.StartAsync(registerGate: true);
try
{
    var checks = 0;
    void Check(bool value, string name) { if (!value) throw new Exception(name); checks++; }
    const string path = "/api/equipment/carrier-categories?issueState=2&actor=mallory&scope=all";

    using var missingClient = missing.Client();
    Check((await missingClient.PostAsync("/qa/login/alice", null)).StatusCode == HttpStatusCode.NoContent, "missing gate login");
    Check((await missingClient.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && missing.Store.Calls == 0, "unregistered gate fails closed");

    using var anonymous = available.Client();
    Check((await anonymous.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && available.Store.Calls == 0, "anonymous no store");
    using var missingId = available.Client();
    Check((await missingId.PostAsync("/qa/login/no-id", null)).StatusCode == HttpStatusCode.NoContent, "missing-id test cookie issued");
    Check((await missingId.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && available.Store.Calls == 0, "signed cookie without actor fails closed");
    var aliceCookies = new CookieContainer();
    using var alice = available.Client(aliceCookies);
    using var bob = available.Client();
    Check((await alice.PostAsync("/qa/login/alice", null)).StatusCode == HttpStatusCode.NoContent, "alice cookie issued");
    Check((await bob.PostAsync("/qa/login/bob", null)).StatusCode == HttpStatusCode.NoContent, "bob cookie issued");
    var cookie = aliceCookies.GetCookies(available.Address)["qa-auth"] ?? throw new Exception("missing synthetic cookie");
    var tampered = (cookie.Value[0] == 'A' ? 'B' : 'A') + cookie.Value[1..];
    using var forgedCookie = available.ManualClient();
    forgedCookie.DefaultRequestHeaders.TryAddWithoutValidation("Cookie", "qa-auth=" + tampered);
    Check((await forgedCookie.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && available.Store.Calls == 0, "modified cookie rejected");
    var gate = available.Gate ?? throw new Exception("missing test gate");
    alice.DefaultRequestHeaders.Add("X-QA-Actor", "bob");
    alice.DefaultRequestHeaders.Add("X-QA-Scope", "all");
    bob.DefaultRequestHeaders.Add("X-QA-Actor", "alice");
    bob.DefaultRequestHeaders.Add("X-QA-Scope", "all");
    Check((await bob.GetAsync(path)).StatusCode == HttpStatusCode.Forbidden && gate.LastActor == "qa-bob" && available.Store.Calls == 0, "bob denied, forged header ignored");
    Check((await alice.GetAsync(path)).StatusCode == HttpStatusCode.OK && gate.LastActor == "qa-alice" && available.Store.Calls == 1, "alice full grant derives cookie actor");

    gate.Mode = GateMode.Scoped;
    Check((await alice.GetAsync(path)).StatusCode == HttpStatusCode.Forbidden && available.Store.Calls == 1, "scoped cannot use full-only store");
    gate.Mode = GateMode.Throw;
    var failed = await alice.GetAsync(path);
    Check(failed.StatusCode == HttpStatusCode.ServiceUnavailable && available.Store.Calls == 1 && !(await failed.Content.ReadAsStringAsync()).Contains("qa-secret"), "gate exception closed and sanitized");

    gate.Mode = GateMode.Wait;
    using var cts = new CancellationTokenSource();
    var request = alice.GetAsync(path, cts.Token);
    await gate.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));
    cts.Cancel();
    var cancelled = false;
    try { await request; } catch (OperationCanceledException) { cancelled = true; }
    await gate.Cancelled.Task.WaitAsync(TimeSpan.FromSeconds(5));
    Check(cancelled && available.Store.Calls == 1, "cancel during gate aborts before store");

    gate.Mode = GateMode.ByActor;
    Check((await bob.GetAsync(path)).StatusCode == HttpStatusCode.Forbidden && gate.LastActor == "qa-bob" && available.Store.Calls == 1, "separate cookie identity remains denied");
    Console.WriteLine($"PASS {checks} real-cookie loopback assertions; fake full-only gate/store, no database");
}
finally { await available.DisposeAsync(); await missing.DisposeAsync(); }

enum GateMode { ByActor, Scoped, Throw, Wait }
sealed class FullOnlyFakeGate : ICarrierCategoryReadPermission
{
    public GateMode Mode = GateMode.ByActor;
    public string? LastActor;
    public readonly TaskCompletionSource Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public readonly TaskCompletionSource Cancelled = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public async Task<bool> CanReadAllAsync(string actor, CancellationToken ct)
    {
        LastActor = actor;
        if (Mode == GateMode.Throw) throw new InvalidOperationException("qa-secret");
        if (Mode == GateMode.Wait)
        {
            Started.TrySetResult();
            try { await Task.Delay(Timeout.InfiniteTimeSpan, ct); }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { Cancelled.TrySetResult(); throw; }
        }
        ct.ThrowIfCancellationRequested();
        // Scoped is deliberately denied: the linked store has no row-scope parameter.
        return Mode == GateMode.ByActor && actor == "qa-alice";
    }
}
sealed class FakeStore : ICarrierCategoryReadStore
{
    public int Calls;
    public Task<IReadOnlyList<CarrierCategoryItem>> ListAsync(int state, string? term, CancellationToken ct)
    {
        Interlocked.Increment(ref Calls); ct.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<CarrierCategoryItem>>([new CarrierCategoryItem("QA-CATEGORY", null, state, null, null, null, null, null)]);
    }
}
sealed class TestHost(WebApplication app, Uri address, FakeStore store, FullOnlyFakeGate? gate) : IAsyncDisposable
{
    public FakeStore Store => store;
    public FullOnlyFakeGate? Gate => gate;
    public Uri Address => address;
    public HttpClient Client(CookieContainer? cookies = null) => new(new HttpClientHandler { UseProxy = false, CookieContainer = cookies ?? new CookieContainer(), AllowAutoRedirect = false }) { BaseAddress = address, Timeout = TimeSpan.FromSeconds(10) };
    public HttpClient ManualClient() => new(new HttpClientHandler { UseProxy = false, UseCookies = false, AllowAutoRedirect = false }) { BaseAddress = address, Timeout = TimeSpan.FromSeconds(10) };
    public async ValueTask DisposeAsync() { await app.StopAsync(); await app.DisposeAsync(); }
    public static async Task<TestHost> StartAsync(bool registerGate)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
        builder.Logging.ClearProviders(); builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0));
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options => {
            options.Cookie.Name = "qa-auth"; options.Events.OnRedirectToLogin = c => { c.Response.StatusCode = 401; return Task.CompletedTask; };
            options.Events.OnRedirectToAccessDenied = c => { c.Response.StatusCode = 403; return Task.CompletedTask; };
        });
        builder.Services.AddAuthorization(); builder.Services.AddControllers();
        var store = new FakeStore(); builder.Services.AddSingleton<ICarrierCategoryReadStore>(store);
        FullOnlyFakeGate? gate = null;
        if (registerGate) { gate = new(); builder.Services.AddSingleton<ICarrierCategoryReadPermission>(gate); }
        // No NpgsqlDataSource, real DB connection, production gate or credentials are registered.
        var app = builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
        app.MapPost("/qa/login/{name}", async (string name, HttpContext context) => {
            if (name == "no-id") {
                await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, "qa-no-id")], CookieAuthenticationDefaults.AuthenticationScheme)));
                return Results.NoContent();
            }
            var actor = name switch { "alice" => "qa-alice", "bob" => "qa-bob", _ => null };
            if (actor is null) return Results.NotFound();
            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, actor), new Claim(ClaimTypes.Name, actor)], CookieAuthenticationDefaults.AuthenticationScheme)));
            return Results.NoContent();
        });
        await app.StartAsync();
        var address = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
        if (!IPAddress.TryParse(address.Host, out var ip) || !IPAddress.IsLoopback(ip)) { await app.StopAsync(); await app.DisposeAsync(); throw new Exception("non-loopback host"); }
        return new TestHost(app, address, store, gate);
    }
}
