<script setup lang="ts">
import { computed, ref } from 'vue'

const emit = defineEmits<{ close: [] }>()
type Product = { no: string; name: string }
type Reason = { no: string; name: string }
type InventoryLog = { productNo: string; lotNo: string; baseLotNo: string; qty: number; inputAt: Date; stockInStatus: number }
type LotReport = { lotNo: string; failQty: number; defectQty: number }
type ErrorLog = { lotNo: string; logGroupSerial: string; reasonNo: string; qty: number }
type ProductMetric = { productNo: string; output: number; input: number; yield: number; reasons: Record<string, number> }
type SummaryRow = { serialNo: number; reasonNo: string; reasonName: string; totalQty: number; totalYield: number; products: Record<string, { qty: number; yield: number }> }
type DayDetail = { day: string; output: number; input: number; reasons: Record<string, number> }

const products: Product[] = [
  { no: 'PD-A100', name: '控制晶片 A100' },
  { no: 'PD-B220', name: '感測器 B220' },
  { no: 'PD-C350', name: '電源模組 C350' },
  { no: 'PD-D410', name: '車用控制器 D410' },
]
const reasons: Reason[] = [
  { no: 'R-08', name: '貼合偏移' },
  { no: 'R-12', name: '表面刮傷' },
  { no: 'R-18', name: '晶粒污染' },
  { no: 'R-27', name: '接觸不良' },
  { no: 'R-31', name: '測試值超規' },
  { no: 'R-42', name: '標示錯誤' },
]
const now = new Date()
function atDay(daysAgo: number, hour: number, minute = 0) {
  const date = new Date(now)
  date.setDate(date.getDate() - daysAgo)
  date.setHours(hour, minute, 0, 0)
  return date
}
const inventoryLogs: InventoryLog[] = [
  { productNo: 'PD-A100', lotNo: 'A100-1201', baseLotNo: 'BA-1201', qty: 480, inputAt: atDay(12, 9, 10), stockInStatus: 0 },
  { productNo: 'PD-A100', lotNo: 'A100-1201', baseLotNo: 'BA-1201', qty: 462, inputAt: atDay(4, 13, 25), stockInStatus: 0 },
  { productNo: 'PD-A100', lotNo: 'A100-1202', baseLotNo: 'BA-1202', qty: 508, inputAt: atDay(2, 16, 5), stockInStatus: 0 },
  { productNo: 'PD-A100', lotNo: 'A100-1203', baseLotNo: 'BA-1203', qty: 395, inputAt: atDay(0, 10, 40), stockInStatus: 0 },
  { productNo: 'PD-B220', lotNo: 'B220-2201', baseLotNo: 'BB-2201', qty: 344, inputAt: atDay(8, 11, 15), stockInStatus: 0 },
  { productNo: 'PD-B220', lotNo: 'B220-2202', baseLotNo: 'BB-2202', qty: 326, inputAt: atDay(1, 14, 20), stockInStatus: 0 },
  { productNo: 'PD-C350', lotNo: 'C350-3501', baseLotNo: 'BC-3501', qty: 218, inputAt: atDay(6, 8, 50), stockInStatus: 0 },
  { productNo: 'PD-C350', lotNo: 'C350-3502', baseLotNo: 'BC-3502', qty: 237, inputAt: atDay(0, 15, 30), stockInStatus: 0 },
  { productNo: 'PD-D410', lotNo: 'D410-4101', baseLotNo: 'BD-4101', qty: 120, inputAt: atDay(20, 9), stockInStatus: 0 },
]
const lotReports: LotReport[] = [
  { lotNo: 'A100-1201', failQty: 12, defectQty: 4 }, { lotNo: 'A100-1202', failQty: 8, defectQty: 2 }, { lotNo: 'A100-1203', failQty: 7, defectQty: 1 },
  { lotNo: 'B220-2201', failQty: 9, defectQty: 3 }, { lotNo: 'B220-2202', failQty: 11, defectQty: 2 },
  { lotNo: 'C350-3501', failQty: 5, defectQty: 2 }, { lotNo: 'C350-3502', failQty: 8, defectQty: 3 },
  { lotNo: 'D410-4101', failQty: 4, defectQty: 1 },
]
const errorLogs: ErrorLog[] = [
  { lotNo: 'A100-1201', logGroupSerial: 'LG-A1201-1', reasonNo: 'R-08', qty: 5 }, { lotNo: 'A100-1201', logGroupSerial: 'LG-A1201-1', reasonNo: 'R-12', qty: 3 },
  { lotNo: 'A100-1202', logGroupSerial: 'LG-A1202-1', reasonNo: 'R-08', qty: 4 }, { lotNo: 'A100-1202', logGroupSerial: 'LG-A1202-1', reasonNo: 'R-18', qty: 2 },
  { lotNo: 'A100-1203', logGroupSerial: 'LG-A1203-1', reasonNo: 'R-31', qty: 4 }, { lotNo: 'A100-1203', logGroupSerial: 'LG-A1203-1', reasonNo: 'R-08', qty: 2 },
  { lotNo: 'B220-2201', logGroupSerial: 'LG-B2201-1', reasonNo: 'R-12', qty: 5 }, { lotNo: 'B220-2201', logGroupSerial: 'LG-B2201-1', reasonNo: 'R-27', qty: 2 },
  { lotNo: 'B220-2202', logGroupSerial: 'LG-B2202-1', reasonNo: 'R-08', qty: 3 }, { lotNo: 'B220-2202', logGroupSerial: 'LG-B2202-1', reasonNo: 'R-42', qty: 4 },
  { lotNo: 'C350-3501', logGroupSerial: 'LG-C3501-1', reasonNo: 'R-18', qty: 3 }, { lotNo: 'C350-3501', logGroupSerial: 'LG-C3501-1', reasonNo: 'R-12', qty: 2 },
  { lotNo: 'C350-3502', logGroupSerial: 'LG-C3502-1', reasonNo: 'R-31', qty: 4 }, { lotNo: 'C350-3502', logGroupSerial: 'LG-C3502-1', reasonNo: 'R-08', qty: 2 },
  { lotNo: 'D410-4101', logGroupSerial: 'LG-D4101-1', reasonNo: 'R-42', qty: 3 },
]
const dateInput = (date: Date) => new Date(date.getTime() - date.getTimezoneOffset() * 60000).toISOString().slice(0, 16)
const startOfMonth = new Date(now.getFullYear(), now.getMonth(), 1, 0, 0, 1)
const startAt = ref(dateInput(startOfMonth))
const endAt = ref(dateInput(now))
const productFilterEnabled = ref(false)
const productInput = ref('')
const selectedProducts = ref<string[]>([])
const modalOpen = ref(false)
const modalSearch = ref('')
const modalSelection = ref<string[]>([])
const yieldContainDefect = ref<'0' | '1'>('0')
const showOutput = ref(false)
const queried = ref(false)
const queryError = ref('')
const queryMessage = ref('輸入起訖時間後查詢。總表每個批號取區間內最新入庫紀錄，明細保留區間內全部入庫紀錄。')
const from = ref<Date | null>(null)
const to = ref<Date | null>(null)
const queriedProductNos = ref<string[] | null>(null)
const queriedYieldContainDefect = ref<'0' | '1'>('0')
const selectedProduct = ref('')
const detailDays = ref<DayDetail[]>([])

