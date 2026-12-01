<script setup lang="ts">
import { computed, reactive, ref } from 'vue'

type FilterKey = 'psNo' | 'opNo' | 'roNo' | 'moNo' | 'productNo' | 'customerNo' | 'baseLotNo' | 'lotNo'
type LookupKey = 'psNo' | 'opNo' | 'ro' | 'moNo' | 'product' | 'customerNo' | 'baseLotNo' | 'lotNo'
type Product = { productNo: string; version: string; name: string; customerNo: string; psNo: string }
type Operation = { opNo: string; name: string; order: number }
type LotState = { id: string; baseLotNo: string; lotNo: string; productNo: string; productName: string; productVersion: string; roNo: string; itemNo: string; moNo: string; customerNo: string; psNo: string; opNo: string; status: number; curQty: number; wipDate: Date; waitingHours: number; lotSerial: string }
type LotLog = { id: string; lotNo: string; opNo: string; goodQty: number; scrapQty: number; preOpEndTime: Date | null; startTime: Date; endTime: Date | null; lotSerial: string; employees: { eventTime: Date; userNo: string; shiftNo: string; linkName: string; lotRecord: string }[] }
type OutputRow = { productNo: string; productName: string; counts: Record<string, number> }
type Result = { rows: OutputRow[]; states: LotState[]; queriedAt: Date }
type Option = { value: string; label: string; secondary?: string }

const emit = defineEmits<{ close: [] }>()
const operations: Operation[] = [
  { opNo: 'OP110', name: '晶圓外觀檢查', order: 10 },
  { opNo: 'OP230', name: '雷射切割', order: 20 },
  { opNo: 'OP420', name: '晶粒電性測試', order: 30 },
  { opNo: 'OP610', name: '封裝前檢驗', order: 40 },
  { opNo: 'OP820', name: '最終品質檢查', order: 50 },
]
const products: Product[] = [
  { productNo: 'PRD-SIC-04', version: 'A', name: '4 吋碳化矽晶圓', customerNo: 'CUST-ACME', psNo: 'PS-SIC' },
  { productNo: 'PRD-SIC-06', version: 'B', name: '6 吋碳化矽晶圓', customerNo: 'CUST-ACME', psNo: 'PS-SIC' },
  { productNo: 'PRD-PROB-02', version: 'A', name: '探針基板', customerNo: 'CUST-NOVA', psNo: 'PS-PROBE' },
  { productNo: 'PRD-LED-08', version: 'C', name: 'LED 外延片', customerNo: 'CUST-ORBIT', psNo: 'PS-LED' },
]
const allowedStatuses = [0, 1, 2, 3, 4, 31, 5]
const statusNames: Record<number, string> = { 0: 'Queue', 1: 'Running', 2: 'Wait', 3: 'Hold', 4: 'Complete' }
const pad = (value: number) => String(value).padStart(2, '0')
function dateInput(value: Date) { return `${value.getFullYear()}-${pad(value.getMonth() + 1)}-${pad(value.getDate())}T${pad(value.getHours())}:${pad(value.getMinutes())}:${pad(value.getSeconds())}` }
function addDays(date: Date, days: number) { const result = new Date(date); result.setDate(result.getDate() + days); return result }
const now = new Date()
const defaultFrom = new Date(now.getFullYear(), now.getMonth() - 2, now.getDate(), 0, 0, 0)
if (defaultFrom.getMonth() !== (now.getMonth() - 2 + 12) % 12) defaultFrom.setDate(0)
const defaultTo = new Date(now.getFullYear(), now.getMonth(), now.getDate(), 23, 59, 59)

const criteria = reactive({ psNo: '', opNo: '', roNo: '', itemNo: '', moNo: '', productNo: '', productVersion: '', productName: '', customerNo: '', baseLotNo: '', lotNo: '' })
const enabled = reactive<Record<FilterKey, boolean>>({ psNo: true, opNo: false, roNo: false, moNo: false, productNo: false, customerNo: false, baseLotNo: false, lotNo: false })
const wipDateFrom = ref(dateInput(defaultFrom))
const wipDateTo = ref(dateInput(defaultTo))
const fromEnabled = ref(true)
const toEnabled = ref(true)
const lookupField = ref<LookupKey | null>(null)
const lookupSearch = ref('')
const queryError = ref('')
const result = ref<Result | null>(null)
const selectedOperation = ref<Operation | null>(null)
const detailOpen = ref(false)
const selectedLot = ref<LotState | null>(null)
const logsOpen = ref(false)

