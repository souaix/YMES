<script setup lang="ts">
import { computed, defineAsyncComponent, onUnmounted, ref, watch } from 'vue'

type PackingMergeLog = {
  moNo: string
  fromPackLevel: number
  fromPackNo: string
  fromPackName: string
  fromPackOpNo: string
  fromPackType: number
  fromPackQty: number
  toPackLevel: number
  toPackNo: string
  toPackName: string
  toPackOpNo: string
  toPackType: number
  toPackQty: number
  eventAction: number
  executor: string
  processDate: string
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; apiBaseUrl?: string }>(), {
  developmentPreview: false,
  apiBaseUrl: '',
})
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview)
const Preview = import.meta.env.DEV ? defineAsyncComponent(() => import('./MoPackingCombineDismantleReportDevPreview.vue')) : null

const fromPackNo = ref('')
const toPackNo = ref('')
const moNo = ref('')
const eventAction = ref('')
const processDateChecked = ref(false)
const startDate = ref(dateInputValue(-7))
const endDate = ref(dateInputValue(0))
const rows = ref<PackingMergeLog[] | null>(null)
const loading = ref(false)
const error = ref('')
const statusMessage = ref('輸入至少一項查詢條件。正式 API 為唯讀，單次最多回傳 500 筆。')
let requestEpoch = 0

watch(() => props.apiBaseUrl, () => {
  requestEpoch += 1
  loading.value = false
  rows.value = null
  error.value = ''
  statusMessage.value = 'API 位址已變更，請重新查詢。'
})
onUnmounted(() => { requestEpoch += 1 })

