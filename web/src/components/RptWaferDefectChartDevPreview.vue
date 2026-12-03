<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type BinCounts = Record<string, number>
type WaferRow = {
  id: string
  customerNo: string
  moNo: string
  customerLotNo: string
  mesLotNo: string
  componentNo: string
  waferSerialNo: string
  waferId: number
  slotNo: number
  opNo: string
  productNo: string
  laserMark: string
  programNo: string
  programVersion: string
  curVersion: number
  totalTestQty: number
  totalPassQty: number
  totalFailQty: number
  endTestTime: string
  uploadTime: string
  bins: BinCounts
}

type ChartBin = { binNo: string; description: string; failQty: number; cumulativeQty: number; cumulativePercent: number }

const emit = defineEmits<{ close: [] }>()

function dateOffset(days: number): string {
  const date = new Date()
  date.setDate(date.getDate() + days)
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
}

function firstDayOfMonth(): string {
  const date = new Date()
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-01T00:00`
}

function timeOffset(days: number, hour: number, minute: number): string {
  const date = new Date()
  date.setDate(date.getDate() + days)
  date.setHours(hour, minute, 0, 0)
  const pad = (value: number) => String(value).padStart(2, '0')
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`
}

const sourceRows: WaferRow[] = [
  { id: 'W-01', customerNo: 'ACME', moNo: 'MO-CP-26001', customerLotNo: 'AC-LOT-811', mesLotNo: 'LOT-CP-00811', componentNo: 'CMP-00811-01', waferSerialNo: 'WF-AC-0811-01', waferId: 1, slotNo: 1, opNo: 'CP-PROBE-01', productNo: 'IC-88A', laserMark: 'LM-26081101', programNo: 'CP88A-V3', programVersion: '3.2', curVersion: 1, totalTestQty: 1000, totalPassQty: 972, totalFailQty: 28, endTestTime: timeOffset(-1, 14, 26), uploadTime: timeOffset(-1, 14, 31), bins: { BIN1: 16, BIN2: 8, BIN3: 4, BIN4: 0 } },
  { id: 'W-02', customerNo: 'ACME', moNo: 'MO-CP-26001', customerLotNo: 'AC-LOT-811', mesLotNo: 'LOT-CP-00811', componentNo: 'CMP-00811-02', waferSerialNo: 'WF-AC-0811-02', waferId: 2, slotNo: 2, opNo: 'CP-PROBE-01', productNo: 'IC-88A', laserMark: 'LM-26081102', programNo: 'CP88A-V3', programVersion: '3.2', curVersion: 1, totalTestQty: 1000, totalPassQty: 981, totalFailQty: 19, endTestTime: timeOffset(-1, 15, 5), uploadTime: timeOffset(-1, 15, 10), bins: { BIN1: 7, BIN2: 9, BIN3: 2, BIN4: 1 } },
  { id: 'W-03', customerNo: 'ACME', moNo: 'MO-CP-26001', customerLotNo: 'AC-LOT-811', mesLotNo: 'LOT-CP-00811', componentNo: 'CMP-00811-01', waferSerialNo: 'WF-AC-0811-01', waferId: 1, slotNo: 1, opNo: 'CP-PROBE-02', productNo: 'IC-88A', laserMark: 'LM-26081101', programNo: 'CP88A-V2', programVersion: '2.9', curVersion: 0, totalTestQty: 1000, totalPassQty: 966, totalFailQty: 34, endTestTime: timeOffset(-5, 9, 43), uploadTime: timeOffset(-5, 9, 48), bins: { BIN1: 18, BIN2: 11, BIN3: 5, BIN4: 0 } },
  { id: 'W-04', customerNo: 'NOVA', moNo: 'MO-CP-26017', customerLotNo: 'NV-LOT-142', mesLotNo: 'LOT-CP-01420', componentNo: 'CMP-01420-01', waferSerialNo: 'WF-NV-1420-01', waferId: 1, slotNo: 1, opNo: 'CP-PROBE-02', productNo: 'IC-42Q', laserMark: 'LM-26142001', programNo: 'CP42Q-V1', programVersion: '1.4', curVersion: 1, totalTestQty: 900, totalPassQty: 886, totalFailQty: 14, endTestTime: timeOffset(-2, 11, 8), uploadTime: timeOffset(-2, 11, 13), bins: { BIN1: 4, BIN2: 3, BIN3: 6, BIN4: 1 } },
  { id: 'W-05', customerNo: 'ORBIT', moNo: 'MO-CP-25992', customerLotNo: 'OB-LOT-309', mesLotNo: 'LOT-CP-00309', componentNo: 'CMP-00309-04', waferSerialNo: 'WF-OB-0309-04', waferId: 4, slotNo: 4, opNo: 'CP-PROBE-01', productNo: 'IC-17M', laserMark: 'LM-25030904', programNo: 'CP17M-V5', programVersion: '5.0', curVersion: 1, totalTestQty: 850, totalPassQty: 842, totalFailQty: 8, endTestTime: timeOffset(-12, 18, 51), uploadTime: timeOffset(-12, 18, 56), bins: { BIN1: 2, BIN2: 1, BIN3: 0, BIN4: 5 } },
]

