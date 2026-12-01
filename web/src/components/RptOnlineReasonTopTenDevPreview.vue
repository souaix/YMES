<script setup lang="ts">
import { computed, reactive, ref } from 'vue'

type ReasonType = 0 | 1
type ChartType = 'pareto' | 'column' | 'pie' | 'combo'
type FilterKey = 'roNo' | 'moNo' | 'productNo' | 'customerNo' | 'baseLotNo' | 'lotNo' | 'opNo'
type LookupKey = FilterKey | 'ro'
type ReasonEvent = { errorNo: string; name: string; qty: number; reasonType: ReasonType }
type ReportLog = {
  logGroupSerial: string; roNo: string; itemNo: string; moNo: string; productNo: string; productVersion: string
  customerNo: string; baseLotNo: string; lotNo: string; opNo: string; startTime: Date; endTime: Date
  inputQty: number; events: ReasonEvent[]
}
type ReasonRow = { order: number; errorNo: string; errorName: string; qty: number; inputQty: number; rate: number; reasonType: ReasonType }
type Option = { value: string; label: string; description: string; secondary?: string }
type ChartPoint = ReasonRow & { x: number; barY: number; barHeight: number; cumulativeY: number; cumulativePercent: number; rateY: number; color: string }

const emit = defineEmits<{ close: [] }>()
const products = [
  { productNo: 'PRD-SIC-04', version: 'A', name: '4 吋碳化矽晶圓', customerNo: 'CUST-ACME' },
  { productNo: 'PRD-SIC-06', version: 'B', name: '6 吋碳化矽晶圓', customerNo: 'CUST-ACME' },
  { productNo: 'PRD-PROB-02', version: 'A', name: '探針基板', customerNo: 'CUST-NOVA' },
  { productNo: 'PRD-LED-08', version: 'C', name: 'LED 外延片', customerNo: 'CUST-ORBIT' },
]
const operations = [
  { opNo: 'OP110', name: '晶圓外觀檢查' }, { opNo: 'OP230', name: '雷射切割' },
  { opNo: 'OP420', name: '晶粒電性測試' }, { opNo: 'OP610', name: '封裝前檢驗' },
  { opNo: 'OP820', name: '最終品質檢查' },
]
const reasonNames = [
  '崩角', '刮傷', '污染', '尺寸超差', '電性不良', '裂紋', '缺料', '外觀異常', '短路', '焊接不良', '偏移', '其他製程異常',
  '破片', '色差', '毛邊', '孔洞', '接觸不良', '翹曲', '氣泡', '鍍層不均', '沾污', '印刷偏位', '封裝破損', '測試失敗',
]
const reasonTypes: Record<ReasonType, string> = { 0: 'Scrap', 1: 'Defect' }
const palette = ['#087f8c', '#e58a36', '#4b8f5a', '#8955a1', '#d0596b', '#3172b7', '#a38128', '#467b77', '#a75435', '#636e90']
const chartOptions: { key: ChartType; label: string }[] = [
  { key: 'pareto', label: 'Pareto' }, { key: 'column', label: '直條圖' },
  { key: 'pie', label: '圓餅圖' }, { key: 'combo', label: '數量＋比率' },
]
const now = new Date()
const pad = (value: number) => String(value).padStart(2, '0')
const dateInput = (value: Date) => `${value.getFullYear()}-${pad(value.getMonth() + 1)}-${pad(value.getDate())}T${pad(value.getHours())}:${pad(value.getMinutes())}:${pad(value.getSeconds())}`
const startDefault = new Date(now.getFullYear(), now.getMonth() - 2, now.getDate(), 0, 0, 0)
if (startDefault.getMonth() !== (now.getMonth() - 2 + 12) % 12) startDefault.setDate(0)
const endDefault = new Date(now.getFullYear(), now.getMonth(), now.getDate(), 23, 59, 0)

const fixtureLogs: ReportLog[] = Array.from({ length: 84 }, (_, index) => {
  const product = products[index % products.length]
  const dayOffset = (index * 5 + Math.floor(index / 7) * 3) % 125
  const startTime = new Date(now.getFullYear(), now.getMonth(), now.getDate() - dayOffset, 7 + index % 10, (index * 13) % 60)
  const endTime = new Date(startTime.getTime() + (45 + (index % 7) * 35) * 60_000)
  const reasonType: ReasonType = index % 2 === 0 ? 0 : 1
  const reasonIndex = Math.floor(index / 2) % 12 + (reasonType ? 12 : 0)
  const qty = 1 + (index * 7) % 19
  const events: ReasonEvent[] = [{ errorNo: `E${String(reasonIndex + 1).padStart(3, '0')}`, name: reasonNames[reasonIndex], qty, reasonType }]
  if (index % 9 === 0) events.push({ errorNo: events[0].errorNo, name: events[0].name, qty: 1 + index % 5, reasonType })
  if (index % 13 === 0) {
    const extraIndex = (reasonIndex + 4) % 12 + (reasonType ? 12 : 0)
    events.push({ errorNo: `E${String(extraIndex + 1).padStart(3, '0')}`, name: reasonNames[extraIndex], qty: 2 + index % 6, reasonType })
  }
  return {
    logGroupSerial: `LG-${String(920000 + index).padStart(7, '0')}`,
    roNo: `RO-${String(820000 + (index % 31)).padStart(6, '0')}`, itemNo: String(10 + index % 4),
    moNo: `MO-${String(610000 + (index % 42)).padStart(6, '0')}`,
    productNo: product.productNo, productVersion: product.version, customerNo: product.customerNo,
    baseLotNo: `BL-${String(730000 + index).padStart(6, '0')}`, lotNo: `L-${String(840000 + index).padStart(6, '0')}`,
    opNo: index % 14 === 0 ? 'LOTCREATE' : operations[index % operations.length].opNo,
    startTime, endTime, inputQty: 120 + (index * 37) % 880, events,
  }
})

