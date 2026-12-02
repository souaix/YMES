using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Security.Claims;

namespace YMes.Api.Equipment;

// True must mean this server-derived actor may read the complete result set of EP301,
// including its data scope. Do not register a partial-scope policy with this store.
public interface ICarrierCategoryReadPermission { Task<bool> CanReadAllAsync(string actor, CancellationToken cancellationToken); }

[ApiController]
[Authorize]
[Route("api/equipment/carrier-categories")]
public sealed class CarrierCategoryReadController(IServiceProvider services, ILogger<CarrierCategoryReadController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int? issueState, [FromQuery] string? carrierCategory, CancellationToken cancellationToken)
    {
        if (issueState is not (-1 or 0 or 1 or 2) || !ValidText(carrierCategory))
            return Problem(statusCode: 400, title: "查詢條件無效", detail: "請選擇有效的狀態及最多 50 個字元的載具分類。 ");
        var term = string.IsNullOrWhiteSpace(carrierCategory) ? null : carrierCategory.Trim();
        try
        {
            var actor = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(actor)) return Problem(statusCode: 401, title: "登入身分無效");
            var gate = services.GetService<ICarrierCategoryReadPermission>();
            if (gate is null) return Problem(statusCode: 503, title: "載具分類服務暫時無法使用");
            if (!await gate.CanReadAllAsync(actor, cancellationToken)) return Problem(statusCode: 403, title: "無權查詢載具分類");
            var store = services.GetService<ICarrierCategoryReadStore>();
            if (store is null && services.GetService<NpgsqlDataSource>() is { } source)
                store = new PostgresCarrierCategoryReadStore(source);
            if (store is null) return Problem(statusCode: 503, title: "載具分類服務暫時無法使用");
            var rows = await store.ListAsync(issueState.Value, term, cancellationToken);
            if (rows.Count > PostgresCarrierCategoryReadStore.MaxRows)
                return Problem(statusCode: 413, title: "查詢結果過多", detail: "請縮小載具分類查詢條件。");
            return Ok(rows);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex)
        {
            logger.LogWarning("EP301 read unavailable: {ErrorType}", ex.GetType().Name);
            return Problem(statusCode: 503, title: "載具分類服務暫時無法使用");
        }
    }
    private static bool ValidText(string? value)
    {
        if (value is null) return true;
        if (value.Length > 50) return false;
        for (var i = 0; i < value.Length; i++)
        {
            if (value[i] == '\0') return false;
            if (char.IsHighSurrogate(value[i])) { if (++i >= value.Length || !char.IsLowSurrogate(value[i])) return false; }
            else if (char.IsLowSurrogate(value[i])) return false;
        }
        return true;
    }
}
