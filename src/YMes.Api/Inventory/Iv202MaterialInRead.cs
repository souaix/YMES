namespace YMes.Api.Inventory;

// Candidate only; do not register a production source until target schema,
// permissions and the read contract have been independently verified.
public interface IMaterialInDraftReadSource
{
    Task<IReadOnlyList<MaterialInDraftHeader>> HeadersAsync(string? materialInNo, MaterialInReadPage page, CancellationToken ct);
    Task<IReadOnlyList<MaterialInDraftDetail>> DetailsAsync(string materialInNo, MaterialInReadPage page, CancellationToken ct);
}
public sealed record MaterialInReadPage(int Page, int PageSize)
{
    public int Offset => checked((Page - 1) * PageSize);
    public int Limit => PageSize + 1;
}
public sealed record MaterialInDraftHeader(
    string MaterialInNo, int State, string? Description, string Creator, DateTime CreateDate,
    string InventoryNo, string? VendorNo, DateTime? ConfirmDate, string? Reviser, DateTime? ReviseDate, decimal? DataStamp);
public sealed record MaterialInDraftDetail(
    string MaterialInNo, string MaterialNo, string MaterialLotNo, string UnitNo, decimal Qty, string LocatorNo,
    decimal LimitTime, string? QcFormNo, DateTime? ExpireDate, DateTime? ManufactureDate, DateTime? GraceDate,
    string? Creator, DateTime? CreateDate, string? Reviser, DateTime? ReviseDate, decimal? DataStamp, string? MaterialName, int HeaderState);