const form = reactive({
  customerNo: '', moNo: '', lotNo: '', opNo: '', componentNo: '',
  fromDate: firstDayOfMonth(), toDate: `${dateOffset(0)}T23:59`,
})
const checked = reactive({ customerNo: false, moNo: false, lotNo: false, opNo: false, componentNo: false, fromDate: false, toDate: false })
const resultRows = ref<WaferRow[]>([])
const hasQueried = ref(false)
const selectedId = ref('')
const chartRow = ref<WaferRow | null>(null)
const resultMode = ref<'final' | 'history'>('final')
const notice = ref('請勾選客戶、工單或生產批其中一項，再按查詢。')
const lookupKind = ref<'customer' | 'op' | null>(null)
const selectedLookupOps = ref<string[]>([])
const chartSvg = ref<SVGSVGElement | null>(null)

watch(() => [checked.customerNo, checked.moNo, checked.lotNo, checked.opNo, checked.componentNo,
  checked.fromDate, checked.toDate, form.customerNo, form.moNo, form.lotNo, form.opNo,
  form.componentNo, form.fromDate, form.toDate, resultMode.value], () => {
  resultRows.value = []
  selectedId.value = ''
  chartRow.value = null
  hasQueried.value = false
  notice.value = '查詢條件已變更，請重新查詢。'
}, { flush: 'sync' })

watch(selectedId, () => { chartRow.value = null }, { flush: 'sync' })

const chosenRow = computed(() => resultRows.value.find(row => row.id === selectedId.value) ?? null)
const customers = ['ACME', 'NOVA', 'ORBIT']
const probeOps = ['CP-PROBE-01', 'CP-PROBE-02']
const descriptions: Record<string, string> = { BIN1: '接觸阻抗異常', BIN2: '漏電超規', BIN3: '開路', BIN4: '短路' }

const visibleBinColumns = computed(() => {
  const bins = new Set<string>()
  for (const row of resultRows.value) {
    for (const [binNo, qty] of Object.entries(row.bins)) if (qty > 0) bins.add(binNo)
  }
  return [...bins].sort((a, b) => Number(a.slice(3)) - Number(b.slice(3)))
})

const chartBins = computed<ChartBin[]>(() => {
  if (!chartRow.value) return []
  const rows = Object.entries(descriptions).map(([binNo, description]) => ({ binNo, description, failQty: chartRow.value?.bins[binNo] ?? 0 }))
    .sort((a, b) => b.failQty - a.failQty || a.binNo.localeCompare(b.binNo))
  const total = rows.reduce((sum, bin) => sum + bin.failQty, 0)
  let cumulativeQty = 0
  return rows.map(bin => {
    cumulativeQty += bin.failQty
    return { ...bin, cumulativeQty, cumulativePercent: total ? Math.round(cumulativeQty / total * 1000) / 10 : 0 }
  })
})

const chartMax = computed(() => Math.max(1, ...chartBins.value.map(bin => bin.failQty)))
const chartLinePoints = computed(() => chartBins.value.map((bin, index) => {
  const x = 74 + index * (760 / Math.max(1, chartBins.value.length - 1))
  const y = 225 - bin.cumulativePercent * 1.7
  return `${x},${y}`
}).join(' '))