const fixtureStates: LotState[] = (() => {
  const rows: LotState[] = []
  products.forEach((product, productIndex) => {
    for (let lotIndex = 0; lotIndex < 13; lotIndex += 1) {
      const baseLotNo = `BL-${productIndex + 3}${String(2800 + productIndex * 30 + lotIndex).padStart(5, '0')}`
      const op = operations[(lotIndex + productIndex * 2) % operations.length]
      const status = allowedStatuses[(lotIndex * 3 + productIndex) % allowedStatuses.length]
      const wipDate = addDays(new Date(now.getFullYear(), now.getMonth(), now.getDate(), 8, 0, 0), -((lotIndex * 7 + productIndex * 11) % 72))
      rows.push({
        id: `${baseLotNo}-${op.opNo}`,
        baseLotNo,
        lotNo: `${baseLotNo}-01`,
        productNo: product.productNo,
        productName: product.name,
        productVersion: product.version,
        roNo: `RO-${String(82000 + productIndex * 100 + lotIndex).padStart(6, '0')}`,
        itemNo: String(10 + lotIndex % 4),
        moNo: `MO-${String(610000 + productIndex * 100 + lotIndex).padStart(6, '0')}`,
        customerNo: product.customerNo,
        psNo: product.psNo,
        opNo: op.opNo,
        status,
        curQty: 180 + productIndex * 23 + lotIndex * 7,
        wipDate,
        waitingHours: Number(((productIndex + lotIndex % 5) * 0.37).toFixed(2)),
        lotSerial: `LS-${String(700000 + productIndex * 100 + lotIndex).padStart(7, '0')}`,
      })
    }
  })
  return rows
})()

const lookupOptions: Record<LookupKey, Option[]> = {
  psNo: [...new Set(products.map((item) => item.psNo))].map((value) => ({ value, label: value, secondary: 'Production Segment' })),
  opNo: operations.map((item) => ({ value: item.opNo, label: item.opNo, secondary: item.name })),
  ro: [...new Map(fixtureStates.map((item) => [`${item.roNo}/${item.itemNo}`, { value: item.roNo, label: `${item.roNo} / ${item.itemNo}`, secondary: 'RO No / Item No' }])).values()],
  moNo: [...new Set(fixtureStates.map((item) => item.moNo))].map((value) => ({ value, label: value, secondary: 'Manufacturing Order' })),
  product: products.map((item) => ({ value: item.productNo, label: `${item.productNo} / ${item.version}`, secondary: item.name })),
  customerNo: [...new Set(products.map((item) => item.customerNo))].map((value) => ({ value, label: value, secondary: 'Customer' })),
  baseLotNo: [...new Set(fixtureStates.map((item) => item.baseLotNo))].map((value) => ({ value, label: value, secondary: 'Base Lot' })),
  lotNo: fixtureStates.map((item) => ({ value: item.lotNo, label: item.lotNo, secondary: item.productNo })),
}
const lookupTitles: Record<LookupKey, string> = { psNo: 'Production Segment', opNo: 'Operation', ro: 'Release Order / Item', moNo: 'Manufacturing Order', product: 'Product / Version', customerNo: 'Customer', baseLotNo: 'Base Lot', lotNo: 'Lot' }
const visibleOperations = computed(() => operations)
const currentLookupOptions = computed(() => {
  if (!lookupField.value) return []
  const keyword = lookupSearch.value.trim().toLocaleLowerCase()
  return lookupOptions[lookupField.value].filter((option) => !keyword || `${option.label} ${option.secondary ?? ''}`.toLocaleLowerCase().includes(keyword))
})
const detailStates = computed(() => result.value && selectedOperation.value ? result.value.states.filter((item) => item.opNo === selectedOperation.value?.opNo) : [])
const selectedLogs = computed<LotLog[]>(() => {
  if (!selectedLot.value) return []
  const state = selectedLot.value
  const currentOperationOrder = operations.find((operation) => operation.opNo === state.opNo)?.order ?? operations[0].order
  return operations.filter((operation) => operation.order <= currentOperationOrder).map((operation, index) => {
    const startTime = new Date(state.wipDate.getTime() + (7 + index * 3) * 60 * 60 * 1000)
    const endTime = operation.opNo === state.opNo && state.status === 1 ? null : new Date(startTime.getTime() + (45 + state.curQty % 80) * 60_000)
    const preOpEndTime = index === 0 ? null : new Date(startTime.getTime() - state.waitingHours * 3_600_000)
    return {
      id: `${state.lotSerial}-${operation.opNo}`,
      lotNo: state.lotNo,
      opNo: operation.opNo,
      goodQty: Math.max(0, state.curQty - 3 - index),
      scrapQty: (state.curQty + index) % 4,
      preOpEndTime,
      startTime,
      endTime,
      lotSerial: `${state.lotSerial}-${index + 1}`,
      employees: [0, 1].map((eventIndex) => ({ eventTime: new Date(startTime.getTime() + eventIndex * 20 * 60_000), userNo: `U${String(120 + state.curQty % 30 + eventIndex).padStart(4, '0')}`, shiftNo: eventIndex === 0 ? 'D' : 'N', linkName: eventIndex === 0 ? 'WIP Report' : 'Operation Complete', lotRecord: eventIndex === 0 ? '開始作業' : '批次狀態更新' })),
    }
  })
})
const selectedEmployeeEvents = computed(() => selectedLogs.value.flatMap((log) => log.employees))

