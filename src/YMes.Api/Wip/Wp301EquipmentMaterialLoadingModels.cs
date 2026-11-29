namespace YMes.Api.Wip;

public sealed class Wp301EquipmentLookupQuery
{
    public string? Search { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}

public sealed class Wp301MountedMaterialQuery
{
    public string? EquipmentNo { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}

public sealed class Wp301MountedComponentQuery
{
    public string? EquipmentNo { get; set; }
    public string? MoNo { get; set; }
    public string? MaterialNo { get; set; }
    public string? InputMaterialNo { get; set; }
    public string? MaterialLotNo { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}

public sealed record Wp301EquipmentItem(
    string EquipmentNo,
    string EquipmentType,
    string? EquipmentName,
    string? EquipmentClass,
    decimal IssueState);

public sealed record Wp301MountedMaterial(
    string EquipmentNo,
    string MaterialNo,
    decimal CheckLotNo,
    string MoNo,
    string InputMaterialNo,
    string MaterialLotNo,
    decimal Seq,
    decimal InputQty,
    decimal Qty,
    string Reviser,
    DateTime ReviseDate,
    DateTime? OpenDate,
    DateTime? ExpireDate,
    DateTime? AcclimationDate,
    string? PutInPlaceNo,
    decimal? PutInPlaceType,
    decimal? MaterialLevel,
    string? LocatorNo,
    decimal? HasComponent,
    decimal? DeductType);

public sealed record Wp301MountedComponent(
    string MoNo,
    string EquipmentNo,
    string MaterialNo,
    string InputMaterialNo,
    string MaterialLotNo,
    string ComponentNo,
    decimal GoodQty,
    decimal ScrapQty,
    string UnitNo,
    string? ComponentLotNo,
    string? SLaserMark,
    string? BCassetteNo,
    string? SlotNo);

public sealed record Wp301Page<T>(int Page, int PageSize, bool HasMore, IReadOnlyList<T> Items);
