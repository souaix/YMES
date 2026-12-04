using System.Text;
using YMes.Api.Quality;

int assertions = 0;
void Check(bool condition, string label)
{
    if (!condition) throw new Exception("FAIL " + label);
    assertions++; Console.WriteLine("PASS " + label);
}
void Throws<T>(Action action, string label) where T : Exception
{
    try { action(); } catch (T) { Check(true, label); return; }
    throw new Exception("FAIL " + label);
}
byte[] B(string value) => Encoding.UTF8.GetBytes(value);
var id = Guid.Parse("bd91e465-845b-48c3-aa06-c425eea046a4");
QcImportSnapshot Make(Guid key, QcImportModule module, string actor, params byte[][] rows) => QcImportSnapshot.Create(key, module, actor, rows);
var input = new[] { B("alpha"), B("beta"), B("gamma") };
var snapshot = Make(id, QcImportModule.Qc214, "QA-A", input);
var equivalent = Make(id, QcImportModule.Qc214, "QA-A", B("alpha"), B("beta"), B("gamma"));
Check(snapshot.Compare(equivalent) == QcImportMatch.Match, "same key, actor, module and ordered bytes match");
Check(snapshot.Hash == equivalent.Hash && snapshot.Hash.Length == 64, "stable versioned SHA-256");
Check(snapshot.Hash == "099B567EC0EDDC9FB03E64FF30237FEAD5BBF225D976DF714FC3A086B4BC5941", "V1 hash encoding fixed test vector");
Check(snapshot.Compare(Make(Guid.NewGuid(), QcImportModule.Qc214, "QA-A", B("alpha"), B("beta"), B("gamma"))) == QcImportMatch.DifferentRequest, "different request distinguished");
Check(snapshot.Compare(Make(id, QcImportModule.Qc215, "QA-A", B("alpha"), B("beta"), B("gamma"))) == QcImportMatch.Conflict, "same key other module rejected");
Check(snapshot.Compare(Make(id, QcImportModule.Qc214, "QA-B", B("alpha"), B("beta"), B("gamma"))) == QcImportMatch.Conflict, "same key other actor rejected");
Check(snapshot.Compare(Make(id, QcImportModule.Qc214, "qa-a", B("alpha"), B("beta"), B("gamma"))) == QcImportMatch.Conflict, "actor case preserved");
Check(snapshot.Compare(Make(id, QcImportModule.Qc214, "QA-A", B("alpha"), B("beta"), B("changed"))) == QcImportMatch.Conflict, "same key changed final row rejected");
Check(snapshot.Compare(Make(id, QcImportModule.Qc214, "QA-A", B("beta"), B("alpha"), B("gamma"))) == QcImportMatch.Conflict, "row order changes hash");
Check(snapshot.Compare(Make(id, QcImportModule.Qc214, "QA-A", B("alpha"), B("beta"))) == QcImportMatch.Conflict, "row count changes hash");
Check(Make(id, QcImportModule.Qc302, "QA-A", B("a"), B("bc")).Hash != Make(id, QcImportModule.Qc302, "QA-A", B("ab"), B("c")).Hash, "length prefixes separate concatenation boundaries");
Check(Make(id, QcImportModule.Qc302, "QA-A", B("a"), B("")).Hash != Make(id, QcImportModule.Qc302, "QA-A", B("a")).Hash, "empty row distinct from absent row");
input[0][0] = (byte)'X'; input[1] = B("replaced");
var returned = snapshot.RowCopy(2); returned[0] = (byte)'X';
Check(snapshot.Compare(equivalent) == QcImportMatch.Match && Encoding.UTF8.GetString(snapshot.RowCopy(0)) == "alpha" && Encoding.UTF8.GetString(snapshot.RowCopy(2)) == "gamma", "input and output bytes cannot mutate snapshot");
Throws<ArgumentException>(() => Make(Guid.Empty, QcImportModule.Qc214, "QA-A", B("x")), "empty request rejected");
Throws<ArgumentOutOfRangeException>(() => Make(id, (QcImportModule)999, "QA-A", B("x")), "unknown module rejected");
Throws<ArgumentException>(() => Make(id, QcImportModule.Qc214, "  ", B("x")), "blank actor rejected");
Throws<EncoderFallbackException>(() => Make(id, QcImportModule.Qc214, "\uD800", B("x")), "invalid actor encoding rejected");
Throws<ArgumentException>(() => Make(id, QcImportModule.Qc214, "QA-A"), "empty batch rejected");
Throws<ArgumentException>(() => QcImportSnapshot.Create(id, QcImportModule.Qc214, "QA-A", [null!]), "null row rejected");
var first = QcImportProgress.Start(snapshot);
Check(first.Count == 3 && first.StateAt(0) == QcImportRowState.NotAttempted && first.StateAt(2) == QcImportRowState.NotAttempted, "new batch is not attempted");
var second = first.RecordNext(QcImportRowState.Success);
Check(first.StateAt(0) == QcImportRowState.NotAttempted && second.StateAt(0) == QcImportRowState.Success, "transition preserves prior state");
var third = second.RecordNext(QcImportRowState.Rejected);
Check(third.StateAt(0) == QcImportRowState.Success && third.StateAt(1) == QcImportRowState.Rejected && third.StateAt(2) == QcImportRowState.NotAttempted, "confirmed rejection preserves later unattempted row");
var unknown = third.RecordNext(QcImportRowState.Unknown);
Check(unknown.StateAt(2) == QcImportRowState.Unknown, "unknown recorded");
Throws<InvalidOperationException>(() => unknown.RecordNext(QcImportRowState.Success), "unknown cannot be advanced");
var earlyUnknown = first.RecordNext(QcImportRowState.Unknown);
Check(earlyUnknown.StateAt(0) == QcImportRowState.Unknown && earlyUnknown.StateAt(1) == QcImportRowState.NotAttempted && earlyUnknown.StateAt(2) == QcImportRowState.NotAttempted, "early unknown stops subsequent rows");
Throws<InvalidOperationException>(() => earlyUnknown.RecordNext(QcImportRowState.Rejected), "unknown prevents all later results");
Throws<ArgumentException>(() => first.RecordNext(QcImportRowState.NotAttempted), "not attempted is not a result");
Throws<ArgumentException>(() => first.RecordNext((QcImportRowState)999), "unknown enum is not a result");
var complete = third.RecordNext(QcImportRowState.Success);
Throws<InvalidOperationException>(() => complete.RecordNext(QcImportRowState.Success), "completed batch cannot append");
foreach (var (module, maxRows, maxBytes) in new[]
{
    (QcImportModule.Qc214, 1000, 2 * 1024 * 1024),
    (QcImportModule.Qc215, 1000, 2 * 1024 * 1024),
    (QcImportModule.Qc302, 500, 5 * 1024 * 1024)
})
{
    var exactRows = Enumerable.Repeat(Array.Empty<byte>(), maxRows).ToArray();
    Check(QcImportSnapshot.Create(id, module, "QA-A", exactRows).Count == maxRows, $"{module}: exact row limit accepted");
    var seenRows = 0;
    IEnumerable<byte[]> TooMany()
    {
        for (var i = 0; i < maxRows + 2; i++) { seenRows++; yield return Array.Empty<byte>(); }
    }
    Throws<ArgumentException>(() => QcImportSnapshot.Create(id, module, "QA-A", TooMany()), $"{module}: one extra row rejected");
    Check(seenRows == maxRows + 1, $"{module}: enumeration stops at first extra row");
    Check(Make(id, module, "QA-A", new byte[maxBytes]).RowCopy(0).Length == maxBytes, $"{module}: exact byte limit accepted");
    Throws<ArgumentException>(() => Make(id, module, "QA-A", new byte[maxBytes + 1]), $"{module}: oversized first row rejected");
    var seenBytes = 0;
    IEnumerable<byte[]> TooLarge()
    {
        seenBytes++; yield return new byte[maxBytes];
        seenBytes++; yield return new byte[1];
        seenBytes++; yield return B("must not enumerate");
    }
    Throws<ArgumentException>(() => QcImportSnapshot.Create(id, module, "QA-A", TooLarge()), $"{module}: accumulated bytes over limit rejected");
    Check(seenBytes == 2, $"{module}: enumeration stops at first oversized total");
}
Console.WriteLine($"PASS {assertions} pure source-linked checks");