const matchingProducts = computed(() => products.filter((product) => `${product.no} ${product.name}`.toLowerCase().includes(modalSearch.value.trim().toLowerCase())))
const includedProductNos = computed(() => {
  if (!productFilterEnabled.value) return null
  return new Set(productInput.value.split(',').map((value) => value.trim()).filter(Boolean))
})
const queriedProductSet = computed(() => queriedProductNos.value === null ? null : new Set(queriedProductNos.value))
const visibleProductNos = computed(() => [...new Set(mainInventories.value.map((row) => row.productNo))].sort())
const reasonTotals = computed(() => {
  const lots = new Set(detailSourceInventories.value.map((row) => row.lotNo))
  const failLots = new Set(lotReports.filter((report) => lots.has(report.lotNo) && report.failQty > 0).map((report) => report.lotNo))
  const totals = new Map<string, number>()
  for (const log of errorLogs) if (failLots.has(log.lotNo)) totals.set(log.reasonNo, (totals.get(log.reasonNo) ?? 0) + log.qty)
  return [...totals.entries()].sort((a, b) => b[1] - a[1] || a[0].localeCompare(b[0])).slice(0, 5).map(([no]) => no)
})
const productsMetrics = computed<ProductMetric[]>(() => visibleProductNos.value.map((productNo) => {
  const productRows = mainInventories.value.filter((row) => row.productNo === productNo)
  const output = productRows.reduce((sum, row) => sum + row.qty, 0)
  const input = productRows.reduce((sum, row) => {
    const report = lotReports.find((item) => item.lotNo === row.lotNo)
    return sum + row.qty + (report?.failQty ?? 0) + (queriedYieldContainDefect.value === '0' ? report?.defectQty ?? 0 : 0)
  }, 0)
  const productErrors: Record<string, number> = {}
  for (const errorNo of reasonTotals.value) {
    productErrors[errorNo] = productRows.reduce((sum, row) => sum + errorLogs.filter((log) => log.lotNo === row.lotNo && log.reasonNo === errorNo).reduce((qty, log) => qty + log.qty, 0), 0)
  }
  return { productNo, output, input, yield: input ? output / input * 100 : 0, reasons: productErrors }
}))
const totalMetric = computed(() => {
  const output = productsMetrics.value.reduce((sum, item) => sum + item.output, 0)
  const input = productsMetrics.value.reduce((sum, item) => sum + item.input, 0)
  return { output, input, yield: input ? output / input * 100 : 0 }
})
const summaryRows = computed<SummaryRow[]>(() => {
  if (!queried.value) return []
  const rows: SummaryRow[] = [{
    serialNo: 0,
    reasonNo: '',
    reasonName: 'Total Qty/Yield',
    totalQty: totalMetric.value.output,
    totalYield: totalMetric.value.yield,
    products: Object.fromEntries(productsMetrics.value.map((item) => [item.productNo, { qty: item.output, yield: item.yield }])),
  }]
  reasonTotals.value.forEach((reasonNo, index) => {
    const reasonName = reasons.find((item) => item.no === reasonNo)?.name ?? reasonNo
    const productValues = Object.fromEntries(productsMetrics.value.map((item) => {
      const qty = item.reasons[reasonNo] ?? 0
      return [item.productNo, { qty, yield: item.input ? qty / item.input * 100 : 0 }]
    }))
    const totalQty = Object.values(productValues).reduce((sum, item) => sum + item.qty, 0)
    return rows.push({ serialNo: index + 1, reasonNo, reasonName, totalQty, totalYield: totalMetric.value.input ? totalQty / totalMetric.value.input * 100 : 0, products: productValues })
  })
  if (reasonTotals.value.length) {
    const productValues = Object.fromEntries(productsMetrics.value.map((item) => {
      const qty = reasonTotals.value.reduce((sum, reasonNo) => sum + (item.reasons[reasonNo] ?? 0), 0)
      return [item.productNo, { qty, yield: item.input ? qty / item.input * 100 : 0 }]
    }))
    const totalQty = Object.values(productValues).reduce((sum, item) => sum + item.qty, 0)
    rows.push({ serialNo: 100, reasonNo: '', reasonName: 'Top 5', totalQty, totalYield: totalMetric.value.input ? totalQty / totalMetric.value.input * 100 : 0, products: productValues })
  }
  return rows
})
const detailRows = computed(() => {
  if (!selectedProduct.value || !detailDays.value.length) return []
  const selectedReasonNos = reasonTotals.value
  return [
    ...selectedReasonNos.map((no) => ({ serialNo: reasons.findIndex((item) => item.no === no) + 1, reasonNo: no, reasonName: reasons.find((item) => item.no === no)?.name ?? no, values: detailDays.value.map((day) => day.reasons[no] ?? 0) })),
    { serialNo: 100, reasonNo: '', reasonName: 'Total Output', values: detailDays.value.map((day) => day.output) },
    { serialNo: 101, reasonNo: '', reasonName: 'Yield(%)', values: detailDays.value.map((day) => day.input ? day.output / day.input * 100 : 0) },
  ]
})
const chartPoints = computed(() => {
  const maxOutput = Math.max(1, ...detailDays.value.map((day) => day.output))
  return detailDays.value.map((day, index) => ({
    x: detailDays.value.length < 2 ? 390 : 36 + index * (708 / (detailDays.value.length - 1)),
    y: 192 - Math.max(0, Math.min(100, day.input ? day.output / day.input * 100 : 0)) * 1.62,
    outputHeight: day.output / maxOutput * 100,
    day: day.day.slice(5),
    output: day.output,
    yield: day.input ? day.output / day.input * 100 : 0,
  }))
})
const chartPath = computed(() => chartPoints.value.map((point) => `${point.x},${point.y}`).join(' '))
const mainInventories = computed(() => {
  if (!queried.value || !from.value || !to.value) return []
  const candidates = detailSourceInventories.value
  const latestByLot = new Map<string, InventoryLog>()
  for (const row of candidates) {
    const current = latestByLot.get(row.lotNo)
    if (!current || row.inputAt > current.inputAt) latestByLot.set(row.lotNo, row)
  }
  return [...latestByLot.values()].filter((row) => row.stockInStatus !== 1)
})
const detailSourceInventories = computed(() => {
  if (!from.value || !to.value) return []
  return inventoryLogs.filter((row) => row.lotNo && row.inputAt > from.value! && row.inputAt < to.value!
    && (!queriedProductSet.value || queriedProductSet.value.has(row.productNo)))
})
const rangeLabel = computed(() => from.value && to.value ? `上次查詢：${from.value.toLocaleString()} ～ ${to.value.toLocaleString()} · 產品 ${queriedProductNos.value?.join(', ') || '不限'} · YieldContainDefect = ${queriedYieldContainDefect.value}` : '')

