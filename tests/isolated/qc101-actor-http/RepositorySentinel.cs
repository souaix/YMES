using Npgsql;

namespace YMes.Api.Quality;

// In-memory stand-in; the actual repository and PostgreSQL are not exercised.
public sealed class Qc101Repository
{
    public Qc101Repository(NpgsqlDataSource unused) { _ = unused; }
    public static int Reads, Writes;
    public static string? LastActor;
    private static string NormalizeActor(string actor)
    {
        var value = (actor ?? "").Trim();
        if (value.Length == 0 || value.Length > 10 || value.Any(char.IsControl)) throw new Qc101RuleException(400, "invalid actor");
        return value;
    }
    private static Qc101SamplingTableDto Write(string actor)
    {
        LastActor = NormalizeActor(actor); Writes++;
        return new("QA", 1, 2, 1, 0, LastActor, null, LastActor, null, 0);
    }
    public IReadOnlyList<Qc101SamplingTableDto> List(string? field, string? value) { Reads++; return []; }
    public Qc101SamplingTableDto Create(Qc101SamplingTableCreateRequest request, string actor) => Write(actor);
    public Qc101SamplingTableDto Update(string table, decimal min, decimal max, decimal? stamp, Qc101SamplingTableValuesRequest request, string actor) => Write(actor);
    public Qc101SamplingTableDto Delete(string table, decimal min, decimal max, decimal? stamp, string actor) => Write(actor);
    public Qc101CopyResult Copy(Qc101CopyRequest request, string actor) { Write(actor); return new(1, 0, null); }
}
