<script setup lang="ts">
import { computed, reactive, ref } from 'vue'

const emit = defineEmits<{ close: [] }>()

type FilterKey = 'customerNo' | 'roNo' | 'moNo' | 'productNo' | 'psNo' | 'opNo' | 'orgLotNo' | 'lotNo'
type LookupKind = 'customer' | 'product' | 'ps' | 'op'
type LookupOption = { value: string; label: string; detail: string; version?: string; productName?: string }
type LotHistoryRow = {
  id: string
  kind: 'history' | 'current'
  customerNo: string
  deviceNo: string
  productNo: string
  productVersion: string
  productName: string
  orgLotNo: string
  lotNo: string
  roNo: string
  moNo: string
  psNo: string
  opNo: string
  opName: string
  arriveAt: Date | null
  startAt: Date
  endAt: Date | null
  inputQty: number | null
  goodQty: number | null
  failQty: number | null
  logGroupSerial: string
  equipmentNo: string
  checkInEmployee: string
  checkInAt: Date | null
  checkOutEmployee: string
  checkOutAt: Date | null
}
type QuerySnapshot = {
  enabled: Record<FilterKey, boolean>
  criteria: Record<FilterKey, string>
  productVersion: string
  fromEnabled: boolean
  toEnabled: boolean
  startFrom: string
  endTo: string
}

function localAt(dayOffset: number, hour: number, minute: number, second = 0) {
  const value = new Date()
  value.setDate(value.getDate() + dayOffset)
  value.setHours(hour, minute, second, 0)
  return value
}

const sourceRows: LotHistoryRow[] = [
  { id: 'hist-a-10', kind: 'history', customerNo: 'C-100', deviceNo: 'DEV-A100', productNo: 'PD-A100', productVersion: '02', productName: '控制晶片 A100', orgLotNo: 'A100-2602', lotNo: 'A100-2602', roNo: 'RO-8821', moNo: 'MO-47101', psNo: 'PS-WAFER', opNo: 'OP-120', opName: '晶圓研磨', arriveAt: localAt(0, 8, 45), startAt: localAt(0, 9, 0), endAt: localAt(0, 10, 20), inputQty: 520, goodQty: 508, failQty: 12, logGroupSerial: 'LG-405-1001', equipmentNo: 'EQ-1201, EQ-1203', checkInEmployee: 'E110', checkInAt: localAt(0, 8, 58), checkOutEmployee: 'E205', checkOutAt: localAt(0, 10, 22) },
  { id: 'hist-a-20', kind: 'history', customerNo: 'C-100', deviceNo: 'DEV-A100', productNo: 'PD-A100', productVersion: '02', productName: '控制晶片 A100', orgLotNo: 'A100-2602', lotNo: 'A100-2602', roNo: 'RO-8821', moNo: 'MO-47101', psNo: 'PS-WAFER', opNo: 'OP-130', opName: '晶圓切割', arriveAt: localAt(0, 10, 21), startAt: localAt(0, 10, 28), endAt: localAt(0, 11, 55), inputQty: 508, goodQty: 503, failQty: 5, logGroupSerial: 'LG-405-1002', equipmentNo: 'EQ-1302', checkInEmployee: 'E205', checkInAt: localAt(0, 10, 25), checkOutEmployee: 'E110', checkOutAt: localAt(0, 11, 58) },
  { id: 'current-a-30', kind: 'current', customerNo: 'C-100', deviceNo: 'DEV-A100', productNo: 'PD-A100', productVersion: '02', productName: '控制晶片 A100', orgLotNo: 'A100-2602', lotNo: 'A100-2602', roNo: 'RO-8821', moNo: 'MO-47101', psNo: 'PS-WAFER', opNo: 'OP-140', opName: '外觀檢查', arriveAt: null, startAt: localAt(0, 12, 4), endAt: null, inputQty: null, goodQty: null, failQty: null, logGroupSerial: '', equipmentNo: '', checkInEmployee: '', checkInAt: null, checkOutEmployee: '', checkOutAt: null },
  { id: 'hist-b-10', kind: 'history', customerNo: 'C-220', deviceNo: 'DEV-B220', productNo: 'PD-B220', productVersion: '01', productName: '感測器 B220', orgLotNo: 'B220-0803', lotNo: 'B220-0803', roNo: 'RO-8902', moNo: 'MO-47220', psNo: 'PS-PACK', opNo: 'OP-250', opName: '封裝測試', arriveAt: localAt(-2, 13, 42), startAt: localAt(-2, 14, 0), endAt: localAt(-2, 16, 15), inputQty: 410, goodQty: 402, failQty: 8, logGroupSerial: 'LG-405-2201', equipmentNo: 'EQ-2502', checkInEmployee: 'E330', checkInAt: localAt(-2, 13, 58), checkOutEmployee: 'E330', checkOutAt: localAt(-2, 16, 18) },
  { id: 'current-c-40', kind: 'current', customerNo: 'C-330', deviceNo: 'DEV-C330', productNo: 'PD-C330', productVersion: '01', productName: '電源模組 C330', orgLotNo: 'C330-0105', lotNo: 'C330-0105', roNo: 'RO-8915', moNo: 'MO-47330', psNo: 'PS-ASSY', opNo: 'OP-410', opName: '模組組裝', arriveAt: null, startAt: localAt(0, 11, 37), endAt: null, inputQty: null, goodQty: null, failQty: null, logGroupSerial: '', equipmentNo: '', checkInEmployee: '', checkInAt: null, checkOutEmployee: '', checkOutAt: null },
]

