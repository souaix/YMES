using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using MES.Api.Data;
using MES.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using MES.Api.Controllers;

var builder=WebApplication.CreateBuilder(new WebApplicationOptions { Args=[], EnvironmentName="Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,53630));
var spy=new SpyRepository(); builder.Services.AddSingleton<IEquipmentRepository>(spy);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});
builder.Services.AddAuthorization();builder.Services.AddControllers().AddApplicationPart(typeof(EquipmentController).Assembly);
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers().RequireAuthorization();
app.MapGet("/",()=>Results.Content("""
<!doctype html><meta charset="utf-8"><h1>EP104 合成測試</h1><p>僅本機 fake repository；不接正式 API/DB。</p><button onclick="run()">測試 0–3 與拒絕 -1、4</button><pre id="result"></pre><script>async function run(){let x=[];for(const n of [0,1,2,3,-1,4]){let no='B'+(n<0?'minus1':n)+Date.now();let r=await fetch('/api/equipment',{method:'POST',headers:{'Content-Type':'application/json','X-QA-Actor':'valid'},body:JSON.stringify({equipmentNo:no,equipmentType:'QA',equipmentName:'QA',engineerGroupNo:'QA',vendorNo:'NA',eqpRecipe:n})});x.push(n+': '+r.status)}document.querySelector('#result').textContent=x.join('\n')}</script>
""","text/html; charset=utf-8"));
await app.StartAsync();
try {
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=new Uri("http://127.0.0.1:53630")};
 bool baseline=args.Contains("--baseline"); int count=0;
 void Check(bool ok,string message){if(!ok)throw new Exception(message);count++;Console.WriteLine("PASS "+message);}
 client.DefaultRequestHeaders.Add("X-QA-Actor","valid");
 foreach(var n in new[]{0,1,2,3,-1,4}) {
  var req=new EquipmentWriteRequest{EquipmentNo="QA-"+(n<0?"NEG":n),EquipmentType="QA",EquipmentName="QA",EngineerGroupNo="QA",VendorNo="NA",EqpRecipe=n};
  var resp=await client.PostAsJsonAsync("/api/equipment",req);
  Check(resp.StatusCode==((baseline ? n is >=0 and <=1 : n is >=0 and <=3) ? HttpStatusCode.Created : HttpStatusCode.BadRequest),"create recipe "+n+" status "+(int)resp.StatusCode);
 }
 var update=new EquipmentWriteRequest{EquipmentNo="QA-0",EquipmentType="QA",EquipmentName="QA revised",EngineerGroupNo="QA",VendorNo="NA",DataStamp=1};
 foreach(var n in (baseline ? new[]{0,1} : new[]{0,1,2,3})) {update.EqpRecipe=n;var res=await client.PutAsJsonAsync("/api/equipment/QA-0",update);Check(res.StatusCode==HttpStatusCode.OK,"update valid recipe "+n);update.DataStamp++;}
 Check(spy.LastActor=="QA","valid actor passed exactly to repository");
 if(!baseline){foreach(var n in new[]{-1,4}){update.EqpRecipe=n;var before=spy.MutationCount;var bad=await client.PutAsJsonAsync("/api/equipment/QA-0",update);Check(bad.StatusCode==HttpStatusCode.BadRequest && spy.MutationCount==before,"update invalid recipe rejected before repository "+n);}var unchanged=await client.GetFromJsonAsync<EquipmentDto>("/api/equipment/QA-0");Check(unchanged?.EqpRecipe==3 && unchanged.DataStamp==5,"invalid updates made no change");}
 client.DefaultRequestHeaders.Remove("X-QA-Actor");client.DefaultRequestHeaders.Add("X-QA-Actor","missing");
 var missing=new EquipmentWriteRequest{EquipmentNo="QA-MISSING",EquipmentType="QA",EquipmentName="QA",EngineerGroupNo="QA",VendorNo="NA"};
 var mutationBefore=spy.MutationCount;
 var miss=await client.PostAsJsonAsync("/api/equipment",missing);
 Check(miss.StatusCode==(baseline?HttpStatusCode.Created:HttpStatusCode.Unauthorized),"authenticated principal missing actor status "+(int)miss.StatusCode);
 if(!baseline){
  Check(spy.MutationCount==mutationBefore,"missing actor create never reaches repository");
  var missingGet=await client.GetAsync("/api/equipment/QA-0");Check(missingGet.StatusCode==HttpStatusCode.OK,"authenticated no actor retains GET access");
  var writeRequests=new (HttpMethod method,string path,object? body)[]{
    (HttpMethod.Put,"/api/equipment/QA-0",update),
    (HttpMethod.Post,"/api/equipment/QA-0/approve",new {dataStamp=5}),
    (HttpMethod.Delete,"/api/equipment/QA-0?issueState=0&dataStamp=5",null),
    (HttpMethod.Post,"/api/equipment/QA-0/chambers",new {equipmentNo="QA-C",belongEquipmentNo="QA-0",equipmentName="QA"}),
    (HttpMethod.Put,"/api/equipment/QA-0/chambers/QA-C",new {equipmentNo="QA-C",belongEquipmentNo="QA-0",equipmentName="QA"}),
    (HttpMethod.Post,"/api/equipment/QA-0/chambers/QA-C/approve",new {dataStamp=1}),
    (HttpMethod.Delete,"/api/equipment/QA-0/chambers/QA-C?issueState=0&dataStamp=1",null)};
  foreach(var (method,path,body) in writeRequests){using var message=new HttpRequestMessage(method,path);if(body is not null)message.Content=JsonContent.Create(body);var before=spy.MutationCount;var res=await client.SendAsync(message);Check(res.StatusCode==HttpStatusCode.Unauthorized && spy.MutationCount==before,"missing actor rejected before repository "+method+" "+path);}
  client.DefaultRequestHeaders.Remove("X-QA-Actor");client.DefaultRequestHeaders.Add("X-QA-Actor","blank");var beforeBlank=spy.MutationCount;var blank=await client.PostAsJsonAsync("/api/equipment",missing);Check(blank.StatusCode==HttpStatusCode.Unauthorized && spy.MutationCount==beforeBlank,"blank actor create rejected before repository");
  foreach(var (method,path,body) in writeRequests){using var message=new HttpRequestMessage(method,path);if(body is not null)message.Content=JsonContent.Create(body);var before=spy.MutationCount;var res=await client.SendAsync(message);Check(res.StatusCode==HttpStatusCode.Unauthorized && spy.MutationCount==before,"blank actor rejected before repository "+method+" "+path);}
  client.DefaultRequestHeaders.Remove("X-QA-Actor");var anon=await client.PostAsJsonAsync("/api/equipment",missing);Check(anon.StatusCode==HttpStatusCode.Unauthorized,"anonymous rejected");
  client.DefaultRequestHeaders.Add("X-QA-Actor","valid");var unchanged=await client.GetFromJsonAsync<EquipmentDto>("/api/equipment/QA-0");Check(unchanged?.EqpRecipe==3 && unchanged.DataStamp==5,"missing actor requests did not change row");
 }
 Console.WriteLine($"PASS {count} baseline={baseline}; host ready 53630");
 if(!baseline)await app.WaitForShutdownAsync();
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e){protected override Task<AuthenticateResult> HandleAuthenticateAsync(){string v=Request.Headers["X-QA-Actor"].ToString();if(v.Length==0)return Task.FromResult(AuthenticateResult.NoResult());var claims=v=="valid"?new[]{new Claim(ClaimTypes.NameIdentifier,"QA")}:v=="blank"?new[]{new Claim(ClaimTypes.NameIdentifier,"   ")}:new[]{new Claim(ClaimTypes.Name,"display-only")};return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims,Scheme.Name)),Scheme.Name)));}}

