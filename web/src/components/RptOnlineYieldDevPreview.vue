<script setup lang="ts">
import { computed, reactive, ref } from 'vue'

type Key = 'psNo' | 'opNo' | 'roNo' | 'itemNo' | 'moNo' | 'productNo' | 'customerNo' | 'baseLotNo' | 'lotNo'
type LookupKey = 'psNo' | 'opNo' | 'ro' | 'moNo' | 'product' | 'customerNo' | 'baseLotNo' | 'lotNo'
type Option = { value: string; label: string; secondary?: string }
type Product = { productNo: string; version: string; name: string; customerNo: string; psNo: string; seed: number }
type Operation = { opNo: string; name: string; order: number }
type Entry = { id: string; roNo: string; itemNo: string; moNo: string; productNo: string; version: string; productName: string; customerNo: string; baseLotNo: string; lotNo: string; psNo: string; opNo: string; startTime: Date; endTime: Date; goodQty: number | null; scrapQty: number | null; defectQty: number | null; status: number }
type DailyValue = { productNo: string; productName: string; opNo: string; endDate: string; goodQty: number; scrapQty: number; defectQty: number }
type OutputRow = { productNo: string; productName: string; yieldByOperation: Record<string, number | null | '0'> }
type Result = { rows: OutputRow[]; dailyValues: DailyValue[]; sourceCount: number; yieldContainDefect: '0' | '1'; queriedAt: Date }
type SelectedCell = { productNo: string; opNo: string }

const emit = defineEmits<{ close: [] }>()
const operations: Operation[] = [
  { opNo: 'OP110', name: '前段外觀檢查', order: 10 },
  { opNo: 'OP230', name: '晶圓研磨', order: 20 },
  { opNo: 'OP420', name: '電性測試', order: 30 },
  { opNo: 'OP610', name: '最終品檢', order: 40 },
]
const products: Product[] = [
  { productNo: 'PRD-SIC-04', version: 'A', name: '4吋碳化矽晶圓', customerNo: 'CUST-ACME', psNo: 'PS-SIC', seed: 2 },
  { productNo: 'PRD-SIC-06', version: 'B', name: '6吋碳化矽晶圓', customerNo: 'CUST-ACME', psNo: 'PS-SIC', seed: 5 },
  { productNo: 'PRD-PROB-02', version: 'A', name: '探針基板', customerNo: 'CUST-NOVA', psNo: 'PS-PROBE', seed: 8 },
  { productNo: 'PRD-LED-08', version: 'C', name: 'LED 外延片', customerNo: 'CUST-ORBIT', psNo: 'PS-LED', seed: 11 },
]

function addDays(value: Date, days: number) { const copy = new Date(value); copy.setDate(copy.getDate() + days); return copy }
function toDateTimeInput(value: Date) {
  const pad = (part: number) => String(part).padStart(2, '0')
  return `${value.getFullYear()}-${pad(value.getMonth() + 1)}-${pad(value.getDate())}T${pad(value.getHours())}:${pad(value.getMinutes())}:${pad(value.getSeconds())}`
}
const now = new Date()
const todayAtEnd = new Date(now.getFullYear(), now.getMonth(), now.getDate(), 23, 59, 59)
const defaultStart = new Date(now.getFullYear(), now.getMonth() - 2, 1, 0, 0, 0)
defaultStart.setDate(Math.min(now.getDate(), new Date(defaultStart.getFullYear(), defaultStart.getMonth() + 1, 0).getDate()))

const criteria = reactive({ psNo: '', opNo: '', roNo: '', itemNo: '', moNo: '', productNo: '', productVersion: '', productName: '', customerNo: '', baseLotNo: '', lotNo: '' })
const enabled = reactive<Record<Key, boolean>>({ psNo: true, opNo: false, roNo: false, itemNo: false, moNo: false, productNo: false, customerNo: false, baseLotNo: false, lotNo: false })
const timeField = ref<'StartTime' | 'EndTime'>('StartTime')
const startFromEnabled = ref(true)
const startToEnabled = ref(true)
const endFromEnabled = ref(false)
const endToEnabled = ref(false)
const startFrom = ref(toDateTimeInput(defaultStart))
const startTo = ref(toDateTimeInput(todayAtEnd))
const endFrom = ref(toDateTimeInput(defaultStart))
const endTo = ref(toDateTimeInput(todayAtEnd))
const yieldContainDefect = ref<'0' | '1'>('0')
const queryError = ref('')
const result = ref<Result | null>(null)
const selectedCell = ref<SelectedCell | null>(null)
const trendOpen = ref(false)
const lookupField = ref<LookupKey | null>(null)
const lookupSearch = ref('')

