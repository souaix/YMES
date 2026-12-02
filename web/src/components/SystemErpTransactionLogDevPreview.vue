<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type ResultStatus = 'success' | 'fail'
type XmlTab = 'InXML' | 'OutXML' | 'MessageXML' | 'ExceptionXML'

interface TransactionLogRow {
  id: string
  transactionId: string
  moduleId: string
  functionId: string
  computerName: string
  userNo: string
  sendTime: string
  result: ResultStatus
  keyValue: string
  exceptionFun: string
  createDate: string
  errorCode: string
  errorType: number
  logClass: string
  inXml: string
  outXml: string
  messageXml: string
  exceptionXml: string
}

interface QueryFilter {
  keyValue: string
  result: string
  exceptionFun: string
  searchXml: string
  fromDate: string
  endDate: string
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), {
  developmentPreview: false,
  currentUserNo: '',
})
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

function pad(value: number): string { return String(value).padStart(2, '0') }
function toLocalInput(value: Date): string {
  return value.getFullYear() + '-' + pad(value.getMonth() + 1) + '-' + pad(value.getDate()) + 'T' + pad(value.getHours()) + ':' + pad(value.getMinutes())
}
function todayStart(): Date { const date = new Date(); date.setHours(0, 0, 0, 0); return date }
function ago(minutes: number): string { return new Date(Date.now() - minutes * 60 * 1000).toISOString() }
function formatDate(value: string): string { return new Date(value).toLocaleString('zh-TW', { hour12: false }) }

const exampleInXml = '<Request><TransactionID>ERP-260402-018</TransactionID><OrderNo>MO26040218</OrderNo><Operation>Release</Operation></Request>'
const seedRows: TransactionLogRow[] = [
  {
    id: 'dev-erp-001', transactionId: 'ERP-260402-018', moduleId: 'ERP', functionId: 'MO_RELEASE',
    computerName: 'ERP-GW-01', userNo: '11019', sendTime: ago(18), result: 'fail', keyValue: 'MO26040218',
    exceptionFun: 'SendWorkOrder', createDate: ago(18), errorCode: '0000-200001', errorType: 1, logClass: 'ERP',
    inXml: exampleInXml,
    outXml: '<Response><Status>Rejected</Status><Code>MO_LOCKED</Code></Response>',
    messageXml: '<Message><Text>Manufacturing order is locked</Text></Message>',
    exceptionXml: '<Exception><Code>MO_LOCKED</Code><Detail>Order is being updated by another process.</Detail></Exception>',
  },
  {
    id: 'dev-erp-002', transactionId: 'ERP-260402-017', moduleId: 'ERP', functionId: 'MO_RELEASE',
    computerName: 'ERP-GW-01', userNo: '11019', sendTime: ago(51), result: 'success', keyValue: 'MO26040217',
    exceptionFun: 'SendWorkOrder', createDate: ago(51), errorCode: '0000-999999', errorType: 2, logClass: 'ERP',
    inXml: '<Request><TransactionID>ERP-260402-017</TransactionID><OrderNo>MO26040217</OrderNo><Operation>Release</Operation></Request>',
    outXml: '<Response><Status>Accepted</Status><OrderNo>MO26040217</OrderNo></Response>',
    messageXml: '<Message><Text>Work order released</Text></Message>', exceptionXml: '',
  },
  {
    id: 'dev-erp-003', transactionId: 'ERP-260402-016', moduleId: 'WIP', functionId: 'REPORT_OUTPUT',
    computerName: 'MES-APP-02', userNo: '22008', sendTime: ago(94), result: 'fail', keyValue: 'LOT2604021601',
    exceptionFun: 'ReportLotOutput', createDate: ago(94), errorCode: '0000-200002', errorType: 1, logClass: 'ERP',
    inXml: '<Request><LotNo>LOT2604021601</LotNo><Quantity>120</Quantity></Request>',
    outXml: '<Response><Status>Rejected</Status></Response>',
    messageXml: '<Message><Text>ERP material code was not mapped</Text><Material>MAT-404</Material></Message>',
    exceptionXml: '<Exception><Code>ITEM_MAPPING_MISSING</Code><Material>MAT-404</Material></Exception>',
  },
  {
    id: 'dev-erp-004', transactionId: 'ERP-260402-015', moduleId: 'ERP', functionId: 'MO_RELEASE',
    computerName: 'ERP-GW-02', userNo: '11019', sendTime: ago(136), result: 'success', keyValue: 'MO26040215',
    exceptionFun: 'SendWorkOrder', createDate: ago(136), errorCode: '0000-999999', errorType: 2, logClass: 'ERP',
    inXml: '<Request><TransactionID>ERP-260402-015</TransactionID><OrderNo>MO26040215</OrderNo></Request>',
    outXml: '<Response><Status>Accepted</Status></Response>',
    messageXml: '<Message><Text>Work order synchronized</Text></Message>', exceptionXml: '',
  },
  {
    id: 'dev-erp-005', transactionId: 'ERP-260402-014', moduleId: 'WIP', functionId: 'REPORT_OUTPUT',
    computerName: 'MES-APP-02', userNo: '22008', sendTime: ago(230), result: 'success', keyValue: 'LOT2604021403',
    exceptionFun: 'ReportLotOutput', createDate: ago(230), errorCode: '0000-999999', errorType: 2, logClass: 'ERP',
    inXml: '<Request><LotNo>LOT2604021403</LotNo><Quantity>80</Quantity></Request>',
    outXml: '<Response><Status>Accepted</Status><Quantity>80</Quantity></Response>',
    messageXml: '<Message><Text>Lot output reported</Text></Message>', exceptionXml: '',
  },
]

