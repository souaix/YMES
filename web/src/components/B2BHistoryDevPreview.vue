<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type KeyFieldName = 'KeyField1' | 'KeyField2' | 'KeyField3'
type FlexCriterion = { keyField: KeyFieldName; keyValue: string }
type TransactionRow = {
  // UI identity for in-memory test fixtures only; not a database key.
  fixtureId: string
  transactionId: string
  jobNo: string
  customerNo: string
  programName: string
  serverName: string
  keyFields: [string, string, string]
  keyValues: [string, string, string]
  executionResult: string
  startTime: string
  endTime: string
  runTime: string
  description: string
}

const props = defineProps<{ developmentPreview: boolean }>()
const emit = defineEmits<{ close: [] }>()

function localDateTime(value: Date): string {
  const pad = (part: number) => String(part).padStart(2, '0')
  return `${value.getFullYear()}-${pad(value.getMonth() + 1)}-${pad(value.getDate())}T${pad(value.getHours())}:${pad(value.getMinutes())}:${pad(value.getSeconds())}`
}
function ago(minutes: number): string { return localDateTime(new Date(Date.now() - minutes * 60_000)) }

const demoRows: TransactionRow[] = [
  {
    fixtureId: 'fixture-1', transactionId: 'DEV-TX-20261202-0004', jobNo: 'DEV-B2B-001', customerNo: 'DEV-CUST-A',
    programName: 'funDEV_InventoryOutbound', serverName: 'DEV-B2B-FTP',
    keyFields: ['LotNo', 'DocumentNo', 'Warehouse'], keyValues: ['DEV-LOT-1004', 'DEV-DOC-4404', 'DEV-WH-A'],
    executionResult: 'DEV-SUCCESS', startTime: ago(33), endTime: ago(32), runTime: '12.4',
    description: 'DEV 合成交易完成。沒有呼叫外部系統。',
  },
  {
    fixtureId: 'fixture-2', transactionId: 'DEV-TX-20261202-0003', jobNo: 'DEV-B2B-002', customerNo: 'DEV-CUST-A',
    programName: 'funDEV_PartnerHealthCheck', serverName: 'DEV-B2B-WORKER',
    keyFields: ['PartnerCode', 'RequestNo', 'Region'], keyValues: ['DEV-PARTNER-02', 'DEV-REQ-3303', 'DEV-NORTH'],
    executionResult: 'DEV-FAILED', startTime: ago(71), endTime: ago(70), runTime: '4.8',
    description: 'DEV 合成失敗說明：範例驗證未通過。',
  },
  {
    fixtureId: 'fixture-3', transactionId: 'DEV-TX-20261202-0002', jobNo: 'DEV-B2B-001', customerNo: 'DEV-CUST-B',
    programName: 'funDEV_InventoryOutbound', serverName: 'DEV-B2B-FTP',
    keyFields: ['LotNo', 'DocumentNo', 'Warehouse'], keyValues: ['DEV-LOT-1002', 'DEV-DOC-4402', 'DEV-WH-B'],
    executionResult: 'DEV-SUCCESS', startTime: ago(126), endTime: ago(125), runTime: '8.1',
    description: 'DEV 合成交易完成。',
  },
  {
    fixtureId: 'fixture-4', transactionId: 'DEV-TX-20261202-0001', jobNo: 'DEV-B2B-003', customerNo: 'DEV-CUST-B',
    programName: 'funDEV_ReceiptSubmit', serverName: 'DEV-B2B-SAMBA',
    keyFields: ['ReceiptNo', 'PartnerCode', 'Site'], keyValues: ['DEV-RCP-0021', 'DEV-PARTNER-08', 'DEV-SITE-B'],
    executionResult: 'DEV-RETRY', startTime: ago(204), endTime: ago(203), runTime: '31.0',
    description: 'DEV 合成重試記錄。',
  },
  {
    fixtureId: 'fixture-5', transactionId: 'DEV-TX-20261202-RUN', jobNo: 'DEV-B2B-002', customerNo: 'DEV-CUST-A',
    programName: 'funDEV_PartnerHealthCheck', serverName: 'DEV-B2B-WORKER',
    keyFields: ['PartnerCode', 'RequestNo', 'Region'], keyValues: ['DEV-PARTNER-02', 'DEV-REQ-RUN', 'DEV-NORTH'],
    executionResult: 'DEV-RUNNING', startTime: ago(3), endTime: '', runTime: '',
    description: 'DEV 合成執行中記錄。',
  },
]
demoRows.push({ ...demoRows[0], fixtureId: 'fixture-6', description: 'DEV 合成測試：相同交易編號的另一筆說明。' })