function selectedValue(key: keyof typeof checked): string {
  if (key === 'customerNo') return form.customerNo.trim()
  if (key === 'moNo') return form.moNo.trim()
  if (key === 'lotNo') return form.lotNo.trim()
  if (key === 'opNo') return form.opNo.trim()
  if (key === 'componentNo') return form.componentNo.trim()
  if (key === 'fromDate') return form.fromDate
  return form.toDate
}

function validate(): string {
  if (!checked.customerNo && !checked.moNo && !checked.lotNo) return '客戶、工單、生產批至少勾選一項。'
  const required: Array<[keyof typeof checked, string]> = [
    ['customerNo', '客戶編號'], ['moNo', '工單編號'], ['lotNo', '生產批號'], ['opNo', '作業站'], ['componentNo', '元件編號'], ['fromDate', '測試起日'], ['toDate', '測試迄日'],
  ]
  for (const [key, label] of required) if (checked[key] && !selectedValue(key)) return `已勾選的${label}不可空白。`
  if (checked.fromDate && checked.toDate && form.fromDate > form.toDate) return '測試起日不可晚於測試迄日。'
  return ''
}

function runQuery(): void {
  const error = validate()
  hasQueried.value = true
  selectedId.value = ''
  chartRow.value = null
  if (error) {
    resultRows.value = []
    notice.value = error
    return
  }
  const opValues = form.opNo.split(',').map(value => value.trim()).filter(Boolean)
  resultRows.value = sourceRows.filter(row => {
    if (checked.customerNo && row.customerNo.toLowerCase() !== form.customerNo.trim().toLowerCase()) return false
    if (checked.moNo && !row.moNo.toLowerCase().includes(form.moNo.trim().toLowerCase())) return false
    if (checked.lotNo && !`${row.mesLotNo} ${row.customerLotNo}`.toLowerCase().includes(form.lotNo.trim().toLowerCase())) return false
    if (checked.opNo && !opValues.includes(row.opNo)) return false
    if (checked.componentNo && !row.componentNo.toLowerCase().includes(form.componentNo.trim().toLowerCase())) return false
    if (resultMode.value === 'final' && row.curVersion !== 1) return false
    const testTime = new Date(row.endTestTime).getTime()
    if (checked.fromDate && testTime < new Date(form.fromDate).getTime()) return false
    if (checked.toDate && testTime > new Date(form.toDate).getTime() + 59_999) return false
    return true
  })
  notice.value = resultRows.value.length ? `查詢完成：${resultRows.value.length} 筆合成紀錄。` : '查無符合條件的合成資料。'
}

function openLookup(kind: 'customer' | 'op'): void {
  lookupKind.value = kind
  selectedLookupOps.value = form.opNo.split(',').map(value => value.trim()).filter(Boolean)
}

function chooseCustomer(value: string): void {
  form.customerNo = value
  checked.customerNo = true
  lookupKind.value = null
}

function toggleLookupOp(value: string): void {
  selectedLookupOps.value = selectedLookupOps.value.includes(value)
    ? selectedLookupOps.value.filter(item => item !== value)
    : [...selectedLookupOps.value, value]
}

function applyLookupOps(): void {
  form.opNo = selectedLookupOps.value.join(', ')
  checked.opNo = true
  lookupKind.value = null
}

function viewChart(): void {
  if (!chosenRow.value) return
  chartRow.value = chosenRow.value
  notice.value = `已載入 ${chosenRow.value.waferSerialNo} 的 Fail Bin 圖表。`
}

function formatTime(value: string): string {
  return value.replace('T', ' ')
}

function csvEscape(value: unknown): string {
  const text = String(value ?? '')
  return `"${text.replaceAll('"', '""')}"`
}

