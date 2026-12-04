namespace YMes.Api.Inventory;

// Candidate only: source is not registered until target schema and permissions are verified.
public interface IPreOrderDraftReadSource
{
    Task<IReadOnlyList<PreOrderDraftHeader>> HeadersAsync(string? preOrderNo,PreOrderDraftReadPage page,CancellationToken ct);
    Task<IReadOnlyList<PreOrderDraftDetail>> DetailsAsync(string preOrderNo,PreOrderDraftReadPage page,CancellationToken ct);
}
public sealed record PreOrderDraftReadPage(int Page,int PageSize)
{
    public int Offset=>checked((Page-1)*PageSize);
    public int Limit=>PageSize+1;
}
public sealed record PreOrderDraftHeader(string PreOrderNo,int State,string InventoryNo,string? Description,string? Creator,
    DateTime? CreateDate,DateTime? ConfirmDate,string? Reviser,DateTime? ReviseDate,decimal? DataStamp);
public sealed record PreOrderDraftDetail(string PreOrderNo,string MaterialNo,string UnitNo,decimal Qty,string? Creator,
    DateTime? CreateDate,string? Reviser,DateTime? ReviseDate,decimal? DataStamp,int HeaderState);
