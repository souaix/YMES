const assert = require('node:assert/strict')
const { readFileSync } = require('node:fs')
const { createRequire } = require('node:module')
const path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..'), req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const queue = []
const fetch = (url, init) => {
  assert.ok(String(url).startsWith('https://sc216.synthetic/'))
  return new Promise((resolve, reject) => queue.push({ url: String(url), init, resolve, reject }))
}
const response = (payload, ok = true) => ({ ok, status: ok ? 200 : 503, json: async () => payload })
function mount(file, props) {
  const source = readFileSync(path.join(root, 'web/src/components', file), 'utf8')
  const parsed = parse(source); assert.equal(parsed.errors.length, 0)
  const compiled = compileScript(parsed.descriptor, { id: 'sc216-test' })
  const js = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
  const context = { exports: {}, require: name => name === 'vue' ? vue : (() => { throw Error('unexpected module '+name) })(), fetch, URL, Date, window: { location: { origin: 'https://sc216.synthetic' } }, console }
  vm.runInNewContext(js, context, { timeout: 5000 })
  const component = context.exports.default; component.render = () => null
  const renderer = vue.createRenderer({ createElement: () => ({}), createText: () => ({}), createComment: () => ({}), setText() {}, setElementText() {}, parentNode() { return null }, nextSibling() { return null }, insert() {}, remove() {}, patchProp() {} })
  const state = vue.reactive(props)
  const app = renderer.createApp({ render: () => vue.h(component, state) })
  app.mount({}); return { app, state, s: app._instance.subTree.component.setupState }
}
const history = id => ({ bindType:4, totalCount:1, page:1, pageSize:25, pageCount:1, parents:[{ id, qcItemType:1, qcItemNo:id, events:[{ id:'e1' }] }] })
let checks = 0
function check(condition, label) { assert.ok(condition, label); checks++; console.log('PASS ' + label) }
function next() { assert.ok(queue.length, 'missing synthetic request'); return queue.shift() }
async function main() {
  const { app, state, s } = mount('SpcQcItemBindingHisLogApi.vue', { apiBaseUrl:'/YMES/API' })
  s.query.fromDate='2026-11-01T00:00:00'; s.query.endDate='2026-11-10T00:00:00'
  let task=s.runQuery(); next().resolve(response(history('A'))); await task
  check(s.currentResponse?.parents[0]?.id === 'A', 'valid query shows current results')
  s.query.fromDate='2026-11-20T00:00:00'
  check(!s.searched && !s.currentResponse && !s.appliedQuery, 'editing conditions clears previous result immediately')
  await s.runQuery()
  check(!s.currentResponse && !s.searched && s.noticeKind === 'error' && s.error.includes('早於'), 'reversed dates never show old result')
  await s.selectTab('OP')
  check(queue.length === 0 && !s.currentResponse, 'switching tab after invalid query cannot revive old criteria')
  s.query.fromDate='2026-11-01T00:00:00'
  task=s.runQuery(); const delayed=next()
  s.query.endDate='2026-11-09T00:00:00'
  delayed.resolve(response(history('STALE'))); await task
  check(!s.loading && !s.currentResponse && !s.searched && s.noticeKind === 'info', 'late response ignored after criteria change')
  task=s.runQuery(); next().resolve(response(history('B'))); await task
  check(s.currentResponse?.parents[0]?.id === 'B', 'new criteria query succeeds')
  const firstTab=s.selectTab('PRODUCT'), firstTabRequest=next()
  const secondTab=s.selectTab('MATERIALNO'), secondTabRequest=next()
  secondTabRequest.resolve(response(history('CURRENT-TAB'))); await secondTab
  firstTabRequest.resolve(response(history('STALE-TAB'))); await firstTab
  check(s.currentResponse?.parents[0]?.id === 'CURRENT-TAB' && !s.dataByTab.PRODUCT.response, 'late tab result cannot replace current tab')
  const multiPage=history('PAGE-1'); multiPage.pageCount=2
  task=s.runQuery(); next().resolve(response(multiPage)); await task
  task=s.changePage(2); next().resolve(response({detail:'page failed'}, false)); await task
  check(!s.currentResponse && !s.searched && s.error === 'page failed', 'failed page change does not show stale prior page')
  task=s.runQuery(); next().resolve(response({detail:'synthetic failure'}, false)); await task
  check(!s.currentResponse && !s.searched && s.error === 'synthetic failure', 'server failure does not retain previous result')
  task=s.runQuery(); next().resolve(response({parents:[{}]})); await task
  check(!s.currentResponse && !s.searched && s.error.includes('格式無效'), 'malformed success cannot expose partial result')
  s.query.qcItemType=1
  let lookup=s.searchItems(); const oldLookup=next()
  s.onTypeChange({target:{value:'0'}})
  oldLookup.resolve(response({items:[{no:'WRONG',name:'old'}],page:1,pageCount:1,totalCount:1})); await lookup
  check(!s.itemLoading && s.itemOptions.length === 0, 'old item lookup ignored after type change')
  lookup=s.searchItems(); const oldSearch=next(); s.itemSearch='new'
  oldSearch.resolve(response({items:[{no:'OLD',name:'old'}],page:1,pageCount:1,totalCount:1})); await lookup
  check(!s.itemLoading && s.itemOptions.length === 0, 'old item lookup ignored after search text change')
  s.query.qcItemNo='PREVIOUS-ITEM'; s.itemSearch='different search'
  check(s.query.qcItemNo === '', 'changing search text clears the previously selected item')
  s.query.qcItemTypeEnabled=false
  s.query.executeStatusEnabled=false; s.onStatusChange({target:{value:'1'}})
  check(s.query.executeStatusEnabled && s.query.executeStatus === 1, 'choosing execute status enables its filter')
  task=s.runQuery(); const statusRequest=next()
  check(new URL(statusRequest.url).searchParams.get('executeStatus') === '1', 'selected status is actually sent in query')
  statusRequest.resolve(response(history('STATUS'))); await task
  task=s.runQuery(); const oldEnvironment=next(); state.apiBaseUrl='/NEW/API'; await vue.nextTick()
  oldEnvironment.resolve(response(history('OLD-ENV'))); await task
  check(!s.currentResponse && !s.searched && !s.appliedQuery, 'environment change clears and rejects old response')
  task=s.runQuery(); const afterUnmount=next(); app.unmount()
  afterUnmount.resolve(response(history('UNMOUNTED'))); await task
  check(!s.currentResponse, 'unmounted component ignores old response')
  const preview=mount('SpcQcItemBindingHisLogDevPreview.vue', { developmentPreview:true })
  preview.s.query.fromDate='2026-11-01T00:00:00'; preview.s.query.endDate='2026-11-25T00:00:00'; preview.s.runQuery()
  check(preview.s.searched && preview.s.filteredParents.length > 0, 'preview valid dates show synthetic result')
  preview.s.query.fromDate='2026-11-30T00:00:00'; preview.s.runQuery()
  check(!preview.s.searched && preview.s.filteredParents.length === 0 && preview.s.noticeKind === 'error', 'preview reversed dates clear old result')
  preview.s.query.fromDate='2026-11-12T08:15'; preview.s.query.endDate='2026-11-12T08:15'; preview.s.runQuery()
  check(preview.s.searched && preview.s.eventCount === 1, 'preview includes same-second event when datetime input omits seconds')
  preview.app.unmount()
  assert.equal(queue.length, 0)
  console.log(`PASS ${checks} SC216 Vue checks; synthetic fetch only; no database`)
}
main().catch(e => { console.error(e); process.exitCode=1 })
