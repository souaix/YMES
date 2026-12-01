<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type LookupKind = 'segment' | 'customer' | 'product' | 'operation'
type Option = { code: string; name: string; detail?: string }
type Operation = { code: string; name: string; order: number }
type OutputFact = {
  customer: string; product: string; productName: string; mo: string; lot: string; originalLot: string
  operation: string; endAt: Date; input: number; good: number; scrap: number; defect: number; failBin: number
  errors: string; reason: string
}
type WipFact = { customer: string; product: string; productName: string; mo: string; lot: string; operation: string; status: number; qty: number }
type ReportRow = {
  id: string; kind: 'operation' | 'productTotal' | 'grandOperation' | 'grandTotal'; product: string; productName: string
  operation: string; operationName: string; order: number; wip: number; hold: number; input: number; good: number
  scrap: number; defect: number; fail: number; yield: number
}
type DetailRow = { lot: string; originalLot: string; customer: string; operation: string; endAt: Date; good: number; fail: number; defect: number; errors: string; reason: string }

const emit = defineEmits<{ close: [] }>()
const customers: Option[] = [
  { code: 'C-1008', name: '宏達電子' }, { code: 'C-2031', name: '立方科技' }, { code: 'C-0310', name: '新岳工業' },
]
const products: Option[] = [
  { code: 'AX410', name: '電源控制模組', detail: 'Version 03' }, { code: 'BX220', name: '光學感測板', detail: 'Version 02' },
  { code: 'CX105', name: '介面基板', detail: 'Version 01' },
]
const segments: Option[] = [
  { code: 'PS-SMT', name: 'SMT 製程段' }, { code: 'PS-ASSY', name: '組裝製程段' }, { code: 'PS-TEST', name: '測試製程段' },
]
const operationsBySegment: Record<string, Operation[]> = {
  'PS-SMT': [
    { code: 'OP-100', name: '備料檢查', order: 10 }, { code: 'OP-120', name: '錫膏印刷', order: 20 },
    { code: 'OP-130', name: 'SMT 貼片', order: 30 }, { code: 'OP-140', name: '回焊', order: 40 },
    { code: 'OP-150', name: 'AOI 檢查', order: 50 },
  ],
  'PS-ASSY': [
    { code: 'OP-510', name: '組裝', order: 10 }, { code: 'OP-520', name: '功能測試', order: 20 },
    { code: 'OP-530', name: '外觀檢查', order: 30 },
  ],
  'PS-TEST': [
    { code: 'OP-330', name: '功能測試', order: 10 }, { code: 'OP-340', name: '外觀檢查', order: 20 },
  ],
}

function atDay(hour: number, minute: number, offset = 0) {
  const date = new Date()
  date.setDate(date.getDate() + offset)
  date.setHours(hour, minute, 0, 0)
  return date
}
function toLocalInput(date: Date) {
  const p = (value: number) => String(value).padStart(2, '0')
  return `${date.getFullYear()}-${p(date.getMonth() + 1)}-${p(date.getDate())}T${p(date.getHours())}:${p(date.getMinutes())}`
}
const initialNow = new Date()
const initialStart = atDay(8, 0, initialNow.getHours() > 8 ? 0 : -1)
const filters = reactive({
  psNo: '', customerNos: [] as string[], productNo: '', moPattern: '', operationNos: [] as string[],
  includeCustomer: false, includeProduct: false, includeMo: false, includeOperation: false,
  from: toLocalInput(initialStart), to: toLocalInput(initialNow),
})
const yieldContainDefect = ref<'0' | '1'>('0')

