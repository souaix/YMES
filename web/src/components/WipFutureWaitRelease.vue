<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'

type Lot = { lotNo: string; opNo: string; curQty: number; status: 0 | 1 | 4; productNo: string; customerNo: string; areaNo: string; psNo: string; partialMode: boolean; packed: boolean; lotStamp: number }
type Wait = { lotNo: string; opNo: string; waitTime: number; description: string | null; creator: string | null; createdAt: string | null; version?: string }
type ReleasePayload = { lotNo: string; opNo: string; waitTime: number; version: string }
type PendingRelease = { requestId: string; payload: ReleasePayload }
type MockState = { lots: Lot[]; waits: Wait[] }
type TextFilterKey = 'lotNo' | 'opNo'
type OpOption = { opNo: string; opName: string }

const props = defineProps<{ apiBaseUrl: string; currentUserNo: string; developmentPreview?: boolean }>()
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview !== false)
const formalQueryMessage = '請至少輸入 Lot No、OP No 或選擇 Wait Time 一項查詢條件。'
const storageKey = 'ymes-dev-mock:wip-future-wait-set:state:v1'
const state = ref<MockState>({ lots: [], waits: [] })
const filters = reactive<Record<TextFilterKey, string>>({ lotNo: '', opNo: '' })
const checked = reactive<Record<TextFilterKey, boolean>>({ lotNo: false, opNo: false })
const waitTimeEnabled = ref(false); const waitTime = ref<0 | 1 | null>(null)
const lookupOpen = ref(false)
const opOptions = computed(() => dev.value ? [...new Set([...state.value.lots.map(item => item.opNo), ...state.value.waits.map(item => item.opNo)].filter(Boolean))].sort() : [])
const lookupKeyword = ref(''); const lookupValues = ref<OpOption[]>([]); const lookupBusy = ref(false); const lookupError = ref(''); const lookupHasMore = ref(false)
const rows = ref<Wait[]>([]); const selectedKey = ref(''); const searched = ref(false)
const selected = computed(() => rows.value.find(item => rowKey(item) === selectedKey.value) || null)
const initialMessage = '按 Query 查詢預先等待，選取一筆後按 Release。'
const errorText = ref(''); const message = ref(dev.value ? initialMessage : formalQueryMessage)
const page = ref(1); const hasMore = ref(false); const loading = ref(false)
const releaseBusy = ref(false); const releaseConfirmOpen = ref(false)
const pendingRelease = ref<PendingRelease | null>(null)
const pendingStorageError = ref(false)
let queryEpoch = 0
let lookupEpoch = 0
const pendingKey = computed(() => `ymes.wp507.pending:${JSON.stringify([props.apiBaseUrl, props.currentUserNo])}`)
const canRelease = computed(() => !dev.value && !!props.currentUserNo && !loading.value && !releaseBusy.value && !pendingStorageError.value && !pendingRelease.value && !!selected.value &&
  (selected.value.waitTime === 0 || selected.value.waitTime === 1) && typeof selected.value.version === 'string' && selected.value.version.length > 0)
function unavailable(): boolean { if (dev.value) return false; errorText.value = ''; message.value = formalQueryMessage; return true }

