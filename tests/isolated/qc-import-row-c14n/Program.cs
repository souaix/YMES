using System.Text;
using System.Text.Json;
using YMes.Api.Quality;

var id = Guid.Parse("a5465992-e7e5-4f9c-9e4d-5bf2b8048365");
var actor = "QA-A";
var module = QcImportModule.Qc214;
int count = 0;
void Check(bool condition, string name) { if (!condition) throw new Exception("FAIL " + name); count++; Console.WriteLine("PASS " + name); }
void Reject(string json, string name)
{
    try { _ = QcImportRowCanonicalizer.Snapshot(id, module, actor, Encoding.UTF8.GetBytes(json)); }
    catch (Exception ex) when (ex is ArgumentException or JsonException or InvalidOperationException) { Check(true, name); return; }
    throw new Exception("FAIL " + name);
}
QcImportSnapshot Parse(string json) => QcImportRowCanonicalizer.Snapshot(id, module, actor, Encoding.UTF8.GetBytes(json));
bool Equal(string a, string b) => Parse(a).Compare(Parse(b)) == QcImportMatch.Match;
bool Different(string a, string b) => Parse(a).Compare(Parse(b)) == QcImportMatch.Conflict;
Check(Equal("{\"rows\":[{\"A\":\"a\",\"B\":1}]}", "{ \"rows\": [ { \"B\":1, \"\\u0041\":\"\\u0061\" } ] }"), "property order and JSON escapes canonicalize");
Check(Parse("{\"rows\":[{\"A\":\"a\",\"B\":1}]}").Hash == "2AD8FFEA1B7EE785B8581D67FB80BF05DB952EA5B4611B5F74D836112E985707", "fixed independent profile/hash test vector");
Check(Different("{\"rows\":[{\"A\":1},{\"A\":2}]}", "{\"rows\":[{\"A\":2},{\"A\":1}]}"), "row order preserved");
Check(Different("{\"rows\":[{}]}", "{\"rows\":[{\"A\":null}]}"), "missing differs from null");
Check(Different("{\"rows\":[{\"A\":null}]}", "{\"rows\":[{\"A\":\"\"}]}"), "null differs from empty string");
Check(Different("{\"rows\":[{\"A\":\"\"}]}", "{\"rows\":[{\"A\":\" \"}]}"), "whitespace string preserved");
Check(Different("{\"rows\":[{\"A\":1}]}", "{\"rows\":[{\"A\":1.0}]}"), "numeric token precision preserved");
Check(Different("{\"rows\":[{\"A\":1}]}", "{\"rows\":[{\"A\":1e0}]}"), "numeric exponent token preserved");
Check(Different("{\"rows\":[{\"A\":-0}]}", "{\"rows\":[{\"A\":0}]}"), "negative zero preserved");
Check(Different("{\"rows\":[{\"A\":9007199254740993}]}", "{\"rows\":[{\"A\":9007199254740992}]}"), "large integer preserved without floating point");
Check(Different("{\"rows\":[{\"A\":true}]}", "{\"rows\":[{\"A\":\"true\"}]}"), "boolean differs from string");
Check(Different("{\"rows\":[{\"A\":\"é\"}]}", "{\"rows\":[{\"A\":\"e\u0301\"}]}"), "Unicode composition preserved");
Check(Equal("{\"rows\":[{\"A\":\"😀\"}]}", "{\"rows\":[{\"A\":\"\\ud83d\\ude00\"}]}"), "valid supplementary scalar matches escapes");
Reject("{\"rows\":[{\"A\":1,\"A\":2}]}", "duplicate key rejected");
Reject("{\"rows\":[{\"A\":1,\"\\u0041\":2}]}", "escaped duplicate rejected");
Reject("{\"rows\":[{\"A\":1,\" a \":2}]}", "trim/case alias rejected");
Reject("{\"rows\":[{\" \":1}]}", "blank field rejected");
Reject("{\"rows\":[{\"A\":{}}]}", "nested object rejected");
Reject("{\"rows\":[{\"A\":[]}]}", "nested array rejected");
Reject("{\"rows\":[null]}", "null row rejected");
Reject("{\"rows\":[]}", "empty batch rejected");
Reject("{\"rows\":[{}],\"rows\":[{}]}", "duplicate root rejected");
Reject("{\"rows\":[{}],\"other\":0}", "unknown root property rejected");
Reject("{\"rows\":[{\"A\":\"\\ud800\"}]}", "unpaired escaped surrogate rejected");
Reject("{\"rows\":[{\"\\ud800\":1}]}", "unpaired escaped surrogate in field name rejected");
try { _ = QcImportRowCanonicalizer.Snapshot(id, module, actor, new byte[] { 0x7B, 0xFF, 0x7D }); throw new Exception("FAIL invalid UTF-8"); }
catch (DecoderFallbackException) { Check(true, "invalid UTF-8 rejected"); }
var rowLimit = "{\"rows\":[" + string.Join(",", Enumerable.Repeat("{}", 1001)) + "]}";
Reject(rowLimit, "row count limit enforced");
var tooManyFields = "{\"rows\":[{" + string.Join(",", Enumerable.Range(0, 129).Select(i => $"\"F{i}\":0")) + "}]}";
Reject(tooManyFields, "field count limit enforced");
Reject("{\"rows\":[{\"" + new string('K', 129) + "\":0}]}", "field length limit enforced");
Reject("{\"rows\":[{\"A\":\"" + new string('x', 2 * 1024 * 1024) + "\"}]}", "body size limit enforced before parse");
Check(QcImportRowCanonicalizer.Snapshot(id, QcImportModule.Qc215, actor, Encoding.UTF8.GetBytes("{\"rows\":[" + string.Join(",", Enumerable.Repeat("{}", 1000)) + "]}")).Count == 1000, "QC215 exact row limit accepted");
Check(QcImportRowCanonicalizer.Snapshot(id, QcImportModule.Qc302, actor, Encoding.UTF8.GetBytes("{\"rows\":[" + string.Join(",", Enumerable.Repeat("{}", 500)) + "]}")).Count == 500, "QC302 exact row limit accepted");
try { _ = QcImportRowCanonicalizer.Snapshot(id, QcImportModule.Qc302, actor, Encoding.UTF8.GetBytes("{\"rows\":[" + string.Join(",", Enumerable.Repeat("{}", 501)) + "]}")); throw new Exception("FAIL QC302 row limit"); }
catch (ArgumentException) { Check(true, "QC302 one extra row rejected"); }
var validBodyPrefix = "{\"rows\":[{\"A\":\"";
var validBodySuffix = "\"}]}";
var exactBody = validBodyPrefix + new string('x', 2 * 1024 * 1024 - validBodyPrefix.Length - validBodySuffix.Length) + validBodySuffix;
Reject(exactBody, "canonical encoded bytes have an independent limit");
Console.WriteLine($"PASS {count} pure source-linked canonicalization checks");
