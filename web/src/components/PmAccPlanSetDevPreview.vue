<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type Frequency = { no: string; name: string; kind: 0 | 1 | 2 | 3; period: number; fixed: string }
type Sop = { no: string; year: number; type: string; frequencyNo: string; frequencyName: string; pmSopNo: string }
type Accessory = { no: string; name: string; type: string; area: string }
type Plan = { serialNo: string; pmSerialNo: number; accNo: string; sopNo: string; frequencyNo: string; pmSopNo: string; date: string; creator: string; createDate: string }
type PlanLog = { accNo: string; sopNo: string; state: number; woNo: string; woDate: string }
type Fixture = { version: 1; nextSerial: number; plans: Plan[]; logs: PlanLog[] }
type Department = { no: string; name: string; holidays: string[] }
type Dialog = 'reexpand' | 'worktime' | 'workorders' | 'past' | 'empty' | 'print' | 'generate' | 'reset' | null

const props = withDefaults(defineProps<{ developmentPreview?: boolean; initialSopNo?: string; currentUserNo?: string }>(), { developmentPreview: false, initialSopNo: '', currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo?.trim()))
const currentUser = computed(() => props.currentUserNo?.trim() ?? '')
const storageKey = computed(() => 'ymes.dev.pm.acc-plan-set.v1:' + encodeURIComponent(currentUser.value))
let storageSnapshot: string | null = null
let storageReady = false

const frequencies: Frequency[] = [
  { no: 'FREQ-30D', name: '每 30 天', kind: 0, period: 30, fixed: '' },
  { no: 'FREQ-WEEK-MON', name: '每週一', kind: 1, period: 0, fixed: '1' },
  { no: 'FREQ-MONTH-15', name: '每月 15 日', kind: 2, period: 0, fixed: '15' },
  { no: 'FREQ-YEAR-1215', name: '每年 12 月 15 日', kind: 3, period: 0, fixed: '12/15' },
]
const sops: Sop[] = [
  { no: 'ACC-SOP-2026-VLV-01', year: 2026, type: 'VALVE', frequencyNo: 'FREQ-MONTH-15', frequencyName: '每月 15 日', pmSopNo: 'SOP-VLV-010' },
  { no: 'ACC-SOP-2026-SEN-02', year: 2026, type: 'SENSOR', frequencyNo: 'FREQ-WEEK-MON', frequencyName: '每週一', pmSopNo: 'SOP-SEN-020' },
  { no: 'ACC-SOP-2027-VLV-01', year: 2027, type: 'VALVE', frequencyNo: 'FREQ-30D', frequencyName: '每 30 天', pmSopNo: 'SOP-VLV-010' },
]
const accessoryCatalog: Accessory[] = [
  { no: 'ACC-V-1001', name: '冷卻水入口閥', type: 'VALVE', area: 'A1' },
  { no: 'ACC-V-1002', name: '主軸潤滑閥', type: 'VALVE', area: 'A1' },
  { no: 'ACC-V-1003', name: '清洗液控制閥', type: 'VALVE', area: 'A2' },
  { no: 'ACC-V-1004', name: '排氣切換閥', type: 'VALVE', area: 'A2' },
  { no: 'ACC-V-1005', name: '加熱迴路閥', type: 'VALVE', area: 'B1' },
  { no: 'ACC-V-1006', name: '冷媒旁通閥', type: 'VALVE', area: 'B1' },
  { no: 'ACC-S-2001', name: '主軸溫度感測器', type: 'SENSOR', area: 'A1' },
  { no: 'ACC-S-2002', name: '冷卻液壓力感測器', type: 'SENSOR', area: 'A2' },
  { no: 'ACC-S-2003', name: '油箱液位感測器', type: 'SENSOR', area: 'B1' },
]
const departments: Department[] = [
  { no: 'D010', name: '製造一課', holidays: ['2026-12-15', '2026-12-25', '2027-01-01'] },
  { no: 'D020', name: '設備課', holidays: ['2026-12-21', '2026-12-25', '2027-01-01'] },
  { no: 'D030', name: '製造二課', holidays: ['2026-12-08', '2026-12-25', '2027-01-01'] },
]

function seedFixture(): Fixture {
  const created = '2026-11-28 09:10:00'
  return {
    version: 1,
    nextSerial: 1,
    plans: [
      { serialNo: '261128-000000101', pmSerialNo: 1, accNo: 'ACC-V-1001', sopNo: 'ACC-SOP-2026-VLV-01', frequencyNo: 'FREQ-MONTH-15', pmSopNo: 'SOP-VLV-010', date: '2026-12-15', creator: 'E1048', createDate: created },
      { serialNo: '261128-000000102', pmSerialNo: 2, accNo: 'ACC-V-1001', sopNo: 'ACC-SOP-2026-VLV-01', frequencyNo: 'FREQ-MONTH-15', pmSopNo: 'SOP-VLV-010', date: '2027-01-15', creator: 'E1048', createDate: created },
      { serialNo: '261128-000000103', pmSerialNo: 1, accNo: 'ACC-V-1004', sopNo: 'ACC-SOP-2026-VLV-01', frequencyNo: 'FREQ-MONTH-15', pmSopNo: 'SOP-VLV-010', date: '2026-12-15', creator: 'E1048', createDate: created },
      { serialNo: '261128-000000201', pmSerialNo: 1, accNo: 'ACC-S-2001', sopNo: 'ACC-SOP-2026-SEN-02', frequencyNo: 'FREQ-WEEK-MON', pmSopNo: 'SOP-SEN-020', date: '2026-12-07', creator: 'E1048', createDate: created },
    ],
    logs: [
      { accNo: 'ACC-V-1005', sopNo: 'ACC-SOP-2026-VLV-01', state: 3, woNo: 'PMWO-260011', woDate: '2026-11-30' },
      { accNo: 'ACC-V-1002', sopNo: 'ACC-SOP-2026-VLV-01', state: 4, woNo: 'PMWO-260004', woDate: '2026-11-10' },
      { accNo: 'ACC-V-1003', sopNo: 'ACC-SOP-2026-VLV-01', state: 0, woNo: 'PMWO-260001', woDate: '2026-10-28' },
    ],
  }
}
function readFixture(): Fixture {
  storageSnapshot = null; storageReady = false
  if (!dev.value) return { version: 1, nextSerial: 1, plans: [], logs: [] }
  try {
    const raw = window.localStorage.getItem(storageKey.value); storageSnapshot = raw
    if (raw === null) { storageReady = true; return seedFixture() }
    const data = JSON.parse(raw) as Fixture | null
    const isPlan = (value: unknown): value is Plan => {
      if (!value || typeof value !== 'object') return false
      const row = value as Record<string, unknown>
      return ['serialNo','accNo','sopNo','frequencyNo','pmSopNo','date','creator','createDate'].every(key => typeof row[key] === 'string') && typeof row.pmSerialNo === 'number' && Number.isSafeInteger(row.pmSerialNo)
    }
    const isLog = (value: unknown): value is PlanLog => {
      if (!value || typeof value !== 'object') return false
      const row = value as Record<string, unknown>
      return ['accNo','sopNo','woNo','woDate'].every(key => typeof row[key] === 'string') && typeof row.state === 'number' && Number.isFinite(row.state)
    }
    if (data?.version === 1 && Number.isSafeInteger(data.nextSerial) && data.nextSerial > 0 && Array.isArray(data.plans) && data.plans.every(isPlan) && Array.isArray(data.logs) && data.logs.every(isLog)) { storageReady = true; return data }
  } catch { /* Keep unreadable DEV storage untouched. */ }
  return { version: 1, nextSerial: 1, plans: [], logs: [] }
}
function clone<T>(value: T): T { return JSON.parse(JSON.stringify(value)) as T }
function dateText(value: Date) { return value.getFullYear() + '-' + String(value.getMonth() + 1).padStart(2, '0') + '-' + String(value.getDate()).padStart(2, '0') }
function parseDate(value: string) {
  const parts = value.split('-').map(Number)
  return new Date(parts[0], parts[1] - 1, parts[2])
}
function validDate(value: string): boolean {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(value)) return false
  const date = parseDate(value)
  return Number.isFinite(date.getTime()) && dateText(date) === value
}
function addDays(value: Date, days: number) { return new Date(value.getFullYear(), value.getMonth(), value.getDate() + days) }
function addMonths(value: Date, months: number) {
  const target = new Date(value.getFullYear(), value.getMonth() + months, 1)
  const last = new Date(target.getFullYear(), target.getMonth() + 1, 0).getDate()
  return new Date(target.getFullYear(), target.getMonth(), Math.min(value.getDate(), last))
}
function dateLabel(value: string) { return value ? value.replaceAll('-', '/') : '—' }