const filters: { key: FilterKey; label: string; placeholder: string; lookup?: LookupKind; readOnly?: boolean }[] = [
  { key: 'customerNo', label: 'Customer No', placeholder: '選取客戶', lookup: 'customer', readOnly: true },
  { key: 'roNo', label: 'RO No', placeholder: 'RO-88%' },
  { key: 'moNo', label: 'MO No', placeholder: 'MO-471%' },
  { key: 'productNo', label: 'Product No', placeholder: '選取產品與版本', lookup: 'product', readOnly: true },
  { key: 'psNo', label: 'PS No', placeholder: '選取生產線段', lookup: 'ps', readOnly: true },
  { key: 'opNo', label: 'OP No', placeholder: '選取作業站', lookup: 'op', readOnly: true },
  { key: 'orgLotNo', label: 'Org Lot No', placeholder: 'A100-2602%' },
  { key: 'lotNo', label: 'Lot No', placeholder: 'A100-2602%' },
]

const lookupOptions: Record<LookupKind, LookupOption[]> = {
  customer: [
    { value: 'C-100', label: 'C-100', detail: '晶圓產品客戶' },
    { value: 'C-220', label: 'C-220', detail: '感測器客戶' },
    { value: 'C-330', label: 'C-330', detail: '電源模組客戶' },
  ],
  product: [
    { value: 'PD-A100', version: '02', productName: '控制晶片 A100', label: 'PD-A100 / v02', detail: 'CurVersion · 控制晶片 A100' },
    { value: 'PD-B220', version: '01', productName: '感測器 B220', label: 'PD-B220 / v01', detail: 'CurVersion · 感測器 B220' },
    { value: 'PD-C330', version: '01', productName: '電源模組 C330', label: 'PD-C330 / v01', detail: 'CurVersion · 電源模組 C330' },
  ],
  ps: [
    { value: 'PS-WAFER', label: 'PS-WAFER', detail: '晶圓製程' },
    { value: 'PS-PACK', label: 'PS-PACK', detail: '封裝測試' },
    { value: 'PS-ASSY', label: 'PS-ASSY', detail: '模組組裝' },
  ],
  op: [
    { value: 'OP-120', label: 'OP-120', detail: '晶圓研磨' },
    { value: 'OP-130', label: 'OP-130', detail: '晶圓切割' },
    { value: 'OP-140', label: 'OP-140', detail: '外觀檢查' },
    { value: 'OP-250', label: 'OP-250', detail: '封裝測試' },
    { value: 'OP-410', label: 'OP-410', detail: '模組組裝' },
  ],
}

const enabled = reactive<Record<FilterKey, boolean>>({ customerNo: false, roNo: false, moNo: false, productNo: false, psNo: false, opNo: false, orgLotNo: false, lotNo: false })
const criteria = reactive<Record<FilterKey, string>>({ customerNo: '', roNo: '', moNo: '', productNo: '', psNo: '', opNo: '', orgLotNo: '', lotNo: '' })
const productVersion = ref('')
const productName = ref('')
const fromEnabled = ref(false)
const toEnabled = ref(false)
const startFrom = ref('')
const endTo = ref('')
const queried = ref(false)
const error = ref('')
const lookupKind = ref<LookupKind | null>(null)
const lookupSearch = ref('')
const appliedQuery = ref<QuerySnapshot | null>(null)

