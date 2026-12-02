using Rt705Candidate;

static void Check(bool ok, string name) { if (!ok) throw new Exception(name); Console.WriteLine("PASS " + name); }
var source = Enumerable.Range(1, 12).Select(i => new SourceReason($"E{i:D2}", $"原因{i}", 0, 13-i)).ToList();
source.Add(new("DEF", "缺陷", 1, 42));
source.Add(new("ZERO", "零", 0, 0));
var result = Rt705TopReasons.Calculate(source, 0, 100);
Check(result.Count == 10 && result[8].ErrorNo == "E09" && result[9].ErrorNo == "-999" && result[9].Quantity == 6m, "前九與尾三合併 Others");
Check(result.All(x => x.InputQuantity == 100) && result[0].Rate == .12m && result[9].Rate == .06m, "共用分母與比率");
Check(Rt705TopReasons.Calculate(source, 1, 100).Single().ErrorNo == "DEF", "Scrap 和 Defect 分類");
Check(Rt705TopReasons.Calculate(source, 0, 0).All(x => x.Rate == 0), "零分母回零比率");
Check(Rt705TopReasons.Calculate(source.Take(9).ToArray(), 0, 100).Count == 9, "九筆不產生 Others");
Check(Rt705TopReasons.Calculate(new[] { new SourceReason("Z", null, 0, 1), new SourceReason("A", "a", 0, 1) }, 0, 1).Select(x => x.ErrorNo).SequenceEqual(new[] { "A", "Z" }), "同量以代碼穩定排序");
Check(Rt705TopReasons.Calculate(new[] { new SourceReason("A", null, 0, 1) }, 0, 1).Single().ErrorName == "", "原因名稱缺失顯示空白");
Check(Rt705TopReasons.Calculate(Array.Empty<SourceReason>(), 0, 1).Count == 0, "空結果");
try { Rt705TopReasons.Calculate(new[] { source[0], source[0] }, 0, 1); throw new Exception("未拒絕重複原因"); }
catch (ArgumentException) { Console.WriteLine("PASS 重複聚合鍵拒絕"); }
try { Rt705TopReasons.Calculate(new[] { new SourceReason("-999", "衝突", 0, 1) }, 0, 1); throw new Exception("未拒絕 Others 保留代碼"); }
catch (ArgumentException) { Console.WriteLine("PASS Others 保留代碼碰撞拒絕"); }
