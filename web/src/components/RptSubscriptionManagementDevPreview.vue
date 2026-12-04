<script setup lang="ts">
import { computed, onMounted, reactive, ref, watch } from 'vue'

type DataType = 0 | 1 | 3
type Operand = '=' | '<>' | '>' | '>=' | '<' | '<=' | 'Like' | 'In'
type Frequency = 'OnlyOnce' | 'EveryHour' | 'EveryDay' | 'EveryWeek' | 'EveryMonth' | 'EveryYear'
type PeriodType = 'DayToDate' | 'MonthToDate' | 'YearToDate'
type Condition = { itemNo: number; field: string; description: string; dataType: DataType; operand: Operand; value: string; checked: boolean; necessary: boolean; insertName: string }
type Period = { itemNo: number; field: string; description: string; type: PeriodType; fromDays: number; fromTime: string; toDays: number; toTime: string; insertName: string }
type Subscription = {
  subscriptionId: string; subscriptionName: string; userNo: string; reportId: string; reportName: string
  fileType: 'xlsx' | 'xls'; exportChart: boolean; chartAvailable: boolean; runFrequent: Frequency; onceAt: string
  runMinute: number; runHour: number; runWeek: string; runDay: number | 'EndDay'; runMonth: number
  emailCc: string; nextRunAt: string; conditions: Condition[]; periods: Period[]
}
type LaunchCondition = {
  itemNo?: number; field?: string; condField?: string; description?: string; condDesc?: string
  dataType?: number | string; condDataType?: number | string; operand?: Operand | string; condOperand?: Operand | string
  value?: string; defaultValue?: string; checked?: boolean; necessary?: boolean; checkNecessary?: boolean | number | string
  insertName?: string; insertname?: string
}
type LaunchContext = { reportId: string; reportName: string; conditions: LaunchCondition[]; exportChart?: boolean; launchId?: string; issuedAt?: number; launchMode?: string }

const props = withDefaults(defineProps<{ currentUserNo?: string }>(), { currentUserNo: 'DEV-USER' })
const emit = defineEmits<{ close: [] }>()
const launchStorageKey = 'ymes-dev-rt707-launch'
const frequencies: { value: Frequency; label: string }[] = [
  { value: 'OnlyOnce', label: '僅執行一次' }, { value: 'EveryHour', label: '每小時' }, { value: 'EveryDay', label: '每天' },
  { value: 'EveryWeek', label: '每週' }, { value: 'EveryMonth', label: '每月' }, { value: 'EveryYear', label: '每年' },
]
const weekdays = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday']
const weekdayLabels: Record<string, string> = { Sunday: '星期日', Monday: '星期一', Tuesday: '星期二', Wednesday: '星期三', Thursday: '星期四', Friday: '星期五', Saturday: '星期六' }
const operandOptions: Operand[] = ['=', '<>', '>', '>=', '<', '<=', 'Like', 'In']
const now = new Date()
const pad = (value: number) => String(value).padStart(2, '0')
const localInput = (value: Date) => `${value.getFullYear()}-${pad(value.getMonth() + 1)}-${pad(value.getDate())}T${pad(value.getHours())}:${pad(value.getMinutes())}`
const tomorrowAt830 = () => { const date = new Date(); date.setDate(date.getDate() + 1); date.setHours(8, 30, 0, 0); return localInput(date) }

const reportFixtures = [
  { reportId: 'RPT-WIP-DAILY', reportName: '作業站每日在製統計', exportChart: true, conditions: [
    { itemNo: 1, field: 'ProductionDate', description: '生產日期', dataType: 3 as DataType, operand: '>=' as Operand, value: '', checked: false, necessary: true, insertName: 'WIP' },
    { itemNo: 2, field: 'ProductNo', description: '產品編號', dataType: 1 as DataType, operand: '=' as Operand, value: '', checked: false, necessary: false, insertName: 'WIP' },
    { itemNo: 3, field: 'OPNo', description: '作業站', dataType: 1 as DataType, operand: '=' as Operand, value: '', checked: false, necessary: false, insertName: 'WIP' },
  ] },
  { reportId: 'RPT-LOT-TRACE', reportName: '生產批歷程明細', exportChart: false, conditions: [
    { itemNo: 1, field: 'LotNo', description: '生產批號', dataType: 1 as DataType, operand: 'Like' as Operand, value: '', checked: false, necessary: true, insertName: 'LOT' },
    { itemNo: 2, field: 'EventTime', description: '事件時間', dataType: 3 as DataType, operand: '>=' as Operand, value: '', checked: false, necessary: false, insertName: 'LOT' },
  ] },
]

const sharedSubscriptions = ref<Subscription[]>([])
let sharedSubscriptionsInitialized = false
const search = ref('')
const selectedIds = ref<string[]>([])
const activeId = ref('')
const editorOpen = ref(false)
const editorMode = ref<'add' | 'edit'>('edit')
const deletePromptOpen = ref(false)
const formError = ref('')
const notice = ref('')
const reportFilter = ref('')
const draft = reactive<Subscription>(emptyDraft())
const periodDraft = reactive({ field: '', type: 'DayToDate' as PeriodType, fromDays: 1, fromTime: '00:00', toDays: 0, toTime: '23:59' })

