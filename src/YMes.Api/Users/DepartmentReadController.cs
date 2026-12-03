using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.Users;

[ApiController]
[Authorize]
[Route("api/usr/departments")]
public sealed class DepartmentReadController(IServiceProvider services) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] int? issueState,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            var actor = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(actor)) return Problem(statusCode: 401, title: "請先登入");
            var gate = services.GetService<IDepartmentReadPermission>();
            var source = services.GetService<IDepartmentReadSource>();
            if (gate is null || source is null) return Problem(statusCode: 503, title: "部門查詢尚未開放");
            var result = await DepartmentReadHandler.ReadAsync(actor, search, issueState, page, pageSize, gate, source, ct);
            return result.Status == 200 ? Ok(result.Rows) : Problem(statusCode: result.Status, title: "部門無法查詢");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return Problem(statusCode: 503, title: "部門查詢暫時無法使用"); }
    }
}