const now = new Date()
const today = new Date(now.getFullYear(), now.getMonth(), now.getDate())
const filters = ref({
  useCustomerNo: false, customerNo: '',
  useJobNo: false, jobNo: '',
  useResult: false, executionResult: '',
  fromDate: localDateTime(today), endDate: localDateTime(now),
})
const flexCriteria = ref<FlexCriterion[]>([])
const pendingKeyField = ref<KeyFieldName>('KeyField1')
const pendingKeyValue = ref('')
const resultRows = ref<TransactionRow[]>([])
const selectedFixtureId = ref('')
const hasQueried = ref(false)
const criteriaChanged = ref(false)
const descriptionText = ref('')
const notice = ref('使用預設日期範圍按「Query」載入 DEV 合成交易。')
const noticeTone = ref<'info' | 'success' | 'warning'>('info')

const resultOptions = [
  { value: 'DEV-SUCCESS', label: 'DEV 成功範例' },
  { value: 'DEV-FAILED', label: 'DEV 失敗範例' },
  { value: 'DEV-RETRY', label: 'DEV 重試範例' },
  { value: 'DEV-RUNNING', label: 'DEV 執行中範例' },
]
const keyFieldOptions: KeyFieldName[] = ['KeyField1', 'KeyField2', 'KeyField3']
const selectedRow = computed(() => resultRows.value.find((row) => row.fixtureId === selectedFixtureId.value) ?? null)
const totalDemoRows = computed(() => demoRows.length)
const resultLabel = (value: string) => resultOptions.find((item) => item.value === value)?.label ?? value
const shortDate = (value: string) => value ? value.replace('T', ' ') : '—'