function dateInputValue(daysFromToday: number): string {
  const date = new Date()
  date.setDate(date.getDate() + daysFromToday)
  const pad = (value: number) => String(value).padStart(2, '0')
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`
}

function buildApiUrl(): URL {
  const base = props.apiBaseUrl.trim()
  if (!base) throw new Error('目前環境尚未設定 API 位址。')
  const url = new URL(base, window.location.origin)
  if (url.protocol !== 'https:' && url.hostname !== 'localhost' && url.hostname !== '127.0.0.1')
    throw new Error('API 連線必須使用 HTTPS。')
  url.pathname = `${url.pathname.replace(/\/+$/, '')}/api/reports/packing-combine-dismantle-logs`
  url.search = ''
  return url
}

function showError(status: number, detail?: string): string {
  if (status === 400) return detail || '查詢條件無效，請確認至少一項條件及日期範圍。'
  if (status === 401) return '登入狀態已失效，請重新登入後再查詢。'
  if (status === 404) return detail || '找不到符合條件的資料。'
  if (status === 409) return detail || '結果超過 500 筆，請增加包裝編號／工單條件或縮小日期區間後重查。'
  if (status === 503) return '目前無法查詢包裝拆並箱歷程，請稍後重試。'
  return detail || `查詢失敗（HTTP ${status}）。`
}

async function query(): Promise<void> {
  error.value = ''
  rows.value = null
  const from = fromPackNo.value.trim()
  const to = toPackNo.value.trim()
  const order = moNo.value.trim()
  const actionText = eventAction.value.trim()
  const start = startDate.value.trim()
  const end = endDate.value.trim()

  if (!from && !to && !order && !actionText && !processDateChecked.value) {
    statusMessage.value = '至少提供一項條件：From／To PackNo、MONo、EventAction 或 Process Date。'
    return
  }
  let action: number | undefined
  if (actionText) {
    if (!/^-?\d+$/.test(actionText) || Number(actionText) < -9 || Number(actionText) > 9) {
      error.value = 'EventAction 請輸入 -9 至 9 的整數代碼。'
      statusMessage.value = ''
      return
    }
    action = Number(actionText)
  }
  if (processDateChecked.value && (!start || !end || start > end)) {
    error.value = '勾選 Process Date 後，請輸入有效的起訖日期，且起日不可晚於迄日。'
    statusMessage.value = ''
    return
  }

  const epoch = ++requestEpoch
  loading.value = true
  statusMessage.value = '正在查詢正式包裝歷程…'
  try {
    const url = buildApiUrl()
    if (from) url.searchParams.set('fromPackNo', from)
    if (to) url.searchParams.set('toPackNo', to)
    if (order) url.searchParams.set('moNo', order)
    if (action !== undefined) url.searchParams.set('eventAction', String(action))
    if (processDateChecked.value) {
      url.searchParams.set('startDate', `${start}T00:00:00`)
      url.searchParams.set('endDate', `${end}T23:59:59`)
    }

    const response = await fetch(url, {
      method: 'GET',
      credentials: 'include',
      cache: 'no-store',
      headers: { Accept: 'application/json' },
    })
    const body = await response.json().catch(() => null) as unknown
    if (epoch !== requestEpoch) return
    if (!response.ok) {
      const problem = body && typeof body === 'object' ? body as { detail?: string; title?: string } : null
      error.value = showError(response.status, problem?.detail || problem?.title)
      statusMessage.value = ''
      return
    }
    if (!Array.isArray(body)) throw new Error('API 回傳格式不符，請聯絡系統管理員。')
    rows.value = body as PackingMergeLog[]
    statusMessage.value = rows.value.length
      ? `查詢完成：${rows.value.length} 筆；日期條件含起訖端點，結果依 ProcessDate 遞增排序。`
      : '查無符合條件的包裝歷程。'
  } catch (cause) {
    if (epoch !== requestEpoch) return
    error.value = cause instanceof Error ? cause.message : '查詢失敗，請稍後重試。'
    statusMessage.value = ''
  } finally {
    if (epoch === requestEpoch) loading.value = false
  }
}

function clearFilters(): void {
  requestEpoch += 1
  loading.value = false
  fromPackNo.value = ''
  toPackNo.value = ''
  moNo.value = ''
  eventAction.value = ''
  processDateChecked.value = false
  startDate.value = dateInputValue(-7)
  endDate.value = dateInputValue(0)
  rows.value = null
  error.value = ''
  statusMessage.value = '輸入至少一項查詢條件。正式 API 為唯讀，單次最多回傳 500 筆。'
}

function formatAction(value: number): string { return String(value) }
function formatPackType(value: number): string {
  return value === -1 ? 'Lot (-1)' : String(value)
}
function formatQuantity(value: number): string {
  return Number(value).toLocaleString('zh-TW', { maximumFractionDigits: 4 })
}
function formatDate(value: string): string {
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return value
  const pad = (part: number) => String(part).padStart(2, '0')
  return `${date.getFullYear()}/${pad(date.getMonth() + 1)}/${pad(date.getDate())} ${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}`
}
</script>

<template>
  <component :is="Preview" v-if="dev && Preview" @close="emit('close')" />
  <section v-else class="rt310" aria-label="包裝拆並箱歷程查詢">
    <header class="rt310__header">
      <div><p class="rt310__eyebrow">RPT · RT310</p><h1>包裝拆並箱歷程查詢</h1></div>
      <button type="button" class="rt310__button" @click="emit('close')">Close (X)</button>
    </header>
    <p class="rt310__notice" role="status" aria-live="polite">{{ error || statusMessage }}</p>
    <form class="rt310__filters" @submit.prevent="query">
      <label>From PackNo 前綴<input v-model="fromPackNo" maxlength="50" autocomplete="off" :disabled="loading"></label>
      <label>To PackNo 前綴<input v-model="toPackNo" maxlength="50" autocomplete="off" :disabled="loading"></label>
      <label>MONo<input v-model="moNo" maxlength="50" autocomplete="off" :disabled="loading"></label>
      <label>EventAction 代碼<input v-model="eventAction" inputmode="numeric" placeholder="整數 -9 至 9" :disabled="loading"></label>
      <label class="rt310__date-toggle"><input v-model="processDateChecked" type="checkbox" :disabled="loading">Process Date</label>
      <label>Start Date<input v-model="startDate" type="date" :disabled="loading || !processDateChecked"></label>
      <label>End Date<input v-model="endDate" type="date" :disabled="loading || !processDateChecked"></label>
      <div class="rt310__actions">
        <button type="submit" class="rt310__button rt310__button--primary" :disabled="loading">{{ loading ? '查詢中…' : '查詢' }}</button>
        <button type="button" class="rt310__button" :disabled="loading" @click="clearFilters">清除</button>
      </div>
    </form>
    <p class="rt310__limit">正式資料唯讀；結果上限 500 筆，超量時請縮小查詢條件。Action 與 PackType 顯示來源代碼。</p>
    <div class="rt310__table-wrap">
      <table>
        <thead><tr>
          <th>MONo</th><th>From Level</th><th>From PackNo</th><th>From PackName</th><th>From OPNo</th><th>From Type</th><th>From Qty</th>
          <th>To Level</th><th>To PackNo</th><th>To PackName</th><th>To OPNo</th><th>To Type</th><th>To Qty</th><th>Action</th><th>Executor</th><th>ProcessDate</th>
        </tr></thead>
        <tbody>
          <tr v-for="(row, index) in rows ?? []" :key="`rt310-${index}`">
            <td>{{ row.moNo }}</td><td class="numeric">{{ row.fromPackLevel }}</td><td>{{ row.fromPackNo }}</td><td>{{ row.fromPackName }}</td><td>{{ row.fromPackOpNo }}</td>
            <td class="numeric">{{ formatPackType(row.fromPackType) }}</td><td class="numeric">{{ formatQuantity(row.fromPackQty) }}</td>
            <td class="numeric">{{ row.toPackLevel }}</td><td>{{ row.toPackNo }}</td><td>{{ row.toPackName }}</td><td>{{ row.toPackOpNo }}</td>
            <td class="numeric">{{ formatPackType(row.toPackType) }}</td><td class="numeric">{{ formatQuantity(row.toPackQty) }}</td>
            <td>{{ formatAction(row.eventAction) }}</td><td>{{ row.executor }}</td><td>{{ formatDate(row.processDate) }}</td>
          </tr>
          <tr v-if="rows && rows.length === 0"><td colspan="16" class="rt310__empty">查無符合條件的包裝歷程。</td></tr>
          <tr v-if="rows === null && !loading"><td colspan="16" class="rt310__empty">輸入條件後查詢；結果會顯示在此處。</td></tr>
          <tr v-if="loading"><td colspan="16" class="rt310__empty">正在讀取正式資料…</td></tr>
        </tbody>
      </table>
    </div>
  </section>
</template>

<style scoped>
.rt310{box-sizing:border-box;display:flex;min-height:0;height:100%;flex-direction:column;gap:9px;padding:12px;background:#f7f5ee;color:var(--ink,#26251f);font:inherit}
.rt310__header{display:flex;align-items:center;justify-content:space-between;gap:12px}.rt310__header h1{margin:0;font-size:1.2rem}.rt310__eyebrow{margin:0 0 3px;color:var(--muted,#777366);font-size:.76rem;letter-spacing:.05em}
.rt310__notice{min-height:1.4em;margin:0;color:var(--muted,#625f54)}.rt310__filters{display:flex;flex-wrap:wrap;align-items:end;gap:8px;padding:10px;border:1px solid #cbc7b8;background:#fffefa}.rt310__filters label{display:grid;min-width:150px;gap:4px;font-size:.82rem}.rt310__filters input:not([type=checkbox]){box-sizing:border-box;min-height:30px;padding:4px 7px;border:1px solid #aaa696;border-radius:2px;background:#fff;color:inherit;font:inherit}.rt310__filters .rt310__date-toggle{display:flex;min-width:auto;align-items:center;gap:6px;min-height:30px}.rt310__actions{display:flex;gap:6px}
.rt310__button{min-height:30px;padding:4px 10px;border:1px solid #615e52;border-radius:3px;background:#fff;color:inherit;font:inherit;cursor:pointer}.rt310__button--primary{background:#3b3930;color:#fff}.rt310__button:disabled{cursor:wait;opacity:.55}.rt310__limit{margin:0;color:var(--muted,#777366);font-size:.78rem}.rt310__table-wrap{min-height:0;flex:1;overflow:auto;border:1px solid #cbc7b8;background:#fffefa}.rt310 table{width:100%;min-width:1780px;border-collapse:collapse;font-size:.82rem}.rt310 th,.rt310 td{padding:6px 8px;border-bottom:1px solid #e1ded4;text-align:left;white-space:nowrap}.rt310 th{position:sticky;top:0;z-index:1;background:#ece9de}.rt310 .numeric{text-align:right;font-variant-numeric:tabular-nums}.rt310__empty{text-align:center!important;color:var(--muted,#777366);padding:24px!important}
</style>
