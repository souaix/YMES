using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace YMes.Api.Wip;

[ApiController]
[Authorize]
[Route("api/wip/carrier-state")]
public sealed class Wp302CarrierStateController(Wp302CarrierStateRepository repository, ILogger<Wp302CarrierStateController> logger) : ControllerBase
{
    [HttpGet]
    public Task<IActionResult> List([FromQuery] Wp302CarrierListQuery query, CancellationToken ct) =>
        ExecuteAsync(() => repository.ListAsync(query, ct));

    [HttpGet("{carrierNo}/details")]
    public Task<IActionResult> Details(string carrierNo, CancellationToken ct) =>
        ExecuteAsync(() => repository.DetailsAsync(carrierNo, ct));

    [HttpGet("details")]
    public Task<IActionResult> DetailsByQuery([FromQuery] string carrierNo, CancellationToken ct) =>
        ExecuteAsync(() => repository.DetailsAsync(carrierNo, ct));

    private async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> action)
    {
        Response.Headers.CacheControl = "no-store";
        try { return Ok(await action()); }
        catch (Wp302CarrierRuleException ex) { return Problem(statusCode: ex.StatusCode, title: "載具現況查詢失敗", detail: ex.Message); }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        { HttpContext.Abort(); return new EmptyResult(); }
        catch (NpgsqlException ex)
        {
            logger.LogWarning("WP302 carrier read failed ({ErrorType})", ex.GetType().Name);
            return Problem(statusCode: 503, title: "載具現況服務暫時無法使用", detail: "載具資料表或讀取權限尚未就緒。");
        }
    }
}
