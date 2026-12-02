using Rt703Candidate;

static void Check(bool result, string label) { if (!result) throw new Exception(label); Console.WriteLine("PASS " + label); }
static void Throws<T>(Action action, string label) where T : Exception
{
    try { action(); }
    catch (T) { Console.WriteLine("PASS " + label); return; }
    throw new Exception(label);
}

var totals = new YieldTotals(90m, 10m, 5m);
Check(Rt703Formula.Calculate(totals, YieldMode.DeductDefect) == 0.85m, "mode 0 扣不良");
Check(Rt703Formula.Calculate(totals, YieldMode.GoodOnly) == 0.9m, "mode 1 只用 Good");
Check(Rt703Formula.Calculate(new(0m, 0m, 0m), YieldMode.DeductDefect) is null, "零分母回 null 不自行決定呈現");
Check(Rt703Formula.Calculate(new(0m, 5m, 0m), YieldMode.GoodOnly) == 0m, "分子零、分母非零");
Check(Rt703Formula.Calculate(new(2m, 3m, 7m), YieldMode.DeductDefect) == -1m, "Defect 大於 Good 保留負值");
var days = new[] { new YieldTotals(90m, 10m, 5m), new YieldTotals(1m, 1m, 0m) };
var combined = Rt703Formula.Combine(days);
Check(combined == new YieldTotals(91m, 11m, 5m), "跨日加總三個數量");
Check(Rt703Formula.Calculate(combined, YieldMode.GoodOnly) == 91m / 102m, "跨日先加總再除不平均百分比");
Check(Rt703Formula.Calculate(combined, YieldMode.DeductDefect) == 86m / 102m, "跨日 mode 0");
Check(Rt703Formula.Calculate(new(1.2345m, 0.7655m, 0.2345m), YieldMode.DeductDefect) == 0.5m, "decimal 小數運算不預先捨入");
Check(Rt703Formula.Calculate(new(-1m, 0m, 0m), YieldMode.GoodOnly) == 1m, "負數原樣計算不猜來源約束");
Throws<ArgumentOutOfRangeException>(() => Rt703Formula.Calculate(totals, (YieldMode)2), "未知模式拒絕而非猜測");
Throws<ArgumentException>(() => Rt703Formula.Combine(Array.Empty<YieldTotals>()), "無日資料與零分母分開處理");
Throws<ArgumentNullException>(() => Rt703Formula.Combine(null!), "缺少完整資料拒絕");
Throws<OverflowException>(() => Rt703Formula.Calculate(new(decimal.MaxValue, 1m, 0m), YieldMode.GoodOnly), "分母溢位拒絕");
Throws<OverflowException>(() => Rt703Formula.Combine(new[] { new YieldTotals(decimal.MaxValue, 0m, 0m), new YieldTotals(1m, 0m, 0m) }), "跨日加總溢位拒絕");
Console.WriteLine("15 tests passed");
