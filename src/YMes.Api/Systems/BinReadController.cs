using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.Systems;

[ApiController]
[Authorize]
[Route("api/sys/bins")]
public sealed class BinReadController(IServiceProvider services) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50, CancellationToken ct = default)
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            var actor = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(actor)) return Problem(statusCode: 401, title: "請先登入");
            var permission = services.GetService<IBinPermission>();
            var source = services.GetService<IBinSource>();
            if (permission is null || source is null) return Problem(statusCode: 503, title: "Bin 查詢尚未開放");
            var result = await CandidateHandler.ReadAsync(actor, search, page, pageSize, permission, source, ct);
            return result.Status == 200 ? Ok(result.Rows) : Problem(statusCode: result.Status, title: "Bin 無法查詢");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return Problem(statusCode: 503, title: "Bin 查詢暫時無法使用"); }
    }
}
