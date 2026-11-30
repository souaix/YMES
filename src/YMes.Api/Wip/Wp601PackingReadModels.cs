namespace YMes.Api.Wip;

public sealed class Wp601PackageQuery
{
    public int? Level { get; set; }
    public string? PackingNo { get; set; }
    public string? MoNo { get; set; }
    public string? PdLineNo { get; set; }
    public int? CloseFlag { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}

public sealed class Wp601PackageContentsQuery
{
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}

public sealed class Wp601PackingConfigurationQuery
{
    public string? ComputerName { get; set; }
    public string? PdLineNo { get; set; }
    public string? MoNo { get; set; }
}

public sealed class Wp601LabelPrinterQuery
{
    public string? ComputerName { get; set; }
    public string? LabelType { get; set; }
}

public sealed record Wp601PackingAccessoryRow(string AccessoryBarcode, string? Description);

public sealed record Wp601ProductPackingAccessoryList(
    string ProductNo,
    string ProductVersion,
    IReadOnlyList<Wp601PackingAccessoryRow> Items);

public sealed record Wp601RulePackingAccessoryList(
    string PackingRuleNo,
    string PackingRuleVersion,
    IReadOnlyList<Wp601PackingAccessoryRow> Items);

public sealed record Wp601LotPackingState(
    string LotNo,
    string BaseLotNo,
    string? LogGroupSerial,
    string LotSerial,
    string OpNo,
    decimal CurQty,
    string CurUnitNo,
    decimal SysQty,
    string SysUnitNo,
    int Status,
    string BrNo,
    decimal LotStamp);

public sealed class Wp601RelationQuery
{
    public string? FromPackingNo { get; set; }
    public int? FromPackingLevel { get; set; }
    public string? ToPackingNo { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}

public sealed record Wp601PackageRow(
    string PackingNo,
    string PackingName,
    string PdLineNo,
    string MoNo,
    int CloseFlag,
    string Creator,
    DateTime CreateDate,
    string? LabelPrintId);

public sealed record Wp601PackagePage(
    int Level,
    int Page,
    int PageSize,
    bool HasMore,
    IReadOnlyList<Wp601PackageRow> Items);

public sealed record Wp601PackageContentRow(
    string ItemNo,
    decimal? PackQty,
    string Creator,
    DateTime CreateDate);

public sealed record Wp601PackageContentsPage(
    int Level,
    string PackingNo,
    int Page,
    int PageSize,
    bool HasMore,
    IReadOnlyList<Wp601PackageContentRow> Items);

public sealed record Wp601PackingConfiguration(
    string ComputerName,
    string PdLineNo,
    string MoNo,
    int L1PackFlag,
    int L2PackFlag,
    int L3PackFlag,
    int L4PackFlag,
    int L5PackFlag,
    int L6PackFlag,
    string Creator,
    DateTime CreateDate);

public sealed record Wp601LabelPrinterRow(
    int PackingLevel,
    string LabelType,
    string PrinterName);

public sealed record Wp601LabelPrinterList(
    string ComputerName,
    IReadOnlyList<Wp601LabelPrinterRow> Items);

public sealed record Wp601PackingHierarchyNode(
    int Level,
    string? PackingNo,
    string? PackingName,
    string? MoNo,
    string? PdLineNo,
    int? CloseFlag,
    string? LotNo,
    decimal? PackQty,
    IReadOnlyList<Wp601PackingHierarchyNode> Children);

public sealed record Wp601PackingHierarchy(
    int Level,
    string PackingNo,
    int NodeCount,
    int LotCount,
    Wp601PackingHierarchyNode Root);

public sealed record Wp601PackageRelationRow(
    string FromPackingNo,
    int FromPackingLevel,
    string ToPackingNo,
    int ToPackingLevel,
    string? MoNo);

public sealed record Wp601PackageRelationPage(
    int Page,
    int PageSize,
    bool HasMore,
    IReadOnlyList<Wp601PackageRelationRow> Items);

public sealed class Wp601PackingRuleException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
