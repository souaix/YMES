<script setup lang="ts">
import { computed, reactive, ref } from 'vue'

type FilterKey = 'roNo' | 'moNo' | 'productNo' | 'customerNo' | 'opNo' | 'customerLotNo' | 'moduleStageNo' | 'psNo'
type PickerKey = FilterKey
type ComponentRow = { ComponentNo: string; GoodQty: number; ScrapQty: number; UnitNo: string; Status: number; ExecuteState: number }
interface LotRow {
  RONo: string; MONo: string; ItemNo: number; MOState: number; MOQty: number; ProductNo: string; ProductVersion: string; ProductName: string
  CustomerNo: string; BaseLotNo: string; OrgLotNo: string; LotNo: string; LotSerial: number; LotState: number; CustomerLotNo: string
  InputQty: number; UnitNo: string; Priority: number; HotLot: number; PlanFinishDate: string; WIPDate: string; OPNo: string; OPName: string
  PSNo: string; ModuleStageNo: string; AreaNo: string; ProcessNo: string; CurQty: number; CurUnitNo: string; Status: number; EventTime: string
  components: ComponentRow[]
}
interface PickerOption { value: string; detail: string; version?: string; name?: string }

const emit = defineEmits<{ close: [] }>()

const lotSourceRows: LotRow[] = [
  { RONo: 'RO-2610081', MONo: 'MO-2611042', ItemNo: 10, MOState: 3, MOQty: 1200, ProductNo: 'PRD-AX410', ProductVersion: 'C02', ProductName: 'Power Control Module', CustomerNo: 'CUST-1008', BaseLotNo: 'BL-2611042-A', OrgLotNo: 'BL-2611042-A', LotNo: 'LOT-2611042-01', LotSerial: 10, LotState: 1, CustomerLotNo: 'CL-AX-778', InputQty: 1200, UnitNo: 'PCS', Priority: 2, HotLot: 1, PlanFinishDate: '2026-12-12 17:00:00', WIPDate: '2026-11-18 08:15:00', OPNo: 'OP-120', OPName: 'SMT 印刷', PSNo: 'PS-SMT-A', ModuleStageNo: 'STG-SMT', AreaNo: 'A1', ProcessNo: 'PR-SMT-01', CurQty: 240, CurUnitNo: 'PCS', Status: 3, EventTime: '2026-12-02 08:12:00', components: [{ ComponentNo: 'CP-AX410-01', GoodQty: 240, ScrapQty: 2, UnitNo: 'PCS', Status: 0, ExecuteState: 1 }, { ComponentNo: 'CP-AX410-02', GoodQty: 240, ScrapQty: 0, UnitNo: 'PCS', Status: 3, ExecuteState: 0 }] },
  { RONo: 'RO-2610081', MONo: 'MO-2611042', ItemNo: 10, MOState: 3, MOQty: 1200, ProductNo: 'PRD-AX410', ProductVersion: 'C02', ProductName: 'Power Control Module', CustomerNo: 'CUST-1008', BaseLotNo: 'BL-2611042-A', OrgLotNo: 'BL-2611042-A', LotNo: 'LOT-2611042-02', LotSerial: 20, LotState: 1, CustomerLotNo: 'CL-AX-778', InputQty: 1200, UnitNo: 'PCS', Priority: 2, HotLot: 1, PlanFinishDate: '2026-12-12 17:00:00', WIPDate: '2026-11-18 08:15:00', OPNo: 'OP-135', OPName: 'SMT 貼片', PSNo: 'PS-SMT-A', ModuleStageNo: 'STG-SMT', AreaNo: 'A1', ProcessNo: 'PR-SMT-02', CurQty: 360, CurUnitNo: 'PCS', Status: 5, EventTime: '2026-12-02 06:28:00', components: [{ ComponentNo: 'CP-AX410-03', GoodQty: 358, ScrapQty: 2, UnitNo: 'PCS', Status: 1, ExecuteState: 1 }] },
  { RONo: 'RO-2610117', MONo: 'MO-2611088', ItemNo: 20, MOState: 3, MOQty: 640, ProductNo: 'PRD-BX220', ProductVersion: 'B01', ProductName: 'Optical Sensor Board', CustomerNo: 'CUST-2031', BaseLotNo: 'BL-2611088-B', OrgLotNo: 'BL-2611088-B', LotNo: 'LOT-2611088-01', LotSerial: 10, LotState: 1, CustomerLotNo: 'CL-BX-903', InputQty: 640, UnitNo: 'PCS', Priority: 3, HotLot: 0, PlanFinishDate: '2026-12-20 17:00:00', WIPDate: '2026-11-20 09:30:00', OPNo: 'OP-210', OPName: '回焊檢查', PSNo: 'PS-ASSY-B', ModuleStageNo: 'STG-ASSY', AreaNo: 'B2', ProcessNo: 'PR-REFLOW-01', CurQty: 128, CurUnitNo: 'PCS', Status: 2, EventTime: '2026-12-02 07:45:00', components: [{ ComponentNo: 'CP-BX220-01', GoodQty: 128, ScrapQty: 0, UnitNo: 'PCS', Status: 2, ExecuteState: 0 }] },
  { RONo: 'RO-2610204', MONo: 'MO-2611150', ItemNo: 10, MOState: 3, MOQty: 800, ProductNo: 'PRD-AX410', ProductVersion: 'C02', ProductName: 'Power Control Module', CustomerNo: 'CUST-1008', BaseLotNo: 'BL-2611150-A', OrgLotNo: 'BL-2611150-A', LotNo: 'LOT-2611150-01', LotSerial: 10, LotState: 1, CustomerLotNo: 'CL-AX-781', InputQty: 800, UnitNo: 'PCS', Priority: 1, HotLot: 0, PlanFinishDate: '2027-01-10 17:00:00', WIPDate: '2026-11-24 10:05:00', OPNo: 'OP-120', OPName: 'SMT 印刷', PSNo: 'PS-SMT-A', ModuleStageNo: 'STG-SMT', AreaNo: 'A1', ProcessNo: 'PR-SMT-01', CurQty: 300, CurUnitNo: 'PCS', Status: 0, EventTime: '2026-12-02 08:01:00', components: [{ ComponentNo: 'CP-AX410-04', GoodQty: 300, ScrapQty: 0, UnitNo: 'PCS', Status: 0, ExecuteState: 0 }] },
  { RONo: 'RO-2610241', MONo: 'MO-2611197', ItemNo: 30, MOState: 3, MOQty: 500, ProductNo: 'PRD-CX105', ProductVersion: 'A03', ProductName: 'Interface Substrate', CustomerNo: 'CUST-0310', BaseLotNo: 'BL-2611197-C', OrgLotNo: 'BL-2611197-C', LotNo: 'LOT-2611197-01', LotSerial: 10, LotState: 1, CustomerLotNo: 'CL-CX-114', InputQty: 500, UnitNo: 'PCS', Priority: 2, HotLot: 0, PlanFinishDate: '2026-11-24 17:00:00', WIPDate: '2026-11-26 14:20:00', OPNo: 'OP-510', OPName: '組裝', PSNo: 'PS-ASSY-C', ModuleStageNo: 'STG-ASSY', AreaNo: 'C1', ProcessNo: 'PR-ASSY-01', CurQty: 340, CurUnitNo: 'PCS', Status: 4, EventTime: '2026-12-01 19:10:00', components: [{ ComponentNo: 'CP-CX105-01', GoodQty: 337, ScrapQty: 3, UnitNo: 'PCS', Status: 1, ExecuteState: 1 }] },
  { RONo: 'RO-2610260', MONo: 'MO-2611221', ItemNo: 10, MOState: 6, MOQty: 320, ProductNo: 'PRD-DX008', ProductVersion: 'A01', ProductName: 'Control Relay', CustomerNo: 'CUST-2031', BaseLotNo: 'BL-2611221-D', OrgLotNo: 'BL-2611221-D', LotNo: 'LOT-2611221-01', LotSerial: 10, LotState: 0, CustomerLotNo: 'CL-DX-220', InputQty: 320, UnitNo: 'PCS', Priority: 4, HotLot: 0, PlanFinishDate: '2026-12-01 17:00:00', WIPDate: '2026-11-29 11:40:00', OPNo: 'OP-330', OPName: '功能測試', PSNo: 'PS-TEST-D', ModuleStageNo: 'STG-TEST', AreaNo: 'D3', ProcessNo: 'PR-TEST-02', CurQty: 160, CurUnitNo: 'PCS', Status: 31, EventTime: '2026-12-02 08:33:00', components: [{ ComponentNo: 'CP-DX008-01', GoodQty: 158, ScrapQty: 2, UnitNo: 'PCS', Status: 3, ExecuteState: 1 }] },
  { RONo: 'RO-2610117', MONo: 'MO-2611088', ItemNo: 20, MOState: 3, MOQty: 640, ProductNo: 'PRD-BX220', ProductVersion: 'B01', ProductName: 'Optical Sensor Board', CustomerNo: 'CUST-2031', BaseLotNo: 'BL-2611088-B', OrgLotNo: 'BL-2611088-B', LotNo: 'LOT-2611088-INV', LotSerial: 30, LotState: 99, CustomerLotNo: 'CL-BX-903', InputQty: 640, UnitNo: 'PCS', Priority: 3, HotLot: 0, PlanFinishDate: '2026-12-20 17:00:00', WIPDate: '2026-11-20 09:30:00', OPNo: 'OP-990', OPName: '完工入庫', PSNo: 'PS-ASSY-B', ModuleStageNo: 'STG-ASSY', AreaNo: 'B2', ProcessNo: 'PR-FGD-01', CurQty: 128, CurUnitNo: 'PCS', Status: 11, EventTime: '2026-12-01 17:00:00', components: [] },
]

