<script setup lang="ts">
import { computed, onUnmounted, ref, watch } from 'vue'

type MetricValue = { yearMonth: string; breakdownTimes: number; mttrHours: number | null; mtbfHours: number | null; availabilityRatio: number | null }
type EquipmentItem = { equipmentNo: string; equipmentType: string; areaNo: string | null; mainEquipmentNo: string | null; isChamber: boolean; months: MetricValue[] }
type MonthlyResponse = { startMonth: string; endMonth: string; scope: 'main' | 'chamber'; items: EquipmentItem[] }
type MetricKey = 'mttrHours' | 'mtbfHours' | 'availabilityRatio'
type ChartPoint = { x: number; y: number; value: number; yearMonth: string }

const props = defineProps<{ apiBaseUrl: string }>()
const emit = defineEmits<{ close: [] }>()
const today = new Date()
const currentMonth = `${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, '0')}`
const startMonth = ref(currentMonth)
const endMonth = ref(currentMonth)
const scope = ref<'main' | 'chamber'>('main')
const areaNos = ref('')
const equipmentTypes = ref('')
const equipmentNos = ref('')
const mainEquipmentNos = ref('')
const result = ref<MonthlyResponse | null>(null)
const selectedEquipmentNo = ref('')
const selectedMetric = ref<MetricKey>('mttrHours')
const loading = ref(false)
const error = ref('')
const message = ref('選擇月份與範圍後查詢正式月報。此頁只讀。')
let requestEpoch = 0

const selectedEquipment = computed(() => result.value?.items.find(item => item.equipmentNo === selectedEquipmentNo.value) ?? result.value?.items[0] ?? null)
const chartPoints = computed<ChartPoint[]>(() => {
  const item = selectedEquipment.value
  if (!item) return []
  const valid = item.months.map((month, index) => ({ month, index, value: month[selectedMetric.value] }))
    .filter((entry): entry is { month: MetricValue; index: number; value: number } => entry.value !== null)
  if (!valid.length) return []
  const values = valid.map(point => point.value)
  let min = Math.min(...values)
  let max = Math.max(...values)
  if (min === max) { min -= 1; max += 1 }
  const lastIndex = Math.max(1, item.months.length - 1)
  return valid.map(point => ({
    x: 42 + point.index / lastIndex * 640,
    y: 160 - (point.value - min) / (max - min) * 126,
    value: point.value,
    yearMonth: point.month.yearMonth,
  }))
})
const chartPath = computed(() => {
  const item = selectedEquipment.value
  const points = chartPoints.value
  if (!item || !points.length) return ''
  const byIndex = new Map(points.map(point => [point.yearMonth, point]))
  let drawing = false
  return item.months.map((month) => {
    const point = byIndex.get(month.yearMonth)
    if (!point) { drawing = false; return '' }
    const command = `${drawing ? 'L' : 'M'} ${point.x} ${point.y}`
    drawing = true
    return command
  }).filter(Boolean).join(' ')
})
const metricLabel = computed(() => selectedMetric.value === 'mttrHours' ? 'MTTR（小時）' : selectedMetric.value === 'mtbfHours' ? 'MTBF（小時）' : 'Availability（%）')

watch([startMonth, endMonth, scope, areaNos, equipmentTypes, equipmentNos, mainEquipmentNos], clearResult)
watch(() => props.apiBaseUrl, clearResult)
onUnmounted(() => { requestEpoch += 1 })

function clearResult(): void {
  requestEpoch += 1
  loading.value = false
  result.value = null
  selectedEquipmentNo.value = ''
  error.value = ''
  message.value = '條件已變更，請重新查詢。'
}

function clearFilters(): void {
  startMonth.value = currentMonth
  endMonth.value = currentMonth
  scope.value = 'main'
  areaNos.value = ''
  equipmentTypes.value = ''
  equipmentNos.value = ''
  mainEquipmentNos.value = ''
  clearResult()
}

function endpoint(): URL {
  const base = props.apiBaseUrl.trim()
  if (!base) throw new Error('目前環境尚未設定 API 位址。')
  const url = new URL(base, window.location.origin)
  if (url.protocol !== 'https:' && url.hostname !== 'localhost' && url.hostname !== '127.0.0.1')
    throw new Error('API 連線必須使用 HTTPS。')
  url.pathname = `${url.pathname.replace(/\/+$/, '')}/api/reports/equipment-mttr-summary/monthly`
  url.search = ''
  return url
}

