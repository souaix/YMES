using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.SystemSettings;

[ApiController]
[Authorize]
[Route("api/system/serial-rules")]
public sealed class SerialRuleReadController(IServiceProvider services) : ControllerBase
{
    [HttpGet]
    public Task<IActionResult> List([FromQuery] string? serialType, [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50, CancellationToken ct = default) => Execute(false, serialType, null, page, pageSize, ct);

    [HttpGet("detail")]
    public Task<IActionResult> Detail([FromQuery] string? serialType, [FromQuery] string? serialTypeNo,
        CancellationToken ct = default) => Execute(true, serialType, serialTypeNo, 1, 50, ct);

    private async Task<IActionResult> Execute(bool detail, string? type, string? no, int page, int pageSize, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            var actor = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(actor)) return Problem(statusCode: 401, title: "請先登入");
            var permission = services.GetService<IRulePermission>();
            var source = services.GetService<IRuleSnapshotFactory>();
            if (permission is null || source is null) return Problem(statusCode: 503, title: "序號規則查詢尚未開放");
            if (detail)
            {
                var result = await CandidateHandler.GetAsync(actor, type, no, permission, source, ct);
                return result.Status == 200 ? Ok(result.Rule) : Problem(statusCode: result.Status, title: "序號規則無法查詢");
            }
            var list = await CandidateHandler.ListAsync(actor, type, page, pageSize, permission, source, ct);
            return list.Status == 200 ? Ok(list.Rows) : Problem(statusCode: list.Status, title: "序號規則無法查詢");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return Problem(statusCode: 503, title: "序號規則查詢暫時無法使用"); }
    }
}
