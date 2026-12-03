using Npgsql;

namespace YMes.Api.Quality;

// Synthetic in-memory stand-in, not the real repository or PostgreSQL.
public sealed class Qc107Repository
{
    public Qc107Repository(NpgsqlDataSource unused, IConfiguration configuration) { _ = unused; _ = configuration; }
    public static int Reads, Writes;
    public static string? LastActor;
    private static Qc107SaveResult Result(string actor) => new(new("QA", 0, 0, actor, null, actor, null, [], new string('0', 64)), []);
    private static Qc107SaveResult Write(string actor)
    {
        var value = (actor ?? "").Trim();
        if (value.Length == 0 || value.Length > 10 || value.Any(char.IsControl)) throw new Qc107RuleException(401, "invalid actor");
        LastActor = value; Writes++;
        return Result(value);
    }
    public IReadOnlyList<Qc107BasisDto> List(string? field, string? value) { Reads++; return []; }
    public Qc107SaveResult Get(string ruleNo) { Reads++; return Result("QA"); }
    public IReadOnlyList<Qc107Option> ValueList(string name) { Reads++; return []; }
    public Qc107AqlOptions AqlOptions() { Reads++; return new(false, []); }
    public Qc107SaveResult Create(Qc107WriteRequest request, string actor) => Write(actor);
    public Qc107SaveResult Update(string no, int? state, string version, Qc107WriteRequest request, string actor) => Write(actor);
    public Qc107SaveResult Delete(string no, int? state, string version, string actor) => Write(actor);
    public Qc107SaveResult Approve(string no, int? state, string version, string actor) => Write(actor);
}
