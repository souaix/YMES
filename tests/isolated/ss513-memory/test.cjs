const assert = require('node:assert/strict')
const { createHash } = require('node:crypto')
const { readFileSync } = require('node:fs')
const { createRequire } = require('node:module')
const path = require('node:path')
const vm = require('node:vm')

const root = path.resolve(__dirname, '../../..')
const webRequire = createRequire(path.join(root, 'web/package.json'))
const vue = webRequire('vue')
const ts = webRequire('typescript')
const { parse, compileScript } = webRequire('@vue/compiler-sfc')
const hashes = {
  'SystemIntegratedTesting.vue': ['4b9f4f1376b18868450a4e18365d2554ba422872a24a0652f912e6784bd766f0', 'd820808b0f995bdb3e11e3423dce230a3d3c40ae689fbf0050d604858ad76bd8'],
  'SystemIntegratedTestingDevPreview.vue': ['0b01293f9538c46193ef462886aafdc4b312c10bb4a19813f622ca087b1ba4f9', '9bae0b29764ddf256af0bd321cb811ada3ac1127bc4924824510fe2a3063102e'],
}
let pending = new Map(), nextTimer = 1, now = 0, confirmAccept = true
const fakeSetTimeout = fn => { const id = nextTimer++; pending.set(id, fn); return id }
const fakeClearTimeout = id => pending.delete(id)
function nextTimerCallback() { const entry = pending.entries().next().value; assert.ok(entry, 'expected a pending fake timer'); pending.delete(entry[0]); now += 100; entry[1]() }

function load(name, { inlineTemplate = false, dev = null } = {}) {
  const bytes = readFileSync(path.join(root, 'web/src/components', name))
  const actual = createHash('sha256').update(bytes).digest('hex')
  assert.ok(hashes[name].includes(actual), `unexpected source SHA for ${name}: ${actual}`)
  let source = bytes.toString('utf8')
  if (dev) {
    // Only emulate Vite's DEV compile-time flag and dynamic module loading.
    assert.equal((source.match(/import\.meta\.env\.DEV/g) || []).length, 2)
    assert.equal((source.match(/import\('\.\/SystemIntegratedTestingDevPreview\.vue'\)/g) || []).length, 1)
    source = source.replaceAll('import.meta.env.DEV', 'true').replace("import('./SystemIntegratedTestingDevPreview.vue')", 'Promise.resolve(__dev)')
  }
  const parsed = parse(source, { filename: name })
  assert.deepEqual(parsed.errors, [])
  const result = compileScript(parsed.descriptor, { id: name, inlineTemplate })
  const js = ts.transpileModule(result.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 }, reportDiagnostics: true })
  assert.equal((js.diagnostics || []).filter(x => x.category === ts.DiagnosticCategory.Error).length, 0)
  const context = { exports: {}, require: name => { if (name !== 'vue') throw new Error(`unexpected module ${name}`); return vue }, __dev: dev, setTimeout: fakeSetTimeout, clearTimeout: fakeClearTimeout, performance: { now: () => now }, window: { confirm: () => confirmAccept }, console }
  vm.runInNewContext(js.outputText, context, { filename: name, timeout: 5000 })
  const component = context.exports.default
  if (!inlineTemplate) component.render = () => null
  return component
}

function node(type, text = '') { return { type, text, children: [], parent: null, props: {} } }
const renderer = vue.createRenderer({
  createElement: type => node(type), createText: text => node('#text', text), createComment: text => node('#comment', text),
  setText: (n, text) => { n.text = text }, setElementText: (n, text) => { n.children = []; n.text = text },
  parentNode: n => n.parent, nextSibling: n => { const a = n.parent?.children || []; return a[a.indexOf(n) + 1] || null },
  insert: (n, parent, anchor) => { if (n.parent) { const old = n.parent.children; old.splice(old.indexOf(n), 1) }; n.parent = parent; const pos = anchor ? parent.children.indexOf(anchor) : -1; if (pos < 0) parent.children.push(n); else parent.children.splice(pos, 0, n) },
  remove: n => { if (n.parent) { const a = n.parent.children; a.splice(a.indexOf(n), 1); n.parent = null } },
  patchProp: (n, key, prev, value) => { n.props[key] = value },
})
const dev = load('SystemIntegratedTestingDevPreview.vue')
const wrapper = load('SystemIntegratedTesting.vue', { inlineTemplate: true, dev })
let checks = 0
function check(label, action) { action(); checks++; console.log(`PASS ${label}`) }
async function flush() { await Promise.resolve(); await vue.nextTick(); await Promise.resolve(); await vue.nextTick() }
function mountDev() { const host = node('root'); const app = renderer.createApp(dev); app.mount(host); return { app, state: app._instance.setupState } }

