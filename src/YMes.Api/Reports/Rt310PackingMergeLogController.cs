using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace YMes.Api.Reports;

[ApiController]
[Authorize]
[Route("api/reports/packing-combine-dismantle-logs")]
public sealed class Rt310PackingMergeLogController(
    Rt310PackingMergeLogRepository repository,
    ILogger<Rt310PackingMergeLogController> logger) : ControllerBase
{
    private const int MaximumRows = 500;
    private const int MaximumDateRangeDays = 31;

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? fromPackNo,
        [FromQuery] string? toPackNo,
        [FromQuery] string? moNo,
        [FromQuery] int? eventAction,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        CancellationToken cancellationToken = default)
    {
        Response.Headers.CacheControl = "no-store";

        if (!Normalize(fromPackNo, 50, out fromPackNo) ||
            !Normalize(toPackNo, 50, out toPackNo) ||
            !Normalize(moNo, 50, out moNo))
        {
            return BadRequestProblem("FromPackNo、ToPackNo 與 MONo 長度上限皆為 50 個字元。");
        }

        if (eventAction is < -9 or > 9)
            return BadRequestProblem("EventAction 必須介於 -9 至 9。");

        if ((startDate is null) != (endDate is null))
            return BadRequestProblem("StartDate 與 EndDate 必須同時提供，且使用不含時區的本地日期時間。");

        if (startDate is { } start && endDate is { } end)
        {
            if (start.Kind != DateTimeKind.Unspecified || end.Kind != DateTimeKind.Unspecified)
                return BadRequestProblem("StartDate 與 EndDate 必須是不含時區的本地日期時間。");
            if (start > end)
                return BadRequestProblem("StartDate 不可晚於 EndDate。");
            if ((end - start).TotalDays > MaximumDateRangeDays)
                return BadRequestProblem($"日期範圍不可超過 {MaximumDateRangeDays} 天。");
        }

        var filter = new Rt310PackingMergeLogFilter(fromPackNo, toPackNo, moNo, eventAction, startDate, endDate);
        if (!filter.HasCondition)
            return BadRequestProblem("至少提供一項有效條件：包裝編號前綴、工單、EventAction 或完整日期區間。");

        try
        {
            var result = await repository.SearchAsync(filter, MaximumRows, cancellationToken);
            if (result.TooMany)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "查詢結果超過單次回傳上限",
                    detail: $"結果超過 {MaximumRows} 筆；請增加 FromPackNo、ToPackNo、MONo 或縮小日期區間後重查。");
            }

            return Ok(result.Items);
        }
        catch (NpgsqlException ex)
        {
            logger.LogWarning("RT310 read failed ({ErrorType})", ex.GetType().Name);
            return Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "目前無法查詢包裝拆並箱歷程");
        }
    }

    private static bool Normalize(string? input, int maximumLength, out string? value)
    {
        value = input?.Trim();
        if (string.IsNullOrEmpty(value))
        {
            value = null;
            return true;
        }

        return value.Length <= maximumLength;
    }

    private ObjectResult BadRequestProblem(string detail) =>
        Problem(statusCode: StatusCodes.Status400BadRequest, title: "查詢條件無效", detail: detail);
}