const todayStart = localAt(0, 0, 0)
const todayEnd = localAt(0, 23, 59, 59)
function toLocalInput(value: Date) {
  return new Date(value.getTime() - value.getTimezoneOffset() * 60_000).toISOString().slice(0, 19)
}
startFrom.value = toLocalInput(todayStart)
endTo.value = toLocalInput(todayEnd)

function likeMatches(value: string, pattern: string) {
  const escaped = pattern.split('').map((character) => {
    if (character === '%') return '.*'
    if (character === '_') return '.'
    return character.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')
  }).join('')
  return new RegExp(`^${escaped}$`).test(value)
}

const queryRows = computed(() => {
  const queryState = appliedQuery.value
  if (!queried.value || !queryState) return []
  const active = Object.fromEntries(filters.map(({ key }) => [key, queryState.enabled[key] && queryState.criteria[key].trim() !== ''])) as Record<FilterKey, boolean>
  const fromMs = new Date(queryState.startFrom).getTime()
  const toMs = new Date(queryState.endTo).getTime()
  return sourceRows.filter((row) => {
    if (active.customerNo && row.customerNo !== queryState.criteria.customerNo) return false
    if (active.roNo && !likeMatches(row.roNo, queryState.criteria.roNo)) return false
    if (active.moNo && !likeMatches(row.moNo, queryState.criteria.moNo)) return false
    if (active.productNo && (!likeMatches(row.productNo, queryState.criteria.productNo) || row.productVersion !== queryState.productVersion)) return false
    if (active.psNo && row.psNo !== queryState.criteria.psNo) return false
    if (active.opNo && row.opNo !== queryState.criteria.opNo) return false
    if (active.orgLotNo && !likeMatches(row.orgLotNo, queryState.criteria.orgLotNo)) return false
    if (active.lotNo && !likeMatches(row.lotNo, queryState.criteria.lotNo)) return false
    if (row.kind === 'history' && queryState.fromEnabled && row.startAt.getTime() < fromMs) return false
    if (row.kind === 'history' && queryState.toEnabled && row.startAt.getTime() > toMs) return false
    return true
  }).sort((left, right) => left.lotNo.localeCompare(right.lotNo) || left.startAt.getTime() - right.startAt.getTime())
})

const resultGroups = computed(() => {
  const groups: { lotNo: string; rows: LotHistoryRow[] }[] = []
  for (const row of queryRows.value) {
    const last = groups[groups.length - 1]
    if (last?.lotNo === row.lotNo) last.rows.push(row)
    else groups.push({ lotNo: row.lotNo, rows: [row] })
  }
  return groups
})
const searchSummary = computed(() => {
  const historyCount = queryRows.value.filter((row) => row.kind === 'history').length
  const currentCount = queryRows.value.filter((row) => row.kind === 'current').length
  return `共 ${queryRows.value.length} 筆 · 歷程 ${historyCount} · 現況 ${currentCount}`
})
const visibleLookupOptions = computed(() => {
  if (!lookupKind.value) return []
  const keyword = lookupSearch.value.trim().toUpperCase()
  return lookupOptions[lookupKind.value].filter((option) => `${option.value} ${option.label} ${option.detail}`.toUpperCase().includes(keyword))
})
const lookupTitle = computed(() => ({ customer: '選取客戶', product: '選取產品', ps: '選取生產線段', op: '選取作業站' }[lookupKind.value ?? 'customer']))

function toggleFilter(key: FilterKey, checked: boolean) {
  enabled[key] = checked
  if (!checked) {
    criteria[key] = ''
    if (key === 'productNo') {
      productVersion.value = ''
      productName.value = ''
    }
  }
}

function applyLookup(option: LookupOption) {
  if (!lookupKind.value) return
  const kind = lookupKind.value
  const key: FilterKey = kind === 'customer' ? 'customerNo' : kind === 'product' ? 'productNo' : kind === 'ps' ? 'psNo' : 'opNo'
  enabled[key] = true
  criteria[key] = option.value
  if (kind === 'product') {
    productVersion.value = option.version ?? ''
    productName.value = option.productName ?? ''
  }
  lookupKind.value = null
  lookupSearch.value = ''
}

