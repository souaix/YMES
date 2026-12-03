const assert = require('node:assert/strict')
const { readFileSync } = require('node:fs')
const { createHash } = require('node:crypto')
const { createRequire } = require('node:module')
const path = require('node:path')
const vm = require('node:vm')
const root = path.resolve(__dirname, '../../..')
const req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/PmAccSopDevPreview.vue'))
const source = bytes.toString('utf8')
assert.equal((source.match(/import\.meta\.env\.DEV/g) || []).length, 1)
const parsed = parse(source.replace('import.meta.env.DEV', 'true'))
assert.equal(parsed.errors.length, 0)
const compiled = compileScript(parsed.descriptor, { id: 'pm-accplan-synthetic' })
const code = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
const memory = new Map()
const localStorage = { getItem: key => memory.get(key) ?? null, setItem: (key, value) => memory.set(key, String(value)), removeItem: key => memory.delete(key) }
const context = { exports: {}, window: { localStorage }, require: name => { if (name === 'vue') return vue; throw Error(`Unexpected dependency ${name}`) }, Date, console }
vm.runInNewContext(code, context)
const component = context.exports.default
component.render = () => null
const n = () => ({})
const renderer = vue.createRenderer({ createElement: n, createText: n, createComment: n, setText() {}, setElementText() {}, parentNode() { return null }, nextSibling() { return null }, insert() {}, remove() {}, patchProp() {} })
const key = 'ymes.dev.pm.acc-sop-basis.v1:QA-A'
let checks = 0
function check(label, fn) { fn(); checks++; console.log(`PASS ${label}`) }
function mount() {
  const app = renderer.createApp({ render: () => vue.h(component, { developmentPreview: true, currentUserNo: 'QA-A' }) })
  app.mount({})
  return { app, state: app._instance.subTree.component.setupState }
}
function openPlan(s) {
  s.chooseRow(s.rows.find(row => row.no === 'ACC-SOP-2026-VLV-01'))
  s.openPlanData()
  assert.equal(s.dialog, 'plan')
}
function duplicatePlan(s) {
  const first = s.fixture.plans.find(row => row.serialNo === '261128-000000101')
  s.fixture.plans.push({ ...first, equipmentNo: 'QA-DUPLICATE', date: '2026-12-16' })
  return first
}
function main() {
  memory.clear()
  let { app, state: s } = mount()
  const cleanFixture = JSON.parse(JSON.stringify(s.fixture))
  openPlan(s)
  s.selectedPlanSerialNo = '261128-000000101'; s.openPlanAdjust()
  assert.equal(s.dialog, 'plan-adjust')
  s.planAdjustDate = '2026-12-20'; s.confirmPlanAdjust()
  check('unique selected plan updates with current actor', () => {
    const plan = s.fixture.plans.find(row => row.serialNo === '261128-000000101')
    assert.equal(plan.date, '2026-12-20'); assert.equal(plan.reviser, 'QA-A'); assert.equal(s.dialog, 'plan')
    assert.equal(s.fixture.plans.find(row => row.serialNo === '261128-000000102').date, '2027-01-15')
  })
  app.unmount()

  const corrupt = structuredClone(cleanFixture)
  corrupt.plans.push({ ...corrupt.plans[0], equipmentNo: 'QA-DUPLICATE' })
  const raw = JSON.stringify(corrupt); memory.set(key, raw)
  ;({ app, state: s } = mount())
  check('duplicate serial fixture is rejected without overwriting storage', () => {
    assert.equal(s.fixture.rows.length, 0); assert.match(s.notice, /無法讀取/); assert.equal(memory.get(key), raw)
  })
  s.openPlanData(); check('rejected fixture cannot open plan', () => assert.equal(s.dialog, null))
  app.unmount()

  const missing = structuredClone(cleanFixture); missing.plans[0].serialNo = '  '
  const missingRaw = JSON.stringify(missing); memory.set(key, missingRaw)
  ;({ app, state: s } = mount())
  check('blank serial fixture is rejected without overwriting storage', () => {
    assert.equal(s.fixture.rows.length, 0); assert.match(s.notice, /無法讀取/); assert.equal(memory.get(key), missingRaw)
  })
  app.unmount()

  const logsOverlap = structuredClone(cleanFixture); logsOverlap.logs[0].serialNo = logsOverlap.plans[0].serialNo
  memory.set(key, JSON.stringify(logsOverlap)); ({ app, state: s } = mount())
  check('historical log may share an active plan serial', () => assert.equal(s.fixture.rows.length, 3))
  app.unmount()

  memory.clear(); ({ app, state: s } = mount()); openPlan(s)
  duplicatePlan(s); s.selectedPlanSerialNo = '261128-000000101'; s.openPlanAdjust()
  check('duplicate introduced after opening prevents selection and adjust', () => {
    assert.equal(s.planSerialsValid, false); assert.equal(s.planRows.length, 0); assert.equal(s.dialog, 'plan')
    assert.match(s.planDialogNotice, /不唯一/); assert.equal(memory.size, 0)
  })
  app.unmount()

  memory.clear(); ({ app, state: s } = mount()); openPlan(s)
  s.selectedPlanSerialNo = '261128-000000101'; s.openPlanAdjust(); s.planAdjustDate = '2026-12-20'
  const first = duplicatePlan(s); s.confirmPlanAdjust()
  check('duplicate introduced after adjust opens prevents write', () => {
    assert.equal(s.dialog, 'plan-adjust'); assert.match(s.planAdjustError, /不唯一/)
    assert.equal(first.date, '2026-12-15'); assert.equal(memory.size, 0)
  })
  app.unmount()
  console.log(`PASS ${checks} source-linked synthetic checks; component SHA-256 ${createHash('sha256').update(bytes).digest('hex')}`)
}
main()
