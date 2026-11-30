<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref, watch } from 'vue'

type Equipment = { equipmentNo: string; equipmentType: string; equipmentName: string | null }
type Consumable = {
  equipmentType: string
  consumeNo: string
  quantity: number
  toleranceQty: number
  period: number
  tolerancePeriod: number
}
type ConsumeStatus = {
  equipmentNo: string
  consumeNo: string
  consumeSeq: string
  curQty: number
  curPeriod: number
  creator: string | null
  createDate: string | null
  revisor: string | null
  reviseDate: string | null
}
type PickerMode = 'equipment' | 'consumables' | null

const props = defineProps<{ apiBaseUrl: string }>()
const emit = defineEmits<{ close: [] }>()
const endpoint = '/api/wip/equipment-consume-status'
const pageSize = 50
const rows = ref<ConsumeStatus[]>([])
const page = ref(1)
const hasMore = ref(false)
const totalCount = ref<number | null>(null)
const loading = ref(false)
const errorText = ref('')
const selectedKey = ref('')
const selectedEquipment = ref<Equipment | null>(null)
const pickerMode = ref<PickerMode>(null)
const pickerKeyword = ref('')
const pickerAppliedKeyword = ref('')
const pickerKeywordChanged = computed(() => pickerKeyword.value.trim() !== pickerAppliedKeyword.value)
const pickerPage = ref(1)
const pickerHasMore = ref(false)
const pickerLoading = ref(false)
const pickerError = ref('')
const equipmentRows = ref<Equipment[]>([])
const consumables = ref<Consumable[]>([])
const listEpoch = ref(0)
const pickerEpoch = ref(0)
const selectedRow = computed(() => rows.value.find(item => keyOf(item) === selectedKey.value) ?? null)
const pickerTitle = computed(() => pickerMode.value === 'equipment' ? '選擇設備（IssueState = 2）' : '設備耗品定義（唯讀）')

onMounted(() => { void loadPage(1) })
onUnmounted(() => { listEpoch.value += 1; pickerEpoch.value += 1 })
watch(() => props.apiBaseUrl, () => {
  listEpoch.value += 1
  pickerEpoch.value += 1
  loading.value = false
  pickerLoading.value = false
  rows.value = []
  selectedKey.value = ''
  selectedEquipment.value = null
  equipmentRows.value = []
  consumables.value = []
  pickerMode.value = null
  page.value = 1
  hasMore.value = false
  totalCount.value = null
  errorText.value = 'API 環境已變更，請重新載入設備耗品資料。'
  pickerError.value = ''
})

function keyOf(row: Pick<ConsumeStatus, 'equipmentNo' | 'consumeNo'>): string {
  return `${row.equipmentNo}\u0000${row.consumeNo}`
}

function apiUrl(path: string, params: Record<string, string | number> = {}): URL {
  const base = props.apiBaseUrl.trim()
  if (!base) throw new Error('目前環境尚未設定 API 位址。')
  const url = new URL(base, window.location.origin)
  if (url.protocol !== 'https:' && url.hostname !== 'localhost' && url.hostname !== '127.0.0.1')
    throw new Error('API 連線必須使用 HTTPS。')
  url.pathname = `${url.pathname.replace(/\/+$/, '')}${endpoint}${path}`
  url.search = ''
  Object.entries(params).forEach(([key, value]) => url.searchParams.set(key, String(value)))
  return url
}

function statusError(status: number, detail?: string): string {
  if (status === 400) return detail || '查詢條件無效，請重新確認設備耗品條件。'
  if (status === 401) return '登入狀態已失效，請重新登入後再查詢。'
  if (status === 404) return detail || '找不到指定設備或耗品定義。'
  if (status === 409) return detail || '資料狀態已變更，請重新載入。'
  if (status === 413) return detail || '查詢範圍超出允許上限。'
  if (status === 503) return detail || '設備耗品服務尚未就緒，請稍後重試。'
  return detail || `查詢失敗（HTTP ${status}）。`
}

async function getJson<T>(url: URL): Promise<{ value: T; response: Response }> {
  const response = await fetch(url, {
    method: 'GET', credentials: 'include', cache: 'no-store',
    headers: { Accept: 'application/json', 'Cache-Control': 'no-store' },
  })
  const body = await response.json().catch(() => null) as unknown
  if (!response.ok) {
    const problem = body && typeof body === 'object' ? body as { detail?: string; title?: string; message?: string } : null
    throw new Error(statusError(response.status, problem?.detail || problem?.message || problem?.title))
  }
  return { value: body as T, response }
}

