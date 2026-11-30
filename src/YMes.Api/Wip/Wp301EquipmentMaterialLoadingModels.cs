namespace YMes.Api.Wip;

public sealed class Wp301EquipmentMaterialLoadingLookupQuery
{
    public string? Keyword { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}

public sealed class Wp301EquipmentMaterialStateQuery
{
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}

public sealed class Wp301EquipmentMaterialLoadingPage<T>(
    int page, int pageSize, bool hasMore, IReadOnlyList<T> items)
{
    public int Page { get; } = page;
    public int PageSize { get; } = pageSize;
    public bool HasMore { get; } = hasMore;
    public IReadOnlyList<T> Items { get; } = items;
}

public sealed record Wp301EquipmentLookupItem(
    string EquipmentNo,
    string EquipmentType,
    string? EquipmentName,
    string? EquipmentClass);

public sealed record Wp301WorkOrderLookupItem(
    string MoNo,
    int MoState,
    int IssueState,
    decimal MoQty,
    string MoUnitNo,
    string ProductNo,
    string? ProductVersion,
    string? Description);

public sealed record Wp301EquipmentMaterialStateItem(
    string EquipmentNo,
    string MaterialNo,
    int CheckLotNo,
    string MoNo,
    string InputMaterialNo,
    string MaterialLotNo,
    int Seq,
    decimal InputQty,
    decimal Qty,
    string Reviser,
    DateTime ReviseDate,
    DateTime? OpenDate,
    DateTime? ExpireDate,
    DateTime? AcclimationDate,
    string? PutInPlaceNo,
    int? PutInPlaceType,
    int? MaterialLevel,
    string? LocatorNo,
    int? HasComponent,
    int? DeductType,
    IReadOnlyList<Wp301EquipmentMaterialComponentItem> Components);

public sealed record Wp301EquipmentMaterialComponentItem(
    string ComponentNo,
    decimal GoodQty,
    decimal ScrapQty,
    string UnitNo,
    string? ComponentLotNo,
    string? SLaserMark,
    string? BCassetteNo,
    string? SlotNo);

public sealed record Wp301EquipmentMaterialStatePage(
    string EquipmentNo,
    int Page,
    int PageSize,
    bool HasMore,
    IReadOnlyList<Wp301EquipmentMaterialStateItem> Items);

public sealed class Wp301EquipmentMaterialLoadingRuleException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
