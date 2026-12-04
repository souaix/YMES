using System.Security.Claims;
using System.Globalization;
using MES.Api.Data;
using MES.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Npgsql;

namespace MES.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class MasterDataController(IMasterDataRepository repository, ILogger<MasterDataController> logger) : ControllerBase
{
    [HttpGet("operations")]
    public ActionResult<IReadOnlyList<OperationDto>> ListOperations([FromQuery] string? keyword, [FromQuery] int? issueState) => Execute(() => repository.ListOperations(keyword, issueState));

    [HttpGet("operations/{no}")]
    public ActionResult<OperationDto> GetOperation(string no) => Execute(() => repository.GetOperation(no));

    [HttpPost("operations")]
    [OperationActorRequired]
    public ActionResult<OperationDto> CreateOperation([FromBody] OperationWriteRequest request) => Create(() => repository.CreateOperation(request, OperationActor), x => $"/api/operations/{Uri.EscapeDataString(x.OperationNo)}");

    [HttpPut("operations/{no}")]
    [OperationActorRequired]
    public ActionResult<OperationDto> UpdateOperation(string no, [FromBody] OperationWriteRequest request) => Execute(() => repository.UpdateOperation(no, request, OperationActor), "作業資料無法更新");

    [HttpPost("operations/{no}/approve")]
    [OperationActorRequired]
    public ActionResult<OperationDto> ApproveOperation(string no, [FromBody] MasterDataCommandRequest request) => Execute(() => repository.ApproveOperation(no, request.DataStamp, OperationActor), "作業無法核准");

    [HttpDelete("operations/{no}")]
    [OperationActorRequired]
    public IActionResult DeleteOperation(string no, [FromQuery] int issueState, [FromQuery] int dataStamp)
    {
        if (!HasSingleOperationExpected("issueState", issueState) || !HasSingleOperationExpected("dataStamp", dataStamp))
            return Problem(statusCode: 400, title: "作業無法刪除或停用", detail: "請明確提供單一有效的狀態與資料版本。");
        return ExecuteAction(() => repository.DeleteOperation(no, issueState, dataStamp, OperationActor), "作業無法刪除或停用");
    }

    [HttpGet("materials")]
    public ActionResult<IReadOnlyList<MaterialDto>> ListMaterials([FromQuery] string? keyword, [FromQuery] int? issueState, [FromQuery] string? materialType, [FromQuery] string? materialNoPrefix) => Execute(() => repository.ListMaterials(keyword, issueState, materialType, materialNoPrefix));

    [HttpGet("materials/{no}")]
    public ActionResult<MaterialDto> GetMaterial(string no) => Execute(() => repository.GetMaterial(no));

    [HttpPost("materials")]
    [MaterialMasterActorRequired]
    public ActionResult<MaterialDto> CreateMaterial([FromBody] MaterialWriteRequest request) => Create(() => repository.CreateMaterial(request, MaterialActor), x => $"/api/materials/{Uri.EscapeDataString(x.MaterialNo)}");

    [HttpPut("materials/{no}")]
    [MaterialMasterActorRequired]
    public ActionResult<MaterialDto> UpdateMaterial(string no, [FromBody] MaterialWriteRequest request)
    {
        if (request.DataStampCount != 1) return Problem(statusCode: 400, title: "物料資料無法更新", detail: "請明確提供單一有效的資料版本。");
        return Execute(() => repository.UpdateMaterial(no, request, MaterialActor), "物料資料無法更新");
    }

    [HttpPost("materials/{no}/approve")]
    [MaterialMasterActorRequired]
    public ActionResult<MaterialDto> ApproveMaterial(string no, [FromBody] MaterialApprovalBody request)
    {
        if (request.DataStampCount != 1) return Problem(statusCode: 400, title: "物料無法核准", detail: "請明確提供單一有效的資料版本。");
        return Execute(() => repository.ApproveMaterial(no, request.DataStamp, MaterialActor), "物料無法核准");
    }

    [HttpDelete("materials/{no}")]
    [MaterialMasterActorRequired]
    public IActionResult DeleteMaterial(string no, [FromQuery] int issueState, [FromQuery] int dataStamp)
    {
        if (!HasSingleMaterialExpected("issueState", issueState) || !HasSingleMaterialExpected("dataStamp", dataStamp))
            return Problem(statusCode: 400, title: "物料無法刪除或停用", detail: "請明確提供單一有效的狀態與資料版本。");
        return ExecuteAction(() => repository.DeleteMaterial(no, issueState, dataStamp, MaterialActor), "物料無法刪除或停用");
    }