function showNotice(message: string, tone: 'info' | 'success' | 'warning' = 'info'): void {
  notice.value = message
  noticeTone.value = tone
}
watch([filters, flexCriteria], () => {
  if (hasQueried.value) criteriaChanged.value = true
}, { deep: true, flush: 'sync' })
function matchesFlex(row: TransactionRow): boolean {
  const groups = keyFieldOptions
    .map((keyField) => ({ keyField, values: flexCriteria.value.filter((item) => item.keyField === keyField).map((item) => item.keyValue) }))
    .filter((group) => group.values.length > 0)
  return groups.every((group) => {
    const index = keyFieldOptions.indexOf(group.keyField)
    return group.values.includes(row.keyValues[index])
  })
}
function queryRows(): void {
  const from = new Date(filters.value.fromDate)
  const end = new Date(filters.value.endDate)
  if (Number.isNaN(from.getTime()) || Number.isNaN(end.getTime())) {
    resultRows.value = []
    selectedFixtureId.value = ''
    descriptionText.value = ''
    hasQueried.value = false
    criteriaChanged.value = false
    showNotice('FromDate 與 EndDate 都需要有效時間。', 'warning')
    return
  }
  const rows = demoRows.filter((row) => {
    if (filters.value.useCustomerNo && filters.value.customerNo.trim() && row.customerNo !== filters.value.customerNo.trim()) return false
    if (filters.value.useJobNo && filters.value.jobNo.trim() && row.jobNo !== filters.value.jobNo.trim()) return false
    if (filters.value.useResult && filters.value.executionResult && row.executionResult !== filters.value.executionResult) return false
    const start = new Date(row.startTime).getTime()
    const finish = row.endTime ? new Date(row.endTime).getTime() : Number.NaN
    if (!(start >= from.getTime() && finish <= end.getTime())) return false
    return matchesFlex(row)
  }).sort((left, right) => left.startTime.localeCompare(right.startTime))
  resultRows.value = rows
  selectedFixtureId.value = rows[0]?.fixtureId ?? ''
  descriptionText.value = ''
  hasQueried.value = true
  criteriaChanged.value = false
  showNotice(`DEV 查詢完成，共 ${rows.length} 筆。依來源 Form 的 StartTime 遞增排序；EndTime 為空的列不符合日期條件。`, 'success')
}
function selectRow(row: TransactionRow): void {
  selectedFixtureId.value = row.fixtureId
  descriptionText.value = ''
}
function addFlexCriterion(): void {
  const value = pendingKeyValue.value.trim()
  if (!value) {
    showNotice('請輸入 KeyValue。', 'warning')
    return
  }
  if (flexCriteria.value.some((item) => item.keyField === pendingKeyField.value && item.keyValue === value)) {
    showNotice('這個 KeyField／KeyValue 條件已存在。', 'warning')
    return
  }
  flexCriteria.value.push({ keyField: pendingKeyField.value, keyValue: value })
  pendingKeyValue.value = ''
  showNotice('已加入彈性條件。同一 KeyField 內採 OR，不同 KeyField 之間採 AND。', 'info')
}
function removeFlexCriterion(index: number): void { flexCriteria.value.splice(index, 1) }
function loadDescription(): void {
  if (!selectedRow.value) {
    showNotice('請先選取交易記錄。', 'warning')
    return
  }
  descriptionText.value = selectedRow.value.description
  showNotice('已載入所選列的 Description。WinForms 目前不會呼叫 XML payload Service。', 'success')
}
function clearFilters(): void {
  filters.value.useCustomerNo = false
  filters.value.customerNo = ''
  filters.value.useJobNo = false
  filters.value.jobNo = ''
  filters.value.useResult = false
  filters.value.executionResult = ''
  flexCriteria.value = []
  pendingKeyValue.value = ''
  queryRows()
}
</script>

