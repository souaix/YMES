using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace YMes.Api.Wip;

[ApiController]
[Authorize]
[Route("api/wip/lot-property-adjust")]
public sealed class Wp913LotPropertyAdjustController(
    Wp913LotPropertyAdjustRepository repository,
    ILogger<Wp913LotPropertyAdjustController> logger) : ControllerBase
{
    private const int DefaultPageSize = 50;
    private const int MaximumPageSize = 100;
    private const int MaximumPage = 1_000;

    private string Actor => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.Identity?.Name ?? "";
    // Oracle's ComputerName field is optional; the API does not trust an unverified proxy/client header as a host name.
    private string? ClientAddress => null;

    [HttpGet("lots/{lotNo}")]
    public Task<IActionResult> Lot(string lotNo, CancellationToken token) => Run(
        () => repository.LotAsync(lotNo, token), "目前無法查詢生產批屬性");

    [HttpGet("lots/{lotNo}/properties")]
    public Task<IActionResult> LotProperties(string lotNo, [FromQuery] int page = 1,
        [FromQuery] int pageSize = DefaultPageSize, CancellationToken token = default) =>
        Page(() => repository.LotPropertiesAsync(lotNo, page, pageSize, token), page, pageSize,
            "目前無法查詢生產批屬性");

    [HttpGet("lots/{lotNo}/components")]
    public Task<IActionResult> Components(string lotNo, [FromQuery] int page = 1,
        [FromQuery] int pageSize = DefaultPageSize, CancellationToken token = default) =>
        Page(() => repository.ComponentsAsync(lotNo, page, pageSize, token), page, pageSize,
            "目前無法查詢批次元件");

    [HttpGet("lots/{lotNo}/components/{componentNo}/properties")]
    public Task<IActionResult> ComponentProperties(string lotNo, string componentNo,
        [FromQuery] int page = 1, [FromQuery] int pageSize = DefaultPageSize,
        CancellationToken token = default) =>
        Page(() => repository.ComponentPropertiesAsync(lotNo, componentNo, page, pageSize, token),
            page, pageSize, "目前無法查詢元件屬性");

    [HttpGet("definitions")]
    public Task<IActionResult> Definitions([FromQuery] string? kind, [FromQuery] string? search,
        [FromQuery] int page = 1, [FromQuery] int pageSize = DefaultPageSize,
        CancellationToken token = default) =>
        Page(() => repository.DefinitionsAsync(kind, search, page, pageSize, token), page, pageSize,
            "目前無法查詢屬性定義");

    [HttpPost("properties")]
    public Task<IActionResult> Add([FromBody] Wp913PropertyChange request, CancellationToken token) =>
        Run(() => repository.AddAsync(request, Actor, ClientAddress, token), "目前無法新增生產批屬性");

    [HttpPut("properties")]
    public Task<IActionResult> Edit([FromBody] Wp913PropertyChange request, CancellationToken token) =>
        Run(() => repository.EditAsync(request, Actor, ClientAddress, token), "目前無法修改生產批屬性");

    [HttpDelete("properties")]
    public Task<IActionResult> Delete([FromBody] Wp913PropertyChange request, CancellationToken token) =>
        Run(() => repository.DeleteAsync(request, Actor, ClientAddress, token), "目前無法刪除生產批屬性");

    private async Task<IActionResult> Page<T>(Func<Task<Wp913Page<T>>> action, int page, int pageSize,
        string failureTitle)
    {
        Response.Headers.CacheControl = "no-store";
        if (!TryPage(page, pageSize, out var detail))
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "分頁條件無效", detail: detail);
        try
        {
            var result = await action();
            SetPageHeaders(page, pageSize, result.HasMore);
            return Ok(result.Items);
        }
        catch (Wp913RuleException ex) { return RuleProblem(ex); }
        catch (NpgsqlException ex) { Failure(ex); return Problem(statusCode: 503, title: failureTitle); }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        { HttpContext.Abort(); return new EmptyResult(); }
    }

    private async Task<IActionResult> Run<T>(Func<Task<T>> action, string failureTitle)
    {
        Response.Headers.CacheControl = "no-store";
        try { return Ok(await action()); }
        catch (Wp913RuleException ex) { return RuleProblem(ex); }
        catch (JsonException)
        { return Problem(statusCode: 400, title: "表單格式無效", detail: "必要欄位遺漏或型別不符。"); }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        { return Problem(statusCode: 409, title: "屬性已存在", detail: "資料已變更，請重新查詢後再操作。"); }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.SerializationFailure
            || ex.SqlState == PostgresErrorCodes.DeadlockDetected
            || ex.SqlState == PostgresErrorCodes.LockNotAvailable)
        { return Problem(statusCode: 409, title: "資料已變更", detail: "請重新查詢後再操作。"); }
        catch (NpgsqlException ex) { Failure(ex); return Problem(statusCode: 503, title: failureTitle); }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        { HttpContext.Abort(); return new EmptyResult(); }
    }

    private ObjectResult RuleProblem(Wp913RuleException ex) =>
        Problem(statusCode: ex.StatusCode, title: "生產批屬性操作失敗", detail: ex.Message);

    private bool TryPage(int page, int pageSize, out string? error)
    {
        if (page is < 1 or > MaximumPage)
        { error = $"page 必須介於 1 至 {MaximumPage}。"; return false; }
        if (pageSize is < 1 or > MaximumPageSize)
        { error = $"pageSize 必須介於 1 至 {MaximumPageSize}。"; return false; }
        error = null; return true;
    }

    private void SetPageHeaders(int page, int pageSize, bool hasMore)
    {
        Response.Headers["X-Page"] = page.ToString(CultureInfo.InvariantCulture);
        Response.Headers["X-Page-Size"] = pageSize.ToString(CultureInfo.InvariantCulture);
        Response.Headers["X-Has-More"] = hasMore ? "true" : "false";
    }

    private void Failure(Exception ex)
    {
        var sqlState = ex is PostgresException postgres ? postgres.SqlState : "n/a";
        logger.LogWarning("WP913 property operation failed ({ErrorType}, SQLSTATE {SqlState}) for {Actor}",
            ex.GetType().Name, sqlState, Actor);
    }
}
