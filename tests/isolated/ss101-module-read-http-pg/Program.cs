using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;
using Ss101ModuleRead;

// Isolated QA only: fake header authentication, loopback Kestrel and a disposable PostgreSQL cluster.
// This is not a production route or an entitlement implementation.
const string root = @"D:\YMes\.tools\pg14-local-qa-20261202\ss101-read-qa";
const string dataDir = "D:/YMes/.tools/pg14-local-qa-20261202/ss101-read-qa/data";
var clusterId = File.ReadAllText(Path.Combine(root, "cluster-id.txt")).Trim();
if (!ulong.TryParse(clusterId, out _) || clusterId == "7483802566828922547") throw new Exception("invalid test cluster ID");
var settings = new NpgsqlConnectionStringBuilder { Host="127.0.0.1", Port=15548, Database="ss101_read_qa", Username="postgres", Pooling=false, Timeout=5, CommandTimeout=5 };
settings["Passfile"] = Path.Combine(root, "pgpass.txt");
var connString = settings.ConnectionString;
async Task CheckIdentity(NpgsqlConnection conn)
{
    await using var cmd = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,host(inet_server_addr()),inet_server_port(),current_database(),current_setting('data_directory')", conn);
    await using var r = await cmd.ExecuteReaderAsync();
    if (!await r.ReadAsync() || r.GetString(0)!=clusterId || r.GetString(1)!="127.0.0.1" || r.GetInt32(2)!=15548 || r.GetString(3)!="ss101_read_qa" || r.GetString(4).Replace('\\','/')!=dataDir)
        throw new Exception("test database target mismatch");
}
await using (var c = new NpgsqlConnection(connString))
{
    await c.OpenAsync(); await CheckIdentity(c);
    await using var setup = new NpgsqlCommand("""
      CREATE ROLE ss101_reader NOLOGIN;
      CREATE SCHEMA "YMES";
      CREATE TABLE "YMES".tblsysmodule (
        moduleno varchar(10) PRIMARY KEY, moduleorder numeric(6,1) NOT NULL,
        datastamp numeric(11,0) DEFAULT 0, creator varchar(10), createdate timestamp,
        reviser varchar(10), revisedate timestamp);
      GRANT USAGE ON SCHEMA "YMES" TO ss101_reader;
      GRANT SELECT ON "YMES".tblsysmodule TO ss101_reader;
      INSERT INTO "YMES".tblsysmodule VALUES
        ('A%',1.5,NULL,NULL,NULL,NULL,NULL), ('A_',1.5,0,NULL,NULL,NULL,NULL),
        ('A\',1.5,1,NULL,NULL,NULL,NULL), ('SYS',2.0,3,'DEV','2026-12-01 01:02:03','REV',NULL),
        ('a',3.0,NULL,NULL,NULL,NULL,NULL), ('中',4.0,1,NULL,NULL,NULL,NULL);
      """, c);
    await setup.ExecuteNonQueryAsync();
}
var source = new TestPgSource(connString, CheckIdentity);
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName="Development" });
builder.Logging.ClearProviders();
builder.WebHost.UseUrls("http://127.0.0.1:0");
builder.Services.AddAuthentication("qa").AddScheme<AuthenticationSchemeOptions, QaAuthentication>("qa", _ => { });
builder.Services.AddAuthorization();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();
app.MapGet("/api/system/modules", async (HttpContext ctx, string? search, int? page, int? pageSize, CancellationToken ct) =>
{
    var result=await CandidateHandler.ReadAsync(ctx.User.Identity?.Name, search, page ?? 1, pageSize ?? 50, new QaPermission(), source, ct);
    return result.Status==200 ? Results.Json(result.Rows) : Results.StatusCode(result.Status);
}).RequireAuthorization();
await app.StartAsync();
try
{
    var address=app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    if (!address.StartsWith("http://127.0.0.1:",StringComparison.Ordinal)) throw new Exception("non-loopback listener");
    using var client=new HttpClient { BaseAddress=new Uri(address) };
    var checks=0;
    void Check(bool condition,string name) { if(!condition) throw new Exception(name); checks++; }
    async Task<HttpResponseMessage> Get(string url,string? actor=null)
    {
        using var request=new HttpRequestMessage(HttpMethod.Get,url);
        if(actor is not null) request.Headers.Add("X-QA-Actor",actor);
        return await client.SendAsync(request);
    }
    async Task<ModuleRow[]> Rows(string url)
    {
        using var response=await Get(url,"reader");Check(response.StatusCode==HttpStatusCode.OK,"authorized HTTP status");
        return (await response.Content.ReadFromJsonAsync<ModuleRow[]>())!;
    }
    using(var r=await Get("/api/system/modules")) Check(r.StatusCode==HttpStatusCode.Unauthorized && source.Calls==0,"anonymous denied before PG");
    using(var r=await Get("/api/system/modules","denied")) Check(r.StatusCode==HttpStatusCode.Forbidden && source.Calls==0,"fake ACL denies before PG");
    using(var r=await Get("/api/system/modules?page=0","reader")) Check(r.StatusCode==HttpStatusCode.BadRequest && source.Calls==0,"invalid page");
    using(var r=await Get("/api/system/modules?search=12345678901","reader")) Check(r.StatusCode==HttpStatusCode.BadRequest && source.Calls==0,"length limit");
    using(var r=await Get("/api/system/modules?search=A%00B","reader")) Check(r.StatusCode==HttpStatusCode.BadRequest && source.Calls==0,"NUL rejected before PG");
    var first=await Rows("/api/system/modules?page=1&pageSize=2");
    var second=await Rows("/api/system/modules?page=2&pageSize=2");
    Check(first.Select(x=>x.ModuleNo).SequenceEqual(new[]{"A%","A\\"}),"C-order first page");
    Check(second.Select(x=>x.ModuleNo).SequenceEqual(new[]{"A_","SYS"}),"C-order second page");
    Check(first[0].ModuleOrder==1.5m && first[0].DataStamp is null && first[0].Creator is null && first[0].CreateDate is null,"numeric and nullable mapping");
    Check(second[1].CreateDate==new DateTime(2026,12,1,1,2,3) && second[1].Reviser=="REV","timestamp and audit mapping");
    Check((await Rows("/api/system/modules?search=%25")).Select(x=>x.ModuleNo).SequenceEqual(new[]{"A%"}),"percent literal");
    Check((await Rows("/api/system/modules?search=_")).Select(x=>x.ModuleNo).SequenceEqual(new[]{"A_"}),"underscore literal");
    Check((await Rows("/api/system/modules?search=%5C")).Select(x=>x.ModuleNo).SequenceEqual(new[]{"A\\"}),"backslash literal");
    Check((await Rows("/api/system/modules?search="+Uri.EscapeDataString("' OR 1=1--"))).Length==0,"SQL-like literal");
    Check((await Rows("/api/system/modules?search=a")).Select(x=>x.ModuleNo).SequenceEqual(new[]{"a"}),"candidate case-sensitive semantics");
    Check((await Rows("/api/system/modules?search="+Uri.EscapeDataString("中"))).Single().ModuleNo=="中","Unicode search");
    Check(source.AllReadsWereReadOnly,"source read transaction and role");
    Console.WriteLine($"PASS {checks} isolated real HTTP/PostgreSQL checks; fake auth/ACL only; no production route or data");
}
finally { await app.StopAsync(); await app.DisposeAsync(); }

