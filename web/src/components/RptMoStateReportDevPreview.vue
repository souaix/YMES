<script setup lang="ts">
import { computed, reactive, ref } from 'vue'

type FilterKey = 'roNo' | 'moNo' | 'productNo' | 'customerNo'
type PickerKey = 'roNo' | 'moNo' | 'productNo' | 'customerNo'

interface MoRow {
  MONo: string
  MOQty: number
  CompleteQty: number
  CreateDate: string
  PlanFinishDate: string
  RONo: string
  ItemNo: number
  ProductNo: string
  ProductName: string
  ProductVersion: string
  CustomerNo: string
  MOState: number
}

interface LotRow {
  MONo: string
  OPNO: string
  OPName: string
  LOTNO: string
  CURQTY: number
  QueueTime: number
  STATUS: number
}

interface PickerOption { value: string; detail: string; version?: string; name?: string }

const emit = defineEmits<{ close: [] }>()

const rows: MoRow[] = [
  { MONo: 'MO-2611042', MOQty: 1200, CompleteQty: 840, CreateDate: '2026-10-08 09:18:00', PlanFinishDate: '2026-12-12 17:00:00', RONo: 'RO-2610081', ItemNo: 10, ProductNo: 'PRD-AX410', ProductName: 'Power Control Module', ProductVersion: 'C02', CustomerNo: 'CUST-1008', MOState: 3 },
  { MONo: 'MO-2611088', MOQty: 640, CompleteQty: 512, CreateDate: '2026-10-13 13:42:00', PlanFinishDate: '2026-12-20 17:00:00', RONo: 'RO-2610117', ItemNo: 20, ProductNo: 'PRD-BX220', ProductName: 'Optical Sensor Board', ProductVersion: 'B01', CustomerNo: 'CUST-2031', MOState: 3 },
  { MONo: 'MO-2611150', MOQty: 800, CompleteQty: 200, CreateDate: '2026-10-22 08:05:00', PlanFinishDate: '2027-01-10 17:00:00', RONo: 'RO-2610204', ItemNo: 10, ProductNo: 'PRD-AX410', ProductName: 'Power Control Module', ProductVersion: 'C02', CustomerNo: 'CUST-1008', MOState: 3 },
  { MONo: 'MO-2611197', MOQty: 500, CompleteQty: 160, CreateDate: '2026-11-02 10:30:00', PlanFinishDate: '2026-11-24 17:00:00', RONo: 'RO-2610241', ItemNo: 30, ProductNo: 'PRD-CX105', ProductName: 'Interface Substrate', ProductVersion: 'A03', CustomerNo: 'CUST-0310', MOState: 3 },
  { MONo: 'MO-2611221', MOQty: 320, CompleteQty: 320, CreateDate: '2026-11-06 15:12:00', PlanFinishDate: '2026-12-01 17:00:00', RONo: 'RO-2610260', ItemNo: 10, ProductNo: 'PRD-DX008', ProductName: 'Control Relay', ProductVersion: 'A01', CustomerNo: 'CUST-2031', MOState: 99 },
]

const lotRows: LotRow[] = [
  { MONo: 'MO-2611042', OPNO: 'OP-120', OPName: 'SMT 印刷', LOTNO: 'LOT-2611042-01', CURQTY: 240, QueueTime: 36.5, STATUS: 3 },
  { MONo: 'MO-2611042', OPNO: 'OP-135', OPName: 'SMT 貼片', LOTNO: 'LOT-2611042-02', CURQTY: 360, QueueTime: 118, STATUS: 5 },
  { MONo: 'MO-2611042', OPNO: 'OP-210', OPName: '回焊檢查', LOTNO: 'LOT-2611042-03', CURQTY: 120, QueueTime: 12, STATUS: 2 },
  { MONo: 'MO-2611088', OPNO: 'OP-135', OPName: 'SMT 貼片', LOTNO: 'LOT-2611088-01', CURQTY: 128, QueueTime: 72, STATUS: 5 },
  { MONo: 'MO-2611088', OPNO: 'OP-330', OPName: '功能測試', LOTNO: 'LOT-2611088-02', CURQTY: 96, QueueTime: 8.25, STATUS: 1 },
  { MONo: 'MO-2611150', OPNO: 'OP-120', OPName: 'SMT 印刷', LOTNO: 'LOT-2611150-01', CURQTY: 300, QueueTime: 51, STATUS: 3 },
  { MONo: 'MO-2611197', OPNO: 'OP-510', OPName: '組裝', LOTNO: 'LOT-2611197-01', CURQTY: 340, QueueTime: 245, STATUS: 4 },
  { MONo: 'MO-2611197', OPNO: 'OP-990', OPName: '完工入庫', LOTNO: 'LOT-2611197-02', CURQTY: 160, QueueTime: 0, STATUS: 11 },
  { MONo: 'MO-2611221', OPNO: 'OP-990', OPName: '完工入庫', LOTNO: 'LOT-2611221-01', CURQTY: 320, QueueTime: 0, STATUS: 99 },
]

