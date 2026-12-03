const assert = require('node:assert/strict')
const { readFileSync } = require('node:fs')
const { createHash } = require('node:crypto')
const { createRequire } = require('node:module')
const path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..'), req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/SystemMonitorServiceBasisDevPreview.vue'))
const sha = createHash('sha256').update(bytes).digest('hex')
assert.ok(['9c6d3a81b9d0d3556680cb4f7fcef63e88efc9f74e88354be154d566b5b42250', '7bb29d22e2788e5ffcc3dd87d4a91698396b4658afcc79726aa1e6b684256d29'].includes(sha), 'unexpected component SHA: ' + sha)
let source = bytes.toString('utf8')
assert.equal((source.match(/import\.meta\.env\.DEV/g) || []).length, 1)
source = source.replace('import.meta.env.DEV', 'true')
const parsed = parse(source); assert.deepEqual(parsed.errors, [])
const compiled = compileScript(parsed.descriptor, { id: 'ss602-test' })
const js = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
const context = { exports: {}, require: name => name === 'vue' ? vue : (() => { throw Error('unexpected import ' + name) })(), window: { confirm: () => false }, console }
vm.runInNewContext(js, context, { timeout: 5000 })
const component = context.exports.default; component.render = () => null
const renderer = vue.createRenderer({ createElement: () => ({}), createText: () => ({}), createComment: () => ({}), setText() {}, setElementText() {}, parentNode() { return null }, nextSibling() { return null }, insert() {}, remove() {}, patchProp() {} })
function mount() {
  const props = vue.reactive({ currentUserNo: 'QA-A', developmentPreview: true })
  const app = renderer.createApp({ render: () => vue.h(component, props) })
  app.mount({}); return { app, s: app._instance.subTree.component.setupState }
}
let checks = 0
function check(ok, label) { assert.ok(ok, label); checks++; console.log('PASS ' + label) }
function main() {
  {
    const { app, s } = mount()
    check(s.activeService?.id === 'svc-1' && !s.showFileDetail, 'initial synthetic service uses Interface details')
    s.openDetailEditor('add')
    Object.assign(s.detailDraft, { address:'https://qa.demo.invalid/check', method:'', headers:'1', body:'{"qa":true}' })
    s.saveDetail(false)
    check(s.detailEditorOpen && s.interfaces.length === 2 && s.detailError.includes('Request Method'), 'missing method rejects before add')
    s.detailDraft.method='0'; s.detailDraft.headers=''; s.saveDetail(false)
    check(s.detailEditorOpen && s.interfaces.length === 2 && s.detailError.includes('Headers'), 'missing headers rejects before add')
    s.detailDraft.headers='1'; s.detailDraft.body=''; s.saveDetail(false)
    check(s.detailEditorOpen && s.interfaces.length === 2 && s.detailError.includes('Body'), 'missing body rejects before add')
    s.detailDraft.body='{"qa":true}'; s.saveDetail(false)
    const created = s.interfaces.find(row => row.address === 'https://qa.demo.invalid/check')
    check(s.interfaces.length === 3 && created?.method === 0 && created?.headers === 1 && created?.parentId === 'svc-1', 'valid POST JSON interface added once')
    check(s.editorMode === 'edit' && s.detailEditorOpen, 'Apply turns added interface into edit')
    s.detailDraft.body='{"qa":2}'; s.saveDetail(true)
    check(s.interfaces.length === 3 && s.interfaces.find(row => row.id === created.id)?.dataStamp === 1 && !s.detailEditorOpen, 'Confirm edits added interface without duplicating')
    check(s.interfaces.find(row => row.id === 'if-1')?.body === '<healthCheck>dev</healthCheck>', 'existing interface remains unchanged')
    app.unmount()
  }
  {
    const { app, s } = mount()
    s.openDetailEditor('add')
    Object.assign(s.detailDraft, { address:'https://ym-es.demo.invalid/health', method:'0', headers:'0', body:'<synthetic/>' })
    s.saveDetail(false)
    check(s.interfaces.length === 2 && s.detailError.includes('已有此地址'), 'duplicate Interface address rejected')
    app.unmount()
  }
  {
    const { app, s } = mount()
    const sourceCount = s.services.length
    s.openServiceEditor('copy'); s.saveService(false)
    check(s.services.length === sourceCount + 1 && s.activeService?.serviceName === 'YMES Web Site-COPY', 'copy Apply creates one synthetic parent')
    check(s.serviceEditorOpen && s.editorMode === 'edit', 'copy Apply changes editor to edit')
    s.saveService(true)
    check(s.services.length === sourceCount + 1 && s.services.filter(row => row.serviceName === 'YMES Web Site-COPY').length === 1, 'copy Confirm does not create a duplicate')
    check(s.interfaces.some(row => row.id === 'if-1' && row.parentId === 'svc-1'), 'copy does not change original Interface')
    app.unmount()
  }
  {
    const { app, s } = mount()
    s.activateDetail('if-1'); s.requestDeleteDetail()
    check(!!s.dialog && s.dialog.message.includes('YMES Web Site') && s.dialog.message.includes('ym-es.demo.invalid'), 'delete confirmation identifies parent and target')
    s.dialog = null
    check(s.interfaces.length === 2 && s.interfaces.some(row => row.id === 'if-1'), 'cancel does not delete Interface')
    s.requestDeleteDetail(); s.confirmDialog()
    check(!s.interfaces.some(row => row.id === 'if-1') && s.interfaces.some(row => row.id === 'if-2') && s.files.length === 2, 'confirmed delete affects only selected Interface')
    app.unmount()
  }
  {
    const { app, s } = mount()
    s.openServiceEditor('add'); s.serviceDraft.serviceName='QA-BAD'; s.serviceDraft.serviceType='0'; s.serviceDraft.monitorType='0'; s.saveService(false)
    check(s.services.length === 4 && s.editorError.includes('IIS'), 'IIS with file monitoring rejected')
    s.serviceDraft.serviceType='1'; s.serviceDraft.monitorType='1'; s.saveService(false)
    check(s.services.length === 4 && s.editorError.includes('Windows Service'), 'Windows Service with interface monitoring rejected')
    app.unmount()
  }
  console.log(`PASS ${checks} source-linked SS602 checks; SHA-256 ${sha}; synthetic memory only`)
}
try { main() } catch (error) { console.error(error); process.exitCode = 1 }
