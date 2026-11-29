namespace YMes.Api.Wip;

public sealed class Wp302CarrierStateQuery
{
    public string? Search { get; init; }
    public int? Page { get; init; }
    public int? PageSize { get; init; }
}

public sealed record Wp302CarrierStateItem(
    string CarrierNo,
    string CarrierCategory,
    string CarrierType,
    decimal? CarrierState,
    string? Description);

public sealed record Wp302CarrierStateDetailItem(
    decimal CarrierPosition,
    string ContentId,
    string Bcip,
    string ComponentNo,
    decimal Flag);

public sealed record Wp302Page<T>(int Page, int PageSize, bool HasMore, IReadOnlyList<T> Items);
