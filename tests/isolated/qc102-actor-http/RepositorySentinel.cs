using Npgsql;

namespace YMes.Api.Quality;

// Synthetic memory-only stand-in; the actual repository and PostgreSQL are not exercised.
public sealed class Qc102Repository
{
    public Qc102Repository(NpgsqlDataSource unused) { _ = unused; }
    public static int Reads, Writes;
    public static string? LastActor;
    private static Qc102SamplingDto Write(string actor)
    {
        var value = (actor ?? "").Trim();
        if (value.Length == 0 || value.Length > 10 || value.Any(char.IsControl)) throw new Qc102RuleException(401, "invalid actor");
        LastActor = value; Writes++;
        return new("QA", 1, 2, "L1", 1, 0, null, null, value, null, value, null, 0);
    }
    public IReadOnlyList<Qc102SamplingDto> List() { Reads++; return []; }
    public Qc102SamplingDto Create(Qc102SamplingCreateRequest request, string actor) => Write(actor);
    public Qc102SamplingDto Update(string type, decimal min, decimal max, string level, decimal? stamp, Qc102SamplingValuesRequest request, string actor) => Write(actor);
    public Qc102SamplingDto Delete(string type, decimal min, decimal max, string level, decimal? stamp, string actor) => Write(actor);
}