<template>
  <section class="history-page">
    <template v-if="props.developmentPreview">
      <header class="page-header">
        <div><p class="eyebrow">B2B PLATFORM / ATB02 · DEVELOPMENT PREVIEW</p><h1>B2B排程歷史紀錄查詢</h1><p class="subtitle">依客戶、工作、結果、時間與 3 組交易鍵查詢合成歷程</p></div>
        <button class="button" type="button" @click="emit('close')">返回</button>
      </header>
      <div class="notice" :class="'tone-' + noticeTone"><b>DEV</b><span>{{ notice }}</span></div>
      <section class="summary-row"><article><span>DEV 範例總筆數</span><strong>{{ totalDemoRows }}</strong></article><article><span>目前結果</span><strong>{{ resultRows.length }}</strong></article><article><span>彈性條件</span><strong>{{ flexCriteria.length }}</strong></article><small>所有資料皆為合成值；未讀取 MES 或外部 B2B 記錄。</small></section>

      <section class="filter-card">
        <header><div><p class="eyebrow">QUERY CONDITIONS</p><h2>查詢條件</h2></div><div class="filter-actions"><button class="button" type="button" @click="clearFilters">清除選用條件</button><button class="button primary" type="button" @click="queryRows">Query</button></div></header>
        <div class="filter-grid">
          <label class="check-filter"><input v-model="filters.useCustomerNo" type="checkbox" /> CustomerNo</label><label><span>CustomerNo</span><input v-model="filters.customerNo" :disabled="!filters.useCustomerNo" placeholder="DEV-CUST-A" /></label>
          <label class="check-filter"><input v-model="filters.useJobNo" type="checkbox" /> JobNo</label><label><span>JobNo</span><input v-model="filters.jobNo" :disabled="!filters.useJobNo" placeholder="DEV-B2B-001" /></label>
          <label class="check-filter"><input v-model="filters.useResult" type="checkbox" /> Result</label><label><span>ExecutionResult · DEV lookup</span><select v-model="filters.executionResult" :disabled="!filters.useResult"><option value="">全部合成結果</option><option v-for="option in resultOptions" :key="option.value" :value="option.value">{{ option.label }}</option></select></label>
          <label><span>FromDate</span><input v-model="filters.fromDate" type="datetime-local" step="1" /></label><label><span>EndDate</span><input v-model="filters.endDate" type="datetime-local" step="1" /></label>
        </div>
        <section class="flex-panel"><div class="flex-heading"><div><h3>彈性交易鍵</h3><p>來源支援 KeyField1–3。相同欄位的值採 OR，不同欄位採 AND。</p></div></div>
          <div class="flex-editor"><select v-model="pendingKeyField" aria-label="KeyField"><option v-for="keyField in keyFieldOptions" :key="keyField" :value="keyField">{{ keyField }}</option></select><input v-model="pendingKeyValue" placeholder="輸入 KeyValue" @keydown.enter.prevent="addFlexCriterion" /><button class="button" type="button" @click="addFlexCriterion">加入條件</button></div>
          <div v-if="flexCriteria.length" class="criteria-list"><button v-for="(criterion, index) in flexCriteria" :key="`${criterion.keyField}:${criterion.keyValue}`" class="criterion" type="button" :aria-label="`移除 ${criterion.keyField} ${criterion.keyValue}`" @click="removeFlexCriterion(index)"><span>{{ criterion.keyField }} = {{ criterion.keyValue }}</span><b>×</b></button></div>
          <p v-else class="muted">尚未加入彈性條件。</p>
        </section>
      </section>

      <section class="results-card">
        <header><div><p class="eyebrow">TRANSACTION LOG</p><h2>交易記錄</h2></div><span class="result-count">{{ resultRows.length }} 筆<span v-if="criteriaChanged">（條件已變更；顯示上次查詢結果）</span></span></header>
        <div class="table-wrap"><table><thead><tr><th>Transaction ID</th><th>Job No</th><th>CustomerNo</th><th>ProgramName</th><th>Server Name</th><th>ExecutionResult</th><th>StartTime</th><th>EndTime</th><th>RunTime</th></tr></thead><tbody>
          <tr v-for="row in resultRows" :key="row.fixtureId" :class="{ active: selectedFixtureId === row.fixtureId }" @click="selectRow(row)"><td class="mono transaction-id">{{ row.transactionId }}</td><td class="mono">{{ row.jobNo }}</td><td class="mono">{{ row.customerNo }}</td><td>{{ row.programName.replace(/^fun_?/, '') }}</td><td>{{ row.serverName }}</td><td><span class="result-pill" :class="row.executionResult.toLowerCase()">{{ resultLabel(row.executionResult) }}</span></td><td class="mono">{{ shortDate(row.startTime) }}</td><td class="mono">{{ shortDate(row.endTime) }}</td><td class="mono right">{{ row.runTime || '—' }}</td></tr>
          <tr v-if="!resultRows.length"><td colspan="9" class="empty">目前沒有符合條件的合成交易。請調整條件後重新 Query。</td></tr>
        </tbody></table></div>
        <footer><span>KeyField1–3、KeyValue1–3 與 Description 在 WinForms Grid 隱藏。</span><span>來源以 StartTime 遞增排序，Core 沒有列數上限。</span></footer>
      </section>

      <section class="detail-card">
        <header><div><p class="eyebrow">READ-ONLY DESCRIPTION</p><h2>交易說明</h2></div><div class="detail-actions"><span v-if="selectedRow" class="mono">{{ selectedRow.transactionId }}</span><button class="button" type="button" :disabled="!selectedRow" @click="loadDescription">載入 Description</button></div></header>
        <div v-if="selectedRow" class="key-summary"><div v-for="index in 3" :key="index"><span>KeyField{{ index }}</span><strong>{{ selectedRow.keyFields[index - 1] || '—' }}</strong><code>{{ selectedRow.keyValues[index - 1] || '—' }}</code></div></div>
        <pre v-if="descriptionText" class="description">{{ descriptionText }}</pre><p v-else class="detail-empty">選取一筆記錄並按「載入 Description」。選取其他列會清空此區。</p>
        <p class="xml-note">舊 Form 的 GetXML／SaveXML 按鈕設為隱藏，XML Service 呼叫也已註解。本 DEV 頁不載入 Request／Response payload。</p>
      </section>
    </template>
    <section v-else class="not-ready"><p class="eyebrow">ATB02</p><h1>B2B排程歷史紀錄查詢</h1><p>此頁目前只提供 DEV 合成資料預覽，尚未連接正式服務。</p><button class="button" type="button" @click="emit('close')">返回</button></section>
  </section>