const now = new Date()
const fromDateInput = ref(toLocalInput(todayStart()))
const endDateInput = ref(toLocalInput(now))
const keyValueInput = ref('')
const resultInput = ref('')
const exceptionFunInput = ref('')
const searchXmlInput = ref('')
const queryFilter = ref<QueryFilter | null>(null)
const selectedId = ref<string | null>(null)
const xmlLoadedId = ref<string | null>(null)
const activeTab = ref<XmlTab>('InXML')
const notice = ref('DEV 合成資料；查詢與 XML 操作只在瀏覽器記憶體模擬，不呼叫 Service 或資料庫。')
const validationError = ref('')
const isQueried = ref(false)
const queryInputs = () => JSON.stringify([fromDateInput.value, endDateInput.value, keyValueInput.value, resultInput.value, exceptionFunInput.value, searchXmlInput.value])
const queriedInputs = ref('')
const queryDirty = computed(() => isQueried.value && queryInputs() !== queriedInputs.value)

function resetPreview(): void {
  fromDateInput.value = toLocalInput(todayStart())
  endDateInput.value = toLocalInput(new Date())
  keyValueInput.value = ''; resultInput.value = ''; exceptionFunInput.value = ''; searchXmlInput.value = ''
  queryFilter.value = null; queriedInputs.value = ''; isQueried.value = false
  selectedId.value = null; xmlLoadedId.value = null; activeTab.value = 'InXML'
  validationError.value = ''
  notice.value = 'DEV 合成資料；查詢與 XML 操作只在瀏覽器記憶體模擬，不呼叫 Service 或資料庫。'
}
watch([usesDevelopmentPreview, () => props.currentUserNo], resetPreview, { flush: 'sync' })
watch([fromDateInput, endDateInput, keyValueInput, resultInput, exceptionFunInput, searchXmlInput], () => {
  selectedId.value = null; xmlLoadedId.value = null; activeTab.value = 'InXML'
}, { flush: 'sync' })

const exceptionFunOptions = computed(() => [...new Set(seedRows.map((row) => row.exceptionFun).filter(Boolean))].sort())
const xmlTabs: XmlTab[] = ['InXML', 'OutXML', 'MessageXML', 'ExceptionXML']
const visibleRows = computed(() => {
  if (!queryFilter.value) return []
  return seedRows
    .filter((row) => matchesQuery(row, queryFilter.value!))
    .sort((a, b) => a.sendTime.localeCompare(b.sendTime))
})
const selectedRow = computed(() => visibleRows.value.find((row) => row.id === selectedId.value) ?? null)
const xmlIsLoaded = computed(() => !queryDirty.value && selectedRow.value !== null && xmlLoadedId.value === selectedRow.value.id)
const activeXml = computed(() => {
  const row = selectedRow.value
  if (!row) return ''
  const values: Record<XmlTab, string> = {
    InXML: row.inXml,
    OutXML: row.outXml,
    MessageXML: row.messageXml,
    ExceptionXML: row.exceptionXml,
  }
  return values[activeTab.value]
})