function pageInfo(response: Response, requestedPage: number): { page: number; pageSize: number; hasMore: boolean } {
  return {
    page: Number(response.headers.get('X-Page')) || requestedPage,
    pageSize: Number(response.headers.get('X-Page-Size')) || pageSize,
    hasMore: response.headers.get('X-Has-More')?.toLowerCase() === 'true',
  }
}

async function loadPage(targetPage = 1): Promise<void> {
  const epoch = ++listEpoch.value
  loading.value = true
  errorText.value = ''
  try {
    const { value, response } = await getJson<ConsumeStatus[]>(apiUrl('', { page: targetPage, pageSize }))
    if (epoch !== listEpoch.value) return
    if (!Array.isArray(value)) throw new Error('設備耗品現況回傳格式不符。')
    rows.value = value
    const info = pageInfo(response, targetPage)
    page.value = info.page
    hasMore.value = info.hasMore
    const count = Number(response.headers.get('X-Total-Count'))
    totalCount.value = Number.isFinite(count) && count >= 0 ? count : null
    selectedKey.value = ''
  } catch (cause) {
    if (epoch === listEpoch.value) errorText.value = cause instanceof Error ? cause.message : '設備耗品現況查詢失敗。'
  } finally {
    if (epoch === listEpoch.value) loading.value = false
  }
}

function openEquipmentPicker(): void {
  pickerMode.value = 'equipment'
  pickerKeyword.value = ''
  pickerAppliedKeyword.value = ''
  pickerError.value = ''
  void loadEquipment(1)
}

function openConsumableLookup(): void {
  if (!selectedEquipment.value) return
  pickerMode.value = 'consumables'
  pickerKeyword.value = ''
  pickerAppliedKeyword.value = ''
  pickerError.value = ''
  void loadConsumables(1)
}

async function loadEquipment(targetPage = 1): Promise<void> {
  const epoch = ++pickerEpoch.value
  pickerLoading.value = true
  pickerError.value = ''
  pickerPage.value = targetPage
  pickerHasMore.value = false
  equipmentRows.value = []
  try {
    const params: Record<string, string | number> = { page: targetPage, pageSize }
    if (pickerAppliedKeyword.value) params.keyword = pickerAppliedKeyword.value
    const { value, response } = await getJson<Equipment[]>(apiUrl('/lookups/equipment', params))
    if (epoch !== pickerEpoch.value) return
    if (!Array.isArray(value)) throw new Error('設備查找回傳格式不符。')
    equipmentRows.value = value
    const info = pageInfo(response, targetPage)
    pickerPage.value = info.page
    pickerHasMore.value = info.hasMore
  } catch (cause) {
    if (epoch === pickerEpoch.value) pickerError.value = cause instanceof Error ? cause.message : '設備查找失敗。'
  } finally {
    if (epoch === pickerEpoch.value) pickerLoading.value = false
  }
}

async function loadConsumables(targetPage = 1): Promise<void> {
  const selected = selectedEquipment.value
  if (!selected) return
  const epoch = ++pickerEpoch.value
  pickerLoading.value = true
  pickerError.value = ''
  pickerPage.value = targetPage
  pickerHasMore.value = false
  consumables.value = []
  try {
    const params: Record<string, string | number> = { equipmentNo: selected.equipmentNo, page: targetPage, pageSize }
    if (pickerAppliedKeyword.value) params.keyword = pickerAppliedKeyword.value
    const { value, response } = await getJson<Consumable[]>(apiUrl('/lookups/consumables', params))
    if (epoch !== pickerEpoch.value) return
    if (!Array.isArray(value)) throw new Error('耗品定義回傳格式不符。')
    consumables.value = value
    const info = pageInfo(response, targetPage)
    pickerPage.value = info.page
    pickerHasMore.value = info.hasMore
  } catch (cause) {
    if (epoch === pickerEpoch.value) pickerError.value = cause instanceof Error ? cause.message : '耗品定義查詢失敗。'
  } finally {
    if (epoch === pickerEpoch.value) pickerLoading.value = false
  }
}

