// Isolated candidate; not connected to a controller, data source, or authorization.
// Caller must supply the complete, authorized, already-filtered source set and
// server-approved operations. Do not use this as a substitute for RT701 ACL.
namespace Rt701Candidate;

public sealed record SourceRow(string ProductNo, string ProductName, string OpNo, decimal? GoodQty, decimal? FailQty);
public sealed record Operation(string OpNo, string OpName);
public sealed record ProductionRow(string ProductNo, string ProductName, IReadOnlyDictionary<string, decimal?> ProductionByOperation);
public sealed record ProductionReport(IReadOnlyList<Operation> Operations, IReadOnlyList<ProductionRow> Rows);

public static class Rt701Aggregation
{
    public static ProductionReport Aggregate(IReadOnlyList<SourceRow> completeFilteredRows, IReadOnlyList<Operation> authorizedOperations)
    {
        ArgumentNullException.ThrowIfNull(completeFilteredRows);
        ArgumentNullException.ThrowIfNull(authorizedOperations);
        if (completeFilteredRows.Count > 20000 || authorizedOperations.Count > 500)
            throw new ArgumentException("Candidate aggregation limit exceeded; do not aggregate a truncated input.");

        var allowed = new HashSet<string>(StringComparer.Ordinal);
        foreach (var op in authorizedOperations)
        {
            if (op is null || string.IsNullOrWhiteSpace(op.OpNo) || string.IsNullOrWhiteSpace(op.OpName) || !allowed.Add(op.OpNo))
                throw new ArgumentException("Operation list must contain unique, named server-approved operations.");
        }

        var grouped = new Dictionary<(string ProductNo, string ProductName), Dictionary<string, decimal?>>();
        foreach (var row in completeFilteredRows)
        {
            if (row is null || string.IsNullOrWhiteSpace(row.ProductNo) || string.IsNullOrWhiteSpace(row.ProductName) || string.IsNullOrWhiteSpace(row.OpNo))
                throw new ArgumentException("Invalid source row.");
            if (!allowed.Contains(row.OpNo)) continue;
            var key = (row.ProductNo, row.ProductName);
            if (!grouped.TryGetValue(key, out var quantities)) grouped.Add(key, quantities = new(StringComparer.Ordinal));
            // SQL SUM(GoodQty + FailQty) ignores NULL input expressions; all NULL remains NULL.
            if (!quantities.ContainsKey(row.OpNo)) quantities[row.OpNo] = null;
            if (row.GoodQty.HasValue && row.FailQty.HasValue)
                quantities[row.OpNo] = checked((quantities[row.OpNo] ?? 0m) + row.GoodQty.Value + row.FailQty.Value);
        }
        var rows = grouped.OrderBy(x => x.Key.ProductNo, StringComparer.Ordinal)
            .ThenBy(x => x.Key.ProductName, StringComparer.Ordinal)
            .Select(x => new ProductionRow(x.Key.ProductNo, x.Key.ProductName, x.Value)).ToArray();
        return new ProductionReport(authorizedOperations.ToArray(), rows);
    }
}
