using Npgsql;

namespace YMes.Api.Quality;

// In-memory stand-in. It never opens the deliberately unusable data source.
public sealed class Qc108Repository
{
    public Qc108Repository(NpgsqlDataSource unused) { _ = unused; }
    public static int Reads, Writes;
    public static string? LastActor;
    public static IReadOnlyList<Qc108RuleOption> RuleOptions => [];
    public IReadOnlyList<Qc108RuleDto> List() { Reads++; return []; }
    private static Qc108RuleDto Write(string actor)
    {
        var value = (actor ?? "").Trim();
        if (value.Length == 0 || value.Length > 10 || value.Any(char.IsControl)) throw new Qc108RuleException(401, "invalid actor");
        LastActor = value; Writes++;
        return new("QA-SERIAL", "QA-RULE", "Synthetic", null, 0, 0, value, null, null, null, null, null, null, null, null, null, 0, value, null, []);
    }
    public Qc108RuleDto Create(Qc108RuleWriteRequest request, string actor) => Write(actor);
    public Qc108RuleDto Update(string no, Qc108RuleWriteRequest request, Qc108ExpectedVersion version, string actor) => Write(actor);
    public Qc108RuleDto Delete(string no, Qc108ExpectedVersion version, string actor) => Write(actor);
    public Qc108RuleDto Approve(string no, Qc108ExpectedVersion version, string actor) => Write(actor);
}
