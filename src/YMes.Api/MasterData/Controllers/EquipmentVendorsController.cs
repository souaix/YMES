using System.Security.Claims;
using System.Globalization;
using MES.Api.Data;
using MES.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace MES.Api.Controllers;

[ApiController]
[Route("api/equipment/vendors")]
public sealed class EquipmentVendorsController(PostgresEquipmentVendorRepository repository) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<EquipmentVendorDto>> List([FromQuery] string? keyword, [FromQuery] int? issueState) =>
        Execute(() => repository.List(keyword, issueState));

    [HttpGet("{vendorNo}")]
    public ActionResult<EquipmentVendorDto> Get(string vendorNo) => Execute(() => repository.Get(vendorNo));

    [HttpPost]
    [EquipmentActorRequired]
    public IActionResult Create([FromBody] EquipmentVendorWriteRequest request) => CreateResult(() => repository.Create(request, ActorUserNo));

    [HttpPut("{vendorNo}")]
    [EquipmentActorRequired]
    public ActionResult<EquipmentVendorDto> Update(string vendorNo, [FromBody] EquipmentVendorWriteRequest request)
    {
        if (request.DataStampCount != 1) return MissingExpected();
        return Execute(() => repository.Update(vendorNo, request, ActorUserNo));
    }

    [HttpPost("{vendorNo}/approve")]
    [EquipmentActorRequired]
    public IActionResult Approve(string vendorNo, [FromQuery] long dataStamp)
    {
        if (!HasSingleExpected("dataStamp", dataStamp)) return MissingExpected();
        return ExecuteAction(() => repository.Approve(vendorNo, dataStamp, ActorUserNo));
    }

    [HttpDelete("{vendorNo}")]
    [EquipmentActorRequired]
    public IActionResult Delete(string vendorNo, [FromQuery] int issueState, [FromQuery] long dataStamp)
    {
        if (!HasSingleExpected("issueState", issueState) || !HasSingleExpected("dataStamp", dataStamp)) return MissingExpected();
        return ExecuteAction(() => repository.Delete(vendorNo, issueState, dataStamp));
    }

    [HttpGet("{vendorNo}/contactors")]
    public ActionResult<IReadOnlyList<EquipmentVendorContactorDto>> Contactors(string vendorNo) =>
        Execute(() => repository.Contactors(vendorNo));

    [HttpPost("{vendorNo}/contactors")]
    [EquipmentActorRequired]
    public IActionResult CreateContactor(string vendorNo, [FromBody] EquipmentVendorContactorWriteRequest request) =>
        CreateResult(() => repository.CreateContactor(vendorNo, request, ActorUserNo));

    [HttpPut("{vendorNo}/contactors/{contactorName}")]
    [EquipmentActorRequired]
    public ActionResult<EquipmentVendorContactorDto> UpdateContactor(string vendorNo, string contactorName, [FromBody] EquipmentVendorContactorWriteRequest request)
    {
        if (request.DataStampCount != 1) return MissingExpected();
        return Execute(() => repository.UpdateContactor(vendorNo, contactorName, request, ActorUserNo));
    }

    [HttpDelete("{vendorNo}/contactors/{contactorName}")]
    [EquipmentActorRequired]
    public IActionResult DeleteContactor(string vendorNo, string contactorName, [FromQuery] long dataStamp)
    {
        if (!HasSingleExpected("dataStamp", dataStamp)) return MissingExpected();
        return ExecuteAction(() => repository.DeleteContactor(vendorNo, contactorName, dataStamp));
    }

    private string ActorUserNo => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    private bool HasSingleExpected(string name, long boundValue) =>
        Request.Query.TryGetValue(name, out var values) && values.Count == 1 &&
        long.TryParse(values[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) && parsed == boundValue;

    private ObjectResult MissingExpected() => Problem(statusCode: 400, title: "設備供應商資料操作失敗", detail: "請明確提供單一有效的版本與必要狀態。 ");

    private ActionResult<T> Execute<T>(Func<T> action)
    {
        try { return Ok(action()); }
        catch (EquipmentRuleException ex) { return Problem(statusCode: ex.StatusCode, title: "設備供應商資料操作失敗", detail: ex.Message); }
    }

    private IActionResult CreateResult<T>(Func<T> action)
    {
        try { return Ok(action()); }
        catch (EquipmentRuleException ex) { return Problem(statusCode: ex.StatusCode, title: "設備供應商資料無法建立", detail: ex.Message); }
    }

    private IActionResult ExecuteAction(Action action)
    {
        try { action(); return NoContent(); }
        catch (EquipmentRuleException ex) { return Problem(statusCode: ex.StatusCode, title: "設備供應商資料操作失敗", detail: ex.Message); }
    }
}
