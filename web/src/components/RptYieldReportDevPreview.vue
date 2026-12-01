<script setup lang="ts">
import { computed, ref } from 'vue'

const emit = defineEmits<{ close: [] }>()

type LookupKind = 'ps' | 'customer' | 'product'
type YieldLog = {
  logGroupSerial: string
  psNo: string
  opOrder: number
  opNo: string
  opName: string
  customerNo: string
  productNo: string
  moNo: string
  lotNo: string
  orgLotNo: string
  goodQty: number
  failQty: number
  failBinQty: number
  defectQty: number
  endTime: Date
  startTime: Date
  reasons: Array<{ no: string; name: string }>
}
type Metric = { move: number; fail: number; defect: number; yield: number | null; cumYield: number | null }
type SummaryRow = { opOrder: number; opNo: string; opName: string; products: Record<string, Metric>; total: Metric }

const now = new Date()
function shiftStart(base: Date) {
  const start = new Date(base)
  if (base.getHours() <= 7 || (base.getHours() === 7 && base.getMinutes() < 30)) start.setDate(start.getDate() - 1)
  start.setHours(7, 30, 0, 0)
  return start
}
function toLocalInput(date: Date) {
  const local = new Date(date.getTime() - date.getTimezoneOffset() * 60000)
  return local.toISOString().slice(0, 16)
}
function relativeTime(hoursAgo: number, minuteOffset = 0) {
  const value = new Date(now)
  value.setHours(value.getHours() - hoursAgo)
  value.setMinutes(value.getMinutes() - minuteOffset)
  return value
}