function matchesQuery(row: TransactionLogRow, filter: QueryFilter): boolean {
  if (filter.keyValue && !row.keyValue.includes(filter.keyValue)) return false
  if (filter.result && row.result !== filter.result) return false
  if (filter.exceptionFun && row.exceptionFun !== filter.exceptionFun) return false
  const from = filter.fromDate ? new Date(filter.fromDate).getTime() : Number.NEGATIVE_INFINITY
  const end = filter.endDate ? new Date(filter.endDate).getTime() : Number.POSITIVE_INFINITY
  const created = new Date(row.createDate).getTime()
  if (created < from || created > end) return false
  if (filter.searchXml) {
    const xmlValues = [row.inXml, row.outXml, row.messageXml, row.exceptionXml]
    if (!xmlValues.some((value) => value.includes(filter.searchXml))) return false
  }
  return true
}

function query(): void {
  if (!usesDevelopmentPreview.value) return
  queryFilter.value = null; queriedInputs.value = ''; isQueried.value = false
  selectedId.value = null; xmlLoadedId.value = null; activeTab.value = 'InXML'
  validationError.value = ''
  if (!fromDateInput.value || !endDateInput.value) {
    validationError.value = '請輸入起訖日期。'
    return
  }
  const from = new Date(fromDateInput.value).getTime()
  const end = new Date(endDateInput.value).getTime()
  if (!Number.isFinite(from) || !Number.isFinite(end)) {
    validationError.value = '請輸入有效的起訖日期。'
    return
  }
  if (from > end) {
    validationError.value = 'From Date 不可晚於 End Date。'
    return
  }
  queryFilter.value = {
    keyValue: keyValueInput.value.trim() ? keyValueInput.value : '',
    result: resultInput.value,
    exceptionFun: exceptionFunInput.value,
    searchXml: searchXmlInput.value,
    fromDate: fromDateInput.value,
    endDate: endDateInput.value,
  }
  queriedInputs.value = queryInputs()
  isQueried.value = true
  selectedId.value = visibleRows.value[0]?.id ?? null
  xmlLoadedId.value = null
  notice.value = searchXmlInput.value
    ? '已套用 XML 內容搜尋；來源會載入四個 XML 欄位比對，再從主清單移除 XML 欄位。'
    : '查詢完成；主清單只載入交易摘要，選取記錄後按 TakeXML 載入 XML 詳細內容。'
}

function selectRow(row: TransactionLogRow): void {
  if (!usesDevelopmentPreview.value || queryDirty.value || !visibleRows.value.some((item) => item.id === row.id)) return
  selectedId.value = row.id
  xmlLoadedId.value = null
  notice.value = '已選取交易記錄；TakeXML 會依記錄 ID 取得詳細 XML。'
}

function takeXml(): void {
  if (!usesDevelopmentPreview.value || queryDirty.value || !selectedRow.value) return
  xmlLoadedId.value = selectedRow.value.id
  notice.value = '已載入交易 ID ' + selectedRow.value.id + ' 的 InXML、OutXML、MessageXML 與 ExceptionXML。'
}

function saveXml(): void {
  if (!usesDevelopmentPreview.value || queryDirty.value || !xmlIsLoaded.value || !selectedRow.value) return
  const row = selectedRow.value
  const xml = activeXml.value
  const parsed = new DOMParser().parseFromString(xml, 'application/xml')
  const mustWrap = activeTab.value === 'MessageXML' || activeTab.value === 'ExceptionXML'
    || parsed.documentElement.localName === 'parsererror'
  const output = mustWrap ? document.implementation.createDocument('', 'Value') : parsed
  if (mustWrap) output.documentElement.textContent = xml
  const content = '<?xml version="1.0" encoding="utf-8"?>\n' + new XMLSerializer().serializeToString(output)
  const blob = new Blob([content], { type: 'application/xml;charset=utf-8' })
  const url = URL.createObjectURL(blob)
  const anchor = document.createElement('a')
  anchor.href = url
  anchor.download = row.transactionId + '-' + activeTab.value + '.xml'
  anchor.click()
  window.setTimeout(() => URL.revokeObjectURL(url), 0)
  notice.value = '已將目前 ' + activeTab.value + ' 以 XML 檔下載。'
}
</script>

