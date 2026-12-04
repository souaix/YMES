# RT501 ProductVersion case-sensitive deduplication

Run `powershell -NoProfile -File tests/isolated/rt501-product-version-http/run.ps1`
from the repository root. The runner pins the real controller, repository, and
model hashes, preserves the repository's real input parsing and validation, and
replaces the database block with in-memory synthetic results. MVC binds requests
on an ephemeral loopback port with synthetic authentication. The constructor's
Npgsql data source is a sentinel and is never opened; no DB, production API or
credentials are used.

Before the candidate, `A|a` failed because only `A` reached the fake query. The
candidate preserves both and still removes exact duplicates; LotNo's existing
case-insensitive deduplication and uppercase conversion remain unchanged. The
checks also cover input order, whitespace/empty fragments, bounds and anonymous
denial. A real PostgreSQL comparison, collation behavior, and actual production
data are not tested. Other RT501 key normalization and cross-table join risks
remain outside this targeted fix. The historical source-link failure run produced
a Windows test-process file lock on rebuild; the test harness now reports errors
without an unhandled exception, and a subsequent clean run succeeded.
