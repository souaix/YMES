using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.Wip.BumpMap;

// Distinct permissions: enabling State must not enable History or vice versa.
public interface IBumpStateReadPermission { Task<bool> CanReadAsync(string actor, CancellationToken ct); }
public interface IBumpHistoryReadPermission { Task<bool> CanReadAsync(string actor, CancellationToken ct); }

[ApiController]
[Authorize]
[Route("api/wip/bump-map-files")]
public sealed class BumpMapReadController(IServiceProvider services) : ControllerBase
{
    [HttpGet("state")]
    public Task<IActionResult> State([FromQuery] string? prefix, [FromQuery] DateTime? from, [FromQuery] DateTime? to,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default) =>
        Execute(ReadMode.State, prefix, from, to, page, pageSize, ct);

    [HttpGet("history")]
    public Task<IActionResult> History([FromQuery] string? prefix, [FromQuery] DateTime? from, [FromQuery] DateTime? to,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default) =>
        Execute(ReadMode.History, prefix, from, to, page, pageSize, ct);

    private async Task<IActionResult> Execute(ReadMode mode, string? prefix, DateTime? from, DateTime? to, int page, int pageSize, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            var actor = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(actor)) return Problem(statusCode: 401, title: "請先登入");
            var source = services.GetService<IBumpSource>();
            IBumpReadPermission? permission = mode switch
            {
                ReadMode.State when services.GetService<IBumpStateReadPermission>() is { } state => new PermissionAdapter(state.CanReadAsync),
                ReadMode.History when services.GetService<IBumpHistoryReadPermission>() is { } history => new PermissionAdapter(history.CanReadAsync),
                _ => null
            };
            if (permission is null || source is null) return Problem(statusCode: 503, title: "Bump MAP 查詢尚未開放");
            var result = await CandidateHandler.ReadAsync(actor, mode, prefix, from, to, page, pageSize, permission, source, ct);
            return result.Status == 200 ? Ok(result.Rows) : Problem(statusCode: result.Status, title: "Bump MAP 無法查詢");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return Problem(statusCode: 503, title: "Bump MAP 查詢暫時無法使用"); }
    }

    private sealed class PermissionAdapter(Func<string, CancellationToken, Task<bool>> canRead) : IBumpReadPermission
    {
        public Task<bool> CanReadAsync(string actor, ReadMode mode, CancellationToken token) => canRead(actor, token);
    }
}
