using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.SystemSettings;

[ApiController]
[Authorize]
[Route("api/system/test-recipe-basis")]
public sealed class TestRecipeBasisReadController(IServiceProvider services):ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int? issueState,[FromQuery] string? search,CancellationToken ct){
        Response.Headers.CacheControl="no-store";
        if(issueState is null)return Problem(statusCode:400,title:"請選擇狀態");
        try {
            var gate=services.GetService<ITestRecipeBasisReadPermission>();
            var source=services.GetService<ITestRecipeBasisReadSource>();
            if(gate is null||source is null)return Problem(statusCode:503,title:"測試項目主檔暫時無法使用");
            var result=await TestRecipeBasisReadHandler.ReadAsync(User.FindFirstValue(ClaimTypes.NameIdentifier),issueState.Value,search,gate,source,ct);
            return result.Status==200?Ok(result.Rows):Problem(statusCode:result.Status,title:"測試項目主檔無法查詢");
        } catch(OperationCanceledException) when(ct.IsCancellationRequested){throw;} catch{return Problem(statusCode:503,title:"測試項目主檔暫時無法使用");}
    }
}