function exportCsv(): void {
  if (!chartRow.value || !chosenRow.value || chartRow.value.id !== chosenRow.value.id || !resultRows.value.length) return
  const headers = ['ComponentNo', 'LaserMark', 'ProductNo', 'MONO', 'CustomerLotNo', 'WaferID', 'ProgramNo', 'ProgramVersion', 'MESLotNo', 'OPNO', 'CURVERSION', 'TOTALTESTQTY', 'TOTALPASSQTY', 'TOTALFAILQTY', 'ENDTESTTIME', 'UploadTime', ...visibleBinColumns.value]
  const lines = [headers.map(csvEscape).join(',')]
  for (const row of resultRows.value) {
    const values: unknown[] = [row.componentNo, row.laserMark, row.productNo, row.moNo, row.customerLotNo, row.waferId, row.programNo, row.programVersion, row.mesLotNo, row.opNo, row.curVersion, row.totalTestQty, row.totalPassQty, row.totalFailQty, formatTime(row.endTestTime), formatTime(row.uploadTime), ...visibleBinColumns.value.map(bin => row.bins[bin] ?? 0)]
    lines.push(values.map(csvEscape).join(','))
  }
  if (chartBins.value.length) {
    lines.push('', ['BinNo', 'Description', 'FailQty', 'CumulativeQty', 'CumulativePercent'].map(csvEscape).join(','))
    for (const bin of chartBins.value) lines.push([bin.binNo, bin.description, bin.failQty, bin.cumulativeQty, `${bin.cumulativePercent}%`].map(csvEscape).join(','))
  }
  const blob = new Blob([`\uFEFF${lines.join('\r\n')}`], { type: 'text/csv;charset=utf-8' })
  const url = URL.createObjectURL(blob)
  const link = document.createElement('a')
  const filename = chartRow.value.componentNo.replace(/[^\w.-]+/g, '_')
  link.href = url
  link.download = `${filename}.csv`
  link.click()
  URL.revokeObjectURL(url)
}

function downloadChartSvg(): void {
  if (!chartRow.value || !chosenRow.value || chartRow.value.id !== chosenRow.value.id) return
  const source = chartSvg.value
  if (!source) return
  const svg = source.cloneNode(true) as SVGSVGElement
  svg.setAttribute('xmlns', 'http://www.w3.org/2000/svg')
  const style = document.createElementNS('http://www.w3.org/2000/svg', 'style')
  style.textContent = '.axis{stroke:#b9c5d2;stroke-width:1}.axis-label,.description-label{fill:#697b90;font-size:11px}.bar{fill:#4e91c5}.bar-value{fill:#344b63;font-size:11px;font-weight:700}.bin-label{fill:#40576f;font-size:11px;font-weight:800}.description-label{font-size:9px}.cumulative-line{fill:none;stroke:#d38634;stroke-width:3;stroke-linecap:round;stroke-linejoin:round}.cumulative-point{fill:#fff;stroke:#d38634;stroke-width:2.5}.percent-label{fill:#9a5d1c;font-size:10px;font-weight:800}'
  svg.insertBefore(style, svg.firstChild)
  const blob = new Blob([new XMLSerializer().serializeToString(svg)], { type: 'image/svg+xml;charset=utf-8' })
  const url = URL.createObjectURL(blob)
  const link = document.createElement('a')
  link.href = url
  link.download = `${(chartRow.value?.componentNo || 'RTP03_WaferDefectChart').replace(/[^\w.-]+/g, '_')}.svg`
  link.click()
  URL.revokeObjectURL(url)
}
</script>