function openLookup(key: LookupKey) { lookupField.value = key; lookupSearch.value = '' }
function chooseLookup(option: Option) {
  switch (lookupField.value) {
    case 'psNo': criteria.psNo = option.value; enabled.psNo = true; break
    case 'opNo': criteria.opNo = option.value; enabled.opNo = true; break
    case 'ro': { const [roNo, itemNo] = option.label.split(' / '); criteria.roNo = roNo; criteria.itemNo = itemNo; enabled.roNo = true; break }
    case 'moNo': criteria.moNo = option.value; enabled.moNo = true; break
    case 'product': { const product = products.find((item) => item.productNo === option.value); if (product) { criteria.productNo = product.productNo; criteria.productVersion = product.version; criteria.productName = product.name; enabled.productNo = true }; break }
    case 'customerNo': criteria.customerNo = option.value; enabled.customerNo = true; break
    case 'baseLotNo': criteria.baseLotNo = option.value; enabled.baseLotNo = true; break
    case 'lotNo': criteria.lotNo = option.value; enabled.lotNo = true; break
  }
  lookupField.value = null
}
function prefixMatches(actual: string, requested: string) { return !requested.trim() || actual.toLocaleLowerCase().startsWith(requested.trim().toLocaleLowerCase()) }
function runQuery() {
  queryError.value = ''
  result.value = null
  selectedOperation.value = null
  detailOpen.value = false
  selectedLot.value = null
  logsOpen.value = false
  if (!criteria.psNo.trim()) { queryError.value = '請輸入或選擇 PS No。原視窗要求 PS No 欄位不可空白。'; return }
  if (enabled.roNo && (Boolean(criteria.roNo.trim()) !== Boolean(criteria.itemNo.trim()))) { queryError.value = 'RO No 與 Item No 必須一起輸入。'; return }
  if (enabled.roNo && criteria.itemNo.trim() && !/^\d+$/.test(criteria.itemNo.trim())) { queryError.value = 'Item No 必須為數字。'; return }
  const from = fromEnabled.value && wipDateFrom.value ? new Date(wipDateFrom.value).getTime() : null
  const to = toEnabled.value && wipDateTo.value ? new Date(wipDateTo.value).getTime() : null
  if (from !== null && to !== null && from > to) { queryError.value = 'WIP Date 起日不可晚於迄日。'; return }
  const matches = fixtureStates.filter((item) =>
    (!enabled.psNo || prefixMatches(item.psNo, criteria.psNo)) &&
    (!enabled.opNo || prefixMatches(item.opNo, criteria.opNo)) &&
    (!enabled.roNo || !criteria.roNo.trim() || (prefixMatches(item.roNo, criteria.roNo) && item.itemNo === criteria.itemNo.trim())) &&
    (!enabled.moNo || prefixMatches(item.moNo, criteria.moNo)) &&
    (!enabled.productNo || (prefixMatches(item.productNo, criteria.productNo) && prefixMatches(item.productVersion, criteria.productVersion))) &&
    (!enabled.customerNo || prefixMatches(item.customerNo, criteria.customerNo)) &&
    (!enabled.baseLotNo || prefixMatches(item.baseLotNo, criteria.baseLotNo)) &&
    (!enabled.lotNo || prefixMatches(item.lotNo, criteria.lotNo)) &&
    (from === null || item.wipDate.getTime() >= from) && (to === null || item.wipDate.getTime() <= to),
  )
  const grouped = new Map<string, OutputRow>()
  for (const item of matches) {
    let row = grouped.get(item.productNo)
    if (!row) { row = { productNo: item.productNo, productName: item.productName, counts: Object.fromEntries(visibleOperations.value.map((operation) => [operation.opNo, 0])) }; grouped.set(item.productNo, row) }
    row.counts[item.opNo] = (row.counts[item.opNo] ?? 0) + 1
  }
  result.value = { rows: [...grouped.values()], states: matches, queriedAt: new Date() }
}
function selectOperation(operation: Operation) { selectedOperation.value = operation; detailOpen.value = false; selectedLot.value = null; logsOpen.value = false }
function openDetails() { if (selectedOperation.value) { detailOpen.value = true; selectedLot.value = null; logsOpen.value = false } }
function openLotLogs(state: LotState) { selectedLot.value = state; logsOpen.value = true }
function formatDate(value: Date | null) { return value ? value.toLocaleString('zh-TW', { hour12: false }) : '—' }
function formatHours(value: number | null) { return value === null ? '0.00' : value.toFixed(2) }
function statusLabel(status: number) { return statusNames[status] ?? '' }
function resetFilters() {
  criteria.psNo = ''; criteria.opNo = ''; criteria.roNo = ''; criteria.itemNo = ''; criteria.moNo = ''; criteria.productNo = ''; criteria.productVersion = ''; criteria.productName = ''; criteria.customerNo = ''; criteria.baseLotNo = ''; criteria.lotNo = ''
  Object.assign(enabled, { psNo: true, opNo: false, roNo: false, moNo: false, productNo: false, customerNo: false, baseLotNo: false, lotNo: false })
  wipDateFrom.value = dateInput(defaultFrom); wipDateTo.value = dateInput(defaultTo); fromEnabled.value = true; toEnabled.value = true
  result.value = null; queryError.value = ''; selectedOperation.value = null; detailOpen.value = false; selectedLot.value = null; logsOpen.value = false
}
</script>

