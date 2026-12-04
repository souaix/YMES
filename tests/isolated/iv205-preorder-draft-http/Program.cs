using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using YMes.Api.Inventory;

var builder=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});
builder.Logging.ClearProviders();builder.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,0));
builder.Services.AddSingleton<Fixture>();
builder.Services.AddTransient<IPreOrderDraftReadSource>(s=>s.GetRequiredService<Fixture>().Present?s.GetRequiredService<Fixture>():null!);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});
builder.Services.AddAuthorization();builder.Services.AddControllers();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try{
    var address=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if(!IPAddress.TryParse(address.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("loopback required");
    using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=address};
    var f=app.Services.GetRequiredService<Fixture>();var count=0;
    void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);count++;}
    const string root="/api/inventory/pre-order/drafts";
    foreach(var p in new[]{root,root+"/details"})Check((await client.GetAsync(p)).StatusCode==HttpStatusCode.Unauthorized && f.Reads==0,"anonymous "+p);
    client.DefaultRequestHeaders.Add("X-QA","yes");
    foreach(var p in new[]{root+"?preOrderNo=",root+"?preOrderNo=%20",root+"?preOrderNo=A&preOrderNo=B",root+"?preOrderNo=A%00B",root+"?preOrderNo="+new string('A',21),root+"?page=0",root+"?page=10001",root+"?pageSize=101",root+"?page=1&page=2",root+"?additionalXml=any",root+"/details",root+"/details?preOrderNo=A&preOrderNo=B",root+"/details?preOrderNo=A&materialNo=X"})
    {var before=f.Reads;Check((await client.GetAsync(p)).StatusCode==HttpStatusCode.BadRequest && f.Reads==before,"invalid "+p);}
    f.Present=false;Check((await client.GetAsync(root)).StatusCode==HttpStatusCode.ServiceUnavailable && f.Reads==0,"missing source");f.Present=true;
    var response=await client.GetAsync(root+"?preOrderNo=%20A%2F%25a%20&page=2&pageSize=1");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())){var item=json.RootElement.GetProperty("items")[0];Check(response.StatusCode==HttpStatusCode.OK && item.GetProperty("preOrderNo").GetString()==" A/%a " && item.GetProperty("state").GetInt32()==0 && item.GetProperty("dataStamp").ValueKind==JsonValueKind.Null && item.GetProperty("createDate").ValueKind==JsonValueKind.Null,"header exact key and nullable fields");}
    Check(f.Key==" A/%a " && f.Page is {Page:2,PageSize:1,Offset:1,Limit:2} && response.Headers.CacheControl?.NoStore==true,"exact query, bounded and no-store");
    response=await client.GetAsync(root+"/details?preOrderNo=%20A%2F%25a%20&pageSize=1");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())){var item=json.RootElement.GetProperty("items")[0];Check(response.StatusCode==HttpStatusCode.OK && item.GetProperty("preOrderNo").GetString()==" A/%a " && item.GetProperty("qty").GetString()=="99999999.99999999" && item.GetProperty("dataStamp").ValueKind==JsonValueKind.Null && json.RootElement.GetProperty("hasMore").GetBoolean(),"detail exact key, precision and hasMore");}
    foreach(var fault in new[]{"wrong-key","wrong-state","unsorted","duplicate","over-limit","throw","utc-date"}) {f.Fault=fault;var q=fault=="wrong-key"?"?preOrderNo=A&pageSize=1":"?pageSize=1";Check((await client.GetAsync(root+q)).StatusCode==HttpStatusCode.ServiceUnavailable,"bad header "+fault);}
    foreach(var fault in new[]{"wrong-key","wrong-state","unsorted","duplicate","over-limit","utc-date"}) {f.Fault=fault;Check((await client.GetAsync(root+"/details?preOrderNo=A&pageSize=1")).StatusCode==HttpStatusCode.ServiceUnavailable,"bad detail "+fault);}
    f.Fault="";Check((await client.PostAsync(root,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"no write route");
    foreach(var field in new[]{"HeaderSql","DetailSql"}) {
        var sql=(string)typeof(Iv205PostgresPreOrderDraftSource).GetField(field,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)!.GetRawConstantValue()!;
        Check(sql.Contains("LIMIT @limit OFFSET @offset") && sql.Contains("@ticket") && sql.Contains("state=0") && sql.Contains("COLLATE pg_catalog.\"C\"") && !sql.Contains("INSERT ",StringComparison.OrdinalIgnoreCase) && !sql.Contains("UPDATE ",StringComparison.OrdinalIgnoreCase) && !sql.Contains("DELETE ",StringComparison.OrdinalIgnoreCase),"SQL shape "+field);
        if(field=="DetailSql")Check(sql.Contains("INNER JOIN") && sql.Contains("b.state=0"),"detail scoped to draft parent");
    }
    Console.WriteLine($"PASS {count} synthetic MVC/HTTP and static SQL checks");
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()=>Task.FromResult(Request.Headers.ContainsKey("X-QA")?AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"QA")],Scheme.Name)),Scheme.Name)):AuthenticateResult.NoResult());
}
sealed class Fixture:IPreOrderDraftReadSource
{
    public bool Present=true;public int Reads;public string? Key;public PreOrderDraftReadPage? Page;public string Fault="";
    public Task<IReadOnlyList<PreOrderDraftHeader>> HeadersAsync(string? key,PreOrderDraftReadPage page,CancellationToken ct){
        Reads++;Key=key;Page=page;if(Fault=="throw")throw new Exception();
        PreOrderDraftHeader row(string no)=>new(Fault=="wrong-key"?"OTHER":no,Fault=="wrong-state"?2:0,"RAW",null,null,Fault=="utc-date"?DateTime.UtcNow:null,null,null,null,null);
        var a=key??"A";IReadOnlyList<PreOrderDraftHeader> rows=Fault switch{"unsorted"=>[row("B"),row("A")],"duplicate"=>[row("A"),row("A")],"over-limit"=>[row("A"),row("B"),row("C")],_=>[row(a)]};return Task.FromResult(rows);
    }
    public Task<IReadOnlyList<PreOrderDraftDetail>> DetailsAsync(string key,PreOrderDraftReadPage page,CancellationToken ct){
        Reads++;Key=key;Page=page;
        PreOrderDraftDetail row(string no)=>new(Fault=="wrong-key"?"OTHER":key,no,"EA",99999999.99999999m,null,Fault=="utc-date"?DateTime.UtcNow:null,null,null,null,Fault=="wrong-state"?2:0);
        IReadOnlyList<PreOrderDraftDetail> rows=Fault switch{"unsorted"=>[row("B"),row("A")],"duplicate"=>[row("A"),row("A")],"over-limit"=>[row("A"),row("B"),row("C")],_=>[row("A"),row("B")]};return Task.FromResult(rows);
    }
}
