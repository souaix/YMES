using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using MES.Api.Controllers;
using MES.Api.Data;
using MES.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
var builder=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});
builder.Logging.ClearProviders();builder.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,args.Contains("--serve")?55371:0));
var spy=new PostgresMasterDataRepository();builder.Services.AddSingleton(spy);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});builder.Services.AddAuthorization();builder.Services.AddControllers().AddApplicationPart(typeof(MaterialFeaturesController).Assembly);
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers().RequireAuthorization();
if(args.Contains("--serve")) {
 app.MapPost("/qa/reset",(string mode)=>{
  if(mode is not ("postcommit-rule" or "postcommit-error" or "normal"))return Results.BadRequest();
  spy.Reset(mode);return Results.NoContent();
 });
 app.MapGet("/qa/state",()=>Results.Json(new {simulatedCommitted=spy.SimulatedCommitted.ToArray()}));
 app.MapGet("/",(HttpContext context)=>{
  context.Response.Headers.ContentSecurityPolicy="default-src 'none'; script-src 'unsafe-inline'; connect-src 'self'; style-src 'unsafe-inline'; base-uri 'none'; form-action 'none'";
  return Results.Content("""
<!doctype html><html lang="zh-Hant"><meta charset="utf-8"><title>物料匯入隔離測試</title>
<style>body{font:16px system-ui;margin:2rem;max-width:56rem;line-height:1.6}button{margin:.3rem;padding:.6rem}pre{white-space:pre-wrap;background:#f4f4f4;padding:1rem}</style>
<h1>物料匯入隔離測試</h1><p>僅使用記憶體合成資料，沒有連接正式 API 或資料庫。模擬提交狀態不代表真實資料庫交易。</p>
<button data-mode="postcommit-rule">模擬第一列讀回失敗</button><button data-mode="postcommit-error">模擬第二列異常</button><button data-mode="normal">正常合成匯入</button>
<pre id="result">選擇一項測試。</pre>
<script>
const rows=[1,2,3].map(i=>({materialNo:'QA-'+i,materialName:'QA',materialType:'QA',unitNo:'EA',unitType:'QA'}));
document.querySelectorAll('button').forEach(button=>button.addEventListener('click',async()=>{
 const out=document.querySelector('#result');document.querySelectorAll('button').forEach(b=>b.disabled=true);
 try{const reset=await fetch('/qa/reset?mode='+encodeURIComponent(button.dataset.mode),{method:'POST'});if(!reset.ok)throw Error('reset '+reset.status);
  const r=await fetch('/api/materials/import',{method:'POST',headers:{'Content-Type':'application/json','X-QA-Actor':'valid'},body:JSON.stringify(rows)});
  const body=await r.text();const state=await(await fetch('/qa/state')).json();
  out.textContent='HTTP '+r.status+'\n回應：'+body+'\n模擬已提交：'+state.simulatedCommitted.join(', ');
 }catch(e){out.textContent='測試錯誤：'+String(e)}finally{document.querySelectorAll('button').forEach(b=>b.disabled=false)}
}));
</script></html>
""", "text/html; charset=utf-8");
 });
}
await app.StartAsync();
try {
 var addr=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
 if(!IPAddress.TryParse(addr.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("loopback required");
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=addr};client.DefaultRequestHeaders.Add("X-QA-Actor","valid");
 var rows=new[]{new {materialNo="QA-1",materialName="QA",materialType="QA",unitNo="EA",unitType="QA"},new {materialNo="QA-2",materialName="QA",materialType="QA",unitNo="EA",unitType="QA"},new {materialNo="QA-3",materialName="QA",materialType="QA",unitNo="EA",unitType="QA"}};
 int n=0;void Check(bool ok,string label){if(!ok)throw new Exception("FAIL "+label);n++;Console.WriteLine("PASS "+label);}
 spy.Reset("postcommit-rule");using(var response=await client.PostAsJsonAsync("/api/materials/import",rows)){
  var result=await response.Content.ReadFromJsonAsync<MaterialImportRowResult[]>();
  Check(response.StatusCode==HttpStatusCode.OK&&result is {Length:3},"rule failure returns three results");
  Check(result![0].Row==1&&!result[0].Success&&spy.SimulatedCommitted.Contains("QA-1"),"simulated committed row falsely reported failed");
  Check(result[1].Success&&result[2].Success&&spy.SimulatedCommitted.SequenceEqual(["QA-1","QA-2","QA-3"]),"later rows processed after rule failure");
 }
 spy.Reset("postcommit-error");using(var response=await client.PostAsJsonAsync("/api/materials/import",rows)){
  Check(response.StatusCode==HttpStatusCode.InternalServerError,"unexpected error returns HTTP 500");
  Check(spy.SimulatedCommitted.SequenceEqual(["QA-1","QA-2"]),"simulated prior and failing row committed, later row not attempted");
  var text=await response.Content.ReadAsStringAsync();Check(!text.Contains("QA-1",StringComparison.Ordinal),"HTTP 500 does not include prior row result");
 }
 spy.Reset("normal");using(var response=await client.PostAsJsonAsync("/api/materials/import",rows)){
  var result=await response.Content.ReadFromJsonAsync<MaterialImportRowResult[]>();Check(response.StatusCode==HttpStatusCode.OK&&result is {Length:3}&&result.All(x=>x.Success),"normal batch returns three successes");
 }
 Console.WriteLine($"{n} passed; real MVC + synthetic post-commit outcomes + in-memory spy; no database");
 if(args.Contains("--serve")){Console.WriteLine($"QA URL {addr}");await app.WaitForShutdownAsync();}
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e){protected override Task<AuthenticateResult> HandleAuthenticateAsync()=>Task.FromResult(Request.Headers["X-QA-Actor"]=="valid"?AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"QA-USER")],Scheme.Name)),Scheme.Name)):AuthenticateResult.NoResult());}
