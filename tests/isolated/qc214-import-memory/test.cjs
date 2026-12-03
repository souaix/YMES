const assert = require('node:assert/strict')
const { createHash } = require('node:crypto')
const { readFileSync } = require('node:fs')
const { createRequire } = require('node:module')
const path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..')
const req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/QcVariableItemImport.vue'))
const sha = createHash('sha256').update(bytes).digest('hex')
assert.ok(['8c3d44055cbdb5a544d764f01149130007c1148b94ebf246aa13a740a539e463', '18a746ba51d6df61d9c1511f7f6ada00c8512cc68d87803e1f49c21084fbf87b'].includes(sha), `unexpected component SHA ${sha}`)
let source = bytes.toString('utf8')
assert.equal((source.match(/import\.meta\.env\.DEV/g) || []).length, 1)
assert.equal((source.match(/import\.meta\.env\.BASE_URL/g) || []).length, 2)
source = source.replaceAll('import.meta.env.DEV', 'true').replaceAll('import.meta.env.BASE_URL', '"/YMES/"')
const parsed = parse(source); assert.equal(parsed.errors.length, 0)
const compiled = compileScript(parsed.descriptor, { id: 'qc214' })
const js = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
let fetchImpl, fetchCount = 0, confirmImpl = () => true, redirects = 0, downloads = 0
const fakeFetch = (url, options) => { assert.ok(String(url).startsWith('http://qc214.synthetic/'), 'unexpected network target'); fetchCount++; return fetchImpl(String(url), options) }
const fakeWindow = { confirm: message => confirmImpl(message), location: { origin: 'http://qc214.synthetic', assign: () => { redirects++ } } }
const workbook = { createXlsxTemplate() { throw Error('unused') }, parseFirstWorksheetXlsx() { throw Error('unused') }, parseMaterialCsv() { return [['QCItemNo','QCItemName','LotIsVaild','PlanNo','SampleSize','SpecLineType','ChartType','LimitLotNum'],['QA-CSV','Example','0','DEV-PLAN-LOT','2','0','0','1']] } }
const storage = new Map()
class SyntheticURL extends URL {}
SyntheticURL.createObjectURL = () => 'blob:synthetic'
SyntheticURL.revokeObjectURL = () => {}
class SyntheticFormData { append() {} }
const document = { createElement(tag) { assert.equal(tag, 'a'); return { click() { downloads++ } } } }
const context = { exports: {}, require: name => name === 'vue' ? vue : name === './materialImportWorkbook' ? workbook : (() => { throw Error('unexpected module '+name) })(), fetch: fakeFetch, window: fakeWindow, URL: SyntheticURL, FormData: SyntheticFormData, document, console, localStorage: { getItem(key) { return storage.has(key) ? storage.get(key) : null }, setItem(key,value) { storage.set(key,String(value)) } } }
vm.runInNewContext(js, context, { timeout: 5000 })
const component = context.exports.default; component.render = () => null
const renderer = vue.createRenderer({ createElement: () => ({}), createText: () => ({}), createComment: () => ({}), setText() {}, setElementText() {}, parentNode() { return null }, nextSibling() { return null }, insert() {}, remove() {}, patchProp() {} })
let count = 0
function check(name, fn) { fn(); count++; console.log('PASS '+name) }
function response(rows, status=200) { return { ok: status >= 200 && status < 300, status, text: async () => JSON.stringify({ rows }) } }
function ok(rowNo, qcItemNo) { return { rowNo, qcItemNo, succeeded: true, result: 0, execute: 'success' } }
function fail(rowNo, qcItemNo) { return { rowNo, qcItemNo, succeeded: false, result: 1, execute: '合成驗證錯誤' } }
function mount(apiBaseUrl='/fake/') {
  const props=vue.reactive({ apiBaseUrl, currentUserNo:'qa-a', developmentPreview:false })
  const app=renderer.createApp({ render:()=>vue.h(component,props) }); app.mount({})
  const state=app._instance.subTree.component.setupState
  for (const id of ['QA-A','QA-B','QA-C']) { const row=state.makeRow(state.normalizeData({ QCItemNo:id })); row.selected=id!=='QA-C'; state.rows.push(row) }
  return { app, state, props }
}
async function flush() { await Promise.resolve(); await vue.nextTick(); await Promise.resolve(); await vue.nextTick() }
async function main() {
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
    const {app,state:s}=mount(); let resolve; const old=redirects
    fetchImpl=()=>new Promise(r=>{resolve=r}); const pending=s.runRows(true); await flush(); app.unmount(); resolve(response([],401)); await pending
    check('unmounted Check 401 cannot redirect',()=>assert.equal(redirects,old))
  }
  {
    const {app,state:s}=mount(); let resolve; const old=redirects
    fetchImpl=()=>new Promise(r=>{resolve=r}); const pending=s.handleFile({target:{files:[{name:'synthetic.csv'}],value:''}}); await flush(); app.unmount(); resolve(response([],401)); await pending
    check('unmounted preview 401 cannot redirect',()=>assert.equal(redirects,old))
  }
  {
    const {app,state:s}=mount(); let resolve; const old=redirects
    fetchImpl=()=>new Promise(r=>{resolve=r}); const pending=s.downloadTemplate(); await flush(); app.unmount(); resolve(response([],401)); await pending
    check('unmounted template 401 cannot redirect',()=>assert.equal(redirects,old))
  }
  {
    const {app,state:s}=mount(); let resolve; const old=downloads
    fetchImpl=()=>new Promise(r=>{resolve=r}); const pending=s.downloadTemplate(); await flush(); app.unmount()
    resolve({ok:true,status:200,headers:{get:()=>''},blob:async()=>({})}); await pending
    check('unmounted template success cannot download',()=>assert.equal(downloads,old))
  }
  {
    const {app,state:s}=mount(); let resolveBlob, markStarted; const old=downloads
    const started=new Promise(resolve=>{markStarted=resolve})
    fetchImpl=async()=>({ok:true,status:200,headers:{get:()=>''},blob:()=>{markStarted();return new Promise(r=>{resolveBlob=r})}})
    const pending=s.downloadTemplate(); await started; app.unmount(); resolveBlob({}); await pending
    check('unmounted while reading template body cannot download',()=>assert.equal(downloads,old))
  }
  {
    const {app,state:s}=mount(); const old=downloads
    fetchImpl=async()=>({ok:true,status:200,headers:{get:()=>''},blob:async()=>({})})
    await s.downloadTemplate()
    check('active component can still download template',()=>assert.equal(downloads,old+1));app.unmount()
  }
  {
    const {app,state:s}=mount(); const data=s.normalizeData({QCItemNo:'QA-X', QCItemName:'Synthetic', LotIsVaild:'0', PlanNo:'DEV-PLAN-WAFER', SampleSize:'1', SpecLineType:'0', ComponentCollect:'1', CalType:'0', ChartType:'2', LimitLotNum:'1'})
    check('variable-specific fields and permitted component combination remain',()=>{assert.equal(data.SampleSize,'1');assert.equal(data.FactorSpec,'');assert.equal(s.validateDemoRow(data),'')})
    data.ChartType='0'; check('variable chart and sample pairing remains validated',()=>assert.ok(s.validateDemoRow(data).includes('SampleSize=1')))
    app.unmount()
  }
  {
    const {app,state:s}=mount(); let captured
    s.rows[0].data.SampleSize='1'; s.rows[0].data.ChartType='2'; s.rows[0].data.FactorSpec='PRODUCT'
    fetchImpl=async(url,options)=>{captured={url,body:JSON.parse(options.body)};return response([ok(1,'QA-A'),ok(2,'QA-B')])}
    await s.runRows(false)
    check('Save uses variable endpoint',()=>assert.ok(captured.url.endsWith('/api/qc/variable-item-import/import')))
    check('Save retains variable fields',()=>{assert.equal(captured.body.rows[0].SampleSize,'1');assert.equal(captured.body.rows[0].ChartType,'2');assert.equal(captured.body.rows[0].FactorSpec,'PRODUCT')})
    app.unmount()
  }
  {
    storage.clear()
    const key=(user,base='/fake/')=>'ymes-dev-mock:qc-variable-item-import:v2:'+encodeURIComponent(JSON.stringify([user,base]))
    const legacy='ymes-dev-mock:qc-variable-item-import:v1', a=key('qa-a'), b=key('qa-b')
    storage.set(legacy,'legacy-private-data')
    const {app,state:s,props}=mount(); props.developmentPreview=true; await vue.nextTick(); s.loadDevSample()
    check('first user gets own seed without touching legacy',()=>{assert.equal(s.rows.length,3);assert.ok(storage.has(a));assert.equal(storage.get(legacy),'legacy-private-data')})
    s.rows[0].data.QCItemName='QA-A private imported fixture'; s.writeMockRows(s.rows)
    props.currentUserNo='qa-b'; await vue.nextTick()
    check('switching user clears visible rows',()=>assert.equal(s.rows.length,0))
    s.loadDevSample()
    check('second user gets independent seed',()=>{assert.ok(storage.has(b));assert.notEqual(s.rows[0].data.QCItemName,'QA-A private imported fixture');assert.equal(storage.get(legacy),'legacy-private-data')})
    props.currentUserNo='qa-a'; await vue.nextTick(); s.loadDevSample()
    check('first user can reload own fixture',()=>assert.equal(s.rows[0].data.QCItemName,'QA-A private imported fixture'))
    props.apiBaseUrl='/other/'; await vue.nextTick(); s.loadDevSample()
    check('changing API base loads independent seed',()=>{assert.ok(storage.has(key('qa-a','/other/')));assert.notEqual(s.rows[0].data.QCItemName,'QA-A private imported fixture')})
    props.currentUserNo=''; await vue.nextTick(); s.loadDevSample()
    check('empty user cannot load fixture or create key',()=>{assert.equal(s.rows.length,0);assert.ok(s.error.includes('登入使用者'));assert.equal(storage.size,4)})
    storage.set(b,'malformed-existing'); props.apiBaseUrl='/fake/'; props.currentUserNo='qa-b'; await vue.nextTick(); s.loadDevSample()
    check('unreadable existing fixture is not overwritten',()=>{assert.equal(storage.get(b),'malformed-existing');assert.equal(s.rows.length,0);assert.ok(s.error.includes('無法讀寫'))})
    const valid=JSON.parse(storage.get(a))[0]
    for (const [label,raw] of [['null row','[null]'],['missing data','[{}]'],['wrong data type',JSON.stringify([{...valid,data:{...valid.data,SampleSize:1}}])],['duplicate ids',JSON.stringify([valid,valid])]]) {
      storage.set(b,raw); s.loadDevSample()
      check(label+' fixture is rejected without overwrite',()=>{assert.equal(storage.get(b),raw);assert.equal(s.rows.length,0);assert.ok(s.error.includes('無法讀寫'))})
    }
    storage.set(b,JSON.stringify([valid])); s.loadDevSample()
    check('valid fixture loads after invalid data is repaired',()=>{assert.equal(s.rows.length,1);assert.equal(s.rows[0].data.QCItemName,'QA-A private imported fixture');assert.equal(s.error,'')})
    storage.set(b,'[null]'); s.loadDevSample()
    check('corruption after loading clears old visible rows without overwrite',()=>{assert.equal(storage.get(b),'[null]');assert.equal(s.rows.length,0);assert.ok(s.error.includes('無法讀寫'))})
    await s.handleFile({target:{files:[{name:'qa.csv',text:async()=> 'synthetic csv'}],value:''}})
    s.rows[0].selected=true; await s.runRows(true)
    check('CSV Check refuses corrupt existing storage without success mutation',()=>{assert.equal(storage.get(b),'[null]');assert.equal(s.rows[0].checked,false);assert.equal(s.rows[0].locked,false);assert.ok(s.error);assert.equal(s.notice,'')})
    await s.runRows(false)
    check('CSV Save refuses corrupt existing storage without success mutation',()=>{assert.equal(storage.get(b),'[null]');assert.equal(s.rows[0].checked,false);assert.equal(s.rows[0].locked,false);assert.ok(s.error);assert.equal(s.notice,'')})
    app.unmount()
  }
  console.log(`PASS ${count} synthetic checks; source SHA-256 ${sha}`)
}
main().catch(e=>{console.error(e);process.exitCode=1})
