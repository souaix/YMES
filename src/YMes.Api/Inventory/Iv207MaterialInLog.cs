namespace YMes.Api.Inventory;

// Unregistered read-only candidate. Database schema and scope must be verified before use.
public interface IMaterialInLogSource
{
    Task<IReadOnlyList<MaterialInLogHeader>> HeadersAsync(MaterialInLogQuery query, CancellationToken ct);
    Task<IReadOnlyList<MaterialInLogDetail>> DetailsAsync(string materialInNo, MaterialInLogPage page, CancellationToken ct);
}
public sealed record MaterialInLogPage(int Page,int PageSize)
{
    public int Offset => checked((Page-1)*PageSize);
    public int Limit => PageSize+1;
}
public sealed record MaterialInLogQuery(
    string? MaterialInNo,string? InventoryNo,string? VendorNo,int? State,
    DateTime? CreateFrom,DateTime? CreateThrough,DateTime? InvFrom,DateTime? InvThrough,MaterialInLogPage Page);
public sealed record MaterialInLogHeader(
    string MaterialInNo,int State,string? Description,string Creator,DateTime CreateDate,string InventoryNo,
    string? VendorNo,DateTime? ConfirmDate,string? Reviser,DateTime? ReviseDate,decimal? DataStamp,bool InvDateMatched);
public sealed record MaterialInLogDetail(
    string MaterialInNo,string MaterialNo,string MaterialLotNo,string UnitNo,decimal Qty,string LocatorNo,decimal LimitTime,
    string? QcFormNo,DateTime? ExpireDate,DateTime? ManufactureDate,DateTime? GraceDate,string? Creator,
    DateTime? CreateDate,string? Reviser,DateTime? ReviseDate,decimal? DataStamp,string? MaterialName);
