using System.Buffers;
using System.Buffers.Binary;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;

namespace YMes.Api.Quality;

// Unregistered pure candidate. Verification is not a durable receipt or DB lock.
internal enum QcImportScalarKind : byte { Null, String, Number, True, False }
internal sealed record QcImportScalar(QcImportScalarKind Kind, string? Text);
internal sealed record QcImportField(string Name, QcImportScalar Value);
internal sealed class QcImportDecodedRow
{
    private readonly ReadOnlyCollection<QcImportField> fields;
    internal QcImportDecodedRow(IEnumerable<QcImportField> values) => fields = Array.AsReadOnly(values.ToArray());
    internal IReadOnlyList<QcImportField> Fields => fields;
}
internal sealed class QcImportDecodedBatch
{
    private readonly ReadOnlyCollection<QcImportDecodedRow> rows;
    internal QcImportDecodedBatch(IEnumerable<QcImportDecodedRow> values) => rows = Array.AsReadOnly(values.ToArray());
    internal IReadOnlyList<QcImportDecodedRow> Rows => rows;
}

internal static class QcImportRowDecoder
{
    private static readonly UTF8Encoding Utf8 = new(false, true);
    private static readonly byte[] Profile = Encoding.ASCII.GetBytes(QcImportRowCanonicalizer.Profile);

    // Checks internal canonical consistency only, not a trusted persisted hash.
    internal static QcImportDecodedBatch DecodeCanonical(QcImportSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var rows = new List<QcImportDecodedRow>();
        var rebuilt = new List<byte[]>();
        for (var index = 0; index < snapshot.Count; index++)
        {
            var source = snapshot.RowCopy(index);
            var decoded = DecodeOne(source);
            var encoded = EncodeAgain(decoded);
            if (!source.AsSpan().SequenceEqual(encoded)) throw new ArgumentException("Noncanonical row");
            rows.Add(decoded);
            rebuilt.Add(encoded);
        }
        var verified = QcImportSnapshot.Create(snapshot.RequestId, snapshot.Module, snapshot.Actor, rebuilt);
        if (snapshot.Compare(verified) != QcImportMatch.Match) throw new ArgumentException("Manifest mismatch");
        return new QcImportDecodedBatch(rows);
    }

    private static QcImportDecodedRow DecodeOne(ReadOnlySpan<byte> bytes)
    {
        var cursor = new Cursor(bytes);
        if (!cursor.Field().SequenceEqual(Profile)) throw new ArgumentException("Unknown row profile");
        var count = cursor.Int32();
        if (count is < 0 or > 128) throw new ArgumentException("Invalid field count");
        var fields = new List<QcImportField>(count);
        var aliases = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        byte[]? previous = null;
        for (var i = 0; i < count; i++)
        {
            var nameBytes = cursor.Field();
            if (previous is not null && previous.AsSpan().SequenceCompareTo(nameBytes) >= 0)
                throw new ArgumentException("Field names are not strictly ordered");
            var name = Utf8.GetString(nameBytes);
            var trimmed = name.Trim();
            if (trimmed.Length is 0 or > 128 || !aliases.Add(trimmed)) throw new ArgumentException("Invalid or ambiguous name");
            previous = nameBytes.ToArray();
            var kind = (QcImportScalarKind)cursor.Byte();
            string? text = null;
            switch (kind)
            {
                case QcImportScalarKind.Null:
                case QcImportScalarKind.True:
                case QcImportScalarKind.False: break;
                case QcImportScalarKind.String: text = Utf8.GetString(cursor.Field()); break;
                case QcImportScalarKind.Number:
                    var number = cursor.Field();
                    if (number.IsEmpty || (number[0] != (byte)'-' && (number[0] < (byte)'0' || number[0] > (byte)'9')))
                        throw new ArgumentException("Invalid number");
                    var reader = new Utf8JsonReader(number, isFinalBlock: true, state: default);
                    if (!reader.Read() || reader.TokenType != JsonTokenType.Number || reader.BytesConsumed != number.Length || reader.Read())
                        throw new ArgumentException("Invalid number token");
                    text = Encoding.ASCII.GetString(number);
                    break;
                default: throw new ArgumentException("Invalid value tag");
            }
            fields.Add(new QcImportField(name, new QcImportScalar(kind, text)));
        }
        if (!cursor.End) throw new ArgumentException("Trailing row bytes");
        return new(fields);
    }

    private static byte[] EncodeAgain(QcImportDecodedRow row)
    {
        var output = new ArrayBufferWriter<byte>();
        void Write(ReadOnlySpan<byte> bytes) { bytes.CopyTo(output.GetSpan(bytes.Length)); output.Advance(bytes.Length); }
        void Int(int value) { Span<byte> data = stackalloc byte[4]; BinaryPrimitives.WriteInt32BigEndian(data, value); Write(data); }
        void Field(ReadOnlySpan<byte> data) { Int(data.Length); Write(data); }
        Field(Profile); Int(row.Fields.Count);
        foreach (var field in row.Fields)
        {
            Field(Utf8.GetBytes(field.Name));
            Write([(byte)field.Value.Kind]);
            if (field.Value.Kind is QcImportScalarKind.String or QcImportScalarKind.Number)
                Field(Utf8.GetBytes(field.Value.Text!));
        }
        return output.WrittenSpan.ToArray();
    }

    private ref struct Cursor
    {
        private readonly ReadOnlySpan<byte> bytes;
        private int position;
        internal Cursor(ReadOnlySpan<byte> value) { bytes = value; position = 0; }
        internal bool End => position == bytes.Length;
        internal byte Byte()
        {
            if (position >= bytes.Length) throw new ArgumentException("Truncated row");
            return bytes[position++];
        }
        internal int Int32()
        {
            if (bytes.Length - position < 4) throw new ArgumentException("Truncated length");
            var value = BinaryPrimitives.ReadInt32BigEndian(bytes[position..]); position += 4;
            return value;
        }
        internal ReadOnlySpan<byte> Field()
        {
            var length = Int32();
            if (length < 0 || length > bytes.Length - position) throw new ArgumentException("Invalid length");
            var result = bytes.Slice(position, length); position += length; return result;
        }
    }
}