const fixtureRows: Entry[] = (() => {
  const rows: Entry[] = []
  products.forEach((product, productIndex) => operations.forEach((operation, opIndex) => {
    for (let lotIndex = 0; lotIndex < 5; lotIndex += 1) {
      const ageDays = (productIndex * 17 + opIndex * 9 + lotIndex * 13) % 56
      const baseDay = addDays(new Date(now.getFullYear(), now.getMonth(), now.getDate(), 8, 0, 0), -ageDays)
      const startTime = new Date(baseDay.getFullYear(), baseDay.getMonth(), baseDay.getDate(), 7 + (lotIndex % 5), 12 + opIndex * 4, 0)
      const endTime = new Date(startTime.getTime() + (55 + opIndex * 17 + lotIndex * 9) * 60_000)
      const zeroProductionCase = productIndex === 3 && opIndex === 3 && lotIndex === 2
      const goodQty = productIndex === 1 && opIndex === 2 && lotIndex === 4 ? null : zeroProductionCase ? 0 : 135 + product.seed * 13 + lotIndex * 17 - opIndex * 5
      const scrapQty = zeroProductionCase ? 0 : (lotIndex * 2 + opIndex + productIndex) % 8
      const defectQty = zeroProductionCase ? 0 : (lotIndex + opIndex * 2 + productIndex) % 6
      const roNo = `RO-${String(8200 + productIndex * 11 + lotIndex).padStart(5, '0')}`
      const itemNo = String(10 + (lotIndex % 3))
      const baseLotNo = `BL-${product.seed}${String(240 + productIndex * 20 + lotIndex).padStart(4, '0')}`
      rows.push({
        id: `${product.productNo}-${operation.opNo}-${lotIndex}`,
        roNo,
        itemNo,
        moNo: `MO-${String(61000 + productIndex * 100 + lotIndex * 3).padStart(6, '0')}`,
        productNo: product.productNo,
        version: product.version,
        productName: product.name,
        customerNo: product.customerNo,
        baseLotNo,
        lotNo: `${baseLotNo}-${String(opIndex + 1).padStart(2, '0')}`,
        psNo: product.psNo,
        opNo: operation.opNo,
        startTime,
        endTime,
        goodQty,
        scrapQty,
        defectQty,
        status: (productIndex + opIndex + lotIndex) % 19 === 0 ? 0 : 1,
      })
    }
  }))
  return rows
})()

const lookupOptionsByField: Record<LookupKey, Option[]> = {
  psNo: [...new Set(products.map((item) => item.psNo))].map((value) => ({ value, label: value, secondary: 'Production Segment' })),
  opNo: operations.map((item) => ({ value: item.opNo, label: item.opNo, secondary: item.name })),
  ro: [...new Map(fixtureRows.map((item) => [`${item.roNo}/${item.itemNo}`, { value: item.roNo, label: `${item.roNo} / ${item.itemNo}`, secondary: 'RO No / Item No' }])).values()],
  moNo: [...new Set(fixtureRows.map((item) => item.moNo))].map((value) => ({ value, label: value, secondary: 'Manufacturing Order' })),
  product: products.map((item) => ({ value: item.productNo, label: `${item.productNo} / ${item.version}`, secondary: item.name })),
  customerNo: [...new Set(products.map((item) => item.customerNo))].map((value) => ({ value, label: value, secondary: 'Customer' })),
  baseLotNo: [...new Set(fixtureRows.map((item) => item.baseLotNo))].map((value) => ({ value, label: value, secondary: 'Base Lot' })),
  lotNo: [...new Set(fixtureRows.map((item) => item.lotNo))].map((value) => ({ value, label: value, secondary: 'Lot' })),
}
const lookupTitles: Record<LookupKey, string> = {
  psNo: 'Production Segment',
  opNo: 'Operation',
  ro: 'Release Order / Item',
  moNo: 'Manufacturing Order',
  product: 'Product / Version',
  customerNo: 'Customer',
  baseLotNo: 'Base Lot',
  lotNo: 'Lot',
}

const currentLookupOptions = computed(() => {
  if (!lookupField.value) return []
  const keyword = lookupSearch.value.trim().toLocaleLowerCase()
  return lookupOptionsByField[lookupField.value].filter((item) => !keyword || `${item.label} ${item.secondary ?? ''}`.toLocaleLowerCase().includes(keyword))
})
const visibleOperations = computed(() => operations)
const hasQueried = computed(() => result.value !== null)
const selectedCellLabel = computed(() => selectedCell.value ? `${selectedCell.value.productNo} · ${selectedCell.value.opNo}` : '')
const selectedTrend = computed(() => {
  if (!selectedCell.value || !result.value) return []
  return result.value.dailyValues
    .filter((point) => point.productNo === selectedCell.value?.productNo && point.opNo === selectedCell.value?.opNo)
    .sort((left, right) => left.endDate.localeCompare(right.endDate))
    .map((point) => ({ ...point, yieldRatio: calculateYield(point.goodQty, point.scrapQty, point.defectQty, result.value!.yieldContainDefect) ?? 0 }))
})
const chartPoints = computed(() => {
  const count = selectedTrend.value.length
  return selectedTrend.value.map((point, index) => ({
    ...point,
    x: count <= 1 ? 55 : 55 + index * 570 / (count - 1),
    y: 236 - (point.yieldRatio * 100 / 110) * 190,
  }))
})
const chartPolyline = computed(() => chartPoints.value.map((point) => `${point.x},${point.y}`).join(' '))