function shiftMonth(monthOffset: number): Date {
  const now = new Date()
  const day = now.getDate()
  const shifted = new Date(now.getFullYear(), now.getMonth() + monthOffset, 1)
  const lastDay = new Date(shifted.getFullYear(), shifted.getMonth() + 1, 0).getDate()
  shifted.setDate(Math.min(day, lastDay))
  return shifted
}
function dateInput(value: Date): string {
  return `${value.getFullYear()}-${String(value.getMonth() + 1).padStart(2, '0')}-${String(value.getDate()).padStart(2, '0')}`
}
function defaultDates(): { from: string; to: string } { return { from: dateInput(shiftMonth(-3)), to: dateInput(shiftMonth(3)) } }

const defaults = defaultDates()
const dateRange = reactive({ ...defaults })
const filters = reactive<Record<FilterKey, string>>({ roNo: '', moNo: '', productNo: '', customerNo: '' })
const productExtra = reactive({ version: '', name: '' })
const enabled = reactive<Record<FilterKey, boolean>>({ roNo: false, moNo: false, productNo: false, customerNo: false })
const resultRows = ref<MoRow[]>([])
const selectedMo = ref('')
const hasQueried = ref(false)
const notice = ref('請設定條件後按「查詢」；預設預定完工日期為今天前後三個月。')
const error = ref('')
const pickerKey = ref<PickerKey | null>(null)
const pickerSearch = ref('')

const filterLabels: Record<FilterKey, string> = { roNo: '訂單編號', moNo: '工單編號', productNo: '產品編號', customerNo: '客戶編號' }
const filterKeys: FilterKey[] = ['roNo', 'moNo', 'productNo', 'customerNo']
const pickerTitle = computed(() => pickerKey.value ? `選擇${filterLabels[pickerKey.value]}` : '')
const pickerOptions = computed<PickerOption[]>(() => {
  switch (pickerKey.value) {
    case 'roNo': return [...new Set(rows.map((row) => row.RONo))].map((value) => ({ value, detail: 'DEV 訂單假資料' }))
    case 'moNo': return rows.map((row) => ({ value: row.MONo, detail: `${row.ProductNo} · ${row.ProductName}` }))
    case 'productNo': return [...new Map(rows.map((row) => [row.ProductNo + row.ProductVersion, row])).values()].map((row) => ({ value: row.ProductNo, detail: `${row.ProductVersion} · ${row.ProductName}`, version: row.ProductVersion, name: row.ProductName }))
    case 'customerNo': return [...new Set(rows.map((row) => row.CustomerNo))].map((value) => ({ value, detail: 'DEV 客戶假資料' }))
    default: return []
  }
})
const visiblePickerOptions = computed(() => {
  const query = pickerSearch.value.trim().toUpperCase()
  return pickerOptions.value.filter((option) => `${option.value} ${option.detail}`.toUpperCase().includes(query))
})
const selectedOrder = computed(() => rows.find((row) => row.MONo === selectedMo.value) ?? null)
const activeDetails = computed(() => {
  if (!selectedOrder.value || selectedOrder.value.MOState === 99) return []
  return lotRows
    .filter((row) => row.MONo === selectedMo.value && row.STATUS !== 11 && row.STATUS !== 99)
    .sort((a, b) => a.LOTNO.localeCompare(b.LOTNO))
})
const completionRate = (row: MoRow): number => row.MOQty === 0 ? 0 : row.CompleteQty / row.MOQty

