const assert = require('node:assert/strict')
const { createHash } = require('node:crypto')
const { readFileSync } = require('node:fs')
const { createRequire } = require('node:module')
const path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..'), req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const file = path.join(root, 'web/src/components/MasterDataMaster.vue')
const bytes = readFileSync(file)
const candidateSha = createHash('sha256').update(bytes).digest('hex')
assert.equal(candidateSha, '701819b37eb19e46140163a061709024377dbbe6ea7c4b2a5196e9a0f4b6cdbe', 'unexpected ML103 Vue source')
let source = bytes.toString('utf8').replaceAll('import.meta.env.BASE_URL', '"/YMES/"').replaceAll('import.meta.env.DEV', 'true')
const parsed = parse(source); assert.equal(parsed.errors.length, 0)
const compiled = compileScript(parsed.descriptor, { id: 'ml103-batch' })
const js = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
let impl, calls=[], redirects=0
const store=new Map()
const window={confirm:()=>true,location:{origin:'http://ml103.synthetic',href:'http://ml103.synthetic/YMES/MasterData/Materials',assign(){redirects++}},history:{state:null,replaceState(){}},addEventListener(){},removeEventListener(){},localStorage:{getItem:k=>store.get(k)??null,setItem:(k,v)=>store.set(k,String(v)),removeItem:k=>store.delete(k)}}
const fetch=(url,init={})=>{assert.equal(new URL(url).origin,'http://ml103.synthetic');calls.push({url:String(url),method:init.method||'GET',body:init.body});return impl(String(url),init)}
const context={exports:{},require:n=>n==='vue'?vue:n.endsWith('.vue')?{default:{render:()=>null}}:(()=>{throw Error('unexpected '+n)})(),fetch,URL,URLSearchParams,window,console,structuredClone,globalThis:null}
context.globalThis=context
vm.runInNewContext(js,context,{timeout:5000})
const component=context.exports.default;component.render=()=>null
const renderer=vue.createRenderer({createElement:()=>({}),createText:()=>({}),createComment:()=>({}),setText(){},setElementText(){},parentNode(){return null},nextSibling(){return null},insert(){},remove(){},patchProp(){}})
const response=(value=[],status=200)=>({status,ok:status>=200&&status<300,json:async()=>value})
const row=no=>({materialNo:no,materialType:'QA',materialName:no,issueState:0,dataStamp:0})
function deferred(){let resolve;const promise=new Promise(r=>resolve=r);return {promise,resolve}}
async function flush(){for(let i=0;i<8;i++){await Promise.resolve();await vue.nextTick()}}
async function mount(){
  calls=[];store.clear();impl=async()=>response([])
  const props=vue.reactive({masterKey:'material-master',apiBaseUrl:'/one/',currentUserNo:'QA-A',developmentPreview:false})
  const app=renderer.createApp({render:()=>vue.h(component,props)});app.mount({});await flush()
  const s=app._instance.subTree.component.setupState;s.rows=[row('QA-A'),row('QA-B')];s.selected=s.rows[0];s.selectedMaterialKeys=new Set(['QA-A','QA-B']);calls=[]
  return {app,s,props}
}
let passed=0,failed=0
async function check(name,fn){try{await fn();passed++;console.log('PASS '+name)}catch(e){failed++;console.error('FAIL '+name+': '+e.message)}}
async function main(){
  for(const change of ['user','base','environment','unmount'])await check('delete stops after '+change,async()=>{
    const {app,s,props}=await mount(),first=deferred();let writes=0
    impl=async(url,init)=>init.method==='DELETE'?(++writes===1?first.promise:response([],204)):response([])
    const pending=s.commandMaterialBatch('delete');await flush();assert.equal(writes,1)
    if(change==='user')props.currentUserNo='QA-B';if(change==='base')props.apiBaseUrl='/two/';if(change==='environment')props.developmentPreview=true;if(change==='unmount')app.unmount();else await flush()
    first.resolve(response([],204));await pending;await flush();assert.equal(writes,1,'second old-context write');if(change!=='unmount')app.unmount()
  })
  await check('old 401 ignored after switch',async()=>{const {app,s,props}=await mount(),first=deferred();let writes=0;const before=redirects
    impl=async(url,init)=>init.method==='DELETE'?(writes++,first.promise):response([])
    const pending=s.commandMaterialBatch('delete');await flush();props.currentUserNo='QA-B';await flush();first.resolve(response([],401));await pending;assert.equal(redirects,before);assert.equal(writes,1);app.unmount()})
  await check('approve ignores stale property lookup',async()=>{const {app,s,props}=await mount(),first=deferred();let writes=0
    impl=async(url,init)=>url.includes('/properties')?first.promise:init.method?(writes++,response({materialNo:'QA-A'})):response([])
    const pending=s.commandMaterialBatch('approve');await flush();props.currentUserNo='QA-B';await flush();first.resolve(response([]));await pending;assert.equal(writes,0);app.unmount()})
  await check('lost write blocks automatic retry',async()=>{const {app,s}=await mount();let writes=0
    impl=async(url,init)=>{if(init.method==='DELETE'){writes++;throw Error('lost')}return response([])}
    await s.commandMaterialBatch('delete');assert.equal(writes,1);await s.commandMaterialBatch('delete');assert.equal(writes,1);app.unmount()})
  for(const action of ['delete','approve'])await check(action+' completes two confirmed writes',async()=>{
    const {app,s}=await mount();let writes=0
    impl=async(url,init)=>{if(init.method){writes++;const no=decodeURIComponent(new URL(url).pathname.split('/').at(-1));return init.method==='DELETE'?response([],204):response({materialNo:no==='approve'?'QA-'+(writes===1?'A':'B'):no})}return response([])}
    await s.commandMaterialBatch(action);assert.equal(writes,2);assert.equal(s.materialWriteUncertain,false);assert.match(s.notice,/2/);app.unmount()
  })
  await check('second lost write records prior success and remains locked',async()=>{const {app,s}=await mount();let writes=0
    impl=async(url,init)=>{if(init.method==='DELETE'){writes++;if(writes===2)throw Error('lost');return response([],204)}return response([])}
    await s.commandMaterialBatch('delete');assert.equal(writes,2);assert.equal(s.materialWriteUncertain,true);assert.match(s.materialCheckDetail,/前 1 筆已完成/);await s.commandMaterialBatch('delete');assert.equal(writes,2);app.unmount()})
  await check('cannot acknowledge while first write remains in flight',async()=>{const {app,s,props}=await mount(),first=deferred();let writes=0
    impl=async(url,init)=>init.method==='DELETE'?(writes++,first.promise):response([])
    const pending=s.commandMaterialBatch('delete');await flush();props.currentUserNo='QA-B';await flush();s.acknowledgeMaterialCheck();assert.equal(s.materialWriteUncertain,true)
    first.resolve(response([],204));await pending;await flush();window.confirm=()=>false;s.acknowledgeMaterialCheck();assert.equal(s.materialWriteUncertain,true)
    window.confirm=()=>true;s.acknowledgeMaterialCheck();assert.equal(s.materialWriteUncertain,false);assert.equal(s.rows.length,0);app.unmount()})
  for(const field of ['materialNo','issueState','dataStamp'])await check('missing '+field+' cannot write',async()=>{const {app,s}=await mount();let writes=0
    const bad=row('QA-A');delete bad[field];s.rows=[bad];s.selected=bad;s.selectedMaterialKeys=new Set();impl=async(url,init)=>{if(init.method)writes++;return response([])}
    await s.commandMaterialBatch('delete');assert.equal(writes,0);assert.match(s.error,/不完整/);app.unmount()})
  await check('successful write followed by failed refresh locks retry',async()=>{const {app,s}=await mount();let writes=0
    impl=async(url,init)=>{if(init.method==='DELETE'){writes++;return response([],204)}throw Error('refresh failed')}
    await s.commandMaterialBatch('delete');assert.equal(writes,2);assert.equal(s.materialWriteUncertain,true);assert.match(s.materialCheckDetail,/前 2 筆已完成/);app.unmount()})
  await check('late vendor list cannot replace selected material list',async()=>{const {app,s}=await mount(),first=deferred()
    impl=async url=>url.includes('/QA-A/vendors')?first.promise:url.includes('/QA-B/vendors')?response([{materialNo:'QA-B',vendorNo:'SAME',dataStamp:0}]):response([])
    s.selectMasterRow(row('QA-A'));await flush();s.selectMasterRow(row('QA-B'));await flush();first.resolve(response([{materialNo:'QA-A',vendorNo:'SAME',dataStamp:0}]));await flush()
    assert.equal(s.selected.materialNo,'QA-B');assert.equal(s.vendorRows[0].materialNo,'QA-B');app.unmount()})
  await check('vendor delete requires explicit version',async()=>{const {app,s}=await mount();let writes=0
    s.selected=row('QA-A');s.vendorRows=[{materialNo:'QA-A',vendorNo:'SAME'}];s.selectedVendor=s.vendorRows[0]
    impl=async(url,init)=>{if(init.method)writes++;return response([],204)}
    await s.deleteMaterialVendor();assert.equal(writes,0);app.unmount()})
  await check('vendor panel handlers cannot bypass uncertain lock',async()=>{const {app,s}=await mount();let writes=0
    const v={materialNo:'QA-A',vendorNo:'SAME',dataStamp:0};s.selected=row('QA-A');s.vendorRows=[v];s.selectedVendor=s.vendorRows[0];s.materialWriteUncertain=true
    impl=async(url,init)=>{if(init.method)writes++;return response([],204)}
    s.openMaterialFeature('vendor-map');assert.equal(s.materialFeature,null);await s.deleteMaterialVendor();assert.equal(writes,0);app.unmount()})
  await check('feature dialog prevents changing selected material',async()=>{const {app,s}=await mount()
    s.selected=row('QA-A');s.openMaterialFeature('property');s.selectMasterRow(row('QA-B'));assert.equal(s.selected.materialNo,'QA-A');app.unmount()})
  await check('options cleared immediately after identity switch',async()=>{const {app,s,props}=await mount(),first=deferred()
    s.materialOptions={materialTypes:[{value:'OLD',label:'OLD'}],units:[],unitTypes:[],putInPlace:[],countWay:[],checkLotNo:[]};s.materialOptionsReady=true
    impl=async url=>url.includes('lookups/options')?first.promise:response([])
    props.currentUserNo='QA-B';await flush();assert.equal(s.materialOptions.materialTypes.length,0);assert.equal(s.materialOptionsReady,false)
    s.openForm('new');assert.equal(s.formOpen,false);first.resolve(response({materialTypes:[],units:[],unitTypes:[],putInPlace:[],countWay:[],checkLotNo:[]}));await flush();app.unmount()})
  await check('completed approve then next properties 401 preserves result and does not redirect',async()=>{const {app,s}=await mount();let writes=0;const before=redirects
    impl=async(url,init)=>{if(url.includes('/QA-B/properties'))return response([],401);if(init.method==='POST'){writes++;return response({materialNo:'QA-A'})}return response([])}
    await s.commandMaterialBatch('approve');assert.equal(writes,1);assert.equal(redirects,before);assert.equal(s.materialWriteUncertain,true);assert.match(s.materialCheckDetail,/前 1 筆已完成/);app.unmount()})
  await check('completed delete then refresh 401 preserves result and does not redirect',async()=>{const {app,s}=await mount();let writes=0;const before=redirects
    impl=async(url,init)=>{if(init.method==='DELETE'){writes++;return response([],204)}return response([],401)}
    await s.commandMaterialBatch('delete');assert.equal(writes,2);assert.equal(redirects,before);assert.equal(s.materialWriteUncertain,true);assert.match(s.materialCheckDetail,/前 2 筆已完成/);app.unmount()})
  await check('switch during second properties retains confirmed first write',async()=>{const {app,s,props}=await mount(),second=deferred();let writes=0
    impl=async(url,init)=>{if(url.includes('/QA-B/properties'))return second.promise;if(init.method==='POST'){writes++;return response({materialNo:'QA-A'})}return response([])}
    const pending=s.commandMaterialBatch('approve');await flush();assert.equal(writes,1);props.currentUserNo='QA-B';await flush();assert.equal(s.materialWriteUncertain,true);assert.match(s.materialCheckDetail,/前 1 筆已完成/);s.acknowledgeMaterialCheck();assert.equal(s.materialWriteUncertain,true)
    second.resolve(response([]));await pending;assert.equal(writes,1);app.unmount()})
  await check('old material save response cannot unlock new context query',async()=>{const {app,s,props}=await mount(),old=deferred(),newQuery=deferred();let writes=0
    s.materialOptionsReady=true;s.formOpen=true;s.formMode='edit';s.form={materialNo:'QA-A',materialName:'QA',materialType:'QA',unitNo:'QA',putInPlace:'1',dataStamp:0}
    impl=async(url,init)=>{if(init.method==='PUT'){writes++;return old.promise}if(url.includes('materials?'))return newQuery.promise;return response({materialTypes:[],units:[],unitTypes:[],putInPlace:[],countWay:[],checkLotNo:[]})}
    const pending=s.save();await flush();assert.equal(writes,1);props.currentUserNo='QA-B';await flush();assert.equal(s.busy,true)
    old.resolve(response({materialNo:'QA-A'}));await pending;assert.equal(s.busy,true);assert.equal(s.materialWriteUncertain,true)
    newQuery.resolve(response([]));await flush();app.unmount()})
  await check('vendor panel is locked while batch request pending',async()=>{const {app,s}=await mount(),first=deferred();let writes=0
    impl=async(url,init)=>init.method==='DELETE'?(writes++,first.promise):response([])
    const pending=s.commandMaterialBatch('delete');await flush();s.openMaterialFeature('vendor-map');assert.equal(s.materialFeature,null);await s.deleteMaterialVendor();assert.equal(writes,1)
    first.resolve(response([],204));await pending;app.unmount()})
  await check('successful save followed by 401 refresh stays locked and reports success',async()=>{const {app,s}=await mount();let writes=0;const before=redirects
    s.materialOptionsReady=true;s.formOpen=true;s.formMode='edit';s.form={materialNo:'QA-A',materialName:'QA',materialType:'QA',unitNo:'QA',putInPlace:'1',dataStamp:0}
    impl=async(url,init)=>{if(init.method==='PUT'){writes++;return response({materialNo:'QA-A'})}return response([],401)}
    await s.save();assert.equal(writes,1);assert.equal(redirects,before);assert.equal(s.materialWriteUncertain,true);assert.match(s.materialCheckDetail,/已修改/);app.unmount()})
  await check('new material normalizes key before sending and matching reply',async()=>{const {app,s}=await mount();let payload
    s.materialOptionsReady=true;s.formOpen=true;s.formMode='new';s.form={materialNo:' qa-new ',materialName:'QA',materialType:'QA',unitNo:'QA',putInPlace:'1',dataStamp:0}
    impl=async(url,init)=>{if(init.method==='POST'){payload=JSON.parse(init.body);return response({materialNo:'QA-NEW'})}return response([])}
    await s.save();assert.equal(payload.materialNo,'QA-NEW');assert.equal(s.materialWriteUncertain,false);assert.match(s.notice,/已建立/);app.unmount()})
  await check('editing existing material preserves exact key',async()=>{const {app,s}=await mount();let payload
    s.materialOptionsReady=true;s.formOpen=true;s.formMode='edit';s.form={materialNo:'qa-old',materialName:'QA',materialType:'QA',unitNo:'QA',putInPlace:'1',dataStamp:0}
    impl=async(url,init)=>{if(init.method==='PUT'){payload=JSON.parse(init.body);return response({materialNo:'qa-old'})}return response([])}
    await s.save();assert.equal(payload.materialNo,'qa-old');assert.equal(s.materialWriteUncertain,false);app.unmount()})
  await check('saved material filtered out is not secretly selected',async()=>{const {app,s}=await mount()
    s.materialOptionsReady=true;s.formOpen=true;s.formMode='new';s.form={materialNo:'QA-NEW',materialName:'QA',materialType:'QA',unitNo:'QA',putInPlace:'1',dataStamp:0}
    impl=async(url,init)=>init.method==='POST'?response({materialNo:'QA-NEW'}):response([])
    await s.save();assert.equal(s.selected,null);assert.match(s.notice,/不在目前篩選結果/);assert.equal(s.vendorRows.length,0);app.unmount()})
  console.log(`${passed} passed, ${failed} failed; synthetic Vue, fake API, no DB`);if(failed)process.exitCode=1
}
main().catch(e=>{console.error(e);process.exitCode=1})
