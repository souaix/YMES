const assert = require('node:assert/strict')
const { readFileSync } = require('node:fs')
const { createRequire } = require('node:module')
const path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..'), req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
let source = readFileSync(path.join(root, 'web/src/components/QcSpecBasisMaster.vue'), 'utf8')
source = source.replaceAll('import.meta.env.DEV', 'false').replaceAll('import.meta.env.BASE_URL', '"/YMES/"')
const parsed = parse(source); assert.equal(parsed.errors.length, 0)
const compiled = compileScript(parsed.descriptor, { id: 'qc303-route-test' })
const js = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
const requests = []; let currentRow
const fetch = async (url, init = {}) => {
  assert.ok(String(url).startsWith('http://qc303.synthetic/'))
  requests.push({ url: String(url), method: init.method || 'GET' })
  const u = new URL(url), serial = u.searchParams.get('serial'), body = init.body ? JSON.parse(init.body) : {}
  let result = {items:[]}
  if ((!init.method || init.method === 'GET') && u.pathname.endsWith('/api/qc/spec-bases') && currentRow) result = {items:[currentRow]}
  if (init.method === 'PUT') result = {qcSpecSerialNo:serial,qcItemNo:'QA',issueState:0,dataStamp:body.dataStamp+1}
  if (init.method === 'DELETE') result = {qcSpecSerialNo:serial,issueState:body.issueState === 2 ? -1 : body.issueState,dataStamp:body.dataStamp + (body.issueState === 2 ? 1 : 0)}
  if (init.method === 'POST' && u.pathname.endsWith('/approve')) result = {qcSpecSerialNo:serial,issueState:2,dataStamp:body.dataStamp+1}
  if (init.method === 'POST' && u.pathname.endsWith('/disapprove')) result = {qcSpecSerialNo:serial,issueState:0,dataStamp:body.dataStamp+1}
  return { ok: true, status: 200, text: async () => JSON.stringify(result) }
}
const context = { exports: {}, require: name => name === 'vue' ? vue : (() => { throw Error('unexpected module '+name) })(), fetch, URL, URLSearchParams,
  window: { confirm: () => true, location: { origin: 'http://qc303.synthetic', assign() { throw Error('unexpected redirect') } } }, console }
vm.runInNewContext(js, context, { timeout: 5000 })
const component = context.exports.default; component.render = () => null
const renderer = vue.createRenderer({ createElement: () => ({}), createText: () => ({}), createComment: () => ({}), setText() {}, setElementText() {}, parentNode() { return null }, nextSibling() { return null }, insert() {}, remove() {}, patchProp() {} })
const app = renderer.createApp({ render: () => vue.h(component, { apiBaseUrl: '/YMES/', currentUserNo: 'qa', developmentPreview: false }) })
app.mount({}); const s = app._instance.subTree.component.setupState
async function main() {
  await Promise.resolve(); await vue.nextTick(); await Promise.resolve()
  for (let i=0; i<10 && s.pageLoading; i++) { await Promise.resolve(); await vue.nextTick() }
  const item = { qcItemNo: 'QA', qcItemName: 'qa', chartType: 0, specLineType: 0, factors: [] }
  let count = 0
  for (const serial of ['A/B', 'A%2FB', '.', '..', '中 文+?']) for (const action of ['details','update','delete','approve','disapprove']) {
    const state = action === 'disapprove' ? 2 : 0
    const row = { qcSpecSerialNo: serial, qcItemNo: 'QA', qcItemName: 'qa', issueState: state, dataStamp: 1, description: '', creator: '', createDate: '', reviser: '', reviseDate: '', factorValues: {}, factorDisplayValues: {}, details: [] }
    currentRow = row
    s.items = [item]; s.specs = [row]; s.selectedQcItemNo = 'QA'; s.issueState = state; s.selectedSerial = serial; s.selectedSerials = [serial]
    requests.length = 0
    if (action === 'details') await s.loadDetails(row)
    if (action === 'update') { s.draft = row; s.editorMode = 'EDIT'; await s.saveEditor(false) }
    if (action === 'delete') await s.deleteSpec()
    if (action === 'approve') await s.approveSpec()
    if (action === 'disapprove') await s.disapproveSpec()
    const suffix = action === 'details' ? '/details' : action === 'approve' ? '/approve' : action === 'disapprove' ? '/disapprove' : ''
    const expectedMethod = action === 'details' ? 'GET' : action === 'update' ? 'PUT' : action === 'delete' ? 'DELETE' : 'POST'
    const found = requests.filter(r => new URL(r.url).pathname === '/YMES/api/qc/spec-bases-by-key' + suffix && r.method === expectedMethod)
    assert.equal(found.length, 1, action + ' for ' + serial + ': ' + JSON.stringify(requests))
    assert.equal(new URL(found[0].url).searchParams.get('serial'), serial)
    count++; console.log('PASS Vue ' + action + ' ' + JSON.stringify(serial))
  }
  app.unmount(); console.log('RESULT ' + count + '/' + count)
}
main().catch(error => { console.error(error); process.exitCode = 1 })
