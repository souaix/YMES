using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using System.Security.Claims;
using System.Text.Encodings.Web;
using MES.Api.Controllers;
using MES.Api.Data;
using MES.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;

// Synthetic-only authentication and repository: no Npgsql source or DB exists in this host.
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
var repo = DispatchProxy.Create<IMasterDataRepository, Sentinel>();
var spy = (Sentinel)(object)repo;
builder.Services.AddSingleton(repo);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => {});
builder.Services.AddAuthorization();
builder.Services.AddControllers().AddApplicationPart(typeof(MasterDataController).Assembly);
var app = builder.Build();
app.UseAuthentication(); app.UseAuthorization(); app.MapControllers().RequireAuthorization();
if (args.Contains("--serve")) {
app.MapGet("/qa/state", () => Results.Json(new { calls = spy.Calls, actor = spy.LastActor }));
app.MapGet("/", () => Results.Content("""
<!doctype html><meta charset="utf-8"><title>OP104 身分合成測試</title>
<h1>OP104 身分合成測試</h1><p>使用假身分和記憶體替身，不連資料庫。</p>
<button onclick="run()">測試新增及查詢</button><pre id="out"></pre>
<script>async function run(){const out=[];for(const mode of ['missing','blank','name','valid']){const before=await(await fetch('/qa/state')).json();const r=await fetch('/api/operations',{method:'POST',headers:{'Content-Type':'application/json','X-QA-Actor':mode},body:JSON.stringify({operationNo:'QA-OP',operationName:'Synthetic',productionSegmentNo:'QA'})});const after=await(await fetch('/qa/state')).json();out.push(mode+' POST：'+r.status+'，repository 呼叫增量 '+(after.calls-before.calls)+(mode==='valid'?'，actor '+after.actor:''))}const g=await fetch('/api/operations',{headers:{'X-QA-Actor':'missing'}});out.push('missing GET：'+g.status);document.querySelector('#out').textContent=out.join('\n')}</script>
""", "text/html; charset=utf-8"));
}
await app.StartAsync();
try {
    var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = new Uri(address) };
    var requestBody = new { operationNo = "QA-OP", operationName = "Synthetic", productionSegmentNo = "QA" };
    var actions = new (HttpMethod Method, string Path, object? Body)[] {
        (HttpMethod.Post, "/api/operations", requestBody),
        (HttpMethod.Put, "/api/operations/QA-OP", requestBody),
        (HttpMethod.Post, "/api/operations/QA-OP/approve", new { dataStamp = 1 }),
        (HttpMethod.Delete, "/api/operations/QA-OP?issueState=0&dataStamp=1", null)
    };
    var checks = 0; var failures = 0;
    void Check(bool condition, string label) { if (!condition) { failures++; Console.WriteLine("FAIL " + label); return; } checks++; Console.WriteLine("PASS " + label); }
    async Task<HttpStatusCode> Send(HttpMethod method, string path, object? body, string? mode) {
        using var req = new HttpRequestMessage(method, path);
        if (body is not null) req.Content = JsonContent.Create(body);
        if (mode is not null) req.Headers.Add("X-QA-Actor", mode);
        using var response = await client.SendAsync(req); return response.StatusCode;
    }
    foreach (var mode in new string?[] { null, "missing", "blank", "name" })
        foreach (var action in actions) {
            var before = spy.Calls;
            var status = await Send(action.Method, action.Path, action.Body, mode);
            Check(status == HttpStatusCode.Unauthorized && spy.Calls == before, $"{mode ?? "anonymous"} {action.Method} {action.Path} blocked before repository");
        }
    foreach (var action in actions) {
        var before = spy.Calls;
        var status = await Send(action.Method, action.Path, action.Body, "valid");
        Check((status == HttpStatusCode.Created || status == HttpStatusCode.OK || status == HttpStatusCode.NoContent) && spy.Calls == before + 1 && spy.LastActor == "QA-USER", $"valid {action.Method} {action.Path} passes exact actor");
    }
    foreach (var path in new[] { "/api/operations", "/api/operations/QA-OP" }) {
        var before = spy.Calls;
        Check(await Send(HttpMethod.Get, path, null, "missing") == HttpStatusCode.OK && spy.Calls == before + 1, $"authenticated missing ID GET {path} unchanged");
    }
    var material = new { materialNo = "QA", materialType = "QA", materialName = "Synthetic", putInPlace = "QA", unitNo = "QA" };
    var materialBefore = spy.Calls;
    Check(await Send(HttpMethod.Post, "/api/materials", material, "name") == HttpStatusCode.Unauthorized && spy.Calls == materialBefore, "material master rejects display-name-only actor");
    const string deletePath="/api/operations/QA-OP?x=1";
    foreach(var token in new[]{"","&dataStamp=","&dataStamp=%20","&dataStamp=abc","&dataStamp=0&dataStamp=1","&dataStamp=0&DataStamp=0"}) {
        var before=spy.Calls; var status=await Send(HttpMethod.Delete,deletePath+"&issueState=0"+token,null,"valid");
        Check(status==HttpStatusCode.BadRequest && spy.Calls==before,$"stamp {token}: 400/no call (got {(int)status}, delta {spy.Calls-before})");
    }
    foreach(var token in new[]{"","&issueState=","&issueState=%20","&issueState=abc","&issueState=0&issueState=1","&issueState=0&IssueState=0"}) {
        var before=spy.Calls; var status=await Send(HttpMethod.Delete,deletePath+"&dataStamp=0"+token,null,"valid");
        Check(status==HttpStatusCode.BadRequest && spy.Calls==before,$"state {token}: 400/no call (got {(int)status}, delta {spy.Calls-before})");
    }
    foreach(var value in new[]{-1,0,1}) {
        var before=spy.Calls; var status=await Send(HttpMethod.Delete,deletePath+"&issueState="+value+"&dataStamp="+value,null,"valid");
        Check(status==HttpStatusCode.NoContent && spy.Calls==before+1 && spy.LastState==value && spy.LastStamp==value && spy.LastActor=="QA-USER",$"explicit {value} forwarded");
    }
    Console.WriteLine($"{checks} passed, {failures} failed; synthetic auth/repository; no DB"); if(failures!=0) Environment.ExitCode=1;
    if (args.Contains("--serve")) { Console.WriteLine($"QA URL {address}"); await app.WaitForShutdownAsync(); }
} finally { await app.StopAsync(); await app.DisposeAsync(); }

