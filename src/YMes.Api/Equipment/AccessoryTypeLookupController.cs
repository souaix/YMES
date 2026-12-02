using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace YMes.Api.Equipment;

[ApiController]
[Authorize]
[Route("api/equipment/accessory-types")]
public sealed class AccessoryTypeLookupController(IServiceProvider services, ILogger<AccessoryTypeLookupController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int? issueState, CancellationToken cancellationToken)
    {
        if (issueState != 2)
            return Problem(statusCode: 400, title: "查詢條件無效", detail: "目前僅提供已核准配件類別選項，請指定 issueState=2。");
        var store = services.GetService<IAccessoryTypeLookupStore>();
        if (store is null && services.GetService<NpgsqlDataSource>() is { } source)
            store = new PostgresAccessoryTypeLookupStore(source);
        if (store is null) return Problem(statusCode: 503, title: "配件類別選項暫時無法使用");
        try
        {
            var rows = await store.ListAsync(cancellationToken);
            if (rows.Count > PostgresAccessoryTypeLookupStore.MaxRows)
                return Problem(statusCode: 413, title: "配件類別選項過多", detail: "請聯絡系統管理員處理選項數量。");
            return Ok(rows);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex)
        {
            logger.LogWarning("Accessory type lookup unavailable: {ErrorType}", ex.GetType().Name);
            return Problem(statusCode: 503, title: "配件類別選項暫時無法使用");
        }
    }
}