function query() {
  error.value = ''
  const hasKey = ['roNo', 'moNo', 'orgLotNo', 'lotNo'].some((key) => enabled[key as FilterKey] && criteria[key as FilterKey].trim() !== '')
  if (!hasKey && (!fromEnabled.value || !toEnabled.value)) {
    error.value = '未輸入 RO／MO／Org Lot／Lot 條件時，請同時勾選 Check In Time 起迄。'
    return
  }
  if ((fromEnabled.value && !Number.isFinite(new Date(startFrom.value).getTime())) || (toEnabled.value && !Number.isFinite(new Date(endTo.value).getTime()))) {
    error.value = '請輸入有效的 Check In Time 日期。'
    return
  }
  appliedQuery.value = {
    enabled: { ...enabled },
    criteria: { ...criteria },
    productVersion: productVersion.value,
    fromEnabled: fromEnabled.value,
    toEnabled: toEnabled.value,
    startFrom: startFrom.value,
    endTo: endTo.value,
  }
  queried.value = true
}

function clearAll() {
  for (const { key } of filters) toggleFilter(key, false)
  fromEnabled.value = false
  toEnabled.value = false
  error.value = ''
  queried.value = false
  appliedQuery.value = null
}

function uppercase(key: FilterKey) {
  criteria[key] = criteria[key].toUpperCase()
}

function formatDate(value: Date | null) {
  return value ? value.toLocaleString('zh-TW', { hour12: false }) : '—'
}

function formatQty(value: number | null) {
  return value === null ? '—' : new Intl.NumberFormat('zh-TW', { maximumFractionDigits: 4 }).format(value)
}

function openLookup(kind: LookupKind) {
  lookupSearch.value = ''
  lookupKind.value = kind
}
</script>