function seed(): MockState {
  return {
    lots: [
      { lotNo: 'DEV-FW-001', opNo: 'OP-CUT', curQty: 8, status: 0, productNo: 'PRD-A', customerNo: 'CUS-A', areaNo: 'A01', psNo: 'PS-01', partialMode: false, packed: false, lotStamp: 50501 },
      { lotNo: 'DEV-FW-002', opNo: 'OP-CUT', curQty: 6, status: 1, productNo: 'PRD-A', customerNo: 'CUS-A', areaNo: 'A01', psNo: 'PS-01', partialMode: false, packed: false, lotStamp: 50502 },
      { lotNo: 'DEV-FW-PACK', opNo: 'OP-CUT', curQty: 4, status: 4, productNo: 'PRD-A', customerNo: 'CUS-A', areaNo: 'A01', psNo: 'PS-01', partialMode: false, packed: true, lotStamp: 50503 },
      { lotNo: 'DEV-FW-PART', opNo: 'OP-PACK', curQty: 3, status: 0, productNo: 'PRD-B', customerNo: 'CUS-B', areaNo: 'A02', psNo: 'PS-02', partialMode: true, packed: false, lotStamp: 50504 },
    ],
    waits: [
      { lotNo: 'DEV-FW-001', opNo: 'OP-CUT', waitTime: 0, description: '製程確認', creator: 'DEV', createdAt: '2026-11-20T08:00:00' },
      { lotNo: 'DEV-FW-002', opNo: 'OP-TEST', waitTime: 1, description: '', creator: 'DEV', createdAt: '2026-11-20T09:00:00' },
    ],
  }
}
function load(): void { if (unavailable()) return;
  try {
    const data = JSON.parse(window.localStorage.getItem(storageKey) || 'null') as unknown
    if (data && typeof data === 'object' && 'lots' in data && 'waits' in data && Array.isArray(data.lots) && Array.isArray(data.waits)) { state.value = data as MockState; return }
  } catch { /* use fixtures */ }
  state.value = seed()
}
function rowKey(item: Wait): string { return JSON.stringify([item.lotNo, item.opNo, item.waitTime]) }
function displayDate(value: string | null): string { return value ? value.replace('T', ' ').slice(0, 19) : '' }
function setFilterEnabled(key: TextFilterKey): void { if (!checked[key]) filters[key] = '' }
function setWaitTimeEnabled(): void { if (!waitTimeEnabled.value) waitTime.value = null }
function openOpLookup(): void {
  ++lookupEpoch
  lookupOpen.value = !lookupOpen.value
  lookupKeyword.value = ''; lookupValues.value = []; lookupError.value = ''; lookupHasMore.value = false; lookupBusy.value = false
}
function chooseOp(opNo: string): void { ++lookupEpoch; filters.opNo = opNo; checked.opNo = true; lookupOpen.value = false; lookupBusy.value = false }
async function searchOps(): Promise<void> {
  if (dev.value) return
  const epoch = ++lookupEpoch
  const keyword = lookupKeyword.value.trim().toUpperCase()
  if (!keyword) { lookupValues.value = []; lookupHasMore.value = false; lookupBusy.value = false; lookupError.value = '請輸入至少一個 OP No 字元。'; return }
  lookupBusy.value = true; lookupError.value = ''; lookupValues.value = []; lookupHasMore.value = false
  try {
    const query = new URLSearchParams({ keyword, page: '1', pageSize: '100' })
    const response = await fetch(apiUrl('api/wip/future-wait-release/lookups/op', query), {
      credentials: 'include', headers: { Accept: 'application/json' }, cache: 'no-store',
    })
    if (epoch !== lookupEpoch) return
    if (response.status === 401) { window.location.assign(import.meta.env.BASE_URL); throw new Error('登入狀態已逾期，請重新登入。') }
    const body = await response.json().catch(() => null) as OpOption[] | { title?: string; detail?: string; message?: string } | null
    if (epoch !== lookupEpoch) return
    if (!response.ok) {
      const problem = body as { title?: string; detail?: string; message?: string } | null
      throw new Error(problem?.detail || problem?.message || problem?.title || `API 回應錯誤 (${response.status})。`)
    }
    lookupValues.value = Array.isArray(body) ? body : []
    lookupHasMore.value = response.headers.get('X-Has-More')?.toLowerCase() === 'true'
    if (!lookupValues.value.length) lookupError.value = '查無符合的作業站。'
    else if (lookupHasMore.value) lookupError.value = '候選超過 100 筆，請輸入更完整的 OP No。'
  } catch (cause) {
    if (epoch !== lookupEpoch) return
    lookupValues.value = []; lookupHasMore.value = false
    lookupError.value = cause instanceof Error ? cause.message : '作業站查找失敗。'
  } finally { if (epoch === lookupEpoch) lookupBusy.value = false }
}
function query(): void {
  errorText.value = ''; lookupOpen.value = false
  filters.lotNo = filters.lotNo.trim().toUpperCase(); filters.opNo = filters.opNo.trim().toUpperCase()
  if (!dev.value) { void queryFormal(1); return }
  rows.value = state.value.waits.filter(item =>
    (!checked.lotNo || !filters.lotNo || item.lotNo === filters.lotNo) &&
    (!checked.opNo || !filters.opNo || item.opNo === filters.opNo) &&
    (!waitTimeEnabled.value || waitTime.value === null || item.waitTime === waitTime.value))
    .sort((a, b) => a.lotNo.localeCompare(b.lotNo) || a.opNo.localeCompare(b.opNo) || a.waitTime - b.waitTime)
  selectedKey.value = ''; searched.value = true; page.value = 1; hasMore.value = false; message.value = `查得 ${rows.value.length} 筆預先等待。`
}
function apiUrl(path: string, query: URLSearchParams): URL {
  const base = props.apiBaseUrl.trim().replace(/\/+$/, '')
  if (!base) throw new Error('目前環境尚未設定 API 位址。')
  const url = new URL(path.replace(/^\/+/, ''), new URL(`${base}/`, location.origin))
  query.forEach((value, key) => url.searchParams.set(key, value))
  return url
}
function readPending(): void {
  pendingRelease.value = null; pendingStorageError.value = false
  if (dev.value || !props.currentUserNo) return
  try {
    const raw = window.sessionStorage.getItem(pendingKey.value)
    if (!raw) return
    const saved = JSON.parse(raw) as PendingRelease
    if (typeof saved?.requestId === 'string' && typeof saved.payload?.lotNo === 'string' &&
        typeof saved.payload?.opNo === 'string' && (saved.payload?.waitTime === 0 || saved.payload?.waitTime === 1) &&
        typeof saved.payload?.version === 'string' && saved.payload.version) pendingRelease.value = saved
    else { pendingStorageError.value = true; errorText.value = '無法讀取上次待確認的操作紀錄，請先查詢現況。' }
  } catch { pendingStorageError.value = true; errorText.value = '無法讀取本機待確認紀錄，暫時無法安全解除。' }
}
function clearPending(): void {
  if (releaseBusy.value) return
  try { window.sessionStorage.removeItem(pendingKey.value) }
  catch { errorText.value = '無法清除本機待確認紀錄。'; return }
  pendingRelease.value = null; pendingStorageError.value = false; selectedKey.value = ''; rows.value = []; searched.value = false
  message.value = '已清除本機紀錄；請重新查詢確認實際狀態。'; errorText.value = ''
}
function requestRelease(): void {
  if (dev.value) { release(); return }
  if (!canRelease.value) {
    errorText.value = selected.value && !selected.value.version ? '解除服務尚未就緒，請重新查詢。' : '請先選取可解除的預先等待。'
    return
  }
  releaseConfirmOpen.value = true
}
async function confirmRelease(): Promise<void> {
  if (!canRelease.value || !selected.value || !selected.value.version) { releaseConfirmOpen.value = false; return }
  const row = selected.value
  let attempt: PendingRelease
  try {
    attempt = { requestId: crypto.randomUUID(), payload: { lotNo: row.lotNo, opNo: row.opNo, waitTime: row.waitTime, version: row.version! } }
    window.sessionStorage.setItem(pendingKey.value, JSON.stringify(attempt))
  } catch { releaseConfirmOpen.value = false; errorText.value = '無法保存待確認紀錄，未送出解除。'; return }
  pendingRelease.value = attempt
  releaseConfirmOpen.value = false
  await sendPending(attempt)
}
async function sendPending(attempt: PendingRelease): Promise<void> {
  if (releaseBusy.value || dev.value || !props.currentUserNo) return
  releaseBusy.value = true; errorText.value = ''; message.value = '正在解除預先等待…'
  const storageKey = pendingKey.value
  const abort = new AbortController()
  const timeout = window.setTimeout(() => abort.abort(), 15000)
  try {
    const response = await fetch(apiUrl('api/wip/future-wait-release/release', new URLSearchParams()), {
      method: 'POST', credentials: 'include', cache: 'no-store', signal: abort.signal,
      headers: { 'Content-Type': 'application/json', Accept: 'application/json', 'Idempotency-Key': attempt.requestId },
      body: JSON.stringify(attempt.payload),
    })
    const body = await response.json().catch(() => null) as { released?: boolean; replayed?: boolean; detail?: string; title?: string } | null
    if (!response.ok || body?.released !== true) throw new Error(body?.detail || body?.title || `HTTP ${response.status}`)
    try { window.sessionStorage.removeItem(storageKey) } catch { /* a later retry is idempotent */ }
    if (pendingKey.value === storageKey) {
      pendingRelease.value = null; selectedKey.value = ''
      const successMessage = body.replayed ? '已確認先前解除成功。' : '預先等待已解除。'
      message.value = successMessage
      if (searched.value) {
        await queryFormal(1)
        if (!errorText.value) message.value = successMessage
        else errorText.value = `${successMessage} ${errorText.value}`
      }
    }
  } catch (cause) {
    if (pendingKey.value === storageKey) {
      errorText.value = '解除結果尚未確認；請使用相同請求重試或查詢現況。' + (cause instanceof Error && cause.name !== 'AbortError' ? ` ${cause.message}` : '')
      message.value = '待確認操作保留於本機。'
    }
  } finally { window.clearTimeout(timeout); releaseBusy.value = false }
}
async function queryFormal(targetPage: number): Promise<void> {
  const lotNo = checked.lotNo ? filters.lotNo.trim().toUpperCase() : ''
  const opNo = checked.opNo ? filters.opNo.trim().toUpperCase() : ''
  const selectedWaitTime = waitTimeEnabled.value ? waitTime.value : null
  if (!lotNo && !opNo && selectedWaitTime === null) {
    rows.value = []; selectedKey.value = ''; page.value = 1; hasMore.value = false; searched.value = true
    errorText.value = formalQueryMessage; message.value = '查詢未完成。'; return
  }
  const query = new URLSearchParams({ page: String(targetPage), pageSize: '50' })
  if (lotNo) query.set('lotNo', lotNo)
  if (opNo) query.set('opNo', opNo)
  if (selectedWaitTime !== null) query.set('waitTime', String(selectedWaitTime))
  const epoch = ++queryEpoch
  loading.value = true; errorText.value = ''; rows.value = []; selectedKey.value = ''; searched.value = true
  try {
    const response = await fetch(apiUrl('api/wip/future-wait-release', query), {
      credentials: 'include', headers: { Accept: 'application/json' }, cache: 'no-store',
    })
    if (response.status === 401) { window.location.assign(import.meta.env.BASE_URL); throw new Error('登入狀態已逾期，請重新登入。') }
    const body = await response.json().catch(() => null) as Wait[] | { title?: string; detail?: string; message?: string } | null
    if (!response.ok) {
      const problem = body as { title?: string; detail?: string; message?: string } | null
      throw new Error(problem?.detail || problem?.message || problem?.title || `API 回應錯誤 (${response.status})。`)
    }
    if (epoch !== queryEpoch) return
    rows.value = Array.isArray(body) ? body.map(item => ({ ...item, createdAt: (item as Wait & { createDate?: string | null }).createDate ?? null })) : []
    page.value = Number(response.headers.get('X-Page')) || targetPage
    hasMore.value = response.headers.get('X-Has-More')?.toLowerCase() === 'true'
    message.value = `第 ${page.value} 頁，${rows.value.length} 筆${hasMore.value ? '，還有下一頁。' : '。'}`
  } catch (cause) {
    if (epoch !== queryEpoch) return
    rows.value = []; page.value = 1; hasMore.value = false
    errorText.value = cause instanceof Error ? cause.message : '預先等待查詢失敗。'
    message.value = '查詢未完成。'
  } finally { if (epoch === queryEpoch) loading.value = false }
}
function release(): void { if (unavailable()) return;
  errorText.value = ''
  if (!dev.value || !selected.value) { errorText.value = '請先選取一筆預先等待。'; return }
  const picked = selected.value
  let current: MockState
  try {
    const data = JSON.parse(window.localStorage.getItem(storageKey) || 'null') as unknown
    current = data && typeof data === 'object' && 'lots' in data && 'waits' in data && Array.isArray(data.lots) && Array.isArray(data.waits) ? data as MockState : seed()
  } catch { errorText.value = '無法讀取 DEV 狀態'; return }
  const live = current.waits.find(item => rowKey(item) === rowKey(picked))
  if (!live || live.createdAt !== picked.createdAt || live.description !== picked.description) { errorText.value = '設定已變更，請重新查詢。'; return }
  current.waits = current.waits.filter(item => rowKey(item) !== rowKey(picked))
  try { window.localStorage.setItem(storageKey, JSON.stringify(current)) } catch { errorText.value = '瀏覽器無法儲存 DEV 狀態'; return }
  state.value = current; query(); message.value = `DEV 已模擬解除 ${picked.lotNo} / ${picked.opNo} 的 ${picked.waitTime === 0 ? 'Start' : 'End'} 預先等待，未更新 MES。`
}
onMounted(() => { if (dev.value) load(); else readPending() })
onBeforeUnmount(() => { ++queryEpoch; ++lookupEpoch })
watch([() => props.apiBaseUrl, () => props.currentUserNo], () => { ++queryEpoch; ++lookupEpoch; rows.value = []; selectedKey.value = ''; loading.value = false; lookupValues.value = []; lookupError.value = ''; lookupHasMore.value = false; lookupBusy.value = false; readPending() }, { flush: 'sync' })
watch(lookupKeyword, () => {
  ++lookupEpoch; lookupValues.value = []; lookupError.value = ''; lookupHasMore.value = false; lookupBusy.value = false
}, { flush: 'sync' })
watch(lookupOpen, () => {
  ++lookupEpoch; lookupValues.value = []; lookupError.value = ''; lookupHasMore.value = false; lookupBusy.value = false
}, { flush: 'sync' })
watch(selectedKey, () => { releaseConfirmOpen.value = false })
watch([() => filters.lotNo, () => filters.opNo, () => checked.lotNo, () => checked.opNo, waitTimeEnabled, waitTime], () => {
  ++queryEpoch; rows.value = []; selectedKey.value = ''; searched.value = false; hasMore.value = false; loading.value = false
}, { flush: 'sync' })
watch(dev, enabled => { ++lookupEpoch; lookupValues.value = []; lookupError.value = ''; lookupHasMore.value = false; lookupBusy.value = false; if (enabled) { errorText.value = ''; message.value = initialMessage; load() } else { state.value = { lots: [], waits: [] }; rows.value = []; selectedKey.value = ''; lookupOpen.value = false; searched.value = false; page.value = 1; hasMore.value = false; for (const key of Object.keys(filters) as TextFilterKey[]) { filters[key] = ''; checked[key] = false }; waitTimeEnabled.value = false; waitTime.value = null; errorText.value = ''; message.value = formalQueryMessage } }, { flush: 'sync' })
</script>

