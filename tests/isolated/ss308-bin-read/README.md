# SS308 Bin read: isolated candidate

This is an unregistered read candidate with a PostgreSQL source adapter. The original handler tests use fake `IBinPermission`, `IBinSource`, actor and rows without opening a database; a separate test uses a disposable local PostgreSQL cluster. There is no production connection, credential or route. The fake gate is not production authentication, entitlement or data scope. No dynamic Bin columns, production schema writes, grants or delete operations are attempted.

The source Form displays BinNo, BinOrder and creation/revision audit fields sorted by BinOrder. The candidate fixes all seven source columns, including nullable DataStamp, from `"YMES".tblsysbin`. The candidate uses parameterized, case-insensitive literal substring search (`position(upper(@search) in upper(binno))`), maximum 10 UTF-16 code units, rejecting NUL and malformed surrogate sequences. This input bound is not equivalent to the source BinNo 10-byte column limit. It does not treat `%`, `_` or backslash as patterns. The original Core's exact search/case behavior must still be confirmed; this is a candidate choice. It orders by `binorder ASC NULLS LAST, binno COLLATE "C"`, where null placement and the primary-key tie break make paging deterministic but have not been proven equivalent to WinForms. Page 1–100000, size 1–100, command timeout 5 seconds. Rows may change between pages. PostgreSQL numeric NaN, broader numeric conversion and production date/timezone behavior still require verification.

Access must use server-authenticated identity and a confirmed `BIN BASIS` function/data-scope policy before reads. Anonymous, denied, ACL failure and data-source error are modeled as 401/403/503/503; the ACL here is a fake, so this does not implement actual authentication. Company UR104 privilege table evidence is incomplete; menu visibility or `ymes_app` SELECT is not sufficient authorization. Candidate remains unregistered until identity, Function ACL, data scope, revoked sessions and source query behavior are verified.

The original 27 synthetic checks exercise fail-closed authorization, malformed input, paging and limits, nulls, BinOrder/tie/null ordering, ASCII case, literal wildcard characters, SQL-like input, Unicode surrogate validation, typed Npgsql parameters, timeout, sanitized source failure and cancellation. Their fake `OrdinalIgnoreCase` and ordinal sorting are only tested on ASCII; these checks do not establish PG or Oracle Unicode collation semantics and do not execute SQL.

On 2026-12-02 a separate disposable PostgreSQL 14.25 cluster on `127.0.0.1:15536` executed candidate SHA-256 `12af24853c2b1c3e169510132aa347cbceec98abc8227edcfb401139bd065e04` through the actual `BinCommand` and Npgsql against synthetic rows. Thirteen checks passed for literal `%`, `_`, backslash and SQL-shaped input; ASCII case folding; accented, Chinese and emoji exact substring searches; C tie ordering, NULL last and pagination; and nullable, decimal and `timestamp(0)` mapping. That test executed commands directly, not an adapter. On 2026-12-03 the new `PostgresBinSource` passed 16 tests on a separate disposable PG14 instance, including DataStamp NaN fail-closed; details and cleanup are in `../ss308-bin-read-pg/README.md`. C-locale results do not establish Oracle or production collation parity. Real HTTP, authentication, Function ACL/data scope, current production grants, cross-request snapshots, concurrency, timeout, other numeric NaN columns and backup restore remain unverified.

From repo root with cached Npgsql 9.0.3:

```powershell
New-Item -ItemType Directory -Force tests/isolated/ss308-bin-read/empty-feed | Out-Null
dotnet restore tests/isolated/ss308-bin-read/Ss308BinRead.csproj --source tests/isolated/ss308-bin-read/empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/ss308-bin-read/Ss308BinRead.csproj
```

Before formal integration, complete remaining PostgreSQL cases including cancellation during execution and exceptional numeric values, and independently verify real HTTP authorization and database least privilege. No formal route or write access is supplied by this candidate.
