const assert=require('node:assert/strict'),{createHash}=require('node:crypto'),{readFileSync}=require('node:fs')
const {createRequire}=require('node:module'),path=require('node:path'),vm=require('node:vm')
const root=path.resolve(__dirname,'../../..'),req=createRequire(path.join(root,'web/package.json'))
const vue=req('vue'),ts=req('typescript'),{parse,compileScript}=req('@vue/compiler-sfc')
const bytes=readFileSync(path.join(root,'web/src/components/QcChartDataImport.vue'))
const sha=createHash('sha256').update(bytes).digest('hex')
assert.equal(sha,'6646acd9015ef0752f37cf9a37a41a72c6848f9a3a8fc3f351d1266bc48b3a4d')
const sfc=parse(bytes.toString('utf8').replaceAll('import.meta.env.DEV','true').replaceAll('import.meta.env.BASE_URL','"/YMES/"'))
assert.equal(sfc.errors.length,0)
const script=compileScript(sfc.descriptor,{id:'qc302-baseline'})
const js=ts.transpileModule(script.content,{compilerOptions:{module:ts.ModuleKind.CommonJS,target:ts.ScriptTarget.ES2022}}).outputText
let fetchImpl,calls=0
const fakeFetch=(url,options)=>{assert.ok(String(url).startsWith('https://qc302.synthetic/'));calls++;return fetchImpl(url,options)}
const workbook={createXlsxTemplate(){throw Error('unused')},parseFirstWorksheetXlsx(){throw Error('unused')},parseMaterialCsv(){throw Error('unused')}}
const context={exports:{},require:name=>name==='vue'?vue:name==='./materialImportWorkbook'?workbook:name==='../utils/apiError'?{apiErrorMessage:async()=> 'synthetic error'}:name==='./ActionConfirmationDialog.vue'?{}:name==='../composables/useActionConfirmation'?{useActionConfirmation:()=>({confirmationMessage:vue.ref(''),requestConfirmation:async()=>true,resolveConfirmation(){}})}:(()=>{throw Error('unexpected dependency '+name)})(),fetch:fakeFetch,window:{location:{origin:'https://qc302.synthetic',assign(){}}},URL,console}
vm.runInNewContext(js,context,{timeout:5000})
const component=context.exports.default;component.render=()=>null
const renderer=vue.createRenderer({createElement:()=>({}),createText:()=>({}),createComment:()=>({}),setText(){},setElementText(){},parentNode(){return null},nextSibling(){return null},insert(){},remove(){},patchProp(){}})
function mount(){const app=renderer.createApp({render:()=>vue.h(component,{apiBaseUrl:'/fake/',currentUserNo:'QA-A',developmentPreview:false})});app.mount({});const s=app._instance.subTree.component.setupState;s.rows.push(s.makeRow({QCItemNo:'QA-A'}),s.makeRow({QCItemNo:'QA-B'}));return {app,s}}
async function main(){
 let {app,s}=mount();let effect=false;fetchImpl=async()=>{effect=true;throw Error('synthetic lost response')};await s.save();const before=calls;assert.equal(effect,true);assert.equal(s.hasExecuted,false);await s.save();assert.equal(calls,before+1);console.log('PASS baseline lost response permits resubmission');app.unmount()
 ;({app,s}=mount());fetchImpl=async()=>({ok:true,status:200,text:async()=>JSON.stringify({rows:[{rowNo:1,qcItemNo:'QA-A',succeeded:true,execute:'success',factorSerial:'QA-FS'}]})});await s.save();assert.equal(s.rows[1].state,'failed');assert.equal(s.rows[1].execute,'API 未回傳此列結果');assert.equal(s.hasExecuted,true);console.log('PASS baseline missing result is displayed as failure');app.unmount()
 console.log('PASS 2 synthetic baseline checks; SHA '+sha)
}
main().catch(e=>{console.error(e);process.exitCode=1})
