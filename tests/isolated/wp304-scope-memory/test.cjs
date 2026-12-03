const assert = require('node:assert/strict'), { createHash } = require('node:crypto'), { readFileSync } = require('node:fs')
const { createRequire } = require('node:module'), path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..'), req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/WipEquipmentConsumeStatusLog.vue'))
const sha = createHash('sha256').update(bytes).digest('hex')
assert.equal(sha, '7ebab929094a911498631fa4a9e28d1370f5d7867355f7acae83ffa94e0ba065')
const parsed = parse(bytes.toString('utf8').replaceAll('import.meta.env.DEV', 'true')); assert.equal(parsed.errors.length, 0)
const compiled = compileScript(parsed.descriptor, { id: 'wp304-candidate' })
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
let count = 0
function check(label, fn) { fn(); count++; console.log('PASS '+label) }
async function main() {
  {
    const {app,props,s} = mount(true)
    s.query.equipmentChecked=true; s.query.equipmentNo='DEV-EQP-ETCH-01'; s.runDevQuery()
    check('DEV search returns synthetic result',()=>assert.equal(s.results.length,1))
    props.developmentPreview=false; await vue.nextTick()
    check('DEV to production clears data and query',()=>{assert.equal(s.results.length,0);assert.equal(s.hasQueried,false);assert.equal(s.query.equipmentNo,'');assert.equal(s.query.equipmentChecked,false)})
    app.unmount()
  }
  for (const change of ['user','mode','base']) {
    const {app,props,s} = mount(false); let resolve; fetchImpl=()=>new Promise(r=>{resolve=r})
    s.query.equipmentChecked=true; s.query.equipmentNo='QA-OLD'; const pending=s.runQuery(); await vue.nextTick()
    if(change==='user') props.currentUserNo='QA-B'; else if(change==='mode') props.developmentPreview=true; else props.apiBaseUrl='https://wp304.synthetic/other'
    await vue.nextTick(); resolve(response); await pending
    check(change+' change discards previous query result',()=>{assert.equal(s.results.length,0);assert.equal(s.hasQueried,false);assert.equal(s.loading,false);assert.equal(s.query.equipmentNo,'')})
    app.unmount()
  }
  {
    const {app,props,s}=mount(false);let resolve;fetchImpl=()=>new Promise(r=>{resolve=r})
    s.query.equipmentChecked=true;s.query.equipmentNo='QA-OLD';const pending=s.runQuery();await vue.nextTick()
    props.currentUserNo='QA-B';resolve(response);await pending
    check('same-turn identity switch invalidates old response',()=>{assert.equal(s.results.length,0);assert.equal(s.hasQueried,false)})
    app.unmount()
  }
  {
    const {app,props,s}=mount(false);let reject;fetchImpl=()=>new Promise((_,r)=>{reject=r})
    s.query.equipmentChecked=true;s.query.equipmentNo='QA-OLD';const pending=s.runQuery();await vue.nextTick()
    props.currentUserNo='QA-B';reject(Error('old request error'));await pending
    check('old request error cannot replace new identity state',()=>{assert.equal(s.queryError,'');assert.equal(s.results.length,0)})
    app.unmount()
  }
  {
    const {app,props,s}=mount(false); fetchImpl=async()=>response
    s.query.equipmentChecked=true; s.query.equipmentNo='qa-old'; await s.runQuery()
    check('same context query normalizes equipment and returns data',()=>{assert.equal(s.query.equipmentNo,'QA-OLD');assert.equal(s.results[0].equipmentNo,'QA-OLD');assert.equal(s.hasQueried,true)})
    s.query.consumeNo='QA-CHANGED'
    check('editing criteria after query clears prior results and paging',()=>{assert.equal(s.results.length,0);assert.equal(s.hasQueried,false);assert.equal(s.page,1);assert.equal(s.hasMore,false)})
    await s.runQuery()
    props.developmentPreview=true; await vue.nextTick()
    check('production to DEV clears prior result',()=>{assert.equal(s.results.length,0);assert.equal(s.hasQueried,false)})
    s.query.equipmentChecked=true;s.query.equipmentNo='DEV-EQP-ETCH-01';s.runDevQuery()
    check('DEV fixture remains queryable after switch',()=>assert.equal(s.results.length,1))
    app.unmount()
  }
  {
    const {app,s}=mount(false);let resolve;fetchImpl=()=>new Promise(r=>{resolve=r})
    s.query.equipmentChecked=true;s.query.equipmentNo='QA-OLD';const pending=s.runQuery();await vue.nextTick()
    s.query.equipmentNo='QA-NEW';resolve(response);await pending
    check('criteria change invalidates delayed query',()=>{assert.equal(s.results.length,0);assert.equal(s.hasQueried,false);assert.equal(s.loading,false);assert.equal(s.query.equipmentNo,'QA-NEW')})
    app.unmount()
  }
  {
    const {app,props,s}=mount(false); let resolve; fetchImpl=()=>new Promise(r=>{resolve=r});s.openPicker('equipment'); await vue.nextTick()
    props.currentUserNo='QA-B'; await vue.nextTick(); resolve(response); await Promise.resolve(); await vue.nextTick(); await Promise.resolve(); await vue.nextTick()
    check('identity switch closes picker and discards old lookup',()=>{assert.equal(s.pickerMode,null);assert.equal(s.pickerLoading,false);assert.equal(s.equipmentOptions.length,0)})
    app.unmount()
  }
  {
    const {app,s}=mount(false); let resolve; fetchImpl=()=>new Promise(r=>{resolve=r});s.openPicker('equipment'); await vue.nextTick();s.closePicker()
    resolve(response);await Promise.resolve();await vue.nextTick();await Promise.resolve();await vue.nextTick()
    check('closed picker ignores delayed lookup',()=>{assert.equal(s.pickerMode,null);assert.equal(s.pickerLoading,false);assert.equal(s.equipmentOptions.length,0)})
    app.unmount()
  }
  {
    const {app,s}=mount(false);let resolve;fetchImpl=()=>new Promise(r=>{resolve=r})
    s.query.equipmentChecked=true;s.query.equipmentNo='QA-OLD';const pending=s.runQuery();await vue.nextTick();app.unmount();resolve(response);await pending
    check('unmounted page ignores old response',()=>assert.equal(s.results.length,0))
  }
  console.log(`PASS ${count} synthetic checks; source SHA-256 ${sha}`)
}
main().catch(error=>{console.error(error);process.exitCode=1})