    [HttpGet("processes")]
    public ActionResult<IReadOnlyList<ProcessDto>> ListProcesses([FromQuery] string? keyword, [FromQuery] int? issueState) => Execute(() => repository.ListProcesses(keyword, issueState));

    [HttpGet("processes/{no}/{version}")]
    public ActionResult<ProcessDto> GetProcess(string no, string version) => Execute(() => repository.GetProcess(no, version));

    [HttpPost("processes")]
    [ProcessActorRequired]
    public ActionResult<ProcessDto> CreateProcess([FromBody] ProcessWriteRequest request) => Create(() => repository.CreateProcess(request, ProcessActor), x => $"/api/processes/{Uri.EscapeDataString(x.ProcessNo)}/{Uri.EscapeDataString(x.ProcessVersion)}");

    [HttpPut("processes/{no}/{version}")]
    [ProcessActorRequired]
    public ActionResult<ProcessDto> UpdateProcess(string no, string version, [FromBody] ProcessWriteRequest request) => Execute(() => repository.UpdateProcess(no, version, request, ProcessActor), "流程資料無法更新");

    [HttpPost("processes/{no}/{version}/approve")]
    [ProcessActorRequired]
    public ActionResult<ProcessDto> ApproveProcess(string no, string version, [FromBody] MasterDataCommandRequest request) => Execute(() => repository.ApproveProcess(no, version, request.DataStamp, ProcessActor), "流程無法核准");

    [HttpPost("processes/{no}/{version}/new-version")]
    [ProcessActorRequired]
    public ActionResult<ProcessDto> NewProcessVersion(string no, string version) => Execute(() => repository.CreateProcessVersion(no, version, ProcessActor), "無法產生新流程版本");

    [HttpPost("processes/{no}/{version}/set-current")]
    [ProcessActorRequired]
    public ActionResult<ProcessDto> SetCurrentProcess(string no, string version, [FromBody] MasterDataCommandRequest request) => Execute(() => repository.SetCurrentProcess(no, version, request.DataStamp, ProcessActor), "無法設定目前流程版本");

    [HttpGet("processes/{no}/{version}/graph")]
    public ActionResult<ProcessGraphDto> GetGraph(string no, string version) => Execute(() => repository.GetGraph(no, version));

    [HttpPut("processes/{no}/{version}/graph")]
    [ProcessActorRequired]
    public ActionResult<ProcessGraphDto> UpdateGraph(string no, string version, [FromBody] ProcessGraphDto request) => Execute(() => repository.UpdateGraph(no, version, request, ProcessActor), "流程圖無法儲存");

    [HttpDelete("processes/{no}/{version}")]
    [ProcessActorRequired]
    public IActionResult DeleteProcess(string no, string version, [FromQuery] int issueState, [FromQuery] int dataStamp) => ExecuteAction(() => repository.DeleteProcess(no, version, issueState, dataStamp, ProcessActor), "流程無法刪除或停用");

    [HttpGet("products")]
    public ActionResult<IReadOnlyList<ProductDto>> ListProducts([FromQuery] string? keyword, [FromQuery] int? issueState) => ExecuteProduct(() => repository.ListProducts(keyword, issueState));

    [HttpGet("products/{no}/versions/{version}")]
    public ActionResult<ProductDto> GetProduct(string no, string version) => ExecuteProduct(() => repository.GetProduct(no, version));

    [HttpPost("products")]
    [ProductActorRequired]
    public ActionResult<ProductDto> CreateProduct([FromBody] ProductWriteRequest request) => CreateProductResource(() => repository.CreateProduct(request, ProductActor));

    [HttpPut("products/{no}/versions/{version}")]
    [ProductActorRequired]
    public ActionResult<ProductDto> UpdateProduct(string no, string version, [FromBody] ProductUpdateRequest request) => ExecuteProduct(() => repository.UpdateProduct(no, version, request, ProductActor), "產品資料無法更新");

    [HttpPost("products/{no}/versions/{version}/approve")]
    [ProductActorRequired]
    public ActionResult<ProductDto> ApproveProduct(string no, string version, [FromBody] ProductCommandRequest request) => ExecuteProduct(() => repository.ApproveProduct(no, version, request.IssueState, request.DataStamp, ProductActor), "產品無法核准");