function searchPicker(): void {
  pickerAppliedKeyword.value = pickerKeyword.value.trim()
  if (pickerMode.value === 'equipment') void loadEquipment(1)
  if (pickerMode.value === 'consumables') void loadConsumables(1)
}

function chooseEquipment(item: Equipment): void {
  selectedEquipment.value = item
  pickerMode.value = null
}

function closePicker(): void {
  pickerEpoch.value += 1
  pickerLoading.value = false
  pickerMode.value = null
}

function formatDate(value: string | null): string {
  if (!value) return ''
  return value.replace('T', ' ').replace(/\.\d+(?=Z|[+-]|$)/, '').replace(/Z$/, '')
}

function formatNumber(value: number): string {
  return Number.isFinite(value) ? value.toLocaleString('zh-TW', { maximumFractionDigits: 2 }) : '—'
}
</script>

<template>
  <section class="wp303-readonly" aria-label="設備耗品現況">
    <div class="readonly-note" role="status">Production 唯讀檢視。新增、編輯、刪除與 ConsumReset 未開放。</div>
    <div v-if="errorText" class="message error" role="alert">{{ errorText }}</div>
    <div class="toolbar">
      <div class="equipment-selection">
        <strong>查找設備</strong>
        <span v-if="selectedEquipment">{{ selectedEquipment.equipmentNo }}　{{ selectedEquipment.equipmentType }}　{{ selectedEquipment.equipmentName ?? '' }}</span>
        <span v-else class="muted">尚未選取</span>
        <button type="button" class="button" :disabled="loading || pickerLoading" @click="openEquipmentPicker">選擇設備</button>
        <button type="button" class="button" :disabled="!selectedEquipment || pickerLoading" @click="openConsumableLookup">耗品定義</button>
      </div>
      <button type="button" class="button" :disabled="loading" @click="loadPage(page)">重新載入</button>
    </div>

    <div class="table-wrap">
      <table class="status-grid">
        <thead><tr>
          <th>EquipmentNo</th><th>ConsumeNo</th><th>ConsumeSeq</th><th class="numeric">CurQty</th><th class="numeric">CurPeriod</th>
          <th>Creator</th><th>CreateDate</th><th>Revisor</th><th>ReviseDate</th>
        </tr></thead>
        <tbody>
          <tr v-for="row in rows" :key="keyOf(row)" :class="{ selected: keyOf(row) === selectedKey }" @click="selectedKey = keyOf(row)">
            <td>{{ row.equipmentNo }}</td><td>{{ row.consumeNo }}</td><td>{{ row.consumeSeq }}</td><td class="numeric">{{ formatNumber(row.curQty) }}</td><td class="numeric">{{ formatNumber(row.curPeriod) }}</td>
            <td>{{ row.creator ?? '' }}</td><td>{{ formatDate(row.createDate) }}</td><td>{{ row.revisor ?? '' }}</td><td>{{ formatDate(row.reviseDate) }}</td>
          </tr>
          <tr v-if="loading"><td colspan="9" class="empty-cell" role="status">正在查詢設備耗品現況…</td></tr>
          <tr v-else-if="rows.length === 0 && !errorText"><td colspan="9" class="empty-cell">沒有設備耗品現況資料</td></tr>
        </tbody>
      </table>
    </div>

    <div class="footer-row">
      <span>{{ totalCount === null ? `第 ${page} 頁` : `資料總筆數 ${totalCount}　` + `第 ${page} 頁` }}（每頁 {{ pageSize }} 筆）</span>
      <button type="button" class="button" :disabled="loading || page <= 1" @click="loadPage(page - 1)">上一頁</button>
      <button type="button" class="button" :disabled="loading || !hasMore" @click="loadPage(page + 1)">下一頁</button>
    </div>

    <div class="main-layout">
      <section class="selected-panel">
        <h2>選取資料</h2>
        <p v-if="!selectedRow" class="muted">選取清單資料可查看現況內容。</p>
        <dl v-else>
          <dt>EquipmentNo</dt><dd>{{ selectedRow.equipmentNo }}</dd>
          <dt>ConsumeNo</dt><dd>{{ selectedRow.consumeNo }}</dd>
          <dt>ConsumeSeq</dt><dd>{{ selectedRow.consumeSeq }}</dd>
          <dt>CurQty</dt><dd>{{ formatNumber(selectedRow.curQty) }}</dd>
          <dt>CurPeriod</dt><dd>{{ formatNumber(selectedRow.curPeriod) }}</dd>
          <dt>Creator / CreateDate</dt><dd>{{ selectedRow.creator ?? '' }}　{{ formatDate(selectedRow.createDate) }}</dd>
          <dt>Revisor / ReviseDate</dt><dd>{{ selectedRow.revisor ?? '' }}　{{ formatDate(selectedRow.reviseDate) }}</dd>
        </dl>
      </section>
      <aside class="action-rail" aria-label="設備耗品現況操作">
        <button type="button" disabled title="Production 寫入尚未開放">ADD (&amp;A)</button>
        <button type="button" disabled title="Production 寫入尚未開放">EDIT (&amp;E)</button>
        <button type="button" disabled title="Production 寫入尚未開放">Copy (&amp;C)</button>
        <button type="button" disabled title="Production 寫入尚未開放">DEL (&amp;D)</button>
        <div class="rail-spacer"></div>
        <button type="button" disabled title="Production 寫入尚未開放">ConsumReset</button>
        <button type="button" @click="emit('close')">Close (&amp;X)</button>
      </aside>
    </div>

    <div class="status-bar"><span>{{ loading ? '正在查詢…' : 'Production 唯讀資料' }}</span><span class="status-spacer">WP303 設備耗品現況</span></div>

    <div v-if="pickerMode" class="modal-backdrop" role="presentation" @click.self="closePicker">
      <section class="picker-dialog" role="dialog" aria-modal="true" :aria-label="pickerTitle">
        <h2>{{ pickerTitle }}</h2>
        <div class="picker-search">
          <label>關鍵字<input v-model="pickerKeyword" class="input" maxlength="100" autocomplete="off" @keydown.enter.prevent="searchPicker"></label>
          <button type="button" class="button" :disabled="pickerLoading" @click="searchPicker">查詢</button>
        </div>
        <p v-if="pickerLoading" class="picker-status" role="status">正在載入…</p>
        <p v-if="pickerError" class="message error" role="alert">{{ pickerError }}</p>
        <div v-if="pickerMode === 'equipment'" class="picker-list">
          <button v-for="item in equipmentRows" :key="item.equipmentNo" type="button" :disabled="pickerLoading" @click="chooseEquipment(item)">
            <strong>{{ item.equipmentNo }}</strong><span>{{ item.equipmentType }}　{{ item.equipmentName ?? '' }}</span>
          </button>
          <p v-if="!pickerLoading && !pickerError && equipmentRows.length === 0" class="empty-cell">沒有符合條件的啟用設備</p>
        </div>
        <div v-else class="picker-table-wrap">
          <table class="lookup-grid">
            <thead><tr><th>ConsumeNo</th><th>EquipmentType</th><th>Quantity</th><th>ToleranceQty</th><th>Period</th><th>TolerancePeriod</th></tr></thead>
            <tbody>
              <tr v-for="item in consumables" :key="item.equipmentType + item.consumeNo">
                <td>{{ item.consumeNo }}</td><td>{{ item.equipmentType }}</td><td class="numeric">{{ formatNumber(item.quantity) }}</td><td class="numeric">{{ formatNumber(item.toleranceQty) }}</td><td class="numeric">{{ item.period === -1 ? '不依週期' : formatNumber(item.period) }}</td><td class="numeric">{{ formatNumber(item.tolerancePeriod) }}</td>
              </tr>
              <tr v-if="!pickerLoading && !pickerError && consumables.length === 0"><td colspan="6" class="empty-cell">此設備類別沒有符合條件的耗品定義</td></tr>
            </tbody>
          </table>
        </div>
        <div class="dialog-footer">
          <span>第 {{ pickerPage }} 頁<template v-if="pickerKeywordChanged">；查詢條件已變更，請重新查詢後翻頁。</template></span>
          <button type="button" class="button" :disabled="pickerLoading || pickerKeywordChanged || pickerPage <= 1" @click="pickerMode === 'equipment' ? loadEquipment(pickerPage - 1) : loadConsumables(pickerPage - 1)">上一頁</button>
          <button type="button" class="button" :disabled="pickerLoading || pickerKeywordChanged || !pickerHasMore" @click="pickerMode === 'equipment' ? loadEquipment(pickerPage + 1) : loadConsumables(pickerPage + 1)">下一頁</button>
          <button type="button" class="button" @click="closePicker">Close</button>
        </div>
      </section>
    </div>
  </section>
