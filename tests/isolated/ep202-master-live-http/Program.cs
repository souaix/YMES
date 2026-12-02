using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using YMes.Api.Equipment;

var builder=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});
builder.Logging.ClearProviders();builder.WebHost.ConfigureKestrel(x=>x.Listen(IPAddress.Loopback,0));
builder.Services.AddSingleton<Fixture>();
builder.Services.AddTransient<IAccessoryTypeMasterPermission>(sp=>sp.GetRequiredService<Fixture>().GatePresent?sp.GetRequiredService<Fixture>():null!);
builder.Services.AddTransient<IAccessoryTypeMasterSource>(sp=>sp.GetRequiredService<Fixture>().SourcePresent?sp.GetRequiredService<Fixture>():null!);
builder.Services.AddSingleton<IAccessoryTypeLookupStore>(sp=>sp.GetRequiredService<Fixture>());
builder.Services.AddSingleton<IAccessoryTypeLookupPermission>(sp=>sp.GetRequiredService<Fixture>());
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});
builder.Services.AddAuthorization();builder.Services.AddControllers();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try{
 var address=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
 if(!IPAddress.TryParse(address.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("not loopback");
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=address,Timeout=TimeSpan.FromSeconds(10)};
 var fixture=app.Services.GetRequiredService<Fixture>();var checks=0;
 void Check(bool pass,string label){checks++;if(!pass)throw new Exception(label);}
 const string path="/api/equipment/accessory-types";
 Check((await client.GetAsync(path+"?view=master&issueState=0")).StatusCode==HttpStatusCode.Unauthorized&&fixture.Reads==0,"anonymous");
 client.DefaultRequestHeaders.Add("X-QA-Actor","QA");
 var legacy=await client.GetAsync(path+"?issueState=2");using(var doc=JsonDocument.Parse(await legacy.Content.ReadAsStringAsync()))
  Check(legacy.StatusCode==HttpStatusCode.OK&&doc.RootElement[0].EnumerateObject().Count()==2&&doc.RootElement[0].GetProperty("accessoryType").GetString()=="LOOKUP","legacy two-field response");
 Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.BadRequest,"legacy missing state unchanged");
 Check((await client.GetAsync(path+"?view=invalid&issueState=2")).StatusCode==HttpStatusCode.BadRequest,"unknown view");
 Check((await client.GetAsync(path+"?view=master")).StatusCode==HttpStatusCode.BadRequest&&fixture.Reads==0,"master state required");
 fixture.GatePresent=false;Check((await client.GetAsync(path+"?view=master&issueState=0")).StatusCode==HttpStatusCode.ServiceUnavailable&&fixture.Reads==0,"missing gate closed");
 fixture.GatePresent=true;fixture.SourcePresent=false;Check((await client.GetAsync(path+"?view=master&issueState=0")).StatusCode==HttpStatusCode.ServiceUnavailable&&fixture.Reads==0,"missing source closed");fixture.SourcePresent=true;
 fixture.GatePresent=true;fixture.Allow=false;Check((await client.GetAsync(path+"?view=master&issueState=0")).StatusCode==HttpStatusCode.Forbidden&&fixture.Reads==0,"denied ACL");
 fixture.Allow=true;fixture.Fail=true;Check((await client.GetAsync(path+"?view=master&issueState=0")).StatusCode==HttpStatusCode.ServiceUnavailable&&fixture.Reads==0,"gate failure closed");fixture.Fail=false;
 Check((await client.GetAsync(path+"?view=master&issueState=9")).StatusCode==HttpStatusCode.BadRequest&&fixture.Reads==0,"bad state");
 var master=await client.GetAsync(path+"?view=master&issueState=2&search=QA");using(var doc=JsonDocument.Parse(await master.Content.ReadAsStringAsync())){
  var row=doc.RootElement[0];Check(master.StatusCode==HttpStatusCode.OK&&row.EnumerateObject().Count()==9&&row.GetProperty("issueState").GetInt32()==2&&row.GetProperty("dataStamp").ValueKind==JsonValueKind.Null,"master nine fields incl nullable");}
 Check(fixture.LastSearch=="QA"&&fixture.LastActor=="QA","identity from authentication and search");
 fixture.Overflow=true;var over=await client.GetAsync(path+"?view=master&issueState=0");Check((int)over.StatusCode==413&&!(await over.Content.ReadAsStringAsync()).Contains("MASTER"),"overflow no partial");
 Check((await client.PostAsync(path,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"no mutations");
 Console.WriteLine($"PASS {checks} isolated loopback HTTP assertions; actual controller, fake identity/ACL/store only");
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e){protected override Task<AuthenticateResult> HandleAuthenticateAsync(){var actor=Request.Headers["X-QA-Actor"].ToString();if(actor.Length==0)return Task.FromResult(AuthenticateResult.NoResult());var p=new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.NameIdentifier,actor)},Scheme.Name));return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(p,Scheme.Name)));}}
sealed class Fixture:IAccessoryTypeMasterPermission,IAccessoryTypeMasterSource,IAccessoryTypeLookupStore,IAccessoryTypeLookupPermission {
 public Task<bool> CanReadAllAsync(string actor,CancellationToken ct)=>Task.FromResult(actor=="QA");
 public bool GatePresent=true,SourcePresent=true,Allow=true,Fail,Overflow;public int Reads;public string? LastActor,LastSearch;
 public Task<bool> CanReadAsync(string actor,CancellationToken ct){LastActor=actor;if(Fail)throw new Exception("fake ACL failure");return Task.FromResult(Allow);}
 public Task<IReadOnlyList<AccessoryTypeMasterRow>> ReadAsync(AccessoryTypeMasterQuery q,CancellationToken ct){Reads++;LastSearch=q.Search;IReadOnlyList<AccessoryTypeMasterRow> r=Enumerable.Range(0,Overflow?501:1).Select(i=>new AccessoryTypeMasterRow("MASTER"+i,null,q.IssueState,"QA",null,null,null,null,null)).ToArray();return Task.FromResult(r);}
 public Task<IReadOnlyList<AccessoryTypeOption>> ListAsync(CancellationToken ct)=>Task.FromResult<IReadOnlyList<AccessoryTypeOption>>(new[]{new AccessoryTypeOption("LOOKUP","QA")});
}
