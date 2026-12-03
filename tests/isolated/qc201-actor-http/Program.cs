using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using YMes.Api.Quality;

// Real source-linked controller, synthetic identity and repository sentinel only.
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
var spy = new Qc201Repository();
builder.Services.AddSingleton(spy);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddControllers().AddApplicationPart(typeof(Qc201Controller).Assembly);
await using var app = builder.Build();
app.UseAuthentication(); app.UseAuthorization(); app.MapControllers().RequireAuthorization();
app.MapGet("/qa/state", () => Results.Json(new { spy.Reads, spy.Writes, spy.LastActor }));
app.MapGet("/", () => Results.Content("""
<!doctype html><html lang="zh-Hant"><meta charset="utf-8"><title>QC201 身分隔離測試</title>
<h1>QC201 身分隔離測試</h1><p>真 MVC 控制器；假身分與記憶體替身，不連資料庫。</p>
<label>身分 <select id="who"><option value="missing">缺少身分</option><option value="blank">空白身分</option><option value="name-only">只有顯示名稱</option><option value="valid">合法 QA-A</option><option value="anonymous">未登入</option></select></label>
<label>操作 <select id="action"><option value="create">新增</option><option value="update">修改</option><option value="delete">刪除</option><option value="copy">複製</option><option value="approve">核准</option><option value="parameters">儲存參數</option><option value="read">查詢</option><option value="preview">複製預覽</option><option value="simulate">模擬</option></select></label>
<button id="send">執行合成請求</button><pre id="out" role="status">尚未執行</pre>
<script>
const root='/api/qc/attribute-qc-items';
const routes={create:['POST',root],update:['PUT',root+'/item?qcItemNo=QA'],delete:['DELETE',root+'/item?qcItemNo=QA'],copy:['POST',root+'/copy?qcItemNo=QA'],approve:['POST',root+'/approve?qcItemNo=QA'],parameters:['PUT',root+'/parameters?qcItemNo=QA'],read:['GET',root],preview:['POST',root+'/copy-preview?qcItemNo=QA'],simulate:['POST',root+'/simulate?qcItemNo=QA']};
const body={qcItemNo:'QA',lotIsValid:0,componentCollect:0,limitLotNum:0,issueState:0,dataStamp:0,copyParameters:false,copyFactors:false,copyReasons:false,copySamplePlanChanges:false,version:'qa',rows:[]};
document.querySelector('#send').onclick=async()=>{const button=document.querySelector('#send');button.disabled=true;try{const before=await(await fetch('/qa/state')).json();const who=document.querySelector('#who').value;const [method,url]=routes[document.querySelector('#action').value];const headers={'Content-Type':'application/json'};if(who!=='anonymous')headers['X-QA-Identity']=who;const response=await fetch(url,{method,headers,...(method==='GET'?{}:{body:JSON.stringify(body)})});const after=await(await fetch('/qa/state')).json();document.querySelector('#out').textContent=`HTTP ${response.status}\n替身寫入次數變化：${after.writes-before.writes}\n替身讀取次數變化：${after.reads-before.reads}\n最後寫入身分：${after.lastActor??'無'}`;}catch(e){document.querySelector('#out').textContent='測試入口錯誤：'+e;}finally{button.disabled=false}};
</script></html>
""", "text/html; charset=utf-8"));
await app.StartAsync();
Console.WriteLine("QC201 QA URL " + app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
try
{
    var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = new Uri(address) };
    const string root = "/api/qc/attribute-qc-items";
    var body = new { qcItemNo = "QA", lotIsValid = 0, componentCollect = 0, limitLotNum = 0,
        issueState = 0, dataStamp = 0, copyParameters = false, copyFactors = false, copyReasons = false,
        copySamplePlanChanges = false, version = "qa", rows = Array.Empty<object>() };
    var writes = new (HttpMethod Method, string Path)[] {
        (HttpMethod.Post, root), (HttpMethod.Put, root + "/item?qcItemNo=QA"),
        (HttpMethod.Delete, root + "/item?qcItemNo=QA"), (HttpMethod.Post, root + "/copy?qcItemNo=QA"),
        (HttpMethod.Post, root + "/approve?qcItemNo=QA"), (HttpMethod.Put, root + "/parameters?qcItemNo=QA"),
        (HttpMethod.Put, root + "/factors?qcItemNo=QA"), (HttpMethod.Put, root + "/reasons?qcItemNo=QA"),
        (HttpMethod.Put, root + "/operations?qcItemNo=QA"), (HttpMethod.Put, root + "/samplePlanChanges?qcItemNo=QA") };
    int checks = 0;
    void Check(bool pass, string label) { if (!pass) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
    async Task<HttpStatusCode> Send(HttpMethod method, string path, string identity, bool withBody = true)
    {
        using var req = new HttpRequestMessage(method, path);
        if (identity != "anonymous") req.Headers.Add("X-QA-Identity", identity);
        if (withBody) req.Content = JsonContent.Create(body);
        using var response = await client.SendAsync(req);
        return response.StatusCode;
    }
    foreach (string id in new[] { "anonymous", "missing", "blank", "name-only" })
        foreach (var (method, path) in writes)
        {
            int beforeReads = spy.Reads, beforeWrites = spy.Writes;
            var status = await Send(method, path, id);
            Check(status == HttpStatusCode.Unauthorized && spy.Reads == beforeReads && spy.Writes == beforeWrites,
                $"{id} {method} {path}: 401 before repository");
        }
    foreach (var (method, path) in writes)
    {
        int before = spy.Writes;
        var status = await Send(method, path, "valid");
        Check((status == HttpStatusCode.OK || status == HttpStatusCode.NoContent) && spy.Writes == before + 1 && spy.LastActor == "QA-A",
            $"valid {method} {path}: exact NameIdentifier");
    }
    foreach (var (method, path, withBody) in new[] {
        (HttpMethod.Get, root, false), (HttpMethod.Post, root + "/copy-preview?qcItemNo=QA", true),
        (HttpMethod.Post, root + "/simulate?qcItemNo=QA", true) })
    {
        int before = spy.Reads;
        var status = await Send(method, path, "name-only", withBody);
        Check(status == HttpStatusCode.OK && spy.Reads == before + 1, $"existing read-only behavior {method} {path}");
    }
    Check(await Send(HttpMethod.Get, root, "anonymous", false) == HttpStatusCode.Unauthorized, "anonymous GET remains unauthorized");
    Console.WriteLine($"PASS {checks} MVC checks (fake auth/repository; no DB)");
    if (args.Contains("--serve")) await app.WaitForShutdownAsync();
}
finally { await app.StopAsync(); }

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string mode = Request.Headers["X-QA-Identity"].ToString();
        if (mode.Length == 0) return Task.FromResult(AuthenticateResult.NoResult());
        Claim[] claims = mode switch {
            "valid" => [new(ClaimTypes.NameIdentifier, "QA-A"), new(ClaimTypes.Name, "Display-only")],
            "blank" => [new(ClaimTypes.NameIdentifier, "   "), new(ClaimTypes.Name, "Display-only")],
            "name-only" => [new(ClaimTypes.Name, "Display-only")],
            _ => [new("qa", "authenticated-without-name")],
        };
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name)), Scheme.Name)));
    }
}
