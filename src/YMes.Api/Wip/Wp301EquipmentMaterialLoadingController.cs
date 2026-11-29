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
    public Task<IActionResult> Equipment(
        [FromQuery] Wp301EquipmentLookupQuery query, CancellationToken cancellationToken) =>
        ExecutePageAsync(() => repository.GetEquipmentAsync(query, cancellationToken), "WP301 設備查找失敗");

    [HttpGet("current")]
    public Task<IActionResult> Current(
        [FromQuery] Wp301MountedMaterialQuery query, CancellationToken cancellationToken) =>
        ExecutePageAsync(() => repository.GetMountedMaterialsAsync(query, cancellationToken), "WP301 設備上料現況查詢失敗");

    [HttpGet("current/components")]
    public Task<IActionResult> Components(
        [FromQuery] Wp301MountedComponentQuery query, CancellationToken cancellationToken) =>
        ExecutePageAsync(() => repository.GetMountedComponentsAsync(query, cancellationToken), "WP301 上料元件明細查詢失敗");

    private async Task<IActionResult> ExecutePageAsync<T>(Func<Task<Wp301Page<T>>> action, string title)
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            var page = await action();
            Response.Headers["X-Page"] = page.Page.ToString(System.Globalization.CultureInfo.InvariantCulture);
            Response.Headers["X-Page-Size"] = page.PageSize.ToString(System.Globalization.CultureInfo.InvariantCulture);
            Response.Headers["X-Has-More"] = page.HasMore ? "true" : "false";
            return Ok(page.Items);
        }
        catch (Wp301EquipmentMaterialLoadingRuleException ex)
        {
            return Problem(statusCode: ex.StatusCode, title: title, detail: ex.Message);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            HttpContext.Abort();
            return new EmptyResult();
        }
        catch (NpgsqlException ex)
        {
            logger.LogDebug(ex, "WP301 read diagnostic");
            logger.LogWarning("WP301 read failed ({ErrorType})", ex.GetType().Name);
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "WP301 設備上料查詢服務尚未就緒",
                detail: "設備主檔或設備上料唯讀資料來源尚未就緒；本次查詢沒有使用假資料。");
        }
    }
}
