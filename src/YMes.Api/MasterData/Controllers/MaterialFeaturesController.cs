using MES.Api.Data;
using MES.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Globalization;
using System.Security.Claims;

namespace MES.Api.Controllers;

[ApiController]
[Route("api/materials")]
public sealed class MaterialFeaturesController(PostgresMasterDataRepository repository) : ControllerBase
{
    private string ActorUserNo => User.Identities.Single(identity => identity.IsAuthenticated).FindFirst(ClaimTypes.NameIdentifier)!.Value;

    [HttpGet("lookups/options")]
    public ActionResult<MaterialOptionsDto> Options() => Ok(new MaterialOptionsDto(
        repository.GetMaterialTypes(), repository.GetMaterialUnits(), repository.GetMaterialUnitTypes(),
        [new("0","EQP"),new("1","OP"),new("2","WIP INV"),new("3","MO")], [], []));

    [HttpGet("{no}/properties")]
    public IActionResult Properties(string no) => Execute(() => Ok(repository.GetMaterialProperties(no)));

    [HttpPost("{no}/properties")]
    [MaterialFeatureActorRequired]
    public IActionResult SaveProperty(string no, [FromBody] MaterialPropertyWriteRequest request) => Execute(() => Ok(repository.SaveMaterialProperty(no, request, ActorUserNo)));

    [HttpDelete("{no}/properties/{propertyNo}")]
    [MaterialFeatureActorRequired]
    public IActionResult DeleteProperty(string no, string propertyNo, [FromQuery] int dataStamp)
    {
        if (!HasSingleDataStamp(dataStamp)) return Problem(statusCode: 400, title: "物料子資料操作失敗", detail: "刪除時必須明確提供單一有效的 dataStamp。 ");
        return ExecuteAction(() => repository.DeleteMaterialProperty(no, propertyNo, dataStamp, ActorUserNo));
    }

    [HttpPost("{no}/properties/{propertyNo}/approve")]
    [MaterialFeatureActorRequired]
    public IActionResult ApproveProperty(string no, string propertyNo, [FromBody] MasterDataCommandRequest request) => Execute(() => Ok(repository.ApproveMaterialProperty(no, propertyNo, request.DataStamp, ActorUserNo)));

    [HttpGet("{no}/qc-items")]
    public IActionResult QCItems(string no) => Execute(() => Ok(repository.GetMaterialQCItems(no)));

    [HttpGet("{no}/qc-item-library")]
    public IActionResult QCItemLibrary(string no) => Execute(() => Ok(repository.GetMaterialQCItemLibrary(no)));

    [HttpPut("{no}/qc-items")]
    [MaterialFeatureActorRequired]
    public IActionResult SaveQCItems(string no, [FromBody] MaterialQCItemsWriteRequest request) => ExecuteAction(() => repository.SaveMaterialQCItems(no, request, ActorUserNo));

    [HttpGet("{no}/vendors")]
    public IActionResult Vendors(string no) => Execute(() => Ok(repository.GetMaterialVendors(no)));

    [HttpPost("{no}/vendors")]
    [MaterialFeatureActorRequired]
    public IActionResult AddVendor(string no, [FromBody] MaterialVendorWriteRequest request) => Execute(() => Ok(repository.SaveMaterialVendor(no, request, ActorUserNo, false)));

    [HttpPut("{no}/vendors/{vendorNo}")]
    [MaterialFeatureActorRequired]
    public IActionResult UpdateVendor(string no, string vendorNo, [FromBody] MaterialVendorWriteRequest request) => Execute(() =>
        Ok(repository.SaveMaterialVendor(no, request with { VendorNo = vendorNo }, ActorUserNo, true)));

    [HttpDelete("{no}/vendors/{vendorNo}")]
    [MaterialFeatureActorRequired]
    public IActionResult DeleteVendor(string no, string vendorNo, [FromQuery] int dataStamp)
    {
        if (!HasSingleDataStamp(dataStamp)) return Problem(statusCode: 400, title: "物料子資料操作失敗", detail: "刪除時必須明確提供單一有效的 dataStamp。 ");
        return ExecuteAction(() => repository.DeleteMaterialVendor(no, vendorNo, dataStamp, ActorUserNo));
    }

    [HttpGet("{no}/gum-hour")]
    public IActionResult GumHour(string no) => Execute(() => Ok(repository.GetMaterialGumHour(no)));

    [HttpPut("{no}/gum-hour")]
    [MaterialFeatureActorRequired]
    public IActionResult SaveGumHour(string no, [FromBody] MaterialGumHourWriteRequest request) => Execute(() => Ok(repository.SaveMaterialGumHour(no, request, ActorUserNo)));

    [HttpPost("import")]
    [MaterialFeatureActorRequired]
    public IActionResult Import([FromBody] IReadOnlyList<MaterialImportRowRequest> rows)
    {
        if (rows.Count > 1000) return BadRequest(new ProblemDetails { Status = 400, Title = "匯入失敗", Detail = "單次最多匯入 1000 筆。" });
        var results = new List<MaterialImportRowResult>(rows.Count);
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            try
            {
                repository.CreateMaterial(new MaterialWriteRequest
                {
                    MaterialNo = row.MaterialNo, MaterialName = row.MaterialName, MaterialType = row.MaterialType,
                    UnitNo = row.UnitNo, UnitType = string.IsNullOrWhiteSpace(row.UnitType) ? repository.ResolveMaterialUnitType(row.UnitNo) : row.UnitType, MaterialSpec = row.MaterialSpec,
                    Description = row.Description, PutInPlace = row.PutInPlace, CountWay = row.CountWay,
                    CheckLotNo = row.CheckLotNo,
                }, ActorUserNo);
                results.Add(new(i + 1, row.MaterialNo, true, "匯入成功。"));
            }
            catch (MasterDataRuleException ex) { results.Add(new(i + 1, row.MaterialNo, false, ex.Message)); }
        }
        return Ok(results);
    }

    private bool HasSingleDataStamp(int boundValue) =>
        Request.Query.TryGetValue("dataStamp", out var values) && values.Count == 1 &&
        int.TryParse(values[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) && parsed == boundValue;

    private IActionResult Execute(Func<IActionResult> action)
    {
        try { return action(); }
        catch (MasterDataRuleException ex) { return Problem(statusCode: ex.StatusCode, title: "物料子資料操作失敗", detail: ex.Message); }
    }

    private IActionResult ExecuteAction(Action action)
    {
        try { action(); return NoContent(); }
        catch (MasterDataRuleException ex) { return Problem(statusCode: ex.StatusCode, title: "物料子資料操作失敗", detail: ex.Message); }
    }
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class MaterialFeatureActorRequiredAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var identities = context.HttpContext.User.Identities.Where(identity => identity.IsAuthenticated).ToArray();
        if (identities.Length != 1) { context.Result = new UnauthorizedResult(); return; }
        var identifiers = identities[0].FindAll(ClaimTypes.NameIdentifier).ToArray();
        if (identifiers.Length != 1 || string.IsNullOrWhiteSpace(identifiers[0].Value))
            context.Result = new UnauthorizedResult();
    }
}
