<script setup lang="ts">
import { onUnmounted, ref, watch } from 'vue'

type Lot = { lotNo: string; orgLotNo: string; lotState: number; moNo: string; productNo: string; productVersion: string; lotSerial: string | null }
type PropertyRow = { propertyNo: string; propertyName: string | null; propertyValue: string | null; lotSerial: string | null; dataType: number | null }
type ComponentRow = { componentNo: string; goodQty: number | null; scrapQty: number | null; status: number; lotSerial: string | null }
type PageInfo = { page: number; hasMore: boolean }

const props = defineProps<{ apiBaseUrl: string }>()
const emit = defineEmits<{ close: [] }>()
const pageSize = 50
const lotNo = ref('')
const lot = ref<Lot | null>(null)
const activeTab = ref<'lot' | 'components'>('lot')
const lotProperties = ref<PropertyRow[]>([])
const lotPropertiesPage = ref(1)
const lotPropertiesHasMore = ref(false)
const lotPropertiesLoading = ref(false)
const components = ref<ComponentRow[]>([])
const componentsPage = ref(1)
const componentsHasMore = ref(false)
const componentsLoading = ref(false)
const selectedComponent = ref<ComponentRow | null>(null)
const componentProperties = ref<PropertyRow[]>([])
const componentPropertiesPage = ref(1)
const componentPropertiesHasMore = ref(false)
const componentPropertiesLoading = ref(false)
const loading = ref(false)
const error = ref('')
const notice = ref('輸入 Lot No 後查詢正式批資料、批屬性與元件清單。此頁為唯讀。')
let lotEpoch = 0
let lotPropertyEpoch = 0
let componentEpoch = 0
let componentPropertyEpoch = 0

onUnmounted(() => { lotEpoch += 1; lotPropertyEpoch += 1; componentEpoch += 1; componentPropertyEpoch += 1 })
watch(() => props.apiBaseUrl, () => clearState('API 位址已變更，請重新查詢。'))

function endpoint(path: string, params: Record<string, string | number> = {}): URL {
  const base = props.apiBaseUrl.trim()
  if (!base) throw new Error('目前環境尚未設定 API 位址。')
  const url = new URL(base, window.location.origin)
  if (url.protocol !== 'https:' && url.hostname !== 'localhost' && url.hostname !== '127.0.0.1')
    throw new Error('API 連線必須使用 HTTPS。')
  url.pathname = `${url.pathname.replace(/\/+$/, '')}/api/wip/lot-property-adjust${path}`
  url.search = ''
  Object.entries(params).forEach(([key, value]) => url.searchParams.set(key, String(value)))
  return url
}

function pageInfo(response: Response, fallbackPage: number): PageInfo {
  return {
    page: Number(response.headers.get('X-Page')) || fallbackPage,
    hasMore: response.headers.get('X-Has-More')?.toLowerCase() === 'true',
  }
}

async function getJson<T>(url: URL): Promise<T> {
  const response = await fetch(url, { method: 'GET', credentials: 'include', cache: 'no-store', headers: { Accept: 'application/json' } })
  const body = await response.json().catch(() => null) as unknown
  if (!response.ok) {
    const problem = body && typeof body === 'object' ? body as { detail?: string; title?: string } : null
    throw new Error(errorText(response.status, problem?.detail || problem?.title))
  }
  return body as T
}

async function getPage<T>(url: URL, targetPage: number): Promise<{ rows: T[]; info: PageInfo }> {
  const response = await fetch(url, { method: 'GET', credentials: 'include', cache: 'no-store', headers: { Accept: 'application/json' } })
  const body = await response.json().catch(() => null) as unknown
  if (!response.ok) {
    const problem = body && typeof body === 'object' ? body as { detail?: string; title?: string } : null
    throw new Error(errorText(response.status, problem?.detail || problem?.title))
  }
  if (!Array.isArray(body)) throw new Error('API 回傳格式不符，請聯絡系統管理員。')
  return { rows: body as T[], info: pageInfo(response, targetPage) }
}

