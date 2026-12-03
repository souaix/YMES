const assert = require('node:assert/strict'), { createHash } = require('node:crypto'), { readFileSync } = require('node:fs')
const { createRequire } = require('node:module'), path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..'), req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/QcVariableItemImport.vue'))
const sha = createHash('sha256').update(bytes).digest('hex')
assert.equal(sha, '5eb62784f9beb359285c39c1b2f91074a890b0d4d903886d192ff38fcb5281e1', 'unexpected baseline source bytes')
let source = bytes.toString('utf8').replaceAll('import.meta.env.DEV', 'true').replaceAll('import.meta.env.BASE_URL', '"/YMES/"')
const parsed = parse(source); assert.equal(parsed.errors.length, 0)
const compiled = compileScript(parsed.descriptor, { id: 'qc214-baseline' })
const js = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
let fetchImpl, calls = 0
const fakeFetch = (url, options) => { assert.ok(String(url).startsWith('http://qc214.synthetic/')); calls++; return fetchImpl(String(url), options) }
const workbook = { createXlsxTemplate() { throw Error('unused') }, parseFirstWorksheetXlsx() { throw Error('unused') }, parseMaterialCsv() { throw Error('unused') } }
const context = { exports: {}, require: name => name === 'vue' ? vue : name === './materialImportWorkbook' ? workbook : (() => { throw Error('unexpected module') })(), fetch: fakeFetch, window: { confirm: () => true, location: { origin: 'http://qc214.synthetic', assign() {} } }, URL, console, localStorage: { getItem() { return null }, setItem() {} } }
vm.runInNewContext(js, context, { timeout: 5000 })
const component = context.exports.default; component.render = () => null
const renderer = vue.createRenderer({ createElement: () => ({}), createText: () => ({}), createComment: () => ({}), setText() {}, setElementText() {}, parentNode() { return null }, nextSibling() { return null }, insert() {}, remove() {}, patchProp() {} })
function mount() {
  const app = renderer.createApp({ render: () => vue.h(component, { apiBaseUrl: '/fake/', currentUserNo: 'QA-A', developmentPreview: false }) }); app.mount({})
  const state = app._instance.subTree.component.setupState
  for (const id of ['QA-A', 'QA-B']) { const row = state.makeRow(state.normalizeData({ QCItemNo: id })); row.selected = true; state.rows.push(row) }
  return { app, state }
}
async function main() {
  let { app, state: s } = mount()
  fetchImpl = async () => { throw Error('synthetic response lost') }
  await s.runRows(false)
  assert.ok(s.rows.every(row => row.selected && !row.locked)); const before = calls
  await s.runRows(false); assert.equal(calls, before + 1)
  console.log('PASS baseline lost response leaves selected rows eligible for a second Save')
  app.unmount()
  ;({ app, state: s } = mount())
  fetchImpl = async () => ({ ok: true, status: 200, text: async () => JSON.stringify({ rows: [{ rowNo: 1, qcItemNo: 'QA-A', succeeded: true, result: 0, execute: 'success' }] }) })
  await s.runRows(false)
  assert.ok(s.rows[1].locked); assert.equal(s.rows[1].execute, 'success')
  console.log('PASS baseline missing second response row is falsely marked successful')
  app.unmount()
  console.log('PASS 2 synthetic baseline checks; source SHA-256 ' + sha)
}
main().catch(error => { console.error(error); process.exitCode = 1 })
