using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/material-out/logs")]
public sealed class Iv208MaterialOutReadController(IServiceProvider services) : ControllerBase
{
    private static readonly UTF8Encoding Utf8 = new(false, true);
    private static readonly HashSet<string> HeaderQueryKeys = new(StringComparer.OrdinalIgnoreCase)
        { "page", "pageSize", "materialOutNo", "inventoryNo", "preOrderNo", "state", "createFrom", "createTo", "outFrom", "outTo" };
    private static readonly HashSet<string> DetailQueryKeys = new(StringComparer.OrdinalIgnoreCase)
        { "page", "pageSize", "materialOutNo" };
    private static readonly HashSet<string> ComponentQueryKeys = new(StringComparer.OrdinalIgnoreCase)
        { "page", "pageSize", "materialOutNo", "materialNo", "materialLotNo" };
    [HttpGet] public Task<IActionResult> Headers(CancellationToken ct) => Read("headers", ct);
    [HttpGet("details")] public Task<IActionResult> Details(CancellationToken ct) => Read("details", ct);
    [HttpGet("components")] public Task<IActionResult> Components(CancellationToken ct) => Read("components", ct);

    private async Task<IActionResult> Read(string kind, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        var allowed = kind switch { "headers" => HeaderQueryKeys, "details" => DetailQueryKeys, "components" => ComponentQueryKeys, _ => null };
        if (allowed is null || Request.Query.Keys.Any(key => !allowed.Contains(key)))
            return Problem(statusCode: 400, title: "查詢條件無效");
        if (!Page("page", 1, 10000, out var number) || !Page("pageSize", 50, 100, out var size) ||
            !Key("materialOutNo", kind != "headers", 20, out var ticket) ||
            !Key("inventoryNo", false, 20, out var inventory) || !Key("preOrderNo", false, 20, out var preorder) ||
            !Key("materialNo", kind == "components", 50, out var material) ||
            !Key("materialLotNo", kind == "components", 50, out var lot) ||
            !State(out var state) || !Date("createFrom", out var cf) || !Date("createTo", out var ctDate) ||
            !Date("outFrom", out var of) || !Date("outTo", out var ot))
            return Problem(statusCode: 400, title: "查詢條件無效");
        if (kind != "headers" && (inventory is not null || preorder is not null || state is not null || cf is not null || ctDate is not null || of is not null || ot is not null))
            return Problem(statusCode: 400, title: "查詢條件無效");
        if (kind == "details" && (material is not null || lot is not null))
            return Problem(statusCode: 400, title: "查詢條件無效");
        if (kind == "headers" && (material is not null || lot is not null))
            return Problem(statusCode: 400, title: "查詢條件無效");
        var create = Range(cf, ctDate);
        var output = Range(of, ot);
        if (create.invalid || output.invalid) return Problem(statusCode: 400, title: "日期範圍無效");
        var page = new MaterialOutLogPage(number, size);
        try
        {
            var source = services.GetService<IMaterialOutLogReadSource>();
            if (source is null) return Problem(statusCode: 503, title: "領料單記錄尚未開放");
            if (kind == "headers")
            {
                var filter = new MaterialOutLogFilter(ticket, inventory, preorder, state, create.from, create.to, output.from, output.to);
                var rows = await source.HeadersAsync(filter, page, ct);
                if (rows is null || rows.Count > page.Limit || rows.Any(r => r is null || !ValidKey(r.MaterialOutNo, 20) ||
                    !ValidKey(r.InventoryNo, 20) || (ticket is not null && r.MaterialOutNo != ticket) ||
                    (inventory is not null && r.InventoryNo != inventory) || (preorder is not null && r.PreOrderNo != preorder) ||
                    (state is not null && r.State != state) || !DateOk(r.CreateDate) || !DateOk(r.ConfirmDate) ||
                    (create.from is not null && (!r.CreateDate.HasValue || r.CreateDate < create.from || r.CreateDate > create.to)) ||
                    (output.from is not null && !r.TransactionDateMatched)) ||
                    !Ordered(rows.Select(r => new[] { r.MaterialOutNo }).ToArray()))
                    return Problem(statusCode: 503, title: "領料單記錄無法核對");
                return Ok(new { items = rows.Take(size).Select(r => new { r.MaterialOutNo,r.InventoryNo,r.PreOrderNo,r.State,
                    r.ConfirmDate,r.Description,r.Creator,r.CreateDate,r.ConfirmUserNo }), page = number,pageSize = size,hasMore = rows.Count > size });
            }
            if (kind == "details")
            {
                var rows = await source.DetailsAsync(ticket!, page, ct);
                if (rows is null || rows.Count > page.Limit || rows.Any(r => r is null || r.MaterialOutNo != ticket ||
                    !ValidKey(r.MaterialNo,50) || !ValidKey(r.MaterialLotNo,50) || !ValidKey(r.LocatorNo,20) ||
                    !ValidKey(r.PutInPlaceNo,50) || !ValidKey(r.UnitNo,30)) || !OrderedDetails(rows))
                    return Problem(statusCode: 503, title: "領料單明細無法核對");
                return Ok(new { items = rows.Take(size).Select(r => new { r.MaterialOutNo,r.MaterialNo,r.MaterialLotNo,r.LocatorNo,
                    r.PutInPlaceType,r.PutInPlaceNo,r.UnitNo,qty = r.Qty.ToString(CultureInfo.InvariantCulture),r.MaterialName }),
                    page = number,pageSize = size,hasMore = rows.Count > size });
            }
            var components = await source.ComponentsAsync(ticket!, material!, lot!, page, ct);
            if (components is null || components.Count > page.Limit || components.Any(r => r is null || r.MaterialOutNo != ticket ||
                r.MaterialNo != material || r.MaterialLotNo != lot || !ValidKey(r.ComponentNo,50)) ||
                !Ordered(components.Select(r => new[] { r.ComponentNo }).ToArray()))
                return Problem(statusCode: 503, title: "領料元件無法核對");
            return Ok(new { items = components.Take(size).Select(r => new { r.MaterialOutNo,r.MaterialNo,r.MaterialLotNo,
                r.ComponentNo,r.SlotNo,r.CassetteNo }), page = number,pageSize = size,hasMore = components.Count > size });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return Problem(statusCode: 503, title: "領料單記錄暫時無法使用"); }
    }

