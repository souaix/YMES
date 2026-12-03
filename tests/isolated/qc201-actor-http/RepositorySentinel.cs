namespace YMes.Api.Quality;

// Test double: no SQL, no connection. Records both reads and mutations.
public sealed class Qc201Repository
{
    public int Reads { get; private set; }
    public int Writes { get; private set; }
    public string? LastActor { get; private set; }
    private object Read() { Reads++; return new { synthetic = true }; }
    private object Write(string actor) { Writes++; LastActor = actor; return new { synthetic = true }; }
    public object List(int? s, string? q) => Read();
    public object Get(string no) => Read();
    public object Create(Qc201ItemWriteRequest r, string a) => Write(a);
    public object Update(string no, Qc201UpdateRequest r, string a) => Write(a);
    public void Delete(string no, Qc201DeleteRequest r, string a) => Write(a);
    public object CopyPreview(string no, Qc201CopyWriteRequest r) => Read();
    public object Copy(string no, Qc201CopyWriteRequest r, string a) => Write(a);
    public object Approve(string no, Qc201ApproveRequest r, string a) => Write(a);
    public object GetOptions(int? n) => Read();
    public object ApprovedReasons() => Read();
    public object ReasonTypeOptions() => Read();
    public object Interfaces() => Read();
    public object FactorReference(string no) => Read();
    public object FactorChoices() => Read();
    public object ApprovedOperationChoices(int t, int l) => Read();
    public object GetParameters(string no) => Read();
    public object GetFactors(string no, string? f) => Read();
    public object GetReasonMaps(string no) => Read();
    public object GetOperations(string no) => Read();
    public object GetSamplePlanChanges(string no) => Read();
    public object SaveParameters(string no, Qc201RowsRequest<Qc201ParameterRow> r, string a) => Write(a);
    public object SaveFactors(string no, Qc201RowsRequest<Qc201FactorRow> r, string a) => Write(a);
    public object SaveReasons(string no, Qc201RowsRequest<Qc201ReasonRow> r, string a) => Write(a);
    public object SaveOperations(string no, Qc201RowsRequest<Qc201OperationRow> r, string a) => Write(a);
    public object SaveSamplePlanChanges(string no, Qc201RowsRequest<Qc201SamplePlanChangeRow> r, string a) => Write(a);
    public object Simulation(string no, Qc201SimulationRequest r) => Read();
}
