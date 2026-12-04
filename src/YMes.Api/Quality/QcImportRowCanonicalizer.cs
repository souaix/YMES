using System.Buffers;
using System.Buffers.Binary;
using System.Text;
using System.Text.Json;

namespace YMes.Api.Quality;

// Isolated contract candidate: not registered as an endpoint or used for writes.
internal static class QcImportRowCanonicalizer
{
    internal const string Profile = "ROW-C14N-1";
    private static readonly UTF8Encoding Utf8 = new(false, true);

    internal static QcImportSnapshot Snapshot(Guid id, QcImportModule module, string actor, ReadOnlyMemory<byte> json)
    {
        var (maxRows, maxBytes) = module switch
        {
            QcImportModule.Qc214 or QcImportModule.Qc215 => (1000, 2 * 1024 * 1024),
            QcImportModule.Qc302 => (500, 5 * 1024 * 1024),
            _ => throw new ArgumentOutOfRangeException(nameof(module))
        };
        if (json.Length > maxBytes) throw new ArgumentException("JSON body exceeds limit", nameof(json));
        // Freeze the bounded input so the parser and validator see the same bytes.
        var frozen = json.ToArray();
        _ = Utf8.GetCharCount(frozen);
        using var document = JsonDocument.Parse(frozen, new JsonDocumentOptions { MaxDepth = 8 });
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object) throw new ArgumentException("Object required");
        JsonElement rows = default;
        var seenRows = false;
        foreach (var property in root.EnumerateObject())
        {
            if (!StringComparer.Ordinal.Equals(property.Name, "rows") || seenRows)
                throw new ArgumentException("Only one rows property is accepted");
            seenRows = true;
            rows = property.Value;
        }
        if (!seenRows || rows.ValueKind != JsonValueKind.Array) throw new ArgumentException("Rows array required");
        var encoded = new List<byte[]>();
        var total = 0;
        foreach (var row in rows.EnumerateArray())
        {
            if (encoded.Count >= maxRows) throw new ArgumentException("Too many rows");
            if (row.ValueKind != JsonValueKind.Object) throw new ArgumentException("Each row must be an object");
            var bytes = EncodeRow(row, maxBytes - total);
            total += bytes.Length;
            encoded.Add(bytes);
        }
        return QcImportSnapshot.Create(id, module, actor, encoded);
    }

    private static byte[] EncodeRow(JsonElement row, int limit)
    {
        var fields = new List<(byte[] Name, JsonElement Value)>();
        var aliases = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var property in row.EnumerateObject())
        {
            if (fields.Count >= 128) throw new ArgumentException("Too many fields");
            var rawName = property.Name;
            var trimmed = rawName.Trim();
            if (trimmed.Length == 0 || trimmed.Length > 128) throw new ArgumentException("Invalid field name");
            if (!aliases.Add(trimmed)) throw new ArgumentException("Duplicate or ambiguous field name");
            fields.Add((Utf8.GetBytes(rawName), property.Value));
        }
        fields.Sort((left, right) => left.Name.AsSpan().SequenceCompareTo(right.Name));
        var writer = new ArrayBufferWriter<byte>();
        void Append(ReadOnlySpan<byte> bytes)
        {
            if (bytes.Length > limit - writer.WrittenCount) throw new ArgumentException("Encoded row bytes exceed limit");
            bytes.CopyTo(writer.GetSpan(bytes.Length));
            writer.Advance(bytes.Length);
        }
        void Number(int value)
        {
            Span<byte> result = stackalloc byte[4];
            BinaryPrimitives.WriteInt32BigEndian(result, value);
            Append(result);
        }
        void Field(ReadOnlySpan<byte> bytes) { Number(bytes.Length); Append(bytes); }
        Field(Utf8.GetBytes(Profile));
        Number(fields.Count);
        foreach (var field in fields)
        {
            Field(field.Name);
            switch (field.Value.ValueKind)
            {
                case JsonValueKind.Null: Append([0]); break;
                case JsonValueKind.String:
                    Append([1]);
                    var value = field.Value.GetString()!;
                    var byteCount = Utf8.GetByteCount(value);
                    if (byteCount > limit - writer.WrittenCount - 4) throw new ArgumentException("Encoded string exceeds limit");
                    Field(Utf8.GetBytes(value));
                    break;
                case JsonValueKind.Number: Append([2]); Field(Encoding.ASCII.GetBytes(field.Value.GetRawText())); break;
                case JsonValueKind.True: Append([3]); break;
                case JsonValueKind.False: Append([4]); break;
                default: throw new ArgumentException("Only scalar values are accepted");
            }
        }
        return writer.WrittenSpan.ToArray();
    }
}
