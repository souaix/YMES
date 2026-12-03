<script setup lang="ts">
import { computed, nextTick, onBeforeUnmount, reactive, ref, watch } from 'vue'

type ConsumeLog = {
  equipmentNo: string; consumeNo: string; consumeSeq: string; creator: string | null; createDate: string | null
  accQty: number | null; accPeriod: number | null
}
type Equipment = { equipmentNo: string; equipmentType: string; description: string | null; issueState?: number }
type ConsumeBasis = { equipmentType: string; consumeNo: string }
type SharedSnapshot = { version: number; statuses?: unknown[]; logs?: ConsumeLog[] }
type PickerMode = 'equipment' | 'consume' | null
const props = defineProps<{ apiBaseUrl?: string; currentUserNo?: string; developmentPreview?: boolean }>()
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview === true)
const sharedStorageKey = 'ymes.dev.wp303-consume-status.v1'
const apiPath = '/api/wip/equipment-consume-status-logs'
const pageSize = 50

const equipment: Equipment[] = [
  { equipmentNo: 'DEV-EQP-ETCH-01', equipmentType: 'DEV-ETCH', description: 'DEV 蝕刻設備 01', issueState: 2 },
  { equipmentNo: 'DEV-EQP-ETCH-02', equipmentType: 'DEV-ETCH', description: 'DEV 蝕刻設備 02', issueState: 2 },
  { equipmentNo: 'DEV-EQP-CMP-01', equipmentType: 'DEV-CMP', description: 'DEV CMP 設備 01', issueState: 2 },
]
const consumeBasis: ConsumeBasis[] = [
  { equipmentType: 'DEV-ETCH', consumeNo: 'DEV-ETCH-KIT' },
  { equipmentType: 'DEV-ETCH', consumeNo: 'DEV-ETCH-FILTER' },
  { equipmentType: 'DEV-CMP', consumeNo: 'DEV-CMP-PAD' },
]
const fixtureLogs: ConsumeLog[] = [
  { equipmentNo: 'DEV-EQP-ETCH-01', consumeNo: 'DEV-ETCH-KIT', consumeSeq: 'DEV-KIT-2026-000', creator: 'DEVUSER', createDate: '2026/11/01 08:15:00', accQty: 486, accPeriod: 702 },
  { equipmentNo: 'DEV-EQP-CMP-01', consumeNo: 'DEV-CMP-PAD', consumeSeq: 'DEV-PAD-2026-001', creator: 'DEVUSER', createDate: '2026/10/29 17:00:00', accQty: 975, accPeriod: 342.5 },
]

function readLogs(): ConsumeLog[] {
  if (!dev.value) return []
  try {
    const raw = window.localStorage.getItem(sharedStorageKey)
    if (raw) {
      const parsed = JSON.parse(raw) as SharedSnapshot
      if (parsed.version === 1 && Array.isArray(parsed.logs)) return parsed.logs.map(item => ({ ...item }))
    }
  } catch { /* fall back to fixed DEV history */ }
  return fixtureLogs.map(item => ({ ...item }))
}

