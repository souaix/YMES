<script setup lang="ts">
import { computed, reactive, ref } from 'vue'

const emit = defineEmits<{ close: [] }>()

type DType = 1 | 2 | 3 | 4 | 5 | 6 | 9
type FilterKey = 'customerNo' | 'productNo' | 'opNo' | 'equipmentNo' | 'accessoryNo' | 'moNo' | 'customerLotNo' | 'lotNo' | 'productName' | 'employeeNo' | 'componentNo'
type HistoryEvent = {
  id: string
  logGroupSerial: string
  dataKey: string
  dtype: DType
  lotNo: string
  customerNo: string
  productNo: string
  productName: string
  customerLotNo: string
  opNo: string
  opName: string
  moNo: string
  employeeNo: string
  opEmployeeNos: string[]
  equipmentNos: string[]
  accessoryNos: string[]
  componentNos: string[]
  startAt: Date
  endAt: Date | null
  checkInAt: Date | null
  checkOutAt: Date | null
  inputQty: number
  goodQty: number
  scrapQty: number
  lossQty: number
  erfNo: string
  waitNo: string
}
type DetailRow = Record<string, string | number | null>
type TabKey = 'attrib' | 'equipment' | 'accessory' | 'material' | 'error' | 'splitMerge' | 'componentAttrib' | 'lotRecord' | 'carrier' | 'employee' | 'multiUser' | 'swr' | 'component'

type EventSeed = Omit<HistoryEvent, 'startAt' | 'endAt' | 'checkInAt' | 'checkOutAt'> & {
  daysAgo: number
  hour: number
  minute: number
  durationMinutes: number | null
}

function atLocalTime(daysAgo: number, hour: number, minute: number) {
  const value = new Date()
  value.setDate(value.getDate() - daysAgo)
  value.setHours(hour, minute, 0, 0)
  return value
}

function makeEvent(seed: EventSeed): HistoryEvent {
  const startAt = atLocalTime(seed.daysAgo, seed.hour, seed.minute)
  const endAt = seed.durationMinutes === null ? null : new Date(startAt.getTime() + seed.durationMinutes * 60_000)
  return {
    ...seed,
    startAt,
    endAt,
    checkInAt: new Date(startAt.getTime() - 5 * 60_000),
    checkOutAt: endAt ? new Date(endAt.getTime() + 3 * 60_000) : null,
  }
}

