<script setup lang="ts">
import { computed, onUnmounted, ref, watch } from 'vue'

type QcResult = -1 | 0 | 1
type ApiHeader = {
  qcListSerial: string
  equipmentNo: string
  qcListNo: string
  lotSerial: string | null
  logGroupSerial: string | null
  qcResult: number
  description: string | null
  creator: string | null
  createDate: string | null
  reviser: string | null
  reviseDate: string | null
}
type ApiDetail = {
  qcListSerial: string
  qcItem: string
  qcOrder: number
  inputDataCount: number
  type: number | null
  inputValue: string | null
  d01: string | null
  d02: string | null
  d03: string | null
  d04: string | null
  d05: string | null
  d06: string | null
  d07: string | null
  d08: string | null
  d09: string | null
  d10: string | null
  stdValue: string | null
  miniValue: string | null
  maxiValue: string | null
  qcResult: number
}
type Header = Omit<ApiHeader, 'qcResult'> & { qcResult: QcResult; stored: true }
type Detail = Omit<ApiDetail, 'qcResult'> & { qcResult: QcResult; readings: string[] }

const props = defineProps<{ apiBaseUrl: string }>()
const emit = defineEmits<{ close: [] }>()
const pageSize = 100
const equipmentNo = ref('')
const startEnabled = ref(false)
const endEnabled = ref(false)
const startDate = ref(nowInputValue())
const endDate = ref(nowInputValue())
const headers = ref<Header[]>([])
const details = ref<Detail[]>([])
const selectedSerial = ref('')
const page = ref(1)
const hasMore = ref(false)
const queried = ref(false)
const loading = ref(false)
const detailLoading = ref(false)
const errorText = ref('')
const message = ref('輸入 Equipment No，或同時勾選起訖日期，再按 Query。正式資料為唯讀。')
let headerEpoch = 0
let detailEpoch = 0

const selectedHeader = computed(() => headers.value.find(item => item.qcListSerial === selectedSerial.value) ?? null)
const sampleColumns = computed(() => {
  const count = Math.max(0, ...details.value.map(item => item.inputDataCount || 0))
  return count > 1 ? Array.from({ length: Math.min(10, count) }, (_, index) => index) : []
})

onUnmounted(() => { headerEpoch += 1; detailEpoch += 1 })
watch(() => props.apiBaseUrl, () => {
  headerEpoch += 1
  detailEpoch += 1
  loading.value = false
  detailLoading.value = false
  headers.value = []
  details.value = []
  selectedSerial.value = ''
  page.value = 1
  hasMore.value = false
  queried.value = false
  errorText.value = ''
  message.value = 'API 位址已變更；請重新查詢。'
})

function nowInputValue(): string {
  const now = new Date()
  const pad = (value: number) => String(value).padStart(2, '0')
  return `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}T${pad(now.getHours())}:${pad(now.getMinutes())}:${pad(now.getSeconds())}`
}

function apiUrl(path = '', params: Record<string, string | number> = {}): URL {
  const base = props.apiBaseUrl.trim()
  if (!base) throw new Error('目前環境尚未設定 API 位址。')
  const url = new URL(base, window.location.origin)
  if (url.protocol !== 'https:' && url.hostname !== 'localhost' && url.hostname !== '127.0.0.1')
    throw new Error('API 連線必須使用 HTTPS。')
  url.pathname = `${url.pathname.replace(/\/+$/, '')}/api/wip/equipment-qc-list-logs${path}`
  url.search = ''
  Object.entries(params).forEach(([key, value]) => url.searchParams.set(key, String(value)))
  return url
}

function dateParam(value: string): string | null {
  const match = value.match(/^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2})(?::(\d{2}))?$/)
  if (!match) return null
  const [year, month, day, hour, minute, second] = match.slice(1).map((item, index) => Number(item ?? (index === 5 ? '0' : '')))
  const check = new Date(Date.UTC(year, month - 1, day, hour, minute, second))
  if (check.getUTCFullYear() !== year || check.getUTCMonth() !== month - 1 || check.getUTCDate() !== day || check.getUTCHours() !== hour || check.getUTCMinutes() !== minute || check.getUTCSeconds() !== second)
    return null
  const normalized = `${match[1]}-${match[2]}-${match[3]}T${match[4]}:${match[5]}:${match[6] ?? '00'}`
  return `${normalized}+08:00`
}