function beginProductLookup() {
  modalSearch.value = ''
  modalSelection.value = [...selectedProducts.value]
  modalOpen.value = true
}
function toggleProductFilter() {
  if (!productFilterEnabled.value) {
    productInput.value = ''
    selectedProducts.value = []
  }
}
function applyProductLookup() {
  selectedProducts.value = [...modalSelection.value]
  productInput.value = selectedProducts.value.join(', ')
  productFilterEnabled.value = selectedProducts.value.length > 0
  modalOpen.value = false
}
function setModalProduct(no: string, checked: boolean) {
  const next = new Set(modalSelection.value)
  checked ? next.add(no) : next.delete(no)
  modalSelection.value = [...next]
}
function query() {
  queryError.value = ''
  const start = new Date(startAt.value)
  const end = new Date(endAt.value)
  if (!startAt.value || !endAt.value || Number.isNaN(start.getTime()) || Number.isNaN(end.getTime())) {
    queryError.value = '請輸入完整的起訖時間。'
    return
  }
  if (start >= end) {
    queryError.value = '起始時間必須早於結束時間。'
    return
  }
  if (productFilterEnabled.value && !includedProductNos.value?.size) {
    queryError.value = '已啟用產品篩選，請選取至少一個產品或清除篩選。'
    return
  }
  from.value = start
  to.value = end
  queriedProductNos.value = includedProductNos.value === null ? null : [...includedProductNos.value]
  queriedYieldContainDefect.value = yieldContainDefect.value
  queried.value = true
  selectedProduct.value = ''
  detailDays.value = []
  queryMessage.value = '查詢依來源 Core 的 InputDate > 起始時間且 InputDate < 結束時間；合成資料共 ' + mainInventories.value.length + ' 個最新入庫批次。'
}
function reset() {
  startAt.value = dateInput(new Date(now.getFullYear(), now.getMonth(), 1, 0, 0, 1))
  endAt.value = dateInput(now)
  productFilterEnabled.value = false
  productInput.value = ''
  selectedProducts.value = []
  yieldContainDefect.value = '0'
  queried.value = false
  from.value = null
  to.value = null
  queriedProductNos.value = null
  queriedYieldContainDefect.value = '0'
  queryError.value = ''
  queryMessage.value = '輸入起訖時間後查詢。總表每個批號取區間內最新入庫紀錄，明細保留區間內全部入庫紀錄。'
  selectedProduct.value = ''
  detailDays.value = []
}
function openDetail(productNo: string) {
  if (!queried.value || !from.value || !to.value) return
  if (productNo !== 'Total' && !visibleProductNos.value.includes(productNo)) return
  selectedProduct.value = productNo
  const rows = detailSourceInventories.value.filter((row) => productNo === 'Total' || row.productNo === productNo)
  const byDay = new Map<string, DayDetail>()
  for (const row of rows) {
    const dayKey = `${row.inputAt.getFullYear()}-${String(row.inputAt.getMonth() + 1).padStart(2, '0')}-${String(row.inputAt.getDate()).padStart(2, '0')}`
    let day = byDay.get(dayKey)
    if (!day) {
      day = { day: dayKey, output: 0, input: 0, reasons: {} }
      byDay.set(dayKey, day)
    }
    day.output += row.qty
    const report = lotReports.find((item) => item.lotNo === row.lotNo)
    day.input += row.qty + (report?.failQty ?? 0) + (queriedYieldContainDefect.value === '0' ? report?.defectQty ?? 0 : 0)
    for (const error of errorLogs.filter((item) => item.lotNo === row.lotNo && reasonTotals.value.includes(item.reasonNo))) {
      day.reasons[error.reasonNo] = (day.reasons[error.reasonNo] ?? 0) + error.qty
    }
  }
  detailDays.value = [...byDay.values()].sort((a, b) => a.day.localeCompare(b.day))
  queryMessage.value = detailDays.value.length ? `已載入 ${productNo === 'Total' ? '全部產品' : productNo} 的日明細。` : '所選產品在此日期區間沒有可顯示的入庫明細。'
}
function exportCsv() {
  if (!summaryRows.value.length) return
  const headers = ['SerialNo', 'ErrorNo', 'ErrorName', 'Total Qty', 'Total Yield %', ...visibleProductNos.value.flatMap((no) => [`${no} Qty`, `${no} Yield %`])]
  const lines = [headers, ...summaryRows.value.map((row) => [row.serialNo, row.reasonNo, row.reasonName, row.totalQty, row.totalYield.toFixed(2), ...visibleProductNos.value.flatMap((no) => [row.products[no]?.qty ?? 0, (row.products[no]?.yield ?? 0).toFixed(2)])])]
  const csv = '\uFEFF' + lines.map((line) => line.map((value) => `"${String(value).replace(/"/g, '""')}"`).join(',')).join('\r\n')
  const url = URL.createObjectURL(new Blob([csv], { type: 'text/csv;charset=utf-8' }))
  const anchor = document.createElement('a')
  anchor.href = url
  anchor.download = 'RT402_ProductYield_DEV.csv'
  anchor.click()
  URL.revokeObjectURL(url)
}
function formatQty(value: number) { return new Intl.NumberFormat('zh-TW', { maximumFractionDigits: 0 }).format(value) }
function formatPercent(value: number) { return `${value.toFixed(2)}%` }
</script>