const historyEvents: HistoryEvent[] = [
  makeEvent({ id: 'lg-1001-op', logGroupSerial: 'LG-1001', dataKey: 'SPLIT-A', dtype: 9, lotNo: 'A100-2601', customerNo: 'C-100', productNo: 'PD-A100', productName: '控制晶片 A100', customerLotNo: 'CL-A100-01', opNo: 'OP-120', opName: '晶圓研磨', moNo: 'MO-47101', employeeNo: '', opEmployeeNos: ['E110', 'E205'], equipmentNos: ['EQ-1201'], accessoryNos: ['ACC-07'], componentNos: ['CMP-A1'], daysAgo: 1, hour: 8, minute: 15, durationMinutes: 92, inputQty: 520, goodQty: 498, scrapQty: 18, lossQty: 4, erfNo: '', waitNo: '' }),
  makeEvent({ id: 'lg-1001-erf', logGroupSerial: 'LG-1001', dataKey: 'ERF-8801', dtype: 1, lotNo: 'A100-2601', customerNo: 'C-100', productNo: 'PD-A100', productName: '控制晶片 A100', customerLotNo: 'CL-A100-01', opNo: 'OP-120', opName: '晶圓研磨', moNo: 'MO-47101', employeeNo: 'E205', opEmployeeNos: [], equipmentNos: [], accessoryNos: [], componentNos: [], daysAgo: 1, hour: 10, minute: 2, durationMinutes: 18, inputQty: 0, goodQty: 0, scrapQty: 0, lossQty: 0, erfNo: 'ERF-8801', waitNo: '' }),
  makeEvent({ id: 'lg-1001-wait', logGroupSerial: 'LG-1001', dataKey: 'WAIT-4201', dtype: 2, lotNo: 'A100-2601', customerNo: 'C-100', productNo: 'PD-A100', productName: '控制晶片 A100', customerLotNo: 'CL-A100-01', opNo: 'OP-120', opName: '晶圓研磨', moNo: 'MO-47101', employeeNo: 'E110', opEmployeeNos: [], equipmentNos: [], accessoryNos: [], componentNos: [], daysAgo: 1, hour: 10, minute: 25, durationMinutes: 35, inputQty: 0, goodQty: 0, scrapQty: 0, lossQty: 0, erfNo: '', waitNo: 'WAIT-4201' }),
  makeEvent({ id: 'split-from-1', logGroupSerial: 'LG-1002', dataKey: 'LS-1001', dtype: 3, lotNo: 'A100-2601', customerNo: 'C-100', productNo: 'PD-A100', productName: '控制晶片 A100', customerLotNo: 'CL-A100-01', opNo: 'OP-120', opName: '晶圓研磨', moNo: 'MO-47101', employeeNo: 'E205', opEmployeeNos: [], equipmentNos: [], accessoryNos: [], componentNos: [], daysAgo: 1, hour: 11, minute: 5, durationMinutes: 4, inputQty: 0, goodQty: 0, scrapQty: 0, lossQty: 0, erfNo: '', waitNo: '' }),
  makeEvent({ id: 'split-to-1', logGroupSerial: 'LG-1003', dataKey: 'LS-1001', dtype: 4, lotNo: 'A100-2601-1', customerNo: 'C-100', productNo: 'PD-A100', productName: '控制晶片 A100', customerLotNo: 'CL-A100-01', opNo: 'OP-120', opName: '晶圓研磨', moNo: 'MO-47101', employeeNo: 'E205', opEmployeeNos: [], equipmentNos: [], accessoryNos: [], componentNos: [], daysAgo: 1, hour: 11, minute: 9, durationMinutes: 3, inputQty: 0, goodQty: 0, scrapQty: 0, lossQty: 0, erfNo: '', waitNo: '' }),
  makeEvent({ id: 'merge-from-1', logGroupSerial: 'LG-1004', dataKey: 'LS-1001', dtype: 5, lotNo: 'A100-2601-1', customerNo: 'C-100', productNo: 'PD-A100', productName: '控制晶片 A100', customerLotNo: 'CL-A100-01', opNo: 'OP-130', opName: '晶圓切割', moNo: 'MO-47101', employeeNo: 'E110', opEmployeeNos: [], equipmentNos: [], accessoryNos: [], componentNos: [], daysAgo: 0, hour: 9, minute: 35, durationMinutes: 5, inputQty: 0, goodQty: 0, scrapQty: 0, lossQty: 0, erfNo: '', waitNo: '' }),
  makeEvent({ id: 'merge-to-1', logGroupSerial: 'LG-1005', dataKey: 'LS-1001', dtype: 6, lotNo: 'A100-2601', customerNo: 'C-100', productNo: 'PD-A100', productName: '控制晶片 A100', customerLotNo: 'CL-A100-01', opNo: 'OP-130', opName: '晶圓切割', moNo: 'MO-47101', employeeNo: 'E110', opEmployeeNos: [], equipmentNos: [], accessoryNos: [], componentNos: [], daysAgo: 0, hour: 9, minute: 40, durationMinutes: 4, inputQty: 0, goodQty: 0, scrapQty: 0, lossQty: 0, erfNo: '', waitNo: '' }),
  makeEvent({ id: 'lg-2201-op', logGroupSerial: 'LG-2201', dataKey: 'SPLIT-B', dtype: 9, lotNo: 'B220-0803', customerNo: 'C-220', productNo: 'PD-B220', productName: '感測器 B220', customerLotNo: 'CL-B220-03', opNo: 'OP-250', opName: '封裝測試', moNo: 'MO-47220', employeeNo: 'E330', opEmployeeNos: ['E330'], equipmentNos: ['EQ-2502'], accessoryNos: ['ACC-12'], componentNos: ['CMP-B2'], daysAgo: 3, hour: 14, minute: 10, durationMinutes: 145, inputQty: 410, goodQty: 402, scrapQty: 6, lossQty: 2, erfNo: '', waitNo: '' }),
]

const filterDefinitions: { key: FilterKey; label: string; placeholder: string; multiple?: boolean }[] = [
  { key: 'productNo', label: 'Product No', placeholder: 'PD-A100,PD-B220', multiple: true },
  { key: 'customerNo', label: 'Customer No', placeholder: 'C-100,C-220', multiple: true },
  { key: 'opNo', label: 'OP No', placeholder: 'OP-120,OP-250', multiple: true },
  { key: 'moNo', label: 'MO No 前綴', placeholder: 'MO-471' },
  { key: 'lotNo', label: 'Lot No 前綴', placeholder: 'A100-' },
  { key: 'customerLotNo', label: 'Customer Lot 前綴', placeholder: 'CL-A100' },
  { key: 'productName', label: 'Product Name 前綴', placeholder: '控制晶片' },
  { key: 'equipmentNo', label: 'Equipment No', placeholder: 'EQ-1201', multiple: true },
  { key: 'accessoryNo', label: 'Accessory No', placeholder: 'ACC-07', multiple: true },
  { key: 'employeeNo', label: 'User No', placeholder: 'E110' },
  { key: 'componentNo', label: 'Component No 前綴', placeholder: 'CMP-A' },
]

const enabled = reactive<Record<FilterKey, boolean>>({
  customerNo: false, productNo: false, opNo: false, equipmentNo: false, accessoryNo: false,
  moNo: false, customerLotNo: false, lotNo: false, productName: false, employeeNo: false, componentNo: false,
})
const criteria = reactive<Record<FilterKey, string>>({
  customerNo: '', productNo: '', opNo: '', equipmentNo: '', accessoryNo: '', moNo: '',
  customerLotNo: '', lotNo: '', productName: '', employeeNo: '', componentNo: '',
})
const showErf = ref(false)
const showWait = ref(false)
const startRangeEnabled = ref(false)
const endRangeEnabled = ref(false)
const error = ref('')
const queried = ref(false)
const selectedEventId = ref('')
const detailLoaded = ref(false)
const activeTab = ref<TabKey>('attrib')
const infoModal = ref<'erf' | 'wait' | 'swr' | null>(null)
const swrEnabled = true // DEV preview fixture for EnableSWR_CICO=1

