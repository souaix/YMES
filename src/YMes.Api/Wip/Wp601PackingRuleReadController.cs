using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace YMes.Api.Wip;

[ApiController]
[Authorize]
[Route("api/wip/packing-moline")]
public sealed class Wp601PackingRuleReadController(
    Wp601PackingRuleReadRepository repository,
    ILogger<Wp601PackingRuleReadController> logger) : ControllerBase
{
    [HttpGet("orders/{moNo}/packing-rule")]
    public Task<IActionResult> ForMo(string moNo, CancellationToken cancellationToken) =>
        Execute(async () => Ok(await repository.GetForMoAsync(moNo, cancellationToken)));

    [HttpGet("products/{productNo}/{productVersion}/packing-rule")]
    public Task<IActionResult> ForProduct(
        string productNo, string productVersion, CancellationToken cancellationToken) =>
        Execute(async () => Ok(await repository.GetForProductAsync(productNo, productVersion, cancellationToken)));

    private async Task<IActionResult> Execute(Func<Task<IActionResult>> action)
    {
        Response.Headers["Cache-Control"] = "no-store";
        try { return await action(); }
        catch (Wp601PackingRuleException ex) { return ProblemDetailsFor(ex.StatusCode, ex.Message); }
        catch (NpgsqlException ex)
        {
            logger.LogWarning("WP601 packing-rule read failed ({ErrorType})", ex.GetType().Name);
            return ProblemDetailsFor(StatusCodes.Status503ServiceUnavailable,
                "WP601 包裝規則查詢服務尚未就緒；請確認來源表與唯讀權限。未使用假資料或替代資料。");
        }
    }

    private ObjectResult ProblemDetailsFor(int status, string detail) =>
        Problem(statusCode: status, title: "WP601 包裝規則查詢失敗", detail: detail);
}
