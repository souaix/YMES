using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace YMes.Api.Reports;

[ApiController]
[Authorize]
[Route("api/reports/cont-attrib-adjust-logs")]
public sealed class Rt801Controller(Rt801Repository repository, ILogger<Rt801Controller> logger) : ControllerBase
{
    private const int DefaultPageSize = 50;
    private const int MaximumPageSize = 100;
    private const int MaximumPage = 10_000;

    [HttpGet]
    public async Task<IActionResult> Reports(
        [FromQuery] string? lotNo,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        Response.Headers.CacheControl = "no-store";
        if (!TryPage(page, pageSize, out var error)) return BadRequestProblem(error!);
        if (!TryLotNo(lotNo, out var normalizedLotNo))
            return BadRequestProblem("LotNo 必填，去除空白後不可為空，長度上限 50。");

        try
        {
            var result = await repository.ReportsAsync(normalizedLotNo, page, pageSize, cancellationToken);
            SetPageHeaders(page, pageSize, result.HasMore);
            return Ok(result.Items);
        }
        catch (NpgsqlException ex)
        {
            Failure(ex);
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "目前無法查詢製程特性值調整記錄");
        }
    }

    [HttpGet("details")]
    public async Task<IActionResult> Adjustments(
        [FromQuery] string? lotNo,
        [FromQuery] string? logGroupSerial,
        [FromQuery] string? kind,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        Response.Headers.CacheControl = "no-store";
        if (!TryPage(page, pageSize, out var error)) return BadRequestProblem(error!);
        if (!TryLotNo(lotNo, out var normalizedLotNo))
            return BadRequestProblem("LotNo 必填，去除空白後不可為空，長度上限 50。");
        var normalizedSerial = logGroupSerial?.Trim();
        if (string.IsNullOrEmpty(normalizedSerial) || normalizedSerial.Length > 50)
            return BadRequestProblem("LogGroupSerial 必填，長度上限 50。");
        var normalizedKind = kind?.Trim().ToLowerInvariant();
        if (normalizedKind is not ("lot" or "component"))
            return BadRequestProblem("kind 僅接受 lot 或 component。");

        try
        {
            var result = await repository.AdjustmentsAsync(
                normalizedLotNo, normalizedSerial, normalizedKind, page, pageSize, cancellationToken);
            if (!result.ParentVisible)
                return NotFoundProblem("此 LogGroupSerial 不屬於指定 Lot 的可見報工記錄。");
            if (result.AmbiguousParent)
                return Problem(statusCode: StatusCodes.Status409Conflict,
                    title: "報工序號對應多個批號，無法安全判定歷程歸屬");
            SetPageHeaders(page, pageSize, result.Page.HasMore);
            return Ok(result.Page.Items);
        }
        catch (NpgsqlException ex)
        {
            Failure(ex);
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "目前無法查詢製程特性值異動明細");
        }
    }

    private bool TryPage(int page, int pageSize, out string? error)
    {
        if (page is < 1 or > MaximumPage)
        {
            error = $"page 必須介於 1 至 {MaximumPage}。";
            return false;
        }
        if (pageSize is < 1 or > MaximumPageSize)
        {
            error = $"pageSize 必須介於 1 至 {MaximumPageSize}。";
            return false;
        }
        error = null;
        return true;
    }

    private static bool TryLotNo(string? input, out string lotNo)
    {
        lotNo = input?.Trim().ToUpperInvariant() ?? "";
        return lotNo.Length is > 0 and <= 50;
    }

    private void SetPageHeaders(int page, int pageSize, bool hasMore)
    {
        Response.Headers["X-Page"] = page.ToString(CultureInfo.InvariantCulture);
        Response.Headers["X-Page-Size"] = pageSize.ToString(CultureInfo.InvariantCulture);
        Response.Headers["X-Has-More"] = hasMore ? "true" : "false";
    }

    private ObjectResult BadRequestProblem(string detail) =>
        Problem(statusCode: StatusCodes.Status400BadRequest, title: "查詢條件無效", detail: detail);

    private ObjectResult NotFoundProblem(string detail) =>
        Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到報工記錄", detail: detail);

    private void Failure(Exception exception) =>
        logger.LogWarning("RT801 read failed ({ErrorType})", exception.GetType().Name);
}
