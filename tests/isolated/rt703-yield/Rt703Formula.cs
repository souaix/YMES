// Isolated RT703 candidate. The caller must supply authorized, complete,
// already-filtered and aggregated quantities; this is not an API or repository.
namespace Rt703Candidate;

public enum YieldMode { DeductDefect = 0, GoodOnly = 1 }
public readonly record struct YieldTotals(decimal Good, decimal Scrap, decimal Defect);

public static class Rt703Formula
{
    // Returns a ratio (1 = 100%). Null means the denominator is zero; UI
    // presentation, including the legacy matrix/detail difference, is undecided.
    public static decimal? Calculate(YieldTotals totals, YieldMode mode)
    {
        if (mode is not YieldMode.DeductDefect and not YieldMode.GoodOnly)
            throw new ArgumentOutOfRangeException(nameof(mode));

        var denominator = checked(totals.Good + totals.Scrap);
        if (denominator == 0m) return null;
        var numerator = mode == YieldMode.DeductDefect
            ? checked(totals.Good - totals.Defect)
            : totals.Good;
        return numerator / denominator;
    }

    // Accumulate quantities before calculating a cross-day ratio; averaging
    // daily percentages would give different results for unequal quantities.
    public static YieldTotals Combine(IReadOnlyList<YieldTotals> completeDailyTotals)
    {
        ArgumentNullException.ThrowIfNull(completeDailyTotals);
        if (completeDailyTotals.Count == 0) throw new ArgumentException("No daily totals were supplied.", nameof(completeDailyTotals));
        decimal good = 0m, scrap = 0m, defect = 0m;
        foreach (var total in completeDailyTotals)
        {
            good = checked(good + total.Good);
            scrap = checked(scrap + total.Scrap);
            defect = checked(defect + total.Defect);
        }
        return new YieldTotals(good, scrap, defect);
    }
}
