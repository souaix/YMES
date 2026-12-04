using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using YMes.Api.Ems;

var builder=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});
builder.Logging.ClearProviders();builder.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,0));
builder.Services.AddSingleton<Fixture>();
builder.Services.AddTransient<IEs108MappingReadSource>(s=>s.GetRequiredService<Fixture>().Present?s.GetRequiredService<Fixture>():null!);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});
builder.Services.AddAuthorization();builder.Services.AddControllers();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try{
    var address=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if(!IPAddress.TryParse(address.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("loopback required");
    using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=address};
    var f=app.Services.GetRequiredService<Fixture>();var count=0;
    void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);count++;}
    const string root="/api/ems/equipment-capability-mapping";
    foreach(var p in new[]{root,root+"/details"})Check((await client.GetAsync(p)).StatusCode==HttpStatusCode.Unauthorized && f.Reads==0,"anonymous "+p);
    client.DefaultRequestHeaders.Add("X-QA","yes");
    foreach(var p in new[]{root+"?equipmentNo=",root+"?equipmentType=",root+"?equipmentNo=A&equipmentNo=B",root+"?equipmentNo=A%00B",root+"?equipmentNo="+new string('A',51),root+"?page=0",root+"?page=10001",root+"?pageSize=101",root+"?page=1&page=2",root+"?additionalXml=any",root+"/details",root+"/details?equipmentNo=A&equipmentNo=B",root+"/details?equipmentNo=A&capItem=X"})
    {var before=f.Reads;Check((await client.GetAsync(p)).StatusCode==HttpStatusCode.BadRequest && f.Reads==before,"invalid "+p);}
    f.Present=false;Check((await client.GetAsync(root)).StatusCode==HttpStatusCode.ServiceUnavailable && f.Reads==0,"missing source");f.Present=true;
    var response=await client.GetAsync(root+"?equipmentType=%20T%2F%25%20&equipmentNo=%20A%2F%25a%20&capItem=%20X%20&page=2&pageSize=1");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())){var item=json.RootElement.GetProperty("items")[0];Check(response.StatusCode==HttpStatusCode.OK && item.GetProperty("equipmentNo").GetString()==" A/%a ","equipment exact key");}
    Check(f.Query is {EquipmentType:" T/% ",EquipmentNo:" A/%a ",CapItem:" X ",Page:{Page:2,PageSize:1,Offset:1,Limit:2}} && response.Headers.CacheControl?.NoStore==true,"filters exact bounded and no-store");
    response=await client.GetAsync(root+"/details?equipmentNo=%20A%2F%25a%20&pageSize=1");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync())){var item=json.RootElement.GetProperty("items")[0];Check(response.StatusCode==HttpStatusCode.OK && item.GetProperty("equipmentNo").GetString()==" A/%a " && item.GetProperty("capValue").GetString()=="  " && item.GetProperty("description").ValueKind==JsonValueKind.Null && item.GetProperty("reviseDate").ValueKind==JsonValueKind.Null && json.RootElement.GetProperty("hasMore").GetBoolean(),"details exact whitespace key null and hasMore");}
    response=await client.GetAsync(root+"/details?equipmentNo=%20%20&pageSize=5");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync()))Check(response.StatusCode==HttpStatusCode.OK && json.RootElement.GetProperty("items")[0].GetProperty("equipmentNo").GetString()=="  ","all-space database key retained");
    response=await client.GetAsync(root+"?equipmentNo=A&capItem=ONE");
    response=await client.GetAsync(root+"/details?equipmentNo=A");
    using(var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync()))Check(response.StatusCode==HttpStatusCode.OK && json.RootElement.GetProperty("items").GetArrayLength()==2 && json.RootElement.GetProperty("items")[1].GetProperty("capItem").GetString()=="TWO","left cap filter does not filter subsequent detail");
    foreach(var fault in new[]{"wrong-equipment","bad-type","bad-cap","unsorted","duplicate","over-limit","throw"}) {
        f.Fault=fault;var q=fault is "wrong-equipment" or "bad-type" or "bad-cap"?"?equipmentNo=A&equipmentType=T&capItem=X&pageSize=1":"?pageSize=1";
        Check((await client.GetAsync(root+q)).StatusCode==HttpStatusCode.ServiceUnavailable,"bad equipment "+fault);
    }
    foreach(var fault in new[]{"wrong-equipment","unsorted","duplicate","over-limit","utc-date"}){f.Fault=fault;Check((await client.GetAsync(root+"/details?equipmentNo=A&pageSize=1")).StatusCode==HttpStatusCode.ServiceUnavailable,"bad detail "+fault);}
    f.Fault="";Check((await client.PostAsync(root,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"no write route");
    foreach(var field in new[]{"EquipmentSql","DetailSql"}){
        var sql=(string)typeof(Es108PostgresCapabilityMappingReadSource).GetField(field,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)!.GetRawConstantValue()!;
        Check(sql.Contains("LIMIT @limit OFFSET @offset") && sql.Contains("@equipment") && sql.Contains("COLLATE pg_catalog.\"C\"") && !sql.Contains("INSERT ",StringComparison.OrdinalIgnoreCase) && !sql.Contains("UPDATE ",StringComparison.OrdinalIgnoreCase) && !sql.Contains("DELETE ",StringComparison.OrdinalIgnoreCase),"SQL shape "+field);
        if(field=="EquipmentSql")Check(sql.Contains("@type") && sql.Contains("@cap") && sql.Contains("DISTINCT") && sql.Contains("EXISTS"),"equipment optional filters");
        if(field=="DetailSql")Check(!sql.Contains("@cap") && !sql.Contains("@type") && sql.Contains("capitem") && sql.Contains("condoperand") && sql.Contains("capvalue"),"detail full key without left filters");
    }
    Console.WriteLine($"PASS {count} synthetic MVC/HTTP and static SQL checks");
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()=>Task.FromResult(Request.Headers.ContainsKey("X-QA")?AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"QA")],Scheme.Name)),Scheme.Name)):AuthenticateResult.NoResult());
}
sealed class Fixture:IEs108MappingReadSource
{
    public bool Present=true;public int Reads;public Es108EquipmentQuery? Query;public string Fault="";
    public Task<IReadOnlyList<Es108EquipmentRow>> EquipmentAsync(Es108EquipmentQuery q,CancellationToken ct){
        Reads++;Query=q;if(Fault=="throw")throw new Exception();
        Es108EquipmentRow row(string no)=>new(Fault=="wrong-equipment"?"OTHER":no,Fault!="bad-type",Fault!="bad-cap");
        var a=q.EquipmentNo??"A";IReadOnlyList<Es108EquipmentRow> rows=Fault switch{"unsorted"=>[row("B"),row("A")],"duplicate"=>[row("A"),row("A")],"over-limit"=>[row("A"),row("B"),row("C")],_=>[row(a)]};return Task.FromResult(rows);
    }
    public Task<IReadOnlyList<Es108MappingRow>> DetailsAsync(string key,Es108ReadPage page,CancellationToken ct){
        Reads++;Es108MappingRow row(string cap)=>new(Fault=="wrong-equipment"?"OTHER":key,cap,"=","  ",1,"QA",Fault=="utc-date"?DateTime.UtcNow:new DateTime(2026,12,4,12,34,56),null,null,null);
        IReadOnlyList<Es108MappingRow> rows=Fault switch{"unsorted"=>[row("TWO"),row("ONE")],"duplicate"=>[row("ONE"),row("ONE")],"over-limit"=>[row("A"),row("B"),row("C")],_=>[row("ONE"),row("TWO")]};return Task.FromResult(rows);
    }
}
