<script setup lang="ts">
import { computed, onUnmounted, ref, watch } from 'vue'

type PickerMode = 'equipmentType' | 'equipment' | 'candidates' | null
type CandidateMode = 'wait' | 'recheck'
type EquipmentType = { equipmentType: string }
type Equipment = { equipmentNo: string; equipmentType: string; equipmentName: string | null }
type Candidate = {
  qcTaskNo: string | null
  qcListNo: string
  qcListName: string
  inspType: number
  inspStartTime: string
  planQcTime: string | null
  shiftNo: string | null
  lotNo: string | null
  status: number | null
}
type QcListDetail = {
  qcOrder: number
  qcItem: string
  qcType: number
  inputDataCount: number
  stdValue: string | null
  miniValue: string | null
  maxiValue: string | null
  inspectionMethod: string | null
  inspectionStandards: string | null
}
type QcList = {
  qcListNo: string
  qcListName: string
  qcType: number
  unValidAction: number | null
  description: string | null
  afterEventQc: number
  details: QcListDetail[]
}
type GridDetail = QcListDetail & { readings: string[] }

const props = defineProps<{ apiBaseUrl: string }>()
const emit = defineEmits<{ close: [] }>()
const endpoint = '/api/wip/equipment-online-qc'
const pageSize = 50
const equipmentType = ref('')
const equipmentNo = ref('')
const equipmentName = ref('')
const selectedEquipmentNo = ref('')
const pickerMode = ref<PickerMode>(null)
const candidateMode = ref<CandidateMode>('wait')
const pickerSearch = ref('')
const pickerAppliedSearch = ref('')
const pickerSearchChanged = computed(() => pickerSearch.value.trim() !== pickerAppliedSearch.value)
const equipmentTypes = ref<EquipmentType[]>([])
const equipmentRows = ref<Equipment[]>([])
const candidates = ref<Candidate[]>([])
const selectedCandidate = ref<Candidate | null>(null)
const currentQcList = ref<QcList | null>(null)
const details = ref<GridDetail[]>([])
const pickerPage = ref(1)
const pickerHasMore = ref(false)
const pickerLoading = ref(false)
const loadingList = ref(false)
const pickerError = ref('')
const errorText = ref('')
const queryEpoch = ref(0)
const pickerEpoch = ref(0)
const sampleColumns = computed(() => {
  const count = Math.max(0, ...details.value.map(item => item.inputDataCount || 0))
  return count > 1 ? Array.from({ length: Math.min(10, count) }, (_, index) => index) : []
})
const pickerTitle = computed(() => pickerMode.value === 'equipmentType'
  ? '選擇設備類別'
  : pickerMode.value === 'equipment'
    ? '選擇設備'
    : candidateMode.value === 'recheck' ? '選擇補驗點檢任務' : '選擇待點檢任務')

onUnmounted(() => { queryEpoch.value += 1; pickerEpoch.value += 1 })
watch(() => props.apiBaseUrl, () => {
  queryEpoch.value += 1
  pickerEpoch.value += 1
  pickerLoading.value = false
  loadingList.value = false
  pickerMode.value = null
  equipmentTypes.value = []
  equipmentRows.value = []
  candidates.value = []
  equipmentType.value = ''
  equipmentNo.value = ''
  equipmentName.value = ''
  selectedEquipmentNo.value = ''
  clearInspection()
  pickerError.value = ''
  errorText.value = 'API 環境已變更，請重新載入設備與點檢資料。'
})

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
  if (status === 400) return detail || '查詢條件無效，請確認設備及點檢模式。'
  if (status === 401) return '登入狀態已失效，請重新登入後再查詢。'
  if (status === 404) return detail || '找不到設備、候檢任務或點檢表。'
  if (status === 409) return detail || '候檢任務或設備狀態已變更，請重新載入。'
  if (status === 413) return detail || '查詢結果超出允許範圍，請縮小條件。'
  if (status === 503) return detail || '點檢來源尚未就緒，請稍後重試。'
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

function pageHeaders(response: Response, requestedPage: number): { page: number; hasMore: boolean } {
  return {
    page: Number(response.headers.get('X-Page')) || requestedPage,
    hasMore: response.headers.get('X-Has-More')?.toLowerCase() === 'true',
  }
}

