# ES107 update JSON version guard

From the repository root, run:

```powershell
powershell -NoProfile -File tests/isolated/es107-update-version-http/run.ps1
```

The script source-links the real controller and extracts the unchanged repository update record into the test obj directory. A loopback ASP.NET MVC host uses synthetic authentication and a memory-only repository spy. Before the change, 6 of 20 checks failed: absent, duplicate or spoofed counter values could reach the repository. The revised candidate passes 23 checks, covering absent/null/invalid/overflow, duplicate and escaped or case-variant names, attempted counter spoofing, explicit 0/1/-1 and numeric strings, anonymous PUT, GET, independent POST create and batch-delete, disabled approval, public record construction, deconstruction, equality, with and string representation, and the HTTP body's ignored counter serialization.

Sending -1 to the spy does not mean the real repository accepts it. No database, production API or real login is used. The test does not prove DB transaction, SQL collation, NULL versus 0, concurrency or outcome after response loss. Source and target were not deployed. Existing duplicate count is only an HTTP deserialization guard; it is not a durable version or idempotency token.