const labels: Record<FilterKey, string> = { roNo: 'RO No', moNo: 'MO No', productNo: 'Product No', customerNo: 'Customer No', opNo: 'OP No', customerLotNo: 'Customer LotNo', moduleStageNo: 'ModuleStageNo', psNo: 'PS No' }
const filterKeys: FilterKey[] = ['roNo', 'moNo', 'productNo', 'customerNo', 'opNo', 'customerLotNo', 'moduleStageNo', 'psNo']
const filters = reactive<Record<FilterKey, string>>({ roNo: '', moNo: '', productNo: '', customerNo: '', opNo: '', customerLotNo: '', moduleStageNo: '', psNo: '' })
const enabled = reactive<Record<FilterKey, boolean>>({ roNo: false, moNo: false, productNo: false, customerNo: false, opNo: false, customerLotNo: false, moduleStageNo: false, psNo: false })
const dates = reactive({ planFromOn: false, planFrom: '', planToOn: false, planTo: '', wipFromOn: false, wipFrom: '', wipToOn: false, wipTo: '' })
const productExtra = reactive({ version: '', name: '' })
const resultRows = ref<LotRow[]>([])
const selectedLotNo = ref('')
const expandedLotNos = ref<string[]>([])
const hasQueried = ref(false)
const notice = ref('所有日期條件預設未勾選；請選擇條件後按「查詢」。')
const error = ref('')
const pickerKey = ref<PickerKey | null>(null)
const pickerSearch = ref('')
const pickerSelection = ref<string[]>([])
const propertyTarget = ref<{ kind: 'lot' | 'component'; row: LotRow; component?: ComponentRow } | null>(null)
const historyTarget = ref<LotRow | null>(null)

