using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/pre-order/logs")]
public sealed class Iv210PreOrderLogController(IServiceProvider services) : ControllerBase
{
    private static readonly UTF8Encoding Utf8=new(false,true);
    private static readonly HashSet<string> HeaderKeys=new(StringComparer.OrdinalIgnoreCase)
        {"preOrderNo","inventoryNo","state","createFrom","createTo","invFrom","invTo","page","pageSize"};
    private static readonly HashSet<string> DetailKeys=new(StringComparer.OrdinalIgnoreCase){"preOrderNo","page","pageSize"};
    [HttpGet] public Task<IActionResult> Headers(CancellationToken ct)=>Read(false,ct);
    [HttpGet("details")] public Task<IActionResult> Details(CancellationToken ct)=>Read(true,ct);
    private async Task<IActionResult> Read(bool details,CancellationToken ct)
    {
        Response.Headers.CacheControl="no-store";
        var allowed=details?DetailKeys:HeaderKeys;
        if(Request.Query.Keys.Any(k=>!allowed.Contains(k)) || !Page("page",1,10000,out var page) ||
            !Page("pageSize",50,100,out var size) || !Key("preOrderNo",details,out var ticket))
            return Problem(statusCode:400,title:"查詢條件無效");
        var paging=new PreOrderLogPage(page,size);
        PreOrderLogQuery? query=null;
        if(!details)
        {
            if(!Key("inventoryNo",false,out var inventory) || !State(out var state) ||
                !Range("createFrom","createTo",out var createFrom,out var createTo) ||
                !Range("invFrom","invTo",out var invFrom,out var invTo))
                return Problem(statusCode:400,title:"查詢條件無效");
            query=new PreOrderLogQuery(ticket,inventory,state,createFrom,createTo,invFrom,invTo,paging);
        }
        try
        {
            var source=services.GetService<IPreOrderLogSource>();
            if(source is null)return Problem(statusCode:503,title:"預訂單記錄尚未開放");
            if(query is not null)
            {
                var rows=await source.HeadersAsync(query,ct);
                if(rows is null || rows.Count>paging.Limit || rows.Any(r=>r is null ||
                    !Valid(r.PreOrderNo,20) || !Valid(r.InventoryNo,20) ||
                    (query.PreOrderNo is not null && query.PreOrderNo!=r.PreOrderNo) ||
                    (query.InventoryNo is not null && query.InventoryNo!=r.InventoryNo) ||
                    (query.State.HasValue && query.State.Value!=r.State) ||
                    !DateOk(r.CreateDate) || !DateOk(r.ConfirmDate) ||
                    (query.CreateFrom.HasValue && (!r.CreateDate.HasValue || r.CreateDate<query.CreateFrom || r.CreateDate>query.CreateThrough)) ||
                    (query.InvFrom.HasValue && !r.InvDateMatched)) ||
                    !Ordered(rows.Select(r=>r.PreOrderNo).ToArray()))
                    return Problem(statusCode:503,title:"預訂單記錄無法核對");
                return Ok(new {items=rows.Take(size).Select(r=>new {r.PreOrderNo,r.InventoryNo,r.State,r.ConfirmDate,r.Description,r.Creator,r.CreateDate}),
                    page,pageSize=size,hasMore=rows.Count>size});
            }
            var result=await source.DetailsAsync(ticket!,paging,ct);
            if(result is null || result.Count>paging.Limit || result.Any(r=>r is null || r.PreOrderNo!=ticket ||
                !Valid(r.MaterialNo,50) || !Valid(r.UnitNo,30)) || !Ordered(result.Select(r=>r.MaterialNo).ToArray()))
                return Problem(statusCode:503,title:"預訂單明細無法核對");
            return Ok(new {items=result.Take(size).Select(r=>new {r.PreOrderNo,r.MaterialNo,r.UnitNo,qty=r.Qty.ToString(CultureInfo.InvariantCulture)}),
                page,pageSize=size,hasMore=result.Count>size});
        }
        catch(OperationCanceledException) when(ct.IsCancellationRequested){throw;}
        catch{return Problem(statusCode:503,title:"預訂單記錄暫時無法使用");}
    }
    private bool Page(string name,int fallback,int max,out int value)
    {
        value=fallback;return !Request.Query.TryGetValue(name,out var v) ||
            v.Count==1 && int.TryParse(v[0],NumberStyles.None,CultureInfo.InvariantCulture,out value) && value>=1 && value<=max;
    }
    private bool Key(string name,bool required,out string? value)
    {
        value=null;if(!Request.Query.TryGetValue(name,out var v))return !required;
        if(v.Count!=1 || !Valid(v[0],20))return false;value=v[0];return true;
    }
    private bool State(out int? value)
    {
        value=null;if(!Request.Query.TryGetValue("state",out var v))return true;
        if(v.Count!=1 || !int.TryParse(v[0],NumberStyles.None,CultureInfo.InvariantCulture,out var n) || n is <0 or >4)return false;
        value=n;return true;
    }
    private bool Range(string fromKey,string toKey,out DateTime? from,out DateTime? through)
    {
        from=null;through=null;
        if(!DateValue(fromKey,out var a) || !DateValue(toKey,out var b))return false;
        if(!a.HasValue && !b.HasValue)return true;
        from=(a??new DateOnly(2000,1,1)).ToDateTime(TimeOnly.MinValue);
        through=(b??new DateOnly(3000,1,1)).ToDateTime(new TimeOnly(23,59,59));
        return from<=through;
    }
    private bool DateValue(string name,out DateOnly? value)
    {
        value=null;if(!Request.Query.TryGetValue(name,out var v))return true;
        if(v.Count!=1 || !DateOnly.TryParseExact(v[0],"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var d))return false;
        value=d;return true;
    }
    private static bool Valid(string? value,int maxBytes)
    {
        if(string.IsNullOrWhiteSpace(value) || value.Contains('\0'))return false;
        try{return Utf8.GetByteCount(value)<=maxBytes;}catch(EncoderFallbackException){return false;}
    }
    private static bool DateOk(DateTime? value)=>!value.HasValue || value.Value.Kind==DateTimeKind.Unspecified;
    private static bool Ordered(string[] keys)
    {
        for(var i=1;i<keys.Length;i++)
            if(Utf8.GetBytes(keys[i-1]).AsSpan().SequenceCompareTo(Utf8.GetBytes(keys[i]))>=0)return false;
        return true;
    }
}
