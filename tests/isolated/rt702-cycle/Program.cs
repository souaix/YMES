using Rt702Candidate;

static void Check(bool result, string label) { if (!result) throw new Exception(label); Console.WriteLine("PASS " + label); }
static void Throws<T>(Action action, string label) where T : Exception
{
    try { action(); }
    catch (T) { Console.WriteLine("PASS " + label); return; }
    throw new Exception(label);
}

Check(Rt702Cycle.AccumulatedHours(new[] { 3600m, 1800m }) == 1.5m, "多筆累計不是平均");
Check(Rt702Cycle.AccumulatedHours(new[] { 7200m }) == 2m, "跨日事件已轉成兩小時的秒數");
Check(Rt702Cycle.AccumulatedHours(new[] { 3600m * 30m }) == 30m, "超過一天的累計不取時鐘小時部分");
Check(Rt702Cycle.AccumulatedHours(new[] { 3600m, 60m, 30m }) == 3690m / 3600m, "短長事件加總後換算");
Check(Rt702Cycle.AccumulatedHours(new[] { 0.36m }) == 0.0001m, "小數秒保留精度不先四捨五入");
Check(Rt702Cycle.AccumulatedHours(Array.Empty<decimal>()) is null, "沒有值與零時數不同");
Check(Rt702Cycle.AccumulatedHours(new[] { 0m }) == 0m, "實際零時數");
Check(Rt702Cycle.AccumulatedHours(new[] { 60m, -60m }) == 0m, "正負數取消仍為實際零值");
Check(Rt702Cycle.AccumulatedHours(new[] { -1800m }) == -0.5m, "負時長保留算術值不猜來源約束");
Throws<ArgumentNullException>(() => Rt702Cycle.AccumulatedHours(null!), "未提供清單拒絕");
Throws<OverflowException>(() => Rt702Cycle.AccumulatedHours(new[] { decimal.MaxValue, 1m }), "加總溢位拒絕");
Console.WriteLine("11 tests passed");
