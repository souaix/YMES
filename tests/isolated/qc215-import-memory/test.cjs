const assert = require('node:assert/strict')
const { createHash } = require('node:crypto')
const { readFileSync } = require('node:fs')
const { createRequire } = require('node:module')
const path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..')
const req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/QcAttributeItemImport.vue'))
const sha = createHash('sha256').update(bytes).digest('hex')
assert.ok(['d817fcfb106e14494691aed66c58bea9e0f29f2d1c73b61321fe1be7c005c52d', '98dda3e9c5a59baa1258c59dacd758d817c05ba62120edd72e10aaa2dcdb4651'].includes(sha), `unexpected component SHA ${sha}`)
let source = bytes.toString('utf8')
assert.equal((source.match(/import\.meta\.env\.DEV/g) || []).length, 1)
assert.equal((source.match(/import\.meta\.env\.BASE_URL/g) || []).length, 2)
source = source.replaceAll('import.meta.env.DEV', 'true').replaceAll('import.meta.env.BASE_URL', '"/YMES/"')
const parsed = parse(source); assert.equal(parsed.errors.length, 0)
const compiled = compileScript(parsed.descriptor, { id: 'qc215' })
const js = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
let fetchImpl, fetchCount = 0, confirmImpl = () => true, redirects = 0, downloadClicks = 0, objectUrls = 0
class TestURL extends URL {
  static createObjectURL() { objectUrls++; return 'blob:qc215-synthetic' }
  static revokeObjectURL() {}
}
const document = { createElement(tag) { assert.equal(tag, 'a'); return { click() { downloadClicks++ } } } }
class SyntheticFormData { append() {} }
const fakeFetch = (url, options) => { assert.ok(String(url).startsWith('http://qc215.synthetic/'), 'unexpected network target'); fetchCount++; return fetchImpl(String(url), options) }
const fakeWindow = { confirm: message => confirmImpl(message), location: { origin: 'http://qc215.synthetic', assign: () => { redirects++ } } }
const workbook = { createXlsxTemplate() { throw Error('unused') }, parseFirstWorksheetXlsx() { throw Error('unused') }, parseMaterialCsv() { throw Error('unused') } }
const storage = new Map(), storageReads = [], storageWrites = []
let storageWriteFails = false
const localStorage = {
  getItem(key) { storageReads.push(key); return storage.has(key) ? storage.get(key) : null },
  setItem(key,value) { storageWrites.push(key); if (storageWriteFails) throw Error('synthetic quota'); storage.set(key,value) },
}
const context = { exports: {}, require: name => name === 'vue' ? vue : name === './materialImportWorkbook' ? workbook : (() => { throw Error('unexpected module '+name) })(), fetch: fakeFetch, window: fakeWindow, URL: TestURL, FormData: SyntheticFormData, document, console, localStorage }
vm.runInNewContext(js, context, { timeout: 5000 })
const component = context.exports.default; component.render = () => null
const renderer = vue.createRenderer({ createElement: () => ({}), createText: () => ({}), createComment: () => ({}), setText() {}, setElementText() {}, parentNode() { return null }, nextSibling() { return null }, insert() {}, remove() {}, patchProp() {} })
let count = 0
function check(name, fn) { fn(); count++; console.log('PASS '+name) }
function response(rows, status=200) { return { ok: status >= 200 && status < 300, status, text: async () => JSON.stringify({ rows }) } }
function ok(rowNo, qcItemNo) { return { rowNo, qcItemNo, succeeded: true, result: 0, execute: 'success' } }
function fail(rowNo, qcItemNo) { return { rowNo, qcItemNo, succeeded: false, result: 1, execute: '合成驗證錯誤' } }
function mount(apiBaseUrl='/fake/', dev=false) {
  const props=vue.reactive({ apiBaseUrl, currentUserNo:'qa-a', developmentPreview:dev })
  const app=renderer.createApp({ render:()=>vue.h(component,props) }); app.mount({})
  const state=app._instance.subTree.component.setupState
  for (const id of dev ? [] : ['QA-A','QA-B','QA-C']) { const row=state.makeRow(state.normalizeData({ QCItemNo:id })); row.selected=id!=='QA-C'; state.rows.push(row) }
  return { app, state, props }
}
async function flush() { await Promise.resolve(); await vue.nextTick(); await Promise.resolve(); await vue.nextTick() }
async function main() {
  {
    const {app,state:s}=mount(); let resolve; fetchImpl=()=>new Promise(r=>{resolve=r})
    const old=redirects, pending=s.runRows(true); await flush(); app.unmount(); resolve(response([],401)); await pending
    check('unmounted Check 401 cannot redirect',()=>assert.equal(redirects,old))
  }
  {
    const {app,state:s}=mount(); let resolve; fetchImpl=()=>new Promise(r=>{resolve=r})
    const old=redirects, pending=s.handleFile({target:{files:[{name:'synthetic.csv'}],value:''}}); await flush(); app.unmount(); resolve(response([],401)); await pending
    check('unmounted preview 401 cannot redirect',()=>assert.equal(redirects,old))
  }
  {
    const {app,state:s}=mount(); let resolve; fetchImpl=()=>new Promise(r=>{resolve=r})
    const old=redirects, pending=s.downloadTemplate(); await flush(); app.unmount(); resolve(response([],401)); await pending
    check('unmounted template 401 cannot redirect',()=>assert.equal(redirects,old))
  }
  {
    const {app,state:s}=mount(); let resolve; fetchImpl=()=>new Promise(r=>{resolve=r})
    const beforeClicks=downloadClicks, beforeUrls=objectUrls, pending=s.downloadTemplate(); await flush(); app.unmount()
    resolve({ok:true,status:200,headers:{get:()=>null},blob:async()=>({})}); await pending
    check('unmounted template success cannot start a download',()=>{assert.equal(downloadClicks,beforeClicks);assert.equal(objectUrls,beforeUrls)})
  }
  {
    const {app,state:s}=mount(); let resolveBlob, onBlob; const blobStarted=new Promise(r=>{onBlob=r})
    fetchImpl=async()=>({ok:true,status:200,headers:{get:()=>null},blob:()=>new Promise(r=>{resolveBlob=r;onBlob()})})
    const beforeClicks=downloadClicks, beforeUrls=objectUrls, pending=s.downloadTemplate(); await blobStarted
    app.unmount(); resolveBlob({}); await pending
    check('unmounted template body cannot start a download',()=>{assert.equal(downloadClicks,beforeClicks);assert.equal(objectUrls,beforeUrls)})
  }
  {
    const {app,state:s}=mount(); fetchImpl=async()=>({ok:true,status:200,headers:{get:()=>null},blob:async()=>({})})
    const beforeClicks=downloadClicks, beforeUrls=objectUrls; await s.downloadTemplate()
    check('mounted successful template still downloads',()=>{assert.equal(downloadClicks,beforeClicks+1);assert.equal(objectUrls,beforeUrls+1);assert.equal(s.busy,false)}); app.unmount()
  }
  {
    const {app,state:s}=mount(); fetchImpl=async()=>response([ok(1,'QA-A'),fail(2,'QA-B')]); await s.runRows(false)
    check('complete response locks success and separates reported failure',()=>{assert.equal(s.rows[0].locked,true);assert.equal(s.rows[1].writeFailed,true);assert.equal(s.rows[1].selected,false);assert.equal(s.unresolvedWrite,false)})
    s.selectAll(); check('select all does not automatically reselect reported failure',()=>assert.equal(s.rows[1].selected,false))
    s.rows[1].selected=true; let msg=''; confirmImpl=x=>{msg=x;return false}; await s.runRows(false); confirmImpl=()=>true
    check('retry of reported failure explicitly requests verification',()=>assert.ok(msg.includes('確認實際結果')))
    app.unmount()
  }
  {
    const {app,state:s}=mount(''); const before=fetchCount; await s.runRows(false)
    check('invalid API configuration is unsent',()=>{assert.equal(fetchCount,before);assert.equal(s.unresolvedWrite,false);assert.equal(s.rows[0].selected,true)})
    app.unmount()
  }
  {
    const {app,state:s}=mount(); let serverApplied=false; fetchImpl=async()=>{serverApplied=true;throw Error('response lost')}; await s.runRows(false)
    check('lost write response becomes unknown',()=>{assert.equal(serverApplied,true);assert.equal(s.unresolvedWrite,true);assert.ok(s.rows[0].uncertain && s.rows[1].uncertain);assert.equal(s.rows[0].selected,false)})
    const before=fetchCount; s.rows[2].selected=true; await s.runRows(false); check('unknown blocks another Save in this instance',()=>assert.equal(fetchCount,before))
    s.selectedGridRows=[0]; s.removeSelectedRows(); check('unknown rows cannot be removed to hide the warning',()=>assert.equal(s.rows.length,3))
    fetchImpl=async()=>response([ok(1,'QA-C')]); await s.runRows(true); check('successful Check does not clear unknown',()=>assert.equal(s.unresolvedWrite,true))
    app.unmount()
  }
  for (const [name,payload] of [
    ['missing row',[ok(1,'QA-A')]],
    ['duplicate row number',[ok(1,'QA-A'),ok(1,'QA-A')]],
    ['mismatched item',[ok(1,'QA-B'),ok(2,'QA-B')]],
    ['contradictory result',[{...ok(1,'QA-A'),result:1},ok(2,'QA-B')]],
    ['out of range',[ok(1,'QA-A'),ok(3,'QA-B')]],
  ]) {
    const {app,state:s}=mount(); fetchImpl=async()=>response(payload); await s.runRows(false)
    check(name+' marks all submitted rows unknown',()=>{assert.equal(s.unresolvedWrite,true);assert.ok(s.rows[0].uncertain && s.rows[1].uncertain);assert.equal(s.rows[0].locked,false)})
    app.unmount()
  }
  {
    const {app,state:s}=mount(); const old=redirects; fetchImpl=async()=>response([],401); await s.runRows(false)
    check('write 401 remains visible as unknown without navigation',()=>{assert.equal(s.unresolvedWrite,true);assert.equal(redirects,old)})
    app.unmount()
  }
  {
    const {app,state:s}=mount(); fetchImpl=async()=>{throw Error('check lost')}; await s.runRows(true)
    check('failed read-only Check does not set write unknown',()=>{assert.equal(s.unresolvedWrite,false);assert.equal(s.rows[0].uncertain,false);assert.equal(s.rows[0].selected,true)})
    app.unmount()
  }
  {
    const {app,state:s}=mount(); fetchImpl=async()=>response([ok(1,'QA-A')]); await s.runRows(true)
    check('malformed Check response does not set write unknown',()=>{assert.equal(s.unresolvedWrite,false);assert.equal(s.rows[0].checked,false)})
    app.unmount()
  }
  {
    const {app,state:s,props}=mount(); let resolve; fetchImpl=()=>new Promise(r=>{resolve=r}); const pending=s.runRows(false); await flush()
    check('busy locks synchronous reentry',()=>assert.equal(s.busy,true))
    const before=fetchCount; s.unselectAll(); s.selectedGridRows=[0]; s.removeSelectedRows(); await s.runRows(false)
    check('busy handlers preserve selection and suppress another fetch',()=>{assert.equal(fetchCount,before);assert.equal(s.rows.length,3);assert.equal(s.rows[0].selected,true)})
    props.currentUserNo='qa-b'; await vue.nextTick(); resolve(response([ok(1,'QA-A'),ok(2,'QA-B')])); await pending
    check('switch identity during request clears old rows and retains uncertainty',()=>{assert.equal(s.rows.length,0);assert.equal(s.unresolvedWrite,true);assert.equal(s.busy,false)})
    app.unmount()
  }
  {
    const {app,state:s,props}=mount(); let resolve; fetchImpl=()=>new Promise(r=>{resolve=r}); const old=redirects; const pending=s.runRows(true); await flush()
    props.apiBaseUrl='/other/'; await vue.nextTick(); resolve(response([],401)); await pending
    check('stale read 401 does not navigate new context',()=>{assert.equal(redirects,old);assert.equal(s.rows.length,0);assert.equal(s.unresolvedWrite,false)})
    app.unmount()
  }
  {
    const {app,state:s}=mount(); let resolve; fetchImpl=()=>new Promise(r=>{resolve=r}); const pending=s.runRows(false); await flush()
    s.rows[0].data.QCItemName='changed'; resolve(response([ok(1,'QA-A'),ok(2,'QA-B')])); await pending
    check('modified in-flight target rejects otherwise valid response',()=>{assert.equal(s.unresolvedWrite,true);assert.equal(s.rows[0].locked,false)})
    app.unmount()
  }
  {
    const {app,state:s,props}=mount(); const before=fetchCount; confirmImpl=()=>{props.currentUserNo='qa-b';return true}; await s.runRows(false); confirmImpl=()=>true
    check('identity change during confirm prevents dispatch',()=>{assert.equal(fetchCount,before);assert.equal(s.unresolvedWrite,false);assert.equal(s.rows.length,0)})
    app.unmount()
  }
  {
    const {app,state:s}=mount(); confirmImpl=()=>false; const before=fetchCount; await s.runRows(false); confirmImpl=()=>true
    check('cancelled confirmation is not sent',()=>{assert.equal(fetchCount,before);assert.equal(s.unresolvedWrite,false);assert.equal(s.rows[0].selected,true)})
    app.unmount()
  }
  {
    const {app,state:s}=mount(); fetchImpl=async()=>({ok:false,status:503,text:async()=>'{error}' }); await s.runRows(false)
    check('write 503 is unknown rather than definite failure',()=>assert.equal(s.unresolvedWrite,true));app.unmount()
  }
  {
    const {app,state:s}=mount(); fetchImpl=async()=>({ok:true,status:200,text:async()=>'{invalid json' }); await s.runRows(false)
    check('invalid write response JSON is unknown',()=>assert.equal(s.unresolvedWrite,true));app.unmount()
  }
  {
    const {app,state:s}=mount(); fetchImpl=async()=>({ok:true,status:200,text:async()=>{throw Error('body lost')} }); await s.runRows(false)
    check('lost response body is unknown',()=>assert.equal(s.unresolvedWrite,true));app.unmount()
  }
  {
    const {app,state:s}=mount(); let resolve; fetchImpl=()=>new Promise(r=>{resolve=r}); const pending=s.downloadTemplate(); await flush(); const before=fetchCount
    await s.runRows(false); check('template request blocks concurrent Save',()=>{assert.equal(s.busy,true);assert.equal(fetchCount,before)})
    resolve(response([],503)); await pending; check('template failure releases busy without unknown',()=>{assert.equal(s.busy,false);assert.equal(s.unresolvedWrite,false)});app.unmount()
  }
  {
    const {app,state:s,props}=mount(); let resolve; fetchImpl=()=>new Promise(r=>{resolve=r}); const old=redirects; const pending=s.downloadTemplate(); await flush()
    props.currentUserNo='qa-b'; await vue.nextTick(); resolve(response([],401)); await pending
    check('stale template 401 cannot redirect new identity',()=>{assert.equal(redirects,old);assert.equal(s.busy,false)});app.unmount()
  }
  {
    const shared='ymes-dev-mock:qc-attribute-item-import:v1', old='[{"legacy":"must-not-migrate"}]'
    storage.clear(); storage.set(shared,old); storageReads.length=0; storageWrites.length=0
    const {app,state:s,props}=mount('/fake/',true); s.loadDevSample()
    const akey='ymes-dev-mock:qc-attribute-item-import:v2:'+encodeURIComponent(JSON.stringify(['qa-a','/fake/']))
    check('DEV sample ignores old shared key and does not write it',()=>{assert.equal(s.rows.length,3);assert.ok(!storageReads.includes(shared));assert.equal(storage.get(shared),old)})
    s.rows[0].data.QCItemName='qa-a private fixture'; s.rows[0].selected=true; await s.runRows(true)
    check('DEV A saves only scoped v2 fixture',()=>{assert.ok(storage.has(akey));assert.equal(storage.get(shared),old)})
    props.currentUserNo='qa-b'; await vue.nextTick(); s.loadDevSample()
    check('switch user clears rows and loads independent seed',()=>{assert.equal(s.rows.length,3);assert.notEqual(s.rows[0].data.QCItemName,'qa-a private fixture')})
    s.rows[0].data.QCItemName='qa-b private fixture'; s.rows[0].selected=true; await s.runRows(true)
    const bkey='ymes-dev-mock:qc-attribute-item-import:v2:'+encodeURIComponent(JSON.stringify(['qa-b','/fake/']))
    check('distinct users use different scoped values',()=>{assert.notEqual(akey,bkey);assert.ok(storage.get(bkey).includes('qa-b private fixture'));assert.ok(storage.get(akey).includes('qa-a private fixture'))})
    props.currentUserNo='qa-a'; await vue.nextTick(); s.loadDevSample(); check('returning to same user restores its own v2 fixture',()=>assert.equal(s.rows[0].data.QCItemName,'qa-a private fixture'))
    props.apiBaseUrl='/other/'; await vue.nextTick(); s.loadDevSample(); check('different API environment does not load old fixture',()=>assert.notEqual(s.rows[0].data.QCItemName,'qa-a private fixture'))
    props.currentUserNo='  '; await vue.nextTick(); const reads=storageReads.length,writes=storageWrites.length,before=fetchCount; s.loadDevSample(); await s.runRows(false)
    check('empty DEV identity cannot read/write or fall through to production',()=>{assert.equal(s.rows.length,0);assert.equal(storageReads.length,reads);assert.equal(storageWrites.length,writes);assert.equal(fetchCount,before)})
    props.currentUserNo='qa-a'; props.developmentPreview=false; await vue.nextTick(); const n=storageReads.length; s.loadDevSample()
    check('DEV off cannot load DEV data',()=>{assert.equal(s.rows.length,0);assert.equal(storageReads.length,n);assert.equal(storage.get(shared),old)})
    app.unmount()
  }
  {
    storage.clear(); const key='ymes-dev-mock:qc-attribute-item-import:v2:'+encodeURIComponent(JSON.stringify(['qa-a','/fake/']))
    storage.set(key,'{"corrupt":true}'); const {app,state:s}=mount('/fake/',true); const before=storageWrites.length; s.loadDevSample(); await s.runRows(false)
    check('corrupt scoped fixture fails closed and preserves original',()=>{assert.equal(s.rows.length,0);assert.equal(storage.get(key),'{"corrupt":true}');assert.equal(storageWrites.length,before);assert.ok(s.error)})
    app.unmount()
  }
  {
    storage.clear(); const {app,state:s}=mount('/fake/',true); s.loadDevSample(); s.rows[0].selected=true
    const key='ymes-dev-mock:qc-attribute-item-import:v2:'+encodeURIComponent(JSON.stringify(['qa-a','/fake/'])); storage.set(key,'changed by other tab')
    await s.runRows(false)
    check('changed storage blocks save before UI success',()=>{assert.equal(storage.get(key),'changed by other tab');assert.equal(s.rows[0].locked,false);assert.ok(s.error)})
    app.unmount()
  }
  {
    storage.clear(); const {app,state:s}=mount('/fake/',true); s.loadDevSample(); s.rows[0].selected=true; storageWriteFails=true; await s.runRows(false); storageWriteFails=false
    check('storage failure does not report DEV success',()=>{assert.equal(s.rows[0].locked,false);assert.ok(s.error)})
    app.unmount()
  }
  {
    storage.clear(); const {app,state:s,props}=mount('/fake/',true); s.loadDevSample(); s.rows[0].selected=true; const before=storageWrites.length
    confirmImpl=()=>{props.currentUserNo='qa-b';return true}; await s.runRows(false); confirmImpl=()=>true
    check('DEV identity switch during confirmation does not save old draft',()=>{assert.equal(storageWrites.length,before);assert.equal(s.rows.length,0)})
    app.unmount()
  }
  {
    const key='ymes-dev-mock:qc-attribute-item-import:v2:'+encodeURIComponent(JSON.stringify(['qa-a','/fake/']))
    const helper=mount('/fake/',true); const good=JSON.parse(JSON.stringify(helper.state.makeRow(helper.state.emptyData()))); helper.app.unmount()
    const badRows=[['null row','[null]'],['missing data',JSON.stringify([{...good,data:undefined}])],['wrong field type',JSON.stringify([{...good,selected:'true'}])],['duplicate id',JSON.stringify([good,good])],['empty raw','']]
    for (const [label,raw] of badRows) {
      storage.clear(); storage.set(key,raw); const {app,state:s}=mount('/fake/',true); const writes=storageWrites.length; s.loadDevSample()
      check(label+' refuses load without overwriting',()=>{assert.equal(s.rows.length,0);assert.equal(storage.get(key),raw);assert.equal(storageWrites.length,writes);assert.ok(s.error)})
      app.unmount()
    }
  }
  {
    storage.clear(); const key='ymes-dev-mock:qc-attribute-item-import:v2:'+encodeURIComponent(JSON.stringify(['qa-a','/fake/']))
    const {app,state:s}=mount('/fake/',true); s.loadDevSample(); s.rows[0].selected=true; storage.set(key,'[null]'); await s.runRows(true)
    check('external corruption after load blocks DEV check and preserves raw',()=>{assert.equal(storage.get(key),'[null]');assert.equal(s.rows[0].checked,false);assert.ok(s.error)})
    app.unmount()
  }
  {
    storage.clear(); const key='ymes-dev-mock:qc-attribute-item-import:v2:'+encodeURIComponent(JSON.stringify(['qa-a','/fake/']))
    storage.set(key,'[null]'); const {app,state:s}=mount('/fake/',true); let reads=0; const writes=storageWrites.length
    const input={value:'synthetic.csv',files:[{name:'synthetic.csv',text:async()=>{reads++;return 'QCItemNo\nQA-A'}}]}
    await s.handleFile({target:input})
    check('direct CSV import rejects corrupt scoped value before reading file',()=>{assert.equal(reads,0);assert.equal(storage.get(key),'[null]');assert.equal(storageWrites.length,writes);assert.equal(s.rows.length,0);assert.ok(s.error)})
    app.unmount()
  }
  {
    storage.clear(); const key='ymes-dev-mock:qc-attribute-item-import:v2:'+encodeURIComponent(JSON.stringify(['qa-a','/fake/']))
    const {app,state:s}=mount('/fake/',true); s.loadDevSample(); s.rows[0].selected=true; storage.set(key,'[null]'); await s.runRows(false)
    check('external corruption after load blocks DEV Save and preserves raw',()=>{assert.equal(storage.get(key),'[null]');assert.equal(s.rows[0].locked,false);assert.ok(s.error)})
    app.unmount()
  }
  console.log(`PASS ${count} synthetic checks; source SHA-256 ${sha}`)
}
main().catch(e=>{console.error(e);process.exitCode=1})