function localDateTimeInput(value: Date) {
  const local = new Date(value.getTime() - value.getTimezoneOffset() * 60_000)
  return local.toISOString().slice(0, 16)
}

const now = new Date()
const defaultStart = new Date(now)
defaultStart.setHours(7, 30, 0, 0)
if (now < defaultStart) defaultStart.setDate(defaultStart.getDate() - 1)
const startFrom = ref(localDateTimeInput(defaultStart))
const startTo = ref(localDateTimeInput(now))
const endFrom = ref(localDateTimeInput(defaultStart))
const endTo = ref(localDateTimeInput(now))

const queriedEvents = computed(() => {
  if (!queried.value) return []
  const active = Object.fromEntries(filterDefinitions.map(({ key }) => [key, enabled[key] && criteria[key].trim() !== ''])) as Record<FilterKey, boolean>
  const useEquipment = active.equipmentNo || active.accessoryNo
  const startFromMs = new Date(startFrom.value).getTime()
  const startToMs = new Date(startTo.value).getTime()
  const endFromMs = new Date(endFrom.value).getTime()
  const endToMs = new Date(endTo.value).getTime()

  return historyEvents.filter((event) => {
    if (useEquipment && event.dtype !== 9) return false
    if (!useEquipment && ((event.dtype === 1 && !showErf.value) || (event.dtype === 2 && !showWait.value))) return false
    if (active.customerNo && !matchesListLike(event.customerNo, criteria.customerNo)) return false
    if (active.productNo && !matchesListLike(event.productNo, criteria.productNo)) return false
    if (active.opNo && !criteria.opNo.split(',').some((item) => event.opNo === item)) return false
    if (active.moNo && !matchesLike(event.moNo, `${criteria.moNo}%`)) return false
    if (active.customerLotNo && !matchesLike(event.customerLotNo, `${criteria.customerLotNo}%`)) return false
    if (active.lotNo && !matchesLike(event.lotNo, `${criteria.lotNo}%`)) return false
    if (active.productName && !matchesLike(event.productName, `${criteria.productName}%`)) return false
    if (active.employeeNo) {
      const found = event.dtype === 9
        ? event.opEmployeeNos.some((employee) => employee === criteria.employeeNo)
        : event.employeeNo === criteria.employeeNo
      if (!found) return false
    }
    if (active.componentNo && !event.componentNos.some((component) => matchesLike(component, `${criteria.componentNo}%`))) return false
    if (active.equipmentNo && !event.equipmentNos.some((equipment) => matchesListLike(equipment, criteria.equipmentNo))) return false
    if (active.accessoryNo && !event.accessoryNos.some((accessory) => matchesListLike(accessory, criteria.accessoryNo))) return false
    if (startRangeEnabled.value && (event.startAt.getTime() < startFromMs || event.startAt.getTime() > startToMs)) return false
    if (endRangeEnabled.value && (!event.endAt || event.endAt.getTime() < endFromMs || event.endAt.getTime() > endToMs)) return false
    return true
  }).sort((a, b) => a.lotNo.localeCompare(b.lotNo) || a.startAt.getTime() - b.startAt.getTime() || a.dtype - b.dtype)
})

const selectedEvent = computed(() => queriedEvents.value.find((event) => event.id === selectedEventId.value) ?? null)
const totalInput = computed(() => queriedEvents.value.reduce((sum, event) => sum + event.inputQty, 0))
const totalGood = computed(() => queriedEvents.value.reduce((sum, event) => sum + event.goodQty, 0))
const totalScrap = computed(() => queriedEvents.value.reduce((sum, event) => sum + event.scrapQty, 0))
const totalLoss = computed(() => queriedEvents.value.reduce((sum, event) => sum + event.lossQty, 0))
const queryHasLotOrMo = computed(() => (enabled.lotNo && criteria.lotNo.trim() !== '') || (enabled.moNo && criteria.moNo.trim() !== ''))
const activeCriteria = computed(() => filterDefinitions.filter(({ key }) => enabled[key] && criteria[key].trim()).map(({ key, label }) => `${label}: ${criteria[key]}`))

function matchesLike(value: string, pattern: string) {
  const escaped = pattern.replace(/[.*+?^${}()|[\]\\]/g, '\\$&').replaceAll('%', '.*').replaceAll('_', '.')
  return new RegExp(`^${escaped}$`, 'i').test(value)
}

function matchesListLike(value: string, patterns: string) {
  return patterns.split(',').some((pattern) => matchesLike(value, pattern))
}

