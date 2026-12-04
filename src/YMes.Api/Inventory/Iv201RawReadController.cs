using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YMes.Api.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/raw-inventory")]
public sealed class Iv201RawReadController(IServiceProvider services) : ControllerBase
{
    private static readonly UTF8Encoding Utf8 = new(false, true);

    [HttpGet("lookups/inventories")]
    public Task<IActionResult> Lookups(CancellationToken ct) => Execute("lookup", null, null, ct);

    [HttpGet]
    public Task<IActionResult> Stock(CancellationToken ct) => Execute("stock", "inventoryNo", null, ct);

    [HttpGet("locations")]
    public Task<IActionResult> Locations(CancellationToken ct) => Execute("locations", "inventoryNo", "materialNo", ct);

    private async Task<IActionResult> Execute(string kind, string? inventoryParam, string? materialParam, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        if (!PageValue("page", 1, 10000, out var page) || !PageValue("pageSize", 50, 100, out var size) ||
            (inventoryParam is not null && !KeyValue(inventoryParam, 20, out _)) ||
            (materialParam is not null && !KeyValue(materialParam, 50, out _)))
            return Problem(statusCode: 400, title: "查詢條件無效");

        var inventory = inventoryParam is null ? null : Request.Query[inventoryParam][0]!;
        var material = materialParam is null ? null : Request.Query[materialParam][0]!;
        var range = new RawReadPage(page, size);
        try
        {
            var source = services.GetService<IRawInventoryReadSource>();
            if (source is null) return Problem(statusCode: 503, title: "原料庫存查詢尚未開放");
            if (kind == "lookup")
            {
                var rows = await source.LookupsAsync(range, ct);
                if (rows is null || rows.Count > range.Limit || rows.Any(r => r is null || !ValidKey(r.InventoryNo, 20) || r.InventoryType != 0 || r.IssueState != 2) ||
                    !Ordered(rows.Select(r => (r.InventoryNo, "")).ToArray()))
                    return Problem(statusCode: 503, title: "原料庫存資料無法核對");
                return Ok(new { items = rows.Take(size).Select(r => new { r.InventoryNo, r.InventoryName }), page, pageSize = size, hasMore = rows.Count > size });
            }
            if (kind == "stock")
            {
                var rows = await source.StockAsync(inventory!, range, ct);
                if (rows is null || rows.Count > range.Limit || rows.Any(r => r is null || r.InventoryNo != inventory || !ValidKey(r.MaterialNo, 50) || !ValidKey(r.UnitNo, 30) || r.CurQty <= 0) ||
                    !Ordered(rows.Select(r => (r.MaterialNo, "")).ToArray()))
                    return Problem(statusCode: 503, title: "原料庫存資料無法核對");
                return Ok(new { items = rows.Take(size).Select(r => new { r.InventoryNo, r.MaterialNo, safeQty = DecimalText(r.SafeQty), curQty = DecimalText(r.CurQty), allocateQty = DecimalText(r.AllocateQty), r.UnitNo }), page, pageSize = size, hasMore = rows.Count > size });
            }
            var locations = await source.LocationsAsync(inventory!, material!, range, ct);
            if (locations is null || locations.Count > range.Limit || locations.Any(r => r is null || r.InventoryNo != inventory || r.MaterialNo != material ||
                    !ValidKey(r.LocatorNo, 20) || !ValidKey(r.MaterialLotNo, 50) || !DateOk(r.InputDate) || !DateOk(r.ExpireDate) || !DateOk(r.ManufactureDate) || !DateOk(r.GraceDate)) ||
                !Ordered(locations.Select(r => (r.LocatorNo, r.MaterialLotNo)).ToArray()))
                return Problem(statusCode: 503, title: "原料庫存資料無法核對");
            return Ok(new { items = locations.Take(size).Select(r => new { r.InventoryNo, r.LocatorNo, r.MaterialNo, r.MaterialName, r.MaterialLotNo, locQty = DecimalText(r.LocQty), r.InputDate, r.VendorNo, r.ExpireDate, r.ManufactureDate, r.GraceDate }), page, pageSize = size, hasMore = locations.Count > size });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return Problem(statusCode: 503, title: "原料庫存查詢暫時無法使用"); }
    }

    private bool PageValue(string name, int fallback, int maximum, out int value)
    {
        value = fallback;
        if (!Request.Query.TryGetValue(name, out var values)) return true;
        return values.Count == 1 && int.TryParse(values[0], NumberStyles.None, CultureInfo.InvariantCulture, out value) && value >= 1 && value <= maximum;
    }
    private bool KeyValue(string name, int bytes, out string? key)
    {
        key = null;
        if (!Request.Query.TryGetValue(name, out var values) || values.Count != 1 || !ValidKey(values[0], bytes)) return false;
        key = values[0];
        return true;
    }
    private static bool ValidKey(string? value, int maxBytes)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Contains('\0')) return false;
        try { return Utf8.GetByteCount(value) <= maxBytes; }
        catch (EncoderFallbackException) { return false; }
    }
    private static bool DateOk(DateTime? value) => !value.HasValue || value.Value.Kind == DateTimeKind.Unspecified;
    private static string DecimalText(decimal value) => value.ToString(CultureInfo.InvariantCulture);
    private static bool Ordered((string first, string second)[] keys)
    {
        for (var i = 1; i < keys.Length; i++)
        {
            var first = Utf8.GetBytes(keys[i-1].first).AsSpan().SequenceCompareTo(Utf8.GetBytes(keys[i].first));
            if (first > 0 || first == 0 && Utf8.GetBytes(keys[i-1].second).AsSpan().SequenceCompareTo(Utf8.GetBytes(keys[i].second)) >= 0) return false;
        }
        return true;
    }
}
