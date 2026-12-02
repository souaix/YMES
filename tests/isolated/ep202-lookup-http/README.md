# Accessory type approved lookup: isolated HTTP test

The project links the local lookup controller/store and runs a real loopback HTTP server with a synthetic authentication handler and fake store. It has no real database connection, account or credentials. It verifies anonymous denial, explicit `issueState=2`, denial of omitted/other/invalid states, the two-property array response, empty results, overflow without partial results, sanitized failures, absent mutation routes, and typed fixed Npgsql command with a 501-row cap. It does not verify real cookies, Function/data scope, production DB or reverse proxy. Source links do not independently byte-bind compiled DLL provenance.

2026-12-03: offline cached Npgsql 9.0.3 and `dotnet run --no-restore --project tests/isolated/ep202-lookup-http/Ep202LookupHttp.csproj` passed 15 synthetic assertions. Separate real PostgreSQL checks are tracked in `../ep202-lookup-pg/README.md`.