function query() {
  error.value = ''
  if (!queryHasLotOrMo.value && !startRangeEnabled.value && !endRangeEnabled.value) {
    error.value = '請選擇 StartDateTime／EndDateTime 範圍，或輸入 Lot No／MO No。'
    return
  }
  if (startRangeEnabled.value && (!Number.isFinite(new Date(startFrom.value).getTime()) || !Number.isFinite(new Date(startTo.value).getTime()) || new Date(startFrom.value) >= new Date(startTo.value))) {
    error.value = 'StartDateTime 的起訖時間必須完整且起始早於結束。'
    return
  }
  if (endRangeEnabled.value && (!Number.isFinite(new Date(endFrom.value).getTime()) || !Number.isFinite(new Date(endTo.value).getTime()) || new Date(endFrom.value) >= new Date(endTo.value))) {
    error.value = 'EndDateTime 的起訖時間必須完整且起始早於結束。'
    return
  }
  queried.value = true
  selectedEventId.value = ''
  detailLoaded.value = false
  infoModal.value = null
}

function toggleFilter(key: FilterKey, checked: boolean) {
  enabled[key] = checked
  if (!checked) criteria[key] = ''
}

function updateFilter(key: FilterKey, event: Event) {
  toggleFilter(key, (event.target as HTMLInputElement).checked)
}

function selectEvent(event: HistoryEvent) {
  selectedEventId.value = event.id
  detailLoaded.value = false
  infoModal.value = null
}

function loadSelectedDetail(tab?: TabKey) {
  if (!selectedEvent.value) return
  if (selectedEvent.value.dtype === 9) {
    activeTab.value = tab ?? (activeTab.value === 'splitMerge' ? 'attrib' : activeTab.value)
    detailLoaded.value = true
  } else if ([3, 4, 5, 6].includes(selectedEvent.value.dtype)) {
    activeTab.value = 'splitMerge'
    detailLoaded.value = true
  }
}

function typeLabel(dtype: DType) {
  return ({ 1: 'ERF', 2: 'WAIT', 3: 'SPLIT FROM', 4: 'SPLIT TO', 5: 'MERGE FROM', 6: 'MERGE TO', 9: 'OP' })[dtype]
}

function typeTone(dtype: DType) {
  if (dtype === 1) return 'amber'
  if (dtype === 2) return 'violet'
  if (dtype === 3 || dtype === 4 || dtype === 5 || dtype === 6) return 'blue'
  return 'teal'
}

function formatDate(value: Date | null) {
  return value ? value.toLocaleString('zh-TW', { hour12: false }) : '—'
}

function formatQty(value: number) {
  return new Intl.NumberFormat('zh-TW', { maximumFractionDigits: 4 }).format(value)
}

const tabs: { key: TabKey; label: string; columns: string[] }[] = [
  { key: 'attrib', label: 'Attrib', columns: ['AttribNo', 'AttribValue'] },
  { key: 'equipment', label: 'Equipment', columns: ['EquipmentType', 'EquipmentNo', 'StartTime', 'EndTime', 'DurationMinutes', 'EventTime'] },
  { key: 'accessory', label: 'Accessory', columns: ['AccessoryType', 'AccessoryNo', 'StartTime', 'EndTime', 'UseQty'] },
  { key: 'material', label: 'Material', columns: ['MaterialNo', 'MaterialLotNo', 'UseQty', 'UnitNo'] },
  { key: 'error', label: 'Error', columns: ['ErrorNo', 'ReasonName', 'ErrorQty', 'DefectQty'] },
  { key: 'splitMerge', label: 'Split / Merge', columns: ['FromLotNo', 'ToLotNo', 'FromLotSerial', 'ToLotSerial', 'Qty', 'Event'] },
  { key: 'componentAttrib', label: 'Component Attrib', columns: ['ComponentNo', 'AttribNo', 'AttribValue'] },
  { key: 'lotRecord', label: 'Lot Record', columns: ['EventTime', 'EventName', 'EventRemark'] },
  { key: 'carrier', label: 'Carrier', columns: ['CarrierNo', 'LotNo', 'StartTime', 'EndTime'] },
  { key: 'employee', label: 'Employee', columns: ['UserNo', 'EmployeeNo', 'EventTime', 'FunctionName'] },
  { key: 'multiUser', label: 'Multi User', columns: ['UserNo', 'CheckInTime', 'CheckOutTime'] },
  { key: 'swr', label: 'SWR Read', columns: ['EmployeeNo', 'Time', 'ReadTime'] },
  { key: 'component', label: 'Component', columns: ['ComponentNo', 'MaterialNo', 'LotNo', 'Qty'] },
]