const fixture = ref<Fixture>(readFixture())
const activeSopNo = ref(sops[0].no)
const unsupportedInitialSop = computed(() => Boolean(props.initialSopNo) && !sops.some(row => row.no === props.initialSopNo))
const launchDate = ref(dateText(new Date()))
const workTimeNo = ref('')
const unplannedSearch = ref('')
const plannedSearch = ref('')
const unplannedSelection = ref<string[]>([])
const plannedSelection = ref<string[]>([])
const selectedAccNos = ref<string[]>([])
const selectedListSelection = ref<string[]>([])
const generationSnapshot = ref('')
const pendingReexpand = ref<string[]>([])
const workTimeChecked = ref(false)
const workTimeWarnings = ref<string[]>([])
const workTimeAccepted = ref(false)
const dialog = ref<Dialog>(null)
const notice = ref(dev.value && !storageReady ? 'DEV 假資料無法讀取，原始內容未覆蓋。' : '')
const noticeKind = ref<'success' | 'error' | 'info'>(dev.value && !storageReady ? 'error' : 'info')
const lastResult = ref<{ accCount: number; deletedCount: number; createdCount: number; serials: string[] } | null>(null)

const activeSop = computed(() => sops.find((row) => row.no === activeSopNo.value) ?? sops[0])
const activeFrequency = computed(() => frequencies.find((row) => row.no === activeSop.value.frequencyNo) ?? frequencies[0])
const selectedDepartment = computed(() => departments.find((row) => row.no === workTimeNo.value) ?? null)
const selectedSet = computed(() => new Set(selectedAccNos.value))
const activePlans = computed(() => fixture.value.plans.filter((row) => row.sopNo === activeSop.value.no))
const activeAccessories = computed(() => accessoryCatalog.filter((row) => row.type === activeSop.value.type))
const hasPlan = (accNo: string) => activePlans.value.some((row) => row.accNo === accNo)
const unplannedRows = computed(() => activeAccessories.value.filter((row) => !selectedSet.value.has(row.no) && !hasPlan(row.no))
  .filter((row) => (row.no + ' ' + row.name + ' ' + row.area).toLowerCase().includes(unplannedSearch.value.trim().toLowerCase())))
const plannedRows = computed(() => activeAccessories.value.filter((row) => !selectedSet.value.has(row.no) && hasPlan(row.no))
  .filter((row) => (row.no + ' ' + row.name + ' ' + row.area).toLowerCase().includes(plannedSearch.value.trim().toLowerCase())))
const selectedRows = computed(() => activeAccessories.value.filter((row) => selectedSet.value.has(row.no)).sort((a, b) => a.no.localeCompare(b.no)))

function makeSchedule(sop: Sop, startText: string): string[] {
  if (!validDate(startText)) return []
  const frequency = frequencies.find((row) => row.no === sop.frequencyNo) ?? frequencies[0]
  const today = parseDate(dateText(new Date()))
  let start = parseDate(startText)
  if (start <= today) start = addDays(today, 1)
  const boundary = start.getTime()
  const end = new Date(sop.year + 1, 0, 1)
  const dates: string[] = []
  const add = (value: Date) => { if (value < end) dates.push(dateText(value)) }
  if (frequency.kind === 0) {
    if (frequency.period < 1) return []
    while (start < end && dates.length < 400) { add(start); start = addDays(start, frequency.period) }
  } else if (frequency.kind === 1) {
    const target = Number(frequency.fixed) % 7
    start = addDays(start, (target - start.getDay() + 7) % 7)
    while (start < end && dates.length < 100) { add(start); start = addDays(start, 7) }
  } else if (frequency.kind === 2) {
    if (frequency.fixed) {
      start = new Date(start.getFullYear(), start.getMonth(), Number(frequency.fixed))
      if (start.getTime() >= boundary) add(start)
    }
    while (true) {
      start = addMonths(start, 1)
      if (start >= end || dates.length >= 24) break
      add(start)
    }
  } else {
    if (frequency.fixed) {
      const parts = frequency.fixed.split('/').map(Number)
      start = new Date(start.getFullYear(), parts[0] - 1, parts[1])
    }
    if (start.getTime() >= boundary) add(start)
  }
  return dates
}
const generatedDates = computed(() => makeSchedule(activeSop.value, launchDate.value))
const previewDates = computed(() => generatedDates.value.slice(0, 10))
const matchingWorkOrders = computed(() => fixture.value.logs.filter((row) =>
  row.sopNo === activeSop.value.no && selectedSet.value.has(row.accNo) && [2, 3, 4].includes(row.state)))
const confirmDisabled = computed(() => selectedAccNos.value.length === 0
  || !validDate(launchDate.value)
  || parseDate(launchDate.value).getFullYear() !== activeSop.value.year
  || (workTimeChecked.value && workTimeWarnings.value.length > 0 && !workTimeAccepted.value))