function emptyDraft(): Subscription {
  return {
    subscriptionId: '', subscriptionName: '', userNo: props.currentUserNo || 'DEV-USER', reportId: '', reportName: '',
    fileType: 'xlsx', exportChart: false, chartAvailable: false, runFrequent: 'EveryDay', onceAt: tomorrowAt830(),
    runMinute: 30, runHour: 8, runWeek: 'Monday', runDay: 1, runMonth: 1, emailCc: '', nextRunAt: '', conditions: [], periods: [],
  }
}

function normalizeCondition(raw: LaunchCondition, index: number): Condition {
  const dataTypeRaw = raw.dataType ?? raw.condDataType ?? 1
  const dataType: DataType = Number(dataTypeRaw) === 3 || String(dataTypeRaw).toLowerCase() === 'datetime' ? 3
    : Number(dataTypeRaw) === 0 || ['number', 'integer', 'decimal', 'numeric'].includes(String(dataTypeRaw).toLowerCase()) ? 0 : 1
  const necessaryRaw = raw.necessary ?? raw.checkNecessary ?? false
  const necessary = necessaryRaw === true || necessaryRaw === 1 || ['1', 'true'].includes(String(necessaryRaw).toLowerCase())
  return {
    itemNo: raw.itemNo ?? index + 1, field: raw.field ?? raw.condField ?? `Field${index + 1}`,
    description: raw.description ?? raw.condDesc ?? raw.condField ?? `條件 ${index + 1}`, dataType,
    operand: (raw.operand ?? raw.condOperand ?? '=') as Operand, value: raw.value ?? raw.defaultValue ?? '',
    checked: raw.checked === true, necessary, insertName: raw.insertName ?? raw.insertname ?? '',
  }
}

function seedSubscriptions(userNo: string): Subscription[] {
  const base = emptyDraft()
  const daily = { ...base, subscriptionId: 'DEV-SUB-0001', subscriptionName: '每日作業站在製摘要', userNo, reportId: 'RPT-WIP-DAILY', reportName: '作業站每日在製統計', fileType: 'xlsx' as const, exportChart: true, chartAvailable: true, runFrequent: 'EveryDay' as Frequency, runHour: 8, runMinute: 30, emailCc: 'qa@example.invalid', conditions: reportFixtures[0].conditions.map((item) => ({ ...item, checked: item.necessary, value: item.necessary ? localInput(new Date(now.getFullYear(), now.getMonth(), now.getDate(), 0, 0)) : '' })), nextRunAt: '' }
  daily.nextRunAt = computeNextRun(daily)
  const weekly = { ...base, subscriptionId: 'DEV-SUB-0002', subscriptionName: '每週生產批追蹤', userNo, reportId: 'RPT-LOT-TRACE', reportName: '生產批歷程明細', fileType: 'xls' as const, exportChart: false, runFrequent: 'EveryWeek' as Frequency, runWeek: 'Monday', runHour: 9, runMinute: 15, emailCc: '', conditions: reportFixtures[1].conditions.map((item) => ({ ...item, checked: item.necessary, value: item.necessary ? 'L-8401' : '' })), nextRunAt: '' }
  weekly.nextRunAt = computeNextRun(weekly)
  const otherOwner = { ...weekly, subscriptionId: 'DEV-SUB-0003', subscriptionName: '每週批歷程檢視', userNo: 'DEV-USER-02' }
  return [daily, weekly, otherOwner]
}

const reportScoped = computed(() => Boolean(reportFilter.value))
const filteredSubscriptions = computed(() => sharedSubscriptions.value.filter((item) => (reportScoped.value ? item.reportId === reportFilter.value : item.userNo === (props.currentUserNo || 'DEV-USER')) && `${item.reportId} ${item.reportName} ${item.subscriptionName} ${item.userNo}`.toLowerCase().includes(search.value.trim().toLowerCase())).sort((left, right) => left.reportId.localeCompare(right.reportId) || left.userNo.localeCompare(right.userNo)))
watch(filteredSubscriptions, (items) => {
  const visibleIds = new Set(items.map((item) => item.subscriptionId))
  selectedIds.value = selectedIds.value.filter((id) => visibleIds.has(id))
}, { flush: 'sync' })
watch(() => props.currentUserNo, (user, previousUser) => {
  if (user === previousUser) return
  editorOpen.value = false
  deletePromptOpen.value = false
  selectedIds.value = []
  Object.assign(draft, emptyDraft())
  formError.value = ''
  search.value = ''
  reportFilter.value = ''
  activeId.value = filteredSubscriptions.value[0]?.subscriptionId ?? ''
  notice.value = 'DEV 使用者已變更，請重新選擇訂閱。'
  const params = new URLSearchParams(window.location.search)
  if (params.get('mode') === 'report') {
    params.delete('mode')
    params.delete('ReportID')
    params.delete('reportId')
    const query = params.toString()
    window.history.replaceState({}, '', `${window.location.pathname}${query ? `?${query}` : ''}${window.location.hash}`)
  }
}, { flush: 'sync' })
const activeSubscription = computed(() => filteredSubscriptions.value.find((item) => item.subscriptionId === activeId.value) ?? null)
const dateConditions = computed(() => draft.conditions.filter((condition) => condition.dataType === 3))
const nextRunLabel = computed(() => {
  const result = computeNextRun(draft)
  return result ? new Date(result).toLocaleString('zh-TW', { hour12: false }) : '未設定'
})
const editorTitle = computed(() => editorMode.value === 'add' ? '新增訂閱' : '編輯訂閱')
const activeCount = computed(() => filteredSubscriptions.value.length)