function errorText(status: number, detail?: string): string {
  if (status === 400) return detail || '查詢條件或分頁無效。'
  if (status === 401) return '登入狀態已失效，請重新登入後再查詢。'
  if (status === 404) return detail || '找不到指定生產批或元件。'
  if (status === 409) return detail || '資料已變更，請重新查詢。'
  if (status === 503) return detail || '目前無法查詢生產批屬性，請稍後重試。'
  return detail || `查詢失敗（HTTP ${status}）。`
}

function clearState(message: string): void {
  lotEpoch += 1
  lotPropertyEpoch += 1
  componentEpoch += 1
  componentPropertyEpoch += 1
  loading.value = false
  lot.value = null
  lotProperties.value = []
  components.value = []
  lotPropertiesPage.value = 1
  lotPropertiesHasMore.value = false
  componentsPage.value = 1
  componentsHasMore.value = false
  selectedComponent.value = null
  componentProperties.value = []
  componentPropertiesPage.value = 1
  componentPropertiesHasMore.value = false
  activeTab.value = 'lot'
  lotPropertiesLoading.value = false
  componentsLoading.value = false
  componentPropertiesLoading.value = false
  error.value = ''
  notice.value = message
}

async function searchLot(): Promise<void> {
  error.value = ''
  const normalized = lotNo.value.trim().toUpperCase()
  lotNo.value = normalized
  clearState(normalized ? '正在查詢正式生產批…' : '輸入 Lot No 後查詢正式批資料。')
  if (!normalized || normalized.length > 50) {
    error.value = 'Lot No 必填，去除空白後長度須在 1 至 50 個字元。'
    notice.value = ''
    return
  }
  // clearState invalidates earlier requests; set a fresh token for this lookup.
  const requestEpoch = ++lotEpoch
  loading.value = true
  try {
    const lotResult = await getJson<Lot>(endpoint(`/lots/${encodeURIComponent(normalized)}`))
    if (requestEpoch !== lotEpoch) return
    lot.value = lotResult
    notice.value = '已載入批資料，正在查詢批屬性與元件。'
    await Promise.all([loadLotProperties(1), loadComponents(1)])
    if (requestEpoch === lotEpoch) notice.value = '正式資料已載入；選擇元件可查詢其屬性。此頁為唯讀。'
  } catch (cause) {
    if (requestEpoch !== lotEpoch) return
    error.value = cause instanceof Error ? cause.message : '查詢失敗，請稍後重試。'
    notice.value = ''
  } finally {
    if (requestEpoch === lotEpoch) loading.value = false
  }
}

async function loadLotProperties(targetPage: number): Promise<void> {
  const currentLot = lot.value
  if (!currentLot) return
  const epoch = ++lotPropertyEpoch
  lotPropertiesLoading.value = true
  error.value = ''
  try {
    const result = await getPage<PropertyRow>(endpoint(`/lots/${encodeURIComponent(currentLot.lotNo)}/properties`, { page: targetPage, pageSize }), targetPage)
    if (epoch !== lotPropertyEpoch) return
    lotProperties.value = result.rows
    lotPropertiesPage.value = result.info.page
    lotPropertiesHasMore.value = result.info.hasMore
  } catch (cause) {
    if (epoch !== lotPropertyEpoch) return
    error.value = cause instanceof Error ? cause.message : '查詢批屬性失敗。'
  } finally {
    if (epoch === lotPropertyEpoch) lotPropertiesLoading.value = false
  }
}

