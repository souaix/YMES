<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'

interface AreaRow { areaNo: string; areaName: string; departmentNo: string | null; issueState: number; areaClass: number }
interface AreaRelation { objectNo: string; objectText: string; objectType: number; containAreaNo: string | null; objectAreaType: number | null }
interface LookupOption { value: string; label: string; shiftNo: string; shiftName: string; fromTime: string | null; toTime: string | null }
interface UserOption { userNo: string; userName: string }
interface FilterOptions { areaNo: string; departmentNo: string; shifts: LookupOption[]; users: UserOption[] }
interface StateRow { areaNo: string; departmentNo: string; shiftNo: string; userNo: string; loginComment: string | null; loginTime: string }
interface HistoryRow extends StateRow { logoutTime: string; exceptionTime: number; logoutComment: string | null }
type InfoMode = 'state' | 'history'

const props = defineProps<{ apiBaseUrl: string; enterpriseNo?: string }>()
const emit = defineEmits<{ close: [] }>()
const appBase = import.meta.env.BASE_URL.replace(/\/+$/, '')
const areas = ref<AreaRow[]>([])
const baseAreaNo = ref('')
const relations = ref<AreaRelation[]>([])
const selectedArea = ref<AreaRelation | null>(null)
const areaSearch = ref('')
const loadingAreas = ref(false)
const loadingLayout = ref(false)
const areaError = ref('')
const zoom = ref(100)
const infoMode = ref<InfoMode | null>(null)
const filterOptions = ref<FilterOptions | null>(null)
const filterBusy = ref(false)
const infoBusy = ref(false)
const infoError = ref('')
const infoRows = ref<Array<StateRow | HistoryRow>>([])
const page = ref(1)
const pageSize = 100
const hasMore = ref(false)
const dateTab = ref<'filter' | 'dateFilter'>('filter')
const filter = ref({
  shiftEnabled: false, shiftNo: '', userEnabled: false, userNo: '',
  startEnabled: false, startDate: '', endEnabled: false, endDate: '',
  loginStartEnabled: false, loginStartDate: '', loginEndEnabled: false, loginEndDate: '',
  logoutStartEnabled: false, logoutStartDate: '', logoutEndEnabled: false, logoutEndDate: '',
  exceptionEnabled: false, exceptionTime: 0,
})

const visibleRelations = computed(() => relations.value.filter(row => !areaSearch.value.trim() ||
  row.objectNo.toLocaleLowerCase().includes(areaSearch.value.trim().toLocaleLowerCase()) ||
  row.objectText.toLocaleLowerCase().includes(areaSearch.value.trim().toLocaleLowerCase()) ||
  (row.containAreaNo ?? '').toLocaleLowerCase().includes(areaSearch.value.trim().toLocaleLowerCase())))
const infoColumns = computed(() => infoMode.value === 'history'
  ? ['AreaNo', 'DepartmentNo', 'ShiftNo', 'UserNo', 'LoginTime', 'LogoutTime', 'ExceptionTime', 'LoginComment', 'LogoutComment']
  : ['AreaNo', 'DepartmentNo', 'ShiftNo', 'UserNo', 'LoginComment', 'LoginTime'])
const selectedAreaRows = computed(() => relations.value.filter(row => row.objectType === 0))
const userOptions = computed(() => filterOptions.value?.users ?? [])
const shiftOptions = computed(() => filterOptions.value?.shifts ?? [])
const selectedBase = computed(() => areas.value.find(row => row.areaNo === baseAreaNo.value) ?? null)
const workAreaActionsVisible = computed(() => (props.enterpriseNo ?? '').trim().toUpperCase() === 'IMESTECH')

