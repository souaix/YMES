using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using System.Security.Claims;
using System.Text.Encodings.Web;
using MES.Api.Controllers;
using MES.Api.Data;
using MES.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;

var builder=WebApplication.CreateBuilder(new WebApplicationOptions { Args=[], EnvironmentName="Production" });
builder.Logging.ClearProviders(); builder.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,0));
var repository=DispatchProxy.Create<IMasterDataRepository, Sentinel>(); var spy=(Sentinel)(object)repository;
builder.Services.AddSingleton(repository);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});
builder.Services.AddAuthorization(); builder.Services.AddControllers().AddApplicationPart(typeof(MasterDataController).Assembly);
var app=builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers().RequireAuthorization(); await app.StartAsync();
try
{
    var address=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (!IPAddress.TryParse(address.Host,out var ip) || !IPAddress.IsLoopback(ip)) throw new Exception("loopback required");
    using var client=new HttpClient(new HttpClientHandler { UseProxy=false }) { BaseAddress=address,Timeout=TimeSpan.FromSeconds(10) };
    var product=new { productNo="QA-P",productVersion="01",productName="Synthetic",productType="QA",unitNo="EA",issueState=0,dataStamp=1 };
    var command=new { issueState=0,dataStamp=1 };
    var process=new { productionSegmentNo="QA-PS",processNo="QA-F",processVersionSelector="01" };
    var bom=new { componentType="MATERIAL",componentNo="QA-C",inputOperationNo="QA-OP",standardQty=1 };
    var actions=new (HttpMethod Method,string Path,object? Body)[] {
        (HttpMethod.Post,"/api/products",product),
        (HttpMethod.Put,"/api/products/QA-P/versions/01",product),
        (HttpMethod.Post,"/api/products/QA-P/versions/01/approve",command),
        (HttpMethod.Post,"/api/products/QA-P/versions/01/set-current",command),
        (HttpMethod.Post,"/api/products/QA-P/versions/01/new-version",null),
        (HttpMethod.Delete,"/api/products/QA-P/versions/01?issueState=0&dataStamp=1",null),
        (HttpMethod.Post,"/api/products/QA-P/versions/01/processes",process),
        (HttpMethod.Put,"/api/products/QA-P/versions/01/processes/QA-F/01",process),
        (HttpMethod.Delete,"/api/products/QA-P/versions/01/processes/QA-F/01?moTypeNo=0&productionSegmentNo=QA-PS",null),
        (HttpMethod.Post,"/api/products/QA-P/versions/01/bom",bom),
        (HttpMethod.Delete,"/api/products/QA-P/versions/01/bom/QA-B",null)
    };
    int passed=0,failed=0;
    void Check(bool ok,string name) { if(ok) { passed++; Console.WriteLine("PASS " + name); } else { failed++; Console.Error.WriteLine("FAIL " + name); } }
    async Task<HttpStatusCode> Send(HttpMethod method,string path,object? body,string? mode)
    {
        using var request=new HttpRequestMessage(method,path); if(body is not null) request.Content=JsonContent.Create(body);
        if(mode is not null) request.Headers.Add("X-QA-Actor",mode);
        using var response=await client.SendAsync(request); return response.StatusCode;
    }
    foreach(var mode in new string?[] { null,"missing","blank","empty","name","duplicate","duplicate-same","multiple" })
        foreach(var action in actions)
        {
            var before=spy.Calls; var status=await Send(action.Method,action.Path,action.Body,mode);
            Check(status==HttpStatusCode.Unauthorized && spy.Calls==before,$"{mode ?? "anonymous"} {action.Method} {action.Path}: 401, no call (got {(int)status}, delta {spy.Calls-before})");
        }
    foreach(var mode in new[] { "valid","unauth-first" })
        foreach(var action in actions)
        {
            var before=spy.Calls; var status=await Send(action.Method,action.Path,action.Body,mode);
            Check((status is HttpStatusCode.Created or HttpStatusCode.OK or HttpStatusCode.NoContent) && spy.Calls==before+1 && spy.LastActor=="QA-USER",$"{mode} {action.Method} {action.Path}: authenticated UserNo (got {(int)status})");
        }
    foreach(var path in new[] { "/api/products", "/api/products/QA-P/versions/01", "/api/products/QA-P/versions/01/processes", "/api/products/QA-P/versions/01/bom" })
    {
        var before=spy.Calls; var status=await Send(HttpMethod.Get,path,null,"name");
        Check(status==HttpStatusCode.OK && spy.Calls==before+1,"authenticated Name-only GET unchanged " + path);
    }
    Console.WriteLine($"{passed} passed, {failed} failed; true MVC + synthetic auth + memory spy; no DB");
    if(failed!=0) Environment.ExitCode=1;
}
finally { await app.StopAsync(); await app.DisposeAsync(); }

