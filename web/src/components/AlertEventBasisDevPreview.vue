<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type ConditionRow = {
  field: string
  dataType: 'String' | 'Number' | 'DateTime'
  operator: string
  value: string
  period: string
  periodTime: string
}

type RecipientRow = {
  noticeLevel: number
  recipient: string
  recipientType: string
  nextNoticeTime: string
  noticeInformation: string
}

type AlertEvent = {
  alertEventID: string
  alertEventName: string
  alertEventType: 0 | 1
  alertEventSource: string
  sourceName: string
  noticeType: string[]
  status: 0 | 1
  inValidDate: string
  lastRunTime: string
  runFrequent: string
  runMin: string
  runHour: string
  runDay: string
  runWeek: string
  runMonth: string
  runYear: string
  repeatTime: string
  alertEventLevel: 0 | 1 | 2 | 3
  subject: string
  description: string
  creator: string
  createDate: string
  conditions: ConditionRow[]
  recipients: RecipientRow[]
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const currentUserNo = ref('DEV-1001')
const demoAdmin = ref(false)
const channelOptions = [
  { code: '0', label: 'Email' },
  { code: '1', label: 'SMS' },
  { code: '3', label: 'MCloud' },
  { code: '4', label: 'Line App' },
  { code: '5', label: 'WeChat' },
]
const eventLevels = [
  { value: 0, label: '通知' },
  { value: 1, label: '低級' },
  { value: 2, label: '中級' },
  { value: 3, label: '高級' },
] as const
const frequentOptions = [
  { value: 'OnlyOnce', label: '只執行一次' },
  { value: 'EveryYear', label: '每年' },
  { value: 'EveryMonth', label: '每月' },
  { value: 'EveryWeek', label: '每週' },
  { value: 'EveryDay', label: '每日' },
  { value: 'EveryHour', label: '每小時' },
  { value: 'Each10Min', label: '每 10 分鐘' },
]
const weekOptions = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday']
const weekLabels: Record<string, string> = { Monday: '週一', Tuesday: '週二', Wednesday: '週三', Thursday: '週四', Friday: '週五', Saturday: '週六', Sunday: '週日' }
const defaultTemplates = [
  { id: '01010', name: '設備停機時間超過', source: '設備事件', field: 'DownMinutes', dataType: 'Number' as const, operator: '>=', value: '10' },
  { id: '01020', name: '設備狀態變更為', source: '設備事件', field: 'EquipmentState', dataType: 'String' as const, operator: '=', value: 'DOWN' },
  { id: '02010', name: 'ERF 待處理時間超過', source: 'ERF 事件', field: 'WaitMinutes', dataType: 'Number' as const, operator: '>=', value: '30' },
  { id: '03010', name: '配件狀態異常', source: '配件事件', field: 'AccessoryState', dataType: 'String' as const, operator: '=', value: 'ABNORMAL' },
  { id: '04010', name: '生產計畫延遲', source: '生產計畫', field: 'DelayMinutes', dataType: 'Number' as const, operator: '>=', value: '15' },
]
const alertBases = [
  { alertNo: 'AL-001', alertName: '設備異常通知', description: '設備與區域條件' },
  { alertNo: 'AL-002', alertName: 'ERF 逾時通知', description: '未結案 ERF 條件' },
  { alertNo: 'AL-003', alertName: '配件狀態通知', description: '配件異常條件' },
]

const makeRecipient = (noticeLevel: number, recipient = 'EQP-ENG', recipientType = '2', nextNoticeTime = noticeLevel === 1 ? '15' : '0'): RecipientRow => ({
  noticeLevel, recipient, recipientType, nextNoticeTime,
  noticeInformation: '事件：{AlertEventName}　時間：{StartTime}　持續：{RecordDuration}',
})
const fixtures = ref<AlertEvent[]>([
  {
    alertEventID: 'a-4010-0001', alertEventName: '設備停機時間超過', alertEventType: 0, alertEventSource: '01010', sourceName: '設備事件',
    noticeType: ['0', '4'], status: 0, inValidDate: '', lastRunTime: '2026-12-02 08:42', runFrequent: 'EveryHour', runMin: '10', runHour: '', runDay: '', runWeek: '', runMonth: '', runYear: '', repeatTime: '15', alertEventLevel: 1,
    subject: '設備停機時間超過', description: '設備停機時間超過', creator: currentUserNo.value, createDate: '2026-11-20 09:10',
    conditions: [{ field: 'DownMinutes', dataType: 'Number', operator: '>=', value: '10', period: '', periodTime: '' }],
    recipients: [makeRecipient(1, 'EQP-ENG', '2', '0'), makeRecipient(2, 'EQP-SUPERVISOR', '2', '0')],
  },
  {
    alertEventID: 'a-4010-0002', alertEventName: 'ERF 逾時通知', alertEventType: 1, alertEventSource: 'AL-002', sourceName: 'ERF 事件',
    noticeType: ['0', '1'], status: 0, inValidDate: '2027-03-31', lastRunTime: '2026-12-02 08:15', runFrequent: 'EveryDay', runMin: '0', runHour: '08', runDay: '', runWeek: '', runMonth: '', runYear: '', repeatTime: '', alertEventLevel: 2,
    subject: 'ERF 尚未結案', description: '等待處理超過門檻時提醒責任群組', creator: currentUserNo.value, createDate: '2026-11-18 14:20',
    conditions: [{ field: 'WaitMinutes', dataType: 'Number', operator: '>=', value: '30', period: '', periodTime: '' }, { field: 'IssueState', dataType: 'String', operator: '=', value: '2', period: '', periodTime: '' }],
    recipients: [makeRecipient(1, 'ERF-OWNER', '1', '10'), makeRecipient(2, 'ERF-LEAD', '1', '30'), makeRecipient(3, 'ERF-MANAGER', '1', '0')],
  },
  {
    alertEventID: 'a-4010-0003', alertEventName: '配件低於安全量', alertEventType: 0, alertEventSource: '03010', sourceName: '配件事件',
    noticeType: ['0'], status: 1, inValidDate: '', lastRunTime: '—', runFrequent: 'EveryDay', runMin: '0', runHour: '09', runDay: '', runWeek: '', runMonth: '', runYear: '', repeatTime: '', alertEventLevel: 0,
    subject: '配件低於安全量', description: '配件低於安全量', creator: 'DEV-2044', createDate: '2026-10-30 16:02',
    conditions: [{ field: 'StockQty', dataType: 'Number', operator: '<=', value: '5', period: '', periodTime: '' }],
    recipients: [makeRecipient(1, 'MTL-GROUP', '0', '0')],
  },
  {
    alertEventID: 'a-4010-0004', alertEventName: '生產計畫延遲', alertEventType: 1, alertEventSource: 'AL-001', sourceName: '生產計畫',
    noticeType: ['3', '5'], status: 0, inValidDate: '', lastRunTime: '2026-12-01 22:30', runFrequent: 'Each10Min', runMin: '', runHour: '', runDay: '', runWeek: '', runMonth: '', runYear: '', repeatTime: '20', alertEventLevel: 3,
    subject: '生產計畫延遲提醒', description: '需確認受影響的產品與作業站', creator: 'DEV-2044', createDate: '2026-09-12 11:35',
    conditions: [{ field: 'DelayMinutes', dataType: 'Number', operator: '>=', value: '15', period: '', periodTime: '' }],
    recipients: [makeRecipient(1, 'PLAN-OWNER', '1', '10'), makeRecipient(2, 'PLAN-LEAD', '1', '20'), makeRecipient(3, 'MFG-MANAGER', '1', '30'), makeRecipient(4, 'OPS-DIRECTOR', '1', '0')],
  },
])

const searchInput = ref('')
const appliedSearch = ref('')
const selectedIds = ref<string[]>([])
const feedback = ref('')
const editorOpen = ref(false)
const confirmDeleteOpen = ref(false)
const editorMode = ref<'add' | 'edit' | 'copy'>('add')
const editorTargetId = ref('')
const editorSourceSnapshot = ref('')
const editorActor = ref('')
const editorAdmin = ref(false)
const editorSelection = ref<string[]>([])
const deleteTargets = ref<AlertEvent[]>([])
const deleteActor = ref('')
const deleteAdmin = ref(false)
const editorStep = ref<'basic' | 'conditions' | 'schedule' | 'recipients'>('basic')
const activeNoticeLevel = ref(1)
const editor = ref<AlertEvent>(emptyEvent(0))
const editorSteps = [
  { key: 'basic', label: '基本設定' },
  { key: 'conditions', label: '條件' },
  { key: 'schedule', label: '排程' },
  { key: 'recipients', label: '通知收件者' },
] as const

function emptyEvent(type: 0 | 1): AlertEvent {
  const initialTemplate = defaultTemplates[0]
  return {
    alertEventID: '', alertEventName: type === 0 ? initialTemplate.name : '', alertEventType: type,
    alertEventSource: type === 0 ? initialTemplate.id : '', sourceName: type === 0 ? initialTemplate.source : '',
    noticeType: ['0'], status: 0, inValidDate: '', lastRunTime: '—', runFrequent: 'EveryDay', runMin: '0', runHour: '08', runDay: '', runWeek: '', runMonth: '', runYear: '', repeatTime: '', alertEventLevel: 0,
    subject: type === 0 ? initialTemplate.name : '', description: type === 0 ? initialTemplate.name : '', creator: currentUserNo.value, createDate: nowLabel(),
    conditions: type === 0 ? [{ field: initialTemplate.field, dataType: initialTemplate.dataType, operator: initialTemplate.operator, value: initialTemplate.value, period: '', periodTime: '' }] : [],
    recipients: [makeRecipient(1)],
  }
}
function nowLabel() {
  const value = new Date()
  return `${value.getFullYear()}-${String(value.getMonth() + 1).padStart(2, '0')}-${String(value.getDate()).padStart(2, '0')} ${String(value.getHours()).padStart(2, '0')}:${String(value.getMinutes()).padStart(2, '0')}`
}
function freshId() {
  return globalThis.crypto?.randomUUID?.() ?? `dev-${Date.now()}-${Math.random().toString(16).slice(2)}`
}
function cloneEvent(event: AlertEvent): AlertEvent {
  return JSON.parse(JSON.stringify(event)) as AlertEvent
}

const filteredEvents = computed(() => {
  const query = appliedSearch.value.trim().toLocaleLowerCase()
  return fixtures.value
    .filter((row) => !query || row.alertEventID.toLocaleLowerCase().includes(query))
    .slice()
    .sort((a, b) => a.alertEventType - b.alertEventType || a.alertEventSource.localeCompare(b.alertEventSource))
})
const selectedEvents = computed(() => fixtures.value.filter((row) => selectedIds.value.includes(row.alertEventID) && filteredEvents.value.some((visible) => visible.alertEventID === row.alertEventID)))
const singleSelection = computed(() => selectedEvents.value.length === 1 ? selectedEvents.value[0] : null)
const selectionEditable = computed(() => !!singleSelection.value && (demoAdmin.value || singleSelection.value.creator === currentUserNo.value))
const canEditSelection = computed(() => selectionEditable.value && !editorOpen.value)
const noticeLevelCount = computed(() => Number(editor.value.alertEventLevel) + 1)
const currentRecipients = computed(() => editor.value.recipients.filter((row) => row.noticeLevel === activeNoticeLevel.value))
const scheduleFields = computed(() => {
  switch (editor.value.runFrequent) {
    case 'OnlyOnce': return ['year', 'month', 'day', 'hour', 'min']
    case 'EveryYear': return ['month', 'day', 'hour', 'min']
    case 'EveryMonth': return ['day', 'hour', 'min']
    case 'EveryWeek': return ['week', 'hour', 'min']
    case 'EveryDay': return ['hour', 'min']
    case 'EveryHour': return ['min']
    default: return []
  }
})
const selectedChannelsLabel = (codes: string[]) => channelOptions.filter((item) => codes.includes(item.code)).map((item) => item.label).join('、') || '—'
const eventTypeLabel = (type: number) => type === 0 ? '預設事件' : '自訂事件'
const eventLevelLabel = (level: number) => eventLevels.find((item) => item.value === level)?.label ?? '—'
const runLabel = (value: string) => frequentOptions.find((item) => item.value === value)?.label ?? value
function sameIds(left: readonly string[], right: readonly string[]) {
  const sorted = [...right].sort()
  return left.length === right.length && [...left].sort().every((id, index) => id === sorted[index])
}
function closeStaleDialogs() {
  const wasOpen = editorOpen.value || confirmDeleteOpen.value
  editorOpen.value = false
  confirmDeleteOpen.value = false
  editorTargetId.value = ''
  editorSourceSnapshot.value = ''
  deleteTargets.value = []
  if (wasOpen) feedback.value = '操作身分、搜尋或選取已變更，請重新選取。'
}
watch(usesDevelopmentPreview, (enabled) => { if (!enabled) closeStaleDialogs() }, { flush: 'sync' })
watch([currentUserNo, demoAdmin], () => { if (editorOpen.value || confirmDeleteOpen.value) closeStaleDialogs() }, { flush: 'sync' })
watch([searchInput, appliedSearch], () => { if (editorOpen.value || confirmDeleteOpen.value) closeStaleDialogs() }, { flush: 'sync' })
watch(selectedIds, (ids) => {
  if ((editorOpen.value && editorMode.value !== 'add' && !sameIds(ids, editorSelection.value)) ||
      (confirmDeleteOpen.value && !sameIds(ids, deleteTargets.value.map((row) => row.alertEventID)))) closeStaleDialogs()
}, { flush: 'sync' })

function applySearch() {
  if (editorOpen.value || confirmDeleteOpen.value) return
  appliedSearch.value = searchInput.value
  selectedIds.value = []
}
function toggleRow(id: string) {
  if (editorOpen.value || confirmDeleteOpen.value || !filteredEvents.value.some((row) => row.alertEventID === id)) return
  selectedIds.value = selectedIds.value.includes(id) ? selectedIds.value.filter((item) => item !== id) : [...selectedIds.value, id]
}
function toggleAllVisible() {
  if (editorOpen.value || confirmDeleteOpen.value) return
  selectedIds.value = selectedIds.value.length === filteredEvents.value.length ? [] : filteredEvents.value.map((row) => row.alertEventID)
}
function openAdd(type: 0 | 1) {
  if (editorOpen.value || confirmDeleteOpen.value || !usesDevelopmentPreview.value) return
  editorMode.value = 'add'
  editorTargetId.value = ''
  editorSourceSnapshot.value = ''
  editorActor.value = currentUserNo.value
  editorAdmin.value = demoAdmin.value
  editor.value = emptyEvent(type)
  editorStep.value = 'basic'
  activeNoticeLevel.value = 1
  editorOpen.value = true
  feedback.value = ''
}
function openEdit() {
  if (editorOpen.value || confirmDeleteOpen.value || !usesDevelopmentPreview.value) return
  if (!canEditSelection.value || !singleSelection.value) return
  editorMode.value = 'edit'
  editorTargetId.value = singleSelection.value.alertEventID
  editorSourceSnapshot.value = JSON.stringify(singleSelection.value)
  editorActor.value = currentUserNo.value
  editorAdmin.value = demoAdmin.value
  editorSelection.value = [...selectedIds.value]
  editor.value = cloneEvent(singleSelection.value)
  editorStep.value = 'basic'
  activeNoticeLevel.value = 1
  editorOpen.value = true
  feedback.value = ''
}
function openCopy() {
  if (editorOpen.value || confirmDeleteOpen.value || !usesDevelopmentPreview.value) return
  if (!canEditSelection.value || !singleSelection.value) return
  editorMode.value = 'copy'
  editorTargetId.value = singleSelection.value.alertEventID
  editorSourceSnapshot.value = JSON.stringify(singleSelection.value)
  editorActor.value = currentUserNo.value
  editorAdmin.value = demoAdmin.value
  editorSelection.value = [...selectedIds.value]
  editor.value = cloneEvent(singleSelection.value)
  editor.value.alertEventID = ''
  editor.value.creator = currentUserNo.value
  editor.value.createDate = nowLabel()
  editor.value.lastRunTime = '—'
  editorStep.value = 'basic'
  activeNoticeLevel.value = 1
  editorOpen.value = true
  feedback.value = ''
}
function closeEditor() {
  editorOpen.value = false
  editorTargetId.value = ''
  editorSourceSnapshot.value = ''
}
function setEventType(type: 0 | 1) {
  if (editor.value.alertEventType === type) return
  editor.value = emptyEvent(type)
  activeNoticeLevel.value = 1
}
function selectDefaultTemplate(id: string) {
  const template = defaultTemplates.find((item) => item.id === id)
  if (!template) return
  editor.value.alertEventSource = template.id
  editor.value.sourceName = template.source
  editor.value.alertEventName = template.name
  editor.value.subject = template.name
  editor.value.description = template.name
  editor.value.conditions = [{ field: template.field, dataType: template.dataType, operator: template.operator, value: template.value, period: '', periodTime: '' }]
}
function selectAlertBase(alertNo: string) {
  const basis = alertBases.find((item) => item.alertNo === alertNo)
  if (!basis) return
  editor.value.alertEventSource = basis.alertNo
  editor.value.sourceName = basis.alertName
  editor.value.alertEventName = editor.value.alertEventName || basis.alertName
  if (editor.value.conditions.length === 0) editor.value.conditions = [{ field: 'IssueState', dataType: 'String', operator: '=', value: '2', period: '', periodTime: '' }]
}
function addCondition() {
  editor.value.conditions.push({ field: '', dataType: 'String', operator: '=', value: '', period: '', periodTime: '' })
}
function removeCondition(index: number) {
  editor.value.conditions.splice(index, 1)
}
function setAlertLevel(level: 0 | 1 | 2 | 3) {
  editor.value.alertEventLevel = level
  editor.value.recipients = editor.value.recipients.filter((row) => row.noticeLevel <= level + 1)
  for (let noticeLevel = 1; noticeLevel <= level + 1; noticeLevel += 1) {
    if (!editor.value.recipients.some((row) => row.noticeLevel === noticeLevel)) editor.value.recipients.push(makeRecipient(noticeLevel))
  }
  activeNoticeLevel.value = Math.min(activeNoticeLevel.value, level + 1)
}
function addRecipient() {
  editor.value.recipients.push(makeRecipient(activeNoticeLevel.value, '', '0', activeNoticeLevel.value < noticeLevelCount.value ? '15' : '0'))
}
function removeRecipient(recipient: RecipientRow) {
  editor.value.recipients = editor.value.recipients.filter((row) => row !== recipient)
}
function insertNoticeToken(token: string) {
  const recipients = editor.value.recipients
  const target = recipients.find((row) => row.noticeLevel === activeNoticeLevel.value)
  if (target) target.noticeInformation = `${target.noticeInformation}${target.noticeInformation ? ' ' : ''}{${token}}`
}
function scheduleFieldLabel(field: string) {
  return ({ year: '年份', month: '月份', day: '日期', week: '星期', hour: '小時', min: '分鐘' } as Record<string, string>)[field] ?? field
}
function scheduleFieldModel(field: string) {
  const key = ({ year: 'runYear', month: 'runMonth', day: 'runDay', week: 'runWeek', hour: 'runHour', min: 'runMin' } as Record<string, string>)[field]
  return key ? (editor.value as unknown as Record<string, string>)[key] : ''
}
function updateScheduleField(field: string, value: string) {
  const key = ({ year: 'runYear', month: 'runMonth', day: 'runDay', week: 'runWeek', hour: 'runHour', min: 'runMin' } as Record<string, string>)[field]
  if (key) (editor.value as unknown as Record<string, string>)[key] = value
}
function isIntegerInRange(value: unknown, minimum: number, maximum = Number.MAX_SAFE_INTEGER) {
  const text = String(value ?? '').trim()
  if (!text) return false
  const number = Number(text)
  return Number.isSafeInteger(number) && number >= minimum && number <= maximum
}
function validateEditor() {
  if (!editor.value.alertEventName.trim()) return '請輸入事件名稱。'
  if (editor.value.alertEventType === 0 && !editor.value.alertEventSource) return '請選擇一個預設事件。'
  if (editor.value.alertEventType === 1 && !editor.value.alertEventSource) return '請選擇警示資料編號。'
  if (editor.value.noticeType.length === 0) return '請至少選擇一種通知方式。'
  if (editor.value.alertEventType === 1 && editor.value.conditions.length === 0) return '自訂事件至少需要一筆條件。'
  for (const condition of editor.value.conditions) {
    if (!condition.field.trim()) return '條件欄位不可空白。'
    if (!condition.dataType) return '條件資料型態不可空白。'
    const isPeriod = !!condition.period
    if (isPeriod ? !String(condition.periodTime ?? '').trim() : (!condition.operator.trim() || !condition.value.trim())) return '請完成每筆條件的運算子／值，或週期／週期時間。'
    if (isPeriod && !isIntegerInRange(condition.periodTime, 1)) return '條件週期時間須為大於 0 的整數。'
  }
  if (String(editor.value.repeatTime ?? '').trim() && !isIntegerInRange(editor.value.repeatTime, 0)) return '排程再次通知間隔須為非負整數。'
  for (const field of scheduleFields.value) {
    if (field === 'week') continue
    const value = scheduleFieldModel(field)
    const minimum = field === 'year' ? 2020 : 0
    const maximum = field === 'year' ? 2099 : field === 'month' ? 12 : field === 'day' ? 31 : field === 'hour' ? 23 : 59
    if (String(value ?? '').trim() && !isIntegerInRange(value, minimum, maximum)) return `排程${scheduleFieldLabel(field)}須為 ${minimum} 至 ${maximum} 的整數。`
  }
  for (let level = 1; level <= noticeLevelCount.value; level += 1) {
    const rows = editor.value.recipients.filter((row) => row.noticeLevel === level)
    if (rows.length === 0 || rows.some((row) => !row.recipient.trim())) return `通知層級 ${level} 至少需要一位收件者。`
    if (level < noticeLevelCount.value && rows.some((row) => String(row.nextNoticeTime ?? '').trim() && !isIntegerInRange(row.nextNoticeTime, 0))) return `通知收件者的下一通知時間須為非負整數。`
  }
  return ''
}
function saveEditor() {
  if (!usesDevelopmentPreview.value || !editorOpen.value || confirmDeleteOpen.value) return
  if (editorActor.value !== currentUserNo.value || editorAdmin.value !== demoAdmin.value) {
    closeStaleDialogs(); feedback.value = '操作身分已變更，請重新開啟。'; return
  }
  if (editorMode.value !== 'add') {
    const source = selectedEvents.value.find((row) => row.alertEventID === editorTargetId.value)
    if (!source || !sameIds(selectedIds.value, editorSelection.value) || JSON.stringify(source) !== editorSourceSnapshot.value ||
        (!demoAdmin.value && source.creator !== currentUserNo.value) ||
        (editorMode.value === 'edit' && editor.value.alertEventID !== editorTargetId.value)) {
      closeStaleDialogs(); feedback.value = '來源事件或權限已變更，請重新選取。'; return
    }
  }
  const error = validateEditor()
  if (error) {
    feedback.value = error
    editorStep.value = error.includes('收件者') ? 'recipients' : error.includes('條件') ? 'conditions' : error.includes('排程') ? 'schedule' : 'basic'
    return
  }
  const saved = cloneEvent(editor.value)
  if (editorMode.value !== 'edit') saved.alertEventID = freshId()
  for (const recipient of saved.recipients) {
    if (recipient.noticeLevel === noticeLevelCount.value) recipient.nextNoticeTime = saved.alertEventType === 0 ? '0' : ''
  }
  saved.createDate = editorMode.value === 'edit' ? saved.createDate : nowLabel()
  saved.creator = editorMode.value === 'edit' ? saved.creator : currentUserNo.value
  saved.lastRunTime = editorMode.value === 'edit' ? saved.lastRunTime : '—'
  if (editorMode.value === 'edit') fixtures.value = fixtures.value.map((row) => row.alertEventID === saved.alertEventID ? saved : row)
  else fixtures.value.unshift(saved)
  editorOpen.value = false
  const remainsVisible = filteredEvents.value.some((row) => row.alertEventID === saved.alertEventID)
  selectedIds.value = remainsVisible ? [saved.alertEventID] : []
  feedback.value = editorMode.value === 'edit' ? '已在本頁 DEV 假資料更新事件。' : '已在本頁 DEV 假資料新增事件。'
  if (!remainsVisible) feedback.value += ' 事件不符合目前查詢條件。'
}
function requestDelete() {
  if (!usesDevelopmentPreview.value || editorOpen.value || confirmDeleteOpen.value || !selectedEvents.value.length) return
  deleteTargets.value = selectedEvents.value.map(cloneEvent)
  deleteActor.value = currentUserNo.value
  deleteAdmin.value = demoAdmin.value
  confirmDeleteOpen.value = true
}
function deleteSelected() {
  if (!usesDevelopmentPreview.value || !confirmDeleteOpen.value || editorOpen.value) return
  if (deleteActor.value !== currentUserNo.value || deleteAdmin.value !== demoAdmin.value ||
      !sameIds(selectedIds.value, deleteTargets.value.map((row) => row.alertEventID)) ||
      deleteTargets.value.some((target) => !selectedEvents.value.some((row) => row.alertEventID === target.alertEventID && JSON.stringify(row) === JSON.stringify(target)))) {
    closeStaleDialogs(); feedback.value = '刪除目標或權限已變更，請重新選取。'; return
  }
  feedback.value = ''
  let removed = 0
  for (const row of deleteTargets.value) {
    if (!demoAdmin.value && row.creator !== currentUserNo.value) {
      feedback.value = removed > 0 ? `已刪除 ${removed} 筆；遇到非本人建立的事件後停止，符合舊 Form 逐筆檢查行為。` : '非管理者只能刪除本人建立的事件。'
      break
    }
    fixtures.value = fixtures.value.filter((event) => event.alertEventID !== row.alertEventID)
    removed += 1
  }
  if (removed && !feedback.value) feedback.value = `已在本頁 DEV 假資料刪除 ${removed} 筆。`
  confirmDeleteOpen.value = false
  deleteTargets.value = []
  selectedIds.value = []
}
function toggleStatus(row: AlertEvent) {
  if (!usesDevelopmentPreview.value || editorOpen.value || confirmDeleteOpen.value || !filteredEvents.value.some((item) => item.alertEventID === row.alertEventID)) return
  if (!demoAdmin.value && row.creator !== currentUserNo.value) {
    feedback.value = '非管理者只能修改本人建立的事件。'
    return
  }
  row.status = row.status === 0 ? 1 : 0
  feedback.value = `已在本頁 DEV 假資料將事件設為${row.status === 0 ? '啟用' : '停用'}。`
}
function formatSchedule(row: AlertEvent) {
  const value = runLabel(row.runFrequent)
  switch (row.runFrequent) {
    case 'OnlyOnce': return `${value} ${row.runYear}/${row.runMonth}/${row.runDay} ${row.runHour}:${row.runMin}`
    case 'EveryYear': return `${value} ${row.runMonth}/${row.runDay} ${row.runHour}:${row.runMin}`
    case 'EveryMonth': return `${value} ${row.runDay} 日 ${row.runHour}:${row.runMin}`
    case 'EveryWeek': return `${value} ${weekLabels[row.runWeek] ?? row.runWeek} ${row.runHour}:${row.runMin}`
    case 'EveryDay': return `${value} ${row.runHour}:${row.runMin}`
    case 'EveryHour': return `${value} 第 ${row.runMin} 分`
    default: return value
  }
}

watch(() => editor.value.alertEventLevel, (level) => {
  if (Number(level) + 1 < activeNoticeLevel.value) activeNoticeLevel.value = Number(level) + 1
})
</script>

<template>
  <main class="alert-page">
    <template v-if="usesDevelopmentPreview">
    <div class="background-content" :inert="editorOpen || confirmDeleteOpen">
    <header class="page-head">
      <div>
        <p class="eyebrow">IEW · IW101 · DEVELOPMENT PREVIEW</p>
        <h1>警示事件設定</h1>
        <p class="subtitle">維護預設／自訂警示事件、觸發條件、通知層級與執行排程</p>
      </div>
      <div class="head-actions"><span class="dev-pill">DEV 假資料</span><button class="button quiet" type="button" @click="emit('close')">返回選單</button></div>
    </header>

    <div class="source-note"><strong>本頁只修改記憶體假資料。</strong> 通知渠道、查詢服務與排程 worker 均不會執行。操作人員：{{ currentUserNo }} <label class="role-switch">DEV 權限<select v-model="demoAdmin"><option :value="false">一般使用者</option><option :value="true">管理者（UserLevel 0）</option></select></label></div>

    <section class="toolbar panel">
      <form class="search" @submit.prevent="applySearch"><label for="alert-search">事件編號</label><input id="alert-search" v-model="searchInput" type="search" placeholder="輸入 AlertEventID" /><button class="button primary" type="submit">查詢</button><button class="button" type="button" @click="searchInput = ''; applySearch()">清除</button></form>
      <div class="toolbar-actions"><button class="button" type="button" @click="openAdd(0)">新增預設事件</button><button class="button" type="button" @click="openAdd(1)">新增自訂事件</button><button class="button" type="button" :disabled="!canEditSelection" @click="openEdit">修改</button><button class="button" type="button" :disabled="!canEditSelection" @click="openCopy">複製</button><button class="button danger" type="button" :disabled="selectedEvents.length === 0" @click="requestDelete">刪除</button></div>
    </section>

    <p v-if="feedback" class="feedback" role="status">{{ feedback }}</p>

    <section class="panel grid-panel">
      <div class="grid-heading"><div><p class="section-label">ALERT EVENT BASIS</p><h2>事件清單</h2></div><span>{{ filteredEvents.length }} 筆合成資料</span></div>
      <div class="table-scroll"><table>
        <thead><tr><th><input aria-label="全選可見事件" type="checkbox" :checked="filteredEvents.length > 0 && selectedIds.length === filteredEvents.length" @change="toggleAllVisible" /></th><th>事件名稱</th><th>類型</th><th>來源</th><th>等級</th><th>通知方式</th><th>收件者</th><th>狀態</th><th>有效日期</th><th>最後執行</th><th>執行頻率</th><th>建立者</th><th>建立時間</th><th>事件編號</th></tr></thead>
        <tbody>
          <tr v-for="row in filteredEvents" :key="row.alertEventID" :class="{ selected: selectedIds.includes(row.alertEventID) }" @click="toggleRow(row.alertEventID)">
            <td><input :aria-label="`選取 ${row.alertEventName}`" type="checkbox" :checked="selectedIds.includes(row.alertEventID)" @click.stop="toggleRow(row.alertEventID)" /></td>
            <td><strong>{{ row.alertEventName }}</strong><small>{{ row.subject }}</small></td><td><span class="type-tag" :class="row.alertEventType === 0 ? 'default' : 'custom'">{{ eventTypeLabel(row.alertEventType) }}</span></td><td>{{ row.sourceName }}</td><td>{{ eventLevelLabel(row.alertEventLevel) }}</td><td>{{ selectedChannelsLabel(row.noticeType) }}</td>
            <td><span v-for="(recipient, index) in row.recipients.filter((item) => item.noticeLevel === 1)" :key="`${recipient.recipient}-${index}`" class="recipient-chip">{{ recipient.recipient }}</span><small v-if="row.recipients.filter((item) => item.noticeLevel === 1).length > 1">等 {{ row.recipients.filter((item) => item.noticeLevel === 1).length }} 位</small></td>
            <td><button class="status-button" :class="row.status === 0 ? 'enabled' : 'disabled'" type="button" @click.stop="toggleStatus(row)">{{ row.status === 0 ? '啟用' : '停用' }}</button></td><td>{{ row.inValidDate || '—' }}</td><td>{{ row.lastRunTime }}</td><td>{{ formatSchedule(row) }}</td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td><td><code>{{ row.alertEventID }}</code></td>
          </tr>
          <tr v-if="filteredEvents.length === 0"><td class="empty" colspan="14">沒有符合事件編號的資料。</td></tr>
        </tbody>
      </table></div>
      <footer class="grid-footer"><span>排序：事件類型 → 事件來源；查詢欄位：AlertEventID</span><span>非管理者僅可修改、複製或刪除本人建立的事件。</span></footer>
    </section>

    </div>
    <div v-if="editorOpen" class="backdrop" role="presentation" @click.self="closeEditor">
      <section class="editor" role="dialog" aria-modal="true" :aria-label="`${editorMode === 'edit' ? '修改' : editorMode === 'copy' ? '複製' : '新增'}警示事件`">
        <header class="editor-head"><div><p class="eyebrow">{{ editor.alertEventType === 0 ? 'DEFAULT EVENT' : 'CUSTOM EVENT' }} · {{ editorMode.toUpperCase() }}</p><h2>{{ editorMode === 'edit' ? '修改警示事件' : editorMode === 'copy' ? '複製警示事件' : '新增警示事件' }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeEditor">×</button></header>
        <nav class="steps" aria-label="警示事件編輯步驟"><button v-for="step in editorSteps" :key="step.key" type="button" :class="{ active: editorStep === step.key }" @click="editorStep = step.key">{{ step.label }}</button></nav>
        <div class="editor-body">
          <template v-if="editorStep === 'basic'">
            <div v-if="editorMode !== 'edit'" class="type-switch"><button type="button" :class="{ active: editor.alertEventType === 0 }" @click="setEventType(0)">預設事件</button><button type="button" :class="{ active: editor.alertEventType === 1 }" @click="setEventType(1)">自訂事件</button></div>
            <div class="form-grid">
              <label v-if="editor.alertEventType === 0">預設事件<span class="required">*</span><select :value="editor.alertEventSource" @change="selectDefaultTemplate(($event.target as HTMLSelectElement).value)"><option value="" disabled>選擇一個預設事件</option><option v-for="template in defaultTemplates" :key="template.id" :value="template.id">{{ template.name }}（{{ template.id }}）</option></select></label>
              <label v-else>警示資料編號<span class="required">*</span><select :value="editor.alertEventSource" @change="selectAlertBase(($event.target as HTMLSelectElement).value)"><option value="" disabled>選擇警示資料</option><option v-for="basis in alertBases" :key="basis.alertNo" :value="basis.alertNo">{{ basis.alertNo }} · {{ basis.alertName }}</option></select></label>
              <label>事件名稱<span class="required">*</span><input v-model="editor.alertEventName" maxlength="120" /></label>
              <label>警示等級<select :value="editor.alertEventLevel" @change="setAlertLevel(Number(($event.target as HTMLSelectElement).value) as 0 | 1 | 2 | 3)"><option v-for="level in eventLevels" :key="level.value" :value="level.value">{{ level.label }}（{{ level.value }}）</option></select></label>
              <label>狀態<select v-model.number="editor.status"><option :value="0">啟用</option><option :value="1">停用</option></select></label>
              <label class="check-field"><input v-model="editor.inValidDate" type="date" /><span>設定失效日期</span></label>
              <fieldset class="channels"><legend>通知方式<span class="required">*</span></legend><label v-for="channel in channelOptions" :key="channel.code"><input v-model="editor.noticeType" type="checkbox" :value="channel.code" />{{ channel.label }}</label></fieldset>
              <label>主旨<input v-model="editor.subject" maxlength="200" /></label>
              <label class="span-two">描述<textarea v-model="editor.description" rows="3" maxlength="1000"></textarea></label>
              <div class="readonly-field"><span>建立者</span><strong>{{ editor.creator }}</strong></div><div class="readonly-field"><span>建立時間</span><strong>{{ editor.createDate }}</strong></div>
            </div>
          </template>

          <template v-else-if="editorStep === 'conditions'">
            <div class="section-intro"><div><h3>{{ editor.alertEventType === 0 ? '預設事件條件' : '自訂條件' }}</h3><p>{{ editor.alertEventType === 0 ? '事件模板以合成欄位和值表示；來源 SQL 不會執行。' : '每筆條件需使用運算子和值，或指定週期與週期時間。' }}</p></div><button class="button" type="button" @click="addCondition">新增條件</button></div>
            <div v-for="(condition, index) in editor.conditions" :key="index" class="condition-row">
              <label>條件欄位<input v-model="condition.field" :readonly="editor.alertEventType === 0" placeholder="欄位名稱" /></label>
              <label>資料型態<select v-model="condition.dataType"><option>String</option><option>Number</option><option>DateTime</option></select></label>
              <label>運算子<select v-model="condition.operator"><option>=</option><option>!=</option><option>&gt;</option><option>&gt;=</option><option>&lt;</option><option>&lt;=</option><option>LIKE</option></select></label>
              <label>條件值<input v-model="condition.value" placeholder="輸入條件值" /></label>
              <label>週期<select v-model="condition.period"><option value="">不使用</option><option value="Minutes">分鐘</option><option value="Hours">小時</option><option value="Days">日</option></select></label>
              <label>週期時間<input :value="condition.periodTime" type="number" min="1" placeholder="—" @input="condition.periodTime = ($event.target as HTMLInputElement).value" /></label>
              <button class="icon-button remove" type="button" :disabled="editor.alertEventType === 0" aria-label="移除條件" @click="removeCondition(index)">×</button>
            </div>
            <p v-if="editor.alertEventType === 0" class="help-note">預設事件的欄位來自 MES Default Event 設定。DEV 只載入代表性假資料，不查詢或執行設定中的 DataSource/SQL。</p>
            <p v-if="editor.alertEventType === 1 && !editor.conditions.length" class="empty-state">目前沒有條件。自訂事件至少需要一筆條件。</p>
          </template>

          <template v-else-if="editorStep === 'schedule'">
            <div class="section-intro"><div><h3>執行排程</h3><p>只顯示 WinForms 依頻率啟用的欄位；此處不會排入 worker。</p></div></div>
            <div class="schedule-card"><label>執行頻率<select v-model="editor.runFrequent"><option v-for="option in frequentOptions" :key="option.value" :value="option.value">{{ option.label }}</option></select></label>
              <label v-for="field in scheduleFields" :key="field">{{ scheduleFieldLabel(field) }}<select v-if="field === 'week'" :value="scheduleFieldModel(field)" @change="updateScheduleField(field, ($event.target as HTMLSelectElement).value)"><option v-for="day in weekOptions" :key="day" :value="day">{{ weekLabels[day] }}</option></select><input v-else :value="scheduleFieldModel(field)" :type="field === 'year' ? 'number' : 'number'" :min="field === 'year' ? 2020 : 0" :max="field === 'year' ? 2099 : field === 'month' ? 12 : field === 'day' ? 31 : field === 'hour' ? 23 : 59" @input="updateScheduleField(field, ($event.target as HTMLInputElement).value)" /></label>
              <label>再次通知間隔（分鐘）<input :value="editor.repeatTime" type="number" min="0" placeholder="空白代表不重複" @input="editor.repeatTime = ($event.target as HTMLInputElement).value" /></label>
            </div>
            <div class="summary-card"><strong>目前排程</strong><span>{{ formatSchedule(editor) }}</span><small>每 10 分鐘模式不需要設定日期或時間欄位。</small></div>
          </template>

          <template v-else>
            <div class="section-intro"><div><h3>通知收件者</h3><p>等級 {{ editor.alertEventLevel }} 會展開 {{ noticeLevelCount }} 個通知層級；每一層至少要有一位收件者。</p></div></div>
            <div class="notice-tabs"><button v-for="level in noticeLevelCount" :key="level" type="button" :class="{ active: activeNoticeLevel === level }" @click="activeNoticeLevel = level">通知層級 {{ level }}</button></div>
            <div class="recipient-list"><article v-for="(recipient, index) in currentRecipients" :key="`${recipient.noticeLevel}-${index}`" class="recipient-row">
              <label>收件者<span class="required">*</span><input v-model="recipient.recipient" list="recipient-options" placeholder="群組或使用者代號" /></label>
              <label>類型<select v-model="recipient.recipientType"><option value="0">群組</option><option value="1">簽核群組</option><option value="2">工程群組</option><option value="3">庫存工程群組</option><option value="4">報表群組</option><option value="5">Hold Disposition 群組</option><option value="99">使用者</option></select></label>
              <label v-if="activeNoticeLevel < noticeLevelCount">下一通知時間（分）<input :value="recipient.nextNoticeTime" type="number" min="0" @input="recipient.nextNoticeTime = ($event.target as HTMLInputElement).value" /></label><div v-else class="last-level"><span>下一通知時間</span><strong>最後層級，{{ editor.alertEventType === 0 ? '固定 0' : '留空' }}</strong></div>
              <label class="notice-text">通知內容<textarea v-model="recipient.noticeInformation" rows="2" placeholder="可留白；舊 Form 儲存空字串" /></label>
              <button class="icon-button remove" type="button" aria-label="移除收件者" @click="removeRecipient(recipient)">×</button>
            </article><datalist id="recipient-options"><option value="EQP-ENG"/><option value="EQP-SUPERVISOR"/><option value="ERF-OWNER"/><option value="ERF-LEAD"/><option value="MFG-MANAGER"/><option value="DEV-1001"/></datalist></div>
            <div class="recipient-actions"><button class="button" type="button" @click="addRecipient">新增收件者</button><div class="tokens"><span>插入通知欄位：</span><button type="button" @click="insertNoticeToken('AlertEventName')">事件名稱</button><button type="button" @click="insertNoticeToken('StartTime')">開始時間</button><button type="button" @click="insertNoticeToken('RecordDuration')">持續時間</button></div></div>
          </template>
        </div>
        <footer class="editor-foot"><span v-if="feedback" class="validation" role="alert">{{ feedback }}</span><div class="footer-actions"><button class="button" type="button" @click="closeEditor">取消</button><button v-if="editorStep !== 'basic'" class="button" type="button" @click="editorStep = editorStep === 'recipients' ? 'schedule' : editorStep === 'schedule' ? 'conditions' : 'basic'">上一步</button><button v-if="editorStep !== 'recipients'" class="button primary" type="button" @click="editorStep = editorStep === 'basic' ? 'conditions' : editorStep === 'conditions' ? 'schedule' : 'recipients'">下一步</button><button v-else class="button primary" type="button" @click="saveEditor">儲存 DEV 假資料</button></div></footer>
      </section>
    </div>

    <div v-if="confirmDeleteOpen" class="backdrop confirm-backdrop" role="presentation" @click.self="confirmDeleteOpen = false"><section class="confirm-dialog" role="alertdialog" aria-modal="true"><p class="eyebrow">DELETE ALERT EVENT</p><h2>刪除選取事件？</h2><p>將在本頁 DEV 假資料逐筆刪除 {{ deleteTargets.length }} 筆。非管理者遇到非本人建立資料時會停止後續處理。</p><ul><li v-for="row in deleteTargets" :key="row.alertEventID">{{ row.alertEventID }} · {{ row.alertEventName }} · {{ row.creator }}</li></ul><footer><button class="button" type="button" @click="confirmDeleteOpen = false">取消</button><button class="button danger" type="button" @click="deleteSelected">確認刪除</button></footer></section></div>
    <footer class="page-footer">{{ props.developmentPreview ? 'Development preview · local synthetic data' : '此頁僅供開發預覽' }} · 不呼叫通知服務、不執行資料來源 SQL、不連接資料庫。</footer>
    </template>
    <section v-else class="unavailable"><h1>警示事件設定</h1><p>正式 API 尚未接通，目前無法使用此功能。</p><button class="button" type="button" @click="emit('close')">返回選單</button></section>
  </main>
</template>

<style scoped>
.background-content{display:contents}.unavailable{margin:auto;padding:2rem;max-width:40rem;background:#fff;border:1px solid #dbe3e8;border-radius:10px}
.alert-page{min-height:100%;padding:28px 32px 22px;background:#f4f6fa;color:#182230;font-family:inherit}.page-head,.grid-heading,.editor-head,.section-intro,.editor-foot,.grid-footer,.toolbar,.search,.toolbar-actions,.head-actions,.footer-actions,.recipient-actions,.tokens{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-head{margin-bottom:18px}.eyebrow,.section-label{margin:0 0 7px;color:#52708d;font-size:11px;font-weight:800;letter-spacing:.13em}.page-head h1,.editor-head h2,.grid-heading h2{margin:0;color:#172b42}.page-head h1{font-size:28px}.subtitle{margin:7px 0 0;color:#66788d}.head-actions{justify-content:flex-end}.dev-pill,.type-tag,.status-button{border-radius:999px;padding:5px 10px;font-size:12px;font-weight:700}.dev-pill{background:#e4f3ec;color:#1d6948}.source-note{margin-bottom:14px;padding:12px 15px;border:1px solid #cfe0ef;border-radius:10px;background:#edf5fc;color:#38536b;font-size:13px}.role-switch{display:inline-flex;align-items:center;gap:8px;margin-left:12px;font-weight:700}.role-switch select{padding:5px 8px;border:1px solid #c8d5e1;border-radius:6px;background:#fff;color:#38536b}.panel{border:1px solid #e0e6ee;border-radius:12px;background:#fff;box-shadow:0 4px 14px #172b4208}.toolbar{margin-bottom:14px;padding:13px 16px;flex-wrap:wrap}.search{justify-content:flex-start}.search label{font-size:13px;font-weight:700}.search input{width:240px}.toolbar-actions{flex-wrap:wrap}.button{min-height:36px;padding:0 13px;border:1px solid #cad4df;border-radius:7px;background:#fff;color:#283b50;font:inherit;font-size:13px;font-weight:700;cursor:pointer}.button:hover:not(:disabled){border-color:#6b8dad;background:#f4f8fc}.button:disabled{cursor:not-allowed;opacity:.46}.button.primary{border-color:#1d5d88;background:#1d5d88;color:#fff}.button.primary:hover:not(:disabled){background:#174c71}.button.quiet{border-color:transparent;background:transparent;color:#536a80}.button.danger{border-color:#efced0;color:#a4353c}.button.danger:hover:not(:disabled){background:#fff4f4}.feedback{margin:0 0 12px;padding:10px 13px;border-radius:8px;background:#fff8dd;color:#785b16;font-size:13px}.grid-panel{overflow:hidden}.grid-heading{padding:16px 18px 12px}.grid-heading h2{font-size:17px}.grid-heading>span{color:#718197;font-size:12px}.table-scroll{overflow:auto;max-height:calc(100vh - 335px)}table{width:100%;min-width:1450px;border-collapse:collapse;font-size:12px}th,td{padding:10px 9px;border-top:1px solid #e8edf2;text-align:left;vertical-align:middle;white-space:nowrap}th{position:sticky;top:0;z-index:1;background:#f6f8fb;color:#63758a;font-size:11px;font-weight:800}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbfe}tbody tr.selected{background:#edf5fc}td strong{display:block;color:#243b52}td small{display:block;margin-top:3px;color:#718197;font-size:10px}.type-tag.default{background:#e8f1fb;color:#285b84}.type-tag.custom{background:#f2ecfb;color:#64498b}.recipient-chip{display:inline-block;margin-right:4px;padding:3px 6px;border-radius:5px;background:#f0f3f7;color:#42576d}.status-button{border:0;cursor:pointer}.status-button.enabled{background:#e3f5eb;color:#24724e}.status-button.disabled{background:#f1f2f4;color:#777}.grid-footer{padding:11px 16px;color:#718197;font-size:11px}.empty{text-align:center;color:#8290a1;padding:30px}.page-footer{padding:16px 2px 0;color:#8190a2;font-size:11px}.backdrop{position:fixed;inset:0;z-index:40;display:grid;place-items:center;padding:24px;background:#14233880}.editor{display:flex;width:min(1120px,100%);max-height:min(850px,94vh);flex-direction:column;overflow:hidden;border-radius:14px;background:#fff;box-shadow:0 24px 80px #071a2c45}.editor-head{padding:20px 24px 16px;border-bottom:1px solid #e8edf2}.editor-head h2{font-size:21px}.icon-button{width:34px;height:34px;border:1px solid #d7dfe8;border-radius:7px;background:#fff;color:#5d6c7c;font-size:22px;line-height:1;cursor:pointer}.steps,.notice-tabs{display:flex;gap:5px;padding:10px 20px;border-bottom:1px solid #e8edf2;background:#f8fafc}.steps button,.notice-tabs button{padding:9px 12px;border:0;border-radius:7px;background:transparent;color:#63758a;font:inherit;font-size:13px;font-weight:700;cursor:pointer}.steps button.active,.notice-tabs button.active{background:#e2eef8;color:#1d5d88}.editor-body{overflow:auto;min-height:340px;padding:20px 24px}.type-switch{display:flex;gap:6px;margin-bottom:18px}.type-switch button{padding:8px 13px;border:1px solid #d7dfe8;border-radius:7px;background:#fff;color:#536a80;font:inherit;cursor:pointer}.type-switch button.active{border-color:#5284aa;background:#eaf3fb;color:#245b82}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:15px 18px}.form-grid label,.schedule-card label,.condition-row label,.recipient-row label{display:flex;min-width:0;flex-direction:column;gap:6px;color:#53677c;font-size:12px;font-weight:700}.form-grid input,.form-grid select,.form-grid textarea,.schedule-card input,.schedule-card select,.condition-row input,.condition-row select,.recipient-row input,.recipient-row select,.recipient-row textarea,.search input{min-height:36px;box-sizing:border-box;padding:8px 10px;border:1px solid #ccd6e0;border-radius:7px;background:#fff;color:#24384e;font:inherit;font-size:13px}.form-grid textarea,.recipient-row textarea{resize:vertical}.span-two{grid-column:span 2}.required{margin-left:4px;color:#be3c45}.check-field{align-items:center;flex-direction:row!important;align-self:end;min-height:36px}.check-field input{width:18px;min-height:18px}.channels{display:flex;flex-wrap:wrap;align-items:center;gap:14px;margin:0;padding:11px 12px;border:1px solid #dce3eb;border-radius:8px}.channels legend{padding:0 5px;color:#53677c;font-size:12px;font-weight:700}.channels label{display:flex;align-items:center;gap:5px;color:#344a60;font-size:12px}.channels input{width:15px;min-height:15px}.readonly-field{display:flex;flex-direction:column;gap:5px;color:#748397;font-size:11px}.readonly-field strong{color:#344a60;font-size:13px}.section-intro{margin-bottom:15px}.section-intro h3{margin:0;color:#203a53;font-size:16px}.section-intro p,.help-note{margin:6px 0 0;color:#75869a;font-size:12px}.condition-row{display:grid;grid-template-columns:1.25fr .8fr .8fr 1fr .75fr .75fr 34px;align-items:end;gap:9px;margin-bottom:10px;padding:12px;border:1px solid #e1e7ed;border-radius:9px;background:#fbfcfd}.condition-row input:read-only{background:#f0f2f5}.remove{align-self:end;font-size:20px}.remove:disabled{opacity:.35}.help-note{padding:10px 12px;border-radius:7px;background:#f3f6fa;line-height:1.6}.empty-state{padding:22px;text-align:center;color:#8794a4}.schedule-card{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:15px;padding:18px;border:1px solid #e0e7ee;border-radius:10px;background:#fbfcfd}.summary-card{display:flex;flex-direction:column;gap:6px;margin-top:15px;padding:13px 15px;border-left:3px solid #5186ac;border-radius:5px;background:#f0f6fb;color:#34546e}.summary-card small{color:#75869a}.notice-tabs{padding:0 0 12px;background:#fff}.recipient-list{display:flex;flex-direction:column;gap:10px;padding-top:12px}.recipient-row{display:grid;grid-template-columns:1.15fr .9fr 1fr 34px;align-items:end;gap:10px;padding:12px;border:1px solid #e1e7ed;border-radius:9px}.recipient-row .notice-text{grid-column:span 3}.last-level{display:flex;min-height:56px;flex-direction:column;justify-content:center;gap:5px;color:#78879a;font-size:11px}.last-level strong{color:#344a60;font-size:12px}.recipient-actions{justify-content:space-between;flex-wrap:wrap;margin-top:14px}.tokens{justify-content:flex-start;flex-wrap:wrap;color:#75869a;font-size:11px}.tokens button{padding:6px 9px;border:1px solid #d8e1e9;border-radius:6px;background:#fff;color:#47657f;font:inherit;font-size:11px;cursor:pointer}.editor-foot{min-height:58px;padding:10px 22px;border-top:1px solid #e8edf2}.footer-actions{justify-content:flex-end}.validation{color:#a43b40;font-size:12px}.confirm-dialog{width:min(440px,100%);padding:22px;border-radius:12px;background:#fff;box-shadow:0 20px 70px #071a2c55}.confirm-dialog h2{margin:0;color:#213a52;font-size:19px}.confirm-dialog>p:not(.eyebrow){color:#6c7d90;font-size:13px;line-height:1.6}.confirm-dialog footer{display:flex;justify-content:flex-end;gap:9px;margin-top:20px}
@media(max-width:900px){.alert-page{padding:18px}.page-head,.toolbar{align-items:flex-start;flex-direction:column}.toolbar-actions{width:100%}.form-grid{grid-template-columns:1fr}.span-two{grid-column:auto}.condition-row{grid-template-columns:repeat(2,minmax(0,1fr))}.recipient-row{grid-template-columns:repeat(2,minmax(0,1fr))}.recipient-row .notice-text{grid-column:span 2}.schedule-card{grid-template-columns:repeat(2,minmax(0,1fr))}.grid-footer{align-items:flex-start;flex-direction:column}}
</style>