function apiUrl(path: string): string {
  const base = props.apiBaseUrl.trim()
  if (!base) throw new Error('目前環境尚未設定 API 位址。')
  return new URL(path.replace(/^\/+/, ''), new URL(base.replace(/\/+$/, '') + '/', window.location.origin)).toString()
}
async function getJson<T>(path: string): Promise<{ data: T; headers: Headers }> {
  const response = await fetch(apiUrl(path), { method: 'GET', credentials: 'include', cache: 'no-store', headers: { 'Cache-Control': 'no-store' } })
  if (response.status === 401) {
    window.location.assign(appBase + '/')
    throw new Error('登入狀態已逾期，請重新登入。')
  }
  if (!response.ok) {
    const problem = await response.json().catch(() => null) as { title?: string; detail?: string; message?: string } | null
    throw new Error(problem?.detail || problem?.message || problem?.title || `API 回應錯誤 (${response.status})。`)
  }
  return { data: await response.json() as T, headers: response.headers }
}
function encode(value: string): string { return encodeURIComponent(value) }
function localDateTimeOffset(value: string): string { return value ? `${value.length === 16 ? value + ':00' : value}+08:00` : '' }
function addOneSecond(value: string): string {
  if (!value) return ''
  const [datePart, timePart = '00:00:00'] = value.split('T')
  const [year, month, day] = datePart.split('-').map(Number)
  const [hour = 0, minute = 0, second = 0] = timePart.split(':').map(Number)
  const next = new Date(Date.UTC(year, month - 1, day, hour, minute, second + 1))
  return next.toISOString().slice(0, 19).replace('Z', '')
}
function dateIsValid(start: string, end: string, allowEqual = false): boolean {
  return !start || !end || (allowEqual ? start <= end : start < end)
}
function formatDate(value: string | null | undefined): string {
  if (!value) return ''
  const timestamp = /(?:Z|[+-]\d{2}:?\d{2})$/i.test(value) ? value : `${value}+08:00`
  const date = new Date(timestamp)
  return Number.isNaN(date.valueOf()) ? value : new Intl.DateTimeFormat('zh-TW', { dateStyle: 'short', timeStyle: 'medium', hour12: false, timeZone: 'Asia/Taipei' }).format(date)
}
function objectTypeLabel(value: number): string {
  return ({ 0: '區域', 1: '庫房', 2: '設備', 3: '設備類別', 4: '設備群組' } as Record<number, string>)[value] ?? `類別 ${value}`
}
function cellValue(row: StateRow | HistoryRow, column: string): string {
  const key = column.charAt(0).toLowerCase() + column.slice(1)
  const value = (row as unknown as Record<string, unknown>)[key]
  if (value === null || value === undefined) return ''
  return ['LoginTime', 'LogoutTime'].includes(column) ? formatDate(String(value)) : String(value)
}

