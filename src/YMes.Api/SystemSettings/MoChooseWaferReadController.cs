using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.SystemSettings;

[ApiController]
[Authorize]
[Route("api/system/mo-choose-wafer-tables")]
public sealed class MoChooseWaferReadController(IServiceProvider services):ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search,CancellationToken ct){
        Response.Headers.CacheControl="no-store";
        var gate=services.GetService<IMoChooseWaferPermission>();
        var source=services.GetService<IMoChooseWaferSource>();
        if(gate is null||source is null)return Problem(statusCode:503,title:"工單挑片來源暫時無法使用");
        var result=await MoChooseWaferHandler.ReadAsync(User.FindFirstValue(ClaimTypes.NameIdentifier),search,gate,source,ct);
        return result.Status==200?Ok(result.Rows):Problem(statusCode:result.Status,title:"工單挑片來源無法查詢");
    }
}
