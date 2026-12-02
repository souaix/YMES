using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.SystemSettings;

[ApiController]
[Authorize]
[Route("api/system/serial-max")]
public sealed class SerialMaxReadController(IServiceProvider services):ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? serialType,[FromQuery] string? search,[FromQuery] int page=1,[FromQuery] int pageSize=50,CancellationToken ct=default)
    {
        Response.Headers.CacheControl="no-store";
        var actor=User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(string.IsNullOrWhiteSpace(actor))return Problem(statusCode:401,title:"登入身分無效");
        try {
            var gate=services.GetService<ISerialMaxReadPermission>();
            var source=services.GetService<ISerialMaxReadSource>();
            if(gate is null||source is null)return Problem(statusCode:503,title:"序號查詢暫時無法使用");
            var result=await SerialMaxReadHandler.ListAsync(actor,serialType,search,page,pageSize,gate,source,ct);
            return result.Status==200?Ok(result.Rows):Problem(statusCode:result.Status,title:"序號查詢無法完成");
        } catch(OperationCanceledException) when(ct.IsCancellationRequested){throw;} catch{return Problem(statusCode:503,title:"序號查詢暫時無法使用");}
    }
}
