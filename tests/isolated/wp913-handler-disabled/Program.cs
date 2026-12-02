using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Channels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using YMes.Api.Wip;

// Refuse to report a test result if the checked-in, test-only source changed.
using (var source = typeof(Wp913LotPropertyAdjustController).Assembly.GetManifestResourceStream("wp913-test-controller-source")
       ?? throw new InvalidOperationException("Missing isolated controller snapshot"))
{
    var actual = Convert.ToHexString(SHA256.HashData(source));
    if (!actual.Equals("28F007FCEBC7098DD2E5E17BF382323FE7A5F2F053448D44A08C3EFC1ECE71F2", StringComparison.Ordinal))
        throw new InvalidOperationException("Isolated controller snapshot SHA mismatch; do not run as the reviewed candidate.");
}
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = [], EnvironmentName = "Production", ContentRootPath = AppContext.BaseDirectory
});
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(server => server.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton<Wp913LotPropertyAdjustRepository>();
builder.Services.AddAuthentication("Synthetic").AddScheme<AuthenticationSchemeOptions, SyntheticAuth>("Synthetic", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddControllers();
var app = builder.Build();
// Test-only barrier: verify a real loopback request reached Kestrel, then abort it
// before MVC binds a body. This does not simulate cancellation inside the action.
var cancelEntered = Channel.CreateUnbounded<bool>();
var cancelFinished = Channel.CreateUnbounded<bool>();
app.Use(async (context, next) =>
{
    if (context.Request.Path == "/api/wip/lot-property-adjust/properties" && context.Request.Query["qa_cancel"] == "1")
    {
        cancelEntered.Writer.TryWrite(true);
        try { await Task.Delay(TimeSpan.FromSeconds(5), context.RequestAborted); }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested) { }
        finally { cancelFinished.Writer.TryWrite(context.RequestAborted.IsCancellationRequested); }
        return;
    }
    await next();
});
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
await app.StartAsync();
try
{
    var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    var uri = new Uri(address);
    if (!IPAddress.TryParse(uri.Host, out var ip) || !IPAddress.IsLoopback(ip) || uri.Scheme != "http")
        throw new InvalidOperationException("Test server did not bind exclusively to loopback.");
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = uri, Timeout = TimeSpan.FromSeconds(5) };
    var repo = app.Services.GetRequiredService<Wp913LotPropertyAdjustRepository>();
    var checks = 0;
    void Check(bool condition, string label) { checks++; if (!condition) throw new InvalidOperationException(label); }
    const string root = "/api/wip/lot-property-adjust";
    using (var anonymous = await client.GetAsync(root + "/capabilities"))
        Check(anonymous.StatusCode == HttpStatusCode.Unauthorized && repo.ReadCalls == 0 && repo.WriteCalls == 0, "anonymous denied before repository");
    client.DefaultRequestHeaders.Add("X-Synthetic-Actor", "isolated-test-only");
    using (var capability = await client.GetAsync(root + "/capabilities"))
    {
        using var data = JsonDocument.Parse(await capability.Content.ReadAsStringAsync());
        Check(capability.StatusCode == HttpStatusCode.OK && !data.RootElement.GetProperty("exactSnapshotWrites").GetBoolean()
            && data.RootElement.GetProperty("version").GetInt32() == 3, "capability false version 3");
        Check(capability.Headers.CacheControl?.NoStore == true && repo.ReadCalls == 0 && repo.WriteCalls == 0, "capability no-store and no repository");
    }
    const string body = "{\"kind\":\"lot\",\"lotNo\":\"QA-LOT\",\"componentNo\":null,\"propertyNo\":\"QA-P\",\"propertyValue\":\"value\",\"reason\":\"synthetic\",\"expectedValue\":null,\"version\":\"synthetic\",\"parentVersion\":\"synthetic\"}";
    foreach (var method in new[] { HttpMethod.Post, HttpMethod.Put, HttpMethod.Delete })
    {
        using var request = new HttpRequestMessage(method, root + "/properties") { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        using var response = await client.SendAsync(request);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Check(response.StatusCode == HttpStatusCode.ServiceUnavailable && problem.RootElement.GetProperty("title").GetString() == "生產批屬性寫入尚未開放", method + " returns explicit 503");
        Check(response.Headers.CacheControl?.NoStore == true && repo.ReadCalls == 0 && repo.WriteCalls == 0, method + " no-store and no repository calls");
    }
    foreach (var method in new[] { HttpMethod.Post, HttpMethod.Put, HttpMethod.Delete })
    {
        foreach (var invalidBody in new[] { "null", "{", "", "{\"kind\":[]}" })
        {
            using var request = new HttpRequestMessage(method, root + "/properties") { Content = new StringContent(invalidBody, Encoding.UTF8, "application/json") };
            using var response = await client.SendAsync(request);
            Check(response.StatusCode == HttpStatusCode.BadRequest && repo.WriteCalls == 0, method + " malformed/null body rejected before fake writer");
        }
    }
    var repeated = await Task.WhenAll(Enumerable.Range(0, 72).Select(async i =>
    {
        var method = i % 3 == 0 ? HttpMethod.Post : i % 3 == 1 ? HttpMethod.Put : HttpMethod.Delete;
        using var request = new HttpRequestMessage(method, root + "/properties") { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        using var response = await client.SendAsync(request);
        return response.StatusCode;
    }));
    Check(repeated.All(status => status == HttpStatusCode.ServiceUnavailable) && repo.WriteCalls == 0 && repo.ReadCalls == 0,
        "72 repeated/concurrent valid writes are disabled before repository");

    foreach (var method in new[] { HttpMethod.Post, HttpMethod.Put, HttpMethod.Delete })
    {
        using var abort = new CancellationTokenSource();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        using var request = new HttpRequestMessage(method, root + "/properties?qa_cancel=1") { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        var pending = client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, abort.Token);
        await cancelEntered.Reader.ReadAsync(timeout.Token);
        abort.Cancel();
        var clientCancelled = false;
        try { using var response = await pending; }
        catch (OperationCanceledException) when (abort.IsCancellationRequested) { clientCancelled = true; }
        var serverObservedCancel = await cancelFinished.Reader.ReadAsync(timeout.Token);
        Check(clientCancelled && serverObservedCancel && repo.WriteCalls == 0, method + " abort observed before MVC and no fake writer");
    }
    using (var abort = new CancellationTokenSource())
    {
        abort.Cancel();
        var request = JsonSerializer.Deserialize<Wp913PropertyChange>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        var controller = new Wp913LotPropertyAdjustController(repo, NullLogger<Wp913LotPropertyAdjustController>.Instance)
        { ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { RequestServices = app.Services } } };
        foreach (var action in new Func<Wp913PropertyChange, CancellationToken, Task<IActionResult>>[] { controller.Add, controller.Edit, controller.Delete })
        {
            var result = await action(request, abort.Token);
            Check(result is ObjectResult { StatusCode: 503 } && repo.WriteCalls == 0, "direct action with cancelled token stays disabled");
        }
    }
    using (var lookup = await client.GetAsync(root + "/lot-query?lotNo=QA%2FLOT%3F%25"))
    {
        using var data = JsonDocument.Parse(await lookup.Content.ReadAsStringAsync());
        Check(lookup.StatusCode == HttpStatusCode.OK && data.RootElement.GetProperty("lotNo").GetString() == "QA/LOT?%" && repo.LastLot == "QA/LOT?%", "query string passed exactly to fake source");
        Check(lookup.Headers.CacheControl?.NoStore == true && repo.ReadCalls == 1 && repo.WriteCalls == 0, "read-only fake lookup called once");
    }
    using (var page = await client.GetAsync(root + "/lot-properties-query?lotNo=QA-LOT&page=1&pageSize=2"))
    {
        Check(page.StatusCode == HttpStatusCode.OK && page.Headers.GetValues("X-Page").Single() == "1"
            && page.Headers.GetValues("X-Page-Size").Single() == "2" && page.Headers.GetValues("X-Has-More").Single() == "false", "fake paged lookup and headers");
        Check(repo.ReadCalls == 2 && repo.WriteCalls == 0, "paged read invokes only fake source");
    }
    using (var invalid = await client.GetAsync(root + "/lot-properties-query?lotNo=QA-LOT&page=0"))
        Check(invalid.StatusCode == HttpStatusCode.BadRequest && repo.ReadCalls == 2 && repo.WriteCalls == 0, "invalid page rejected before fake source");
    Console.WriteLine($"PASS {checks} checks: loopback HTTP plus three direct cancelled-token actions; synthetic auth/fake repository; no database.");
}
finally { await app.StopAsync(); await app.DisposeAsync(); }

sealed class SyntheticAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (Request.Headers["X-Synthetic-Actor"] != "isolated-test-only") return Task.FromResult(AuthenticateResult.NoResult());
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "SYNTHETIC")], Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
    }
}
