<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type EditorMode = 'add' | 'edit' | 'copy' | null
type EditableField = 'reasonName' | 'reasonLevel' | 'reasonType' | 'reasonSubType' | 'description'
interface ReasonTypeOption { value: number; label: string }
interface SubTypeOption { reasonType: number; reasonSubType: string; reasonSubTypeName: string }
interface ReasonRow {
  reasonNo: string
  reasonName: string
  reasonLevel: number
  reasonType: number
  reasonTypeName?: string | null
  reasonSubType: string | null
  description: string | null
  creator: string | null
  createDate: string | null
  issueState: IssueState
  dataStamp: number | null
  reviser: string | null
  reviseDate: string | null
  editableFields?: EditableField[]
}
interface MockStore { rows: ReasonRow[] }
type ListPayload<T> = T[] | { items?: T[] }

const props = withDefaults(defineProps<{ apiBaseUrl: string; currentUserNo?: string; developmentPreview?: boolean; systemMode?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const appBase = import.meta.env.BASE_URL.replace(/\/+$/, '')
const mock = computed(() => import.meta.env.DEV && props.developmentPreview)
const showReasonSubTypeColumn = computed(() => props.systemMode?.toUpperCase() !== 'SPK')
const storageKey = 'ymes-dev-mock:qc-reason-basis:v1'
const issueStates: { value: IssueState; label: string }[] = [
  { value: 0, label: '未簽核' }, { value: 1, label: '簽核中' }, { value: 2, label: '已簽核' }, { value: -1, label: '不使用' },
]
// Local preview examples only; production values come from the legacy MES ValueList.
const demoTypes: ReasonTypeOption[] = [
  { value: 0, label: '0 — Scrap（DEMO）' }, { value: 1, label: '1 — Defect（DEMO）' },
  { value: 5, label: '5 — Adjust（DEMO）' }, { value: 6, label: '6 — EQP（DEMO）' },
]
const demoSubTypes: SubTypeOption[] = [
  { reasonType: 0, reasonSubType: 'DEV-RS-SCRAP', reasonSubTypeName: 'DEV SCRAP SAMPLE' },
  { reasonType: 1, reasonSubType: 'DEV-RS-DEFECT', reasonSubTypeName: 'DEV DEFECT SAMPLE' },
  { reasonType: 5, reasonSubType: 'DEV-RS-ADJUST', reasonSubTypeName: 'DEV ADJUST SAMPLE' },
  { reasonType: 6, reasonSubType: 'DEV-RS-EQP', reasonSubTypeName: 'DEV EQP SAMPLE' },
]
const seedRows: ReasonRow[] = [
  { reasonNo: 'DEV-RSN-001', reasonName: 'DEV SCRAP ROOT CAUSE', reasonLevel: 0, reasonType: 0, reasonTypeName: '0 — Scrap（DEMO）', reasonSubType: 'DEV-RS-SCRAP', description: 'DEV 未簽核範例。', creator: 'DEV001', createDate: '2026-11-10T08:00:00+08:00', issueState: 0, dataStamp: 0, reviser: null, reviseDate: null },
  { reasonNo: 'DEV-RSN-002', reasonName: 'DEV DEFECT ROOT CAUSE', reasonLevel: 1, reasonType: 1, reasonTypeName: '1 — Defect（DEMO）', reasonSubType: 'DEV-RS-DEFECT', description: 'DEV 簽核中範例。', creator: 'DEV001', createDate: '2026-11-10T08:20:00+08:00', issueState: 1, dataStamp: 1, reviser: 'DEV002', reviseDate: '2026-11-10T09:00:00+08:00' },
  { reasonNo: 'DEV-RSN-003', reasonName: 'DEV ADJUST ROOT CAUSE', reasonLevel: 2, reasonType: 5, reasonTypeName: '5 — Adjust（DEMO）', reasonSubType: 'DEV-RS-ADJUST', description: 'DEV 已簽核範例。', creator: 'DEV002', createDate: '2026-11-11T08:00:00+08:00', issueState: 2, dataStamp: 2, reviser: 'DEV001', reviseDate: '2026-11-11T09:00:00+08:00' },
  { reasonNo: 'DEV-RSN-004', reasonName: 'DEV EQP ROOT CAUSE', reasonLevel: 3, reasonType: 6, reasonTypeName: '6 — EQP（DEMO）', reasonSubType: 'DEV-RS-EQP', description: 'DEV 不使用範例。', creator: 'DEV001', createDate: '2026-11-12T08:00:00+08:00', issueState: -1, dataStamp: 3, reviser: 'DEV001', reviseDate: '2026-11-12T09:00:00+08:00' },
]

const rows = ref<ReasonRow[]>([])
const reasonTypes = ref<ReasonTypeOption[]>([])
const subtypeOptions = ref<SubTypeOption[]>([])
const issueState = ref<IssueState>(0)
const searchInput = ref('')
const appliedSearch = ref('')
const selectedKeys = ref<string[]>([])
const activeKey = ref('')
const loading = ref(false)
const initializing = ref(true)
const busy = ref(false)
const errorMessage = ref('')
const notice = ref('')
const editorMode = ref<EditorMode>(null)
const sourceRow = ref<ReasonRow | null>(null)
const editor = ref({ reasonNo: '', reasonName: '', reasonLevel: 0, reasonType: 0, reasonSubType: '', description: '' })
const editorError = ref('')
const editorNotice = ref('')
const saving = ref(false)
const createDate = ref('')
const lookupOpen = ref(false)
const lookupBusy = ref(false)
const lookupSearch = ref('')
const lookupError = ref('')
const requiresCheck = ref(false)
const activeWrites = ref(0)
let contextEpoch = 0
let editorEpoch = 0
let lookupEpoch = 0
let refreshEpoch = 0
let typeEpoch = 0
let isUnmounted = false

watch(() => [props.currentUserNo, props.apiBaseUrl, props.developmentPreview] as const, () => {
  const interrupted = busy.value || saving.value
  contextEpoch++
  editorEpoch++; lookupEpoch++; refreshEpoch++; typeEpoch++
  rows.value = []; reasonTypes.value = []; subtypeOptions.value = []
  selectedKeys.value = []; activeKey.value = ''; searchInput.value = ''; appliedSearch.value = ''
  editorMode.value = null; sourceRow.value = null; lookupOpen.value = false
  initializing.value = false; loading.value = false; busy.value = false; saving.value = false; lookupBusy.value = false
  editorError.value = ''; editorNotice.value = ''; lookupError.value = ''; notice.value = ''
  if (interrupted) requiresCheck.value = true
  errorMessage.value = requiresCheck.value ? '先前操作可能尚未完成或已成功；請確認原環境的結果，勿重複送出。' : ''
}, { flush: 'sync' })
onBeforeUnmount(() => { isUnmounted = true; contextEpoch++; editorEpoch++; lookupEpoch++; refreshEpoch++; typeEpoch++ })

const visibleRows = computed(() => rows.value
  .filter(row => row.issueState === issueState.value)
  .filter(row => matchesSearch(row.reasonNo, appliedSearch.value))
  .sort((a, b) => a.reasonNo.localeCompare(b.reasonNo)))
const selectedRows = computed(() => visibleRows.value.filter(row => selectedKeys.value.includes(row.reasonNo)))
const activeRow = computed(() => rows.value.find(row => row.reasonNo === activeKey.value) ?? null)
const editorTitle = computed(() => '品質原因基本資料（' + (editorMode.value === 'add' ? '新增' : editorMode.value === 'copy' ? '複製' : '修改') + '）')
const currentUser = computed(() => props.currentUserNo?.trim() || (mock.value ? 'DEV001' : ''))
const filteredSubtypes = computed(() => {
  const search = lookupSearch.value.trim().toLocaleLowerCase()
  return subtypeOptions.value.filter(option => !search || (option.reasonSubType + ' ' + option.reasonSubTypeName).toLocaleLowerCase().includes(search))
})
const canSave = computed(() => editorMode.value !== null && !saving.value && !busy.value && !loading.value && !initializing.value &&
  !requiresCheck.value && (editorMode.value !== 'edit' || editableFields().length > 0))

function clone<T>(value: T): T { return structuredClone(value) }
function snapshotRow(row: ReasonRow): ReasonRow {
  return { ...row, ...(row.editableFields ? { editableFields: [...row.editableFields] } : {}) }
}
function now(): string { return new Date().toISOString() }
function formatDate(value: string | null): string {
  if (!value) return ''
  const parsed = new Date(value)
  return Number.isNaN(parsed.getTime()) ? value : parsed.toLocaleString('zh-TW', { hour12: false })
}
function matchesSearch(value: string, pattern: string): boolean {
  if (!pattern) return true
  const escaped = pattern.replace(/[.*+?^${}()|[\]\\]/g, '\\$&').replace(/%/g, '.*').replace(/_/g, '.')
  return new RegExp('^' + escaped + '$', 'i').test(value)
}
function readStore(): MockStore {
  try {
    const stored = window.localStorage.getItem(storageKey)
    if (stored) {
      const parsed = JSON.parse(stored) as MockStore
      if (Array.isArray(parsed.rows)) return parsed
    }
  } catch { /* reset invalid preview data */ }
  const initial = { rows: clone(seedRows) }
  writeStore(initial)
  return initial
}
function writeStore(store: MockStore): void { window.localStorage.setItem(storageKey, JSON.stringify(store)) }
function apiUrl(path: string): string {
  const base = props.apiBaseUrl.trim()
  if (!base) throw new Error('目前環境尚未設定 API 位址。')
  return new URL(path.replace(/^\/+/, ''), new URL(base.replace(/\/+$/, '') + '/', window.location.origin)).toString()
}
async function request<T>(path: string, init: RequestInit = {}, isCurrent: () => boolean = () => true): Promise<T> {
  if (isUnmounted || !isCurrent()) throw new Error('頁面已關閉或操作已變更。')
  const epoch = contextEpoch
  const headers = new Headers(init.headers)
  if (init.body && !(init.body instanceof FormData) && !headers.has('Content-Type')) headers.set('Content-Type', 'application/json')
  const response = await fetch(apiUrl(path), { credentials: 'include', ...init, headers })
  if (epoch !== contextEpoch || !isCurrent()) throw new Error('操作環境已變更。')
  if (response.status === 401) {
    if (!busy.value && !saving.value) window.location.assign(appBase + '/')
    throw new Error('登入狀態已逾期，請重新登入。')
  }
  if (!response.ok) {
    const problem = await response.json().catch(() => null) as { detail?: string; title?: string; message?: string } | null
    if (epoch !== contextEpoch || !isCurrent()) throw new Error('操作環境已變更。')
    throw new Error(problem?.detail || problem?.message || problem?.title || `API 呼叫失敗（${response.status}）。`)
  }
  if (response.status === 204) return undefined as T
  const result = await response.json() as T
  if (epoch !== contextEpoch || !isCurrent()) throw new Error('操作環境已變更。')
  return result
}
async function writeRequest<T>(path: string, init: RequestInit): Promise<T> {
  activeWrites.value++
  try { return await request<T>(path, init) }
  finally { activeWrites.value-- }
}
function reasonTypeLabel(value: number, fallback?: string | null): string {
  return reasonTypes.value.find(option => option.value === value)?.label ?? fallback ?? String(value)
}
function editableFields(): EditableField[] {
  if (editorMode.value !== 'edit' || !sourceRow.value) return ['reasonName', 'reasonLevel', 'reasonType', 'reasonSubType', 'description']
  if (sourceRow.value.issueState === 0) return ['reasonName', 'reasonLevel', 'reasonType', 'reasonSubType', 'description']
  if (sourceRow.value.issueState === 1) return []
  return sourceRow.value.editableFields ?? []
}
function canEdit(field: EditableField): boolean { return editorMode.value !== 'edit' || editableFields().includes(field) }
function refreshSelection(key = ''): void {
  const match = visibleRows.value.find(row => row.reasonNo === key)
  activeKey.value = match?.reasonNo ?? visibleRows.value[0]?.reasonNo ?? ''
  selectedKeys.value = match ? [match.reasonNo] : []
}
async function refresh(focusKey = ''): Promise<boolean> {
  const epoch = contextEpoch
  const generation = ++refreshEpoch
  const isCurrent = () => !isUnmounted && epoch === contextEpoch && generation === refreshEpoch
  loading.value = true; errorMessage.value = ''
  try {
    if (mock.value) rows.value = clone(readStore().rows)
    else {
      const query = new URLSearchParams({ searchFieldName: 'ReasonNo', searchFieldValue: appliedSearch.value })
      const result = await request<ListPayload<ReasonRow>>('api/qc/reason-basis?' + query.toString(), {}, isCurrent)
      if (!isCurrent()) return false
      rows.value = Array.isArray(result) ? result : result.items ?? []
    }
    refreshSelection(focusKey)
    return true
  } catch (error) {
    if (isCurrent()) errorMessage.value = error instanceof Error ? error.message : '載入品質原因基本資料失敗。'
    return false
  } finally { if (isCurrent()) loading.value = false }
}
async function loadReasonTypes(): Promise<void> {
  const epoch = contextEpoch
  const generation = ++typeEpoch
  const isCurrent = () => !isUnmounted && epoch === contextEpoch && generation === typeEpoch
  try {
    if (mock.value) reasonTypes.value = clone(demoTypes)
    else {
      const result = await request<ListPayload<ReasonTypeOption>>('api/qc/reason-basis/reason-types', {}, isCurrent)
      if (!isCurrent()) return
      reasonTypes.value = Array.isArray(result) ? result : result.items ?? []
    }
  } catch (error) { if (isCurrent()) errorMessage.value = error instanceof Error ? error.message : '載入 ReasonType 選項失敗。' }
}
function query(): void { if (busy.value || saving.value || loading.value || initializing.value) return; appliedSearch.value = searchInput.value.trim(); selectedKeys.value = []; void loadReasonTypes(); void refresh() }
function acknowledgeCheck(): void {
  if (!requiresCheck.value || busy.value || saving.value || activeWrites.value) return
  if (!window.confirm('請先確認原環境的操作結果。已確認後才解除限制，是否繼續？')) return
  resetEditor(); rows.value = []; selectedKeys.value = []; activeKey.value = ''
  requiresCheck.value = false; errorMessage.value = ''; notice.value = '請重新查詢後再操作。'
}
function setIssueState(value: IssueState): void { if (busy.value || saving.value || loading.value || initializing.value) return; issueState.value = value; selectedKeys.value = []; refreshSelection() }
function setActive(row: ReasonRow): void { if (busy.value || saving.value || loading.value || initializing.value || editorMode.value) return; activeKey.value = row.reasonNo }
function toggleSelected(row: ReasonRow): void {
  if (busy.value || saving.value || loading.value || initializing.value || editorMode.value) return
  selectedKeys.value = selectedKeys.value.includes(row.reasonNo)
    ? selectedKeys.value.filter(key => key !== row.reasonNo)
    : [...selectedKeys.value, row.reasonNo]
  activeKey.value = row.reasonNo
}
function openAdd(): void {
  if (busy.value || saving.value || loading.value || initializing.value || requiresCheck.value || editorMode.value) return
  editorEpoch++
  editorMode.value = 'add'; sourceRow.value = null
  editor.value = { reasonNo: '', reasonName: '', reasonLevel: 0, reasonType: reasonTypes.value[0]?.value ?? 0, reasonSubType: '', description: '' }
  createDate.value = now(); editorError.value = ''; editorNotice.value = ''; subtypeOptions.value = []
}
function openEdit(): void {
  if (busy.value || saving.value || loading.value || initializing.value || requiresCheck.value || editorMode.value || !activeRow.value) return
  editorEpoch++
  editorMode.value = 'edit'; sourceRow.value = snapshotRow(activeRow.value)
  editor.value = { reasonNo: activeRow.value.reasonNo, reasonName: activeRow.value.reasonName, reasonLevel: activeRow.value.reasonLevel, reasonType: activeRow.value.reasonType, reasonSubType: activeRow.value.reasonSubType ?? '', description: activeRow.value.description ?? '' }
  createDate.value = activeRow.value.createDate ?? ''; editorError.value = ''; editorNotice.value = ''; subtypeOptions.value = []
}
function openCopy(): void {
  if (busy.value || saving.value || loading.value || initializing.value || requiresCheck.value || editorMode.value || !activeRow.value) return
  editorEpoch++
  editorMode.value = 'copy'; sourceRow.value = snapshotRow(activeRow.value)
  editor.value = { reasonNo: activeRow.value.reasonNo, reasonName: activeRow.value.reasonName, reasonLevel: activeRow.value.reasonLevel, reasonType: activeRow.value.reasonType, reasonSubType: activeRow.value.reasonSubType ?? '', description: activeRow.value.description ?? '' }
  createDate.value = now(); editorError.value = ''; editorNotice.value = '複製已帶入來源資料，請輸入新的 ReasonNo。'; subtypeOptions.value = []
}
function closeLookup(): void { lookupEpoch++; lookupOpen.value = false; lookupBusy.value = false; subtypeOptions.value = []; lookupError.value = '' }
function resetEditor(): void { editorEpoch++; closeLookup(); editorMode.value = null; sourceRow.value = null; editorError.value = ''; editorNotice.value = '' }
function closeEditor(): void { if (!saving.value) resetEditor() }
function changeReasonType(): void { editor.value.reasonSubType = ''; closeLookup() }
async function openSubtypeLookup(): Promise<void> {
  const epoch = contextEpoch
  const currentEditor = editorEpoch
  const currentLookup = ++lookupEpoch
  const reasonType = editor.value.reasonType
  const isCurrent = () => !isUnmounted && epoch === contextEpoch && currentEditor === editorEpoch && currentLookup === lookupEpoch && lookupOpen.value && editor.value.reasonType === reasonType
  subtypeOptions.value = []
  lookupOpen.value = true; lookupBusy.value = true; lookupSearch.value = ''; lookupError.value = ''
  try {
    if (mock.value) subtypeOptions.value = clone(demoSubTypes.filter(option => option.reasonType === reasonType))
    else {
      const query = new URLSearchParams({ reasonType: String(reasonType) })
      const result = await request<ListPayload<SubTypeOption>>('api/qc/reason-basis/subtype-options?' + query.toString(), {}, isCurrent)
      if (!isCurrent()) return
      subtypeOptions.value = Array.isArray(result) ? result : result.items ?? []
    }
  } catch (error) { if (isCurrent()) lookupError.value = error instanceof Error ? error.message : '載入已核准子類別失敗。' }
  finally { if (isCurrent()) lookupBusy.value = false }
}
function selectSubtype(option: SubTypeOption): void {
  if (!lookupOpen.value || lookupBusy.value || option.reasonType !== editor.value.reasonType || !subtypeOptions.value.some(row => row.reasonType === option.reasonType && row.reasonSubType === option.reasonSubType)) return
  editor.value.reasonSubType = option.reasonSubType
  closeLookup()
  editorNotice.value = ''
}
function validate(): string {
  const reasonNo = editor.value.reasonNo.trim().toUpperCase()
  const name = editor.value.reasonName.trim()
  if (!reasonNo) return 'ReasonNo 為必填。'
  if (reasonNo.length > 20) return 'ReasonNo 不可超過 20 個字元。'
  if (reasonNo.includes(',') || reasonNo.includes('，')) return 'ReasonNo 不可包含逗號。'
  if (!name) return 'ReasonName 為必填。'
  if (name.length > 100) return 'ReasonName 不可超過 100 個字元。'
  if (!reasonTypes.value.some(option => option.value === editor.value.reasonType)) return '請選擇有效的 ReasonType。'
  if (!Number.isInteger(editor.value.reasonLevel) || editor.value.reasonLevel < 0 || editor.value.reasonLevel > 9) return 'ReasonLevel 必須是 0–9 的整數。'
  if (editor.value.description.length > 255) return 'Description 不可超過 255 個字元。'
  if (editor.value.reasonSubType.length > 50) return 'ReasonSubType 不可超過 50 個字元。'
  if (editorMode.value === 'edit' && sourceRow.value?.issueState === 1) return '簽核中的資料不可修改。'
  if (editorMode.value !== 'edit' && rows.value.some(row => row.reasonNo.toUpperCase() === reasonNo)) return 'ReasonNo 已存在。'
  if (editorMode.value === 'edit' && editableFields().length === 0) return '此資料狀態目前沒有可修改欄位。'
  return ''
}
async function save(keepOpen: boolean): Promise<void> {
  if (requiresCheck.value || saving.value || busy.value || loading.value || initializing.value) return
  editorError.value = validate()
  if (editorError.value || !editorMode.value) return
  const mode = editorMode.value
  const original = sourceRow.value
  const reasonNo = editor.value.reasonNo.trim().toUpperCase()
  const payload = {
    reasonName: editor.value.reasonName.trim(), reasonLevel: editor.value.reasonLevel,
    reasonType: editor.value.reasonType, reasonSubType: editor.value.reasonSubType || null,
    description: editor.value.description.trim() || null,
  }
  saving.value = true
  const epoch = contextEpoch
  let attempted = false
  let written = false
  try {
    attempted = true
    if (mock.value) {
      const store = readStore()
      if (mode === 'edit') {
        const row = store.rows.find(item => item.reasonNo === original?.reasonNo)
        if (!row) throw new Error('資料已不存在，請重新查詢。')
        if (canEdit('reasonName')) row.reasonName = payload.reasonName
        if (canEdit('reasonLevel')) row.reasonLevel = payload.reasonLevel
        if (canEdit('reasonType')) { row.reasonType = payload.reasonType; row.reasonTypeName = reasonTypeLabel(payload.reasonType) }
        if (canEdit('reasonSubType')) row.reasonSubType = payload.reasonSubType
        if (canEdit('description')) row.description = payload.description
        row.reviser = currentUser.value; row.reviseDate = now(); row.dataStamp = (row.dataStamp ?? 0) + 1
      } else {
        store.rows.push({ ...payload, reasonNo, creator: currentUser.value, createDate: createDate.value, issueState: 0, dataStamp: 0, reviser: null, reviseDate: null, reasonTypeName: reasonTypeLabel(payload.reasonType) })
      }
      writeStore(store)
    } else if (mode === 'edit') {
      const row = original!
      const query = new URLSearchParams({ issueState: String(row.issueState) })
      if (row.dataStamp !== null) query.set('dataStamp', String(row.dataStamp))
      await writeRequest('api/qc/reason-basis/' + encodeURIComponent(row.reasonNo) + '?' + query.toString(), { method: 'PUT', body: JSON.stringify(payload) })
    } else await writeRequest('api/qc/reason-basis', { method: 'POST', body: JSON.stringify({ ...payload, reasonNo }) })
    if (epoch !== contextEpoch) return
    written = true
    if (!await refresh(reasonNo)) {
      if (epoch === contextEpoch) { requiresCheck.value = true; editorError.value = '資料已儲存，但重新查詢失敗；請確認結果，勿重複送出。' }
      return
    }
    if (epoch !== contextEpoch) return
    if (keepOpen && mode !== 'edit') editorNotice.value = '資料已套用；新增或複製前請輸入新的 ReasonNo。'
    else if (keepOpen) {
      const matches = rows.value.filter(row => row.reasonNo === original?.reasonNo)
      const latest = matches[0]
      if (!original || matches.length !== 1 || !latest || latest.issueState !== original.issueState ||
          !(latest.dataStamp === null || (typeof latest.dataStamp === 'number' && Number.isSafeInteger(latest.dataStamp)))) {
        requiresCheck.value = true
        editorError.value = '資料已儲存，但無法確認原資料的最新狀態；請重新查詢並確認，勿重複送出。'
        return
      }
      sourceRow.value = snapshotRow(latest); editorNotice.value = '資料已套用。'
    }
    else resetEditor()
  } catch (error) {
    if (epoch !== contextEpoch) return
    if (attempted && !written) { requiresCheck.value = true; editorError.value = '操作結果可能不明，請確認後再操作，勿重複送出。' }
    else editorError.value = error instanceof Error ? error.message : '儲存品質原因基本資料失敗。'
  }
  finally { if (epoch === contextEpoch) saving.value = false }
}
function rowQuery(row: ReasonRow): string {
  const query = new URLSearchParams({ issueState: String(row.issueState) })
  if (row.dataStamp !== null) query.set('dataStamp', String(row.dataStamp))
  return query.toString()
}
async function removeSelected(): Promise<void> {
  if (busy.value || saving.value || loading.value || initializing.value || requiresCheck.value || editorMode.value) return
  const targets = [...selectedRows.value]
  if (!targets.length) { errorMessage.value = '請先選取要刪除的資料。'; return }
  if (issueState.value === 1 || targets.some(row => row.issueState === 1)) { errorMessage.value = '簽核中的資料不可刪除。'; return }
  const verb = issueState.value === 2 ? '停用' : '刪除'
  if (!window.confirm(`確定${verb}選取的 ${targets.length} 筆資料？`)) return
  busy.value = true; errorMessage.value = ''; notice.value = ''
  const epoch = contextEpoch
  const useMock = mock.value
  let completed = 0; let failureMessage = ''
  try {
    for (const row of targets) {
      if (epoch !== contextEpoch) return
      if (useMock) {
        const store = readStore()
        if (row.issueState === 2) {
          const current = store.rows.find(item => item.reasonNo === row.reasonNo)!
          current.issueState = -1; current.reviser = currentUser.value; current.reviseDate = now(); current.dataStamp = (current.dataStamp ?? 0) + 1
        } else store.rows = store.rows.filter(item => item.reasonNo !== row.reasonNo)
        writeStore(store)
      } else await writeRequest('api/qc/reason-basis/' + encodeURIComponent(row.reasonNo) + '?' + rowQuery(row), { method: 'DELETE' })
      if (epoch !== contextEpoch) return
      completed++
    }
    notice.value = `已完成 ${completed} 筆資料的刪除或停用。`
  } catch (error) { if (epoch === contextEpoch) { requiresCheck.value = true; failureMessage = `操作結果可能不明，請確認後再操作，勿重複送出。${completed ? `（前 ${completed} 筆已完成）` : ''}` } }
  finally {
    if (epoch === contextEpoch) {
      if (completed && !await refresh()) { requiresCheck.value = true; failureMessage = `前 ${completed} 筆已完成，但重新查詢失敗；請確認結果，勿重複送出。` }
      if (epoch === contextEpoch) { if (failureMessage) errorMessage.value = failureMessage; busy.value = false }
    }
  }
}
async function approveSelected(): Promise<void> {
  if (busy.value || saving.value || loading.value || initializing.value || requiresCheck.value || editorMode.value) return
  const targets = [...selectedRows.value]
  if (!targets.length) { errorMessage.value = '請先選取要核准的資料。'; return }
  if (issueState.value !== 0 || targets.some(row => row.issueState !== 0)) { errorMessage.value = '只有未簽核資料可以送出核准。'; return }
  if (!window.confirm(`確定送出核准選取的 ${targets.length} 筆資料？`)) return
  busy.value = true; errorMessage.value = ''; notice.value = ''
  const epoch = contextEpoch
  const useMock = mock.value
  let completed = 0; let failureMessage = ''
  try {
    for (const row of targets) {
      if (epoch !== contextEpoch) return
      if (useMock) {
        const store = readStore(); const current = store.rows.find(item => item.reasonNo === row.reasonNo)!
        current.issueState = 2; current.reviser = currentUser.value; current.reviseDate = now(); current.dataStamp = (current.dataStamp ?? 0) + 1; writeStore(store)
      } else await writeRequest('api/qc/reason-basis/' + encodeURIComponent(row.reasonNo) + '/approve?' + rowQuery(row), { method: 'POST' })
      if (epoch !== contextEpoch) return
      completed++
    }
    notice.value = mock.value ? `已核准 ${completed} 筆預覽資料。` : `已送出 ${completed} 筆核准；狀態依 REASON BASIS Issue Job 流程更新。`
  } catch (error) { if (epoch === contextEpoch) { requiresCheck.value = true; failureMessage = `操作結果可能不明，請確認後再操作，勿重複送出。${completed ? `（前 ${completed} 筆已完成）` : ''}` } }
  finally {
    if (epoch === contextEpoch) {
      if (completed && !await refresh()) { requiresCheck.value = true; failureMessage = `前 ${completed} 筆已完成，但重新查詢失敗；請確認結果，勿重複送出。` }
      if (epoch === contextEpoch) { if (failureMessage) errorMessage.value = failureMessage; busy.value = false }
    }
  }
}

onMounted(async () => {
  const epoch = contextEpoch
  try { await loadReasonTypes(); if (!isUnmounted && epoch === contextEpoch) await refresh() }
  finally { if (!isUnmounted && epoch === contextEpoch) initializing.value = false }
})
</script>

<template>
  <main class="reason-basis-page">
    <header class="page-heading"><h1>品質原因基本資料</h1><span v-if="mock" class="dev-badge">DEV 假資料</span></header>
    <section class="query-panel" aria-label="查詢條件">
      <div class="states" role="radiogroup" aria-label="簽核狀態">
        <label v-for="state in issueStates" :key="state.value" class="state-option"><input type="radio" name="reason-basis-state" :value="state.value" :checked="issueState === state.value" :disabled="busy || saving || loading || initializing" @change="setIssueState(state.value)"><span>{{ state.label }}</span></label>
      </div>
      <label for="reason-basis-search">ReasonNo</label><input id="reason-basis-search" v-model="searchInput" class="search-input" maxlength="50" :disabled="busy || saving || loading || initializing" @keydown.enter="query"><span class="wildcard">%</span>
      <button type="button" class="button" :disabled="busy || saving || loading || initializing" @click="query">查詢</button>
    </section>
    <section class="list-panel" aria-label="品質原因清單">
      <div class="grid-wrap"><table class="data-grid"><thead><tr>
        <th class="select-col" aria-label="選取"></th><th>ReasonNo</th><th>ReasonName</th><th>ReasonLevel</th><th>ReasonType</th><th v-if="showReasonSubTypeColumn">ReasonSubType</th><th>Description</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th>
      </tr></thead><tbody>
        <tr v-for="row in visibleRows" :key="row.reasonNo" :class="{ active: activeKey === row.reasonNo }" @click="setActive(row)">
          <td class="select-col"><input type="checkbox" :checked="selectedKeys.includes(row.reasonNo)" :disabled="busy || saving || loading || initializing || !!editorMode" :aria-label="`選取 ${row.reasonNo}`" @click.stop @change="toggleSelected(row)"></td>
          <td>{{ row.reasonNo }}</td><td>{{ row.reasonName }}</td><td>{{ row.reasonLevel }}</td><td>{{ reasonTypeLabel(row.reasonType, row.reasonTypeName) }}</td><td v-if="showReasonSubTypeColumn">{{ row.reasonSubType }}</td><td class="description-cell">{{ row.description }}</td><td>{{ row.creator }}</td><td>{{ formatDate(row.createDate) }}</td><td>{{ row.reviser }}</td><td>{{ formatDate(row.reviseDate) }}</td>
        </tr>
        <tr v-if="!visibleRows.length"><td :colspan="showReasonSubTypeColumn ? 11 : 10" class="empty-cell">{{ loading ? '載入中…' : '查無資料' }}</td></tr>
      </tbody></table></div>
      <div class="action-column"><button type="button" class="button primary" :disabled="busy || saving || loading || initializing || requiresCheck || !!editorMode" @click="openAdd">新增(A)</button><button type="button" class="button" :disabled="busy || saving || loading || initializing || requiresCheck || !!editorMode || !activeRow" @click="openEdit">修改(E)</button><button type="button" class="button" :disabled="busy || saving || loading || initializing || requiresCheck || !!editorMode || !selectedRows.length" @click="removeSelected">刪除(D)</button><button type="button" class="button" :disabled="busy || saving || loading || initializing || requiresCheck || !!editorMode || !activeRow" @click="openCopy">複製(C)</button><button type="button" class="button" :disabled="busy || saving || loading || initializing || requiresCheck || !!editorMode || !selectedRows.length" @click="approveSelected">核准(Y)</button><button type="button" class="button close-button" @click="emit('close')">關閉(X)</button></div>
    </section>
    <footer class="list-footer">資料總筆數 {{ visibleRows.length }}</footer>
    <p v-if="requiresCheck" class="message error" role="alert">先前操作結果需先確認，請勿重複送出。<button type="button" class="button" :disabled="activeWrites > 0" @click="acknowledgeCheck">已確認，解除限制</button></p>
    <p v-if="errorMessage" class="message error" role="alert">{{ errorMessage }}</p><p v-if="notice" class="message notice" role="status">{{ notice }}</p>

    <div v-if="editorMode" class="backdrop" @click.self="closeEditor"><section class="dialog" role="dialog" aria-modal="true" :aria-label="editorTitle">
      <header class="titlebar"><h2>{{ editorTitle }}</h2><button class="x" type="button" aria-label="關閉" :disabled="saving" @click="closeEditor">×</button></header>
      <form class="editor-form" @submit.prevent="save(false)">
        <fieldset class="basis-fields" :disabled="saving"><legend>品質原因基本資料</legend>
          <label class="field"><span>Reason No</span><input v-model="editor.reasonNo" maxlength="20" :readonly="editorMode === 'edit'" required @blur="editor.reasonNo = editor.reasonNo.toUpperCase()"></label>
          <label class="field"><span>Reason Name</span><input v-model="editor.reasonName" maxlength="100" :readonly="!canEdit('reasonName')" required></label>
          <label class="field"><span>Reason Type</span><select v-model.number="editor.reasonType" :disabled="saving || !canEdit('reasonType')" required @change="changeReasonType"><option v-for="option in reasonTypes" :key="option.value" :value="option.value">{{ option.label }}</option></select></label>
          <label class="field"><span>Reason Level</span><input v-model.number="editor.reasonLevel" type="number" min="0" max="9" step="1" :readonly="!canEdit('reasonLevel')" required></label>
          <label class="field subtype-field"><span>Reason SubType</span><input :value="editor.reasonSubType" readonly><button type="button" class="button lookup-button" :disabled="saving || !canEdit('reasonSubType')" aria-label="選擇 ReasonSubType" @click="openSubtypeLookup">…</button></label>
          <label class="field description-field"><span>Description</span><textarea v-model="editor.description" maxlength="255" :readonly="!canEdit('description')" rows="4"></textarea></label>
        </fieldset>
        <fieldset class="audit-fields" disabled><legend>建立／修改資訊</legend><label><span>建立人</span><input :value="editorMode === 'edit' ? sourceRow?.creator ?? '' : currentUser" readonly></label><label><span>建立日期</span><input :value="formatDate(editorMode === 'edit' ? sourceRow?.createDate ?? null : createDate)" readonly></label><label><span>修改人</span><input :value="editorMode === 'edit' ? sourceRow?.reviser ?? '' : ''" readonly></label><label><span>修改日期</span><input :value="editorMode === 'edit' ? formatDate(sourceRow?.reviseDate ?? null) : ''" readonly></label></fieldset>
        <p v-if="editorNotice" class="message notice" role="status">{{ editorNotice }}</p><p v-if="editorError" class="message error" role="alert">{{ editorError }}</p>
        <footer class="dialog-actions"><button type="submit" class="button primary" :disabled="!canSave">確定</button><button type="button" class="button" :disabled="saving" @click="closeEditor">關閉</button><button type="button" class="button" :disabled="!canSave" @click="save(true)">套用</button></footer>
      </form>
    </section></div>
    <div v-if="lookupOpen" class="backdrop lookup-backdrop" @click.self="closeLookup"><section class="dialog lookup-dialog" role="dialog" aria-modal="true" aria-label="選擇已簽核 ReasonSubType">
      <header class="titlebar"><h2>選擇 ReasonSubType</h2><button class="x" type="button" aria-label="關閉" @click="closeLookup">×</button></header>
      <label class="lookup-search">搜尋子類別<input v-model="lookupSearch" maxlength="50" placeholder="ReasonSubType / Name"></label>
      <div class="lookup-grid"><table class="data-grid"><thead><tr><th v-if="showReasonSubTypeColumn">ReasonSubType</th><th>ReasonSubTypeName</th></tr></thead><tbody><tr v-for="option in filteredSubtypes" :key="option.reasonSubType" @click="selectSubtype(option)"><td>{{ option.reasonSubType }}</td><td>{{ option.reasonSubTypeName }}</td></tr><tr v-if="!filteredSubtypes.length"><td colspan="2">{{ lookupBusy ? '載入中…' : '沒有相符的已簽核子類別' }}</td></tr></tbody></table></div>
      <p v-if="lookupError" class="message error" role="alert">{{ lookupError }}</p><footer class="dialog-actions"><button type="button" class="button" @click="closeLookup">關閉</button></footer>
    </section></div>
  </main>
</template>

<style scoped>
.reason-basis-page{--line:#c8c4bb;--text:#30302e;--muted:#77746e;--field:#fff0ad;--orange:#f7a32b;display:flex;flex-direction:column;gap:7px;height:100%;min-height:0;padding:10px;color:var(--text);background:#f7f5ef;font:14px/1.35 "Segoe UI","Microsoft JhengHei",sans-serif}
.page-heading{display:flex;align-items:center;justify-content:space-between;min-height:38px}.page-heading h1{margin:0;font-size:20px;font-weight:600}.dev-badge{padding:4px 9px;border:1px solid #d7a044;background:#fff1bd;color:#77551a;font-size:12px}
.query-panel{display:flex;flex-wrap:wrap;align-items:center;gap:9px;min-height:42px;padding:5px 9px;border:1px solid var(--line);background:#fff}.states{display:flex;flex-wrap:wrap;gap:11px}.state-option{display:inline-flex;align-items:center;gap:4px;white-space:nowrap;cursor:pointer}.state-option input{accent-color:#e18b17}.search-input{width:190px}.wildcard{margin-left:-5px}
input,textarea,select{box-sizing:border-box;min-height:29px;padding:4px 7px;border:1px solid #a9a69f;border-radius:2px;background:var(--field);color:var(--text);font:inherit}input:focus,textarea:focus,select:focus{border-color:#d18a21;outline:2px solid rgb(209 138 33 / 20%)}input[readonly],input:disabled,textarea[readonly],select:disabled{background:#ecebe7;color:#777}textarea{resize:vertical}.button{min-height:30px;padding:4px 10px;border:1px solid #bdb9b0;border-radius:3px;background:linear-gradient(#fff,#f0efec);color:#343331;font:inherit;white-space:nowrap;cursor:pointer}.button:hover:not(:disabled){border-color:#d08a23;background:#fff6df}.button:disabled{opacity:.48;cursor:not-allowed}.button.primary{border-color:#df8612;background:var(--orange);color:#fff}
.list-panel{display:grid;grid-template-columns:minmax(0,1fr) 88px;gap:8px;flex:1;min-height:0;padding:7px;border:1px solid var(--line);background:#fff}.grid-wrap{min-width:0;min-height:0;overflow:auto;border:1px solid #bcb8af}.data-grid{width:100%;border-collapse:collapse;white-space:nowrap;font-size:13px}.data-grid th{position:sticky;top:0;z-index:1;padding:6px 8px;border:1px solid #c2bfb9;background:#eeeae0;text-align:left;font-weight:600}.data-grid td{height:29px;padding:3px 8px;border:1px solid #d1cec8;background:#fff}.data-grid tbody tr{cursor:pointer}.data-grid tbody tr:hover td{background:#fff7dd}.data-grid tbody tr.active td{background:#ffedb1}.data-grid input[type=checkbox]{min-height:auto;accent-color:#dc8e1c}.data-grid .select-col{width:28px;text-align:center}.data-grid .description-cell{min-width:180px;max-width:300px;overflow:hidden;text-overflow:ellipsis}.empty-cell{text-align:center;color:var(--muted)}.action-column{display:flex;flex-direction:column;gap:8px}.action-column .button{width:100%}.close-button{margin-top:auto}.list-footer{min-height:19px;padding:0 2px;color:var(--muted);font-size:12px}
.message{margin:0;padding:7px 10px;border:1px solid}.error{border-color:#d99b86;background:#fff0e9;color:#873820}.notice{border-color:#c9bc91;background:#fff8dc;color:#67551d}.backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:rgb(25 24 22 / 28%)}.dialog{display:flex;flex-direction:column;width:min(590px,100%);max-height:calc(100vh - 40px);overflow:auto;border:1px solid #a8a49c;background:#f8f7f3;box-shadow:0 8px 28px rgb(0 0 0 / 22%)}.titlebar{display:flex;align-items:center;justify-content:space-between;padding:10px 14px;border-bottom:1px solid var(--line);background:#f0eee8}.titlebar h2{margin:0;font-size:17px;font-weight:600}.x{border:0;background:transparent;font-size:24px;line-height:1;cursor:pointer}.editor-form{display:flex;flex-direction:column;gap:10px;padding:12px}.basis-fields{display:grid;grid-template-columns:125px minmax(0,1fr) 36px;gap:8px 9px;margin:0;padding:10px;border:1px solid var(--line)}.basis-fields legend,.audit-fields legend{padding:0 5px;color:#57544e}.field{display:contents}.field>span{text-align:right;padding-top:6px}.field select,.field input,.field textarea{width:100%}.subtype-field>span{grid-column:1}.subtype-field input{grid-column:2}.subtype-field .lookup-button{grid-column:3;min-width:34px;padding:3px}.description-field textarea{min-height:74px;grid-column:2 / 4}.audit-fields{display:grid;grid-template-columns:1fr 1fr;gap:8px 12px;margin:0;padding:9px;border:1px solid var(--line)}.audit-fields label{display:grid;grid-template-columns:72px minmax(0,1fr);align-items:center;gap:6px}.audit-fields input{width:100%;background:#ecebe7}.dialog-actions{display:flex;justify-content:flex-end;gap:8px;padding-top:4px}.dialog-actions .primary{min-width:94px}.lookup-dialog{width:min(620px,100%)}.lookup-search{display:grid;grid-template-columns:120px 1fr;gap:8px;align-items:center;padding:10px 12px}.lookup-grid{max-height:360px;overflow:auto;margin:0 12px;border:1px solid var(--line)}.lookup-grid .data-grid{width:100%}.lookup-grid tbody tr:hover td{background:#ffedb1}
@media(max-width:760px){.reason-basis-page{padding:7px}.query-panel{align-items:flex-start}.states{width:100%}.list-panel{grid-template-columns:1fr}.action-column{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));grid-row:2}.close-button{margin-top:0}.basis-fields{grid-template-columns:1fr 36px}.field{display:grid;grid-column:1 / -1;grid-template-columns:120px 1fr 36px;gap:6px}.field>span{text-align:left}.field select,.field input,.field textarea{grid-column:2 / -1}.subtype-field input{grid-column:2}.subtype-field .lookup-button{grid-column:3}.description-field textarea{grid-column:2 / -1}.audit-fields{grid-template-columns:1fr}}
</style>