const statusLabels: Record<number, string> = { 0: 'Queue', 1: 'Run', 2: 'Wait', 3: 'Hold', 4: 'Complete', 5: 'OS', 11: 'Inv', 12: 'Scrap Inv', 31: 'HoldBank', 99: 'TurnInv Close' }
const moStateLabels: Record<number, string> = { 0: 'Unconfirm', 1: 'Pending', 2: 'Confirm', 3: 'Release', 6: 'In EntrustInv', 99: 'Close' }
const lotStateLabels: Record<number, string> = { 0: 'Unconfirm', 1: 'Confirm', 99: 'TurnInv Close', 100: 'Split Close', 101: 'Merge Close' }
const componentStatusLabels: Record<number, string> = { 0: 'Pass', 1: 'Not Pass', 2: 'Hold', 3: 'Wait' }
const pickerTitle = computed(() => pickerKey.value ? `選擇${labels[pickerKey.value]}` : '')
const pickerOptions = computed<PickerOption[]>(() => {
  const key = pickerKey.value
  if (!key) return []
  const unique = new Map<string, PickerOption>()
  for (const row of lotSourceRows) {
    const value = key === 'roNo' ? row.RONo : key === 'moNo' ? row.MONo : key === 'productNo' ? row.ProductNo : key === 'customerNo' ? row.CustomerNo : key === 'opNo' ? row.OPNo : key === 'customerLotNo' ? row.CustomerLotNo : key === 'moduleStageNo' ? row.ModuleStageNo : row.PSNo
    const detail = key === 'productNo' ? `${row.ProductVersion} · ${row.ProductName}` : key === 'moNo' ? `${row.ProductNo} · ${row.ProductName}` : key === 'opNo' ? row.OPName : 'DEV 合成選項'
    unique.set(`${value}|${key === 'productNo' ? row.ProductVersion : ''}`, { value, detail, version: row.ProductVersion, name: row.ProductName })
  }
  return [...unique.values()]
})
const visiblePickerOptions = computed(() => {
  const query = pickerSearch.value.trim().toUpperCase()
  return pickerOptions.value.filter((option) => `${option.value} ${option.detail}`.toUpperCase().includes(query))
})
const selectedRow = computed(() => resultRows.value.find((row) => row.LotNo === selectedLotNo.value) ?? null)
const totalCurrentQty = computed(() => resultRows.value.reduce((sum, row) => sum + row.CurQty, 0))
const expandedComponents = (row: LotRow): ComponentRow[] => row.components