async function loadBaseAreas(): Promise<void> {
  loadingAreas.value = true
  areaError.value = ''
  try {
    const result = await getJson<AreaRow[]>('api/smd/areas?issueState=2&areaClass=1')
    areas.value = result.data
    if (!areas.value.some(row => row.areaNo === baseAreaNo.value)) {
      baseAreaNo.value = ''
      relations.value = []
      selectedArea.value = null
    } else if (baseAreaNo.value) await chooseBaseArea()
  } catch (error) { areaError.value = error instanceof Error ? error.message : 'Base Area 載入失敗。' }
  finally { loadingAreas.value = false }
}
onMounted(() => { void loadBaseAreas() })
async function chooseBaseArea(): Promise<void> {
  relations.value = []
  selectedArea.value = null
  areaError.value = ''
  if (!baseAreaNo.value) return
  loadingLayout.value = true
  try {
    const result = await getJson<{ relations: AreaRelation[] }>(`api/smd/areas/${encode(baseAreaNo.value)}/layout`)
    relations.value = result.data.relations
  } catch (error) { areaError.value = error instanceof Error ? error.message : '區域配置載入失敗。' }
  finally { loadingLayout.value = false }
}
function resetFilters(): void {
  filter.value = {
    shiftEnabled: false, shiftNo: '', userEnabled: false, userNo: '',
    startEnabled: false, startDate: '', endEnabled: false, endDate: '',
    loginStartEnabled: false, loginStartDate: '', loginEndEnabled: false, loginEndDate: '',
    logoutStartEnabled: false, logoutStartDate: '', logoutEndEnabled: false, logoutEndDate: '',
    exceptionEnabled: false, exceptionTime: 0,
  }
}
async function openInfo(mode: InfoMode, row: AreaRelation): Promise<void> {
  selectedArea.value = row
  infoMode.value = mode
  infoRows.value = []
  infoError.value = ''
  page.value = 1
  hasMore.value = false
  dateTab.value = 'filter'
  resetFilters()
  filterOptions.value = null
  filterBusy.value = true
  try {
    // Omitting DepartmentNo lets the server resolve and validate it from this fixed area route.
    const result = await getJson<FilterOptions>(`api/wip/areas/${encode(row.objectNo)}/operators/filter-options`)
    filterOptions.value = result.data
  } catch (error) { infoError.value = error instanceof Error ? error.message : '篩選資料載入失敗。' }
  finally { filterBusy.value = false }
}
async function retryFilterOptions(): Promise<void> {
  if (!selectedArea.value) return
  filterBusy.value = true
  infoError.value = ''
  try {
    filterOptions.value = (await getJson<FilterOptions>(`api/wip/areas/${encode(selectedArea.value.objectNo)}/operators/filter-options`)).data
  } catch (error) { infoError.value = error instanceof Error ? error.message : '篩選資料載入失敗。' }
  finally { filterBusy.value = false }
}
function buildQuery(targetPage: number): URLSearchParams {
  const current = filter.value
  const query = new URLSearchParams({ departmentNo: filterOptions.value?.departmentNo ?? '', page: String(targetPage), pageSize: String(pageSize) })
  if (current.shiftEnabled && current.shiftNo) query.set('shiftNo', current.shiftNo)
  if (current.userEnabled && current.userNo) query.set('userNo', current.userNo)
  if (infoMode.value === 'state') {
    if (current.startEnabled && current.startDate) query.set('startDate', localDateTimeOffset(current.startDate))
    if (current.endEnabled && current.endDate) query.set('endDate', localDateTimeOffset(current.endDate))
  } else {
    if (current.loginStartEnabled && current.loginStartDate) query.set('loginStartDate', localDateTimeOffset(current.loginStartDate))
    if (current.loginEndEnabled && current.loginEndDate) query.set('loginEndDate', localDateTimeOffset(addOneSecond(current.loginEndDate)))
    if (current.logoutStartEnabled && current.logoutStartDate) query.set('logoutStartDate', localDateTimeOffset(current.logoutStartDate))
    if (current.logoutEndEnabled && current.logoutEndDate) query.set('logoutEndDate', localDateTimeOffset(addOneSecond(current.logoutEndDate)))
    if (current.exceptionEnabled) query.set('exceptionTime', String(current.exceptionTime))
  }
  return query
}
function validateFilters(): string {
  const current = filter.value
  if (!dateIsValid(current.startEnabled ? current.startDate : '', current.endEnabled ? current.endDate : '')) return 'StartDateTime 必須早於 EndDateTime。'
  if (!dateIsValid(current.loginStartEnabled ? current.loginStartDate : '', current.loginEndEnabled ? current.loginEndDate : '', true)) return 'LoginStartDate 不可晚於 LoginEndDate。'
  if (!dateIsValid(current.logoutStartEnabled ? current.logoutStartDate : '', current.logoutEndEnabled ? current.logoutEndDate : '', true)) return 'LogoutStartDate 不可晚於 LogoutEndDate。'
  if (current.exceptionEnabled && (!Number.isFinite(current.exceptionTime) || current.exceptionTime < 0 || current.exceptionTime > 9999)) return 'ExceptionTime 必須介於 0 到 9999。'
  return ''
}
async function queryInfo(targetPage = 1): Promise<void> {
  if (!selectedArea.value || !filterOptions.value || !infoMode.value) return
  const validation = validateFilters()
  if (validation) { infoError.value = validation; return }
  infoBusy.value = true
  infoError.value = ''
  try {
    const endpoint = infoMode.value === 'state' ? 'current' : 'history'
    const result = await getJson<Array<StateRow | HistoryRow>>(
      `api/wip/areas/${encode(selectedArea.value.objectNo)}/operators/${endpoint}?${buildQuery(targetPage).toString()}`,
    )
    infoRows.value = result.data
    page.value = Number(result.headers.get('X-Page') ?? targetPage)
    hasMore.value = (result.headers.get('X-Has-More') ?? 'false').toLowerCase() === 'true'
  } catch (error) { infoRows.value = []; hasMore.value = false; infoError.value = error instanceof Error ? error.message : '作業人員資料查詢失敗。' }
  finally { infoBusy.value = false }
}
function applyFilters(): void { void queryInfo(1) }
function closeInfo(): void { infoMode.value = null; selectedArea.value = null; filterOptions.value = null; infoRows.value = []; infoError.value = '' }
</script>

