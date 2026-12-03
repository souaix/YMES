<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type Plan = {
  serialNo: string
  equipmentNo: string
  pmEqpSopNo: string
  pmSerialNo: number
  frequencyNo: string
  pmSopNo: string
  pmEstDateTime: string
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
}
type PlanLog = Plan & { executeState: number; logCreator: string; logCreateDate: string }
type Frequency = { frequencyNo: string; frequencyName: string; priority: number; issueState: number }
type YearBasis = { yearNo: string; startDate: string; endDate: string }
type Fixture = { version: 1; plans: Plan[]; logs: PlanLog[] }
type CalendarCell = { date: string; day: number; inMonth: boolean }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo?.trim()))
const currentUser = computed(() => props.currentUserNo?.trim() ?? '')
const storageKey = computed(() => 'ymes.dev.pm.acc-plan-adjust.v1:' + encodeURIComponent(currentUser.value))
let storageSnapshot: string | null = null
let storageReady = false
const equipmentOptions = [
  { equipmentNo: 'EQP-1001', equipmentName: 'CNC 主軸加工機', chamberFlag: 0 },
  { equipmentNo: 'EQP-1002', equipmentName: '冷卻系統', chamberFlag: 0 },
  { equipmentNo: 'EQP-1003-CH01', equipmentName: '熱處理爐 Chamber 01', chamberFlag: 1 },
]
const frequencies: Frequency[] = [
  { frequencyNo: 'FREQ-DAY-01', frequencyName: '每日巡檢', priority: 1, issueState: 2 },
  { frequencyNo: 'FREQ-WEEK-02', frequencyName: '每週保養', priority: 2, issueState: 2 },
  { frequencyNo: 'FREQ-MONTH-03', frequencyName: '月保養', priority: 3, issueState: 2 },
  { frequencyNo: 'FREQ-DRAFT-99', frequencyName: '未核准頻率', priority: 9, issueState: 0 },
]
const yearBasis: YearBasis[] = [
  { yearNo: '115', startDate: '2026-01-01', endDate: '2026-12-31' },
  { yearNo: '116', startDate: '2027-01-01', endDate: '2027-12-31' },
  { yearNo: '114', startDate: '2025-01-01', endDate: '2025-12-31' },
]

function seedFixture(): Fixture {
  const common = { equipmentNo: 'EQP-1001', creator: 'E1048', createDate: '2026-11-20 09:15:00', reviser: '', reviseDate: '' }
  return {
    version: 1,
    plans: [
      { ...common, serialNo: 'PM-260001', pmEqpSopNo: 'EQP-SOP-001', pmSerialNo: 1, frequencyNo: 'FREQ-DAY-01', pmSopNo: 'SOP-CLEAN-01', pmEstDateTime: '2026-12-03' },
      { ...common, serialNo: 'PM-260002', pmEqpSopNo: 'EQP-SOP-001', pmSerialNo: 2, frequencyNo: 'FREQ-WEEK-02', pmSopNo: 'SOP-CHECK-02', pmEstDateTime: '2026-12-03' },
      { ...common, serialNo: 'PM-260003', pmEqpSopNo: 'EQP-SOP-002', pmSerialNo: 1, frequencyNo: 'FREQ-MONTH-03', pmSopNo: 'SOP-LUBE-03', pmEstDateTime: '2026-12-12' },
      { ...common, equipmentNo: 'EQP-1002', serialNo: 'PM-260004', pmEqpSopNo: 'EQP-SOP-004', pmSerialNo: 1, frequencyNo: 'FREQ-WEEK-02', pmSopNo: 'SOP-COOL-04', pmEstDateTime: '2026-12-08' },
      { ...common, equipmentNo: 'EQP-1001', serialNo: 'PM-270001', pmEqpSopNo: 'EQP-SOP-001', pmSerialNo: 1, frequencyNo: 'FREQ-DAY-01', pmSopNo: 'SOP-CLEAN-01', pmEstDateTime: '2027-01-06' },
    ],
    logs: [],
  }
}

function loadFixture(): Fixture {
  storageSnapshot = null; storageReady = false
  if (!dev.value) return { version: 1, plans: [], logs: [] }
  try {
    const raw = window.localStorage.getItem(storageKey.value); storageSnapshot = raw
    if (raw === null) { storageReady = true; return seedFixture() }
    const stored = JSON.parse(raw) as Fixture | null
    const isPlan = (value: unknown): value is Plan => {
      if (!value || typeof value !== 'object') return false
      const row = value as Record<string, unknown>
      return ['serialNo', 'equipmentNo', 'pmEqpSopNo', 'frequencyNo', 'pmSopNo', 'pmEstDateTime', 'creator', 'createDate', 'reviser', 'reviseDate'].every(key => typeof row[key] === 'string')
        && typeof row.pmSerialNo === 'number' && Number.isFinite(row.pmSerialNo)
    }
    const isPlanLog = (value: unknown): value is PlanLog => {
      if (!isPlan(value)) return false
      const row = value as PlanLog
      return typeof row.executeState === 'number' && Number.isFinite(row.executeState) && typeof row.logCreator === 'string' && typeof row.logCreateDate === 'string'
    }
    if (stored?.version === 1 && Array.isArray(stored.plans) && stored.plans.every(isPlan) && Array.isArray(stored.logs) && stored.logs.every(isPlanLog)) { storageReady = true; return stored }
  } catch { /* Keep unreadable DEV storage untouched. */ }
  return { version: 1, plans: [], logs: [] }
}

