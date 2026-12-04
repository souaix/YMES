using System.Buffers.Binary;
using System.Text;
using System.Text.Json;
using YMes.Api.Quality;

var id = Guid.Parse("bb7a3af8-3853-4bd1-9bbb-9527fc630ef0");
var module = QcImportModule.Qc214;
int count = 0;
void Check(bool condition, string label) { if (!condition) throw new Exception("FAIL " + label); count++; Console.WriteLine("PASS " + label); }
void Reject(byte[] bytes, string label)
{
    try { _ = QcImportRowDecoder.DecodeCanonical(QcImportSnapshot.Create(id, module, "QA-A", [bytes])); }
    catch (Exception ex) when (ex is ArgumentException or JsonException) { Check(true, label); return; }
    throw new Exception("FAIL " + label);
}
byte[] B(string text) => Encoding.UTF8.GetBytes(text);
byte[] Build(params (byte[] Name, byte Tag, byte[]? Value)[] fields)
{
    using var stream = new MemoryStream();
    void Int(int value) { Span<byte> b = stackalloc byte[4]; BinaryPrimitives.WriteInt32BigEndian(b, value); stream.Write(b); }
    void Field(byte[] b) { Int(b.Length); stream.Write(b); }
    Field(B("ROW-C14N-1")); Int(fields.Length);
    foreach (var field in fields) { Field(field.Name); stream.WriteByte(field.Tag); if (field.Value is not null) Field(field.Value); }
    return stream.ToArray();
}
var rawJson = B("{\"rows\":[{\"A\":null,\"B\":\"\",\"C\":1.0,\"D\":true,\"E\":false,\"名字\":\"e\\u0301\"},{\"A\":9007199254740993}]}" );
var snapshot = QcImportRowCanonicalizer.Snapshot(id, module, "QA-A", rawJson);
var decoded = QcImportRowDecoder.DecodeCanonical(snapshot);
Check(decoded.Rows.Count == 2 && decoded.Rows[0].Fields.Count == 6 && decoded.Rows[1].Fields.Count == 1, "complete ordered batch decoded");
Check(decoded.Rows[0].Fields[0].Value.Kind == QcImportScalarKind.Null && decoded.Rows[0].Fields[0].Value.Text is null, "null retained");
Check(decoded.Rows[0].Fields[1].Value.Kind == QcImportScalarKind.String && decoded.Rows[0].Fields[1].Value.Text == "", "empty string retained");
Check(decoded.Rows[0].Fields[2].Value.Kind == QcImportScalarKind.Number && decoded.Rows[0].Fields[2].Value.Text == "1.0", "number token retained");
Check(decoded.Rows[0].Fields[3].Value.Kind == QcImportScalarKind.True && decoded.Rows[0].Fields[4].Value.Kind == QcImportScalarKind.False, "boolean types retained");
Check(decoded.Rows[1].Fields[0].Value.Text == "9007199254740993", "large integer token retained");
Check(decoded.Rows[0].Fields[^1].Value.Text == "e\u0301", "Unicode normalization not applied");
try { ((IList<QcImportDecodedRow>)decoded.Rows)[0] = decoded.Rows[1]; throw new Exception("FAIL mutable rows"); }
catch (NotSupportedException) { Check(true, "decoded rows are read-only"); }
try { ((IList<QcImportField>)decoded.Rows[0].Fields)[0] = decoded.Rows[0].Fields[1]; throw new Exception("FAIL mutable fields"); }
catch (NotSupportedException) { Check(true, "decoded fields are read-only"); }
var valid = snapshot.RowCopy(0);
var allTruncated = true;
for (var length = 0; length < valid.Length; length++)
{
    try { _ = QcImportRowDecoder.DecodeCanonical(QcImportSnapshot.Create(id, module, "QA-A", [valid[..length]])); allTruncated = false; break; }
    catch (Exception ex) when (ex is ArgumentException or JsonException) { }
}
Check(allTruncated, "every byte truncation rejected");
Reject([..valid, 0], "trailing byte rejected");
var badProfile = (byte[])valid.Clone(); badProfile[4] ^= 1; Reject(badProfile, "bad profile rejected");
var hugeLength = (byte[])valid.Clone(); hugeLength[0] = 0x7F; Reject(hugeLength, "oversized profile length rejected");
var negativeLength = (byte[])valid.Clone(); negativeLength[0] = 0xFF; Reject(negativeLength, "negative profile length rejected");
Reject(Build((B("A"), 99, null)), "unknown tag rejected");
Reject(Build((B("B"), 0, null), (B("A"), 0, null)), "unsorted fields rejected");
Reject(Build((B("A"), 0, null), (B("A"), 0, null)), "duplicate field rejected");
Reject(Build((B(" A "), 0, null), (B("a"), 0, null)), "trim/case alias rejected");
Reject(Build((new byte[] { 0xFF }, 0, null)), "invalid UTF-8 name rejected");
Reject(Build((B("A"), 1, new byte[] { 0xFF })), "invalid UTF-8 string rejected");
foreach (var number in new[] { "", "01", "1 ", " 1", "1x", "NaN", "+1", "-", "1e" })
    Reject(Build((B("A"), 2, B(number))), "invalid numeric token rejected: " + number);
Check(QcImportRowDecoder.DecodeCanonical(QcImportSnapshot.Create(id, module, "QA-A", [Build((B("A"), 2, B("-0.00e+100")))])).Rows[0].Fields[0].Value.Text == "-0.00e+100", "valid numeric lexeme unchanged");
Console.WriteLine($"PASS {count} pure source-linked decoder checks");
