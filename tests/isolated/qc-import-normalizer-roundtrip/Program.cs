using System.Reflection;
using System.Text;
using System.Text.Json;
using YMes.Api.Quality;

int assertions = 0;
void Check(bool ok, string name) { if (!ok) throw new Exception("FAIL " + name); assertions++; Console.WriteLine("PASS " + name); }
var id = Guid.Parse("332b34cb-51fa-49f5-a1c5-2f73ecb0b040");
Dictionary<string, JsonElement> ReadObject(string json)
{
    using var doc = JsonDocument.Parse(json);
    return doc.RootElement.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.Clone(), StringComparer.Ordinal);
}
// Test-only adapter, not a production implementation.
Dictionary<string, JsonElement> Adapt(QcImportDecodedRow row)
{
    using var stream = new MemoryStream();
    using (var writer = new Utf8JsonWriter(stream))
    {
        writer.WriteStartObject();
        foreach (var field in row.Fields)
        {
            writer.WritePropertyName(field.Name);
            switch (field.Value.Kind)
            {
                case QcImportScalarKind.Null: writer.WriteNullValue(); break;
                case QcImportScalarKind.String: writer.WriteStringValue(field.Value.Text); break;
                case QcImportScalarKind.Number: writer.WriteRawValue(field.Value.Text!, skipInputValidation: false); break;
                case QcImportScalarKind.True: writer.WriteBooleanValue(true); break;
                case QcImportScalarKind.False: writer.WriteBooleanValue(false); break;
                default: throw new Exception("Invalid kind");
            }
        }
        writer.WriteEndObject();
    }
    return ReadObject(Encoding.UTF8.GetString(stream.ToArray()));
}
Dictionary<string, string> Normalize(Type type, Dictionary<string, JsonElement> row)
{
    var method = type.GetMethod("NormalizeRequestRow", BindingFlags.NonPublic | BindingFlags.Static) ?? throw new Exception("Normalizer missing");
    return (Dictionary<string, string>)method.Invoke(null, [row])!;
}
var json = "{\"QCItemNo\":\"  QA-a  \",\"LotIsVaild\":true,\"LimitLotNum\":1e0,\"Description\":null,\"Creator\":\"fake\"}";
foreach (var (module, type) in new[] { (QcImportModule.Qc214, typeof(Qc214Repository)), (QcImportModule.Qc215, typeof(Qc215Repository)), (QcImportModule.Qc302, typeof(Qc302Repository)) })
{
    var raw = ReadObject(json);
    var snapshot = QcImportRowCanonicalizer.Snapshot(id, module, "QA-A", Encoding.UTF8.GetBytes("{\"rows\":[" + json + "]}"));
    var adapted = Adapt(QcImportRowDecoder.DecodeCanonical(snapshot).Rows[0]);
    Check(adapted["LimitLotNum"].GetRawText() == "1e0" && adapted["Description"].ValueKind == JsonValueKind.Null, $"{module}: adapter retains number token and null");
    var direct = Normalize(type, raw);
    var roundtrip = Normalize(type, adapted);
    Check(direct.Count == roundtrip.Count && direct.All(kv => roundtrip.TryGetValue(kv.Key, out var value) && kv.Value == value), $"{module}: actual normalizer matches original versus roundtrip");
    Check(roundtrip["QCItemNo"] == "QA-a" && roundtrip["Description"] == "" && roundtrip.ContainsKey("Creator") == (module == QcImportModule.Qc302), $"{module}: original trim/null/creator normalization rules preserved");
    Check(roundtrip["LotIsVaild"] == (module == QcImportModule.Qc302 ? "true" : "1"), $"{module}: module-specific boolean semantics retained");
}
Console.WriteLine($"PASS {assertions} source-linked real normalizer checks; no DB");