const displayedTabs = computed(() => {
  if (selectedEvent.value && selectedEvent.value.dtype !== 9) return tabs.filter((tab) => tab.key === 'splitMerge')
  return tabs.filter((tab) => tab.key !== 'swr' || swrEnabled)
})
const detailRows = computed<DetailRow[]>(() => {
  const event = selectedEvent.value
  if (!event || !detailLoaded.value) return []
  const start = formatDate(event.startAt)
  const end = formatDate(event.endAt)
  const duration = event.endAt ? Math.round((event.endAt.getTime() - event.startAt.getTime()) / 60_000) : null
  switch (activeTab.value) {
    case 'attrib': return [{ AttribNo: 'TEMP-CODE', AttribValue: 'DEV-25C' }, { AttribNo: 'PROGRAM', AttribValue: 'ETCH-A-02' }]
    case 'equipment': return [{ EquipmentType: 'GRIND', EquipmentNo: event.equipmentNos[0] ?? 'EQ-1201', StartTime: start, EndTime: end, DurationMinutes: duration, EventTime: end }]
    case 'accessory': return [{ AccessoryType: 'WHEEL', AccessoryNo: event.accessoryNos[0] ?? 'ACC-07', StartTime: start, EndTime: end, UseQty: 1 }]
    case 'material': return [{ MaterialNo: 'MAT-RESIN-01', MaterialLotNo: 'ML-260201', UseQty: 2.5, UnitNo: 'KG' }]
    case 'error': return [{ ErrorNo: 'E-041', ReasonName: '表面刮傷', ErrorQty: Math.max(1, event.scrapQty), DefectQty: 1 }]
    case 'splitMerge': return [3, 4].includes(event.dtype)
      ? [{ FromLotNo: 'A100-2601', ToLotNo: 'A100-2601-1', FromLotSerial: 'LS-1001', ToLotSerial: 'LS-1002', Qty: 260, Event: typeLabel(event.dtype) }]
      : [{ FromLotNo: 'A100-2601-1', ToLotNo: 'A100-2601', FromLotSerial: 'LS-1002', ToLotSerial: 'LS-1001', Qty: 260, Event: typeLabel(event.dtype) }]
    case 'componentAttrib': return [{ ComponentNo: event.componentNos[0] ?? 'CMP-A1', AttribNo: 'BATCH', AttribValue: 'CMP-LOT-26A' }]
    case 'lotRecord': return [{ EventTime: start, EventName: 'Work report', EventRemark: 'DEV synthetic lot event' }]
    case 'carrier': return [{ CarrierNo: 'CAR-0201', LotNo: event.lotNo, StartTime: start, EndTime: end }]
    case 'employee': return (event.opEmployeeNos.length ? event.opEmployeeNos : [event.employeeNo || 'E110']).map((employee) => ({ UserNo: employee, EmployeeNo: employee, EventTime: start, FunctionName: 'OP Work Report' }))
    case 'multiUser': return [{ UserNo: 'E110', CheckInTime: formatDate(event.checkInAt), CheckOutTime: formatDate(event.checkOutAt) }, { UserNo: 'E205', CheckInTime: formatDate(event.checkInAt), CheckOutTime: '—' }]
    case 'swr': return [{ EmployeeNo: 'E110', Time: end, ReadTime: '00:00:13' }, { EmployeeNo: 'E205', Time: end, ReadTime: '00:00:08' }]
    case 'component': return [{ ComponentNo: event.componentNos[0] ?? 'CMP-A1', MaterialNo: 'MAT-RESIN-01', LotNo: 'CMP-LOT-26A', Qty: 2.5 }]
  }
})

const activeTabDefinition = computed(() => tabs.find((tab) => tab.key === activeTab.value) ?? tabs[0])

function clearAll() {
  for (const { key } of filterDefinitions) toggleFilter(key, false)
  showErf.value = false
  showWait.value = false
  startRangeEnabled.value = false
  endRangeEnabled.value = false
  error.value = ''
  queried.value = false
  selectedEventId.value = ''
  detailLoaded.value = false
  infoModal.value = null
}
</script>

