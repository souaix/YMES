using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using YMes.Api.Inventory;

var builder=WebApplication.CreateBuilder(new WebApplicationOptions { Args=[],EnvironmentName="Production" });
builder.Logging.ClearProviders();builder.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,0));
builder.Services.AddSingleton<Fixture>();
builder.Services.AddTransient<IMaterialOutLogReadSource>(s=>s.GetRequiredService<Fixture>().Present?s.GetRequiredService<Fixture>():null!);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});
builder.Services.AddAuthorization();builder.Services.AddControllers();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try {
    var address=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if(!IPAddress.TryParse(address.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("loopback required");
    using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=address,Timeout=TimeSpan.FromSeconds(10)};
    var f=app.Services.GetRequiredService<Fixture>();var passed=0;
    void Check(bool ok,string label){if(!ok)throw new Exception(label);passed++;Console.WriteLine("PASS "+label);}
    const string root="/api/inventory/material-out/logs";
    foreach(var p in new[]{root,root+"/details",root+"/components"}) Check((await client.GetAsync(p)).StatusCode==HttpStatusCode.Unauthorized && f.Reads==0,"anonymous "+p);
    client.DefaultRequestHeaders.Add("X-QA","yes");
    foreach(var p in new[]{root+"?outDate=2026-12-04",root+"?outfromm=2026-12-04",root+"/details?materialOutNo=A&outDate=2026-12-04",root+"/components?materialOutNo=A&materialNo=B&materialLotNo=C&x=1",root+"/details?materialOutNo=A&state=2",root+"?materialOutNo=",root+"?materialOutNo=%20",root+"?materialOutNo=A&materialOutNo=B",root+"?inventoryNo=A%00B",root+"?preOrderNo="+new string('A',21),root+"?materialOutNo="+Uri.EscapeDataString(new string('中',7)),root+"?page=0",root+"?page=10001",root+"?pageSize=101",root+"?page=1&page=2",root+"?state=4",root+"?state=1&state=2",root+"?createFrom=2026-02-30",root+"?createFrom=2026-12-05&createTo=2026-12-04",root+"?outFrom=2026-12-05&outTo=2026-12-04",root+"/details",root+"/details?materialOutNo=A&materialNo=B",root+"/components?materialOutNo=A&materialNo=B",root+"/components?materialOutNo=A&materialNo=B&materialLotNo=C&materialLotNo=D"}) {
        var before=f.Reads;Check((await client.GetAsync(p)).StatusCode==HttpStatusCode.BadRequest && f.Reads==before,"invalid "+p);
    }
    f.Present=false;Check((await client.GetAsync(root)).StatusCode==HttpStatusCode.ServiceUnavailable && f.Reads==0,"missing source fails closed");f.Present=true;
    var response=await client.GetAsync(root+"?materialOutNo=%20A%2F%25a%20&inventoryNo=RAW&state=2&createFrom=2026-12-01&createTo=2026-12-04&outFrom=2026-12-03&page=2&pageSize=1");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())) {
        var item=json.RootElement.GetProperty("items")[0];
        Check(response.StatusCode==HttpStatusCode.OK && item.GetProperty("materialOutNo").GetString()==" A/%a " && item.GetProperty("confirmDate").ValueKind==JsonValueKind.Null && item.GetProperty("createDate").GetString()=="2026-12-04T12:34:56","header exact key and nullable date");
        Check(!json.RootElement.GetProperty("hasMore").GetBoolean() && json.RootElement.GetProperty("page").GetInt32()==2,"bounded exact header page");
    }
    Check(f.Filter is {Ticket:" A/%a ",Inventory:"RAW",State:2} && f.Filter.CreateFrom==new DateTime(2026,12,1) && f.Filter.CreateTo==new DateTime(2026,12,4,23,59,59) && f.Filter.OutFrom==new DateTime(2026,12,3) && f.Filter.OutTo==new DateTime(3000,1,1,23,59,59) && f.Page is {Page:2,PageSize:1,Offset:1,Limit:2} && response.Headers.CacheControl?.NoStore==true,"exact filter, legacy date bounds and page");
    response=await client.GetAsync(root+"?MATERIALOUTNO=A");
    Check(response.StatusCode==HttpStatusCode.OK && f.Filter?.Ticket=="A","query whitelist preserves case-insensitive binding");
    f.Fault="state-four";
    response=await client.GetAsync(root+"?materialOutNo=A");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())) Check(response.StatusCode==HttpStatusCode.OK && json.RootElement.GetProperty("items")[0].GetProperty("state").GetInt32()==4,"unfiltered source state 4 preserved");
    Check((await client.GetAsync(root+"?materialOutNo=A&state=2")).StatusCode==HttpStatusCode.ServiceUnavailable,"filtered source state mismatch fails closed");
    f.Fault="";
    response=await client.GetAsync(root+"?outTo=2026-12-04&pageSize=1");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())) Check(response.StatusCode==HttpStatusCode.OK && json.RootElement.GetProperty("hasMore").GetBoolean() && f.Filter?.OutFrom==new DateTime(2000,1,1) && f.Filter.OutTo==new DateTime(2026,12,4,23,59,59),"end-only date uses inclusive day and default lower bound");
    response=await client.GetAsync(root+"/details?materialOutNo=%20A%2F%25a%20&pageSize=1");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())) {
        var item=json.RootElement.GetProperty("items")[0];
        Check(response.StatusCode==HttpStatusCode.OK && item.GetProperty("materialOutNo").GetString()==" A/%a " && item.GetProperty("qty").GetString()=="99999999.99999999" && item.GetProperty("materialName").ValueKind==JsonValueKind.Null && json.RootElement.GetProperty("hasMore").GetBoolean(),"detail decimal, null and bounded page");
    }
    response=await client.GetAsync(root+"/components?materialOutNo=A&materialNo=%20M%2F%25%20&materialLotNo=LOT");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())) {
        var item=json.RootElement.GetProperty("items")[0];
        Check(response.StatusCode==HttpStatusCode.OK && item.GetProperty("materialNo").GetString()==" M/% " && item.GetProperty("slotNo").ValueKind==JsonValueKind.Null && f.Material==" M/% " && f.Lot=="LOT","component triple exact key and null");
    }
    foreach(var fault in new[]{"header-key","header-scope","header-unsorted","header-duplicate","header-over-limit","header-utc","out-mismatch","throw"}) {
        f.Fault=fault;var key=fault=="header-key"?"&materialOutNo=A":"";Check((await client.GetAsync(root+"?inventoryNo=RAW&state=2&outFrom=2026-12-03&pageSize=1"+key)).StatusCode==HttpStatusCode.ServiceUnavailable,"bad source "+fault);
    }
    foreach(var fault in new[]{"detail-key","detail-unsorted","detail-duplicate","detail-over-limit"}) {
        f.Fault=fault;Check((await client.GetAsync(root+"/details?materialOutNo=A&pageSize=1")).StatusCode==HttpStatusCode.ServiceUnavailable,"bad source "+fault);
    }
    f.Fault="detail-type-ordered";Check((await client.GetAsync(root+"/details?materialOutNo=A&pageSize=1")).StatusCode==HttpStatusCode.OK,"detail full PK numeric order accepted");
    f.Fault="detail-type-reversed";Check((await client.GetAsync(root+"/details?materialOutNo=A&pageSize=1")).StatusCode==HttpStatusCode.ServiceUnavailable,"detail full PK numeric reverse rejected");
    f.Fault="component-key";Check((await client.GetAsync(root+"/components?materialOutNo=A&materialNo=M&materialLotNo=L")).StatusCode==HttpStatusCode.ServiceUnavailable,"bad component key");
    f.Fault="";Check((await client.PostAsync(root,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"no write route");
    foreach(var name in new[]{"HeaderSql","DetailSql","ComponentSql"}) {
        var sql=(string)typeof(Iv208PostgresMaterialOutReadSource).GetField(name,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)!.GetRawConstantValue()!;
        Check(sql.Contains("LIMIT @limit OFFSET @offset") && sql.Contains("COLLATE pg_catalog.\"C\"") && sql.Contains("@ticket") && !sql.Contains("INSERT ",StringComparison.OrdinalIgnoreCase) && !sql.Contains("UPDATE ",StringComparison.OrdinalIgnoreCase) && !sql.Contains("DELETE ",StringComparison.OrdinalIgnoreCase),"bounded SQL "+name);
        if(name=="HeaderSql")Check(sql.Contains("tblinvtransactionlog") && sql.Contains("l.source=1") && sql.Contains("l.createdate >= @outfrom") && sql.Contains("l.createdate <= @outto") && sql.Contains("b.createdate >= @createfrom"),"out date uses transaction log, create date uses header");
        if(name=="DetailSql")Check(sql.Contains("INNER JOIN") && sql.Contains("LEFT JOIN") && sql.Contains("m.issuestate=2") && sql.Contains("d.putinplacetype,d.putinplaceno"),"detail scoped join and full PK ordering");
        if(name=="ComponentSql")Check(sql.Contains("@material") && sql.Contains("@lot") && sql.Contains("INNER JOIN") && sql.Contains("EXISTS") && sql.Contains("tblinvmaterialoutdetail"),"components bound to ticket and existing detail material lot");
    }
    Console.WriteLine($"PASS {passed} synthetic MVC/HTTP and static SQL checks");
}finally{await app.StopAsync();await app.DisposeAsync();}

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()=>Task.FromResult(Request.Headers.ContainsKey("X-QA")?AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"QA")],Scheme.Name)),Scheme.Name)):AuthenticateResult.NoResult());
}
sealed class Fixture:IMaterialOutLogReadSource
{
    public bool Present=true;public int Reads;public MaterialOutLogFilter? Filter;public MaterialOutLogPage? Page;public string? Material;public string? Lot;public string Fault="";
    public Task<IReadOnlyList<MaterialOutLogHeader>> HeadersAsync(MaterialOutLogFilter filter,MaterialOutLogPage page,CancellationToken ct) {
        Reads++;Filter=filter;Page=page;if(Fault=="throw")throw new Exception();
        MaterialOutLogHeader row(string no)=>new(Fault=="header-key"?"OTHER":no,Fault=="header-scope"?"OTHER":"RAW",null,Fault=="state-four"?4:2,null,null,"QA",Fault=="header-utc"?DateTime.UtcNow:new DateTime(2026,12,4,12,34,56),null,Fault!="out-mismatch");
        var key=filter.Ticket??"A";IReadOnlyList<MaterialOutLogHeader> rows=Fault switch {"header-unsorted"=>[row("B"),row("A")],"header-duplicate"=>[row("A"),row("A")],"header-over-limit"=>[row("A"),row("B"),row("C")],_=>filter.Ticket is null?[row(key),row(key+"B")]:[row(key)]};
        return Task.FromResult(rows);
    }
    public Task<IReadOnlyList<MaterialOutLogDetail>> DetailsAsync(string ticket,MaterialOutLogPage page,CancellationToken ct) {
        Reads++;Page=page;
        MaterialOutLogDetail row(string no)=>new(Fault=="detail-key"?"OTHER":ticket,no,"LOT","LOC",0,"P","EA",99999999.99999999m,null);
        IReadOnlyList<MaterialOutLogDetail> rows=Fault switch {"detail-unsorted"=>[row("B"),row("A")],"detail-duplicate"=>[row("A"),row("A")],"detail-over-limit"=>[row("A"),row("B"),row("C")],"detail-type-ordered"=>[row("A") with {PutInPlaceType=1},row("A") with {PutInPlaceType=2}],"detail-type-reversed"=>[row("A") with {PutInPlaceType=2},row("A") with {PutInPlaceType=1}],_=>[row("A"),row("B")]};return Task.FromResult(rows);
    }
    public Task<IReadOnlyList<MaterialOutLogComponent>> ComponentsAsync(string ticket,string material,string lot,MaterialOutLogPage page,CancellationToken ct) {
        Reads++;Page=page;Material=material;Lot=lot;
        return Task.FromResult<IReadOnlyList<MaterialOutLogComponent>>([new(ticket,Fault=="component-key"?"OTHER":material,lot,"COMP",null,null)]);
    }
}