function computeNextRun(item: Subscription): string {
  const current = new Date()
  if (item.runFrequent === 'OnlyOnce') {
    const once = new Date(item.onceAt)
    return Number.isNaN(once.getTime()) ? '' : once.toISOString()
  }
  if (item.runFrequent === 'EveryHour') {
    const candidate = new Date(current)
    candidate.setMinutes(item.runMinute, 0, 0)
    if (candidate <= current) candidate.setHours(candidate.getHours() + 1)
    return candidate.toISOString()
  }
  const targetHour = item.runHour
  const targetMinute = item.runMinute
  for (let offset = 0; offset <= 370; offset += 1) {
    const candidate = new Date(current.getFullYear(), current.getMonth(), current.getDate() + offset, targetHour, targetMinute, 0, 0)
    if (item.runFrequent === 'EveryWeek' && weekdays[candidate.getDay()] !== item.runWeek) continue
    if (item.runFrequent === 'EveryMonth') {
      const lastDay = new Date(candidate.getFullYear(), candidate.getMonth() + 1, 0).getDate()
      const targetDay = item.runDay === 'EndDay' ? lastDay : Math.min(item.runDay, lastDay)
      if (candidate.getDate() !== targetDay) continue
    }
    if (item.runFrequent === 'EveryYear') {
      const lastDay = new Date(candidate.getFullYear(), item.runMonth, 0).getDate()
      const targetDay = item.runDay === 'EndDay' ? lastDay : Math.min(item.runDay, lastDay)
      if (candidate.getMonth() + 1 !== item.runMonth || candidate.getDate() !== targetDay) continue
    }
    if (candidate > current) return candidate.toISOString()
  }
  return ''
}

function cloneSubscription(item: Subscription): Subscription {
  return { ...item, conditions: item.conditions.map((condition) => ({ ...condition })), periods: item.periods.map((period) => ({ ...period })) }
}

function beginEditor(mode: 'add' | 'edit', item?: Subscription, context?: LaunchContext) {
  formError.value = ''
  notice.value = ''
  editorMode.value = mode
  if (mode === 'edit' && item) {
    Object.assign(draft, cloneSubscription(item))
  } else {
    Object.assign(draft, emptyDraft())
    const reportId = context?.reportId ?? ''
    const report = reportFixtures.find((candidate) => candidate.reportId === reportId)
    draft.subscriptionId = `DEV-SUB-${Date.now()}`
    draft.reportId = reportId
    draft.reportName = context?.reportName ?? report?.reportName ?? ''
    draft.exportChart = context?.exportChart ?? report?.exportChart ?? false
    draft.chartAvailable = context?.exportChart ?? report?.exportChart ?? false
    const conditions = context ? context.conditions : report?.conditions ?? []
    draft.conditions = conditions.map((condition, index) => normalizeCondition(condition, index))
    draft.periods = []
  }
  periodDraft.field = dateConditions.value[0]?.field ?? ''
  periodDraft.type = 'DayToDate'
  periodDraft.fromDays = 1
  periodDraft.fromTime = '00:00'
  periodDraft.toDays = 0
  periodDraft.toTime = '23:59'
  editorOpen.value = true
}

function setConditionChecked(condition: Condition, event: Event) {
  condition.checked = (event.target as HTMLInputElement).checked
}

function updateConditionValue(condition: Condition, event: Event) {
  condition.value = (event.target as HTMLInputElement).value
  if (condition.value.trim()) condition.checked = true
  else condition.checked = false
}

function addPeriod() {
  if (!periodDraft.field) { formError.value = '請選取日期時間條件欄位。'; return }
  const source = dateConditions.value.find((condition) => condition.field === periodDraft.field)
  if (!source) return
  if (!periodDraft.toTime) { formError.value = '請輸入有效的相對日期與時間。'; return }
  if (periodDraft.type === 'DayToDate') {
    const fromDays = Number(periodDraft.fromDays)
    const toDays = Number(periodDraft.toDays)
    if (!String(periodDraft.fromDays).trim() || !String(periodDraft.toDays).trim() || !Number.isInteger(fromDays) || !Number.isInteger(toDays) || fromDays < 0 || toDays < 0 || !periodDraft.fromTime) { formError.value = '請輸入有效的相對日期與時間。'; return }
    if (fromDays < toDays || (fromDays === toDays && periodDraft.fromTime > periodDraft.toTime)) { formError.value = '日期區間的起始時間不能晚於結束時間。'; return }
  }
  const itemNo = draft.periods.reduce((max, item) => Math.max(max, item.itemNo), 0) + 1
  draft.periods.push({ itemNo, field: source.field, description: source.description, type: periodDraft.type, fromDays: -Math.max(0, Number(periodDraft.fromDays) || 0), fromTime: periodDraft.type === 'DayToDate' ? periodDraft.fromTime : '00:00', toDays: -Math.max(0, Number(periodDraft.toDays) || 0), toTime: periodDraft.toTime, insertName: source.insertName })
  if (source.necessary) source.checked = false
  formError.value = ''
}