<template>
  <main class="rt402-page">
    <header class="page-header">
      <div><p class="eyebrow">REPORT / RT402</p><h1>產品良率查詢</h1><p class="subtitle">成品／半成品入庫數量、前五大不良原因與日良率分析</p></div>
      <div class="header-actions"><span class="dev-badge">DEV 合成資料</span><button class="quiet" type="button" @click="emit('close')">關閉</button></div>
    </header>

    <section class="filters card" aria-label="查詢條件">
      <div class="filter-grid">
        <label>入庫起始時間<input v-model="startAt" type="datetime-local"></label>
        <label>入庫結束時間<input v-model="endAt" type="datetime-local"></label>
        <div class="product-filter">
          <label class="check-label"><input v-model="productFilterEnabled" type="checkbox" @change="toggleProductFilter">限定產品</label>
          <div class="product-input"><input v-model="productInput" :disabled="!productFilterEnabled" placeholder="多選產品編號，以逗號分隔"><button type="button" :disabled="!productFilterEnabled" @click="beginProductLookup">選取產品</button></div>
        </div>
        <label class="dev-parameter">DEV 系統參數 YieldContainDefect
          <select v-model="yieldContainDefect"><option value="0">0：分母納入 FailQty + DefectQty</option><option value="1">1：分母納入 FailQty</option></select>
        </label>
      </div>
      <div class="filter-actions"><span class="hint">日期界線依 Core：嚴格大於起始、嚴格小於結束。</span><div><button class="quiet" type="button" @click="reset">清除</button><button class="primary" type="button" @click="query">查詢</button></div></div>
      <p v-if="queryError" class="error-message" role="alert">{{ queryError }}</p>
    </section>

    <section class="card result-card">
      <div class="section-heading"><div><h2>產品良率彙總</h2><p>{{ queried ? rangeLabel : '尚未查詢' }}<span v-if="queryMessage"> · {{ queryMessage }}</span></p></div><button class="quiet" type="button" :disabled="!summaryRows.length" @click="exportCsv">匯出 CSV</button></div>
      <div v-if="!queried" class="empty-state">設定條件後按「查詢」載入合成報表。</div>
      <div v-else-if="!summaryRows.length" class="empty-state">查詢區間沒有入庫批次，請調整日期或產品條件。</div>
      <div v-else class="table-wrap">
        <table class="summary-table">
          <thead><tr><th rowspan="2">序號</th><th rowspan="2">不良原因</th><th colspan="2">Total</th><th v-for="product in visibleProductNos" :key="product" colspan="2">{{ product }}</th></tr><tr><th>數量</th><th>良率／損失 %</th><template v-for="product in visibleProductNos" :key="product"><th>數量</th><th>良率／損失 %</th></template></tr></thead>
          <tbody><tr v-for="row in summaryRows" :key="row.serialNo" :class="{ 'total-row': row.serialNo === 0, 'subtotal-row': row.serialNo === 100 }">
            <td class="numeric">{{ row.serialNo === 0 ? '' : row.serialNo === 100 ? '' : row.serialNo }}</td><td>{{ row.reasonName }}<small v-if="row.reasonNo">{{ row.reasonNo }}</small></td>
            <td class="numeric clickable" :class="{ 'highlight-cell': row.serialNo === 0 }" @click="row.serialNo === 0 && openDetail('Total')">{{ formatQty(row.totalQty) }}</td><td class="numeric clickable" :class="{ 'highlight-cell': row.serialNo === 0 }" @click="row.serialNo === 0 && openDetail('Total')">{{ formatPercent(row.totalYield) }}</td>
            <template v-for="product in visibleProductNos" :key="product"><td class="numeric clickable" :class="{ 'highlight-cell': row.serialNo === 0 }" @click="row.serialNo === 0 && openDetail(product)">{{ formatQty(row.products[product]?.qty ?? 0) }}</td><td class="numeric clickable" :class="{ 'highlight-cell': row.serialNo === 0 }" @click="row.serialNo === 0 && openDetail(product)">{{ formatPercent(row.products[product]?.yield ?? 0) }}</td></template>
          </tr></tbody>
        </table>
      </div>
      <p class="table-footnote">點選「Total Qty/Yield」列的 Total 或產品欄數值，開啟該範圍的日明細與良率趨勢。</p>
    </section>

    <section v-if="selectedProduct" class="card detail-card">
      <div class="section-heading"><div><h2>{{ selectedProduct === 'Total' ? '全部產品' : selectedProduct }} 入庫日明細</h2><p>含區間內每次入庫紀錄，按日期彙總。</p></div><label class="check-label chart-switch"><input v-model="showOutput" type="checkbox">顯示產出數量</label></div>
      <div v-if="!detailDays.length" class="empty-state">此範圍沒有入庫明細。</div>
      <div v-else class="detail-layout">
        <div class="table-wrap"><table class="detail-table"><thead><tr><th>序號</th><th>不良原因</th><th v-for="day in detailDays" :key="day.day">{{ day.day }}</th></tr></thead><tbody><tr v-for="row in detailRows" :key="row.serialNo" :class="{ 'total-row': row.serialNo === 100, 'yield-row': row.serialNo === 101 }"><td class="numeric">{{ row.serialNo >= 100 ? '' : row.serialNo }}</td><td>{{ row.reasonName }}<small v-if="row.reasonNo">{{ row.reasonNo }}</small></td><td v-for="(value, index) in row.values" :key="detailDays[index]?.day" class="numeric">{{ row.serialNo === 101 ? formatPercent(value) : formatQty(value) }}</td></tr></tbody></table></div>
        <div class="chart-panel"><div class="chart-title"><strong>{{ selectedProduct }} Yield{{ showOutput ? ' & Output' : '' }}</strong><span>{{ detailDays.length }} days</span></div>
          <svg v-if="chartPoints.length" viewBox="0 0 780 250" role="img" aria-label="每日入庫良率趨勢圖">
            <line x1="32" y1="192" x2="750" y2="192" class="axis"/><line x1="32" y1="30" x2="32" y2="192" class="axis"/><text x="4" y="38" class="axis-label">100%</text><text x="12" y="196" class="axis-label">0%</text>
            <g v-if="showOutput"><rect v-for="point in chartPoints" :key="`bar-${point.day}`" :x="point.x - 12" :y="192 - point.outputHeight" width="24" :height="point.outputHeight" rx="3" class="output-bar"><title>{{ point.day }} 產出 {{ point.output }}</title></rect></g>
            <polyline :points="chartPath" fill="none" class="yield-line"/><circle v-for="point in chartPoints" :key="`yield-${point.day}`" :cx="point.x" :cy="point.y" r="4" class="yield-point"><title>{{ point.day }} 良率 {{ point.yield.toFixed(2) }}%</title></circle>
            <text v-for="point in chartPoints" :key="`label-${point.day}`" :x="point.x" y="218" text-anchor="middle" class="axis-label">{{ point.day }}</text>
          </svg><div class="chart-legend"><span><i class="legend-yield"></i>入庫良率</span><span v-if="showOutput"><i class="legend-output"></i>入庫數量</span></div>
        </div>
      </div>
    </section>

    <footer class="source-note">本畫面僅呈現 DEV 合成資料與已核對的舊系統計算邏輯；正式 API 尚未接線。</footer>

    <div v-if="modalOpen" class="modal-backdrop" @click.self="modalOpen = false">
      <section class="lookup-modal" role="dialog" aria-modal="true" aria-labelledby="lookup-title"><header><div><p class="eyebrow">PRODUCT BASIS</p><h2 id="lookup-title">多選產品</h2></div><button class="quiet" type="button" @click="modalOpen = false">關閉</button></header><input v-model="modalSearch" class="lookup-search" autofocus placeholder="搜尋產品編號或名稱"><div class="lookup-options"><label v-for="product in matchingProducts" :key="product.no"><input type="checkbox" :checked="modalSelection.includes(product.no)" @change="setModalProduct(product.no, ($event.target as HTMLInputElement).checked)"><span><strong>{{ product.no }}</strong><small>{{ product.name }}</small></span></label><p v-if="!matchingProducts.length" class="empty-state">沒有符合的產品。</p></div><footer><span>已選 {{ modalSelection.length }} 項</span><div><button class="quiet" type="button" @click="modalSelection = []">清除選取</button><button class="primary" type="button" @click="applyProductLookup">套用</button></div></footer></section>
    </div>
  </main>