<template>
  <section class="wp307-readonly">
    <header class="wp307-title"><h1>設備狀態監控_區域</h1><span class="wp307-badge">Production 唯讀</span></header>
    <div class="wp307-toolbar">
      <label>Base Area
        <select v-model="baseAreaNo" :disabled="loadingAreas || loadingLayout" @change="chooseBaseArea">
          <option value="">請選擇已核准 Base Area</option>
          <option v-for="row in areas" :key="row.areaNo" :value="row.areaNo">{{ row.areaNo }}　{{ row.areaName }}</option>
        </select>
      </label>
      <label>搜尋區域 <input v-model="areaSearch" type="search" placeholder="區域編號或名稱"></label>
      <label>顯示比例
        <select v-model.number="zoom"><option :value="100">100%</option><option :value="150">150%</option><option :value="75">75%</option><option :value="50">50%</option></select>
      </label>
      <button type="button" class="wp307-button" :disabled="loadingAreas" @click="loadBaseAreas">重新載入</button>
    </div>
    <p v-if="areaError" class="wp307-error">{{ areaError }}</p>
    <div v-if="loadingAreas || loadingLayout" class="wp307-empty">載入中…</div>
    <div v-else-if="!baseAreaNo" class="wp307-empty">請先載入並選擇 Base Area。</div>
    <div v-else class="wp307-layout" :style="{ '--wp307-zoom': String(zoom / 100) }">
      <div class="wp307-layout-heading"><strong>{{ selectedBase?.areaNo }}　{{ selectedBase?.areaName }}</strong><span>區域節點 {{ selectedAreaRows.length }} 個</span></div>
      <table class="wp307-table"><thead><tr><th>類別</th><th>ObjectNo</th><th>名稱</th><th>包含於</th><th>WP307</th></tr></thead>
        <tbody>
          <tr v-for="row in visibleRelations" :key="row.objectType + ':' + row.objectNo" :class="{ 'wp307-area-row': row.objectType === 0, selected: selectedArea?.objectNo === row.objectNo }" @click="row.objectType === 0 && (selectedArea = row)">
            <td>{{ objectTypeLabel(row.objectType) }}</td><td>{{ row.objectNo }}</td><td>{{ row.objectText }}</td><td>{{ row.containAreaNo || baseAreaNo }}</td>
            <td class="wp307-actions"><template v-if="row.objectType === 0 && workAreaActionsVisible"><button type="button" class="wp307-button" @click.stop="openInfo('state', row)">State</button><button type="button" class="wp307-button" @click.stop="openInfo('history', row)">History</button><button type="button" class="wp307-button" disabled title="正式 Login/Logout 寫入流程尚未開放">Login/Logout</button></template><span v-else>—</span></td>
          </tr>
          <tr v-if="!relations.length"><td colspan="5" class="wp307-empty-cell">目前沒有配置節點</td></tr>
        </tbody>
      </table>
      <p class="wp307-note">正式版 API 目前只回傳區域關聯與包含關係，未提供 AddFlow 節點座標／顏色，因此此頁以唯讀清單呈現，不自行推算地圖位置。</p>
    </div>
    <footer class="wp307-footer"><span>{{ selectedBase ? selectedBase.areaNo + '　' + selectedBase.areaName : '未選擇區域' }}</span><span>節點數：{{ relations.length }}</span><span>縮放 {{ zoom }}%</span><button type="button" class="wp307-button" @click="emit('close')">關閉</button></footer>

    <div v-if="infoMode && selectedArea" class="wp307-backdrop" @click.self="closeInfo">
      <section class="wp307-dialog" :class="{ busy: infoBusy || filterBusy }">
        <header class="wp307-dialog-title"><h2>{{ infoMode === 'state' ? '目前作業人員' : '作業歷史紀錄' }}｜{{ selectedArea.objectText }}</h2><button type="button" aria-label="關閉" @click="closeInfo">×</button></header>
        <div class="wp307-filters">
          <div class="wp307-identity"><label>AreaNo<input :value="selectedArea.objectNo" readonly></label><label>DepartmentNo<input :value="filterOptions?.departmentNo ?? ''" readonly></label></div>
          <template v-if="infoMode === 'history'">
            <nav class="wp307-tabs"><button type="button" :class="{ active: dateTab === 'filter' }" @click="dateTab = 'filter'">Filter</button><button type="button" :class="{ active: dateTab === 'dateFilter' }" @click="dateTab = 'dateFilter'">DateFilter</button></nav>
            <div v-if="dateTab === 'filter'" class="wp307-filter-grid">
              <label class="wp307-check"><input v-model="filter.shiftEnabled" type="checkbox">ShiftNo</label><select v-model="filter.shiftNo" :disabled="!filter.shiftEnabled"><option value="">全部班別</option><option v-for="item in shiftOptions" :key="item.shiftNo" :value="item.shiftNo">{{ item.label }}</option></select>
              <label class="wp307-check"><input v-model="filter.userEnabled" type="checkbox">UserNo</label><select v-model="filter.userNo" :disabled="!filter.userEnabled"><option value="">全部使用者</option><option v-for="item in userOptions" :key="item.userNo" :value="item.userNo">{{ item.userNo }}　{{ item.userName }}</option></select>
              <label class="wp307-check"><input v-model="filter.exceptionEnabled" type="checkbox">ExceptionTime</label><input v-model.number="filter.exceptionTime" type="number" min="0" max="9999" :disabled="!filter.exceptionEnabled">
            </div>
            <div v-else class="wp307-date-grid">
              <label><input v-model="filter.loginStartEnabled" type="checkbox">LoginStartDate</label><input v-model="filter.loginStartDate" type="datetime-local" step="1" :disabled="!filter.loginStartEnabled"><label><input v-model="filter.loginEndEnabled" type="checkbox">LoginEndDate</label><input v-model="filter.loginEndDate" type="datetime-local" step="1" :disabled="!filter.loginEndEnabled">
              <label><input v-model="filter.logoutStartEnabled" type="checkbox">LogoutStartDate</label><input v-model="filter.logoutStartDate" type="datetime-local" step="1" :disabled="!filter.logoutStartEnabled"><label><input v-model="filter.logoutEndEnabled" type="checkbox">LogoutEndDate</label><input v-model="filter.logoutEndDate" type="datetime-local" step="1" :disabled="!filter.logoutEndEnabled">
            </div>
          </template>
          <div v-else class="wp307-filter-grid">
            <label class="wp307-check"><input v-model="filter.shiftEnabled" type="checkbox">ShiftNo</label><select v-model="filter.shiftNo" :disabled="!filter.shiftEnabled"><option value="">全部班別</option><option v-for="item in shiftOptions" :key="item.shiftNo" :value="item.shiftNo">{{ item.label }}</option></select>
            <label class="wp307-check"><input v-model="filter.userEnabled" type="checkbox">UserNo</label><select v-model="filter.userNo" :disabled="!filter.userEnabled"><option value="">全部使用者</option><option v-for="item in userOptions" :key="item.userNo" :value="item.userNo">{{ item.userNo }}　{{ item.userName }}</option></select>
            <label><input v-model="filter.startEnabled" type="checkbox">StartDateTime</label><input v-model="filter.startDate" type="datetime-local" step="1" :disabled="!filter.startEnabled"><label><input v-model="filter.endEnabled" type="checkbox">EndDateTime</label><input v-model="filter.endDate" type="datetime-local" step="1" :disabled="!filter.endEnabled">
          </div>
          <p v-if="infoError" class="wp307-error">{{ infoError }}<button v-if="!filterOptions" type="button" class="wp307-button" :disabled="filterBusy" @click="retryFilterOptions">重試篩選資料</button></p>
          <p v-if="filterOptions && !infoRows.length && !infoBusy && !infoError" class="wp307-hint">請設定條件並按「查詢」載入資料。</p>
          <div class="wp307-query"><button type="button" class="wp307-button primary" :disabled="infoBusy || filterBusy || !filterOptions" @click="applyFilters">查詢</button></div>
        </div>
        <div class="wp307-results"><table class="wp307-table"><thead><tr><th v-for="column in infoColumns" :key="column">{{ column }}</th></tr></thead><tbody>
          <tr v-for="(row, index) in infoRows" :key="index"><td v-for="column in infoColumns" :key="column">{{ cellValue(row, column) }}</td></tr>
          <tr v-if="!infoBusy && !infoRows.length"><td :colspan="infoColumns.length" class="wp307-empty-cell">目前沒有資料</td></tr>
          <tr v-if="infoBusy"><td :colspan="infoColumns.length" class="wp307-empty-cell">查詢中…</td></tr>
        </tbody></table></div>
        <footer class="wp307-dialog-footer"><span>第 {{ page }} 頁，每頁 {{ pageSize }} 筆</span><div><button type="button" class="wp307-button" :disabled="infoBusy || page <= 1" @click="queryInfo(page - 1)">上一頁</button><button type="button" class="wp307-button" :disabled="infoBusy || !hasMore" @click="queryInfo(page + 1)">下一頁</button><button type="button" class="wp307-button" @click="closeInfo">Close</button></div></footer>
      </section>
    </div>
  </section>