</template>

<style scoped>
.wp303-readonly{height:100%;min-height:0;display:flex;flex-direction:column;gap:8px;padding:12px;color:#292929;background:#fff;overflow:auto;font-size:13px}.readonly-note{padding:8px 10px;border:1px solid #d5c9a7;border-radius:3px;background:#fff9e8;color:#655321}.message{padding:8px 10px;border:1px solid #ddd}.error{border-color:#d8aaa6;background:#fff0ef;color:#9c241d}.toolbar{display:flex;align-items:center;justify-content:space-between;gap:12px}.equipment-selection{display:flex;align-items:center;gap:10px;min-width:0}.equipment-selection>span{overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.muted{color:#777}.button,.action-rail button{min-height:30px;padding:4px 10px;border:1px solid #b8b8b8;border-radius:3px;background:linear-gradient(#fff,#f1f1f1);color:#333;font:inherit;white-space:nowrap}.button:disabled,.action-rail button:disabled{opacity:.55;cursor:not-allowed}.table-wrap{flex:1 1 auto;min-height:180px;overflow:auto;border:1px solid #aaa}.status-grid,.lookup-grid{width:100%;border-collapse:collapse;font-size:12px}.status-grid th,.lookup-grid th{position:sticky;top:0;z-index:1;padding:7px 6px;border:1px solid #c5c5c5;color:#303030;background:#e8e8e8;text-align:left;white-space:nowrap}.status-grid td,.lookup-grid td{padding:6px;border:1px solid #d1d1d1;background:#fff0ad;white-space:nowrap}.status-grid tbody tr{cursor:pointer}.status-grid tbody tr.selected td{outline:1px solid #a77a16;outline-offset:-1px;background:#ffe18a}.numeric{text-align:right}.empty-cell{text-align:center!important;background:#fafafa!important;color:#777;padding:16px!important}.footer-row{display:flex;align-items:center;justify-content:flex-end;gap:8px}.footer-row span{margin-right:auto;color:#666}.main-layout{display:grid;grid-template-columns:minmax(0,1fr) 112px;gap:8px;min-height:125px}.selected-panel{border:1px solid #aaa;padding:8px 10px;min-width:0}.selected-panel h2{font-size:14px;font-weight:600;margin:0 0 8px}.selected-panel dl{display:grid;grid-template-columns:minmax(140px,auto) 1fr;gap:5px 12px;margin:0}.selected-panel dt{color:#666}.selected-panel dd{margin:0;overflow-wrap:anywhere}.action-rail{display:flex;flex-direction:column;gap:6px}.action-rail button{width:100%}.rail-spacer{flex:1}.status-bar{display:flex;align-items:center;gap:10px;min-height:26px;border-top:1px solid #bbb;padding-top:4px;color:#666}.status-spacer{margin-left:auto}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:18px;background:rgba(0,0,0,.32)}.picker-dialog{width:min(850px,96vw);max-height:88vh;overflow:auto;padding:16px;background:#fff;border:1px solid #aaa;box-shadow:0 8px 28px rgba(0,0,0,.25)}.picker-dialog h2{margin:0 0 12px;font-size:16px;font-weight:600}.picker-search{display:flex;align-items:end;gap:10px;margin-bottom:10px}.picker-search label{display:flex;align-items:center;gap:8px;flex:1}.input{height:30px;max-width:380px;width:100%;padding:4px 7px;border:1px solid #888;border-radius:2px;font:inherit}.picker-list,.picker-table-wrap{max-height:58vh;overflow:auto;border:1px solid #ccc}.picker-list button{display:flex;width:100%;align-items:center;gap:18px;padding:10px 12px;border:0;border-bottom:1px solid #ddd;background:#fff;color:#222;text-align:left}.picker-list button:hover{background:#fff1b5}.picker-list button strong{min-width:190px}.picker-list button span{color:#666}.dialog-footer{display:flex;align-items:center;justify-content:flex-end;gap:8px;margin-top:10px}.dialog-footer span{margin-right:auto;color:#666}@media(max-width:850px){.wp303-readonly{height:auto}.equipment-selection{flex-wrap:wrap}.main-layout{grid-template-columns:minmax(0,1fr) 100px}.selected-panel dl{grid-template-columns:1fr}.status-grid{min-width:1100px}}
</style>
