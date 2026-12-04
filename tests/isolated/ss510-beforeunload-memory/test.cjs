const assert = require('node:assert/strict')
const { createHash } = require('node:crypto')
const { readFileSync } = require('node:fs')
const { createRequire } = require('node:module')
const path = require('node:path')
const vm = require('node:vm')

const root = path.resolve(__dirname, '../../..')
const req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue')
const ts = req('typescript')
const { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/SystemFunctionControlDevPreview.vue'))
const source = parse(bytes.toString('utf8'))
assert.equal(source.errors.length, 0)
const code = ts.transpileModule(compileScript(source.descriptor, { id: 'ss510-beforeunload' }).content, {
  compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 },
}).outputText
const listeners = new Set()
let confirmAnswer = false
const fakeWindow = {
  addEventListener(type, handler) { assert.equal(type, 'beforeunload'); listeners.add(handler) },
  removeEventListener(type, handler) { assert.equal(type, 'beforeunload'); listeners.delete(handler) },
  confirm() { return confirmAnswer },
}
const context = { exports: {}, window: fakeWindow, require: name => { assert.equal(name, 'vue'); return vue } }
vm.runInNewContext(code, context, { timeout: 5000 })
const component = context.exports.default
component.render = () => null
const renderer = vue.createRenderer({ createElement: () => ({}), createText: () => ({}), createComment: () => ({}), setText() {}, setElementText() {}, parentNode() { return null }, nextSibling() { return null }, insert() {}, remove() {}, patchProp() {} })
const props = vue.reactive({ developmentPreview: true, currentUserNo: 'QA-A' })
const host = { render() { return props.developmentPreview && props.currentUserNo.trim() ? vue.h(component, { key: props.currentUserNo.trim(), currentUserNo: props.currentUserNo }) : null } }
const app = renderer.createApp(host)
app.mount({})
const state = () => app._instance.subTree.component.setupState
let count = 0
function check(label, fn) { fn(); count++; console.log('PASS ' + label) }
function unload() {
  const event = { prevented: false, returnValue: 'original', preventDefault() { this.prevented = true } }
  for (const listener of listeners) listener(event)
  return event
}
function edit(s) { s.controlRows[0].description += ' changed' }
async function main() {
  let s = state()
  check('clean initially has no listener', () => assert.equal(listeners.size, 0))
  check('clean unload is not cancelled', () => assert.equal(unload().prevented, false))
  const original = s.controlRows[0].description
  edit(s)
  check('description input immediately registers one listener', () => assert.equal(listeners.size, 1))
  check('dirty unload is cancelled with legacy return value', () => { const e = unload(); assert.equal(e.prevented, true); assert.equal(e.returnValue, '') })
  s.controlRows[0].description = original
  check('reverting input removes listener', () => assert.equal(listeners.size, 0))
  s.controlRows[0].updateDbFlag = 1
  check('flag change registers listener', () => assert.equal(listeners.size, 1))
  s.saveChanges()
  check('saving clears listener', () => assert.equal(listeners.size, 0))
  edit(s); s.discardChanges()
  check('discarding clears listener', () => assert.equal(listeners.size, 0))
  edit(s)
  s.loadFunction(s.functions.find(row => row.key === 'SYS|SYS FUNCTION'))
  check('cancelled function change keeps dirty listener', () => { assert.equal(s.selectedFunctionKey, 'SYS|SYS MODULE'); assert.equal(listeners.size, 1) })
  confirmAnswer = true
  s.loadFunction(s.functions.find(row => row.key === 'SYS|SYS FUNCTION'))
  check('confirmed function change clears listener', () => { assert.equal(s.selectedFunctionKey, 'SYS|SYS FUNCTION'); assert.equal(listeners.size, 0) })
  edit(s)
  props.currentUserNo = 'QA-B'; await vue.nextTick()
  check('identity replacement removes old listener', () => assert.equal(listeners.size, 0))
  s = state(); edit(s)
  check('new identity can register its own listener', () => assert.equal(listeners.size, 1))
  props.developmentPreview = false; await vue.nextTick()
  check('DEV off removes listener', () => assert.equal(listeners.size, 0))
  props.developmentPreview = true; props.currentUserNo = ''; await vue.nextTick()
  check('blank identity does not mount preview or register listener', () => assert.equal(listeners.size, 0))
  props.currentUserNo = 'QA-C'; await vue.nextTick(); s = state(); edit(s)
  app.unmount()
  check('unmount removes dirty listener', () => assert.equal(listeners.size, 0))
  console.log(`PASS ${count} synthetic Vue lifecycle checks; component SHA-256 ${createHash('sha256').update(bytes).digest('hex')}`)
}
main().catch(error => { console.error(error); process.exitCode = 1 })