const operations = [
  { psNo: 'PS-100', opOrder: 10, opNo: 'OP-110', opName: '晶圓貼合' },
  { psNo: 'PS-100', opOrder: 20, opNo: 'OP-130', opName: '外觀檢查' },
  { psNo: 'PS-100', opOrder: 30, opNo: 'OP-170', opName: '電性測試' },
  { psNo: 'PS-100', opOrder: 40, opNo: 'OP-210', opName: '成品檢驗' },
  { psNo: 'PS-200', opOrder: 10, opNo: 'OP-310', opName: '切割' },
  { psNo: 'PS-200', opOrder: 20, opNo: 'OP-350', opName: '清洗' },
]
const segments = [
  { no: 'PS-100', name: '後段組裝流程' },
  { no: 'PS-200', name: '晶圓加工流程' },
]
const customers = [
  { no: 'C-100', name: '北辰電子' },
  { no: 'C-220', name: '遠峰科技' },
  { no: 'C-350', name: '星河半導體' },
]
const products = [
  { no: 'PD-A100', name: '控制晶片 A100' },
  { no: 'PD-B220', name: '感測器 B220' },
  { no: 'PD-C350', name: '電源模組 C350' },
]
const logs: YieldLog[] = [
  { logGroupSerial: 'LG-40101', psNo: 'PS-100', opOrder: 10, opNo: 'OP-110', opName: '晶圓貼合', customerNo: 'C-100', productNo: 'PD-A100', moNo: 'MO-47101', lotNo: 'A100-1201', orgLotNo: 'ORG-A100-1201', goodQty: 482, failQty: 9, failBinQty: 2, defectQty: 3, endTime: relativeTime(0, 2), startTime: relativeTime(1, 42), reasons: [{ no: 'R-08', name: '貼合偏移' }] },
  { logGroupSerial: 'LG-40102', psNo: 'PS-100', opOrder: 10, opNo: 'OP-110', opName: '晶圓貼合', customerNo: 'C-100', productNo: 'PD-A100', moNo: 'MO-47101', lotNo: 'A100-1202', orgLotNo: 'ORG-A100-1202', goodQty: 496, failQty: 5, failBinQty: 1, defectQty: 2, endTime: relativeTime(0, 5), startTime: relativeTime(2, 48), reasons: [{ no: 'R-12', name: '表面刮傷' }, { no: 'R-18', name: '晶粒污染' }] },
  { logGroupSerial: 'LG-40103', psNo: 'PS-100', opOrder: 20, opNo: 'OP-130', opName: '外觀檢查', customerNo: 'C-100', productNo: 'PD-A100', moNo: 'MO-47101', lotNo: 'A100-1201', orgLotNo: 'ORG-A100-1201', goodQty: 475, failQty: 10, failBinQty: 1, defectQty: 6, endTime: relativeTime(0, 7), startTime: relativeTime(3, 35), reasons: [{ no: 'R-12', name: '表面刮傷' }] },
  { logGroupSerial: 'LG-40104', psNo: 'PS-100', opOrder: 20, opNo: 'OP-130', opName: '外觀檢查', customerNo: 'C-100', productNo: 'PD-A100', moNo: 'MO-47101', lotNo: 'A100-1202', orgLotNo: 'ORG-A100-1202', goodQty: 489, failQty: 8, failBinQty: 0, defectQty: 4, endTime: relativeTime(0, 9), startTime: relativeTime(4, 38), reasons: [{ no: 'R-08', name: '貼合偏移' }] },
  { logGroupSerial: 'LG-40105', psNo: 'PS-100', opOrder: 30, opNo: 'OP-170', opName: '電性測試', customerNo: 'C-100', productNo: 'PD-A100', moNo: 'MO-47101', lotNo: 'A100-1201', orgLotNo: 'ORG-A100-1201', goodQty: 468, failQty: 12, failBinQty: 2, defectQty: 2, endTime: relativeTime(0, 11), startTime: relativeTime(5, 55), reasons: [{ no: 'R-31', name: '測試值超規' }] },
  { logGroupSerial: 'LG-40106', psNo: 'PS-100', opOrder: 30, opNo: 'OP-170', opName: '電性測試', customerNo: 'C-100', productNo: 'PD-A100', moNo: 'MO-47101', lotNo: 'A100-1202', orgLotNo: 'ORG-A100-1202', goodQty: 481, failQty: 9, failBinQty: 1, defectQty: 2, endTime: relativeTime(0, 13), startTime: relativeTime(6, 51), reasons: [{ no: 'R-27', name: '接觸不良' }] },
  { logGroupSerial: 'LG-40107', psNo: 'PS-100', opOrder: 40, opNo: 'OP-210', opName: '成品檢驗', customerNo: 'C-100', productNo: 'PD-A100', moNo: 'MO-47101', lotNo: 'A100-1201', orgLotNo: 'ORG-A100-1201', goodQty: 463, failQty: 8, failBinQty: 1, defectQty: 2, endTime: relativeTime(0, 15), startTime: relativeTime(7, 36), reasons: [{ no: 'R-42', name: '標示錯誤' }] },
  { logGroupSerial: 'LG-40108', psNo: 'PS-100', opOrder: 40, opNo: 'OP-210', opName: '成品檢驗', customerNo: 'C-100', productNo: 'PD-A100', moNo: 'MO-47101', lotNo: 'A100-1202', orgLotNo: 'ORG-A100-1202', goodQty: 477, failQty: 7, failBinQty: 1, defectQty: 1, endTime: relativeTime(0, 17), startTime: relativeTime(8, 45), reasons: [{ no: 'R-42', name: '標示錯誤' }] },
  { logGroupSerial: 'LG-40201', psNo: 'PS-100', opOrder: 10, opNo: 'OP-110', opName: '晶圓貼合', customerNo: 'C-220', productNo: 'PD-B220', moNo: 'MO-47122', lotNo: 'B220-2201', orgLotNo: 'ORG-B220-2201', goodQty: 398, failQty: 7, failBinQty: 0, defectQty: 2, endTime: relativeTime(0, 4), startTime: relativeTime(2, 52), reasons: [{ no: 'R-08', name: '貼合偏移' }] },
  { logGroupSerial: 'LG-40202', psNo: 'PS-100', opOrder: 10, opNo: 'OP-110', opName: '晶圓貼合', customerNo: 'C-220', productNo: 'PD-B220', moNo: 'MO-47122', lotNo: 'B220-2202', orgLotNo: 'ORG-B220-2202', goodQty: 405, failQty: 6, failBinQty: 1, defectQty: 1, endTime: relativeTime(0, 6), startTime: relativeTime(3, 56), reasons: [{ no: 'R-18', name: '晶粒污染' }] },
  { logGroupSerial: 'LG-40203', psNo: 'PS-100', opOrder: 20, opNo: 'OP-130', opName: '外觀檢查', customerNo: 'C-220', productNo: 'PD-B220', moNo: 'MO-47122', lotNo: 'B220-2201', orgLotNo: 'ORG-B220-2201', goodQty: 390, failQty: 11, failBinQty: 1, defectQty: 4, endTime: relativeTime(0, 8), startTime: relativeTime(4, 58), reasons: [{ no: 'R-12', name: '表面刮傷' }] },
  { logGroupSerial: 'LG-40204', psNo: 'PS-100', opOrder: 20, opNo: 'OP-130', opName: '外觀檢查', customerNo: 'C-220', productNo: 'PD-B220', moNo: 'MO-47122', lotNo: 'B220-2202', orgLotNo: 'ORG-B220-2202', goodQty: 397, failQty: 8, failBinQty: 0, defectQty: 3, endTime: relativeTime(0, 10), startTime: relativeTime(5, 55), reasons: [{ no: 'R-08', name: '貼合偏移' }] },
  { logGroupSerial: 'LG-40205', psNo: 'PS-100', opOrder: 30, opNo: 'OP-170', opName: '電性測試', customerNo: 'C-220', productNo: 'PD-B220', moNo: 'MO-47122', lotNo: 'B220-2201', orgLotNo: 'ORG-B220-2201', goodQty: 382, failQty: 8, failBinQty: 1, defectQty: 2, endTime: relativeTime(0, 12), startTime: relativeTime(6, 58), reasons: [{ no: 'R-31', name: '測試值超規' }] },
  { logGroupSerial: 'LG-40206', psNo: 'PS-100', opOrder: 30, opNo: 'OP-170', opName: '電性測試', customerNo: 'C-220', productNo: 'PD-B220', moNo: 'MO-47122', lotNo: 'B220-2202', orgLotNo: 'ORG-B220-2202', goodQty: 393, failQty: 9, failBinQty: 0, defectQty: 2, endTime: relativeTime(0, 14), startTime: relativeTime(7, 58), reasons: [{ no: 'R-27', name: '接觸不良' }] },
  { logGroupSerial: 'LG-40207', psNo: 'PS-100', opOrder: 40, opNo: 'OP-210', opName: '成品檢驗', customerNo: 'C-220', productNo: 'PD-B220', moNo: 'MO-47122', lotNo: 'B220-2201', orgLotNo: 'ORG-B220-2201', goodQty: 378, failQty: 7, failBinQty: 0, defectQty: 1, endTime: relativeTime(0, 16), startTime: relativeTime(8, 55), reasons: [{ no: 'R-42', name: '標示錯誤' }] },
  { logGroupSerial: 'LG-40208', psNo: 'PS-100', opOrder: 40, opNo: 'OP-210', opName: '成品檢驗', customerNo: 'C-220', productNo: 'PD-B220', moNo: 'MO-47122', lotNo: 'B220-2202', orgLotNo: 'ORG-B220-2202', goodQty: 384, failQty: 6, failBinQty: 1, defectQty: 1, endTime: relativeTime(0, 18), startTime: relativeTime(9, 56), reasons: [{ no: 'R-42', name: '標示錯誤' }] },
  { logGroupSerial: 'LG-40301', psNo: 'PS-200', opOrder: 10, opNo: 'OP-310', opName: '切割', customerNo: 'C-350', productNo: 'PD-C350', moNo: 'MO-47350', lotNo: 'C350-3501', orgLotNo: 'ORG-C350-3501', goodQty: 700, failQty: 14, failBinQty: 2, defectQty: 5, endTime: relativeTime(0, 20), startTime: relativeTime(0, 60), reasons: [{ no: 'R-55', name: '切割崩邊' }] },
  { logGroupSerial: 'LG-40302', psNo: 'PS-200', opOrder: 20, opNo: 'OP-350', opName: '清洗', customerNo: 'C-350', productNo: 'PD-C350', moNo: 'MO-47350', lotNo: 'C350-3501', orgLotNo: 'ORG-C350-3501', goodQty: 684, failQty: 10, failBinQty: 1, defectQty: 3, endTime: relativeTime(0, 25), startTime: relativeTime(0, 75), reasons: [{ no: 'R-61', name: '殘留物' }] },
]

