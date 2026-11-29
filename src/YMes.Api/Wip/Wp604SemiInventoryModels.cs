namespace YMes.Api.Wip;

public sealed class Wp604InventoryLookupQuery
{
    public string? Search { get; init; }
    public int? Page { get; init; }
    public int? PageSize { get; init; }
}

public sealed class Wp604StockQuery
{
    public string? InventoryNo { get; init; }
    public int? Page { get; init; }
    public int? PageSize { get; init; }
}

public sealed class Wp604TicketLookupQuery
{
    public string? Search { get; init; }
    public int? Page { get; init; }
    public int? PageSize { get; init; }
}

public sealed record Wp604Page<T>(int Page, int PageSize, bool HasMore, IReadOnlyList<T> Items);

public sealed record Wp604InventoryBasisItem(string InventoryNo, string InventoryName, decimal InventoryType);

public sealed record Wp604StockItem(
    string ProductNo,
    string LotNo,
    string LocatorNo,
    decimal LocQty,
    string? UnitNo,
    decimal? BelongToType,
    string? BelongToNo,
    DateTime? InputDate,
    string? BaseLotNo,
    string? SemiInNo);

public sealed record Wp604InventoryComponentItem(
    string ComponentNo,
    decimal? GoodQty,
    decimal? ScrapQty,
    string? UnitNo);

public sealed record Wp604GoodBinItem(string BinNo, decimal? BinOrder, decimal? Quantity);

public sealed record Wp604StockDetails(
    string Kind,
    IReadOnlyList<Wp604InventoryComponentItem> Components,
    IReadOnlyList<Wp604GoodBinItem> GoodBins);

public sealed record Wp604SemiInTicketItem(
    string SemiInNo,
    decimal State,
    string? Description,
    string Creator,
    DateTime CreateDate,
    string InventoryNo,
    DateTime? InputDate,
    decimal Source,
    string? FromInventoryNo);

public sealed record Wp604SemiInDetailItem(
    string ProductNo,
    string LotNo,
    decimal Qty,
    string UnitNo,
    string LocatorNo,
    string BaseLotNo);

public sealed record Wp604SemiInComponentItem(
    string LotNo,
    string ComponentNo,
    decimal? GoodQty,
    decimal? ScrapQty,
    string? UnitNo);

public sealed record Wp604SemiInTicketDetails(
    Wp604SemiInTicketItem Ticket,
    IReadOnlyList<Wp604SemiInDetailItem> Details,
    IReadOnlyList<Wp604SemiInComponentItem> Components);