function setTimeField(field: 'StartTime' | 'EndTime') {
  timeField.value = field
  startFromEnabled.value = field === 'StartTime'
  startToEnabled.value = field === 'StartTime'
  endFromEnabled.value = field === 'EndTime'
  endToEnabled.value = field === 'EndTime'
}

function onInput(key: Key) {
  if (key !== 'itemNo') enabled[key] = Boolean(criteria[key].trim())
  else if (criteria.itemNo.trim()) enabled.roNo = true
}

function onPsToggle() {
  if (!enabled.psNo) criteria.psNo = ''
}

function onYieldSettingChange() {
  result.value = null
  selectedCell.value = null
  trendOpen.value = false
}

function calculateYield(goodQty: number, scrapQty: number, defectQty: number, mode: '0' | '1'): number | null {
  const production = goodQty + scrapQty
  if (production === 0) return null
  const good = mode === '0' ? goodQty - defectQty : goodQty
  return good / production
}

function dateKey(value: Date) {
  const pad = (part: number) => String(part).padStart(2, '0')
  return `${value.getFullYear()}/${pad(value.getMonth() + 1)}/${pad(value.getDate())}`
}

function openLookup(field: LookupKey) { lookupField.value = field; lookupSearch.value = '' }

function chooseLookup(option: Option) {
  switch (lookupField.value) {
    case 'psNo': criteria.psNo = option.value; enabled.psNo = true; break
    case 'opNo': criteria.opNo = option.value; enabled.opNo = true; break
    case 'ro': {
      const [roNo, itemNo] = option.label.split(' / ')
      criteria.roNo = roNo; criteria.itemNo = itemNo; enabled.roNo = true
      break
    }
    case 'moNo': criteria.moNo = option.value; enabled.moNo = true; break
    case 'product': {
      const product = products.find((item) => item.productNo === option.value)
      if (product) { criteria.productNo = product.productNo; criteria.productVersion = product.version; criteria.productName = product.name; enabled.productNo = true }
      break
    }
    case 'customerNo': criteria.customerNo = option.value; enabled.customerNo = true; break
    case 'baseLotNo': criteria.baseLotNo = option.value; enabled.baseLotNo = true; break
    case 'lotNo': criteria.lotNo = option.value; enabled.lotNo = true; break
  }
  lookupField.value = null
}

function prefixMatches(actual: string, requested: string) { return !requested.trim() || actual.toLocaleLowerCase().startsWith(requested.trim().toLocaleLowerCase()) }

