using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace YMes.Api.Wip;

[ApiController]
[Authorize]
[Route("api/wip/carrier-management")]
public sealed class Wp308CarrierManagementController(Wp308CarrierManagementRepository repository, ILogger<Wp308CarrierManagementController> logger) : ControllerBase
{
    [HttpGet("details")]
    public async Task<IActionResult> Details([FromQuery] string carrierNo, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        try { return Ok(await repository.DetailsAsync(carrierNo, ct)); }
        catch (Wp302CarrierRuleException ex) { return Problem(statusCode: ex.StatusCode, title: "載具管理查詢失敗", detail: ex.Message); }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        { HttpContext.Abort(); return new EmptyResult(); }
        catch (NpgsqlException ex)
        {
            logger.LogWarning("WP308 carrier management read failed ({ErrorType})", ex.GetType().Name);
            return Problem(statusCode: 503, title: "載具管理服務暫時無法使用", detail: "載具類別、現況表或讀取權限尚未就緒。");
        }
    }
}
