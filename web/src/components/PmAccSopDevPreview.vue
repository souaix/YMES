<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type Sop = {
  no: string
  year: number
  equipmentType: string
  frequencyNo: string
  pmsopNo: string
  hurryTime: number | ''
  overDueTime: number | ''
  beforeDay: number | ''
  autoCreateWo: boolean
  createAndReleaseWo: boolean
  lockEquipment: boolean
  equipmentState: string
  autoEmail: boolean
  toleranceQty: number
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  description: string
  dataStamp: number
}
type Plan = {
  serialNo: string
  sopNo: string
  equipmentNo: string
  date: string
  state: number
  pmSerialNo?: number
  frequencyNo?: string
  pmsopNo?: string
  creator?: string
  createDate?: string
  reviser?: string
  reviseDate?: string
}
type PlanLog = { serialNo: string; sopNo: string; equipmentNo: string; date: string; executeState: number; logCreator: string; logDate: string }
type Fixture = { version: 1; nextNo: number; rows: Sop[]; plans: Plan[]; logs: PlanLog[] }
type DefinitionMode = 'add' | 'edit' | 'copy'
type Dialog = 'definition' | 'delete' | 'plan' | 'plan-adjust' | 'reset' | null

// DEV fixture guard only; the production schema/key contract is still unknown.
function uniquePlanSerials(plans: Plan[]): boolean {
  const seen = new Set<string>()
  for (const row of plans) {
    if (!row.serialNo.trim() || seen.has(row.serialNo)) return false
    seen.add(row.serialNo)
  }
  return true
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; initialSopNo?: string; currentUserNo?: string }>(), {
  developmentPreview: false,
  initialSopNo: '',
  currentUserNo: '',
})
const emit = defineEmits<{
  close: []
  openPlanSet: [sopNo: string]
  openBatchCopy: []
}>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo?.trim()))
const currentUser = computed(() => props.currentUserNo?.trim() ?? '')
const storageKey = computed(() => 'ymes.dev.pm.acc-sop-basis.v1:' + encodeURIComponent(currentUser.value))
let storageSnapshot: string | null = null
let storageReady = false

const typeOptions = [
  { value: 'VALVE', label: 'VALVE · 閥件' },
  { value: 'SENSOR', label: 'SENSOR · 感測器' },
  { value: 'PUMP', label: 'PUMP · 泵浦' },
]
const yearOptions = [2026, 2027, 2028]
const frequencyOptions = [
  { value: 'FREQ-30D', label: '每 30 天' },
  { value: 'FREQ-WEEK-MON', label: '每週一' },
  { value: 'FREQ-MONTH-15', label: '每月 15 日' },
  { value: 'FREQ-YEAR-1215', label: '每年 12 月 15 日' },
]
const pmsopOptions = [
  { value: 'SOP-VLV-010', label: 'SOP-VLV-010 · 閥件定期保養' },
  { value: 'SOP-SEN-020', label: 'SOP-SEN-020 · 感測器校驗' },
  { value: 'SOP-PMP-005', label: 'SOP-PMP-005 · 泵浦檢查' },
]
const stateOptions = [
  { value: 'EQP-RUN', label: '3 · 運轉中' },
  { value: 'EQP-PM', label: '7 · 保養中' },
  { value: 'EQP-HOLD', label: '9 · 暫停使用' },
]