sealed class QaAuthentication(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var actor=Request.Headers["X-QA-Actor"].ToString();
        if(string.IsNullOrEmpty(actor)) return Task.FromResult(AuthenticateResult.NoResult());
        var identity=new ClaimsIdentity(new[]{new Claim(ClaimTypes.Name,actor)},"qa");
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity),"qa")));
    }
}
sealed class QaPermission : IModulePermission
{
    public Task<bool> CanReadAsync(string actor,CancellationToken ct) => Task.FromResult(actor=="reader");
}
sealed class TestPgSource(string cs, Func<NpgsqlConnection,Task> checkIdentity) : IModuleSource
{
    public int Calls { get; private set; }
    public bool AllReadsWereReadOnly { get; private set; } = true;
    public async Task<IReadOnlyList<ModuleRow>> ReadAsync(ModuleQuery query,CancellationToken ct)
    {
        Calls++;
        await using var connection=new NpgsqlConnection(cs);await connection.OpenAsync(ct);await checkIdentity(connection);
        await using var transaction=await connection.BeginTransactionAsync(ct);
        await using(var guard=new NpgsqlCommand("SET TRANSACTION READ ONLY; SET LOCAL ROLE ss101_reader;",connection,transaction)) await guard.ExecuteNonQueryAsync(ct);
        await using(var verify=new NpgsqlCommand("SELECT current_user, current_setting('transaction_read_only')",connection,transaction))
        await using(var r=await verify.ExecuteReaderAsync(ct))
            AllReadsWereReadOnly &= await r.ReadAsync(ct) && r.GetString(0)=="ss101_reader" && r.GetString(1)=="on";
        await using var command=ModuleCommand.Create(query);command.Connection=connection;command.Transaction=transaction;
        await using var reader=await command.ExecuteReaderAsync(ct);var rows=new List<ModuleRow>();
        while(await reader.ReadAsync(ct)) rows.Add(new ModuleRow(reader.GetString(0),reader.GetDecimal(1),reader.IsDBNull(2)?null:reader.GetDecimal(2),reader.IsDBNull(3)?null:reader.GetString(3),reader.IsDBNull(4)?null:reader.GetDateTime(4),reader.IsDBNull(5)?null:reader.GetString(5),reader.IsDBNull(6)?null:reader.GetDateTime(6)));
        return rows;
    }
}