<template>
  <main class="rt405-page">
    <header class="page-header">
      <div><p class="eyebrow">REPORT / RT405</p><h1>生產批歷程及現況查詢</h1><p class="subtitle">同時查看已完成報工歷程與目前作業站狀態</p></div>
      <div class="header-actions"><span class="dev-badge">DEV 合成資料</span><button class="quiet" type="button" @click="emit('close')">關閉</button></div>
    </header>

    <section class="card query-card">
      <div class="section-heading"><div><h2>Query</h2><p>RO、MO、Org Lot 或 Lot 任一條件可單獨查詢；否則需同時指定 Check In Time 起迄。</p></div><div class="actions"><button class="quiet" type="button" @click="clearAll">清除</button><button class="primary" type="button" @click="query">查詢</button></div></div>
      <div class="filter-grid">
        <label v-for="filter in filters" :key="filter.key" class="filter-row" :class="{ 'wide-product-filter': filter.key === 'productNo' }">
          <input type="checkbox" :checked="enabled[filter.key]" @change="toggleFilter(filter.key, ($event.target as HTMLInputElement).checked)">
          <span>{{ filter.label }}</span>
          <div class="input-cell">
            <input v-model="criteria[filter.key]" :disabled="!enabled[filter.key]" :readonly="filter.readOnly" :placeholder="filter.placeholder" :aria-label="filter.label" @blur="!filter.readOnly && uppercase(filter.key)">
            <input v-if="filter.key === 'productNo' && enabled.productNo" v-model="productName" class="product-name-input" aria-label="Product Name" readonly placeholder="Product Name">
            <input v-if="filter.key === 'productNo' && enabled.productNo" v-model="productVersion" class="version-input" aria-label="Product Version" readonly placeholder="Ver">
            <button v-if="filter.lookup" class="lookup-button" type="button" :disabled="!enabled[filter.key]" :aria-label="filter.label + ' lookup'" @click="openLookup(filter.lookup)">…</button>
          </div>
        </label>
      </div>
      <div class="date-row">
        <div class="date-title">Check In Time</div>
        <label class="date-control"><input v-model="fromEnabled" type="checkbox"><span>From</span><input v-model="startFrom" type="datetime-local" step="1" :disabled="!fromEnabled"></label>
        <label class="date-control"><input v-model="toEnabled" type="checkbox"><span>To</span><input v-model="endTo" type="datetime-local" step="1" :disabled="!toEnabled"></label>
      </div>
      <p v-if="error" class="error-message" role="alert">{{ error }}</p>
    </section>

    <section class="card result-card">
      <div class="section-heading"><div><h2>Lot History Report</h2><p>{{ queried ? searchSummary : '設定條件後查詢' }}</p></div><span v-if="queried" class="result-pill">{{ queryRows.length }} records</span></div>
      <div v-if="!queried" class="empty-state">查詢結果會依 Lot No 分組，並按 Start Time 排序。</div>
      <div v-else-if="!queryRows.length" class="empty-state">沒有符合條件的合成資料。</div>
      <div v-else class="table-wrap">
        <table class="result-table">
          <thead><tr><th>Customer No</th><th>Device No</th><th>Product No</th><th>Product Name</th><th>Org Lot No</th><th>Lot No</th><th>OP No</th><th>OP Name</th><th>Arrive Time</th><th>Start Time</th><th>End Time</th><th>Input Qty</th><th>Good Qty</th><th>Fail Qty</th><th>Equipment No</th><th>Check In Employee</th><th>Check Out Employee</th></tr></thead>
          <tbody><template v-for="group in resultGroups" :key="group.lotNo"><tr class="group-row"><th colspan="16">Lot No {{ group.lotNo }} <span>{{ group.rows.length }} 筆</span></th></tr><tr v-for="row in group.rows" :key="row.id" :class="{ 'current-row': row.kind === 'current' }">
            <td>{{ row.customerNo }}</td><td>{{ row.deviceNo }}</td><td>{{ row.productNo }}</td><td>{{ row.productName }}</td><td>{{ row.orgLotNo }}</td><td>{{ row.lotNo }} <span class="row-kind" :class="row.kind">{{ row.kind === 'current' ? '現況' : '歷程' }}</span></td><td>{{ row.opNo }}</td><td>{{ row.opName }}</td><td>{{ formatDate(row.startAt) }}</td><td>{{ formatDate(row.endAt) }}</td><td class="numeric">{{ formatQty(row.inputQty) }}</td><td class="numeric">{{ formatQty(row.goodQty) }}</td><td class="numeric">{{ formatQty(row.failQty) }}</td><td>{{ row.equipmentNo || '—' }}</td><td>{{ row.checkInEmployee || '—' }}</td><td>{{ row.checkOutEmployee || '—' }}</td>
          </tr></template></tbody>
        </table>
      </div>
      <p v-if="queried" class="source-note">時間範圍只套用報工歷程的 StartTime；現況列不套日期條件，且不含設備、人員、LogGroupSerial 或數量。</p>
    </section>

    <p class="source-note page-note">現況定義依 Core：OPStatus=0 且 Status 不屬於 11、12、99；畫面不提供明細操作。</p>

    <div v-if="lookupKind" class="modal-backdrop" @click.self="lookupKind = null"><section class="lookup-modal" role="dialog" aria-modal="true" aria-labelledby="lookup-title">
      <header><div><p class="eyebrow">RT405 / DEV LOOKUP</p><h2 id="lookup-title">{{ lookupTitle }}</h2></div><button class="quiet" type="button" @click="lookupKind = null">關閉</button></header>
      <label class="lookup-search">搜尋<input v-model="lookupSearch" autofocus placeholder="輸入編號或名稱"></label>
      <div v-if="visibleLookupOptions.length" class="lookup-list"><button v-for="option in visibleLookupOptions" :key="option.label" type="button" class="lookup-option" @click="applyLookup(option)"><strong>{{ option.label }}</strong><span>{{ option.detail }}</span></button></div><p v-else class="empty-state">沒有符合的合成 lookup。</p>
    </section></div>
  </main>
</template>