<template>
  <main class="rt704">
    <header class="topbar"><div><p class="eyebrow">RPT / RT704 · ONLINE REPORT</p><h1>產品作業站總批數查詢</h1><p class="subtitle">依產品彙總各作業站在製批數，逐站查看批況與報工歷程。</p></div><button class="quiet" type="button" @click="emit('close')">返回</button></header>

    <section class="panel query-panel">
      <div class="filters-grid">
        <div class="field required"><span>PS No <b>必填</b></span><div class="input-pair"><input v-model="criteria.psNo" type="text" placeholder="Production Segment"><button type="button" aria-label="選擇 PS No" @click="openLookup('psNo')">…</button><label class="toggle"><input v-model="enabled.psNo" type="checkbox">套用篩選</label></div></div>
        <div class="field"><span>OP No</span><div class="input-pair"><input v-model="criteria.opNo" type="text" placeholder="作業站前綴"><button type="button" aria-label="選擇 OP No" @click="openLookup('opNo')">…</button><label class="toggle"><input v-model="enabled.opNo" type="checkbox">套用</label></div></div>
        <div class="field"><span>RO No / Item No</span><div class="multi-input"><input v-model="criteria.roNo" type="text" placeholder="RO No"><input v-model="criteria.itemNo" type="text" inputmode="numeric" placeholder="Item No"><button type="button" aria-label="選擇 RO 與 Item" @click="openLookup('ro')">…</button><label class="toggle"><input v-model="enabled.roNo" type="checkbox">套用</label></div></div>
        <div class="field"><span>MO No</span><div class="input-pair"><input v-model="criteria.moNo" type="text" placeholder="工單前綴"><button type="button" aria-label="選擇 MO No" @click="openLookup('moNo')">…</button><label class="toggle"><input v-model="enabled.moNo" type="checkbox">套用</label></div></div>
        <div class="field"><span>Product No / Version</span><div class="product-input"><input v-model="criteria.productNo" type="text" readonly placeholder="從產品視窗選取"><input v-model="criteria.productVersion" type="text" readonly placeholder="Version"><button type="button" aria-label="選擇產品" @click="openLookup('product')">…</button><label class="toggle"><input v-model="enabled.productNo" type="checkbox">套用</label></div><small>{{ criteria.productName || '產品名稱由選取的 Product 帶出' }}</small></div>
        <div class="field"><span>Customer No</span><div class="input-pair"><input v-model="criteria.customerNo" type="text" placeholder="Customer 前綴"><button type="button" aria-label="選擇 Customer" @click="openLookup('customerNo')">…</button><label class="toggle"><input v-model="enabled.customerNo" type="checkbox">套用</label></div></div>
        <div class="field"><span>Base Lot No</span><div class="input-pair"><input v-model="criteria.baseLotNo" type="text" placeholder="基礎批號前綴"><button type="button" aria-label="選擇 Base Lot" @click="openLookup('baseLotNo')">…</button><label class="toggle"><input v-model="enabled.baseLotNo" type="checkbox">套用</label></div></div>
        <div class="field"><span>Lot No</span><div class="input-pair"><input v-model="criteria.lotNo" type="text" placeholder="生產批號前綴"><button type="button" aria-label="選擇 Lot" @click="openLookup('lotNo')">…</button><label class="toggle"><input v-model="enabled.lotNo" type="checkbox">套用</label></div></div>
      </div>
      <div class="date-row"><strong>WIP Date</strong><label><span>From</span><input v-model="wipDateFrom" type="datetime-local" step="1" :disabled="!fromEnabled"><input v-model="fromEnabled" type="checkbox" aria-label="套用 WIP Date From"></label><label><span>To</span><input v-model="wipDateTo" type="datetime-local" step="1" :disabled="!toEnabled"><input v-model="toEnabled" type="checkbox" aria-label="套用 WIP Date To"></label><small>起訖含界，預設最近兩個月。</small></div>
      <p class="hint">字串條件採前綴比對；RO No 與 Item No 必須成對，Item No 僅接受數字。PS No 欄位必填，取消「套用篩選」時依原視窗行為不加入 PS 篩選。</p>
      <div class="actions"><p v-if="queryError" class="notice error">{{ queryError }}</p><p v-else-if="result" class="notice success">符合 {{ result.states.length }} 筆批站狀態，彙整為 {{ result.rows.length }} 項產品。查詢時間 {{ formatDate(result.queriedAt) }}</p><p v-else class="notice">請設定 PS No 後執行查詢；目前未執行。</p><button class="primary" type="button" @click="runQuery">查詢</button><button class="quiet" type="button" @click="resetFilters">清除</button></div>
    </section>

    <section v-if="result" class="panel result-panel"><header class="section-head"><div><p class="eyebrow">LOT COUNT MATRIX</p><h2>產品 × 作業站總批數</h2><small>選取作業站欄位，再按「批況明細」。</small></div><button class="primary" type="button" :disabled="!selectedOperation" @click="openDetails">{{ selectedOperation ? `批況明細 · ${selectedOperation.opNo}` : '批況明細' }}</button></header>
      <div v-if="result.rows.length" class="table-scroll"><table><thead><tr><th>Product No</th><th>Product Name</th><th v-for="operation in visibleOperations" :key="operation.opNo"><strong>{{ operation.opNo }}</strong><small>{{ operation.name }}</small></th></tr></thead><tbody><tr v-for="row in result.rows" :key="row.productNo"><td class="product-code">{{ row.productNo }}</td><td>{{ row.productName }}</td><td v-for="operation in visibleOperations" :key="`${row.productNo}-${operation.opNo}`" class="count-cell"><button type="button" :class="{ selected: selectedOperation?.opNo === operation.opNo }" :aria-label="`${row.productNo} ${operation.opNo} ${row.counts[operation.opNo]} 批，選取作業站`" @click="selectOperation(operation)">{{ row.counts[operation.opNo] }}</button></td></tr></tbody></table></div>
      <p v-else class="empty">沒有符合條件的作業站批次資料。</p><p class="footnote">來源計數為 LotState 列數（非批號 distinct），僅納入 Status 0、1、2、3、4、31、5。DEV 作業站欄為合成 VisibleField；正式 OP 欄與順序須由伺服器授權設定提供。</p>
    </section>

    <footer class="dev-note">唯讀 DEV 預覽 · 所有批次、作業站、報工與人員事件均為合成資料；不呼叫 ReportEngine 或資料庫。</footer>

    <div v-if="detailOpen && selectedOperation" class="backdrop" @click.self="detailOpen = false; selectedLot = null; logsOpen = false"><section class="modal detail-modal" role="dialog" aria-modal="true" aria-labelledby="lot-state-title"><header class="modal-head"><div><p class="eyebrow">ON_OPLOTSTATE</p><h2 id="lot-state-title">作業站批況 · {{ selectedOperation.opNo }} {{ selectedOperation.name }}</h2></div><button class="quiet" type="button" @click="detailOpen = false; selectedLot = null; logsOpen = false">關閉</button></header><p class="hint">依所選 OP 與主查詢條件列出批次；Legacy 明細不再限制矩陣中被點選的產品列。</p><div class="table-scroll"><table><thead><tr><th>Lot No</th><th>Product No</th><th>Status</th><th>Cur Qty</th><th>Waiting Time (hr)</th><th></th></tr></thead><tbody><tr v-for="state in detailStates" :key="state.id"><td class="product-code">{{ state.lotNo }}</td><td>{{ state.productNo }}</td><td><span class="status-pill" :data-status="state.status">{{ statusLabel(state.status) }}</span></td><td class="number">{{ state.curQty.toLocaleString() }}</td><td class="number">{{ state.waitingHours.toFixed(2) }}</td><td><button class="link-button" type="button" @click="openLotLogs(state)">批歷程</button></td></tr><tr v-if="!detailStates.length"><td colspan="6" class="empty">沒有符合的批況資料。</td></tr></tbody></table></div><p class="footnote">狀態顯示依來源 Form：0 Queue、1 Running、2 Wait、3 Hold、4 Complete；31、5 等未映射值顯示空白。Waiting Time 為合成值。</p></section></div>

    <div v-if="logsOpen && selectedLot" class="backdrop front" @click.self="logsOpen = false"><section class="modal log-modal" role="dialog" aria-modal="true" aria-labelledby="lot-log-title"><header class="modal-head"><div><p class="eyebrow">ON_LOTLOG</p><h2 id="lot-log-title">批歷程 · {{ selectedLot.lotNo }}</h2></div><button class="quiet" type="button" @click="logsOpen = false">返回批況</button></header><div class="table-scroll"><table><thead><tr><th>Lot No</th><th>OP No</th><th>Good Qty</th><th>Scrap Qty</th><th>Pre OP End</th><th>Start Time</th><th>End Time</th><th>Waiting (hr)</th><th>Handle (hr)</th><th>Lot Serial</th></tr></thead><tbody><tr v-for="log in selectedLogs" :key="log.id"><td>{{ log.lotNo }}</td><td>{{ log.opNo }}</td><td class="number">{{ log.goodQty }}</td><td class="number">{{ log.scrapQty }}</td><td>{{ formatDate(log.preOpEndTime) }}</td><td>{{ formatDate(log.startTime) }}</td><td>{{ formatDate(log.endTime) }}</td><td class="number">{{ formatHours(log.preOpEndTime ? (log.startTime.getTime() - log.preOpEndTime.getTime()) / 3_600_000 : null) }}</td><td class="number">{{ formatHours(log.endTime ? (log.endTime.getTime() - log.startTime.getTime()) / 3_600_000 : null) }}</td><td>{{ log.lotSerial }}</td></tr></tbody></table></div><h3 class="event-title">作業人員事件 · Cont_Employee</h3><div class="table-scroll"><table><thead><tr><th>Event Time</th><th>User No</th><th>Shift No</th><th>Link Name</th><th>Lot Record</th></tr></thead><tbody><tr v-for="event in selectedEmployeeEvents" :key="`${event.userNo}-${event.eventTime.toISOString()}`"><td>{{ formatDate(event.eventTime) }}</td><td>{{ event.userNo }}</td><td>{{ event.shiftNo }}</td><td>{{ event.linkName }}</td><td>{{ event.lotRecord }}</td></tr></tbody></table></div><p class="footnote">Core 批歷程只讀 `TBLWIPLOTLOG.Status=1`，依 LotNo 查報工；作業人員依 LotSerial 關聯，Lot Record 再依 LotSerial／EventTime 子查詢。DEV 僅示意合成事件。</p></section></div>

    <div v-if="lookupField" class="backdrop" @click.self="lookupField = null"><section class="modal lookup-modal" role="dialog" aria-modal="true" aria-labelledby="lookup-title"><header class="modal-head"><div><p class="eyebrow">SYNTHETIC LOOKUP</p><h2 id="lookup-title">{{ lookupTitles[lookupField] }}</h2></div><button class="quiet" type="button" @click="lookupField = null">關閉</button></header><input v-model="lookupSearch" class="search" type="search" placeholder="搜尋合成候選值"><div class="lookup-list"><button v-for="option in currentLookupOptions" :key="`${option.value}-${option.label}`" type="button" @click="chooseLookup(option)"><strong>{{ option.label }}</strong><span>{{ option.secondary }}</span></button><p v-if="!currentLookupOptions.length" class="empty">沒有候選資料。</p></div><p class="footnote">對應來源 lookup service；內容只使用 DEV 合成資料。</p></section></div>
  </main>