function clearInspection(): void {
  // An earlier candidate/list response must not repopulate the newly selected
  // equipment after the current inspection has been cleared.
  queryEpoch.value += 1
  loadingList.value = false
  if (pickerMode.value === 'candidates') {
    pickerMode.value = null
    pickerLoading.value = false
  }
  selectedCandidate.value = null
  currentQcList.value = null
  details.value = []
}

function openPicker(mode: Exclude<PickerMode, null>): void {
  pickerMode.value = mode
  pickerSearch.value = ''
  pickerAppliedSearch.value = ''
  pickerError.value = ''
  if (mode === 'equipmentType') void loadEquipmentTypes()
  if (mode === 'equipment') void loadEquipment(1)
}

async function loadEquipmentTypes(): Promise<void> {
  const epoch = ++pickerEpoch.value
  pickerLoading.value = true
  pickerError.value = ''
  equipmentTypes.value = []
  try {
    const params: Record<string, string> = {}
    if (pickerSearch.value.trim()) params.keyword = pickerSearch.value.trim()
    const { value } = await getJson<EquipmentType[]>(apiUrl('/lookups/equipment-types', params))
    if (epoch !== pickerEpoch.value) return
    if (!Array.isArray(value)) throw new Error('設備類別查找回傳格式不符。')
    equipmentTypes.value = value
  } catch (cause) {
    if (epoch === pickerEpoch.value) pickerError.value = cause instanceof Error ? cause.message : '設備類別查找失敗。'
  } finally {
    if (epoch === pickerEpoch.value) pickerLoading.value = false
  }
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
    if (equipmentType.value.trim()) params.equipmentType = equipmentType.value.trim()
    if (pickerAppliedSearch.value) params.keyword = pickerAppliedSearch.value
    const { value, response } = await getJson<Equipment[]>(apiUrl('/lookups/equipment', params))
    if (epoch !== pickerEpoch.value) return
    if (!Array.isArray(value)) throw new Error('設備查找回傳格式不符。')
    equipmentRows.value = value
    const pageInfo = pageHeaders(response, targetPage)
    pickerPage.value = pageInfo.page
    pickerHasMore.value = pageInfo.hasMore
  } catch (cause) {
    if (epoch === pickerEpoch.value) pickerError.value = cause instanceof Error ? cause.message : '設備查找失敗。'
  } finally {
    if (epoch === pickerEpoch.value) pickerLoading.value = false
  }
}

function searchPicker(): void {
  if (pickerMode.value === 'equipmentType') void loadEquipmentTypes()
  if (pickerMode.value === 'equipment') {
    pickerAppliedSearch.value = pickerSearch.value.trim()
    void loadEquipment(1)
  }
}

function chooseType(item: EquipmentType): void {
  equipmentType.value = item.equipmentType
  equipmentNo.value = ''
  equipmentName.value = ''
  selectedEquipmentNo.value = ''
  clearInspection()
  errorText.value = ''
  pickerMode.value = null
}

function chooseEquipment(item: Equipment): void {
  equipmentType.value = item.equipmentType
  equipmentNo.value = item.equipmentNo
  equipmentName.value = item.equipmentName ?? ''
  selectedEquipmentNo.value = item.equipmentNo
  clearInspection()
  errorText.value = ''
  pickerMode.value = null
}

function onEquipmentChanged(): void {
  if (equipmentNo.value !== selectedEquipmentNo.value) {
    equipmentType.value = ''
    equipmentName.value = ''
    selectedEquipmentNo.value = ''
  }
  clearInspection()
  errorText.value = ''
}

// .NET String.Trim also removes U+0085 at the boundary, unlike JS trim().
// Reject both sets until the API compares the actual identifiers unchanged.
function hasUnsafeBoundary(value: string): boolean {
  return value !== value.trim() || value.startsWith('\u0085') || value.endsWith('\u0085')
}