</template>

<style scoped>
.history-page{--ink:#203647;--muted:#738391;--line:#dce5eb;display:flex;min-height:100%;flex-direction:column;gap:15px;padding:22px;background:#f4f7f9;color:var(--ink)}
.page-header,.filter-card>header,.results-card>header,.detail-card>header{display:flex;align-items:center;justify-content:space-between;gap:12px}
.page-header h1{margin:3px 0;font-size:24px}.eyebrow{margin:0;color:#31747c;font-size:10px;font-weight:800;letter-spacing:.13em}.subtitle,.muted{color:var(--muted);font-size:12px}.subtitle{margin:4px 0}
.button{border:1px solid #ccd9e0;border-radius:7px;padding:8px 12px;background:#fff;color:#2c4657;font:inherit;font-size:11px;font-weight:700;cursor:pointer}.button:hover{border-color:#8bb9bc;background:#f5fbfb}.button:disabled{cursor:not-allowed;opacity:.45}.button.primary{border-color:#176d78;background:#176d78;color:#fff}
.notice{display:flex;align-items:center;gap:10px;border:1px solid #b8d9db;border-radius:8px;padding:10px 13px;background:#eaf6f6;color:#315c63;font-size:11px}.notice b{border-radius:4px;padding:4px 6px;background:#d2eaea;color:#155d67;font-size:9px}.tone-success{border-color:#bddfc9;background:#eef8f1;color:#366347}.tone-warning{border-color:#ead4aa;background:#fff8e8;color:#775b29}
.summary-row{display:grid;grid-template-columns:repeat(3,minmax(105px,150px)) 1fr;align-items:center;gap:10px}.summary-row article,.filter-card,.results-card,.detail-card{border:1px solid var(--line);border-radius:10px;background:#fff;box-shadow:0 4px 15px #243c4808}.summary-row article{display:flex;flex-direction:column;gap:4px;padding:11px 13px;color:#71818c;font-size:10px}.summary-row strong{color:#1e3a4c;font-size:20px}.summary-row small{justify-self:end;color:#87949e;font-size:10px}
.filter-card,.results-card,.detail-card{padding:14px}.filter-card h2,.results-card h2,.detail-card h2{margin:2px 0;font-size:15px}.filter-actions,.detail-actions{display:flex;align-items:center;gap:7px}.filter-grid{display:grid;grid-template-columns:110px minmax(160px,1fr) 75px minmax(160px,1fr) 75px minmax(170px,1fr);align-items:end;gap:9px 11px;margin-top:13px}.filter-grid label:not(.check-filter){display:flex;min-width:0;flex-direction:column;gap:5px;color:#607482;font-size:10px;font-weight:700}.filter-grid input,.filter-grid select,.flex-editor input,.flex-editor select{min-width:0;height:34px;border:1px solid #d3dee5;border-radius:6px;padding:7px 8px;background:#fff;color:#263e50;font:inherit;font-size:11px}.filter-grid input:disabled,.filter-grid select:disabled{background:#f1f4f6;color:#96a2aa}.check-filter{display:flex;align-items:center;gap:6px;height:34px;color:#5c7281;font-size:11px;font-weight:700}.check-filter input{accent-color:#176d78}
.flex-panel{margin-top:14px;border-top:1px solid #edf1f4;padding-top:11px}.flex-heading h3{margin:0;font-size:12px}.flex-heading p{margin:4px 0 8px;color:#7c8b95;font-size:10px}.flex-editor{display:flex;max-width:590px;gap:7px}.flex-editor select{width:125px}.flex-editor input{flex:1}.criteria-list{display:flex;flex-wrap:wrap;gap:6px;margin-top:9px}.criterion{display:flex;align-items:center;gap:8px;border:1px solid #cfe0e4;border-radius:999px;padding:5px 9px;background:#f2f8f8;color:#35636b;font:inherit;font-size:10px;cursor:pointer}.criterion b{font-size:14px;line-height:10px}.flex-panel>.muted{margin:7px 0 0;font-size:10px}
.results-card{overflow:hidden;padding:0}.results-card>header{padding:13px 14px}.result-count{color:#71818c;font-size:11px}.table-wrap{max-height:400px;overflow:auto}table{width:100%;min-width:1120px;border-collapse:collapse;font-size:10px;white-space:nowrap}thead{position:sticky;top:0;z-index:1;background:#f2f6f8;color:#586d7b}th,td{padding:9px 8px;border-bottom:1px solid #e9eef2;text-align:left}th{font-size:9px}tbody tr{cursor:pointer}tbody tr:hover{background:#f6fafb}tbody tr.active{background:#eaf5f6}.mono{font-family:Consolas,'SFMono-Regular',monospace;font-size:9px}.transaction-id{color:#185f6b;font-weight:750}.right{text-align:right}.result-pill{display:inline-block;border-radius:999px;padding:4px 7px;background:#edf2f5;color:#576d7b;font-size:9px;font-weight:750}.result-pill.dev-success{background:#e8f5ec;color:#34714a}.result-pill.dev-failed{background:#fff0ed;color:#a4493e}.result-pill.dev-retry{background:#fff6e2;color:#896925}.result-pill.dev-running{background:#e8f1fa;color:#386589}.empty{padding:34px;text-align:center;color:#87949e}.results-card footer{display:flex;justify-content:space-between;gap:12px;padding:9px 14px;color:#85939d;font-size:9px}
.detail-card header{margin-bottom:10px}.key-summary{display:grid;grid-template-columns:repeat(3,1fr);gap:8px;margin:10px 0}.key-summary>div{display:grid;grid-template-columns:100px 1fr;gap:5px;border:1px solid #e8edf0;border-radius:7px;padding:8px;font-size:10px}.key-summary span{color:#7c8b95}.key-summary code{grid-column:2;color:#3c6071}.description{min-height:80px;max-height:240px;overflow:auto;border:1px solid #e4eaee;border-radius:7px;padding:11px;background:#fafcfd;color:#354f60;font:11px/1.6 Consolas,'SFMono-Regular',monospace;white-space:pre-wrap;overflow-wrap:anywhere}.detail-empty,.xml-note{border-radius:7px;padding:10px;background:#f4f7f9;color:#74838e;font-size:10px;line-height:1.5}.xml-note{margin:9px 0 0;background:#fff8e8;color:#80682f}.not-ready{margin:auto;max-width:500px;padding:32px}.not-ready h1{margin:5px 0}.not-ready p:not(.eyebrow){color:var(--muted)}
@media(max-width:1050px){.filter-grid{grid-template-columns:95px 1fr 75px 1fr}.filter-grid label:nth-child(5),.filter-grid label:nth-child(6){grid-column:span 2}.summary-row{grid-template-columns:repeat(3,1fr)}.summary-row small{grid-column:1/-1;justify-self:start}}
@media(max-width:680px){.history-page{padding:13px}.page-header{align-items:flex-start}.page-header h1{font-size:20px}.filter-card>header{align-items:flex-start}.filter-grid{grid-template-columns:1fr 1fr}.filter-grid label{grid-column:span 2}.filter-grid .check-filter{grid-column:auto}.filter-actions{flex-wrap:wrap;justify-content:flex-end}.summary-row{grid-template-columns:repeat(3,1fr)}.summary-row article{padding:8px}.summary-row strong{font-size:17px}.summary-row small{grid-column:1/-1}.flex-editor{flex-wrap:wrap}.flex-editor select{flex:1}.flex-editor input{flex-basis:65%}.results-card footer{flex-direction:column;gap:4px}.key-summary{grid-template-columns:1fr}.detail-card>header{align-items:flex-start}.detail-actions{flex-wrap:wrap;justify-content:flex-end}}
</style>
