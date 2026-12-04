using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.SystemSettings.LotProperty;

[ApiController]
[Authorize]
[Route("api/system/lot-properties")]
public sealed class LotPropertyReadController(IServiceProvider services) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? propertyNo, [FromQuery] int? issueState,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            var identities = User.Identities.Where(identity => identity.IsAuthenticated).ToArray();
            if (identities.Length != 1) return Problem(statusCode: 401, title: "請先登入");
            var ids = identities[0].FindAll(ClaimTypes.NameIdentifier).ToArray();
            if (ids.Length != 1 || !LotPropertyReadHandler.ValidActor(ids[0].Value))
                return Problem(statusCode: 401, title: "請先登入");
            var actor = ids[0].Value;
            foreach (var key in new[] { "propertyNo", "issueState", "page", "pageSize" })
            {
                if (Request.Query.TryGetValue(key, out var values) &&
                    (values.Count != 1 || string.IsNullOrWhiteSpace(values[0])))
                    return Problem(statusCode: 400, title: "查詢條件無效");
            }
            var permission = services.GetService<ILotPropertyReadPermission>();
            if (permission is null) return Problem(statusCode: 503, title: "生產批屬性查詢尚未開放");
            // Delay even source construction until after the permission gate and
            // query validation have succeeded.
            var result = await LotPropertyReadHandler.ListAsync(actor, propertyNo, issueState, page, pageSize, permission, new DeferredSource(services), ct);
            return result.Status == 200 ? Ok(result.Rows) : Problem(statusCode: result.Status, title: "生產批屬性無法查詢");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return Problem(statusCode: 503, title: "生產批屬性查詢暫時無法使用"); }
    }

    private sealed class DeferredSource(IServiceProvider provider) : ILotPropertyReadSource
    {
        public Task<IReadOnlyList<LotPropertyRow>> ListAsync(LotPropertyQuery query, CancellationToken cancellationToken)
        {
            var source = provider.GetService<ILotPropertyReadSource>() ?? throw new InvalidOperationException("SS305 source is not registered.");
            return source.ListAsync(query, cancellationToken);
        }
    }
}
