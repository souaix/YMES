<script setup lang="ts">
import { computed, ref } from 'vue'

type Operation = { opNo: string; name: string; customerNo: string; productType: string; seed: number }
type Week = { key: string; label: string; startAt: Date; endAt: Date }
type Metric = { code: string; label: string; values: number[] }
type LotSummary = { customerNo: string; productType: string; inputLot: number; rejLot: number; inspQty: number; rejQty: number; lrr: number; ppm: number }
type ErrorSummary = { errorNo: string; reasonName: string; quantity: number; cumulativePercent: number }
type Snapshot = { weeks: Week[]; metrics: Metric[]; lotDetails: LotSummary[]; errors: ErrorSummary[]; rangeStart: Date; rangeEnd: Date; operations: string[]; startMonth: string; endMonth: string }

const emit = defineEmits<{ close: [] }>()
const operations: Operation[] = [
  { opNo: 'QC100', name: '晶圓外觀檢驗', customerNo: 'ACME', productType: 'SiC Wafer', seed: 1 },
  { opNo: 'QC120', name: '探針測試複判', customerNo: 'ACME', productType: 'SiC Wafer', seed: 2 },
  { opNo: 'QC210', name: '封裝品檢', customerNo: 'NOVA', productType: 'Probe Substrate', seed: 3 },
]
const errorCatalog = [
  { errorNo: 'E101', reasonName: 'Scratch' },
  { errorNo: 'E205', reasonName: 'Particle' },
  { errorNo: 'E307', reasonName: 'Edge chip' },
  { errorNo: 'E412', reasonName: 'Discoloration' },
]

function monthText(value: Date) { return `${value.getFullYear()}-${String(value.getMonth() + 1).padStart(2, '0')}` }
const today = new Date()
const startMonth = ref(monthText(today))
const endMonth = ref(monthText(new Date(today.getFullYear(), today.getMonth() + 1, 1)))
const selectedOperations = ref<string[]>([])
const operationPickerOpen = ref(false)
const error = ref('')
const snapshot = ref<Snapshot | null>(null)
const queried = computed(() => snapshot.value !== null)
const operationCaption = computed(() => selectedOperations.value.length
  ? operations.filter((item) => selectedOperations.value.includes(item.opNo)).map((item) => item.opNo).join(', ')
  : '全部 IPQC 作業站')

function parseMonth(value: string) {
  const [year, month] = value.split('-').map(Number)
  return new Date(year, month - 1, 1)
}

function monthDifference(from: Date, to: Date) {
  return (to.getFullYear() - from.getFullYear()) * 12 + to.getMonth() - from.getMonth()
}

