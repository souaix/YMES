using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Identity;
using YMes.Api.Data;
using YMes.Api.Endpoints;
using YMes.Api.Security;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
builder.Logging.ClearProviders();
builder.Configuration["YMES_ENVIRONMENT"] = "isolated";
builder.WebHost.UseUrls("http://127.0.0.1:0");
builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
builder.Services.Configure<PasswordHasherOptions>(x => x.IterationCount = 220_000);
builder.Services.AddSingleton<IPasswordHasher<AuthAccount>, PasswordHasher<AuthAccount>>();
builder.Services.AddSingleton(sp =>
{
    var hasher = sp.GetRequiredService<IPasswordHasher<AuthAccount>>();
    var account = new AuthAccount("qa-user", "QA User", "", true, false, 0, null);
    return new AuthRepository(account with { PasswordHash = hasher.HashPassword(account, "1234") });
});
builder.Services.AddSingleton(sp => new DummyPasswordHash(
    sp.GetRequiredService<IPasswordHasher<AuthAccount>>().HashPassword(DummyPasswordHash.Account, "synthetic-dummy")));
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(5), QueueLimit = 0 }));
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "ymes-auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Path = "/";
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.Events.OnRedirectToLogin = context => { context.Response.StatusCode = 401; return Task.CompletedTask; };
    options.Events.OnRedirectToAccessDenied = context => { context.Response.StatusCode = 403; return Task.CompletedTask; };
});
builder.Services.AddAuthorization();
var app = builder.Build();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapAuthEndpoints();
if (args.Contains("--serve-qa"))
{
    app.MapGet("/qa", () => Results.Content("""
        <!doctype html><html lang="zh-Hant"><meta charset="utf-8"><title>登入 HTTP 合成測試</title>
        <main><h1>登入 HTTP 合成測試</h1><p>真登入端點與 Cookie；合成帳號和記憶體替身，沒有資料庫。</p>
        <button id="bad">錯誤密碼</button> <button id="good">合成帳號登入</button>
        <button id="me">讀取登入狀態</button> <button id="out">登出</button>
        <pre id="result" aria-live="polite">尚未操作</pre></main>
        <script>
        async function run(path, method, body) {
          const options={method,credentials:'same-origin'};
          if(body){options.headers={'Content-Type':'application/json'}; options.body=JSON.stringify(body)}
          try { const response=await fetch(path,options); const text=await response.text();
            document.getElementById('result').textContent='HTTP '+response.status+' '+text; }
          catch {document.getElementById('result').textContent='測試站無法連線'}
        }
        document.getElementById('bad').onclick=()=>run('/auth/login','POST',{username:'qa-user',password:'wrong'});
        document.getElementById('good').onclick=()=>run('/auth/login','POST',{username:'qa-user',password:'1234'});
        document.getElementById('me').onclick=()=>run('/auth/me','GET');
        document.getElementById('out').onclick=()=>run('/auth/logout','POST');
        </script></html>
        """, "text/html; charset=utf-8"));
}
await app.StartAsync();
if (args.Contains("--serve-qa"))
{
    var qaAddress = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    Console.WriteLine($"Synthetic auth QA: {qaAddress}/qa");
    try { await app.WaitForShutdownAsync(); }
    finally { await app.DisposeAsync(); }
    return;
}
try
{
    var address = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    using var handler = new HttpClientHandler { CookieContainer = new CookieContainer(), AllowAutoRedirect = false };
    using var client = new HttpClient(handler) { BaseAddress = address, Timeout = TimeSpan.FromSeconds(15) };
    var repository = app.Services.GetRequiredService<AuthRepository>();
    var checks = 0;
    void Check(bool condition, string name) { if (!condition) throw new Exception(name); checks++; }
    async Task<HttpResponseMessage> Login(string name, string password) =>
        await client.PostAsJsonAsync("/auth/login", new { username = name, password });
    void CheckEvents(string[] expected, string name)
    { Check(repository.Events.SequenceEqual(expected), name); repository.Events.Clear(); }

    Check((await client.GetAsync("/auth/me")).StatusCode == HttpStatusCode.Unauthorized, "anonymous me denied");
    Check((await Login("", "1234")).StatusCode == HttpStatusCode.BadRequest, "blank user denied");
    CheckEvents([], "invalid input avoids repository");
    Check((await Login("qa-user", "bad")).StatusCode == HttpStatusCode.Unauthorized, "wrong password denied");
    CheckEvents(["find", "audit-failure", "failure"], "wrong password audit and failure state");
    Check((await Login("missing", "1234")).StatusCode == HttpStatusCode.Unauthorized, "unknown user denied");
    CheckEvents(["find", "audit-failure"], "unknown user audited without state update");
    var active = repository.Account;
    repository.Account = active with { IsActive = false };
    Check((await Login("qa-user", "1234")).StatusCode == HttpStatusCode.Unauthorized, "inactive denied");
    CheckEvents(["find", "audit-failure", "failure"], "inactive account follows current failure path");
    repository.Account = active with { LockedUntilUtc = DateTime.UtcNow.AddMinutes(5) };
    Check((await Login("qa-user", "1234")).StatusCode == HttpStatusCode.Unauthorized, "locked denied");
    CheckEvents(["find", "audit-failure"], "locked account avoids extra failure update");
    repository.Account = active;
    var success = await Login(" QA-USER ", "1234");
    Check(success.StatusCode == HttpStatusCode.OK, "four-character valid password login");
    CheckEvents(["find", "audit-success", "success"], "success audit and state before cookie");
    var cookie = handler.CookieContainer.GetCookies(address)["ymes-auth"];
    Check(cookie is { HttpOnly: true, Path: "/" }, "cookie exists and httponly");
    var me = await client.GetAsync("/auth/me");
    Check(me.StatusCode == HttpStatusCode.OK, "authenticated me");
    var principal = await me.Content.ReadFromJsonAsync<JsonElement>();
    Check(principal.GetProperty("userNo").GetString() == "qa-user", "claims use normalized user");
    Check((await client.PostAsync("/auth/logout", null)).StatusCode == HttpStatusCode.NoContent, "logout succeeds");
    Check((await client.GetAsync("/auth/me")).StatusCode == HttpStatusCode.Unauthorized, "me denied after logout");
    repository.FailAudit = true;
    var auditFailure = await Login("qa-user", "1234");
    Check(auditFailure.StatusCode == HttpStatusCode.InternalServerError, "audit failure fails login");
    CheckEvents(["find", "audit-success"], "audit failure stops state write");
    Check((await client.GetAsync("/auth/me")).StatusCode == HttpStatusCode.Unauthorized, "audit failure issues no cookie");
    Console.WriteLine($"PASS {checks} source-linked auth HTTP/cookie assertions; in-memory fake, no database");
}
finally { await app.StopAsync(); await app.DisposeAsync(); }
