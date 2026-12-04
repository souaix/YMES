const assert = require('node:assert/strict')
const { readFileSync } = require('node:fs')
const { createRequire } = require('node:module')
const path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..'), req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
let source = readFileSync(path.join(root, 'web/src/components/QcSpecBasisMaster.vue'), 'utf8')
source = source.replaceAll('import.meta.env.DEV', 'true').replaceAll('import.meta.env.BASE_URL', '"/YMES/"')
const parsed = parse(source); assert.equal(parsed.errors.length, 0)
const compiled = compileScript(parsed.descriptor, { id: 'qc303-editor-test' })
const js = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
let impl, calls = [], redirects = 0
const storage = new Map()
const fetch = (url, init = {}) => { assert.ok(String(url).startsWith('http://qc303.synthetic/')); calls.push({url:String(url),method:init.method || 'GET',body:init.body}); return impl(String(url), init) }
const context = { exports: {}, require: name => name === 'vue' ? vue : (() => { throw Error('unexpected module '+name) })(), fetch, URL, URLSearchParams,
  window: { confirm: () => true, sessionStorage: { getItem:k=>storage.get(k) ?? null, setItem:(k,v)=>storage.set(k,String(v)), removeItem:k=>storage.delete(k) }, location: { origin: 'http://qc303.synthetic', assign() { redirects++ } } }, console }
