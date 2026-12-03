using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.Quality;

[ApiController]
[Authorize]
[Route("api/qc/hold-disposition-groups")]
public sealed class HoldDispositionGroupReadController(IServiceProvider services):ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? searchFieldName,[FromQuery] string? searchFieldValue,CancellationToken ct)
    {
        Response.Headers.CacheControl="no-store";
        try
        {
            var actor=User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(string.IsNullOrWhiteSpace(actor))return Problem(statusCode:401,title:"請先登入");
            var gate=services.GetService<IHoldDispositionGroupReadPermission>();
            var source=services.GetService<IHoldDispositionGroupReadSource>();
            if(gate is null || source is null)return Problem(statusCode:503,title:"異常處理群組查詢尚未開放");
            var result=await HoldDispositionGroupReadHandler.ReadAsync(actor,searchFieldName,searchFieldValue,gate,source,ct);
            return result.Status==200?Ok(result.Rows):Problem(statusCode:result.Status,title:"異常處理群組無法查詢");
        }
        catch(OperationCanceledException) when(ct.IsCancellationRequested){throw;}
        catch{return Problem(statusCode:503,title:"異常處理群組查詢暫時無法使用");}
    }
}
