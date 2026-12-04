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
builder.Services.AddTransient<IMaterialInLogSource>(s=>s.GetRequiredService<Fixture>().Present?s.GetRequiredService<Fixture>():null!);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});
builder.Services.AddAuthorization();builder.Services.AddControllers();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try{
    var address=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if(!IPAddress.TryParse(address.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("loopback required");
    using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=address};
    var f=app.Services.GetRequiredService<Fixture>();var count=0;
    void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);count++;}
    const string root="/api/inventory/material-in/logs";
    foreach(var path in new[]{root,root+"/details"})Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.Unauthorized && f.Reads==0,"anonymous "+path);
    client.DefaultRequestHeaders.Add("X-QA","yes");
    foreach(var path in new[]{root+"?materialInNo=",root+"?materialInNo=A&materialInNo=B",root+"?inventoryNo=%20",root+"?vendorNo=A&vendorNo=B",root+"?state=4",root+"?state=0&state=1",root+"?page=0",root+"?pageSize=101",root+"?createFrom=2026-02-30",root+"?createFrom=2026-01-01&createFrom=2026-02-01",root+"?invFrom=2026-12-02&invTo=2026-12-01",root+"?createFrom=3001-01-01",root+"?additionalXml=anything",root+"/details",root+"/details?materialInNo=A&materialInNo=B",root+"/details?materialInNo=A&state=2"})
    {var before=f.Reads;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.BadRequest && f.Reads==before,"invalid "+path);}
    f.Present=false;Check((await client.GetAsync(root)).StatusCode==HttpStatusCode.ServiceUnavailable && f.Reads==0,"missing source");f.Present=true;
    var response=await client.GetAsync(root+"?materialInNo=%20A%2F%25a%20&inventoryNo=RAW&vendorNo=V&state=2&page=2&pageSize=1");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())){var item=json.RootElement.GetProperty("items")[0];Check(response.StatusCode==HttpStatusCode.OK && item.GetProperty("materialInNo").GetString()==" A/%a " && item.GetProperty("state").GetInt32()==2 && item.GetProperty("dataStamp").ValueKind==JsonValueKind.Null,"exact filters, non-draft state and nullable stamp");}
    Check(f.Query is {MaterialInNo:" A/%a ",InventoryNo:"RAW",VendorNo:"V",State:2,Page:{Page:2,PageSize:1,Offset:1,Limit:2}} && response.Headers.CacheControl?.NoStore==true,"unmodified keys and bounded page");
    foreach(var n in new[]{0,1,2,3})Check((await client.GetAsync(root+"?state="+n)).StatusCode==HttpStatusCode.OK,"allowed state "+n);
    f.Fault="other-state";response=await client.GetAsync(root);
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync()))Check(response.StatusCode==HttpStatusCode.OK && json.RootElement.GetProperty("items")[0].GetProperty("state").GetInt32()==4,"unfiltered state preserved");
    f.Fault="";
    response=await client.GetAsync(root+"?createFrom=2026-01-01");
    Check(response.StatusCode==HttpStatusCode.OK && f.Query?.CreateFrom==new DateTime(2026,1,1) && f.Query?.CreateThrough==new DateTime(3000,1,1,23,59,59),"create start-only default end");
    response=await client.GetAsync(root+"?createTo=2026-12-31");
    Check(response.StatusCode==HttpStatusCode.OK && f.Query?.CreateFrom==new DateTime(2000,1,1) && f.Query?.CreateThrough==new DateTime(2026,12,31,23,59,59),"create end-only default start");
    response=await client.GetAsync(root+"?invFrom=2026-01-01");
    Check(response.StatusCode==HttpStatusCode.OK && f.Query?.InvFrom==new DateTime(2026,1,1) && f.Query?.InvThrough==new DateTime(3000,1,1,23,59,59),"INV start-only default end");
    response=await client.GetAsync(root+"?invTo=2026-12-31");
    Check(response.StatusCode==HttpStatusCode.OK && f.Query?.InvFrom==new DateTime(2000,1,1) && f.Query?.InvThrough==new DateTime(2026,12,31,23,59,59),"INV end-only default start");
    response=await client.GetAsync(root+"/details?materialInNo=%20A%2F%25a%20&pageSize=1");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())){var item=json.RootElement.GetProperty("items")[0];Check(response.StatusCode==HttpStatusCode.OK && item.GetProperty("materialInNo").GetString()==" A/%a " && item.GetProperty("qty").GetString()=="99999999.99999999" && item.GetProperty("limitTime").GetString()=="123.45" && item.GetProperty("materialName").ValueKind==JsonValueKind.Null && item.GetProperty("dataStamp").ValueKind==JsonValueKind.Null && json.RootElement.GetProperty("hasMore").GetBoolean(),"detail precision, nullable fields and hasMore");}
    foreach(var fault in new[]{"wrong-ticket","wrong-inventory","wrong-vendor","wrong-state","unsorted","duplicate","over-limit","throw","utc-date"}){f.Fault=fault;var query=fault is "wrong-ticket" or "wrong-inventory" or "wrong-vendor" or "wrong-state"?"?materialInNo=A&inventoryNo=RAW&vendorNo=V&state=2&pageSize=1":"?pageSize=1";Check((await client.GetAsync(root+query)).StatusCode==HttpStatusCode.ServiceUnavailable,"bad header "+fault);}
    f.Fault="inv-unmatched";Check((await client.GetAsync(root+"?invFrom=2026-01-01")).StatusCode==HttpStatusCode.ServiceUnavailable,"transaction date mismatch");
    f.Fault="create-outside";Check((await client.GetAsync(root+"?createFrom=2026-01-01&createTo=2026-12-31")).StatusCode==HttpStatusCode.ServiceUnavailable,"create date mismatch");
    foreach(var fault in new[]{"wrong-ticket","unsorted","duplicate","over-limit","utc-date"}){f.Fault=fault;Check((await client.GetAsync(root+"/details?materialInNo=A&pageSize=1")).StatusCode==HttpStatusCode.ServiceUnavailable,"bad detail "+fault);}
    f.Fault="";Check((await client.PostAsync(root,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"no write route");
    foreach(var field in new[]{"HeaderSql","DetailSql"}){
        var sql=(string)typeof(Iv207PostgresMaterialInLogSource).GetField(field,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)!.GetRawConstantValue()!;
        Check(sql.Contains("LIMIT @limit OFFSET @offset") && sql.Contains("@ticket") && sql.Contains("COLLATE pg_catalog.\"C\"") && !sql.Contains("INSERT ",StringComparison.OrdinalIgnoreCase) && !sql.Contains("UPDATE ",StringComparison.OrdinalIgnoreCase) && !sql.Contains("DELETE ",StringComparison.OrdinalIgnoreCase),"SQL shape "+field);
        if(field=="HeaderSql")Check(sql.Contains("tblinvtransactionlog") && sql.Contains("source=0") && sql.Contains("EXISTS") && sql.Contains("@invfrom") && sql.Contains("@invthrough"),"INV date uses source-0 transaction log");
        if(field=="DetailSql")Check(sql.Contains("LEFT JOIN") && sql.Contains("m.issuestate=2") && !sql.Contains("b.state=0"),"detail includes non-draft and approved-name join");
    }
    Console.WriteLine($"PASS {count} synthetic MVC/HTTP and static SQL checks");
}finally{await app.StopAsync();await app.DisposeAsync();}

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()=>Task.FromResult(Request.Headers.ContainsKey("X-QA")?AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"QA")],Scheme.Name)),Scheme.Name)):AuthenticateResult.NoResult());
}
sealed class Fixture:IMaterialInLogSource
{
    public bool Present=true;public int Reads;public MaterialInLogQuery? Query;public string Fault="";
    public Task<IReadOnlyList<MaterialInLogHeader>> HeadersAsync(MaterialInLogQuery q,CancellationToken ct){
        Reads++;Query=q;if(Fault=="throw")throw new Exception();
        MaterialInLogHeader row(string no)=>new(Fault=="wrong-ticket"?"OTHER":no,Fault=="wrong-state"?3:Fault=="other-state"?4:q.State??2,null,"QA",
            Fault=="utc-date"?DateTime.UtcNow:Fault=="create-outside"?new DateTime(2027,1,1):new DateTime(2026,6,1,12,0,0),
            Fault=="wrong-inventory"?"OTHER":q.InventoryNo??"RAW",Fault=="wrong-vendor"?"OTHER":q.VendorNo??"V",null,null,null,null,Fault!="inv-unmatched");
        var a=q.MaterialInNo??"A";IReadOnlyList<MaterialInLogHeader> rows=Fault switch{"unsorted"=>[row("B"),row("A")],"duplicate"=>[row("A"),row("A")],"over-limit"=>[row("A"),row("B"),row("C")],_=>[row(a)]};
        return Task.FromResult(rows);
    }
    public Task<IReadOnlyList<MaterialInLogDetail>> DetailsAsync(string key,MaterialInLogPage page,CancellationToken ct){
        Reads++;MaterialInLogDetail row(string no)=>new(Fault=="wrong-ticket"?"OTHER":key,no,"LOT","EA",99999999.99999999m,"L1",123.45m,null,Fault=="utc-date"?DateTime.UtcNow:null,null,null,null,null,null,null,null,null);
        IReadOnlyList<MaterialInLogDetail> rows=Fault switch{"unsorted"=>[row("B"),row("A")],"duplicate"=>[row("A"),row("A")],"over-limit"=>[row("A"),row("B"),row("C")],_=>[row("A"),row("B")]};return Task.FromResult(rows);
    }
}
