using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace YMes.Api.Wip;

[ApiController]
[Authorize]
[Route("api/wip/semi-inventory")]
public sealed class Wp604SemiInventoryController(
    Wp604SemiInventoryRepository repository,
    ILogger<Wp604SemiInventoryController> logger) : ControllerBase
{
    [HttpGet("lookups/inventories")]
    public async Task<IActionResult> Inventories(
        [FromQuery] Wp604InventoryLookupQuery query, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            return Page(await repository.GetInventoriesAsync(query, cancellationToken));
        }
        catch (Wp604SemiInventoryRuleException ex) { return RuleProblem(ex); }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            HttpContext.Abort();
            return new EmptyResult();
        }
        catch (NpgsqlException ex) { return DatabaseProblem(ex, "WP604 inventory lookup"); }
    }

    [HttpGet("stock")]
    public async Task<IActionResult> Stock(
        [FromQuery] Wp604StockQuery query, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            return Page(await repository.GetStockAsync(query, cancellationToken));
        }
        catch (Wp604SemiInventoryRuleException ex) { return RuleProblem(ex); }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            HttpContext.Abort();
            return new EmptyResult();
        }
        catch (NpgsqlException ex) { return DatabaseProblem(ex, "WP604 stock query"); }
    }

    [HttpGet("stock/details")]
    public async Task<IActionResult> StockDetails(
        [FromQuery] Wp604StockDetailQuery query, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            return Ok(await repository.GetStockDetailsAsync(query, cancellationToken));
        }
        catch (Wp604SemiInventoryRuleException ex) { return RuleProblem(ex); }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            HttpContext.Abort();
            return new EmptyResult();
        }
        catch (NpgsqlException ex) { return DatabaseProblem(ex, "WP604 stock detail query"); }
    }

    [HttpGet("semi-in/tickets")]
    public async Task<IActionResult> SemiInTickets(
        [FromQuery] Wp604TicketLookupQuery query, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            return Page(await repository.GetSemiInTicketsAsync(query, cancellationToken));
        }
        catch (Wp604SemiInventoryRuleException ex) { return RuleProblem(ex); }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            HttpContext.Abort();
            return new EmptyResult();
        }
        catch (NpgsqlException ex) { return DatabaseProblem(ex, "WP604 SEMI In ticket lookup"); }
    }

    [HttpGet("semi-in/tickets/{semiInNo}")]
    public async Task<IActionResult> SemiInTicketDetails(string semiInNo, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            return Ok(await repository.GetSemiInTicketDetailsAsync(semiInNo, cancellationToken));
        }
        catch (Wp604SemiInventoryRuleException ex) { return RuleProblem(ex); }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            HttpContext.Abort();
            return new EmptyResult();
        }
        catch (NpgsqlException ex) { return DatabaseProblem(ex, "WP604 SEMI In ticket detail"); }
    }

    private IActionResult Page<T>(Wp604Page<T> page)
    {
        Response.Headers["X-Page"] = page.Page.ToString(System.Globalization.CultureInfo.InvariantCulture);
        Response.Headers["X-Page-Size"] = page.PageSize.ToString(System.Globalization.CultureInfo.InvariantCulture);
        Response.Headers["X-Has-More"] = page.HasMore ? "true" : "false";
        return Ok(page.Items);
    }

    private IActionResult RuleProblem(Wp604SemiInventoryRuleException ex) =>
        Problem(statusCode: ex.StatusCode, title: "WP604 半成品庫查詢失敗", detail: ex.Message);

    private IActionResult DatabaseProblem(NpgsqlException ex, string diagnostic)
    {
        logger.LogDebug(ex, "{Diagnostic} details", diagnostic);
        logger.LogWarning("{Diagnostic} failed ({ErrorType})", diagnostic, ex.GetType().Name);
        return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
            title: "WP604 半成品庫查詢服務尚未就緒",
            detail: "半成品庫唯讀資料來源尚未就緒；本次查詢沒有使用假資料。");
    }
}

public sealed class Wp604StockDetailQuery
{
    public string? InventoryNo { get; init; }
    public string? LotNo { get; init; }
    public string? LocatorNo { get; init; }
}
