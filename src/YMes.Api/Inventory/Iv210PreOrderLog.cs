namespace YMes.Api.Inventory;

// Read-only candidate, deliberately unregistered until schema/scope verification.
public interface IPreOrderLogSource
{
    Task<IReadOnlyList<PreOrderLogHeader>> HeadersAsync(PreOrderLogQuery query,CancellationToken ct);
    Task<IReadOnlyList<PreOrderLogDetail>> DetailsAsync(string preOrderNo,PreOrderLogPage page,CancellationToken ct);
}
public sealed record PreOrderLogPage(int Page,int PageSize)
{
    public int Offset=>checked((Page-1)*PageSize);
    public int Limit=>PageSize+1;
}
public sealed record PreOrderLogQuery(string? PreOrderNo,string? InventoryNo,int? State,
    DateTime? CreateFrom,DateTime? CreateThrough,DateTime? InvFrom,DateTime? InvThrough,PreOrderLogPage Page);
public sealed record PreOrderLogHeader(string PreOrderNo,string InventoryNo,int State,DateTime? ConfirmDate,
    string? Description,string? Creator,DateTime? CreateDate,bool InvDateMatched);
public sealed record PreOrderLogDetail(string PreOrderNo,string MaterialNo,string UnitNo,decimal Qty);
