using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace YMes.Api.Wip;

[ApiController]
[Authorize]
[Route("api/wip/equipment-material-loading")]
public sealed class Wp301EquipmentMaterialLoadingController(
    Wp301EquipmentMaterialLoadingRepository repository,
    ILogger<Wp301EquipmentMaterialLoadingController> logger) : ControllerBase
{
    [HttpGet("lookups/equipment")]
    public Task<IActionResult> EquipmentLookup(
        [FromQuery] Wp301EquipmentMaterialLoadingLookupQuery query,
        CancellationToken cancellationToken) =>
        ExecuteAsync(() => repository.ListEquipmentAsync(query, cancellationToken));

    [HttpGet("lookups/work-orders")]
    public Task<IActionResult> WorkOrderLookup(
        [FromQuery] Wp301EquipmentMaterialLoadingLookupQuery query,
        CancellationToken cancellationToken) =>
        ExecuteAsync(() => repository.ListWorkOrdersAsync(query, cancellationToken));

    [HttpGet("equipment/{equipmentNo}/current-state")]
    public Task<IActionResult> CurrentState(
        string equipmentNo,
        [FromQuery] Wp301EquipmentMaterialStateQuery query,
        CancellationToken cancellationToken) =>
        ExecuteAsync(() => repository.GetCurrentStateAsync(equipmentNo, query, cancellationToken));

    private async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> action)
    {
        Response.Headers["Cache-Control"] = "no-store";
        try
        {
            return Ok(await action());
        }
        catch (Wp301EquipmentMaterialLoadingRuleException ex)
        {
            return Problem(statusCode: ex.StatusCode,
                title: "WP301 設備上料查詢失敗", detail: ex.Message);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            HttpContext.Abort();
            return new EmptyResult();
        }
        catch (NpgsqlException ex)
        {
            logger.LogWarning("WP301 equipment material loading read failed ({ErrorType})", ex.GetType().Name);
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "WP301 設備上料查詢服務尚未就緒",
                detail: "設備、工單或上料來源表／唯讀權限尚未就緒；未使用假資料。請稍後重試。");
        }
    }
}
