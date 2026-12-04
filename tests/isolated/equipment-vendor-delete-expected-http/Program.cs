using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using MES.Api.Controllers;
using MES.Api.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;

var builder=WebApplication.CreateBuilder(new WebApplicationOptions { Args=[],EnvironmentName="Production" });
builder.Logging.ClearProviders();builder.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,0));
var spy=new PostgresEquipmentVendorRepository();builder.Services.AddSingleton(spy);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});
builder.Services.AddAuthorization();builder.Services.AddControllers().AddApplicationPart(typeof(EquipmentVendorsController).Assembly);
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers().RequireAuthorization();await app.StartAsync();
try
{
    var address=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if(!IPAddress.TryParse(address.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("loopback required");
    using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=address,Timeout=TimeSpan.FromSeconds(10)};
    var cases=new[]{(Path:"/api/equipment/vendors/QA-V?x=1",HasState:true),(Path:"/api/equipment/vendors/QA-V/contactors/QA-C?x=1",HasState:false)};
    int passed=0,failed=0;
    void Check(bool ok,string label){if(ok){passed++;Console.WriteLine("PASS "+label);}else{failed++;Console.Error.WriteLine("FAIL "+label);}}
    async Task<HttpStatusCode> Send(HttpMethod method,string path,string? identity)
    {
        using var request=new HttpRequestMessage(method,path);if(identity is not null)request.Headers.Add("X-QA-Actor",identity);
        using var response=await client.SendAsync(request);return response.StatusCode;
    }
    foreach(var item in cases)
    {
        var statePart=item.HasState?"&issueState=0":"";
        foreach(var stamp in new[]{"", "&dataStamp=", "&dataStamp=%20", "&dataStamp=abc", "&dataStamp=0&dataStamp=1", "&dataStamp=0&DataStamp=0"})
        {
            var before=spy.Calls;var status=await Send(HttpMethod.Delete,item.Path+statePart+stamp,"valid");
            Check(status==HttpStatusCode.BadRequest && spy.Calls==before,$"{item.Path} stamp {stamp}: 400 no call (got {(int)status}, delta {spy.Calls-before})");
        }
        if(item.HasState)
            foreach(var state in new[]{"", "&issueState=", "&issueState=%20", "&issueState=abc", "&issueState=0&issueState=1", "&issueState=0&IssueState=0"})
            {
                var before=spy.Calls;var status=await Send(HttpMethod.Delete,item.Path+"&dataStamp=0"+state,"valid");
                Check(status==HttpStatusCode.BadRequest && spy.Calls==before,$"{item.Path} state {state}: 400 no call (got {(int)status}, delta {spy.Calls-before})");
            }
        foreach(var (text,expected) in new[]{("0",0L),("1",1L),("-1",-1L)})
        {
            var before=spy.Calls;var status=await Send(HttpMethod.Delete,item.Path+statePart+"&dataStamp="+text,"valid");
            Check(status==HttpStatusCode.NoContent && spy.Calls==before+1 && spy.Stamp==expected && (!item.HasState||spy.State==0),$"{item.Path} explicit stamp {text} forwarded");
        }
        if(item.HasState)
            foreach(var state in new[]{-1,1,2})
            {
                var before=spy.Calls;var status=await Send(HttpMethod.Delete,item.Path+"&dataStamp=0&issueState="+state,"valid");
                Check(status==HttpStatusCode.NoContent && spy.Calls==before+1 && spy.State==state && spy.Stamp==0,$"{item.Path} explicit state {state} forwarded");
            }
        var calls=spy.Calls;
        Check(await Send(HttpMethod.Delete,item.Path+statePart+"&dataStamp=0",null)==HttpStatusCode.Unauthorized && spy.Calls==calls,$"{item.Path}: anonymous rejected");
        Check(await Send(HttpMethod.Delete,item.Path+statePart+"&dataStamp=0","name")==HttpStatusCode.Unauthorized && spy.Calls==calls,$"{item.Path}: missing actor rejected");
    }
    foreach(var path in new[]{"/api/equipment/vendors","/api/equipment/vendors/QA-V/contactors"})
    {
        var before=spy.Calls;var status=await Send(HttpMethod.Get,path,"name");
        Check(status==HttpStatusCode.OK && spy.Calls==before+1,"authenticated Name-only GET unchanged "+path);
    }
    const string approve="/api/equipment/vendors/QA-V/approve?x=1";
    foreach(var stamp in new[]{"", "&dataStamp=", "&dataStamp=%20", "&dataStamp=abc", "&dataStamp=0&dataStamp=1", "&dataStamp=0&DataStamp=0"})
    {
        var before=spy.Calls;var status=await Send(HttpMethod.Post,approve+stamp,"valid");
        Check(status==HttpStatusCode.BadRequest && spy.Calls==before,$"approve stamp {stamp}: 400 no call (got {(int)status}, delta {spy.Calls-before})");
    }
    foreach(var (text,expected) in new[]{("0",0L),("1",1L),("-1",-1L)})
    {
        var before=spy.Calls;var status=await Send(HttpMethod.Post,approve+"&dataStamp="+text,"valid");
        Check(status==HttpStatusCode.NoContent && spy.Calls==before+1 && spy.Stamp==expected && spy.Actor=="QA-USER",$"approve explicit stamp {text} and actor forwarded");
    }
    var beforeApprove=spy.Calls;
    Check(await Send(HttpMethod.Post,approve+"&dataStamp=0",null)==HttpStatusCode.Unauthorized && spy.Calls==beforeApprove,"approve anonymous rejected");
    Check(await Send(HttpMethod.Post,approve+"&dataStamp=0","name")==HttpStatusCode.Unauthorized && spy.Calls==beforeApprove,"approve missing actor rejected");
    async Task<HttpStatusCode> SendJson(HttpMethod method,string path,string json,string? identity="valid")
    {
        using var request=new HttpRequestMessage(method,path){Content=new StringContent(json,System.Text.Encoding.UTF8,"application/json")};
        if(identity is not null)request.Headers.Add("X-QA-Actor",identity);
        using var response=await client.SendAsync(request);return response.StatusCode;
    }
    foreach(var item in new[]{(Put:"/api/equipment/vendors/QA-V",Post:"/api/equipment/vendors",Prefix:"\"vendorNo\":\"QA-V\",\"vendorName\":\"QA Name\""),
                              (Put:"/api/equipment/vendors/QA-V/contactors/QA-C",Post:"/api/equipment/vendors/QA-V/contactors",Prefix:"\"vendorNo\":\"QA-V\",\"contactorName\":\"QA-C\"")})
    {
        foreach(var fragment in new[]{"",",\"dataStamp\":null",",\"dataStamp\":\"\"",",\"dataStamp\":\"abc\"",",\"dataStamp\":9223372036854775808",",\"dataStamp\":0,\"dataStamp\":1",",\"dataStamp\":0,\"DataStamp\":0",",\"dataStamp\":0,\"\\u0064ataStamp\":1",",\"dataStampCount\":1",",\"dataStamp\":0,\"dataStamp\":1,\"dataStampCount\":1"})
        {
            var before=spy.Calls;var status=await SendJson(HttpMethod.Put,item.Put,"{"+item.Prefix+fragment+"}");
            Check(status==HttpStatusCode.BadRequest && spy.Calls==before,$"PUT {item.Put} {fragment}: 400 no call (got {(int)status}, delta {spy.Calls-before})");
        }
        foreach(var (fragment,expected) in new[]{(",\"dataStamp\":0",0L),(",\"dataStamp\":1",1L),(",\"dataStamp\":-1",-1L),(",\"DataStamp\":\"1\"",1L)})
        {
            var before=spy.Calls;var status=await SendJson(HttpMethod.Put,item.Put,"{"+item.Prefix+fragment+"}");
            Check(status==HttpStatusCode.OK && spy.Calls==before+1 && spy.Stamp==expected && spy.Actor=="QA-USER",$"PUT {item.Put} {fragment}: existing JSON number behavior");
        }
        var callsBefore=spy.Calls;
        Check(await SendJson(HttpMethod.Post,item.Post,"{"+item.Prefix+"}")==HttpStatusCode.OK && spy.Calls==callsBefore+1,"POST missing stamp remains accepted "+item.Post);
        callsBefore=spy.Calls;
        Check(await SendJson(HttpMethod.Put,item.Put,"{"+item.Prefix+",\"dataStamp\":0}",null)==HttpStatusCode.Unauthorized && spy.Calls==callsBefore,"PUT anonymous rejected "+item.Put);
    }
    Console.WriteLine($"{passed} passed, {failed} failed; real MVC + memory spy; no DB");if(failed!=0)Environment.ExitCode=1;
}
finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var mode=Request.Headers["X-QA-Actor"].ToString();if(mode.Length==0)return Task.FromResult(AuthenticateResult.NoResult());
        Claim[] claims=mode=="valid"?[new(ClaimTypes.NameIdentifier,"QA-USER")]:[new(ClaimTypes.Name,"display-only")];
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims,Scheme.Name)),Scheme.Name)));
    }
}