    [HttpPost("products/{no}/versions/{version}/set-current")]
    [ProductActorRequired]
    public ActionResult<ProductDto> SetCurrentProduct(string no, string version, [FromBody] ProductCommandRequest request) => ExecuteProduct(() => repository.SetCurrentProduct(no, version, request.IssueState, request.DataStamp, ProductActor), "無法設定目前產品版本");

    [HttpPost("products/{no}/versions/{version}/new-version")]
    [ProductActorRequired]
    public ActionResult<ProductDto> NewProductVersion(string no, string version) => ExecuteProduct(() => repository.CreateProductVersion(no, version, ProductActor), "無法產生新產品版本");

    [HttpDelete("products/{no}/versions/{version}")]
    [ProductActorRequired]
    public IActionResult DeleteProduct(string no, string version, [FromQuery] int? issueState, [FromQuery] decimal? dataStamp) => ExecuteProductAction(() =>
    {
        if (!Request.Query.ContainsKey(nameof(issueState)) || !Request.Query.ContainsKey(nameof(dataStamp)))
            throw new MasterDataRuleException(400, "刪除產品必須明確提供 issueState 與 dataStamp；來源 NULL 使用 issueState= 或 dataStamp=，不可省略版本條件。");
        repository.DeleteProduct(no, version, issueState, dataStamp, ProductActor);
    }, "產品無法刪除或停用");

    [HttpGet("products/{no}/versions/{version}/processes")]
    public ActionResult<IReadOnlyList<ProductProcessDto>> GetProductProcesses(string no, string version) => Execute(() => repository.GetProductProcesses(no, version));

    [HttpPost("products/{no}/versions/{version}/processes")]
    [ProductActorRequired]
    public ActionResult<ProductProcessDto> AddProductProcess(string no, string version, [FromBody] ProductProcessWriteRequest request) => Create(() => repository.AddProductProcess(no, version, request, ProductActor));

    [HttpPut("products/{no}/versions/{version}/processes/{processNo}/{selector}")]
    [ProductActorRequired]
    public ActionResult<ProductProcessDto> UpdateProductProcess(string no, string version, string processNo, string selector, [FromBody] ProductProcessWriteRequest request) =>
        Execute(() => repository.UpdateProductProcess(no, version, processNo, selector, request, ProductActor), "產品流程無法更新");

    [HttpDelete("products/{no}/versions/{version}/processes/{processNo}/{selector}")]
    [ProductActorRequired]
    public IActionResult DeleteProductProcess(string no, string version, string processNo, string selector, [FromQuery] int moTypeNo, [FromQuery] string productionSegmentNo) =>
        ExecuteAction(() => repository.DeleteProductProcess(no, version, moTypeNo, productionSegmentNo, processNo, selector, ProductActor), "產品流程無法刪除");

    [HttpGet("products/{no}/versions/{version}/bom")]
    public ActionResult<IReadOnlyList<ProductBomDto>> GetBom(string no, string version) => Execute(() => repository.GetBom(no, version));

    [HttpPost("products/{no}/versions/{version}/bom")]
    [ProductActorRequired]
    public ActionResult<ProductBomDto> AddBom(string no, string version, [FromBody] ProductBomWriteRequest request) => Create(() => repository.AddBom(no, version, request, ProductActor));

    [HttpDelete("products/{no}/versions/{version}/bom/{id}")]
    [ProductActorRequired]
    public IActionResult DeleteBom(string no, string version, string id) => ExecuteAction(() => repository.DeleteBom(no, version, id, ProductActor), "BOM 無法刪除");