function validateDraft() {
  if (!draft.subscriptionName.trim()) return '訂閱名稱不可空白。'
  if (!draft.reportId || !draft.reportName) return '請選擇 Script 報表。'
  if (draft.runFrequent === 'OnlyOnce' && Number.isNaN(new Date(draft.onceAt).getTime())) return '請設定有效的一次性執行時間。'
  if (['EveryWeek', 'EveryMonth', 'EveryYear'].includes(draft.runFrequent) && !draft.runWeek && draft.runFrequent === 'EveryWeek') return '請設定執行星期。'
  if (draft.runFrequent === 'EveryYear' && (draft.runMonth < 1 || draft.runMonth > 12)) return '年度排程月份須介於 1–12。'
  if (draft.periods.some((period) => period.type === 'DayToDate' && (Math.abs(period.fromDays) < Math.abs(period.toDays) || (period.fromDays === period.toDays && period.fromTime > period.toTime)))) return '日期區間的起始時間不能晚於結束時間。'
  for (const condition of draft.conditions) {
    if (condition.necessary && !condition.checked && !draft.periods.some((period) => period.field === condition.field)) return `必要條件「${condition.description}」需設定固定值或日期區間。`
    if (!condition.checked) continue
    if (!condition.value.trim()) return `已勾選條件「${condition.description}」不可空白。`
    if (condition.dataType === 3 && ['Like', 'In'].includes(condition.operand)) return `日期時間條件「${condition.description}」不支援 Like／In。`
    if (condition.dataType === 0) {
      const values = condition.operand === 'In' ? condition.value.split(',').map((value) => value.trim()) : [condition.value.trim()]
      if (values.some((value) => !value || !Number.isFinite(Number(value)))) return `條件「${condition.description}」需輸入有效數值。`
    }
  }
  const emails = draft.emailCc.split(/[;,\s]+/).filter(Boolean)
  if (emails.some((email) => !/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(email))) return 'Email CC 格式不正確，請使用分號分隔有效地址。'
  if (!computeNextRun(draft)) return '目前排程無法計算下一次執行時間。'
  return ''
}

function saveDraft() {
  if (!editorOpen.value) return
  formError.value = validateDraft()
  if (formError.value) return
  if (editorMode.value === 'add') draft.userNo = props.currentUserNo || 'DEV-USER'
  draft.nextRunAt = computeNextRun(draft)
  if (editorMode.value === 'add') sharedSubscriptions.value.unshift(cloneSubscription(draft))
  else {
    const index = sharedSubscriptions.value.findIndex((item) => item.subscriptionId === draft.subscriptionId)
    if (index >= 0) sharedSubscriptions.value[index] = cloneSubscription(draft)
  }
  activeId.value = draft.subscriptionId
  selectedIds.value = []
  editorOpen.value = false
  notice.value = editorMode.value === 'add' ? 'DEV 已模擬建立訂閱；未寫入資料庫或啟動寄送排程。' : 'DEV 已模擬更新訂閱；未寫入資料庫。'
}

function requestDelete(item?: Subscription) {
  if (item) {
    activeId.value = item.subscriptionId
    selectedIds.value = [item.subscriptionId]
  }
  if (!selectedIds.value.length && activeSubscription.value) selectedIds.value = [activeSubscription.value.subscriptionId]
  if (selectedIds.value.length) deletePromptOpen.value = true
}

function confirmDelete() {
  if (!deletePromptOpen.value) return
  const removed = new Set(selectedIds.value)
  sharedSubscriptions.value = sharedSubscriptions.value.filter((item) => !removed.has(item.subscriptionId))
  activeId.value = filteredSubscriptions.value[0]?.subscriptionId ?? ''
  selectedIds.value = []
  deletePromptOpen.value = false
  notice.value = `DEV 已模擬刪除 ${removed.size} 筆訂閱及其條件／日期區間。`
}

function toggleSelected(subscriptionId: string, event: Event) {
  selectedIds.value = (event.target as HTMLInputElement).checked
    ? [...new Set([...selectedIds.value, subscriptionId])]
    : selectedIds.value.filter((id) => id !== subscriptionId)
}

function formatNextRun(value: string) {
  const date = new Date(value)
  return Number.isNaN(date.getTime()) ? '—' : date.toLocaleString('zh-TW', { hour12: false })
}

