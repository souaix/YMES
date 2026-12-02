using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using NpgsqlTypes;
using YMes.Api.Equipment;

var builder=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});builder.Logging.ClearProviders();builder.WebHost.ConfigureKestrel(x=>x.Listen(IPAddress.Loopback,0));
builder.Services.AddSingleton<FakeStore>();builder.Services.AddSingleton<FakeGate>();builder.Services.AddTransient<IAccessoryTypeLookupPermission>(x=>x.GetRequiredService<FakeGate>().Present?x.GetRequiredService<FakeGate>():null!);builder.Services.AddSingleton<IAccessoryTypeLookupStore>(x=>x.GetRequiredService<FakeStore>());
builder.Services.AddAuthentication("Synthetic").AddScheme<AuthenticationSchemeOptions,Synthetic>("Synthetic",_=>{});builder.Services.AddAuthorization();builder.Services.AddControllers();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try{
 var address=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());if(!IPAddress.TryParse(address.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("not loopback");
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=address,Timeout=TimeSpan.FromSeconds(10)};var store=app.Services.GetRequiredService<FakeStore>();var checks=0;void Check(bool b,string label){if(!b)throw new Exception(label);checks++;}
 const string path="/api/equipment/accessory-types";
 var unauth=await client.GetAsync(path+"?issueState=2");Check(unauth.StatusCode==HttpStatusCode.Unauthorized&&store.Calls==0,"anonymous");
 client.DefaultRequestHeaders.Add("X-QA-Actor","fixture");
 var gate=app.Services.GetRequiredService<FakeGate>();
 var gateQuery=path+"?issueState=2&actor=forged&scope=all";
 client.DefaultRequestHeaders.Remove("X-QA-Actor");client.DefaultRequestHeaders.Add("X-QA-Actor","no-name");
 Check((await client.GetAsync(gateQuery)).StatusCode==HttpStatusCode.Unauthorized&&store.Calls==0,"missing server identity closed");
 client.DefaultRequestHeaders.Remove("X-QA-Actor");client.DefaultRequestHeaders.Add("X-QA-Actor","fixture");
 gate.Present=false;Check((await client.GetAsync(gateQuery)).StatusCode==HttpStatusCode.ServiceUnavailable&&store.Calls==0,"missing gate closed");
 gate.Present=true;gate.Allow=false;Check((await client.GetAsync(gateQuery)).StatusCode==HttpStatusCode.Forbidden&&store.Calls==0&&gate.LastActor=="fixture","denied with server identity");
 gate.Allow=true;gate.Fail=true;Check((await client.GetAsync(gateQuery)).StatusCode==HttpStatusCode.ServiceUnavailable&&store.Calls==0,"gate failure closed");gate.Fail=false;
 foreach(var query in new[]{"","?issueState=0","?issueState=-1","?issueState=1","?issueState=3","?issueState=no"}){var r=await client.GetAsync(path+query);Check(r.StatusCode==HttpStatusCode.BadRequest&&store.Calls==0,"state denied "+query);}
 var ok=await client.GetAsync(path+"?issueState=2");using var body=JsonDocument.Parse(await ok.Content.ReadAsStringAsync());
 Check(ok.StatusCode==HttpStatusCode.OK&&body.RootElement.GetArrayLength()==1&&body.RootElement[0].GetProperty("accessoryType").GetString()=="QA-TYPE"&&body.RootElement[0].GetProperty("accessoryCategory").GetString()=="QA-CATEGORY","lookup DTO");
 Check(body.RootElement[0].EnumerateObject().Count()==2,"fixed projection");
 store.Mode="empty";var empty=await client.GetAsync(path+"?issueState=2");Check(empty.StatusCode==HttpStatusCode.OK&&(await empty.Content.ReadAsStringAsync()).Trim()=="[]","empty");
 store.Mode="overflow";var over=await client.GetAsync(path+"?issueState=2");Check((int)over.StatusCode==413&&!((await over.Content.ReadAsStringAsync()).Contains("QA-TYPE")),"overflow no partial");
 store.Mode="error";var error=await client.GetAsync(path+"?issueState=2");Check(error.StatusCode==HttpStatusCode.ServiceUnavailable&&!(await error.Content.ReadAsStringAsync()).Contains("secret"),"sanitized");
 var post=await client.PostAsync(path,new StringContent("{}"));Check(post.StatusCode==HttpStatusCode.MethodNotAllowed,"no writes");
 using(var cmd=PostgresAccessoryTypeLookupStore.CreateCommand()){Check(cmd.CommandText.Contains("LIMIT 501")&&cmd.CommandText.Contains("COLLATE \"C\"")&&cmd.Parameters.Count==1,"fixed SQL/cap");Check(cmd.Parameters["state"].NpgsqlDbType==NpgsqlDbType.Integer&&(int)cmd.Parameters["state"].Value! ==2,"typed fixed state");}
 Console.WriteLine($"{checks} loopback HTTP/fake store/command assertions passed");
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class FakeStore:IAccessoryTypeLookupStore{public int Calls;public string Mode="ok";public Task<IReadOnlyList<AccessoryTypeOption>> ListAsync(CancellationToken ct){Calls++;ct.ThrowIfCancellationRequested();if(Mode=="error")throw new Exception("secret");IReadOnlyList<AccessoryTypeOption> a=Mode switch{"empty"=>Array.Empty<AccessoryTypeOption>(),"overflow"=>Enumerable.Range(0,501).Select(i=>new AccessoryTypeOption("QA-TYPE"+i,"QA-CATEGORY")).ToArray(),_=>new[]{new AccessoryTypeOption("QA-TYPE","QA-CATEGORY")}};return Task.FromResult(a);}}
sealed class Synthetic(IOptionsMonitor<AuthenticationSchemeOptions> options,ILoggerFactory logger,UrlEncoder encoder):AuthenticationHandler<AuthenticationSchemeOptions>(options,logger,encoder){protected override Task<AuthenticateResult> HandleAuthenticateAsync(){if(!Request.Headers.ContainsKey("X-QA-Actor"))return Task.FromResult(AuthenticateResult.NoResult());var claims=Request.Headers["X-QA-Actor"]=="no-name" ? Array.Empty<Claim>() : new[]{new Claim(ClaimTypes.NameIdentifier,"fixture")};var p=new ClaimsPrincipal(new ClaimsIdentity(claims,Scheme.Name));return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(p,Scheme.Name)));}}

sealed class FakeGate:IAccessoryTypeLookupPermission{public bool Present=true,Allow=true,Fail;public string? LastActor;public Task<bool> CanReadAllAsync(string actor,CancellationToken ct){ct.ThrowIfCancellationRequested();LastActor=actor;if(Fail)throw new Exception("secret gate");return Task.FromResult(Allow);}}
