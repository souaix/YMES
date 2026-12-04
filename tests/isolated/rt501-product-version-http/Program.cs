using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;
using YMes.Api.Reports;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton(NpgsqlDataSource.Create("Host=127.0.0.1;Port=1;Database=synthetic;Username=synthetic;Timeout=1"));
builder.Services.AddSingleton<ConfirmLotRepository>();
builder.Services.AddAuthentication("Synthetic").AddScheme<AuthenticationSchemeOptions, SyntheticAuth>("Synthetic", _ => { });
builder.Services.AddAuthorization(); builder.Services.AddControllers();
var app=builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); await app.StartAsync();
try
{
    var address=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (!IPAddress.TryParse(address.Host,out var ip) || !IPAddress.IsLoopback(ip)) throw new Exception("Not loopback");
    using var client=new HttpClient(new HttpClientHandler { UseProxy=false }) { BaseAddress=address };
    int checks=0;
    void Check(bool ok,string label) { if(!ok) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
    const string route="/api/reports/confirm-lots";
    using(var anon=await client.GetAsync(route+"?productVersion=A%7Ca")) Check(anon.StatusCode==HttpStatusCode.Unauthorized,"anonymous denied");
    client.DefaultRequestHeaders.Add("X-Synthetic-Auth","yes");
    async Task<ConfirmLotPage> Query(string query)
    {
        using var result=await client.GetAsync(route+"?"+query);
        if (result.StatusCode!=HttpStatusCode.OK) throw new Exception("Unexpected HTTP " + result.StatusCode);
        return (await result.Content.ReadFromJsonAsync<ConfirmLotPage>())!;
    }
    var both=await Query("productVersion=A%7Ca");
    Check(both.Items.Select(x=>x.ProductVersion).SequenceEqual(["A","a"]) && SyntheticQuery.Versions.SequenceEqual(["A","a"]),"A|a keeps both versions");
    _=await Query("productVersion=a%7CA");
    Check(SyntheticQuery.Versions.SequenceEqual(["a","A"]),"a|A preserves input order");
    _=await Query("productVersion=A%7CA%7Ca%7Ca");
    Check(SyntheticQuery.Versions.SequenceEqual(["A","a"]),"exact duplicates removed only");
    _=await Query("productVersion=%20A%20%7C%7Ca%20");
    Check(SyntheticQuery.Versions.SequenceEqual(["A","a"]),"existing whitespace and empty-part rules preserved");
    _=await Query("productVersion=A&lotNo=lot%7CLOT%7Csecond");
    Check(SyntheticQuery.Lots.SequenceEqual(["LOT","SECOND"]),"LotNo existing uppercase/casefold behavior preserved");
    using(var empty=await client.GetAsync(route)) Check(empty.StatusCode==HttpStatusCode.BadRequest,"empty query rejected");
    using(var longVersion=await client.GetAsync(route+"?productVersion=ABCDEF")) Check(longVersion.StatusCode==HttpStatusCode.BadRequest,"version length bound preserved");
    var tooMany=string.Join("%7C",Enumerable.Range(0,101).Select(i=>i.ToString()));
    using(var tooManyResult=await client.GetAsync(route+"?productVersion="+tooMany)) Check(tooManyResult.StatusCode==HttpStatusCode.BadRequest,"list limit preserved");
    Console.WriteLine($"PASS {checks} MVC / source-linked parser checks");
}
catch (Exception error) { Console.Error.WriteLine(error); Environment.ExitCode = 1; }
finally { await app.StopAsync(); await app.DisposeAsync(); }

sealed class SyntheticAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() => Task.FromResult(
        Request.Headers["X-Synthetic-Auth"] == "yes"
          ? AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"QA-A")], Scheme.Name)), Scheme.Name))
          : AuthenticateResult.NoResult());
}
