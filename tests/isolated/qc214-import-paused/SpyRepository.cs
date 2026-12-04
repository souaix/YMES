using Npgsql;

namespace YMes.Api.Quality;

public sealed class Qc214Repository(NpgsqlDataSource unused)
{
    public static int Checks, Writes, Previews;
    public Qc214PreviewResponse Preview(IFormFile? file)
    {
        Previews++;
        return new(["QCItemNo"], [new Dictionary<string, string> { ["QCItemNo"] = file?.FileName ?? "none" }]);
    }
    public IReadOnlyList<Qc214ImportRowResult> Process(Qc214ImportRequest request, string actor, bool save)
    {
        if (save) Writes++; else Checks++;
        if (actor != "QA-A") throw new Exception("Unexpected actor");
        return [new(1, "QA-1", true, 0, "synthetic")];
    }
}