async function main() {
  const { app, state: s } = mountDev()
  const original = s.selectedApi
  const originalDescription = original.serviceDescription
  check('initial visible target', () => assert.equal(original.id, 'erp-1'))
  s.openEditor('edit', original)
  s.draft.serviceDescription = 'edit synthetic'
  confirmAccept = false; s.closeEditor()
  check('dirty editor rejects discarded draft', () => { assert.equal(s.editorOpen, true); assert.equal(s.draft.serviceDescription, 'edit synthetic') })
  confirmAccept = true
  s.draft.executeSequence = 1.5; s.saveDraft()
  check('fractional sequence rejected without modifying row', () => { assert.equal(s.editorOpen, true); assert.equal(s.apis[0].serviceDescription, originalDescription) })
  s.draft.executeSequence = 10
  s.saveDraft()
  check('edit preserves original id and other row', () => { assert.equal(s.apis[0].id, 'erp-1'); assert.equal(s.apis[0].serviceDescription, 'edit synthetic'); assert.equal(s.apis[1].id, 'erp-2') })
  s.openEditor('copy', s.selectedApi)
  s.saveDraft()
  check('copy creates distinct id and leaves source', () => { assert.equal(s.apis.length, 6); assert.equal(s.selectedApi.id, 'dev-1'); assert.equal(s.apis[0].id, 'erp-1') })
  s.requestDelete()
  check('delete captures selected row', () => assert.equal(s.deleteTarget.id, 'dev-1'))
  s.apis.find(x => x.id === 'dev-1').serviceDescription = 'changed after confirmation'
  s.confirmDelete()
  check('changed delete target is not removed', () => assert.equal(s.apis.length, 6))
  s.selectApi(s.apis[0])
  s.openEditor('edit', s.selectedApi)
  s.draft.serviceDescription = 'stale draft'
  s.apis[0].serviceDescription = 'changed outside editor'
  s.saveDraft()
  check('stale editor refuses to overwrite changed source', () => { assert.equal(s.editorOpen, true); assert.equal(s.apis[0].serviceDescription, 'changed outside editor') })
  s.closeEditor()
  const staleRun = s.runSingle()
  s.apis[0].serviceDescription = 'changed during run'
  nextTimerCallback(); await staleRun; await flush()
  check('stale simulation does not overwrite changed source', () => { assert.equal(s.running, false); assert.equal(s.apis[0].result, '未測試'); assert.equal(s.apis[0].serviceDescription, 'changed during run') })
  const single = s.runSingle()
  check('run enters running state', () => assert.equal(s.running, true))
  check('running blocks selection change', () => { s.selectApi(s.apis[1]); assert.equal(s.selectedApi.id, 'erp-1') })
  nextTimerCallback(); await single; await flush()
  check('single synthetic run commits success', () => { assert.equal(s.selectedApi.result, '成功'); assert.ok(s.selectedApi.responseXML) })
  const historical = s.lastRunResults[0]
  s.selectedApi.requestXML = '<synthetic-change />'
  s.resetResult(s.selectedApi) // matches the textarea's @input handler; no DOM events are simulated
  check('request input handler clears selected result', () => { assert.equal(s.selectedApi.result, '未測試'); assert.equal(s.selectedApi.responseXML, ''); assert.equal(s.selectedApi.duration, null) })
  check('last run remains an independent snapshot', () => assert.equal(historical.result, '成功'))
  const again = s.runSingle(); nextTimerCallback(); await again; await flush()
  const batch = s.runAll()
  s.cancelRun(); await batch; await flush()
  check('cancel clears old result for unexecuted rows', () => { for (const row of s.apis) { assert.equal(row.result, '已取消'); assert.equal(row.responseXML, ''); assert.equal(row.duration, null) } })
  check('cancel clears timers', () => assert.equal(pending.size, 0))
  const runAtUnmount = s.runSingle()
  check('unmount test has pending timer', () => assert.equal(pending.size, 1))
  app.unmount(); await runAtUnmount; await flush()
  check('unmount cancels timer and stops delayed commit', () => { assert.equal(pending.size, 0); assert.equal(s.apis[0].result, '已取消') })

  const props = vue.reactive({ developmentPreview: true, currentUserNo: 'qa-a' })
  const host = node('root')
  const shell = renderer.createApp({ render: () => vue.h(wrapper, props) })
  shell.mount(host); await flush()
  const wrapperInstance = shell._instance.subTree.component
  const initial = wrapperInstance.subTree.component?.subTree.component
  assert.ok(initial, 'async DEV child must load')
  initial.setupState.selectedApi.requestXML = 'synthetic-user-a'
  const priorRun = initial.setupState.runSingle()
  check('identity-change fixture has pending timer', () => assert.equal(pending.size, 1))
  props.currentUserNo = 'qa-b'; await flush()
  await priorRun; await flush()
  const changed = wrapperInstance.subTree.component?.subTree.component
  check('identity change remounts DEV and cancels timer', () => { assert.notEqual(initial, changed); assert.notEqual(changed.setupState.selectedApi.requestXML, 'synthetic-user-a'); assert.equal(pending.size, 0); assert.equal(changed.setupState.selectedApi.result, '未測試') })
  props.currentUserNo = '  '; await flush()
  check('blank identity unmounts preview', () => assert.equal(wrapperInstance.subTree.type, 'section'))
  props.currentUserNo = 'qa-b'; await flush()
  props.developmentPreview = false; await flush()
  check('DEV off unmounts preview', () => assert.equal(wrapperInstance.subTree.type, 'section'))
  shell.unmount()
  console.log(`PASS ${checks} SS513 synthetic program-level checks`)
}
main().catch(error => { console.error(error); process.exitCode = 1 })