function errorForStatus(status: number, detail?: string): string {
  if (status === 400) return detail || '查詢條件無效；請指定 Equipment No，或完整的起迄日期。'
  if (status === 401) return '登入狀態已失效，請重新登入後再查詢。'
  if (status === 404) return detail || '找不到指定的設備點檢單。'
  if (status === 503) return detail || '點檢歷程來源尚未就緒，請稍後重試。'
  return detail || `查詢失敗（HTTP ${status}）。`
}

async function getJson<T>(url: URL): Promise<{ value: T; response: Response }> {
  const response = await fetch(url, {
    method: 'GET', credentials: 'include', cache: 'no-store', headers: { Accept: 'application/json' },
  })
  const body = await response.json().catch(() => null) as unknown
  if (!response.ok) {
    const problem = body && typeof body === 'object' ? body as { detail?: string; title?: string } : null
    throw new Error(errorForStatus(response.status, problem?.detail || problem?.title))
  }
  return { value: body as T, response }
}

function resultCode(value: number): QcResult {
  return value === 0 ? 0 : value === 1 ? 1 : -1
}

function mapDetail(item: ApiDetail): Detail {
  return {
    ...item,
    qcResult: resultCode(item.qcResult),
    readings: [item.d01, item.d02, item.d03, item.d04, item.d05, item.d06, item.d07, item.d08, item.d09, item.d10].map(value => value ?? ''),
  }
}

function formatDate(value: string | null): string {
  return value?.replace('T', ' ').replace(/\.\d+$/, '') ?? ''
}

function statusLabel(value: QcResult): string { return value === -1 ? 'N/A' : value === 0 ? 'OK' : 'NG' }
function typeLabel(value: number | null): string {
  return value === 0 ? '標準值' : value === 1 ? '範圍' : value === 2 ? '顯示訊息' : value === 3 ? '輸入資料' : value == null ? '' : String(value)
}

function clearSelection(): void {
  detailEpoch += 1
  details.value = []
  selectedSerial.value = ''
  detailLoading.value = false
}

async function query(targetPage = 1): Promise<void> {
  const epoch = ++headerEpoch
  loading.value = false
  errorText.value = ''
  headers.value = []
  hasMore.value = false
  page.value = targetPage
  queried.value = false
  clearSelection()
  message.value = ''
  const normalizedEquipment = equipmentNo.value.trim().toUpperCase()
  equipmentNo.value = normalizedEquipment
  const from = startEnabled.value ? dateParam(startDate.value) : null
  const to = endEnabled.value ? dateParam(endDate.value) : null
  if (startEnabled.value && !from) { errorText.value = '請確認有效的 Start Date。'; return }
  if (endEnabled.value && !to) { errorText.value = '請確認有效的 End Date。'; return }
  if (from && to && from > to) { errorText.value = 'Start Date 不可晚於 End Date。'; return }
  if (!normalizedEquipment && (!from || !to)) {
    errorText.value = '請輸入 Equipment No，或同時勾選 Start Date 與 End Date。'
    message.value = ''
    return
  }

  loading.value = true
  message.value = '正在查詢正式點檢歷程…'
  try {
    const params: Record<string, string | number> = { page: targetPage, pageSize }
    if (normalizedEquipment) params.equipmentNo = normalizedEquipment
    if (from) params.startDate = from
    if (to) params.endDate = to
    const { value, response } = await getJson<ApiHeader[]>(apiUrl('', params))
    if (epoch !== headerEpoch) return
    if (!Array.isArray(value)) throw new Error('API 回傳格式不符，請聯絡系統管理員。')
    headers.value = value.map(item => ({ ...item, qcResult: resultCode(item.qcResult), stored: true }))
    page.value = Number(response.headers.get('X-Page')) || targetPage
    hasMore.value = response.headers.get('X-Has-More')?.toLowerCase() === 'true'
    queried.value = true
    message.value = headers.value.length ? `查詢完成：第 ${page.value} 頁，本頁 ${headers.value.length} 筆。` : '查無符合條件的點檢歷程。'
    if (headers.value[0]) await selectHeader(headers.value[0])
  } catch (cause) {
    if (epoch !== headerEpoch) return
    errorText.value = cause instanceof Error ? cause.message : '查詢失敗，請稍後重試。'
    message.value = ''
  } finally {
    if (epoch === headerEpoch) loading.value = false
  }
}

