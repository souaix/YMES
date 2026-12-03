const assert = require('node:assert/strict')
const { createHash } = require('node:crypto')
const { readFileSync } = require('node:fs')
const { createRequire } = require('node:module')
const path = require('node:path')
const vm = require('node:vm')
const root = path.resolve(__dirname, '../../..')
const req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/UserGroupShowDevPreview.vue'))
const sha = createHash('sha256').update(bytes).digest('hex')
assert.ok(['80af841ec68040eb4f6bd7d7f43294dbccb611ab69ed6a2dc0c58aacae0668c3', '1f11764f94f63ab5e645f898936032e765b1401d46a70a92a93f8ce652c42d8a'].includes(sha), `unexpected UR105 source SHA: ${sha}`)
let source = bytes.toString('utf8')
assert.equal((source.match(/import\.meta\.env\.DEV/g) || []).length, 1)
source = source.replace('import.meta.env.DEV', 'true')
const parsed = parse(source)
assert.equal(parsed.errors.length, 0)
const compiled = compileScript(parsed.descriptor, { id: 'ur105' })
const code = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
const context = { exports: {}, require: name => { if (name !== 'vue') throw new Error('unexpected dependency'); return vue } }
vm.runInNewContext(code, context, { timeout: 5000 })
const component = context.exports.default
component.render = () => null
const renderer = vue.createRenderer({ createElement: () => ({}), createText: () => ({}), createComment: () => ({}), setText() {}, setElementText() {}, parentNode() { return null }, nextSibling() { return null }, insert() {}, remove() {}, patchProp() {} })
const props = vue.reactive({ developmentPreview: true })
const app = renderer.createApp({ render: () => vue.h(component, props) })
app.mount({})
const s = app._instance.subTree.component.setupState
let passed = 0, failed = 0
async function check(label, test) { try { await test(); passed++; console.log('PASS ' + label) } catch (err) { failed++; console.error('FAIL ' + label + ': ' + err.message) } }
async function main() {
  await check('all mode loads synthetic rows', () => { s.setMode('all'); assert.equal(s.results.length, 10) })
  await check('switch to user clears previous scope', () => { s.setMode('user'); assert.equal(s.results.length, 0); assert.equal(s.resultMode, null) })
  await check('switch from group to user clears group rows', () => { s.loadForGroup('DEV-G-EQP'); s.setMode('user'); assert.equal(s.results.length, 0) })
  await check('switch from user to group clears user rows', () => { s.loadForUser('DEV.U001'); s.setMode('group'); assert.equal(s.results.length, 0) })
  await check('find scrolls to existing highlighted matches', async () => {
    s.loadAllGroups()
    let calls = 0
    s.tableScroll = { querySelector(selector) { assert.equal(selector, 'tr.highlighted'); return { scrollIntoView() { calls++ } } } }
    s.findUserNo = 'dev.u004'; await s.findInResults(); await vue.nextTick()
    assert.equal(s.highlightedUserNo, 'DEV.U004')
    assert.equal(s.results.filter(r => r.userNo === 'DEV.U004').length, 3)
    assert.equal(calls, 1)
  })
  await check('missing user clears highlight without scrolling', async () => { s.findUserNo = 'NOT-FOUND'; await s.findInResults(); assert.equal(s.highlightedUserNo, ''); assert.match(s.message, /找不到/) })
  await check('mode switch cancels queued scroll', async () => {
    s.loadAllGroups(); let calls = 0
    s.tableScroll = { querySelector() { calls++; return null } }
    s.findUserNo = 'DEV.U004'; const pending = s.findInResults(); s.setMode('group'); await pending
    assert.equal(calls, 0); assert.equal(s.results.length, 0); assert.equal(s.highlightedUserNo, '')
  })
  await check('user and group pickers load only their own scope', () => {
    s.loadForUser('DEV.U001'); assert.equal(s.results.length, 3); assert.ok(s.results.every(r => r.userNo === 'DEV.U001'))
    s.loadForGroup('DEV-G-EQP'); assert.equal(s.results.length, 2); assert.ok(s.results.every(r => r.groupNo === 'DEV-G-EQP'))
  })
  await check('DEV off clears results', async () => { s.loadAllGroups(); props.developmentPreview = false; await vue.nextTick(); assert.equal(s.results.length, 0); assert.equal(s.resultMode, null) })
  app.unmount(); console.log(`${passed} passed, ${failed} failed; source SHA-256 ${sha}`)
  if (failed) process.exitCode = 1
}
main().catch(err => { console.error(err); process.exitCode = 1 })