function nowText() {
  const now = new Date()
  return now.getFullYear() + '-' + String(now.getMonth() + 1).padStart(2, '0') + '-' + String(now.getDate()).padStart(2, '0')
    + ' ' + now.toTimeString().slice(0, 8)
}
function seedFixture(): Fixture {
  const created = '2026-11-26 08:40:00'
  return {
    version: 1,
    nextNo: 4,
    rows: [
      { no: 'ACC-SOP-2026-VLV-01', year: 2026, equipmentType: 'VALVE', frequencyNo: 'FREQ-MONTH-15', pmsopNo: 'SOP-VLV-010', hurryTime: 12, overDueTime: 24, beforeDay: 7, autoCreateWo: true, createAndReleaseWo: false, lockEquipment: false, equipmentState: '', autoEmail: true, toleranceQty: 0, creator: 'E1048', createDate: created, reviser: '', reviseDate: '', description: '一般閥件月保養；由計畫日提前 7 天建立工單。', dataStamp: 2 },
      { no: 'ACC-SOP-2026-SEN-02', year: 2026, equipmentType: 'SENSOR', frequencyNo: 'FREQ-WEEK-MON', pmsopNo: 'SOP-SEN-020', hurryTime: 8, overDueTime: 16, beforeDay: 0, autoCreateWo: false, createAndReleaseWo: false, lockEquipment: true, equipmentState: 'EQP-PM', autoEmail: false, toleranceQty: 0, creator: 'E1048', createDate: created, reviser: 'E1022', reviseDate: '2026-11-29 14:30:00', description: '校驗期間鎖定設備並切換至保養狀態。', dataStamp: 5 },
      { no: 'ACC-SOP-2027-VLV-01', year: 2027, equipmentType: 'VALVE', frequencyNo: 'FREQ-30D', pmsopNo: 'SOP-VLV-010', hurryTime: 12, overDueTime: 24, beforeDay: 5, autoCreateWo: true, createAndReleaseWo: true, lockEquipment: true, equipmentState: 'EQP-PM', autoEmail: true, toleranceQty: 0, creator: 'E1103', createDate: created, reviser: '', reviseDate: '', description: '假資料示例：自動開單並立即下線。', dataStamp: 1 },
    ],
    plans: [
      { serialNo: '261128-000000101', pmSerialNo: 1, sopNo: 'ACC-SOP-2026-VLV-01', equipmentNo: 'ACC-V-1001', date: '2026-12-15', frequencyNo: 'FREQ-MONTH-15', pmsopNo: 'SOP-VLV-010', creator: 'E1048', createDate: created, reviser: '', reviseDate: '', state: 1 },
      { serialNo: '261128-000000102', pmSerialNo: 2, sopNo: 'ACC-SOP-2026-VLV-01', equipmentNo: 'ACC-V-1001', date: '2027-01-15', frequencyNo: 'FREQ-MONTH-15', pmsopNo: 'SOP-VLV-010', creator: 'E1048', createDate: created, reviser: '', reviseDate: '', state: 1 },
      { serialNo: '261128-000000103', pmSerialNo: 1, sopNo: 'ACC-SOP-2026-VLV-01', equipmentNo: 'ACC-V-1004', date: '2026-12-15', frequencyNo: 'FREQ-MONTH-15', pmsopNo: 'SOP-VLV-010', creator: 'E1048', createDate: created, reviser: '', reviseDate: '', state: 1 },
      { serialNo: '261128-000000201', pmSerialNo: 1, sopNo: 'ACC-SOP-2026-SEN-02', equipmentNo: 'ACC-S-2001', date: '2026-12-07', frequencyNo: 'FREQ-WEEK-MON', pmsopNo: 'SOP-SEN-020', creator: 'E1048', createDate: created, reviser: '', reviseDate: '', state: 1 },
    ],
    logs: [
      { serialNo: '261101-000000023', sopNo: 'ACC-SOP-2026-VLV-01', equipmentNo: 'ACC-V-1005', date: '2026-11-15', executeState: 4, logCreator: 'E1048', logDate: '2026-11-20 10:15:00' },
    ],
  }
}
function readFixture(): Fixture {
  storageSnapshot = null; storageReady = false
  if (!dev.value) return { version: 1, nextNo: 1, rows: [], plans: [], logs: [] }
  try {
    const raw = window.localStorage.getItem(storageKey.value); storageSnapshot = raw
    if (raw === null) { storageReady = true; return seedFixture() }
    const value = JSON.parse(raw) as Fixture | null
    const strings = (row: Record<string, unknown>, keys: string[]) => keys.every(key => typeof row[key] === 'string')
    const numeric = (v: unknown) => typeof v === 'number' && Number.isFinite(v)
    const optNumber = (v: unknown) => v === '' || numeric(v)
    const validSop = (item: unknown) => {
      if (!item || typeof item !== 'object') return false
      const row = item as Record<string, unknown>
      return strings(row, ['no','equipmentType','frequencyNo','pmsopNo','equipmentState','creator','createDate','reviser','reviseDate','description'])
        && !!row.no && numeric(row.year) && optNumber(row.hurryTime) && optNumber(row.overDueTime) && optNumber(row.beforeDay)
        && numeric(row.toleranceQty) && numeric(row.dataStamp)
        && ['autoCreateWo','createAndReleaseWo','lockEquipment','autoEmail'].every(key => typeof row[key] === 'boolean')
    }
    const validPlan = (item: unknown) => {
      if (!item || typeof item !== 'object') return false
      const row = item as Record<string, unknown>
      return strings(row, ['serialNo','sopNo','equipmentNo','date']) && numeric(row.state)
    }
    const validLog = (item: unknown) => {
      if (!item || typeof item !== 'object') return false
      const row = item as Record<string, unknown>
      return strings(row, ['serialNo','sopNo','equipmentNo','date','logCreator','logDate']) && numeric(row.executeState)
    }
    if (value?.version === 1 && Number.isSafeInteger(value.nextNo) && value.nextNo > 0
      && Array.isArray(value.rows) && value.rows.every(validSop) && new Set(value.rows.map(row => row.no)).size === value.rows.length
      && Array.isArray(value.plans) && value.plans.every(validPlan) && uniquePlanSerials(value.plans)
      && Array.isArray(value.logs) && value.logs.every(validLog)) { storageReady = true; return value }
  } catch { /* Preserve unreadable storage. */ }
  return { version: 1, nextNo: 1, rows: [], plans: [], logs: [] }
}
function clone<T>(value: T): T { return JSON.parse(JSON.stringify(value)) as T }
function blankDefinition(): Sop {
  return {
    no: '', year: 2026, equipmentType: '', frequencyNo: '', pmsopNo: '', hurryTime: 0, overDueTime: 0,
    beforeDay: 7, autoCreateWo: false, createAndReleaseWo: false, lockEquipment: false, equipmentState: '',
    autoEmail: false, toleranceQty: 0, creator: currentUser.value, createDate: nowText(), reviser: '', reviseDate: '',
    description: '', dataStamp: 0,
  }
}
function formatDate(value: string) { return value ? value.replaceAll('-', '/') : '—' }
function typeName(value: string) { return typeOptions.find((row) => row.value === value)?.label ?? value }
function frequencyName(value: string) { return frequencyOptions.find((row) => row.value === value)?.label ?? value }
function pmsopName(value: string) { return pmsopOptions.find((row) => row.value === value)?.label ?? value }
function stateName(value: string) { return stateOptions.find((row) => row.value === value)?.label ?? '—' }

const fixture = ref<Fixture>(readFixture())
const searchText = ref('')
const activeNo = ref('')
const selectedNos = ref<string[]>([])
const dialog = ref<Dialog>(null)
const definitionMode = ref<DefinitionMode>('add')
const form = ref<Sop>(blankDefinition())
const planTarget = ref<Sop | null>(null)
const planDialogNotice = ref('')
const selectedPlanSerialNo = ref('')
const planAdjustTarget = ref<Plan | null>(null)
const planAdjustDate = ref('')
const planAdjustSnapshot = ref('')
const planAdjustError = ref('')
const notice = ref(dev.value && !storageReady ? 'DEV 假資料無法讀取，原始內容未覆蓋。' : '')
const noticeKind = ref<'success' | 'warning' | 'error' | 'info'>(dev.value && !storageReady ? 'error' : 'info')
const errorText = ref('')
const sourceSnapshot = ref('')
const deleteSnapshot = ref('')
const deleteTargets = ref<string[]>([])

const rows = computed(() => [...fixture.value.rows]
  .sort((a, b) => a.no.localeCompare(b.no))
  .filter((row) => row.no.toLowerCase().includes(searchText.value.trim().toLowerCase())))
const invalidInitialSop = computed(() => {
  const allRows = fixture.value.rows
  return Boolean(props.initialSopNo) && storageReady && !allRows.some(row => row.no === props.initialSopNo)
})
const activeRow = computed(() => selectedNos.value.length === 1 && selectedNos.value[0] === activeNo.value ? rows.value.find(row => row.no === activeNo.value) ?? null : null)
const planSerialsValid = computed(() => uniquePlanSerials(fixture.value.plans))
const planRows = computed(() => planTarget.value && planSerialsValid.value
  ? fixture.value.plans.filter((row) => row.sopNo === planTarget.value?.no)
    .sort((a, b) => a.sopNo.localeCompare(b.sopNo) || a.equipmentNo.localeCompare(b.equipmentNo) || (a.pmSerialNo ?? 0) - (b.pmSerialNo ?? 0))
  : [])
