using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc;
using YMes.Api.Security;

var builder = WebApplication.CreateBuilder();
builder.Logging.ClearProviders();
builder.WebHost.UseUrls("http://127.0.0.1:0");
builder.Services.AddControllers();
var app = builder.Build();
app.UsePathBase("/YMES/API");
app.UseRouting();
app.Use(async (context, next) =>
{
    if (RestrictedWriteGuard.Blocks(context)) { context.Response.StatusCode = 403; return; }
    await next();
});
app.MapControllers();
await app.StartAsync();
var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
using var client = new HttpClient { BaseAddress = new Uri(address) };
var roots = new[] { "/api/wip/equipment-consume-status", "/api/wip/lot-property-adjust", "/api/wip/hotlot-priority", "/api/qc/sampling-plans" };
var methods = new[] { "GET", "HEAD", "POST", "PUT", "PATCH", "DELETE", "OPTIONS" };
var count = 0; var failed = 0;
async Task Check(string method, string path, Func<int, bool> expectedStatus, int expectedCalls, string label)
{
    var before = Probe.Calls;
    using var request = new HttpRequestMessage(new HttpMethod(method), path);
    using var response = await client.SendAsync(request);
    var status = (int)response.StatusCode;
    var calls = Probe.Calls - before;
    count++;
    if (!expectedStatus(status) || calls != expectedCalls)
    {
        failed++;
        Console.WriteLine($"FAIL {label}: {method} {path}, HTTP={status} calls={calls}");
    }
}
foreach (var prefix in new[] { "", "/YMES/API" })
foreach (var root in roots)
foreach (var suffix in new[] { "", "/item", "/item/sub" })
foreach (var method in methods)
{
    var read = method is "GET" or "HEAD";
    await Check(method, prefix + root.ToUpperInvariant() + suffix,
        status => read ? status == 200 : status == 403, read ? 1 : 0, "protected route");
}
foreach (var path in new[] { "/api/wip/equipment-consume-status-logs", "/api/wip/equipment-consume-status-extra", "/api/qc/sampling-plans-extra", "/api/wip/hotlot-priorityx" })
    await Check("POST", path, status => status == 200, 1, "segment boundary");
await Check("POST", "/api/guard-alias", status => status == 403, 0, "controller alias");
await Check("GET", "/api/guard-alias", status => status == 200, 1, "controller alias read");
foreach (var path in new[] { "/api/wip/equipment-consume-%73tatus/item", "/api/wip/%65quipment-consume-status/item", "/api/wip/equipment-consume-status%2Fitem", "/api/wip/equipment-consume-status%252Fitem", "/api/wip//equipment-consume-status/item", "/api/wip/./equipment-consume-status/item" })
    await Check("POST", path, status => status is 403 or 404 or 405, 0, "encoded path has no write");
await app.StopAsync();
Console.WriteLine($"RESULT {count - failed}/{count}, {failed} failures; true Kestrel, synthetic controllers, no DB");
return failed == 0 ? 0 : 1;

public static class Probe { public static int Calls; }

public abstract class ProbeController : ControllerBase
{
    [AcceptVerbs("GET", "HEAD", "POST", "PUT", "PATCH", "DELETE", "OPTIONS")]
    [Route("")]
    [Route("{**rest}")]
    public IActionResult InvokeProbe() { Probe.Calls++; return Ok(); }
}

namespace YMes.Api.Wip
{
    [ApiController, Route("api/wip/equipment-consume-status")]
    public sealed class Wp303EquipmentConsumeStatusController : ProbeController
    {
        [AcceptVerbs("GET", "POST"), Route("/api/guard-alias")]
        public IActionResult Alias() { Probe.Calls++; return Ok(); }
    }
    [ApiController, Route("api/wip/lot-property-adjust")]
    public sealed class Wp913LotPropertyAdjustController : ProbeController { }
    [ApiController, Route("api/wip/hotlot-priority")]
    public sealed class Wp914HotLotPriorityController : ProbeController { }
    [ApiController, Route("api/wip/equipment-consume-status-logs"), Route("api/wip/equipment-consume-status-extra"), Route("api/wip/hotlot-priorityx")]
    public sealed class UnrelatedWipController : ProbeController { }
}
namespace YMes.Api.Quality
{
    [ApiController, Route("api/qc/sampling-plans")]
    public sealed class Qc103Controller : ProbeController { }
    [ApiController, Route("api/qc/sampling-plans-extra")]
    public sealed class UnrelatedQcController : ProbeController { }
}
