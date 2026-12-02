# EP202 master read: actual controller, isolated HTTP

This test source-links the actual local `AccessoryTypeLookupController`, its lookup store types and `AccessoryTypeMasterRead`. A loopback Kestrel server uses synthetic authentication, a fake Function permission, and in-memory master/lookup stores. It does not connect to PostgreSQL, use production credentials, register the test authentication in the actual application, grant permissions, or deploy anything. Source links do not byte-bind the compiled DLL.

2026-12-03: 14 assertions passed: anonymous denial; unchanged two-field `?issueState=2` lookup and missing-state rejection; invalid view; master state required; missing gate and missing source separately return 503; denied fake gate returns 403, failing gate returns 503 without data access; invalid state; nine-field master DTO including null; actor from authenticated principal and search propagation; 501 returns 413 without rows; mutation route absent. Original `ep202-lookup-http` also passed 15 synthetic assertions against the updated controller. Full local API project build passed with zero warnings/errors. This does not validate real cookie auth, real Function/data-scope authorization, production DB or grants, reverse proxy, browser, concurrency, or deployment.

```powershell
dotnet restore tests/isolated/ep202-master-live-http/Ep202MasterLiveHttp.csproj --source D:\YMes\.tools\ss502-empty-feed -p:NuGetAudit=false
dotnet run --project tests/isolated/ep202-master-live-http/Ep202MasterLiveHttp.csproj --no-restore
```