function runQuery() {
  result.value = null
  queryError.value = ''
  selectedCell.value = null
  trendOpen.value = false
  if (!criteria.psNo.trim()) { queryError.value = '請選擇或輸入 PS No，這是此報表的必填條件。'; return }
  if (enabled.roNo && (criteria.roNo.trim() || criteria.itemNo.trim()) && (!criteria.roNo.trim() || !criteria.itemNo.trim())) { queryError.value = 'RO No 與 Item No 必須一起輸入。'; return }
  if (enabled.roNo && criteria.itemNo.trim() && !/^\d+$/.test(criteria.itemNo.trim())) { queryError.value = 'Item No 必須是數字。'; return }
  const fromValue = timeField.value === 'StartTime' ? startFrom.value : endFrom.value
  const toValue = timeField.value === 'StartTime' ? startTo.value : endTo.value
  const fromEnabled = timeField.value === 'StartTime' ? startFromEnabled.value : endFromEnabled.value
  const toEnabled = timeField.value === 'StartTime' ? startToEnabled.value : endToEnabled.value
  const fromDate = fromEnabled && fromValue ? new Date(fromValue) : null
  const toDate = toEnabled && toValue ? new Date(toValue) : null
  const startFilter = timeField.value === 'StartTime'
  const selectedRows = fixtureRows.filter((row) => {
    if (row.status !== 1) return false
    if (row.goodQty === null) return false
    if (enabled.psNo && !prefixMatches(row.psNo, criteria.psNo)) return false
    if (enabled.opNo && !prefixMatches(row.opNo, criteria.opNo)) return false
    if (enabled.roNo && criteria.roNo.trim() && !prefixMatches(row.roNo, criteria.roNo)) return false
    if (enabled.roNo && criteria.itemNo.trim() && row.itemNo !== criteria.itemNo.trim()) return false
    if (enabled.moNo && !prefixMatches(row.moNo, criteria.moNo)) return false
    if (enabled.productNo && (!prefixMatches(row.productNo, criteria.productNo) || !prefixMatches(row.version, criteria.productVersion))) return false
    if (enabled.customerNo && !prefixMatches(row.customerNo, criteria.customerNo)) return false
    if (enabled.baseLotNo && !prefixMatches(row.baseLotNo, criteria.baseLotNo)) return false
    if (enabled.lotNo && !prefixMatches(row.lotNo, criteria.lotNo)) return false
    const dateValue = startFilter ? row.startTime : row.endTime
    if (fromDate && dateValue < fromDate) return false
    if (toDate && dateValue > toDate) return false
    return true
  })

  const dailyGroups = new Map<string, DailyValue>()
  selectedRows.forEach((row) => {
    const key = `${row.productNo}\u001f${row.opNo}\u001f${dateKey(row.endTime)}`
    const current = dailyGroups.get(key) ?? { productNo: row.productNo, productName: row.productName, opNo: row.opNo, endDate: dateKey(row.endTime), goodQty: 0, scrapQty: 0, defectQty: 0 }
    current.goodQty += row.goodQty ?? 0
    current.scrapQty += row.scrapQty ?? 0
    current.defectQty += row.defectQty ?? 0
    dailyGroups.set(key, current)
  })
  const dailyValues = [...dailyGroups.values()]
  const aggregates = new Map<string, DailyValue>()
  dailyValues.forEach((point) => {
    const key = `${point.productNo}\u001f${point.opNo}`
    const current = aggregates.get(key) ?? { ...point, endDate: '', goodQty: 0, scrapQty: 0, defectQty: 0 }
    current.goodQty += point.goodQty
    current.scrapQty += point.scrapQty
    current.defectQty += point.defectQty
    aggregates.set(key, current)
  })
  const grouped = new Map<string, OutputRow>()
  aggregates.forEach((totals) => {
    const row: OutputRow = grouped.get(totals.productNo) ?? { productNo: totals.productNo, productName: totals.productName, yieldByOperation: Object.fromEntries(visibleOperations.value.map((operation) => [operation.opNo, '0'])) as OutputRow['yieldByOperation'] }
    row.yieldByOperation[totals.opNo] = calculateYield(totals.goodQty, totals.scrapQty, totals.defectQty, yieldContainDefect.value)
    grouped.set(totals.productNo, row)
  })
  result.value = { rows: [...grouped.values()], dailyValues, sourceCount: selectedRows.length, yieldContainDefect: yieldContainDefect.value, queriedAt: new Date() }
}

function selectYieldCell(productNo: string, opNo: string, value: number | null | '0' | undefined) {
  selectedCell.value = typeof value === 'number' ? { productNo, opNo } : null
  trendOpen.value = false
}

function openTrend() {
  if (selectedCell.value && selectedTrend.value.length) trendOpen.value = true
}

function clearFilter(key: Key) {
  enabled[key] = false
  if (key === 'productNo') { criteria.productNo = ''; criteria.productVersion = ''; criteria.productName = '' }
  else if (key === 'roNo') { criteria.roNo = ''; criteria.itemNo = '' }
  else if (key === 'itemNo') { criteria.itemNo = '' }
  else criteria[key] = ''
}

function formatYield(value: number | null | '0' | undefined) {
  if (value === '0' || value === undefined) return '0'
  if (value === null) return ''
  return new Intl.NumberFormat('zh-TW', { style: 'percent', maximumFractionDigits: 2 }).format(value)
}
function formatTime(value: Date) { return value.toLocaleString('zh-TW', { hour12: false }) }
function closePreview() { emit('close') }
</script>