function saveFixture(next: Fixture, message: string) {
  if (!dev.value) return false
  try {
    if (!storageReady || window.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error('invalid or stale storage')
    const raw = JSON.stringify(next); window.localStorage.setItem(storageKey.value, raw); storageSnapshot = raw
    fixture.value = next; notice.value = message; noticeKind.value = 'success'; return true
  } catch {
    notice.value = '瀏覽器無法保存或資料已在其他頁面變更；目前資料未更新。'
    noticeKind.value = 'error'; return false
  }
}
function resetContext() {
  fixture.value = readFixture(); activeSopNo.value = sops.some(row => row.no === props.initialSopNo) ? props.initialSopNo : sops[0].no; launchDate.value = dateText(new Date()); workTimeNo.value = ''
  unplannedSearch.value = ''; plannedSearch.value = ''; unplannedSelection.value = []; plannedSelection.value = []; selectedListSelection.value = []
  selectedAccNos.value = []; pendingReexpand.value = []; generationSnapshot.value = ''; dialog.value = null; lastResult.value = null; resetWorkTime()
  notice.value = dev.value && !storageReady ? 'DEV 假資料無法讀取，原始內容未覆蓋。' : ''; noticeKind.value = dev.value && !storageReady ? 'error' : 'info'
}
watch(() => [props.developmentPreview, props.currentUserNo] as const, resetContext, { flush: 'sync' })
watch(() => props.initialSopNo, value => {
  dialog.value = null; selectedAccNos.value = []; selectedListSelection.value = []; plannedSelection.value = []; unplannedSelection.value = []
  pendingReexpand.value = []; generationSnapshot.value = ''; lastResult.value = null; resetWorkTime()
  if (storageReady) { notice.value = ''; noticeKind.value = 'info' }
  if (value && sops.some(row => row.no === value)) activeSopNo.value = value
}, { immediate: true, flush: 'sync' })
watch(unplannedRows, rows => { const ids = new Set(rows.map(row => row.no)); unplannedSelection.value = unplannedSelection.value.filter(id => ids.has(id)) }, { flush: 'sync' })
watch(plannedRows, rows => { const ids = new Set(rows.map(row => row.no)); plannedSelection.value = plannedSelection.value.filter(id => ids.has(id)) }, { flush: 'sync' })
watch(selectedRows, rows => { const ids = new Set(rows.map(row => row.no)); selectedListSelection.value = selectedListSelection.value.filter(id => ids.has(id)) }, { flush: 'sync' })
watch(() => [activeSopNo.value, launchDate.value, workTimeNo.value, JSON.stringify(selectedAccNos.value)] as const, () => { resetWorkTime(); generationSnapshot.value = ''; lastResult.value = null }, { flush: 'sync' })
function resetWorkTime() {
  workTimeChecked.value = false
  workTimeWarnings.value = []
  workTimeAccepted.value = false
}
function changeSop() {
  selectedAccNos.value = []
  plannedSelection.value = []
  unplannedSelection.value = []
  resetWorkTime()
  notice.value = '已切換假 SOP；配件與活動計畫清單已重新分類。'
  noticeKind.value = 'info'
}
function addToSelected(ids: string[]) { if (!dev.value) return; const allowed = new Set(activeAccessories.value.map(row => row.no)); selectedAccNos.value = Array.from(new Set([...selectedAccNos.value, ...ids.filter(id => allowed.has(id))])).sort() }
function moveToSelected(list: 'unplanned' | 'planned') {
  if (!dev.value || dialog.value) return
  if (list === 'unplanned') {
    const visible = new Set(unplannedRows.value.map(row => row.no)); addToSelected(unplannedSelection.value.filter(id => visible.has(id))); unplannedSelection.value = []
  } else {
    const visible = new Set(plannedRows.value.map(row => row.no)); pendingReexpand.value = plannedSelection.value.filter(id => visible.has(id))
    if (pendingReexpand.value.length) dialog.value = 'reexpand'
  }
}
function confirmReexpand() {
  if (!dev.value || dialog.value !== 'reexpand' || pendingReexpand.value.some(id => !plannedRows.value.some(row => row.no === id))) { dialog.value = null; pendingReexpand.value = []; return }
  addToSelected(pendingReexpand.value)
  plannedSelection.value = []
  pendingReexpand.value = []
  dialog.value = null
}
function dismissDialog() {
  if (dialog.value === 'reexpand') {
    plannedSelection.value = []
    pendingReexpand.value = []
  }
  dialog.value = null
}
function toggleSelection(list: 'unplanned' | 'planned' | 'selected', accNo: string) {
  if (!dev.value || dialog.value) return
  const target = list === 'unplanned' ? unplannedSelection : list === 'planned' ? plannedSelection : selectedListSelection
  target.value = target.value.includes(accNo) ? target.value.filter((value) => value !== accNo) : [...target.value, accNo]
}
function findExact(list: 'unplanned' | 'planned') {
  const query = (list === 'unplanned' ? unplannedSearch.value : plannedSearch.value).trim().toLowerCase()
  const rows = list === 'unplanned' ? unplannedRows.value : plannedRows.value
  const found = rows.find((row) => row.no.toLowerCase() === query)
  if (!found) return
  if (list === 'unplanned') addToSelected([found.no])
  else {
    pendingReexpand.value = [found.no]
    dialog.value = 'reexpand'
  }
}
function returnSelected() { if (!dev.value || dialog.value) return; const remove = new Set(selectedListSelection.value); selectedAccNos.value = selectedAccNos.value.filter(id => !remove.has(id)); selectedListSelection.value = [] }
function checkWorkTime() {
  if (!selectedDepartment.value) {
    resetWorkTime()
    notice.value = '請選擇參照工作日曆。'
    noticeKind.value = 'error'
    return
  }
  const holidays = new Set(selectedDepartment.value.holidays)
  workTimeWarnings.value = generatedDates.value.filter((date) => {
    const weekday = parseDate(date).getDay()
    return weekday === 0 || weekday === 6 || holidays.has(date)
  })
  workTimeChecked.value = true
  workTimeAccepted.value = workTimeWarnings.value.length === 0
  if (workTimeWarnings.value.length) dialog.value = 'worktime'
  else {
    notice.value = 'DEV 假行事曆未找到非工作日排程。'
    noticeKind.value = 'success'
  }
}
function acceptWorkTime(accepted: boolean) {
  workTimeAccepted.value = accepted
  dialog.value = null
  notice.value = accepted ? '已確認仍要繼續；DEV 假行事曆列出的日期不會改變排程。' : '已停止本次工作日確認；改選行事曆後可重新檢查。'
  noticeKind.value = accepted ? 'info' : 'error'
}
const generationState = () => JSON.stringify([currentUser.value, activeSopNo.value, launchDate.value, workTimeNo.value, selectedAccNos.value, fixture.value, generatedDates.value, workTimeChecked.value, workTimeAccepted.value])
function generationCurrent(): boolean { return dev.value && !unsupportedInitialSop.value && Boolean(generationSnapshot.value) && generationSnapshot.value === generationState() }
function requestGenerate() {
  if (!dev.value || unsupportedInitialSop.value || dialog.value) return
  if (!selectedAccNos.value.length) {
    notice.value = '請先選擇至少一個配件。'
    noticeKind.value = 'error'
    return
  }
  if (!validDate(launchDate.value) || parseDate(launchDate.value).getFullYear() !== activeSop.value.year) {
    notice.value = 'Plan Launch Date 年度必須與 SOP 的 PM Year 相同。'
    noticeKind.value = 'error'
    return
  }
  if (new Set(selectedAccNos.value).size !== selectedAccNos.value.length || selectedRows.value.length !== selectedAccNos.value.length) { notice.value = '配件選取已變更，請重新選取。'; noticeKind.value = 'error'; return }
  generationSnapshot.value = generationState()
  if (matchingWorkOrders.value.length) {
    dialog.value = 'workorders'
    return
  }
  continueAfterWorkOrderPrompt()
}
function continueAfterWorkOrderPrompt() {
  if (!generationCurrent()) { dialog.value = null; notice.value = '條件或資料已變更，請重新確認。'; noticeKind.value = 'error'; return }
  if (parseDate(launchDate.value) < parseDate(dateText(new Date()))) {
    dialog.value = 'past'
    return
  }
  finishPreflight()
}
function finishPreflight() {
  if (!generationCurrent()) { dialog.value = null; notice.value = '條件或資料已變更，請重新確認。'; noticeKind.value = 'error'; return }
  if (!generatedDates.value.length) dialog.value = 'empty'
  else dialog.value = 'generate'
}
function applyGeneration() {
  if (!generationCurrent() || !['empty', 'generate'].includes(dialog.value ?? '') || !validDate(launchDate.value) || parseDate(launchDate.value).getFullYear() !== activeSop.value.year || new Set(selectedAccNos.value).size !== selectedAccNos.value.length || selectedRows.value.length !== selectedAccNos.value.length) { dialog.value = null; notice.value = '條件或資料已變更，請重新確認。'; noticeKind.value = 'error'; return }
  const next = clone(fixture.value)
  const targets = new Set(selectedAccNos.value)
  const deletedCount = next.plans.filter((row) => row.sopNo === activeSop.value.no && targets.has(row.accNo)).length
  next.plans = next.plans.filter((row) => !(row.sopNo === activeSop.value.no && targets.has(row.accNo)))
  const now = new Date()
  const prefix = dateText(now).slice(2).replaceAll('-', '')
  const serials: string[] = []
  const existingSerials = new Set(fixture.value.plans.map(row => row.serialNo))
  if (existingSerials.size !== fixture.value.plans.length || new Set(generatedDates.value).size !== generatedDates.value.length) { dialog.value = null; notice.value = '計畫序號或日期重複，未更新。'; noticeKind.value = 'error'; return }
  const total = selectedAccNos.value.length * generatedDates.value.length
  if (!Number.isSafeInteger(next.nextSerial + total) || Array.from({ length: total }, (_, i) => prefix + '-' + String(next.nextSerial + i).padStart(9, '0')).some(id => existingSerials.has(id))) { dialog.value = null; notice.value = '計畫序號重複或超出範圍，未更新。'; noticeKind.value = 'error'; return }
  for (const accNo of selectedAccNos.value) {
    generatedDates.value.forEach((date, index) => {
      const serialNo = prefix + '-' + String(next.nextSerial).padStart(9, '0')
      next.nextSerial += 1
      serials.push(serialNo)
      next.plans.push({
        serialNo,
        pmSerialNo: index + 1,
        accNo,
        sopNo: activeSop.value.no,
        frequencyNo: activeSop.value.frequencyNo,
        pmSopNo: activeSop.value.pmSopNo,
        date,
        creator: currentUser.value,
        createDate: dateText(now) + ' ' + now.toTimeString().slice(0, 8),
      })
    })
  }
  const result = { accCount: selectedAccNos.value.length, deletedCount, createdCount: serials.length, serials: serials.slice(0, 5) }
  const message = '已模擬 ' + selectedAccNos.value.length + ' 個配件：覆蓋 ' + deletedCount + ' 筆活動計畫，新增 ' + serials.length + ' 筆。'
  if (!saveFixture(next, message)) { dialog.value = null; return }
  selectedAccNos.value = []
  plannedSelection.value = []
  unplannedSelection.value = []
  pendingReexpand.value = []
  dialog.value = null
  lastResult.value = result
}
function confirmWorkOrders(continueAnyway: boolean) {
  dialog.value = null
  if (continueAnyway) continueAfterWorkOrderPrompt()
  else {
    notice.value = '已取消重新展計畫；假資料未變更。'
    noticeKind.value = 'info'
  }
}
function confirmPastStart(continueAnyway: boolean) {
  dialog.value = null
  if (continueAnyway) finishPreflight()
  else {
    notice.value = '已取消較早起始日排程；假資料未變更。'
    noticeKind.value = 'info'
  }
}
function confirmEmptyPlan(clearOld: boolean) {
  if (clearOld) applyGeneration()
  else {
    dialog.value = null
    notice.value = '排程無日期；DEV 保留原活動計畫。'
    noticeKind.value = 'info'
  }
}
function exportReport() {
  if (!workTimeWarnings.value.length) return
  const lines = ['PM_ACCPLANSET ' + activeSop.value.no, 'Work Time: ' + (selectedDepartment.value?.no ?? ''), ...workTimeWarnings.value]
  const url = URL.createObjectURL(new Blob([lines.join('\r\n')], { type: 'text/plain;charset=utf-8' }))
  const anchor = document.createElement('a')
  anchor.href = url
  anchor.download = activeSop.value.no + '-worktime-preview.txt'
  anchor.click()
  URL.revokeObjectURL(url)
}
function resetDevData() {
  if (!dev.value || dialog.value !== 'reset') return
  try {
    if (!storageReady || window.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error('invalid or stale storage')
    window.localStorage.removeItem(storageKey.value); storageSnapshot = null; fixture.value = seedFixture()
    activeSopNo.value = sops.some(row => row.no === props.initialSopNo) ? props.initialSopNo : sops[0].no; launchDate.value = dateText(new Date()); workTimeNo.value = ''
    selectedAccNos.value = []; selectedListSelection.value = []; plannedSelection.value = []; unplannedSelection.value = []; lastResult.value = null
    resetWorkTime(); dialog.value = null; notice.value = '已重設本頁 DEV 假資料。'; noticeKind.value = 'success'
  } catch { dialog.value = null; notice.value = 'DEV 假資料無法重設或已在其他頁面變更，原內容未覆蓋。'; noticeKind.value = 'error' }
}

</script>

<template>
  <main v-if="dev && !unsupportedInitialSop" class="acc-plan-set-page">
    <div :inert="Boolean(dialog)">
    <header class="page-head">
      <div><p class="eyebrow">PM_ACCPLANSET · DEV PREVIEW</p><h1>PM_ACC 保養計畫設定</h1><p>依 PM_ACC SOP、年度頻率與所選配件展開活動保養日期。</p></div>
      <div class="head-actions"><span class="dev-tag">隔離 localStorage 假資料</span><button class="quiet" @click="dialog = 'reset'">重設假資料</button><button class="quiet" @click="emit('close')">返回</button></div>
    </header>

    <aside class="source-warning"><b>來源 Service 路徑需核實</b><span>產生計畫明確呼叫 THEIL.wsPM.UpdACCMaintenancePlan；工作日檢查呼叫未限定 THEIL 的 wsPM.CheckPlanWithWorkTime。THEIL／標準版本的日期產生與非工作日篩選不同，且 Upd 不接收工作日類別。本頁用本機假行事曆預覽，不代表部署端結果。</span></aside>

    <section class="panel config-panel">
      <div class="section-head"><div><p class="eyebrow">SOP CONFIGURATION</p><h2>保養計畫條件</h2></div><span class="meta-pill">{{ activeSop.year }} 年度 · {{ activeSop.type }}</span></div>
      <div class="config-grid">
        <label class="wide-field">PM_ACC SOP No<select v-model="activeSopNo" @change="changeSop"><option v-for="row in sops" :key="row.no" :value="row.no">{{ row.no }} · {{ row.type }}</option></select></label>
        <label>PM Year<input :value="activeSop.year" readonly></label>
        <label>Frequency<input :value="activeSop.frequencyName" readonly></label>
        <label>PM SOP No<input :value="activeSop.pmSopNo" readonly></label>
        <label>Plan Launch Date<input v-model="launchDate" type="date"></label>
        <label>Reference Work Time<select v-model="workTimeNo" @change="checkWorkTime"><option value="">選擇部門工作日曆</option><option v-for="row in departments" :key="row.no" :value="row.no">{{ row.no }} · {{ row.name }}</option></select></label>
        <button class="quiet check-button" @click="checkWorkTime">檢查工作日曆</button>
      </div>
      <div class="config-meta"><span>週期：{{ activeFrequency.name }}</span><span>年度：{{ activeSop.year }}/01/01–{{ activeSop.year }}/12/31</span><span>{{ selectedAccNos.length }} 個配件待展計畫</span></div>
      <p v-if="notice" class="notice" :class="noticeKind" role="status">{{ notice }}</p>
    </section>

    <section class="selection-grid">
      <section class="panel list-panel">
        <header class="list-head"><div><p class="eyebrow">NOT PLANNED</p><h2>尚未展計畫</h2></div><span class="count-pill">{{ unplannedRows.length }}</span></header>
        <div class="list-search"><input v-model="unplannedSearch" placeholder="篩選或輸入配件編號" @keyup.enter="findExact('unplanned')"><button class="quiet" @click="findExact('unplanned')">精確加入</button></div>
        <div class="accessory-list">
          <label v-for="row in unplannedRows" :key="row.no" class="accessory-row" @dblclick.prevent="addToSelected([row.no])"><input type="checkbox" :checked="unplannedSelection.includes(row.no)" @change="toggleSelection('unplanned', row.no)"><span class="acc-avatar">{{ row.area }}</span><span class="acc-copy"><b>{{ row.no }}</b><small>{{ row.name }}</small></span></label>
          <div v-if="unplannedRows.length === 0" class="empty-list">目前沒有符合條件的未展配件。</div>
        </div>
        <footer class="list-footer"><span>按 Enter 可精確搜尋並加入。</span><button class="primary" :disabled="unplannedSelection.length === 0" @click="moveToSelected('unplanned')">加入所選 →</button></footer>
      </section>

      <section class="panel list-panel">
        <header class="list-head"><div><p class="eyebrow">ALREADY PLANNED</p><h2>已有活動計畫</h2></div><span class="count-pill amber">{{ plannedRows.length }}</span></header>
        <div class="list-search"><input v-model="plannedSearch" placeholder="篩選或輸入配件編號" @keyup.enter="findExact('planned')"><button class="quiet" @click="findExact('planned')">精確加入</button></div>
        <div class="accessory-list">
          <label v-for="row in plannedRows" :key="row.no" class="accessory-row planned-row" @dblclick.prevent="plannedSelection = [row.no]; moveToSelected('planned')"><input type="checkbox" :checked="plannedSelection.includes(row.no)" @change="toggleSelection('planned', row.no)"><span class="acc-avatar amber-avatar">{{ row.area }}</span><span class="acc-copy"><b>{{ row.no }}</b><small>{{ row.name }}</small></span><span class="row-count">{{ activePlans.filter((plan) => plan.accNo === row.no).length }} 筆</span></label>
          <div v-if="plannedRows.length === 0" class="empty-list">目前沒有符合條件的既有計畫。</div>
        </div>
        <footer class="list-footer"><span>重新展計畫會替換該配件此 SOP 的活動列。</span><button class="quiet" :disabled="plannedSelection.length === 0" @click="moveToSelected('planned')">重新展計畫 →</button></footer>
      </section>

      <section class="panel list-panel selected-panel">
        <header class="list-head"><div><p class="eyebrow">SELECTED FOR GENERATION</p><h2>本次選取配件</h2></div><span class="count-pill blue">{{ selectedRows.length }}</span></header>
        <div class="selected-hint">來源清單按配件編號排序並允許多選。</div>
        <div class="accessory-list">
          <label v-for="row in selectedRows" :key="row.no" class="accessory-row"><input type="checkbox" :checked="selectedListSelection.includes(row.no)" @change="toggleSelection('selected', row.no)"><span class="acc-avatar blue-avatar">{{ row.area }}</span><span class="acc-copy"><b>{{ row.no }}</b><small>{{ row.name }}</small></span><span v-if="hasPlan(row.no)" class="row-count amber-text">重展</span></label>
          <div v-if="selectedRows.length === 0" class="empty-list">從左側加入配件，準備展開計畫。</div>
        </div>
        <footer class="list-footer"><span>取消選取會回到原本清單。</span><button class="quiet" :disabled="selectedListSelection.length === 0" @click="returnSelected">移回清單</button></footer>
      </section>
    </section>

    <section class="bottom-grid">
      <section class="panel schedule-panel">
        <header class="section-head"><div><p class="eyebrow">LOCAL SCHEDULE PREVIEW</p><h2>假資料日期預覽</h2></div><span class="count-pill">{{ generatedDates.length }} 次</span></header>
        <div class="schedule-summary"><span><b>{{ activeFrequency.name }}</b></span><span>起始 {{ dateLabel(launchDate) }}</span><span>到 {{ activeSop.year }}/12/31</span></div>
        <div v-if="previewDates.length" class="date-chips"><span v-for="(date, index) in previewDates" :key="date" class="date-chip"><small>{{ String(index + 1).padStart(2, '0') }}</small>{{ dateLabel(date) }}</span><span v-if="generatedDates.length > previewDates.length" class="more-dates">另有 {{ generatedDates.length - previewDates.length }} 次</span></div>
        <div v-else class="empty-state">此起始日與頻率在所選年度內沒有假排程日期。</div>
        <p class="source-footnote">預覽依來源 GenACCMaintenancePlan 的週期規則做本機近似。實際工作日驗證由另一個 wsPM 路徑執行。</p>
      </section>
      <section class="panel worktime-panel">
        <header class="section-head"><div><p class="eyebrow">WORK TIME CHECK</p><h2>非工作日排程提醒</h2></div><div class="worktime-actions"><button class="quiet" :disabled="!workTimeWarnings.length" @click="exportReport">Save 假報表</button><button class="quiet" :disabled="!workTimeWarnings.length" @click="dialog = 'print'">Print 預覽</button></div></header>
        <div v-if="!workTimeChecked" class="empty-state compact">選擇部門工作日曆或按「檢查工作日曆」。</div>
        <div v-else-if="workTimeWarnings.length" class="warning-list"><div class="warning-summary"><b>{{ selectedDepartment?.name }}</b><span>{{ workTimeWarnings.length }} 個日期落在假行事曆非工作日</span><em :class="{ accepted: workTimeAccepted }">{{ workTimeAccepted ? '已確認繼續' : '尚未確認' }}</em></div><div class="warning-dates"><span v-for="date in workTimeWarnings" :key="date"><b>{{ dateLabel(date) }}</b><small>{{ activeSop.frequencyName }}</small></span></div></div>
        <div v-else class="clear-state">假資料工作日曆沒有找到非工作日排程。</div>
        <p class="source-footnote">來源 Checker 沒有收到 PlanLaunchDate 或所選配件；DEV 警示依當前假排程做簡化。</p>
      </section>
    </section>

    <section v-if="lastResult" class="result-banner"><span class="result-icon">✓</span><div><b>已更新 DEV 計畫</b><p>{{ lastResult.accCount }} 個配件 · 舊活動列 {{ lastResult.deletedCount }} 筆 · 新增 {{ lastResult.createdCount }} 筆</p></div><span v-if="lastResult.serials.length" class="serial-preview">SerialNo {{ lastResult.serials.join(' · ') }}<template v-if="lastResult.createdCount > lastResult.serials.length"> …</template></span></section>

    <footer class="page-footer"><span>只寫本機假資料；未呼叫 Service、資料庫或 Windows Print。</span><div><button class="quiet" @click="emit('close')">取消</button><button class="primary" :disabled="confirmDisabled" @click="requestGenerate">Confirm · 展開活動計畫</button></div></footer>

    </div>
    <div v-if="dialog" class="overlay" @click.self="dismissDialog">
      <section v-if="dialog === 'reexpand'" class="dialog small-dialog" role="alertdialog" aria-modal="true" aria-labelledby="reexpand-title">
        <header class="dialog-head"><div><p class="eyebrow">已有活動計畫</p><h2 id="reexpand-title">重新展開這些配件？</h2></div><button class="quiet" @click="dismissDialog">×</button></header>
        <div class="dialog-body"><p>來源 Core 會先刪除所選配件此 SOP 的活動計畫，再依目前頻率建立新日期；舊活動列不會自動搬進 Log。</p><div class="dialog-chip-list"><span v-for="no in pendingReexpand" :key="no">{{ no }}</span></div></div>
        <footer class="dialog-foot"><button class="quiet" @click="dismissDialog">取消重展</button><button class="primary" @click="confirmReexpand">確認加入</button></footer>
      </section>
      <section v-else-if="dialog === 'worktime'" class="dialog" role="alertdialog" aria-modal="true" aria-labelledby="worktime-title">
        <header class="dialog-head"><div><p class="eyebrow">假行事曆提醒</p><h2 id="worktime-title">部分排程落在非工作日</h2></div><button class="quiet" @click="acceptWorkTime(false)">×</button></header>
        <div class="dialog-body"><p>本機假行事曆找到 {{ workTimeWarnings.length }} 個日期。來源會詢問是否繼續；DEV 清單不代表正式 wsPM 的工作日判斷。</p><div class="warning-dates dialog-dates"><span v-for="date in workTimeWarnings.slice(0, 8)" :key="date"><b>{{ dateLabel(date) }}</b><small>{{ activeSop.frequencyName }}</small></span></div></div>
        <footer class="dialog-foot"><button class="quiet" @click="acceptWorkTime(false)">停止／取消確認</button><button class="primary" @click="acceptWorkTime(true)">仍要繼續</button></footer>
      </section>
      <section v-else-if="dialog === 'workorders'" class="dialog small-dialog" role="alertdialog" aria-modal="true" aria-labelledby="wo-title">
        <header class="dialog-head"><div><p class="eyebrow">ExecuteState 2 / 3 / 4</p><h2 id="wo-title">已存在保養工單</h2></div><button class="quiet" @click="confirmWorkOrders(false)">×</button></header>
        <div class="dialog-body"><p>所選配件已有已開立、執行中或完成的保養工單。來源預設選「否」，可決定是否仍要重新展計畫。</p><div class="wo-list"><span v-for="row in matchingWorkOrders" :key="row.woNo"><b>{{ row.accNo }}</b><small>{{ row.woNo }} · ExecuteState {{ row.state }} · {{ dateLabel(row.woDate) }}</small></span></div></div>
        <footer class="dialog-foot"><button class="quiet" @click="confirmWorkOrders(false)">否，返回</button><button class="primary" @click="confirmWorkOrders(true)">是，繼續</button></footer>
      </section>
      <section v-else-if="dialog === 'past'" class="dialog small-dialog" role="alertdialog" aria-modal="true" aria-labelledby="past-title">
        <header class="dialog-head"><div><p class="eyebrow">較早的起始日期</p><h2 id="past-title">從現在起展開計畫？</h2></div></header>
        <div class="dialog-body"><p>Plan Launch Date {{ dateLabel(launchDate) }} 早於今天。來源詢問是否繼續，過去日期會從明天開始排程。</p></div>
        <footer class="dialog-foot"><button class="quiet" @click="confirmPastStart(false)">否，取消</button><button class="primary" @click="confirmPastStart(true)">是，繼續</button></footer>
      </section>
      <section v-else-if="dialog === 'empty'" class="dialog small-dialog" role="alertdialog" aria-modal="true" aria-labelledby="empty-title">
        <header class="dialog-head"><div><p class="eyebrow">沒有產生日期</p><h2 id="empty-title">這次排程是空的</h2></div></header>
        <div class="dialog-body"><p>來源 Core 仍會對所選配件加入 DELETE，再以零筆日期完成呼叫；既有活動計畫可能因此被清空。DEV 要求明確確認。</p></div>
        <footer class="dialog-foot"><button class="quiet" @click="confirmEmptyPlan(false)">保留舊計畫</button><button class="danger" @click="confirmEmptyPlan(true)">模擬覆蓋成空計畫</button></footer>
      </section>
      <section v-else-if="dialog === 'generate'" class="dialog small-dialog" role="alertdialog" aria-modal="true"><header class="dialog-head"><h2>確認展開計畫</h2></header><div class="dialog-body"><p>SOP {{ activeSop.no }}、起始日 {{ launchDate }}；{{ generatedDates.length }} 個日期將作用於以下配件，並覆蓋這些配件此 SOP 的合成活動列。</p><div class="dialog-chip-list"><span v-for="no in selectedAccNos" :key="no">{{ no }}</span></div></div><footer class="dialog-foot"><button class="quiet" @click="dialog = null">取消</button><button class="primary" @click="applyGeneration">確認展開</button></footer></section>
      <section v-else-if="dialog === 'reset'" class="dialog small-dialog" role="alertdialog" aria-modal="true"><header class="dialog-head"><h2>確認重設 DEV 假資料？</h2></header><div class="dialog-body"><p>只會移除目前使用者本頁的合成資料。</p></div><footer class="dialog-foot"><button class="quiet" @click="dialog = null">取消</button><button class="danger" @click="resetDevData">確認重設</button></footer></section>
      <section v-else-if="dialog === 'print'" class="dialog" role="dialog" aria-modal="true" aria-labelledby="print-title">
        <header class="dialog-head"><div><p class="eyebrow">DEV REPORT</p><h2 id="print-title">非工作日清單預覽</h2></div><button class="quiet" @click="dialog = null">×</button></header>
        <div class="dialog-body"><p>{{ activeSop.no }} · {{ selectedDepartment?.no }} {{ selectedDepartment?.name }}</p><div class="report-preview"><p v-for="(date, index) in workTimeWarnings" :key="date">{{ index + 1 }}. {{ dateLabel(date) }}　{{ activeSop.frequencyName }}</p></div></div>
        <footer class="dialog-foot"><span>DEV 僅顯示預覽，不呼叫 Windows Print。</span><button class="quiet" @click="dialog = null">關閉</button></footer>
      </section>
    </div>
  </main>
  <main v-else class="disabled-preview">{{ dev && unsupportedInitialSop ? '傳入的 SOP 不在本頁 DEV 假資料中，無法開啟計畫設定。' : 'PM_ACC 保養計畫設定僅提供 Vite DEV 假資料預覽。' }}</main>
</template>

<style scoped>
.acc-plan-set-page{height:100%;min-height:0;overflow:auto;padding:22px;background:#f3f6fa;color:#172437;font:13px/1.45 "Segoe UI",Arial,sans-serif}.page-head,.section-head,.list-head,.list-footer,.dialog-head,.dialog-foot{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-head{margin-bottom:14px}.page-head h1,.section-head h2,.list-head h2,.dialog-head h2{margin:0;color:#152338}.page-head h1{font-size:24px}.page-head p{margin:5px 0 0;color:#69778a}.eyebrow{margin:0 0 3px;color:#3978b7;font-size:10px;font-weight:800;letter-spacing:.08em}.head-actions{display:flex;align-items:center;gap:8px}.dev-tag,.meta-pill,.count-pill{padding:5px 9px;border-radius:999px;background:#e0f2fe;color:#075985;font-size:10px;font-weight:800;white-space:nowrap}.panel{min-width:0;margin-bottom:13px;padding:15px 16px;border:1px solid #dfe6ef;border-radius:12px;background:#fff;box-shadow:0 2px 8px #1523380a}.source-warning{display:flex;align-items:flex-start;gap:10px;margin-bottom:13px;padding:11px 13px;border:1px solid #f5d08a;border-radius:9px;background:#fff8e7;color:#7a5412}.source-warning b{white-space:nowrap}.section-head{margin-bottom:12px}.section-head h2,.list-head h2{font-size:16px}.config-grid{display:grid;grid-template-columns:repeat(4,minmax(130px,1fr));gap:11px;align-items:end}.config-grid label{display:grid;gap:5px;color:#536278;font-size:11px;font-weight:700}.config-grid input,.config-grid select,.list-search input{width:100%;height:35px;padding:0 9px;border:1px solid #d4dde8;border-radius:7px;background:#fff;color:#1f2937;font:inherit}.config-grid input[readonly]{background:#f5f7fa;color:#526178}.wide-field{grid-column:span 2}.check-button{width:100%}.config-meta{display:flex;flex-wrap:wrap;gap:16px;margin-top:12px;color:#607087;font-size:10px}.notice{margin:12px 0 0;padding:9px 11px;border-radius:8px}.notice.success{background:#ecfdf3;color:#17643b}.notice.error{background:#fff1f0;color:#a12c28}.notice.info{background:#eff6ff;color:#2d5c91}.selection-grid{display:grid;grid-template-columns:1fr 1fr 1fr;gap:12px;align-items:stretch}.list-panel{display:flex;flex-direction:column;min-height:365px}.list-head{margin-bottom:12px}.count-pill.amber{background:#fff2df;color:#925819}.count-pill.blue{background:#e8f1ff;color:#295e9a}.list-search{display:flex;gap:7px;margin-bottom:8px}.list-search input{min-width:0}.accessory-list{display:grid;align-content:start;gap:5px;min-height:225px;max-height:310px;overflow:auto;padding:2px}.accessory-row{display:flex;align-items:center;gap:9px;min-width:0;padding:8px;border:1px solid #e5eaf1;border-radius:8px;background:#fff;cursor:pointer}.accessory-row:hover{border-color:#a5c2e2;background:#f8fbff}.accessory-row input{width:15px;height:15px;margin:0;accent-color:#27649f}.acc-avatar{display:grid;place-items:center;flex:0 0 30px;height:30px;border-radius:8px;background:#eef5fd;color:#356b9f;font-size:9px;font-weight:800}.amber-avatar{background:#fff4e7;color:#92602a}.blue-avatar{background:#eaf1ff;color:#3e63a2}.acc-copy{display:grid;min-width:0;flex:1;gap:2px}.acc-copy b{overflow:hidden;color:#334155;font-family:Consolas,monospace;font-size:10px;text-overflow:ellipsis;white-space:nowrap}.acc-copy small{overflow:hidden;color:#718096;font-size:10px;text-overflow:ellipsis;white-space:nowrap}.row-count{padding:3px 6px;border-radius:999px;background:#fff2df;color:#905b1c;font-size:9px;white-space:nowrap}.amber-text{font-weight:800}.list-footer{margin-top:auto;padding-top:11px;color:#77859a;font-size:10px}.list-footer>span{min-width:0}.planned-row{background:#fffdfa}.empty-list,.empty-state{display:grid;place-items:center;min-height:100px;padding:16px;color:#8290a4;text-align:center;font-size:11px}.empty-state.compact{min-height:82px}.selected-hint{min-height:41px;margin-bottom:7px;color:#68778e;font-size:10px}.bottom-grid{display:grid;grid-template-columns:1fr 1.15fr;gap:12px;align-items:stretch}.schedule-summary{display:flex;flex-wrap:wrap;gap:13px;color:#627188;font-size:10px}.schedule-summary b{color:#334155}.date-chips{display:flex;flex-wrap:wrap;gap:6px;margin-top:12px}.date-chip{display:flex;align-items:center;gap:5px;padding:5px 7px;border:1px solid #e2e9f1;border-radius:7px;background:#fbfcfe;color:#52647b;font-size:10px}.date-chip small{color:#8997a8;font-size:9px}.more-dates{align-self:center;color:#738196;font-size:10px}.source-footnote{margin:12px 0 0;padding:9px 10px;border-left:3px solid #e3ae56;background:#fff9ec;color:#80612e;font-size:10px}.worktime-actions{display:flex;gap:6px}.warning-summary{display:flex;align-items:center;gap:10px;padding:9px 10px;border-radius:8px;background:#fff6e8;color:#74501f;font-size:10px}.warning-summary b{color:#583b17}.warning-summary em{margin-left:auto;color:#9a422e;font-size:9px;font-style:normal;font-weight:800}.warning-summary em.accepted{color:#17643b}.warning-dates{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:6px;max-height:190px;overflow:auto;margin-top:8px}.warning-dates>span{display:grid;gap:2px;padding:7px;border:1px solid #f2dec1;border-radius:7px;background:#fffdfa;color:#674c29;font-size:10px}.warning-dates small{color:#8c7a61;font-size:9px}.clear-state{padding:22px 10px;color:#17643b;text-align:center;font-size:11px}.result-banner{display:flex;align-items:center;gap:11px;margin:0 0 13px;padding:12px 14px;border:1px solid #b9e4cb;border-radius:10px;background:#f0fdf4;color:#17643b}.result-icon{display:grid;place-items:center;width:27px;height:27px;border-radius:50%;background:#d9f5e4;font-weight:900}.result-banner p{margin:3px 0 0;color:#527660;font-size:10px}.serial-preview{margin-left:auto;color:#5d7665;font-family:Consolas,monospace;font-size:9px;text-align:right}.page-footer{position:sticky;bottom:0;z-index:2;display:flex;align-items:center;justify-content:space-between;gap:12px;margin:0 -22px;padding:12px 22px;border-top:1px solid #dce4ed;background:#f7f9fcf2;backdrop-filter:blur(8px);color:#718096;font-size:10px}.page-footer>span{max-width:60%}.page-footer>div{display:flex;gap:8px}.overlay{position:fixed;inset:0;z-index:1200;display:grid;place-items:center;padding:18px;background:#0b152966}.dialog{width:min(520px,100%);max-height:min(86vh,720px);overflow:auto;border:1px solid #dbe3ed;border-radius:13px;background:#fff;box-shadow:0 24px 64px #0b152940}.small-dialog{width:min(450px,100%)}.dialog-head{position:sticky;top:0;padding:15px 17px;border-bottom:1px solid #e7edf4;background:#fff}.dialog-head h2{font-size:18px}.dialog-body{display:grid;gap:12px;padding:16px 18px;color:#526178;font-size:12px}.dialog-body p{margin:0}.dialog-foot{padding:12px 17px;border-top:1px solid #e7edf4;color:#77859a;font-size:10px}.dialog-chip-list,.wo-list{display:grid;gap:6px}.dialog-chip-list span,.wo-list span{display:grid;gap:3px;padding:8px;border:1px solid #e3e9f0;border-radius:7px;background:#fafcff;color:#34465c;font-size:10px}.wo-list small{color:#738196}.dialog-dates{max-height:200px}.report-preview{max-height:300px;overflow:auto;padding:10px;border:1px solid #e4eaf1;border-radius:8px;background:#f8fafc}.report-preview p{padding:6px;border-bottom:1px solid #e5eaf0;color:#43536a;font-family:Consolas,monospace;font-size:10px}.danger{border:1px solid #b53b35;background:#b53b35;color:#fff}.primary,.quiet,.danger{min-height:34px;padding:0 12px;border-radius:7px;font:inherit;font-weight:700;cursor:pointer}.primary{border:1px solid #2563a6;background:#2563a6;color:#fff}.primary:hover{background:#1c4f87}.quiet{border:1px solid #d7e0ea;background:#fff;color:#394b62}.quiet:hover{background:#f5f8fb}.danger:hover{background:#922d28}.primary:disabled,.quiet:disabled,.danger:disabled{opacity:.45;cursor:not-allowed}.disabled-preview{padding:20px;color:#596579}
@media(max-width:1180px){.selection-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.selected-panel{grid-column:1/-1}.accessory-list{max-height:270px}}
@media(max-width:900px){.selection-grid,.bottom-grid{grid-template-columns:1fr}.selected-panel{grid-column:auto}.config-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.list-panel{min-height:320px}}
@media(max-width:620px){.acc-plan-set-page{padding:13px}.page-head{align-items:flex-start;flex-direction:column}.head-actions{flex-wrap:wrap}.config-grid{grid-template-columns:1fr 1fr}.wide-field{grid-column:1/-1}.meta-pill{white-space:normal}.list-footer,.page-footer{align-items:flex-start;flex-direction:column}.page-footer{margin:0 -13px;padding:12px 13px}.page-footer>span{max-width:100%}.page-footer>div{width:100%}.page-footer button{flex:1}.warning-summary{align-items:flex-start;flex-wrap:wrap}.warning-summary em{margin-left:0}.section-head{align-items:flex-start}.worktime-actions{flex-direction:column}.date-chips{gap:4px}}
</style>
