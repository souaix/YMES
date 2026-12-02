// Isolated calculation candidate. The caller supplies complete, authorized,
// source-aggregated data; this module has no database, HTTP, or ACL integration.
namespace Rt705Candidate;

public sealed record SourceReason(string ErrorNo, string? ErrorName, int ReasonType, decimal Quantity);
public sealed record ResultReason(int Rank, string ErrorNo, string ErrorName, decimal Quantity, decimal InputQuantity, decimal Rate);

public static class Rt705TopReasons
{
    public static IReadOnlyList<ResultReason> Calculate(IReadOnlyList<SourceReason> aggregated, int reasonType, decimal inputQuantity)
    {
        ArgumentNullException.ThrowIfNull(aggregated);
        if (reasonType is not (0 or 1) || aggregated.Count > 20000)
            throw new ArgumentException("Invalid type or candidate input limit exceeded.");
        var seen = new HashSet<(string, int)>();
        foreach (var item in aggregated)
        {
            if (item is null || string.IsNullOrWhiteSpace(item.ErrorNo) || item.ErrorNo == "-999" ||
                item.ReasonType is not (0 or 1) || !seen.Add((item.ErrorNo, item.ReasonType)))
                throw new ArgumentException("Expected unique aggregated reason/type keys; -999 is reserved for Others.");
        }
        var ordered = aggregated.Where(x => x.ReasonType == reasonType && x.Quantity > 0)
            .OrderByDescending(x => x.Quantity).ThenBy(x => x.ErrorNo, StringComparer.Ordinal).ToArray();
        var result = new List<ResultReason>(10);
        decimal Rate(decimal quantity) => inputQuantity == 0 ? 0 : quantity / inputQuantity;
        foreach (var item in ordered.Take(9))
            result.Add(new(result.Count + 1, item.ErrorNo, item.ErrorName ?? "", item.Quantity, inputQuantity, Rate(item.Quantity)));
        if (ordered.Length > 9)
        {
            decimal others = 0;
            foreach (var item in ordered.Skip(9)) others = checked(others + item.Quantity);
            if (others > 0) result.Add(new(result.Count + 1, "-999", "Others", others, inputQuantity, Rate(others)));
        }
        return result;
    }
}