const outputFacts: OutputFact[] = [
  { customer: 'C-1008', product: 'AX410', productName: '電源控制模組', mo: 'MO-2612021', lot: 'LOT-AX-011', originalLot: 'BL-AX-011', operation: 'OP-120', endAt: atDay(8, 35), input: 500, good: 486, scrap: 10, defect: 4, failBin: 0, errors: 'E102,E115', reason: '錫膏偏移,焊點不足' },
  { customer: 'C-1008', product: 'AX410', productName: '電源控制模組', mo: 'MO-2612021', lot: 'LOT-AX-012', originalLot: 'BL-AX-012', operation: 'OP-130', endAt: atDay(9, 20), input: 486, good: 477, scrap: 6, defect: 3, failBin: 1, errors: 'E208', reason: '元件偏移' },
  { customer: 'C-1008', product: 'AX410', productName: '電源控制模組', mo: 'MO-2612022', lot: 'LOT-AX-013', originalLot: 'BL-AX-013', operation: 'OP-140', endAt: atDay(10, 15), input: 477, good: 469, scrap: 5, defect: 3, failBin: 0, errors: 'E302', reason: '回焊溫度異常' },
  { customer: 'C-1008', product: 'AX410', productName: '電源控制模組', mo: 'MO-2612022', lot: 'LOT-AX-014', originalLot: 'BL-AX-014', operation: 'OP-150', endAt: atDay(11, 5), input: 469, good: 463, scrap: 4, defect: 2, failBin: 0, errors: 'E410', reason: '焊點檢出' },
  { customer: 'C-2031', product: 'BX220', productName: '光學感測板', mo: 'MO-2612023', lot: 'LOT-BX-021', originalLot: 'BL-BX-021', operation: 'OP-120', endAt: atDay(9, 5), input: 220, good: 214, scrap: 3, defect: 3, failBin: 0, errors: 'E115', reason: '焊點不足' },
  { customer: 'C-2031', product: 'BX220', productName: '光學感測板', mo: 'MO-2612023', lot: 'LOT-BX-022', originalLot: 'BL-BX-022', operation: 'OP-130', endAt: atDay(10, 0), input: 214, good: 209, scrap: 3, defect: 2, failBin: 0, errors: 'E208', reason: '元件偏移' },
  { customer: 'C-0310', product: 'CX105', productName: '介面基板', mo: 'MO-2612024', lot: 'LOT-CX-031', originalLot: 'BL-CX-031', operation: 'OP-120', endAt: atDay(8, 55), input: 350, good: 342, scrap: 5, defect: 3, failBin: 0, errors: 'E102', reason: '錫膏偏移' },
  { customer: 'C-0310', product: 'CX105', productName: '介面基板', mo: 'MO-2612024', lot: 'LOT-CX-032', originalLot: 'BL-CX-032', operation: 'OP-140', endAt: atDay(10, 40), input: 342, good: 335, scrap: 4, defect: 3, failBin: 0, errors: 'E302', reason: '回焊溫度異常' },
  { customer: 'C-1008', product: 'AX410', productName: '電源控制模組', mo: 'MO-2612019', lot: 'LOT-AX-009', originalLot: 'BL-AX-009', operation: 'OP-120', endAt: atDay(15, 10, -1), input: 180, good: 174, scrap: 4, defect: 2, failBin: 0, errors: 'E115', reason: '焊點不足' },
]
const currentWip: WipFact[] = [
  { customer: 'C-1008', product: 'AX410', productName: '電源控制模組', mo: 'MO-2612021', lot: 'LOT-AX-011', operation: 'OP-120', status: 0, qty: 14 },
  { customer: 'C-1008', product: 'AX410', productName: '電源控制模組', mo: 'MO-2612021', lot: 'LOT-AX-012', operation: 'OP-130', status: 1, qty: 8 },
  { customer: 'C-1008', product: 'AX410', productName: '電源控制模組', mo: 'MO-2612022', lot: 'LOT-AX-013', operation: 'OP-140', status: 3, qty: 5 },
  { customer: 'C-1008', product: 'AX410', productName: '電源控制模組', mo: 'MO-2612022', lot: 'LOT-AX-014', operation: 'OP-150', status: 2, qty: 3 },
  { customer: 'C-2031', product: 'BX220', productName: '光學感測板', mo: 'MO-2612023', lot: 'LOT-BX-021', operation: 'OP-130', status: 3, qty: 6 },
  { customer: 'C-2031', product: 'BX220', productName: '光學感測板', mo: 'MO-2612023', lot: 'LOT-BX-022', operation: 'OP-140', status: 1, qty: 9 },
  { customer: 'C-0310', product: 'CX105', productName: '介面基板', mo: 'MO-2612024', lot: 'LOT-CX-031', operation: 'OP-120', status: 2, qty: 11 },
  { customer: 'C-0310', product: 'CX105', productName: '介面基板', mo: 'MO-2612024', lot: 'LOT-CX-032', operation: 'OP-140', status: 4, qty: 4 },
]

const hasQueried = ref(false)
const error = ref('')
const notice = ref('先選製程段，日期區間採用結束時間篩選產出；WIP 顯示目前在製數量。')
const rows = ref<ReportRow[]>([])
const selectedProduct = ref('')
const detail = ref<{ title: string; metric: string; items: DetailRow[] } | null>(null)
const showWip = ref(true)
const showInput = ref(true)
const showGood = ref(true)
const showYield = ref(true)
const lookupKind = ref<LookupKind | null>(null)
const lookupSelection = ref<string[]>([])
const lookupSearch = ref('')