async function loadCandidates(mode: CandidateMode): Promise<void> {
  onEquipmentChanged()
  const originalEquipment = equipmentNo.value
  if (!originalEquipment.trim()) {
    errorText.value = '請先指定 EquipmentNo。'
    return
  }
  // The current API changes these keys before looking them up. Refuse such a
  // request until the API can compare the original equipment identifier.
  // JavaScript and .NET can apply different Unicode casing rules. Until the
  // server accepts exact identifiers, permit only printable ASCII whose case
  // is unchanged, so no non-ASCII character can silently map to another key.
  if (!/^[\x20-\x7e]+$/.test(originalEquipment) || hasUnsafeBoundary(originalEquipment) || originalEquipment !== originalEquipment.toUpperCase()) {
    errorText.value = '此設備編號含小寫、前後空白或非 ASCII 字元，目前無法安全查詢；請等待服務支援原始編號。'
    return
  }
  const epoch = ++queryEpoch.value
  pickerMode.value = 'candidates'
  candidateMode.value = mode
  candidates.value = []
  pickerError.value = ''
  pickerLoading.value = true
  try {
    const { value } = await getJson<Candidate[]>(apiUrl('/candidates', { equipmentNo: originalEquipment, mode }))
    if (epoch !== queryEpoch.value) return
    if (!Array.isArray(value)) throw new Error('候檢清單回傳格式不符。')
    candidates.value = value
  } catch (cause) {
    if (epoch === queryEpoch.value) pickerError.value = cause instanceof Error ? cause.message : '候檢清單查詢失敗。'
  } finally {
    if (epoch === queryEpoch.value) pickerLoading.value = false
  }
}

async function chooseCandidate(item: Candidate): Promise<void> {
  // QCListNo and QCTaskNo are trimmed by the current API. Do not allow a
  // displayed candidate to resolve to a different stored identifier.
  if (hasUnsafeBoundary(item.qcListNo) || (item.qcTaskNo !== null && hasUnsafeBoundary(item.qcTaskNo))) {
    pickerMode.value = null
    clearInspection()
    errorText.value = '此候選的點檢表或任務編號含前後空白，目前無法安全查詢；請等待服務支援原始編號。'
    return
  }
  selectedCandidate.value = item
  pickerMode.value = null
  errorText.value = ''
  currentQcList.value = null
  details.value = []
  const epoch = ++queryEpoch.value
  loadingList.value = true
  try {
    const params: Record<string, string | number> = {
      equipmentNo: equipmentNo.value,
      mode: candidateMode.value,
    }
    if (item.qcTaskNo) params.qcTaskNo = item.qcTaskNo
    const { value } = await getJson<QcList>(apiUrl(`/lists/${encodeURIComponent(item.qcListNo)}`, params))
    if (epoch !== queryEpoch.value) return
    if (!value || typeof value !== 'object' || !Array.isArray(value.details)) throw new Error('點檢表回傳格式不符。')
    currentQcList.value = value
    details.value = value.details.map(row => ({ ...row, readings: Array.from({ length: Math.min(10, Math.max(0, row.inputDataCount)) }, () => '') }))
  } catch (cause) {
    if (epoch === queryEpoch.value) errorText.value = cause instanceof Error ? cause.message : '點檢表查詢失敗。'
  } finally {
    if (epoch === queryEpoch.value) loadingList.value = false
  }
}

function closePicker(): void {
  pickerEpoch.value += 1
  queryEpoch.value += 1
  pickerLoading.value = false
  pickerMode.value = null
}

function candidateInspType(value: number): string {
  return value === 0 ? '每批／一般' : value === 1 ? '每班' : value === 2 ? '每日' : String(value)
}

function formatDate(value: string | null): string {
  return value?.replace('T', ' ').replace(/\.\d+$/, '') ?? ''
}
</script>

