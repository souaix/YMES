using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using MES.Api.Controllers;
using MES.Api.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;

var b=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});
b.Logging.ClearProviders();b.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,0));var spy=new PostgresMasterDataRepository();b.Services.AddSingleton(spy);
b.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});b.Services.AddAuthorization();b.Services.AddControllers();
var app=b.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers().RequireAuthorization();await app.StartAsync();
try{
 var addr=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());if(!IPAddress.TryParse(addr.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("not loopback");
 using var c=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=addr};var count=0;var failures=0;
 void Check(bool pass,string name){count++;if(!pass){failures++;Console.WriteLine("FAIL "+name);}else Console.WriteLine("PASS "+name);}
 var writes=new (HttpMethod method,string path,string? body)[]{
  (HttpMethod.Post,"/api/materials/M/properties","{\"propertyNo\":\"P\",\"sequence\":0}"),
  (HttpMethod.Delete,"/api/materials/M/properties/P?dataStamp=0",null),
  (HttpMethod.Post,"/api/materials/M/properties/P/approve","{\"dataStamp\":0}"),
  (HttpMethod.Put,"/api/materials/M/qc-items","{\"items\":[]}"),
  (HttpMethod.Post,"/api/materials/M/vendors","{\"vendorNo\":\"V\"}"),
  (HttpMethod.Put,"/api/materials/M/vendors/V","{\"vendorNo\":\"V\"}"),
  (HttpMethod.Delete,"/api/materials/M/vendors/V?dataStamp=0",null),
  (HttpMethod.Put,"/api/materials/M/gum-hour","{}"),
  (HttpMethod.Post,"/api/materials/import","[{\"materialNo\":\"A\",\"materialName\":\"A\",\"materialType\":\"T\",\"unitNo\":\"EA\",\"unitType\":\"QTY\"}]")};
 foreach(var mode in new[]{"anonymous","missing","blank","name-only","duplicate","multi","valid","unauth-first"}){
  foreach(var (method,path,body) in writes){var before=spy.Calls;using var req=new HttpRequestMessage(method,path);req.Headers.Add("X-QA",mode);if(body!=null)req.Content=new StringContent(body,Encoding.UTF8,"application/json");using var resp=await c.SendAsync(req);
   var pass=mode is "valid" or "unauth-first" ? resp.IsSuccessStatusCode && spy.Calls==before+1 && spy.LastActor=="QA-USER" : resp.StatusCode==HttpStatusCode.Unauthorized && spy.Calls==before;
   Check(pass,$"{mode} {method} {path}: HTTP {(int)resp.StatusCode}, delta {spy.Calls-before}, actor {spy.LastActor}");
  }
 }
 foreach(var mode in new[]{"missing","name-only","duplicate","valid"}){using var req=new HttpRequestMessage(HttpMethod.Get,"/api/materials/M/vendors");req.Headers.Add("X-QA",mode);using var resp=await c.SendAsync(req);Check(resp.StatusCode==HttpStatusCode.OK,"GET remains available "+mode);}
 Console.WriteLine($"{count-failures} passed, {failures} failed; real MVC + in-memory repository, no DB");if(failures>0)Environment.ExitCode=1;
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options,ILoggerFactory logger,UrlEncoder encoder):AuthenticationHandler<AuthenticationSchemeOptions>(options,logger,encoder)
{
 protected override Task<AuthenticateResult> HandleAuthenticateAsync(){var mode=Request.Headers["X-QA"].ToString();if(mode=="anonymous")return Task.FromResult(AuthenticateResult.NoResult());
  var claims=mode switch{"missing"=>Array.Empty<Claim>(),"blank"=>[new Claim(ClaimTypes.NameIdentifier," ")],"name-only"=>[new Claim(ClaimTypes.Name,"QA")],"duplicate"=>[new Claim(ClaimTypes.NameIdentifier,"QA-USER"),new Claim(ClaimTypes.NameIdentifier,"QA-OTHER")],_=>[new Claim(ClaimTypes.NameIdentifier,"QA-USER")]};
  var ids=new List<ClaimsIdentity>();if(mode=="unauth-first")ids.Add(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"WRONG")]));ids.Add(new ClaimsIdentity(claims,Scheme.Name));if(mode=="multi")ids.Add(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"OTHER")],Scheme.Name));
  return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(ids),Scheme.Name)));
 }
}
