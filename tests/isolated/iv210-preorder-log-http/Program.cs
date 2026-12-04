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
builder.Services.AddTransient<IPreOrderLogSource>(s=>s.GetRequiredService<Fixture>().Present?s.GetRequiredService<Fixture>():null!);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});
builder.Services.AddAuthorization();builder.Services.AddControllers();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try{
    var address=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if(!IPAddress.TryParse(address.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("loopback required");
    using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=address};
    var f=app.Services.GetRequiredService<Fixture>();var count=0;
    void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);count++;}
    const string root="/api/inventory/pre-order/logs";
    foreach(var path in new[]{root,root+"/details"})Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.Unauthorized && f.Reads==0,"anonymous "+path);
    client.DefaultRequestHeaders.Add("X-QA","yes");
    foreach(var path in new[]{root+"?preOrderNo=",root+"?preOrderNo=A&preOrderNo=B",root+"?inventoryNo=%20",root+"?preOrderNo=A%00B",root+"?preOrderNo="+new string('A',21),root+"?state=5",root+"?state=0&state=1",root+"?page=0",root+"?pageSize=101",root+"?createFrom=2026-02-30",root+"?createFrom=2026-01-01&createFrom=2026-02-01",root+"?invFrom=2026-12-02&invTo=2026-12-01",root+"?createFrom=3001-01-01",root+"?additionalXml=anything",root+"/details",root+"/details?preOrderNo=A&preOrderNo=B",root+"/details?preOrderNo=A&state=2"})
    {var before=f.Reads;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.BadRequest && f.Reads==before,"invalid "+path);}
    f.Present=false;Check((await client.GetAsync(root)).StatusCode==HttpStatusCode.ServiceUnavailable && f.Reads==0,"missing source");f.Present=true;
    var response=await client.GetAsync(root+"?preOrderNo=%20A%2F%25a%20&inventoryNo=RAW&state=4&page=2&pageSize=1");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())){var item=json.RootElement.GetProperty("items")[0];Check(response.StatusCode==HttpStatusCode.OK && item.GetProperty("preOrderNo").GetString()==" A/%a " && item.GetProperty("state").GetInt32()==4 && item.GetProperty("confirmDate").ValueKind==JsonValueKind.Null,"exact filters, used state and nullable confirmDate");}
    Check(f.Query is {PreOrderNo:" A/%a ",InventoryNo:"RAW",State:4,Page:{Page:2,PageSize:1,Offset:1,Limit:2}} && response.Headers.CacheControl?.NoStore==true,"unmodified keys and bounded page");
    foreach(var n in new[]{0,1,2,3,4})Check((await client.GetAsync(root+"?state="+n)).StatusCode==HttpStatusCode.OK,"allowed state "+n);
    f.Fault="other-state";response=await client.GetAsync(root);
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync()))Check(response.StatusCode==HttpStatusCode.OK && json.RootElement.GetProperty("items")[0].GetProperty("state").GetInt32()==5,"unfiltered source state retained");f.Fault="";
    response=await client.GetAsync(root+"?createFrom=2026-01-01");
    Check(response.StatusCode==HttpStatusCode.OK && f.Query?.CreateFrom==new DateTime(2026,1,1) && f.Query?.CreateThrough==new DateTime(3000,1,1,23,59,59),"create start default end");
    response=await client.GetAsync(root+"?createTo=2026-12-31");
    Check(response.StatusCode==HttpStatusCode.OK && f.Query?.CreateFrom==new DateTime(2000,1,1) && f.Query?.CreateThrough==new DateTime(2026,12,31,23,59,59),"create end default start");
    response=await client.GetAsync(root+"?invFrom=2026-01-01");
    Check(response.StatusCode==HttpStatusCode.OK && f.Query?.InvFrom==new DateTime(2026,1,1) && f.Query?.InvThrough==new DateTime(3000,1,1,23,59,59),"INV start default end");
    response=await client.GetAsync(root+"?invTo=2026-12-31");
    Check(response.StatusCode==HttpStatusCode.OK && f.Query?.InvFrom==new DateTime(2000,1,1) && f.Query?.InvThrough==new DateTime(2026,12,31,23,59,59),"INV end default start");
    response=await client.GetAsync(root+"/details?preOrderNo=%20A%2F%25a%20&pageSize=1");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())){var item=json.RootElement.GetProperty("items")[0];Check(response.StatusCode==HttpStatusCode.OK && item.GetProperty("preOrderNo").GetString()==" A/%a " && item.GetProperty("qty").GetString()=="99999999.99999999" && json.RootElement.GetProperty("hasMore").GetBoolean(),"details exact key precision and hasMore");}
    foreach(var fault in new[]{"wrong-ticket","wrong-inventory","wrong-state","unsorted","duplicate","over-limit","throw","utc-date"}){f.Fault=fault;var q=fault is "wrong-ticket" or "wrong-inventory" or "wrong-state"?"?preOrderNo=A&inventoryNo=RAW&state=2&pageSize=1":"?pageSize=1";Check((await client.GetAsync(root+q)).StatusCode==HttpStatusCode.ServiceUnavailable,"bad header "+fault);}
    f.Fault="inv-unmatched";Check((await client.GetAsync(root+"?invFrom=2026-01-01")).StatusCode==HttpStatusCode.ServiceUnavailable,"transaction date mismatch");
    f.Fault="create-null";Check((await client.GetAsync(root+"?createFrom=2026-01-01")).StatusCode==HttpStatusCode.ServiceUnavailable,"null creation date cannot pass filter");
    foreach(var fault in new[]{"wrong-ticket","unsorted","duplicate","over-limit"}){f.Fault=fault;Check((await client.GetAsync(root+"/details?preOrderNo=A&pageSize=1")).StatusCode==HttpStatusCode.ServiceUnavailable,"bad detail "+fault);}
    f.Fault="";Check((await client.PostAsync(root,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"no write route");
    foreach(var field in new[]{"HeaderSql","DetailSql"}){
        var sql=(string)typeof(Iv210PostgresPreOrderLogSource).GetField(field,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)!.GetRawConstantValue()!;
        Check(sql.Contains("LIMIT @limit OFFSET @offset") && sql.Contains("@ticket") && sql.Contains("COLLATE pg_catalog.\"C\"") && !sql.Contains("INSERT ",StringComparison.OrdinalIgnoreCase) && !sql.Contains("UPDATE ",StringComparison.OrdinalIgnoreCase) && !sql.Contains("DELETE ",StringComparison.OrdinalIgnoreCase),"SQL shape "+field);
        if(field=="HeaderSql")Check(sql.Contains("tblinvtransactionlog") && sql.Contains("source=4") && sql.Contains("EXISTS") && sql.Contains("@invfrom") && sql.Contains("@invthrough"),"INV date uses source-4 log");
        if(field=="DetailSql")Check(sql.Contains("INNER JOIN") && !sql.Contains("b.state=0"),"details include non-draft");
    }
    Console.WriteLine($"PASS {count} synthetic MVC/HTTP and static SQL checks");
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()=>Task.FromResult(Request.Headers.ContainsKey("X-QA")?AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"QA")],Scheme.Name)),Scheme.Name)):AuthenticateResult.NoResult());
}
sealed class Fixture:IPreOrderLogSource
{
    public bool Present=true;public int Reads;public PreOrderLogQuery? Query;public string Fault="";
    public Task<IReadOnlyList<PreOrderLogHeader>> HeadersAsync(PreOrderLogQuery q,CancellationToken ct){
        Reads++;Query=q;if(Fault=="throw")throw new Exception();
        PreOrderLogHeader row(string no)=>new(Fault=="wrong-ticket"?"OTHER":no,Fault=="wrong-inventory"?"OTHER":q.InventoryNo??"RAW",
            Fault=="wrong-state"?3:Fault=="other-state"?5:q.State??2,null,null,null,
            Fault=="utc-date"?DateTime.UtcNow:Fault=="create-null"?null:new DateTime(2026,6,1,12,0,0),Fault!="inv-unmatched");
        var a=q.PreOrderNo??"A";IReadOnlyList<PreOrderLogHeader> rows=Fault switch{"unsorted"=>[row("B"),row("A")],"duplicate"=>[row("A"),row("A")],"over-limit"=>[row("A"),row("B"),row("C")],_=>[row(a)]};
        return Task.FromResult(rows);
    }
    public Task<IReadOnlyList<PreOrderLogDetail>> DetailsAsync(string key,PreOrderLogPage page,CancellationToken ct){
        Reads++;PreOrderLogDetail row(string no)=>new(Fault=="wrong-ticket"?"OTHER":key,no,"EA",99999999.99999999m);
        IReadOnlyList<PreOrderLogDetail> rows=Fault switch{"unsorted"=>[row("B"),row("A")],"duplicate"=>[row("A"),row("A")],"over-limit"=>[row("A"),row("B"),row("C")],_=>[row("A"),row("B")]};return Task.FromResult(rows);
    }
}
