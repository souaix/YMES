using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using YMes.Api.Inventory;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton<Fixture>();
builder.Services.AddTransient<IRawInventoryReadSource>(s => s.GetRequiredService<Fixture>().Present ? s.GetRequiredService<Fixture>() : null!);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => { });
builder.Services.AddAuthorization(); builder.Services.AddControllers();
var app = builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
await app.StartAsync();
try {
    var address = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (!IPAddress.TryParse(address.Host, out var ip) || !IPAddress.IsLoopback(ip)) throw new Exception("not loopback");
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = address };
    var f = app.Services.GetRequiredService<Fixture>(); var count=0;
    void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);count++;}
    const string root="/api/inventory/raw-inventory";
    foreach(var p in new[]{root,root+"/locations",root+"/lookups/inventories"})
        Check((await client.GetAsync(p)).StatusCode==HttpStatusCode.Unauthorized && f.Reads==0,"anonymous denied "+p);
    client.DefaultRequestHeaders.Add("X-QA","yes");
    foreach(var p in new[]{root,root+"?inventoryNo=",root+"?inventoryNo=%20",root+"?inventoryNo=A&inventoryNo=B",root+"?inventoryNo=A&page=0",root+"?inventoryNo=A&page=10001",root+"?inventoryNo=A&pageSize=101",root+"?inventoryNo=A&page=1&page=2",root+"?inventoryNo=A%00B",root+"?inventoryNo="+new string('A',21),root+"/locations?inventoryNo=A",root+"/locations?inventoryNo=A&materialNo=X&materialNo=Y",root+"/lookups/inventories?pageSize=0"})
    { var before=f.Reads;Check((await client.GetAsync(p)).StatusCode==HttpStatusCode.BadRequest && f.Reads==before,"invalid query "+p); }
    f.Present=false;Check((await client.GetAsync(root+"?inventoryNo=A")).StatusCode==HttpStatusCode.ServiceUnavailable && f.Reads==0,"missing source");f.Present=true;
    var response=await client.GetAsync(root+"?inventoryNo=%20A%2F%25a%20&page=2&pageSize=1");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())) {
        var item=json.RootElement.GetProperty("items")[0];
        Check(response.StatusCode==HttpStatusCode.OK && item.GetProperty("inventoryNo").GetString()==" A/%a " && item.GetProperty("curQty").GetString()=="99999999.99999999","exact key and decimal text");
        Check(json.RootElement.GetProperty("hasMore").GetBoolean() && json.RootElement.GetProperty("page").GetInt32()==2,"pagination and hasMore");
    }
    Check(f.Key==" A/%a " && f.Page is { Page:2,PageSize:1,Offset:1,Limit:2 } && response.Headers.CacheControl?.NoStore==true,"source gets unmodified key and bounded page; no-store");
    response=await client.GetAsync(root+"/locations?inventoryNo=A&materialNo=x%2F%25");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())) {
        var item=json.RootElement.GetProperty("items")[0];
        Check(response.StatusCode==HttpStatusCode.OK && item.GetProperty("materialNo").GetString()=="x/%" && item.GetProperty("materialName").ValueKind==JsonValueKind.Null && item.GetProperty("expireDate").ValueKind==JsonValueKind.Null && item.GetProperty("inputDate").GetString()=="2026-12-04T12:34:56","location exact key, left join nulls and date time");
    }
    response=await client.GetAsync(root+"/lookups/inventories?pageSize=1");
    Check(response.StatusCode==HttpStatusCode.OK && f.Page is { PageSize:1,Limit:2 },"lookup bounded");
    foreach(var fault in new[]{"wrong-key","zero-qty","unsorted","duplicate","over-limit","throw"}) {
        f.Fault=fault;var status=(await client.GetAsync(root+"?inventoryNo=A&pageSize=1")).StatusCode;
        Check(status==HttpStatusCode.ServiceUnavailable,"bad source rejected "+fault);
    }
    f.Fault="wrong-lookup-state";Check((await client.GetAsync(root+"/lookups/inventories")).StatusCode==HttpStatusCode.ServiceUnavailable,"wrong lookup state rejected");
    f.Fault="wrong-location-key";Check((await client.GetAsync(root+"/locations?inventoryNo=A&materialNo=X")).StatusCode==HttpStatusCode.ServiceUnavailable,"wrong location key rejected");
    f.Fault="utc-date";Check((await client.GetAsync(root+"/locations?inventoryNo=A&materialNo=X")).StatusCode==HttpStatusCode.ServiceUnavailable,"timezone invention rejected");
    f.Fault="";Check((await client.PostAsync(root,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"no write route");
    foreach(var field in new[]{"LookupSql","StockSql","LocationsSql"}) {
        var sql=(string)typeof(Iv201PostgresReadSource).GetField(field,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)!.GetRawConstantValue()!;
        Check(sql.Contains("LIMIT @limit OFFSET @offset",StringComparison.Ordinal) && sql.Contains("COLLATE pg_catalog.\"C\"",StringComparison.Ordinal) && !sql.Contains("INSERT ",StringComparison.OrdinalIgnoreCase) && !sql.Contains("UPDATE ",StringComparison.OrdinalIgnoreCase) && !sql.Contains("DELETE ",StringComparison.OrdinalIgnoreCase),"source SQL shape "+field);
        if(field!="LookupSql")Check(sql.Contains("@inventory",StringComparison.Ordinal) && sql.Contains("inventorytype = 0",StringComparison.Ordinal) && sql.Contains("issuestate = 2",StringComparison.Ordinal),"source scope "+field);
        if(field=="LocationsSql")Check(sql.Contains("LEFT JOIN",StringComparison.Ordinal) && sql.Contains("@material",StringComparison.Ordinal) && sql.Contains("m.issuestate = 2",StringComparison.Ordinal),"source location join and key");
    }
    Console.WriteLine($"PASS {count} synthetic MVC/HTTP checks");
} finally {await app.StopAsync();await app.DisposeAsync();}

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() => Task.FromResult(Request.Headers.ContainsKey("X-QA")
        ? AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"QA")],Scheme.Name)),Scheme.Name))
        : AuthenticateResult.NoResult());
}
sealed class Fixture:IRawInventoryReadSource
{
    public bool Present=true;public int Reads;public string? Key;public RawReadPage? Page;public string Fault="";
    public Task<IReadOnlyList<RawInventoryLookupRow>> LookupsAsync(RawReadPage page,CancellationToken ct){Reads++;Page=page;return Task.FromResult<IReadOnlyList<RawInventoryLookupRow>>([new("A","name",0,Fault=="wrong-lookup-state"?0:2)]);}
    public Task<IReadOnlyList<RawInventoryStockRow>> StockAsync(string key,RawReadPage page,CancellationToken ct) {
        Reads++;Key=key;Page=page;if(Fault=="throw")throw new Exception();
        RawInventoryStockRow row(string k)=>new(Fault=="wrong-key"?"other":key,k,1,Fault=="zero-qty"?0:99999999.99999999m,2,"EA");
        IReadOnlyList<RawInventoryStockRow> rows=Fault switch {"unsorted"=>[row("B"),row("A")],"duplicate"=>[row("A"),row("A")],"over-limit"=>[row("A"),row("B"),row("C")],_=>[row("A"),row("B")]};
        return Task.FromResult(rows);
    }
    public Task<IReadOnlyList<RawInventoryLocationRow>> LocationsAsync(string inventory,string material,RawReadPage page,CancellationToken ct){
        Reads++;Page=page;return Task.FromResult<IReadOnlyList<RawInventoryLocationRow>>([new(inventory,"L1",Fault=="wrong-location-key"?"wrong":material,null,"LOT",1,Fault=="utc-date"?DateTime.UtcNow:new DateTime(2026,12,4,12,34,56),null,null,null,null)]);
    }
}