function addCsvParam(url: URL, key: string, raw: string): void {
  const values = raw.split(',').map(value => value.trim()).filter(Boolean)
  if (values.length) url.searchParams.set(key, values.join(','))
}

function errorText(status: number, detail?: string): string {
  if (status === 400) return detail || '月份或查詢條件無效。'
  if (status === 401) return '登入狀態已失效，請重新登入後再查詢。'
  if (status === 404) return detail || '找不到符合條件的設備。'
  if (status === 409) return detail || '查詢條件與目前資料狀態衝突。'
  if (status === 413) return detail || '設備條件超過上限，請縮小查詢範圍。'
  if (status === 503) return detail || '目前無法計算設備 MTTR 月報；必要的故障狀態設定或資料結構尚未就緒。'
  return detail || `查詢失敗（HTTP ${status}）。`
}

async function query(): Promise<void> {
  error.value = ''
  result.value = null
  const from = startMonth.value.trim()
  const to = endMonth.value.trim()
  if (!/^\d{4}-\d{2}$/.test(from) || !/^\d{4}-\d{2}$/.test(to)) {
    error.value = '請選擇有效的開始與結束月份。'
    message.value = ''
    return
  }
  if (from > to) {
    error.value = '開始月份不可晚於結束月份。'
    message.value = ''
    return
  }
  if (to > currentMonth) {
    error.value = '結束月份不可晚於本月。'
    message.value = ''
    return
  }
  const epoch = ++requestEpoch
  loading.value = true
  message.value = '正在查詢正式設備 MTTR 月報…'
  try {
    const url = endpoint()
    url.searchParams.set('startMonth', from)
    url.searchParams.set('endMonth', to)
    url.searchParams.set('scope', scope.value)
    addCsvParam(url, 'areaNos', areaNos.value)
    addCsvParam(url, 'equipmentTypes', equipmentTypes.value)
    addCsvParam(url, 'equipmentNos', equipmentNos.value)
    if (scope.value === 'chamber') addCsvParam(url, 'mainEquipmentNos', mainEquipmentNos.value)
    const response = await fetch(url, { method: 'GET', credentials: 'include', cache: 'no-store', headers: { Accept: 'application/json' } })
    const body = await response.json().catch(() => null) as unknown
    if (epoch !== requestEpoch) return
    if (!response.ok) {
      const problem = body && typeof body === 'object' ? body as { detail?: string; title?: string } : null
      throw Object.assign(new Error(errorText(response.status, problem?.detail || problem?.title)), { status: response.status })
    }
    if (!body || typeof body !== 'object' || !Array.isArray((body as MonthlyResponse).items))
      throw new Error('API 回傳格式不符，請聯絡系統管理員。')
    result.value = body as MonthlyResponse
    selectedEquipmentNo.value = result.value.items[0]?.equipmentNo ?? ''
    message.value = result.value.items.length
      ? `查詢完成：${result.value.items.length} 台設備，${result.value.startMonth} 至 ${result.value.endMonth}。`
      : '查無符合條件且有可計算狀態歷程的設備。'
  } catch (cause) {
    if (epoch !== requestEpoch) return
    error.value = cause instanceof Error ? cause.message : '查詢失敗，請稍後重試。'
    message.value = ''
  } finally {
    if (epoch === requestEpoch) loading.value = false
  }
}

function formatValue(value: number | null, metric: MetricKey): string {
  if (value === null) return '—'
  const display = metric === 'availabilityRatio' ? value * 100 : value
  return display.toLocaleString('zh-TW', { minimumFractionDigits: 0, maximumFractionDigits: 2 })
}
function metricValue(month: MetricValue, metric: MetricKey): number | null { return month[metric] }
</script>

