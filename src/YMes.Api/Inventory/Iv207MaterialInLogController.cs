using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/material-in/logs")]
public sealed class Iv207MaterialInLogController(IServiceProvider services) : ControllerBase
{
    private static readonly UTF8Encoding Utf8 = new(false,true);
    [HttpGet] public Task<IActionResult> Headers(CancellationToken ct) => Read(false,ct);
    [HttpGet("details")] public Task<IActionResult> Details(CancellationToken ct) => Read(true,ct);

    private async Task<IActionResult> Read(bool details,CancellationToken ct)
    {
        Response.Headers.CacheControl="no-store";
        var allowed=details ? new[]{"materialInNo","page","pageSize"} : new[]{"materialInNo","inventoryNo","vendorNo","state","createFrom","createTo","invFrom","invTo","page","pageSize"};
        if(Request.Query.Keys.Any(k=>!allowed.Contains(k,StringComparer.OrdinalIgnoreCase)))
            return Problem(statusCode:400,title:"查詢條件無效");
        if (!PageValue("page",1,10000,out var page) || !PageValue("pageSize",50,100,out var size) ||
            !Key("materialInNo",details,20,out var ticket))
            return Problem(statusCode:400,title:"查詢條件無效");
        var paging=new MaterialInLogPage(page,size);
        MaterialInLogQuery? query=null;
        if(!details)
        {
            if(!Key("inventoryNo",false,20,out var inventory) || !Key("vendorNo",false,20,out var vendor) ||
               !OptionalState(out var state) || !DateRange("createFrom","createTo",out var createFrom,out var createTo) ||
               !DateRange("invFrom","invTo",out var invFrom,out var invTo))
                return Problem(statusCode:400,title:"查詢條件無效");
            query=new MaterialInLogQuery(ticket,inventory,vendor,state,createFrom,createTo,invFrom,invTo,paging);
        }
        try
        {
            var source=services.GetService<IMaterialInLogSource>();
            if(source is null)return Problem(statusCode:503,title:"進料單記錄查詢尚未開放");
            if(query is not null)
            {
                var rows=await source.HeadersAsync(query,ct);
                if(rows is null || rows.Count>paging.Limit || rows.Any(r=>r is null ||
                    !ValidKey(r.MaterialInNo,20) || !ValidKey(r.InventoryNo,20) ||
                    (query.MaterialInNo is not null && r.MaterialInNo!=query.MaterialInNo) ||
                    (query.InventoryNo is not null && r.InventoryNo!=query.InventoryNo) ||
                    (query.VendorNo is not null && r.VendorNo!=query.VendorNo) ||
                    (query.State.HasValue && r.State!=query.State.Value) ||
                    !DateOk(r.CreateDate) || !DateOk(r.ConfirmDate) || !DateOk(r.ReviseDate) ||
                    (query.CreateFrom.HasValue && r.CreateDate<query.CreateFrom.Value) ||
                    (query.CreateThrough.HasValue && r.CreateDate>query.CreateThrough.Value) ||
                    (query.InvFrom.HasValue && !r.InvDateMatched)) ||
                    !Ordered(rows.Select(r=>new[]{r.MaterialInNo}).ToArray()))
                    return Problem(statusCode:503,title:"進料單記錄無法核對");
                return Ok(new {items=rows.Take(size).Select(r=>new {r.MaterialInNo,r.State,r.Description,r.Creator,r.CreateDate,r.InventoryNo,r.VendorNo,r.ConfirmDate,r.Reviser,r.ReviseDate,dataStamp=Text(r.DataStamp)}),page,pageSize=size,hasMore=rows.Count>size});
            }
            var result=await source.DetailsAsync(ticket!,paging,ct);
            if(result is null || result.Count>paging.Limit || result.Any(r=>r is null || r.MaterialInNo!=ticket ||
                !ValidKey(r.MaterialNo,50) || !ValidKey(r.MaterialLotNo,50) || !ValidKey(r.UnitNo,30) || !ValidKey(r.LocatorNo,20) ||
                !DateOk(r.ExpireDate) || !DateOk(r.ManufactureDate) || !DateOk(r.GraceDate) || !DateOk(r.CreateDate) || !DateOk(r.ReviseDate)) ||
                !Ordered(result.Select(r=>new[]{r.MaterialNo,r.MaterialLotNo,r.LocatorNo}).ToArray()))
                return Problem(statusCode:503,title:"進料單明細無法核對");
            return Ok(new {items=result.Take(size).Select(r=>new {r.MaterialInNo,r.MaterialNo,r.MaterialLotNo,r.UnitNo,
                qty=Text(r.Qty),r.LocatorNo,limitTime=Text(r.LimitTime),r.QcFormNo,r.ExpireDate,r.ManufactureDate,r.GraceDate,
                r.Creator,r.CreateDate,r.Reviser,r.ReviseDate,dataStamp=Text(r.DataStamp),r.MaterialName}),page,pageSize=size,hasMore=result.Count>size});
        }
        catch(OperationCanceledException) when(ct.IsCancellationRequested){throw;}
        catch{return Problem(statusCode:503,title:"進料單記錄查詢暫時無法使用");}
    }
    private bool PageValue(string name,int fallback,int max,out int value)
    {
        value=fallback;
        return !Request.Query.TryGetValue(name,out var v) ||
            v.Count==1 && int.TryParse(v[0],NumberStyles.None,CultureInfo.InvariantCulture,out value) && value>=1 && value<=max;
    }
    private bool Key(string name,bool required,int bytes,out string? value)
    {
        value=null;
        if(!Request.Query.TryGetValue(name,out var v))return !required;
        if(v.Count!=1 || !ValidKey(v[0],bytes))return false;
        value=v[0];return true;
    }
    private bool OptionalState(out int? state)
    {
        state=null;
        if(!Request.Query.TryGetValue("state",out var values))return true;
        if(values.Count!=1 || !int.TryParse(values[0],NumberStyles.None,CultureInfo.InvariantCulture,out var n) || n is <0 or >3)return false;
        state=n;return true;
    }
    private bool DateRange(string fromKey,string toKey,out DateTime? from,out DateTime? through)
    {
        from=null;through=null;
        if(!DateValue(fromKey,out var fromDate) || !DateValue(toKey,out var toDate))return false;
        if(!fromDate.HasValue && !toDate.HasValue)return true;
        from=(fromDate??new DateOnly(2000,1,1)).ToDateTime(TimeOnly.MinValue);
        through=(toDate??new DateOnly(3000,1,1)).ToDateTime(new TimeOnly(23,59,59));
        return from<=through;
    }
    private bool DateValue(string key,out DateOnly? date)
    {
        date=null;
        if(!Request.Query.TryGetValue(key,out var values))return true;
        if(values.Count!=1 || !DateOnly.TryParseExact(values[0],"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var d))return false;
        date=d;return true;
    }
    private static bool ValidKey(string? value,int bytes)
    {
        if(string.IsNullOrWhiteSpace(value) || value.Contains('\0'))return false;
        try{return Utf8.GetByteCount(value)<=bytes;}catch(EncoderFallbackException){return false;}
    }
    private static bool DateOk(DateTime? d)=>!d.HasValue || d.Value.Kind==DateTimeKind.Unspecified;
    private static string? Text(decimal? n)=>n?.ToString(CultureInfo.InvariantCulture);
    private static bool Ordered(string[][] keys)
    {
        for(var i=1;i<keys.Length;i++){
            var c=0;for(var j=0;j<keys[i].Length && c==0;j++)c=Utf8.GetBytes(keys[i-1][j]).AsSpan().SequenceCompareTo(Utf8.GetBytes(keys[i][j]));
            if(c>=0)return false;
        }return true;
    }
}