<style scoped>
.rt405-page{min-height:100%;padding:24px 28px 18px;color:#17212f;background:#f3f6fa;font:14px/1.45 "Segoe UI",sans-serif}.page-header,.header-actions,.section-heading,.actions,.date-control,.lookup-modal header{display:flex;align-items:center;justify-content:space-between;gap:14px}.page-header{margin-bottom:18px}.eyebrow{margin:0 0 4px;color:#0f766e;font-size:11px;font-weight:800;letter-spacing:.12em}.page-header h1{margin:0;font-size:24px}.subtitle,.section-heading p{margin:4px 0 0;color:#697789;font-size:12px}.dev-badge{padding:5px 9px;border:1px solid #a7d7d1;border-radius:99px;color:#0d6c64;background:#ecf9f7;font-size:12px;font-weight:700}.card{margin-bottom:16px;padding:16px 18px;border:1px solid #dce3ec;border-radius:12px;background:#fff;box-shadow:0 2px 8px #23334d0a}.section-heading{align-items:flex-start;margin-bottom:14px}.section-heading h2,.lookup-modal h2{margin:0;font-size:16px}.actions{justify-content:flex-end}.primary,.quiet,.lookup-button{min-height:34px;padding:7px 13px;border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#334155;font:inherit;font-weight:700;cursor:pointer}.primary{border-color:#0f766e;background:#0f766e;color:#fff}.primary:hover{background:#0b625b}.quiet:hover,.lookup-button:hover{background:#f2f6fa}.lookup-button:disabled{opacity:.45;cursor:not-allowed}.filter-grid{display:grid;grid-template-columns:repeat(4,minmax(210px,1fr));gap:10px 16px}.filter-row{display:grid;grid-template-columns:18px 92px minmax(80px,1fr);align-items:center;gap:6px;color:#425166;font-size:12px}.input-cell{display:flex;min-width:0;gap:4px}.input-cell>input{min-width:0;width:100%;height:32px;padding:5px 8px;border:1px solid #cbd5e1;border-radius:5px;font:inherit}.input-cell input:disabled,.date-control input:disabled{background:#f4f6f8;color:#99a3ae}.input-cell input[readonly]{background:#fafbfd}.input-cell .version-input{max-width:48px;text-align:center}.lookup-button{min-width:34px;min-height:32px;padding:2px}.date-row{display:grid;grid-template-columns:120px minmax(230px,1fr) minmax(230px,1fr);gap:12px;align-items:center;margin-top:16px;padding:10px;border:1px solid #e6ebf1;border-radius:7px;background:#fafbfd}.date-title{font-weight:800;color:#334155}.date-control{justify-content:flex-start;color:#607084;font-size:12px}.date-control span{width:34px}.date-control input[type="datetime-local"]{height:32px;min-width:0;flex:1;padding:4px;border:1px solid #cbd5e1;border-radius:5px;font:inherit}.error-message{margin:11px 0 0;color:#b42318;font-weight:700}.result-pill{color:#64748b;font-size:12px}.empty-state{padding:40px 12px;text-align:center;color:#7b8795}.table-wrap{overflow:auto;max-height:calc(100vh - 360px);border:1px solid #e4e9f0;border-radius:7px}.result-table{width:max-content;min-width:100%;border-collapse:separate;border-spacing:0;font-variant-numeric:tabular-nums}.result-table th,.result-table td{padding:8px 9px;border-right:1px solid #edf0f4;border-bottom:1px solid #edf0f4;white-space:nowrap}.result-table thead th{position:sticky;top:0;z-index:1;background:#f4f7fa;color:#475569;text-align:left;font-size:11px}.result-table .group-row th{background:#e8eef4;color:#334155;text-align:left}.group-row span{margin-left:8px;color:#718096;font-size:11px;font-weight:500}.current-row{background:#fbfcfe}.row-kind{margin-left:5px;padding:2px 5px;border-radius:99px;font-size:10px;font-weight:800}.row-kind.history{background:#e5f4ef;color:#117567}.row-kind.current{background:#fff1d6;color:#8c6206}.numeric{text-align:right;font-variant-numeric:tabular-nums}.source-note{margin:10px 2px 0;color:#788596;font-size:12px}.page-note{padding:0 3px 12px}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:16px;background:#10182870}.lookup-modal{width:min(560px,95vw);max-height:min(78vh,620px);display:flex;flex-direction:column;gap:14px;padding:18px;border-radius:12px;background:#fff;box-shadow:0 16px 60px #17212f40}.lookup-modal header{align-items:flex-start}.lookup-search{display:grid;gap:5px;color:#607084;font-size:12px}.lookup-search input{height:36px;padding:6px 9px;border:1px solid #cbd5e1;border-radius:6px;font:inherit}.lookup-list{display:grid;gap:6px;overflow:auto}.lookup-option{display:flex;justify-content:space-between;gap:12px;padding:11px 12px;border:1px solid #e2e8f0;border-radius:7px;background:#fff;text-align:left;cursor:pointer}.lookup-option:hover{border-color:#0f766e;background:#f1faf8}.lookup-option span{color:#718096;font-size:12px}@media(max-width:1100px){.filter-grid{grid-template-columns:repeat(2,minmax(230px,1fr))}}@media(max-width:720px){.rt405-page{padding:16px}.page-header,.section-heading{align-items:flex-start;flex-direction:column}.filter-grid{grid-template-columns:1fr}.date-row{grid-template-columns:1fr}.date-control{flex-wrap:wrap}.actions{width:100%;justify-content:flex-start}}
.filter-row.wide-product-filter{grid-column:span 2}.input-cell .product-name-input{flex:1.5}@media(max-width:720px){.filter-row.wide-product-filter{grid-column:span 1}}
</style>