<template>
  <section class="wp507-page">
    <div v-if="dev" class="dev-banner">DEV 假資料；若已在 WP505 設定，會讀取同一份本機資料。Release 依 Lot/OP/WaitTime 解除一筆。</div>
    <h1>預先等待解除 <small>FUTURE WAIT RELEASE · WP507</small></h1>
    <p v-if="errorText" class="notice error" role="alert">{{ errorText }}</p><p v-else class="notice" role="status">{{ message }}</p>
    <div v-if="!dev && pendingRelease" class="pending-notice" role="status">
      <span>有一筆解除結果待確認：{{ pendingRelease.payload.lotNo }}／{{ pendingRelease.payload.opNo }}／{{ pendingRelease.payload.waitTime === 0 ? 'Start' : 'End' }}。清除本機紀錄不代表交易成功或失敗。</span>
      <button type="button" class="mes-button" :disabled="releaseBusy" @click="sendPending(pendingRelease)">{{ releaseBusy ? '確認中…' : '重試確認' }}</button>
      <button type="button" class="mes-button" :disabled="releaseBusy" @click="clearPending">清除本機紀錄並重新查詢</button>
    </div>
    <div v-if="!dev && pendingStorageError" class="pending-notice" role="status">
      <span>無法讀取本機待確認紀錄；清除本機紀錄不代表交易成功或失敗。</span>
      <button type="button" class="mes-button" @click="clearPending">清除本機紀錄並重新查詢</button>
    </div>
    <p v-if="!dev && selected && !selected.version" class="notice" role="status">解除服務尚未就緒，請重新查詢。</p>
    <fieldset class="query-frame">
      <legend>Query</legend>
      <div class="query-fields">
        <label class="lot-field"><input v-model="checked.lotNo" type="checkbox" :disabled="loading" @change="setFilterEnabled('lotNo')"> Lot No <input v-model="filters.lotNo" class="mes-input yellow" :disabled="loading" @keydown.enter.prevent="query"></label>
        <label class="op-field"><input v-model="checked.opNo" type="checkbox" :disabled="loading" @change="setFilterEnabled('opNo')"> OP No <input v-model="filters.opNo" class="mes-input yellow" :disabled="loading" @keydown.enter.prevent="query"><button type="button" class="lookup-button" :disabled="loading" @click="openOpLookup">...</button></label>
        <div class="time-field"><label><input v-model="waitTimeEnabled" type="checkbox" :disabled="loading" @change="setWaitTimeEnabled"> Wait Time</label><span><label><input v-model="waitTime" type="radio" :value="0" :disabled="loading" @change="waitTimeEnabled = true"> Start</label><label><input v-model="waitTime" type="radio" :value="1" :disabled="loading" @change="waitTimeEnabled = true"> End</label></span></div>
        <button type="button" class="mes-button query-button" :disabled="loading" @click="query">{{ loading ? '查詢中…' : 'Query' }}</button>
      </div>
      <div v-if="lookupOpen" class="lookup-options">
        <template v-if="dev"><button v-for="opNo in opOptions" :key="opNo" type="button" @click="chooseOp(opNo)">{{ opNo }}</button><span v-if="!opOptions.length">沒有 DEV 作業站候選。</span></template>
        <template v-else><div class="lookup-search"><input v-model="lookupKeyword" class="mes-input" maxlength="20" placeholder="輸入 OP No" @keydown.enter.prevent="searchOps"><button type="button" class="mes-button" :disabled="lookupBusy" @click="searchOps">{{ lookupBusy ? '查找中…' : '查找' }}</button></div><p v-if="lookupError" class="lookup-error" role="status">{{ lookupError }}</p><button v-for="option in lookupValues" :key="option.opNo" type="button" @click="chooseOp(option.opNo)">{{ option.opNo }} · {{ option.opName }}</button></template>
      </div>
    </fieldset>
    <fieldset class="data-frame">
      <legend>Future Wait Data</legend>
      <div class="data-main">
        <div class="grid-wrap"><table><thead><tr><th>Lot No.</th><th>OP No.</th><th>Wait Time</th><th>Description</th><th>Creator</th><th>Create Date</th></tr></thead><tbody><tr v-for="item in rows" :key="rowKey(item)" :class="{active: selectedKey === rowKey(item)}" tabindex="0" @click="selectedKey = rowKey(item)" @keydown.enter="selectedKey = rowKey(item)"><td>{{ item.lotNo }}</td><td>{{ item.opNo }}</td><td>{{ item.waitTime === 0 ? 'Start' : item.waitTime === 1 ? 'End' : item.waitTime }}</td><td>{{ item.description || '' }}</td><td>{{ item.creator || '' }}</td><td>{{ displayDate(item.createdAt) }}</td></tr><tr v-if="!rows.length"><td colspan="6" class="empty">{{ loading ? '查詢中…' : searched ? '沒有符合條件的預先等待。' : '請輸入查詢條件後按 Query。' }}</td></tr></tbody></table></div>
        <div class="actions"><button type="button" class="mes-button primary" :disabled="dev ? !selected : !canRelease" @click="requestRelease">Release</button><button type="button" class="mes-button" @click="emit('close')">Close (X)</button></div>
      </div>
      <div class="grid-footer"><p class="count">{{ dev ? `資料總筆數 ${rows.length}` : `第 ${page} 頁 · 本頁 ${rows.length} 筆` }}</p><div v-if="!dev && searched" class="page-actions"><button type="button" class="mes-button" :disabled="loading || page <= 1" @click="queryFormal(page - 1)">上一頁</button><button type="button" class="mes-button" :disabled="loading || !hasMore" @click="queryFormal(page + 1)">下一頁</button></div></div>
    </fieldset>
    <div v-if="releaseConfirmOpen && selected" class="confirm-backdrop" role="presentation">
      <section class="confirm-dialog" role="dialog" aria-modal="true" aria-label="確認解除預先等待">
        <p>確定解除 {{ selected.lotNo }}／{{ selected.opNo }} 的 {{ selected.waitTime === 0 ? 'Start' : 'End' }} 預先等待？</p>
        <div><button type="button" class="mes-button" @click="releaseConfirmOpen = false">取消</button><button type="button" class="mes-button primary" @click="confirmRelease">確認解除</button></div>
      </section>
    </div>
  </section>
