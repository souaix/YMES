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

var builder=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});
builder.Logging.ClearProviders();builder.WebHost.ConfigureKestrel(x=>x.Listen(IPAddress.Loopback,0));
builder.Services.AddSingleton<FakeStore>();builder.Services.AddSingleton<FakeGate>();builder.Services.AddTransient<ICarrierCategoryReadPermission>(x=>x.GetRequiredService<FakeGate>().Present?x.GetRequiredService<FakeGate>():null!);builder.Services.AddSingleton<ICarrierCategoryReadStore>(x=>x.GetRequiredService<FakeStore>());
builder.Services.AddAuthentication("Synthetic").AddScheme<AuthenticationSchemeOptions,Synthetic>("Synthetic",_=>{});
builder.Services.AddAuthorization();builder.Services.AddControllers();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try{
 var address=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
 if(!IPAddress.TryParse(address.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("not loopback");
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=address,Timeout=TimeSpan.FromSeconds(10)};
 var store=app.Services.GetRequiredService<FakeStore>();var checks=0;void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
 const string path="/api/equipment/carrier-categories";
 var unauth=await client.GetAsync(path+"?issueState=0");Check(unauth.StatusCode==HttpStatusCode.Unauthorized&&store.Calls==0,"anonymous before store");
 client.DefaultRequestHeaders.Add("X-QA-Actor","fixture");
 var gate=app.Services.GetRequiredService<FakeGate>();
 var gateQuery=path+"?issueState=0&actor=forged&scope=all";
 client.DefaultRequestHeaders.Remove("X-QA-Actor");client.DefaultRequestHeaders.Add("X-QA-Actor","no-name");
 Check((await client.GetAsync(gateQuery)).StatusCode==HttpStatusCode.Unauthorized&&store.Calls==0,"missing server identity closed");
 client.DefaultRequestHeaders.Remove("X-QA-Actor");client.DefaultRequestHeaders.Add("X-QA-Actor","fixture");
 gate.Present=false;Check((await client.GetAsync(gateQuery)).StatusCode==HttpStatusCode.ServiceUnavailable&&store.Calls==0,"missing gate closed");
 gate.Present=true;gate.Allow=false;Check((await client.GetAsync(gateQuery)).StatusCode==HttpStatusCode.Forbidden&&store.Calls==0&&gate.LastActor=="fixture","denied with server identity");
 gate.Allow=true;gate.Fail=true;Check((await client.GetAsync(gateQuery)).StatusCode==HttpStatusCode.ServiceUnavailable&&store.Calls==0,"gate failure closed");gate.Fail=false;
 var missing=await client.GetAsync(path);var invalid=await client.GetAsync(path+"?issueState=3");
 Check(missing.StatusCode==HttpStatusCode.BadRequest&&invalid.StatusCode==HttpStatusCode.BadRequest&&store.Calls==0,"required valid state");
 var longTerm=await client.GetAsync(path+"?issueState=0&carrierCategory="+new string('a',51));
 var nul=await client.GetAsync(path+"?issueState=0&carrierCategory=%00");
 Check(longTerm.StatusCode==HttpStatusCode.BadRequest&&nul.StatusCode==HttpStatusCode.BadRequest&&store.Calls==0,"invalid text rejected");
 var ok=await client.GetAsync(path+"?issueState=0&carrierCategory="+Uri.EscapeDataString("%_\\' OR 1=1--"));
 var body=JsonDocument.Parse(await ok.Content.ReadAsStringAsync());
 Check(ok.StatusCode==HttpStatusCode.OK&&body.RootElement.GetArrayLength()==1&&store.LastTerm=="%_\\' OR 1=1--","literal query forwarded");
 Check(body.RootElement[0].GetProperty("dataStamp").ValueKind==JsonValueKind.Null&&body.RootElement[0].GetProperty("description").ValueKind==JsonValueKind.Null,"nullable DTO");
 store.Mode="empty";var empty=await client.GetAsync(path+"?issueState=2");Check(empty.StatusCode==HttpStatusCode.OK&&(await empty.Content.ReadAsStringAsync()).Trim()=="[]","empty list");
 store.Mode="overflow";var large=await client.GetAsync(path+"?issueState=-1");Check((int)large.StatusCode==413,"overflow no partial");
 store.Mode="error";var error=await client.GetAsync(path+"?issueState=1");Check(error.StatusCode==HttpStatusCode.ServiceUnavailable&&!((await error.Content.ReadAsStringAsync()).Contains("secret")),"error sanitized");
 var write=await client.PostAsync(path,new StringContent("{}"));Check(write.StatusCode==HttpStatusCode.MethodNotAllowed,"no write action");
 using(var c=PostgresCarrierCategoryReadStore.CreateCommand(2,"%_\\' OR 1=1--")){
  Check(!c.CommandText.Contains("OR 1=1--")&&c.CommandText.Contains("LIMIT 501")&&c.CommandText.Contains("COLLATE \"C\""),"fixed parameterized SQL and cap");
  Check(c.Parameters["state"].NpgsqlDbType==NpgsqlDbType.Integer&&(int)c.Parameters["state"].Value! ==2&&c.Parameters["term"].NpgsqlDbType==NpgsqlDbType.Text&&(string)c.Parameters["term"].Value! =="%_\\' OR 1=1--","typed parameters");
 }
 Console.WriteLine($"{checks} loopback HTTP/fake store/command assertions passed");
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class FakeStore:ICarrierCategoryReadStore{
 public int Calls;public string Mode="ok";public string? LastTerm;
 public Task<IReadOnlyList<CarrierCategoryItem>> ListAsync(int s,string? term,CancellationToken ct){Calls++;LastTerm=term;ct.ThrowIfCancellationRequested();if(Mode=="error")throw new Exception("secret");IReadOnlyList<CarrierCategoryItem> a=Mode switch{"empty"=>Array.Empty<CarrierCategoryItem>(),"overflow"=>Enumerable.Range(0,501).Select(i=>new CarrierCategoryItem(i.ToString(),null,s,null,null,null,null,null)).ToArray(),_=>new[]{new CarrierCategoryItem("QA",null,s,null,null,null,null,null)}};return Task.FromResult(a);}
}
sealed class Synthetic(IOptionsMonitor<AuthenticationSchemeOptions> options,ILoggerFactory logger,UrlEncoder encoder):AuthenticationHandler<AuthenticationSchemeOptions>(options,logger,encoder){
 protected override Task<AuthenticateResult> HandleAuthenticateAsync(){if(!Request.Headers.ContainsKey("X-QA-Actor"))return Task.FromResult(AuthenticateResult.NoResult());var claims=Request.Headers["X-QA-Actor"]=="no-name" ? Array.Empty<Claim>() : new[]{new Claim(ClaimTypes.NameIdentifier,"fixture")};var p=new ClaimsPrincipal(new ClaimsIdentity(claims,Scheme.Name));return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(p,Scheme.Name)));}
}

sealed class FakeGate:ICarrierCategoryReadPermission{public bool Present=true,Allow=true,Fail;public string? LastActor;public Task<bool> CanReadAllAsync(string actor,CancellationToken ct){ct.ThrowIfCancellationRequested();LastActor=actor;if(Fail)throw new Exception("secret gate");return Task.FromResult(Allow);}}
