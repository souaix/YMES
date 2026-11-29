namespace YMes.Api.Wip;

public sealed record Wp601PackingRuleLevel(
    int Level,
    string? PackingLevelName,
    decimal? FullBoxNumberQty,
    string? UnitNo,
    int? FullBoxBoxQty);

public sealed record Wp601PackingRuleReadResult(
    string? MoNo,
    string ProductNo,
    string ProductVersion,
    string PackingRuleNo,
    string MappedPackingRuleVersion,
    string PackingRuleVersion,
    bool MappingUsesCurrentVersion,
    bool IsCurrentVersion,
    int IssueState,
    int LevelMax,
    int InlinePackingFlag,
    IReadOnlyList<Wp601PackingRuleLevel> Levels);
