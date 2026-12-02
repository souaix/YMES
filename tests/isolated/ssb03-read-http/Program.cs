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
builder.Services.AddTransient<IMoChooseWaferPermission>(s=>s.GetRequiredService<Fixture>().GatePresent?s.GetRequiredService<Fixture>():null!);
builder.Services.AddTransient<IMoChooseWaferSource>(s=>s.GetRequiredService<Fixture>().SourcePresent?s.GetRequiredService<Fixture>():null!);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});builder.Services.AddAuthorization();builder.Services.AddControllers();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try{
 var url=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());if(!IPAddress.TryParse(url.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("not loopback");
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=url,Timeout=TimeSpan.FromSeconds(10)};var f=app.Services.GetRequiredService<Fixture>();var checks=0;
 void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
 const string path="/api/system/mo-choose-wafer-tables";
 Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.Unauthorized&&f.Reads==0,"anonymous");client.DefaultRequestHeaders.Add("X-QA-Actor","QA");
 f.GatePresent=false;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"missing gate");f.GatePresent=true;
 f.SourcePresent=false;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"missing source");f.SourcePresent=true;
 f.Allow=false;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.Forbidden&&f.Reads==0,"denied gate");f.Allow=true;f.FailGate=true;
 Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"failed gate");f.FailGate=false;
 Check((await client.GetAsync(path+"?search="+new string('A',51))).StatusCode==HttpStatusCode.BadRequest&&f.Reads==0,"length");
 Check((await client.GetAsync(path+"?search=A%00B")).StatusCode==HttpStatusCode.BadRequest&&f.Reads==0,"NUL");
 var result=await client.GetAsync(path+"?search=QA");using(var doc=JsonDocument.Parse(await result.Content.ReadAsStringAsync())){var row=doc.RootElement[0];Check(result.StatusCode==HttpStatusCode.OK&&row.EnumerateObject().Count()==15&&row.GetProperty("dataStamp").ValueKind==JsonValueKind.Null&&row.GetProperty("assingTableName").ValueKind==JsonValueKind.Null,"15-column nullable DTO");}
 Check(result.Headers.CacheControl?.NoStore==true&&f.Actor=="QA"&&f.Search=="QA","no-store actor and search");
 f.Count=500;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.OK,"500 accepted");f.Count=501;var overflow=await client.GetAsync(path);Check((int)overflow.StatusCode==413&&!(await overflow.Content.ReadAsStringAsync()).Contains("QA-ROW"),"501 no partial rows");
 f.Count=1;f.FailSource=true;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable,"source error sanitized");
 Check((await client.PostAsync(path,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"no writes");
 using(var cmd=MoChooseWaferCommand.Create(new("' OR 1=1--"))){Check(!cmd.CommandText.Contains("' OR 1=1--")&&cmd.CommandText.Contains("LIMIT 501")&&cmd.CommandText.Contains("COLLATE \"C\""),"fixed SQL");Check(cmd.Parameters["search"].NpgsqlDbType==NpgsqlDbType.Varchar&&(string)cmd.Parameters["search"].Value! == "' OR 1=1--"&&cmd.Connection is null&&cmd.CommandTimeout==5,"bound text");}
 var invalid=await MoChooseWaferHandler.ReadAsync("QA","\ud800",f,f);Check(invalid.Status==400,"unpaired surrogate");
 using var cts=new CancellationTokenSource();cts.Cancel();f.FailSource=false;var cancelled=false;try{await MoChooseWaferHandler.ReadAsync("QA","",f,f,cts.Token);}catch(OperationCanceledException){cancelled=true;}Check(cancelled,"cancellation");
 Console.WriteLine($"PASS {checks} isolated SSB03 actual-controller HTTP/handler/command assertions");
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e){protected override Task<AuthenticateResult> HandleAuthenticateAsync(){var actor=Request.Headers["X-QA-Actor"].ToString();if(actor.Length==0)return Task.FromResult(AuthenticateResult.NoResult());return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.NameIdentifier,actor)},Scheme.Name)),Scheme.Name)));}}
sealed class Fixture:IMoChooseWaferPermission,IMoChooseWaferSource{
 public bool GatePresent=true,SourcePresent=true,Allow=true,FailGate,FailSource;public int Reads,Count=1;public string? Actor,Search;
 public Task<bool> CanReadAsync(string actor,CancellationToken ct){ct.ThrowIfCancellationRequested();Actor=actor;if(FailGate)throw new Exception("fake gate failure");return Task.FromResult(Allow);}
 public Task<IReadOnlyList<MoChooseWaferRow>> ReadAsync(MoChooseWaferQuery q,CancellationToken ct){ct.ThrowIfCancellationRequested();Reads++;Search=q.Search;if(FailSource)throw new Exception("fake source failure");IReadOnlyList<MoChooseWaferRow> rows=Enumerable.Range(0,Count).Select(i=>new MoChooseWaferRow("QA-ROW"+i,"QA-INVENTORY",null,null,"QA-PS",1,"QA",null,"QA",new DateTime(2026,12,1),null,null,null,null,null)).ToArray();return Task.FromResult(rows);}
}