function localDateTimeValue(date: Date): string {
  const pad = (value: number) => String(value).padStart(2, '0')
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}`
}

const allLogs = ref<ConsumeLog[]>(readLogs())
const results = ref<ConsumeLog[]>([])
const hasQueried = ref(false)
const queryError = ref('')
const loading = ref(false)
const page = ref(1)
const resultPageSize = ref(pageSize)
const hasMore = ref(false)
const pickerMode = ref<PickerMode>(null)
const pickerText = ref('')
const pickerPage = ref(1)
const pickerPageSize = ref(pageSize)
const pickerHasMore = ref(false)
const pickerLoading = ref(false)
const pickerError = ref('')
const equipmentOptions = ref<Equipment[]>([])
const consumeOptions = ref<ConsumeBasis[]>([])
const query = reactive({
  equipmentChecked: false,
  equipmentNo: '',
  consumeChecked: false,
  consumeNo: '',
  fromChecked: false,
  from: localDateTimeValue(new Date()),
  toChecked: false,
  to: localDateTimeValue(new Date()),
})
let queryEpoch = 0
let pickerEpoch = 0

const pickerEquipment = computed(() => (dev.value ? equipment : equipmentOptions.value)
  .filter(item => dev.value && item.issueState !== 2 ? false : true)
  .filter(item => dev.value && pickerText.value ? (item.equipmentNo + ' ' + item.equipmentType + ' ' + (item.description ?? '')).toLowerCase().includes(pickerText.value.toLowerCase()) : true)
  .sort((a, b) => a.equipmentType.localeCompare(b.equipmentType) || a.equipmentNo.localeCompare(b.equipmentNo)))
const pickerConsume = computed(() => (dev.value ? consumeBasis : consumeOptions.value)
  .filter(item => dev.value && pickerText.value ? (item.consumeNo + ' ' + item.equipmentType).toLowerCase().includes(pickerText.value.toLowerCase()) : true)
  .sort((a, b) => a.consumeNo.localeCompare(b.consumeNo) || a.equipmentType.localeCompare(b.equipmentType)))
const pickerTitle = computed(() => pickerMode.value === 'equipment' ? '選擇設備 (IssueState = 2)' : '選擇耗品 (ConsumeNo)')

onBeforeUnmount(() => { queryEpoch += 1; pickerEpoch += 1 })
watch(() => [props.apiBaseUrl, props.currentUserNo, dev.value], () => {
  queryEpoch += 1
  loading.value = false
  pickerEpoch += 1
  pickerLoading.value = false
  pickerMode.value = null
  pickerText.value = ''
  pickerPage.value = 1
  pickerPageSize.value = pageSize
  pickerError.value = ''
  pickerHasMore.value = false
  equipmentOptions.value = []
  consumeOptions.value = []
  results.value = []
  hasQueried.value = false
  page.value = 1
  resultPageSize.value = pageSize
  hasMore.value = false
  queryError.value = ''
  Object.assign(query, { equipmentChecked: false, equipmentNo: '', consumeChecked: false, consumeNo: '', fromChecked: false, from: localDateTimeValue(new Date()), toChecked: false, to: localDateTimeValue(new Date()) })
  allLogs.value = readLogs()
}, { flush: 'sync' })
watch(() => [query.equipmentChecked, query.equipmentNo, query.consumeChecked, query.consumeNo,
  query.fromChecked, query.from, query.toChecked, query.to], () => {
  queryEpoch += 1
  loading.value = false
  results.value = []
  hasQueried.value = false
  page.value = 1
  resultPageSize.value = pageSize
  hasMore.value = false
  queryError.value = ''
}, { flush: 'sync' })

function apiUrl(path: string, params: Record<string, string | number> = {}): URL {
  const base = (props.apiBaseUrl ?? '').trim()
  if (!base) throw new Error('目前環境尚未設定 API 位址。')
  const url = new URL(base, window.location.origin)
  if (url.protocol !== 'https:' && url.hostname !== 'localhost' && url.hostname !== '127.0.0.1')
    throw new Error('API 連線必須使用 HTTPS。')
  url.pathname = `${url.pathname.replace(/\/+$/, '')}${apiPath}${path}`
  url.search = ''
  Object.entries(params).forEach(([key, value]) => url.searchParams.set(key, String(value)))
  return url
}

function dateParam(value: string): string | null {
  const match = value.match(/^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2})(?::(\d{2}))?$/)
  if (!match) return null
  const year = Number(match[1]); const month = Number(match[2]); const day = Number(match[3])
  const hour = Number(match[4]); const minute = Number(match[5]); const second = Number(match[6] ?? '0')
  const check = new Date(Date.UTC(year, month - 1, day, hour, minute, second))
  if (check.getUTCFullYear() !== year || check.getUTCMonth() !== month - 1 || check.getUTCDate() !== day || check.getUTCHours() !== hour || check.getUTCMinutes() !== minute || check.getUTCSeconds() !== second)
    return null
  return `${match[1]}-${match[2]}-${match[3]}T${match[4]}:${match[5]}:${match[6] ?? '00'}+08:00`
}

function errorForStatus(status: number, detail?: string): string {
  if (status === 400) return detail || '查詢條件無效；請指定設備、耗品，或完整的起迄日期。'
  if (status === 401) return '登入狀態已失效，請重新登入後再查詢。'
  if (status === 404) return detail || '找不到符合條件的資料。'
  if (status === 503) return detail || '設備耗品歷程來源尚未就緒，請稍後重試。'
  return detail || `查詢失敗（HTTP ${status}）。`
}

async function getJson<T>(url: URL): Promise<{ value: T; response: Response }> {
  const response = await fetch(url, {
    method: 'GET', credentials: 'include', cache: 'no-store', headers: { Accept: 'application/json', 'Cache-Control': 'no-store' },
  })
  const body = await response.json().catch(() => null) as unknown
  if (!response.ok) {
    const problem = body && typeof body === 'object' ? body as { detail?: string; title?: string; message?: string } : null
    throw new Error(errorForStatus(response.status, problem?.detail || problem?.message || problem?.title))
  }
  return { value: body as T, response }
}

function pageHeaders(response: Response, requestedPage: number): { page: number; pageSize: number; hasMore: boolean } {
  return {
    page: Number(response.headers.get('X-Page')) || requestedPage,
    pageSize: Number(response.headers.get('X-Page-Size')) || pageSize,
    hasMore: response.headers.get('X-Has-More')?.toLowerCase() === 'true',
  }
}

function openPicker(mode: Exclude<PickerMode, null>): void {
  pickerEpoch += 1
  pickerLoading.value = false
  pickerMode.value = mode
  pickerText.value = ''
  pickerPage.value = 1
  pickerHasMore.value = false
  pickerError.value = ''
  equipmentOptions.value = []
  consumeOptions.value = []
  if (!dev.value) void loadPicker(1)
}
function closePicker(): void { pickerEpoch += 1; pickerLoading.value = false; pickerMode.value = null }
function chooseEquipment(item: Equipment): void {
  query.equipmentNo = item.equipmentNo
  query.equipmentChecked = true
  closePicker()
}
function chooseConsume(item: ConsumeBasis): void {
  query.consumeNo = item.consumeNo
  query.consumeChecked = true
  closePicker()
}
function toggleEquipment(): void { if (!query.equipmentChecked) query.equipmentNo = '' }
function toggleConsume(): void { if (!query.consumeChecked) query.consumeNo = '' }
function normalizeEquipment(): void { query.equipmentNo = query.equipmentNo.trim().toUpperCase() }

function runDevQuery(): void {
  const equipmentNo = query.equipmentChecked ? query.equipmentNo.trim().toUpperCase() : ''
  const consumeNo = query.consumeChecked ? query.consumeNo.trim() : ''
  const from = query.fromChecked && query.from ? new Date(query.from).getTime() : null
  const to = query.toChecked && query.to ? new Date(query.to).getTime() : null
  queryError.value = ''
  if (!equipmentNo && !consumeNo && (from === null || to === null)) {
    results.value = []
    hasQueried.value = false
    queryError.value = '請指定 Equipment No、Consume No，或同時指定 From Date 與 End Date。'
    return
  }
  if (from !== null && to !== null && from > to) {
    results.value = []
    hasQueried.value = false
    queryError.value = 'From Date 不可晚於 End Date。'
    return
  }
  results.value = allLogs.value.filter(item => {
    if (equipmentNo && item.equipmentNo.toUpperCase() !== equipmentNo) return false
    if (consumeNo && item.consumeNo !== consumeNo) return false
    const time = new Date(item.createDate ?? '').getTime()
    if (from !== null && Number.isFinite(from) && time < from) return false
    if (to !== null && Number.isFinite(to) && time > to) return false
    return true
  })
  page.value = 1
  hasMore.value = false
  hasQueried.value = true
}

async function runQuery(targetPage = 1): Promise<void> {
  if (dev.value) { runDevQuery(); return }
  loading.value = false
  results.value = []
  hasQueried.value = false
  hasMore.value = false
  page.value = targetPage
  queryError.value = ''
  const equipmentNo = query.equipmentChecked ? query.equipmentNo.trim().toUpperCase() : ''
  const consumeNo = query.consumeChecked ? query.consumeNo.trim() : ''
  query.equipmentNo = query.equipmentChecked ? equipmentNo : query.equipmentNo
  const epoch = ++queryEpoch
  const from = query.fromChecked ? dateParam(query.from) : null
  const to = query.toChecked ? dateParam(query.to) : null
  if (query.fromChecked && !from) { queryError.value = '請確認有效的 From Date。'; return }
  if (query.toChecked && !to) { queryError.value = '請確認有效的 End Date。'; return }
  if (from && to && from > to) { queryError.value = 'From Date 不可晚於 End Date。'; return }
  if (!equipmentNo && !consumeNo && (!from || !to)) {
    queryError.value = '請指定 Equipment No、Consume No，或同時指定 From Date 與 End Date。'
    return
  }

  const params: Record<string, string | number> = { page: targetPage, pageSize }
  if (equipmentNo) params.equipmentNo = equipmentNo
  if (consumeNo) params.consumeNo = consumeNo
  if (from) params.startTime = from
  if (to) params.endTime = to
  loading.value = true
  try {
    const { value, response } = await getJson<ConsumeLog[]>(apiUrl('', params))
    await nextTick()
    if (epoch !== queryEpoch) return
    if (!Array.isArray(value)) throw new Error('API 回傳格式不符，請聯絡系統管理員。')
    results.value = value
    const metadata = pageHeaders(response, targetPage)
    page.value = metadata.page
    resultPageSize.value = metadata.pageSize
    hasMore.value = metadata.hasMore
    hasQueried.value = true
  } catch (cause) {
    await nextTick()
    if (epoch !== queryEpoch) return
    queryError.value = cause instanceof Error ? cause.message : '查詢失敗，請稍後重試。'
  } finally {
    if (epoch === queryEpoch) loading.value = false
  }
}

async function loadPicker(targetPage = 1): Promise<void> {
  if (!pickerMode.value || dev.value) return
  const epoch = ++pickerEpoch
  pickerLoading.value = true
  pickerError.value = ''
  pickerPage.value = targetPage
  const path = pickerMode.value === 'equipment' ? '/lookups/equipment' : '/lookups/consumables'
  const params: Record<string, string | number> = { page: targetPage, pageSize }
  if (pickerText.value.trim()) params.keyword = pickerText.value.trim()
  if (pickerMode.value === 'equipment') equipmentOptions.value = []
  else consumeOptions.value = []
  try {
    if (pickerMode.value === 'equipment') {
      const { value, response } = await getJson<Equipment[]>(apiUrl(path, params))
      await nextTick()
      if (epoch !== pickerEpoch) return
      if (!Array.isArray(value)) throw new Error('設備查找回傳格式不符，請聯絡系統管理員。')
      equipmentOptions.value = value
      const metadata = pageHeaders(response, targetPage)
      pickerPage.value = metadata.page
      pickerPageSize.value = metadata.pageSize
      pickerHasMore.value = metadata.hasMore
    } else {
      const { value, response } = await getJson<ConsumeBasis[]>(apiUrl(path, params))
      await nextTick()
      if (epoch !== pickerEpoch) return
      if (!Array.isArray(value)) throw new Error('耗品查找回傳格式不符，請聯絡系統管理員。')
      consumeOptions.value = value
      const metadata = pageHeaders(response, targetPage)
      pickerPage.value = metadata.page
      pickerPageSize.value = metadata.pageSize
      pickerHasMore.value = metadata.hasMore
    }
  } catch (cause) {
    await nextTick()
    if (epoch !== pickerEpoch) return
    pickerError.value = cause instanceof Error ? cause.message : '查找失敗，請稍後重試。'
  } finally {
    if (epoch === pickerEpoch) pickerLoading.value = false
  }
}

function searchPicker(): void { if (!dev.value) void loadPicker(1) }
function formatDate(value: string | null): string { return value?.replace('T', ' ').replace(/\.\d+$/, '') ?? '' }
</script>

<template>
  <section class="consume-log-page" aria-label="設備耗品歷程">
    <p v-if="!dev && loading" class="query-status" role="status">正在查詢正式設備耗品歷程…</p>
    <fieldset class="query-box" :disabled="loading">
      <legend>Query</legend>
      <div class="filter-row">
        <label class="check-filter"><input v-model="query.equipmentChecked" type="checkbox" @change="toggleEquipment">Equipment No</label>
        <input v-model="query.equipmentNo" class="query-input equipment-input" aria-label="Equipment No" @blur="normalizeEquipment" @keydown.enter.prevent="runQuery(1)">
        <button class="lookup-button" type="button" aria-label="選擇設備" :disabled="loading" @click="openPicker('equipment')">...</button>
        <label class="check-filter consume-check"><input v-model="query.consumeChecked" type="checkbox" @change="toggleConsume">Consume No</label>
        <input v-model="query.consumeNo" class="query-input consume-input" aria-label="Consume No" @keydown.enter.prevent="runQuery(1)">
        <button class="lookup-button" type="button" aria-label="選擇耗品" :disabled="loading" @click="openPicker('consume')">...</button>
      </div>
      <div class="filter-row date-row">
        <label class="check-filter date-filter"><input v-model="query.fromChecked" type="checkbox">From Date</label>
        <input v-model="query.from" type="datetime-local" step="1" class="query-input date-input" aria-label="From Date">
        <label class="check-filter end-filter"><input v-model="query.toChecked" type="checkbox">End Date</label>
        <input v-model="query.to" type="datetime-local" step="1" class="query-input date-input" aria-label="End Date">
        <button class="query-button primary-button" type="button" :disabled="loading" @click="runQuery(1)">Query</button>
      </div>
    </fieldset>
    <p v-if="queryError" class="query-error" role="alert">{{ queryError }}</p>

    <section class="grid-panel" aria-label="耗品更換紀錄清單">
      <div class="table-wrap"><table class="log-grid">
        <thead><tr><th>EquipmentNo</th><th>ConsumeNo</th><th>ConsumeSeq</th><th class="numeric">AccQty</th><th class="numeric">AccPeriod</th><th>Creator</th><th>CreateDate</th></tr></thead>
        <tbody>
          <tr v-for="(row, index) in results" :key="row.equipmentNo + '\u0000' + row.consumeNo + '\u0000' + row.consumeSeq + '\u0000' + index">
            <td>{{ row.equipmentNo }}</td><td>{{ row.consumeNo }}</td><td>{{ row.consumeSeq }}</td><td class="numeric">{{ row.accQty ?? '' }}</td><td class="numeric">{{ row.accPeriod == null ? '' : Number(row.accPeriod).toFixed(2) }}</td><td>{{ row.creator ?? '' }}</td><td>{{ formatDate(row.createDate) }}</td>
          </tr>
          <tr v-if="hasQueried && results.length === 0"><td colspan="7" class="empty-state">查無符合條件的耗品歷程</td></tr>
          <tr v-if="!hasQueried"><td colspan="7" class="empty-state">設定查詢條件後按 Query。{{ dev ? 'DEV 假資料預覽。' : '正式查詢為唯讀。' }}</td></tr>
        </tbody>
      </table></div>
      <div class="grid-footer">
        <span>{{ hasQueried ? (dev ? '資料總筆數 ' + results.length : '第 ' + page + ' 頁，本頁 ' + results.length + ' 筆（每頁 ' + resultPageSize + '）') : '尚未查詢' }}</span>
        <div v-if="!dev && hasQueried" class="page-actions"><button type="button" :disabled="loading || page <= 1" @click="runQuery(page - 1)">上一頁</button><button type="button" :disabled="loading || !hasMore" @click="runQuery(page + 1)">下一頁</button></div>
        <span class="hint">{{ dev ? 'DEV 假資料；與 WP303 重置歷程共用' : '登入保護的唯讀資料' }}</span>
      </div>
    </section>

    <div class="footer-actions"><button type="button" @click="emit('close')">Close (&amp;X)</button></div>

    <div v-if="pickerMode" class="modal-backdrop" role="presentation" @click.self="closePicker">
      <section class="picker-dialog" role="dialog" aria-modal="true" aria-labelledby="wp304-picker-title">
        <h2 id="wp304-picker-title">{{ pickerTitle }}</h2>
        <div class="picker-search"><label>搜尋<input v-model="pickerText" class="query-input" autocomplete="off" @keydown.enter.prevent="searchPicker"></label><button v-if="!dev" type="button" :disabled="pickerLoading" @click="searchPicker">查詢</button></div>
        <p v-if="pickerLoading" class="picker-message" role="status">正在查找…</p>
        <p v-if="pickerError" class="picker-error" role="alert">{{ pickerError }}</p>
        <div class="picker-list">
          <template v-if="pickerMode === 'equipment'">
            <button v-for="item in pickerEquipment" :key="item.equipmentNo" type="button" :disabled="pickerLoading" @click="chooseEquipment(item)"><strong>{{ item.equipmentNo }}</strong><span>{{ item.equipmentType }}　{{ item.description ?? '' }}</span></button>
            <p v-if="!pickerLoading && !pickerError && pickerEquipment.length === 0" class="empty-state">沒有符合條件的啟用設備</p>
          </template>
          <template v-else>
            <button v-for="item in pickerConsume" :key="item.equipmentType + '\u0000' + item.consumeNo" type="button" :disabled="pickerLoading" @click="chooseConsume(item)"><strong>{{ item.consumeNo }}</strong><span>{{ item.equipmentType }}</span></button>
            <p v-if="!pickerLoading && !pickerError && pickerConsume.length === 0" class="empty-state">沒有符合條件的耗品</p>
          </template>
        </div>
        <div v-if="!dev" class="dialog-pager"><span>第 {{ pickerPage }} 頁，每頁 {{ pickerPageSize }} 筆</span><button type="button" :disabled="pickerLoading || pickerPage <= 1" @click="loadPicker(pickerPage - 1)">上一頁</button><button type="button" :disabled="pickerLoading || !pickerHasMore" @click="loadPicker(pickerPage + 1)">下一頁</button></div>
        <div class="dialog-actions"><button type="button" @click="closePicker">Close</button></div>
      </section>
    </div>
  </section>
</template>

<style scoped>
.consume-log-page { height: 100%; min-height: 0; display: flex; flex-direction: column; gap: 6px; padding: 12px; color: #292929; background: #fff; overflow: auto; }
.query-box { flex: 0 0 auto; min-height: 81px; margin: 0; border: 1px solid #aaa; padding: 5px 10px 7px; }
.query-error, .picker-error { flex: 0 0 auto; margin: 0; color: #a33; font-size: 13px; }
.query-status, .picker-message { flex: 0 0 auto; margin: 0; color: #555; font-size: 13px; }
.query-box legend { padding: 0 5px; color: #444; font-weight: 600; }
.filter-row { display: flex; align-items: center; gap: 6px; min-height: 30px; }
.check-filter { min-width: 116px; display: flex; align-items: center; gap: 5px; white-space: nowrap; }
.check-filter input { accent-color: #72590d; }
.consume-check { min-width: 100px; margin-left: 12px; }
.query-input { height: 27px; min-width: 0; border: 1px solid #929292; border-radius: 0; padding: 3px 6px; color: #292929; background: #fff; font: inherit; }
.query-input:focus { outline: 2px solid #c99a30; }
.equipment-input, .consume-input { width: 120px; }
.lookup-button { width: 25px; min-height: 26px; padding: 1px 3px; }
button { min-height: 30px; border: 1px solid #aaa; border-radius: 3px; padding: 4px 9px; color: #333; background: #f8f8f8; font: inherit; white-space: nowrap; cursor: pointer; }
.primary-button { border-color: #d58b16; color: #fff; background: #f59a18; }
.date-row { margin-top: 3px; }
.date-filter { min-width: 116px; padding-left: 17px; }
.end-filter { min-width: 100px; margin-left: 12px; }
.date-input { width: 176px; }
.query-button { min-width: 80px; margin-left: auto; }
.grid-panel { flex: 1 1 auto; min-height: 0; display: flex; flex-direction: column; border: 1px solid #aaa; }
.table-wrap { min-height: 0; flex: 1 1 auto; overflow: auto; }
.log-grid { width: 100%; border-collapse: collapse; font-size: 12px; }
.log-grid th { position: sticky; top: 0; z-index: 1; padding: 7px 6px; border: 1px solid #c5c5c5; color: #303030; background: #e8e8e8; text-align: left; white-space: nowrap; }
.log-grid td { padding: 6px; border: 1px solid #d1d1d1; background: #fff0ad; white-space: nowrap; }
.numeric { text-align: right; }
.empty-state { padding: 14px !important; color: #777; text-align: center; background: #fafafa !important; }
.grid-footer { display: flex; align-items: center; justify-content: space-between; gap: 8px; padding: 4px 7px; border-top: 1px solid #bbb; color: #666; font-size: 11px; }
.page-actions, .dialog-pager { display: flex; align-items: center; gap: 5px; }
.page-actions button, .dialog-pager button { min-height: 24px; padding: 2px 7px; font-size: 11px; }
button:disabled { cursor: not-allowed; opacity: .55; }
.hint { margin-left: auto; }
.footer-actions { display: flex; justify-content: flex-end; }
.footer-actions button { min-width: 80px; }
.modal-backdrop { position: fixed; inset: 0; z-index: 1000; display: grid; place-items: center; padding: 16px; background: rgb(0 0 0 / 34%); }
.picker-dialog { width: min(560px, 100%); max-height: min(86vh, 680px); overflow: auto; border: 1px solid #aaa; border-radius: 4px; padding: 14px; background: #fff; box-shadow: 0 8px 30px rgb(0 0 0 / 20%); }
.picker-dialog h2 { margin: 0 0 12px; font-size: 17px; }
.picker-search { display: flex; align-items: end; gap: 8px; margin-bottom: 9px; }
.picker-search label { flex: 1; display: grid; grid-template-columns: 70px minmax(0, 1fr); align-items: center; gap: 8px; }
.picker-search .query-input { width: 100%; }
.picker-list { max-height: 55vh; overflow: auto; display: flex; flex-direction: column; gap: 5px; }
.picker-list button { display: flex; justify-content: space-between; gap: 10px; text-align: left; }
.picker-list span { color: #666; }
.dialog-actions { display: flex; justify-content: flex-end; margin-top: 11px; }
.dialog-pager { justify-content: flex-end; margin-top: 9px; color: #666; font-size: 12px; }
@media (max-width: 860px) {
  .consume-log-page { height: auto; min-height: 100%; }
  .query-box { padding-bottom: 10px; }
  .filter-row { flex-wrap: wrap; margin: 4px 0; }
  .consume-check, .end-filter { margin-left: 0; }
  .date-row { gap: 7px; }
  .date-filter { padding-left: 0; }
  .date-input { width: 190px; }
  .query-button { margin-left: 0; }
}
</style>