<template>
  <main class="rtp03-page">
    <div :inert="Boolean(lookupKind)">
    <header class="page-header">
      <div>
        <p class="eyebrow">RPT / RTP03 · IC/CP PACKAGE</p>
        <h1>晶圓缺陷報表</h1>
        <p class="subheading">針測結果查詢與 Fail Bin 柏拉圖</p>
      </div>
      <div class="header-actions">
        <span class="dev-badge">DEV 假資料</span>
        <button type="button" class="quiet-button" @click="emit('close')">返回</button>
      </div>
    </header>

    <section class="panel query-panel" aria-labelledby="query-title">
      <div class="panel-heading">
        <div><h2 id="query-title">查詢條件</h2><p>客戶、工單、生產批至少選一項</p></div>
        <div class="mode-toggle" role="group" aria-label="結果版本">
          <button type="button" :class="{ active: resultMode === 'final' }" @click="resultMode = 'final'">Final Result</button>
          <button type="button" :class="{ active: resultMode === 'history' }" @click="resultMode = 'history'">History</button>
        </div>
      </div>

      <div class="filter-grid">
        <label class="filter-field">
          <span class="field-label"><input v-model="checked.customerNo" type="checkbox"> 客戶編號</span>
          <span class="input-with-button"><input v-model="form.customerNo" :disabled="!checked.customerNo" list="rtp03-customer-list" placeholder="選取客戶"><datalist id="rtp03-customer-list"><option v-for="customer in customers" :key="customer" :value="customer" /></datalist><button type="button" :disabled="!checked.customerNo" aria-label="查找客戶" @click="openLookup('customer')">…</button></span>
        </label>
        <label class="filter-field"><span class="field-label"><input v-model="checked.moNo" type="checkbox"> 工單編號</span><input v-model="form.moNo" :disabled="!checked.moNo" placeholder="輸入工單編號"></label>
        <label class="filter-field"><span class="field-label"><input v-model="checked.lotNo" type="checkbox"> 生產批號</span><input v-model="form.lotNo" :disabled="!checked.lotNo" placeholder="MES Lot / 客戶批號"></label>
        <label class="filter-field">
          <span class="field-label"><input v-model="checked.opNo" type="checkbox"> 作業站（多選）</span>
          <span class="input-with-button"><input v-model="form.opNo" :disabled="!checked.opNo" placeholder="逗號分隔 OPNo"><button type="button" :disabled="!checked.opNo" aria-label="查找作業站" @click="openLookup('op')">…</button></span>
        </label>
        <label class="filter-field"><span class="field-label"><input v-model="checked.componentNo" type="checkbox"> 元件編號</span><input v-model="form.componentNo" :disabled="!checked.componentNo" placeholder="輸入元件編號"></label>
        <label class="filter-field"><span class="field-label"><input v-model="checked.fromDate" type="checkbox"> 測試起日</span><input v-model="form.fromDate" :disabled="!checked.fromDate" type="datetime-local"></label>
        <label class="filter-field"><span class="field-label"><input v-model="checked.toDate" type="checkbox"> 測試迄日</span><input v-model="form.toDate" :disabled="!checked.toDate" type="datetime-local"></label>
      </div>

      <div class="query-footer">
        <span class="notice" role="status">{{ notice }}</span>
        <div class="actions"><button type="button" class="primary-button" @click="runQuery">查詢</button><button type="button" class="quiet-button" :disabled="!resultRows.length || !chartRow" @click="exportCsv">匯出 CSV</button></div>
      </div>
    </section>

    <section class="panel results-panel" aria-labelledby="results-title">
      <div class="panel-heading result-heading">
        <div><h2 id="results-title">針測結果</h2><p>點選一列，再按「View Chart」檢視該晶圓的 Fail Bin 分布。</p></div>
        <div class="result-actions"><span class="result-count">{{ resultRows.length }} 筆</span><button type="button" class="primary-button" :disabled="!chosenRow" @click="viewChart">View Chart</button></div>
      </div>
      <div class="table-wrap">
        <table>
          <thead><tr><th>元件編號</th><th>雷射刻號</th><th>產品編號</th><th>工單</th><th>客戶批號</th><th>Wafer ID</th><th>Program</th><th>版本</th><th>MES Lot</th><th>作業站</th><th>目前版</th><th>測試數</th><th>良品數</th><th>不良數</th><th>測試結束時間</th><th v-for="bin in visibleBinColumns" :key="bin">{{ bin }}</th></tr></thead>
          <tbody>
            <tr v-if="!resultRows.length"><td class="empty-cell" :colspan="15 + visibleBinColumns.length">{{ hasQueried ? '查無資料' : '尚未查詢' }}</td></tr>
            <tr v-for="row in resultRows" :key="row.id" :class="{ selected: selectedId === row.id }" tabindex="0" @click="selectedId = row.id" @keydown.enter="selectedId = row.id">
              <td>{{ row.componentNo }}</td><td>{{ row.laserMark }}</td><td>{{ row.productNo }}</td><td>{{ row.moNo }}</td><td>{{ row.customerLotNo }}</td><td>{{ row.waferId }}</td><td>{{ row.programNo }}</td><td>{{ row.programVersion }}</td><td>{{ row.mesLotNo }}</td><td>{{ row.opNo }}</td><td>{{ row.curVersion === 1 ? '是' : '否' }}</td><td class="numeric">{{ row.totalTestQty }}</td><td class="numeric">{{ row.totalPassQty }}</td><td class="numeric fail-qty">{{ row.totalFailQty }}</td><td>{{ formatTime(row.endTestTime) }}</td><td v-for="bin in visibleBinColumns" :key="bin" class="numeric">{{ row.bins[bin] ?? 0 }}</td>
            </tr>
          </tbody>
        </table>
      </div>
    </section>

    <section class="panel chart-panel" aria-labelledby="chart-title">
      <div class="panel-heading"><div><h2 id="chart-title">Fail Wafer Chart</h2><p v-if="chartRow">客戶批號 {{ chartRow.customerLotNo }} · Bin Test {{ chartRow.opNo }} · {{ formatTime(chartRow.endTestTime) }}</p><p v-else>選取上方針測結果後檢視圖表。</p></div><div v-if="chartRow" class="result-actions"><span class="chart-total">Fail {{ chartBins.reduce((sum, bin) => sum + bin.failQty, 0) }} ea</span><button type="button" class="quiet-button" @click="downloadChartSvg">下載圖表 SVG</button></div></div>
      <div v-if="chartRow" class="chart-content">
        <div class="chart-scroll">
          <svg ref="chartSvg" class="pareto-chart" viewBox="0 0 900 300" role="img" :aria-label="`${chartRow.waferSerialNo} Fail Bin 柏拉圖`">
            <line x1="50" y1="226" x2="870" y2="226" class="axis" />
            <line x1="50" y1="42" x2="50" y2="226" class="axis" />
            <text x="12" y="48" class="axis-label">Fail Qty</text><text x="836" y="48" class="axis-label">累積 %</text>
            <g v-for="(bin, index) in chartBins" :key="bin.binNo">
              <rect :x="74 + index * (760 / Math.max(1, chartBins.length - 1)) - 26" :y="226 - (bin.failQty / chartMax) * 150" width="52" :height="(bin.failQty / chartMax) * 150" rx="5" class="bar" />
              <text :x="74 + index * (760 / Math.max(1, chartBins.length - 1))" :y="220 - (bin.failQty / chartMax) * 150" text-anchor="middle" class="bar-value">{{ bin.failQty }}</text>
              <text :x="74 + index * (760 / Math.max(1, chartBins.length - 1))" y="248" text-anchor="middle" class="bin-label">{{ bin.binNo }}</text>
              <text :x="74 + index * (760 / Math.max(1, chartBins.length - 1))" y="267" text-anchor="middle" class="description-label">{{ bin.description }}</text>
            </g>
            <polyline :points="chartLinePoints" class="cumulative-line" />
            <g v-for="(bin, index) in chartBins" :key="`${bin.binNo}-pct`">
              <circle :cx="74 + index * (760 / Math.max(1, chartBins.length - 1))" :cy="225 - bin.cumulativePercent * 1.7" r="4" class="cumulative-point" />
              <text :x="74 + index * (760 / Math.max(1, chartBins.length - 1))" :y="211 - bin.cumulativePercent * 1.7" text-anchor="middle" class="percent-label">{{ bin.cumulativePercent }}%</text>
            </g>
          </svg>
        </div>
        <div class="chart-legend"><span><i class="legend-bar" /> Fail 數</span><span><i class="legend-line" /> 累積比例</span><span>按 FailQty 由高至低排列</span></div>
      </div>
      <div v-else class="chart-empty">選取一筆結果並按 View Chart 載入 Bin 定義與圖表。</div>
    </section>

    </div>
    <div v-if="lookupKind" class="modal-backdrop" @click.self="lookupKind = null">
      <section class="lookup-dialog" role="dialog" aria-modal="true" :aria-labelledby="lookupKind === 'customer' ? 'customer-lookup-title' : 'op-lookup-title'">
        <template v-if="lookupKind === 'customer'">
          <h2 id="customer-lookup-title">選取客戶</h2><button v-for="customer in customers" :key="customer" type="button" class="lookup-option" @click="chooseCustomer(customer)">{{ customer }}</button>
        </template>
        <template v-else>
          <h2 id="op-lookup-title">選取針測作業站</h2><label v-for="op in probeOps" :key="op" class="lookup-check"><input type="checkbox" :checked="selectedLookupOps.includes(op)" @change="toggleLookupOp(op)">{{ op }}</label>
          <div class="lookup-actions"><button type="button" class="quiet-button" @click="lookupKind = null">取消</button><button type="button" class="primary-button" @click="applyLookupOps">套用</button></div>
        </template>
      </section>
    </div>
  </main>