const rangeStart = shiftStart(now)
const rangeEnd = new Date(now)
const filters = ref({
  psNo: 'PS-100',
  customerNos: [] as string[],
  productNos: [] as string[],
  moNo: '',
  lotNo: '',
  startAt: toLocalInput(rangeStart),
  endAt: toLocalInput(rangeEnd),
})
const customerEnabled = ref(false)
const productEnabled = ref(false)
const moEnabled = ref(false)
const lotEnabled = ref(false)
const includeDefectInYield = ref(false)
const hasQueried = ref(false)
const queriedConditions = ref({ psNo: '', customerEnabled: false, customerNos: [] as string[], productEnabled: false, productNos: [] as string[], moNo: '', lotNo: '', startAt: '', endAt: '', includeDefectInYield: false })
const error = ref('')
const queryNotice = ref('已載入合成範例；按「查詢」顯示作業站與產品良率矩陣。')
const queriedLogs = ref<YieldLog[]>([])
const lookupKind = ref<LookupKind | null>(null)
const lookupDraft = ref<string[]>([])
const showTrend = ref(false)
const showQty = ref(false)
const chartProductNo = ref('Total')
const detail = ref<{ opOrder: number; opNo: string; opName: string; productNo: string; metric: string } | null>(null)

const lookupOptions = computed(() => {
  if (lookupKind.value === 'ps') return segments
  if (lookupKind.value === 'customer') return customers
  if (lookupKind.value === 'product') return products
  return []
})
const selectedCustomers = computed(() => filters.value.customerNos.map((no) => customers.find((item) => item.no === no)?.name ?? no))
const selectedProducts = computed(() => filters.value.productNos.map((no) => products.find((item) => item.no === no)?.name ?? no))
const queryBadges = computed(() => {
  const q = queriedConditions.value
  return [
    `流程 ${q.psNo}`,
    `時間 ${q.startAt.replace('T', ' ')} ～ ${q.endAt.replace('T', ' ')}`,
    ...(q.customerEnabled ? [`客戶 ${q.customerNos.join(', ') || '未選擇'}`] : []),
    ...(q.productEnabled ? [`產品 ${q.productNos.join(', ') || '未選擇'}`] : []),
    ...(q.moNo ? [`工單 ${q.moNo}`] : []),
    ...(q.lotNo ? [`批號 ${q.lotNo}`] : []),
    `良率${q.includeDefectInYield ? '包含' : '不包含'}缺點`,
  ]
})
const reportProducts = computed(() => [...new Set(queriedLogs.value.map((item) => item.productNo))].sort())
const summaryRows = computed(() => buildSummary(queriedLogs.value))
const detailRows = computed(() => {
  const active = detail.value
  if (!active) return []
  return queriedLogs.value.filter((item) => item.opOrder === active.opOrder
    && item.opNo === active.opNo
    && (active.productNo === 'Total' || item.productNo === active.productNo))
    .sort((a, b) => a.customerNo.localeCompare(b.customerNo) || a.productNo.localeCompare(b.productNo) || a.orgLotNo.localeCompare(b.orgLotNo) || a.lotNo.localeCompare(b.lotNo) || a.startTime.getTime() - b.startTime.getTime())
})
const chartRows = computed(() => summaryRows.value.filter((row) => row.opNo !== 'Total'))
const chartPoints = computed(() => {
  const values = chartRows.value.map((row) => chartProductNo.value === 'Total' ? row.total : row.products[chartProductNo.value]).filter((value): value is Metric => Boolean(value))
  const maxQty = Math.max(1, ...values.map((value) => value.move))
  return values.map((value, index) => {
    const x = values.length < 2 ? 390 : 54 + index * (672 / (values.length - 1))
    return {
      x,
      yieldY: 238 - (Math.max(0, Math.min(100, value.yield ?? 0)) / 100) * 184,
      cumY: 238 - (Math.max(0, Math.min(100, value.cumYield ?? 0)) / 100) * 184,
      qtyY: 238 - (value.move / maxQty) * 154,
      move: value.move,
      op: chartRows.value[index]?.opNo ?? '',
    }
  })
})
const yieldPath = computed(() => chartPoints.value.map((point) => point.x + ',' + point.yieldY).join(' '))
const cumPath = computed(() => chartPoints.value.map((point) => point.x + ',' + point.cumY).join(' '))
const detailMetricText = computed(() => detail.value ? detail.value.metric : '')