public class Sentinel : DispatchProxy
{
    public int Calls {get;private set;}
    public string? LastActor {get;private set;}
    protected override object? Invoke(MethodInfo? method,object?[]? args)
    {
        Calls++; args??=[];
        if(method!.Name is "CreateProduct" or "UpdateProduct" or "ApproveProduct" or "SetCurrentProduct" or "CreateProductVersion" or "DeleteProduct" or "AddProductProcess" or "UpdateProductProcess" or "DeleteProductProcess" or "AddBom" or "DeleteBom") LastActor=args[^1] as string;
        var product=new ProductDto { ProductNo="QA-P",ProductVersion="01",ProductName="Synthetic",ProductType="QA",UnitNo="EA" };
        return method.Name switch {
            "ListProducts" => Array.Empty<ProductDto>(),
            "GetProduct" or "CreateProduct" or "UpdateProduct" or "ApproveProduct" or "SetCurrentProduct" or "CreateProductVersion" => product,
            "GetProductProcesses" => Array.Empty<ProductProcessDto>(),
            "AddProductProcess" or "UpdateProductProcess" => new ProductProcessDto("QA-P","01",0,"QA-PS",0,"QA-F","01",null,false,false,false),
            "GetBom" => Array.Empty<ProductBomDto>(),
            "AddBom" => new ProductBomDto("QA-B","QA-P","01","MATERIAL","QA-C","QA-OP",1,"",false,0,""),
            "DeleteProduct" or "DeleteProductProcess" or "DeleteBom" => null,
            _ => throw new InvalidOperationException("Unexpected repository call " + method.Name)
        };
    }
}

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options,ILoggerFactory logger,UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options,logger,encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var mode=Request.Headers["X-QA-Actor"].ToString(); if(mode.Length==0) return Task.FromResult(AuthenticateResult.NoResult());
        Claim[] claims=mode switch {
            "valid" or "unauth-first" => [new(ClaimTypes.NameIdentifier,"QA-USER"),new(ClaimTypes.Name,"Display-only")],
            "blank" => [new(ClaimTypes.NameIdentifier,"   "),new(ClaimTypes.Name,"Display-only")],
            "empty" => [new(ClaimTypes.NameIdentifier,""),new(ClaimTypes.Name,"Display-only")],
            "name" => [new(ClaimTypes.Name,"Display-only")],
            "duplicate" => [new(ClaimTypes.NameIdentifier,"QA-USER"),new(ClaimTypes.NameIdentifier,"QA-OTHER")],
            "duplicate-same" => [new(ClaimTypes.NameIdentifier,"QA-USER"),new(ClaimTypes.NameIdentifier,"QA-USER")],
            "multiple" => [new(ClaimTypes.NameIdentifier,"QA-USER")], _=>[] };
        var identities=new List<ClaimsIdentity>();
        if(mode=="unauth-first") identities.Add(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"UNAUTH-CLAIM")]));
        identities.Add(new ClaimsIdentity(claims,Scheme.Name));
        if(mode=="multiple") identities.Add(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"QA-OTHER")],Scheme.Name));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identities),Scheme.Name)));
    }
}
