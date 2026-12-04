using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using MES.Api.Controllers;
using MES.Api.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;

var builder=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});
builder.Logging.ClearProviders();builder.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,0));
builder.Services.AddSingleton<PostgresSmdRepository>();builder.Services.AddSingleton<PostgresSmdAreaInventoryRepository>();builder.Services.AddSingleton<PostgresSmdAreaBasisRepository>();builder.Services.AddSingleton<PostgresSmdFactoryBasisRepository>();builder.Services.AddSingleton<PostgresSmdLocatorBasisRepository>();
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});builder.Services.AddAuthorization();builder.Services.AddControllers().AddApplicationPart(typeof(SmdController).Assembly);
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers().RequireAuthorization();await app.StartAsync();
try
{
    var address=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if(!IPAddress.TryParse(address.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("loopback required");
    using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=address,Timeout=TimeSpan.FromSeconds(10)};
    var cases=new (HttpMethod Method,string Base,bool HasState,object? Body)[] {
        (HttpMethod.Put,"/api/smd/locator-basis/item?inventoryNo=QA-I&locatorNo=QA-L",true,new {inventoryNo="QA-I",locatorNo="QA-L"}),
        (HttpMethod.Put,"/api/smd/factory-basis/QA-F?x=1",true,new {factoryNo="QA-F"}),
        (HttpMethod.Put,"/api/smd/area-inventories/QA-A/QA-I?x=1",false,new {baseAreaNo="QA-B",defaultInv=0}),
        (HttpMethod.Put,"/api/smd/computer-areas/QA-C/QA-F?x=1",false,new {areas=new[]{"QA-A"}}),
        (HttpMethod.Put,"/api/smd/pd-line-basis/QA-P?x=1",true,new {pdLineNo="QA-P",pdLineName="QA",pdLineStatus=0})
    };
    int passed=0,failed=0;
    void Check(bool ok,string label){if(ok){passed++;Console.WriteLine("PASS "+label);}else{failed++;Console.Error.WriteLine("FAIL "+label);}}
    async Task<HttpStatusCode> Send(HttpMethod method,string path,object? body,string? identity)
    {
        using var request=new HttpRequestMessage(method,path);if(identity is not null)request.Headers.Add("X-QA-Actor",identity);if(body is not null)request.Content=JsonContent.Create(body);
        using var response=await client.SendAsync(request);return response.StatusCode;
    }
    foreach(var item in cases)
    {
        var statePart=item.HasState?"&issueState=0":"";
        foreach(var stamp in new[]{"", "&dataStamp=", "&dataStamp=%20", "&dataStamp=abc", "&dataStamp=0&dataStamp=1", "&dataStamp=0&DataStamp=0"})
        {
            var before=Spy.Calls;var status=await Send(item.Method,item.Base+statePart+stamp,item.Body,"valid");
            Check(status==HttpStatusCode.BadRequest && Spy.Calls==before,$"{item.Method} {item.Base} stamp {stamp}: 400 no call (got {(int)status}, delta {Spy.Calls-before})");
        }
        if(item.HasState)
            foreach(var state in new[]{"", "&issueState=", "&issueState=%20", "&issueState=abc", "&issueState=0&issueState=1", "&issueState=0&IssueState=0"})
            {
                var before=Spy.Calls;var status=await Send(item.Method,item.Base+"&dataStamp=0"+state,item.Body,"valid");
                Check(status==HttpStatusCode.BadRequest && Spy.Calls==before,$"{item.Method} {item.Base} state {state}: 400 no call (got {(int)status}, delta {Spy.Calls-before})");
            }
        foreach(var (text,expected) in new[]{("0",0L),("1",1L),("-1",-1L)})
        {
            var before=Spy.Calls;var status=await Send(item.Method,item.Base+statePart+"&dataStamp="+text,item.Body,"valid");
            Check(status is HttpStatusCode.NoContent or HttpStatusCode.OK && Spy.Calls==before+1 && Spy.Stamp==expected && (!item.HasState||Spy.State==0),$"{item.Method} {item.Base} explicit stamp {text} passes unchanged");
        }
        if(item.HasState)
            foreach(var state in new[]{-1,1})
            {
                var before=Spy.Calls;var status=await Send(item.Method,item.Base+"&dataStamp=0&issueState="+state,item.Body,"valid");
                Check(status is HttpStatusCode.NoContent or HttpStatusCode.OK && Spy.Calls==before+1 && Spy.State==state && Spy.Stamp==0,$"{item.Base}: explicit state {state} passes unchanged");
            }
        var calls=Spy.Calls;
        Check(await Send(item.Method,item.Base+statePart+"&dataStamp=0",item.Body,null)==HttpStatusCode.Unauthorized && Spy.Calls==calls,$"{item.Base}: anonymous denied");
        var nameStatus=await Send(item.Method,item.Base+statePart+"&dataStamp=0",item.Body,"name");
        Check(nameStatus is HttpStatusCode.NoContent or HttpStatusCode.OK && Spy.Calls==calls+1,$"{item.Base}: existing authenticated name-only flow unchanged");
    }
    foreach(var path in new[]{"/api/smd/locator-basis","/api/smd/factory-basis","/api/smd/areas","/api/smd/pd-line-basis","/api/smd/area-inventories","/api/smd/computer-areas"})
    {
        var before=Spy.Calls;var status=await Send(HttpMethod.Get,path,null,"valid");
        Check(status==HttpStatusCode.OK && Spy.Calls==before+1,"GET unchanged "+path);
    }
    Console.WriteLine($"{passed} passed, {failed} failed; real MVC + synthetic auth + memory spies; no DB");if(failed!=0)Environment.ExitCode=1;
}
finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var mode=Request.Headers["X-QA-Actor"].ToString();
        if(mode is not ("valid" or "name"))return Task.FromResult(AuthenticateResult.NoResult());
        Claim[] claims=mode=="valid"?[new(ClaimTypes.NameIdentifier,"QA-USER")]:[new(ClaimTypes.Name,"display-only")];
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims,Scheme.Name)),Scheme.Name)));
    }
}
