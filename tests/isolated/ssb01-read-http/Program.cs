using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using NpgsqlTypes;
using YMes.Api.SystemSettings;

var builder=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});builder.Logging.ClearProviders();builder.WebHost.ConfigureKestrel(x=>x.Listen(IPAddress.Loopback,0));
builder.Services.AddSingleton<Fixture>();
builder.Services.AddTransient<ITestRecipeBasisReadPermission>(s=>s.GetRequiredService<Fixture>().GatePresent?s.GetRequiredService<Fixture>():null!);
builder.Services.AddTransient<ITestRecipeBasisReadSource>(s=>s.GetRequiredService<Fixture>().SourcePresent?s.GetRequiredService<Fixture>():null!);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});builder.Services.AddAuthorization();builder.Services.AddControllers();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try{
 var url=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());if(!IPAddress.TryParse(url.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("not loopback");
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=url,Timeout=TimeSpan.FromSeconds(10)};var f=app.Services.GetRequiredService<Fixture>();var checks=0;
 void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
 const string path="/api/system/test-recipe-basis";
 Check((await client.GetAsync(path+"?issueState=0")).StatusCode==HttpStatusCode.Unauthorized&&f.Reads==0,"anonymous");client.DefaultRequestHeaders.Add("X-QA-Actor","QA");
 Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.BadRequest&&f.Reads==0,"state required");
 f.GatePresent=false;Check((await client.GetAsync(path+"?issueState=0")).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"missing gate");f.GatePresent=true;
 f.SourcePresent=false;Check((await client.GetAsync(path+"?issueState=0")).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"missing source");f.SourcePresent=true;
 f.Allow=false;Check((await client.GetAsync(path+"?issueState=0&actor=forged&scope=all")).StatusCode==HttpStatusCode.Forbidden&&f.Reads==0&&f.Actor=="QA","denied and server actor");f.Allow=true;f.FailGate=true;
 Check((await client.GetAsync(path+"?issueState=0")).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"gate error closed");f.FailGate=false;
 Check((await client.GetAsync(path+"?issueState=3")).StatusCode==HttpStatusCode.BadRequest&&f.Reads==0,"bad state");
 Check((await client.GetAsync(path+"?issueState=0&search="+new string('A',51))).StatusCode==HttpStatusCode.BadRequest&&f.Reads==0,"long search");
 Check((await client.GetAsync(path+"?issueState=0&search=A%00B")).StatusCode==HttpStatusCode.BadRequest&&f.Reads==0,"NUL");
 var result=await client.GetAsync(path+"?issueState=-1&search=QA");using(var doc=JsonDocument.Parse(await result.Content.ReadAsStringAsync())){var row=doc.RootElement[0];Check(result.StatusCode==HttpStatusCode.OK&&row.EnumerateObject().Count()==17&&row.GetProperty("dataStamp").ValueKind==JsonValueKind.Null&&row.GetProperty("description").ValueKind==JsonValueKind.Null&&row.GetProperty("issueState").GetInt32()==-1,"17-column nullable DTO");}
 Check(result.Headers.CacheControl?.NoStore==true&&f.Actor=="QA"&&f.Query?.Search=="QA"&&f.Query?.IssueState==-1,"no-store actor and filter");
 f.Count=500;Check((await client.GetAsync(path+"?issueState=0")).StatusCode==HttpStatusCode.OK,"500 accepted");f.Count=501;var over=await client.GetAsync(path+"?issueState=0");Check((int)over.StatusCode==413&&!(await over.Content.ReadAsStringAsync()).Contains("QA-ROW"),"501 no partial");
 f.Count=1;f.FailSource=true;Check((await client.GetAsync(path+"?issueState=0")).StatusCode==HttpStatusCode.ServiceUnavailable,"source failure");
 Check((await client.PostAsync(path,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"no write");
 using(var cmd=TestRecipeBasisReadCommand.Create(new(2,"' OR 1=1--"))){Check(!cmd.CommandText.Contains("' OR 1=1--")&&cmd.CommandText.Contains("LIMIT 501")&&cmd.CommandText.Contains("COLLATE \"C\""),"fixed SQL");Check(cmd.Parameters["search"].NpgsqlDbType==NpgsqlDbType.Varchar&&(string)cmd.Parameters["search"].Value! =="' OR 1=1--"&&cmd.Parameters["state"].NpgsqlDbType==NpgsqlDbType.Integer&&(int)cmd.Parameters["state"].Value! ==2&&cmd.Connection is null,"typed parameters");}
 var invalid=await TestRecipeBasisReadHandler.ReadAsync("QA",0,"\ud800",f,f);Check(invalid.Status==400,"unpaired surrogate");
 using var cts=new CancellationTokenSource();cts.Cancel();f.FailSource=false;var cancelled=false;try{await TestRecipeBasisReadHandler.ReadAsync("QA",0,"",f,f,cts.Token);}catch(OperationCanceledException){cancelled=true;}Check(cancelled,"cancellation");
 Console.WriteLine($"PASS {checks} isolated SSB01 actual-controller HTTP/handler/command assertions");
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e){protected override Task<AuthenticateResult> HandleAuthenticateAsync(){var actor=Request.Headers["X-QA-Actor"].ToString();if(actor.Length==0)return Task.FromResult(AuthenticateResult.NoResult());return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.NameIdentifier,actor)},Scheme.Name)),Scheme.Name)));}}
sealed class Fixture:ITestRecipeBasisReadPermission,ITestRecipeBasisReadSource{
 public bool GatePresent=true,SourcePresent=true,Allow=true,FailGate,FailSource;public int Reads,Count=1;public string? Actor;public TestRecipeBasisQuery? Query;
 public Task<bool> CanReadAsync(string actor,CancellationToken ct){ct.ThrowIfCancellationRequested();Actor=actor;if(FailGate)throw new Exception("fake gate failure");return Task.FromResult(Allow);}
 public Task<IReadOnlyList<TestRecipeBasisRow>> ReadAsync(TestRecipeBasisQuery q,CancellationToken ct){ct.ThrowIfCancellationRequested();Reads++;Query=q;if(FailSource)throw new Exception("fake source failure");IReadOnlyList<TestRecipeBasisRow> rows=Enumerable.Range(0,Count).Select(i=>new TestRecipeBasisRow("QA-TYPE","QA-ROW"+i,"QA",1,"N/A",null,null,0,0,null,"QA",new DateTime(2026,12,1),q.IssueState,null,null,"N/A",null)).ToArray();return Task.FromResult(rows);}
}
