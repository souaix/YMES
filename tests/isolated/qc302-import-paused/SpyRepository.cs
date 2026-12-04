using Npgsql;

namespace YMes.Api.Quality;

public sealed class Qc302Repository(NpgsqlDataSource unused)
{
    public static int Writes, Previews;
    public Qc302PreviewResponse Preview(IFormFile? file)
    {
        Previews++;
        return new(["QCItemNo"], [new Dictionary<string, string> { ["QCItemNo"] = file?.FileName ?? "none" }]);
    }
    public IReadOnlyList<Qc302ImportRowResult> Import(Qc302ImportRequest request, string actor)
    {
        Writes++;
        return [new(1, "QA-1", true, "synthetic", "synthetic")];
    }
}
