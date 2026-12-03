const assert = require('node:assert/strict')
const { createHash } = require('node:crypto')
const { readFileSync } = require('node:fs')
const { createRequire } = require('node:module')
const path = require('node:path')
const vm = require('node:vm')
const root = path.resolve(__dirname, '../../..')
const req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/SystemMonitorNodeLogDevPreview.vue'))
const sha = createHash('sha256').update(bytes).digest('hex')
assert.ok(['7598aad440927c27bc4987876683a195b0b7dcdee243d706dd30d73caa9c182a', '59d643fc470ee913103c069d8bad6042d816c65b79370142b633d3202bc9c805'].includes(sha), `unexpected SS604 source SHA: ${sha}`)
let source = bytes.toString('utf8')
assert.equal((source.match(/import\.meta\.env\.DEV/g) || []).length, 1)
source = source.replace('import.meta.env.DEV', 'true')
const parsed = parse(source)
assert.equal(parsed.errors.length, 0)
const compiled = compileScript(parsed.descriptor, { id: 'ss604' })
const code = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
const context = { exports: {}, require: name => { if (name !== 'vue') throw new Error('unexpected dependency'); return vue } }
vm.runInNewContext(code, context, { timeout: 5000 })
const component = context.exports.default
component.render = () => null
const renderer = vue.createRenderer({ createElement: () => ({}), createText: () => ({}), createComment: () => ({}), setText() {}, setElementText() {}, parentNode() { return null }, nextSibling() { return null }, insert() {}, remove() {}, patchProp() {} })
const props = vue.reactive({ developmentPreview: true, currentUserNo: 'QA-A' })
const app = renderer.createApp({ render: () => vue.h(component, props) })
app.mount({})
const s = app._instance.subTree.component.setupState
let count = 0
function check(label, test) { test(); count++; console.log('PASS ' + label) }
async function main() {
  check('initially not queried', () => assert.equal(s.hasQueried, false))
  s.query(); check('unfiltered returns six synthetic rows', () => assert.equal(s.results.length, 6))
  const firstThreeDays = ['DEV-NODE-0001', 'DEV-NODE-0002', 'DEV-NODE-0003'].map(id => {
    const row = s.results.find(item => item.serialNo === id)
    assert.ok(row, 'synthetic fixture must include ' + id)
    return row.monitorTime.slice(0, 10)
  })
  s.queryDraft.nodeIp = '192.0.2.10'; s.queryDraft.useIp = true
  check('draft change clears old results', () => { assert.equal(s.hasQueried, false); assert.equal(s.results.length, 0) })
  s.query(); check('exact IP returns three', () => assert.equal(s.results.length, 3))
  s.queryDraft.useStatus = true; s.queryDraft.status = '2'; s.query()
  check('exact IP and status return one', () => assert.equal(s.results.length, 1))
  s.queryDraft.useMonitorTime = true; s.queryDraft.fromTime = ''; s.query()
  check('empty date rejected and results cleared', () => { assert.equal(s.hasQueried, false); assert.ok(s.queryError); assert.equal(s.results.length, 0) })
  s.queryDraft.fromTime = '2026-02-30T00:00'; s.queryDraft.endTime = '2026-03-01T23:00'; s.query()
  check('invalid calendar day rejected', () => { assert.equal(s.hasQueried, false); assert.ok(s.queryError) })
  s.queryDraft.fromTime = '2026-12-04T00:00'; s.queryDraft.endTime = '2026-12-03T23:00'; s.query()
  check('reversed days rejected', () => { assert.equal(s.hasQueried, false); assert.ok(s.queryError) })
  s.queryDraft.fromTime = '2026-12-03T23:00'; s.queryDraft.endTime = '2026-12-03T01:00'; s.query()
  check('same day accepted regardless of time', () => { assert.equal(s.hasQueried, true); assert.equal(s.queryError, '') })
  s.queryDraft.useIp = false; s.queryDraft.useStatus = false
  s.queryDraft.fromTime = firstThreeDays[1] + 'T23:59:59'; s.queryDraft.endTime = firstThreeDays[1] + 'T00:00:00'; s.query()
  check('same day with reversed times includes that day and excludes adjacent days', () => {
    assert.equal(s.hasQueried, true)
    assert.equal(s.queryError, '')
    assert.deepEqual(Array.from(s.results, row => row.serialNo), ['DEV-NODE-0002'])
  })
  s.queryDraft.fromTime = firstThreeDays[0] + 'T23:59:59'; s.queryDraft.endTime = firstThreeDays[2] + 'T00:00:00'; s.query()
  check('different boundary days include both full endpoint days', () => {
    assert.equal(s.hasQueried, true)
    assert.deepEqual(Array.from(s.results, row => row.serialNo), ['DEV-NODE-0001', 'DEV-NODE-0002', 'DEV-NODE-0003'])
  })
  props.currentUserNo = 'QA-B'; await vue.nextTick()
  check('identity change resets query', () => { assert.equal(s.hasQueried, false); assert.equal(s.queryDraft.nodeIp, ''); assert.equal(s.queryDraft.useMonitorTime, false) })
  s.query(); props.developmentPreview = false; await vue.nextTick()
  check('DEV off clears and rejects query', () => { s.query(); assert.equal(s.isDevPreview, false); assert.equal(s.hasQueried, false) })
  props.developmentPreview = true; props.currentUserNo = ''; await vue.nextTick()
  check('empty identity rejects query', () => { s.query(); assert.equal(s.isDevPreview, false); assert.equal(s.hasQueried, false) })
  app.unmount(); console.log(`PASS ${count} synthetic program checks; SS604 source SHA-256 ${sha}`)
}
main().catch(error => { console.error(error); process.exitCode = 1 })