<template>
  <section class="rt413-api" aria-label="設備 MTTR 統計表月報">
    <header class="rt413-api__header"><div><p class="rt413-api__eyebrow">RPT · RT413</p><h1>設備 MTTR 統計表_以月份匯總</h1></div><button type="button" class="rt413-api__button" @click="emit('close')">Close (X)</button></header>
    <p class="rt413-api__notice" role="status" aria-live="polite">{{ error || message }}</p>
    <form class="rt413-api__filters" @submit.prevent="query">
      <label>開始月份<input v-model="startMonth" type="month" :disabled="loading"></label>
      <label>結束月份<input v-model="endMonth" type="month" :disabled="loading"></label>
      <label>範圍<select v-model="scope" :disabled="loading"><option value="main">主設備</option><option value="chamber">Chamber</option></select></label>
      <label>Area No（逗號分隔）<input v-model="areaNos" autocomplete="off" :disabled="loading"></label>
      <label>Equipment Type（逗號分隔）<input v-model="equipmentTypes" autocomplete="off" :disabled="loading"></label>
      <label>Equipment No（逗號分隔）<input v-model="equipmentNos" autocomplete="off" :disabled="loading"></label>
      <label v-if="scope === 'chamber'">Main Equipment No（逗號分隔）<input v-model="mainEquipmentNos" autocomplete="off" :disabled="loading"></label>
      <div class="rt413-api__actions"><button type="submit" class="rt413-api__button rt413-api__button--primary" :disabled="loading">{{ loading ? '查詢中…' : '查詢' }}</button><button type="button" class="rt413-api__button" :disabled="loading" @click="clearFilters">清除條件</button></div>
    </form>
    <section v-if="result" class="rt413-api__result">
      <div class="rt413-api__table-wrap"><table><thead><tr><th rowspan="2">Equipment No</th><th rowspan="2">Area</th><th rowspan="2">Equipment Type</th><th rowspan="2">Main Equipment No</th><th v-for="month in result.items[0]?.months ?? []" :key="month.yearMonth" colspan="4">{{ month.yearMonth }}</th></tr><tr><template v-for="month in result.items[0]?.months ?? []" :key="`${month.yearMonth}-metrics`"><th>Breakdowns</th><th>MTTR</th><th>MTBF</th><th>Availability</th></template></tr></thead>
          <tbody><tr v-for="item in result.items" :key="item.equipmentNo" tabindex="0" :class="{ selected: selectedEquipment?.equipmentNo === item.equipmentNo }" @click="selectedEquipmentNo = item.equipmentNo" @keydown.enter.space.prevent="selectedEquipmentNo = item.equipmentNo"><td>{{ item.equipmentNo }}</td><td>{{ item.areaNo || '—' }}</td><td>{{ item.equipmentType }}</td><td>{{ item.mainEquipmentNo || '—' }}</td><template v-for="month in item.months" :key="`${item.equipmentNo}-${month.yearMonth}`"><td class="numeric">{{ month.breakdownTimes }}</td><td class="numeric">{{ formatValue(metricValue(month, 'mttrHours'), 'mttrHours') }}</td><td class="numeric">{{ formatValue(metricValue(month, 'mtbfHours'), 'mtbfHours') }}</td><td class="numeric">{{ formatValue(metricValue(month, 'availabilityRatio'), 'availabilityRatio') }}{{ month.availabilityRatio === null ? '' : '%' }}</td></template></tr><tr v-if="!result.items.length"><td colspan="8" class="empty">查無結果。正式來源可能尚未同步狀態資料。</td></tr></tbody>
        </table></div>
      <section v-if="selectedEquipment" class="rt413-api__chart-panel"><header><div><h2>{{ selectedEquipment.equipmentNo }} · {{ metricLabel }}</h2><p>{{ selectedEquipment.areaNo || '—' }} · {{ selectedEquipment.equipmentType }}{{ selectedEquipment.mainEquipmentNo ? ` · Main ${selectedEquipment.mainEquipmentNo}` : '' }}</p></div><label>指標<select v-model="selectedMetric"><option value="mttrHours">MTTR（小時）</option><option value="mtbfHours">MTBF（小時）</option><option value="availabilityRatio">Availability（%）</option></select></label></header><div v-if="chartPoints.length" class="rt413-api__chart-wrap"><svg viewBox="0 0 720 190" role="img" :aria-label="selectedEquipment.equipmentNo + ' ' + metricLabel + ' 趨勢圖'"><line x1="42" y1="160" x2="682" y2="160" /><path :d="chartPath" class="trend-line" /> <g v-for="point in chartPoints" :key="point.yearMonth"><circle :cx="point.x" :cy="point.y" r="4" /><text :x="point.x" y="180" text-anchor="middle">{{ point.yearMonth.slice(2) }}</text><title>{{ point.yearMonth }}：{{ formatValue(point.value, selectedMetric) }}{{ selectedMetric === 'availabilityRatio' ? '%' : '' }}</title></g></svg></div><p v-else class="rt413-api__empty-chart">所選設備沒有可繪製的月指標。</p></section>
    </section>
    <p class="rt413-api__footnote">正式模式為登入保護的唯讀查詢。Availability 由 API 回傳比例乘 100 顯示；故障狀態來源未就緒時會顯示 API 錯誤，不回退 DEV fixtures。</p>
  </section>
