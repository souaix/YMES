using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using MES.Api.Controllers;
using MES.Api.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

// Source-linked MVC and an in-memory sentinel; this project cannot connect to a database.
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 53631));
var spy = new PostgresEquipmentVendorRepository();
builder.Services.AddSingleton(spy);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddControllers().AddApplicationPart(typeof(EquipmentVendorsController).Assembly);
var app = builder.Build();
app.UseAuthentication(); app.UseAuthorization(); app.MapControllers().RequireAuthorization();
app.MapGet("/", () => Results.Content("""
<!doctype html><meta charset="utf-8"><title>設備供應商隔離測試</title>
<h1>設備供應商合成測試</h1><p>本機假資料，沒有資料庫連線。</p>
<button onclick="run()">檢查身分與讀取</button><pre id="output"></pre>
<script>async function run(){const p='/api/equipment/vendors';const x=[];for(const a of ['missing','blank','valid']){const r=await fetch(p,{method:'POST',headers:{'Content-Type':'application/json','X-QA-Actor':a},body:JSON.stringify({vendorNo:'QA',vendorName:'Synthetic'})});x.push(a+' POST: '+r.status)}const r=await fetch(p,{headers:{'X-QA-Actor':'valid'}});x.push('valid GET: '+r.status);document.querySelector('#output').textContent=x.join('\n')}</script>
""", "text/html; charset=utf-8"));
await app.StartAsync();
try
{
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = new Uri("http://127.0.0.1:53631") };
    var vendor = new { vendorNo = "QA", vendorName = "Synthetic vendor", dataStamp = 1 };
    var contact = new { vendorNo = "QA", contactorName = "QA-CONTACT", dataStamp = 1 };
    var writes = new (HttpMethod method, string path, object? body, bool hasActor)[] {
        (HttpMethod.Post, "/api/equipment/vendors", vendor, true),
        (HttpMethod.Put, "/api/equipment/vendors/QA", vendor, true),
        (HttpMethod.Post, "/api/equipment/vendors/QA/approve?dataStamp=1", null, true),
        (HttpMethod.Delete, "/api/equipment/vendors/QA?issueState=0&dataStamp=1", null, false),
        (HttpMethod.Post, "/api/equipment/vendors/QA/contactors", contact, true),
        (HttpMethod.Put, "/api/equipment/vendors/QA/contactors/QA-CONTACT", contact, true),
        (HttpMethod.Delete, "/api/equipment/vendors/QA/contactors/QA-CONTACT?dataStamp=1", null, false),
    };
    int checks = 0;
    void Check(bool ok, string label) { if (!ok) throw new Exception(label); Console.WriteLine("PASS " + label); checks++; }
    async Task<HttpStatusCode> Send(HttpMethod method, string path, object? body, string? principal)
    {
        using var message = new HttpRequestMessage(method, path);
        if (body is not null) message.Content = JsonContent.Create(body);
        if (principal is not null) message.Headers.Add("X-QA-Actor", principal);
        using var response = await client.SendAsync(message);
        return response.StatusCode;
    }
    foreach (var principal in new string?[] { null, "missing", "blank" })
        foreach (var (method, path, body, _) in writes)
        {
            var before = spy.Mutations;
            var status = await Send(method, path, body, principal);
            Check(status == HttpStatusCode.Unauthorized && spy.Mutations == before, $"{principal ?? "anonymous"} {method} {path} rejects before repository");
        }
    foreach (var path in new[] { "/api/equipment/vendors", "/api/equipment/vendors/QA", "/api/equipment/vendors/QA/contactors" })
        Check(await Send(HttpMethod.Get, path, null, "missing") == HttpStatusCode.OK, "GET remains accessible to authenticated principal " + path);
    foreach (var (method, path, body, hasActor) in writes)
    {
        var before = spy.Mutations;
        var status = await Send(method, path, body, "valid");
        Check((status == HttpStatusCode.OK || status == HttpStatusCode.NoContent) && spy.Mutations == before + 1 && (!hasActor || spy.LastActor == "ymes"), $"valid Demo-style actor {method} {path}");
    }
    Console.WriteLine($"PASS {checks} synthetic HTTP checks; no real DB/cookie/function ACL");
    if (args.Contains("--serve")) await app.WaitForShutdownAsync();
}
finally { await app.StopAsync(); await app.DisposeAsync(); }

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string mode = Request.Headers["X-QA-Actor"].ToString();
        if (mode.Length == 0) return Task.FromResult(AuthenticateResult.NoResult());
        Claim[] claims = mode switch {
            "valid" => [new(ClaimTypes.NameIdentifier, "ymes"), new(ClaimTypes.Name, "Display name")],
            "blank" => [new(ClaimTypes.NameIdentifier, "   ")],
            _ => [new(ClaimTypes.Name, "Display-only")],
        };
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name)), Scheme.Name)));
    }
}