async function selectHeader(row: Header): Promise<void> {
  selectedSerial.value = row.qcListSerial
  errorText.value = ''
  const epoch = ++detailEpoch
  details.value = []
  detailLoading.value = true
  try {
    const { value } = await getJson<ApiDetail[]>(apiUrl(`/${encodeURIComponent(row.qcListSerial)}/details`))
    if (epoch !== detailEpoch || selectedSerial.value !== row.qcListSerial) return
    if (!Array.isArray(value)) throw new Error('API 回傳明細格式不符，請聯絡系統管理員。')
    details.value = value.map(mapDetail)
  } catch (cause) {
    if (epoch !== detailEpoch) return
    errorText.value = cause instanceof Error ? cause.message : '點檢明細查詢失敗，請稍後重試。'
  } finally {
    if (epoch === detailEpoch) detailLoading.value = false
  }
}
</script>

<template>
  <section class="wp306-api" aria-label="設備點檢歷程">
    <p class="wp306-api__notice" role="status" aria-live="polite">{{ errorText || message }}</p>
    <fieldset class="query-frame">
      <legend>Query</legend>
      <div class="query-grid">
        <label for="wp306-api-equipment">Equipment No</label>
        <div class="lookup-row"><input id="wp306-api-equipment" v-model="equipmentNo" class="mes-input" maxlength="50" autocomplete="off" :disabled="loading" @input="equipmentNo = equipmentNo.toUpperCase()" @keydown.enter.prevent="query(1)"></div>
        <label class="date-label"><span>Start Date</span><span class="date-control"><input v-model="startEnabled" type="checkbox" :disabled="loading"><input v-model="startDate" type="datetime-local" step="1" class="date-input" :disabled="loading || !startEnabled"></span></label>
        <label class="date-label"><span>End Date</span><span class="date-control"><input v-model="endEnabled" type="checkbox" :disabled="loading"><input v-model="endDate" type="datetime-local" step="1" class="date-input" :disabled="loading || !endEnabled"></span></label>
        <button type="button" class="mes-button query-button" :disabled="loading" @click="query(1)">{{ loading ? '查詢中…' : 'Query' }}</button>
      </div>
      <p class="scope-hint">可輸入精確設備編號；若未輸入設備編號，必須同時勾選開始與結束日期。日期時間使用台北時區，含起迄端點。</p>
    </fieldset>

    <div class="grid-panel header-panel">
      <div class="grid-toolbar"><span>設備點檢歷程</span><button type="button" class="mes-button" disabled title="WP305 正式寫入 API／授權尚未就緒">Edit</button></div>
      <div class="grid-scroll header-scroll">
        <table class="history-grid">
          <thead><tr><th>QCListSerial</th><th>EquipmentNo</th><th>QCListNo</th><th>LotSerial</th><th>LogGroupSerial</th><th>QCResult</th><th>Description</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th></tr></thead>
          <tbody>
            <tr v-for="row in headers" :key="row.qcListSerial" :class="{ selected: row.qcListSerial === selectedSerial }" tabindex="0" @click="selectHeader(row)" @keydown.enter.prevent="selectHeader(row)">
              <td>{{ row.qcListSerial }}</td><td>{{ row.equipmentNo }}</td><td>{{ row.qcListNo }}</td><td>{{ row.lotSerial || '' }}</td><td>{{ row.logGroupSerial || '' }}</td>
              <td :class="row.qcResult === 1 ? 'ng-text' : row.qcResult === 0 ? 'ok-text' : 'pending-text'">{{ statusLabel(row.qcResult) }}</td><td class="description-cell">{{ row.description || '' }}</td><td>{{ row.creator || '' }}</td><td>{{ formatDate(row.createDate) }}</td><td>{{ row.reviser || '' }}</td><td>{{ formatDate(row.reviseDate) }}</td>
            </tr>
            <tr v-if="headers.length === 0"><td colspan="11" class="empty-grid">{{ queried ? '查無資料' : '輸入條件後按 Query 查詢' }}</td></tr>
          </tbody>
        </table>
      </div>
      <div class="grid-footer">
        <span>{{ queried ? `第 ${page} 頁，本頁 ${headers.length} 筆` : '尚未查詢' }}</span>
        <div class="pagination"><button type="button" :disabled="loading || page <= 1 || !queried" @click="query(page - 1)">上一頁</button><button type="button" :disabled="loading || !hasMore" @click="query(page + 1)">下一頁</button></div>
      </div>
    </div>

    <div class="grid-panel detail-panel">
      <div class="grid-toolbar"><span>點檢明細　{{ selectedHeader?.qcListSerial || '' }}</span><span v-if="selectedHeader">QCResult：<strong :class="selectedHeader.qcResult === 1 ? 'ng-text' : selectedHeader.qcResult === 0 ? 'ok-text' : 'pending-text'">{{ statusLabel(selectedHeader.qcResult) }}</strong></span></div>
      <div class="grid-scroll detail-scroll">
        <table class="history-grid detail-grid">
          <thead><tr><th>QCItem</th><th>QCOrder</th><th>InputDataCount</th><th>Type</th><th>InputValue</th><th v-for="index in sampleColumns" :key="'d' + index">D{{ String(index + 1).padStart(2, '0') }}</th><th>StdValue</th><th>MiniValue</th><th>MaxiValue</th><th>QCResult</th></tr></thead>
          <tbody>
            <tr v-for="item in details" :key="item.qcOrder + '-' + item.qcItem">
              <td>{{ item.qcItem }}</td><td class="number-cell">{{ item.qcOrder }}</td><td class="number-cell">{{ item.inputDataCount }}</td><td>{{ typeLabel(item.type) }}</td><td>{{ item.inputValue || '' }}</td>
              <td v-for="index in sampleColumns" :key="item.qcOrder + '-d' + index">{{ item.readings[index] || '' }}</td>
              <td>{{ item.stdValue || '' }}</td><td>{{ item.miniValue || '' }}</td><td>{{ item.maxiValue || '' }}</td><td :class="item.qcResult === 1 ? 'ng-text' : item.qcResult === 0 ? 'ok-text' : 'pending-text'">{{ statusLabel(item.qcResult) }}</td>
            </tr>
            <tr v-if="!details.length"><td :colspan="9 + sampleColumns.length" class="empty-grid">{{ detailLoading ? '正在載入點檢明細…' : selectedHeader ? '此點檢單沒有明細。' : '選取上方點檢記錄以檢視明細。' }}</td></tr>
          </tbody>
        </table>
      </div>
    </div>
    <div class="page-actions"><span class="dev-caption">Production 登入保護唯讀；Edit 停用</span><button type="button" class="mes-button close-button" @click="emit('close')">Close</button></div>
  </section>