const operations = computed(() => operationsBySegment[filters.psNo] ?? [])
const lookupTitle = computed(() => ({ segment: '製程段', customer: '客戶', product: '產品', operation: '作業站' }[lookupKind.value ?? 'segment']))
const lookupOptions = computed(() => {
  const list: Option[] = lookupKind.value === 'segment' ? segments
    : lookupKind.value === 'customer' ? customers
      : lookupKind.value === 'product' ? products
        : operations.value.map((operation) => ({ code: operation.code, name: operation.name }))
  const search = lookupSearch.value.trim().toLowerCase()
  return list.filter((option) => !search || `${option.code} ${option.name} ${option.detail ?? ''}`.toLowerCase().includes(search))
})
const chartRows = computed(() => rows.value.filter((row) => row.kind === 'operation' && row.product === selectedProduct.value))
const visibleRows = computed(() => rows.value)
const chartMax = computed(() => Math.max(1, ...chartRows.value.map((row) => Math.max(row.wip, row.input, row.good))))
const chartPoints = computed(() => chartRows.value.map((row, index) => {
  const x = chartRows.value.length <= 1 ? 450 : 46 + index * (808 / (chartRows.value.length - 1))
  const minYield = Math.min(0.95, ...chartRows.value.map((item) => item.yield))
  const y = 30 + (1 - row.yield) / Math.max(0.05, 1 - minYield) * 178
  return `${x},${y}`
}).join(' '))
const customerLabel = computed(() => filters.customerNos.length ? filters.customerNos.join(', ') : '不限')
const operationLabel = computed(() => filters.operationNos.length ? filters.operationNos.join(', ') : '不限')
watch(yieldContainDefect, () => rows.value.forEach(recalculateYield))

