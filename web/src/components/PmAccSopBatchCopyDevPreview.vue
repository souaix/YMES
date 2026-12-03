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
type Plan = { serialNo: string; sopNo: string; equipmentNo: string; date: string; state: number }
type PlanLog = { serialNo: string; sopNo: string; equipmentNo: string; date: string; executeState: number; logCreator: string; logDate: string }
type Fixture = { version: 1; nextNo: number; rows: Sop[]; plans: Plan[]; logs: PlanLog[] }
type Frequency = { no: string; name: string; kind: 'period' | 'weekly' | 'monthly' | 'yearly'; period?: number; weekday?: number; day?: number; month?: number }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), {
  developmentPreview: false,
  currentUserNo: '',
})
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo?.trim()))
const currentUser = computed(() => props.currentUserNo?.trim() ?? '')
const storageKey = computed(() => 'ymes.dev.pm.acc-sop-basis.v1:' + encodeURIComponent(currentUser.value))
let storageSnapshot: string | null = null
let storageReady = false
const frequencies: Frequency[] = [
  { no: 'FREQ-30D', name: '每 30 天', kind: 'period', period: 30 },
  { no: 'FREQ-WEEK-MON', name: '每週一', kind: 'weekly', weekday: 1 },
  { no: 'FREQ-MONTH-15', name: '每月 15 日', kind: 'monthly', day: 15 },
  { no: 'FREQ-YEAR-1215', name: '每年 12 月 15 日', kind: 'yearly', month: 12, day: 15 },
]