function normalize(value: string): string { return value.trim().toUpperCase() }
function filterMatches(row: MoRow): boolean {
  if (row.PlanFinishDate.slice(0, 10) < dateRange.from || row.PlanFinishDate.slice(0, 10) > dateRange.to) return false
  if (enabled.roNo && normalize(filters.roNo) && row.RONo !== normalize(filters.roNo)) return false
  if (enabled.moNo && normalize(filters.moNo) && row.MONo !== normalize(filters.moNo)) return false
  if (enabled.productNo && normalize(filters.productNo) && row.ProductNo !== normalize(filters.productNo)) return false
  if (enabled.customerNo && normalize(filters.customerNo) && row.CustomerNo !== normalize(filters.customerNo)) return false
  return true
}
function query(): void {
  error.value = ''
  if (!dateRange.from || !dateRange.to) { error.value = '請輸入預定完工日期起訖。'; return }
  if (dateRange.from > dateRange.to) { error.value = '預定完工日期起日不可晚於迄日。'; return }
  resultRows.value = rows.filter(filterMatches).sort((a, b) => a.MONo.localeCompare(b.MONo))
  selectedMo.value = resultRows.value[0]?.MONo ?? ''
  hasQueried.value = true
  notice.value = `查詢完成：${resultRows.value.length} 張工單。明細只顯示選取工單尚未入庫或結批的生產批。`
}
function clearFilter(key: FilterKey): void {
  filters[key] = ''
  enabled[key] = false
  if (key === 'productNo') { productExtra.version = ''; productExtra.name = '' }
}
function onFilterInput(key: FilterKey): void {
  if (filters[key].trim()) enabled[key] = true
  if (key === 'productNo' && !filters.productNo.trim()) { productExtra.version = ''; productExtra.name = '' }
}
function openPicker(key: PickerKey): void { pickerSearch.value = ''; pickerKey.value = key }
function chooseOption(option: PickerOption): void {
  if (!pickerKey.value) return
  const key = pickerKey.value
  filters[key] = option.value
  enabled[key] = true
  if (key === 'productNo') { productExtra.version = option.version ?? ''; productExtra.name = option.name ?? '' }
  pickerKey.value = null
}
function resetFilters(): void {
  Object.assign(dateRange, defaultDates())
  for (const key of Object.keys(filters) as FilterKey[]) clearFilter(key)
  resultRows.value = []
  selectedMo.value = ''
  hasQueried.value = false
  error.value = ''
  notice.value = '條件已清除；預定完工日期恢復為今天前後三個月。'
}
function formatQty(value: number): string { return new Intl.NumberFormat('zh-TW', { maximumFractionDigits: 4 }).format(value) }
function formatRate(row: MoRow): string { return `${(completionRate(row) * 100).toFixed(1)}%` }
</script>

