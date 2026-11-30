namespace YMes.Api.Wip;

public sealed record Wp308CarrierDetailItem(int CarrierPosition, string LotNo, string ComponentNo);
public sealed record Wp308CarrierDetails(string CarrierNo, string CarrierType, bool CarrierTypeFound,
    int? CarrierLayer, int? CarrierCapacity, int? StartPosition, int? TotalCapacity,
    IReadOnlyList<Wp308CarrierDetailItem> Items);
