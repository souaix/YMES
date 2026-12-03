const assert = require('node:assert/strict')
const fs = require('node:fs'), vm = require('node:vm'), path = require('node:path')
const { createRequire } = require('node:module')
const root = path.resolve(__dirname, '../../..')
const wr = createRequire(path.join(root, 'web/package.json'))
const vue = wr('vue'), ts = wr('typescript'), sfc = wr('@vue/compiler-sfc')
const source = fs.readFileSync(path.join(root, 'web/src/components/SystemMonitorServiceLogDevPreview.vue'), 'utf8')
assert.equal((source.match(/import\.meta\.env\.DEV/g) || []).length, 1)
const parsed = sfc.parse(source.replace('import.meta.env.DEV', 'true'))
assert.deepEqual(parsed.errors, [])
const code = sfc.compileScript(parsed.descriptor, { id: 'ss603' }).content
const js = ts.transpileModule(code, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
const ctx = { exports: {}, require: name => { if (name === 'vue') return vue; throw Error(name) }, Date, console }
vm.runInNewContext(js, ctx)
ctx.exports.default.render = () => null
const node = type => ({ type, children: [], parent: null })
const renderer = vue.createRenderer({ createElement: node, createText: node, createComment: node, setText() {}, setElementText() {}, parentNode: n => n.parent,
  nextSibling: () => null, insert(n, p) { n.parent = p; p.children.push(n) }, remove(n) { if (n.parent) { const i = n.parent.children.indexOf(n); if (i >= 0) n.parent.children.splice(i, 1) } }, patchProp() {} })
async function main() {
  const props = vue.reactive({ developmentPreview: true, currentUserNo: 'QA-A' })
  const app = renderer.createApp({ render: () => vue.h(ctx.exports.default, props) })
  app.mount(node('root'))
  const s = app._instance.subTree.component.setupState
  let checks = 0
  function check(value) { assert.ok(value); checks++ }
  check(!s.hasQueried)
  s.query(); check(s.hasQueried && s.results.length === 5)
  s.queryForm.nodeIp = '192.0.2.10'; check(!s.hasQueried && s.results.length === 0)
  s.updateTextFilter('ip'); check(s.queryForm.useIp)
  s.query(); check(s.hasQueried && s.results.length === 3)
  props.currentUserNo = 'QA-B'; await vue.nextTick(); check(!s.hasQueried && s.queryForm.nodeIp === '')
  s.queryForm.useMonitorTime = true; s.queryForm.fromTime = '2026-12-04T00:00:00'; s.queryForm.endTime = '2026-12-03T23:59:59'
  s.query(); check(!s.hasQueried && s.queryError.includes('起日'))
  s.queryForm.fromTime = '2026-02-30T00:00:00'; s.query(); check(!s.hasQueried && s.queryError.includes('有效'))
  s.queryForm.fromTime = ''; s.query(); check(!s.hasQueried && s.queryError.includes('有效'))
  s.queryForm.fromTime = '2026-12-03T23:59:59'; s.queryForm.endTime = '2026-12-03T00:00:00'; s.query(); check(s.hasQueried && !s.queryError)
  props.currentUserNo = ''; await vue.nextTick(); s.query(); check(!s.isDevPreview && !s.hasQueried)
  props.currentUserNo = 'QA-A'; await vue.nextTick(); s.query(); check(s.hasQueried)
  props.developmentPreview = false; await vue.nextTick(); s.query(); check(!s.isDevPreview && !s.hasQueried)
  props.developmentPreview = true; await vue.nextTick(); check(s.isDevPreview && !s.hasQueried)
  app.unmount()
  console.log(`PASS ${checks} source-linked synthetic setup checks`)
}
main().catch(error => { console.error(error); process.exitCode = 1 })
