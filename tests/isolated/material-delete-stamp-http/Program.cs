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
builder.Logging.ClearProviders(); builder.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,0));
var spy=new PostgresMasterDataRepository(); builder.Services.AddSingleton(spy);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});
builder.Services.AddAuthorization(); builder.Services.AddControllers().AddApplicationPart(typeof(MaterialFeaturesController).Assembly);
var app=builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers().RequireAuthorization(); await app.StartAsync();
try
{
    var address=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if(!IPAddress.TryParse(address.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("loopback required");
    using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=address,Timeout=TimeSpan.FromSeconds(10)};
    var endpoints=new[] { "/api/materials/QA-MAT/properties/QA-P", "/api/materials/QA-MAT/vendors/QA-V" };
    int passed=0,failed=0;
    void Check(bool ok,string label){if(ok){passed++;Console.WriteLine("PASS "+label);}else{failed++;Console.Error.WriteLine("FAIL "+label);}}
    async Task<HttpStatusCode> Send(HttpMethod method,string path,string? identity)
    {
        using var request=new HttpRequestMessage(method,path);if(identity is not null)request.Headers.Add("X-QA-Actor",identity);
        using var response=await client.SendAsync(request);return response.StatusCode;
    }
    foreach(var endpoint in endpoints)
    {
        foreach(var suffix in new[]{"", "?dataStamp=", "?dataStamp=%20", "?dataStamp=abc", "?dataStamp=0&dataStamp=1", "?dataStamp=0&DataStamp=0"})
        {
            var before=spy.Calls;var status=await Send(HttpMethod.Delete,endpoint+suffix,"valid");
            Check(status==HttpStatusCode.BadRequest && spy.Calls==before,$"{endpoint} {suffix}: 400 no repository call (got {(int)status}, delta {spy.Calls-before})");
        }
        foreach(var (text,expected) in new[]{("0",0),("1",1),("-1",-1)})
        {
            var before=spy.Calls;var status=await Send(HttpMethod.Delete,endpoint+"?dataStamp="+text,"valid");
            Check(status==HttpStatusCode.NoContent && spy.Calls==before+1 && spy.LastStamp==expected && spy.LastActor=="QA-USER",$"{endpoint}: explicit {text} reaches repository unchanged");
        }
        var calls=spy.Calls;
        Check(await Send(HttpMethod.Delete,endpoint+"?dataStamp=0",null)==HttpStatusCode.Unauthorized && spy.Calls==calls,$"{endpoint}: anonymous rejected");
        Check(await Send(HttpMethod.Delete,endpoint+"?dataStamp=0","name")==HttpStatusCode.Unauthorized && spy.Calls==calls,$"{endpoint}: missing actor rejected");
    }
    foreach(var path in new[]{"/api/materials/QA-MAT/properties","/api/materials/QA-MAT/vendors"})
    {
        var before=spy.Calls;var status=await Send(HttpMethod.Get,path,"name");
        Check(status==HttpStatusCode.OK && spy.Calls==before+1,"GET unchanged "+path);
    }
    Console.WriteLine($"{passed} passed, {failed} failed; real MVC + memory spy; no DB");
    if(failed!=0)Environment.ExitCode=1;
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
