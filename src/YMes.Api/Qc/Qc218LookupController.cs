using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.Qc;

[ApiController]
[Authorize]
[Route("api/qc/item-product-reasons")]
public sealed class Qc218LookupController(IServiceProvider services) : ControllerBase
{
    [HttpGet("qc-items")]
    public Task<IActionResult> Items([FromQuery] int? issueState, [FromQuery] string? qcItemNo, CancellationToken ct) =>
        Read(Qc218LookupKind.Items, issueState, null, qcItemNo, ct);
    [HttpGet("reasons")]
    public Task<IActionResult> Reasons([FromQuery] int? issueState, CancellationToken ct) =>
        Read(Qc218LookupKind.Reasons, issueState, null, null, ct);
    [HttpGet("products")]
    public Task<IActionResult> Products([FromQuery] int? issueState, [FromQuery] int? currentVersion, [FromQuery] string? search, CancellationToken ct) =>
        Read(Qc218LookupKind.Products, issueState, currentVersion, search, ct);

    private async Task<IActionResult> Read(Qc218LookupKind kind, int? issueState, int? version, string? search, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        var result = await Qc218LookupHandler.ReadAsync(User.FindFirstValue(ClaimTypes.NameIdentifier), kind,
            issueState, version, search, () => services.GetService<IQc218LookupPermission>(),
            () => services.GetService<IQc218LookupSource>(), ct);
        return result.Status == 200 ? Ok(result.Rows) : Problem(statusCode: result.Status, title: "QC218 查詢目前無法使用");
    }
}