const criteria = reactive({ roNo: '', itemNo: '', moNo: '', productNo: '', productVersion: '', customerNo: '', baseLotNo: '', lotNo: '', opNo: '' })
const enabled = reactive<Record<FilterKey, boolean>>({ roNo: false, moNo: false, productNo: false, customerNo: false, baseLotNo: false, lotNo: false, opNo: false })
const dateMode = ref<'start' | 'end'>('start')
const fromEnabled = ref(true)
const toEnabled = ref(true)
const startFrom = ref(dateInput(startDefault))
const startTo = ref(dateInput(endDefault))
const endFrom = ref(dateInput(startDefault))
const endTo = ref(dateInput(endDefault))
const reasonType = ref<ReasonType>(0)
const queriedReasonType = ref<ReasonType>(0)
const chartType = ref<ChartType>('pareto')
const queryError = ref('')
const queriedAt = ref<Date | null>(null)
const queriedDate = ref<{ label: string; from: string | null; to: string | null } | null>(null)
const queryCount = ref(0)
const lookupKey = ref<LookupKey | null>(null)
const lookupSearch = ref('')
const rows = ref<ReasonRow[]>([])
const inputTotal = ref(0)

const filterLabels: Record<FilterKey, string> = {
  roNo: 'RO No / Item No', moNo: 'MO No', productNo: 'Product No / Version', customerNo: 'Customer No',
  baseLotNo: 'Base Lot No', lotNo: 'Lot No', opNo: 'OP No',
}
const optionLists: Record<LookupKey, Option[]> = {
  ro: [...new Map(fixtureLogs.map((item) => [`${item.roNo}/${item.itemNo}`, { value: item.roNo, label: `${item.roNo} / ${item.itemNo}`, description: 'Release Order / Item' }])).values()],
  roNo: [],
  moNo: [...new Map(fixtureLogs.map((item) => [item.moNo, { value: item.moNo, label: item.moNo, description: '製令' }])).values()],
  productNo: products.map((item) => ({ value: item.productNo, label: `${item.productNo} / ${item.version}`, description: item.name, secondary: item.version })),
  customerNo: [...new Set(products.map((item) => item.customerNo))].map((value) => ({ value, label: value, description: '客戶' })),
  baseLotNo: [...new Map(fixtureLogs.map((item) => [item.baseLotNo, { value: item.baseLotNo, label: item.baseLotNo, description: item.productNo }])).values()],
  lotNo: [...new Map(fixtureLogs.map((item) => [item.lotNo, { value: item.lotNo, label: item.lotNo, description: item.baseLotNo }])).values()],
  opNo: operations.map((item) => ({ value: item.opNo, label: item.opNo, description: item.name })),
}
const lookupTitle = computed(() => lookupKey.value === 'ro' ? '選擇 RO / Item' : lookupKey.value ? `選擇 ${filterLabels[lookupKey.value]}` : '')
const lookupOptions = computed(() => {
  if (!lookupKey.value) return []
  const keyword = lookupSearch.value.trim().toLowerCase()
  return optionLists[lookupKey.value].filter((item) => !keyword || `${item.label} ${item.description}`.toLowerCase().includes(keyword)).slice(0, 40)
})
const currentRows = computed(() => rows.value.filter((row) => row.reasonType === queriedReasonType.value))
const currentTotalQty = computed(() => currentRows.value.reduce((sum, row) => sum + row.qty, 0))
const averageRate = computed(() => inputTotal.value ? currentTotalQty.value / inputTotal.value : 0)
const chartRateMaximum = computed(() => Math.max(0.0001, ...currentRows.value.map((row) => row.rate)) * 1.1)
const paletteFor = (index: number) => palette[index % palette.length]
const pieGradient = computed(() => {
  const total = currentTotalQty.value
  if (!total) return 'conic-gradient(#dce4ea 0deg 360deg)'
  let edge = 0
  const chunks = currentRows.value.map((row, index) => {
    const next = edge + row.qty / total * 360
    const chunk = `${paletteFor(index)} ${edge.toFixed(2)}deg ${next.toFixed(2)}deg`
    edge = next
    return chunk
  })
  return `conic-gradient(${chunks.join(', ')})`
})
const chartPoints = computed<ChartPoint[]>(() => {
  const data = currentRows.value
  const total = data.reduce((sum, row) => sum + row.qty, 0)
  const maxQty = Math.max(1, ...data.map((row) => row.qty))
  const maxRate = chartRateMaximum.value
  let running = 0
  return data.map((row, index) => {
    const x = 70 + (index + 0.5) * 750 / Math.max(1, data.length)
    const barHeight = row.qty / maxQty * 205
    running += row.qty
    const cumulativePercent = total ? running / total * 100 : 0
    return { ...row, x, barY: 260 - barHeight, barHeight, cumulativeY: 260 - cumulativePercent / 100 * 205, cumulativePercent, rateY: 260 - row.rate / maxRate * 205, color: paletteFor(index) }
  })
})
const paretoPath = computed(() => chartPoints.value.map((point, index) => `${index ? 'L' : 'M'} ${point.x} ${point.cumulativeY}`).join(' '))
const ratePath = computed(() => chartPoints.value.map((point, index) => `${index ? 'L' : 'M'} ${point.x} ${point.rateY}`).join(' '))
const cumulativePercent = computed(() => currentTotalQty.value ? 100 : 0)
const activeDateFrom = computed(() => dateMode.value === 'start' ? startFrom.value : endFrom.value)
const activeDateTo = computed(() => dateMode.value === 'start' ? startTo.value : endTo.value)
const visibleDateLabel = computed(() => dateMode.value === 'start' ? 'Start Time' : 'End Time')
const queryLabel = computed(() => queriedAt.value ? queriedAt.value.toLocaleString('zh-TW', { hour12: false }) : '尚未查詢')