function normalize(value: string): string { return value.trim().toUpperCase() }
function textMatches(actual: string, raw: string): boolean {
  const value = normalize(raw)
  if (!value) return true
  if (value.includes(',')) return value.split(',').map((part) => part.trim()).filter(Boolean).includes(normalize(actual))
  return normalize(actual).startsWith(value)
}
function matchesRow(row: LotRow): boolean {
  if (enabled.roNo && !textMatches(row.RONo, filters.roNo)) return false
  if (enabled.moNo && !textMatches(row.MONo, filters.moNo)) return false
  if (enabled.productNo && (!textMatches(row.ProductNo, filters.productNo) || (productExtra.version && !textMatches(row.ProductVersion, productExtra.version)))) return false
  if (enabled.customerNo && !textMatches(row.CustomerNo, filters.customerNo)) return false
  if (enabled.opNo && !textMatches(row.OPNo, filters.opNo)) return false
  if (enabled.customerLotNo && !textMatches(row.CustomerLotNo, filters.customerLotNo)) return false
  if (enabled.moduleStageNo && !textMatches(row.ModuleStageNo, filters.moduleStageNo)) return false
  if (enabled.psNo && !textMatches(row.PSNo, filters.psNo)) return false
  if (dates.planFromOn && dates.planFrom && row.PlanFinishDate.slice(0, 10) < dates.planFrom) return false
  if (dates.planToOn && dates.planTo && row.PlanFinishDate.slice(0, 10) > dates.planTo) return false
  if (dates.wipFromOn && dates.wipFrom && row.WIPDate.slice(0, 10) < dates.wipFrom) return false
  if (dates.wipToOn && dates.wipTo && row.WIPDate.slice(0, 10) > dates.wipTo) return false
  return [0, 1, 2, 3, 4, 5, 31].includes(row.Status)
}
function query(): void {
  error.value = ''
  const ranges: [boolean, string, boolean, string, string][] = [
    [dates.planFromOn, dates.planFrom, dates.planToOn, dates.planTo, '預定完工日'],
    [dates.wipFromOn, dates.wipFrom, dates.wipToOn, dates.wipTo, 'WIP 日期'],
  ]
  for (const [fromOn, from, toOn, to, label] of ranges) {
    if ((fromOn && !from) || (toOn && !to)) { error.value = `已勾選的${label}起訖需要輸入日期。`; return }
    if (fromOn && toOn && from > to) { error.value = `${label}起日不可晚於迄日。`; return }
  }
  resultRows.value = lotSourceRows.filter(matchesRow).sort((a, b) => a.MONo.localeCompare(b.MONo) || a.BaseLotNo.localeCompare(b.BaseLotNo) || a.LotNo.localeCompare(b.LotNo))
  selectedLotNo.value = resultRows.value[0]?.LotNo ?? ''
  expandedLotNos.value = []
  hasQueried.value = true
  notice.value = `查詢完成：${resultRows.value.length} 個在製批次，共 ${formatQty(totalCurrentQty.value)} ${resultRows.value[0]?.CurUnitNo ?? ''}。狀態 11／99 等入庫或結批批次由原生 Core 排除。`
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
function openPicker(key: PickerKey): void {
  pickerSearch.value = ''
  pickerSelection.value = key === 'roNo' ? filters.roNo.split(',').map((value) => value.trim()).filter(Boolean) : filters[key] ? [filters[key]] : []
  pickerKey.value = key
}
function chooseOption(option: PickerOption): void {
  if (!pickerKey.value) return
  const key = pickerKey.value
  filters[key] = option.value
  enabled[key] = true
  if (key === 'productNo') { productExtra.version = option.version ?? ''; productExtra.name = option.name ?? '' }
  pickerKey.value = null
}
function toggleRoOption(value: string): void {
  pickerSelection.value = pickerSelection.value.includes(value) ? pickerSelection.value.filter((item) => item !== value) : [...pickerSelection.value, value]
}
function applyRoOptions(): void {
  filters.roNo = pickerSelection.value.join(', ')
  enabled.roNo = Boolean(filters.roNo)
  pickerKey.value = null
}
function onFilterBlur(key: FilterKey): void { filters[key] = normalize(filters[key]) }
function resetFilters(): void {
  for (const key of filterKeys) clearFilter(key)
  Object.assign(dates, { planFromOn: false, planFrom: '', planToOn: false, planTo: '', wipFromOn: false, wipFrom: '', wipToOn: false, wipTo: '' })
  resultRows.value = []
  selectedLotNo.value = ''
  expandedLotNos.value = []
  hasQueried.value = false
  error.value = ''
  notice.value = '條件已清除；所有日期條件恢復未勾選。'
}
function toggleExpanded(row: LotRow): void {
  expandedLotNos.value = expandedLotNos.value.includes(row.LotNo) ? expandedLotNos.value.filter((lotNo) => lotNo !== row.LotNo) : [...expandedLotNos.value, row.LotNo]
}
function openProperty(kind: 'lot' | 'component', row: LotRow, component?: ComponentRow): void { propertyTarget.value = { kind, row, component } }
function historyFor(row: LotRow): Array<{ time: string; op: string; status: number; qty: number; user: string }> {
  return [
    { time: row.EventTime, op: row.OPNo, status: row.Status, qty: row.CurQty, user: 'DEV-OP01' },
    { time: row.WIPDate, op: 'OP-100', status: 4, qty: row.InputQty, user: 'DEV-OP02' },
  ].sort((a, b) => b.time.localeCompare(a.time))
}
function formatQty(value: number): string { return new Intl.NumberFormat('zh-TW', { maximumFractionDigits: 2 }).format(value) }
</script>

<template>
  <main class="lot-state-page">
    <header class="page-heading">
      <div><p class="eyebrow">RPT / RT302 · DEV 合成資料</p><h1>生產現況查詢</h1><p class="subtitle">查詢工單、批次與目前作業站；展開批次可檢視元件狀態。</p></div>
      <button class="close-button" type="button" @click="emit('close')">返回選單</button>
    </header>

    <section class="filter-panel" aria-label="查詢條件">
      <div class="panel-title"><div><h2>查詢條件</h2><span>勾選後套用；日期起訖各自可選</span></div><button class="text-button" type="button" @click="resetFilters">清除條件</button></div>
      <div class="date-grid">
        <label class="date-control"><input v-model="dates.planFromOn" type="checkbox"><span>預定完工日起</span><input v-model="dates.planFrom" type="date" :disabled="!dates.planFromOn"></label>
        <label class="date-control"><input v-model="dates.planToOn" type="checkbox"><span>預定完工日迄</span><input v-model="dates.planTo" type="date" :disabled="!dates.planToOn"></label>
        <label class="date-control"><input v-model="dates.wipFromOn" type="checkbox"><span>WIP 日期起</span><input v-model="dates.wipFrom" type="date" :disabled="!dates.wipFromOn"></label>
        <label class="date-control"><input v-model="dates.wipToOn" type="checkbox"><span>WIP 日期迄</span><input v-model="dates.wipTo" type="date" :disabled="!dates.wipToOn"></label>
      </div>
      <div class="filter-grid">
        <div v-for="key in filterKeys" :key="key" class="filter-control">
          <label class="check-label"><input v-model="enabled[key]" type="checkbox" @change="!enabled[key] && clearFilter(key)"><span>{{ labels[key] }}</span></label>
          <div class="input-with-picker"><input v-model="filters[key]" type="text" :placeholder="`輸入${labels[key]}`" @input="onFilterInput(key)" @blur="onFilterBlur(key)" @keydown.enter="query"><button type="button" :aria-label="`選擇${labels[key]}`" @click="openPicker(key)">⋯</button></div>
          <div v-if="key === 'productNo'" class="product-extra"><span>版本：{{ productExtra.version || '—' }}</span><span>{{ productExtra.name || '產品名稱：—' }}</span></div>
        </div>
      </div>
      <p class="source-hint">原生表單另有 BaseLotNo／LotNo 條件控制，但 Designer 將其設為隱藏；此頁依原畫面不提供這兩個輸入條件。</p>
      <div class="filter-footer"><p class="hint">來源是 ON_LOTSTATE Online Report；實際欄位依 Report Basis／群組可見欄位設定，本 DEV 以常用欄位示意。查詢沒有預設日期範圍。</p><button class="query-button" type="button" @click="query">查詢</button></div>
      <p v-if="error" class="message error" role="alert">{{ error }}</p><p v-else class="message" role="status">{{ notice }}</p>
    </section>

    <section class="results-panel">
      <div class="panel-title"><div><h2>生產批現況</h2><span>{{ hasQueried ? `${resultRows.length} 個批次 · 在製數量 ${formatQty(totalCurrentQty)}` : '尚未查詢' }}</span></div><div class="row-actions"><button type="button" :disabled="!selectedRow" @click="selectedRow && openProperty('lot', selectedRow)">LotProperty</button><button type="button" :disabled="!selectedRow" @click="selectedRow && openProperty('component', selectedRow)">ComponentProperty</button></div></div>
      <div class="table-wrap">
        <table class="data-table">
          <thead><tr><th></th><th>MO No</th><th>RO No</th><th>BaseLotNo</th><th>LotNo / 歷程</th><th>產品</th><th>客戶批號</th><th>OP No / 名稱</th><th>PS / Stage</th><th>數量</th><th>Status</th><th>MO State</th><th>Lot State</th><th>Plan Finish</th><th>WIP Date</th><th>HotLot</th></tr></thead>
          <tbody>
            <template v-for="row in resultRows" :key="row.LotNo">
              <tr :class="{ selected: selectedLotNo === row.LotNo }" @click="selectedLotNo = row.LotNo">
                <td><button class="expand-button" type="button" :aria-expanded="expandedLotNos.includes(row.LotNo)" @click.stop="toggleExpanded(row)">{{ expandedLotNos.includes(row.LotNo) ? '−' : '+' }}</button></td>
                <td class="mono">{{ row.MONo }}<small>#{{ row.ItemNo }}</small></td><td>{{ row.RONo }}</td><td>{{ row.BaseLotNo }}</td><td><button class="lot-link" type="button" @click.stop="historyTarget = row">{{ row.LotNo }}</button><small>Serial {{ row.LotSerial }}</small></td>
                <td>{{ row.ProductNo }}<small>{{ row.ProductName }} · {{ row.ProductVersion }}</small></td><td>{{ row.CustomerLotNo }}</td><td>{{ row.OPNo }}<small>{{ row.OPName }}</small></td><td>{{ row.PSNo }}<small>{{ row.ModuleStageNo }}</small></td>
                <td class="numeric">{{ formatQty(row.CurQty) }} {{ row.CurUnitNo }}</td><td><span class="status-pill" :class="`status-${row.Status}`">{{ statusLabels[row.Status] ?? row.Status }}</span><small>{{ row.EventTime }}</small></td><td>{{ moStateLabels[row.MOState] ?? row.MOState }}</td><td>{{ lotStateLabels[row.LotState] ?? row.LotState }}</td><td>{{ row.PlanFinishDate }}</td><td>{{ row.WIPDate }}</td><td>{{ row.HotLot ? 'Yes' : 'No' }}</td>
              </tr>
              <tr v-if="expandedLotNos.includes(row.LotNo)" class="component-row"><td :colspan="16"><div class="component-heading"><strong>Component</strong><span>{{ row.components.length }} 項</span></div><table class="component-table"><thead><tr><th>ComponentNo</th><th>GoodQty</th><th>ScrapQty</th><th>UnitNo</th><th>Status</th><th>Execute</th><th>操作</th></tr></thead><tbody><tr v-for="component in expandedComponents(row)" :key="component.ComponentNo"><td>{{ component.ComponentNo }}</td><td class="numeric">{{ formatQty(component.GoodQty) }}</td><td class="numeric">{{ formatQty(component.ScrapQty) }}</td><td>{{ component.UnitNo }}</td><td>{{ componentStatusLabels[component.Status] ?? '' }}</td><td>{{ component.ExecuteState === 1 ? 'Yes' : component.ExecuteState === 0 ? 'No' : '' }}</td><td><button class="mini-action" type="button" @click="openProperty('component', row, component)">ComponentProperty</button></td></tr><tr v-if="row.components.length === 0"><td colspan="7" class="empty">此批次沒有 DEV 元件資料</td></tr></tbody></table></td></tr>
            </template>
            <tr v-if="hasQueried && resultRows.length === 0"><td colspan="16" class="empty">沒有符合條件的在製批次</td></tr>
            <tr v-if="!hasQueried"><td colspan="16" class="empty">輸入條件後按查詢；資料皆為合成範例。</td></tr>
          </tbody>
        </table>
      </div>
      <p class="grid-note">Core 以 MO、BaseLotNo、LotNo 升冪排序，子表依 LotNo 建立 Component relation；本 DEV 僅提供常用欄位，真實可見欄依報表設定而異。</p>
    </section>

    <div v-if="pickerKey" class="modal-backdrop" @click.self="pickerKey = null"><section class="dialog picker-dialog" role="dialog" aria-modal="true" :aria-label="pickerTitle"><header><div><p class="eyebrow">DEV Picker</p><h2>{{ pickerTitle }}</h2></div><button type="button" class="icon-button" aria-label="關閉" @click="pickerKey = null">×</button></header><input v-model="pickerSearch" class="picker-search" type="search" placeholder="搜尋假資料"><p v-if="pickerKey === 'roNo'" class="dialog-note">RO 支援多選；選取結果以逗號條件模擬原生 IN 查詢。</p><div class="option-list"><label v-for="option in visiblePickerOptions" :key="`${option.value}-${option.version ?? ''}`" class="picker-option" :class="{ 'multi-option': pickerKey === 'roNo' }"><input v-if="pickerKey === 'roNo'" type="checkbox" :checked="pickerSelection.includes(option.value)" @change="toggleRoOption(option.value)"><span class="option-value">{{ option.value }}</span><span class="option-detail">{{ option.detail }}</span><button v-if="pickerKey !== 'roNo'" type="button" @click="chooseOption(option)">選取</button></label><p v-if="visiblePickerOptions.length === 0" class="empty">沒有符合的假資料</p></div><footer v-if="pickerKey === 'roNo'"><button type="button" class="text-button" @click="pickerKey = null">取消</button><button type="button" class="query-button" @click="applyRoOptions">套用已選 {{ pickerSelection.length }} 筆</button></footer></section></div>

    <div v-if="historyTarget" class="modal-backdrop" @click.self="historyTarget = null"><section class="dialog wide-dialog" role="dialog" aria-modal="true" :aria-label="`${historyTarget.LotNo} Lot Log`"><header><div><p class="eyebrow">ON_LOTLOG · DEV 假資料</p><h2>生產批歷程</h2><span class="dialog-subtitle">{{ historyTarget.LotNo }} · MO {{ historyTarget.MONo }}</span></div><button type="button" class="icon-button" aria-label="關閉" @click="historyTarget = null">×</button></header><div class="history-filter"><label><input type="checkbox" checked disabled> LotNo</label><input :value="historyTarget.LotNo" type="text" readonly><span>來源 Form 由 LotNo 儲存格開啟時自動查詢，LotNo 欄位唯讀。</span></div><div class="table-wrap"><table class="data-table"><thead><tr><th>時間</th><th>OP No</th><th>Status</th><th>數量</th><th>操作人員</th></tr></thead><tbody><tr v-for="(item, index) in historyFor(historyTarget)" :key="`${item.time}-${index}`"><td>{{ item.time }}</td><td>{{ item.op }}</td><td>{{ statusLabels[item.status] ?? item.status }}</td><td>{{ formatQty(item.qty) }}</td><td>{{ item.user }}</td></tr></tbody></table></div><p class="grid-note">原生視窗呼叫 `wsReportEngine.Query`，ReportId=`ON_LOTLOG`；歷程列由本機合成資料產生。</p><footer><button type="button" class="query-button" @click="historyTarget = null">關閉</button></footer></section></div>

    <div v-if="propertyTarget" class="modal-backdrop" @click.self="propertyTarget = null"><section class="dialog property-dialog" role="dialog" aria-modal="true" aria-label="屬性檢視"><header><div><p class="eyebrow">RT_Property · DEV</p><h2>{{ propertyTarget.kind === 'lot' ? 'LotProperty' : 'ComponentProperty' }}</h2></div><button type="button" class="icon-button" aria-label="關閉" @click="propertyTarget = null">×</button></header><dl><dt>LotNo</dt><dd>{{ propertyTarget.row.LotNo }}</dd><dt>MONo</dt><dd>{{ propertyTarget.row.MONo }}</dd><dt>ComponentNo</dt><dd>{{ propertyTarget.component?.ComponentNo ?? '批次層級' }}</dd><dt>Product</dt><dd>{{ propertyTarget.row.ProductNo }} · {{ propertyTarget.row.ProductVersion }} · {{ propertyTarget.row.ProductName }}</dd><dt>目前 OP</dt><dd>{{ propertyTarget.row.OPNo }} · {{ propertyTarget.row.OPName }}</dd><dt>CurQty</dt><dd>{{ formatQty(propertyTarget.row.CurQty) }} {{ propertyTarget.row.CurUnitNo }}</dd></dl><p class="dialog-note">原生透過 ObjectFileHandler 開啟 RT_Property；這裡只呈現 DEV 假資料摘要。</p><footer><button type="button" class="query-button" @click="propertyTarget = null">關閉</button></footer></section></div>
  </main>
</template>

<style scoped>
.lot-state-page { max-width: 1680px; margin: 0 auto; padding: 20px 24px 32px; color: #23313d; }
.page-heading, .panel-title, .filter-footer, .row-actions, .component-heading, .dialog header, .dialog footer { display: flex; align-items: center; justify-content: space-between; gap: 14px; }
.page-heading { margin-bottom: 16px; } .eyebrow { margin: 0 0 5px; color: #087f72; font-size: 11px; font-weight: 800; letter-spacing: .12em; }
h1 { margin: 0; font-size: 24px; } h2 { margin: 0; font-size: 16px; } .subtitle { margin: 6px 0 0; color: #71808b; font-size: 12px; }
.close-button, .row-actions button, .query-button, .text-button, .icon-button, .mini-action { cursor: pointer; }
.close-button { border: 1px solid #ced8dc; border-radius: 8px; padding: 9px 13px; color: #40525f; background: white; }
.filter-panel, .results-panel { margin-bottom: 16px; padding: 16px; border: 1px solid #e0e7e9; border-radius: 12px; background: #fff; box-shadow: 0 4px 16px #273b4610; }
.panel-title { margin-bottom: 13px; } .panel-title span { display: block; margin-top: 4px; color: #788892; font-size: 11px; }
.text-button { border: 0; color: #167b72; background: transparent; font-weight: 700; }
.date-grid { display: grid; grid-template-columns: repeat(4, minmax(190px, 1fr)); gap: 9px; margin-bottom: 11px; }
.date-control { display: grid; grid-template-columns: 16px 1fr; align-items: center; gap: 5px 7px; color: #53636e; font-size: 11px; }
.date-control input[type=date] { grid-column: 2; width: 100%; min-width: 0; padding: 7px 8px; border: 1px solid #d4dde0; border-radius: 6px; } .date-control input:disabled { background: #f5f7f8; color: #a0abb1; }
.filter-grid { display: grid; grid-template-columns: repeat(4, minmax(190px, 1fr)); gap: 9px 12px; }
.filter-control { min-width: 0; } .check-label { display: flex; align-items: center; gap: 6px; margin-bottom: 5px; color: #53636e; font-size: 11px; }
.input-with-picker { display: flex; } input[type=text], input[type=search] { min-width: 0; padding: 8px 9px; border: 1px solid #d4dde0; border-radius: 7px; color: #334451; background: white; }
.input-with-picker input { width: 100%; border-radius: 7px 0 0 7px; } .input-with-picker button { width: 40px; border: 1px solid #ccd7dc; border-left: 0; border-radius: 0 7px 7px 0; color: #42616a; background: #f7f9fa; font-weight: 700; }
.product-extra { display: flex; justify-content: space-between; gap: 8px; margin-top: 5px; color: #8b969f; font-size: 10px; } .source-hint, .hint, .grid-note, .dialog-note { color: #778691; font-size: 10px; line-height: 1.5; }
.source-hint { margin: 9px 0 0; } .filter-footer { margin-top: 10px; align-items: flex-end; } .hint { max-width: 950px; margin: 0; }
.query-button { min-width: 90px; padding: 9px 15px; border: 0; border-radius: 8px; color: white; background: #087f72; font-weight: 700; } .query-button:hover { background: #06695f; }
.message { min-height: 14px; margin: 8px 0 0; color: #55716e; font-size: 11px; } .message.error { color: #b83c31; }
.row-actions button { padding: 7px 9px; border: 1px solid #ccd8dc; border-radius: 7px; color: #42616a; background: #fff; font-size: 10px; } .row-actions button:disabled { opacity: .45; cursor: default; }
.table-wrap { overflow: auto; border: 1px solid #e0e6ea; border-radius: 8px; } .data-table { width: 100%; border-collapse: separate; border-spacing: 0; font-size: 10px; white-space: nowrap; }
.data-table th { position: sticky; top: 0; padding: 9px; color: #536675; background: #f3f6f8; text-align: left; font-size: 10px; font-weight: 700; }
.data-table td { padding: 8px 9px; border-top: 1px solid #edf0f2; color: #334451; vertical-align: middle; } .data-table tbody tr:not(.component-row) { cursor: pointer; }
.data-table tbody tr:hover td, .data-table tbody tr.selected td { background: #edf8f6; } .data-table small { display: block; margin-top: 3px; color: #85929a; font-size: 9px; }
.mono, .lot-link { color: #176f67 !important; font-weight: 700; } .numeric { text-align: right; font-variant-numeric: tabular-nums; }
.lot-link { padding: 0; border: 0; background: transparent; text-decoration: underline; cursor: pointer; } .expand-button { width: 22px; height: 22px; border: 1px solid #c8d9d7; border-radius: 5px; color: #14796f; background: white; cursor: pointer; }
.status-pill { display: inline-block; padding: 3px 6px; border-radius: 999px; color: #4a5e6a; background: #edf1f4; font-weight: 700; } .status-1 { color: #075e50; background: #d9f3eb; } .status-2, .status-3, .status-31 { color: #8b5c09; background: #fff2d5; } .status-4 { color: #2856a2; background: #e1edff; } .status-5 { color: #6750a4; background: #eee7ff; }
.component-row td { padding: 10px 18px !important; background: #f7fbfa !important; } .component-heading { justify-content: flex-start; margin: 0 0 6px; color: #49616c; font-size: 10px; }
.component-table { width: 100%; border-collapse: collapse; font-size: 10px; } .component-table th, .component-table td { padding: 7px 9px; border-bottom: 1px solid #e6edeb; text-align: left; } .component-table th { color: #647680; background: #eef5f3; } .component-table .numeric { text-align: right; }
.mini-action { padding: 5px 7px; border: 1px solid #d1dddd; border-radius: 5px; color: #176f67; background: white; font-size: 9px; } .empty { padding: 18px !important; color: #8a969e !important; text-align: center; }
.grid-note { margin: 8px 2px 0; }
.modal-backdrop { position: fixed; z-index: 1000; inset: 0; display: grid; place-items: center; padding: 20px; background: #17242c77; }
.dialog { width: min(560px, 100%); max-height: min(80vh, 760px); overflow: auto; padding: 18px; border: 1px solid #d9e2e4; border-radius: 13px; background: white; box-shadow: 0 20px 60px #17242c44; }
.wide-dialog { width: min(900px, 100%); } .property-dialog { width: min(580px, 100%); } .dialog header { margin-bottom: 14px; } .dialog h2 { font-size: 18px; } .dialog-subtitle { display: block; margin-top: 5px; color: #6e7f89; font-size: 11px; }
.icon-button { width: 32px; height: 32px; border: 1px solid #d6dfe2; border-radius: 50%; color: #50616a; background: white; font-size: 20px; }
.picker-search { width: 100%; } .dialog-note { margin: 8px 0; } .option-list { max-height: 48vh; overflow: auto; margin: 10px 0; border: 1px solid #e4e9eb; border-radius: 8px; }
.picker-option { display: grid; grid-template-columns: minmax(120px, 1fr) 2fr auto; align-items: center; gap: 10px; padding: 9px 10px; border-bottom: 1px solid #edf0f1; font-size: 11px; } .picker-option.multi-option { grid-template-columns: 18px minmax(120px, 1fr) 2fr; }
.option-value { color: #176f67; font-weight: 700; } .option-detail { color: #778691; } .picker-option button { padding: 5px 8px; border: 1px solid #cbd8dc; border-radius: 6px; color: #176f67; background: #f9fbfb; cursor: pointer; }
.dialog footer { justify-content: flex-end; margin-top: 12px; } .history-filter { display: grid; grid-template-columns: auto minmax(180px, 260px) 1fr; align-items: center; gap: 10px; margin: 8px 0 13px; color: #697983; font-size: 10px; } .history-filter input[type=text] { width: 100%; background: #f6f8f9; }
.property-dialog dl { display: grid; grid-template-columns: 130px 1fr; gap: 8px 12px; margin: 14px 0; font-size: 12px; } .property-dialog dt { color: #768690; } .property-dialog dd { margin: 0; color: #344853; font-weight: 700; }
@media (max-width: 1000px) { .filter-grid, .date-grid { grid-template-columns: repeat(2, minmax(170px, 1fr)); } .page-heading { align-items: flex-start; } .panel-title { align-items: flex-start; } }
@media (max-width: 600px) { .lot-state-page { padding: 12px; } .filter-grid, .date-grid { grid-template-columns: 1fr; } .page-heading, .panel-title, .filter-footer { align-items: stretch; flex-direction: column; } .row-actions { justify-content: flex-start; } .history-filter { grid-template-columns: 1fr; } }
</style>
