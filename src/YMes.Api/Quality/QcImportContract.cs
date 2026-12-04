using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace YMes.Api.Quality;

// Pure candidate only. This class neither persists receipts nor authorizes callers.
internal enum QcImportModule { Qc214, Qc215, Qc302 }
internal enum QcImportMatch { DifferentRequest, Match, Conflict }
internal enum QcImportRowState { NotAttempted, Success, Rejected, Unknown }

internal sealed class QcImportSnapshot
{
    internal const string HashVersion = "YMES-QC-IMPORT-RAW-ROWS-V1";
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    private readonly byte[][] rows;

    private QcImportSnapshot(Guid requestId, QcImportModule module, string actor, byte[][] rows)
    {
        RequestId = requestId;
        Module = module;
        Actor = actor;
        this.rows = rows;
        Hash = ComputeHash(module, actor, rows);
    }

    internal Guid RequestId { get; }
    internal QcImportModule Module { get; }
    internal string Actor { get; }
    internal string Hash { get; }
    internal int Count => rows.Length;
    // Callers never receive the private byte arrays.
    internal byte[] RowCopy(int index) => (byte[])rows[index].Clone();

    internal static QcImportSnapshot Create(Guid requestId, QcImportModule module, string actor, IEnumerable<byte[]> rows)
    {
        if (requestId == Guid.Empty) throw new ArgumentException("Request ID is required", nameof(requestId));
        if (!Enum.IsDefined(module)) throw new ArgumentOutOfRangeException(nameof(module));
        if (string.IsNullOrWhiteSpace(actor)) throw new ArgumentException("Actor is required", nameof(actor));
        ArgumentNullException.ThrowIfNull(rows);
        // Reject invalid UTF-16 rather than replacing characters in the hash input.
        _ = StrictUtf8.GetBytes(actor);
        // These independently bound the supplied row bytes; they do not replace
        // an HTTP body limit, which also includes the surrounding representation.
        var (maxRows, maxRowBytes) = module switch
        {
            QcImportModule.Qc214 or QcImportModule.Qc215 => (1000, 2L * 1024 * 1024),
            QcImportModule.Qc302 => (500, 5L * 1024 * 1024),
            _ => throw new ArgumentOutOfRangeException(nameof(module))
        };
        var frozen = new List<byte[]>();
        long totalBytes = 0;
        foreach (var row in rows)
        {
            if (frozen.Count >= maxRows) throw new ArgumentException("Too many rows", nameof(rows));
            if (row is null) throw new ArgumentException("Null row", nameof(rows));
            if (row.LongLength > maxRowBytes - totalBytes) throw new ArgumentException("Row bytes exceed batch limit", nameof(rows));
            totalBytes += row.LongLength;
            frozen.Add((byte[])row.Clone());
        }
        if (frozen.Count == 0) throw new ArgumentException("At least one row is required", nameof(rows));
        return new(requestId, module, actor, frozen.ToArray());
    }

    internal QcImportMatch Compare(QcImportSnapshot other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (RequestId != other.RequestId) return QcImportMatch.DifferentRequest;
        return Module == other.Module && StringComparer.Ordinal.Equals(Actor, other.Actor)
               && StringComparer.Ordinal.Equals(Hash, other.Hash)
            ? QcImportMatch.Match : QcImportMatch.Conflict;
    }

    private static string ComputeHash(QcImportModule module, string actor, byte[][] rows)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Append(hash, StrictUtf8.GetBytes(HashVersion));
        Append(hash, StrictUtf8.GetBytes(module.ToString()));
        Append(hash, StrictUtf8.GetBytes(actor));
        Span<byte> count = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(count, rows.Length);
        hash.AppendData(count);
        foreach (var row in rows) Append(hash, row);
        return Convert.ToHexString(hash.GetHashAndReset());
    }

    private static void Append(IncrementalHash hash, byte[] value)
    {
        Span<byte> length = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(length, value.Length);
        hash.AppendData(length);
        hash.AppendData(value);
    }
}

// Immutable transitions describe only the current process. An adapter must prove
// each result against its transaction and durable receipt before calling RecordNext.
internal sealed class QcImportProgress
{
    private readonly QcImportRowState[] states;
    private QcImportProgress(QcImportRowState[] states) => this.states = states;
    internal static QcImportProgress Start(QcImportSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return new(new QcImportRowState[snapshot.Count]);
    }
    internal int Count => states.Length;
    internal QcImportRowState StateAt(int index) => states[index];
    internal QcImportProgress RecordNext(QcImportRowState result)
    {
        if (result is not (QcImportRowState.Success or QcImportRowState.Rejected or QcImportRowState.Unknown))
            throw new ArgumentException("A row result is required", nameof(result));
        if (Array.IndexOf(states, QcImportRowState.Unknown) >= 0)
            throw new InvalidOperationException("Unknown outcome requires reconciliation");
        var index = Array.IndexOf(states, QcImportRowState.NotAttempted);
        if (index < 0) throw new InvalidOperationException("All rows already recorded");
        var next = (QcImportRowState[])states.Clone();
        next[index] = result;
        return new(next);
    }
}