onMounted(() => {
  if (!sharedSubscriptionsInitialized) {
    sharedSubscriptions.value = seedSubscriptions(props.currentUserNo || 'DEV-USER')
    activeId.value = sharedSubscriptions.value[0]?.subscriptionId ?? ''
    sharedSubscriptionsInitialized = true
  }
  const params = new URLSearchParams(window.location.search)
  const mode = params.get('mode')
  if (mode !== 'add' && mode !== 'report') return
  if (mode === 'report') {
    reportFilter.value = params.get('ReportID') ?? params.get('reportId') ?? ''
    activeId.value = sharedSubscriptions.value.find((item) => item.reportId === reportFilter.value)?.subscriptionId ?? ''
  } else {
    let context: LaunchContext | undefined
    try {
      const serialized = sessionStorage.getItem(launchStorageKey)
      sessionStorage.removeItem(launchStorageKey)
      if (serialized) context = JSON.parse(serialized) as LaunchContext
    } catch { context = undefined }
    const reportId = params.get('ReportID') ?? params.get('reportId') ?? ''
    const launchId = params.get('launchId') ?? ''
    if (!context) {
      notice.value = 'RT706 的新增入口資料已失效，請返回報表頁重新開啟。'
    } else if (!launchId || context.launchId !== launchId || !reportId || typeof context.reportId !== 'string' || context.reportId.toUpperCase() !== reportId.toUpperCase() || context.launchMode !== 'add' || typeof context.reportName !== 'string' || !context.reportName.trim() || typeof context.exportChart !== 'boolean' || !Array.isArray(context.conditions) || !context.conditions.every((condition) => condition !== null && typeof condition === 'object' && Number.isInteger(condition.itemNo) && Number(condition.itemNo) > 0 && typeof condition.condField === 'string' && !!condition.condField && typeof condition.condDesc === 'string' && typeof condition.defaultValue === 'string' && [0, 1, 3].includes(Number(condition.condDataType)) && typeof condition.condOperand === 'string' && operandOptions.includes(condition.condOperand as Operand) && typeof condition.checked === 'boolean' && typeof condition.checkNecessary === 'boolean' && typeof condition.insertName === 'string') || new Set(context.conditions.map((condition) => condition.itemNo)).size !== context.conditions.length || typeof context.issuedAt !== 'number' || !Number.isFinite(context.issuedAt) || context.issuedAt > Date.now() || Date.now() - context.issuedAt > 120_000) {
      notice.value = 'RT706 的新增入口資料與目標報表不一致，請返回報表頁重新開啟。'
    } else {
      beginEditor('add', undefined, context)
    }
  }
  if (mode === 'add') {
    params.delete('mode')
    params.delete('ReportID')
    params.delete('reportId')
    params.delete('launchId')
    const query = params.toString()
    window.history.replaceState({}, '', `${window.location.pathname}${query ? `?${query}` : ''}${window.location.hash}`)
  }
})
</script>

