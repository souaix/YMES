# Work-order DEV identity isolation checks

Run from the repository root after installing its web dependencies:

```powershell
node tests/isolated/oe-work-order-identity/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/oe-work-order-identity/tsconfig.json
```

The example paths above assume the repository root as the current directory. The test loads the current checkout's `ManufacturingOrderMaster.vue` and confirmation composable, compiles their actual Vue setup code, and executes it with a Vue memory renderer. It replaces `import.meta.env.DEV` with `true` in memory, uses a synthetic in-memory localStorage and stubs imported child components. It prints a SHA-256 of the decoded component source used by the test; that is not proof of deployed assets or of the original file bytes on every platform.

The 46 assertions exercise identity and DEV changes in eight page modes, successful synthetic saves in the two master modes, pending master approval/deletion/closure cancellation, and actual parent-template remounting of stub children. Separate source-linked materials and components setup tests exercise confirmation followed by scope invalidation or unmount, valid confirmation with the scope unchanged, and closing an unchanged components page outside DEV. Child templates and browser interaction are not exercised. The tests use no real login or cookie, server, database, authorization, or production transaction, and make no network requests.

The identity reset clears transient selection, editor state and pending confirmation. Saved DEV records intentionally remain in the existing shared localStorage key and are not isolated by user. No claim is made that this protects data across browser tabs or establishes production authorization.