</template>

<style scoped>
.rt402-page{padding:24px 28px 18px;color:#17212f;background:#f3f6fa;min-height:100%;font:14px/1.45 "Segoe UI",sans-serif}.page-header,.section-heading,.filter-actions,.header-actions,.lookup-modal header,.lookup-modal footer{display:flex;align-items:center;justify-content:space-between;gap:16px}.page-header{margin-bottom:18px}.eyebrow{margin:0 0 4px;color:#0f766e;font-size:11px;font-weight:800;letter-spacing:.12em}.page-header h1{margin:0;font-size:24px}.subtitle,.section-heading p{margin:4px 0 0;color:#697789}.header-actions{justify-content:flex-end}.dev-badge{padding:5px 9px;border:1px solid #a7d7d1;border-radius:99px;color:#0d6c64;background:#ecf9f7;font-size:12px;font-weight:700}.card{margin-bottom:16px;padding:18px;border:1px solid #dce3ec;border-radius:12px;background:#fff;box-shadow:0 2px 8px #23334d0a}.filter-grid{display:grid;grid-template-columns:repeat(2,minmax(210px,1fr));gap:14px 18px}.filter-grid>label,.product-filter{display:flex;flex-direction:column;gap:6px;color:#334155;font-size:12px;font-weight:700}.filter-grid input:not([type=checkbox]),.filter-grid select,.lookup-search{box-sizing:border-box;width:100%;min-height:36px;padding:7px 9px;border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#1e293b;font:inherit;font-weight:400}.product-filter{grid-column:1/-1}.check-label{display:flex;align-items:center;gap:7px;color:#334155;font-size:12px;font-weight:700}.product-input{display:flex;gap:8px}.product-input button{white-space:nowrap}.dev-parameter select{margin-top:0}.filter-actions{margin-top:14px;padding-top:12px;border-top:1px solid #edf0f4}.filter-actions>div,.lookup-modal footer>div{display:flex;gap:8px}.hint,.table-footnote,.source-note{color:#788596;font-size:12px}.primary,.quiet,.product-input button{min-height:34px;padding:7px 13px;border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#334155;font:inherit;font-weight:700;cursor:pointer}.primary{border-color:#0f766e;background:#0f766e;color:#fff}.quiet:hover,.product-input button:hover{background:#f2f6fa}.primary:hover{background:#0b625b}.primary:disabled,.quiet:disabled,.product-input button:disabled{opacity:.48;cursor:not-allowed}.error-message{margin:10px 0 0;color:#b42318;font-weight:700}.section-heading{margin-bottom:14px}.section-heading h2{margin:0;font-size:16px}.section-heading p{font-size:12px}.empty-state{padding:30px 12px;text-align:center;color:#7b8795}.table-wrap{overflow:auto;max-height:380px;border:1px solid #e4e9f0;border-radius:7px}.summary-table,.detail-table{border-collapse:separate;border-spacing:0;width:max-content;min-width:100%;font-variant-numeric:tabular-nums}.summary-table th,.summary-table td,.detail-table th,.detail-table td{padding:8px 10px;border-right:1px solid #edf0f4;border-bottom:1px solid #edf0f4;white-space:nowrap}.summary-table th,.detail-table th{position:sticky;top:0;z-index:1;background:#f4f7fa;color:#475569;text-align:center;font-size:12px}.summary-table thead tr:nth-child(2) th{top:33px}.summary-table th:nth-child(1),.summary-table th:nth-child(2){z-index:2}.summary-table td:first-child,.summary-table td:nth-child(2),.detail-table td:first-child,.detail-table td:nth-child(2){background:#fff}.summary-table td small,.detail-table td small{display:block;color:#8995a3;font-size:10px}.numeric{text-align:right}.total-row td{background:#edf7f5!important;font-weight:800}.subtotal-row td{background:#f8fafc;font-weight:700}.yield-row td{background:#eef4ff!important;font-weight:800}.highlight-cell{color:#0c746b}.clickable{cursor:pointer}.clickable:hover{background:#daf1ed!important}.table-footnote{margin:10px 0 0}.detail-layout{display:grid;grid-template-columns:minmax(340px,1.2fr) minmax(360px,1fr);gap:16px;align-items:start}.chart-panel{padding:12px;border:1px solid #e3e9f0;border-radius:8px;background:#fbfcfe}.chart-title,.chart-legend{display:flex;justify-content:space-between;align-items:center;color:#536174;font-size:12px}.chart-title strong{font-size:13px;color:#334155}.chart-panel svg{display:block;width:100%;margin-top:10px}.axis{stroke:#cbd5e1;stroke-width:1}.axis-label{fill:#7b8795;font-size:10px}.yield-line{stroke:#0f766e;stroke-width:3;stroke-linejoin:round;stroke-linecap:round}.yield-point{fill:#fff;stroke:#0f766e;stroke-width:2}.output-bar{fill:#c4d9f8;opacity:.82}.chart-legend{justify-content:center;gap:18px}.chart-legend i{display:inline-block;width:10px;height:10px;margin-right:5px;border-radius:50%;vertical-align:-1px}.legend-yield{background:#0f766e}.legend-output{background:#c4d9f8}.source-note{padding:0 3px 14px}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:16px;background:#10182870}.lookup-modal{display:flex;flex-direction:column;width:min(520px,96vw);max-height:80vh;padding:18px;border-radius:12px;background:#fff;box-shadow:0 16px 60px #17212f40}.lookup-modal h2{margin:0;font-size:18px}.lookup-search{margin:16px 0 10px}.lookup-options{overflow:auto;min-height:140px}.lookup-options label{display:flex;gap:10px;align-items:center;padding:9px 6px;border-bottom:1px solid #edf0f4;cursor:pointer}.lookup-options label span{display:flex;flex-direction:column}.lookup-options small{color:#788596}.lookup-modal footer{margin-top:12px;padding-top:12px;border-top:1px solid #edf0f4;color:#697789;font-size:12px}.chart-switch{white-space:nowrap}@media(max-width:900px){.rt402-page{padding:16px}.detail-layout{grid-template-columns:1fr}.filter-grid{grid-template-columns:1fr}.product-filter{grid-column:auto}.filter-actions{align-items:flex-start;flex-direction:column}}
</style>