</template>

<style scoped>
.rt413-api{box-sizing:border-box;display:flex;min-height:0;height:100%;flex-direction:column;gap:9px;padding:12px;background:#f7f5ee;color:var(--ink,#26251f);font:inherit;overflow:auto}.rt413-api__header{display:flex;align-items:center;justify-content:space-between;gap:12px}.rt413-api__header h1{margin:0;font-size:1.2rem}.rt413-api__eyebrow{margin:0 0 3px;color:var(--muted,#777366);font-size:.76rem;letter-spacing:.05em}.rt413-api__notice{min-height:1.4em;margin:0;color:var(--muted,#625f54)}.rt413-api__filters{display:flex;flex-wrap:wrap;align-items:end;gap:8px;padding:10px;border:1px solid #cbc7b8;background:#fffefa}.rt413-api__filters label{display:grid;min-width:150px;gap:4px;font-size:.8rem}.rt413-api__filters input,.rt413-api__filters select{box-sizing:border-box;min-height:30px;padding:4px 7px;border:1px solid #aaa696;border-radius:2px;background:#fff;color:inherit;font:inherit}.rt413-api__actions{display:flex;gap:6px}.rt413-api__button{min-height:30px;padding:4px 10px;border:1px solid #615e52;border-radius:3px;background:#fff;color:inherit;font:inherit;cursor:pointer}.rt413-api__button--primary{background:#3b3930;color:#fff}.rt413-api__button:disabled{cursor:wait;opacity:.55}.rt413-api__result{display:flex;min-height:0;flex-direction:column;gap:9px}.rt413-api__table-wrap{max-height:43vh;overflow:auto;border:1px solid #d8d4c8;background:#fffefa}.rt413-api table{width:max-content;min-width:100%;border-collapse:collapse;font-size:.8rem}.rt413-api th,.rt413-api td{padding:6px 8px;border-bottom:1px solid #e1ded4;text-align:left;white-space:nowrap}.rt413-api th{position:sticky;top:0;z-index:1;background:#ece9de}.rt413-api tbody tr[tabindex]{cursor:pointer}.rt413-api tbody tr.selected{background:#e8e4d7}.rt413-api .numeric{text-align:right;font-variant-numeric:tabular-nums}.rt413-api .empty{text-align:center;color:var(--muted,#777366);padding:20px}.rt413-api__chart-panel{padding:9px;border:1px solid #cbc7b8;background:#fffefa}.rt413-api__chart-panel header{display:flex;align-items:center;justify-content:space-between;gap:10px}.rt413-api__chart-panel h2{margin:0;font-size:.95rem}.rt413-api__chart-panel p{margin:3px 0 0;color:var(--muted,#777366);font-size:.78rem}.rt413-api__chart-panel label{display:flex;align-items:center;gap:6px}.rt413-api__chart-wrap svg{width:100%;height:190px}.rt413-api__chart-wrap line{stroke:#bdb9ac;stroke-width:1}.rt413-api__chart-wrap .trend-line{fill:none;stroke:#406f91;stroke-width:2.5}.rt413-api__chart-wrap circle{fill:#406f91}.rt413-api__chart-wrap text{fill:#625f54;font-size:10px}.rt413-api__empty-chart,.rt413-api__footnote{margin:0;color:var(--muted,#777366);font-size:.78rem}.rt413-api__empty-chart{text-align:center;padding:22px}
</style>
