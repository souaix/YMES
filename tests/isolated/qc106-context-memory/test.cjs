const assert = require('node:assert/strict')
const { createHash } = require('node:crypto')
const { readFileSync } = require('node:fs')
const { createRequire } = require('node:module')
const path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..'), req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/QcReasonBasisMaster.vue'))
const sha = createHash('sha256').update(bytes).digest('hex')
assert.ok(['a477b20b2daaeb41caf0dfc2e4c4e6fc54cc1bbcea3b84947566e91f389a1cf9','43ca16bb0ad4ed2abaeccdf9f4d60b36e97b38cf31c23c2fbdceec8f1552040b'].includes(sha), `unexpected QC106 source SHA: ${sha}`)
let source = bytes.toString('utf8').replaceAll('import.meta.env.DEV', 'true').replaceAll('import.meta.env.BASE_URL', '"/YMES/"')
const parsed = parse(source); assert.equal(parsed.errors.length, 0)
const compiled = compileScript(parsed.descriptor, { id: 'qc106-context' })
const js = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
let impl, calls = [], redirects = 0, storageWrites = 0
const store = new Map()
const fetch = (url, init = {}) => { assert.equal(new URL(url).origin, 'http://qc106.synthetic'); calls.push({url:String(url),method:init.method || 'GET'}); return impl(String(url), init) }
const window = { confirm: () => true, localStorage: { getItem:k=>store.get(k) ?? null, setItem:(k,v)=>{store.set(k,String(v));storageWrites++} }, location: { origin: 'http://qc106.synthetic', assign() { redirects++ } } }
const context = { exports: {}, require: n => n === 'vue' ? vue : (()=>{throw Error('unexpected module '+n)})(), fetch, URL, URLSearchParams, Headers, FormData, structuredClone, window, console }
vm.runInNewContext(js, context, { timeout: 5000 })
const component=context.exports.default; component.render=()=>null
const renderer=vue.createRenderer({createElement:()=>({}),createText:()=>({}),createComment:()=>({}),setText(){},setElementText(){},parentNode(){return null},nextSibling(){return null},insert(){},remove(){},patchProp(){}})
const response = (value = {}, status = 200) => ({ status, ok:status>=200&&status<300, json:async()=>value })
function row(no) { return {reasonNo:no,reasonName:'synthetic',reasonLevel:0,reasonType:0,reasonSubType:null,description:null,creator:'QA',createDate:null,issueState:0,dataStamp:0,reviser:null,reviseDate:null} }
function deferred(){let resolve;const promise=new Promise(r=>resolve=r);return {promise,resolve}}
async function flush(){for(let i=0;i<6;i++){await Promise.resolve();await vue.nextTick()}}
async function mount(){
  store.clear(); storageWrites=0; calls=[]; impl=async()=>response([])
  const props=vue.reactive({apiBaseUrl:'/one/',currentUserNo:'QA-A',developmentPreview:false})
  const app=renderer.createApp({render:()=>vue.h(component,props)});app.mount({}); for(let i=0;i<10;i++)await flush()
  const s=app._instance.subTree.component.setupState
  s.rows=[row('QA-A'),row('QA-B')];s.selectedKeys=['QA-A','QA-B'];calls=[]
  return {app,s,props}
}
let pass=0,fail=0
async function check(name,fn){try{await fn();pass++;console.log('PASS '+name)}catch(e){fail++;console.error('FAIL '+name+': '+e.message)}}
async function main(){
  for(const op of ['removeSelected','approveSelected']) for(const change of ['user','base','environment','unmount']) await check(op+' stops after '+change,async()=>{
    const {app,s,props}=await mount();const first=deferred();let writes=0
    impl=async(url,init)=>{if(init.method){writes++;return writes===1?first.promise:response({},204)}return response([])}
    const pending=s[op]();await flush();assert.equal(writes,1)
    if(change==='user')props.currentUserNo='QA-B'
    if(change==='base')props.apiBaseUrl='/two/'
    if(change==='environment')props.developmentPreview=true
    if(change==='unmount')app.unmount();else await flush()
    if(change!=='unmount'){assert.equal(s.requiresCheck,true);s.acknowledgeCheck();assert.equal(s.requiresCheck,true,'cannot clear while request is pending')}
    const before=storageWrites;first.resolve(response({},204));await pending;await flush()
    assert.equal(writes,1,'must not send another write')
    assert.equal(storageWrites,before,'must not write to a newly selected DEV context')
    if(change!=='unmount')app.unmount()
  })
  for(const op of ['removeSelected','approveSelected']) await check(op+' completes two successful writes and refreshes',async()=>{
    const {app,s}=await mount();impl=async(url,init)=>init.method?response({},204):response([])
    await s[op]();assert.equal(calls.filter(c=>c.method!=='GET').length,2);assert.equal(s.requiresCheck,false);assert.match(s.notice,/2/);app.unmount()
  })
  for(const op of ['removeSelected','approveSelected']) await check(op+' lost second response blocks resend and reports first',async()=>{
    const {app,s}=await mount();let writes=0
    impl=async(url,init)=>{if(init.method){writes++;if(writes===2)throw Error('synthetic network loss');return response({},204)}return response([])}
    await s[op]();assert.equal(writes,2);assert.equal(s.requiresCheck,true);assert.match(s.errorMessage,/結果可能不明/);assert.match(s.errorMessage,/前 1 筆已完成/)
    s.rows=[row('QA-A'),row('QA-B')];s.selectedKeys=['QA-A','QA-B'];await s[op]();assert.equal(writes,2);app.unmount()
  })
  for(const op of ['removeSelected','approveSelected']) await check(op+' confirmed writes then failed refresh reports confirmed and blocks',async()=>{
    const {app,s}=await mount();let writes=0
    impl=async(url,init)=>{if(init.method){writes++;return response({},204)}throw Error('synthetic refresh loss')}
    await s[op]();assert.equal(writes,2);assert.equal(s.requiresCheck,true);assert.match(s.errorMessage,/前 2 筆已完成.*重新查詢失敗/);app.unmount()
  })
  await check('stale 401 after identity switch does not redirect or resume',async()=>{
    const {app,s,props}=await mount();const first=deferred();let writes=0;const before=redirects
    impl=async(url,init)=>{if(init.method){writes++;return first.promise}return response([])}
    const pending=s.removeSelected();await flush();props.currentUserNo='QA-B';await flush();first.resolve(response({},401));await pending
    assert.equal(writes,1);assert.equal(redirects,before);assert.equal(s.requiresCheck,true);app.unmount()
  })
  await check('acknowledgement requires confirmation after pending write settles',async()=>{
    const {app,s}=await mount();impl=async(url,init)=>{if(init.method)throw Error('lost');return response([])}
    await s.removeSelected();assert.equal(s.requiresCheck,true);window.confirm=()=>false;s.acknowledgeCheck();assert.equal(s.requiresCheck,true)
    window.confirm=()=>true;s.acknowledgeCheck();assert.equal(s.requiresCheck,false);app.unmount()
  })
  for(const change of ['user','base','environment','unmount']) await check('single edit ignores stale response after '+change,async()=>{
    const {app,s,props}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();s.editor.reasonName='Updated'
    const first=deferred();let writes=0;const before=redirects
    impl=async(url,init)=>{if(init.method){writes++;return first.promise}return response([])}
    const pending=s.save(true);await flush();assert.equal(writes,1)
    if(change==='user')props.currentUserNo='QA-B'
    if(change==='base')props.apiBaseUrl='/two/'
    if(change==='environment')props.developmentPreview=true
    if(change==='unmount')app.unmount();else await flush()
    first.resolve(response({},401));await pending;await flush();assert.equal(redirects,before);assert.equal(writes,1)
    if(change!=='unmount'){assert.equal(s.requiresCheck,true);assert.equal(s.editorMode,null);assert.equal(s.rows.length,0);app.unmount()}
  })
  await check('single edit lost reply blocks another write',async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();s.editor.reasonName='Updated';let writes=0
    impl=async(url,init)=>{if(init.method){writes++;throw Error('synthetic network loss')}return response([])}
    await s.save(true);assert.equal(s.requiresCheck,true);assert.match(s.editorError,/結果可能不明/);await s.save(true);assert.equal(writes,1);app.unmount()
  })
  await check('single edit success followed by failed refresh reports success and blocks retry',async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();s.editor.reasonName='Updated';let writes=0
    impl=async(url,init)=>{if(init.method){writes++;return response({},204)}throw Error('synthetic refresh loss')}
    await s.save(true);assert.equal(s.requiresCheck,true);assert.match(s.editorError,/資料已儲存.*重新查詢失敗/);await s.save(true);assert.equal(writes,1);app.unmount()
  })
  await check('unmount during initial lookup does not launch a subsequent read',async()=>{
    const first=deferred();calls=[];impl=async()=>first.promise;const before=redirects
    const props=vue.reactive({apiBaseUrl:'/one/',currentUserNo:'QA-A',developmentPreview:false})
    const app=renderer.createApp({render:()=>vue.h(component,props)});app.mount({});await flush();assert.equal(calls.length,1)
    app.unmount();first.resolve(response({},401));await flush();assert.equal(calls.length,1);assert.equal(redirects,before)
  })
  await check('delayed edit cannot be closed, retargeted or replaced',async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();s.editor.reasonName='Updated'
    const first=deferred();let writes=0
    impl=async(url,init)=>{if(init.method){writes++;return first.promise}return response([{...row('QA-A'),dataStamp:1},row('QA-B')])}
    const pending=s.save(true);await flush();assert.equal(writes,1)
    s.closeEditor();s.setActive(row('QA-B'));s.toggleSelected(row('QA-B'));s.openAdd();s.openCopy();s.setIssueState(2);s.query()
    assert.equal(s.editorMode,'edit');assert.equal(s.editor.reasonNo,'QA-A');assert.equal(s.activeKey,'QA-A');assert.equal(s.issueState,0)
    first.resolve(response({},204));await pending;assert.equal(s.sourceRow.reasonNo,'QA-A');assert.equal(s.sourceRow.dataStamp,1);app.unmount()
  })
  await check('successful edit with missing exact row cannot switch target to another row',async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();s.editor.reasonName='Updated';let writes=0
    impl=async(url,init)=>{if(init.method){writes++;return response({},204)}return response([row('QA-B')])}
    await s.save(true);assert.equal(s.requiresCheck,true);assert.match(s.editorError,/已儲存/);assert.equal(s.sourceRow.reasonNo,'QA-A');await s.save(true);assert.equal(writes,1)
    s.acknowledgeCheck();assert.equal(s.editorMode,null);assert.equal(s.rows.length,0);assert.equal(s.activeKey,'');app.unmount()
  })
  for(const rows of [[row('qa-a')],[row('QA-A'),row('QA-A')],[{...row('QA-A'),issueState:2}],[{...row('QA-A'),dataStamp:undefined}]]) await check('edit refuses non-unique, case-shifted, stale-state or missing-version result '+JSON.stringify(rows),async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();let writes=0
    impl=async(url,init)=>{if(init.method){writes++;return response({},204)}return response(rows)}
    await s.save(true);assert.equal(s.requiresCheck,true);assert.equal(s.sourceRow.reasonNo,'QA-A');await s.save(true);assert.equal(writes,1);app.unmount()
  })
  await check('old subtype lookup cannot replace new editor lookup or end its busy state',async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'},{value:1,label:'Synthetic 1'}];s.activeKey='QA-A';s.openEdit()
    const first=deferred(),second=deferred();let n=0
    impl=async(url)=>url.includes('subtype-options')?(++n===1?first.promise:second.promise):response([])
    const p1=s.openSubtypeLookup();await flush();s.lookupOpen=false;s.closeEditor();s.activeKey='QA-B';s.openEdit();s.editor.reasonType=1
    const p2=s.openSubtypeLookup();await flush();first.resolve(response([{reasonType:0,reasonSubType:'OLD',reasonSubTypeName:'old'}]));await p1
    assert.equal(s.lookupBusy,true);assert.equal(s.subtypeOptions.length,0)
    second.resolve(response([{reasonType:1,reasonSubType:'NEW',reasonSubTypeName:'new'}]));await p2
    assert.equal(s.subtypeOptions[0].reasonSubType,'NEW');app.unmount()
  })
  await check('reason type change invalidates a delayed subtype lookup',async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'},{value:1,label:'Synthetic 1'}];s.activeKey='QA-A';s.openEdit()
    const first=deferred();impl=async()=>first.promise;const p=s.openSubtypeLookup();await flush()
    s.editor.reasonType=1;s.changeReasonType();first.resolve(response([{reasonType:0,reasonSubType:'OLD',reasonSubTypeName:'old'}]));await p
    assert.equal(s.subtypeOptions.length,0);app.unmount()
  })
  await check('closed stale subtype lookup 401 does not redirect',async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();const before=redirects
    const first=deferred();impl=async()=>first.promise;const p=s.openSubtypeLookup();await flush();s.lookupOpen=false;s.closeEditor()
    first.resolve(response({},401));await p;assert.equal(redirects,before);app.unmount()
  })
  await check('reopened same-editor lookup rejects prior 401 and stale selection',async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();const before=redirects
    const a=deferred(),b=deferred();let n=0;impl=async()=>++n===1?a.promise:b.promise
    const p1=s.openSubtypeLookup();await flush();s.closeLookup();const p2=s.openSubtypeLookup();await flush()
    a.resolve(response({},401));await p1;assert.equal(redirects,before);assert.equal(s.lookupBusy,true)
    b.resolve(response([{reasonType:0,reasonSubType:'NEW',reasonSubTypeName:'new'}]));await p2
    s.selectSubtype({reasonType:0,reasonSubType:'STALE',reasonSubTypeName:'stale'});assert.equal(s.editor.reasonSubType,'')
    s.selectSubtype(s.subtypeOptions[0]);assert.equal(s.editor.reasonSubType,'NEW');assert.equal(s.lookupOpen,false);app.unmount()
  })
  await check('changing type away and back invalidates prior lookup',async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'A'},{value:1,label:'B'}];s.activeKey='QA-A';s.openEdit()
    const a=deferred();impl=async()=>a.promise;const p=s.openSubtypeLookup();await flush()
    s.editor.reasonType=1;s.changeReasonType();s.editor.reasonType=0;s.changeReasonType()
    a.resolve(response([{reasonType:0,reasonSubType:'OLD',reasonSubTypeName:'old'}]));await p;assert.equal(s.subtypeOptions.length,0);app.unmount()
  })
  await check('only the newest overlapping result list can update rows or loading',async()=>{
    const {app,s}=await mount();const a=deferred(),b=deferred();let n=0;impl=async()=>++n===1?a.promise:b.promise
    const p1=s.refresh();const p2=s.refresh();a.resolve(response([row('OLD')]));await p1
    assert.equal(s.loading,true);assert.notEqual(s.rows[0]?.reasonNo,'OLD');b.resolve(response([row('NEW')]));await p2
    assert.equal(s.rows[0].reasonNo,'NEW');assert.equal(s.loading,false);app.unmount()
  })
  await check('older ReasonType lookup cannot overwrite newer options',async()=>{
    const {app,s}=await mount();const a=deferred(),b=deferred();let n=0;impl=async()=>++n===1?a.promise:b.promise
    const p1=s.loadReasonTypes();const p2=s.loadReasonTypes();b.resolve(response([{value:1,label:'NEW'}]));await p2
    a.resolve(response([{value:0,label:'OLD'}]));await p1;assert.equal(s.reasonTypes[0].label,'NEW');app.unmount()
  })
  await check('manual query is blocked while initial ReasonType lookup is pending',async()=>{
    const a=deferred();calls=[];impl=async(url)=>url.includes('reason-types')?a.promise:response([])
    const props=vue.reactive({apiBaseUrl:'/one/',currentUserNo:'QA-A',developmentPreview:false})
    const app=renderer.createApp({render:()=>vue.h(component,props)});app.mount({});await flush()
    const s=app._instance.subTree.component.setupState;assert.equal(calls.length,1);s.query();await flush();assert.equal(calls.length,1)
    a.resolve(response([{value:0,label:'initial'}]));await flush();assert.equal(calls.length,2);app.unmount()
  })
  for(const method of ['refresh','loadReasonTypes']) await check(method+' stale 401 does not redirect or invalidate newer request',async()=>{
    const {app,s}=await mount();const a=deferred(),b=deferred();let n=0;const before=redirects;impl=async()=>++n===1?a.promise:b.promise
    const p1=s[method](),p2=s[method]();a.resolve(response({},401));await p1;assert.equal(redirects,before)
    if(method==='refresh')assert.equal(s.loading,true)
    b.resolve(response(method==='refresh'?[row('NEW')]:[{value:0,label:'NEW'}]));await p2
    if(method==='refresh')assert.equal(s.rows[0].reasonNo,'NEW');else assert.equal(s.reasonTypes[0].label,'NEW')
    app.unmount()
  })
  console.log(`${pass} passed, ${fail} failed; source SHA-256 ${sha}`);if(fail)process.exitCode=1
}
main().catch(e=>{console.error(e);process.exitCode=1})