function formatDateTime(value: Date) {
  return value.toLocaleString('zh-TW', { hour12: false, year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit', second: '2-digit' })
}

function buildWeeks(from: Date, to: Date): Week[] {
  const firstDay = new Date(from.getFullYear(), from.getMonth(), 1)
  const lastDay = new Date(to.getFullYear(), to.getMonth() + 1, 0)
  const backToThursday = (firstDay.getDay() - 4 + 7) % 7
  const cursor = new Date(firstDay.getFullYear(), firstDay.getMonth(), 1 - backToThursday, 7, 20, 0)
  const weeks: Week[] = []
  const monthOrdinals = new Map<string, number>()

  while (true) {
    const nextBoundary = new Date(cursor)
    nextBoundary.setDate(nextBoundary.getDate() + 7)
    if (nextBoundary.getTime() > lastDay.getTime()) break

    const monthKey = `${nextBoundary.getFullYear()}-${nextBoundary.getMonth()}`
    const ordinal = (monthOrdinals.get(monthKey) ?? 0) + 1
    monthOrdinals.set(monthKey, ordinal)
    const endAt = new Date(nextBoundary.getFullYear(), nextBoundary.getMonth(), nextBoundary.getDate(), 7, 19, 59)
    const monthLabel = `${nextBoundary.getMonth() + 1}月`
    weeks.push({ key: `${nextBoundary.getFullYear()}_${monthLabel}_${ordinal}`, label: `${monthLabel} 第${ordinal}週`, startAt: new Date(cursor), endAt })
    cursor.setDate(cursor.getDate() + 7)
  }

  return weeks
}

function makeSnapshot(weeks: Week[], selected: Operation[]): Snapshot {
  const metrics: Metric[] = [
    { code: 'inputLot', label: 'Input Lot', values: [] },
    { code: 'rejLot', label: 'Rej. Lot', values: [] },
    { code: 'lrr', label: 'LRR (%)', values: [] },
    { code: 'inspQty', label: 'Insp. Qty', values: [] },
    { code: 'rejQty', label: 'Rej. Qty', values: [] },
    { code: 'ppm', label: 'PPM', values: [] },
  ]
  const grouped = new Map<string, LotSummary>()
  const errorTotals = new Map(errorCatalog.map((item) => [item.errorNo, 0]))

  weeks.forEach((_, weekIndex) => {
    let inputLot = 0
    let rejLot = 0
    let inspQty = 0
    let rejQty = 0

    selected.forEach((operation) => {
      const lots = 3 + ((weekIndex + operation.seed) % 4)
      const badLots = (weekIndex + operation.seed) % 3 === 0 ? 1 : 0
      const sampleQty = lots * (420 + operation.seed * 55) + weekIndex * 13
      const reasonQuantities = [
        2 + ((weekIndex + operation.seed) % 6),
        (weekIndex + operation.seed) % 4,
        (weekIndex + 2 * operation.seed) % 3,
        (weekIndex + operation.seed) % 5 === 0 ? 1 : 0,
      ]
      const badQty = reasonQuantities.reduce((sum, value) => sum + value, 0)
      inputLot += lots
      rejLot += badLots
      inspQty += sampleQty
      rejQty += badQty
      reasonQuantities.forEach((quantity, index) => errorTotals.set(errorCatalog[index].errorNo, (errorTotals.get(errorCatalog[index].errorNo) ?? 0) + quantity))

      const groupKey = `${operation.customerNo}\u0000${operation.productType}`
      const group = grouped.get(groupKey) ?? { customerNo: operation.customerNo, productType: operation.productType, inputLot: 0, rejLot: 0, inspQty: 0, rejQty: 0, lrr: 0, ppm: 0 }
      group.inputLot += lots
      group.rejLot += badLots
      group.inspQty += sampleQty
      group.rejQty += badQty
      grouped.set(groupKey, group)
    })

    metrics[0].values.push(inputLot)
    metrics[1].values.push(rejLot)
    metrics[2].values.push(inputLot ? Number((rejLot / inputLot * 100).toFixed(2)) : 0)
    metrics[3].values.push(inspQty)
    metrics[4].values.push(rejQty)
    metrics[5].values.push(inspQty ? Number((rejQty / inspQty * 1_000_000).toFixed(2)) : 0)
  })

  const lotDetails = [...grouped.values()].map((row) => ({
    ...row,
    lrr: row.inputLot ? Number((row.rejLot / row.inputLot * 100).toFixed(2)) : 0,
    ppm: row.inspQty ? Number((row.rejQty / row.inspQty * 1_000_000).toFixed(2)) : 0,
  }))
  const sortedErrors = [...errorTotals.entries()]
    .map(([errorNo, quantity]) => ({ errorNo, reasonName: errorCatalog.find((item) => item.errorNo === errorNo)?.reasonName ?? 'N/A', quantity }))
    .filter((item) => item.quantity > 0)
    .sort((left, right) => right.quantity - left.quantity)
  const totalErrors = sortedErrors.reduce((sum, item) => sum + item.quantity, 0)
  let cumulative = 0
  const errors = sortedErrors.map((item) => {
    cumulative += item.quantity
    return { ...item, cumulativePercent: totalErrors ? Number((cumulative / totalErrors * 100).toFixed(2)) : 0 }
  })

  return {
    weeks,
    metrics,
    lotDetails,
    errors,
    rangeStart: weeks[0].startAt,
    rangeEnd: weeks[weeks.length - 1].endAt,
    operations: selected.map((item) => item.opNo),
    startMonth: startMonth.value,
    endMonth: endMonth.value,
  }
}

function runQuery() {
  error.value = ''
  if (!startMonth.value || !endMonth.value) { error.value = '請選擇完整的起訖月份。'; return }
  const from = parseMonth(startMonth.value)
  const to = parseMonth(endMonth.value)
  const difference = monthDifference(from, to)
  if (difference < 0) { error.value = '起始月份不可晚於結束月份。'; return }
  if (difference > 2) { error.value = '查詢區間最多 2 個月差（起訖月份共最多 3 個月）。'; return }
  const weeks = buildWeeks(from, to)
  if (!weeks.length) { error.value = '此期間沒有完整週區間可供彙總。'; return }
  const selected = selectedOperations.value.length
    ? operations.filter((item) => selectedOperations.value.includes(item.opNo))
    : operations
  snapshot.value = makeSnapshot(weeks, selected)
}

function toggleOperation(opNo: string) {
  selectedOperations.value = selectedOperations.value.includes(opNo)
    ? selectedOperations.value.filter((item) => item !== opNo)
    : [...selectedOperations.value, opNo]
}

function formatNumber(value: number) {
  return new Intl.NumberFormat('zh-TW', { maximumFractionDigits: 2 }).format(value)
}

function csvCell(value: string | number) { return `"${String(value).replaceAll('"', '""')}"` }

function exportCsv() {
  if (!snapshot.value) return
  const result = snapshot.value
  const lines: string[] = []
  lines.push(['週別產量', ...result.weeks.map((week) => week.label)].map(csvCell).join(','))
  result.metrics.forEach((metric) => lines.push([metric.label, ...metric.values].map(csvCell).join(',')))
  lines.push('', ['客戶 / 產品類別', '投入批數', '不良批數', '抽樣數', '不良數', 'LRR (%)', 'PPM'].map(csvCell).join(','))
  result.lotDetails.forEach((row) => lines.push([`${row.customerNo} / ${row.productType}`, row.inputLot, row.rejLot, row.inspQty, row.rejQty, row.lrr, row.ppm].map(csvCell).join(',')))
  lines.push('', ['不良原因', '原因名稱', '數量', '累積百分比 (%)'].map(csvCell).join(','))
  result.errors.forEach((row) => lines.push([row.errorNo, row.reasonName, row.quantity, row.cumulativePercent].map(csvCell).join(',')))
  const blob = new Blob([`\uFEFF${lines.join('\r\n')}`], { type: 'text/csv;charset=utf-8' })
  const url = URL.createObjectURL(blob)
  const link = document.createElement('a')
  link.href = url
  link.download = `RT409-QC-weekly-output-${result.startMonth}-${result.endMonth}.csv`
  link.click()
  URL.revokeObjectURL(url)
}

function closePreview() { emit('close') }
</script>

<template>
  <main class="rt409">
    <header class="topbar">
      <div><p class="eyebrow">RPT / RT409</p><h1>品管產量週報查詢</h1><p class="subtitle">依 IPQC 作業站彙總週投入批數、抽樣數與不良原因 Pareto。</p></div>
      <button class="quiet" type="button" @click="closePreview">返回</button>
    </header>

    <section class="panel query-panel">
      <div class="query-grid">
        <label class="field"><span>起始月份</span><input v-model="startMonth" type="month"></label>
        <label class="field"><span>結束月份</span><input v-model="endMonth" type="month"></label>
        <div class="field operation-field"><span>作業站（OPClass=1）</span><button class="op-trigger" type="button" @click="operationPickerOpen = !operationPickerOpen">{{ operationCaption }} <span>選取…</span></button>
          <div v-if="operationPickerOpen" class="operation-picker"><label v-for="operation in operations" :key="operation.opNo"><input type="checkbox" :checked="selectedOperations.includes(operation.opNo)" @change="toggleOperation(operation.opNo)"><span>{{ operation.opNo }} · {{ operation.name }}</span></label><div class="picker-actions"><button class="quiet small" type="button" @click="selectedOperations = []; operationPickerOpen = false">清除／全部</button><button class="primary small" type="button" @click="operationPickerOpen = false">完成</button></div></div>
        </div>
        <div class="actions"><button class="primary" type="button" @click="runQuery">查詢</button><button class="secondary" type="button" :disabled="!snapshot" @click="exportCsv">匯出 CSV</button></div>
      </div>
      <p class="filter-note">最多查詢 3 個連續月份。週界為星期四 07:20 至下星期四 07:19:59；DEV 使用合成的 OP、批次、抽樣與 Error 資料。</p>
      <p v-if="error" class="notice error">{{ error }}</p>
      <p v-else-if="snapshot" class="notice success">查詢涵蓋 {{ formatDateTime(snapshot.rangeStart) }} ～ {{ formatDateTime(snapshot.rangeEnd) }}　·　{{ snapshot.weeks.length }} 週　·　{{ snapshot.operations.length ? snapshot.operations.join(', ') : '全部 IPQC 作業站' }}</p>
    </section>

    <template v-if="snapshot">
      <section class="panel results-panel">
        <div class="section-head"><div><p class="eyebrow">WEEKLY OUTPUT</p><h2>每週品管產量</h2></div><span>{{ snapshot.weeks.length }} 個週區間</span></div>
        <div class="table-wrap"><table><thead><tr><th class="sticky-col">項目</th><th v-for="week in snapshot.weeks" :key="week.key" class="week-heading"><span>{{ week.label }}</span><small>{{ formatDateTime(week.startAt) }} ～ {{ formatDateTime(week.endAt) }}</small></th></tr></thead><tbody><tr v-for="metric in snapshot.metrics" :key="metric.code"><th class="sticky-col metric-name">{{ metric.label }}</th><td v-for="(value, index) in metric.values" :key="snapshot.weeks[index].key" class="number-cell">{{ formatNumber(value) }}</td></tr></tbody></table></div>
        <p class="table-hint">Input Lot 以不重複 LogGroupSerial 計數；Rej. Lot 以存在 ERF 計數；Insp. Qty 使用 SAMPLEQTY；LRR = Rej. Lot / Input Lot × 100，PPM = Rej. Qty / Insp. Qty × 1,000,000。</p>
      </section>

      <section class="panel results-panel">
        <div class="section-head"><div><p class="eyebrow">LOT DETAIL</p><h2>客戶與產品類別彙總</h2></div><span>{{ snapshot.lotDetails.length }} 組</span></div>
        <div class="table-wrap"><table><thead><tr><th>Customer No</th><th>Product Type</th><th class="number-cell">Input Lot</th><th class="number-cell">Rej. Lot</th><th class="number-cell">Insp. Qty</th><th class="number-cell">Rej. Qty</th><th class="number-cell">LRR (%)</th><th class="number-cell">PPM</th></tr></thead><tbody><tr v-for="row in snapshot.lotDetails" :key="`${row.customerNo}-${row.productType}`"><td>{{ row.customerNo }}</td><td>{{ row.productType }}</td><td class="number-cell">{{ formatNumber(row.inputLot) }}</td><td class="number-cell">{{ formatNumber(row.rejLot) }}</td><td class="number-cell">{{ formatNumber(row.inspQty) }}</td><td class="number-cell">{{ formatNumber(row.rejQty) }}</td><td class="number-cell">{{ formatNumber(row.lrr) }}</td><td class="number-cell">{{ formatNumber(row.ppm) }}</td></tr></tbody></table></div>
        <p class="table-hint">依 TBLWIPLOTBASIS.CustomerNo + TBLPRDPRODUCTBASIS.ProductType 彙總。</p>
      </section>

      <section class="panel results-panel">
        <div class="section-head"><div><p class="eyebrow">ERROR PARETO</p><h2>不良原因分佈</h2></div><span>{{ snapshot.errors.length }} 個原因</span></div>
        <div v-if="snapshot.errors.length" class="table-wrap"><table><thead><tr><th class="sticky-col">項目</th><th v-for="item in snapshot.errors" :key="item.errorNo" class="error-heading"><strong>{{ item.errorNo }}</strong><small>{{ item.reasonName }}</small></th></tr></thead><tbody><tr><th class="sticky-col metric-name">數量</th><td v-for="item in snapshot.errors" :key="`${item.errorNo}-qty`" class="number-cell">{{ formatNumber(item.quantity) }}</td></tr><tr><th class="sticky-col metric-name">累積百分比%</th><td v-for="item in snapshot.errors" :key="`${item.errorNo}-pct`" class="number-cell">{{ formatNumber(item.cumulativePercent) }}%</td></tr></tbody></table></div>
        <p v-else class="empty">此條件沒有不良原因。</p>
        <p class="table-hint">原因依不良數遞減排序；累積百分比由各 ErrorQty 除總不良數計算。</p>
      </section>
    </template>

    <footer class="dev-note">唯讀 DEV 預覽 · 合成資料 · 匯出 CSV · 未連接正式 API</footer>
  </main>
</template>

<style scoped>
.rt409{--ink:#1c2b40;--muted:#718096;--line:#dce4ed;min-height:100%;padding:25px;background:#f4f7fb;color:var(--ink);font:14px/1.45 Inter,"Noto Sans TC",sans-serif}.topbar,.panel,.dev-note{max-width:1560px;margin-left:auto;margin-right:auto}.topbar{display:flex;align-items:flex-start;justify-content:space-between;margin-bottom:18px}.eyebrow{margin:0;color:#0b8583;font-size:11px;font-weight:800;letter-spacing:.12em}.topbar h1{margin:3px 0 4px;font-size:26px}.subtitle{margin:0;color:var(--muted)}.panel{margin-bottom:15px;padding:17px;background:#fff;border:1px solid var(--line);border-radius:13px;box-shadow:0 4px 16px #20365008}.quiet,.secondary,.primary{padding:9px 13px;border:1px solid var(--line);border-radius:8px;font-weight:700;cursor:pointer}.quiet,.secondary{background:#fff;color:#405069}.primary{background:#087e82;color:#fff;border-color:#087e82}.secondary:disabled{cursor:not-allowed;opacity:.45}.query-grid{display:grid;grid-template-columns:minmax(170px,.7fr) minmax(170px,.7fr) minmax(260px,1.3fr) auto;align-items:end;gap:12px}.field{position:relative;display:grid;gap:6px;min-width:0;color:#526176;font-size:11px;font-weight:800}.field>input,.op-trigger{width:100%;min-width:0;height:38px;padding:8px 10px;border:1px solid #ced8e4;border-radius:8px;color:var(--ink);background:#fff;font:inherit;font-size:13px}.op-trigger{display:flex;justify-content:space-between;align-items:center;text-align:left;cursor:pointer}.op-trigger span{color:#087e82;white-space:nowrap}.operation-picker{position:absolute;z-index:5;top:100%;left:0;display:grid;gap:10px;width:min(420px,90vw);padding:12px;background:#fff;border:1px solid var(--line);border-radius:10px;box-shadow:0 12px 30px #20344a22}.operation-picker label{display:flex;gap:8px;align-items:center;color:#405069;font-size:12px}.operation-picker input{accent-color:#087e82}.picker-actions{display:flex;justify-content:flex-end;gap:8px}.small{padding:6px 9px;font-size:11px}.actions{display:flex;gap:7px;white-space:nowrap}.filter-note,.table-hint{margin:10px 0 0;color:#8290a2;font-size:11px}.notice{margin:12px 0 0;padding:9px 11px;border-radius:8px;background:#f2f5f8;color:#5b6a7d;font-size:12px}.notice.error{color:#ad4827;background:#fff0ea}.notice.success{color:#176b57;background:#ebf8f3}.results-panel{overflow:hidden}.section-head{display:flex;justify-content:space-between;align-items:center;margin-bottom:12px}.section-head h2{margin:2px 0 0;font-size:17px}.section-head>span{color:#748298;font-size:12px}.table-wrap{overflow:auto}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{min-width:94px;padding:9px 10px;border-bottom:1px solid #edf1f5;text-align:left}thead th{background:#f7f9fb;color:#657387;font-size:11px}.sticky-col{position:sticky;left:0;z-index:1;min-width:112px;background:#f7f9fb}.metric-name{background:#f7f9fb;font-weight:800}.week-heading,.error-heading{min-width:145px}.week-heading span,.week-heading small,.error-heading strong,.error-heading small{display:block}.week-heading small,.error-heading small{margin-top:3px;color:#8793a3;font-size:9px;font-weight:500}.error-heading{min-width:110px}.number-cell{text-align:right;font-variant-numeric:tabular-nums}.empty{padding:20px;text-align:center;color:var(--muted)}.dev-note{margin-top:6px;color:#8a97a8;font-size:11px}@media(max-width:920px){.query-grid{grid-template-columns:repeat(2,minmax(180px,1fr))}.actions{grid-column:span 2}}@media(max-width:600px){.rt409{padding:15px}.query-grid{grid-template-columns:1fr}.actions{grid-column:auto}.actions button{flex:1}.topbar h1{font-size:22px}.section-head{align-items:flex-start;gap:8px}}
</style>