function openLookup(key: LookupKey) { lookupKey.value = key; lookupSearch.value = '' }
function chooseLookup(option: Option) {
  const key = lookupKey.value
  if (!key) return
  if (key === 'ro') {
    const [roNo, itemNo] = option.label.split(' / ')
    criteria.roNo = roNo; criteria.itemNo = itemNo; enabled.roNo = true
  } else if (key === 'productNo') {
    criteria.productNo = option.value; criteria.productVersion = option.secondary ?? ''; enabled.productNo = true
  } else {
    criteria[key] = option.value
    enabled[key] = true
  }
  lookupKey.value = null
}
function setInput(key: FilterKey, value: string) {
  criteria[key] = value
  if (value.trim()) enabled[key] = true
  else {
    enabled[key] = false
    if (key === 'roNo') criteria.itemNo = ''
    if (key === 'productNo') criteria.productVersion = ''
  }
}
function setInputFromEvent(key: FilterKey, event: Event) {
  setInput(key, (event.target as HTMLInputElement).value)
}
function normalizeFilter(key: FilterKey) {
  const value = criteria[key].toUpperCase()
  criteria[key] = key === 'baseLotNo' || key === 'lotNo' ? value.trim() : value
}
function setFilterEnabled(key: FilterKey, event: Event) {
  const checked = (event.target as HTMLInputElement).checked
  enabled[key] = checked
  if (checked) return
  if (key === 'roNo') { criteria.roNo = ''; criteria.itemNo = ''; return }
  if (key === 'productNo') { criteria.productNo = ''; criteria.productVersion = ''; return }
  criteria[key] = ''
}
function setDateMode(mode: 'start' | 'end') {
  dateMode.value = mode
  fromEnabled.value = true
  toEnabled.value = true
}
function formatQty(value: number) { return new Intl.NumberFormat('zh-TW').format(value) }
function formatRate(value: number) { return `${(value * 100).toFixed(2)}%` }
function shorten(value: string) { return value === '-999' ? 'Others' : value }
function filterFixture() {
  const exact: FilterKey[] = ['roNo', 'moNo', 'productNo', 'customerNo', 'baseLotNo', 'lotNo', 'opNo']
  return fixtureLogs.filter((item) => {
    if (enabled.roNo && criteria.roNo.trim() && item.roNo !== criteria.roNo.trim()) return false
    if (enabled.roNo && criteria.roNo.trim() && item.itemNo !== criteria.itemNo.trim()) return false
    for (const key of exact) {
      if (key === 'roNo' || !enabled[key] || !criteria[key].trim()) continue
      if (key === 'opNo' && item.opNo !== criteria.opNo.trim()) return false
      if (key !== 'opNo' && item[key] !== criteria[key].trim()) return false
    }
    if (enabled.productNo && criteria.productNo.trim() && criteria.productVersion.trim() && item.productVersion !== criteria.productVersion.trim()) return false
    const from = fromEnabled.value && activeDateFrom.value ? new Date(activeDateFrom.value) : null
    const to = toEnabled.value && activeDateTo.value ? new Date(activeDateTo.value) : null
    const date = dateMode.value === 'start' ? item.startTime : item.endTime
    if (from && date < from) return false
    if (to) { const end = new Date(to); if (date > end) return false }
    return true
  })
}
function runQuery() {
  queryError.value = ''
  if (enabled.roNo && Boolean(criteria.roNo.trim()) !== Boolean(criteria.itemNo.trim())) {
    queryError.value = 'RO No 與 Item No 必須一起輸入。'
    return
  }
  if (enabled.roNo && criteria.itemNo.trim() && !/^\d+$/.test(criteria.itemNo.trim())) {
    queryError.value = 'Item No 必須是數字。'
    return
  }
  if (enabled.productNo && Boolean(criteria.productNo.trim()) !== Boolean(criteria.productVersion.trim())) {
    queryError.value = 'Product No 與 Version 必須一起輸入。'
    return
  }
  if (fromEnabled.value && toEnabled.value && activeDateFrom.value && activeDateTo.value && new Date(activeDateFrom.value) > new Date(activeDateTo.value)) {
    queryError.value = `${visibleDateLabel.value} 起始時間不可晚於結束時間。`
    return
  }
  const matched = filterFixture()
  inputTotal.value = matched.filter((item) => item.opNo !== 'LOTCREATE').reduce((sum, item) => sum + item.inputQty, 0)
  const totals = new Map<string, { errorNo: string; errorName: string; qty: number; reasonType: ReasonType }>()
  matched.forEach((log) => log.events.forEach((event) => {
    const key = `${event.reasonType}:${event.errorNo}`
    const current = totals.get(key) ?? { errorNo: event.errorNo, errorName: event.name, qty: 0, reasonType: event.reasonType }
    current.qty += event.qty
    totals.set(key, current)
  }))
  const output: ReasonRow[] = []
  ;([0, 1] as ReasonType[]).forEach((type) => {
    const ranked = [...totals.values()].filter((item) => item.reasonType === type).sort((a, b) => b.qty - a.qty || a.errorNo.localeCompare(b.errorNo))
    ranked.slice(0, 9).forEach((item, index) => output.push({ order: index + 1, errorNo: item.errorNo, errorName: item.errorName, qty: item.qty, inputQty: inputTotal.value, rate: inputTotal.value ? item.qty / inputTotal.value : 0, reasonType: type }))
    const otherQty = ranked.slice(9).reduce((sum, item) => sum + item.qty, 0)
    if (otherQty > 0) output.push({ order: 10, errorNo: '-999', errorName: 'Others', qty: otherQty, inputQty: inputTotal.value, rate: inputTotal.value ? otherQty / inputTotal.value : 0, reasonType: type })
  })
  rows.value = output
  queriedReasonType.value = reasonType.value
  queriedDate.value = { label: visibleDateLabel.value, from: fromEnabled.value ? activeDateFrom.value : null, to: toEnabled.value ? activeDateTo.value : null }
  queriedAt.value = new Date()
  queryCount.value += 1
}
function resetFilters() {
  Object.assign(criteria, { roNo: '', itemNo: '', moNo: '', productNo: '', productVersion: '', customerNo: '', baseLotNo: '', lotNo: '', opNo: '' })
  Object.keys(enabled).forEach((key) => { enabled[key as FilterKey] = false })
  setDateMode('start')
  startFrom.value = dateInput(startDefault); startTo.value = dateInput(endDefault)
  endFrom.value = dateInput(startDefault); endTo.value = dateInput(endDefault)
  reasonType.value = 0; queriedReasonType.value = 0; chartType.value = 'pareto'; rows.value = []; inputTotal.value = 0; queriedAt.value = null; queriedDate.value = null; queryError.value = ''
}
</script>

