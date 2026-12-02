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
var b=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});b.Logging.ClearProviders();b.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,0));
b.Services.AddSingleton<Fixture>();b.Services.AddTransient<ISerialMaxReadPermission>(s=>s.GetRequiredService<Fixture>().GatePresent?s.GetRequiredService<Fixture>():null!);b.Services.AddTransient<ISerialMaxReadSource>(s=>s.GetRequiredService<Fixture>().SourcePresent?s.GetRequiredService<Fixture>():null!);
b.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});b.Services.AddAuthorization();b.Services.AddControllers();var app=b.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try{
 var url=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());if(!IPAddress.TryParse(url.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("not loopback");
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=url,Timeout=TimeSpan.FromSeconds(10)};var f=app.Services.GetRequiredService<Fixture>();int checks=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;}
 const string path="/api/system/serial-max";const string query="?serialType=MONO";
 Check((await client.GetAsync(path+query)).StatusCode==HttpStatusCode.Unauthorized&&f.Reads==0,"anonymous");client.DefaultRequestHeaders.Add("X-QA-Actor","QA");
 f.GatePresent=false;Check((await client.GetAsync(path+query)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"missing gate");f.GatePresent=true;
 f.SourcePresent=false;Check((await client.GetAsync(path+query)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"missing source");f.SourcePresent=true;
 f.Allow=false;Check((await client.GetAsync(path+query+"&actor=forged&scope=all")).StatusCode==HttpStatusCode.Forbidden&&f.Reads==0&&f.Actor=="QA","denied server actor");f.Allow=true;f.FailGate=true;
 Check((await client.GetAsync(path+query)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"gate error");f.FailGate=false;
 foreach(var type in new[]{"MONO","LOTNO","ERFNO","COMPONENTNO"})Check((await client.GetAsync(path+"?serialType="+type)).StatusCode==HttpStatusCode.OK&&f.Query?.SerialType==type,"type "+type);
 var reads=f.Reads;foreach(var bad in new[]{"?serialType=OTHER","?serialType=MONO&page=0","?serialType=MONO&pageSize=101","?serialType=MONO&search="+new string('A',51),"?serialType=MONO&search=A%00B"})Check((await client.GetAsync(path+bad)).StatusCode==HttpStatusCode.BadRequest&&f.Reads==reads,"invalid "+bad);
 var result=await client.GetAsync(path+"?serialType=MONO&search=%25_&page=2&pageSize=10");using(var doc=JsonDocument.Parse(await result.Content.ReadAsStringAsync()))Check(result.StatusCode==HttpStatusCode.OK&&doc.RootElement[0].GetProperty("maxSerialNo").GetString()=="9999999999999999999","exact 19 digit JSON string");
 Check(result.Headers.CacheControl?.NoStore==true&&f.Query?.Search=="%_"&&f.Query.Page==2&&f.Query.PageSize==10,"no-store and query");
 f.NullValue=true;result=await client.GetAsync(path+query);using(var doc=JsonDocument.Parse(await result.Content.ReadAsStringAsync()))Check(doc.RootElement[0].GetProperty("maxSerialNo").ValueKind==JsonValueKind.Null,"null distinct from zero");
 f.FailSource=true;Check((await client.GetAsync(path+query)).StatusCode==HttpStatusCode.ServiceUnavailable,"source failure");Check((await client.PostAsync(path,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"no write");
 using(var cmd=MaxCommand.Create(new("MONO","' OR 1=1--",2,10))){Check(!cmd.CommandText.Contains("' OR 1=1--")&&cmd.Parameters["search"].NpgsqlDbType==NpgsqlDbType.Varchar&&(string)cmd.Parameters["search"].Value! == "' OR 1=1--"&&cmd.Parameters["offset"].NpgsqlDbType==NpgsqlDbType.Integer&&(int)cmd.Parameters["offset"].Value! ==10&&cmd.Connection is null,"typed bound SQL");}
 Check((await SerialMaxReadHandler.ListAsync("QA","MONO","\ud800",1,10,f,f)).Status==400,"unpaired surrogate");using var cts=new CancellationTokenSource();cts.Cancel();bool cancelled=false;try{await SerialMaxReadHandler.ListAsync("QA","MONO","",1,10,f,f,cts.Token);}catch(OperationCanceledException){cancelled=true;}Check(cancelled,"cancellation");Console.WriteLine($"PASS {checks} loopback HTTP/controller and fake gate/source checks");
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e){protected override Task<AuthenticateResult> HandleAuthenticateAsync(){var a=Request.Headers["X-QA-Actor"].ToString();if(a.Length==0)return Task.FromResult(AuthenticateResult.NoResult());return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.NameIdentifier,a)},Scheme.Name)),Scheme.Name)));}}
sealed class Fixture:ISerialMaxReadPermission,ISerialMaxReadSource{public bool GatePresent=true,SourcePresent=true,Allow=true,FailGate,FailSource,NullValue;public int Reads;public string? Actor;public MaxQuery? Query;public Task<bool> CanReadAsync(string a,CancellationToken ct){ct.ThrowIfCancellationRequested();Actor=a;if(FailGate)throw new Exception("fake gate");return Task.FromResult(Allow);}public Task<IReadOnlyList<MaxRow>> ReadAsync(MaxQuery q,CancellationToken ct){ct.ThrowIfCancellationRequested();Reads++;Query=q;if(FailSource)throw new Exception("fake source");return Task.FromResult<IReadOnlyList<MaxRow>>(new[]{new MaxRow(q.SerialType,"QA",19,1,NullValue?null:"9999999999999999999",null)});}}
