const assert = require('node:assert/strict')
const { createHash } = require('node:crypto')
const { readFileSync } = require('node:fs')
const { createRequire } = require('node:module')
const path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..'), req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/QcReasonSubTypeMaster.vue'))
const sha = createHash('sha256').update(bytes).digest('hex')
assert.ok(['24c22f8c260b0ddeb39d937ced2994f717b1f16d5cff1ce1b581724fd9f124d8','d5a722a55bf74f191d3b73c20abb2c772bf3c8553f85603fb5acd8f6588403d0'].includes(sha), `unexpected QC105 source SHA: ${sha}`)
let source = bytes.toString('utf8').replaceAll('import.meta.env.DEV', 'true').replaceAll('import.meta.env.BASE_URL', '"/YMES/"')
const parsed = parse(source); assert.equal(parsed.errors.length, 0)
const compiled = compileScript(parsed.descriptor, { id: 'qc105-context' })
const js = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
let impl, calls = [], redirects = 0, storageWrites = 0
const store = new Map()
const fetch = (url, init = {}) => { assert.equal(new URL(url).origin, 'http://qc105.synthetic'); calls.push({url:String(url),method:init.method || 'GET',body:init.body}); return impl(String(url), init) }
const window = { confirm: () => true, localStorage: { getItem:k=>store.get(k) ?? null, setItem:(k,v)=>{store.set(k,String(v));storageWrites++} }, location: { origin: 'http://qc105.synthetic', assign() { redirects++ } } }
const context = { exports: {}, require: n => n === 'vue' ? vue : (()=>{throw Error('unexpected module '+n)})(), fetch, URL, URLSearchParams, Headers, FormData, structuredClone, window, console }
vm.runInNewContext(js, context, { timeout: 5000 })
const component=context.exports.default; component.render=()=>null
const renderer=vue.createRenderer({createElement:()=>({}),createText:()=>({}),createComment:()=>({}),setText(){},setElementText(){},parentNode(){return null},nextSibling(){return null},insert(){},remove(){},patchProp(){}})
const response = (value = {}, status = 200) => ({ status, ok:status>=200&&status<300, json:async()=>value })
function row(no) { return {reasonSubType:no,reasonSubTypeName:'synthetic',reasonLevel:0,reasonType:0,description:null,creator:'QA',createDate:null,issueState:0,dataStamp:0,reviser:null,reviseDate:null} }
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
    if(change!=='unmount' && s.requiresCheck === true){s.acknowledgeCheck();assert.equal(s.requiresCheck,true,'cannot clear while request is pending')}
    const before=storageWrites;first.resolve(response({},204));await pending;await flush()
    assert.equal(writes,1,'must not send another write')
    assert.equal(storageWrites,before,'must not write to a newly selected DEV context')
    if(change!=='unmount')assert.equal(s.requiresCheck,true)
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
    const {app,s,props}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();s.editor.reasonSubTypeName='Updated'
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
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();s.editor.reasonSubTypeName='Updated';let writes=0
    impl=async(url,init)=>{if(init.method){writes++;throw Error('synthetic network loss')}return response([])}
    await s.save(true);assert.equal(s.requiresCheck,true);assert.match(s.editorError,/結果可能不明/);await s.save(true);assert.equal(writes,1);app.unmount()
  })
  await check('single edit success followed by failed refresh reports success and blocks retry',async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();s.editor.reasonSubTypeName='Updated';let writes=0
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
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();s.editor.reasonSubTypeName='Updated'
    const first=deferred();let writes=0
    impl=async(url,init)=>{if(init.method){writes++;return first.promise}return response([{...row('QA-A'),dataStamp:1},row('QA-B')])}
    const pending=s.save(true);await flush();assert.equal(writes,1)
    s.closeEditor();s.setActive(row('QA-B'));s.toggleSelected(row('QA-B'));s.openAdd();s.openCopy();s.setIssueState(2);s.query()
    assert.equal(s.editorMode,'edit');assert.equal(s.editor.reasonSubType,'QA-A');assert.equal(s.activeKey,'QA-A');assert.equal(s.issueState,0)
    first.resolve(response({},204));await pending;assert.equal(s.sourceRow.reasonSubType,'QA-A');assert.equal(s.sourceRow.dataStamp,1);app.unmount()
  })
  await check('successful edit with missing exact row cannot switch target to another row',async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();s.editor.reasonSubTypeName='Updated';let writes=0
    impl=async(url,init)=>{if(init.method){writes++;return response({},204)}return response([row('QA-B')])}
    await s.save(true);assert.equal(s.sourceRow.reasonSubType,'QA-A');assert.equal(s.requiresCheck,true);assert.match(s.editorError,/已儲存/);await s.save(true);assert.equal(writes,1)
    s.acknowledgeCheck();assert.equal(s.editorMode,null);assert.equal(s.rows.length,0);assert.equal(s.activeKey,'');app.unmount()
  })
  await check('successive Apply uses same exact key and refreshed version',async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();let stamp=0
    impl=async(url,init)=>{if(init.method){stamp++;return response({},204)}return response([{...row('QA-A'),dataStamp:stamp},row('QA-B')])}
    await s.save(true);await s.save(true)
    const writes=calls.filter(c=>c.method==='PUT');assert.equal(writes.length,2)
    assert.ok(writes.every(c=>new URL(c.url).pathname.endsWith('/QA-A')))
    assert.equal(new URL(writes[0].url).searchParams.get('dataStamp'),'0');assert.equal(new URL(writes[1].url).searchParams.get('dataStamp'),'1');app.unmount()
  })
  await check('editing a null ReasonType preserves explicit null rather than zero',async()=>{
    const {app,s}=await mount();s.rows=[{...row('QA-A'),reasonType:null}];s.reasonTypes=[{value:0,label:'Zero'}];s.activeKey='QA-A';s.openEdit()
    assert.equal(s.editor.reasonType,null);s.editor.reasonSubTypeName='CHANGED'
    impl=async(url,init)=>init.method?response({},204):response([{...row('QA-A'),reasonType:null,dataStamp:1}])
    await s.save(true);const write=calls.find(c=>c.method==='PUT');assert.ok(write);assert.equal(JSON.parse(write.body).reasonType,null);app.unmount()
  })
  await check('missing ReasonType is rejected instead of being treated as zero',async()=>{
    const {app,s}=await mount();const bad=row('QA-A');delete bad.reasonType;s.rows=[bad];s.reasonTypes=[{value:0,label:'Zero'}];s.activeKey='QA-A';s.openEdit()
    assert.equal(s.editorMode,null);assert.match(s.errorMessage,/ReasonType/);await s.save(true);assert.equal(calls.filter(c=>c.method==='PUT').length,0);app.unmount()
  })
  await check('explicit ReasonType zero remains a valid editable value',async()=>{
    const {app,s}=await mount();s.rows=[{...row('QA-A'),reasonType:0}];s.reasonTypes=[{value:0,label:'Zero'}];s.activeKey='QA-A';s.openEdit();assert.equal(s.editor.reasonType,0)
    impl=async(url,init)=>init.method?response({},204):response([{...row('QA-A'),reasonType:0,dataStamp:1}])
    await s.save(true);const write=calls.find(c=>c.method==='PUT');assert.ok(write);assert.equal(JSON.parse(write.body).reasonType,0);app.unmount()
  })
  await check('explicit zero can replace an existing null ReasonType',async()=>{
    const {app,s}=await mount();s.rows=[{...row('QA-A'),reasonType:null}];s.reasonTypes=[{value:0,label:'Zero'}];s.activeKey='QA-A';s.openEdit();s.editor.reasonType=0
    impl=async(url,init)=>init.method?response({},204):response([{...row('QA-A'),reasonType:0,dataStamp:1}])
    await s.save(true);const write=calls.find(c=>c.method==='PUT');assert.ok(write);assert.equal(JSON.parse(write.body).reasonType,0);assert.equal(s.requiresCheck,false);app.unmount()
  })
  await check('copying null ReasonType requires an explicit choice',async()=>{
    const {app,s}=await mount();s.rows=[{...row('QA-A'),reasonType:null}];s.reasonTypes=[{value:0,label:'Zero'}];s.activeKey='QA-A';s.openCopy();s.editor.reasonSubType='QA-COPY'
    await s.save(true);assert.equal(calls.filter(c=>c.method==='POST').length,0);assert.match(s.editorError,/Reason Type/);app.unmount()
  })
  for(const rows of [[row('qa-a')],[row('QA-A'),row('QA-A')],[{...row('QA-A'),issueState:2}],[{...row('QA-A'),dataStamp:undefined}]]) await check('edit refuses non-unique, case-shifted, stale-state or missing-version result '+JSON.stringify(rows),async()=>{
    const {app,s}=await mount();s.reasonTypes=[{value:0,label:'Synthetic'}];s.activeKey='QA-A';s.openEdit();let writes=0
    impl=async(url,init)=>{if(init.method){writes++;return response({},204)}return response(rows)}
    await s.save(true);assert.equal(s.requiresCheck,true);assert.equal(s.sourceRow.reasonSubType,'QA-A');await s.save(true);assert.equal(writes,1);app.unmount()
  })
  await check('only the newest overlapping result list can update rows or loading',async()=>{
    const {app,s}=await mount();const a=deferred(),b=deferred();let n=0;impl=async()=>++n===1?a.promise:b.promise
    const p1=s.refresh();const p2=s.refresh();a.resolve(response([row('OLD')]));await p1
    assert.equal(s.loading,true);assert.notEqual(s.rows[0]?.reasonSubType,'OLD');b.resolve(response([row('NEW')]));await p2
    assert.equal(s.rows[0].reasonSubType,'NEW');assert.equal(s.loading,false);app.unmount()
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
    if(method==='refresh')assert.equal(s.rows[0].reasonSubType,'NEW');else assert.equal(s.reasonTypes[0].label,'NEW')
    app.unmount()
  })
  console.log(`${pass} passed, ${fail} failed; source SHA-256 ${sha}`);if(fail)process.exitCode=1
}
main().catch(e=>{console.error(e);process.exitCode=1})
