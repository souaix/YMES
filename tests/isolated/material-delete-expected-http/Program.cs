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

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders(); builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
var repository = DispatchProxy.Create<IMasterDataRepository, Sentinel>(); var spy = (Sentinel)(object)repository;
builder.Services.AddSingleton(repository);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => { });
builder.Services.AddAuthorization(); builder.Services.AddControllers().AddApplicationPart(typeof(MasterDataController).Assembly);
var app = builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers().RequireAuthorization();
await app.StartAsync();
try
{
    var address = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (!IPAddress.TryParse(address.Host, out var ip) || !IPAddress.IsLoopback(ip)) throw new Exception("loopback required");
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = address, Timeout = TimeSpan.FromSeconds(10) };
    var material = new { materialNo = "QA-MAT", materialType = "QA", materialName = "Synthetic", putInPlace = "QA", unitNo = "QA", dataStamp = 0 };
    var actions = new (HttpMethod Method, string Path, object? Body)[] {
        (HttpMethod.Post, "/api/materials", material), (HttpMethod.Put, "/api/materials/QA-MAT", material),
        (HttpMethod.Post, "/api/materials/QA-MAT/approve", new { dataStamp = 1 }),
        (HttpMethod.Delete, "/api/materials/QA-MAT?issueState=0&dataStamp=1", null)
    };
    var passed = 0; var failed = 0;
    void Check(bool condition, string label) { if (condition) { passed++; Console.WriteLine("PASS " + label); } else { failed++; Console.Error.WriteLine("FAIL " + label); } }
    async Task<HttpStatusCode> Send(HttpMethod method, string path, object? body, string? mode)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null) request.Content = JsonContent.Create(body);
        if (mode is not null) request.Headers.Add("X-QA-Actor", mode);
        using var response = await client.SendAsync(request); return response.StatusCode;
    }
    foreach (var mode in new string?[] { null, "missing", "blank", "empty", "name", "duplicate", "duplicate-same", "multiple" })
        foreach (var action in actions)
        {
            var before = spy.Calls; var status = await Send(action.Method, action.Path, action.Body, mode);
            Check(status == HttpStatusCode.Unauthorized && spy.Calls == before, $"{mode ?? "anonymous"} {action.Method} {action.Path}: 401, no repository call (got {(int)status}, delta {spy.Calls - before})");
        }
    foreach (var mode in new[] { "valid", "unauth-first" })
        foreach (var action in actions)
        {
            var before = spy.Calls; var status = await Send(action.Method, action.Path, action.Body, mode);
            Check((status is HttpStatusCode.Created or HttpStatusCode.OK or HttpStatusCode.NoContent) && spy.Calls == before + 1 && spy.LastActor == "QA-USER", $"{mode} {action.Method} uses authenticated UserNo");
        }
    foreach (var path in new[] { "/api/materials", "/api/materials/QA-MAT" })
    {
        var before = spy.Calls;
        Check(await Send(HttpMethod.Get, path, null, "name") == HttpStatusCode.OK && spy.Calls == before + 1, "authenticated Name-only GET unchanged " + path);
    }
    const string fields="\"materialNo\":\"QA-MAT\",\"materialType\":\"QA\",\"materialName\":\"Synthetic\",\"putInPlace\":\"QA\",\"unitNo\":\"QA\"";
    async Task<HttpStatusCode> SendJson(HttpMethod method, string path, string body)
    {
        using var request=new HttpRequestMessage(method,path){Content=new StringContent(body,System.Text.Encoding.UTF8,"application/json")};
        request.Headers.Add("X-QA-Actor","valid");using var response=await client.SendAsync(request);return response.StatusCode;
    }
    foreach(var fragment in new[]{"",",\"dataStamp\":null",",\"dataStamp\":\"\"",",\"dataStamp\":\"abc\"",",\"dataStamp\":2147483648",",\"dataStamp\":0,\"dataStamp\":1",",\"dataStamp\":0,\"DataStamp\":0",",\"dataStamp\":0,\"\\u0064ataStamp\":1",",\"dataStampCount\":1",",\"dataStamp\":0,\"dataStamp\":1,\"dataStampCount\":1"})
    {
        var before=spy.Calls;var status=await SendJson(HttpMethod.Put,"/api/materials/QA-MAT","{"+fields+fragment+"}");
        Check(status==HttpStatusCode.BadRequest && spy.Calls==before,$"PUT stamp {fragment}: 400 no call (got {(int)status}, delta {spy.Calls-before})");
    }
    foreach(var (fragment,expected) in new[]{(",\"dataStamp\":0",0),(",\"dataStamp\":1",1),(",\"dataStamp\":-1",-1),(",\"DataStamp\":\"1\"",1)})
    {
        var before=spy.Calls;var status=await SendJson(HttpMethod.Put,"/api/materials/QA-MAT","{"+fields+fragment+"}");
        Check(status==HttpStatusCode.OK && spy.Calls==before+1 && spy.LastStamp==expected && spy.LastActor=="QA-USER",$"PUT {fragment} forwarded");
    }
    var prior=spy.Calls;
    Check(await SendJson(HttpMethod.Post,"/api/materials","{"+fields+"}")==HttpStatusCode.Created && spy.Calls==prior+1,"POST missing stamp unchanged");
    const string deletePath="/api/materials/QA-MAT?x=1";
    foreach(var token in new[]{"","&dataStamp=","&dataStamp=%20","&dataStamp=abc","&dataStamp=0&dataStamp=1","&dataStamp=0&DataStamp=0"}) {
        var before=spy.Calls; var status=await Send(HttpMethod.Delete,deletePath+"&issueState=0"+token,null,"valid");
        Check(status==HttpStatusCode.BadRequest && spy.Calls==before,$"DELETE stamp {token}: 400/no call (got {(int)status}, delta {spy.Calls-before})");
    }
    foreach(var token in new[]{"","&issueState=","&issueState=%20","&issueState=abc","&issueState=0&issueState=1","&issueState=0&IssueState=0"}) {
        var before=spy.Calls; var status=await Send(HttpMethod.Delete,deletePath+"&dataStamp=0"+token,null,"valid");
        Check(status==HttpStatusCode.BadRequest && spy.Calls==before,$"DELETE state {token}: 400/no call (got {(int)status}, delta {spy.Calls-before})");
    }
    foreach(var value in new[]{-1,0,1}) {
        var before=spy.Calls; var status=await Send(HttpMethod.Delete,deletePath+"&issueState="+value+"&dataStamp="+value,null,"valid");
        Check(status==HttpStatusCode.NoContent && spy.Calls==before+1 && spy.LastState==value && spy.LastStamp==value && spy.LastActor=="QA-USER",$"DELETE explicit {value} forwarded");
    }
    Console.WriteLine($"{passed} passed, {failed} failed; real MVC, synthetic authentication and in-memory repository; no database");
    if (failed != 0) Environment.ExitCode = 1;
}
finally { await app.StopAsync(); await app.DisposeAsync(); }