<template>
  <section class="wp305-page" aria-label="設備線上點檢">
    <div class="preview-note" role="status">Production 唯讀查詢。正式新增點檢、Check-in 與 NG 下機目前未開放。</div>
    <div v-if="errorText" class="message error-message" role="alert">{{ errorText }}</div>

    <fieldset class="inspection-frame" :disabled="pickerLoading || loadingList">
      <legend>設備線上點檢</legend>
      <div class="top-line">
        <label for="wp305-ro-type">Equipment Type</label>
        <div class="input-with-lookup">
          <input id="wp305-ro-type" v-model.trim="equipmentType" class="mes-input" readonly>
          <button type="button" class="lookup-button" aria-label="選擇設備類別" @click="openPicker('equipmentType')">...</button>
        </div>
        <label for="wp305-ro-equipment">EquipmentNo</label>
        <div class="input-with-lookup">
          <input id="wp305-ro-equipment" v-model="equipmentNo" class="mes-input" @change="onEquipmentChanged" @keydown.enter.prevent="onEquipmentChanged">
          <button type="button" class="lookup-button" aria-label="選擇設備" @click="openPicker('equipment')">...</button>
        </div>
        <button type="button" class="mes-button" :disabled="loadingList" @click="loadCandidates('wait')">Wait QC</button>
        <button type="button" class="mes-button" :disabled="loadingList" @click="loadCandidates('recheck')">Re QC</button>
      </div>

      <div class="second-line">
        <label for="wp305-ro-serial">QCList Serial</label>
        <input id="wp305-ro-serial" value="" class="mes-input readonly-input" readonly>
        <label for="wp305-ro-qc-no">QCList No</label>
        <input id="wp305-ro-qc-no" :value="currentQcList?.qcListNo ?? ''" class="mes-input readonly-input" readonly>
        <span v-if="currentQcList" class="qc-list-name">{{ currentQcList.qcListName }}</span>
      </div>

      <div v-if="loadingList" class="message" role="status">正在讀取點檢表…</div>
      <div class="grid-wrap">
        <table class="qc-grid">
          <thead>
            <tr>
              <th>QCOrder</th><th>Result</th><th>InputValue</th>
              <th v-for="index in sampleColumns" :key="'d' + index">D{{ String(index + 1).padStart(2, '0') }}</th>
              <th>CheckItem</th><th>Inspection Method</th><th>Inspection Standards</th><th>StdValue</th><th>MiniValue</th><th>MaxiValue</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="item in details" :key="item.qcOrder">
              <td class="center-cell">{{ item.qcOrder }}</td><td class="center-cell">—</td><td class="center-cell">—</td>
              <td v-for="index in sampleColumns" :key="item.qcOrder + '-d' + index" class="center-cell">—</td>
              <td>{{ item.qcItem }}</td><td>{{ item.inspectionMethod ?? '' }}</td><td>{{ item.inspectionStandards ?? '' }}</td>
              <td class="center-cell">{{ item.stdValue || '—' }}</td><td class="center-cell">{{ item.miniValue || '—' }}</td><td class="center-cell">{{ item.maxiValue || '—' }}</td>
            </tr>
            <tr v-if="details.length === 0"><td :colspan="9 + sampleColumns.length" class="empty-grid">選擇設備，再按 Wait QC 或 Re QC 讀取唯讀點檢表。</td></tr>
          </tbody>
        </table>
      </div>

      <label class="description-label">點檢表說明</label>
      <div class="description-readonly">{{ currentQcList?.description ?? '' }}</div>
      <div class="readonly-meta">
        <span>任務：{{ selectedCandidate?.qcTaskNo ?? '非任務型 Wait QC' }}</span>
        <span>InspType：{{ selectedCandidate ? candidateInspType(selectedCandidate.inspType) : '' }}</span>
        <span>排定時間：{{ formatDate(selectedCandidate?.planQcTime ?? null) }}</span>
        <span>LotNo：{{ selectedCandidate?.lotNo ?? '—' }}</span>
        <span>設備：{{ equipmentName }}</span>
      </div>
    </fieldset>

    <div class="page-actions">
      <span class="dev-caption">{{ pickerLoading ? '正在查詢…' : '只讀資料，不建立點檢紀錄' }}<template v-if="currentQcList">　{{ currentQcList.details.length }} 個檢查項目</template></span>
      <button type="button" class="confirm-button" disabled title="Production 寫入尚未開放">Confirm</button>
      <button type="button" class="mes-button close-button" @click="emit('close')">Close</button>
    </div>

    <div v-if="pickerMode" class="modal-backdrop" role="presentation" @click.self="closePicker">
      <section class="picker-dialog" role="dialog" aria-modal="true" :aria-label="pickerTitle">
        <h2>{{ pickerTitle }}</h2>
        <div v-if="pickerMode === 'equipmentType' || pickerMode === 'equipment'" class="picker-search">
          <label>搜尋<input v-model="pickerSearch" class="mes-input" autocomplete="off" @keydown.enter.prevent="searchPicker"></label>
          <button type="button" class="mes-button" :disabled="pickerLoading" @click="searchPicker">查詢</button>
        </div>
        <p v-if="pickerLoading" class="picker-status" role="status">正在載入…</p>
        <p v-if="pickerError" class="message error-message" role="alert">{{ pickerError }}</p>
        <div v-if="pickerMode === 'equipmentType'" class="picker-list">
          <button v-for="item in equipmentTypes" :key="item.equipmentType" type="button" :disabled="pickerLoading" @click="chooseType(item)"><strong>{{ item.equipmentType }}</strong><span>設備類別</span></button>
          <p v-if="!pickerLoading && !pickerError && equipmentTypes.length === 0" class="empty-grid">沒有符合條件的啟用設備類別</p>
        </div>
        <div v-else-if="pickerMode === 'equipment'" class="picker-list">
          <button v-for="item in equipmentRows" :key="item.equipmentNo" type="button" :disabled="pickerLoading" @click="chooseEquipment(item)"><strong>{{ item.equipmentNo }}</strong><span>{{ item.equipmentType }}　{{ item.equipmentName ?? '' }}</span></button>
          <p v-if="!pickerLoading && !pickerError && equipmentRows.length === 0" class="empty-grid">沒有符合條件的啟用設備</p>
        </div>
        <div v-else class="picker-table-wrap">
          <table class="picker-table">
            <thead><tr><th>QCListNo</th><th>QCListName</th><th>InspType</th><th>InspStartTime</th><th>QCTaskNo</th><th>PlanQCTime</th><th>LotNo</th></tr></thead>
            <tbody>
              <tr v-for="item in candidates" :key="(item.qcTaskNo ?? 'manual') + item.qcListNo" tabindex="0" @click="chooseCandidate(item)" @keydown.enter="chooseCandidate(item)">
                <td>{{ item.qcListNo }}</td><td>{{ item.qcListName }}</td><td>{{ candidateInspType(item.inspType) }}</td><td>{{ item.inspStartTime }}</td><td>{{ item.qcTaskNo ?? '—' }}</td><td>{{ formatDate(item.planQcTime) }}</td><td>{{ item.lotNo ?? '—' }}</td>
              </tr>
              <tr v-if="!pickerLoading && !pickerError && candidates.length === 0"><td colspan="7" class="empty-grid">沒有符合條件的點檢任務</td></tr>
            </tbody>
          </table>
        </div>
        <div v-if="pickerMode === 'equipment'" class="dialog-pager"><span>第 {{ pickerPage }} 頁<template v-if="pickerSearchChanged">；查詢條件已變更，請重新查詢後翻頁。</template></span><button type="button" class="mes-button" :disabled="pickerLoading || pickerSearchChanged || pickerPage <= 1" @click="loadEquipment(pickerPage - 1)">上一頁</button><button type="button" class="mes-button" :disabled="pickerLoading || pickerSearchChanged || !pickerHasMore" @click="loadEquipment(pickerPage + 1)">下一頁</button></div>
        <div class="dialog-actions"><button type="button" class="mes-button" @click="closePicker">Close</button></div>
      </section>
    </div>
  </section>