function openLookup(kind: LookupKind) {
  lookupKind.value = kind
  lookupSearch.value = ''
  lookupSelection.value = kind === 'segment' ? (filters.psNo ? [filters.psNo] : [])
    : kind === 'customer' ? [...filters.customerNos]
      : kind === 'product' ? (filters.productNo ? [filters.productNo] : [])
        : [...filters.operationNos]
}
function toggleLookup(code: string, checked: boolean) {
  if (!lookupKind.value) return
  const multi = lookupKind.value === 'customer' || lookupKind.value === 'operation'
  if (multi) {
    const selected = new Set(lookupSelection.value)
    checked ? selected.add(code) : selected.delete(code)
    lookupSelection.value = [...selected]
  } else lookupSelection.value = checked ? [code] : []
}
function applyLookup() {
  if (lookupKind.value === 'segment') {
    filters.psNo = lookupSelection.value[0] ?? ''
    filters.operationNos = []
  } else if (lookupKind.value === 'customer') {
    filters.customerNos = [...lookupSelection.value]
    filters.includeCustomer = Boolean(filters.customerNos.length)
  } else if (lookupKind.value === 'product') {
    filters.productNo = lookupSelection.value[0] ?? ''
    filters.includeProduct = Boolean(filters.productNo)
  } else {
    filters.operationNos = [...lookupSelection.value]
    filters.includeOperation = Boolean(filters.operationNos.length)
  }
  lookupKind.value = null
}
function escapeLike(value: string, pattern: string) {
  if (!pattern) return true
  const escaped = pattern.replace(/[.*+?^${}()|[\]\\]/g, '\\$&').replace(/%/g, '.*').replace(/_/g, '.')
  return new RegExp(`^${escaped}$`, 'i').test(value)
}
function matchesSharedFilters(record: { customer: string; product: string; mo: string }) {
  return (!filters.includeCustomer || !filters.customerNos.length || filters.customerNos.includes(record.customer))
    && (!filters.includeProduct || !filters.productNo || filters.productNo === record.product)
    && (!filters.includeMo || !filters.moPattern || escapeLike(record.mo, filters.moPattern))
}
function newAccumulator(product: string, productName: string, operation: Operation, kind: ReportRow['kind'] = 'operation'): ReportRow {
  return { id: `${kind}:${product}:${operation.code}`, kind, product, productName, operation: operation.code, operationName: operation.name, order: operation.order,
    wip: 0, hold: 0, input: 0, good: 0, scrap: 0, defect: 0, fail: 0, yield: 0 }
}
function recalculateYield(row: ReportRow) {
  const denominator = row.good + row.scrap
  row.fail = yieldContainDefect.value === '0' ? row.scrap + row.defect : row.scrap
  row.yield = denominator === 0 ? 0 : (yieldContainDefect.value === '0' ? row.good - row.defect : row.good) / denominator
}
function aggregate(rowsToAggregate: ReportRow[], kind: ReportRow['kind'], key: string, name: string, operation?: Operation): ReportRow {
  const summary = newAccumulator(key, name, operation ?? { code: 'Sum$', name: '小計', order: 99999 }, kind)
  for (const row of rowsToAggregate) {
    summary.wip += row.wip; summary.hold += row.hold; summary.input += row.input; summary.good += row.good
    summary.scrap += row.scrap; summary.defect += row.defect
  }
  recalculateYield(summary)
  return summary
}
function runQuery() {
  error.value = ''
  if (!filters.psNo) { error.value = '請選擇製程段。'; return }
  const start = new Date(filters.from)
  const end = new Date(filters.to)
  if (!filters.from || !filters.to || Number.isNaN(start.getTime()) || Number.isNaN(end.getTime())) { error.value = '開始與結束時間不可空白。'; return }
  if (start >= end) { error.value = '開始時間必須早於結束時間。'; return }

  const ops = operations.value
  const output = outputFacts.filter((fact) => matchesSharedFilters(fact) && fact.endAt > start && fact.endAt < end)
  const wip = currentWip.filter((fact) => matchesSharedFilters(fact)
    && [0, 1, 2, 3, 4, 31].includes(fact.status)
    && (!filters.includeOperation || !filters.operationNos.length || filters.operationNos.includes(fact.operation)))
  const productCodes = [...new Set([...output.map((fact) => fact.product), ...wip.map((fact) => fact.product)])].sort()
  const outputRows: ReportRow[] = []
  for (const product of productCodes) {
    const productFacts = [...output, ...wip].find((fact) => fact.product === product)
    const productName = productFacts?.productName ?? product
    const perProduct: ReportRow[] = []
    for (const operation of ops) {
      const row = newAccumulator(product, productName, operation)
      for (const fact of output.filter((item) => item.product === product && item.operation === operation.code)) {
        row.input += fact.input + fact.failBin
        row.good += fact.good
        row.scrap += fact.scrap + fact.failBin
        row.defect += fact.defect
      }
      for (const fact of wip.filter((item) => item.product === product && item.operation === operation.code)) {
        row.wip += fact.qty
        if (fact.status === 3) row.hold += fact.qty
      }
      recalculateYield(row)
      if (row.input || row.good || row.wip || row.scrap || row.defect) perProduct.push(row)
    }
    if (perProduct.length) {
      outputRows.push(...perProduct)
      outputRows.push(aggregate(perProduct, 'productTotal', product, productName))
    }
  }
  const stationRows = ops.map((operation) => {
    const opRows = outputRows.filter((row) => row.kind === 'operation' && row.operation === operation.code)
    return aggregate(opRows, 'grandOperation', 'Total$', '', operation)
  }).filter((row) => row.wip || row.input || row.good || row.scrap || row.defect)
  const grandTotal = aggregate(stationRows, 'grandTotal', 'Total$', '')
  rows.value = [...outputRows, ...stationRows, ...(stationRows.length ? [grandTotal] : [])]
  selectedProduct.value = productCodes[0] ?? ''
  hasQueried.value = true
  notice.value = `查詢完成：${productCodes.length} 項產品、${outputRows.filter((row) => row.kind === 'operation').length} 個產品作業站列。所有資料為 DEV 合成資料。`
}
function formatQty(value: number) {
  return new Intl.NumberFormat('zh-TW', { maximumFractionDigits: 4 }).format(value)
}
function formatPercent(value: number) { return `${(value * 100).toFixed(2)}%` }
function selectRow(row: ReportRow) {
  if (row.kind === 'operation') selectedProduct.value = row.product
  else if (row.kind === 'grandOperation' && rows.value.some((item) => item.kind === 'operation')) selectedProduct.value = rows.value.find((item) => item.kind === 'operation')?.product ?? ''
}
function openDetail(row: ReportRow, metric: string) {
  if (row.kind === 'productTotal' || row.kind === 'grandTotal') return
  const isCurrentWip = metric === 'WIP' || metric === 'Hold'
  const items: DetailRow[] = isCurrentWip
    ? currentWip.filter((fact) => matchesSharedFilters(fact) && fact.product === (row.product === 'Total$' ? fact.product : row.product)
      && (row.operation === 'Sum$' || fact.operation === row.operation)
      && (!filters.includeOperation || !filters.operationNos.length || filters.operationNos.includes(fact.operation))
      && (metric !== 'Hold' || fact.status === 3))
      .map((fact) => ({ lot: fact.lot, originalLot: fact.lot, customer: fact.customer, operation: fact.operation, endAt: new Date(), good: 0, fail: 0, defect: 0, errors: `Status ${fact.status}`, reason: metric === 'Hold' ? 'Hold 子集合' : '目前在製' }))
    : outputFacts.filter((fact) => matchesSharedFilters(fact) && fact.endAt > new Date(filters.from) && fact.endAt < new Date(filters.to)
      && (row.product === 'Total$' || fact.product === row.product) && fact.operation === row.operation)
      .map((fact) => ({ lot: fact.lot, originalLot: fact.originalLot, customer: fact.customer, operation: fact.operation, endAt: fact.endAt, good: fact.good, fail: fact.scrap + fact.failBin, defect: fact.defect, errors: fact.errors, reason: fact.reason }))
  detail.value = { title: `${row.product === 'Total$' ? '全產品' : `${row.product} ${row.productName}`} · ${row.operationName || row.operation}`, metric, items }
}
function closeDetail() { detail.value = null }
</script>