async function loadComponents(targetPage: number): Promise<void> {
  const currentLot = lot.value
  if (!currentLot) return
  const epoch = ++componentEpoch
  componentsLoading.value = true
  error.value = ''
  try {
    const result = await getPage<ComponentRow>(endpoint(`/lots/${encodeURIComponent(currentLot.lotNo)}/components`, { page: targetPage, pageSize }), targetPage)
    if (epoch !== componentEpoch) return
    components.value = result.rows
    componentsPage.value = result.info.page
    componentsHasMore.value = result.info.hasMore
    if (!result.rows.some(row => row.componentNo === selectedComponent.value?.componentNo)) {
      selectedComponent.value = null
      componentProperties.value = []
    }
  } catch (cause) {
    if (epoch !== componentEpoch) return
    error.value = cause instanceof Error ? cause.message : '查詢元件清單失敗。'
  } finally {
    if (epoch === componentEpoch) componentsLoading.value = false
  }
}

function selectComponent(component: ComponentRow): void {
  selectedComponent.value = component
  componentProperties.value = []
  void loadComponentProperties(1)
}

async function loadComponentProperties(targetPage: number): Promise<void> {
  const currentLot = lot.value
  const component = selectedComponent.value
  if (!currentLot || !component) return
  const epoch = ++componentPropertyEpoch
  componentPropertiesLoading.value = true
  error.value = ''
  try {
    const path = `/lots/${encodeURIComponent(currentLot.lotNo)}/components/${encodeURIComponent(component.componentNo)}/properties`
    const result = await getPage<PropertyRow>(endpoint(path, { page: targetPage, pageSize }), targetPage)
    if (epoch !== componentPropertyEpoch) return
    componentProperties.value = result.rows
    componentPropertiesPage.value = result.info.page
    componentPropertiesHasMore.value = result.info.hasMore
  } catch (cause) {
    if (epoch !== componentPropertyEpoch) return
    error.value = cause instanceof Error ? cause.message : '查詢元件屬性失敗。'
  } finally {
    if (epoch === componentPropertyEpoch) componentPropertiesLoading.value = false
  }
}

function formatQty(value: number | null): string { return value === null ? '—' : Number(value).toLocaleString('zh-TW', { maximumFractionDigits: 4 }) }
</script>

