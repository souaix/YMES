<script setup lang="ts">
import { computed, ref } from 'vue'

const emit = defineEmits<{ close: [] }>()
type ShowType = 'all' | 'hold' | 'total'
type Defect = { errorNo: string; qty: number }
type Inspection = { id: string; opNo: string; opName: string; opOrder: number; lotNo: string; logGroupSerial: string; inputQty: number | null; goodQty: number; failQty: number; sampleQty: number | null; checkout: Date; operator: string; erfNo: string; erfSource: number; defects: Defect[] }
type ResultLine = { id: string; opNo: string; opName: string; lotNo: string; inputQty: number; sampleQty: number; errorQty: number; errorNos: string; qcResult: string; operator: string; checkout: Date | null; erfNo: string; total: boolean; reasons: Defect[]; batchCount: number }

function localDateTime(date: Date) { const pad = (n: number) => String(n).padStart(2, '0'); return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}` }
function dateAt(dayOffset: number, hour: number, minute: number) { const date = new Date(); date.setDate(date.getDate() + dayOffset); date.setHours(hour, minute, 0, 0); return date }
const startOfMonth = new Date(); startOfMonth.setDate(1); startOfMonth.setHours(0, 0, 1, 0)
const startText = ref(localDateTime(startOfMonth))
const endText = ref(localDateTime(new Date()))
const opOptions = [
  { opNo: 'OP-110', opName: 'Incoming Inspection', opOrder: 20 },
  { opNo: 'OP-120', opName: 'Visual Check', opOrder: 30 },
  { opNo: 'OP-130', opName: 'Final Inspection', opOrder: 40 },
]
const inspections: Inspection[] = [
  { id: 'q1', opNo: 'OP-110', opName: 'Incoming Inspection', opOrder: 20, lotNo: 'LOT-QC-7101', logGroupSerial: 'LG-QC-7101', inputQty: null, goodQty: 98, failQty: 2, sampleQty: 8, checkout: dateAt(-1, 8, 25), operator: 'U11019', erfNo: 'ERF-26-7001', erfSource: 0, defects: [{ errorNo: 'E-201', qty: 2 }] },
  { id: 'q2', opNo: 'OP-110', opName: 'Incoming Inspection', opOrder: 20, lotNo: 'LOT-QC-7102', logGroupSerial: 'LG-QC-7102', inputQty: 120, goodQty: 118, failQty: 2, sampleQty: 10, checkout: dateAt(-1, 11, 42), operator: 'U10832', erfNo: '', erfSource: -1, defects: [{ errorNo: 'E-201', qty: 1 }] },
  { id: 'q3', opNo: 'OP-120', opName: 'Visual Check', opOrder: 30, lotNo: 'LOT-QC-7098', logGroupSerial: 'LG-QC-7098', inputQty: 80, goodQty: 80, failQty: 0, sampleQty: 5, checkout: dateAt(-2, 14, 10), operator: 'U10902', erfNo: '', erfSource: -1, defects: [] },
  { id: 'q4', opNo: 'OP-130', opName: 'Final Inspection', opOrder: 40, lotNo: 'LOT-QC-7094', logGroupSerial: 'LG-QC-7094', inputQty: 80, goodQty: 76, failQty: 4, sampleQty: 8, checkout: dateAt(-2, 16, 55), operator: 'U10670', erfNo: 'ERF-26-6992', erfSource: 1, defects: [{ errorNo: 'E-318', qty: 3 }] },
  { id: 'q5', opNo: 'OP-110', opName: 'Incoming Inspection', opOrder: 20, lotNo: 'LOT-QC-7087', logGroupSerial: 'LG-QC-7087', inputQty: 60, goodQty: 58, failQty: 2, sampleQty: null, checkout: dateAt(-3, 9, 5), operator: 'U11019', erfNo: 'ERF-26-6981', erfSource: 0, defects: [{ errorNo: 'E-207', qty: 2 }] },
]

const showType = ref<ShowType>('all')
const appliedShowType = ref<ShowType>('all')
const appliedStartText = ref('')
const appliedEndText = ref('')
const selectedOps = ref<string[]>([])
const opPickerOpen = ref(false)
const queried = ref(false)
const error = ref('')
const queryRows = ref<Inspection[]>([])
const chartOpen = ref(false)
const selectedReason = ref<Defect | null>(null)
const expandedOps = ref<string[]>([])

function selectedSourceRows() {
  const start = new Date(startText.value)
  const end = new Date(endText.value)
  return inspections.filter((row) => {
    const time = row.checkout.getTime()
    return time > start.getTime() && time < end.getTime()
      && (!selectedOps.value.length || selectedOps.value.includes(row.opNo))
      && (showType.value !== 'hold' || row.erfNo !== '' && row.erfSource === 0)
  }).sort((a, b) => a.opOrder - b.opOrder || a.opNo.localeCompare(b.opNo) || a.lotNo.localeCompare(b.lotNo))
}

function aggregate(rows: Inspection[], op: Inspection): ResultLine {
  const reasons = new Map<string, number>()
  for (const row of rows) for (const defect of row.defects) reasons.set(defect.errorNo, (reasons.get(defect.errorNo) ?? 0) + defect.qty)
  const list = [...reasons].map(([errorNo, qty]) => ({ errorNo, qty })).sort((a, b) => b.qty - a.qty || a.errorNo.localeCompare(b.errorNo))
  return { id: `total-${op.opNo}`, opNo: 'Total', opName: op.opName, lotNo: '', inputQty: rows.reduce((sum, row) => sum + (row.inputQty ?? row.goodQty + row.failQty), 0), sampleQty: rows.reduce((sum, row) => sum + (row.sampleQty ?? 0), 0), errorQty: list.reduce((sum, item) => sum + item.qty, 0), errorNos: list.map((item) => `${item.errorNo}*${item.qty}`).join('/'), qcResult: '', operator: String(rows.length), checkout: null, erfNo: String(rows.filter((row) => row.erfNo).length), total: true, reasons: list, batchCount: rows.length }
}

const opGroups = computed(() => {
  const map = new Map<string, Inspection[]>()
  for (const row of queryRows.value) map.set(row.opNo, [...(map.get(row.opNo) ?? []), row])
  return [...map.entries()].map(([opNo, rows]) => ({ opNo, rows, total: aggregate(rows, rows[0]) })).sort((a, b) => a.rows[0].opOrder - b.rows[0].opOrder || a.opNo.localeCompare(b.opNo))
})
const resultLines = computed<ResultLine[]>(() => opGroups.value.flatMap((group) => {
  if (appliedShowType.value === 'total') return [group.total]
  const details = group.rows.map((row, index): ResultLine => ({ id: row.id, opNo: index === 0 ? group.opNo : '', opName: row.opName, lotNo: row.lotNo, inputQty: row.inputQty ?? row.goodQty + row.failQty, sampleQty: row.sampleQty ?? 0, errorQty: row.defects.reduce((sum, item) => sum + item.qty, 0), errorNos: row.defects.map((item) => `${item.errorNo}*${item.qty}`).join('/'), qcResult: row.erfNo ? 'NG' : 'OK', operator: row.operator, checkout: row.checkout, erfNo: row.erfNo, total: false, reasons: row.defects, batchCount: 0 }))
  return [...details, group.total]
}))
const chartGroups = computed(() => opGroups.value.filter((group) => group.total.errorQty > 0).map((group) => ({ opNo: group.opNo, total: group.total.errorQty, reasons: group.total.reasons.slice(0, 16) })))
const totalCounts = computed(() => ({ lots: queryRows.value.length, input: queryRows.value.reduce((sum, row) => sum + (row.inputQty ?? row.goodQty + row.failQty), 0), errors: queryRows.value.reduce((sum, row) => sum + row.defects.reduce((n, defect) => n + defect.qty, 0), 0), erfs: queryRows.value.filter((row) => row.erfNo).length }))

function runQuery() {
  error.value = ''
  queried.value = true
  chartOpen.value = false
  selectedReason.value = null
  expandedOps.value = []
  const start = new Date(startText.value)
  const end = new Date(endText.value)
  if (!startText.value || !endText.value || Number.isNaN(start.getTime()) || Number.isNaN(end.getTime())) { queryRows.value = []; error.value = '請輸入完整的起訖時間。'; return }
  if (start.getTime() >= end.getTime()) { queryRows.value = []; error.value = '起始時間必須早於結束時間。'; return }
  appliedShowType.value = showType.value
  appliedStartText.value = startText.value
  appliedEndText.value = endText.value
  queryRows.value = selectedSourceRows()
}

function toggleOp(opNo: string) { selectedOps.value = selectedOps.value.includes(opNo) ? selectedOps.value.filter((item) => item !== opNo) : [...selectedOps.value, opNo] }
function toggleExpanded(opNo: string) { expandedOps.value = expandedOps.value.includes(opNo) ? expandedOps.value.filter((item) => item !== opNo) : [...expandedOps.value, opNo] }
function openChart() { if (chartGroups.value.length) { chartOpen.value = true; selectedReason.value = null } }
function formatTime(value: Date | null) { return value ? value.toLocaleString('zh-TW', { hour12: false }) : '—' }
function formatNumber(value: number) { return new Intl.NumberFormat('zh-TW', { maximumFractionDigits: 0 }).format(value) }
function cumulativePercent(reasons: Defect[], index: number) { const total = reasons.reduce((sum, item) => sum + item.qty, 0); return total ? reasons.slice(0, index + 1).reduce((sum, item) => sum + item.qty, 0) / total * 100 : 0 }

function closePreview() { chartOpen.value = false; emit('close') }
</script>

<template>
  <main class="rt408">
    <header class="topbar"><div><p class="eyebrow">RPT / RT408</p><h1>品管產量日報查詢</h1><p class="subtitle">依檢驗作業站彙總檢驗批、抽樣數與不良原因。</p></div><button class="quiet" type="button" @click="closePreview">返回</button></header>
    <section class="panel query-panel">
      <div class="query-grid">
        <label class="field"><span>作業站</span><div class="op-control"><input :value="selectedOps.length ? selectedOps.join(', ') : '全部 IPQC 作業站'" readonly placeholder="全部 IPQC 作業站"><button type="button" @click="opPickerOpen = !opPickerOpen">選取…</button></div>
          <div v-if="opPickerOpen" class="op-picker"><label v-for="op in opOptions" :key="op.opNo"><input type="checkbox" :checked="selectedOps.includes(op.opNo)" @change="toggleOp(op.opNo)"><span>{{ op.opNo }} · {{ op.opName }}</span></label><div><button class="quiet small" type="button" @click="selectedOps = []; opPickerOpen = false">清除</button><button class="primary small" type="button" @click="opPickerOpen = false">完成</button></div></div>
        </label>
        <div class="field mode-field"><span>顯示方式</span><div class="mode-options"><label><input v-model="showType" type="radio" value="all">全部批號</label><label><input v-model="showType" type="radio" value="hold">僅異常批</label><label><input v-model="showType" type="radio" value="total">只顯示總計</label></div></div>
        <label class="field"><span>CheckOut 起始</span><input v-model="startText" type="datetime-local" step="1"></label>
        <label class="field"><span>CheckOut 結束</span><input v-model="endText" type="datetime-local" step="1"></label>
        <div class="actions"><button class="primary" type="button" @click="runQuery">查詢</button><button class="secondary" type="button" :disabled="!chartGroups.length" @click="openChart">不良原因 Pareto</button></div>
      </div>
      <p class="filter-note">時間條件套用 CheckOut／EndTime，採不包含起點與終點；預設本月 00:00:01 至現在。OP 未選時查所有 IPQC OP。</p>
      <p v-if="error" class="notice error">{{ error }}</p><p v-else-if="queried && !queryRows.length" class="notice">此條件查無檢驗批。</p><p v-else-if="queried" class="notice success">{{ appliedStartText.replace('T', ' ') }} ～ {{ appliedEndText.replace('T', ' ') }}　·　{{ queryRows.length }} 批</p>
    </section>

    <section v-if="queried && queryRows.length" class="summary-grid"><article><span>檢驗批數</span><strong>{{ formatNumber(totalCounts.lots) }}</strong></article><article><span>檢驗投入</span><strong>{{ formatNumber(totalCounts.input) }}</strong></article><article><span>不良數</span><strong>{{ formatNumber(totalCounts.errors) }}</strong></article><article><span>ERF 張數</span><strong>{{ formatNumber(totalCounts.erfs) }}</strong></article></section>

    <section v-if="queried" class="panel results-panel"><div class="section-head"><div><p class="eyebrow">RESULT</p><h2>檢驗批與作業站總計</h2></div><span>{{ resultLines.length }} 列</span></div>
      <div v-if="resultLines.length" class="table-wrap"><table><thead><tr><th v-if="appliedShowType === 'total'">作業站</th><th>OP No</th><th>Lot No</th><th class="num">投入數</th><th class="num">不良數</th><th>結果</th><th>作業人員</th><th>CheckOut 時間</th><th>ERF No</th><th>不良原因</th></tr></thead><tbody>
        <template v-for="line in resultLines" :key="line.id"><tr :class="line.total ? 'total-row' : line.opNo ? 'first-row' : 'lot-row'" @click="line.total && toggleExpanded(line.opName)"><td v-if="appliedShowType === 'total'">{{ line.opName }}</td><td>{{ line.opNo }}</td><td>{{ line.total ? `${line.batchCount} 批` : line.lotNo }}</td><td class="num">{{ formatNumber(line.inputQty) }}</td><td class="num">{{ formatNumber(line.errorQty) }}</td><td><span v-if="line.qcResult" class="result-pill" :class="line.qcResult === 'NG' ? 'ng' : 'ok'">{{ line.qcResult }}</span><span v-else>—</span></td><td>{{ line.total ? `${line.operator} 筆` : line.operator }}</td><td>{{ formatTime(line.checkout) }}</td><td>{{ line.total ? `${line.erfNo} 張` : line.erfNo || '—' }}</td><td>{{ line.errorNos || '—' }}</td></tr><tr v-if="line.total && expandedOps.includes(line.opName)" class="detail-row"><td :colspan="appliedShowType === 'total' ? 10 : 9"><div class="reason-list"><strong>{{ line.opName }} ErrorDetail</strong><span v-for="reason in line.reasons" :key="reason.errorNo">{{ reason.errorNo }} · {{ formatNumber(reason.qty) }}</span><span v-if="!line.reasons.length">無不良原因列</span></div></td></tr></template>
      </tbody></table></div><p v-else class="empty">無結果資料。</p><p class="table-hint">點選粉紅色 Total 列展開 ErrorDetail。DEV 合成資料；不良原因代碼僅供操作示範。</p>
    </section>

    <div v-if="chartOpen" class="modal-backdrop" @click.self="chartOpen = false"><section class="pareto-modal" role="dialog" aria-modal="true" aria-labelledby="pareto-title"><header><div><p class="eyebrow">QC GATE</p><h2 id="pareto-title">不良原因 Pareto</h2><p>{{ appliedStartText.replace('T', ' ') }} ～ {{ appliedEndText.replace('T', ' ') }}</p></div><button class="quiet" type="button" @click="chartOpen = false">關閉</button></header><div class="pareto-list"><article v-for="group in chartGroups" :key="group.opNo" class="pareto-card"><div class="pareto-title"><strong>{{ group.opNo }}</strong><span>不良總數 {{ formatNumber(group.total) }}</span></div><div v-for="(reason, index) in group.reasons" :key="reason.errorNo" class="bar-row"><button type="button" class="bar-label" @click="selectedReason = reason">{{ reason.errorNo }}</button><button type="button" class="bar-track" @click="selectedReason = reason"><span class="bar-fill" :style="{ width: `${Math.max(3, reason.qty / group.reasons[0].qty * 100)}%`, background: index % 2 ? '#dcbd57' : '#6cb98c' }"/><span class="bar-value">{{ formatNumber(reason.qty) }}</span></button><span class="cumulative">累積 {{ cumulativePercent(group.reasons, index).toFixed(1) }}%</span></div></article></div><p v-if="selectedReason" class="chart-selection">{{ selectedReason.errorNo }}：{{ formatNumber(selectedReason.qty) }} 件不良</p><p class="chart-note">舊圖表每站依 ErrorQty 由大至小顯示最多 16 個項目，點選長條會顯示代碼及數量。</p></section></div>
    <footer class="dev-note">唯讀 DEV 預覽 · 合成資料 · 未連接正式 API</footer>
  </main>
</template>

<style scoped>
.rt408{--ink:#1c2b40;--muted:#718096;--line:#dce4ed;min-height:100%;padding:25px;background:#f4f7fb;color:var(--ink);font:14px/1.45 Inter,"Noto Sans TC",sans-serif}.topbar,.panel,.summary-grid,.dev-note{max-width:1560px;margin-left:auto;margin-right:auto}.topbar{display:flex;align-items:flex-start;justify-content:space-between;margin-bottom:18px}.eyebrow{margin:0;color:#0b8583;font-size:11px;font-weight:800;letter-spacing:.12em}.topbar h1{margin:3px 0 4px;font-size:26px}.subtitle{margin:0;color:var(--muted)}.panel{margin-bottom:15px;padding:17px;background:#fff;border:1px solid var(--line);border-radius:13px;box-shadow:0 4px 16px #20365008}.quiet,.secondary,.primary{padding:9px 13px;border:1px solid var(--line);border-radius:8px;font-weight:700;cursor:pointer}.quiet,.secondary{background:#fff;color:#405069}.primary{background:#087e82;color:white;border-color:#087e82}.secondary:disabled{cursor:not-allowed;opacity:.45}.query-grid{display:grid;grid-template-columns:minmax(245px,1.1fr) minmax(320px,1.4fr) minmax(190px,.9fr) minmax(190px,.9fr) auto;align-items:end;gap:12px}.field{position:relative;display:grid;gap:6px;min-width:0;color:#526176;font-size:11px;font-weight:800}.field>input,.op-control input{width:100%;min-width:0;padding:9px 10px;border:1px solid #ced8e4;border-radius:8px;color:var(--ink);background:#fff;font:inherit;font-size:13px}.op-control{display:flex;gap:6px}.op-control button{white-space:nowrap;padding:7px 10px;border:1px solid var(--line);border-radius:8px;background:white;color:#3f5168;cursor:pointer}.mode-options{display:flex;gap:11px;flex-wrap:wrap;height:38px;align-items:center;color:#4d5c70;font-size:12px;font-weight:500}.mode-options label{display:flex;align-items:center;gap:4px;white-space:nowrap}.mode-options input{accent-color:#078384}.op-picker{position:absolute;z-index:5;top:100%;left:0;display:grid;gap:10px;width:min(420px,90vw);padding:12px;background:white;border:1px solid var(--line);border-radius:10px;box-shadow:0 12px 30px #20344a22}.op-picker label{display:flex;gap:8px;align-items:center;font-size:12px}.op-picker input{accent-color:#087e82}.op-picker>div{display:flex;justify-content:flex-end;gap:8px}.small{padding:6px 9px;font-size:11px}.actions{display:flex;gap:7px;white-space:nowrap}.filter-note,.table-hint{margin:10px 0 0;color:#8290a2;font-size:11px}.notice{margin:12px 0 0;padding:9px 11px;border-radius:8px;background:#f2f5f8;color:#5b6a7d;font-size:12px}.notice.error{color:#ad4827;background:#fff0ea}.notice.success{color:#176b57;background:#ebf8f3}.summary-grid{display:grid;grid-template-columns:repeat(4,minmax(130px,1fr));gap:10px;margin-bottom:15px}.summary-grid article{display:grid;gap:4px;padding:13px 16px;background:#fff;border:1px solid var(--line);border-radius:11px}.summary-grid span{color:#738196;font-size:11px}.summary-grid strong{font-size:21px;font-variant-numeric:tabular-nums}.section-head{display:flex;justify-content:space-between;align-items:center;margin-bottom:12px}.section-head h2{margin:2px 0 0;font-size:17px}.section-head>span{color:#748298;font-size:12px}.table-wrap{overflow:auto}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{padding:9px 10px;border-bottom:1px solid #edf1f5;text-align:left}th{background:#f7f9fb;color:#657387;font-size:11px}tbody tr.first-row{background:#f1f3f5;font-weight:700}tbody tr.total-row{background:#f9e8f5;font-weight:800;cursor:pointer}tbody tr.lot-row:hover{background:#f4fbfb}.num{text-align:right;font-variant-numeric:tabular-nums}.result-pill{padding:3px 7px;border-radius:99px;font-size:10px;font-weight:800}.result-pill.ok{color:#247347;background:#e8f6ec}.result-pill.ng{color:#a83a35;background:#fff0ee}.detail-row td{background:#fffafc}.reason-list{display:flex;align-items:center;gap:9px;flex-wrap:wrap}.reason-list strong{margin-right:5px}.reason-list span{padding:3px 8px;background:#f2f5f8;border-radius:99px;color:#526176;font-size:11px}.empty{padding:28px;text-align:center;color:var(--muted)}.dev-note{margin-top:6px;color:#8a97a8;font-size:11px}.modal-backdrop{position:fixed;z-index:50;inset:0;display:grid;place-items:center;padding:20px;background:#10223875}.pareto-modal{display:flex;flex-direction:column;max-width:1050px;width:min(100%,1050px);max-height:90vh;padding:20px;background:white;border-radius:15px;box-shadow:0 22px 70px #07162544}.pareto-modal>header{display:flex;align-items:flex-start;justify-content:space-between;padding-bottom:12px;border-bottom:1px solid var(--line)}.pareto-modal h2{margin:2px 0;font-size:20px}.pareto-modal header p:last-child{margin:2px 0;color:#8290a2;font-size:11px}.pareto-list{overflow:auto;display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px;padding:14px 0}.pareto-card{padding:12px;border:1px solid var(--line);border-radius:10px}.pareto-title{display:flex;justify-content:space-between;margin-bottom:10px}.pareto-title span{color:#7b8798;font-size:11px}.bar-row{display:grid;grid-template-columns:74px minmax(90px,1fr) 82px;align-items:center;gap:7px;margin:6px 0}.bar-label{padding:0;border:0;background:none;color:#40516a;text-align:left;font-size:11px;cursor:pointer}.bar-track{position:relative;height:22px;padding:0;border:0;background:#f0f3f6;text-align:left;cursor:pointer}.bar-fill{display:block;height:100%;max-width:100%;border-radius:3px}.bar-value{position:absolute;inset:0 7px;display:flex;align-items:center;justify-content:flex-end;color:#28384e;font-size:10px;font-weight:800}.cumulative{color:#78869a;text-align:right;font-size:10px}.chart-selection{margin:0;padding:8px 10px;background:#eefafa;color:#087e82;border-radius:8px;font-weight:700}.chart-note{margin:10px 0 0;color:#8592a2;font-size:11px}@media(max-width:1150px){.query-grid{grid-template-columns:repeat(2,minmax(200px,1fr))}.actions{grid-column:span 2}.summary-grid{grid-template-columns:repeat(2,1fr)}}@media(max-width:650px){.rt408{padding:16px}.query-grid{grid-template-columns:1fr}.actions{grid-column:auto}.mode-options{height:auto}.pareto-list{grid-template-columns:1fr}.bar-row{grid-template-columns:65px minmax(60px,1fr) 75px}.topbar h1{font-size:22px}}
</style>
