using Rt701Candidate;

static void Check(bool result, string name) { if (!result) throw new Exception(name); Console.WriteLine("PASS " + name); }
var ops = new[] { new Operation("OP1", "一站"), new Operation("OP2", "二站") };
var rows = new[] {
    new SourceRow("P1", "產品一", "OP1", 1.25m, 0.5m),
    new SourceRow("P1", "產品一", "OP1", 2m, 3m),
    new SourceRow("P1", "產品一", "OP1", null, 100m),
    new SourceRow("P1", "產品一", "OP2", null, 1m),
    new SourceRow("P1", "不同產品名稱", "OP1", 8m, 1m),
    new SourceRow("P2", "產品二", "SECRET", 999m, 0m),
};
var result = Rt701Aggregation.Aggregate(rows, ops);
var p1 = result.Rows.Single(x => x.ProductName == "產品一");
Check(p1.ProductionByOperation["OP1"] == 6.75m, "跨批次小數加總並忽略 NULL 表達式");
Check(p1.ProductionByOperation["OP2"] is null, "該站全為 NULL 時保留 SQL SUM NULL");
var differentName = result.Rows.Single(x => x.ProductName == "不同產品名稱");
Check(!differentName.ProductionByOperation.ContainsKey("OP2"), "缺站 key 與全 NULL 不同");
Check(result.Rows.Count == 2 && !result.Rows.Any(x => x.ProductNo == "P2"), "未授權 OP 不出現在結果與產品列");
Check(result.Rows.Any(x => x.ProductName == "不同產品名稱"), "同產品不同名稱分組");
Check(result.Operations.Select(x => x.OpNo).SequenceEqual(new[] { "OP1", "OP2" }), "使用伺服器給定作業站順序");
Check(Rt701Aggregation.Aggregate(Array.Empty<SourceRow>(), ops).Rows.Count == 0, "空結果");
try { Rt701Aggregation.Aggregate(rows, new[] { ops[0], ops[0] }); throw new Exception("重複 OP 未拒絕"); }
catch (ArgumentException) { Console.WriteLine("PASS 重複 OP 拒絕"); }
try { Rt701Aggregation.Aggregate(Enumerable.Repeat(rows[0], 20001).ToArray(), ops); throw new Exception("輸入超限未拒絕"); }
catch (ArgumentException) { Console.WriteLine("PASS 不以截斷資料做彙總"); }
try { Rt701Aggregation.Aggregate(new[] { new SourceRow(" ", "產品", "OP1", 1m, 0m) }, ops); throw new Exception("空白產品未拒絕"); }
catch (ArgumentException) { Console.WriteLine("PASS 空白產品欄位拒絕"); }
try { Rt701Aggregation.Aggregate(new[] { new SourceRow("P1", "產品", "OP1", decimal.MaxValue, 1m) }, ops); throw new Exception("數值溢位未拒絕"); }
catch (OverflowException) { Console.WriteLine("PASS decimal 溢位失敗"); }