<template>
  <main class="rt707-page">
    <header class="page-head"><div><p class="eyebrow">REPORT ENGINE / RT707</p><h1>訂閱管理</h1><p class="subtitle">{{ reportScoped ? `依報表 ${reportFilter} 管理訂閱` : '管理目前登入者建立的描述語言報表訂閱' }}</p></div><button class="close-button" type="button" @click="emit('close')">返回</button></header>
    <section class="dev-banner"><strong>DEV 假資料</strong><span>清單、編輯、刪除與排程預覽只在此頁記憶體模擬；RT102 依報表篩選清單，RT706 帶入報表條件新增。此頁不寄信、產生報表檔或寫入資料庫。</span></section>
    <section class="list-panel">
      <div class="list-toolbar"><div><strong>{{ reportScoped ? '此報表訂閱' : '我的訂閱' }}</strong><span>{{ activeCount }} 筆</span></div><div class="toolbar-actions"><input v-model="search" type="search" placeholder="搜尋 Report ID／名稱／訂閱名稱"><button class="secondary-button" type="button" :disabled="!activeSubscription" @click="beginEditor('edit', activeSubscription ?? undefined)">編輯</button><button class="danger-button" type="button" :disabled="!selectedIds.length && !activeSubscription" @click="requestDelete()">刪除選取</button></div></div>
      <div class="grid-wrap"><table class="subscription-grid"><thead><tr><th class="check-col"></th><th>Report ID</th><th>報表名稱</th><th>訂閱名稱</th><th v-if="reportScoped">使用者</th><th>格式</th><th>頻率</th><th>下次執行</th><th>圖表</th><th>Email CC</th><th>操作</th></tr></thead><tbody>
        <tr v-for="item in filteredSubscriptions" :key="item.subscriptionId" :class="{ selected: activeId === item.subscriptionId }" @click="activeId = item.subscriptionId"><td><input type="checkbox" :checked="selectedIds.includes(item.subscriptionId)" :aria-label="`選取 ${item.subscriptionName}`" @click.stop @change="toggleSelected(item.subscriptionId, $event)"></td><td><code>{{ item.reportId }}</code></td><td>{{ item.reportName }}</td><td>{{ item.subscriptionName }}</td><td v-if="reportScoped">{{ item.userNo }}</td><td>{{ item.fileType.toUpperCase() }}</td><td>{{ frequencies.find((frequency) => frequency.value === item.runFrequent)?.label }}</td><td>{{ formatNextRun(item.nextRunAt) }}</td><td>{{ item.exportChart ? '是' : '否' }}</td><td>{{ item.emailCc || '—' }}</td><td><button class="row-button" type="button" @click.stop="beginEditor('edit', item)">編輯</button><button class="row-button danger-text" type="button" @click.stop="requestDelete(item)">刪除</button></td></tr>
        <tr v-if="!filteredSubscriptions.length"><td :colspan="reportScoped ? 11 : 10" class="empty-row">沒有符合條件的訂閱。</td></tr>
      </tbody></table></div>
      <p v-if="notice" class="notice">{{ notice }}</p>
      <footer class="list-footer"><span>RT707 清單排序依 ReportID、UserNo。新增訂閱由 RT706 帶入目前報表與條件。</span><span>{{ reportScoped ? '來源：RT102 報表篩選' : `目前使用者：${currentUserNo || 'DEV-USER'}` }}</span></footer>
    </section>

    <div v-if="editorOpen" class="backdrop" @click.self="editorOpen = false"><section class="editor modal" role="dialog" aria-modal="true" :aria-labelledby="'rt707-editor-title'"><header class="modal-head"><div><p class="eyebrow">{{ editorMode === 'add' ? 'NEW SUBSCRIPTION' : 'EDIT SUBSCRIPTION' }}</p><h2 id="rt707-editor-title">{{ editorTitle }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="editorOpen = false">×</button></header>
      <div class="editor-scroll">
        <section class="form-section"><h3>報表與收件設定</h3><div class="form-grid"><label class="wide">訂閱名稱 <em>*</em><input v-model="draft.subscriptionName" maxlength="80" placeholder="輸入容易辨識的名稱"></label><label>使用者<input :value="draft.userNo || currentUserNo || 'DEV-USER'" readonly></label><label>Report ID<input v-model="draft.reportId" readonly></label><label class="wide">報表名稱<input v-model="draft.reportName" readonly></label><label>檔案格式<select v-model="draft.fileType"><option value="xlsx">Excel (.xlsx)</option><option value="xls">Excel 2003 (.xls)</option></select></label><label class="check-field"><input v-model="draft.exportChart" type="checkbox" :disabled="!draft.chartAvailable">匯出圖表{{ !draft.chartAvailable ? '（此報表無圖表設定）' : '' }}</label><label class="wide">Email CC<input v-model="draft.emailCc" placeholder="user@example.com；可用分號分隔多個地址"></label></div></section>
        <section class="form-section"><h3>執行排程</h3><div class="form-grid schedule-grid"><label>執行頻率<select v-model="draft.runFrequent"><option v-for="frequency in frequencies" :key="frequency.value" :value="frequency.value">{{ frequency.label }}</option></select></label><label v-if="draft.runFrequent === 'OnlyOnce'" class="wide">執行時間<input v-model="draft.onceAt" type="datetime-local"></label><label v-else-if="draft.runFrequent === 'EveryHour'">每小時分鐘<select v-model.number="draft.runMinute"><option v-for="minute in 60" :key="minute - 1" :value="minute - 1">{{ pad(minute - 1) }} 分</option></select></label><template v-else><label v-if="draft.runFrequent === 'EveryWeek'">星期<select v-model="draft.runWeek"><option v-for="day in weekdays" :key="day" :value="day">{{ weekdayLabels[day] }}</option></select></label><label v-if="draft.runFrequent === 'EveryMonth' || draft.runFrequent === 'EveryYear'">日期<select v-model="draft.runDay"><option v-for="day in 31" :key="day" :value="day">{{ day }} 日</option><option value="EndDay">月底</option></select></label><label v-if="draft.runFrequent === 'EveryYear'">月份<select v-model.number="draft.runMonth"><option v-for="month in 12" :key="month" :value="month">{{ month }} 月</option></select></label><label>執行時間<div class="time-pair"><select v-model.number="draft.runHour"><option v-for="hour in 24" :key="hour - 1" :value="hour - 1">{{ pad(hour - 1) }}</option></select><span>:</span><select v-model.number="draft.runMinute"><option v-for="minute in 60" :key="minute - 1" :value="minute - 1">{{ pad(minute - 1) }}</option></select></div></label></template><div class="next-run"><span>合成下一次執行時間</span><strong>{{ nextRunLabel }}</strong><small>僅顯示 DEV 預估；不啟動排程引擎。</small></div></div></section>
        <section class="form-section"><div class="section-heading"><div><h3>報表條件</h3><p>必要條件可使用固定值或下方的相對日期區間。</p></div><span>{{ draft.conditions.length }} 欄</span></div><div class="condition-grid-wrap"><table class="condition-grid"><thead><tr><th>套用</th><th>欄位</th><th>說明</th><th>運算子</th><th>訂閱值</th><th>必要</th></tr></thead><tbody><tr v-for="condition in draft.conditions" :key="condition.itemNo"><td><input type="checkbox" :checked="condition.checked" @change="setConditionChecked(condition, $event)"></td><td><code>{{ condition.field }}</code></td><td>{{ condition.description }}</td><td><select v-model="condition.operand"><option v-for="operand in operandOptions" :key="operand" :value="operand" :disabled="condition.dataType === 3 && ['Like', 'In'].includes(operand)">{{ operand }}</option></select></td><td><input :value="condition.value" :type="condition.dataType === 3 ? 'datetime-local' : condition.dataType === 0 && condition.operand !== 'In' ? 'number' : 'text'" :placeholder="condition.operand === 'In' ? '逗號分隔' : '條件值'" @input="updateConditionValue(condition, $event)"></td><td>{{ condition.necessary ? '必要' : '選填' }}</td></tr><tr v-if="!draft.conditions.length"><td colspan="6" class="empty-row">此報表目前沒有動態條件設定。</td></tr></tbody></table></div></section>
        <section class="form-section"><div class="section-heading"><div><h3>相對日期區間</h3><p>將日期欄設定成執行日相對區間；Core 儲存負的 FromDays／ToDays。</p></div><span>{{ draft.periods.length }} 組</span></div><div class="period-builder"><label>日期欄位<select v-model="periodDraft.field"><option value="">選擇日期時間條件</option><option v-for="condition in dateConditions" :key="condition.field" :value="condition.field">{{ condition.description }}（{{ condition.field }}）</option></select></label><label>區間模式<select v-model="periodDraft.type"><option value="DayToDate">日期起訖</option><option value="MonthToDate">本月迄今</option><option value="YearToDate">今年迄今</option></select></label><template v-if="periodDraft.type === 'DayToDate'"><label>起始日前<input v-model.number="periodDraft.fromDays" type="number" min="0">天</label><label>起始時間<input v-model="periodDraft.fromTime" type="time"></label><label>結束日前<input v-model.number="periodDraft.toDays" type="number" min="0">天</label></template><label>結束時間<input v-model="periodDraft.toTime" type="time"></label><button class="secondary-button" type="button" @click="addPeriod">加入區間</button></div><div class="period-list"><div v-for="period in draft.periods" :key="period.itemNo" class="period-row"><div><strong>{{ period.description }}</strong><span>{{ period.type === 'DayToDate' ? `執行日前 ${Math.abs(period.fromDays)} 天 ${period.fromTime} 至日前 ${Math.abs(period.toDays)} 天 ${period.toTime}` : period.type === 'MonthToDate' ? `本月 01 日至執行日 ${period.toTime}` : `今年 01/01 至執行日 ${period.toTime}` }}</span></div><button class="row-button danger-text" type="button" @click="draft.periods = draft.periods.filter((item) => item.itemNo !== period.itemNo)">移除</button></div><p v-if="!draft.periods.length" class="period-empty">尚未加入相對日期區間。</p></div></section>
        <p v-if="formError" class="error-message" role="alert">{{ formError }}</p><div class="dev-form-note">儲存只更新瀏覽器內的 DEV 假資料；Email CC 不會寄出，報表不會執行。</div>
      </div><footer class="modal-footer"><button class="secondary-button" type="button" @click="editorOpen = false">取消</button><button class="primary-button" type="button" @click="saveDraft">{{ editorMode === 'add' ? '建立假訂閱' : '儲存變更' }}</button></footer>
    </section></div>

    <div v-if="deletePromptOpen" class="backdrop top-layer" @click.self="deletePromptOpen = false"><section class="confirm-modal" role="dialog" aria-modal="true" aria-labelledby="rt707-delete-title"><h2 id="rt707-delete-title">刪除訂閱？</h2><p>將刪除 {{ selectedIds.length }} 筆訂閱及其條件／日期區間（DEV 假資料）。</p><footer><button class="secondary-button" type="button" @click="deletePromptOpen = false">取消</button><button class="danger-button" type="button" @click="confirmDelete">確認刪除</button></footer></section></div>
  </main>
</template>

<style scoped>
.rt707-page{height:100%;min-height:0;overflow:auto;padding:22px 26px 34px;background:#f4f7fa;color:#263346;font-family:"Segoe UI",Arial,sans-serif;box-sizing:border-box}.page-head,.list-toolbar,.list-toolbar>div,.toolbar-actions,.modal-head,.modal-footer,.section-heading,.list-footer{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-head{margin-bottom:16px}.eyebrow{margin:0 0 5px;color:#167c75;font-size:11px;font-weight:800;letter-spacing:.13em}.page-head h1{margin:0;font-size:25px}.subtitle{margin:5px 0 0;color:#788599;font-size:13px}.close-button,.secondary-button,.primary-button,.danger-button,.icon-button,.row-button{border:1px solid #d4dce5;border-radius:7px;background:#fff;color:#344256;font-weight:650;cursor:pointer}.close-button,.secondary-button,.primary-button,.danger-button{min-height:35px;padding:0 13px}.close-button:hover,.secondary-button:hover{border-color:#93aaa8;background:#f8fbfb}.primary-button{border-color:#087f78;background:#087f78;color:white}.danger-button{border-color:#efc7c7;background:#fff9f9;color:#a73636}.danger-button:hover{background:#fff0f0}.secondary-button:disabled,.danger-button:disabled{opacity:.45;cursor:not-allowed}.dev-banner{display:flex;align-items:center;gap:12px;margin-bottom:14px;padding:11px 14px;border:1px solid #c4e1dc;border-radius:9px;background:#e8f6f3;color:#526e6b;font-size:12px}.dev-banner strong{color:#0d746d;white-space:nowrap}.list-panel{padding:17px 18px;border:1px solid #dce3ea;border-radius:10px;background:#fff;box-shadow:0 2px 6px #20304008}.list-toolbar{margin-bottom:13px}.list-toolbar>div:first-child{justify-content:flex-start}.list-toolbar>div:first-child strong{font-size:16px}.list-toolbar>div:first-child span{color:#8792a1;font-size:11px}.toolbar-actions input,.search-input{width:min(300px,38vw);height:35px;padding:0 10px;border:1px solid #d7e0e8;border-radius:6px;background:#fbfcfd;color:#283649;font:inherit;font-size:12px}.grid-wrap,.condition-grid-wrap{overflow:auto;border:1px solid #e1e6ec;border-radius:7px}.subscription-grid,.condition-grid{width:100%;border-collapse:collapse;font-size:11px}.subscription-grid th,.condition-grid th{position:sticky;top:0;padding:9px 8px;background:#f2f5f8;color:#677589;text-align:left;font-size:10px;white-space:nowrap}.subscription-grid td,.condition-grid td{padding:9px 8px;border-top:1px solid #edf0f3;white-space:nowrap}.subscription-grid tbody tr{cursor:pointer}.subscription-grid tbody tr.selected{background:#edf7f5}.subscription-grid code,.condition-grid code{color:#276e69;font-size:10px}.check-col{width:32px}.row-button{min-height:25px;margin-right:4px;padding:0 7px;border:0;background:transparent;color:#16776f;font-size:10px}.row-button:hover{text-decoration:underline}.danger-text{color:#a73636}.empty-row{text-align:center;color:#8a95a4;padding:23px!important}.notice{margin:10px 0 0;padding:9px 11px;border-radius:6px;background:#e9f6f3;color:#277a72;font-size:11px}.list-footer{margin-top:11px;color:#8793a2;font-size:10px}.backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:18px;background:#17243575}.top-layer{z-index:1010}.modal{display:flex;width:min(1040px,100%);max-height:90vh;flex-direction:column;padding:20px;border:1px solid #d8e0e8;border-radius:12px;background:#fff;box-shadow:0 18px 60px #14223833;box-sizing:border-box}.editor{width:min(1160px,100%)}.modal-head{margin-bottom:12px}.modal-head h2{margin:0;font-size:18px}.icon-button{width:32px;height:32px;padding:0;font-size:21px}.editor-scroll{overflow:auto;padding-right:3px}.form-section{margin:0 0 13px;padding:13px;border:1px solid #e2e8ed;border-radius:8px}.form-section h3{margin:0 0 11px;font-size:13px}.form-section p{margin:4px 0 0;color:#8591a0;font-size:10px}.form-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:10px}.form-grid label,.period-builder label{display:grid;gap:5px;color:#667488;font-size:10px;font-weight:650}.form-grid input,.form-grid select,.period-builder input,.period-builder select,.condition-grid input,.condition-grid select{min-width:0;height:32px;padding:0 8px;border:1px solid #d7e0e8;border-radius:6px;background:#fbfcfd;color:#283649;font:inherit;font-size:11px;box-sizing:border-box}.form-grid input[readonly]{background:#f1f4f7;color:#6e7b8e}.wide{grid-column:span 2}.form-grid em{color:#b33e4a;font-style:normal}.check-field{display:flex!important;align-items:center;gap:8px!important}.check-field input{width:15px;height:15px;accent-color:#087f78}.schedule-grid{align-items:end}.time-pair{display:flex;align-items:center;gap:5px}.time-pair select{flex:1}.next-run{display:grid;grid-column:span 2;gap:3px;padding:9px 11px;border-radius:7px;background:#f1f7f5}.next-run span,.next-run small{color:#81908f;font-size:9px}.next-run strong{color:#27766f;font-size:12px}.section-heading{margin-bottom:10px}.section-heading h3{margin-bottom:0}.section-heading>span{color:#8a95a3;font-size:10px}.condition-grid{min-width:750px}.condition-grid input[type=checkbox]{width:15px;height:15px;accent-color:#087f78}.condition-grid input[type=number]{width:120px}.condition-grid input[type=text],.condition-grid input[type=datetime-local]{width:190px}.period-builder{display:flex;align-items:end;flex-wrap:wrap;gap:9px;padding:11px;border-radius:7px;background:#f7f9fb}.period-builder label:first-child{min-width:190px}.period-builder label select{min-width:130px}.period-builder input[type=number]{width:90px}.period-list{display:grid;gap:6px;margin-top:9px}.period-row{display:flex;align-items:center;justify-content:space-between;gap:8px;padding:8px 10px;border:1px solid #e6ebf0;border-radius:6px}.period-row>div{display:grid;gap:4px}.period-row strong{font-size:11px}.period-row span,.period-empty{margin:0;color:#7e8b9a;font-size:10px}.error-message{margin:5px 0;color:#b23b45;font-size:11px}.dev-form-note{padding:9px 11px;border-radius:6px;background:#fff4e4;color:#92632a;font-size:10px}.modal-footer{justify-content:flex-end;margin-top:13px;padding-top:11px;border-top:1px solid #e6ebf0}.report-picker{width:min(520px,100%)}.search-input{width:100%;margin-bottom:9px}.report-option{display:grid;grid-template-columns:160px 1fr auto;align-items:center;gap:9px;margin:4px 0;padding:11px;border:1px solid #e1e7ed;border-radius:7px;background:#fff;color:#364458;text-align:left;cursor:pointer}.report-option:hover{border-color:#88b9b1;background:#f5fbf9}.report-option code{color:#167a73;font-size:10px}.report-option strong{font-size:11px}.report-option span{color:#8591a0;font-size:10px}.confirm-modal{width:min(430px,100%);padding:20px;border:1px solid #d8e0e8;border-radius:11px;background:#fff;box-shadow:0 18px 60px #14223833}.confirm-modal h2{margin:0;font-size:17px}.confirm-modal p{color:#7c8999;font-size:12px;line-height:1.6}.confirm-modal footer{display:flex;justify-content:flex-end;gap:8px;margin-top:15px}
@media(max-width:1050px){.grid-wrap .subscription-grid{min-width:1080px}.list-toolbar{align-items:flex-start;flex-direction:column}.toolbar-actions{width:100%;flex-wrap:wrap}.toolbar-actions input{flex:1;width:220px}.form-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.list-footer{align-items:flex-start;flex-direction:column}}
@media(max-width:620px){.rt707-page{padding:15px 12px}.dev-banner{align-items:flex-start;flex-direction:column;gap:4px}.form-grid{grid-template-columns:1fr}.wide,.next-run{grid-column:auto}.report-option{grid-template-columns:1fr}.period-builder{align-items:stretch;flex-direction:column}.period-builder label{width:100%}}
</style>
