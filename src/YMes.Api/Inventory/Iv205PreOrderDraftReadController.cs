using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/pre-order/drafts")]
public sealed class Iv205PreOrderDraftReadController(IServiceProvider services) : ControllerBase
{
    private static readonly UTF8Encoding Utf8=new(false,true);
    private static readonly HashSet<string> Allowed=new(StringComparer.OrdinalIgnoreCase){"preOrderNo","page","pageSize"};
    [HttpGet] public Task<IActionResult> Headers(CancellationToken ct)=>Read(false,ct);
    [HttpGet("details")] public Task<IActionResult> Details(CancellationToken ct)=>Read(true,ct);
    private async Task<IActionResult> Read(bool details,CancellationToken ct)
    {
        Response.Headers.CacheControl="no-store";
        if(Request.Query.Keys.Any(k=>!Allowed.Contains(k)) || !Page("page",1,10000,out var page) ||
            !Page("pageSize",50,100,out var size) || !Key(details,out var ticket))
            return Problem(statusCode:400,title:"查詢條件無效");
        var paging=new PreOrderDraftReadPage(page,size);
        try
        {
            var source=services.GetService<IPreOrderDraftReadSource>();
            if(source is null)return Problem(statusCode:503,title:"預訂單查詢尚未開放");
            if(!details)
            {
                var rows=await source.HeadersAsync(ticket,paging,ct);
                if(rows is null || rows.Count>paging.Limit || rows.Any(r=>r is null || !Valid(r.PreOrderNo,20) ||
                    !Valid(r.InventoryNo,20) || r.State!=0 || (ticket is not null && ticket!=r.PreOrderNo) ||
                    !DateOk(r.CreateDate) || !DateOk(r.ConfirmDate) || !DateOk(r.ReviseDate)) ||
                    !Ordered(rows.Select(r=>r.PreOrderNo).ToArray()))
                    return Problem(statusCode:503,title:"預訂單資料無法核對");
                return Ok(new {items=rows.Take(size).Select(r=>new {r.PreOrderNo,r.State,r.InventoryNo,r.Description,r.Creator,
                    r.CreateDate,r.ConfirmDate,r.Reviser,r.ReviseDate,dataStamp=Text(r.DataStamp)}),page,pageSize=size,hasMore=rows.Count>size});
            }
            var result=await source.DetailsAsync(ticket!,paging,ct);
            if(result is null || result.Count>paging.Limit || result.Any(r=>r is null || r.PreOrderNo!=ticket ||
                r.HeaderState!=0 || !Valid(r.MaterialNo,50) || !Valid(r.UnitNo,30) || !DateOk(r.CreateDate) || !DateOk(r.ReviseDate)) ||
                !Ordered(result.Select(r=>r.MaterialNo).ToArray()))
                return Problem(statusCode:503,title:"預訂單明細無法核對");
            return Ok(new {items=result.Take(size).Select(r=>new {r.PreOrderNo,r.MaterialNo,r.UnitNo,qty=Text(r.Qty),
                r.Creator,r.CreateDate,r.Reviser,r.ReviseDate,dataStamp=Text(r.DataStamp)}),page,pageSize=size,hasMore=result.Count>size});
        }
        catch(OperationCanceledException) when(ct.IsCancellationRequested){throw;}
        catch{return Problem(statusCode:503,title:"預訂單查詢暫時無法使用");}
    }
    private bool Page(string name,int fallback,int maximum,out int value)
    {
        value=fallback;return !Request.Query.TryGetValue(name,out var v) ||
            v.Count==1 && int.TryParse(v[0],NumberStyles.None,CultureInfo.InvariantCulture,out value) && value>=1 && value<=maximum;
    }
    private bool Key(bool required,out string? value)
    {
        value=null;
        if(!Request.Query.TryGetValue("preOrderNo",out var v))return !required;
        if(v.Count!=1 || !Valid(v[0],20))return false;
        value=v[0];return true;
    }
    private static bool Valid(string? value,int bytes)
    {
        if(string.IsNullOrWhiteSpace(value) || value.Contains('\0'))return false;
        try{return Utf8.GetByteCount(value)<=bytes;}catch(EncoderFallbackException){return false;}
    }
    private static bool DateOk(DateTime? value)=>!value.HasValue || value.Value.Kind==DateTimeKind.Unspecified;
    private static string? Text(decimal? value)=>value?.ToString(CultureInfo.InvariantCulture);
    private static bool Ordered(string[] keys)
    {
        for(var i=1;i<keys.Length;i++)
            if(Utf8.GetBytes(keys[i-1]).AsSpan().SequenceCompareTo(Utf8.GetBytes(keys[i]))>=0)return false;
        return true;
    }
}