function buildSummary(rows: YieldLog[]): SummaryRow[] {
  if (!rows.length) return []
  const productNos = [...new Set(rows.map((item) => item.productNo))].sort()
  const opList = [...new Map(rows.map((item) => [item.opOrder, { opOrder: item.opOrder, opNo: item.opNo, opName: item.opName }])).values()].sort((a, b) => a.opOrder - b.opOrder)
  const previous = new Map<string, number>()
  let previousTotal = 100
  const result: SummaryRow[] = opList.map((op) => {
    const opLogs = rows.filter((item) => item.opOrder === op.opOrder)
    const metrics: Record<string, Metric> = {}
    for (const productNo of productNos) {
      const items = opLogs.filter((item) => item.productNo === productNo)
      const metric = aggregate(items, true)
      const prior = previous.get(productNo)
      metric.cumYield = prior === undefined ? metric.yield : Math.round(prior) * Math.round(metric.yield ?? 0) / 100
      previous.set(productNo, metric.cumYield ?? 0)
      metrics[productNo] = metric
    }
    const total = aggregate(opLogs, false)
    total.cumYield = previousTotal * (total.yield ?? 0) / 100
    previousTotal = total.cumYield ?? 0
    return { ...op, products: metrics, total }
  })
  const allMetrics: Record<string, Metric> = {}
  for (const productNo of productNos) allMetrics[productNo] = aggregate(rows.filter((item) => item.productNo === productNo), true, true)
  const totalAll = aggregate(rows, false, true)
  result.push({ opOrder: 999999, opNo: 'Total', opName: '總計', products: allMetrics, total: totalAll })
  return result
}
function aggregate(rows: YieldLog[], emptyIsHundred: boolean, totalRow = false): Metric {
  const move = rows.reduce((sum, item) => sum + item.goodQty + item.failQty + item.failBinQty, 0)
  const fail = rows.reduce((sum, item) => sum + item.failQty + item.failBinQty, 0)
  const defect = rows.reduce((sum, item) => sum + item.defectQty, 0)
  const numerator = move - fail - (queriedConditions.value.includeDefectInYield ? 0 : defect)
  const yieldValue = totalRow
    ? null
    : move === 0
      ? (emptyIsHundred ? 100 : 0)
      : numerator / move * 100
  return { move, fail, defect, yield: yieldValue, cumYield: null }
}
function matchesPattern(value: string, pattern: string) {
  const escaped = pattern.trim().replace(/[|\\{}()[\]^$+*?.]/g, '\\$&').replace(/%/g, '.*').replace(/_/g, '.')
  try { return new RegExp('^' + escaped + '$', 'i').test(value) } catch { return false }
}
function detailYield(item: YieldLog) {
  const reportQty = item.goodQty + item.failQty
  if (reportQty === 0) return item.goodQty
  return (item.goodQty - (queriedConditions.value.includeDefectInYield ? 0 : item.defectQty)) / (reportQty + item.failBinQty) * 100
}
function query() {
  error.value = ''
  hasQueried.value = false
  queriedLogs.value = []
  detail.value = null
  showTrend.value = false
  if (!filters.value.psNo.trim()) { error.value = '作業站流程代號必填，請選擇 PSNo。'; return }
  const start = new Date(filters.value.startAt)
  const end = new Date(filters.value.endAt)
  if (!filters.value.startAt || !filters.value.endAt || Number.isNaN(start.getTime()) || Number.isNaN(end.getTime())) {
    error.value = '請輸入完整的起訖時間。'
    return
  }
  if (start >= end) { error.value = '起始時間必須早於結束時間。'; return }
  queriedConditions.value = {
    psNo: filters.value.psNo.trim().toUpperCase(),
    customerEnabled: customerEnabled.value,
    customerNos: customerEnabled.value ? [...filters.value.customerNos] : [],
    productEnabled: productEnabled.value,
    productNos: productEnabled.value ? [...filters.value.productNos] : [],
    moNo: moEnabled.value ? filters.value.moNo.trim() : '',
    lotNo: lotEnabled.value ? filters.value.lotNo.trim() : '',
    startAt: filters.value.startAt,
    endAt: filters.value.endAt,
    includeDefectInYield: includeDefectInYield.value,
  }
  queriedLogs.value = logs.filter((item) => item.psNo === filters.value.psNo.trim().toUpperCase()
    && item.endTime > start && item.endTime < end
    && (!customerEnabled.value || filters.value.customerNos.includes(item.customerNo))
    && (!productEnabled.value || filters.value.productNos.includes(item.productNo))
    && (!moEnabled.value || !filters.value.moNo.trim() || matchesPattern(item.moNo, filters.value.moNo))
    && (!lotEnabled.value || !filters.value.lotNo.trim() || matchesPattern(item.lotNo, filters.value.lotNo)))
  hasQueried.value = true
  detail.value = null
  showTrend.value = false
  queryNotice.value = queriedLogs.value.length
    ? '共 ' + queriedLogs.value.length + ' 筆合成作業記錄；日期篩選依來源主查詢的嚴格界線。'
    : '此條件沒有符合的合成資料，可改選 PS-100 或放寬篩選條件。'
}
function resetFilters() {
  filters.value.psNo = 'PS-100'
  filters.value.customerNos = []
  filters.value.productNos = []
  filters.value.moNo = ''
  filters.value.lotNo = ''
  customerEnabled.value = false
  productEnabled.value = false
  moEnabled.value = false
  lotEnabled.value = false
  includeDefectInYield.value = false
  filters.value.startAt = toLocalInput(shiftStart(new Date()))
  filters.value.endAt = toLocalInput(new Date())
  error.value = ''
  hasQueried.value = false
  queriedLogs.value = []
  queryNotice.value = '已清除查詢結果。'
  detail.value = null
  showTrend.value = false
}
function openLookup(kind: LookupKind) {
  lookupKind.value = kind
  lookupDraft.value = kind === 'ps'
    ? (filters.value.psNo ? [filters.value.psNo] : [])
    : kind === 'customer' ? [...filters.value.customerNos] : [...filters.value.productNos]
}
function applyLookup() {
  if (lookupKind.value === 'ps') filters.value.psNo = lookupDraft.value[0] ?? ''
  if (lookupKind.value === 'customer') {
    filters.value.customerNos = [...lookupDraft.value]
    customerEnabled.value = lookupDraft.value.length > 0
  }
  if (lookupKind.value === 'product') {
    filters.value.productNos = [...lookupDraft.value]
    productEnabled.value = lookupDraft.value.length > 0
  }
  lookupKind.value = null
}
function openDetail(row: SummaryRow, productNo: string, metric: string) {
  if (row.opNo === 'Total') return
  detail.value = { opOrder: row.opOrder, opNo: row.opNo, opName: row.opName, productNo, metric }
}
function openChart(productNo: string) {
  chartProductNo.value = productNo
  showTrend.value = true
  detail.value = null
}
function setMoEnabled() { if (!moEnabled.value) filters.value.moNo = '' }
function setLotEnabled() { if (!lotEnabled.value) filters.value.lotNo = '' }
function formatQty(value: number) { return value.toLocaleString('zh-TW') }
function formatPercent(value: number | null) { return value === null ? '—' : value.toFixed(2) + '%' }
function formatDate(value: Date) {
  return new Intl.DateTimeFormat('zh-TW', { month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit', hour12: false }).format(value)
}
function optionLabel(kind: LookupKind, no: string) {
  if (kind === 'ps') return segments.find((item) => item.no === no)?.name ?? ''
  if (kind === 'customer') return customers.find((item) => item.no === no)?.name ?? ''
  return products.find((item) => item.no === no)?.name ?? ''
}
</script>

<template>
  <main class="rt401-page">
    <header class="page-heading">
      <div>
        <p class="eyebrow">RPT / RT401 · DEV 合成資料</p>
        <h1>產品作業站良率查詢</h1>
        <p class="subtitle">依流程、客戶、產品與日期彙整作業站產出、不良、缺點及良率，點選數值可查看批次明細。</p>
      </div>
      <button class="quiet-button" type="button" @click="emit('close')">返回選單</button>
    </header>

    <section class="filter-card">
      <div class="section-title">
        <div><span class="section-kicker">QUERY</span><h2>查詢條件</h2></div>
        <span class="source-note">來源條件依 WinForms Form 與 Service 核對</span>
      </div>
      <div class="filter-grid">
        <label class="field">
          <span>作業流程 PSNo <b class="required">*</b></span>
          <div class="input-with-button">
            <input v-model.trim="filters.psNo" type="text" placeholder="選擇流程代號" @input="filters.psNo = filters.psNo.toUpperCase()">
            <button class="lookup-button" type="button" @click="openLookup('ps')">選取</button>
          </div>
        </label>
        <div class="field">
          <span class="field-label"><label><input v-model="customerEnabled" type="checkbox" @change="!customerEnabled && (filters.customerNos = [])"> 客戶</label></span>
          <div class="input-with-button">
            <input :value="selectedCustomers.join(', ')" type="text" placeholder="不限客戶" readonly :disabled="!customerEnabled">
            <button class="lookup-button" type="button" :disabled="!customerEnabled" @click="openLookup('customer')">多選</button>
          </div>
        </div>
        <div class="field">
          <span class="field-label"><label><input v-model="productEnabled" type="checkbox" @change="!productEnabled && (filters.productNos = [])"> 產品</label></span>
          <div class="input-with-button">
            <input :value="selectedProducts.join(', ')" type="text" placeholder="不限產品" readonly :disabled="!productEnabled">
            <button class="lookup-button" type="button" :disabled="!productEnabled" @click="openLookup('product')">多選</button>
          </div>
        </div>
        <label class="field">
          <span class="field-label"><label><input v-model="moEnabled" type="checkbox" @change="setMoEnabled"> 工單 MONo</label></span>
          <input v-model.trim="filters.moNo" :disabled="!moEnabled" type="text" placeholder="例如 MO-47101">
        </label>
        <label class="field">
          <span class="field-label"><label><input v-model="lotEnabled" type="checkbox" @change="setLotEnabled"> 生產批 LotNo</label></span>
          <input v-model.trim="filters.lotNo" :disabled="!lotEnabled" type="text" placeholder="可輸入 LIKE 樣式">
        </label>
        <label class="field">
          <span>開始時間</span>
          <input v-model="filters.startAt" type="datetime-local">
        </label>
        <label class="field">
          <span>結束時間</span>
          <input v-model="filters.endAt" type="datetime-local">
        </label>
        <div class="field yield-setting">
          <span>良率分子選項</span>
          <label class="toggle-line"><input v-model="includeDefectInYield" type="checkbox"> 良率包含缺點（YieldContainDefect = 1）</label>
        </div>
      </div>
      <div v-if="error" class="error-banner" role="alert">{{ error }}</div>
      <div class="filter-actions">
        <p>日期必填且開始時間需早於結束時間。主查詢只含介於兩端點之內的結束時間。</p>
        <div><button class="secondary-button" type="button" @click="resetFilters">清除</button><button class="primary-button" type="button" @click="query">查詢</button></div>
      </div>
    </section>

    <section v-if="hasQueried" class="report-card">
      <div class="report-toolbar">
        <div><span class="section-kicker">YIELD MATRIX</span><h2>作業站良率矩陣</h2><p>{{ queryNotice }}</p></div>
        <div class="query-badges"><span>上次查詢</span><span v-for="badge in queryBadges" :key="badge">{{ badge }}</span><span>{{ queriedLogs.length }} 筆</span></div>
      </div>
      <div v-if="summaryRows.length" class="table-scroll">
        <table class="yield-table">
          <thead>
            <tr>
              <th class="op-column" rowspan="2">作業站</th>
              <th v-for="productNo in reportProducts" :key="productNo" class="product-heading" colspan="6">
                <span>{{ productNo }}</span>
                <button type="button" class="chart-link" @click="openChart(productNo)">趨勢圖</button>
              </th>
              <th class="product-heading total-heading" colspan="6"><span>全產品</span><button type="button" class="chart-link" @click="openChart('Total')">趨勢圖</button></th>
            </tr>
            <tr>
              <template v-for="productNo in reportProducts" :key="productNo + '-metrics'">
                <th>產出</th><th>不良</th><th>缺點</th><th>良率</th><th>累計良率</th><th>查詢</th>
              </template>
              <th>產出</th><th>不良</th><th>缺點</th><th>良率</th><th>累計良率</th><th>查詢</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="row in summaryRows" :key="row.opNo" :class="{ 'total-row': row.opNo === 'Total' }">
              <th class="op-cell"><span>{{ row.opNo }}</span><small>{{ row.opName }}</small></th>
              <template v-for="productNo in reportProducts" :key="row.opNo + productNo">
                <td><button class="metric-link" :disabled="row.opNo === 'Total'" @click="openDetail(row, productNo, '產出')">{{ formatQty(row.products[productNo]?.move ?? 0) }}</button></td>
                <td><button class="metric-link" :disabled="row.opNo === 'Total'" @click="openDetail(row, productNo, '不良')">{{ formatQty(row.products[productNo]?.fail ?? 0) }}</button></td>
                <td class="numeric-cell">{{ formatQty(row.products[productNo]?.defect ?? 0) }}</td>
                <td><button class="metric-link percent-cell" :disabled="row.opNo === 'Total'" @click="openDetail(row, productNo, '良率')">{{ formatPercent(row.products[productNo]?.yield ?? null) }}</button></td>
                <td><button class="metric-link percent-cell" :disabled="row.opNo === 'Total'" @click="openDetail(row, productNo, '累計良率')">{{ formatPercent(row.products[productNo]?.cumYield ?? null) }}</button></td>
                <td><button class="detail-button" :disabled="row.opNo === 'Total'" @click="openDetail(row, productNo, '批次明細')">明細</button></td>
              </template>
              <td><button class="metric-link" :disabled="row.opNo === 'Total'" @click="openDetail(row, 'Total', '產出')">{{ formatQty(row.total.move) }}</button></td>
              <td><button class="metric-link" :disabled="row.opNo === 'Total'" @click="openDetail(row, 'Total', '不良')">{{ formatQty(row.total.fail) }}</button></td>
              <td class="numeric-cell">{{ formatQty(row.total.defect) }}</td>
              <td><button class="metric-link percent-cell" :disabled="row.opNo === 'Total'" @click="openDetail(row, 'Total', '良率')">{{ formatPercent(row.total.yield) }}</button></td>
              <td><button class="metric-link percent-cell" :disabled="row.opNo === 'Total'" @click="openDetail(row, 'Total', '累計良率')">{{ formatPercent(row.total.cumYield) }}</button></td>
              <td><button class="detail-button" :disabled="row.opNo === 'Total'" @click="openDetail(row, 'Total', '批次明細')">明細</button></td>
            </tr>
          </tbody>
        </table>
      </div>
      <div v-else class="empty-state"><strong>沒有符合的合成資料</strong><span>{{ queryNotice }}</span></div>
      <div class="report-footnote">
        <span>產出＝GoodQty＋FailQty＋FailBinQty；不良＝FailQty＋FailBinQty。</span>
        <span>合成結果不代表正式 MES 資料。</span>
      </div>
    </section>

    <section v-if="showTrend && chartPoints.length" class="trend-card">
      <div class="report-toolbar">
        <div><span class="section-kicker">YIELD TREND</span><h2>{{ chartProductNo === 'Total' ? '全產品' : chartProductNo }} 良率趨勢</h2><p>依作業站順序顯示單站良率與累計良率。</p></div>
        <label class="toggle-line chart-toggle"><input v-model="showQty" type="checkbox"> 顯示產出量</label>
      </div>
      <div class="chart-legend"><span><i class="legend-dot yield-dot"></i>單站良率</span><span><i class="legend-dot cum-dot"></i>累計良率</span><span v-if="showQty"><i class="legend-square qty-dot"></i>產出量（獨立比例尺）</span></div>
      <div class="chart-scroll">
        <svg class="trend-chart" viewBox="0 0 780 286" role="img" aria-label="良率趨勢圖">
          <g v-for="tick in [0, 25, 50, 75, 100]" :key="tick">
            <line x1="54" x2="738" :y1="238 - tick * 1.84" :y2="238 - tick * 1.84" class="grid-line" />
            <text x="42" :y="242 - tick * 1.84" class="axis-label" text-anchor="end">{{ tick }}%</text>
          </g>
          <g v-if="showQty">
            <rect v-for="point in chartPoints" :key="point.op + '-qty'" :x="point.x - 14" :y="point.qtyY" width="28" :height="238 - point.qtyY" rx="4" class="qty-bar">
              <title>{{ point.op }} 產出 {{ formatQty(point.move) }}</title>
            </rect>
          </g>
          <polyline v-if="chartPoints.length > 1" :points="yieldPath" class="yield-line" />
          <polyline v-if="chartPoints.length > 1" :points="cumPath" class="cum-line" />
          <g v-for="point in chartPoints" :key="point.op">
            <circle :cx="point.x" :cy="point.yieldY" r="4.5" class="yield-point"><title>{{ point.op }} 良率</title></circle>
            <circle :cx="point.x" :cy="point.cumY" r="4.5" class="cum-point"><title>{{ point.op }} 累計良率</title></circle>
            <text :x="point.x" y="263" class="axis-label op-label" text-anchor="middle">{{ point.op }}</text>
          </g>
        </svg>
      </div>
      <button class="secondary-button" type="button" @click="showTrend = false">收合圖表</button>
    </section>

    <div v-if="lookupKind" class="modal-backdrop" @click.self="lookupKind = null">
      <section class="dialog-card lookup-dialog" role="dialog" aria-modal="true" :aria-label="lookupKind === 'ps' ? '選擇作業流程' : '選擇查詢條件'">
        <div class="dialog-heading"><div><span class="section-kicker">DEV LOOKUP</span><h2>{{ lookupKind === 'ps' ? '選擇作業流程' : lookupKind === 'customer' ? '選擇客戶（多選）' : '選擇產品（多選）' }}</h2></div><button type="button" class="close-icon" aria-label="關閉" @click="lookupKind = null">×</button></div>
        <div class="lookup-list">
          <label v-for="option in lookupOptions" :key="option.no" class="lookup-option">
            <input v-if="lookupKind === 'ps'" type="radio" name="yield-lookup" :checked="lookupDraft[0] === option.no" @change="lookupDraft = [option.no]">
            <input v-else v-model="lookupDraft" type="checkbox" :value="option.no">
            <span><strong>{{ option.no }}</strong><small>{{ option.name }}</small></span>
          </label>
        </div>
        <div class="dialog-actions"><button class="secondary-button" type="button" @click="lookupKind = null">取消</button><button class="primary-button" type="button" @click="applyLookup">套用</button></div>
      </section>
    </div>

    <div v-if="detail" class="modal-backdrop" @click.self="detail = null">
      <section class="dialog-card detail-dialog" role="dialog" aria-modal="true" aria-label="良率明細">
        <div class="dialog-heading"><div><span class="section-kicker">OPERATION DETAIL</span><h2>{{ detail.opNo }} {{ detail.opName }} · {{ detail.productNo === 'Total' ? '全產品' : detail.productNo }}</h2><p>選取欄位：{{ detailMetricText }}；共 {{ detailRows.length }} 筆合成明細</p></div><button type="button" class="close-icon" aria-label="關閉" @click="detail = null">×</button></div>
        <div class="table-scroll detail-table-scroll">
          <table class="detail-table">
            <thead><tr><th>客戶</th><th>產品</th><th>原始批號</th><th>生產批號</th><th>工單</th><th>總數</th><th>不良</th><th>良率</th><th>不良代碼／原因</th><th>開始時間</th><th>結束時間</th></tr></thead>
            <tbody>
              <tr v-for="item in detailRows" :key="item.logGroupSerial">
                <td>{{ item.customerNo }}</td><td>{{ item.productNo }}</td><td>{{ item.orgLotNo }}</td><td>{{ item.lotNo }}</td><td>{{ item.moNo }}</td>
                <td>{{ formatQty(item.goodQty + item.failQty) }}</td><td>{{ formatQty(item.failQty + item.failBinQty) }}</td>
                <td>{{ formatPercent(detailYield(item)) }}</td>
                <td>{{ item.reasons.map((reason) => reason.no + ' ' + reason.name).join('、') || '—' }}</td><td>{{ formatDate(item.startTime) }}</td><td>{{ formatDate(item.endTime) }}</td>
              </tr>
              <tr v-if="!detailRows.length"><td colspan="11" class="empty-cell">沒有符合的明細</td></tr>
            </tbody>
          </table>
        </div>
        <div class="detail-note">明細只使用目前查詢結果的合成批次。原始 Form 的 detail LotNo 參數名稱不一致，規格文件已記錄。</div>
        <div class="dialog-actions"><button class="primary-button" type="button" @click="detail = null">關閉</button></div>
      </section>
    </div>
  </main>
</template>

<style scoped>
.rt401-page { --ink: #172b4d; --muted: #60708a; --line: #dbe3ee; --teal: #087f8c; --teal-soft: #e7f5f5; color: var(--ink); padding: 26px clamp(16px, 3vw, 42px) 42px; background: #f4f7fb; min-height: 100%; }
.page-heading, .section-title, .report-toolbar, .dialog-heading { display: flex; align-items: center; justify-content: space-between; gap: 20px; }
.page-heading { margin: 0 auto 20px; max-width: 1580px; }
.eyebrow, .section-kicker { margin: 0 0 5px; color: var(--teal); font-size: 11px; font-weight: 850; letter-spacing: .14em; }
h1, h2, p { margin-top: 0; }
h1 { margin-bottom: 6px; font-size: clamp(23px, 2vw, 30px); letter-spacing: -.02em; }
h2 { margin: 2px 0 0; font-size: 18px; }
.subtitle, .source-note, .report-toolbar p { margin: 0; color: var(--muted); font-size: 13px; }
.filter-card, .report-card, .trend-card { max-width: 1580px; margin: 0 auto 18px; border: 1px solid var(--line); border-radius: 16px; background: #fff; box-shadow: 0 8px 24px #263a5b0a; }
.filter-card { padding: 20px 22px 16px; }
.section-title { margin-bottom: 17px; }
.filter-grid { display: grid; grid-template-columns: repeat(4, minmax(180px, 1fr)); gap: 14px 16px; }
.field { display: flex; flex-direction: column; gap: 7px; color: #354761; font-size: 12px; font-weight: 700; min-width: 0; }
.field > span:first-child, .field-label { min-height: 18px; }
.field input[type="text"], .field input[type="datetime-local"] { box-sizing: border-box; width: 100%; min-width: 0; height: 38px; padding: 0 10px; border: 1px solid #cbd6e4; border-radius: 8px; color: #172b4d; background: #fff; font: inherit; font-size: 13px; }
.field input:disabled { background: #f1f4f8; color: #8895a7; }
.input-with-button { display: flex; min-width: 0; gap: 6px; }
.input-with-button input { flex: 1; }
.lookup-button, .secondary-button, .quiet-button { min-height: 36px; padding: 0 12px; border: 1px solid #cbd6e4; border-radius: 8px; color: #31445f; background: #fff; cursor: pointer; font-weight: 700; }
.lookup-button:disabled { cursor: not-allowed; opacity: .48; }
.required { color: #c24135; }
.field-label label, .toggle-line { display: inline-flex; align-items: center; gap: 7px; }
input[type="checkbox"], input[type="radio"] { accent-color: var(--teal); }
.yield-setting { justify-content: flex-end; }
.toggle-line { min-height: 38px; color: #475a72; font-size: 12px; font-weight: 650; }
.filter-actions { display: flex; justify-content: space-between; align-items: center; gap: 16px; border-top: 1px solid #edf1f6; margin-top: 17px; padding-top: 14px; }
.filter-actions p { margin: 0; color: var(--muted); font-size: 12px; }
.filter-actions > div, .dialog-actions { display: flex; gap: 8px; }
.primary-button { min-height: 38px; padding: 0 17px; border: 1px solid var(--teal); border-radius: 8px; color: #fff; background: var(--teal); cursor: pointer; font-weight: 800; }
.secondary-button:hover, .quiet-button:hover, .lookup-button:hover { border-color: #8ca0b9; background: #f7f9fc; }
.error-banner { margin-top: 12px; border: 1px solid #f2c5bd; border-radius: 8px; padding: 9px 12px; color: #982f25; background: #fff4f1; font-size: 13px; }
.report-card, .trend-card { overflow: hidden; }
.report-toolbar { padding: 18px 21px; }
.report-toolbar p { margin: 5px 0 0; }
.query-badges { display: flex; flex-wrap: wrap; justify-content: flex-end; gap: 8px; min-width: 0; }
.query-badges span { padding: 6px 10px; border-radius: 999px; color: #136570; background: var(--teal-soft); font-size: 12px; font-weight: 800; overflow-wrap: anywhere; }
.table-scroll { overflow: auto; border-top: 1px solid var(--line); border-bottom: 1px solid var(--line); }
.yield-table, .detail-table { border-collapse: separate; border-spacing: 0; width: max-content; min-width: 100%; font-size: 12px; }
.yield-table th, .yield-table td, .detail-table th, .detail-table td { padding: 9px 10px; border-right: 1px solid #e8edf3; border-bottom: 1px solid #e8edf3; text-align: right; white-space: nowrap; }
.yield-table thead th, .detail-table thead th { color: #52647d; background: #f4f7fb; font-size: 11px; font-weight: 800; }
.yield-table thead tr:first-child th { position: sticky; top: 0; z-index: 2; background: #eef3f8; }
.yield-table thead tr:nth-child(2) th { position: sticky; top: 37px; z-index: 2; }
.yield-table th:first-child, .yield-table td:first-child { border-left: 0; }
.op-column { position: sticky; left: 0; z-index: 3 !important; min-width: 135px; text-align: left !important; }
.op-cell { position: sticky; left: 0; z-index: 1; min-width: 135px; text-align: left !important; background: #fff; }
.op-cell span { display: block; color: #213954; font-weight: 850; }
.op-cell small { display: block; margin-top: 3px; color: #74839a; font-size: 10px; font-weight: 500; }
.product-heading { min-width: 450px; text-align: left !important; color: #263e5b !important; }
.product-heading span { vertical-align: middle; }
.total-heading { background: #edf6f6 !important; }
.chart-link { float: right; border: 0; color: var(--teal); background: transparent; cursor: pointer; font-size: 11px; font-weight: 800; }
.metric-link, .detail-button { border: 0; padding: 2px 4px; color: #087f8c; background: transparent; cursor: pointer; font: inherit; font-weight: 750; }
.metric-link:hover:not(:disabled), .detail-button:hover:not(:disabled) { text-decoration: underline; color: #075d65; }
.metric-link:disabled, .detail-button:disabled { cursor: default; color: #455a73; }
.percent-cell { color: #19715f; }
.numeric-cell { color: #485b73; }
.detail-button { padding: 4px 8px; border: 1px solid #d6e5e8; border-radius: 6px; background: #f4fbfb; font-size: 11px; }
.total-row th, .total-row td { background: #f4f7fa; font-weight: 800; }
.total-row .op-cell { background: #f4f7fa; }
.report-footnote { display: flex; justify-content: space-between; gap: 12px; padding: 11px 20px; color: #697a91; font-size: 11px; }
.empty-state { display: flex; flex-direction: column; align-items: center; gap: 6px; padding: 34px 18px; color: #62738a; font-size: 13px; }
.empty-state strong { color: #314760; font-size: 15px; }
.trend-card { padding-bottom: 16px; }
.chart-toggle { margin-right: 4px; }
.chart-legend { display: flex; gap: 18px; padding: 2px 24px 12px; color: #65758c; font-size: 11px; }
.chart-legend span { display: inline-flex; align-items: center; gap: 6px; }
.legend-dot { width: 8px; height: 8px; border-radius: 50%; }
.legend-square { width: 9px; height: 9px; border-radius: 2px; }
.yield-dot, .yield-point { background: #087f8c; fill: #087f8c; }
.cum-dot, .cum-point { background: #8c6bd1; fill: #8c6bd1; }
.qty-dot, .qty-bar { background: #dbeef0; fill: #dbeef0; }
.chart-scroll { overflow: auto; padding: 0 14px; }
.trend-chart { display: block; width: 100%; min-width: 580px; height: 290px; overflow: visible; }
.grid-line { stroke: #e6ebf2; stroke-width: 1; }
.axis-label { fill: #7b899d; font-size: 10px; }
.op-label { font-size: 10px; }
.qty-bar { opacity: .75; }
.yield-line, .cum-line { fill: none; stroke-width: 2.5; stroke-linejoin: round; stroke-linecap: round; }
.yield-line { stroke: #087f8c; }
.cum-line { stroke: #8c6bd1; stroke-dasharray: 5 4; }
.yield-point { stroke: #fff; stroke-width: 2; }
.cum-point { stroke: #fff; stroke-width: 2; }
.trend-card > .secondary-button { margin: 0 21px; }
.modal-backdrop { position: fixed; inset: 0; z-index: 1000; display: grid; place-items: center; padding: 18px; background: #101d2f80; }
.dialog-card { width: min(100%, 560px); max-height: min(88vh, 820px); overflow: hidden; border: 1px solid #d8e1ec; border-radius: 16px; background: #fff; box-shadow: 0 24px 70px #09182d40; }
.lookup-dialog { padding: 20px; }
.dialog-heading { align-items: flex-start; padding: 20px 21px 15px; }
.lookup-dialog .dialog-heading { padding: 0 0 15px; }
.dialog-heading h2 { line-height: 1.35; }
.dialog-heading p { margin: 6px 0 0; color: #738198; font-size: 12px; }
.close-icon { flex: 0 0 auto; width: 30px; height: 30px; border: 0; border-radius: 7px; color: #65758b; background: #f1f4f8; cursor: pointer; font-size: 22px; line-height: 1; }
.lookup-list { display: grid; gap: 7px; max-height: 55vh; overflow: auto; }
.lookup-option { display: flex; align-items: center; gap: 10px; padding: 11px 12px; border: 1px solid #e2e8f0; border-radius: 9px; cursor: pointer; }
.lookup-option:hover { border-color: #9acbd0; background: #f5fbfb; }
.lookup-option span { display: flex; flex-direction: column; gap: 2px; }
.lookup-option strong { font-size: 13px; }
.lookup-option small { color: #77869b; font-size: 11px; }
.dialog-actions { justify-content: flex-end; margin-top: 16px; }
.detail-dialog { width: min(96vw, 1260px); }
.detail-table-scroll { max-height: 58vh; }
.detail-table { min-width: 1050px; font-size: 11px; }
.detail-table th, .detail-table td { text-align: left; }
.detail-table td:nth-child(6), .detail-table td:nth-child(7), .detail-table td:nth-child(8) { text-align: right; }
.empty-cell { padding: 28px !important; color: #718097; text-align: center !important; }
.detail-note { margin: 10px 21px 0; color: #78869a; font-size: 11px; }
.detail-dialog .dialog-actions { padding: 0 21px 18px; }
@media (max-width: 950px) {
  .filter-grid { grid-template-columns: repeat(2, minmax(180px, 1fr)); }
  .source-note { text-align: right; }
}
@media (max-width: 620px) {
  .rt401-page { padding: 18px 12px 28px; }
  .page-heading, .section-title, .filter-actions, .report-toolbar { align-items: flex-start; flex-direction: column; }
  .filter-grid { grid-template-columns: 1fr; }
  .filter-actions > div { width: 100%; }
  .filter-actions > div button { flex: 1; }
  .report-footnote { flex-direction: column; }
  .query-badges { align-self: flex-start; }
}
</style>