<template>
  <main class="rt404-page">
    <header class="page-header">
      <div><p class="eyebrow">REPORT / RT404</p><h1>生產批歷程明細查詢</h1><p class="subtitle">按批號與時間查看 OP、ERF、Wait、Split／Merge 歷程</p></div>
      <div class="header-actions"><span class="dev-badge">DEV 合成資料</span><button class="quiet" type="button" @click="emit('close')">關閉</button></div>
    </header>

    <section class="card filter-card">
      <div class="filter-heading"><div><h2>查詢條件</h2><p>至少指定一個時間區間；非空 Lot No 或 MO No 可略過時間條件檢查。</p></div><div class="filter-actions"><button class="quiet" type="button" @click="clearAll">清除</button><button class="primary" type="button" @click="query">查詢</button></div></div>
      <div class="filter-grid">
        <label v-for="field in filterDefinitions" :key="field.key" class="filter-item">
          <input type="checkbox" :checked="enabled[field.key]" @change="updateFilter(field.key, $event)">
          <span>{{ field.label }}</span>
          <input v-model="criteria[field.key]" :disabled="!enabled[field.key]" :placeholder="field.placeholder" :aria-label="field.label">
        </label>
      </div>
      <div class="date-grid">
        <div class="date-range"><label class="range-toggle"><input v-model="startRangeEnabled" type="checkbox">StartDateTime</label><label>From<input v-model="startFrom" type="datetime-local" :disabled="!startRangeEnabled"></label><label>To<input v-model="startTo" type="datetime-local" :disabled="!startRangeEnabled"></label></div>
        <div class="date-range"><label class="range-toggle"><input v-model="endRangeEnabled" type="checkbox">EndDateTime</label><label>From<input v-model="endFrom" type="datetime-local" :disabled="!endRangeEnabled"></label><label>To<input v-model="endTo" type="datetime-local" :disabled="!endRangeEnabled"></label></div>
      </div>
      <div class="option-row"><label><input v-model="showErf" type="checkbox">Show ERF</label><label><input v-model="showWait" type="checkbox">Show Wait</label><span>設備／配件條件會限定 DType=OP；此為舊 Core 行為。</span></div>
      <p v-if="error" class="error-message" role="alert">{{ error }}</p>
    </section>

    <section class="card results-card">
      <div class="section-heading"><div><h2>生產批歷程</h2><p>{{ queried ? `合成資料 ${queriedEvents.length} 筆` : '尚未查詢' }}<span v-if="activeCriteria.length"> · {{ activeCriteria.join('／') }}</span></p></div><span v-if="queried" class="result-count">{{ queriedEvents.length }} records</span></div>
      <div v-if="!queried" class="empty-state">設定條件後按「查詢」。</div><div v-else-if="!queriedEvents.length" class="empty-state">沒有符合條件的合成歷程。</div>
      <div v-else class="table-wrap">
        <table class="history-table"><thead><tr><th>事件</th><th>Lot No</th><th>OP No</th><th>Customer</th><th>Product No</th><th>Product Name</th><th>Customer Lot</th><th>MO No</th><th>Input Qty</th><th>Good Qty</th><th>Scrap Qty</th><th>Loss Qty</th><th>Start Time</th><th>End Time</th><th>Employee</th><th>Check In</th><th>Check Out</th><th>Detail</th></tr></thead>
          <tbody><tr v-for="event in queriedEvents" :key="event.id" :class="{ selected: selectedEventId === event.id }" @click="selectEvent(event)">
            <td><span class="type-badge" :class="typeTone(event.dtype)">{{ typeLabel(event.dtype) }}</span></td><td class="code-cell">{{ event.lotNo }}</td><td>{{ event.opNo }}</td><td>{{ event.customerNo }}</td><td>{{ event.productNo }}</td><td>{{ event.productName }}</td><td>{{ event.customerLotNo }}</td><td>{{ event.moNo }}</td>
            <td class="numeric">{{ formatQty(event.inputQty) }}</td><td class="numeric">{{ formatQty(event.goodQty) }}</td><td class="numeric">{{ formatQty(event.scrapQty) }}</td><td class="numeric">{{ formatQty(event.lossQty) }}</td><td>{{ formatDate(event.startAt) }}</td><td>{{ formatDate(event.endAt) }}</td><td>{{ event.employeeNo || '—' }}</td><td>{{ formatDate(event.checkInAt) }}</td><td>{{ formatDate(event.checkOutAt) }}</td>
            <td><button v-if="event.dtype === 9 && !event.employeeNo" class="link-button" type="button" @click.stop="selectEvent(event); loadSelectedDetail('employee')">more details ...</button><span v-else> </span></td>
          </tr></tbody>
          <tfoot><tr><th colspan="8">Sum</th><td class="numeric">{{ formatQty(totalInput) }}</td><td class="numeric">{{ formatQty(totalGood) }}</td><td class="numeric">{{ formatQty(totalScrap) }}</td><td class="numeric">{{ formatQty(totalLoss) }}</td><td colspan="6"></td></tr></tfoot>
        </table>
      </div>
      <div v-if="selectedEvent" class="selection-bar">
        <div><strong>{{ selectedEvent.lotNo }}</strong><span>{{ typeLabel(selectedEvent.dtype) }} · {{ selectedEvent.opName || selectedEvent.opNo }} · {{ formatDate(selectedEvent.startAt) }}</span></div>
        <div class="selection-actions"><button class="primary" type="button" :disabled="![3,4,5,6,9].includes(selectedEvent.dtype)" @click="loadSelectedDetail()">Detail</button><button class="quiet" type="button" :disabled="selectedEvent.dtype !== 1" @click="infoModal = 'erf'">ERF Information</button><button class="quiet" type="button" :disabled="selectedEvent.dtype !== 2" @click="infoModal = 'wait'">Wait Information</button><button v-if="swrEnabled" class="quiet" type="button" @click="infoModal = 'swr'">SWR</button></div>
      </div>
      <div v-if="selectedEvent && detailLoaded" class="detail-panel">
        <div class="section-heading"><div><h2>{{ selectedEvent.dtype === 9 ? '報工明細' : 'Split／Merge 明細' }}</h2><p>LogGroupSerial {{ selectedEvent.logGroupSerial }} · {{ selectedEvent.dataKey }}</p></div><span class="dev-detail-note">DEV 合成明細</span></div>
        <nav class="detail-tabs" aria-label="歷程明細分類"><button v-for="tab in displayedTabs" :key="tab.key" type="button" :class="{ active: activeTab === tab.key }" @click="activeTab = tab.key">{{ tab.label }}</button></nav>
        <div class="table-wrap detail-wrap"><table class="detail-table"><thead><tr><th v-for="column in activeTabDefinition.columns" :key="column">{{ column }}</th></tr></thead><tbody><tr v-for="(row, index) in detailRows" :key="`${activeTab}-${index}`"><td v-for="column in activeTabDefinition.columns" :key="column">{{ row[column] ?? '—' }}</td></tr><tr v-if="!detailRows.length"><td :colspan="activeTabDefinition.columns.length" class="empty-cell">此分類沒有合成資料。</td></tr></tbody></table></div>
        <p v-if="activeTab === 'equipment'" class="detail-footnote">Duration 以 EndTime − StartTime 計算分鐘；Chamber 子列依 ChamberManage 系統參數顯示。</p>
        <p v-if="activeTab === 'swr'" class="detail-footnote">來源 Form 於 EnableSWR_CICO=1 時依 LotNo 載入 SWRReadLog。</p>
      </div>
    </section>

    <p class="source-note">此頁以 DEV 合成資料呈現 WinForms 查詢與明細互動；RPT_LotHistory 是依專案設定的報表檢視，正式 API 尚未接線。</p>

    <div v-if="infoModal" class="modal-backdrop" @click.self="infoModal = null"><section class="info-modal" role="dialog" aria-modal="true" :aria-labelledby="`info-${infoModal}-title`">
      <header><div><p class="eyebrow">RT404 / {{ infoModal.toUpperCase() }}</p><h2 :id="`info-${infoModal}-title`">{{ infoModal === 'erf' ? 'ERF Information' : infoModal === 'wait' ? 'Wait Information' : 'SWR 特殊需求' }}</h2></div><button class="quiet" type="button" @click="infoModal = null">關閉</button></header>
      <template v-if="selectedEvent"><dl v-if="infoModal === 'erf'"><dt>ERF No</dt><dd>{{ selectedEvent.erfNo }}</dd><dt>Lot No</dt><dd>{{ selectedEvent.lotNo }}</dd><dt>OP No</dt><dd>{{ selectedEvent.opNo }}</dd><dt>Event Time</dt><dd>{{ formatDate(selectedEvent.startAt) }}</dd></dl>
        <dl v-else-if="infoModal === 'wait'"><dt>Wait No</dt><dd>{{ selectedEvent.waitNo }}</dd><dt>Lot No</dt><dd>{{ selectedEvent.lotNo }}</dd><dt>Reason</dt><dd>等待前站檢驗確認（DEV）</dd><dt>Event Time</dt><dd>{{ formatDate(selectedEvent.startAt) }}</dd></dl>
        <div v-else class="swr-modal-content"><p>需依 LotBasis 與 SWR Basis Join Log 核對 Status=2。此合成列有符合項目。</p><p>MONo {{ selectedEvent.moNo }} · {{ selectedEvent.customerNo }} · {{ selectedEvent.lotNo }} · {{ selectedEvent.opNo }}</p></div></template>
    </section></div>
  </main>
