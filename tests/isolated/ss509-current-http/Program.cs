using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Ss509Isolated;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton<Fixture>();
builder.Services.AddTransient<ICurrentPermission>(s => { var f=s.GetRequiredService<Fixture>(); f.GateResolves++; if(f.FailGateFactory)throw new Exception("synthetic gate factory secret"); return f.GatePresent?f:null!; });
builder.Services.AddTransient<ICurrentClock>(s => { var f=s.GetRequiredService<Fixture>(); f.ClockResolves++; if(f.FailClockFactory)throw new Exception("synthetic clock factory secret"); return f.ClockPresent?f:null!; });
builder.Services.AddTransient<ICurrentSource>(s => { var f=s.GetRequiredService<Fixture>(); f.SourceResolves++; if(f.FailSourceFactory)throw new Exception("synthetic source factory secret"); return f.SourcePresent?f:null!; });
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA", _ => {});
builder.Services.AddAuthorization(); builder.Services.AddControllers();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try
{
    var uri=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if(!IPAddress.TryParse(uri.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("not loopback");
    using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=uri,Timeout=TimeSpan.FromSeconds(10)};
    var f=app.Services.GetRequiredService<Fixture>(); var checks=0;
    void Check(bool ok,string label){if(!ok)throw new Exception("FAIL: "+label);checks++;Console.WriteLine("PASS "+label);}
    const string path="/api/system/announcements/current";
    Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.Unauthorized && f.GateResolves==0,"anonymous");
    client.DefaultRequestHeaders.Add("X-QA-Actor","MISSING");
    Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.Unauthorized && f.GateResolves==0,"missing claim before dependencies");
    client.DefaultRequestHeaders.Remove("X-QA-Actor");client.DefaultRequestHeaders.Add("X-QA-Actor","BLANK");
    Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.Unauthorized && f.GateResolves==0,"blank claim before dependencies");
    client.DefaultRequestHeaders.Remove("X-QA-Actor");client.DefaultRequestHeaders.Add("X-QA-Actor","QA-A");
    f.GatePresent=false;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.ClockResolves==0&&f.SourceResolves==0,"missing gate");f.GatePresent=true;
    f.Allow=false;Check((await client.GetAsync(path+"?actor=FORGED&scope=full")).StatusCode==HttpStatusCode.Forbidden&&f.Actor=="QA-A"&&f.SourceResolves==0,"denied server actor before source");f.Allow=true;
    f.FailGateFactory=true;var e=await client.GetAsync(path);Check(e.StatusCode==HttpStatusCode.ServiceUnavailable&&!(await e.Content.ReadAsStringAsync()).Contains("secret")&&f.SourceResolves==0,"gate factory exception sanitized");f.FailGateFactory=false;
    f.FailGate=true;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.SourceResolves==0,"gate exception");f.FailGate=false;
    f.ClockPresent=false;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.SourceResolves==0,"missing clock before source");f.ClockPresent=true;
    f.FailClockFactory=true;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.SourceResolves==0,"clock factory failure");f.FailClockFactory=false;
    f.FailClock=true;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.SourceResolves==0,"clock failure before source");f.FailClock=false;
    f.ClockValue=DateTime.SpecifyKind(f.ClockValue,DateTimeKind.Utc);Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.SourceResolves==0,"unknown clock domain rejected");f.ClockValue=DateTime.SpecifyKind(f.ClockValue,DateTimeKind.Unspecified);
    f.SourcePresent=false;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"missing source");f.SourcePresent=true;
    f.FailSourceFactory=true;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"source factory failure");f.FailSourceFactory=false;
    f.FailRead=true;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable,"source failure");f.FailRead=false;
    f.PopulateBoundaries();var beforeClock=f.ClockCalls;
    var response=await client.GetAsync(path+"?actor=FORGED&now=2099-01-01");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync()))
    {
        var rows=json.RootElement.EnumerateArray().ToArray();var captions=rows.Select(x=>x.GetProperty("caption").GetString()).ToArray();
        Check(response.StatusCode==HttpStatusCode.OK,"authorized response");
        Check(captions.Length==4&&captions[0]=="earlier"&&captions.Skip(1).Order(StringComparer.Ordinal).SequenceEqual(new[]{"at-end","at-start","same-start"}),"inclusive boundaries, active only, start sorted, ties retained");
        Check(rows.All(x=>x.EnumerateObject().Count()==4&&!x.TryGetProperty("issueState",out _)),"minimal display projection");
    }
    Check(f.Actor=="QA-A"&&f.LastNow==f.ClockValue&&f.ClockCalls==beforeClock+1&&f.LastLimit==501,"single server clock, actor and limit");
    Check(response.Headers.CacheControl?.NoStore==true,"no-store");
    client.DefaultRequestHeaders.Remove("X-QA-Actor");client.DefaultRequestHeaders.Add("X-QA-Actor","QA-B");
    await client.GetAsync(path);Check(f.Actor=="QA-B","second actor from server principal");
    f.Rows.Clear();response=await client.GetAsync(path);using(var doc=JsonDocument.Parse(await response.Content.ReadAsStringAsync()))Check(response.StatusCode==HttpStatusCode.OK&&doc.RootElement.GetArrayLength()==0,"empty result");
    f.Rows=Enumerable.Range(0,500).Select(i=>f.Valid("QA-"+i)).ToList();
    response=await client.GetAsync(path);using(var doc=JsonDocument.Parse(await response.Content.ReadAsStringAsync()))Check(response.StatusCode==HttpStatusCode.OK&&doc.RootElement.GetArrayLength()==500,"500 complete");
    f.Rows.Add(f.Valid("QA-500"));response=await client.GetAsync(path);Check((int)response.StatusCode==413&&!(await response.Content.ReadAsStringAsync()).Contains("QA-"),"501 rejected without partial rows");
    f.Rows=[f.Valid("safe")];f.BadSourceRow=new("SECRET",null,f.ClockValue,f.ClockValue,0);
    response=await client.GetAsync(path);Check(response.StatusCode==HttpStatusCode.ServiceUnavailable&&!(await response.Content.ReadAsStringAsync()).Contains("SECRET"),"bad source state fails closed");
    f.BadSourceRow=new("SECRET",null,null,f.ClockValue,2);Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable,"bad source null boundary");
    f.BadSourceRow=new("SECRET",null,f.ClockValue.AddSeconds(1),f.ClockValue.AddMinutes(1),2);Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable,"bad source future range");
    f.BadSourceRow=new("SECRET",null,DateTime.SpecifyKind(f.ClockValue,DateTimeKind.Utc),f.ClockValue,2);Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable,"mixed date domains rejected");f.BadSourceRow=null;
    Check((await client.PostAsync(path,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"no write route");
    var before=f.Reads;using var canceled=new CancellationTokenSource();canceled.Cancel();var propagated=false;
    try{await CurrentHandler.ReadAsync("QA",()=>f,()=>f,()=>f,canceled.Token);}catch(OperationCanceledException){propagated=true;}
    Check(propagated&&f.Reads==before,"cancellation propagated before source");
    Console.WriteLine($"PASS {checks} isolated MVC and fake-provider checks");
}
finally{await app.StopAsync();await app.DisposeAsync();}

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var actor=Request.Headers["X-QA-Actor"].ToString();if(actor.Length==0)return Task.FromResult(AuthenticateResult.NoResult());
        var claims=actor=="MISSING"?Array.Empty<Claim>():[new Claim(ClaimTypes.NameIdentifier,actor=="BLANK"?" ":actor)];
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims,Scheme.Name)),Scheme.Name)));
    }
}
sealed class Fixture:ICurrentPermission,ICurrentClock,ICurrentSource
{
    public bool GatePresent=true,ClockPresent=true,SourcePresent=true,Allow=true,FailGate,FailClock,FailRead,FailGateFactory,FailClockFactory,FailSourceFactory;
    public int GateResolves,ClockResolves,SourceResolves,ClockCalls,Reads,LastLimit; public string? Actor;public DateTime LastNow;
    public DateTime ClockValue=new(2026,12,3,12,0,0,DateTimeKind.Unspecified);
    public List<AnnouncementCandidate> Rows=[];public AnnouncementCandidate? BadSourceRow;
    public Task<CurrentAccess> AuthorizeFullAsync(string actor,CancellationToken ct){ct.ThrowIfCancellationRequested();Actor=actor;if(FailGate)throw new Exception("fake gate secret");return Task.FromResult(Allow?CurrentAccess.Full:CurrentAccess.Denied);}
    public DateTime Now(){ClockCalls++;if(FailClock)throw new Exception("fake clock secret");return ClockValue;}
    public Task<IReadOnlyList<AnnouncementCandidate>> ReadAsync(DateTime now,int limit,CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();Reads++;LastNow=now;LastLimit=limit;if(FailRead)throw new Exception("fake source secret");
        if(BadSourceRow is not null)return Task.FromResult<IReadOnlyList<AnnouncementCandidate>>([BadSourceRow]);
        return Task.FromResult<IReadOnlyList<AnnouncementCandidate>>(Rows.Where(r=>r.IssueState==2&&r.StartDate<=now&&r.EndDate>=now).Take(limit).ToArray());
    }
    public AnnouncementCandidate Valid(string caption)=>new(caption,null,ClockValue.AddHours(-1),ClockValue.AddHours(1),2);
    public void PopulateBoundaries()
    {
        var t=ClockValue;Rows=[new("same-start",null,t,t.AddMinutes(1),2),new("earlier",null,t.AddHours(-2),t.AddHours(2),2),
          new("at-start",null,t,t.AddMinutes(1),2),new("at-end",null,t,t,2),new("future",null,t.AddTicks(1),t.AddHours(1),2),
          new("expired",null,t.AddHours(-1),t.AddTicks(-1),2),new("missing-start",null,null,t,2),new("missing-end",null,t,null,2),
          new("draft",null,t,t,0),new("pending",null,t,t,1),new("unused",null,t,t,-1)];
    }
}