</template>

<style scoped>
.rt704{--ink:#203149;--muted:#748399;--line:#dce4ed;min-height:100%;padding:24px;background:#f4f7fb;color:var(--ink);font:14px/1.45 Inter,"Noto Sans TC",sans-serif}.topbar,.panel,.dev-note{max-width:1560px;margin-left:auto;margin-right:auto}.topbar,.section-head,.modal-head{display:flex;justify-content:space-between;align-items:flex-start;gap:14px}.topbar{margin-bottom:18px}.eyebrow{margin:0;color:#087f82;font-size:11px;font-weight:800;letter-spacing:.12em}.topbar h1{margin:3px 0 4px;font-size:26px}.subtitle,.section-head small{margin:0;color:var(--muted)}.panel{margin-bottom:15px;padding:17px;background:#fff;border:1px solid var(--line);border-radius:13px;box-shadow:0 4px 16px #20365008}.filters-grid{display:grid;grid-template-columns:repeat(4,minmax(205px,1fr));gap:13px 12px}.field{display:grid;gap:6px;min-width:0;color:#526176;font-size:11px;font-weight:800}.field>span{display:flex;gap:7px;align-items:center}.field b{padding:2px 5px;border-radius:5px;color:#a43e39;background:#fff0ed;font-size:9px}.input-pair,.multi-input,.product-input{display:flex;gap:5px;min-width:0}.input-pair input,.multi-input input,.product-input input{width:100%;min-width:0;height:36px;padding:7px 8px;border:1px solid #ced8e4;border-radius:7px;color:var(--ink);background:white;font:inherit;font-size:12px}.multi-input input:first-child,.product-input input:first-child{flex:1.2}.multi-input input:nth-child(2),.product-input input:nth-child(2){flex:.7}.input-pair>button,.multi-input>button,.product-input>button{width:34px;flex:none;border:1px solid var(--line);border-radius:7px;background:#fff;color:#087e82;font-weight:800;cursor:pointer}.toggle{display:flex;align-items:center;gap:3px;white-space:nowrap;color:#718096;font-size:9px;font-weight:600}.toggle input,.date-row input[type=checkbox]{accent-color:#087e82}.field>small{min-height:13px;color:#8290a2;font-size:10px}.date-row{display:flex;align-items:center;gap:12px;flex-wrap:wrap;margin-top:16px;padding:12px;background:#f7f9fb;border:1px solid #e7edf3;border-radius:10px}.date-row>strong{min-width:84px;color:#526176;font-size:11px}.date-row label{display:flex;align-items:center;gap:6px;color:#718096;font-size:10px}.date-row input[type=datetime-local]{max-width:250px;min-width:200px;padding:7px 6px;border:1px solid #ced8e4;border-radius:7px;background:#fff;color:var(--ink);font:inherit;font-size:11px}.date-row input:disabled{background:#f0f2f5;color:#9aa4b1}.date-row small,.hint,.footnote{color:#8290a2;font-size:11px}.hint{margin:10px 0 0}.actions{display:flex;align-items:center;gap:8px;margin-top:10px}.notice{flex:1;margin:0;padding:9px 11px;border-radius:8px;background:#f2f5f8;color:#5b6a7d;font-size:12px}.notice.error{color:#ad4827;background:#fff0ea}.notice.success{color:#176b57;background:#ebf8f3}.quiet,.primary{padding:8px 12px;border:1px solid var(--line);border-radius:8px;font-weight:700;cursor:pointer}.quiet{background:#fff;color:#405069}.primary{background:#087e82;color:#fff;border-color:#087e82}.primary:disabled{opacity:.45;cursor:not-allowed}.section-head{align-items:center;margin-bottom:12px}.section-head h2,.modal h2{margin:2px 0;font-size:17px}.section-head small{display:block;margin-top:3px;font-size:11px}.table-scroll{overflow:auto}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{min-width:96px;padding:9px 10px;border-bottom:1px solid #edf1f5;text-align:left}thead th{background:#f7f9fb;color:#657387;font-size:11px}th strong,th small{display:block}th small{margin-top:3px;color:#8793a3;font-size:9px;font-weight:500}.product-code{font-weight:700;color:#334761}.count-cell{text-align:right}.count-cell button{min-width:46px;padding:6px 8px;border:1px solid transparent;border-radius:6px;background:transparent;color:#116d75;font:inherit;font-weight:800;font-variant-numeric:tabular-nums;cursor:pointer}.count-cell button:hover,.count-cell button.selected{border-color:#81c9c5;background:#e9f8f6}.number{text-align:right;font-variant-numeric:tabular-nums}.empty{padding:25px;text-align:center;color:var(--muted)}.footnote{margin:10px 0 0}.dev-note{margin-top:6px;color:#8a97a8;font-size:11px}.backdrop{position:fixed;z-index:50;inset:0;display:grid;place-items:center;padding:20px;background:#10223875}.backdrop.front{z-index:60}.modal{display:flex;flex-direction:column;width:min(100%,1200px);max-height:88vh;padding:18px;background:#fff;border:1px solid var(--line);border-radius:14px;box-shadow:0 22px 70px #07162544}.modal-head{padding-bottom:12px;border-bottom:1px solid var(--line)}.modal-head h2{font-size:18px}.detail-modal .table-scroll,.log-modal .table-scroll{margin-top:10px}.detail-modal table,.log-modal table{min-width:780px}.status-pill{display:inline-flex;min-width:60px;justify-content:center;padding:3px 7px;border-radius:999px;background:#eff3f7;color:#5b6a7d;font-size:10px}.status-pill[data-status="1"]{background:#e4f6f0;color:#167557}.status-pill[data-status="2"],.status-pill[data-status="3"]{background:#fff3df;color:#9a6b18}.link-button{padding:5px 8px;border:0;border-radius:6px;background:#effafa;color:#087e82;font:inherit;font-weight:700;cursor:pointer}.log-modal{width:min(100%,1450px)}.event-title{margin:18px 0 0;font-size:14px}.lookup-modal{width:min(100%,620px)}.search{margin:12px 0;padding:9px 11px;border:1px solid #ced8e4;border-radius:8px;font:inherit}.lookup-list{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:7px;overflow:auto}.lookup-list button{display:grid;gap:3px;padding:10px;text-align:left;border:1px solid var(--line);border-radius:8px;background:#fff;color:var(--ink);cursor:pointer}.lookup-list button:hover{background:#effafa;border-color:#a9d9d7}.lookup-list span{color:#8592a2;font-size:10px}@media(max-width:1050px){.filters-grid{grid-template-columns:repeat(2,minmax(200px,1fr))}}@media(max-width:680px){.rt704{padding:14px}.filters-grid{grid-template-columns:1fr}.actions{align-items:stretch;flex-direction:column}.actions .primary,.actions .quiet{align-self:flex-end}.topbar h1{font-size:22px}.date-row{align-items:flex-start;flex-direction:column}.date-row input[type=datetime-local]{max-width:100%;min-width:0}.lookup-list{grid-template-columns:1fr}}
</style>