<template>
  <section class="wp913-api" aria-label="生產批屬性調整唯讀查詢">
    <header class="wp913-api__header"><div><p class="wp913-api__eyebrow">WIP · WP913</p><h1>生產批屬性調整</h1></div><button type="button" class="wp913-api__button" @click="emit('close')">Close (X)</button></header>
    <p class="wp913-api__notice" role="status" aria-live="polite">{{ error || notice }}</p>
    <form class="wp913-api__query" @submit.prevent="searchLot"><label for="wp913-lot">Lot No</label><input id="wp913-lot" v-model="lotNo" maxlength="50" autocomplete="off" :disabled="loading"><button type="submit" class="wp913-api__button wp913-api__button--primary" :disabled="loading">{{ loading ? '查詢中…' : '查詢' }}</button></form>
    <section v-if="lot" class="wp913-api__lot"><h2>批資料</h2><dl><div><dt>Lot No</dt><dd>{{ lot.lotNo }}</dd></div><div><dt>原始批號</dt><dd>{{ lot.orgLotNo || '—' }}</dd></div><div><dt>狀態代碼</dt><dd>{{ lot.lotState }}</dd></div><div><dt>MONo</dt><dd>{{ lot.moNo }}</dd></div><div><dt>Product No</dt><dd>{{ lot.productNo }}</dd></div><div><dt>Version</dt><dd>{{ lot.productVersion }}</dd></div><div><dt>LotSerial</dt><dd>{{ lot.lotSerial || '—' }}</dd></div></dl></section>
    <nav v-if="lot" class="wp913-api__tabs" aria-label="屬性範圍"><button type="button" :class="{ active: activeTab === 'lot' }" @click="activeTab = 'lot'">Lot Properties</button><button type="button" :class="{ active: activeTab === 'components' }" @click="activeTab = 'components'">Components</button></nav>
    <section v-if="lot && activeTab === 'lot'" class="wp913-api__panel"><header class="wp913-api__section-head"><h2>批屬性</h2><span>第 {{ lotPropertiesPage }} 頁</span></header><div class="wp913-api__table-wrap"><table><thead><tr><th>Property No</th><th>Property Name</th><th>Property Value</th><th>Data Type</th><th>LotSerial</th></tr></thead><tbody><tr v-for="row in lotProperties" :key="`${row.propertyNo}|${row.lotSerial || ''}`"><td>{{ row.propertyNo }}</td><td>{{ row.propertyName || '—' }}</td><td>{{ row.propertyValue ?? '—' }}</td><td>{{ row.dataType ?? '—' }}</td><td>{{ row.lotSerial || '—' }}</td></tr><tr v-if="lotPropertiesLoading"><td colspan="5" class="empty">正在讀取批屬性…</td></tr><tr v-else-if="!lotProperties.length && !error"><td colspan="5" class="empty">此批目前沒有屬性資料。</td></tr></tbody></table></div><div class="wp913-api__pager"><span>第 {{ lotPropertiesPage }} 頁</span><button type="button" :disabled="lotPropertiesLoading || lotPropertiesPage <= 1" @click="loadLotProperties(lotPropertiesPage - 1)">上一頁</button><button type="button" :disabled="lotPropertiesLoading || !lotPropertiesHasMore" @click="loadLotProperties(lotPropertiesPage + 1)">下一頁</button></div></section>
    <section v-if="lot && activeTab === 'components'" class="wp913-api__panel"><header class="wp913-api__section-head"><h2>批次元件</h2><span>第 {{ componentsPage }} 頁</span></header><div class="wp913-api__table-wrap"><table><thead><tr><th>Component No</th><th>Good Qty</th><th>Scrap Qty</th><th>Status</th><th>LotSerial</th></tr></thead><tbody><tr v-for="row in components" :key="row.componentNo" tabindex="0" :class="{ selected: selectedComponent?.componentNo === row.componentNo }" @click="selectComponent(row)" @keydown.enter.space.prevent="selectComponent(row)"><td>{{ row.componentNo }}</td><td class="numeric">{{ formatQty(row.goodQty) }}</td><td class="numeric">{{ formatQty(row.scrapQty) }}</td><td>{{ row.status }}</td><td>{{ row.lotSerial || '—' }}</td></tr><tr v-if="componentsLoading"><td colspan="5" class="empty">正在讀取元件…</td></tr><tr v-else-if="!components.length && !error"><td colspan="5" class="empty">此批目前沒有元件資料。</td></tr></tbody></table></div><div class="wp913-api__pager"><span>第 {{ componentsPage }} 頁</span><button type="button" :disabled="componentsLoading || componentsPage <= 1" @click="loadComponents(componentsPage - 1)">上一頁</button><button type="button" :disabled="componentsLoading || !componentsHasMore" @click="loadComponents(componentsPage + 1)">下一頁</button></div>
      <section v-if="selectedComponent" class="wp913-api__subpanel"><header class="wp913-api__section-head"><h3>元件屬性：{{ selectedComponent.componentNo }}</h3><span>第 {{ componentPropertiesPage }} 頁</span></header><div class="wp913-api__table-wrap"><table><thead><tr><th>Property No</th><th>Property Name</th><th>Property Value</th><th>Data Type</th><th>LotSerial</th></tr></thead><tbody><tr v-for="row in componentProperties" :key="`${row.propertyNo}|${row.lotSerial || ''}`"><td>{{ row.propertyNo }}</td><td>{{ row.propertyName || '—' }}</td><td>{{ row.propertyValue ?? '—' }}</td><td>{{ row.dataType ?? '—' }}</td><td>{{ row.lotSerial || '—' }}</td></tr><tr v-if="componentPropertiesLoading"><td colspan="5" class="empty">正在讀取元件屬性…</td></tr><tr v-else-if="!componentProperties.length && !error"><td colspan="5" class="empty">此元件目前沒有屬性資料。</td></tr></tbody></table></div><div class="wp913-api__pager"><span>第 {{ componentPropertiesPage }} 頁</span><button type="button" :disabled="componentPropertiesLoading || componentPropertiesPage <= 1" @click="loadComponentProperties(componentPropertiesPage - 1)">上一頁</button><button type="button" :disabled="componentPropertiesLoading || !componentPropertiesHasMore" @click="loadComponentProperties(componentPropertiesPage + 1)">下一頁</button></div></section>
    </section>
    <p class="wp913-api__footnote">正式模式唯讀；新增、修改、刪除及定義 lookup 未在此頁啟用。僅 DEV preview 使用假資料與互動。</p>
  </section>