<template>
  <main v-if="usesDevelopmentPreview" class="erp-log-page">
    <header class="page-head">
      <div>
        <p class="eyebrow">SYS SS403 · ERP TRANSACTION LOG</p>
        <h1>外部系統整合交易紀錄</h1>
        <p>查詢 ERP 交易摘要，按 TakeXML 載入單筆傳輸內容。</p>
      </div>
      <div class="head-actions">
        <span v-if="props.currentUserNo" class="user-chip">使用者 {{ props.currentUserNo }}</span>
        <button class="quiet" @click="emit('close')">Close</button>
      </div>
    </header>

    <p class="dev-note">{{ notice }}</p>

    <section class="filter-panel">
      <label><span>From Date</span><input v-model="fromDateInput" type="datetime-local"></label>
      <label><span>End Date</span><input v-model="endDateInput" type="datetime-local"></label>
      <label><span>Key Value</span><input v-model="keyValueInput" placeholder="輸入鍵值片段"></label>
      <label><span>Result</span><select v-model="resultInput"><option value="">全部</option><option value="fail">fail</option><option value="success">success</option></select></label>
      <label><span>ExceptionFun</span><select v-model="exceptionFunInput"><option value="">全部</option><option v-for="name in exceptionFunOptions" :key="name" :value="name">{{ name }}</option></select></label>
      <label><span>Search XML</span><input v-model="searchXmlInput" placeholder="搜尋 XML 文字"></label>
      <div class="query-action"><button class="primary" @click="query">Query</button></div>
      <p v-if="queryDirty" class="validation-error">條件已變更，請重新查詢後再操作。</p>
      <p v-if="validationError" class="validation-error">{{ validationError }}</p>
    </section>

    <section class="panel list-panel">
      <div class="panel-title">
        <div><h2>交易清單</h2><small>{{ isQueried ? '共 ' + visibleRows.length + ' 筆合成資料' : '尚未查詢' }}</small></div>
        <button :disabled="queryDirty || !selectedRow" @click="takeXml">TakeXML</button>
      </div>
      <div class="table-wrap">
        <table>
          <thead><tr><th>Send Time</th><th>Transaction ID</th><th>Key Value</th><th>ExceptionFun</th><th>Result</th><th>Computer Name</th><th>Curuser NO</th><th>Module ID</th><th>Function ID</th></tr></thead>
          <tbody>
            <tr v-for="row in visibleRows" :key="row.id" :class="{ selected: row.id === selectedId }" tabindex="0" @click="selectRow(row)" @keydown.enter="selectRow(row)">
              <td class="date-cell">{{ formatDate(row.sendTime) }}</td><td>{{ row.transactionId }}</td><td>{{ row.keyValue }}</td><td>{{ row.exceptionFun }}</td>
              <td><span class="status" :class="row.result">{{ row.result }}</span></td><td>{{ row.computerName }}</td><td>{{ row.userNo }}</td><td>{{ row.moduleId }}</td><td>{{ row.functionId }}</td>
            </tr>
            <tr v-if="isQueried && !visibleRows.length"><td colspan="9" class="empty">沒有符合條件的 DEV 假資料。</td></tr>
            <tr v-if="!isQueried"><td colspan="9" class="empty">設定條件後按 Query。</td></tr>
          </tbody>
        </table>
      </div>
      <div class="panel-foot"><span>依 SendTime 升冪排序；來源沒有分頁。</span><span>搜尋 XML 時比對 InXML、OutXML、MessageXML、ExceptionXML。</span></div>
    </section>

    <section v-if="xmlIsLoaded && selectedRow" class="panel xml-panel">
      <div class="panel-title">
        <div><h2>XML 詳細內容</h2><small>{{ selectedRow.transactionId }} · ID {{ selectedRow.id }}</small></div>
        <button @click="saveXml">SaveXML</button>
      </div>
      <nav class="xml-tabs" aria-label="XML 類型">
        <button v-for="tab in xmlTabs" :key="tab" :class="{ active: tab === activeTab }" @click="activeTab = tab">{{ tab }}</button>
      </nav>
      <pre class="xml-content">{{ activeXml || '(無內容)' }}</pre>
    </section>
    <section v-else class="xml-placeholder">
      <strong>{{ selectedRow ? '尚未載入 XML 詳細內容' : '請先查詢並選取一筆交易記錄' }}</strong>
      <span>來源在查詢時預設只回傳摘要，按 TakeXML 才依 ID 讀取詳細 XML。</span>
    </section>

    <footer class="source-foot">畫面及資料均為 DEV 合成內容。此頁不呼叫 Service、Oracle 或 PostgreSQL。</footer>
  </main>
  <main v-else class="preview-off">此模組只提供 DEV 假資料預覽。</main>