<template>
  <main class="rt306-page">
    <header class="page-header">
      <div><p class="eyebrow">RPT / RT306 · DEV PREVIEW</p><h1>產品作業站現況＆良率報表</h1><p>現況 WIP 與區間產出並列，點選數量可檢視合成批次明細。</p></div>
      <button class="quiet-button" type="button" @click="emit('close')">返回選單</button>
    </header>

    <section class="filter-card" aria-label="查詢條件">
      <div class="filter-grid">
        <label class="filter-field required"><span>製程段 PSNo <b>*</b></span><div class="input-pair"><input :value="filters.psNo" readonly placeholder="必選" /><button type="button" @click="openLookup('segment')">選擇</button></div></label>
        <label class="filter-field"><span><input v-model="filters.includeCustomer" type="checkbox" /> 客戶</span><div class="input-pair"><input :value="filters.includeCustomer ? customerLabel : '不限'" readonly placeholder="不限" /><button type="button" @click="openLookup('customer')">多選</button></div></label>
        <label class="filter-field"><span><input v-model="filters.includeProduct" type="checkbox" /> 產品</span><div class="input-pair"><input :value="filters.includeProduct ? filters.productNo || '未選擇' : '不限'" readonly placeholder="不限" /><button type="button" @click="openLookup('product')">選擇</button></div></label>
        <label class="filter-field"><span><input v-model="filters.includeMo" type="checkbox" /> 工單 MO</span><input v-model="filters.moPattern" placeholder="完整工單或 % / _ 條件" /></label>
        <label class="filter-field"><span><input v-model="filters.includeOperation" type="checkbox" /> 作業站 OP</span><div class="input-pair"><input :value="filters.includeOperation ? operationLabel : '不限'" readonly placeholder="不限" /><button type="button" @click="openLookup('operation')">多選</button></div></label>
        <label class="filter-field"><span>良率參數（DEV 示範）</span><select v-model="yieldContainDefect"><option value="0">0：分子扣除 Defect</option><option value="1">1：分子使用 Good</option></select></label>
        <label class="filter-field"><span>開始時間</span><input v-model="filters.from" type="datetime-local" /></label>
        <label class="filter-field"><span>結束時間</span><input v-model="filters.to" type="datetime-local" /></label>
      </div>
      <div class="filter-footer"><p>WIP 為即時現況；Input／Good／Fail／Yield 依 Lot Log 結束時間區間統計。</p><button class="primary-button" type="button" @click="runQuery">查詢</button></div>
      <p v-if="error" class="error-message" role="alert">{{ error }}</p>
    </section>

    <div class="source-notice"><strong>DEV 合成資料</strong><span>OP 篩選沿用來源查詢行為：套用於 WIP；Legacy 產出 SQL 未套用 OP 條件。</span></div>
    <p v-if="notice" class="status-line" aria-live="polite">{{ notice }}</p>

    <section v-if="hasQueried" class="chart-card">
      <div class="section-heading"><div><p class="eyebrow">PRODUCT TREND</p><h2>作業站 WIP / Output / Yield</h2><p>圖表跟隨選取產品，預設取結果第一項。</p></div><div class="chart-toggles"><label><input v-model="showWip" type="checkbox" /> WIP</label><label><input v-model="showInput" type="checkbox" /> Input</label><label><input v-model="showGood" type="checkbox" /> Good</label><label><input v-model="showYield" type="checkbox" /> Yield</label></div></div>
      <div v-if="chartRows.length" class="chart-wrap">
        <div class="chart-legend"><span v-if="showWip"><i class="legend-wip"></i> WIP</span><span v-if="showInput"><i class="legend-input"></i> Input</span><span v-if="showGood"><i class="legend-good"></i> Good</span><span v-if="showYield"><i class="legend-yield"></i> Yield</span></div>
        <svg class="trend-chart" viewBox="0 0 900 250" role="img" :aria-label="`${selectedProduct} 作業站數量與良率趨勢`">
          <line v-for="tick in 5" :key="tick" x1="42" :y1="34 + (tick - 1) * 44" x2="870" :y2="34 + (tick - 1) * 44" class="chart-gridline" />
          <g v-for="(row, index) in chartRows" :key="row.id">
            <rect v-if="showWip" :x="58 + index * (790 / chartRows.length)" :y="218 - (row.wip / chartMax) * 172" :width="showInput || showGood ? 16 : 38" :height="(row.wip / chartMax) * 172" rx="3" class="bar-wip" />
            <rect v-if="showInput" :x="78 + index * (790 / chartRows.length)" :y="218 - (row.input / chartMax) * 172" :width="showWip || showGood ? 16 : 38" :height="(row.input / chartMax) * 172" rx="3" class="bar-input" />
            <rect v-if="showGood" :x="98 + index * (790 / chartRows.length)" :y="218 - (row.good / chartMax) * 172" :width="showWip || showInput ? 16 : 38" :height="(row.good / chartMax) * 172" rx="3" class="bar-good" />
            <text :x="58 + index * (790 / chartRows.length)" y="240" class="chart-label">{{ row.operationName }}</text>
          </g>
          <polyline v-if="showYield && chartRows.length > 1" :points="chartPoints" class="yield-line" />
          <template v-if="showYield"><circle v-for="(row, index) in chartRows" :key="`yield-${row.id}`" :cx="chartRows.length <= 1 ? 450 : 46 + index * (808 / (chartRows.length - 1))" :cy="30 + (1 - row.yield) / Math.max(0.05, 1 - Math.min(0.95, ...chartRows.map((item) => item.yield))) * 178" r="4" class="yield-dot"><title>{{ row.operationName }} {{ formatPercent(row.yield) }}</title></circle></template>
        </svg>
      </div>
      <p v-else class="empty-state">目前篩選沒有圖表資料。</p>
    </section>

    <section v-if="hasQueried" class="result-card">
      <div class="section-heading result-heading"><div><p class="eyebrow">REPORT RESULT</p><h2>產品 × 作業站彙總</h2><p>小計列由各作業站加總；點擊列名稱切換上方圖表。</p></div><span class="result-count">{{ visibleRows.length }} 列</span></div>
      <div class="table-scroll"><table><thead><tr><th>產品編號</th><th>產品名稱</th><th>作業站</th><th>WIP</th><th>Input</th><th>Good</th><th>Yield</th><th>Hold</th><th>Scrap</th><th v-if="yieldContainDefect === '0'">Defect</th><th v-if="yieldContainDefect === '0'">Fail</th></tr></thead>
        <tbody><tr v-for="row in visibleRows" :key="row.id" :class="[{ 'summary-row': row.kind === 'productTotal' || row.kind === 'grandTotal', 'grand-row': row.kind === 'grandOperation' || row.kind === 'grandTotal', 'selected-row': row.kind === 'operation' && row.product === selectedProduct }]" @click="selectRow(row)">
          <td><button v-if="row.kind === 'operation'" class="link-button" type="button" @click.stop="selectRow(row)">{{ row.product }}</button><strong v-else>{{ row.product === 'Total$' ? '全體總計' : `${row.product} 小計` }}</strong></td><td>{{ row.productName }}</td><td>{{ row.kind === 'productTotal' || row.kind === 'grandTotal' ? 'Sum' : `${row.operation} · ${row.operationName}` }}</td>
          <td><button v-if="row.kind === 'operation' || row.kind === 'grandOperation'" class="metric-button" type="button" @click.stop="openDetail(row, 'WIP')">{{ formatQty(row.wip) }}</button><span v-else>{{ formatQty(row.wip) }}</span></td>
          <td><button v-if="row.kind === 'operation' || row.kind === 'grandOperation'" class="metric-button" type="button" @click.stop="openDetail(row, 'Input')">{{ formatQty(row.input) }}</button><span v-else>{{ formatQty(row.input) }}</span></td>
          <td><button v-if="row.kind === 'operation' || row.kind === 'grandOperation'" class="metric-button" type="button" @click.stop="openDetail(row, 'Good')">{{ formatQty(row.good) }}</button><span v-else>{{ formatQty(row.good) }}</span></td>
          <td>{{ formatPercent(row.yield) }}</td><td><button v-if="row.kind === 'operation' || row.kind === 'grandOperation'" class="metric-button" type="button" @click.stop="openDetail(row, 'Hold')">{{ formatQty(row.hold) }}</button><span v-else>{{ formatQty(row.hold) }}</span></td>
          <td><button v-if="row.kind === 'operation' || row.kind === 'grandOperation'" class="metric-button" type="button" @click.stop="openDetail(row, 'Scrap')">{{ formatQty(row.scrap) }}</button><span v-else>{{ formatQty(row.scrap) }}</span></td>
          <td v-if="yieldContainDefect === '0'">{{ formatQty(row.defect) }}</td><td v-if="yieldContainDefect === '0'">{{ formatQty(row.fail) }}</td>
        </tr><tr v-if="!visibleRows.length"><td colspan="11" class="empty-cell">沒有符合條件的資料</td></tr></tbody></table></div>
      <p class="table-footnote">Yield = (Good − Defect) ÷ (Good + Scrap)，參數為 1 時改用 Good ÷ (Good + Scrap)，並隱藏 Defect／Fail 欄。</p>
    </section>

    <div v-if="lookupKind" class="overlay" @click.self="lookupKind = null"><section class="dialog lookup-dialog" role="dialog" aria-modal="true" :aria-label="`${lookupTitle}選擇`"><header><div><p class="eyebrow">LOOKUP</p><h2>選擇{{ lookupTitle }}</h2><p>可用代碼或名稱搜尋；{{ lookupKind === 'customer' || lookupKind === 'operation' ? '可複選。' : '單選。' }}</p></div><button class="icon-button" type="button" aria-label="關閉" @click="lookupKind = null">×</button></header><input v-model="lookupSearch" class="lookup-search" autofocus placeholder="輸入代碼或名稱" /><div class="lookup-options"><label v-for="option in lookupOptions" :key="option.code"><input type="checkbox" :checked="lookupSelection.includes(option.code)" @change="toggleLookup(option.code, ($event.target as HTMLInputElement).checked)" /><span><strong>{{ option.code }}</strong><small>{{ option.name }}<template v-if="option.detail"> · {{ option.detail }}</template></small></span></label><p v-if="!lookupOptions.length" class="empty-state">沒有符合的項目</p></div><footer><span>已選 {{ lookupSelection.length }} 項</span><button class="primary-button" type="button" @click="applyLookup">套用選取</button></footer></section></div>

    <div v-if="detail" class="overlay" @click.self="closeDetail"><section class="dialog detail-dialog" role="dialog" aria-modal="true" aria-label="批次明細"><header><div><p class="eyebrow">READ ONLY · DEV FIXTURES</p><h2>{{ detail.title }}</h2><p>{{ detail.metric }} 明細（{{ detail.items.length }} 筆）</p></div><button class="icon-button" type="button" aria-label="關閉" @click="closeDetail">×</button></header><div class="table-scroll"><table><thead><tr><th>批號</th><th>原始批號</th><th>客戶</th><th>作業站</th><th>結束時間</th><th>Good</th><th>Fail</th><th>Defect</th><th>不良代碼／原因</th></tr></thead><tbody><tr v-for="item in detail.items" :key="`${item.lot}-${item.operation}`"><td>{{ item.lot }}</td><td>{{ item.originalLot }}</td><td>{{ item.customer }}</td><td>{{ item.operation }}</td><td>{{ item.endAt.toLocaleString('zh-TW') }}</td><td>{{ formatQty(item.good) }}</td><td>{{ formatQty(item.fail) }}</td><td>{{ formatQty(item.defect) }}</td><td>{{ item.errors }} · {{ item.reason }}</td></tr><tr v-if="!detail.items.length"><td colspan="9" class="empty-cell">沒有符合條件的批次明細</td></tr></tbody></table></div><footer><span>明細內容為本機合成資料。</span><button class="quiet-button" type="button" @click="closeDetail">關閉</button></footer></section></div>
  </main>