</template>

<style scoped>
.wp913-api{box-sizing:border-box;display:flex;min-height:0;height:100%;flex-direction:column;gap:8px;padding:12px;background:#f7f5ee;color:var(--ink,#26251f);font:inherit;overflow:auto}.wp913-api__header{display:flex;align-items:center;justify-content:space-between;gap:12px}.wp913-api__header h1{margin:0;font-size:1.2rem}.wp913-api__eyebrow{margin:0 0 3px;color:var(--muted,#777366);font-size:.76rem;letter-spacing:.05em}.wp913-api__notice{min-height:1.3em;margin:0;color:var(--muted,#625f54)}.wp913-api__query,.wp913-api__lot,.wp913-api__panel{padding:9px;border:1px solid #cbc7b8;background:#fffefa}.wp913-api__query{display:flex;align-items:center;gap:8px}.wp913-api__query input{box-sizing:border-box;min-width:min(400px,60vw);min-height:30px;padding:4px 7px;border:1px solid #aaa696;font:inherit}.wp913-api__button,.wp913-api__pager button,.wp913-api__tabs button{min-height:29px;padding:4px 10px;border:1px solid #615e52;border-radius:3px;background:#fff;color:inherit;font:inherit;cursor:pointer}.wp913-api__button--primary,.wp913-api__tabs button.active{background:#3b3930;color:#fff}.wp913-api__button:disabled,.wp913-api__pager button:disabled,.wp913-api__tabs button:disabled{cursor:wait;opacity:.55}.wp913-api__lot h2,.wp913-api__section-head h2,.wp913-api__section-head h3{margin:0;font-size:.98rem}.wp913-api__lot dl{display:flex;flex-wrap:wrap;gap:8px 20px;margin:8px 0 0}.wp913-api__lot dl div{min-width:110px}.wp913-api__lot dt{color:var(--muted,#777366);font-size:.75rem}.wp913-api__lot dd{margin:2px 0 0}.wp913-api__tabs{display:flex;gap:6px}.wp913-api__panel{min-height:180px}.wp913-api__section-head{display:flex;align-items:center;justify-content:space-between;margin-bottom:7px}.wp913-api__section-head span,.wp913-api__footnote{color:var(--muted,#777366);font-size:.78rem}.wp913-api__table-wrap{max-height:31vh;overflow:auto;border:1px solid #e1ded4}.wp913-api table{width:100%;min-width:760px;border-collapse:collapse;font-size:.82rem}.wp913-api th,.wp913-api td{padding:6px 8px;border-bottom:1px solid #e1ded4;text-align:left;white-space:nowrap}.wp913-api th{position:sticky;top:0;z-index:1;background:#ece9de}.wp913-api tbody tr[tabindex]{cursor:pointer}.wp913-api tbody tr.selected{background:#e8e4d7}.wp913-api .numeric{text-align:right;font-variant-numeric:tabular-nums}.wp913-api .empty{text-align:center;color:var(--muted,#777366);padding:14px}.wp913-api__pager{display:flex;align-items:center;justify-content:flex-end;gap:7px;margin-top:7px}.wp913-api__pager span{margin-right:auto;color:var(--muted,#777366);font-size:.8rem}.wp913-api__subpanel{margin-top:12px;padding-top:10px;border-top:1px solid #d8d4c8}.wp913-api__footnote{margin:0}
</style>