sealed class SpyRepository : IEquipmentRepository
{
    private readonly FakeEquipmentRepository inner = new();
    public int MutationCount { get; private set; }
    public string? LastActor { get; private set; }
    private void Mutate(string actor) { MutationCount++; LastActor=actor; }
    public IReadOnlyList<EquipmentDto> List(string? keyword,int? issueState,string? equipmentType)=>inner.List(keyword,issueState,equipmentType);
    public EquipmentDto Get(string no)=>inner.Get(no);
    public IReadOnlyList<EquipmentDto> Chambers(string no)=>inner.Chambers(no);
    public EquipmentDto Create(EquipmentWriteRequest request,string actor){Mutate(actor);return inner.Create(request,actor);}
    public EquipmentDto Update(string no,EquipmentWriteRequest request,string actor){Mutate(actor);return inner.Update(no,request,actor);}
    public EquipmentDto Approve(string no,long stamp,string actor){Mutate(actor);return inner.Approve(no,stamp,actor);}
    public EquipmentDto DeleteOrRetire(string no,int state,long stamp,string actor){Mutate(actor);return inner.DeleteOrRetire(no,state,stamp,actor);}
    public EquipmentDto CreateChamber(string no,ChamberWriteRequest request,string actor){Mutate(actor);return inner.CreateChamber(no,request,actor);}
    public EquipmentDto UpdateChamber(string no,string chamber,ChamberWriteRequest request,string actor){Mutate(actor);return inner.UpdateChamber(no,chamber,request,actor);}
    public EquipmentDto ApproveChamber(string no,string chamber,long stamp,string actor){Mutate(actor);return inner.ApproveChamber(no,chamber,stamp,actor);}
    public EquipmentDto DeleteChamber(string no,string chamber,int state,long stamp,string actor){Mutate(actor);return inner.DeleteChamber(no,chamber,state,stamp,actor);}
}
