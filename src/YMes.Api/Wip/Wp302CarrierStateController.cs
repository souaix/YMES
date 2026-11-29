using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace YMes.Api.Wip;

[ApiController]
[Authorize]
[Route("api/wip/carrier-state")]
public sealed class Wp302CarrierStateController(
    Wp302CarrierStateRepository repository,
    ILogger<Wp302CarrierStateController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Carriers(
        [FromQuery] Wp302CarrierStateQuery query, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            var page = await repository.GetCarriersAsync(query, cancellationToken);
            Response.Headers["X-Page"] = page.Page.ToString(System.Globalization.CultureInfo.InvariantCulture);
            Response.Headers["X-Page-Size"] = page.PageSize.ToString(System.Globalization.CultureInfo.InvariantCulture);
            Response.Headers["X-Has-More"] = page.HasMore ? "true" : "false";
            return Ok(page.Items);
        }
        catch (Wp302CarrierStateRuleException ex)
        {
            return Problem(statusCode: ex.StatusCode, title: "WP302 載具現況查詢失敗", detail: ex.Message);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            HttpContext.Abort();
            return new EmptyResult();
        }
        catch (NpgsqlException ex)
        {
            logger.LogDebug(ex, "WP302 carrier read diagnostic");
            logger.LogWarning("WP302 carrier read failed ({ErrorType})", ex.GetType().Name);
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "WP302 載具現況查詢服務尚未就緒",
                detail: "載具現況唯讀資料來源尚未就緒；本次查詢沒有使用假資料。");
        }
    }

    [HttpGet("{carrierNo}/details")]
    public async Task<IActionResult> Details(string carrierNo, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            var items = await repository.GetDetailsAsync(carrierNo, cancellationToken);
            return Ok(items);
        }
        catch (Wp302CarrierStateRuleException ex)
        {
            return Problem(statusCode: ex.StatusCode, title: "WP302 載具明細查詢失敗", detail: ex.Message);
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            HttpContext.Abort();
            return new EmptyResult();
        }
        catch (NpgsqlException ex)
        {
            logger.LogDebug(ex, "WP302 detail read diagnostic");
            logger.LogWarning("WP302 detail read failed ({ErrorType})", ex.GetType().Name);
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "WP302 載具明細查詢服務尚未就緒",
                detail: "載具明細唯讀資料來源尚未就緒；本次查詢沒有使用假資料。");
        }
    }
}
