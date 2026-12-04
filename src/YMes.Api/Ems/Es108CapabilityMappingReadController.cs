using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.Ems;

[ApiController]
[Authorize]
[Route("api/ems/equipment-capability-mapping")]
public sealed class Es108CapabilityMappingReadController(IServiceProvider services) : ControllerBase
{
    private static readonly UTF8Encoding Utf8=new(false,true);
    private static readonly HashSet<string> EquipmentKeys=new(StringComparer.OrdinalIgnoreCase){"equipmentType","equipmentNo","capItem","page","pageSize"};
    private static readonly HashSet<string> DetailKeys=new(StringComparer.OrdinalIgnoreCase){"equipmentNo","page","pageSize"};
    [HttpGet] public Task<IActionResult> Equipment(CancellationToken ct)=>Read(false,ct);
    [HttpGet("details")] public Task<IActionResult> Details(CancellationToken ct)=>Read(true,ct);
    private async Task<IActionResult> Read(bool details,CancellationToken ct)
    {
        Response.Headers.CacheControl="no-store";
        var allowed=details?DetailKeys:EquipmentKeys;
        if(Request.Query.Keys.Any(k=>!allowed.Contains(k)) || !Page("page",1,10000,out var page) ||
            !Page("pageSize",50,100,out var size) || !Key("equipmentNo",details,50,out var equipment))
            return Problem(statusCode:400,title:"查詢條件無效");
        string? type=null,capItem=null;
        if(!details && (!Key("equipmentType",false,50,out type) || !Key("capItem",false,50,out capItem)))
            return Problem(statusCode:400,title:"查詢條件無效");
        var paging=new Es108ReadPage(page,size);
        try
        {
            var source=services.GetService<IEs108MappingReadSource>();
            if(source is null)return Problem(statusCode:503,title:"設備能力設定查詢尚未開放");
            if(!details)
            {
                var rows=await source.EquipmentAsync(new Es108EquipmentQuery(type,equipment,capItem,paging),ct);
                if(rows is null || rows.Count>paging.Limit || rows.Any(r=>r is null || !Valid(r.EquipmentNo,50) ||
                    (equipment is not null && r.EquipmentNo!=equipment) || (type is not null && !r.TypeMatched) ||
                    (capItem is not null && !r.CapItemMatched)) || !Ordered(rows.Select(r=>new[]{r.EquipmentNo}).ToArray()))
                    return Problem(statusCode:503,title:"設備能力查詢資料無法核對");
                return Ok(new {items=rows.Take(size).Select(r=>new {r.EquipmentNo}),page,pageSize=size,hasMore=rows.Count>size});
            }
            var result=await source.DetailsAsync(equipment!,paging,ct);
            if(result is null || result.Count>paging.Limit || result.Any(r=>r is null || r.EquipmentNo!=equipment ||
                !Valid(r.CapItem,50) || !Valid(r.CondOperand,2) || !Valid(r.CapValue,20) ||
                r.Creator is null || r.CreateDate.Kind!=DateTimeKind.Unspecified || !DateOk(r.ReviseDate)) ||
                !Ordered(result.Select(r=>new[]{r.CapItem,r.CondOperand,r.CapValue}).ToArray()))
                return Problem(statusCode:503,title:"設備能力明細無法核對");
            return Ok(new {items=result.Take(size).Select(r=>new {r.EquipmentNo,r.CapItem,r.CondOperand,r.CapValue,
                r.OpenStatus,r.Creator,r.CreateDate,r.Description,r.Reviser,r.ReviseDate}),page,pageSize=size,hasMore=result.Count>size});
        }
        catch(OperationCanceledException) when(ct.IsCancellationRequested){throw;}
        catch{return Problem(statusCode:503,title:"設備能力設定查詢暫時無法使用");}
    }
    private bool Page(string name,int fallback,int max,out int value)
    {
        value=fallback;return !Request.Query.TryGetValue(name,out var v) ||
            v.Count==1 && int.TryParse(v[0],NumberStyles.None,CultureInfo.InvariantCulture,out value) && value>=1 && value<=max;
    }
    private bool Key(string name,bool required,int bytes,out string? value)
    {
        value=null;if(!Request.Query.TryGetValue(name,out var v))return !required;
        if(v.Count!=1 || !Valid(v[0],bytes))return false;value=v[0];return true;
    }
    private static bool Valid(string? value,int maxBytes)
    {
        // Oracle treats empty as NULL but all-space keys are not empty; preserve exact bytes.
        if(string.IsNullOrEmpty(value) || value.Contains('\0'))return false;
        try{return Utf8.GetByteCount(value)<=maxBytes;}catch(EncoderFallbackException){return false;}
    }
    private static bool DateOk(DateTime? value)=>!value.HasValue || value.Value.Kind==DateTimeKind.Unspecified;
    private static bool Ordered(string[][] keys)
    {
        for(var i=1;i<keys.Length;i++)
        {
            var c=0;for(var j=0;j<keys[i].Length && c==0;j++)c=Utf8.GetBytes(keys[i-1][j]).AsSpan().SequenceCompareTo(Utf8.GetBytes(keys[i][j]));
            if(c>=0)return false;
        }return true;
    }
}
