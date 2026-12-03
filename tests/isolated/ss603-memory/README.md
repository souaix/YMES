# SS603 synthetic query checks

From the repository root with web dependencies installed:

```powershell
node tests/isolated/ss603-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/ss603-memory/tsconfig.json
```

The 14 assertions compile the current checkout's actual Vue setup into a memory renderer, replacing `import.meta.env.DEV` with `true` only in memory. They cover initial/query state, text condition and result clearing, identity changes, blank identity and DEV toggles, invalid/empty/reversed dates and acceptance of reversed times on the same date because this preview applies whole days. The renderer replaces the template with an empty render function; it does not verify browser events, the displayed layout, actual login or cookies, any server, DB, or authorization. Fixture data is synthetic and no network calls are made.

2026-12-04: two additional assertions use three distinct synthetic dates. Since the component normally generates its demo timestamps as hours before the current time, the test replaces only the five fixture timestamp expressions **in memory** with `2026-11-01` through `2026-11-05`, with a count check on each expression; product source and behavior are not modified. For the middle day `2026-11-02`, 23:59:59 to 00:00:00 still includes the middle event and excludes the other dates; a range spanning November 1–3 includes both endpoint events. The complete suite has 16 assertions; these checks cover the local DEV component only.