</template>

<style scoped>
.wp307-readonly{height:100%;min-height:480px;display:flex;flex-direction:column;gap:10px;padding:14px 18px;box-sizing:border-box;color:#262626;background:#f4f3ef;font:13px Arial,sans-serif}.wp307-title,.wp307-toolbar,.wp307-footer,.wp307-layout-heading,.wp307-dialog-title,.wp307-dialog-footer{display:flex;align-items:center;gap:10px}.wp307-title h1{font-size:20px;margin:0}.wp307-title{justify-content:space-between}.wp307-badge{padding:4px 9px;border:1px solid #7895b2;border-radius:3px;background:#e7f0f7;color:#315b7c}.wp307-toolbar{flex-wrap:wrap;padding:8px;background:#e8e6df;border:1px solid #c7c5bf}.wp307-toolbar label{display:flex;align-items:center;gap:6px}.wp307-toolbar select,.wp307-toolbar input{height:28px;padding:3px 7px;border:1px solid #aaa;background:white;min-width:150px}.wp307-toolbar input[type=search]{min-width:170px}.wp307-check{display:flex;align-items:center;gap:4px;white-space:nowrap}.wp307-button{border:1px solid #999;background:#f8f7f2;color:#222;padding:5px 10px;cursor:pointer;white-space:nowrap}.wp307-button:hover:not(:disabled){background:#e6d6a8}.wp307-button:disabled{color:#888;cursor:not-allowed}.wp307-button.primary{background:#e8c86e;border-color:#b59a4f;font-weight:600}.wp307-error{margin:0;padding:8px 10px;color:#9a1b1b;background:#fff0ee;border:1px solid #d8a19c}.wp307-empty{flex:1;display:grid;place-items:center;min-height:160px;border:1px solid #c8c6c0;background:#fff;color:#666}.wp307-layout{flex:1;min-height:200px;overflow:auto;border:1px solid #bcbab5;background:#fff;padding:8px;zoom:var(--wp307-zoom)}.wp307-grid{background-image:linear-gradient(#ecebe7 1px,transparent 1px),linear-gradient(90deg,#ecebe7 1px,transparent 1px);background-size:20px 20px}.wp307-layout-heading{justify-content:space-between;padding:5px 2px 9px}.wp307-layout-heading span{color:#666}.wp307-table{width:100%;border-collapse:collapse;background:#fff}.wp307-table th,.wp307-table td{border:1px solid #c9c8c3;padding:6px 8px;text-align:left;vertical-align:middle}.wp307-table th{position:sticky;top:0;background:#e8e6df;z-index:1;font-weight:600}.wp307-area-row{cursor:pointer}.wp307-area-row:hover,.wp307-area-row.selected{background:#fff2c7}.wp307-actions{display:flex;gap:5px;white-space:nowrap}.wp307-empty-cell{text-align:center!important;padding:24px!important;color:#777}.wp307-note{margin:8px 2px 2px;color:#666;font-size:12px}.wp307-footer{justify-content:flex-end;margin-top:auto;padding:5px 2px;color:#555}.wp307-footer span:first-child{margin-right:auto}.wp307-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:16px;background:#0006}.wp307-dialog{width:min(1000px,98vw);height:min(700px,94vh);display:flex;flex-direction:column;overflow:hidden;padding:0 10px 8px;box-sizing:border-box;background:#f8f7f3;border:1px solid #74716a;box-shadow:0 6px 24px #0005}.wp307-dialog-title{justify-content:space-between;margin:0 -10px 8px;padding:8px 10px;background:#e7e5df;border-bottom:1px solid #bbb}.wp307-dialog-title h2{margin:0;font-size:16px}.wp307-dialog-title button{border:0;background:transparent;font-size:22px;cursor:pointer}.wp307-filters{display:flex;flex-direction:column;gap:7px;flex:none}.wp307-identity,.wp307-filter-grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:6px;align-items:center}.wp307-identity label{display:flex;align-items:center;gap:6px}.wp307-identity input,.wp307-filter-grid input:not([type=checkbox]),.wp307-filter-grid select,.wp307-date-grid input:not([type=checkbox]){min-width:0;width:100%;height:27px;box-sizing:border-box;padding:3px 5px;border:1px solid #aaa;background:#fff}.wp307-identity input{background:#eee}.wp307-filter-grid label:not(.wp307-check){white-space:nowrap}.wp307-filter-grid input[type=checkbox],.wp307-date-grid input[type=checkbox]{accent-color:#dfa938}.wp307-tabs{display:flex;gap:3px;border-bottom:1px solid #aaa}.wp307-tabs button{padding:5px 12px;border:1px solid #aaa;border-bottom:0;background:#efeee9;cursor:pointer}.wp307-tabs button.active{background:#fff;font-weight:600}.wp307-date-grid{display:grid;grid-template-columns:135px minmax(0,1fr) 135px minmax(0,1fr);gap:5px;align-items:center}.wp307-date-grid label{white-space:nowrap}.wp307-query{display:flex;justify-content:flex-end}.wp307-results{flex:1;min-height:100px;overflow:auto;margin-top:8px;border:1px solid #c9c8c3;background:white}.wp307-results .wp307-table th{top:0}.wp307-dialog-footer{justify-content:space-between;flex:none;padding-top:8px;color:#555}.wp307-dialog-footer div{display:flex;gap:5px}@media(max-width:760px){.wp307-identity,.wp307-filter-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.wp307-date-grid{grid-template-columns:120px minmax(0,1fr)}.wp307-actions{flex-wrap:wrap}.wp307-footer{flex-wrap:wrap}.wp307-results{min-width:0}}
</style>