<template>
  <main class="rt703">
    <header class="topbar"><div><p class="eyebrow">RPT / RT703 · ONLINE REPORT</p><h1>產品良率查詢</h1><p class="subtitle">依產品彙總各作業站良率，並可檢視選取作業站的每日良率趨勢。</p></div><div class="topbar-actions"><label class="parameter-control"><span>DEV 合成系統參數 · YieldContainDefect</span><select v-model="yieldContainDefect" @change="onYieldSettingChange"><option value="0">0：分子 Good − Defect</option><option value="1">1：分子 Good</option></select></label><button class="quiet" type="button" @click="closePreview">返回</button></div></header>

    <section class="panel query-panel">
      <div class="filters-grid">
        <div class="field required-field"><span>PS No <b>必填</b></span><div class="input-pair"><input v-model="criteria.psNo" type="text" placeholder="選擇 Production Segment" @input="onInput('psNo')"><button type="button" aria-label="選擇 PS No" @click="openLookup('psNo')">…</button><label class="enabled-toggle"><input v-model="enabled.psNo" type="checkbox" @change="onPsToggle">套用</label></div></div>
        <div class="field"><span>OP No</span><div class="input-pair"><input v-model="criteria.opNo" type="text" placeholder="作業站前綴" @input="onInput('opNo')"><button type="button" aria-label="選擇 OP No" @click="openLookup('opNo')">…</button><label class="enabled-toggle"><input v-model="enabled.opNo" type="checkbox">套用</label></div></div>
        <div class="field"><span>RO No / Item No</span><div class="pair-inputs"><input v-model="criteria.roNo" type="text" placeholder="RO No" @input="onInput('roNo')"><input v-model="criteria.itemNo" type="text" placeholder="Item No" @input="onInput('itemNo')"><button type="button" aria-label="選擇 RO No 與 Item No" @click="openLookup('ro')">…</button><label class="enabled-toggle"><input v-model="enabled.roNo" type="checkbox">套用</label></div></div>
        <div class="field"><span>MO No</span><div class="input-pair"><input v-model="criteria.moNo" type="text" placeholder="工單前綴" @input="onInput('moNo')"><button type="button" aria-label="選擇 MO No" @click="openLookup('moNo')">…</button><label class="enabled-toggle"><input v-model="enabled.moNo" type="checkbox">套用</label></div></div>
        <div class="field"><span>Product No / Version</span><div class="product-inputs"><input v-model="criteria.productNo" type="text" placeholder="Product No" @input="onInput('productNo')"><input v-model="criteria.productVersion" type="text" placeholder="Version" readonly><button type="button" aria-label="選擇 Product No" @click="openLookup('product')">…</button><label class="enabled-toggle"><input v-model="enabled.productNo" type="checkbox">套用</label></div><small>{{ criteria.productName || '產品名稱由選取的 Product No 帶出' }}</small></div>
        <div class="field"><span>Customer No</span><div class="input-pair"><input v-model="criteria.customerNo" type="text" placeholder="Customer 前綴" @input="onInput('customerNo')"><button type="button" aria-label="選擇 Customer No" @click="openLookup('customerNo')">…</button><label class="enabled-toggle"><input v-model="enabled.customerNo" type="checkbox">套用</label></div></div>
        <div class="field"><span>Base Lot No</span><div class="input-pair"><input v-model="criteria.baseLotNo" type="text" placeholder="Base Lot 前綴" @input="onInput('baseLotNo')"><button type="button" aria-label="選擇 Base Lot No" @click="openLookup('baseLotNo')">…</button><label class="enabled-toggle"><input v-model="enabled.baseLotNo" type="checkbox">套用</label></div></div>
        <div class="field"><span>Lot No</span><div class="input-pair"><input v-model="criteria.lotNo" type="text" placeholder="Lot 前綴" @input="onInput('lotNo')"><button type="button" aria-label="選擇 Lot No" @click="openLookup('lotNo')">…</button><label class="enabled-toggle"><input v-model="enabled.lotNo" type="checkbox">套用</label></div></div>
      </div>

      <div class="date-filter">
        <div class="date-mode"><span class="field-label">日期欄位</span><label><input :checked="timeField === 'StartTime'" type="radio" @change="setTimeField('StartTime')">Start Time</label><label><input :checked="timeField === 'EndTime'" type="radio" @change="setTimeField('EndTime')">End Time</label></div>
        <label class="date-field"><span>From</span><input v-model="startFrom" type="datetime-local" step="1" :disabled="timeField !== 'StartTime' || !startFromEnabled"><input v-model="startFromEnabled" type="checkbox" :disabled="timeField !== 'StartTime'" aria-label="套用 Start Time From"></label>
        <label class="date-field"><span>To</span><input v-model="startTo" type="datetime-local" step="1" :disabled="timeField !== 'StartTime' || !startToEnabled"><input v-model="startToEnabled" type="checkbox" :disabled="timeField !== 'StartTime'" aria-label="套用 Start Time To"></label>
        <label class="date-field"><span>From</span><input v-model="endFrom" type="datetime-local" step="1" :disabled="timeField !== 'EndTime' || !endFromEnabled"><input v-model="endFromEnabled" type="checkbox" :disabled="timeField !== 'EndTime'" aria-label="套用 End Time From"></label>
        <label class="date-field"><span>To</span><input v-model="endTo" type="datetime-local" step="1" :disabled="timeField !== 'EndTime' || !endToEnabled"><input v-model="endToEnabled" type="checkbox" :disabled="timeField !== 'EndTime'" aria-label="套用 End Time To"></label>
      </div>
      <p class="filter-note">PS No 必填；字串條件採前綴比對。日期起迄含界，預設 Start Time 前兩個月至今天。選取良率百分比格，再按「依日期檢視」開啟明細圖。</p>
      <div class="query-actions"><p v-if="queryError" class="notice error">{{ queryError }}</p><p v-else-if="result" class="notice success">符合 {{ result.sourceCount }} 筆有效報工記錄、{{ result.dailyValues.length }} 組產品／作業站／日期彙總，{{ result.rows.length }} 項產品。YieldContainDefect={{ result.yieldContainDefect }}。查詢時間 {{ formatTime(result.queriedAt) }}</p><p v-else class="notice">設定條件後按查詢；目前未執行查詢。</p><button class="primary" type="button" @click="runQuery">查詢</button></div>
    </section>

    <section v-if="hasQueried" class="panel results-panel">
      <div class="section-head"><div><p class="eyebrow">YIELD MATRIX</p><h2>產品 × 作業站良率</h2></div><div class="section-actions"><span>{{ result?.rows.length ?? 0 }} 列</span><button class="primary detail-action" type="button" :disabled="!selectedCell || !selectedTrend.length" @click="openTrend">依日期檢視</button></div></div>
      <div v-if="result?.rows.length" class="table-wrap"><table><thead><tr><th class="product-no">Product No</th><th class="product-name">Product Name</th><th v-for="operation in visibleOperations" :key="operation.opNo" class="operation-heading"><strong>{{ operation.opNo }}</strong><small>{{ operation.name }} · Yield</small></th></tr></thead><tbody><tr v-for="row in result.rows" :key="row.productNo"><td class="product-no">{{ row.productNo }}</td><td class="product-name">{{ row.productName }}</td><td v-for="operation in visibleOperations" :key="`${row.productNo}-${operation.opNo}`" class="yield-cell"><button type="button" :class="{ selected: selectedCell?.productNo === row.productNo && selectedCell?.opNo === operation.opNo }" :disabled="row.yieldByOperation[operation.opNo] === '0' || row.yieldByOperation[operation.opNo] === null" @click="selectYieldCell(row.productNo, operation.opNo, row.yieldByOperation[operation.opNo])">{{ formatYield(row.yieldByOperation[operation.opNo]) }}</button></td></tr></tbody></table></div>
      <p v-else class="empty">沒有符合條件的產品良率資料。</p>
      <p class="table-hint">有效資料：Status=1 且 GoodQty 非 NULL。良率分母 Good+Scrap；DEV 合成 YieldContainDefect=0 時分子 Good−Defect，=1 時分子 Good。動態作業站欄依合成 VisibleField 排序；缺資料欄依 legacy 預設顯示 0。</p>
    </section>

    <section v-if="trendOpen && selectedCell" class="panel trend-panel"><div class="section-head"><div><p class="eyebrow">YIELD BY DATE</p><h2>{{ selectedCellLabel }}</h2><p class="subtitle">按報工 EndTime 日別彙總 Good／Scrap／Defect 後計算良率</p></div><button class="quiet" type="button" @click="trendOpen = false">關閉明細</button></div><div v-if="chartPoints.length" class="chart-wrap"><svg viewBox="0 0 680 280" role="img" :aria-label="`${selectedCellLabel} 每日良率趨勢圖`"><g v-for="tick in [0, 25, 50, 75, 100]" :key="tick"><line x1="48" x2="642" :y1="236 - tick / 110 * 190" :y2="236 - tick / 110 * 190" class="chart-grid"/><text x="40" :y="240 - tick / 110 * 190" text-anchor="end" class="chart-tick">{{ tick }}%</text></g><polyline :points="chartPolyline" class="chart-line"/><g v-for="(point, index) in chartPoints" :key="`${point.endDate}-${index}`"><circle :cx="point.x" :cy="point.y" r="4" class="chart-point"><title>{{ point.endDate }} · {{ formatYield(point.yieldRatio) }}</title></circle><text :x="point.x" y="260" text-anchor="middle" class="chart-date">{{ point.endDate.slice(5) }}</text><text :x="point.x" :y="point.y - 9" text-anchor="middle" class="chart-value">{{ formatYield(point.yieldRatio) }}</text></g></svg></div><p v-else class="empty">這個產品／作業站沒有每日明細。</p><p class="table-hint">趨勢使用查詢回傳的合成 On_YieldDetail 日彙總；分母為 0 時圖點設為 0%，比照 legacy chart。</p></section>

    <footer class="dev-note">唯讀 DEV 預覽 · 合成報工資料 · 合成系統參數僅模擬伺服器計算，不會呼叫 ReportEngine 或資料庫</footer>

    <div v-if="lookupField" class="modal-backdrop" @click.self="lookupField = null"><section class="lookup-modal" role="dialog" aria-modal="true" aria-labelledby="lookup-title"><header><div><p class="eyebrow">SYNTHETIC LOOKUP</p><h2 id="lookup-title">{{ lookupTitles[lookupField] }}</h2></div><button class="quiet" type="button" @click="lookupField = null">關閉</button></header><input v-model="lookupSearch" class="lookup-search" type="search" placeholder="搜尋合成候選值"><div class="lookup-list"><button v-for="option in currentLookupOptions" :key="`${option.value}-${option.label}`" type="button" class="lookup-option" @click="chooseLookup(option)"><strong>{{ option.label }}</strong><span>{{ option.secondary }}</span></button><p v-if="!currentLookupOptions.length" class="empty">沒有符合的候選值。</p></div><p class="lookup-note">候選值為 DEV 假資料，對應 WinForms 的 MES lookup service。</p></section></div>
  </main>
