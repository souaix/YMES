using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;
using YMes.Api.Quality;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
// Constructor dependency only; the synthetic repository never opens a connection.
builder.Services.AddSingleton(NpgsqlDataSource.Create("Host=127.0.0.1;Port=1;Database=synthetic;Username=synthetic;Timeout=1"));
builder.Services.AddAuthentication("Synthetic").AddScheme<AuthenticationSchemeOptions, SyntheticAuth>("Synthetic", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddControllers();
var app = builder.Build();
app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
await app.StartAsync();
try
{
    var address = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (!IPAddress.TryParse(address.Host, out var ip) || !IPAddress.IsLoopback(ip)) throw new Exception("Not loopback");
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = address, Timeout = TimeSpan.FromSeconds(10) };
    const string route = "/api/qc/chart-data-import/import";
    var body = new { rows = new[] { new { QCItemNo = "QA-1" } } };
    int count = 0;
    void Check(bool ok, string name) { if (!ok) throw new Exception("FAIL " + name); count++; Console.WriteLine("PASS " + name); }
    using (var anon = await client.PostAsJsonAsync(route, body))
        Check(anon.StatusCode == HttpStatusCode.Unauthorized && Qc302Repository.Writes == 0, "anonymous import rejected before repository");
    client.DefaultRequestHeaders.Add("X-Synthetic-Auth", "yes");
    foreach (var path in new[] { route, route, "/API/QC/CHART-DATA-IMPORT/IMPORT/" })
    {
        using var response = await client.PostAsJsonAsync(path, body);
        var content = await response.Content.ReadAsStringAsync();
        Check(response.StatusCode == HttpStatusCode.ServiceUnavailable && content.Contains("匯入寫入目前暫停") && content.Contains("先確認資料實際結果"), "import is paused with reconciliation message");
        Check(Qc302Repository.Writes == 0 && Qc302Repository.Previews == 0, "import did not enter repository");
    }
    using (var invalid = await client.PostAsync(route, new StringContent("{", Encoding.UTF8, "application/json")))
        Check(invalid.StatusCode == HttpStatusCode.BadRequest && Qc302Repository.Writes == 0, "malformed JSON is rejected without writing");
    using (var wrong = await client.PostAsync(route, new StringContent("test", Encoding.UTF8, "text/plain")))
        Check(wrong.StatusCode == HttpStatusCode.UnsupportedMediaType && Qc302Repository.Writes == 0, "unsupported content is rejected without writing");
    using (var form = new MultipartFormDataContent())
    {
        form.Add(new ByteArrayContent([1]), "file", "synthetic.xlsx");
        using var preview = await client.PostAsync("/api/qc/chart-data-import/preview", form);
        Check(preview.StatusCode == HttpStatusCode.OK && Qc302Repository.Previews == 1 && (await preview.Content.ReadAsStringAsync()).Contains("synthetic.xlsx"), "preview still reaches parser path");
    }
    using (var template = await client.GetAsync("/api/qc/chart-data-import/template"))
        Check(template.StatusCode == HttpStatusCode.ServiceUnavailable && (await template.Content.ReadAsStringAsync()).Contains("官方範本尚未移轉"), "template preserves existing response");
    Check(Qc302Repository.Writes == 0, "no write call across all requests");
    Console.WriteLine($"PASS {count} real MVC / in-memory repository spy checks");
}
finally { await app.StopAsync(); await app.DisposeAsync(); }

sealed class SyntheticAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() => Task.FromResult(
        Request.Headers["X-Synthetic-Auth"] == "yes"
            ? AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "QA-A")], Scheme.Name)), Scheme.Name))
            : AuthenticateResult.NoResult());
}