</template>

<style scoped>
.rt404-page{min-height:100%;padding:24px 28px 18px;color:#17212f;background:#f3f6fa;font:14px/1.45 "Segoe UI",sans-serif}.page-header,.header-actions,.filter-heading,.filter-actions,.section-heading,.selection-bar,.selection-actions,.info-modal header{display:flex;align-items:center;justify-content:space-between;gap:14px}.page-header{margin-bottom:18px}.eyebrow{margin:0 0 4px;color:#0f766e;font-size:11px;font-weight:800;letter-spacing:.12em}.page-header h1{margin:0;font-size:24px}.subtitle,.section-heading p,.filter-heading p{margin:4px 0 0;color:#697789}.dev-badge,.dev-detail-note{padding:5px 9px;border:1px solid #a7d7d1;border-radius:99px;color:#0d6c64;background:#ecf9f7;font-size:12px;font-weight:700}.card{margin-bottom:16px;padding:16px 18px;border:1px solid #dce3ec;border-radius:12px;background:#fff;box-shadow:0 2px 8px #23334d0a}.filter-heading{align-items:flex-start;margin-bottom:13px}.filter-heading h2,.section-heading h2,.info-modal h2{margin:0;font-size:16px}.filter-heading p,.section-heading p{font-size:12px}.filter-actions,.selection-actions{justify-content:flex-end}.primary,.quiet{min-height:34px;padding:7px 13px;border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#334155;font:inherit;font-weight:700;cursor:pointer}.primary{border-color:#0f766e;background:#0f766e;color:#fff}.primary:hover{background:#0b625b}.primary:disabled,.quiet:disabled{opacity:.45;cursor:not-allowed}.quiet:hover{background:#f2f6fa}.filter-grid{display:grid;grid-template-columns:repeat(3,minmax(260px,1fr));gap:9px 14px}.filter-item{display:grid;grid-template-columns:18px 126px minmax(80px,1fr);align-items:center;gap:6px;color:#425166;font-size:12px}.filter-item input[type="text"],.filter-item input:not([type]){min-width:0}.filter-item input:not([type="checkbox"]){height:32px;padding:5px 8px;border:1px solid #cbd5e1;border-radius:5px;font:inherit}.filter-item input:disabled,.date-range input:disabled{background:#f4f6f8;color:#99a3ae}.date-grid{display:grid;grid-template-columns:1fr 1fr;gap:12px;margin-top:14px}.date-range{display:grid;grid-template-columns:140px 1fr 1fr;align-items:end;gap:8px;padding:10px;border:1px solid #e6ebf1;border-radius:7px;background:#fafbfd}.date-range label{display:grid;gap:4px;color:#607084;font-size:11px}.date-range .range-toggle{display:flex;align-items:center;gap:7px;font-size:12px;font-weight:700;color:#334155}.date-range input[type="datetime-local"]{width:100%;min-width:0;height:32px;padding:4px;border:1px solid #cbd5e1;border-radius:5px;font:inherit}.option-row{display:flex;align-items:center;gap:20px;margin-top:12px;color:#637184;font-size:12px}.option-row label{display:flex;align-items:center;gap:6px;color:#334155;font-weight:700}.error-message{margin:11px 0 0;color:#b42318;font-weight:700}.section-heading{margin-bottom:12px}.result-count{color:#7b8795;font-size:12px}.empty-state{padding:36px 12px;text-align:center;color:#7b8795}.table-wrap{overflow:auto;max-height:calc(100vh - 430px);border:1px solid #e4e9f0;border-radius:7px}.history-table,.detail-table{width:max-content;min-width:100%;border-collapse:separate;border-spacing:0;font-variant-numeric:tabular-nums}.history-table th,.history-table td,.detail-table th,.detail-table td{padding:8px 9px;border-right:1px solid #edf0f4;border-bottom:1px solid #edf0f4;white-space:nowrap}.history-table th,.detail-table th{position:sticky;top:0;z-index:1;background:#f4f7fa;color:#475569;text-align:left;font-size:11px}.history-table tbody tr{cursor:pointer}.history-table tbody tr:hover{background:#f4faf9}.history-table tbody tr.selected{background:#e7f5f2}.history-table tfoot th,.history-table tfoot td{position:sticky;bottom:0;background:#eaf5f3;font-weight:800}.type-badge{display:inline-block;padding:3px 7px;border-radius:99px;font-size:10px;font-weight:800;letter-spacing:.03em}.type-badge.teal{background:#e3f5f1;color:#0b6d63}.type-badge.amber{background:#fff2d9;color:#946200}.type-badge.violet{background:#f1eaff;color:#6845a0}.type-badge.blue{background:#e7f0ff;color:#365a9c}.code-cell{font-weight:700;color:#334155}.numeric{text-align:right;font-variant-numeric:tabular-nums}.link-button{padding:0;border:0;background:none;color:#9a6700;text-decoration:underline;cursor:pointer}.selection-bar{flex-wrap:wrap;margin-top:12px;padding:11px 12px;border:1px solid #cfe5e0;border-radius:7px;background:#f2faf8}.selection-bar>div:first-child{display:grid;gap:3px}.selection-bar span{color:#637184;font-size:12px}.detail-panel{margin-top:16px;padding-top:15px;border-top:1px solid #e6ebf1}.detail-tabs{display:flex;gap:5px;overflow:auto;margin-bottom:10px;padding-bottom:5px}.detail-tabs button{padding:7px 10px;border:1px solid #d6dee8;border-radius:6px;background:#fff;color:#526175;white-space:nowrap;cursor:pointer}.detail-tabs button.active{border-color:#0f766e;background:#eaf7f5;color:#0b6d63;font-weight:800}.detail-wrap{max-height:260px}.detail-table td{font-size:12px}.empty-cell{text-align:center;color:#8793a1}.detail-footnote,.source-note{color:#788596;font-size:12px}.detail-footnote{margin:8px 0}.source-note{padding:0 3px 14px}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:16px;background:#10182870}.info-modal{width:min(520px,95vw);padding:18px;border-radius:12px;background:#fff;box-shadow:0 16px 60px #17212f40}.info-modal header{align-items:flex-start;margin-bottom:16px}.info-modal header .eyebrow{color:#0f766e}.info-modal dl{display:grid;grid-template-columns:115px 1fr;gap:8px;margin:0}.info-modal dt{color:#788596}.info-modal dd{margin:0;color:#253247;font-weight:700}.swr-modal-content p{color:#526175;line-height:1.6}@media(max-width:1080px){.filter-grid{grid-template-columns:repeat(2,minmax(240px,1fr))}.date-grid{grid-template-columns:1fr}.table-wrap{max-height:58vh}}@media(max-width:680px){.rt404-page{padding:16px}.page-header,.filter-heading,.section-heading{align-items:flex-start;flex-direction:column}.filter-grid{grid-template-columns:1fr}.filter-item{grid-template-columns:18px 118px minmax(100px,1fr)}.date-range{grid-template-columns:1fr}.option-row{align-items:flex-start;flex-direction:column;gap:8px}.selection-actions{flex-wrap:wrap}}
</style>