</template>

<style scoped>
.rt703{--ink:#1c2b40;--muted:#718096;--line:#dce4ed;min-height:100%;padding:25px;background:#f4f7fb;color:var(--ink);font:14px/1.45 Inter,"Noto Sans TC",sans-serif}.topbar,.panel,.dev-note{max-width:1560px;margin-left:auto;margin-right:auto}.topbar{display:flex;align-items:flex-start;justify-content:space-between;margin-bottom:18px}.eyebrow{margin:0;color:#0b8583;font-size:11px;font-weight:800;letter-spacing:.12em}.topbar h1{margin:3px 0 4px;font-size:26px}.subtitle{margin:0;color:var(--muted)}.panel{margin-bottom:15px;padding:17px;background:#fff;border:1px solid var(--line);border-radius:13px;box-shadow:0 4px 16px #20365008}.quiet,.primary{padding:9px 13px;border:1px solid var(--line);border-radius:8px;font-weight:700;cursor:pointer}.quiet{background:#fff;color:#405069}.primary{background:#087e82;color:#fff;border-color:#087e82}.filters-grid{display:grid;grid-template-columns:repeat(4,minmax(205px,1fr));gap:13px 12px}.field{display:grid;gap:6px;min-width:0;color:#526176;font-size:11px;font-weight:800}.field>span,.field-label{display:flex;align-items:center;gap:7px}.field b{padding:2px 5px;border-radius:5px;color:#a43e39;background:#fff0ed;font-size:9px}.input-pair,.pair-inputs,.product-inputs{display:flex;gap:5px;min-width:0}.input-pair input[type=text],.pair-inputs input[type=text],.product-inputs input[type=text]{width:100%;min-width:0;height:36px;padding:7px 8px;border:1px solid #ced8e4;border-radius:7px;color:var(--ink);background:white;font:inherit;font-size:12px}.pair-inputs input:first-child{flex:1.2}.pair-inputs input:nth-child(2){flex:.7}.product-inputs input:first-child{flex:1.2}.product-inputs input:nth-child(2){flex:.55}.input-pair>button,.pair-inputs>button,.product-inputs>button{width:34px;flex:none;border:1px solid var(--line);border-radius:7px;background:#fff;color:#087e82;font-weight:800;cursor:pointer}.enabled-toggle{display:flex;align-items:center;gap:3px;white-space:nowrap;color:#718096;font-size:9px;font-weight:600}.enabled-toggle input{accent-color:#087e82}.product-inputs+small{min-height:13px;color:#8290a2;font-size:10px}.date-filter{display:grid;grid-template-columns:minmax(190px,1.1fr) repeat(4,minmax(180px,1fr));align-items:end;gap:10px;margin-top:17px;padding:12px;background:#f7f9fb;border:1px solid #e7edf3;border-radius:10px}.date-mode{display:flex;align-items:center;flex-wrap:wrap;gap:9px;color:#526176;font-size:11px}.date-mode .field-label{width:100%;font-weight:800}.date-mode label{display:flex;align-items:center;gap:4px}.date-mode input{accent-color:#087e82}.date-field{display:grid;grid-template-columns:35px minmax(0,1fr) 18px;align-items:center;gap:5px;color:#718096;font-size:10px}.date-field input[type=datetime-local]{width:100%;min-width:0;padding:7px 6px;border:1px solid #ced8e4;border-radius:7px;background:white;color:var(--ink);font:inherit;font-size:11px}.date-field input[type=datetime-local]:disabled{background:#f0f2f5;color:#9aa4b1}.date-field input[type=checkbox]{accent-color:#087e82}.filter-note,.table-hint{margin:10px 0 0;color:#8290a2;font-size:11px}.query-actions{display:flex;align-items:center;gap:12px;margin-top:8px}.notice{flex:1;margin:0;padding:9px 11px;border-radius:8px;background:#f2f5f8;color:#5b6a7d;font-size:12px}.notice.error{color:#ad4827;background:#fff0ea}.notice.success{color:#176b57;background:#ebf8f3}.results-panel{overflow:hidden}.section-head{display:flex;justify-content:space-between;align-items:center;margin-bottom:12px}.section-head h2{margin:2px 0 0;font-size:17px}.section-head>span{color:#748298;font-size:12px}.table-wrap{overflow:auto}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{min-width:94px;padding:9px 10px;border-bottom:1px solid #edf1f5;text-align:left}thead th{background:#f7f9fb;color:#657387;font-size:11px}.product-no{min-width:145px}.product-name{min-width:175px}.operation-heading{min-width:120px}.operation-heading strong,.operation-heading small{display:block}.operation-heading small{margin-top:3px;color:#8793a3;font-size:9px;font-weight:500}.number-cell{text-align:right;font-variant-numeric:tabular-nums}.empty{padding:25px;text-align:center;color:var(--muted)}.dev-note{margin-top:6px;color:#8a97a8;font-size:11px}.modal-backdrop{position:fixed;z-index:50;inset:0;display:grid;place-items:center;padding:20px;background:#10223875}.lookup-modal{display:flex;flex-direction:column;width:min(100%,620px);max-height:80vh;padding:18px;background:white;border:1px solid var(--line);border-radius:14px;box-shadow:0 22px 70px #07162544}.lookup-modal>header{display:flex;justify-content:space-between;align-items:flex-start;padding-bottom:12px;border-bottom:1px solid var(--line)}.lookup-modal h2{margin:3px 0;font-size:19px}.lookup-search{margin:12px 0;padding:9px 11px;border:1px solid #ced8e4;border-radius:8px;font:inherit}.lookup-list{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:7px;overflow:auto}.lookup-option{display:grid;gap:3px;padding:10px;text-align:left;border:1px solid var(--line);border-radius:8px;background:#fff;color:var(--ink);cursor:pointer}.lookup-option:hover{background:#effafa;border-color:#a9d9d7}.lookup-option span{color:#8592a2;font-size:10px}.lookup-note{margin:10px 0 0;color:#8793a3;font-size:10px}@media(max-width:1100px){.filters-grid{grid-template-columns:repeat(2,minmax(200px,1fr))}.date-filter{grid-template-columns:repeat(2,minmax(200px,1fr))}.date-mode{grid-column:span 2}}@media(max-width:620px){.rt703{padding:15px}.filters-grid,.date-filter{grid-template-columns:1fr}.date-mode{grid-column:auto}.query-actions{align-items:stretch;flex-direction:column}.query-actions .primary{align-self:flex-end}.topbar h1{font-size:22px}.lookup-list{grid-template-columns:1fr}}
.topbar-actions{display:flex;align-items:flex-start;gap:10px}.parameter-control{display:grid;gap:5px;color:#66758a;font-size:10px;font-weight:700}.parameter-control select{min-width:230px;padding:8px;border:1px solid #ced8e4;border-radius:8px;background:white;color:#26364b;font:inherit}.section-actions{display:flex;align-items:center;gap:10px}.detail-action{padding:7px 11px;font-size:11px}.primary:disabled{opacity:.45;cursor:not-allowed}.yield-cell{text-align:right}.yield-cell button{min-width:65px;padding:6px 8px;border:1px solid transparent;border-radius:6px;background:transparent;color:#116d75;font:inherit;font-weight:700;font-variant-numeric:tabular-nums;cursor:pointer}.yield-cell button:hover,.yield-cell button.selected{border-color:#81c9c5;background:#e9f8f6}.yield-cell button:disabled{color:#8290a2;cursor:default}.yield-cell button:disabled:hover{border-color:transparent;background:transparent}.trend-panel{overflow:hidden}.trend-panel .section-head{align-items:flex-start}.trend-panel .subtitle{margin-top:4px;font-size:11px}.chart-wrap{overflow-x:auto;padding:5px 0}.chart-wrap svg{display:block;width:100%;min-width:600px;height:auto}.chart-grid{stroke:#e7edf3;stroke-width:1}.chart-tick,.chart-date{fill:#7e8ca0;font:10px Inter,"Noto Sans TC",sans-serif}.chart-line{fill:none;stroke:#078b8f;stroke-width:2.5;stroke-linejoin:round;stroke-linecap:round}.chart-point{fill:#fff;stroke:#087e82;stroke-width:2}.chart-value{fill:#31616b;font:9px Inter,"Noto Sans TC",sans-serif}.chart-date{font-size:9px}@media(max-width:900px){.topbar-actions{align-items:flex-end;flex-direction:column}.parameter-control select{min-width:200px}}@media(max-width:620px){.topbar{gap:10px;flex-direction:column}.topbar-actions{align-items:stretch;width:100%;flex-direction:row;justify-content:space-between}.parameter-control{flex:1}.parameter-control select{width:100%;min-width:0}.section-actions{align-items:flex-end;flex-direction:column}}
</style>
