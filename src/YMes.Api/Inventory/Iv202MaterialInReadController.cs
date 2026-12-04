using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/material-in/drafts")]
public sealed class Iv202MaterialInReadController(IServiceProvider services) : ControllerBase
{
    private static readonly UTF8Encoding Utf8 = new(false, true);
    [HttpGet] public Task<IActionResult> Headers(CancellationToken ct) => Read(false, ct);
    [HttpGet("details")] public Task<IActionResult> Details(CancellationToken ct) => Read(true, ct);

    private async Task<IActionResult> Read(bool details, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        if (!PageValue("page", 1, 10000, out var page) || !PageValue("pageSize", 50, 100, out var size) ||
            !TryKey("materialInNo", details, out var key))
            return Problem(statusCode: 400, title: "查詢條件無效");
        try
        {
            var source = services.GetService<IMaterialInDraftReadSource>();
            if (source is null) return Problem(statusCode: 503, title: "進料單查詢尚未開放");
            var paging = new MaterialInReadPage(page, size);
            if (!details)
            {
                var rows = await source.HeadersAsync(key, paging, ct);
                if (rows is null || rows.Count > paging.Limit || rows.Any(r => r is null || !ValidKey(r.MaterialInNo,20) ||
                    (key is not null && r.MaterialInNo != key) || r.State != 0 || !ValidKey(r.InventoryNo,20) ||
                    !DateOk(r.CreateDate) || !DateOk(r.ConfirmDate) || !DateOk(r.ReviseDate)) ||
                    !Ordered(rows.Select(r => new[]{r.MaterialInNo}).ToArray()))
                    return Problem(statusCode: 503, title: "進料單資料無法核對");
                return Ok(new { items = rows.Take(size).Select(r => new { r.MaterialInNo,r.State,r.Description,r.Creator,r.CreateDate,
                    r.InventoryNo,r.VendorNo,r.ConfirmDate,r.Reviser,r.ReviseDate,dataStamp=Text(r.DataStamp) }),
                    page,pageSize=size,hasMore=rows.Count>size });
            }
            var result = await source.DetailsAsync(key!, paging, ct);
            if (result is null || result.Count > paging.Limit || result.Any(r => r is null || r.MaterialInNo != key ||
                r.HeaderState != 0 || !ValidKey(r.MaterialNo,50) || !ValidKey(r.MaterialLotNo,50) || !ValidKey(r.LocatorNo,20) ||
                !ValidKey(r.UnitNo,30) || !DateOk(r.ExpireDate) || !DateOk(r.ManufactureDate) || !DateOk(r.GraceDate) ||
                !DateOk(r.CreateDate) || !DateOk(r.ReviseDate)) ||
                !Ordered(result.Select(r => new[]{r.MaterialNo,r.MaterialLotNo,r.LocatorNo}).ToArray()))
                return Problem(statusCode: 503, title: "進料單明細無法核對");
            return Ok(new { items=result.Take(size).Select(r => new { r.MaterialInNo,r.MaterialNo,r.MaterialLotNo,r.UnitNo,
                qty=Text(r.Qty),r.LocatorNo,limitTime=Text(r.LimitTime),r.QcFormNo,r.ExpireDate,r.ManufactureDate,r.GraceDate,
                r.Creator,r.CreateDate,r.Reviser,r.ReviseDate,dataStamp=Text(r.DataStamp),r.MaterialName }),
                page,pageSize=size,hasMore=result.Count>size });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return Problem(statusCode: 503, title: "進料單查詢暫時無法使用"); }
    }
    private bool PageValue(string name,int fallback,int max,out int value)
    {
        value=fallback;
        return !Request.Query.TryGetValue(name,out var v) ||
            v.Count==1 && int.TryParse(v[0],NumberStyles.None,CultureInfo.InvariantCulture,out value) && value>=1 && value<=max;
    }
    private bool TryKey(string name,bool required,out string? value)
    {
        value=null;
        if (!Request.Query.TryGetValue(name,out var v)) return !required;
        if (v.Count!=1 || !ValidKey(v[0],20)) return false;
        value=v[0];return true;
    }
    private static bool ValidKey(string? value,int bytes)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Contains('\0')) return false;
        try { return Utf8.GetByteCount(value)<=bytes; } catch (EncoderFallbackException) { return false; }
    }
    private static bool DateOk(DateTime? value) => !value.HasValue || value.Value.Kind==DateTimeKind.Unspecified;
    private static string? Text(decimal? value) => value?.ToString(CultureInfo.InvariantCulture);
    private static bool Ordered(string[][] keys)
    {
        for(var i=1;i<keys.Length;i++)
        {
            var c=0;
            for(var j=0;j<keys[i].Length && c==0;j++) c=Utf8.GetBytes(keys[i-1][j]).AsSpan().SequenceCompareTo(Utf8.GetBytes(keys[i][j]));
            if(c>=0)return false;
        }
        return true;
    }
}