public class Sentinel : DispatchProxy
{
    public int Calls { get; private set; }
    public string? LastActor { get; private set; }
    public int? LastStamp { get; private set; }
    public int? LastState { get; private set; }
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        Calls++; args ??= [];
        if (method!.Name is "CreateMaterial" or "UpdateMaterial" or "ApproveMaterial" or "DeleteMaterial") LastActor = args[^1] as string;
        if(method.Name == "UpdateMaterial") LastStamp = ((MaterialWriteRequest)args[1]!).DataStamp;
        if(method.Name == "DeleteMaterial") { LastState=(int)args[1]!; LastStamp=(int)args[2]!; }
        return method.Name switch
        {
            "ListMaterials" => Array.Empty<MaterialDto>(),
            "GetMaterial" or "CreateMaterial" or "UpdateMaterial" or "ApproveMaterial" => new MaterialDto { MaterialNo = "QA-MAT", MaterialName = "Synthetic", MaterialType = "QA", UnitNo = "QA" },
            "DeleteMaterial" => null,
            _ => throw new InvalidOperationException("Unexpected repository call")
        };
    }
}

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var mode = Request.Headers["X-QA-Actor"].ToString();
        if (mode.Length == 0) return Task.FromResult(AuthenticateResult.NoResult());
        Claim[] claims = mode switch {
            "valid" or "unauth-first" => [new(ClaimTypes.NameIdentifier, "QA-USER"), new(ClaimTypes.Name, "Display-only")],
            "blank" => [new(ClaimTypes.NameIdentifier, "   "), new(ClaimTypes.Name, "Display-only")],
            "empty" => [new(ClaimTypes.NameIdentifier, ""), new(ClaimTypes.Name, "Display-only")],
            "name" => [new(ClaimTypes.Name, "Display-only")],
            "duplicate" => [new(ClaimTypes.NameIdentifier, "QA-USER"), new(ClaimTypes.NameIdentifier, "QA-OTHER")],
            "duplicate-same" => [new(ClaimTypes.NameIdentifier, "QA-USER"), new(ClaimTypes.NameIdentifier, "QA-USER")],
            "multiple" => [new(ClaimTypes.NameIdentifier, "QA-USER")],
            _ => []
        };
        var identities = new List<ClaimsIdentity>();
        if (mode == "unauth-first") identities.Add(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "UNAUTH-CLAIM")]));
        identities.Add(new ClaimsIdentity(claims, Scheme.Name));
        if (mode == "multiple") identities.Add(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "QA-OTHER")], Scheme.Name));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identities), Scheme.Name)));
    }
}