</template>

<style scoped>
.wp306-api{display:flex;min-height:0;height:100%;flex-direction:column;gap:8px;overflow:auto;color:#252525;font:inherit;font-size:13px}.wp306-api__notice{min-height:18px;margin:0;padding:7px 10px;border:1px solid #d5c9a7;border-radius:3px;background:#fff9e8;color:#655321}.query-frame{margin:0;border:1px solid #b9b9b9;background:#fff;padding:10px;min-width:0}.query-frame legend{padding:0 7px;font-size:14px;font-weight:600;color:#4d4d4d}.query-grid{display:grid;grid-template-columns:100px minmax(180px,1fr) minmax(250px,1fr) minmax(250px,1fr) 80px;gap:8px;align-items:center}.query-grid>label:first-child{text-align:right}.lookup-row{display:flex;gap:4px;align-items:center;min-width:0}.mes-input,.date-input{box-sizing:border-box;height:28px;min-width:0;padding:4px 7px;border:1px solid #888;background:#fff0b3;color:#222;border-radius:2px;font:inherit}.lookup-row .mes-input{width:100%}.mes-button{height:30px;padding:3px 12px;border:1px solid #b7b7b7;border-radius:3px;background:linear-gradient(#fff,#f1f1f1);color:#333;font:inherit;white-space:nowrap}.mes-button:disabled{opacity:.55;cursor:not-allowed}.date-label{display:flex;align-items:center;gap:8px;white-space:nowrap}.date-label>span:first-child{width:70px;text-align:right}.date-control{display:flex;align-items:center;gap:4px}.date-input{width:178px}.query-button{justify-self:end;min-width:76px}.scope-hint{margin:7px 0 0 108px;color:#777;font-size:12px}.grid-panel{border:1px solid #bcbcbc;background:#fff;min-width:0;padding:6px}.header-panel{height:260px;display:flex;flex-direction:column}.detail-panel{flex:1;min-height:210px;display:flex;flex-direction:column}.grid-toolbar{display:flex;align-items:center;justify-content:space-between;min-height:31px;padding:0 2px;color:#444;font-weight:600}.grid-toolbar .mes-button{height:27px}.grid-scroll{overflow:auto;border:1px solid #c6c6c6;min-width:0}.header-scroll,.detail-scroll{flex:1}.history-grid{border-collapse:collapse;width:100%;min-width:1450px;font-size:12px}.detail-grid{min-width:960px}.history-grid th{position:sticky;top:0;z-index:1;background:#438fca;color:#fff;border:1px solid #dedede;padding:6px 5px;text-align:left;white-space:nowrap;font-weight:600}.history-grid td{height:29px;padding:4px 5px;border:1px solid #d1d1d1;background:#fff1b5;white-space:nowrap}.history-grid tbody tr:nth-child(even) td{background:#ffeaa2}.history-grid tbody tr[tabindex]{cursor:pointer}.history-grid tbody tr.selected td{background:#ffe08a;outline:1px solid #d49a24;outline-offset:-1px}.history-grid .description-cell{max-width:230px;overflow:hidden;text-overflow:ellipsis}.ok-text{color:#23703b;font-weight:700}.ng-text{color:#b12720;font-weight:700}.pending-text{color:#8a6d3b;font-weight:700}.number-cell{text-align:right}.empty-grid{text-align:center!important;color:#777!important;background:#f8f8f8!important;padding:16px!important}.grid-footer{display:flex;justify-content:space-between;align-items:center;gap:12px;color:#777;padding:4px 2px 0;font-size:12px}.pagination{display:flex;gap:6px}.pagination button{height:26px;padding:2px 9px;border:1px solid #aaa;border-radius:3px;background:#fff;color:#333;font:inherit}.pagination button:disabled{opacity:.5;cursor:not-allowed}.page-actions{display:flex;align-items:center;justify-content:flex-end;gap:8px}.dev-caption{margin-right:auto;color:#777;font-size:12px}.close-button{min-width:84px}@media(max-width:1100px){.query-grid{grid-template-columns:100px minmax(200px,1fr) minmax(220px,1fr)}.query-button{grid-column:3;justify-self:end}.scope-hint{margin-left:0}.grid-panel{min-height:220px}}@media(max-width:760px){.query-grid{grid-template-columns:1fr}.query-grid>label:first-child{text-align:left}.date-label{justify-content:flex-start}.date-label>span:first-child{width:80px;text-align:left}.query-button{grid-column:auto;justify-self:stretch}.header-panel{height:300px}.page-actions{flex-wrap:wrap}.dev-caption{flex-basis:100%}}
</style>