<template>
  <main class="mo-state-page">
    <header class="page-heading">
      <div>
        <p class="eyebrow">RPT / RT301 · DEV 假資料</p>
        <h1>工單現況資訊查詢</h1>
        <p class="subtitle">依預定完工日查工單完工量，選取工單後檢視未完工生產批與目前站點。</p>
      </div>
      <button class="close-button" type="button" @click="emit('close')">返回選單</button>
    </header>

    <section class="filter-panel" aria-label="查詢條件">
      <div class="panel-title"><div><h2>查詢條件</h2><span>預定完工日期必填；其餘條件勾選後生效</span></div><button class="text-button" type="button" @click="resetFilters">清除條件</button></div>
      <div class="date-row">
        <label class="date-label" for="plan-from">預定完工日 <b>*</b></label>
        <input id="plan-from" v-model="dateRange.from" type="date" aria-label="預定完工日起日">
        <span class="range-separator">至</span>
        <input v-model="dateRange.to" type="date" aria-label="預定完工日迄日">
        <span class="default-hint">預設前後 3 個月</span>
      </div>
      <div class="filter-grid">
        <div v-for="key in filterKeys" :key="key" class="filter-control">
          <label class="check-label"><input v-model="enabled[key]" type="checkbox" @change="!enabled[key] && clearFilter(key)"><span>{{ filterLabels[key] }}</span></label>
          <div class="input-with-picker">
            <input v-model="filters[key]" type="text" :placeholder="`輸入${filterLabels[key]}`" @input="onFilterInput(key)" @keydown.enter="query">
            <button type="button" :aria-label="`選擇${filterLabels[key]}`" @click="openPicker(key)">⋯</button>
          </div>
          <div v-if="key === 'productNo'" class="product-extra"><span>{{ productExtra.version || '版本：—' }}</span><span>{{ productExtra.name || '產品名稱：—' }}</span></div>
        </div>
      </div>
      <div class="filter-footer">
        <p class="hint">產品版次會顯示選取值；原生 Form 未將 ProductVersion 傳給查詢 Service，DEV 依原查詢只套用產品編號。</p>
        <button class="query-button" type="button" @click="query">查詢</button>
      </div>
      <p v-if="error" class="message error" role="alert">{{ error }}</p>
      <p v-else class="message" role="status">{{ notice }}</p>
    </section>

    <section class="results-panel">
      <div class="panel-title"><div><h2>工單完工狀態</h2><span>{{ hasQueried ? `共 ${resultRows.length} 筆` : '尚未查詢' }}</span></div></div>
      <div class="table-wrap">
        <table class="data-table summary-table">
          <thead><tr><th>工單編號</th><th>工單數量</th><th>完工數量</th><th>完工率</th><th>建立時間</th><th>預定完工日</th><th>訂單編號</th><th>項次</th><th>產品編號</th><th>產品名稱</th><th>版本</th><th>客戶編號</th></tr></thead>
          <tbody>
            <tr v-for="row in resultRows" :key="row.MONo" :class="{ selected: selectedMo === row.MONo }" @click="selectedMo = row.MONo">
              <td class="mono">{{ row.MONo }}</td><td class="numeric">{{ formatQty(row.MOQty) }}</td><td class="numeric">{{ formatQty(row.CompleteQty) }}</td>
              <td><div class="rate-cell"><span>{{ formatRate(row) }}</span><span class="rate-track"><i :style="{ width: `${Math.min(completionRate(row) * 100, 100)}%` }"></i></span></div></td>
              <td>{{ row.CreateDate }}</td><td>{{ row.PlanFinishDate }}</td><td>{{ row.RONo }}</td><td class="numeric">{{ row.ItemNo }}</td>
              <td>{{ row.ProductNo }}</td><td>{{ row.ProductName }}</td><td>{{ row.ProductVersion }}</td><td>{{ row.CustomerNo }}</td>
            </tr>
            <tr v-if="hasQueried && resultRows.length === 0"><td colspan="12" class="empty-state">沒有符合條件的工單。</td></tr>
            <tr v-if="!hasQueried"><td colspan="12" class="empty-state">按「查詢」載入 DEV 工單假資料。</td></tr>
          </tbody>
        </table>
      </div>
    </section>

    <section class="results-panel detail-panel">
      <div class="panel-title"><div><h2>未完工生產批明細</h2><span>{{ selectedMo || '請先查詢並選取工單' }} · {{ activeDetails.length }} 筆</span></div><span v-if="selectedMo" class="selection-tag">依工單編號排序</span></div>
      <div class="table-wrap">
        <table class="data-table detail-table">
          <thead><tr><th>工單編號</th><th>生產批號</th><th>目前數量</th><th>作業站代號</th><th>作業站名稱</th><th>等待時間（分鐘）</th><th>狀態</th></tr></thead>
          <tbody>
            <tr v-for="row in activeDetails" :key="`${row.LOTNO}-${row.OPNO}-${row.STATUS}`"><td>{{ row.MONo }}</td><td class="mono">{{ row.LOTNO }}</td><td class="numeric">{{ formatQty(row.CURQTY) }}</td><td>{{ row.OPNO }}</td><td>{{ row.OPName }}</td><td class="numeric">{{ formatQty(row.QueueTime) }}</td><td><span class="status-pill">狀態 {{ row.STATUS }}</span></td></tr>
            <tr v-if="hasQueried && selectedMo && activeDetails.length === 0"><td colspan="7" class="empty-state">此工單沒有未完工生產批（狀態 11／99 會由原查詢排除）。</td></tr>
            <tr v-if="!selectedMo"><td colspan="7" class="empty-state">選取上方工單後顯示未完工批次。</td></tr>
          </tbody>
        </table>
      </div>
    </section>

    <div v-if="pickerKey" class="picker-backdrop" @click.self="pickerKey = null">
      <section class="picker-dialog" role="dialog" aria-modal="true" :aria-label="pickerTitle">
        <header><div><p class="eyebrow">DEV LOOKUP</p><h2>{{ pickerTitle }}</h2></div><button type="button" aria-label="關閉" @click="pickerKey = null">×</button></header>
        <input v-model="pickerSearch" class="picker-search" autofocus type="search" placeholder="搜尋假資料">
        <div class="picker-options">
          <button v-for="option in visiblePickerOptions" :key="`${option.value}-${option.version ?? ''}`" type="button" @click="chooseOption(option)"><strong>{{ option.value }}<small v-if="option.version"> / {{ option.version }}</small></strong><span>{{ option.detail }}</span></button>
          <p v-if="visiblePickerOptions.length === 0" class="empty-state">沒有符合的假資料。</p>
        </div>
        <footer><span>選項僅供 DEV 互動示範。</span><button type="button" @click="pickerKey = null">取消</button></footer>
      </section>
    </div>
  </main>
