namespace Npgsql
{
    public sealed class NpgsqlDataSource { }
    public class PostgresException : Exception { }
}

namespace YMes.Api.Quality
{
    // No connection or database code exists in this harness.
    public sealed class Qc303Repository
    {
        public Qc303Repository(Npgsql.NpgsqlDataSource ignored) { ArgumentNullException.ThrowIfNull(ignored); }
        public static string? Received;
        public static bool FailPostgres;
        public IReadOnlyList<Qc303QcItemDto> QcItems() => [];
        public IReadOnlyList<Qc303SpecBasisDto> List(string qcItemNo, int issueState) => [];
        public IReadOnlyList<Qc303SpecDetailDto> Details(string serial) { Received = serial; return []; }
        public IReadOnlyList<Qc303FactorOptionDto> FactorOptions(string item, string factor) => [];
        public Qc303SpecBasisDto Create(Qc303SpecWriteRequest request, string actor) { Received = "create"; return new(); }
        public Qc303SpecBasisDto Update(string serial, Qc303SpecWriteRequest request, string actor) { Received = serial; if (FailPostgres) throw new Npgsql.PostgresException(); return new(); }
        public Qc303StateResult Delete(string serial, Qc303SpecStateRequest request, string actor) { Received = serial; return new(serial, 0, 0); }
        public Qc303StateResult Approve(string serial, Qc303SpecStateRequest request, string actor) { Received = serial; return new(serial, 0, 0); }
        public Qc303StateResult Disapprove(string serial, Qc303SpecStateRequest request, string actor) { Received = serial; return new(serial, 0, 0); }
        public Qc303CopyResult Copy(Qc303CopyRequest request, string actor) => new(0);
    }
}