</template>

<style scoped>
.rtp03-page { min-height: 100%; padding: 1.35rem clamp(.8rem, 2vw, 1.8rem) 2rem; color: #182433; background: #f3f6fa; font: 14px/1.45 "Segoe UI", "Microsoft JhengHei", sans-serif; }
.page-header, .panel-heading, .query-footer, .header-actions, .actions, .result-actions, .chart-legend, .lookup-actions { display: flex; align-items: center; justify-content: space-between; gap: 1rem; }
.page-header { margin: 0 auto 1rem; max-width: 1540px; }
.eyebrow { margin: 0 0 .2rem; color: #54718e; font-size: .72rem; font-weight: 800; letter-spacing: .1em; }
h1 { margin: 0; font-size: 1.55rem; letter-spacing: .01em; }
.subheading, .panel-heading p { margin: .25rem 0 0; color: #637489; font-size: .84rem; }
.dev-badge { padding: .28rem .65rem; border: 1px solid #bfd8ee; border-radius: 999px; color: #175985; background: #eaf5ff; font-size: .76rem; font-weight: 800; }
.panel { max-width: 1540px; margin: 0 auto 1rem; overflow: hidden; border: 1px solid #dce4ed; border-radius: 11px; background: #fff; box-shadow: 0 4px 18px #172b4408; }
.query-panel, .chart-panel { padding: 1rem 1.1rem; }
.panel-heading { align-items: flex-start; margin-bottom: .85rem; }
h2 { margin: 0; font-size: 1rem; }
.mode-toggle { display: flex; padding: 3px; border-radius: 8px; background: #eef2f7; }
.mode-toggle button { border: 0; border-radius: 6px; padding: .4rem .7rem; color: #54657a; background: transparent; font-weight: 700; cursor: pointer; }
.mode-toggle button.active { color: #153e65; background: white; box-shadow: 0 1px 4px #152a3d1c; }
.filter-grid { display: grid; grid-template-columns: repeat(4, minmax(180px, 1fr)); gap: .7rem 1rem; }
.filter-field { display: grid; gap: .35rem; min-width: 0; }
.field-label { display: flex; align-items: center; gap: .4rem; color: #3a4d62; font-size: .8rem; font-weight: 700; }
.filter-field input:not([type=checkbox]), .input-with-button input { min-width: 0; width: 100%; box-sizing: border-box; height: 34px; border: 1px solid #cbd5e1; border-radius: 6px; padding: 0 .6rem; color: #1f2d3d; background: white; }
.filter-field input:disabled { color: #8a98a9; background: #f3f5f8; }
.input-with-button { display: flex; gap: .35rem; }
.input-with-button button { min-width: 38px; border: 1px solid #cbd5e1; border-radius: 6px; color: #355570; background: #f7fafc; font-size: 1.2rem; line-height: 1; cursor: pointer; }
.input-with-button button:disabled { opacity: .45; cursor: default; }
.query-footer { margin-top: .85rem; padding-top: .75rem; border-top: 1px solid #edf1f5; }
.notice { color: #5a6c80; font-size: .82rem; }
.primary-button, .quiet-button { min-height: 34px; border: 1px solid transparent; border-radius: 6px; padding: .42rem .8rem; font-weight: 750; cursor: pointer; }
.primary-button { color: #fff; background: #1769aa; }
.primary-button:hover { background: #115b96; }
.quiet-button { color: #344a61; border-color: #d3dce6; background: #fff; }
button:disabled { opacity: .48; cursor: not-allowed; }
.result-heading { align-items: center; padding: 1rem 1.1rem 0; }
.result-heading p { margin-top: .25rem; }
.result-count { color: #687a8e; font-size: .8rem; font-weight: 700; }
.table-wrap { max-height: 370px; overflow: auto; margin: 0 .8rem .8rem; border: 1px solid #e1e7ef; border-radius: 7px; }
table { min-width: 1320px; width: 100%; border-collapse: separate; border-spacing: 0; font-size: .78rem; white-space: nowrap; }
th, td { padding: .55rem .6rem; text-align: left; border-bottom: 1px solid #e8edf3; }
th { position: sticky; top: 0; z-index: 1; color: #3d536b; background: #f4f7fa; font-weight: 800; }
tbody tr { cursor: pointer; }
tbody tr:hover { background: #f4f9fd; }
tbody tr.selected { background: #e2f1ff; box-shadow: inset 3px 0 #2382ca; }
td.numeric { text-align: right; font-variant-numeric: tabular-nums; }
.fail-qty { color: #a33737; font-weight: 800; }
.empty-cell { height: 76px; color: #8492a2; text-align: center; cursor: default; }
.chart-total { color: #a33737; font-weight: 800; }
.chart-content { min-width: 0; }
.chart-scroll { overflow-x: auto; }
.pareto-chart { display: block; width: 100%; min-width: 690px; height: 310px; }
.axis { stroke: #b9c5d2; stroke-width: 1; }
.axis-label, .description-label { fill: #697b90; font-size: 11px; }
.bar { fill: #4e91c5; }
.bar:nth-of-type(even) { fill: #70a8d2; }
.bar-value { fill: #344b63; font-size: 11px; font-weight: 700; }
.bin-label { fill: #40576f; font-size: 11px; font-weight: 800; }
.description-label { font-size: 9px; }
.cumulative-line { fill: none; stroke: #d38634; stroke-width: 3; stroke-linecap: round; stroke-linejoin: round; }
.cumulative-point { fill: #fff; stroke: #d38634; stroke-width: 2.5; }
.percent-label { fill: #9a5d1c; font-size: 10px; font-weight: 800; }
.chart-legend { justify-content: flex-start; flex-wrap: wrap; color: #6c7c8f; font-size: .76rem; }
.chart-legend span { display: inline-flex; align-items: center; gap: .35rem; }
.legend-bar { width: 12px; height: 12px; border-radius: 3px; background: #4e91c5; }
.legend-line { width: 18px; height: 3px; background: #d38634; }
.chart-empty { display: grid; place-items: center; min-height: 150px; border: 1px dashed #d4dee8; border-radius: 7px; color: #8290a0; background: #fbfcfd; }
.modal-backdrop { position: fixed; inset: 0; z-index: 20; display: grid; place-items: center; padding: 1rem; background: #14223566; }
.lookup-dialog { width: min(420px, 100%); padding: 1.2rem; border: 1px solid #d8e0e9; border-radius: 12px; background: #fff; box-shadow: 0 20px 70px #10243d33; }
.lookup-dialog h2 { margin-bottom: .8rem; }
.lookup-option { display: block; width: 100%; margin: .35rem 0; padding: .65rem .75rem; border: 1px solid #e0e6ed; border-radius: 7px; color: #253c53; background: #f8fafc; text-align: left; cursor: pointer; }
.lookup-check { display: flex; gap: .55rem; align-items: center; margin: .65rem 0; }
.lookup-actions { justify-content: flex-end; margin-top: 1rem; }
@media (max-width: 980px) { .filter-grid { grid-template-columns: repeat(2, minmax(160px, 1fr)); } }
@media (max-width: 620px) { .page-header, .query-footer, .panel-heading { align-items: flex-start; flex-direction: column; } .filter-grid { grid-template-columns: 1fr; } .query-footer { gap: .7rem; } .actions { width: 100%; justify-content: flex-end; } }
</style>