    private bool Page(string name, int fallback, int max, out int value)
    {
        value = fallback;
        return !Request.Query.TryGetValue(name, out var v) || v.Count == 1 &&
            int.TryParse(v[0], NumberStyles.None, CultureInfo.InvariantCulture, out value) && value >= 1 && value <= max;
    }
    private bool Key(string name, bool required, int maxBytes, out string? value)
    {
        value = null;
        if (!Request.Query.TryGetValue(name, out var v)) return !required;
        if (v.Count != 1 || !ValidKey(v[0], maxBytes)) return false;
        value = v[0]; return true;
    }
    private static bool ValidKey(string? value, int maxBytes)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Contains('\0')) return false;
        try { return Utf8.GetByteCount(value) <= maxBytes; } catch (EncoderFallbackException) { return false; }
    }
    private bool State(out int? value)
    {
        value = null;
        if (!Request.Query.TryGetValue("state", out var v)) return true;
        if (v.Count != 1 || !int.TryParse(v[0], NumberStyles.None, CultureInfo.InvariantCulture, out var parsed) || parsed is < 0 or > 3) return false;
        value = parsed; return true;
    }
    private bool Date(string name, out DateOnly? value)
    {
        value = null;
        if (!Request.Query.TryGetValue(name, out var v)) return true;
        if (v.Count != 1 || !DateOnly.TryParseExact(v[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)) return false;
        value = parsed; return true;
    }
    private static (DateTime? from, DateTime? to, bool invalid) Range(DateOnly? from, DateOnly? to)
    {
        if (from is null && to is null) return (null, null, false);
        var a = (from ?? new DateOnly(2000, 1, 1)).ToDateTime(TimeOnly.MinValue);
        var b = (to ?? new DateOnly(3000, 1, 1)).ToDateTime(new TimeOnly(23, 59, 59));
        return (a, b, a > b);
    }
    private static bool DateOk(DateTime? value) => !value.HasValue || value.Value.Kind == DateTimeKind.Unspecified;
    private static int Compare(string a, string b) => Utf8.GetBytes(a).AsSpan().SequenceCompareTo(Utf8.GetBytes(b));
    private static bool Ordered(string[][] keys)
    {
        for (var i = 1; i < keys.Length; i++)
        {
            var c = 0;
            for (var j = 0; j < keys[i].Length && c == 0; j++) c = Compare(keys[i-1][j], keys[i][j]);
            if (c >= 0) return false;
        }
        return true;
    }
    private static bool OrderedDetails(IReadOnlyList<MaterialOutLogDetail> rows)
    {
        for (var i = 1; i < rows.Count; i++)
        {
            var a = rows[i-1]; var b = rows[i];
            var c = Compare(a.MaterialNo,b.MaterialNo);
            if (c == 0) c = Compare(a.MaterialLotNo,b.MaterialLotNo);
            if (c == 0) c = Compare(a.LocatorNo,b.LocatorNo);
            if (c == 0) c = a.PutInPlaceType.CompareTo(b.PutInPlaceType);
            if (c == 0) c = Compare(a.PutInPlaceNo,b.PutInPlaceNo);
            if (c >= 0) return false;
        }
        return true;
    }
}
