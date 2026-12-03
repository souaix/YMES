# PM_ACCPLAN DEV selection regression

From the repository root, with the web dependencies installed:

```powershell
node tests/isolated/pm-accplan-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/pm-accplan-memory/tsconfig.json
```

The first command compiles the current checkout's actual `PmAccSopDevPreview.vue` script setup using the Vue SFC compiler and executes it with a Vue memory renderer and synthetic in-memory `localStorage`. It substitutes the DEV flag in memory. It prints the SHA-256 of the source bytes used; that is not proof of a deployed browser asset. No database, network, real authentication, or real browser is used, and the template and DOM interactions are not exercised by this test.

The seven synthetic checks cover a normal selected-plan adjustment and actor, duplicate and blank serials on fixture load without overwriting storage, an inactive rejected fixture, a historical log sharing a plan serial, and duplicates introduced after opening the plan or adjustment dialog. The serial guard is a conservative DEV fixture rule; it does not establish a production database key or production transaction semantics. The existing storage comparison is not an atomic cross-tab lock. Browser behavior and production API, data, and authorization remain unverified by this suite.
