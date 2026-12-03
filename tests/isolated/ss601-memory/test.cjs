const assert = require('node:assert/strict')
const { readFileSync } = require('node:fs')
const { createHash } = require('node:crypto')
const { createRequire } = require('node:module')
const path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..'), req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/SystemMonitorNodeBasisDevPreview.vue'))
const sha = createHash('sha256').update(bytes).digest('hex')
assert.ok(['82f05ff8c889bc4f130a92bc708519f9507a751f499423da26271d0e5b76fc02', '3e1461c6ba7f1a758d15325610357725a6fc1f0b68849741a1164b223c9a3f0b'].includes(sha), 'unexpected component SHA: ' + sha)
let source = bytes.toString('utf8')
assert.equal((source.match(/import\.meta\.env\.DEV/g) || []).length, 1)
source = source.replace('import.meta.env.DEV', 'true')
const parsed = parse(source); assert.deepEqual(parsed.errors, [])
const compiled = compileScript(parsed.descriptor, { id: 'ss601-test' })
const js = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
let allowConfirm = false, confirms = 0
const context = { exports: {}, require: name => name === 'vue' ? vue : (() => { throw Error('unexpected import '+name) })(),
  window: { confirm() { confirms++; return allowConfirm } }, console }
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
    s.queryText = '192.0.2.11'; s.applySearch()
    check(s.visibleNodes.length === 1 && !s.activeNode, 'search leaves no selected hidden node')
    s.openNodeEditor('add')
    Object.assign(s.draft, { nodeIp:'192.0.2.99', nodeName:'QA-NEW', serverName:'qa-new.demo.invalid', port:'9444', monitorFrequency:'5', sendMail:false })
    s.saveNode(false)
    check(s.nodes.length === 5 && s.nodes.filter(n => n.nodeName === 'QA-NEW').length === 1, 'add after search creates one new node')
    check(s.appliedQuery === '' && s.queryText === '' && s.activeNode?.nodeName === 'QA-NEW', 'add clears filter and selects the new node')
    check(s.editorMode === 'edit' && s.editorOpen, 'Apply keeps new node in edit mode')
    s.saveNode(true)
    check(s.nodes.length === 5 && !s.editorOpen, 'subsequent confirm updates rather than duplicates')
    app.unmount()
  }
  {
    const { app, s } = mount()
    s.activateNode('node-2'); s.openNodeEditor('edit')
    s.draft.serverName = 'node-b-new.demo.invalid'; s.saveNode(true)
    s.activateNode('node-1')
    check(s.visibleTargets.find(t => t.id === 'target-1')?.serverName === 'node-b-new.demo.invalid', 'relationship projects current target ServerName')
    check(s.visibleTargets.find(t => t.id === 'target-2')?.serverName === 'node-central.demo.invalid', 'other relationship remains unchanged')
    app.unmount()
  }
  {
    const { app, s } = mount()
    const before = s.activeNode.dataStamp
    s.selectedTargetIds = ['target-1']; s.requestDeleteTargets()
    check(s.deleteTargetDialogOpen && s.deleteTargetsSnapshot.length === 1, 'delete confirmation snapshots selected relationship')
    s.deleteTargetDialogOpen = false; s.confirmDeleteTargets()
    check(s.monitorTargets.length === 3 && s.activeNode.dataStamp === before, 'cancelled confirmation leaves all relationships unchanged')
    s.selectedTargetIds = ['target-1']; s.requestDeleteTargets(); s.confirmDeleteTargets()
    check(!s.monitorTargets.some(t => t.id === 'target-1') && s.monitorTargets.some(t => t.id === 'target-2') && s.monitorTargets.some(t => t.id === 'target-3'), 'delete removes only selected relationship')
    check(s.activeNode.dataStamp === before + 1 && s.nodes.find(n => n.id === 'node-2').dataStamp === 1, 'delete updates source stamp only')
    app.unmount()
  }
  {
    const { app, s } = mount()
    s.openNodeEditor('add'); s.draft.nodeName = 'UNSAVED'
    allowConfirm = false; const before = confirms; s.closeNodeEditor()
    check(confirms === before + 1 && s.editorOpen && s.draft.nodeName === 'UNSAVED', 'cancel close retains unsaved draft')
    allowConfirm = true; s.closeNodeEditor()
    check(!s.editorOpen && s.nodes.length === 4 && !s.nodes.some(n => n.nodeName === 'UNSAVED'), 'confirm close discards draft without writing')
    app.unmount()
  }
  console.log(`PASS ${checks} source-linked SS601 checks; SHA-256 ${sha}; synthetic memory only`)
}
try { main() } catch (error) { console.error(error); process.exitCode = 1 }