</template>

<style scoped>
.erp-log-page{height:100%;overflow:auto;padding:22px 26px 26px;background:#f4f7fb;color:#17243a;font:14px/1.45 "Segoe UI",Arial,sans-serif}
.page-head,.panel-title,.head-actions{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-head{margin-bottom:14px}.page-head h1{margin:2px 0;font-size:26px}.page-head p{margin:3px 0;color:#64748b}.eyebrow{margin:0;color:#587399;font-size:11px;font-weight:700;letter-spacing:.11em}
.head-actions button,.panel-title button,.query-action button,.xml-tabs button{border:1px solid #c7d2df;border-radius:6px;background:#fff;color:#24415e;padding:8px 12px;cursor:pointer;font:inherit}.head-actions button:hover,.panel-title button:hover,.xml-tabs button:hover{background:#f5f9fd}.user-chip{color:#64748b;font-size:12px}.dev-note{margin:10px 0;padding:10px 12px;border:1px solid #c9d9eb;border-radius:8px;background:#edf5ff;color:#31557b}
.filter-panel{display:grid;grid-template-columns:repeat(4,minmax(145px,1fr));gap:12px;margin:14px 0;padding:14px;border:1px solid #d9e1eb;border-radius:9px;background:#fff}.filter-panel label{display:flex;flex-direction:column;gap:5px;color:#586b82;font-size:12px}.filter-panel input,.filter-panel select{min-width:0;width:100%;box-sizing:border-box;border:1px solid #ccd6e2;border-radius:6px;padding:8px;background:#fff;color:#1d2d43;font:inherit}.filter-panel input[type=datetime-local]{font-size:12px}.query-action{align-self:end}.query-action .primary{border-color:#225d9b;background:#225d9b;color:#fff}.validation-error{grid-column:1/-1;margin:0;color:#a32e31;font-size:12px}
.panel{border:1px solid #d9e1eb;border-radius:9px;background:#fff;box-shadow:0 2px 8px #21354a0a}.panel-title{padding:12px 14px;border-bottom:1px solid #edf0f4}.panel-title h2{margin:0;font-size:16px}.panel-title small{display:block;color:#718096;font-size:11px}.panel-title button:disabled{opacity:.45;cursor:not-allowed}.table-wrap{overflow:auto;max-height:300px}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th{text-align:left;background:#f7f9fc;color:#68798e;font-weight:600;position:sticky;top:0;z-index:1}td,th{padding:9px 10px;border-bottom:1px solid #edf0f4}tbody tr{cursor:pointer}tbody tr.selected{background:#eaf3ff}tbody tr:hover{background:#f5f9fe}.date-cell{font-variant-numeric:tabular-nums}.status{display:inline-block;padding:2px 7px;border-radius:12px;font-size:11px}.status.success{background:#e7f6ed;color:#257043}.status.fail{background:#fdecec;color:#a32e31}.empty{text-align:center;color:#8996a5;padding:24px}.panel-foot{display:flex;justify-content:space-between;gap:10px;padding:9px 13px;color:#7a899b;font-size:11px}
.xml-panel{margin-top:14px}.xml-tabs{display:flex;gap:6px;padding:10px 12px 0}.xml-tabs button{border-bottom-left-radius:0;border-bottom-right-radius:0}.xml-tabs button.active{border-color:#8fb0d2;background:#edf5ff;color:#174c80}.xml-content{min-height:160px;max-height:380px;overflow:auto;margin:0;padding:16px;background:#101b2b;color:#d7e7f8;font:12px/1.6 Consolas,"Courier New",monospace;white-space:pre-wrap;word-break:break-word}.xml-placeholder{display:flex;flex-direction:column;gap:5px;margin-top:14px;padding:19px;border:1px dashed #c8d4e1;border-radius:9px;background:#fff;color:#65768b}.xml-placeholder strong{color:#31465e}.source-foot{padding-top:12px;color:#8290a1;font-size:11px}.preview-off{height:100%;display:grid;place-items:center;color:#8290a1}
@media(max-width:1000px){.filter-panel{grid-template-columns:repeat(2,minmax(145px,1fr))}}@media(max-width:620px){.erp-log-page{padding:14px}.page-head{align-items:flex-start;flex-direction:column}.filter-panel{grid-template-columns:1fr}.panel-foot{flex-direction:column}.head-actions{width:100%}}
</style>