<template>
  <main class="rt705-page">
    <header class="page-head">
      <div><p class="eyebrow">RPT / RT705 · DEV SYNTHETIC DATA</p><h1>十大不良原因查詢</h1><p class="subhead">ONLINE REASON TOP TEN · Scrap 與 Defect 分類統計</p></div>
      <button class="ghost-button" type="button" @click="emit('close')">返回報表選單</button>
    </header>

    <section class="filter-card">
      <div class="section-heading"><div><h2>查詢條件</h2><p>輸入條件為精確比對；來源報表設定可能再限制資料欄位。</p></div><span class="synthetic-tag">合成資料 · 不連正式 API</span></div>
      <div class="filter-grid">
        <div class="filter-field"><label><input :checked="enabled.roNo" type="checkbox" @change="setFilterEnabled('roNo', $event)"> RO No / Item No</label><div class="field-pair"><input :value="criteria.roNo" placeholder="RO No" @input="setInputFromEvent('roNo', $event)" @blur="normalizeFilter('roNo')"><input v-model="criteria.itemNo" placeholder="Item No" @input="enabled.roNo = true" @blur="criteria.itemNo = criteria.itemNo.toUpperCase()"><button type="button" aria-label="選擇 RO" @click="openLookup('ro')">⋯</button></div></div>
        <div class="filter-field"><label><input :checked="enabled.moNo" type="checkbox" @change="setFilterEnabled('moNo', $event)"> MO No</label><div class="field-pair"><input :value="criteria.moNo" placeholder="輸入製令" @input="setInputFromEvent('moNo', $event)" @blur="normalizeFilter('moNo')"><button type="button" aria-label="選擇 MO" @click="openLookup('moNo')">⋯</button></div></div>
        <div class="filter-field"><label><input :checked="enabled.productNo" type="checkbox" @change="setFilterEnabled('productNo', $event)"> Product No / Version</label><div class="field-pair"><input :value="criteria.productNo" placeholder="Product No" @input="setInputFromEvent('productNo', $event)" @blur="normalizeFilter('productNo')"><input v-model="criteria.productVersion" placeholder="Version" @input="enabled.productNo = Boolean(criteria.productNo.trim() || criteria.productVersion.trim())" @blur="criteria.productVersion = criteria.productVersion.toUpperCase()"><button type="button" aria-label="選擇產品" @click="openLookup('productNo')">⋯</button></div></div>
        <div class="filter-field"><label><input :checked="enabled.customerNo" type="checkbox" @change="setFilterEnabled('customerNo', $event)"> Customer No</label><div class="field-pair"><input :value="criteria.customerNo" placeholder="輸入客戶代碼" @input="setInputFromEvent('customerNo', $event)" @blur="normalizeFilter('customerNo')"><button type="button" aria-label="選擇客戶" @click="openLookup('customerNo')">⋯</button></div></div>
        <div class="filter-field"><label><input :checked="enabled.baseLotNo" type="checkbox" @change="setFilterEnabled('baseLotNo', $event)"> Base Lot No</label><div class="field-pair"><input :value="criteria.baseLotNo" placeholder="輸入母批號" @input="setInputFromEvent('baseLotNo', $event)" @blur="normalizeFilter('baseLotNo')"><button type="button" aria-label="選擇母批" @click="openLookup('baseLotNo')">⋯</button></div></div>
        <div class="filter-field"><label><input :checked="enabled.lotNo" type="checkbox" @change="setFilterEnabled('lotNo', $event)"> Lot No</label><div class="field-pair"><input :value="criteria.lotNo" placeholder="輸入批號" @input="setInputFromEvent('lotNo', $event)" @blur="normalizeFilter('lotNo')"><button type="button" aria-label="選擇批號" @click="openLookup('lotNo')">⋯</button></div></div>
        <div class="filter-field"><label><input :checked="enabled.opNo" type="checkbox" @change="setFilterEnabled('opNo', $event)"> OP No</label><div class="field-pair"><input :value="criteria.opNo" placeholder="輸入作業站" @input="setInputFromEvent('opNo', $event)" @blur="normalizeFilter('opNo')"><button type="button" aria-label="選擇作業站" @click="openLookup('opNo')">⋯</button></div></div>
        <fieldset class="date-field"><legend>日期欄位</legend><div class="date-mode"><label><input type="radio" value="start" :checked="dateMode === 'start'" @change="setDateMode('start')"> Start Time</label><label><input type="radio" value="end" :checked="dateMode === 'end'" @change="setDateMode('end')"> End Time</label></div><div class="date-range"><label class="date-check"><input v-model="fromEnabled" type="checkbox"> From</label><input v-if="dateMode === 'start'" v-model="startFrom" type="datetime-local" step="1"><input v-else v-model="endFrom" type="datetime-local" step="1"><label class="date-check"><input v-model="toEnabled" type="checkbox"> To</label><input v-if="dateMode === 'start'" v-model="startTo" type="datetime-local" step="1"><input v-else v-model="endTo" type="datetime-local" step="1"></div></fieldset>
      </div>
      <div class="filter-actions"><div class="type-select"><span>Reason Type</span><label><input v-model="reasonType" type="radio" :value="0"> Scrap</label><label><input v-model="reasonType" type="radio" :value="1"> Defect</label></div><div class="action-buttons"><button class="secondary-button" type="button" @click="resetFilters">清除條件</button><button class="primary-button" type="button" @click="runQuery">查詢十大原因</button></div></div>
      <p v-if="queryError" class="query-error" role="alert">{{ queryError }}</p>
    </section>

    <section class="result-section">
      <div class="result-heading"><div><p class="eyebrow">QUERY RESULT</p><h2>{{ reasonTypes[queriedReasonType] }} 不良原因排行</h2><p class="muted">{{ queriedDate ? queriedDate.label : '尚未查詢' }}：{{ queriedDate?.from?.replace('T', ' ') || '不限' }} 至 {{ queriedDate?.to?.replace('T', ' ') || '不限' }}</p></div><div class="result-stats"><div><span>投入總數</span><strong>{{ formatQty(inputTotal) }}</strong></div><div><span>原因數量</span><strong>{{ formatQty(currentTotalQty) }}</strong></div><div><span>不良率合計</span><strong>{{ formatRate(averageRate) }}</strong></div></div></div>
      <div v-if="!queriedAt" class="empty-state"><span class="empty-icon">⌕</span><strong>設定條件後查詢</strong><span>起始畫面依原視窗使用 Scrap 與 Start Time，可切換圖型檢視結果。</span></div>
      <template v-else>
        <div class="result-toolbar"><div class="chart-switch" role="tablist" aria-label="圖表類型"><button v-for="chart in chartOptions" :key="chart.key" type="button" :class="{ active: chartType === chart.key }" @click="chartType = chart.key">{{ chart.label }}</button></div><span class="queried-at">第 {{ queryCount }} 次查詢 · {{ queryLabel }}</span></div>
        <div class="visual-card">
          <div v-if="currentRows.length === 0" class="no-data">沒有符合條件的 {{ reasonTypes[queriedReasonType] }} 原因資料。</div>
          <template v-else-if="chartType === 'pie'"><div class="pie-layout"><div class="pie" :style="{ background: pieGradient }"><span>{{ formatQty(currentTotalQty) }}<small>不良數量</small></span></div><ul class="legend-list"><li v-for="(row, index) in currentRows" :key="row.errorNo"><i :style="{ background: paletteFor(index) }"></i><span>{{ shorten(row.errorNo) }} · {{ row.errorName }}</span><b>{{ formatQty(row.qty) }} <small>{{ formatRate(currentTotalQty ? row.qty / currentTotalQty : 0) }}</small></b></li></ul></div></template>
          <template v-else><div class="chart-legend"><span><i class="qty-dot"></i>不良數量</span><span v-if="chartType === 'pareto'"><i class="pareto-dot"></i>累積百分比 · {{ cumulativePercent }}%</span><span v-if="chartType === 'combo'"><i class="rate-dot"></i>不良率</span><small>目前顯示 {{ currentRows.length }} 項</small></div><div class="chart-scroll"><svg class="rank-chart" viewBox="0 0 900 340" role="img" :aria-label="`${reasonTypes[queriedReasonType]} 不良原因 ${chartType} 圖`"><line v-for="step in [0, 1, 2, 3, 4]" :key="step" x1="65" :y1="260 - step * 51.25" x2="835" :y2="260 - step * 51.25" class="grid-line"/><text v-for="step in [0, 1, 2, 3, 4]" :key="`qty-${step}`" x="55" :y="264 - step * 51.25" text-anchor="end" class="axis-text">{{ Math.round(Math.max(1, ...currentRows.map((row) => row.qty)) * step / 4) }}</text><line x1="65" y1="260" x2="835" y2="260" class="axis-line"/><g v-for="point in chartPoints" :key="`${point.reasonType}:${point.errorNo}`"><rect :x="point.x - Math.min(26, 320 / Math.max(1, chartPoints.length))" :y="point.barY" :width="Math.min(52, 640 / Math.max(1, chartPoints.length))" :height="Math.max(point.barHeight, 1)" rx="4" :fill="point.color" class="chart-bar"><title>{{ point.errorNo }} {{ point.errorName }}：{{ formatQty(point.qty) }}</title></rect><text :x="point.x" :y="Math.max(18, point.barY - 7)" text-anchor="middle" class="value-text">{{ formatQty(point.qty) }}</text><text :x="point.x" y="284" text-anchor="middle" class="axis-text">{{ shorten(point.errorNo) }}</text><circle v-if="chartType === 'pareto'" :cx="point.x" :cy="point.cumulativeY" r="3.5" class="pareto-point"/><text v-if="chartType === 'pareto'" :x="point.x" :y="point.cumulativeY - 8" text-anchor="middle" style="fill:#bc7227;font-size:9px;font-weight:700">{{ point.cumulativePercent.toFixed(0) }}%</text><circle v-if="chartType === 'combo'" :cx="point.x" :cy="point.rateY" r="3.5" class="rate-point"/></g><path v-if="chartType === 'pareto'" :d="paretoPath" class="pareto-line"/><path v-if="chartType === 'combo'" :d="ratePath" class="rate-line"/><text v-if="chartType === 'pareto'" x="840" y="55" class="axis-text">100%</text><text v-if="chartType === 'combo'" x="840" y="55" class="axis-text">{{ formatRate(chartRateMaximum) }}</text><text v-if="chartType !== 'column'" x="840" y="260" class="axis-text">0%</text><text x="450" y="326" text-anchor="middle" class="axis-caption">不良原因編號</text></svg></div></template>
        </div>
        <div class="table-card"><div class="table-heading"><h3>原因明細</h3><span>來源排序：不良數量由高至低 · Top 9 + Others</span></div><div class="table-scroll"><table><thead><tr><th>排名</th><th>Reason No</th><th>Reason Name</th><th>不良數量</th><th>投入數量</th><th>不良率</th></tr></thead><tbody><tr v-for="row in currentRows" :key="`${row.reasonType}:${row.errorNo}`"><td>{{ String(row.order).padStart(2, '0') }}</td><td><span class="reason-code">{{ row.errorNo === '-999' ? 'OTHERS' : row.errorNo }}</span></td><td>{{ row.errorName }}</td><td class="numeric">{{ formatQty(row.qty) }}</td><td class="numeric">{{ formatQty(row.inputQty) }}</td><td class="numeric"><strong>{{ formatRate(row.rate) }}</strong></td></tr><tr v-if="!currentRows.length"><td colspan="6" class="no-data-cell">沒有結果</td></tr></tbody></table></div></div>
        <p class="result-note">資料來源預覽為合成事件。投入量排除 OPNo = LOTCREATE；Reason Type 0 為 Scrap，1 為 Defect。查詢時間：{{ queryLabel }}</p>
      </template>
    </section>

    <div v-if="lookupKey" class="modal-backdrop" @click.self="lookupKey = null"><section class="lookup-modal" role="dialog" aria-modal="true" :aria-label="lookupTitle"><header><div><p class="eyebrow">SYNTHETIC LOOKUP</p><h2>{{ lookupTitle }}</h2></div><button class="modal-close" type="button" aria-label="關閉" @click="lookupKey = null">×</button></header><input v-model="lookupSearch" class="lookup-search" autofocus placeholder="搜尋代碼或說明"><div class="lookup-list"><button v-for="option in lookupOptions" :key="`${option.value}:${option.label}`" type="button" @click="chooseLookup(option)"><span><strong>{{ option.label }}</strong><small>{{ option.description }}</small></span><b>選取</b></button><p v-if="!lookupOptions.length" class="lookup-empty">沒有符合項目</p></div><footer>候選項目僅供 DEV 操作展示，不代表正式主檔。</footer></section></div>
  </main>
