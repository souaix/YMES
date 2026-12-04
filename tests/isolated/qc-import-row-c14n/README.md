# QC import ROW-C14N-1 candidate

Run from the repository root:

```powershell
dotnet restore tests/isolated/qc-import-row-c14n/QcImportRowC14n.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/qc-import-row-c14n/QcImportRowC14n.csproj --no-restore
```

This source-links a pure, unregistered candidate with `QcImportContract.cs`; it
does not call an endpoint, connect to a database, implement authorization or
persist a batch. It accepts one UTF-8 JSON root with only `rows`, each row an
object of scalar values. The decoded, untrimmed field names sort by UTF-8 bytes;
duplicate or trim/case aliases are rejected using the same .NET comparison used
by existing repository validation. Field names and strings are strictly encoded
without Unicode normalization. JSON numbers are kept as their original ASCII
tokens, never floating-point parsed; `1`, `1.0`, `1e0` and `-0` stay distinct.
Unpaired escaped surrogates and invalid UTF-8 are rejected.

Each row has a length-prefixed UTF-8 profile marker `ROW-C14N-1`, a big-endian
field count, and sorted fields: length-prefixed UTF-8 name, then a one-byte tag
(`0` null, `1` string, `2` number, `3` true, `4` false), with a length-prefixed
value for strings/numbers. The ordered encoded rows feed the existing V1 outer
hash. A fixed independently computed test vector captures both levels. Missing
keys, null, empty string, and different numeric spellings remain distinct.

The bounded complete JSON input is frozen before parsing; row count, 128-field
limit, field-name length and encoded bytes are bounded. Encoded bytes and JSON
body have independent limits. The current API must also limit the body before
buffering it; this method receives already-buffered bytes. It does not check
business field allowlists, apply legacy normalization, guarantee actor/scope,
or guarantee that a future executor consumes exactly the hashed inputs. Those
contracts and a durable pre-write manifest/transactional receipts remain to be
designed and tested with isolated PostgreSQL. In particular, JavaScript numbers
may already have lost precision before serialization; the server cannot restore
the original input. This candidate does not unblock production import.
