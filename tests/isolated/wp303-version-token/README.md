# WP303 version-token isolated regression

This console project compiles the repository's local `src/YMes.Api/Wip/Wp303VersionTokens.cs` via a source link, with a test-only `Wp303EquipmentConsumeStatusRuleException` stub. It does not register an API, connect to a database, use credentials, or change production data. The source link does not independently byte-bind the compiled DLL to a source hash.

On 2026-12-03, 21 synthetic assertions passed: real ephemeral ASP.NET Data Protection token round-trip, exact key case/space/Unicode mismatch, missing/oversize/tampered token, separate token-instance purpose isolation within the same process, valid maximum and invalid xid, and timestamp/JSON edges. A passthrough fake protector is used only to exercise malformed payload and clock edge logic; it does not verify authentication or signature security. The on-disk version-token source SHA-256 was `e300631bd282f3856ec6632c8a7d04f605304a651bc3322c22f5a56cc28d434b`; this is not proof of compiled DLL byte provenance.

This is not a repository, SQL transaction, concurrent writer, browser, real login, Function/data ACL or production deployment test. Earlier isolated PG tests cover selected WP303 ABA/collision cases separately; leave the production gateway restriction in place until the reviewed corrected API can be safely deployed and verified. This test does not address WP913 parent-row races.

```powershell
New-Item -ItemType Directory -Force D:\YMes\.tools\wp303-token-empty-feed | Out-Null
dotnet restore tests/isolated/wp303-version-token/Wp303VersionToken.csproj --source D:\YMes\.tools\wp303-token-empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/wp303-version-token/Wp303VersionToken.csproj
```
