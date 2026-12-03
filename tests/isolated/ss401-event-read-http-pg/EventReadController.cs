using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Ss401EventReadHttpPg;

[ApiController]
[Authorize]
[Route("api/system/event-log")]
public sealed class EventReadController(IServiceProvider services) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? from, [FromQuery] string? to,
        [FromQuery] string? userId, [FromQuery] string? serviceName, [FromQuery] string? keyField,
        [FromQuery] string? prefix, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        var result = await EventReadHandler.ReadAsync(User.FindFirstValue(ClaimTypes.NameIdentifier),
            from, to, userId, serviceName, keyField, prefix,
            () => services.GetService<IEventPermission>(), () => services.GetService<IEventSource>(), ct);
        return result.Status == 200 ? File(result.Json!, "application/json; charset=utf-8") : Problem(statusCode: result.Status, title: "事件記錄暫時無法查詢");
    }
}
