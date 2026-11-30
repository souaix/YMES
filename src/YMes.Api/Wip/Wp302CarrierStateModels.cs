namespace YMes.Api.Wip;

public sealed class Wp302CarrierListQuery
{
    public int? Page { get; init; }
    public int? PageSize { get; init; }
    public string? CarrierType { get; init; }
    public string? CarrierNoPrefix { get; init; }
}

public sealed record Wp302CarrierItem(string CarrierNo, string CarrierCategory, string CarrierType, int? CarrierState, string? Description);
public sealed record Wp302CarrierDetailItem(int CarrierPosition, string ContentId, string Bcip, string ComponentNo);
public sealed record Wp302CarrierPage(int Page, int PageSize, bool HasMore, bool LimitReached,
    string? CarrierTypeFilter, string? CarrierNoPrefixFilter, IReadOnlyList<Wp302CarrierItem> Items);
public sealed record Wp302CarrierDetails(string CarrierNo, IReadOnlyList<Wp302CarrierDetailItem> Items);
public sealed class Wp302CarrierRuleException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