function clone<T>(value: T): T { return JSON.parse(JSON.stringify(value)) as T }
function toDateText(date: Date) { return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}` }
function dateLabel(value: string) { return value ? value.replaceAll('-', '/') : '—' }

const fixture = ref<Fixture>(loadFixture())
const yearText = ref(String(new Date().getFullYear()))
const monthText = ref(String(new Date().getMonth() + 1))
const selectedEquipmentNo = ref('EQP-1001')
const loadedEquipmentNo = ref('')
const calendarDate = ref(new Date(new Date().getFullYear(), new Date().getMonth(), 1))
const selectedDay = ref('')
const searchMessage = ref('請選擇年度、月份及設備，再按 Show。')
const showYearPicker = ref(false)
const editorOpen = ref(false)
const selectedSerialNo = ref('')
const selectedPlanSnapshot = ref('')
const cancelSnapshot = ref('')
const resetConfirmOpen = ref(false)
const criteriaSnapshot = ref('')
const adjustedDate = ref('')
const cancelConfirmOpen = ref(false)
const notice = ref(dev.value && !storageReady ? 'DEV 假資料無法讀取，原始內容未覆蓋；請檢查或重新整理。' : '')
const noticeKind = ref<'success' | 'error'>(dev.value && !storageReady ? 'error' : 'success')

const availableEquipments = computed(() => equipmentOptions.filter((row) => row.chamberFlag === 0))
const selectedEquipment = computed(() => equipmentOptions.find((row) => row.equipmentNo === selectedEquipmentNo.value) ?? null)
const displayedPlans = computed(() => fixture.value.plans.filter((row) => row.equipmentNo === loadedEquipmentNo.value))
const visibleYearBasis = computed(() => yearBasis.filter((row) => {
  const year = Number(row.yearNo) + (row.yearNo.length < 4 ? 1911 : 0)
  return year === calendarDate.value.getFullYear()
}))
const activeYearRange = computed(() => visibleYearBasis.value[0] ?? null)
const calendarTitle = computed(() => `${calendarDate.value.getFullYear()} 年 ${calendarDate.value.getMonth() + 1} 月`)
const selectedDayPlans = computed(() => displayedPlans.value.filter((row) => row.pmEstDateTime === selectedDay.value))
const selectedPlanForAdjust = computed(() => selectedDayPlans.value.find((row) => row.serialNo === selectedSerialNo.value) ?? null)
const sourceCancelTarget = computed(() => selectedPlanForAdjust.value)
const criteria = () => JSON.stringify([String(yearText.value).trim(), String(monthText.value).trim(), selectedEquipmentNo.value])
const criteriaDirty = computed(() => !criteriaSnapshot.value || criteriaSnapshot.value !== criteria())
const visibleLogs = computed(() => fixture.value.logs.filter((row) => row.equipmentNo === selectedEquipmentNo.value))
const calendarCells = computed<CalendarCell[]>(() => {
  const first = new Date(calendarDate.value.getFullYear(), calendarDate.value.getMonth(), 1)
  const start = new Date(first.getFullYear(), first.getMonth(), 1 - first.getDay())
  return Array.from({ length: 42 }, (_, index) => {
    const date = new Date(start.getFullYear(), start.getMonth(), start.getDate() + index)
    return { date: toDateText(date), day: date.getDate(), inMonth: date.getMonth() === calendarDate.value.getMonth() }
  })
})

function plansForDate(date: string) {
  return displayedPlans.value.filter((row) => row.pmEstDateTime === date)
    .sort((a, b) => a.pmSerialNo - b.pmSerialNo || a.frequencyNo.localeCompare(b.frequencyNo))
}
function frequencyName(frequencyNo: string) {
  const row = frequencies.find((item) => item.frequencyNo === frequencyNo)
  return row ? `${row.frequencyName}（${row.priority}）` : `${frequencyNo}（頻率資料缺漏）`
}
function selectedDayLabel() { return selectedDay.value ? dateLabel(selectedDay.value) : '尚未選取日期' }

function saveFixture(next: Fixture, message: string): boolean {
  if (!dev.value) return false
  try {
    if (!storageReady || window.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error('stale storage')
    const text = JSON.stringify(next); window.localStorage.setItem(storageKey.value, text); storageSnapshot = text
    fixture.value = next; notice.value = message; noticeKind.value = 'success'; return true
  } catch {
    notice.value = 'DEV 假資料無法保存或已在其他頁面變更，資料未變更；請重新整理。'
    noticeKind.value = 'error'; return false
  }
}
function resetContext(): void {
  fixture.value = loadFixture(); yearText.value = String(new Date().getFullYear()); monthText.value = String(new Date().getMonth() + 1)
  selectedEquipmentNo.value = 'EQP-1001'; loadedEquipmentNo.value = ''; calendarDate.value = new Date(new Date().getFullYear(), new Date().getMonth(), 1)
  selectedDay.value = ''; selectedSerialNo.value = ''; selectedPlanSnapshot.value = ''; cancelSnapshot.value = ''; criteriaSnapshot.value = ''
  showYearPicker.value = false; editorOpen.value = false; cancelConfirmOpen.value = false; resetConfirmOpen.value = false
  adjustedDate.value = ''; notice.value = dev.value && !storageReady ? 'DEV 假資料無法讀取，原始內容未覆蓋；請檢查或重新整理。' : ''; noticeKind.value = dev.value && !storageReady ? 'error' : 'success'; searchMessage.value = '請選擇年度、月份及設備，再按 Show。'
}
watch(() => [props.developmentPreview, props.currentUserNo] as const, resetContext, { flush: 'sync' })
watch(() => [yearText.value, monthText.value, selectedEquipmentNo.value] as const, () => {
  if (criteriaSnapshot.value && criteria() !== criteriaSnapshot.value) { selectedDay.value = ''; editorOpen.value = false; cancelConfirmOpen.value = false; searchMessage.value = '條件已變更，請按 Show 重新載入。' }
}, { flush: 'sync' })
watch(selectedSerialNo, () => { selectedPlanSnapshot.value = selectedPlanForAdjust.value ? JSON.stringify(selectedPlanForAdjust.value) : '' }, { flush: 'sync' })

function showCalendar() {
  if (!dev.value || editorOpen.value || cancelConfirmOpen.value || showYearPicker.value || resetConfirmOpen.value) return
  const typedYear = yearText.value.trim()
  const typedMonth = Number(monthText.value)
  const yearNumber = Number(typedYear)
  const year = typedYear.length < 4 ? yearNumber + 1911 : yearNumber
  if (!/^\d{1,4}$/.test(typedYear) || year < 1900 || year > 2200 || !Number.isInteger(typedMonth) || typedMonth < 1 || typedMonth > 12) {
    loadedEquipmentNo.value = ''; criteriaSnapshot.value = ''; selectedDay.value = ''
    searchMessage.value = '年度或月份格式錯誤；年度可輸入西元年或民國年，月份需為 1–12。'
    return
  }
  if (!selectedEquipment.value) {
    searchMessage.value = '請選擇有效設備。'
    return
  }
  loadedEquipmentNo.value = selectedEquipmentNo.value
  calendarDate.value = new Date(year, typedMonth - 1, 1)
  selectedDay.value = ''; criteriaSnapshot.value = criteria()
  searchMessage.value = `載入 ${selectedEquipmentNo.value} 的活動保養計畫；月曆依預估日期顯示。`
  if (storageReady) notice.value = ''
}

function equipmentChanged() {
  loadedEquipmentNo.value = ''; criteriaSnapshot.value = ''
  selectedDay.value = ''
  searchMessage.value = '設備已變更；按 Show 重新載入計畫。'
}

function moveMonth(offset: number) {
  if (!dev.value || criteriaDirty.value || editorOpen.value || cancelConfirmOpen.value || showYearPicker.value || resetConfirmOpen.value) return
  calendarDate.value = new Date(calendarDate.value.getFullYear(), calendarDate.value.getMonth() + offset, 1)
  yearText.value = String(calendarDate.value.getFullYear())
  monthText.value = String(calendarDate.value.getMonth() + 1)
  criteriaSnapshot.value = criteria()
  selectedDay.value = ''
  searchMessage.value = `顯示 ${selectedEquipmentNo.value} 的活動保養計畫。`
}

function selectDay(cell: CalendarCell) {
  if (!dev.value || criteriaDirty.value || !cell.inMonth || editorOpen.value || cancelConfirmOpen.value || showYearPicker.value || resetConfirmOpen.value) return
  selectedDay.value = cell.date
}

function openDayEditor(cell: CalendarCell) {
  if (!dev.value || criteriaDirty.value || !cell.inMonth || editorOpen.value || cancelConfirmOpen.value || showYearPicker.value || resetConfirmOpen.value) return
  selectedDay.value = cell.date
  const plans = plansForDate(cell.date)
  if (!plans.length) {
    notice.value = `${dateLabel(cell.date)} 沒有活動保養計畫。`
    noticeKind.value = 'error'
    return
  }
  selectedSerialNo.value = plans[0].serialNo
  selectedPlanSnapshot.value = JSON.stringify(plans[0])
  adjustedDate.value = cell.date
  editorOpen.value = true
}

function adjustPlan() {
  const plan = selectedPlanForAdjust.value
  if (!dev.value || criteriaDirty.value || !editorOpen.value || cancelConfirmOpen.value || !plan || !adjustedDate.value || !/^\d{4}-\d{2}-\d{2}$/.test(adjustedDate.value)) {
    notice.value = '請選擇保養頻率及有效的新預估日期。'
    noticeKind.value = 'error'
    return
  }
  if (fixture.value.plans.filter(row => row.serialNo === plan.serialNo).length !== 1 || JSON.stringify(plan) !== selectedPlanSnapshot.value) { notice.value = '計畫已變更或編號重複，請重新載入。'; noticeKind.value = 'error'; return }
  const next = clone(fixture.value)
  const target = next.plans.find((row) => row.serialNo === plan.serialNo)
  if (!target) {
    notice.value = '此計畫已不存在，請重新載入月曆。'
    noticeKind.value = 'error'
    return
  }
  target.pmEstDateTime = adjustedDate.value
  target.reviser = currentUser.value
  target.reviseDate = new Date().toLocaleString('sv-SE')
  if (!saveFixture(next, `已模擬調整 ${target.serialNo}：${dateLabel(plan.pmEstDateTime)} → ${dateLabel(target.pmEstDateTime)}。`)) return
  const staysInVisibleMonth = Number(adjustedDate.value.slice(0, 4)) === calendarDate.value.getFullYear()
    && Number(adjustedDate.value.slice(5, 7)) === calendarDate.value.getMonth() + 1
  selectedDay.value = staysInVisibleMonth ? adjustedDate.value : ''
  editorOpen.value = false
}

function requestCancelPlan() {
  if (!dev.value || criteriaDirty.value || !editorOpen.value || !sourceCancelTarget.value || fixture.value.plans.filter(row => row.serialNo === sourceCancelTarget.value?.serialNo).length !== 1 || JSON.stringify(sourceCancelTarget.value) !== selectedPlanSnapshot.value) { notice.value = '計畫已變更或編號重複，請重新載入。'; noticeKind.value = 'error'; return }
  cancelSnapshot.value = JSON.stringify([currentUser.value, sourceCancelTarget.value, fixture.value.logs.filter(row => row.serialNo === sourceCancelTarget.value?.serialNo)])
  cancelConfirmOpen.value = true
}

function cancelPlan() {
  const target = sourceCancelTarget.value
  if (!dev.value || criteriaDirty.value || !cancelConfirmOpen.value || !target || fixture.value.plans.filter(row => row.serialNo === target.serialNo).length !== 1 || JSON.stringify([currentUser.value, target, fixture.value.logs.filter(row => row.serialNo === target.serialNo)]) !== cancelSnapshot.value) { cancelConfirmOpen.value = false; notice.value = '計畫或歷程已變更，請重新確認。'; noticeKind.value = 'error'; return }
  const next = clone(fixture.value)
  const activeIndex = next.plans.findIndex((row) => row.serialNo === target.serialNo)
  if (activeIndex < 0) {
    notice.value = '此計畫已不存在，請重新載入月曆。'
    noticeKind.value = 'error'
    cancelConfirmOpen.value = false
    return
  }
  const removed = next.plans[activeIndex]
  if (!removed) return
  const priorLogCount = next.logs.filter((row) => row.serialNo === removed.serialNo).length
  if (priorLogCount > 0) {
    notice.value = `同 SerialNo 原有 ${priorLogCount} 筆 Log；依可讀舊 helper 範例，新增後刪除會影響 ${priorLogCount + 1} 筆，但 Core 預期 1 筆，整批回滾。假資料未變更。`
    noticeKind.value = 'error'
    cancelConfirmOpen.value = false
    editorOpen.value = false
    return
  }
  next.plans.splice(activeIndex, 1)
  next.logs.unshift({ ...removed, executeState: 0, logCreator: currentUser.value, logCreateDate: new Date().toLocaleString('sv-SE') })
  next.logs = next.logs.filter((row) => row.serialNo !== removed.serialNo)
  if (!saveFixture(next, `已按可讀舊 helper 順序模擬取消 ${removed.serialNo}；Plan Log 隨後也被清除。部署中的 helper 行為仍待確認。`)) return
  selectedDay.value = ''
  cancelConfirmOpen.value = false
  editorOpen.value = false
}

function chooseYearRange(row: YearBasis) {
  const year = Number(row.yearNo) + (row.yearNo.length < 4 ? 1911 : 0)
  yearText.value = String(year)
  calendarDate.value = new Date(year, calendarDate.value.getMonth(), 1)
  monthText.value = String(calendarDate.value.getMonth() + 1)
  showYearPicker.value = false
  selectedDay.value = ''
  searchMessage.value = `年度範圍 ${dateLabel(row.startDate)} 至 ${dateLabel(row.endDate)}。按 Show 載入設備計畫。`
}

function resetDevData() {
  if (!dev.value || !resetConfirmOpen.value) return
  try {
    if (!storageReady || window.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error('stale storage')
    window.localStorage.removeItem(storageKey.value); storageSnapshot = null
    fixture.value = seedFixture(); selectedDay.value = ''; resetConfirmOpen.value = false
    notice.value = '已重設本頁 DEV 假資料。'; noticeKind.value = 'success'
  } catch { notice.value = 'DEV 假資料無法重設或已在其他頁面變更；請重新整理。'; noticeKind.value = 'error'; resetConfirmOpen.value = false }
}

</script>

<template>
  <main v-if="dev" class="acc-plan-page">
    <div :inert="showYearPicker || editorOpen || cancelConfirmOpen || resetConfirmOpen">
    <header class="page-head">
      <div><p class="eyebrow">PM_ACCPLANADJ · DEV PREVIEW</p><h1>PM_ACC 保養計畫調整</h1><p>按設備與月份查看活動計畫；點日期查看計畫，雙擊有排程的日期進行調整。</p></div>
      <div class="head-actions"><span class="dev-tag">localStorage 假資料</span><button class="quiet" @click="resetConfirmOpen = true">重設假資料</button><button class="quiet" @click="emit('close')">返回</button></div>
    </header>

    <aside class="source-warning"><b>來源呼叫差異</b><span>選單名稱是 PM_ACCPLANADJ，但此 THEIL Form 呼叫一般 wsPM 的 Load/Edit/MoveEQPMaintenancePlan（標準 EquipmentNo 計畫）。THEIL 專用 ACC API 存在於 wsTHEIL，Form 沒有呼叫；此 DEV 依 Form 實際呼叫路徑模擬，資料庫對應需確認部署設定。</span></aside>

    <section class="panel search-panel">
      <div class="search-grid">
        <label>Year（西元或民國）<input v-model="yearText" inputmode="numeric" maxlength="4" @keyup.enter="showCalendar"></label>
        <label>Month<input v-model="monthText" type="number" min="1" max="12" @keyup.enter="showCalendar"></label>
        <label class="equipment-field">Equipment No<select v-model="selectedEquipmentNo" @change="equipmentChanged"><option v-for="item in availableEquipments" :key="item.equipmentNo" :value="item.equipmentNo">{{ item.equipmentNo }} · {{ item.equipmentName }}</option></select></label>
        <button class="primary" @click="showCalendar">Show</button>
        <button class="quiet" @click="showYearPicker = true">Year Range</button>
      </div>
      <div class="search-meta"><span>{{ selectedEquipment?.equipmentName ?? '未選設備' }}</span><span>年度範圍：{{ activeYearRange ? `${dateLabel(activeYearRange.startDate)} – ${dateLabel(activeYearRange.endDate)}` : '無年度定義資料' }}</span><span>{{ displayedPlans.length }} 筆活動計畫</span></div>
      <p class="search-message" role="status">{{ searchMessage }}</p>
      <p v-if="notice" class="notice" :class="noticeKind" role="status">{{ notice }}</p>
    </section>

    <div class="content-grid">
      <section class="panel calendar-panel">
        <div class="calendar-heading"><button class="quiet icon" aria-label="上一個月" @click="moveMonth(-1)">‹</button><div><p class="eyebrow">月曆</p><h2>{{ calendarTitle }}</h2></div><button class="quiet icon" aria-label="下一個月" @click="moveMonth(1)">›</button></div>
        <div class="weekday-row"><span v-for="day in ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat']" :key="day">{{ day }}</span></div>
        <div class="calendar-grid">
          <button v-for="cell in calendarCells" :key="cell.date" class="day-cell" :class="{ outside: !cell.inMonth, scheduled: plansForDate(cell.date).length > 0, chosen: selectedDay === cell.date }" :disabled="!cell.inMonth || criteriaDirty" :title="plansForDate(cell.date).map((row) => `${row.frequencyNo}: ${frequencyName(row.frequencyNo)}`).join('\n')" @click="selectDay(cell)" @dblclick="openDayEditor(cell)">
            <span class="day-number">{{ cell.day }}</span>
            <span v-for="row in plansForDate(cell.date).slice(0, 2)" :key="row.serialNo" class="plan-chip">{{ frequencyName(row.frequencyNo) }}</span>
            <span v-if="plansForDate(cell.date).length > 2" class="more-chip">+{{ plansForDate(cell.date).length - 2 }} 筆</span>
          </button>
        </div>
        <p class="calendar-help">橘色日期有保養計畫。雙擊該日期開啟頻率選擇與調整；畫面只顯示目前選定設備。</p>
      </section>

      <section class="panel day-panel">
        <div class="panel-heading"><div><p class="eyebrow">Plan Details</p><h2>{{ selectedDayLabel() }}</h2></div><span class="count-pill">{{ selectedDayPlans.length }} 筆</span></div>
        <div v-if="selectedDayPlans.length" class="plan-list">
          <article v-for="row in selectedDayPlans" :key="row.serialNo" class="plan-card">
            <div class="plan-card-head"><b>{{ frequencyName(row.frequencyNo) }}</b><span class="mono">{{ row.serialNo }}</span></div>
            <dl><div><dt>Frequency No</dt><dd>{{ row.frequencyNo }}</dd></div><div><dt>Equipment SOP</dt><dd>{{ row.pmEqpSopNo }}</dd></div><div><dt>PM SOP</dt><dd>{{ row.pmSopNo }}</dd></div><div><dt>PM Serial</dt><dd>{{ row.pmSerialNo }}</dd></div></dl>
          </article>
          <button class="primary full" @click="openDayEditor({ date: selectedDay, day: Number(selectedDay.slice(-2)), inMonth: true })">Adjust / Cancel Plan</button>
        </div>
        <div v-else class="empty-state"><span class="empty-icon">▦</span><b>選取有計畫的日期</b><p>單擊月曆日期可查看該日計畫；雙擊後調整預估日期或取消計畫。</p></div>
        <div class="log-callout"><b>來源批次順序待確認</b><span>Core 先新增 ExecuteState=0 的 Log，再刪活動列，最後刪同 SerialNo 全部 Log。可讀舊 helper 範例依序執行且預期刪除 1 列：沒有舊 Log 時，新 Log 也會被刪；已有舊 Log 時可能因筆數不符而整批回滾。此 DEV 僅模擬該舊範例，實際部署 DLL 尚未核實。</span></div>
        <div v-if="visibleLogs.length" class="history-list">
          <div class="history-heading"><b>Recent Plan Log</b><span>{{ visibleLogs.length }} 筆</span></div>
          <article v-for="row in visibleLogs" :key="row.serialNo" class="history-row"><b>{{ row.serialNo }}</b><span>{{ row.frequencyNo }} · {{ frequencyName(row.frequencyNo) }}</span><span>ExecuteState {{ row.executeState }} · {{ dateLabel(row.pmEstDateTime) }}</span><small>{{ row.logCreator }} · {{ row.logCreateDate }}</small></article>
        </div>
      </section>
    </div>

    </div>
    <div v-if="resetConfirmOpen" class="overlay"><section class="dialog small-dialog" role="alertdialog" aria-modal="true"><div class="dialog-body"><h2>確認重設 DEV 假資料？</h2><p>此操作會移除目前使用者的本頁合成資料。</p><div class="dialog-actions"><button class="quiet" @click="resetConfirmOpen = false">取消</button><button class="danger" @click="resetDevData">確認重設</button></div></div></section></div>
    <div v-if="editorOpen" class="overlay" :inert="cancelConfirmOpen" @click.self="editorOpen = false">
      <section class="dialog" role="dialog" aria-modal="true" aria-labelledby="adjust-title">
        <header class="dialog-head"><div><p class="eyebrow">{{ selectedEquipmentNo }} · {{ dateLabel(selectedDay) }}</p><h2 id="adjust-title">保養計畫調整</h2></div><button class="quiet" aria-label="關閉" @click="editorOpen = false">×</button></header>
        <div class="dialog-body">
          <p v-if="notice && noticeKind === 'error'" class="notice error" role="alert">{{ notice }}</p>
          <label>Frequency No<select v-model="selectedSerialNo"><option v-for="row in selectedDayPlans" :key="row.serialNo" :value="row.serialNo">{{ row.frequencyNo }} · {{ frequencyName(row.frequencyNo) }} · {{ row.serialNo }}</option></select></label>
          <div v-if="selectedPlanForAdjust" class="current-plan"><span>{{ frequencyName(selectedPlanForAdjust.frequencyNo) }}</span><span>PM Serial {{ selectedPlanForAdjust.pmSerialNo }}</span><span>SerialNo {{ selectedPlanForAdjust.serialNo }}</span></div>
          <label>New PM Estimated Date<input v-model="adjustedDate" type="date"></label>
          <div class="dialog-actions"><button class="primary" :disabled="!selectedPlanForAdjust" @click="adjustPlan">Adjust Date</button><button class="danger" :disabled="!sourceCancelTarget" @click="requestCancelPlan">Cancel Plan</button></div>
          <p class="source-footnote">來源取消事件固定傳入當日第一筆，可能誤取消；DEV 為避免誤改，改為確認目前選取的 SerialNo，正式路徑仍待核。</p>
        </div>
      </section>
    </div>

    <div v-if="cancelConfirmOpen" class="overlay top-overlay" @click.self="cancelConfirmOpen = false">
      <section class="dialog small-dialog" role="alertdialog" aria-modal="true" aria-labelledby="cancel-title">
        <header class="dialog-head"><div><p class="eyebrow">原始程式行為</p><h2 id="cancel-title">確認取消活動計畫</h2></div></header>
        <div class="dialog-body"><p v-if="notice && noticeKind === 'error'" class="notice error" role="alert">{{ notice }}</p><p>來源 Form 會誤取當日第一筆；此 DEV 改為作用於以下所選計畫。Core 的最後一條命令仍會刪除同 SerialNo 的全部 Plan Log；可讀舊 helper 範例若依序執行，剛新增的 Log 也會被刪除。</p><div v-if="sourceCancelTarget" class="cancel-target"><b>{{ sourceCancelTarget.serialNo }}</b><span>{{ sourceCancelTarget.frequencyNo }} · {{ frequencyName(sourceCancelTarget.frequencyNo) }}</span></div><p>DEV 按舊 helper 範例模擬：原本沒有同序號 Log 時，活動列刪除但不保留歷史；如有舊 Log，預期列數不符會回滾。實際部署 DLL 仍待確認。</p></div>
        <footer class="dialog-foot"><button class="quiet" @click="cancelConfirmOpen = false">返回</button><button class="danger" @click="cancelPlan">確認取消</button></footer>
      </section>
    </div>

    <div v-if="showYearPicker" class="overlay" @click.self="showYearPicker = false">
      <section class="dialog small-dialog" role="dialog" aria-modal="true" aria-labelledby="year-title">
        <header class="dialog-head"><div><p class="eyebrow">tblSYSYearDefinitionBasis 假資料</p><h2 id="year-title">選擇年度區間</h2></div><button class="quiet" @click="showYearPicker = false">×</button></header>
        <div class="year-list"><button v-for="row in yearBasis" :key="row.yearNo" class="year-option" @click="chooseYearRange(row)"><b>{{ row.yearNo.length < 4 ? `民國 ${row.yearNo}` : row.yearNo }}</b><span>{{ dateLabel(row.startDate) }} – {{ dateLabel(row.endDate) }}</span></button></div>
        <footer class="dialog-foot"><span>選取後請按 Show 載入設備計畫。</span><button class="quiet" @click="showYearPicker = false">關閉</button></footer>
      </section>
    </div>
  </main>
  <main v-else class="disabled-preview">PM_ACC 保養計畫調整僅提供 Vite DEV 假資料預覽。</main>
</template>

<style scoped>
.acc-plan-page{height:100%;min-height:0;overflow:auto;padding:22px;background:#f3f6fa;color:#172437;font:13px/1.45 "Segoe UI",Arial,sans-serif}.page-head,.calendar-heading,.panel-heading,.dialog-head,.dialog-foot{display:flex;align-items:center;justify-content:space-between;gap:14px}.page-head{margin-bottom:15px}.page-head h1,.calendar-heading h2,.panel-heading h2,.dialog-head h2{margin:0;color:#152338}.page-head h1{font-size:24px}.page-head p{margin:5px 0 0;color:#69778a}.eyebrow{margin:0 0 3px;color:#3978b7;font-size:10px;font-weight:800;letter-spacing:.08em}.head-actions{display:flex;align-items:center;gap:8px}.dev-tag,.count-pill{padding:5px 9px;border-radius:999px;background:#e0f2fe;color:#075985;font-size:10px;font-weight:800}.source-warning{display:flex;gap:10px;align-items:flex-start;margin-bottom:13px;padding:11px 13px;border:1px solid #f5d08a;border-radius:9px;background:#fff8e7;color:#7a5412}.source-warning b{white-space:nowrap}.panel{margin-bottom:14px;padding:15px 17px;border:1px solid #dfe6ef;border-radius:12px;background:#fff;box-shadow:0 2px 8px #1523380a}.search-grid{display:grid;grid-template-columns:150px 110px minmax(230px,1fr) auto auto;align-items:end;gap:11px}.search-grid label,.dialog-body label{display:grid;gap:5px;color:#536278;font-size:11px;font-weight:700}.search-grid input,.search-grid select,.dialog-body input,.dialog-body select{height:35px;padding:0 9px;border:1px solid #d4dde8;border-radius:7px;background:#fff;color:#1f2937;font:inherit}.search-meta{display:flex;gap:18px;flex-wrap:wrap;margin-top:12px;color:#607087;font-size:11px}.search-message{margin:9px 0 0;color:#607087}.notice{margin:9px 0 0;padding:8px 10px;border-radius:7px}.notice.success{background:#ecfdf3;color:#17643b}.notice.error{background:#fff1f0;color:#a12c28}.content-grid{display:grid;grid-template-columns:minmax(530px,1.6fr) minmax(300px,1fr);gap:14px;align-items:start}.calendar-heading{margin-bottom:13px}.calendar-heading h2{font-size:19px}.icon{width:35px;height:35px;padding:0;font-size:22px}.weekday-row,.calendar-grid{display:grid;grid-template-columns:repeat(7,minmax(0,1fr));gap:4px}.weekday-row{margin-bottom:5px;color:#718096;text-align:center;font-size:10px;font-weight:800}.weekday-row span{padding:7px 0}.day-cell{display:flex;min-height:94px;flex-direction:column;align-items:stretch;gap:3px;padding:6px;border:1px solid #e3e9f0;border-radius:7px;background:#fff;color:#213047;text-align:left;cursor:pointer}.day-cell:hover:not(:disabled){border-color:#8bb6e4;background:#f7fbff}.day-cell.scheduled{border-color:#f4b27a;background:#fff8f1}.day-cell.chosen{outline:2px solid #4089cb;outline-offset:1px}.day-cell.outside{border-color:transparent;background:#f6f8fb;color:#bac3ce}.day-cell:disabled{cursor:default}.day-number{font-size:11px;font-weight:800}.plan-chip,.more-chip{overflow:hidden;color:#794311;font-size:9px;text-overflow:ellipsis;white-space:nowrap}.more-chip{color:#536b89}.calendar-help{margin:10px 0 0;color:#738196;font-size:10px}.panel-heading{margin-bottom:12px}.panel-heading h2{font-size:17px}.plan-list{display:grid;gap:9px}.plan-card{padding:11px;border:1px solid #e2e8f0;border-radius:9px;background:#fbfcfe}.plan-card-head{display:flex;justify-content:space-between;gap:8px;margin-bottom:8px}.plan-card dl{display:grid;gap:5px;margin:0}.plan-card dl>div{display:grid;grid-template-columns:110px 1fr;gap:8px}.plan-card dt{color:#758399}.plan-card dd{margin:0;overflow-wrap:anywhere;color:#334155}.mono{font-family:Consolas,monospace;font-size:10px;color:#536278}.empty-state{display:grid;justify-items:center;padding:32px 12px;color:#718096;text-align:center}.empty-state b{margin-top:8px;color:#334155}.empty-state p{max-width:260px}.empty-icon{font-size:30px;color:#99b1cc}.log-callout{display:grid;gap:4px;margin-top:16px;padding:10px;border-radius:8px;background:#f1f5f9;color:#607087;font-size:10px}.log-callout b{color:#36465d}.full{width:100%;margin-top:5px}.overlay{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:18px;background:#0b152966}.top-overlay{z-index:1010}.dialog{width:min(520px,100%);overflow:hidden;border:1px solid #dbe3ed;border-radius:13px;background:#fff;box-shadow:0 24px 64px #0b152940}.small-dialog{width:min(440px,100%)}.dialog-head{padding:16px 18px;border-bottom:1px solid #e7edf4}.dialog-head h2{font-size:18px}.dialog-body{display:grid;gap:13px;padding:17px 18px}.current-plan,.cancel-target{display:grid;gap:5px;padding:10px;border-radius:8px;background:#f4f7fb;color:#4b5d74;font-size:11px}.dialog-actions{display:flex;gap:9px}.source-footnote{margin:0;padding:9px;border-left:3px solid #e4a340;background:#fff9ec;color:#805d20;font-size:10px}.dialog-foot{padding:13px 18px;border-top:1px solid #e7edf4;color:#758196;font-size:10px}.year-list{display:grid;gap:6px;padding:15px}.year-option{display:flex;justify-content:space-between;gap:14px;padding:11px;border:1px solid #dfe6ef;border-radius:8px;background:#fff;color:#46566d;text-align:left;cursor:pointer}.year-option:hover{border-color:#7da9d6;background:#f5faff}.year-option b{color:#23364d}.cancel-target b{color:#8f2d28}.danger{border:1px solid #b53b35;background:#b53b35;color:#fff}.primary,.quiet,.danger{min-height:34px;padding:0 12px;border-radius:7px;font:inherit;font-weight:700;cursor:pointer}.primary{border:1px solid #2563a6;background:#2563a6;color:#fff}.primary:hover{background:#1c4f87}.quiet{border:1px solid #d7e0ea;background:#fff;color:#394b62}.quiet:hover{background:#f5f8fb}.danger:hover{background:#922d28}.primary:disabled,.danger:disabled{opacity:.48;cursor:not-allowed}.disabled-preview{padding:20px;color:#596579}
@media(max-width:1050px){.content-grid{grid-template-columns:1fr}.search-grid{grid-template-columns:1fr 1fr}.equipment-field{grid-column:1/-1}.day-cell{min-height:75px}}
@media(max-width:620px){.acc-plan-page{padding:14px}.page-head{align-items:flex-start;flex-direction:column}.head-actions{flex-wrap:wrap}.search-grid{grid-template-columns:1fr 1fr}.search-grid .equipment-field{grid-column:1/-1}.search-grid button{width:100%}.day-cell{min-height:60px;padding:4px}.plan-chip{display:none}.calendar-grid{gap:2px}.weekday-row{font-size:9px}}
.history-list{display:grid;gap:7px;margin-top:14px}.history-heading{display:flex;justify-content:space-between;color:#52647d;font-size:10px}.history-row{display:grid;gap:3px;padding:9px;border:1px solid #e3e9f0;border-radius:8px;background:#fcfdff;font-size:10px;color:#627188}.history-row b{color:#334155}.history-row small{color:#8793a3}
</style>
