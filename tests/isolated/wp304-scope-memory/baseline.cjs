const assert = require('node:assert/strict'), { createHash } = require('node:crypto'), { readFileSync } = require('node:fs')
const { createRequire } = require('node:module'), path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..'), req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/WipEquipmentConsumeStatusLog.vue'))
const sha = createHash('sha256').update(bytes).digest('hex')
assert.equal(sha, '65e8d7c288351a8a00b8c70302eed24435fd9934fb9b0257c212a20e99678129')
const parsed = parse(bytes.toString('utf8').replaceAll('import.meta.env.DEV', 'true')); assert.equal(parsed.errors.length, 0)
const compiled = compileScript(parsed.descriptor, { id: 'wp304-baseline' })
const js = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
let fetchImpl
const fakeFetch = url => { assert.ok(String(url).startsWith('https://wp304.synthetic/')); return fetchImpl(url) }
const context = { exports: {}, require: name => { if (name === 'vue') return vue; throw Error('unexpected module') }, fetch: fakeFetch, window: { localStorage: { getItem() { return null } }, location: { origin: 'https://wp304.synthetic' } }, URL, Date, console }
vm.runInNewContext(js, context)
const component = context.exports.default; component.render = () => null
const renderer = vue.createRenderer({ createElement: () => ({}), createText: () => ({}), createComment: () => ({}), setText() {}, setElementText() {}, parentNode() { return null }, nextSibling() { return null }, insert() {}, remove() {}, patchProp() {} })
function mount(dev) {
  const props = vue.reactive({ apiBaseUrl: 'https://wp304.synthetic', currentUserNo: 'QA-A', developmentPreview: dev })
  const app = renderer.createApp({render: () => vue.h(component, props)}); app.mount({})
  return {app, props, s: app._instance.subTree.component.setupState}
}
const response = { ok:true, status:200, json:async()=>[{equipmentNo:'QA-OLD',consumeNo:'QA-X',consumeSeq:'QA-1'}], headers:{get:()=>null} }
async function main() {
  let {app, props, s} = mount(true)
  s.query.equipmentChecked=true; s.query.equipmentNo='DEV-EQP-ETCH-01'; s.runDevQuery()
  assert.equal(s.results.length,1); props.developmentPreview=false; await vue.nextTick()
  assert.equal(s.results[0].equipmentNo,'DEV-EQP-ETCH-01'); console.log('PASS baseline DEV results remain after production switch');app.unmount()
  ;({app, props, s} = mount(false)); let resolve; fetchImpl=()=>new Promise(r=>{resolve=r})
  s.query.equipmentChecked=true; s.query.equipmentNo='QA-OLD'; const pending=s.runQuery(); await vue.nextTick()
  props.currentUserNo='QA-B'; await vue.nextTick(); resolve(response); await pending
  assert.equal(s.results[0].equipmentNo,'QA-OLD'); console.log('PASS baseline old identity response populates new identity');app.unmount()
  console.log('PASS 2 baseline setup checks; source SHA-256 '+sha)
}
main().catch(error=>{console.error(error);process.exitCode=1})
