using Npgsql;

namespace YMes.Api.Quality;

static class SyntheticExecutor
{
    public static readonly List<string> Visited = [];
    public static readonly List<string> Effects = [];
    private static string mode = "";
    public static void Reset(string value) { mode = value; Visited.Clear(); Effects.Clear(); }
    public static void Run(Dictionary<string, string> row, string actor, bool save)
    {
        if (actor != "QA-A" || !save) throw new Exception("Unexpected test context");
        var id = row["QCItemNo"];
        Visited.Add(id);
        if (id == "QA-2" && mode == "rule") throw new Qc215RuleException(422, "synthetic rule");
        if (id == "QA-2" && mode == "before") throw new NpgsqlException("synthetic connection loss", new IOException("before effect"));
        Effects.Add(id);
        if (id == "QA-2" && mode == "after") throw new NpgsqlException("synthetic connection loss", new IOException("after effect"));
    }
}
