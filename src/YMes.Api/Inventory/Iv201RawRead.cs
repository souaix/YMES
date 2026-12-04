namespace YMes.Api.Inventory;

// Candidate: no production source is registered until schema and permissions
// have been independently checked. The source returns at most Limit ordered rows.
public interface IRawInventoryReadSource
{
    Task<IReadOnlyList<RawInventoryLookupRow>> LookupsAsync(RawReadPage page, CancellationToken ct);
    Task<IReadOnlyList<RawInventoryStockRow>> StockAsync(string inventoryNo, RawReadPage page, CancellationToken ct);
    Task<IReadOnlyList<RawInventoryLocationRow>> LocationsAsync(string inventoryNo, string materialNo, RawReadPage page, CancellationToken ct);
}

public sealed record RawReadPage(int Page, int PageSize)
{
    public int Offset => checked((Page - 1) * PageSize);
    public int Limit => PageSize + 1;
}
public sealed record RawInventoryLookupRow(string InventoryNo, string? InventoryName, int InventoryType, int IssueState);
public sealed record RawInventoryStockRow(string InventoryNo, string MaterialNo, decimal SafeQty, decimal CurQty, decimal AllocateQty, string UnitNo);
public sealed record RawInventoryLocationRow(string InventoryNo, string LocatorNo, string MaterialNo, string? MaterialName, string MaterialLotNo, decimal LocQty, DateTime? InputDate, string? VendorNo, DateTime? ExpireDate, DateTime? ManufactureDate, DateTime? GraceDate);