</template>

<style scoped>
.rt306-page { --ink: #1c2a3a; --muted: #617287; --line: #dce5ee; --teal: #087e8b; max-width: 1560px; margin: 0 auto; padding: 1.25rem; color: var(--ink); }
.page-header, .section-heading, .filter-footer, .dialog header, .dialog footer { display: flex; align-items: center; justify-content: space-between; gap: 1rem; }
.page-header { margin-bottom: 1rem; } .page-header h1 { margin: .2rem 0 .35rem; font-size: clamp(1.4rem, 2.2vw, 2rem); } .page-header p:not(.eyebrow), .section-heading p:not(.eyebrow), .dialog header p:not(.eyebrow) { margin: .2rem 0; color: var(--muted); }
.eyebrow { margin: 0; color: var(--teal); font-size: .7rem; font-weight: 800; letter-spacing: .13em; }
.filter-card, .chart-card, .result-card { margin-bottom: 1rem; padding: 1rem; border: 1px solid var(--line); border-radius: 14px; background: #fff; box-shadow: 0 8px 24px #26374a0a; }
.filter-grid { display: grid; grid-template-columns: repeat(4, minmax(180px, 1fr)); gap: .85rem 1rem; }
.filter-field { display: grid; gap: .38rem; color: #33465c; font-size: .85rem; font-weight: 700; } .filter-field > span { display: flex; align-items: center; gap: .4rem; } .filter-field b { color: #c2413b; }
.filter-field input:not([type=checkbox]), .filter-field select, .lookup-search { width: 100%; min-width: 0; height: 38px; padding: .45rem .6rem; border: 1px solid #cbd6e1; border-radius: 7px; color: var(--ink); background: #fff; font: inherit; font-weight: 500; }
.filter-field input[type=checkbox], .chart-toggles input { accent-color: var(--teal); }
.input-pair { display: flex; gap: .35rem; } .input-pair input { flex: 1; } .input-pair button { padding: 0 .7rem; border: 1px solid #cbd6e1; border-radius: 7px; background: #f6f9fb; color: #33465c; cursor: pointer; }
.filter-footer { margin-top: .95rem; padding-top: .8rem; border-top: 1px solid #edf1f5; } .filter-footer p, .status-line, .table-footnote { color: var(--muted); font-size: .82rem; }
.primary-button, .quiet-button { min-height: 38px; padding: .55rem .9rem; border-radius: 8px; font: inherit; font-weight: 700; cursor: pointer; } .primary-button { border: 0; color: white; background: #087e8b; } .quiet-button { border: 1px solid var(--line); color: #41546a; background: white; }
.error-message { margin: .7rem 0 0; color: #b42318; font-size: .86rem; } .status-line { margin: .15rem 0 .8rem; }
.source-notice { display: flex; gap: .7rem; align-items: baseline; margin: .7rem 0; padding: .65rem .8rem; border-left: 3px solid #d6a239; border-radius: 5px; background: #fff8e8; color: #70551e; font-size: .82rem; } .source-notice strong { flex: 0 0 auto; }
.section-heading { align-items: flex-start; } .section-heading h2 { margin: .2rem 0; font-size: 1.1rem; } .section-heading p:not(.eyebrow) { font-size: .8rem; } .chart-toggles, .chart-legend { display: flex; flex-wrap: wrap; gap: .7rem; color: #43576d; font-size: .8rem; } .chart-toggles label { display: flex; gap: .25rem; align-items: center; }
.chart-wrap { margin-top: .6rem; overflow-x: auto; } .chart-legend { justify-content: flex-end; margin-bottom: .2rem; } .chart-legend span { display: inline-flex; align-items: center; gap: .3rem; } .chart-legend i { width: 10px; height: 10px; display: inline-block; border-radius: 3px; }
.legend-wip, .bar-wip { fill: #3b82f6; background: #3b82f6; } .legend-input, .bar-input { fill: #f59e0b; background: #f59e0b; } .legend-good, .bar-good { fill: #10a37f; background: #10a37f; } .legend-yield { background: #d9468f; }
.trend-chart { display: block; width: 100%; min-width: 620px; height: 255px; overflow: visible; } .chart-gridline { stroke: #e7edf3; stroke-width: 1; } .chart-label { fill: #51657a; font-size: 11px; } .yield-line { fill: none; stroke: #d9468f; stroke-width: 3; } .yield-dot { fill: white; stroke: #d9468f; stroke-width: 3; }
.result-heading { align-items: center; margin-bottom: .8rem; } .result-count { padding: .35rem .6rem; border-radius: 99px; background: #eaf4f5; color: #087e8b; font-size: .78rem; font-weight: 700; }
.table-scroll { width: 100%; overflow: auto; border: 1px solid var(--line); border-radius: 8px; } table { width: 100%; border-collapse: separate; border-spacing: 0; white-space: nowrap; font-size: .8rem; } th { position: sticky; top: 0; z-index: 1; padding: .65rem .55rem; background: #edf3f7; color: #42566b; text-align: left; } td { padding: .52rem .55rem; border-top: 1px solid #e8edf2; } tbody tr { cursor: pointer; } tbody tr:hover { background: #f5fafb; } .summary-row { font-weight: 700; background: #f2f7fa; } .grand-row { background: #e7f4eb; } .selected-row { box-shadow: inset 3px 0 #087e8b; } .metric-button, .link-button { padding: 0; border: 0; background: transparent; color: #087e8b; font: inherit; cursor: pointer; text-decoration: underline; text-underline-offset: 2px; } .metric-button { color: #334e68; } .table-footnote { margin: .65rem 0 0; } .empty-state, .empty-cell { padding: 1.2rem; color: var(--muted); text-align: center; }
.overlay { position: fixed; inset: 0; z-index: 50; display: grid; place-items: center; padding: 1rem; background: #14243580; } .dialog { display: flex; flex-direction: column; width: min(600px, 100%); max-height: min(82vh, 760px); padding: 1rem; border-radius: 14px; background: #fff; box-shadow: 0 24px 70px #14243540; } .detail-dialog { width: min(1200px, 100%); } .dialog h2 { margin: .2rem 0; font-size: 1.2rem; } .icon-button { width: 34px; height: 34px; border: 1px solid var(--line); border-radius: 50%; background: white; color: #52677d; font-size: 1.2rem; cursor: pointer; }
.lookup-search { flex: 0 0 auto; margin: .8rem 0; } .lookup-options { flex: 1; overflow: auto; border: 1px solid var(--line); border-radius: 8px; } .lookup-options label { display: flex; align-items: center; gap: .65rem; padding: .65rem .75rem; border-bottom: 1px solid #edf1f5; cursor: pointer; } .lookup-options label:last-of-type { border-bottom: 0; } .lookup-options input { accent-color: var(--teal); } .lookup-options span { display: grid; gap: .12rem; } .lookup-options small { color: var(--muted); } .dialog footer { flex: 0 0 auto; margin-top: .8rem; padding-top: .65rem; border-top: 1px solid #edf1f5; color: var(--muted); font-size: .8rem; }
@media (max-width: 900px) { .filter-grid { grid-template-columns: repeat(2, minmax(170px, 1fr)); } .page-header { align-items: flex-start; } }
@media (max-width: 560px) { .rt306-page { padding: .75rem; } .filter-grid { grid-template-columns: 1fr; } .page-header, .filter-footer, .section-heading { align-items: flex-start; flex-direction: column; } .page-header .quiet-button { align-self: flex-end; } }
</style>