</template>

<style scoped>
.wp507-page{height:100%;min-height:0;box-sizing:border-box;display:flex;flex-direction:column;gap:7px;padding:9px;background:#f7f5ee;color:#333;font:13px Arial,"Microsoft JhengHei",sans-serif}
.dev-banner{padding:6px 9px;border:1px solid #d8c994;background:#fff8dc;color:#66531e}h1{margin:0;font-size:18px}h1 small{font-size:12px;font-weight:400;color:#777}.notice{margin:0;min-height:18px}.notice.error{padding:5px 8px;border:1px solid #d6aaa6;background:#fff0ef;color:#99251e}
.pending-notice{display:flex;gap:8px;align-items:center;flex-wrap:wrap;padding:7px;border:1px solid #d8c994;background:#fff8dc;color:#66531e}.confirm-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;background:#0006}.confirm-dialog{max-width:440px;padding:18px;background:#fff;border:1px solid #aaa}.confirm-dialog div{display:flex;justify-content:flex-end;gap:8px}
fieldset{position:relative;min-width:0;margin:0;padding:7px 8px;border:1px solid #bbb;background:#fff}legend{padding:0 5px}
.query-fields{display:grid;grid-template-columns:300px 310px minmax(10px,1fr) 86px;grid-template-areas:"lot op . ." "time . . query";align-items:center;gap:7px 12px}.query-fields>label{display:flex;align-items:center;gap:4px;white-space:nowrap}.lot-field{grid-area:lot}.op-field{grid-area:op}.time-field{grid-area:time;display:flex;align-items:center;gap:5px;white-space:nowrap}.time-field>span{display:flex;gap:9px;padding:4px 8px;border:1px solid #bbb}.query-button{grid-area:query}.query-fields .mes-input{width:125px;margin-left:auto}
.mes-input{height:26px;min-width:0;padding:3px 5px;box-sizing:border-box;border:1px solid #888;font:inherit}.yellow{background:#fff0b3!important}.mes-button,.lookup-button{min-height:29px;padding:3px 10px;border:1px solid #bbb;border-radius:3px;background:linear-gradient(#fff,#f2f2f2);color:#333;font:inherit;cursor:pointer}.lookup-button{min-width:27px;padding:1px}.mes-button:disabled,.lookup-button:disabled{color:#999;cursor:default}.mes-button.primary{background:#f3a62a;border-color:#e99512;color:#fff}
.lookup-options{position:absolute;z-index:5;top:100%;left:315px;display:flex;flex-wrap:wrap;align-items:center;gap:5px;max-width:min(640px,85vw);max-height:240px;overflow:auto;padding:7px;border:1px solid #aaa;background:#fffbe9;box-shadow:0 3px 9px #0002}.lookup-options button{padding:3px 7px;border:1px solid #bbb;background:#fff;cursor:pointer}.lookup-search{display:flex;gap:6px;flex-basis:100%}.lookup-search input{flex:1}.lookup-error{flex-basis:100%;margin:2px 0;color:#775b22}.data-frame{flex:1;min-height:200px;display:flex;flex-direction:column}.data-main{display:flex;flex:1;min-height:0;gap:10px}.grid-wrap{flex:1;min-width:0;min-height:100px;overflow:auto;border:1px solid #aaa}.grid-wrap table{width:100%;min-width:650px;border-collapse:collapse;white-space:nowrap}.grid-wrap th{position:sticky;top:0;padding:5px 7px;border:1px solid #d4d4d4;background:#ead591;text-align:left;font-weight:500}.grid-wrap td{padding:4px 6px;border:1px solid #d4d4d4;background:#ffe89c}.grid-wrap tr.active td{background:#f4ca68}.grid-wrap tr{cursor:pointer}.empty{text-align:center!important;background:#fff!important;color:#777;height:33px}.actions{display:flex;flex-direction:column;justify-content:space-between;gap:8px}.actions .mes-button{width:86px}.grid-footer{display:flex;align-items:center;justify-content:space-between;gap:8px}.count{margin:4px 0 0;color:#777}.page-actions{display:flex;gap:6px}.page-actions .mes-button{min-height:25px;padding:2px 8px}
@media(max-width:810px){.query-fields{grid-template-columns:minmax(0,1fr) minmax(0,1fr);grid-template-areas:"lot op" "time ." "query query"}.query-button{justify-self:end;width:86px}}
</style>
