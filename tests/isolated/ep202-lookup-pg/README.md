# Accessory type approved lookup: isolated PostgreSQL/Npgsql

This project links the local store and executes its actual fixed Npgsql query against synthetic rows only. It is hard-wired to a purpose-created PostgreSQL 14 loopback cluster `127.0.0.1:15546`, database `ep202_lookup_qa`, data directory `D:/YMes/.tools/pg14-local-qa-20261202/ep202-lookup-qa/data`. Before creating the fixture schema, it checks live server address, port, DB, data directory and the isolated `cluster-id.txt`, and refuses the known production cluster ID. It reads an isolated one-time `pgpass.txt`; no password is stored in this project. Independently provision and verify the disposable cluster before running; no automatic cluster setup or cleanup scripts are provided. Project source links do not independently byte-bind DLL provenance.

This test covers approved-only filtering, C-collation ordering, Unicode category, SELECT denial without privileges and 501-row retrieval limit. It does not test real app cookies, Function/data scope, production DB, HTTP routing, writes or transactions.

2026-12-03: 5 isolated PostgreSQL/Npgsql checks passed. After independent verification of live cluster ID, data directory, port, database and path reparse status, the server was stopped; synthetic data and one-time credentials were removed and port 15546 refused connections. No formal database or credentials were used.
