# SS311 read-only controller: synthetic HTTP checks

This source-links the actual local `SerialMaxReadController.cs` and `SerialMaxRead.cs` into loopback Kestrel with a fake authentication scheme, fake permission gate and fake source. It does not connect to a database, register production services or grant access. On 2026-12-03, 22 synthetic assertions passed: authenticated actor vs forged client input, missing/denied/failing gate, missing/failing source, four allowed types, invalid parameters, no-store, 19-digit value serialized as string, nullable value, GET-only, fixed typed SQL, invalid UTF-16 and cancellation. This is not a production cookie, real ACL, database, reverse proxy or application integration test. Source links do not prove compiled DLL provenance.

```powershell
dotnet restore tests/isolated/ss311-read-http/Ss311ReadHttp.csproj --source D:/YMes/.tools/ss502-empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/ss311-read-http/Ss311ReadHttp.csproj
```