</template>

<style scoped>
.wp305-page{display:flex;flex-direction:column;gap:8px;min-width:0;color:#252525;font-size:13px}.inspection-frame{border:1px solid #b9b9b9;background:#fff;padding:12px 10px 10px;min-width:0;display:flex;flex-direction:column;gap:10px}.inspection-frame legend{padding:0 7px;font-size:15px;font-weight:600;color:#4d4d4d}.top-line{display:grid;grid-template-columns:95px minmax(170px,1fr) 85px minmax(170px,1fr) 88px 88px;align-items:center;gap:8px}.second-line{display:grid;grid-template-columns:95px minmax(160px,1fr) 95px minmax(160px,1fr) minmax(140px,1.5fr);align-items:center;gap:8px}.top-line>label,.second-line>label{text-align:right;white-space:nowrap}.input-with-lookup{display:flex;gap:4px;min-width:0}.mes-input{height:29px;min-width:0;width:100%;padding:4px 7px;border:1px solid #888;background:#fff;color:#222;border-radius:2px;font:inherit}.readonly-input,.description-readonly{background:#eee;color:#555}.lookup-button,.mes-button,.confirm-button{min-height:30px;padding:3px 12px;border:1px solid #b7b7b7;border-radius:3px;background:linear-gradient(#fff,#f1f1f1);color:#333;font:inherit;white-space:nowrap}.lookup-button{width:31px;padding:2px}.confirm-button{min-width:90px;color:#fff;background:#f5a623;border-color:#e69b1c;font-weight:600}.confirm-button:disabled,.mes-button:disabled,.lookup-button:disabled{opacity:.55;cursor:not-allowed}.qc-list-name{color:#555;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.grid-wrap{width:100%;overflow:auto;border:1px solid #bcbcbc;max-height:calc(100vh - 390px);min-height:220px}.qc-grid{border-collapse:collapse;min-width:1300px;width:100%;font-size:12px}.qc-grid th{position:sticky;top:0;z-index:1;background:#438fca;color:white;border:1px solid #dedede;padding:6px 5px;font-weight:600;text-align:left;white-space:nowrap}.qc-grid td{height:32px;padding:3px 5px;border:1px solid #d1d1d1;vertical-align:middle;background:#fff1b5}.center-cell{text-align:center}.empty-grid{text-align:center!important;color:#777!important;background:#f8f8f8!important;padding:18px!important}.description-label{margin:1px 0 -7px 2px;color:#555}.description-readonly{min-height:48px;border:1px solid #ccc;padding:7px;white-space:pre-wrap}.readonly-meta{display:flex;flex-wrap:wrap;gap:8px 20px;color:#666}.page-actions{display:flex;align-items:center;justify-content:flex-end;gap:8px}.dev-caption{margin-right:auto;color:#777;font-size:12px}.close-button{min-width:84px}.preview-note{padding:8px 10px;border:1px solid #d5c9a7;border-radius:3px;background:#fff9e8;color:#655321}.message{padding:8px 10px;border:1px solid #ddd;border-radius:3px}.error-message{border-color:#d8aaa6;background:#fff0ef;color:#9c241d}.picker-status{margin:0;padding:6px 0;color:#555}.modal-backdrop{position:fixed;inset:0;z-index:1000;background:rgba(0,0,0,.32);display:grid;place-items:center;padding:18px}.picker-dialog{width:min(900px,96vw);max-height:88vh;overflow:auto;background:#fff;border:1px solid #aaa;box-shadow:0 8px 28px rgba(0,0,0,.25);padding:16px}.picker-dialog h2{margin:0 0 14px;font-size:16px;font-weight:600;color:#444}.picker-search{display:flex;align-items:end;gap:10px;margin-bottom:10px}.picker-search label{display:flex;align-items:center;gap:8px;flex:1}.picker-search .mes-input{max-width:360px}.picker-list{max-height:55vh;overflow:auto;border:1px solid #ccc}.picker-list button{display:flex;width:100%;align-items:center;gap:18px;padding:10px 12px;text-align:left;border:0;border-bottom:1px solid #ddd;background:#fff;color:#222}.picker-list button:hover{background:#fff1b5}.picker-list button strong{min-width:190px}.picker-list button span{color:#666}.picker-table-wrap{overflow:auto;max-height:60vh;border:1px solid #c8c8c8}.picker-table{width:100%;border-collapse:collapse}.picker-table th,.picker-table td{padding:7px 8px;border:1px solid #ddd;text-align:left;white-space:nowrap}.picker-table th{position:sticky;top:0;background:#eee}.picker-table tbody tr{cursor:pointer}.picker-table tbody tr:hover{background:#fff1b5}.dialog-pager,.dialog-actions{display:flex;align-items:center;justify-content:flex-end;gap:8px;margin-top:10px}.dialog-pager span{margin-right:auto;color:#666}@media(max-width:900px){.wp305-page{height:auto}.inspection-frame{overflow:auto}.top-line{grid-template-columns:90px minmax(150px,1fr)}.second-line{grid-template-columns:90px minmax(150px,1fr)}.top-line>label,.second-line>label{text-align:left}}
</style>
