namespace YMes.Api.Inventory;

// Read-only candidate. No production source is registered until the schema,
// permissions, date behavior and source contract have been verified.
public interface IMaterialOutLogReadSource
{
    Task<IReadOnlyList<MaterialOutLogHeader>> HeadersAsync(MaterialOutLogFilter filter, MaterialOutLogPage page, CancellationToken ct);
    Task<IReadOnlyList<MaterialOutLogDetail>> DetailsAsync(string ticket, MaterialOutLogPage page, CancellationToken ct);
    Task<IReadOnlyList<MaterialOutLogComponent>> ComponentsAsync(string ticket, string material, string lot, MaterialOutLogPage page, CancellationToken ct);
}
public sealed record MaterialOutLogPage(int Page, int PageSize)
{
    public int Offset => checked((Page - 1) * PageSize);
    public int Limit => checked(PageSize + 1);
}
public sealed record MaterialOutLogFilter(string? Ticket, string? Inventory, string? PreOrder, int? State,
    DateTime? CreateFrom, DateTime? CreateTo, DateTime? OutFrom, DateTime? OutTo);
public sealed record MaterialOutLogHeader(string MaterialOutNo, string InventoryNo, string? PreOrderNo, int State,
    DateTime? ConfirmDate, string? Description, string? Creator, DateTime? CreateDate, string? ConfirmUserNo, bool TransactionDateMatched);
public sealed record MaterialOutLogDetail(string MaterialOutNo, string MaterialNo, string MaterialLotNo, string LocatorNo,
    int PutInPlaceType, string PutInPlaceNo, string UnitNo, decimal Qty, string? MaterialName);
public sealed record MaterialOutLogComponent(string MaterialOutNo, string MaterialNo, string MaterialLotNo,
    string ComponentNo, string? SlotNo, string? CassetteNo);