</template>

<style scoped>
.mo-state-page { min-height: 100%; padding: 24px 28px 36px; color: #1b2936; background: #f3f6f8; font-family: "Segoe UI", "Microsoft JhengHei", sans-serif; }
.page-heading, .panel-title, .filter-footer { display: flex; align-items: center; justify-content: space-between; gap: 18px; }
.page-heading { margin: 0 auto 20px; max-width: 1600px; }
.eyebrow { margin: 0 0 6px; color: #168276; font-size: 11px; font-weight: 800; letter-spacing: .14em; }
h1 { margin: 0; font-size: 25px; letter-spacing: -.02em; }
.subtitle { margin: 7px 0 0; color: #657583; font-size: 13px; }
.close-button, .text-button, .picker-dialog footer button { border: 1px solid #cbd5dc; border-radius: 8px; padding: 9px 13px; color: #314250; background: white; cursor: pointer; }
.filter-panel, .results-panel { max-width: 1600px; margin: 0 auto 16px; padding: 18px 20px; border: 1px solid #dce4e9; border-radius: 12px; background: white; box-shadow: 0 4px 14px #23394a0a; }
.panel-title { margin-bottom: 16px; }
.panel-title h2 { margin: 0; font-size: 16px; }
.panel-title span { display: inline-block; margin-top: 5px; color: #788895; font-size: 12px; }
.date-row { display: flex; align-items: center; gap: 10px; padding: 13px 14px; border-radius: 9px; background: #f4f8f8; }
.date-label { min-width: 116px; color: #40515e; font-size: 13px; font-weight: 700; }
.date-label b { color: #cf523e; }
input[type="date"], .input-with-picker input, .picker-search { min-width: 0; height: 37px; padding: 0 10px; border: 1px solid #ccd7dc; border-radius: 7px; color: #253543; background: white; font: inherit; }
.range-separator { color: #82909a; }
.default-hint { margin-left: 4px; color: #81909a; font-size: 12px; }
.filter-grid { display: grid; grid-template-columns: repeat(4, minmax(190px, 1fr)); gap: 14px; margin-top: 14px; }
.filter-control { min-width: 0; }
.check-label { display: flex; align-items: center; gap: 7px; margin-bottom: 6px; color: #435461; font-size: 12px; font-weight: 700; }
.check-label input { accent-color: #148678; }
.input-with-picker { display: flex; }
.input-with-picker input { width: 100%; border-radius: 7px 0 0 7px; }
.input-with-picker button { width: 42px; border: 1px solid #ccd7dc; border-left: 0; border-radius: 0 7px 7px 0; color: #42616a; background: #f7f9fa; font-weight: 700; cursor: pointer; }
.product-extra { display: flex; justify-content: space-between; gap: 8px; margin-top: 5px; color: #8b969f; font-size: 10px; }
.filter-footer { margin-top: 13px; align-items: flex-end; }
.hint { max-width: 800px; margin: 0; color: #778691; font-size: 11px; line-height: 1.5; }
.query-button { min-width: 94px; padding: 10px 17px; border: 0; border-radius: 8px; color: white; background: #087f72; font-weight: 700; cursor: pointer; }
.query-button:hover { background: #06695f; }
.message { min-height: 17px; margin: 10px 0 0; color: #55716e; font-size: 12px; }
.message.error { color: #b83c31; }
.table-wrap { overflow: auto; border: 1px solid #e0e6ea; border-radius: 8px; }
.data-table { width: 100%; border-collapse: separate; border-spacing: 0; font-size: 12px; white-space: nowrap; }
.data-table th { position: sticky; top: 0; padding: 10px 11px; color: #536675; background: #f3f6f8; text-align: left; font-size: 11px; font-weight: 700; }
.data-table td { padding: 10px 11px; border-top: 1px solid #edf0f2; color: #334451; }
.data-table tbody tr:not(.empty-state-row) { cursor: pointer; }
.summary-table tbody tr:hover td, .summary-table tbody tr.selected td { background: #edf8f6; }
.data-table .numeric { text-align: right; font-variant-numeric: tabular-nums; }
.mono { color: #176f67 !important; font-weight: 700; }
.rate-cell { display: flex; align-items: center; gap: 8px; }
.rate-track { width: 54px; height: 5px; overflow: hidden; border-radius: 5px; background: #e1e9e9; }
.rate-track i { display: block; height: 100%; border-radius: inherit; background: #24a18e; }
.empty-state { padding: 22px !important; color: #8a969f !important; text-align: center; cursor: default !important; }
.detail-panel { margin-bottom: 0; }
.selection-tag, .status-pill { padding: 4px 8px; border-radius: 20px; color: #28766b; background: #eaf6f3; font-size: 10px !important; }
.picker-backdrop { position: fixed; z-index: 30; inset: 0; display: grid; place-items: center; padding: 20px; background: #15243170; }
.picker-dialog { width: min(520px, 100%); max-height: min(680px, 90vh); display: flex; flex-direction: column; padding: 18px; border-radius: 13px; background: white; box-shadow: 0 20px 70px #14233140; }
.picker-dialog header, .picker-dialog footer { display: flex; align-items: center; justify-content: space-between; gap: 14px; }
.picker-dialog header h2 { margin: 0; font-size: 18px; }
.picker-dialog header button { width: 34px; height: 34px; border: 0; border-radius: 50%; color: #52636f; background: #eef2f4; font-size: 22px; cursor: pointer; }
.picker-search { width: 100%; margin: 16px 0 10px; }
.picker-options { overflow: auto; min-height: 120px; }
.picker-options > button { display: flex; width: 100%; align-items: center; justify-content: space-between; gap: 14px; padding: 12px 9px; border: 0; border-bottom: 1px solid #edf0f2; color: #314552; background: white; text-align: left; cursor: pointer; }
.picker-options > button:hover { background: #eff8f6; }
.picker-options strong { color: #176f67; }
.picker-options small { color: #74838d; font-weight: 500; }
.picker-options span, .picker-dialog footer span { color: #82909a; font-size: 11px; }
.picker-dialog footer { margin-top: 13px; }
@media (max-width: 960px) { .filter-grid { grid-template-columns: repeat(2, minmax(180px, 1fr)); } .page-heading { align-items: flex-start; } }
@media (max-width: 600px) { .mo-state-page { padding: 17px 12px 25px; } .page-heading, .filter-footer { align-items: stretch; flex-direction: column; } .date-row { align-items: stretch; flex-direction: column; } .date-label { min-width: auto; } .filter-grid { grid-template-columns: 1fr; } .query-button { width: 100%; } }
</style>
