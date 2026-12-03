const assert = require('node:assert/strict')
const { readFileSync } = require('node:fs')
const { createHash } = require('node:crypto')
const { createRequire } = require('node:module')
const path = require('node:path'), vm = require('node:vm')
const root = path.resolve(__dirname, '../../..'), req = createRequire(path.join(root, 'web/package.json'))
const vue = req('vue'), ts = req('typescript'), { parse, compileScript } = req('@vue/compiler-sfc')
const bytes = readFileSync(path.join(root, 'web/src/components/AlertNoticeLogDevPreview.vue'))
const sha = createHash('sha256').update(bytes).digest('hex')
assert.ok(['59760c30c81dfc3be37509fccd7478befbbc0b02f5dbaf33c188f67bd4f8962e', '577a24b867870cc82e173e6935bc898abcaa09233355f465f73f004ca69b8d34'].includes(sha), 'unexpected component SHA: ' + sha)
let source = bytes.toString('utf8')
assert.equal((source.match(/import\.meta\.env\.DEV/g) || []).length, 1)
source = source.replace('import.meta.env.DEV', 'true')
const parsed = parse(source); assert.deepEqual(parsed.errors, [])
const compiled = compileScript(parsed.descriptor, { id: 'iw105-csv-test' })
const js = ts.transpileModule(compiled.content, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 } }).outputText
const downloads = [], revoked = []
let latestBlob = null
const fakeUrl = { createObjectURL(blob) { latestBlob = blob; return 'blob:iw105-synthetic' }, revokeObjectURL(value) { revoked.push(value) } }
const document = { createElement(tag) { assert.equal(tag, 'a'); return { href:'', download:'', click() { downloads.push({ href:this.href, name:this.download, blob:latestBlob }) } } } }
const context = { exports: {}, require: name => name === 'vue' ? vue : (() => { throw Error('unexpected import ' + name) })(), Blob, URL:fakeUrl, document, Date, console }
vm.runInNewContext(js, context, { timeout: 5000 })
const component = context.exports.default; component.render = () => null
const renderer = vue.createRenderer({ createElement: () => ({}), createText: () => ({}), createComment: () => ({}), setText() {}, setElementText() {}, parentNode() { return null }, nextSibling() { return null }, insert() {}, remove() {}, patchProp() {} })
const props = vue.reactive({ developmentPreview:true })
const app = renderer.createApp({ render: () => vue.h(component, props) })
app.mount({}); const s = app._instance.subTree.component.setupState
let checks = 0
function check(ok, label) { assert.ok(ok, label); checks++; console.log('PASS ' + label) }
// Independent small CSV parser: the output must use quoted cells and CRLF
// row separators; doubled quotes and line breaks inside a cell are data.
function parseCsv(text) {
  const rows = []; let row = [], i = 0
  while (i < text.length) {
    assert.equal(text[i++], '"', 'cell must start quoted')
    let value = '', closed = false
    while (i < text.length) {
      const ch = text[i++]
      if (ch !== '"') { value += ch; continue }
      if (text[i] === '"') { value += '"'; i++; continue }
      closed = true; break
    }
    assert.ok(closed, 'cell missing closing quote'); row.push(value)
    if (i === text.length) { rows.push(row); break }
    if (text[i] === ',') { i++; continue }
    assert.equal(text.slice(i, i + 2), '\r\n', 'invalid row delimiter')
    i += 2; rows.push(row); row = []
  }
  return rows
}
async function main() {
  s.exportCsv()
  check(downloads.length === 0, 'no query cannot export')
  // Only test fixture objects are changed; neither the component source nor any external data is changed.
  s.fixtures[0].noticeInformation = '合成,內容 "A"\r\n第二行'
  s.fixtures[1].recipient = 'DEV,"收件者"'
  s.alertEventId = 'EVT-0001'; s.queryLogs()
  check(s.resultRows.length === 2, 'query selects exactly two synthetic rows')
  const expectedRows = Array.from(s.resultRows, row => [row.alertEventName, row.itemNo, row.noticeLevel, row.recipient, row.recipientType,
    row.noticeInformation, row.noticeTime, row.alertEventId, row.logId, row.informationId].map(String))
  s.exportCsv()
  check(downloads.length === 1 && downloads[0].name === 'IW105-alert-notice-log-DEV.csv', 'exports one correctly named DEV CSV')
  check(downloads[0].href === 'blob:iw105-synthetic' && revoked.length === 1 && revoked[0] === downloads[0].href, 'anchor uses and revokes the generated object URL')
  check(downloads[0].blob.type === 'text/csv;charset=utf-8', 'CSV declares UTF-8 content type')
  const raw = Buffer.from(await downloads[0].blob.arrayBuffer())
  check(raw.subarray(0,3).equals(Buffer.from([0xef,0xbb,0xbf])), 'UTF-8 BOM bytes are present')
  const csv = raw.subarray(3).toString('utf8'), rows = parseCsv(csv)
  const headers = ['AlertEventName','ItemNo','NoticeLevel','Recipient','RecipientType','NoticeInformation','NoticeTime','EventID','ShortLogID','InformationID']
  check(JSON.stringify(rows[0]) === JSON.stringify(headers), 'column names and order match the export')
  check(rows.length === 3 && rows.every(row => row.length === headers.length), 'header and exactly two selected rows have ten columns')
  check(JSON.stringify(rows.slice(1)) === JSON.stringify(expectedRows), 'UTF-8 Chinese, commas, quotes and line breaks round-trip exactly')
  s.alertEventId = 'EVT-0002'; s.exportCsv()
  check(s.queryChanged && downloads.length === 1, 'changed conditions cannot export stale results')
  s.alertEventId = 'NO-SYNTHETIC-MATCH'; s.queryLogs(); s.exportCsv()
  check(s.resultRows.length === 0 && downloads.length === 1, 'empty result cannot export')
  s.alertEventId = 'EVT-0001'; s.queryLogs(); props.developmentPreview = false; await vue.nextTick(); s.exportCsv()
  check(downloads.length === 1 && !s.usesDevelopmentPreview, 'disabled DEV preview cannot export')
  app.unmount()
  console.log(`PASS ${checks} IW105 CSV checks; SHA-256 ${sha}; synthetic memory only`)
}
main().catch(error => { console.error(error); process.exitCode = 1 })
