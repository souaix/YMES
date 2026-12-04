namespace YMes.Api.Reports;

internal static class SyntheticQuery
{
    internal static string[] Versions = [], Lots = [];
    internal static ConfirmLotPage Run(string[] versions, string[] lots, int page, int pageSize)
    {
        Versions = versions; Lots = lots;
        var items = new[] { "A", "a" }.Where(v => versions.Contains(v, StringComparer.Ordinal))
            .Select(v => new ConfirmLotRow("QA", "Synthetic", v, "LOT-" + v, "OP", "BR", 0, 1, "EA")).ToArray();
        return new(page, pageSize, false, items);
    }
}