public class Sentinel : DispatchProxy {
    public int Calls { get; private set; }
    public string? LastActor { get; private set; }
    public int LastState { get; private set; }
    public int LastStamp { get; private set; }
    protected override object? Invoke(MethodInfo? method, object?[]? args) {
        Calls++; args ??= [];
        if (method!.Name == "DeleteOperation") { LastState=(int)args[1]!; LastStamp=(int)args[2]!; }
        if (method!.Name is "CreateOperation" or "UpdateOperation" or "ApproveOperation" or "DeleteOperation" or "CreateMaterial") LastActor = args[^1] as string;
        return method.Name switch {
            "ListOperations" => Array.Empty<OperationDto>(),
            "GetOperation" or "CreateOperation" or "UpdateOperation" or "ApproveOperation" => new OperationDto { OperationNo = "QA-OP", OperationName = "Synthetic", OperationType = "QA", ProductionSegmentNo = "QA" },
            "DeleteOperation" => null,
            "CreateMaterial" => new MaterialDto { MaterialNo = "QA", MaterialName = "Synthetic", MaterialType = "QA", UnitNo = "QA" },
            _ => throw new InvalidOperationException("Unexpected synthetic repository call")
        };
    }
}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder) {
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() {
        var mode = Request.Headers["X-QA-Actor"].ToString();
        if (mode.Length == 0) return Task.FromResult(AuthenticateResult.NoResult());
        Claim[] claims = mode switch {
            "valid" => [new(ClaimTypes.NameIdentifier, "QA-USER"), new(ClaimTypes.Name, "Display-only")],
            "blank" => [new(ClaimTypes.NameIdentifier, "   "), new(ClaimTypes.Name, "Display-only")],
            "name" => [new(ClaimTypes.Name, "Display-only")],
            _ => []
        };
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name)), Scheme.Name)));
    }
}