vm.runInNewContext(js, context, { timeout: 5000 })
const component = context.exports.default; component.render = () => null
const renderer = vue.createRenderer({ createElement: () => ({}), createText: () => ({}), createComment: () => ({}), setText() {}, setElementText() {}, parentNode() { return null }, nextSibling() { return null }, insert() {}, remove() {}, patchProp() {} })
const response = (payload, status=200) => ({ ok: status >= 200 && status < 300, status, text: async () => JSON.stringify(payload) })
const detail = { spcId: 0, chartName: 'Trend', us: '10', cs:'', ls:'1', ucl:'', cl:'', lcl:'', memo:'' }
const item = { qcItemNo:'QA', qcItemName:'QA', chartType:0, specLineType:0, factors:[] }
function row(serial) { return { qcSpecSerialNo:serial, qcItemNo:'QA', qcItemName:'QA', issueState:0, dataStamp:1, description:'', creator:'', createDate:'', reviser:'', reviseDate:'', factorValues:{}, factorDisplayValues:{}, details:[] } }
function deferred() { let resolve; const promise = new Promise(r => { resolve = r }); return {promise, resolve} }
async function flush() { await Promise.resolve(); await vue.nextTick(); await Promise.resolve() }
async function mount(clearStorage=true) {
  if(clearStorage) storage.clear()
  impl = async () => response({items:[]})
  const props = vue.reactive({ apiBaseUrl:'/YMES/', currentUserNo:'QA-A', developmentPreview:false })
  const app = renderer.createApp({ render: () => vue.h(component, props) }); app.mount({})
  const s = app._instance.subTree.component.setupState; await flush()
  for (let i=0; i<10 && (s.busy || s.pageLoading); i++) await flush()
  assert.equal(s.busy,false); assert.equal(s.pageLoading,false)
  s.items=[item]; s.specs=[row('A/B'),row('A%2FB')]; s.selectedQcItemNo='QA'; s.issueState=0; s.selectedSerial='A/B'; s.selectedSerials=['A/B']
  calls=[]; return { app, s, props }
}
let checks=0
function check(name, fn) { fn(); checks++; console.log('PASS '+name) }
async function main() {
  for (const mode of ['EDIT','COPY']) {
    const {app,s}=await mount(); impl=async()=>response({items:[detail]}); await s.openEditor(mode)
    check(mode+' fetches exact selected serial before opening',()=>{assert.equal(s.editorMode,mode);assert.equal(s.draft.details[0].us,'10');assert.equal(new URL(calls[0].url).searchParams.get('serial'),'A/B')})
    app.unmount()
  }
  for (const mode of ['EDIT','COPY']) {
    const {app,s}=await mount(); impl=async()=>response({items:[detail]}); await s.openEditor(mode); calls=[]; await s.saveEditor(false)
    check(mode+' sends loaded detail in write body',()=>{const write=calls.find(c=>c.method===(mode==='EDIT'?'PUT':'POST'));assert.ok(write);assert.equal(JSON.parse(write.body).details[0].us,'10')})
    app.unmount()
  }
  for (const mode of ['ADD','EDIT','COPY']) for (const failure of ['network','server','unauthorized']) {
    const {app,s}=await mount(); impl=async()=>response({items:[detail]}); await s.openEditor(mode); if(mode==='ADD'){s.draft.details[0].us='10';s.draft.details[0].ls='1'} calls=[]; const beforeRedirects=redirects
    impl=async(url,init)=>{if(init.method && init.method!=='GET')return response({qcSpecSerialNo:mode==='EDIT'?'A/B':'NEW',qcItemNo:'QA',issueState:0,dataStamp:mode==='EDIT'?2:0});if(failure==='network')throw Error('refresh lost');return response({},failure==='server'?503:401)}
    await s.saveEditor(false); const before=calls.length; await s.saveEditor(false)
    check(mode+' confirmed write followed by '+failure+' refresh retains confirmed notice',()=>{assert.match(s.error,/資料已儲存.*重新載入失敗.*勿重複送出/);assert.equal(s.editorMode,null);assert.equal(s.writeUncertain,true);assert.equal(s.writeConfirmedCount,1);assert.equal(s.writeResultPending,false);assert.equal(s.writeNoticeKind,'single');assert.equal(calls.length,before);assert.equal(calls.filter(c=>c.method!=='GET').length,1);assert.equal(redirects,beforeRedirects)})
    app.unmount()
  }
  for (const mode of ['ADD','EDIT']) {
    const {app,s}=await mount(); impl=async()=>response({items:[detail]}); await s.openEditor(mode)
    if(mode==='ADD'){s.draft.details[0].us='10';s.draft.details[0].ls='1'}
    let stamp=mode==='ADD'?0:2, serial=mode==='ADD'?'NEW':'A/B'; calls=[]
    impl=async(url,init)=>{const u=new URL(url);if(init.method && init.method!=='GET')return response({qcSpecSerialNo:serial,qcItemNo:'QA',issueState:0,dataStamp:stamp});if(u.pathname.endsWith('/details'))return response({items:[detail]});return response({items:[{...row(serial),dataStamp:stamp,details:[]}]})}
    await s.saveEditor(false)
    check(mode+' Apply retains editor with returned serial and CAS',()=>{assert.equal(s.editorMode,'EDIT');assert.equal(s.draft.qcSpecSerialNo,serial);assert.equal(s.draft.dataStamp,stamp);assert.match(s.message,/資料已儲存/)})
    stamp++; await s.saveEditor(false); const writes=calls.filter(c=>c.method==='PUT')
    check(mode+' second Apply sends latest CAS once',()=>{assert.equal(writes.length,mode==='ADD'?1:2);assert.equal(JSON.parse(writes.at(-1).body).dataStamp,stamp-1);assert.equal(s.draft.dataStamp,stamp);assert.equal(s.writeUncertain,false);assert.equal(storage.has('ymes:qc303:write-unconfirmed'),false)})
    app.unmount()
  }
  for (const mode of ['ADD','EDIT']) {
    const {app,s}=await mount(); impl=async()=>response({items:[detail]}); await s.openEditor(mode); if(mode==='ADD'){s.draft.details[0].us='10';s.draft.details[0].ls='1'} calls=[]
    impl=async()=>response({qcSpecSerialNo:'WRONG',qcItemNo:'QA',issueState:0,dataStamp:0})
    // A valid-looking ADD result can have any new serial; use a wrong item to make it unambiguously invalid.
    if(mode==='ADD') impl=async()=>response({qcSpecSerialNo:'NEW',qcItemNo:'OTHER',issueState:0,dataStamp:0})
    await s.saveEditor(false)
    check(mode+' invalid success DTO blocks retry and remains unconfirmed',()=>{assert.equal(s.writeUncertain,true);assert.doesNotMatch(s.message,/資料已儲存/);assert.equal(calls.filter(c=>c.method!=='GET').length,1)})
    app.unmount()
  }
  for(const failure of ['network','server','unauthorized']) {
    const {app,s}=await mount(); s.items.push({...item,qcItemNo:'QB'}); s.copyTargetNo='QB';s.copyDialog=true;calls=[];const redirectsBefore=redirects
    impl=async(url,init)=>{if(init.method==='POST')return response({copiedCount:2});if(failure==='network')throw Error('refresh lost');return response({},failure==='server'?503:401)}
    await s.copyToItem();check('Copy2 confirmed before '+failure+' refresh is reported once',()=>{assert.match(s.error,/已複製 2 筆.*重新載入失敗.*勿重複送出/);assert.equal(s.copyDialog,false);assert.equal(s.writeUncertain,true);assert.equal(s.writeConfirmedCount,1);assert.equal(s.writeResultPending,false);assert.equal(redirects,redirectsBefore);assert.equal(calls.filter(c=>c.method==='POST').length,1)});app.unmount()
  }
  {
    const {app,s}=await mount();s.items.push({...item,qcItemNo:'QB'});s.copyTargetNo='QB';impl=async()=>response({});await s.copyToItem()
    check('Copy2 malformed success is unconfirmed',()=>{assert.equal(s.writeUncertain,true);assert.doesNotMatch(s.message,/已複製/)});app.unmount()
  }
  {
    const {app,s}=await mount(); impl=async()=>response({items:[detail]}); await s.openEditor('EDIT'); calls=[]; impl=async()=>{throw Error('write lost')}; await s.saveEditor(false)
    check('lost write response remains unknown and is not reported as saved',()=>{assert.equal(s.writeUncertain,true);assert.doesNotMatch(s.error,/資料已儲存/);assert.equal(calls.filter(c=>c.method==='PUT').length,1)}); app.unmount()
  }
  for (const mode of ['EDIT','COPY']) for (const result of [response({error:'fail'},503),response({}),response(null)]) {
    const {app,s}=await mount(); impl=async()=>result; await s.openEditor(mode); await s.saveEditor(false)
    check(mode+' failed or malformed details block editor and write',()=>{assert.equal(s.editorMode,null);assert.ok(s.error);assert.equal(calls.filter(c=>c.method!=='GET').length,0)})
    app.unmount()
  }
  for (const what of ['selection','user','environment','api','unmount']) {
    const {app,s,props}=await mount(); const wait=deferred(); impl=()=>wait.promise; const pending=s.openEditor('EDIT')
    if (what==='selection') { s.selectedSerial='A%2FB'; s.selectedSerial='A/B' }
    if (what==='user') { props.currentUserNo='QA-B'; await flush(); props.currentUserNo='QA-A'; await flush() }
    if (what==='environment') { props.developmentPreview=true; await flush(); props.developmentPreview=false; await flush() }
    if (what==='api') { props.apiBaseUrl='/other/'; await flush(); props.apiBaseUrl='/YMES/'; await flush() }
    if (what==='unmount') app.unmount()
    wait.resolve(response({items:[detail]})); await pending
    check('stale details after '+what+' cannot open editor',()=>{assert.equal(s.editorMode,null);assert.ok(s.specs.every(x=>x.details.length===0))})
    if (what!=='unmount') app.unmount()
  }
  {
    const {app,s}=await mount(); const wait=deferred(); impl=()=>wait.promise; const before=redirects; const pending=s.openEditor('EDIT'); s.selectedSerial='A%2FB'; wait.resolve(response({},401)); await pending
    check('stale 401 does not redirect or open editor',()=>{assert.equal(redirects,before);assert.equal(s.editorMode,null)})
    app.unmount()
  }
  {
    const {app,s}=await mount(); impl=async()=>response({items:[detail]}); await s.openEditor('EDIT'); assert.equal(s.editorMode,'EDIT'); s.selectedSerial='A%2FB'; calls=[]; await s.saveEditor(false)
    check('selection change closes open editor and blocks save',()=>{assert.equal(s.editorMode,null);assert.equal(calls.length,0)})
    app.unmount()
  }
  for (const what of ['user','environment','api']) {
    const {app,s,props}=await mount(); impl=async()=>response({items:[detail]}); await s.openEditor('EDIT')
    if (what==='user') props.currentUserNo='QA-B'
    if (what==='environment') props.developmentPreview=true
    if (what==='api') props.apiBaseUrl='/other/'
    await flush(); calls=[]; await s.saveEditor(false)
    check(what+' change closes open editor and blocks save',()=>{assert.equal(s.editorMode,null);assert.equal(calls.length,0)})
    app.unmount()
  }
  {
    const {app,s}=await mount(); calls=[]; await s.openEditor('ADD')
    check('ADD still opens without fetching old details',()=>{assert.equal(s.editorMode,'ADD');assert.equal(calls.length,0)})
    app.unmount()
  }
  {
    const {app,s}=await mount(); const wait=deferred(); impl=()=>wait.promise; const pending=s.openEditor('EDIT'); const before=calls.length
    await s.deleteSpec(); await s.approveSpec(); await s.disapproveSpec(); s.openCopyDialog(); await s.copyToItem()
    check('detail load blocks DEL approve disapprove and Copy2',()=>{assert.equal(calls.length,before);assert.equal(s.copyDialog,false)})
    wait.resolve(response({items:[detail]})); await pending; app.unmount()
  }
  for (const action of ['deleteSpec','approveSpec','disapproveSpec','copyToItem']) {
    const {app,s}=await mount(); if (action==='disapproveSpec') { s.specs[0].issueState=2; s.issueState=2 }
    if (action==='copyToItem') { s.items.push({...item,qcItemNo:'QB'}); s.copyTargetNo='QB' }
    const wait=deferred(); impl=()=>wait.promise; const pending=s[action](); assert.equal(s.busy,true); await s.openEditor('EDIT')
    check(action+' in flight blocks editor loading',()=>{assert.equal(s.editorMode,null);assert.equal(calls.length,1)})
    impl=async()=>response({items:[]}); wait.resolve(response({})); await pending; app.unmount()
  }
  for (const what of ['user','environment','api']) {
    const {app,s,props}=await mount(); const oldItems=deferred(); impl=(url)=>url.includes('qc-items')?oldItems.promise:Promise.resolve(response({items:[]}))
    const oldPage=s.loadPage(); await flush()
    impl=async()=>response({items:[]})
    if (what==='user') props.currentUserNo='QA-B'
    if (what==='environment') props.developmentPreview=true
    if (what==='api') props.apiBaseUrl='/other/'
    await flush(); oldItems.resolve(response({items:[{...item,qcItemNo:'STALE'}]})); await oldPage; await flush()
    check(what+' change clears old lists and rejects stale item response',()=>{assert.ok(!s.items.some(x=>x.qcItemNo==='STALE'));assert.ok(!s.items.some(x=>x.qcItemNo==='QA'));assert.equal(s.specs.filter(x=>x.qcItemNo==='QA').length,0);assert.equal(s.editorMode,null)})
    app.unmount()
  }
  {
    const {app,s}=await mount(); const first=deferred(), second=deferred(); let n=0
    s.items=[item,{...item,qcItemNo:'QB'}]; impl=()=> (++n===1?first.promise:second.promise)
    const a=s.chooseItem(s.items[0]), b=s.chooseItem(s.items[1]); second.resolve(response({items:[{...row('NEW'),qcItemNo:'QB'}]})); await b; first.resolve(response({items:[row('STALE')]})); await a
    check('old item query cannot replace newer item list or selection',()=>{assert.equal(s.selectedQcItemNo,'QB');assert.equal(s.selectedSerial,'NEW');assert.deepEqual(Array.from(s.specs,x=>x.qcSpecSerialNo),['NEW'])})
    app.unmount()
  }
  {
    const {app,s}=await mount(); const first=deferred(), second=deferred(); let n=0; impl=()=> (++n===1?first.promise:second.promise)
    const a=s.setIssueState(0), b=s.setIssueState(2); second.resolve(response({items:[{...row('ACTIVE'),issueState:2}]})); await b; first.resolve(response({items:[row('OLD')]})); await a
    check('old state query cannot replace newer state list or selection',()=>{assert.equal(s.issueState,2);assert.equal(s.selectedSerial,'ACTIVE');assert.deepEqual(Array.from(s.specs,x=>x.qcSpecSerialNo),['ACTIVE'])})
    app.unmount()
  }
  {
    const {app,s}=await mount(); s.items[0].factors=[{factorNo:'F',parameterName:'Factor',factorSpec:true,parameterType:1}]; s.openEditor('ADD'); const wait=deferred(); impl=()=>wait.promise
    const pending=s.openFactorPicker(s.items[0].factors[0]); s.selectedSerial='A%2FB'; wait.resolve(response({items:[{value:'OLD',name:'OLD'}]})); await pending
    check('old factor picker cannot open after selection change',()=>assert.equal(s.factorPicker.open,false)); app.unmount()
  }
  for (const action of ['deleteSpec','approveSpec','disapproveSpec']) for (const what of ['user','unmount']) {
    const {app,s,props}=await mount(); s.selectedSerials=['A/B','A%2FB']; if(action==='disapproveSpec'){s.specs.forEach(x=>{x.issueState=2});s.issueState=2}
    const wait=deferred(); impl=(url,init)=>init.method && init.method!=='GET'?wait.promise:Promise.resolve(response({items:[]}))
    const pending=s[action](); await flush(); assert.equal(calls.filter(c=>c.method!=='GET').length,1)
    if(what==='user'){props.currentUserNo='QA-B';await flush();assert.equal(s.writeUncertain,true)} else app.unmount()
    wait.resolve(response({})); await pending
    check(action+' stops batch after '+what,()=>assert.equal(calls.filter(c=>c.method!=='GET').length,1))
    if(what!=='unmount')app.unmount()
  }
  for (const action of ['deleteSpec','approveSpec','disapproveSpec']) {
    const {app,s}=await mount();s.selectedSerials=['A/B','A%2FB'];if(action==='disapproveSpec'){s.specs.forEach(x=>{x.issueState=2});s.issueState=2}
    let sent=0;const beforeRedirects=redirects;impl=async(url,init)=>{if(init.method && init.method!=='GET'){sent++;if(sent===2)return response({},401);const serial=new URL(url).searchParams.get('serial');return response({qcSpecSerialNo:serial,issueState:action==='deleteSpec'?0:action==='approveSpec'?2:0,dataStamp:action==='deleteSpec'?1:2})}return response({items:[]})}
    await s[action]();check(action+' 401 after first success preserves confirmed partial batch',()=>{assert.equal(sent,2);assert.equal(s.writeUncertain,true);assert.equal(s.writeConfirmedCount,1);assert.equal(s.writeResultPending,false);assert.equal(redirects,beforeRedirects);assert.deepEqual(JSON.parse(storage.get('ymes:qc303:write-unconfirmed')),{confirmed:1,pending:false,kind:'batch'})});app.unmount()
  }
  {
    const {app,s}=await mount();s.selectedSerials=['A/B','A%2FB'];let sent=0;impl=async()=>{sent++;return response({qcSpecSerialNo:'WRONG',issueState:0,dataStamp:1})};await s.deleteSpec()
    check('wrong serial in 2xx stops batch and requires verification',()=>{assert.equal(sent,1);assert.equal(s.writeUncertain,true);assert.equal(s.writeResultPending,true)});app.unmount()
  }
  for(const kind of ['missing','state','stamp']) {
    const {app,s}=await mount();s.selectedSerials=['A/B','A%2FB'];let sent=0;impl=async()=>{sent++;return response(kind==='missing'?{}:kind==='state'?{qcSpecSerialNo:'A/B',issueState:2,dataStamp:1}:{qcSpecSerialNo:'A/B',issueState:0,dataStamp:2})};await s.deleteSpec()
    check('invalid '+kind+' batch DTO stops at first row',()=>{assert.equal(sent,1);assert.equal(s.writeUncertain,true);assert.equal(s.writeConfirmedCount,0)});app.unmount()
  }
  {
    const {app,s}=await mount();s.selectedSerials=['A/B','A%2FB'];let sent=0;impl=async(url,init)=>{if(init.method==='DELETE'){sent++;return response({qcSpecSerialNo:new URL(url).searchParams.get('serial'),issueState:0,dataStamp:1})}return response({},503)};await s.deleteSpec()
    check('all confirmed batch writes with failed refresh retain completed count',()=>{assert.equal(sent,2);assert.equal(s.writeUncertain,true);assert.equal(s.writeConfirmedCount,2);assert.equal(s.writeResultPending,false);assert.match(s.error,/已確認完成 2 筆/)});app.unmount()
  }
  {
    const {app,s}=await mount();let sent=0;const wait=deferred();impl=()=>{sent++;assert.equal(JSON.parse(storage.get('ymes:qc303:write-unconfirmed')).pending,true);return wait.promise};const pending=s.deleteSpec();await flush();s.selectedSerial='A%2FB';wait.resolve(response({qcSpecSerialNo:'A/B',issueState:0,dataStamp:1}));await pending
    check('forced selection change during in-flight write invalidates response and stops batch',()=>{assert.equal(sent,1);assert.equal(s.writeUncertain,true)});app.unmount()
  }
  {
    const first=await mount();const wait=deferred();impl=()=>wait.promise;const pending=first.s.deleteSpec();await flush()
    check('write marker exists before HTTP reply',()=>assert.equal(JSON.parse(storage.get('ymes:qc303:write-unconfirmed')).pending,true))
    const second=await mount(false);check('reload without teardown recovers pending write marker',()=>assert.equal(second.s.writeUncertain,true));first.app.unmount();wait.resolve(response({}));await pending;second.app.unmount()
  }
  for(const kind of ['save','copy']) {
    const first=await mount();impl=async()=>response({items:[detail]});if(kind==='save')await first.s.openEditor('EDIT');else {first.s.items.push({...item,qcItemNo:'QB'});first.s.copyTargetNo='QB'}
    const wait=deferred();impl=async(url,init)=>init.method && init.method!=='GET'?response(kind==='save'?{qcSpecSerialNo:'A/B',qcItemNo:'QA',issueState:0,dataStamp:2}:{copiedCount:2}):wait.promise
    const pending=kind==='save'?first.s.saveEditor(false):first.s.copyToItem();await flush();await flush()
    check(kind+' confirmed marker remains while refresh waits',()=>assert.deepEqual(JSON.parse(storage.get('ymes:qc303:write-unconfirmed')),{confirmed:1,pending:false,kind:'single'}))
    const second=await mount(false);check(kind+' reload during refresh reports confirmed write',()=>{assert.equal(second.s.writeUncertain,true);assert.equal(second.s.writeConfirmedCount,1);assert.equal(second.s.writeResultPending,false);assert.equal(second.s.writeNoticeKind,'single')})
    first.app.unmount();wait.resolve(response({items:[]}));await pending;second.app.unmount()
  }
  {
    const {app,s}=await mount();s.items.push({...item,qcItemNo:'QB'});const wait=deferred();impl=()=>wait.promise;const pending=s.deleteSpec();await flush();const previous=[s.selectedQcItemNo,s.selectedSerial,s.issueState,JSON.stringify(s.selectedSerials)]
    await s.chooseItem(s.items[1]);await s.setIssueState(2);await s.chooseSpec(s.specs[1]);await s.toggleSpecSelection(s.specs[1],{target:{checked:true}})
    check('selection handlers stay locked while write is in flight',()=>assert.deepEqual([s.selectedQcItemNo,s.selectedSerial,s.issueState,JSON.stringify(s.selectedSerials)],previous));wait.resolve(response({qcSpecSerialNo:'A/B',issueState:0,dataStamp:1}));impl=async()=>response({items:[]});await pending;app.unmount()
  }
  {
    const {app,s,props}=await mount(); const wait=deferred(); impl=(url,init)=>init.method && init.method!=='GET'?wait.promise:Promise.resolve(response({items:[]}))
    const pending=s.deleteSpec(); await flush(); props.currentUserNo='QA-B'; await flush(); wait.resolve(response({})); await pending
    s.message='一般操作完成'; s.error=''
    check('unconfirmed warning survives normal message until explicit acknowledgement',()=>{assert.equal(s.writeUncertain,true);assert.equal(JSON.parse(storage.get('ymes:qc303:write-unconfirmed')).pending,true)})
    s.acknowledgeWriteUncertain(); check('acknowledgement clears visible warning and marker',()=>{assert.equal(s.writeUncertain,false);assert.equal(storage.has('ymes:qc303:write-unconfirmed'),false)});app.unmount()
  }
  {
    const first=await mount(); const wait=deferred(); impl=()=>wait.promise; const pending=first.s.deleteSpec(); await flush(); first.app.unmount(); wait.resolve(response({})); await pending
    const second=await mount(false)
    check('unmount during write restores unconfirmed warning on next mount',()=>assert.equal(second.s.writeUncertain,true)); second.app.unmount()
  }
  for (const kind of ['network','server','body','rejected']) {
    const {app,s}=await mount()
    impl=async()=>{if(kind==='network')throw Error('lost');if(kind==='server')return response({},503);if(kind==='body')return {ok:true,status:200,text:async()=>{throw Error('lost body')}};return response({},400)}
    await s.deleteSpec()
    check(kind+' write result has conservative warning only when uncertain',()=>{assert.equal(s.writeUncertain,kind!=='rejected');assert.equal(calls.filter(c=>c.method==='DELETE').length,1)})
    if (kind !== 'rejected') {
      const before=calls.length; await s.deleteSpec(); await s.approveSpec(); await s.openEditor('EDIT')
      check(kind+' uncertain result blocks additional writes until acknowledged',()=>{assert.equal(calls.length,before);assert.equal(s.editorMode,null)})
    }
    app.unmount()
  }
  console.log('RESULT '+checks+'/'+checks)
}
main().catch(error=>{console.error(error);process.exitCode=1})
