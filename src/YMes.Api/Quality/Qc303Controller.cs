using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace YMes.Api.Quality;

[ApiController]
[Authorize]
[Route("api/qc/spec-bases")]
public sealed class Qc303Controller(NpgsqlDataSource dataSource, ILogger<Qc303Controller> logger) : ControllerBase
{
    private readonly Qc303Repository _repository = new(dataSource);
    private string Actor => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.Identity?.Name ?? "";

    [HttpGet("qc-items")]
    public IActionResult QcItems() => Read(() => Ok(new { items = _repository.QcItems() }));

    [HttpGet]
    public IActionResult List([FromQuery] string qcItemNo, [FromQuery] int issueState) =>
        Read(() => Ok(new { items = _repository.List(qcItemNo, issueState) }));

    [HttpGet("{serial}/details")]
    public IActionResult Details(string serial) => LegacySerial(serial, () => Read(() => Ok(new { items = _repository.Details(serial) })));

    [HttpGet("~/api/qc/spec-bases-by-key/details")]
    public IActionResult DetailsByKey([FromQuery] string serial) => QuerySerial(() => Read(() => Ok(new { items = _repository.Details(serial) })));

    [HttpGet("factors/{factorNo}/options")]
    public IActionResult FactorOptions(string factorNo, [FromQuery] string qcItemNo) =>
        Read(() => Ok(new { items = _repository.FactorOptions(qcItemNo, factorNo) }));

    [HttpPost]
    public IActionResult Create([FromBody] Qc303SpecWriteRequest request) =>
        Mutate("create", request.QcItemNo, () => Ok(_repository.Create(request, Actor)));

    [HttpPut("{serial}")]
    public IActionResult Update(string serial, [FromBody] Qc303SpecWriteRequest request) =>
        LegacySerial(serial, () => UpdateSerial(serial, request));

    [HttpPut("~/api/qc/spec-bases-by-key")]
    public IActionResult UpdateByKey([FromQuery] string serial, [FromBody] Qc303SpecWriteRequest request) =>
        QuerySerial(() => UpdateSerial(serial, request));

    [HttpDelete("{serial}")]
    public IActionResult Delete(string serial, [FromBody] Qc303SpecStateRequest request) =>
        LegacySerial(serial, () => DeleteSerial(serial, request));

    [HttpDelete("~/api/qc/spec-bases-by-key")]
    public IActionResult DeleteByKey([FromQuery] string serial, [FromBody] Qc303SpecStateRequest request) =>
        QuerySerial(() => DeleteSerial(serial, request));

    [HttpPost("{serial}/approve")]
    public IActionResult Approve(string serial, [FromBody] Qc303SpecStateRequest request) =>
        LegacySerial(serial, () => ApproveSerial(serial, request));

    [HttpPost("~/api/qc/spec-bases-by-key/approve")]
    public IActionResult ApproveByKey([FromQuery] string serial, [FromBody] Qc303SpecStateRequest request) =>
        QuerySerial(() => ApproveSerial(serial, request));

    [HttpPost("{serial}/disapprove")]
    public IActionResult Disapprove(string serial, [FromBody] Qc303SpecStateRequest request) =>
        LegacySerial(serial, () => DisapproveSerial(serial, request));

    [HttpPost("~/api/qc/spec-bases-by-key/disapprove")]
    public IActionResult DisapproveByKey([FromQuery] string serial, [FromBody] Qc303SpecStateRequest request) =>
        QuerySerial(() => DisapproveSerial(serial, request));

    [HttpPost("copy")]
    public IActionResult Copy([FromBody] Qc303CopyRequest request) =>
        Mutate("copy", request.FromQcItemNo, () => Ok(_repository.Copy(request, Actor)));

    private IActionResult UpdateSerial(string serial, Qc303SpecWriteRequest request) =>
        Expected(request.IssueState, request.DataStamp, request.IssueStateCount, request.DataStampCount, true, () => Mutate("update", serial, () => Ok(_repository.Update(serial, request, Actor))));
    private IActionResult DeleteSerial(string serial, Qc303SpecStateRequest request) =>
        Expected(request.IssueState, request.DataStamp, request.IssueStateCount, request.DataStampCount, true, () => Mutate("delete", serial, () => Ok(_repository.Delete(serial, request, Actor))));
    private IActionResult ApproveSerial(string serial, Qc303SpecStateRequest request) =>
        Expected(request.IssueState, request.DataStamp, request.IssueStateCount, request.DataStampCount, false, () => Mutate("approve", serial, () => Ok(_repository.Approve(serial, request, Actor))));
    private IActionResult DisapproveSerial(string serial, Qc303SpecStateRequest request) =>
        Expected(request.IssueState, request.DataStamp, request.IssueStateCount, request.DataStampCount, true, () => Mutate("disapprove", serial, () => Ok(_repository.Disapprove(serial, request, Actor))));

    private IActionResult Expected(int? state, decimal? stamp, int stateCount, int stampCount, bool requiresState, Func<IActionResult> action) =>
        stamp is null || stampCount != 1 || (requiresState && (state is null || stateCount != 1)) || (!requiresState && stateCount > 1)
            ? Problem(statusCode: 400, title: "QC303 版本資料不足", detail: requiresState ? "必須提供 issueState 和 dataStamp。" : "必須提供 dataStamp。")
            : action();

    private IActionResult LegacySerial(string serial, Func<IActionResult> action) =>
        serial.IndexOfAny(['%', '/', '\\']) >= 0
            ? Problem(statusCode: 400, title: "QC303 序號路徑不明確", detail: "請改用精確序號查詢參數端點。")
            : action();

    private IActionResult QuerySerial(Func<IActionResult> action) =>
        Request.Query.TryGetValue("serial", out var values) && values.Count == 1
            ? action()
            : Problem(statusCode: 400, title: "QC303 序號不明確", detail: "必須指定且只能指定一個 serial。 ");

    private IActionResult Mutate(string actionName, string subject, Func<IActionResult> action)
    {
        try
        {
            var result = action();
            logger.LogInformation("QC303 {Action} completed for {Subject} by {Actor}", actionName, subject, Actor);
            return result;
        }
        catch (Qc303RuleException ex)
        {
            logger.LogWarning("QC303 {Action} rejected for {Subject} by {Actor}: {Reason}", actionName, subject, Actor, ex.Message);
            return Problem(statusCode: ex.StatusCode, title: "QC303 品管規格操作失敗", detail: ex.Message);
        }
        catch (PostgresException)
        {
            logger.LogError("QC303 {Action} failed in PostgreSQL for {Subject} by {Actor}", actionName, subject, Actor);
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "QC303 資料操作失敗", detail: "資料庫操作結果未確認，請重新查詢資料後再決定是否重試。");
        }
    }

    private IActionResult Read(Func<IActionResult> action)
    {
        try { return action(); }
        catch (Qc303RuleException ex)
        {
            return Problem(statusCode: ex.StatusCode, title: "QC303 品管規格查詢失敗", detail: ex.Message);
        }
        catch (PostgresException)
        {
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "QC303 資料查詢失敗", detail: "YMES 資料庫查詢失敗，請確認資料表與共用資源已部署。");
        }
    }
}
