using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Security.Claims;

namespace YMes.Api.Equipment;

// True grants this server-derived actor the complete approved-option data scope.
// A partial data-scope policy requires a separately scoped store, not this interface.
public interface IAccessoryTypeLookupPermission { Task<bool> CanReadAllAsync(string actor, CancellationToken cancellationToken); }

[ApiController]
[Authorize]
[Route("api/equipment/accessory-types")]
public sealed class AccessoryTypeLookupController(IServiceProvider services, ILogger<AccessoryTypeLookupController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int? issueState, [FromQuery] string? view, [FromQuery] string? search, CancellationToken cancellationToken)
    {
        if (view is not null && view != "master") return Problem(statusCode: 400, title: "查詢條件無效");
        if (view == "master")
        {
            if (issueState is null) return Problem(statusCode: 400, title: "查詢條件無效");
            // No permission or data source is registered by default. Registration requires verified
            // Function/data authorization and an appropriately restricted data source.
            var gate = services.GetService<IAccessoryTypeMasterPermission>();
            var masterSource = services.GetService<IAccessoryTypeMasterSource>();
            if (gate is null || masterSource is null) return Problem(statusCode: 503, title: "配件類別主檔暫時無法使用");
            var result = await AccessoryTypeMasterHandler.ReadAsync(User.FindFirstValue(ClaimTypes.NameIdentifier), issueState.Value, search, gate, masterSource, cancellationToken);
            return result.Status == 200 ? Ok(result.Rows) : Problem(statusCode: result.Status, title: "配件類別主檔無法查詢");
        }
        if (issueState != 2)
            return Problem(statusCode: 400, title: "查詢條件無效", detail: "目前僅提供已核准配件類別選項，請指定 issueState=2。");
        try
        {
            var actor = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(actor)) return Problem(statusCode: 401, title: "登入身分無效");
            var gate = services.GetService<IAccessoryTypeLookupPermission>();
            if (gate is null) return Problem(statusCode: 503, title: "配件類別選項暫時無法使用");
            if (!await gate.CanReadAllAsync(actor, cancellationToken)) return Problem(statusCode: 403, title: "無權查詢配件類別選項");
            var store = services.GetService<IAccessoryTypeLookupStore>();
            if (store is null && services.GetService<NpgsqlDataSource>() is { } source)
                store = new PostgresAccessoryTypeLookupStore(source);
            if (store is null) return Problem(statusCode: 503, title: "配件類別選項暫時無法使用");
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