    private bool HasSingleOperationExpected(string name, int boundValue) =>
        Request.Query.TryGetValue(name, out var values) && values.Count == 1 &&
        int.TryParse(values[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) && parsed == boundValue;

    private bool HasSingleMaterialExpected(string name, int boundValue) =>
        Request.Query.TryGetValue(name, out var values) && values.Count == 1 &&
        int.TryParse(values[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) && parsed == boundValue;

    private string OperationActor => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private string MaterialActor => User.Identities.Single(identity => identity.IsAuthenticated).FindFirst(ClaimTypes.NameIdentifier)!.Value;
    private string ProductActor => User.Identities.Single(identity => identity.IsAuthenticated).FindFirst(ClaimTypes.NameIdentifier)!.Value;
    private string ProcessActor => User.Identities.Single(identity => identity.IsAuthenticated).FindFirst(ClaimTypes.NameIdentifier)!.Value;

    // Product version tokens use their raw source nullability/decimal range;
    // leave the other master modules' legacy command contracts unchanged.
    private ActionResult<ProductDto> CreateProductResource(Func<ProductDto> action)
    {
        try
        {
            var item = action();
            return Created($"{Request.PathBase}/api/products/{Uri.EscapeDataString(item.ProductNo)}/versions/{Uri.EscapeDataString(item.ProductVersion)}", item);
        }
        catch (MasterDataRuleException ex) { return Problem(statusCode: ex.StatusCode, title: "產品主檔資料無法建立", detail: ex.Message); }
        catch (NpgsqlException) { return Problem(statusCode: 503, title: "產品主檔資料無法建立", detail: "YMES 產品資料庫操作失敗，請確認必要資料表與權限已部署。"); }
    }

    private ActionResult<T> ExecuteProduct<T>(Func<T> action, string title = "產品主檔讀取失敗")
    {
        try { return Ok(action()); }
        catch (MasterDataRuleException ex) { return Problem(statusCode: ex.StatusCode, title: title, detail: ex.Message); }
        catch (NpgsqlException) { return Problem(statusCode: 503, title: title, detail: "YMES 產品資料庫操作失敗，請確認必要資料表與權限已部署。"); }
    }

    private IActionResult ExecuteProductAction(Action action, string title)
    {
        try { action(); return NoContent(); }
        catch (MasterDataRuleException ex) { return Problem(statusCode: ex.StatusCode, title: title, detail: ex.Message); }
        catch (NpgsqlException) { return Problem(statusCode: 503, title: title, detail: "YMES 產品資料庫操作失敗，請確認必要資料表與權限已部署。"); }
    }

    private ActionResult<T> Execute<T>(Func<T> action, string title = "主檔讀取失敗")
    {
        try { return Ok(action()); }
        catch (MasterDataRuleException ex) { return Problem(statusCode: ex.StatusCode, title: title, detail: ex.Message); }
        catch (NpgsqlException ex) { return DatabaseUnavailable(ex, title); }
    }

    private ActionResult<T> Create<T>(Func<T> action, Func<T, string>? location = null)
    {
        try
        {
            var item = action();
            return location is null ? Ok(item) : Created(location(item), item);
        }
        catch (MasterDataRuleException ex) { return Problem(statusCode: ex.StatusCode, title: "主檔資料無法建立", detail: ex.Message); }
        catch (NpgsqlException ex) { return DatabaseUnavailable(ex, "主檔資料無法建立"); }
    }

    private IActionResult ExecuteAction(Action action, string title)
    {
        try { action(); return NoContent(); }
        catch (MasterDataRuleException ex) { return Problem(statusCode: ex.StatusCode, title: title, detail: ex.Message); }
        catch (NpgsqlException ex) { return DatabaseUnavailable(ex, title); }
    }

    private ObjectResult DatabaseUnavailable(NpgsqlException error, string title)
    {
        logger.LogError("YMES master data access failed: {ErrorType}, SQLSTATE {SqlState}",
            error.GetType().Name, (error as PostgresException)?.SqlState);
        return Problem(statusCode: 503, title: title,
            detail: "無法存取 YMES 主檔或參照資料，請稍後重新查詢確認。");
    }
}

public sealed record MasterDataCommandRequest(int DataStamp);

public sealed class MaterialApprovalBody
{
    private int dataStamp;
    public int DataStamp { get => dataStamp; set { dataStamp = value; if (DataStampCount < 2) DataStampCount++; } }
    [System.Text.Json.Serialization.JsonIgnore] public int DataStampCount { get; private set; }
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class OperationActorRequiredAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (string.IsNullOrWhiteSpace(context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)))
            context.Result = new UnauthorizedResult();
    }
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class MaterialMasterActorRequiredAttribute : Attribute, IAuthorizationFilter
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

[AttributeUsage(AttributeTargets.Method)]
public sealed class ProductActorRequiredAttribute : Attribute, IAuthorizationFilter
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

[AttributeUsage(AttributeTargets.Method)]
public sealed class ProcessActorRequiredAttribute : Attribute, IAuthorizationFilter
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
