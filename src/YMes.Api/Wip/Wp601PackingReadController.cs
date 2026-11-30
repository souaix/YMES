using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace YMes.Api.Wip;

[ApiController]
[Authorize]
[Route("api/wip/packing-moline")]
public sealed class Wp601PackingReadController(
    Wp601PackingReadRepository repository,
    ILogger<Wp601PackingReadController> logger) : ControllerBase
{
    [HttpGet("packages")]
    public Task<IActionResult> Packages([FromQuery] Wp601PackageQuery query, CancellationToken cancellationToken) =>
        Execute(async () => Ok(await repository.ListPackagesAsync(query, cancellationToken)));

    [HttpGet("packages/{level:int}/{packingNo}/contents")]
    public Task<IActionResult> Contents(
        int level, string packingNo, [FromQuery] Wp601PackageContentsQuery query, CancellationToken cancellationToken) =>
        Execute(async () =>
        {
            var result = await repository.GetContentsAsync(level, packingNo, query, cancellationToken);
            return result is null ? ProblemDetailsFor(404, "找不到指定包裝箱。") : Ok(result);
        });

    [HttpGet("packages/{level:int}/{packingNo}/hierarchy")]
    public Task<IActionResult> Hierarchy(int level, string packingNo, CancellationToken cancellationToken) =>
        Execute(async () =>
        {
            var result = await repository.GetHierarchyAsync(level, packingNo, cancellationToken);
            return result is null ? ProblemDetailsFor(404, "找不到指定包裝箱。") : Ok(result);
        });

    [HttpGet("relations")]
    public Task<IActionResult> Relations([FromQuery] Wp601RelationQuery query, CancellationToken cancellationToken) =>
        Execute(async () => Ok(await repository.ListRelationsAsync(query, cancellationToken)));

    [HttpGet("config")]
    public Task<IActionResult> Configuration([FromQuery] Wp601PackingConfigurationQuery query, CancellationToken cancellationToken) =>
        Execute(async () =>
        {
            var result = await repository.GetConfigurationAsync(query, cancellationToken);
            return result is null ? ProblemDetailsFor(404, "找不到指定電腦的包裝設定。") : Ok(result);
        });

    [HttpGet("label-printers")]
    public Task<IActionResult> LabelPrinters([FromQuery] Wp601LabelPrinterQuery query, CancellationToken cancellationToken) =>
        Execute(async () => Ok(await repository.ListLabelPrintersAsync(query, cancellationToken)));

    [HttpGet("products/{productNo}/{productVersion}/accessories")]
    public Task<IActionResult> ProductAccessories(string productNo, string productVersion, CancellationToken cancellationToken) =>
        Execute(async () => Ok(await repository.ListProductAccessoriesAsync(productNo, productVersion, cancellationToken)));

    [HttpGet("packing-rules/{packingRuleNo}/{packingRuleVersion}/accessories")]
    public Task<IActionResult> PackingRuleAccessories(string packingRuleNo, string packingRuleVersion, CancellationToken cancellationToken) =>
        Execute(async () => Ok(await repository.ListPackingRuleAccessoriesAsync(packingRuleNo, packingRuleVersion, cancellationToken)));

    [HttpGet("lots/{lotNo}/state")]
    public Task<IActionResult> LotState(string lotNo, CancellationToken cancellationToken) =>
        Execute(async () =>
        {
            var result = await repository.GetLotPackingStateAsync(lotNo, cancellationToken);
            return result is null ? ProblemDetailsFor(404, "找不到指定生產批的包裝狀態。") : Ok(result);
        });

    private async Task<IActionResult> Execute(Func<Task<IActionResult>> action)
    {
        Response.Headers["Cache-Control"] = "no-store";
        try { return await action(); }
        catch (Wp601PackingRuleException ex)
        { return ProblemDetailsFor(ex.StatusCode, ex.Message); }
        catch (NpgsqlException ex)
        {
            logger.LogWarning("WP601 package read failed ({ErrorType})", ex.GetType().Name);
            return ProblemDetailsFor(StatusCodes.Status503ServiceUnavailable,
                "WP601 包裝查詢服務尚未就緒；請確認來源表與唯讀權限。未使用假資料或替代資料。");
        }
    }

    private ObjectResult ProblemDetailsFor(int status, string detail) =>
        Problem(statusCode: status, title: "WP601 包裝資料查詢失敗", detail: detail);
}
