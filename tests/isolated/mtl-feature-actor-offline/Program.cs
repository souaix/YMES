using System.Net;
using System.Net.Http.Json;
using System.Net.NetworkInformation;
using System.Security.Claims;
using System.Text.Encodings.Web;
using MES.Api.Controllers;
using MES.Api.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Npgsql;

// This check reduces, but cannot eliminate, a listener race before the request.
if(IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(x=>x.Port==15559)) throw new Exception("QA offline port occupied");
// This target must be unbound loopback, never a remote address or real credential.
await using var ds=NpgsqlDataSource.Create("Host=127.0.0.1;Port=15559;Database=qa_unavailable;Username=qa;Timeout=1;Pooling=false");
var b=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});b.Logging.ClearProviders();b.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,53641));
b.Services.AddSingleton(ds);b.Services.AddSingleton(_=>new PostgresMasterDataRepository(ds,null!));b.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});b.Services.AddAuthorization();b.Services.AddControllers().AddApplicationPart(typeof(MaterialFeaturesController).Assembly);
var app=b.Build();app.Use(async(ctx,next)=>{try{await next();}catch(NpgsqlException){ctx.Response.StatusCode=503;}});app.UseAuthentication();app.UseAuthorization();app.MapControllers().RequireAuthorization();await app.StartAsync();
try {
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=new Uri("http://127.0.0.1:53641"),Timeout=TimeSpan.FromSeconds(5)};int checks=0;
 void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
 var paths=new (HttpMethod method,string path,object? body)[]{
 (HttpMethod.Post,"/api/materials/QA-MAT/properties",new {propertyNo="P",value="V",sequence=1,dataStamp=0}),
 (HttpMethod.Delete,"/api/materials/QA-MAT/properties/P?dataStamp=0",null),
 (HttpMethod.Post,"/api/materials/QA-MAT/properties/P/approve",new {dataStamp=0}),
 (HttpMethod.Put,"/api/materials/QA-MAT/qc-items",new {items=Array.Empty<object>()}),
 (HttpMethod.Post,"/api/materials/QA-MAT/vendors",new {vendorNo="QA-V",description="QA",dataStamp=0}),
 (HttpMethod.Put,"/api/materials/QA-MAT/vendors/QA-V",new {vendorNo="QA-V",description="QA",dataStamp=1}),
 (HttpMethod.Delete,"/api/materials/QA-MAT/vendors/QA-V?dataStamp=1",null),
 (HttpMethod.Put,"/api/materials/QA-MAT/gum-hour",new {accMin=0,accMax=0,refrozenFlag=false,frozenMin=(int?)null,reForzenTimes=0,reacclimateFlag=false,reAccMin=(int?)null,reAccMax=(int?)null,dataStamp=0}),
 (HttpMethod.Post,"/api/materials/import",Array.Empty<object>())};
 foreach(var actor in new[]{"missing","blank"}){foreach(var (method,path,body) in paths){using var req=new HttpRequestMessage(method,path);req.Headers.Add("X-QA-Actor",actor);if(body is not null)req.Content=JsonContent.Create(body);var r=await client.SendAsync(req);Check(r.StatusCode==HttpStatusCode.Unauthorized,actor+" "+method+" "+path);}}
 using(var request=new HttpRequestMessage(HttpMethod.Get,"/api/materials/QA-MAT/vendors")){request.Headers.Add("X-QA-Actor","valid");var unavailable=await client.SendAsync(request);Check(unavailable.StatusCode==HttpStatusCode.ServiceUnavailable,"valid GET confirms datasource unavailable");}
 Console.WriteLine($"PASS {checks} offline datasource HTTP checks");
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e){protected override Task<AuthenticateResult> HandleAuthenticateAsync(){string v=Request.Headers["X-QA-Actor"].ToString();if(v.Length==0)return Task.FromResult(AuthenticateResult.NoResult());var claims=v=="valid"?new[]{new Claim(ClaimTypes.NameIdentifier,"QA-ACTOR"),new Claim(ClaimTypes.Name,"display-only")}:v=="blank"?new[]{new Claim(ClaimTypes.NameIdentifier,"   ")}:new[]{new Claim(ClaimTypes.Name,"display-only")};return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims,Scheme.Name)),Scheme.Name)));}}