function todayText() {
  const now = new Date()
  return dateText(now)
}
function dateText(value: Date) {
  return value.getFullYear() + '-' + String(value.getMonth() + 1).padStart(2, '0') + '-' + String(value.getDate()).padStart(2, '0')
}
function shiftDate(value: string, days: number) {
  const [year, month, day] = value.split('-').map(Number)
  const result = new Date(Date.UTC(year, month - 1, day + days))
  return result.toISOString().slice(0, 10)
}
function addMonth(value: string) {
  const [year, month, day] = value.split('-').map(Number)
  const first = new Date(Date.UTC(year, month, 1))
  const lastDay = new Date(Date.UTC(first.getUTCFullYear(), first.getUTCMonth() + 1, 0)).getUTCDate()
  return new Date(Date.UTC(first.getUTCFullYear(), first.getUTCMonth(), Math.min(day, lastDay))).toISOString().slice(0, 10)
}
function seedFixture(): Fixture {
  const created = '2026-11-26 08:40:00'
  return {
    version: 1,
    nextNo: 4,
    rows: [
      { no: 'ACC-SOP-2026-VLV-01', year: 2026, equipmentType: 'VALVE', frequencyNo: 'FREQ-MONTH-15', pmsopNo: 'SOP-VLV-010', hurryTime: 12, overDueTime: 24, beforeDay: 7, autoCreateWo: true, createAndReleaseWo: false, lockEquipment: false, equipmentState: '', autoEmail: true, toleranceQty: 0, creator: 'E1048', createDate: created, reviser: '', reviseDate: '', description: '一般閥件月保養；由計畫日提前 7 天建立工單。', dataStamp: 2 },
      { no: 'ACC-SOP-2026-SEN-02', year: 2026, equipmentType: 'SENSOR', frequencyNo: 'FREQ-WEEK-MON', pmsopNo: 'SOP-SEN-020', hurryTime: 8, overDueTime: 16, beforeDay: 0, autoCreateWo: false, createAndReleaseWo: false, lockEquipment: true, equipmentState: 'EQP-PM', autoEmail: false, toleranceQty: 0, creator: 'E1048', createDate: created, reviser: 'E1022', reviseDate: '2026-11-29 14:30:00', description: '校驗期間鎖定設備並切換至保養狀態。', dataStamp: 5 },
      { no: 'ACC-SOP-2027-VLV-01', year: 2027, equipmentType: 'VALVE', frequencyNo: 'FREQ-30D', pmsopNo: 'SOP-VLV-010', hurryTime: 12, overDueTime: 24, beforeDay: 5, autoCreateWo: true, createAndReleaseWo: true, lockEquipment: true, equipmentState: 'EQP-PM', autoEmail: true, toleranceQty: 0, creator: 'E1103', createDate: created, reviser: '', reviseDate: '', description: 'DEV 假資料：自動開單並立即下線。', dataStamp: 1 },
    ],
    plans: [
      { serialNo: '261128-000000101', sopNo: 'ACC-SOP-2026-VLV-01', equipmentNo: 'ACC-V-1001', date: '2026-12-15', state: 1 },
      { serialNo: '261128-000000102', sopNo: 'ACC-SOP-2026-VLV-01', equipmentNo: 'ACC-V-1001', date: '2027-01-15', state: 1 },
      { serialNo: '261128-000000103', sopNo: 'ACC-SOP-2026-VLV-01', equipmentNo: 'ACC-V-1004', date: '2026-12-15', state: 1 },
      { serialNo: '261128-000000201', sopNo: 'ACC-SOP-2026-SEN-02', equipmentNo: 'ACC-S-2001', date: '2026-12-07', state: 1 },
    ],
    logs: [{ serialNo: '261101-000000023', sopNo: 'ACC-SOP-2026-VLV-01', equipmentNo: 'ACC-V-1005', date: '2026-11-15', executeState: 4, logCreator: 'E1048', logDate: '2026-11-20 10:15:00' }],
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
      && Array.isArray(value.plans) && value.plans.every(validPlan) && Array.isArray(value.logs) && value.logs.every(validLog)) { storageReady = true; return value }
  } catch { /* Preserve unreadable storage. */ }
  return { version: 1, nextNo: 1, rows: [], plans: [], logs: [] }
}
function clone<T>(value: T): T { return JSON.parse(JSON.stringify(value)) as T }
function nowText() {
  const now = new Date()
  return dateText(now) + ' ' + now.toTimeString().slice(0, 8)
}
function saveFixture(next: Fixture, message: string) {
  try {
    if (!dev.value || !storageReady || window.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error('invalid or stale storage')
    const raw = JSON.stringify(next); window.localStorage.setItem(storageKey.value, raw); storageSnapshot = raw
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
function scheduleDates(freqNo: string, startDate: string, endDate: string, nowDate: string) {
  if (!validDate(startDate) || !validDate(endDate)) return [] as string[]
  const rule = frequencies.find((row) => row.no === freqNo)
  if (!rule) return [] as string[]
  const start = startDate > nowDate ? startDate : shiftDate(nowDate, 1)
  const result: string[] = []
  if (start > endDate) return result
  if (rule.kind === 'period') {
    for (let date = start; date <= endDate; date = shiftDate(date, rule.period ?? 1)) result.push(date)
  } else if (rule.kind === 'weekly') {
    const [year, month, day] = start.split('-').map(Number)
    const weekday = new Date(Date.UTC(year, month - 1, day)).getUTCDay()
    let date = shiftDate(start, ((rule.weekday ?? 0) - weekday + 7) % 7)
    while (date <= endDate) { result.push(date); date = shiftDate(date, 7) }
  } else if (rule.kind === 'monthly') {
    const [year, month] = start.split('-').map(Number)
    let date = new Date(Date.UTC(year, month - 1, rule.day ?? 1)).toISOString().slice(0, 10)
    if (date >= start && date <= endDate) result.push(date)
    for (date = addMonth(date); date <= endDate; date = addMonth(date)) result.push(date)
  } else {
    const year = Number(start.slice(0, 4))
    const month = rule.month ?? 1
    const day = rule.day ?? 1
    const lastDay = new Date(Date.UTC(year, month, 0)).getUTCDate()
    const date = new Date(Date.UTC(year, month - 1, Math.min(day, lastDay))).toISOString().slice(0, 10)
    if (date >= start && date <= endDate) result.push(date)
  }
  return result
}
function validDate(value: string) {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(value)) return false
  const date = new Date(value + 'T00:00:00Z')
  return Number.isFinite(date.getTime()) && date.toISOString().slice(0, 10) === value
}

const fixture = ref<Fixture>(readFixture())
const sourceYear = ref('')
const equipmentType = ref('')
const targetYear = ref(String(new Date().getFullYear()))
const launchDate = ref(todayText())
const selectedNos = ref<string[]>([])
const notice = ref(dev.value && !storageReady ? 'DEV 假資料無法讀取，原始內容未覆蓋。' : '')
const noticeKind = ref<'success' | 'warning' | 'error'>(dev.value && !storageReady ? 'error' : 'warning')
const confirmCount = ref(0)
const dialog = ref<'copy' | 'reset' | null>(null)
const copySnapshot = ref('')
const copyTargets = ref<string[]>([])
watch([sourceYear, equipmentType], () => { selectedNos.value = []; confirmCount.value = 0 }, { flush: 'sync' })
watch(() => [props.developmentPreview, props.currentUserNo] as const, () => {
  fixture.value = readFixture(); sourceYear.value = ''; equipmentType.value = ''; targetYear.value = String(new Date().getFullYear()); launchDate.value = todayText()
  selectedNos.value = []; dialog.value = null; copySnapshot.value = ''; copyTargets.value = []; confirmCount.value = 0
  notice.value = dev.value && !storageReady ? 'DEV 假資料無法讀取，原始內容未覆蓋。' : ''; noticeKind.value = dev.value && !storageReady ? 'error' : 'warning'
}, { flush: 'sync' })
const sourceYears = computed(() => [...new Set(fixture.value.rows.map((row) => row.year))].sort((a, b) => a - b))
const equipmentTypes = computed(() => [...new Set(fixture.value.rows.map((row) => row.equipmentType))].sort())
const rows = computed(() => fixture.value.rows
  .filter((row) => (!sourceYear.value || String(row.year) === sourceYear.value) && (!equipmentType.value || row.equipmentType === equipmentType.value))
  .sort((a, b) => a.no.localeCompare(b.no)))
const selectedRows = computed(() => rows.value.filter((row) => selectedNos.value.includes(row.no)))
const targetEndDate = computed(() => targetYear.value + '-12-31')
const projected = computed(() => selectedRows.value.map((row) => {
  const equipment = [...new Set(fixture.value.plans.filter((plan) => plan.sopNo === row.no).map((plan) => plan.equipmentNo))]
  const dates = scheduleDates(row.frequencyNo, launchDate.value, targetEndDate.value, todayText())
  return { row, equipmentCount: equipment.length, dates, planCount: equipment.length * dates.length }
}))
const projectedPlanCount = computed(() => projected.value.reduce((sum, row) => sum + row.planCount, 0))

function toggleRow(no: string) {
  if (!dev.value || dialog.value || !rows.value.some(row => row.no === no)) return
  selectedNos.value = selectedNos.value.includes(no) ? selectedNos.value.filter((value) => value !== no) : [...selectedNos.value, no]
}
function selectVisible(value: boolean) {
  if (!dev.value || dialog.value) return
  const visible = rows.value.map((row) => row.no)
  selectedNos.value = value
    ? [...new Set([...selectedNos.value, ...visible])]
    : selectedNos.value.filter((no) => !visible.includes(no))
}
function copySelected() {
  if (!dev.value || dialog.value || !storageReady) return
  if (!selectedRows.value.length) { notice.value = '請先勾選要複製的 PMEQPSOPNo。'; noticeKind.value = 'error'; return }
  if (!validDate(launchDate.value) || !['2026','2027','2028','2029'].includes(targetYear.value) || launchDate.value.slice(0, 4) !== targetYear.value) {
    notice.value = 'PlanLaunchDate 的年份必須與 New PMYearNo 相同。'
    noticeKind.value = 'error'
    return
  }
  if (selectedRows.value.length !== selectedNos.value.length || selectedRows.value.some(row => !frequencies.some(freq => freq.no === row.frequencyNo))) { notice.value = '來源選取或頻率已失效，未複製。'; noticeKind.value = 'error'; return }
  if (projected.value.some(item => item.dates.some(date => date < launchDate.value || date > targetEndDate.value))) { notice.value = 'DEV 日期預覽早於起始日或超出年度，請先核實來源規則。'; noticeKind.value = 'error'; return }
  copyTargets.value = [...selectedNos.value]
  copySnapshot.value = JSON.stringify([currentUser.value, copyTargets.value, fixture.value, targetYear.value, launchDate.value, todayText()])
  dialog.value = 'copy'
}
function confirmCopy() {
  if (!dev.value || dialog.value !== 'copy') return
  if (copySnapshot.value !== JSON.stringify([currentUser.value, selectedNos.value, fixture.value, targetYear.value, launchDate.value, todayText()])) { dialog.value = null; notice.value = '來源或條件已變更，請重新確認。'; noticeKind.value = 'error'; return }
  const next = clone(fixture.value)
  const createdAt = nowText()
  let planTotal = 0
  const serials = new Set([...next.plans.map(row => row.serialNo), ...next.logs.map(row => row.serialNo)])
  for (const source of selectedRows.value) {
    if (!Number.isSafeInteger(next.nextNo) || next.nextNo >= Number.MAX_SAFE_INTEGER) { dialog.value = null; notice.value = 'DEV SOP 編號已達上限，未複製。'; noticeKind.value = 'error'; return }
    const newNo = 'ACC-SOP-' + targetYear.value + '-' + source.equipmentType.slice(0, 3) + '-' + String(next.nextNo++).padStart(4, '0')
    if (next.rows.some(row => row.no === newNo)) { dialog.value = null; notice.value = '產生的 DEV SOP 編號已存在，未複製。'; noticeKind.value = 'error'; return }
    next.rows.push({
      ...clone(source), no: newNo, year: Number(targetYear.value), creator: currentUser.value,
      createDate: createdAt, reviser: '', reviseDate: '', dataStamp: 1,
    })
    const equipment = [...new Set(next.plans.filter((plan) => plan.sopNo === source.no).map((plan) => plan.equipmentNo))]
    const dates = scheduleDates(source.frequencyNo, launchDate.value, targetEndDate.value, todayText())
    const serialPrefix = createdAt.slice(2, 4) + createdAt.slice(5, 7) + createdAt.slice(8, 10) + '-'
    let serial = 1
    for (const existing of serials) {
      if (!existing.startsWith(serialPrefix)) continue
      const suffix = existing.slice(serialPrefix.length)
      if (!/^\d+$/.test(suffix)) { dialog.value = null; notice.value = 'DEV 計畫序號格式不明，未複製。'; noticeKind.value = 'error'; return }
      const number = Number(suffix)
      if (!Number.isSafeInteger(number) || number >= Number.MAX_SAFE_INTEGER) { dialog.value = null; notice.value = 'DEV 計畫序號已達上限，未複製。'; noticeKind.value = 'error'; return }
      serial = Math.max(serial, number + 1)
    }
    for (const equipmentNo of equipment) {
      for (const date of dates) {
        if (!Number.isSafeInteger(serial) || serial >= Number.MAX_SAFE_INTEGER) { dialog.value = null; notice.value = 'DEV 計畫序號已達上限，未複製。'; noticeKind.value = 'error'; return }
        const serialNo = serialPrefix + String(serial++).padStart(9, '0')
        if (serials.has(serialNo)) { dialog.value = null; notice.value = 'DEV 計畫序號重複，未複製。'; noticeKind.value = 'error'; return }
        serials.add(serialNo); next.plans.push({ serialNo, sopNo: newNo, equipmentNo, date, state: 1 })
        planTotal += 1
      }
    }
  }
  if (!saveFixture(next, `DEV 已建立 ${selectedRows.value.length} 筆新年度 SOP，並展開 ${planTotal} 筆計畫；每筆新 SOP 都沿用舊 SOP 活動計畫中的設備清單。`)) { dialog.value = null; return }
  dialog.value = null
  confirmCount.value = selectedRows.value.length
  selectedNos.value = []
}
function resetDevData() {
  if (!dev.value || dialog.value !== 'reset') return
  try {
    if (!storageReady || window.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error()
    window.localStorage.removeItem(storageKey.value); storageSnapshot = null
  } catch { dialog.value = null; notice.value = 'DEV 假資料無法重設或已在其他頁面變更，原始內容未覆蓋。'; noticeKind.value = 'error'; return }
  fixture.value = seedFixture()
  selectedNos.value = []
  sourceYear.value = ''
  equipmentType.value = ''
  targetYear.value = String(new Date().getFullYear())
  launchDate.value = todayText()
  confirmCount.value = 0
  notice.value = '已重設本頁 DEV 假資料。'
  noticeKind.value = 'success'
  dialog.value = null
}
</script>

<template>
  <main v-if="dev" class="acc-sop-batch-page">
    <div :inert="Boolean(dialog)">
    <header class="page-head">
      <div><p class="eyebrow">PM_ACCSOPBATCH · DEV PREVIEW</p><h1>PM_ACC SOP 批次複製</h1><p>複製年度 SOP 基本資料，並依來源活動計畫設備展開新年度保養日期。</p></div>
      <div class="head-actions"><span class="dev-tag">隔離 localStorage 假資料</span><button class="quiet" @click="dialog = 'reset'">重設假資料</button><button class="quiet" @click="emit('close')">返回</button></div>
    </header>

    <aside class="source-warning"><b>來源呼叫差異</b><span>Core 會複製 SOP 欄位，並重新依 New PM Year、PlanLaunchDate 和 Frequency 產生日期；設備名單取自舊 SOP 活動計畫的 distinct EquipmentNo。Form 傳入 XML 節點名稱為 &lt;eqpsop&gt;，但 Service 解析 &lt;accsop&gt;，照目前原始碼組合可能讓選取清單變成空集合。DEV 依畫面意圖模擬已勾選的來源。逐筆 SQL 失敗只累加 ErrMsg，Service 仍將整體結果回報 success。</span></aside>

    <section class="panel filters">
      <label>來源 PM Year<select v-model="sourceYear"><option value="">全部年度</option><option v-for="year in sourceYears" :key="year" :value="String(year)">{{ year }}</option></select></label>
      <label>Accessory Type<select v-model="equipmentType"><option value="">全部類別</option><option v-for="type in equipmentTypes" :key="type" :value="type">{{ type }}</option></select></label>
      <button class="quiet" @click="sourceYear = ''; equipmentType = ''">清除篩選</button>
      <span class="filter-count">符合 {{ rows.length }} 筆</span>
    </section>

    <section class="panel target-panel">
      <div class="section-title"><div><p class="eyebrow">COPY TARGET</p><h2>目標年度與計畫起始日</h2></div><span class="count-pill">預計 {{ projectedPlanCount }} 筆活動計畫</span></div>
      <div class="target-fields">
        <label>New PMYearNo<select v-model="targetYear"><option v-for="year in [2026, 2027, 2028, 2029]" :key="year" :value="String(year)">{{ year }}</option></select></label>
        <label>PlanLaunchDate<input v-model="launchDate" type="date"></label>
        <div class="target-note">年度結束日取 Year Definition；DEV 範例以 12/31 為年度末。輸入日期年份需與新年度一致。</div>
      </div>
    </section>

    <section class="panel list-panel">
      <header class="section-title"><div><p class="eyebrow">SOURCE SOP BASIS</p><h2>勾選要複製的 SOP</h2></div><div class="select-actions"><button class="quiet" @click="selectVisible(true)">全選目前結果</button><button class="quiet" @click="selectVisible(false)">取消目前結果</button></div></header>
      <div class="table-scroll"><table><thead><tr><th class="check-cell">選取</th><th>PMEQPSOPNo</th><th>PM Year</th><th>Accessory Type</th><th>Frequency</th><th>PM SOP No</th><th>活動設備</th><th>新年度日期</th><th>預估計畫列</th></tr></thead>
        <tbody><tr v-for="row in rows" :key="row.no" :class="{ selected: selectedNos.includes(row.no) }" @click="toggleRow(row.no)">
          <td class="check-cell"><input type="checkbox" :checked="selectedNos.includes(row.no)" @click.stop @change="toggleRow(row.no)"></td><td class="mono">{{ row.no }}</td><td>{{ row.year }}</td><td>{{ row.equipmentType }}</td><td>{{ frequencies.find((freq) => freq.no === row.frequencyNo)?.name || row.frequencyNo }}</td><td class="mono">{{ row.pmsopNo }}</td>
          <td>{{ new Set(fixture.plans.filter((plan) => plan.sopNo === row.no).map((plan) => plan.equipmentNo)).size }}</td>
          <td>{{ frequencies.find((freq) => freq.no === row.frequencyNo) ? scheduleDates(row.frequencyNo, launchDate, targetEndDate, todayText()).length : '未知頻率' }}</td>
          <td>{{ new Set(fixture.plans.filter((plan) => plan.sopNo === row.no).map((plan) => plan.equipmentNo)).size * scheduleDates(row.frequencyNo, launchDate, targetEndDate, todayText()).length }}</td>
        </tr><tr v-if="!rows.length"><td colspan="9" class="empty">目前篩選沒有 SOP 假資料。</td></tr></tbody>
      </table></div>
      <footer class="list-foot"><span>已選 {{ selectedNos.length }} 筆；預估涵蓋 {{ projected.reduce((sum, row) => sum + row.equipmentCount, 0) }} 組來源設備。</span><span>單筆來源若沒有活動計畫，只新增 SOP 主檔。</span></footer>
    </section>

    <p v-if="notice" class="notice" :class="noticeKind" role="status">{{ notice }}</p>
    <section v-if="projected.length" class="panel preview-panel"><div class="section-title"><div><p class="eyebrow">PLAN PREVIEW</p><h2>展開概況</h2></div><strong>{{ selectedRows.length }} 筆 SOP · {{ projectedPlanCount }} 筆計畫</strong></div>
      <div class="preview-grid"><article v-for="item in projected" :key="item.row.no"><b>{{ item.row.no }}</b><span>{{ item.equipmentCount }} 台設備 × {{ item.dates.length }} 個日期</span><small>{{ item.dates.slice(0, 4).join('、') || '無符合日期' }}{{ item.dates.length > 4 ? ' …' : '' }}</small></article></div>
      <div class="confirm-row"><span>Target {{ targetYear }} · PlanLaunchDate {{ launchDate || '未填' }}</span><button class="primary" :disabled="!selectedRows.length || !storageReady" @click="copySelected">Confirm Batch Copy</button></div>
    </section>
    <section v-else class="panel empty-preview">先勾選來源 SOP，這裡會顯示新年度日期與設備展開數。</section>
    <p v-if="confirmCount" class="sr-only" role="status">最近一次批次新增 {{ confirmCount }} 筆 SOP。</p>
    </div>
    <div v-if="dialog" class="qa-overlay">
      <section v-if="dialog === 'copy'" class="qa-dialog" role="alertdialog" aria-modal="true" aria-label="確認批次複製">
        <h2>確認批次複製</h2><p>目標年度 {{ targetYear }}，起日 {{ launchDate }}，預估 {{ projectedPlanCount }} 筆假計畫。</p>
        <ul><li v-for="no in copyTargets" :key="no">{{ no }}</li></ul>
        <button class="quiet" @click="dialog = null">取消</button> <button class="primary" @click="confirmCopy">確認複製</button>
      </section>
      <section v-else class="qa-dialog" role="alertdialog" aria-modal="true" aria-label="重設 DEV 假資料">
        <h2>重設 DEV 假資料？</h2><p>將移除目前使用者與 SOP 主頁共用的假資料。</p>
        <button class="quiet" @click="dialog = null">取消</button> <button class="primary" @click="resetDevData">確認重設</button>
      </section>
    </div>
  </main>
  <main v-else class="disabled-preview">PM_ACC SOP 批次複製只在 Vite DEV 假資料預覽中開放。</main>
</template>

<style scoped>
.qa-overlay{position:fixed;inset:0;z-index:1200;display:grid;place-items:center;background:#14203499;padding:20px}.qa-dialog{background:#fff;padding:24px;border-radius:10px;max-height:85vh;overflow:auto;min-width:340px;color:#202c3c}
.acc-sop-batch-page,.disabled-preview{box-sizing:border-box;width:100%;height:100%;min-height:0;overflow:auto;padding:24px 28px 34px;background:#f2f5fa;color:#202c3c;font:14px/1.45 "Segoe UI",Arial,sans-serif}
.page-head,.section-title{display:flex;align-items:center;justify-content:space-between;gap:18px}.page-head{margin:0 auto 16px;max-width:1500px}.page-head h1,.section-title h2{margin:2px 0 4px}.page-head p{margin:4px 0;color:#65738a}.eyebrow{margin:0;color:#647594;font-size:11px;font-weight:800;letter-spacing:.09em}.head-actions,.select-actions,.confirm-row{display:flex;align-items:center;gap:8px}.panel{max-width:1500px;margin:0 auto 14px;padding:16px 18px;border:1px solid #dce3ee;border-radius:12px;background:#fff;box-shadow:0 5px 16px #263e5b0d}.quiet,.primary{border:1px solid #ccd6e5;border-radius:7px;background:#fff;padding:8px 12px;color:#33435d;cursor:pointer}.primary{border-color:#245bb7;background:#245bb7;color:#fff;font-weight:700}.quiet:disabled,.primary:disabled{opacity:.45;cursor:not-allowed}.dev-tag,.count-pill{border-radius:999px;background:#e8eef9;padding:5px 10px;color:#31568f;font-size:12px;font-weight:700}.source-warning{display:flex;gap:13px;max-width:1500px;margin:0 auto 14px;padding:12px 15px;border:1px solid #ead6a7;border-radius:10px;background:#fff9e9;color:#664e19}.source-warning b{white-space:nowrap}.filters{display:flex;align-items:end;gap:14px}.filters label,.target-fields label{display:grid;gap:5px;color:#53627b;font-size:12px;font-weight:700}.filters select,.target-fields select,.target-fields input{min-width:190px;border:1px solid #cbd5e2;border-radius:7px;padding:9px;background:#fff;color:#243248}.filter-count{margin-left:auto;color:#687792}.target-panel{padding-bottom:18px}.target-fields{display:grid;grid-template-columns:minmax(180px,260px) minmax(200px,290px) 1fr;align-items:end;gap:16px;margin-top:14px}.target-note{padding:10px 12px;border-radius:8px;background:#f4f7fb;color:#66758b;font-size:12px}.list-panel{padding-bottom:0}.table-scroll{overflow:auto;margin:12px -18px 0}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{padding:10px 12px;border-top:1px solid #e7ebf2;text-align:left}th{position:sticky;top:0;background:#f5f7fb;color:#596982;font-size:11px}tbody tr{cursor:pointer}tbody tr:hover,tbody tr.selected{background:#eef5ff}.check-cell{width:60px;text-align:center}.check-cell input{width:16px;height:16px;accent-color:#2764bd}.mono{font-family:Consolas,monospace}.empty{text-align:center;color:#8491a4;padding:28px}.list-foot{display:flex;justify-content:space-between;gap:12px;padding:12px 0;color:#687792;font-size:12px}.notice{max-width:1500px;margin:0 auto 14px;padding:10px 14px;border-radius:8px}.notice.success{background:#eaf7ee;color:#236b3c}.notice.warning{background:#fff6df;color:#765918}.notice.error{background:#ffeded;color:#9a3333}.preview-panel{padding-bottom:14px}.preview-panel strong{color:#31568f}.preview-grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(220px,1fr));gap:10px;margin:12px 0}.preview-grid article{display:grid;gap:5px;padding:12px;border:1px solid #e1e7f0;border-radius:8px;background:#fafbfd}.preview-grid article b{font-family:Consolas,monospace}.preview-grid article span{color:#53627b}.preview-grid article small{color:#77849a}.confirm-row{justify-content:space-between;border-top:1px solid #e7ebf2;padding-top:13px;color:#637189}.empty-preview{text-align:center;color:#75839a}.sr-only{position:absolute;width:1px;height:1px;padding:0;margin:-1px;overflow:hidden;clip:rect(0,0,0,0);white-space:nowrap;border:0}.disabled-preview{padding:30px;background:#f6f8fb;color:#68768b}@media(max-width:760px){.acc-sop-batch-page{padding:16px}.page-head,.section-title,.list-foot,.confirm-row{align-items:flex-start;flex-direction:column}.filters{align-items:stretch;flex-wrap:wrap}.filters label,.filters select{width:100%}.filter-count{margin:0}.target-fields{grid-template-columns:1fr}.head-actions{flex-wrap:wrap}}
</style>
