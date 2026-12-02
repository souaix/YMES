using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace YMes.Api.Equipment;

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
        var store = services.GetService<ICarrierCategoryReadStore>();
        if (store is null && services.GetService<NpgsqlDataSource>() is { } source)
            store = new PostgresCarrierCategoryReadStore(source);
        if (store is null) return Problem(statusCode: 503, title: "載具分類服務暫時無法使用");
        try
        {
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
