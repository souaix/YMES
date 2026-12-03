# SS603 synthetic query checks

From the repository root with web dependencies installed:

```powershell
node tests/isolated/ss603-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/ss603-memory/tsconfig.json
```

The 14 assertions compile the current checkout's actual Vue setup into a memory renderer, replacing `import.meta.env.DEV` with `true` only in memory. They cover initial/query state, text condition and result clearing, identity changes, blank identity and DEV toggles, invalid/empty/reversed dates and acceptance of reversed times on the same date because this preview applies whole days. The renderer replaces the template with an empty render function; it does not verify browser events, the displayed layout, actual login or cookies, any server, DB, or authorization. Fixture data is synthetic and no network calls are made.