</template>

<style scoped>
.rt705-page{--ink:#173042;--muted:#718096;--line:#dce5eb;--accent:#087f8c;--soft:#f2f7f8;max-width:1420px;margin:0 auto;padding:22px 24px 48px;color:var(--ink);font:14px/1.45 "Segoe UI", "Noto Sans TC", sans-serif}.page-head,.section-heading,.result-heading,.result-toolbar,.table-heading{display:flex;justify-content:space-between;align-items:center;gap:18px}.page-head{margin:0 0 18px}.eyebrow{margin:0;color:#087f8c;font-size:11px;font-weight:800;letter-spacing:.13em}.page-head h1{margin:4px 0;font-size:27px;letter-spacing:.02em}.subhead,.muted{margin:0;color:var(--muted);font-size:13px}.ghost-button,.secondary-button,.primary-button{border-radius:8px;padding:9px 15px;font:inherit;font-weight:700;cursor:pointer}.ghost-button,.secondary-button{border:1px solid var(--line);background:#fff;color:#395365}.primary-button{border:1px solid #087f8c;background:#087f8c;color:#fff;box-shadow:0 5px 12px #087f8c2c}.filter-card,.visual-card,.table-card{border:1px solid var(--line);border-radius:13px;background:#fff;box-shadow:0 4px 20px #1d40520a}.filter-card{padding:18px 20px 16px}.section-heading{align-items:flex-start;margin-bottom:14px}.section-heading h2,.result-heading h2{margin:0 0 3px;font-size:17px}.section-heading p{margin:0;color:var(--muted);font-size:12px}.synthetic-tag{border:1px solid #c8e5df;border-radius:999px;background:#eff9f6;padding:5px 10px;color:#347867;font-size:11px;font-weight:700}.filter-grid{display:grid;grid-template-columns:repeat(4,minmax(180px,1fr));gap:13px 16px}.filter-field label{display:flex;align-items:center;gap:6px;margin-bottom:5px;color:#475e6c;font-size:12px;font-weight:700}.filter-field input[type=checkbox],.date-check input,.date-mode input,.type-select input{accent-color:#087f8c}.field-pair{display:flex;gap:5px}.field-pair input,.date-range input[type=datetime-local],.lookup-search{min-width:0;width:100%;height:36px;border:1px solid #d7e1e7;border-radius:7px;padding:0 9px;color:#173042;background:#fff;font:inherit;font-size:12px}.field-pair input:focus,.date-range input:focus,.lookup-search:focus{outline:2px solid #b7e5e2;border-color:#63b9b3}.field-pair button{flex:0 0 33px;border:1px solid #cbd9df;border-radius:7px;background:#f7fafb;color:#087f8c;font-weight:800;font-size:18px;line-height:1;cursor:pointer}.field-pair input:nth-of-type(2){max-width:88px}.date-field{grid-column:span 3;margin:0;border:1px solid #e2e9ed;border-radius:9px;padding:6px 10px 10px}.date-field legend{padding:0 5px;color:#475e6c;font-size:12px;font-weight:800}.date-mode{display:flex;gap:16px;margin:0 0 7px}.date-mode label,.type-select label{display:flex;align-items:center;gap:6px;font-size:12px;font-weight:700;color:#405766}.date-range{display:grid;grid-template-columns:auto minmax(190px,1fr) auto minmax(190px,1fr);align-items:center;gap:7px}.date-check{display:flex;align-items:center;gap:5px;color:#5c7180;font-size:12px}.filter-actions{display:flex;align-items:center;justify-content:space-between;margin-top:14px;padding-top:12px;border-top:1px solid #eef2f4}.type-select{display:flex;align-items:center;gap:15px}.type-select>span{color:#596f7d;font-size:12px;font-weight:800}.action-buttons{display:flex;gap:8px}.query-error{margin:10px 0 0;border-left:3px solid #d45757;border-radius:5px;background:#fff2f0;padding:9px 12px;color:#a63838}.result-section{margin-top:22px}.result-heading{align-items:flex-end;margin-bottom:12px}.result-heading .eyebrow{margin-bottom:3px}.result-stats{display:flex;gap:9px}.result-stats div{min-width:105px;border:1px solid var(--line);border-radius:9px;background:#fff;padding:8px 11px}.result-stats span,.result-stats strong{display:block}.result-stats span{color:var(--muted);font-size:10px}.result-stats strong{margin-top:2px;font-size:17px}.empty-state{display:flex;min-height:210px;flex-direction:column;align-items:center;justify-content:center;gap:7px;border:1px dashed #c9d8de;border-radius:12px;background:#f8fbfc;color:#557080;text-align:center}.empty-state strong{color:#284758;font-size:15px}.empty-state span:last-child{font-size:12px}.empty-icon{font-size:32px;color:#3e9da0}.result-toolbar{margin:0 0 9px}.chart-switch{display:flex;border:1px solid var(--line);border-radius:9px;background:#fff;padding:3px}.chart-switch button{border:0;border-radius:6px;background:transparent;padding:7px 12px;color:#607784;font:inherit;font-size:12px;font-weight:700;cursor:pointer}.chart-switch button.active{background:#e7f4f3;color:#087f8c}.queried-at{color:var(--muted);font-size:11px}.visual-card{min-height:310px;padding:14px 18px 4px}.chart-legend{display:flex;align-items:center;gap:17px;padding:2px 5px 0;color:#58717d;font-size:11px}.chart-legend span{display:flex;align-items:center;gap:6px}.chart-legend small{margin-left:auto;color:#8595a0}.chart-legend i{display:inline-block;width:9px;height:9px;border-radius:50%}.qty-dot{background:#087f8c}.pareto-dot{background:#dc8b35}.rate-dot{background:#d65a60}.chart-scroll{overflow-x:auto}.rank-chart{display:block;width:100%;min-width:650px;height:300px}.grid-line{stroke:#e9eff2;stroke-width:1}.axis-line{stroke:#9aabb5;stroke-width:1}.axis-text{fill:#718592;font-size:10px}.axis-caption{fill:#637a87;font-size:11px}.value-text{fill:#365464;font-size:10px;font-weight:700}.pareto-line{fill:none;stroke:#dc8b35;stroke-width:2.5}.pareto-point{fill:#dc8b35;stroke:#fff;stroke-width:1.5}.rate-line{fill:none;stroke:#d65a60;stroke-width:2.5}.rate-point{fill:#d65a60;stroke:#fff;stroke-width:1.5}.pie-layout{display:flex;min-height:290px;align-items:center;justify-content:center;gap:44px;padding:12px}.pie{display:grid;width:220px;height:220px;flex:0 0 220px;place-items:center;border-radius:50%;box-shadow:inset 0 0 0 1px #ffffffaa,0 6px 20px #2141531a}.pie span{display:flex;width:104px;height:104px;flex-direction:column;align-items:center;justify-content:center;border:1px solid #e4ecef;border-radius:50%;background:#fff;font-size:17px;font-weight:800}.pie small{color:var(--muted);font-size:10px;font-weight:500}.legend-list{display:grid;width:min(520px,58%);max-height:250px;grid-template-columns:1fr 1fr;gap:6px 15px;overflow:auto;margin:0;padding:0;list-style:none}.legend-list li{display:flex;min-width:0;align-items:center;gap:7px;color:#405b69;font-size:11px}.legend-list i{width:8px;height:8px;flex:0 0 8px;border-radius:50%}.legend-list span{overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.legend-list b{margin-left:auto;white-space:nowrap;color:#263f4e}.legend-list small{color:var(--muted);font-weight:500}.no-data{display:grid;min-height:280px;place-items:center;color:#788a94}.table-card{margin-top:12px;overflow:hidden}.table-heading{padding:12px 16px;border-bottom:1px solid #e8eef1}.table-heading h3{margin:0;font-size:14px}.table-heading span{color:var(--muted);font-size:11px}.table-scroll{overflow:auto}table{width:100%;border-collapse:collapse}th,td{padding:10px 13px;border-bottom:1px solid #eef2f4;text-align:left;white-space:nowrap}th{background:#f5f8f9;color:#5c7280;font-size:11px;font-weight:800}td{color:#344f5e;font-size:12px}tbody tr:last-child td{border-bottom:0}.numeric{text-align:right;font-variant-numeric:tabular-nums}.numeric strong{color:#087f8c}.reason-code{display:inline-block;border-radius:5px;background:#eff4f6;padding:3px 6px;color:#4d6776;font-size:11px;font-weight:700}.no-data-cell{text-align:center;color:var(--muted)}.result-note{margin:9px 2px;color:#82919a;font-size:10px}.modal-backdrop{position:fixed;z-index:1200;inset:0;display:grid;place-items:center;background:#142d3b70;padding:18px}.lookup-modal{display:flex;width:min(540px,100%);max-height:min(680px,90vh);flex-direction:column;border:1px solid #d9e3e8;border-radius:14px;background:#fff;box-shadow:0 25px 70px #152b3b45}.lookup-modal header{display:flex;align-items:center;justify-content:space-between;padding:16px 18px 10px}.lookup-modal header h2{margin:3px 0 0;font-size:18px}.modal-close{width:32px;height:32px;border:0;border-radius:7px;background:#f1f5f6;color:#526b79;font-size:23px;cursor:pointer}.lookup-search{width:auto;margin:0 18px 10px}.lookup-list{min-height:0;overflow:auto;padding:0 10px}.lookup-list button{display:flex;width:100%;align-items:center;justify-content:space-between;gap:12px;border:0;border-bottom:1px solid #eef2f4;background:#fff;padding:10px 9px;text-align:left;cursor:pointer}.lookup-list button:hover{background:#f1f8f8}.lookup-list button span{display:flex;min-width:0;flex-direction:column}.lookup-list strong{color:#294958;font-size:12px}.lookup-list small{color:#7c8d96;font-size:10px}.lookup-list b{color:#087f8c;font-size:10px}.lookup-empty{padding:20px;text-align:center;color:var(--muted)}.lookup-modal footer{border-top:1px solid #eef2f4;padding:10px 18px;color:#82919a;font-size:10px}@media(max-width:1000px){.filter-grid{grid-template-columns:repeat(2,minmax(190px,1fr))}.date-field{grid-column:span 2}.date-range{grid-template-columns:auto 1fr}.result-heading{align-items:flex-start;flex-direction:column}.result-stats{width:100%}.result-stats div{flex:1}}@media(max-width:650px){.rt705-page{padding:14px 12px 30px}.page-head{align-items:flex-start}.page-head h1{font-size:22px}.ghost-button{white-space:nowrap}.filter-grid{grid-template-columns:1fr}.date-field{grid-column:auto}.date-range{grid-template-columns:auto minmax(120px,1fr)}.filter-actions,.result-toolbar{align-items:flex-start;flex-direction:column}.type-select{flex-wrap:wrap;gap:10px}.action-buttons{width:100%}.action-buttons button{flex:1}.result-stats{gap:5px}.result-stats div{min-width:0;padding:7px}.result-stats strong{font-size:14px}.pie-layout{flex-direction:column;gap:20px}.legend-list{width:100%;grid-template-columns:1fr}.table-heading{align-items:flex-start;flex-direction:column;gap:3px}}
</style>
