using System.Reflection;
using YMes.Api.Quality;

// Invoke the actual source-linked pure validation helper; no data source is created.
var validate = typeof(Qc303Repository).GetMethod("ValidateDetails", BindingFlags.NonPublic | BindingFlags.Static)
    ?? throw new Exception("missing repository validation helper");
bool Accepted(List<Qc303SpecDetailWriteRequest> rows, int chartType, int lineType)
{
    try { validate.Invoke(null, [rows, chartType, lineType, null]); return true; }
    catch (TargetInvocationException ex) when (ex.InnerException is Qc303RuleException { StatusCode: 400 }) { return false; }
}
Qc303SpecDetailWriteRequest Row(int id, string us, string ls) => new() { SpcId = id, Us = us, Ls = ls };
#if QC303_BASELINE
if (!args.SequenceEqual(["--baseline"])) throw new Exception("baseline argument required");
var exploit = new List<Qc303SpecDetailWriteRequest> { Row(1, "10", "1"), Row(2, "10", "1"), Row(0, "", "") };
if (!Accepted(exploit, 0, 0)) throw new Exception("baseline did not reproduce reordered missing SPCID 0 limits");
Console.WriteLine("PASS baseline reproduced: SPCID 1 first masks missing limits on SPCID 0");
#else
if (!args.SequenceEqual(["--candidate"])) throw new Exception("candidate argument required");
int checks = 0;
void Check(bool condition, string label) { if (!condition) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
foreach (var (chart, ids) in new[] { (-1, new[] { 0 }), (0, new[] { 0, 1, 2 }), (1, new[] { 0, 1, 3 }), (2, new[] { 0, 4 }) })
foreach (int line in new[] { 0, 1, 2, 3 })
foreach (bool reverse in new[] { false, true })
{
    var ordered = reverse ? ids.Reverse().ToArray() : ids;
    var valid = ordered.Select(id => id == 0 ? Row(id, "10", "1") : Row(id, "", "")).ToList();
    Check(Accepted(valid, chart, line), $"chart={chart} specLine={line} reverse={reverse} valid SPCID 0");
    var missing = ordered.Select(id => id == 0 ? Row(id, line == 2 ? "10" : "", line == 1 ? "1" : "") : Row(id, "10", "1")).ToList();
    Check(Accepted(missing, chart, line) == (line == 3), $"chart={chart} specLine={line} reverse={reverse} missing SPCID 0");
}
foreach (var (chart, ids) in new[] { (-1, new[] { 0 }), (0, new[] { 0, 1, 2 }), (1, new[] { 0, 1, 3 }), (2, new[] { 0, 4 }) })
{
    List<Qc303SpecDetailWriteRequest> Input(string us, string ls) => ids.Reverse().Select(id => id == 0 ? Row(id,us,ls) : Row(id,"10","1")).ToList();
    Check(!Accepted(Input("", "1"), chart, 0), $"chart={chart} bilateral rejects missing upper");
    Check(!Accepted(Input("10", ""), chart, 0), $"chart={chart} bilateral rejects missing lower");
    Check(Accepted(Input("10", ""), chart, 1), $"chart={chart} upper-only accepts missing lower");
    Check(Accepted(Input("", "1"), chart, 2), $"chart={chart} lower-only accepts missing upper");
}
Check(!Accepted([Row(0,"10","1"),Row(0,"10","1"),Row(2,"10","1")], 0, 0), "duplicate SPCID rejected");
Check(!Accepted([Row(1,"10","1"),Row(2,"10","1")], 0, 0), "missing SPCID 0 rejected");
Console.WriteLine($"PASS {checks} pure source-linked repository checks; no database");
#endif