const selectedPlanRow = computed(() => planRows.value.find((row) => row.serialNo === selectedPlanSerialNo.value) ?? null)

function saveFixture(next: Fixture, message: string) {
  try {
    if (!dev.value || !storageReady || window.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error('invalid or stale storage')
    const raw = JSON.stringify(next)
    window.localStorage.setItem(storageKey.value, raw); storageSnapshot = raw
    fixture.value = next
    notice.value = message
    noticeKind.value = 'success'
    return true
  } catch {
    notice.value = 'DEV 假資料無法保存或已在其他頁面變更；原始內容未覆蓋。'
    noticeKind.value = 'error'
    return false
  }
}
function setNotice(message: string, kind: typeof noticeKind.value = 'info') {
  notice.value = message
  noticeKind.value = kind
}
function openDefinition(mode: DefinitionMode, row: Sop | null = null) {
  if (!dev.value || dialog.value || (mode !== 'add' && (!row || row !== activeRow.value))) return
  definitionMode.value = mode
  sourceSnapshot.value = row ? JSON.stringify(row) : ''
  errorText.value = ''
  form.value = row ? clone(row) : blankDefinition()
  if (mode === 'copy' && row) {
    form.value.no = ''
    form.value.creator = currentUser.value
    form.value.createDate = nowText()
    form.value.reviser = ''
    form.value.reviseDate = ''
    form.value.dataStamp = 0
  }
  dialog.value = 'definition'
}
function changeAutoCreate(value: boolean) {
  form.value.autoCreateWo = value
  if (!value) {
    form.value.beforeDay = 0
    form.value.createAndReleaseWo = false
  } else if (Number(form.value.beforeDay) <= 0) {
    form.value.beforeDay = 7
  }
}
function changeLockEquipment(value: boolean) {
  form.value.lockEquipment = value
  form.value.equipmentState = value ? (form.value.equipmentState || 'EQP-RUN') : ''
}
function saveDefinition() {
  if (!dev.value || dialog.value !== 'definition' || !storageReady) return
  try { if (window.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error() } catch { errorText.value = 'DEV 假資料已變更或無法讀取，請重新開啟頁面。'; return }
  if (definitionMode.value !== 'add' && (!activeRow.value || JSON.stringify(activeRow.value) !== sourceSnapshot.value)) { errorText.value = '來源 SOP 已變更，請重新選取。'; return }
  const value = clone(form.value)
  if (!value.year || !value.equipmentType || !value.frequencyNo || !value.pmsopNo) {
    errorText.value = 'PM Year、Accessory Type、Frequency 與 PM SOP 都是必填欄位。'
    return
  }
  if (value.hurryTime === '' || value.overDueTime === '' || !Number.isFinite(value.hurryTime) || !Number.isFinite(value.overDueTime)) {
    errorText.value = 'Hurry Time 與 Over Due Time 必須是數字。'
    return
  }
  if (value.lockEquipment && !value.equipmentState) {
    errorText.value = '啟用 Lock Equipment 時必須指定設備狀態。'
    return
  }
  if (value.autoCreateWo && value.beforeDay !== '' && value.beforeDay !== 0 && (!Number.isInteger(value.beforeDay) || value.beforeDay <= 0)) {
    errorText.value = 'Beforehand Day 必須是大於 0 的整數。'
    return
  }
  if (value.beforeDay === '') value.beforeDay = 0
  if (!value.autoCreateWo) {
    value.beforeDay = 0
    value.createAndReleaseWo = false
  }
  value.toleranceQty = 0
  if (definitionMode.value === 'edit') {
    dialog.value = null
    setNotice('WinForms 呼叫的 EditACCTypeSOPBasis Service 將 Core 更新呼叫註解掉，但仍回傳 success；本 DEV 依來源保留原列，沒有寫入修改。', 'warning')
    return
  }
  const next = clone(fixture.value)
  if (!Number.isSafeInteger(next.nextNo) || next.nextNo >= Number.MAX_SAFE_INTEGER) { errorText.value = 'DEV SOP 編號已達上限，未新增。'; return }
  const serial = String(next.nextNo++).padStart(4, '0')
  value.no = 'ACC-SOP-' + value.year + '-' + value.equipmentType.slice(0, 3) + '-' + serial
  if (next.rows.some(row => row.no === value.no)) { errorText.value = '產生的 DEV SOP 編號已存在，未新增。'; return }
  value.creator = currentUser.value
  value.createDate = nowText()
  value.reviser = ''
  value.reviseDate = ''
  value.dataStamp = 1
  next.rows.push(value)
  if (!saveFixture(next, (definitionMode.value === 'copy' ? '已建立 SOP 副本 ' : '已新增 SOP ') + value.no + '（DEV 假資料）。')) { errorText.value = notice.value; return }
  searchText.value = ''
  activeNo.value = value.no
  selectedNos.value = [value.no]
  dialog.value = null
}
function openDelete() {
  if (!dev.value || dialog.value) return
  if (!selectedNos.value.length) {
    setNotice('請先勾選要刪除的 SOP。', 'error')
    return
  }
  deleteTargets.value = [...selectedNos.value]
  deleteSnapshot.value = JSON.stringify([currentUser.value, deleteTargets.value, fixture.value])
  dialog.value = 'delete'
}
function confirmDelete(confirmed: boolean) {
  if (!dev.value || dialog.value !== 'delete') return
  if (!confirmed) { dialog.value = null; return }
  if (deleteSnapshot.value !== JSON.stringify([currentUser.value, selectedNos.value, fixture.value])) { dialog.value = null; setNotice('刪除目標已變更，請重新選取。', 'error'); return }
  const next = clone(fixture.value)
  const targets = new Set(deleteTargets.value)
  const removedPlans = next.plans.filter((row) => targets.has(row.sopNo))
  const logDate = nowText()
  next.logs.push(...removedPlans.map((row) => ({
    serialNo: row.serialNo,
    sopNo: row.sopNo,
    equipmentNo: row.equipmentNo,
    date: row.date,
    executeState: 5,
    logCreator: currentUser.value,
    logDate,
  })))
  next.plans = next.plans.filter((row) => !targets.has(row.sopNo))
  next.rows = next.rows.filter((row) => !targets.has(row.no))
  if (!saveFixture(next, '已模擬刪除 ' + targets.size + ' 筆 SOP，並將 ' + removedPlans.length + ' 筆活動計畫以 ExecuteState=5 歸檔。')) { dialog.value = null; return }
  dialog.value = null
  selectedNos.value = []
  activeNo.value = ''
}
function toggleRow(no: string) {
  if (!dev.value || dialog.value || !rows.value.some(row => row.no === no)) return
  selectedNos.value = selectedNos.value.includes(no) ? selectedNos.value.filter((value) => value !== no) : [...selectedNos.value, no]
  activeNo.value = selectedNos.value.length === 1 ? selectedNos.value[0] : ''
}
function chooseRow(row: Sop) {
  if (!dev.value || dialog.value || !rows.value.includes(row)) return
  activeNo.value = row.no
  selectedNos.value = [row.no]
}
function openPlanData() {
  if (!dev.value || dialog.value || !activeRow.value) {
    setNotice('請先選取一筆 PM_ACC SOP。', 'error')
    return
  }
  if (!planSerialsValid.value) {
    setNotice('DEV 計畫序號空白或不唯一，請檢查假資料後重試。', 'error')
    return
  }
  planTarget.value = clone(activeRow.value)
  planDialogNotice.value = ''
  selectedPlanSerialNo.value = ''
  dialog.value = 'plan'
}
function openPlanAdjust() {
  if (!planSerialsValid.value) {
    planDialogNotice.value = 'DEV 計畫序號空白或不唯一，無法調整。'
    return
  }
  const target = selectedPlanRow.value
  if (!dev.value || dialog.value !== 'plan' || !target || !planTarget.value) {
    setNotice('請先在 Plan Data 選取一筆活動計畫。', 'error')
    return
  }
  planAdjustTarget.value = clone(target)
  planAdjustDate.value = target.date
  planAdjustSnapshot.value = JSON.stringify([currentUser.value, target, fixture.value])
  planAdjustError.value = ''
  dialog.value = 'plan-adjust'
}
function confirmPlanAdjust() {
  const target = planAdjustTarget.value
  if (!dev.value || dialog.value !== 'plan-adjust' || !target || !planTarget.value || !storageReady) return
  if (!planSerialsValid.value) { planAdjustError.value = 'DEV 計畫序號空白或不唯一，沒有套用變更。'; return }
  const current = fixture.value.plans.find((row) => row.serialNo === target.serialNo && row.sopNo === planTarget.value?.no)
  if (!current || JSON.stringify([currentUser.value, current, fixture.value]) !== planAdjustSnapshot.value) {
    dialog.value = 'plan'
    planAdjustTarget.value = null
    planDialogNotice.value = '計畫資料已變更，請重新選取後再調整。'
    return
  }
  const match = /^([0-9]{4})-([0-9]{2})-([0-9]{2})$/.exec(planAdjustDate.value)
  if (!match) { planAdjustError.value = '請輸入有效的計畫日期。'; return }
  const date = new Date(Date.UTC(Number(match[1]), Number(match[2]) - 1, Number(match[3])))
  if (date.getUTCFullYear() !== Number(match[1]) || date.getUTCMonth() + 1 !== Number(match[2]) || date.getUTCDate() !== Number(match[3])) {
    planAdjustError.value = '請輸入有效的計畫日期。'
    return
  }
  const next = clone(fixture.value)
  const updated = next.plans.find((row) => row.serialNo === target.serialNo && row.sopNo === planTarget.value?.no)
  if (!updated) { planAdjustError.value = '找不到所選計畫，沒有套用變更。'; return }
  updated.date = planAdjustDate.value
  updated.reviser = currentUser.value
  updated.reviseDate = nowText()
  const successMessage = `已模擬調整 ${target.serialNo} 的計畫日期為 ${formatDate(updated.date)}（DEV 假資料）。`
  if (!saveFixture(next, successMessage)) { planAdjustError.value = notice.value; return }
  planDialogNotice.value = successMessage
  planAdjustError.value = ''
  dialog.value = 'plan'
  planAdjustTarget.value = null
  planAdjustSnapshot.value = ''
}
function openPlanSet() {
  if (!dev.value || (dialog.value && dialog.value !== 'plan') || !activeRow.value || (dialog.value === 'plan' && JSON.stringify(planTarget.value) !== JSON.stringify(activeRow.value))) {
    setNotice('請先選取一筆 PM_ACC SOP。', 'error')
    return
  }
  emit('openPlanSet', activeRow.value.no)
}
function openBatchCopy() {
  if (!dev.value || dialog.value) return
  emit('openBatchCopy')
  setNotice('BatchCopy 是獨立 PM_ACCSOPBATCH 畫面；目前依排程接續開發。', 'info')
}
function resetDevData() {
  if (!dev.value || dialog.value !== 'reset') return
  try {
    if (!storageReady || window.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error()
    window.localStorage.removeItem(storageKey.value); storageSnapshot = null
  } catch { dialog.value = null; setNotice('DEV 假資料無法重設或已在其他頁面變更，原始內容未覆蓋。', 'error'); return }
  fixture.value = seedFixture()
  activeNo.value = ''
  selectedNos.value = []
  searchText.value = ''
  dialog.value = null
  setNotice('已重設本頁 DEV 假資料。', 'success')
}
watch(rows, value => {
  const visible = new Set(value.map(row => row.no)); selectedNos.value = selectedNos.value.filter(no => visible.has(no))
  activeNo.value = selectedNos.value.length === 1 ? selectedNos.value[0] : ''
}, { flush: 'sync' })
watch(() => [props.developmentPreview, props.currentUserNo] as const, () => {
  fixture.value = readFixture(); searchText.value = ''; activeNo.value = ''; selectedNos.value = []; dialog.value = null
  planTarget.value = null; sourceSnapshot.value = ''; deleteSnapshot.value = ''; deleteTargets.value = []; errorText.value = ''; form.value = blankDefinition()
  notice.value = dev.value && !storageReady ? 'DEV 假資料無法讀取，原始內容未覆蓋。' : ''; noticeKind.value = dev.value && !storageReady ? 'error' : 'info'
  if (dev.value && props.initialSopNo && fixture.value.rows.some(row => row.no === props.initialSopNo)) { activeNo.value = props.initialSopNo; selectedNos.value = [props.initialSopNo] }
}, { flush: 'sync' })
watch(() => props.initialSopNo, (value) => {
  dialog.value = null; planTarget.value = null; sourceSnapshot.value = ''; deleteSnapshot.value = ''; deleteTargets.value = []
  selectedNos.value = []; activeNo.value = ''; searchText.value = ''; errorText.value = ''; form.value = blankDefinition()
  if (storageReady) { notice.value = ''; noticeKind.value = 'info' }
  if (dev.value && value && fixture.value.rows.some((row) => row.no === value)) {
    activeNo.value = value
    selectedNos.value = [value]
  }
}, { immediate: true, flush: 'sync' })
</script>

<template>
  <main v-if="dev && !invalidInitialSop" class="acc-sop-page">
    <div :inert="Boolean(dialog)">
    <header class="page-head">
      <div><p class="eyebrow">PM_ACCSOP · DEV PREVIEW</p><h1>PM_ACC SOP 設定</h1><p>維護配件類別、年度、頻率、保養 SOP 與工單自動化政策。</p></div>
      <div class="head-actions"><span class="dev-tag">隔離 localStorage 假資料</span><button class="quiet" @click="dialog = 'reset'">重設假資料</button><button class="quiet" @click="emit('close')">返回</button></div>
    </header>

    <aside class="source-warning">
      <b>來源路徑差異</b>
      <span>Edit Service 的 clsPMBasis 更新呼叫目前整段註解，但仍回報 success；主查詢也計算搜尋條件後沒有把條件放進 request。本頁讓本機搜尋可用，Edit 依來源提示並保留原資料。</span>
    </aside>

    <section class="toolbar panel">
      <label class="search-box"><span>PMEQPSOPNo</span><input v-model="searchText" placeholder="依 SOP 編號篩選"><button class="quiet" @click="searchText = searchText.trim()">查詢</button></label>
      <div class="toolbar-actions">
        <button class="primary" :disabled="!storageReady" @click="openDefinition('add')">新增 SOP</button>
        <button class="quiet" :disabled="!activeRow" @click="openDefinition('edit', activeRow)">編輯</button>
        <button class="quiet" :disabled="!selectedNos.length" @click="openDelete">刪除所選</button>
        <button class="quiet" :disabled="!activeRow" @click="openDefinition('copy', activeRow)">複製</button>
        <button class="quiet" :disabled="!activeRow" @click="openPlanData">Plan Data</button>
        <button class="quiet" :disabled="!activeRow" @click="openPlanSet">Set</button>
        <button class="quiet" @click="openBatchCopy">BatchCopy</button>
      </div>
    </section>

    <p v-if="notice" class="notice" :class="noticeKind" role="status">{{ notice }}</p>

    <section class="panel table-panel">
      <header class="table-heading"><div><p class="eyebrow">ACCESSORY SOP BASIS</p><h2>配件 SOP 清單</h2></div><span class="count-pill">{{ rows.length }} 筆</span></header>
      <div class="table-scroll">
        <table>
          <thead><tr>
            <th class="select-cell"></th><th>PMEQPSOPNo</th><th>PM Year</th><th>Accessory Type</th><th>Frequency No</th><th>PM SOP No</th><th>Frequency Name</th><th>PM SOP Name</th><th>Auto Create WO</th><th>Create &amp; Release</th><th>Beforehand Day</th><th>Lock Equipment</th><th>Equipment State</th><th>Auto E-mail</th><th>Creator</th><th>Create Date</th><th>Reviser</th><th>Revise Date</th><th>Description</th>
          </tr></thead>
          <tbody>
            <tr v-for="row in rows" :key="row.no" :class="{ active: activeNo === row.no }" @click="chooseRow(row)" @dblclick="openDefinition('edit', row)">
              <td class="select-cell"><input type="checkbox" :checked="selectedNos.includes(row.no)" @click.stop @change="toggleRow(row.no)"></td>
              <td class="mono">{{ row.no }}</td><td>{{ row.year }}</td><td>{{ typeName(row.equipmentType) }}</td><td class="mono">{{ row.frequencyNo }}</td><td class="mono">{{ row.pmsopNo }}</td><td>{{ frequencyName(row.frequencyNo) }}</td><td>{{ pmsopName(row.pmsopNo) }}</td>
              <td><span class="boolean" :class="{ yes: row.autoCreateWo }">{{ row.autoCreateWo ? 'Yes' : 'No' }}</span></td><td><span class="boolean" :class="{ yes: row.createAndReleaseWo }">{{ row.createAndReleaseWo ? 'Yes' : 'No' }}</span></td><td class="number">{{ row.beforeDay || '—' }}</td>
              <td><span class="boolean" :class="{ yes: row.lockEquipment }">{{ row.lockEquipment ? 'Yes' : 'No' }}</span></td><td>{{ row.lockEquipment ? stateName(row.equipmentState) : '—' }}</td><td><span class="boolean" :class="{ yes: row.autoEmail }">{{ row.autoEmail ? 'Yes' : 'No' }}</span></td>
              <td>{{ row.creator }}</td><td class="date-cell">{{ row.createDate }}</td><td>{{ row.reviser || '—' }}</td><td class="date-cell">{{ row.reviseDate || '—' }}</td><td class="description-cell">{{ row.description || '—' }}</td>
            </tr>
            <tr v-if="rows.length === 0"><td colspan="19" class="empty-state">沒有符合 SOP 編號的假資料。</td></tr>
          </tbody>
        </table>
      </div>
      <footer class="table-footer"><span>已選 {{ selectedNos.length }} 筆；ToleranceQty 在來源表格中隱藏。</span><span>刪除會先把活動計畫列移入 Plan Log（ExecuteState 5）。</span></footer>
    </section>

    </div>

    <div v-if="dialog" class="overlay" @click.self="dialog = null">
      <section v-if="dialog === 'definition'" class="dialog definition-dialog" role="dialog" aria-modal="true" aria-labelledby="definition-title">
        <header class="dialog-head"><div><p class="eyebrow">{{ definitionMode.toUpperCase() }} · PM_ACC SOP</p><h2 id="definition-title">{{ definitionMode === 'add' ? '新增 PM_ACC SOP' : definitionMode === 'copy' ? '複製 PM_ACC SOP' : '編輯 PM_ACC SOP' }}</h2></div><button class="quiet" @click="dialog = null">×</button></header>
        <div class="dialog-body">
          <div class="field-grid">
            <label>PM Year<select v-model.number="form.year" :disabled="definitionMode === 'edit'"><option v-for="year in yearOptions" :key="year" :value="year">{{ year }}</option></select></label>
            <label>Accessory Type<select v-model="form.equipmentType" :disabled="definitionMode === 'edit'"><option value="">選擇配件類別</option><option v-for="item in typeOptions" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
            <label>Frequency No<select v-model="form.frequencyNo" :disabled="definitionMode === 'edit'"><option value="">選擇頻率</option><option v-for="item in frequencyOptions" :key="item.value" :value="item.value">{{ item.value }} · {{ item.label }}</option></select></label>
            <label>PM SOP No<select v-model="form.pmsopNo" :disabled="definitionMode === 'edit'"><option value="">選擇 PM SOP</option><option v-for="item in pmsopOptions" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
            <label>Hurry Time（hours）<input v-model.number="form.hurryTime" type="number" step="0.5"></label>
            <label>Over Due Time（hours）<input v-model.number="form.overDueTime" type="number" step="0.5"></label>
          </div>

          <div class="policy-grid">
            <fieldset><legend>Auto Create WO</legend><label><input v-model="form.autoCreateWo" type="radio" :value="true" @change="changeAutoCreate(true)"> Yes</label><label><input v-model="form.autoCreateWo" type="radio" :value="false" @change="changeAutoCreate(false)"> No</label>
              <label class="inline-field">Beforehand Day<input v-model.number="form.beforeDay" type="number" min="1" step="1" :disabled="!form.autoCreateWo"></label>
              <div class="sub-policy"><span>Create and Release WO</span><label><input v-model="form.createAndReleaseWo" type="radio" :value="true" :disabled="!form.autoCreateWo"> Yes</label><label><input v-model="form.createAndReleaseWo" type="radio" :value="false" :disabled="!form.autoCreateWo"> No</label></div>
            </fieldset>
            <fieldset><legend>Lock Equipment</legend><label><input :checked="form.lockEquipment" type="radio" @change="changeLockEquipment(true)"> Yes</label><label><input :checked="!form.lockEquipment" type="radio" @change="changeLockEquipment(false)"> No</label>
              <label class="inline-field">Equipment State<select v-model="form.equipmentState" :disabled="!form.lockEquipment"><option value="">選擇設備狀態</option><option v-for="item in stateOptions" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
            </fieldset>
            <fieldset class="email-field"><legend>Auto Send E-mail</legend><label><input v-model="form.autoEmail" type="radio" :value="true"> Yes</label><label><input v-model="form.autoEmail" type="radio" :value="false"> No</label><p>通知延遲：Hurry Time 與 Over Due Time。</p></fieldset>
          </div>

          <label class="description-field">Description<textarea v-model="form.description" rows="3" maxlength="1000"></textarea></label>
          <p v-if="errorText" class="form-error" role="alert">{{ errorText }}</p>
          <aside v-if="definitionMode === 'edit'" class="edit-warning"><b>來源 Edit 不會寫入</b><span>此畫面仍會關閉並重新載入，Service 回傳 success；DEV 會保留原資料並明確提示。</span></aside>
          <p class="audit-preview">Creator：{{ form.creator || '登入者' }}　·　Create Date：{{ form.createDate || '儲存時產生' }}<span v-if="definitionMode === 'edit'">　·　DataStamp：{{ form.dataStamp }}</span></p>
        </div>
        <footer class="dialog-actions"><button class="quiet" @click="dialog = null">取消</button><button class="primary" @click="saveDefinition">{{ definitionMode === 'edit' ? '模擬 WinForms 儲存' : '儲存假資料' }}</button></footer>
      </section>

      <section v-else-if="dialog === 'delete'" class="dialog small-dialog" role="alertdialog" aria-modal="true" aria-labelledby="delete-title">
        <header class="dialog-head"><div><p class="eyebrow">DELETE SELECTED</p><h2 id="delete-title">刪除所選 SOP？</h2></div><button class="quiet" @click="confirmDelete(false)">×</button></header>
        <div class="dialog-body"><p>將刪除 {{ deleteTargets.length }} 筆 SOP。Core 會先把該 SOP 的活動計畫複製至 Plan Log，ExecuteState 設為 5，再刪除活動計畫與 SOP 主檔。</p><div class="selected-list"><span v-for="no in deleteTargets" :key="no">{{ no }}</span></div></div>
        <footer class="dialog-actions"><button class="quiet" @click="confirmDelete(false)">取消</button><button class="danger" @click="confirmDelete(true)">確認刪除</button></footer>
      </section>

      <section v-else-if="dialog === 'reset'" class="dialog small-dialog" role="alertdialog" aria-modal="true" aria-label="重設 DEV 假資料">
        <header class="dialog-head"><h2>重設 DEV 假資料？</h2></header>
        <div class="dialog-body"><p>將移除目前使用者的此頁假資料並還原預設。</p></div>
        <footer class="dialog-actions"><button class="quiet" @click="dialog = null">取消</button><button class="danger" @click="resetDevData">確認重設</button></footer>
      </section>

      <section v-else-if="dialog === 'plan'" class="dialog plan-dialog" role="dialog" aria-modal="true" aria-labelledby="plan-title">
        <header class="dialog-head"><div><p class="eyebrow">PM_ACCPLAN · READ-ONLY DEV DATA</p><h2 id="plan-title">{{ planTarget?.no }} · Plan Data</h2></div><button class="quiet" @click="dialog = null">×</button></header>
        <div class="dialog-body">
          <p>WinForms 以目前 SOP No 與 Accessory Type 開啟 PM_ACCMaintenancePlan。此 Grid 僅顯示活動計畫；Plan Log 不在這個 Form。</p>
          <p v-if="!planSerialsValid" class="form-error" role="alert">DEV 計畫序號空白或不唯一，無法選取或調整。</p>
          <div v-else-if="planRows.length" class="plan-grid-wrap">
            <table class="plan-grid">
              <thead><tr><th>PMACCSOPNo</th><th>ACCNo</th><th>PMSerialNo</th><th>FrequencyNo</th><th>PMSOPNo</th><th>PMEstDateTime</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th><th>SerialNo</th></tr></thead>
              <tbody>
                <tr v-for="row in planRows" :key="row.serialNo" :class="{ selected: row.serialNo === selectedPlanSerialNo }" @click="selectedPlanSerialNo = row.serialNo">
                  <td>{{ row.sopNo }}</td><td>{{ row.equipmentNo }}</td><td>{{ row.pmSerialNo ?? '—' }}</td><td>{{ row.frequencyNo || planTarget?.frequencyNo || '—' }}</td><td>{{ row.pmsopNo || planTarget?.pmsopNo || '—' }}</td><td>{{ formatDate(row.date) }}</td><td>{{ row.creator || '—' }}</td><td>{{ row.createDate || '—' }}</td><td>{{ row.reviser || '—' }}</td><td>{{ row.reviseDate || '—' }}</td><td class="mono">{{ row.serialNo }}</td>
                </tr>
              </tbody>
            </table>
          </div>
          <p v-else class="empty-state">目前沒有活動計畫假資料。</p>
          <p class="plan-help" aria-live="polite">{{ planDialogNotice || '選取一列後可調整預估保養日期。實際 Service／資料交易仍由家用端依來源版本確認。' }}</p>
        </div>
        <footer class="dialog-actions"><button class="quiet" @click="dialog = null">關閉</button><button class="primary" :disabled="!selectedPlanRow" @click="openPlanAdjust">調整計畫日期</button></footer>
      </section>

      <section v-else-if="dialog === 'plan-adjust'" class="dialog small-dialog" role="dialog" aria-modal="true" aria-labelledby="plan-adjust-title">
        <header class="dialog-head"><div><p class="eyebrow">PM_ACCPLAN · DEV 假資料</p><h2 id="plan-adjust-title">調整保養計畫日期</h2></div><button class="quiet" @click="dialog = 'plan'">×</button></header>
        <div class="dialog-body">
          <p>{{ planAdjustTarget?.equipmentNo }} · {{ planAdjustTarget?.serialNo }}</p>
          <label class="date-adjust-field">PMEstDateTime<input v-model="planAdjustDate" type="date"></label>
          <p v-if="planAdjustError" class="form-error" role="alert">{{ planAdjustError }}</p>
          <p>只更新目前使用者的隔離假資料；不呼叫 Service 或正式 API。</p>
        </div>
        <footer class="dialog-actions"><button class="quiet" @click="dialog = 'plan'">取消</button><button class="primary" @click="confirmPlanAdjust">套用假資料</button></footer>
      </section>
    </div>
  </main>
  <main v-else class="disabled-preview"><h1>PM_ACC SOP 設定</h1><p>{{ dev && invalidInitialSop ? '傳入的 SOP 不在本頁 DEV 假資料中，無法開啟。' : '此模組只在 Vue DEV 假資料模式提供預覽。' }}</p></main>
</template>

<style scoped>
.acc-sop-page{min-height:100%;padding:22px;background:#f5f7fb;color:#243247;font:13px/1.5 Inter,"Segoe UI",sans-serif}.page-head{display:flex;align-items:center;justify-content:space-between;gap:16px;margin-bottom:15px}.page-head h1{margin:2px 0;color:#16263b;font-size:25px;letter-spacing:-.025em}.page-head p{margin:0;color:#66758b;font-size:11px}.eyebrow{margin:0;color:#8794a7;font-size:9px;font-weight:800;letter-spacing:.15em}.head-actions,.toolbar-actions{display:flex;align-items:center;gap:7px;flex-wrap:wrap}.dev-tag,.count-pill{padding:5px 9px;border-radius:999px;background:#e8f2ff;color:#2a5c93;font-size:9px;font-weight:800}.panel{border:1px solid #dfe6ee;border-radius:11px;background:#fff;box-shadow:0 3px 12px #1b2d4610}.source-warning{display:grid;grid-template-columns:145px 1fr;gap:10px;margin-bottom:12px;padding:11px 13px;border:1px solid #f0d7a8;border-radius:9px;background:#fff8e9;color:#765a28;font-size:10px}.source-warning b{color:#664719}.toolbar{display:flex;align-items:end;justify-content:space-between;gap:12px;margin-bottom:12px;padding:12px}.search-box{display:flex;align-items:end;gap:7px;min-width:340px;color:#69778b;font-size:10px}.search-box span{display:grid;gap:4px}.search-box input{width:210px}.search-box input,.field-grid input,.field-grid select,.inline-field input,.inline-field select,.description-field textarea{min-height:35px;padding:7px 9px;border:1px solid #d5dee9;border-radius:7px;background:#fff;color:#26364b;font:inherit}.toolbar-actions{justify-content:flex-end}.table-panel{overflow:hidden}.table-heading{display:flex;align-items:center;justify-content:space-between;padding:14px 15px 11px}.table-heading h2{margin:3px 0 0;color:#293a51;font-size:16px}.table-scroll{max-height:calc(100vh - 285px);overflow:auto;border-top:1px solid #e8edf3}.table-scroll table{width:100%;min-width:1860px;border-collapse:separate;border-spacing:0;font-size:10px}.table-scroll th{position:sticky;top:0;z-index:1;padding:9px 8px;background:#f3f6fa;color:#68778c;text-align:left;font-size:9px;white-space:nowrap}.table-scroll td{max-width:280px;padding:9px 8px;border-top:1px solid #edf0f4;color:#485a70;white-space:nowrap}.table-scroll tbody tr{cursor:pointer}.table-scroll tbody tr:hover{background:#f9fbfe}.table-scroll tbody tr.active{background:#eef5ff}.select-cell{width:34px;text-align:center}.select-cell input{accent-color:#2765a5}.mono{font-family:Consolas,monospace;color:#314d6e!important}.date-cell{font-variant-numeric:tabular-nums}.number{text-align:right}.description-cell{max-width:230px!important;overflow:hidden;text-overflow:ellipsis}.boolean{display:inline-flex;min-width:34px;justify-content:center;padding:2px 6px;border-radius:999px;background:#f0f2f5;color:#7d8796;font-size:9px;font-weight:700}.boolean.yes{background:#e9f7ef;color:#27704a}.table-footer{display:flex;justify-content:space-between;gap:12px;padding:10px 14px;color:#77869a;font-size:9px}.notice{margin:0 0 12px;padding:9px 12px;border-radius:8px;font-size:11px}.notice.success{background:#eaf7ef;color:#236742}.notice.warning{background:#fff4de;color:#835d20}.notice.error{background:#fff0ee;color:#a33730}.notice.info{background:#edf4fc;color:#365f8e}.overlay{position:fixed;inset:0;z-index:1200;display:grid;place-items:center;padding:18px;background:#0c172a70}.dialog{display:flex;flex-direction:column;width:min(820px,100%);max-height:min(90vh,850px);overflow:hidden;border:1px solid #dce4ed;border-radius:13px;background:#fff;box-shadow:0 24px 70px #08132650}.small-dialog{width:min(520px,100%)}.plan-dialog{width:min(720px,100%)}.dialog-head{display:flex;align-items:center;justify-content:space-between;padding:15px 18px;border-bottom:1px solid #e6ebf1}.dialog-head h2{margin:4px 0 0;color:#26384f;font-size:18px}.dialog-body{display:grid;gap:13px;overflow:auto;padding:16px 18px;color:#53647a;font-size:11px}.dialog-body p,.dialog-body h3{margin:0}.dialog-body h3{padding-bottom:4px;border-bottom:1px solid #e8edf3;color:#344861;font-size:12px}.field-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:11px}.field-grid label,.inline-field,.description-field{display:grid;gap:5px;color:#64738a;font-size:10px;font-weight:700}.field-grid select,.field-grid input{width:100%}.field-grid select:disabled{background:#f3f5f8;color:#8a95a4}.policy-grid{display:grid;grid-template-columns:1fr 1fr 1fr;gap:9px}.policy-grid fieldset{display:flex;align-content:start;align-items:center;gap:7px;flex-wrap:wrap;min-width:0;margin:0;padding:10px;border:1px solid #e1e7ee;border-radius:8px}.policy-grid legend{padding:0 5px;color:#4c5d73;font-size:10px;font-weight:800}.policy-grid fieldset>label{display:inline-flex;align-items:center;gap:4px;color:#58687d;font-size:10px}.policy-grid input[type=radio]{accent-color:#2765a5}.inline-field{width:100%;grid-template-columns:110px 1fr;align-items:center;margin-top:3px}.inline-field input,.inline-field select{min-width:0;width:100%}.inline-field select:disabled{background:#f3f5f8}.sub-policy{display:grid;grid-template-columns:1fr auto auto;align-items:center;gap:7px;width:100%;padding-top:7px;border-top:1px solid #edf0f4;color:#65748a;font-size:9px}.sub-policy label{display:flex;align-items:center;gap:3px}.sub-policy input{accent-color:#2765a5}.email-field p{width:100%;margin:0;color:#8995a6;font-size:9px}.description-field textarea{width:100%;resize:vertical}.form-error{padding:8px 10px;border-radius:7px;background:#fff0ee;color:#a33730}.edit-warning{display:grid;gap:3px;padding:9px 11px;border:1px solid #f0d7a8;border-radius:7px;background:#fff8e9;color:#785a27}.edit-warning b{color:#624617}.audit-preview{padding-top:3px;color:#8794a7;font-size:9px}.dialog-actions{display:flex;justify-content:flex-end;gap:8px;padding:12px 17px;border-top:1px solid #e6ebf1}.selected-list,.plan-table{display:grid;gap:6px}.selected-list span,.plan-table>div{display:grid;grid-template-columns:1fr 1fr auto;gap:9px;padding:8px 10px;border:1px solid #e5eaf1;border-radius:7px;background:#fbfcfe;color:#455971;font-size:10px}.plan-table b{font-family:Consolas,monospace}.plan-table time{font-variant-numeric:tabular-nums}.empty-state{padding:18px;text-align:center;color:#8491a2}.primary,.quiet,.danger{min-height:34px;padding:0 12px;border-radius:7px;font:inherit;font-size:10px;font-weight:750;cursor:pointer}.primary{border:1px solid #2866a4;background:#2866a4;color:#fff}.primary:hover{background:#205384}.quiet{border:1px solid #d6e0ea;background:#fff;color:#3d5068}.quiet:hover{background:#f5f8fb}.danger{border:1px solid #b43d37;background:#b43d37;color:#fff}.quiet:disabled,.primary:disabled{opacity:.45;cursor:not-allowed}.disabled-preview{padding:24px;color:#536175}
@media(max-width:1120px){.toolbar{align-items:flex-start;flex-direction:column}.toolbar-actions{justify-content:flex-start}.table-scroll{max-height:none}.policy-grid{grid-template-columns:1fr 1fr}.email-field{grid-column:1/-1}}
@media(max-width:760px){.acc-sop-page{padding:13px}.page-head{align-items:flex-start;flex-direction:column}.toolbar-actions{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));width:100%}.toolbar-actions button{width:100%}.search-box{min-width:0;width:100%;align-items:flex-end;flex-wrap:wrap}.search-box input{flex:1;width:auto}.source-warning{grid-template-columns:1fr}.table-footer{flex-direction:column}.field-grid,.policy-grid{grid-template-columns:1fr}.email-field{grid-column:auto}.dialog-body{padding:13px}.plan-table>div{grid-template-columns:1fr}.dialog-actions{padding:10px 13px}}
</style>

<style scoped>
.plan-grid-wrap{max-height:52vh;overflow:auto;border:1px solid #e2e8f0;border-radius:8px}
.plan-grid{width:100%;min-width:1280px;border-collapse:separate;border-spacing:0;font-size:10px}
.plan-grid th{position:sticky;top:0;z-index:1;padding:9px 8px;background:#f3f6fa;color:#68778c;text-align:left;font-size:9px;white-space:nowrap}
.plan-grid td{padding:9px 8px;border-top:1px solid #edf0f4;color:#485a70;white-space:nowrap}
.plan-grid tbody tr{cursor:pointer}
.plan-grid tbody tr:hover{background:#f9fbfe}
.plan-grid tbody tr.selected{background:#eef5ff}
.plan-help{padding:8px 10px;border-radius:7px;background:#f3f6fa;color:#6e7c90}
.date-adjust-field{display:grid;gap:6px;color:#64738a;font-size:10px;font-weight:700}
.date-adjust-field input{min-height:36px;padding:7px 9px;border:1px solid #d5dee9;border-radius:7px;background:#fff;color:#26364b;font:inherit}
</style>
