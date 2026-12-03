<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type EditMode = 'add' | 'edit' | 'copy'
type ServiceRow = {
  id: string; nodeIp: string; nodeName: string; serviceName: string; serviceType: 0 | 1
  monitorType: 0 | 1; enabled: 0 | 1; status: number; lastMonitorTime: string; exceptionInfo: string
  creator: string; createDate: string; reviser: string; reviseDate: string; dataStamp: number
}
type FileRow = { id: string; parentId: string; address: string; fileType: number; fileName: string; creator: string; createDate: string; reviser: string; reviseDate: string; dataStamp: number }
type InterfaceRow = { id: string; parentId: string; address: string; method: number; headers: number; body: string; creator: string; createDate: string; reviser: string; reviseDate: string; dataStamp: number }
type ErrorRow = { id: string; parentId: string; tableName: string; resultColumn: string; description: string; timeColumn: string; functionColumn: string; descriptionColumn: string; creator: string; createDate: string; reviser: string; reviseDate: string; dataStamp: number }

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const isDevPreview = computed(() => import.meta.env.DEV && props.developmentPreview && !!props.currentUserNo?.trim())
const userNo = computed(() => props.currentUserNo?.trim() || '')
const nodes = [
  { ip: '192.0.2.10', name: '監控代理－北區 A' },
  { ip: '192.0.2.11', name: '監控代理－北區 B' },
  { ip: '198.51.100.20', name: '監控代理－中區' },
]

// All rows below are synthetic fixtures kept in page memory; leaving this page resets them.
const services = ref<ServiceRow[]>([
  { id: 'svc-1', nodeIp: nodes[0].ip, nodeName: nodes[0].name, serviceName: 'YMES Web Site', serviceType: 0, monitorType: 1, enabled: 1, status: 0, lastMonitorTime: '2026/12/03 08:55:00', exceptionInfo: '', creator: 'DEVUSER', createDate: '2026/11/25 10:10:00', reviser: 'DEVUSER', reviseDate: '2026/12/01 14:20:00', dataStamp: 2 },
  { id: 'svc-2', nodeIp: nodes[0].ip, nodeName: nodes[0].name, serviceName: 'YMES Job Service', serviceType: 1, monitorType: 0, enabled: 1, status: 2, lastMonitorTime: '2026/12/03 08:50:00', exceptionInfo: 'DEV 示意：程序回應逾時', creator: 'DEVUSER', createDate: '2026/11/25 10:15:00', reviser: 'MOCK02', reviseDate: '2026/12/02 16:40:00', dataStamp: 4 },
  { id: 'svc-3', nodeIp: nodes[1].ip, nodeName: nodes[1].name, serviceName: 'MES Batch Processor', serviceType: 1, monitorType: 0, enabled: 0, status: 4, lastMonitorTime: '', exceptionInfo: '', creator: 'MOCK03', createDate: '2026/11/27 09:30:00', reviser: '', reviseDate: '', dataStamp: 0 },
  { id: 'svc-4', nodeIp: nodes[2].ip, nodeName: nodes[2].name, serviceName: 'Factory Portal', serviceType: 0, monitorType: 1, enabled: 1, status: 3, lastMonitorTime: '2026/12/03 08:42:00', exceptionInfo: 'DEV 示意：節點未回應', creator: 'MOCK01', createDate: '2026/11/28 13:00:00', reviser: '', reviseDate: '', dataStamp: 1 },
])
const files = ref<FileRow[]>([
  { id: 'file-1', parentId: 'svc-2', address: 'C:\\MES\\YMES.JobService.exe', fileType: 0, fileName: 'YMES.JobService.exe', creator: 'DEVUSER', createDate: '2026/11/25 10:20:00', reviser: '', reviseDate: '', dataStamp: 0 },
  { id: 'file-2', parentId: 'svc-3', address: 'C:\\MES\\BatchProcessor.exe', fileType: 1, fileName: 'BatchProcessor.exe', creator: 'MOCK03', createDate: '2026/11/27 09:35:00', reviser: '', reviseDate: '', dataStamp: 0 },
])
const interfaces = ref<InterfaceRow[]>([
  { id: 'if-1', parentId: 'svc-1', address: 'https://ym-es.demo.invalid/health', method: 0, headers: 0, body: '<healthCheck>dev</healthCheck>', creator: 'DEVUSER', createDate: '2026/11/25 10:25:00', reviser: '', reviseDate: '', dataStamp: 0 },
  { id: 'if-2', parentId: 'svc-4', address: 'https://factory.demo.invalid/status', method: 1, headers: 1, body: '{"site":"south"}', creator: 'MOCK01', createDate: '2026/11/28 13:05:00', reviser: '', reviseDate: '', dataStamp: 0 },
])
const errorRules = ref<ErrorRow[]>([
  { id: 'err-1', parentId: 'svc-1', tableName: 'TBLDEV_MONITOR_RESULT', resultColumn: 'RESULT_CODE', description: 'Result code must be 0', timeColumn: 'EVENT_TIME', functionColumn: 'FUNCTION_NAME', descriptionColumn: 'RESULT_MESSAGE', creator: 'DEVUSER', createDate: '2026/11/25 10:30:00', reviser: '', reviseDate: '', dataStamp: 0 },
])

const initialServices = services.value.map(row => ({ ...row }))
const initialFiles = files.value.map(row => ({ ...row }))
const initialInterfaces = interfaces.value.map(row => ({ ...row }))
const initialErrors = errorRules.value.map(row => ({ ...row }))

const applied = ref({ ip: '', node: '', service: '', serviceType: '', enabled: '', monitorType: '' })
const search = reactive({ ...applied.value })
const activeServiceId = ref('svc-1')
const selectedServices = ref<string[]>(['svc-1'])
const selectedDetail = ref('')
const selectedDetailIds = ref<string[]>([])
const activeTab = ref<'monitor' | 'error'>('monitor')
const serviceEditorOpen = ref(false)
const detailEditorOpen = ref(false)
const errorEditorOpen = ref(false)
const editorMode = ref<EditMode>('add')
const editingId = ref('')
const editorError = ref('')
const detailError = ref('')
const errorFormError = ref('')
const dialog = ref<{ title: string; message: string; confirmLabel: string; action: () => void } | null>(null)
const serviceSnapshot = ref<ServiceRow | null>(null)
const parentSnapshot = ref<ServiceRow | null>(null)
const childSnapshot = ref<FileRow | InterfaceRow | ErrorRow | null>(null)
const editorBaseline = ref('')
const detailFile = ref(false)
const pageMessage = ref('')
let nextId = 5

const blankService = () => ({ nodeKey: nodes[0].ip + '|' + nodes[0].name, serviceName: '', serviceType: '1' as '0' | '1', monitorType: '0' as '0' | '1', enabled: true })
const serviceDraft = reactive(blankService())
const blankDetail = () => ({ address: '', fileType: '', fileName: '', method: '', headers: '', body: '' })
const detailDraft = reactive(blankDetail())
const blankError = () => ({ tableName: '', resultColumn: '', description: '', timeColumn: '', functionColumn: '', descriptionColumn: '' })
const errorDraft = reactive(blankError())
const syntheticCatalog = [
  { name: 'TBLDEV_MONITOR_RESULT', columns: ['RESULT_CODE', 'RESULT_MESSAGE', 'EVENT_TIME', 'FUNCTION_NAME'] },
  { name: 'TBLDEV_JOB_AUDIT', columns: ['JOB_STATUS', 'JOB_DESCRIPTION', 'CREATE_TIME', 'JOB_NAME'] },
]

const visibleServices = computed(() => {
  const f = applied.value
  return services.value.filter(row => (!f.ip || row.nodeIp.includes(f.ip)) && (!f.node || row.nodeName.toLocaleLowerCase().includes(f.node.toLocaleLowerCase()))
    && (!f.service || row.serviceName.toLocaleLowerCase().includes(f.service.toLocaleLowerCase()))
    && (f.serviceType === '' || String(row.serviceType) === f.serviceType)
    && (f.enabled === '' || String(row.enabled) === f.enabled)
    && (f.monitorType === '' || String(row.monitorType) === f.monitorType))
    .sort((a, b) => a.nodeIp.localeCompare(b.nodeIp) || a.nodeName.localeCompare(b.nodeName) || a.serviceName.localeCompare(b.serviceName) || a.serviceType - b.serviceType)
})
const currentFilters = () => ({ ip: search.ip.trim(), node: search.node.trim(), service: search.service.trim(), serviceType: search.serviceType, enabled: search.enabled, monitorType: search.monitorType })
const queryDirty = computed(() => JSON.stringify(currentFilters()) !== JSON.stringify(applied.value))
const activeService = computed(() => visibleServices.value.find(row => row.id === activeServiceId.value && selectedServices.value.length === 1 && selectedServices.value[0] === row.id && !queryDirty.value) ?? null)
const serviceFiles = computed(() => files.value.filter(row => row.parentId === activeServiceId.value))
const serviceInterfaces = computed(() => interfaces.value.filter(row => row.parentId === activeServiceId.value))
const serviceErrors = computed(() => errorRules.value.filter(row => row.parentId === activeServiceId.value))
const showFileDetail = computed(() => !!activeService.value && (activeService.value.monitorType === 0 || serviceFiles.value.length > 0))
const activeDetails = computed(() => showFileDetail.value ? serviceFiles.value : serviceInterfaces.value)
const serviceTypeLabel = (value: number) => value === 0 ? 'IIS 網站' : 'Windows Service'
const monitorTypeLabel = (value: number) => value === 0 ? '檔案／文件' : '介面'
const statusLabel = (value: number) => ({ 0: '運作中', 1: '已停止', 2: '異常', 3: '不存在', 4: '未回報（DEV）' } as Record<number, string>)[value] ?? '未知'
const statusTone = (value: number) => ({ 0: 'good', 1: 'muted', 2: 'bad', 3: 'warn', 4: 'muted' } as Record<number, string>)[value] ?? 'muted'
const serviceEditorTitle = computed(() => ({ add: '新增監控程序', edit: '修改監控程序', copy: '複製監控程序' }[editorMode.value]))
const catalogColumns = computed(() => syntheticCatalog.find(item => item.name === errorDraft.tableName)?.columns ?? [])

function clearSelection() { activeServiceId.value = ''; selectedServices.value = []; selectedDetail.value = ''; selectedDetailIds.value = [] }
watch(search, () => clearSelection(), { deep: true, flush: 'sync' })
watch(() => [props.currentUserNo, isDevPreview.value], () => {
  services.value = initialServices.map(row => ({ ...row })); files.value = initialFiles.map(row => ({ ...row }))
  interfaces.value = initialInterfaces.map(row => ({ ...row })); errorRules.value = initialErrors.map(row => ({ ...row }))
  Object.assign(search, { ip: '', node: '', service: '', serviceType: '', enabled: '', monitorType: '' })
  applied.value = currentFilters(); clearSelection()
  if (isDevPreview.value) { activeServiceId.value = 'svc-1'; selectedServices.value = ['svc-1'] }
  serviceEditorOpen.value = false; detailEditorOpen.value = false; errorEditorOpen.value = false; dialog.value = null
  serviceSnapshot.value = null; parentSnapshot.value = null; childSnapshot.value = null
  Object.assign(serviceDraft, blankService()); Object.assign(detailDraft, blankDetail()); Object.assign(errorDraft, blankError())
  activeTab.value = 'monitor'; editingId.value = ''; editorError.value = ''; detailError.value = ''; errorFormError.value = ''; pageMessage.value = ''; nextId = 5
}, { flush: 'sync' })
function applySearch() { applied.value = currentFilters(); clearSelection() }
function clearSearch() { Object.assign(search, { ip: '', node: '', service: '', serviceType: '', enabled: '', monitorType: '' }); applied.value = currentFilters(); clearSelection() }
function activateService(id: string) {
  if (queryDirty.value || !visibleServices.value.some(row => row.id === id)) return
  activeServiceId.value = id; selectedServices.value = [id]; selectedDetail.value = ''; selectedDetailIds.value = []; activeTab.value = 'monitor'
}
function toggleId(list: string[], id: string) { return list.includes(id) ? list.filter(value => value !== id) : [...list, id] }
function toggleService(row: ServiceRow) {
  if (queryDirty.value || !visibleServices.value.some(item => item.id === row.id)) return
  selectedServices.value = toggleId(selectedServices.value, row.id)
  activeServiceId.value = selectedServices.value.length === 1 ? selectedServices.value[0] : ''
  selectedDetail.value = ''; selectedDetailIds.value = []; activeTab.value = 'monitor'
}
function activateDetail(id: string) {
  const rows = activeTab.value === 'monitor' ? activeDetails.value : serviceErrors.value
  if (!activeService.value || !rows.some(row => row.id === id)) return
  selectedDetail.value = id; selectedDetailIds.value = [id]
}
function toggleDetail(id: string) {
  const rows = activeTab.value === 'monitor' ? activeDetails.value : serviceErrors.value
  if (!activeService.value || !rows.some(row => row.id === id)) return
  selectedDetailIds.value = toggleId(selectedDetailIds.value, id)
  selectedDetail.value = selectedDetailIds.value.length === 1 ? selectedDetailIds.value[0] : ''
}
function closeEditor(kind: 'service' | 'detail' | 'error') {
  const draft = kind === 'service' ? serviceDraft : kind === 'detail' ? detailDraft : errorDraft
  if (JSON.stringify(draft) !== editorBaseline.value && !window.confirm('表單尚有未保存的內容，是否放棄？')) return
  if (kind === 'service') serviceEditorOpen.value = false
  else if (kind === 'detail') detailEditorOpen.value = false
  else errorEditorOpen.value = false
  serviceSnapshot.value = null; parentSnapshot.value = null; childSnapshot.value = null
}

function currentAudit() { return new Date().toLocaleString('zh-TW', { hour12: false }) }
function openServiceEditor(mode: EditMode, row: ServiceRow | null = activeService.value) {
  if (!isDevPreview.value || (mode !== 'add' && !activeService.value)) return
  editorMode.value = mode; editingId.value = mode === 'edit' ? row?.id ?? '' : ''; editorError.value = ''
  serviceSnapshot.value = row && mode !== 'add' ? { ...row } : null
  const base = row && mode !== 'add' ? row : null
  Object.assign(serviceDraft, base ? { nodeKey: `${base.nodeIp}|${base.nodeName}`, serviceName: mode === 'copy' ? `${base.serviceName}-COPY` : base.serviceName, serviceType: String(base.serviceType), monitorType: String(base.monitorType), enabled: base.enabled === 1 } : blankService())
  editorBaseline.value = JSON.stringify(serviceDraft)
  serviceEditorOpen.value = true
}
function validateService() {
  if (!serviceDraft.nodeKey) return '請選擇監控節點。'
  if (!serviceDraft.serviceName.trim()) return '請輸入監控程序名稱。'
  const [ip, name] = serviceDraft.nodeKey.split('|')
  const collision = services.value.some(row => row.id !== editingId.value && row.nodeIp === ip && row.nodeName === name && row.serviceName === serviceDraft.serviceName.trim() && row.serviceType === Number(serviceDraft.serviceType))
  if (collision) return '相同節點、程序名稱及程序類型的設定已存在。'
  if (Number(serviceDraft.serviceType) === 0 && Number(serviceDraft.monitorType) !== 1) return 'IIS 網站需搭配「介面」監控；這是 Agent 支援的設定組合。'
  if (Number(serviceDraft.serviceType) === 1 && Number(serviceDraft.monitorType) !== 0) return 'Windows Service 需搭配「檔案／文件」監控；這是 Agent 支援的設定組合。'
  if (editorMode.value === 'edit') {
    const old = services.value.find(row => row.id === editingId.value)
    const hasCurrentDetails = old?.monitorType === 0 ? files.value.some(row => row.parentId === editingId.value) : interfaces.value.some(row => row.parentId === editingId.value)
    if (old && old.monitorType !== Number(serviceDraft.monitorType) && hasCurrentDetails) return '目前監控類型已有明細，請先移除舊類型明細再變更。'
  }
  return ''
}
function saveService(closeAfterSave: boolean) {
  if (!isDevPreview.value || !serviceEditorOpen.value) return
  if (editorMode.value !== 'add' && (!serviceSnapshot.value || JSON.stringify(activeService.value) !== JSON.stringify(serviceSnapshot.value))) { editorError.value = '來源已變更，請重新開啟。'; return }
  editorError.value = validateService(); if (editorError.value) return
  const [nodeIp, nodeName] = serviceDraft.nodeKey.split('|'); const now = currentAudit()
  if (editorMode.value === 'edit') {
    const row = services.value.find(item => item.id === editingId.value); if (!row) { editorError.value = '找不到要修改的設定。'; return }
    Object.assign(row, { monitorType: Number(serviceDraft.monitorType) as 0 | 1, enabled: serviceDraft.enabled ? 1 : 0, reviser: userNo.value, reviseDate: now, dataStamp: row.dataStamp + 1 })
    activeServiceId.value = row.id; selectedServices.value = [row.id]; serviceSnapshot.value = { ...row }
  } else {
    const row: ServiceRow = { id: `svc-${nextId++}`, nodeIp, nodeName, serviceName: serviceDraft.serviceName.trim(), serviceType: Number(serviceDraft.serviceType) as 0 | 1, monitorType: Number(serviceDraft.monitorType) as 0 | 1, enabled: serviceDraft.enabled ? 1 : 0, status: 4, lastMonitorTime: '', exceptionInfo: '', creator: userNo.value, createDate: now, reviser: '', reviseDate: '', dataStamp: 0 }
    services.value.push(row); Object.assign(search, { ip: '', node: '', service: '', serviceType: '', enabled: '', monitorType: '' }); applied.value = currentFilters(); activeServiceId.value = row.id; selectedServices.value = [row.id]; selectedDetail.value = ''; selectedDetailIds.value = []; editorMode.value = 'edit'; editingId.value = row.id; serviceSnapshot.value = { ...row }
  }
  editorBaseline.value = JSON.stringify(serviceDraft)
  if (closeAfterSave) { serviceEditorOpen.value = false; serviceSnapshot.value = null }
}
function requestDeleteServices() {
  const rows = visibleServices.value.filter(row => selectedServices.value.includes(row.id)).map(row => ({ ...row }))
  if (!isDevPreview.value || queryDirty.value || !rows.length || rows.length !== selectedServices.value.length) return
  const ids = rows.map(row => row.id)
  const children = { files: files.value.filter(row => ids.includes(row.parentId)).map(row => ({ ...row })), interfaces: interfaces.value.filter(row => ids.includes(row.parentId)).map(row => ({ ...row })), errors: errorRules.value.filter(row => ids.includes(row.parentId)).map(row => ({ ...row })) }
  dialog.value = { title: '刪除監控程序', message: `將刪除 ${rows.map(row => row.nodeIp + ' / ' + row.nodeName + ' / ' + row.serviceName).join('、')}；連帶刪除檔案 ${children.files.length}、介面 ${children.interfaces.length}、異常 ${children.errors.length} 筆。`, confirmLabel: '刪除', action: () => {
    const current = visibleServices.value.filter(row => selectedServices.value.includes(row.id))
    const now = { files: files.value.filter(row => ids.includes(row.parentId)), interfaces: interfaces.value.filter(row => ids.includes(row.parentId)), errors: errorRules.value.filter(row => ids.includes(row.parentId)) }
    if (!isDevPreview.value || queryDirty.value || JSON.stringify(rows) !== JSON.stringify(current) || JSON.stringify(children) !== JSON.stringify(now)) { pageMessage.value = '目標已變更，請重新選取。'; return }
    services.value = services.value.filter(row => !ids.includes(row.id)); files.value = files.value.filter(row => !ids.includes(row.parentId)); interfaces.value = interfaces.value.filter(row => !ids.includes(row.parentId)); errorRules.value = errorRules.value.filter(row => !ids.includes(row.parentId)); clearSelection()
  } }
}

function detailDisplay(row: FileRow | InterfaceRow) { return 'address' in row ? row.address : '' }
function openDetailEditor(mode: EditMode, row?: FileRow | InterfaceRow) {
  if (!isDevPreview.value || !activeService.value || (mode === 'edit' && (!row || selectedDetail.value !== row.id))) return
  editorMode.value = mode; editingId.value = mode === 'edit' ? row?.id ?? '' : ''; detailError.value = ''
  parentSnapshot.value = { ...activeService.value }; childSnapshot.value = row ? { ...row } : null; detailFile.value = showFileDetail.value
  const base = row && mode !== 'add' ? row : null
  Object.assign(detailDraft, base && 'fileType' in base ? { address: mode === 'copy' ? `${base.address}.copy` : base.address, fileType: String(base.fileType), fileName: base.fileName, method: '', headers: '', body: '' } : base ? { address: mode === 'copy' ? `${base.address}/copy` : base.address, fileType: '', fileName: '', method: String(base.method), headers: String(base.headers), body: base.body } : blankDetail())
  editorBaseline.value = JSON.stringify(detailDraft)
  detailEditorOpen.value = true
}
function saveDetail(closeAfterSave: boolean) {
  const row = activeService.value; if (!isDevPreview.value || !detailEditorOpen.value || !row || JSON.stringify(row) !== JSON.stringify(parentSnapshot.value) || showFileDetail.value !== detailFile.value) { detailError.value = '來源已變更，請重新開啟。'; return }
  if (editorMode.value === 'edit' && (!childSnapshot.value || JSON.stringify(activeDetails.value.find(item => item.id === editingId.value)) !== JSON.stringify(childSnapshot.value))) { detailError.value = '明細已變更，請重新開啟。'; return }
  if (!detailDraft.address.trim()) detailError.value = showFileDetail.value ? '請輸入檔案路徑。' : '請輸入介面網址。'
  else if (showFileDetail.value && (!detailDraft.fileType || !detailDraft.fileName.trim())) detailError.value = '檔案類型與檔案名稱為必填。'
  else if (!showFileDetail.value && (!detailDraft.method || !detailDraft.headers || !detailDraft.body.trim())) detailError.value = 'Request Method、Headers 與 Body 均為必填。'
  else detailError.value = ''
  if (detailError.value) return
  if (activeDetails.value.some(item => item.id !== editingId.value && item.address === detailDraft.address.trim())) { detailError.value = '相同來源已有此地址。'; return }
  const now = currentAudit()
  if (editorMode.value === 'edit') {
    if (showFileDetail.value) { const existing = files.value.find(item => item.id === editingId.value); if (!existing) return; Object.assign(existing, { fileType: Number(detailDraft.fileType), fileName: detailDraft.fileName.trim(), reviser: userNo.value, reviseDate: now, dataStamp: existing.dataStamp + 1 }) }
    else { const existing = interfaces.value.find(item => item.id === editingId.value); if (!existing) return; Object.assign(existing, { method: Number(detailDraft.method), headers: Number(detailDraft.headers), body: detailDraft.body.trim(), reviser: userNo.value, reviseDate: now, dataStamp: existing.dataStamp + 1 }) }
  } else if (showFileDetail.value) {
    const created: FileRow = { id: `file-${nextId++}`, parentId: row.id, address: detailDraft.address.trim(), fileType: Number(detailDraft.fileType), fileName: detailDraft.fileName.trim(), creator: userNo.value, createDate: now, reviser: '', reviseDate: '', dataStamp: 0 }; files.value.push(created); selectedDetail.value = created.id; selectedDetailIds.value = [created.id]; editorMode.value = 'edit'; editingId.value = created.id
  } else {
    const created: InterfaceRow = { id: `if-${nextId++}`, parentId: row.id, address: detailDraft.address.trim(), method: Number(detailDraft.method), headers: Number(detailDraft.headers), body: detailDraft.body.trim(), creator: userNo.value, createDate: now, reviser: '', reviseDate: '', dataStamp: 0 }; interfaces.value.push(created); selectedDetail.value = created.id; selectedDetailIds.value = [created.id]; editorMode.value = 'edit'; editingId.value = created.id
  }
  childSnapshot.value = { ...activeDetails.value.find(item => item.id === editingId.value)! }
  editorBaseline.value = JSON.stringify(detailDraft)
  if (closeAfterSave) { detailEditorOpen.value = false; parentSnapshot.value = null; childSnapshot.value = null }
}
function requestDeleteDetail() {
  if (!isDevPreview.value || !activeService.value || !selectedDetailIds.value.length) return
  const parent = { ...activeService.value }; const file = showFileDetail.value
  const rows = activeDetails.value.filter(row => selectedDetailIds.value.includes(row.id)).map(row => ({ ...row }))
  if (rows.length !== selectedDetailIds.value.length) return
  dialog.value = { title: '刪除監控明細', message: `來源 ${parent.serviceName}；目標：${rows.map(row => row.address).join('、')}。`, confirmLabel: '刪除', action: () => {
    const current = activeDetails.value.filter(row => selectedDetailIds.value.includes(row.id))
    if (!isDevPreview.value || JSON.stringify(parent) !== JSON.stringify(activeService.value) || file !== showFileDetail.value || JSON.stringify(rows) !== JSON.stringify(current)) { pageMessage.value = '目標已變更，請重新選取。'; return }
    const ids = rows.map(row => row.id); if (file) files.value = files.value.filter(row => !ids.includes(row.id)); else interfaces.value = interfaces.value.filter(row => !ids.includes(row.id))
    selectedDetail.value = ''; selectedDetailIds.value = []
  } }
}

function openErrorEditor(mode: EditMode, row?: ErrorRow) { if (!isDevPreview.value || !activeService.value || (mode === 'edit' && (!row || selectedDetail.value !== row.id))) return; editorMode.value = mode; editingId.value = mode === 'edit' ? row?.id ?? '' : ''; errorFormError.value = ''; parentSnapshot.value = { ...activeService.value }; childSnapshot.value = row ? { ...row } : null; Object.assign(errorDraft, row && mode !== 'add' ? { tableName: mode === 'copy' ? '' : row.tableName, resultColumn: row.resultColumn, description: row.description, timeColumn: row.timeColumn, functionColumn: row.functionColumn, descriptionColumn: row.descriptionColumn } : blankError()); editorBaseline.value = JSON.stringify(errorDraft); errorEditorOpen.value = true }
function resetErrorColumns() { Object.assign(errorDraft, { resultColumn: '', timeColumn: '', functionColumn: '', descriptionColumn: '' }) }
function saveError(closeAfterSave: boolean) {
  if (!isDevPreview.value || !errorEditorOpen.value || JSON.stringify(activeService.value) !== JSON.stringify(parentSnapshot.value) || !activeService.value) { errorFormError.value = '來源已變更，請重新開啟。'; return }
  if (editorMode.value === 'edit' && (!childSnapshot.value || JSON.stringify(serviceErrors.value.find(item => item.id === editingId.value)) !== JSON.stringify(childSnapshot.value))) { errorFormError.value = '明細已變更，請重新開啟。'; return }
  const required = [['資料表', errorDraft.tableName], ['結果欄位', errorDraft.resultColumn], ['異常條件', errorDraft.description], ['時間欄位', errorDraft.timeColumn]] as const
  errorFormError.value = required.find(([, value]) => !value.trim())?.[0] ? `請填寫${required.find(([, value]) => !value.trim())?.[0]}。` : ''
  if (!errorFormError.value && !catalogColumns.value.includes(errorDraft.resultColumn)) errorFormError.value = '結果欄位必須選自合成欄位目錄。'
  if (!errorFormError.value && !catalogColumns.value.includes(errorDraft.timeColumn)) errorFormError.value = '時間欄位必須選自合成欄位目錄。'
  if (!errorFormError.value && errorDraft.functionColumn && !catalogColumns.value.includes(errorDraft.functionColumn)) errorFormError.value = '功能欄位必須選自合成欄位目錄。'
  if (!errorFormError.value && errorDraft.descriptionColumn && !catalogColumns.value.includes(errorDraft.descriptionColumn)) errorFormError.value = '描述欄位必須選自合成欄位目錄。'
  if (!errorFormError.value && [errorDraft.functionColumn, errorDraft.descriptionColumn].filter(Boolean).includes(errorDraft.resultColumn)) errorFormError.value = '結果欄位不能與功能欄位或描述欄位相同。'
  if (!errorFormError.value && serviceErrors.value.some(row => row.id !== editingId.value && row.tableName === errorDraft.tableName)) errorFormError.value = '相同來源已有此資料表規則。'
  if (errorFormError.value) return
  const now = currentAudit(); const parentId = activeService.value?.id ?? ''; if (!parentId) return
  const values = { tableName: errorDraft.tableName, resultColumn: errorDraft.resultColumn, description: errorDraft.description.trim(), timeColumn: errorDraft.timeColumn, functionColumn: errorDraft.functionColumn, descriptionColumn: errorDraft.descriptionColumn }
  if (editorMode.value === 'edit') { const existing = errorRules.value.find(item => item.id === editingId.value); if (!existing) return; Object.assign(existing, values, { reviser: userNo.value, reviseDate: now, dataStamp: existing.dataStamp + 1 }) }
  else { const created: ErrorRow = { id: `err-${nextId++}`, parentId, ...values, creator: userNo.value, createDate: now, reviser: '', reviseDate: '', dataStamp: 0 }; errorRules.value.push(created); selectedDetail.value = created.id; selectedDetailIds.value = [created.id]; editorMode.value = 'edit'; editingId.value = created.id }
  childSnapshot.value = { ...serviceErrors.value.find(item => item.id === editingId.value)! }; editorBaseline.value = JSON.stringify(errorDraft)
  if (closeAfterSave) { errorEditorOpen.value = false; parentSnapshot.value = null; childSnapshot.value = null }
}
function requestDeleteError() {
  if (!isDevPreview.value || !activeService.value || !selectedDetailIds.value.length) return
  const parent = { ...activeService.value }; const rows = serviceErrors.value.filter(row => selectedDetailIds.value.includes(row.id)).map(row => ({ ...row }))
  if (rows.length !== selectedDetailIds.value.length) return
  dialog.value = { title: '刪除異常明細', message: `來源 ${parent.serviceName}；目標：${rows.map(row => row.tableName).join('、')}。`, confirmLabel: '刪除', action: () => {
    const current = serviceErrors.value.filter(row => selectedDetailIds.value.includes(row.id))
    if (!isDevPreview.value || JSON.stringify(parent) !== JSON.stringify(activeService.value) || JSON.stringify(rows) !== JSON.stringify(current)) { pageMessage.value = '目標已變更，請重新選取。'; return }
    const ids = rows.map(row => row.id); errorRules.value = errorRules.value.filter(row => !ids.includes(row.id)); selectedDetail.value = ''; selectedDetailIds.value = []
  } }
}

function confirmDialog() { const action = dialog.value?.action; dialog.value = null; action?.() }
</script>

<template>
  <section class="monitor-page" :data-dev-preview="isDevPreview">
    <template v-if="isDevPreview">
    <div :inert="serviceEditorOpen || detailEditorOpen || errorEditorOpen || !!dialog" style="display: contents">
    <header class="page-heading">
      <div><div class="eyebrow">SYS · SS602</div><h1>監控程序設定</h1><p>維護節點上的 IIS／Windows Service 監控及檔案、介面和異常判斷規則。</p></div>
      <div class="heading-actions"><span class="dev-badge">DEV 合成資料</span><button class="btn ghost" @click="emit('close')">返回</button></div>
    </header>
    <div class="notice"><strong>預覽模式</strong><span>資料只存在本頁記憶體。此頁不連節點、不呼叫 HTTP、不讀檔案，也不執行異常規則所指的 SQL。</span></div>

    <p v-if="pageMessage" role="status">{{ pageMessage }}</p>
    <section class="panel search-panel">
      <div class="panel-title"><div><span class="section-kicker">FILTER</span><h2>查詢條件</h2></div><span class="result-count">{{ visibleServices.length }} 筆</span></div>
      <div class="search-grid">
        <label>節點 IP<input v-model="search.ip" placeholder="輸入 IP" @keyup.enter="applySearch"></label>
        <label>節點名稱<input v-model="search.node" placeholder="輸入名稱" @keyup.enter="applySearch"></label>
        <label>監控程序名稱<input v-model="search.service" placeholder="輸入程序名稱" @keyup.enter="applySearch"></label>
        <label>程序類型<select v-model="search.serviceType"><option value="">全部</option><option value="0">IIS 網站</option><option value="1">Windows Service</option></select></label>
        <label>啟用狀態<select v-model="search.enabled"><option value="">全部</option><option value="1">啟用</option><option value="0">停用</option></select></label>
        <label>監控方式<select v-model="search.monitorType"><option value="">全部</option><option value="0">檔案／文件</option><option value="1">介面</option></select></label>
      </div>
      <div class="search-actions"><button class="btn primary" @click="applySearch">查詢</button><button class="btn ghost" @click="clearSearch">清除</button></div>
    </section>

    <section class="panel master-panel">
      <div class="panel-title"><div><span class="section-kicker">MONITOR SERVICE</span><h2>監控程序主檔</h2></div><div class="toolbar"><button class="btn primary" @click="openServiceEditor('add', null)">＋ 新增</button><button class="btn" :disabled="!activeService" @click="openServiceEditor('edit')">修改</button><button class="btn" :disabled="!activeService" @click="openServiceEditor('copy')">複製</button><button class="btn danger-outline" :disabled="!activeService && !selectedServices.length" @click="requestDeleteServices">刪除</button></div></div>
      <div class="table-wrap"><table class="data-table master-table"><thead><tr><th class="check-col">選</th><th>節點 IP</th><th>節點名稱</th><th>程序名稱</th><th>程序類型</th><th>監控方式</th><th>啟用</th><th>Agent 狀態</th><th>最後監控時間</th><th>異常資訊</th><th>維護者／版次</th></tr></thead>
        <tbody><tr v-for="row in visibleServices" :key="row.id" :class="{ selected: row.id === activeServiceId }" @click="activateService(row.id)"><td><input type="checkbox" :checked="selectedServices.includes(row.id)" :disabled="queryDirty" @click.stop @change="toggleService(row)"></td><td class="mono">{{ row.nodeIp }}</td><td>{{ row.nodeName }}</td><td class="strong">{{ row.serviceName }}</td><td>{{ serviceTypeLabel(row.serviceType) }}</td><td>{{ monitorTypeLabel(row.monitorType) }}</td><td><span :class="['pill', row.enabled ? 'good' : 'muted']">{{ row.enabled ? '啟用' : '停用' }}</span></td><td><span :class="['pill', statusTone(row.status)]">{{ statusLabel(row.status) }}</span></td><td class="mono">{{ row.lastMonitorTime || '—' }}</td><td class="exception-cell">{{ row.exceptionInfo || '—' }}</td><td>{{ row.reviser || row.creator }}<small>DataStamp {{ row.dataStamp }}</small></td></tr>
          <tr v-if="!visibleServices.length"><td colspan="11" class="empty-state">沒有符合條件的監控程序。</td></tr></tbody></table></div>
      <div v-if="activeService" class="readonly-note">Agent 回報欄位唯讀：狀態、最後監控時間與異常資訊由監控 Agent 維護。</div>
    </section>

    <section class="panel detail-panel">
      <div class="panel-title detail-heading"><div><span class="section-kicker">CONFIGURATION DETAILS</span><h2>明細設定 <span v-if="activeService" class="subtle">· {{ activeService.serviceName }}</span></h2></div><div class="tabs"><button :class="{ active: activeTab === 'monitor' }" @click="activeTab = 'monitor'; selectedDetail = ''; selectedDetailIds = []">監控明細 <span>{{ activeDetails.length }}</span></button><button :class="{ active: activeTab === 'error' }" @click="activeTab = 'error'; selectedDetail = ''; selectedDetailIds = []">異常明細 <span>{{ serviceErrors.length }}</span></button></div></div>
      <template v-if="activeService">
        <div v-if="activeTab === 'monitor'" class="detail-content">
          <div class="sub-toolbar"><div><span class="subheading">{{ showFileDetail ? '檔案／文件檢查' : '介面檢查' }}</span><span class="subhint">{{ showFileDetail ? 'Agent 使用路徑、類型與檔名檢查目標' : 'Agent 依方法、標頭及本文呼叫目標介面' }}</span></div><div class="toolbar"><button class="btn primary" @click="editorMode = 'add'; openDetailEditor('add')">＋ 新增明細</button><button class="btn" :disabled="!selectedDetail" @click="openDetailEditor('edit', activeDetails.find((item) => item.id === selectedDetail) as FileRow | InterfaceRow | undefined)">修改</button><button class="btn danger-outline" :disabled="!selectedDetailIds.length" @click="requestDeleteDetail">刪除</button></div></div>
          <div class="table-wrap"><table class="data-table"><thead><tr><th class="check-col">選</th><template v-if="showFileDetail"><th>檔案路徑</th><th>檔案類型</th><th>檔案名稱</th></template><template v-else><th>介面網址</th><th>Request Method</th><th>Request Headers</th><th>Request Body</th></template><th>維護者</th><th>版次</th></tr></thead><tbody>
            <tr v-for="row in activeDetails" :key="row.id" :class="{ selected: selectedDetail === row.id }" @click="activateDetail(row.id)"><td><input type="checkbox" :checked="selectedDetailIds.includes(row.id)" @click.stop @change="toggleDetail(row.id)"></td><template v-if="showFileDetail"><td class="mono">{{ detailDisplay(row) }}</td><td>{{ (row as FileRow).fileType === 0 ? '資料夾' : '檔案' }}</td><td>{{ (row as FileRow).fileName }}</td></template><template v-else><td class="mono">{{ detailDisplay(row) }}</td><td>{{ (row as InterfaceRow).method === 0 ? 'POST' : '其他（Agent 未實作）' }}</td><td>{{ (row as InterfaceRow).headers === 0 ? 'SOAP' : 'JSON' }}</td><td class="body-cell">{{ (row as InterfaceRow).body }}</td></template><td>{{ row.reviser || row.creator }}</td><td>{{ row.dataStamp }}</td></tr>
            <tr v-if="!activeDetails.length"><td :colspan="showFileDetail ? 6 : 7" class="empty-state">尚無監控明細，請新增檔案或介面設定。</td></tr></tbody></table></div>
        </div>
        <div v-else class="detail-content">
          <div class="sub-toolbar"><div><span class="subheading">異常判斷欄位</span><span class="subhint">設定 Agent 在基本監控通過後讀取的結果欄位</span></div><div class="toolbar"><button class="btn primary" @click="openErrorEditor('add')">＋ 新增異常規則</button><button class="btn" :disabled="!selectedDetail" @click="openErrorEditor('edit', serviceErrors.find(item => item.id === selectedDetail))">修改</button><button class="btn danger-outline" :disabled="!selectedDetailIds.length" @click="requestDeleteError()">刪除</button></div></div>
          <div class="table-wrap"><table class="data-table"><thead><tr><th class="check-col">選</th><th>資料表</th><th>結果欄位</th><th>異常條件</th><th>時間欄位</th><th>功能欄位</th><th>描述欄位</th><th>版次</th></tr></thead><tbody>
            <tr v-for="row in serviceErrors" :key="row.id" :class="{ selected: selectedDetail === row.id }" @click="activateDetail(row.id)"><td><input type="checkbox" :checked="selectedDetailIds.includes(row.id)" @click.stop @change="toggleDetail(row.id)"></td><td class="mono">{{ row.tableName }}</td><td>{{ row.resultColumn }}</td><td>{{ row.description }}</td><td>{{ row.timeColumn }}</td><td>{{ row.functionColumn || '—' }}</td><td>{{ row.descriptionColumn || '—' }}</td><td>{{ row.dataStamp }}</td></tr>
            <tr v-if="!serviceErrors.length"><td colspan="8" class="empty-state">尚無異常判斷規則。</td></tr></tbody></table></div>
          <div class="security-note"><strong>家用端 API handoff</strong><span>Agent 會依這些欄位組合查詢語句。正式 API 必須以伺服器端允許清單驗證資料表／欄位識別字，使用參數化條件；不可把瀏覽器提交值直接串入 SQL。</span></div>
        </div>
      </template>
      <div v-else class="empty-state detail-empty">先選取一筆監控程序，才能檢視或編輯明細。</div>
    </section>

    <footer class="page-footer"><span>SS602 · MONITOR SERVICE BASIS</span><span>ServiceStatus 為 Agent 回報；本頁只示範設定資料</span></footer>

    </div>
    <div v-if="serviceEditorOpen" class="modal-backdrop" @click.self="closeEditor('service')"><section class="modal-card"><header><div><span class="section-kicker">SERVICE BASIS</span><h2>{{ serviceEditorTitle }}</h2></div><button class="icon-button" @click="closeEditor('service')">×</button></header><div class="form-grid">
      <label>監控節點<select v-model="serviceDraft.nodeKey" :disabled="editorMode === 'edit'"><option v-for="node in nodes" :key="node.ip" :value="`${node.ip}|${node.name}`">{{ node.ip }} · {{ node.name }}</option></select></label>
      <label>程序名稱<input v-model="serviceDraft.serviceName" :disabled="editorMode === 'edit'" placeholder="輸入程序名稱"></label>
      <label>程序類型<select v-model="serviceDraft.serviceType" :disabled="editorMode === 'edit'"><option value="0">IIS 網站</option><option value="1">Windows Service</option></select></label>
      <label>監控類型<select v-model="serviceDraft.monitorType"><option value="0">檔案／文件</option><option value="1">介面</option></select></label>
      <label class="switch-field"><input v-model="serviceDraft.enabled" type="checkbox"><span><strong>啟用監控</strong><small>停用時 Agent 不執行此程序的檢查</small></span></label>
    </div><p v-if="editorError" class="form-error">{{ editorError }}</p><p class="form-hint">Agent 支援的組合：IIS 網站＋介面；Windows Service＋檔案／文件。修改時節點與程序識別欄位不可變更。</p><footer><button class="btn ghost" @click="closeEditor('service')">取消</button><button class="btn" @click="saveService(false)">套用</button><button class="btn primary" @click="saveService(true)">確認</button></footer></section></div>

    <div v-if="detailEditorOpen" class="modal-backdrop" @click.self="closeEditor('detail')"><section class="modal-card"><header><div><span class="section-kicker">{{ showFileDetail ? 'FILE DETAIL' : 'INTERFACE DETAIL' }}</span><h2>{{ editorMode === 'edit' ? '修改監控明細' : '新增監控明細' }}</h2></div><button class="icon-button" @click="closeEditor('detail')">×</button></header>
      <div class="form-grid"><label class="wide">{{ showFileDetail ? '檔案路徑' : '介面網址' }}<input v-model="detailDraft.address" :disabled="editorMode === 'edit'" :placeholder="showFileDetail ? '例如 C:\\MES\\Service.exe' : 'https://service.demo.invalid/health'"></label>
        <template v-if="showFileDetail"><label>檔案類型<select v-model="detailDraft.fileType"><option value="">請選擇</option><option value="0">資料夾</option><option value="1">檔案</option></select></label><label>檔案名稱<input v-model="detailDraft.fileName"></label></template>
        <template v-else><label>Request Method<select v-model="detailDraft.method"><option value="">請選擇</option><option value="0">POST</option></select></label><label>Request Headers<select v-model="detailDraft.headers"><option value="">請選擇</option><option value="0">SOAP</option><option value="1">JSON</option></select></label><label class="wide">Request Body<textarea v-model="detailDraft.body" rows="4"></textarea></label></template>
      </div><p v-if="detailError" class="form-error">{{ detailError }}</p><p class="form-hint">修改時路徑／網址為識別欄位，依 WinForms 規則鎖定。</p><footer><button class="btn ghost" @click="closeEditor('detail')">取消</button><button class="btn" @click="saveDetail(false)">套用</button><button class="btn primary" @click="saveDetail(true)">確認</button></footer></section></div>

    <div v-if="errorEditorOpen" class="modal-backdrop" @click.self="closeEditor('error')"><section class="modal-card"><header><div><span class="section-kicker">ERROR RULE</span><h2>{{ editorMode === 'edit' ? '修改異常規則' : '新增異常規則' }}</h2></div><button class="icon-button" @click="closeEditor('error')">×</button></header><div class="synthetic-catalog"><strong>合成欄位目錄</strong><span>資料表／欄位僅供 DEV 選取，不會讀取 Oracle 或執行查詢。</span><select v-model="errorDraft.tableName" :disabled="editorMode === 'edit'" @change="resetErrorColumns"><option value="">選擇合成資料表</option><option v-for="item in syntheticCatalog" :key="item.name" :value="item.name">{{ item.name }}</option></select></div>
      <div class="form-grid"><label>結果欄位<select v-model="errorDraft.resultColumn"><option value="">選擇欄位</option><option v-for="column in catalogColumns" :key="column" :value="column">{{ column }}</option></select></label><label>時間欄位<select v-model="errorDraft.timeColumn"><option value="">選擇欄位</option><option v-for="column in catalogColumns" :key="column" :value="column">{{ column }}</option></select></label><label class="wide">異常條件<input v-model="errorDraft.description" placeholder="例如 Result code must be 0"></label><label>功能欄位（選填）<select v-model="errorDraft.functionColumn"><option value="">不指定</option><option v-for="column in catalogColumns" :key="column" :value="column">{{ column }}</option></select></label><label>描述欄位（選填）<select v-model="errorDraft.descriptionColumn"><option value="">不指定</option><option v-for="column in catalogColumns" :key="column" :value="column">{{ column }}</option></select></label></div><p v-if="errorFormError" class="form-error">{{ errorFormError }}</p><p class="form-hint">資料表識別欄位於修改時鎖定。正式系統須由伺服器端限制可查詢的資料表與欄位。</p><footer><button class="btn ghost" @click="closeEditor('error')">取消</button><button class="btn" @click="saveError(false)">套用</button><button class="btn primary" @click="saveError(true)">確認</button></footer></section></div>
    <div v-if="dialog" class="modal-backdrop confirm-backdrop"><section class="confirm-card"><span class="section-kicker">CONFIRM ACTION</span><h2>{{ dialog.title }}</h2><p>{{ dialog.message }}</p><footer><button class="btn ghost" @click="dialog = null">取消</button><button class="btn danger" @click="confirmDialog">{{ dialog.confirmLabel }}</button></footer></section></div>
    </template>
    <div v-else class="notice"><span>正式 API 尚未接入；DEV 預覽需要登入身分。</span><button class="btn ghost" @click="emit('close')">返回</button></div>
  </section>
</template>

<style scoped>
.monitor-page{height:100%;min-height:0;overflow:auto;padding:20px 24px 18px;background:#f3f6fa;color:#172538;font-family:Inter,"Segoe UI",sans-serif;display:flex;flex-direction:column;gap:14px}.page-heading{display:flex;align-items:center;justify-content:space-between;gap:18px}.eyebrow,.section-kicker{font-size:10px;letter-spacing:.16em;font-weight:800;color:#71829a}.page-heading h1{font-size:25px;margin:4px 0 3px;letter-spacing:-.03em}.page-heading p{margin:0;color:#64748b;font-size:12px}.heading-actions{display:flex;align-items:center;gap:10px}.dev-badge{border:1px solid #b4d5ff;background:#eaf4ff;color:#1764ad;border-radius:999px;padding:6px 10px;font-size:11px;font-weight:750}.notice{display:flex;gap:10px;align-items:center;background:#eef6ff;border:1px solid #d6e8ff;border-radius:9px;padding:9px 12px;color:#4c627d;font-size:11px}.notice strong{color:#185d9d;white-space:nowrap}.panel{background:#fff;border:1px solid #dce4ee;border-radius:10px;box-shadow:0 2px 7px #20375308;padding:14px 15px}.panel-title{display:flex;justify-content:space-between;align-items:center;gap:12px;margin-bottom:12px}.panel-title h2{font-size:15px;margin:3px 0 0;letter-spacing:-.01em}.result-count{color:#71829a;font-size:11px}.search-grid{display:grid;grid-template-columns:repeat(6,minmax(120px,1fr));gap:10px}.search-grid label,.form-grid label{display:flex;flex-direction:column;gap:5px;color:#526277;font-size:10px;font-weight:700}.search-grid input,.search-grid select,.form-grid input,.form-grid select,.form-grid textarea,.synthetic-catalog select{min-width:0;border:1px solid #d8e1ec;border-radius:6px;background:#fff;color:#24344b;padding:8px 9px;font:inherit;font-size:11px;outline:none}.search-grid input:focus,.search-grid select:focus,.form-grid input:focus,.form-grid select:focus,.form-grid textarea:focus{border-color:#639fea;box-shadow:0 0 0 2px #2d7fe51c}.search-actions{display:flex;justify-content:flex-end;gap:7px;margin-top:10px}.btn{display:inline-flex;justify-content:center;align-items:center;gap:4px;border:1px solid #ccd7e4;background:#fff;color:#43546b;border-radius:6px;padding:7px 10px;font:inherit;font-weight:700;font-size:10px;white-space:nowrap;cursor:pointer;transition:.15s}.btn:hover:not(:disabled){border-color:#8da6c1;background:#f8fbff}.btn:disabled{opacity:.42;cursor:not-allowed}.btn.primary{background:#176fc1;border-color:#176fc1;color:#fff}.btn.primary:hover:not(:disabled){background:#105fa8}.btn.ghost{background:#f7f9fc}.btn.danger-outline{border-color:#efd2d4;color:#af4950;background:#fff}.btn.danger{background:#bd4650;border-color:#bd4650;color:#fff}.toolbar{display:flex;gap:6px;flex-wrap:wrap}.table-wrap{overflow:auto;border:1px solid #e3e9f0;border-radius:7px}.data-table{border-collapse:collapse;width:100%;font-size:10px;white-space:nowrap}.data-table th{background:#f5f8fb;color:#6b7b8f;text-align:left;font-size:9px;letter-spacing:.035em;font-weight:800;padding:8px 9px;border-bottom:1px solid #e0e7ef}.data-table td{padding:8px 9px;border-bottom:1px solid #edf1f5;color:#3b4a5e}.data-table tbody tr{cursor:pointer}.data-table tbody tr:hover{background:#f7faff}.data-table tbody tr.selected{background:#eef6ff}.data-table tbody tr:last-child td{border-bottom:0}.check-col{width:34px;text-align:center!important}.data-table input{accent-color:#1974c6}.master-table{min-width:1140px}.strong{font-weight:750;color:#26384e!important}.mono{font-family:"Cascadia Code",Consolas,monospace;font-size:9px}.pill{display:inline-flex;border-radius:999px;padding:3px 7px;font-size:9px;font-weight:800}.pill.good{background:#e7f7ef;color:#218155}.pill.bad{background:#ffedef;color:#bb414a}.pill.warn{background:#fff3db;color:#a97513}.pill.muted{background:#edf1f5;color:#68788c}.exception-cell{max-width:200px;overflow:hidden;text-overflow:ellipsis;color:#a24349!important}.data-table small{display:block;color:#8290a2;font-size:9px;margin-top:2px}.readonly-note{margin-top:8px;color:#748399;font-size:9px}.detail-panel{flex:1;min-height:180px;display:flex;flex-direction:column}.detail-heading{align-items:flex-end}.subtle{font-size:11px;color:#8794a5;font-weight:500}.tabs{display:flex;gap:3px;border-bottom:1px solid #dce4ec}.tabs button{border:0;background:none;color:#718097;padding:7px 10px;font:inherit;font-size:10px;font-weight:750;cursor:pointer;border-bottom:2px solid transparent}.tabs button.active{color:#176fc1;border-color:#176fc1}.tabs span{margin-left:5px;color:#97a4b5}.detail-content{display:flex;flex-direction:column;gap:9px;min-height:0}.sub-toolbar{display:flex;align-items:center;justify-content:space-between;gap:12px}.subheading{font-size:11px;font-weight:800;color:#34465c}.subhint{display:block;color:#8290a2;font-size:9px;margin-top:3px}.body-cell{max-width:230px;overflow:hidden;text-overflow:ellipsis}.empty-state{text-align:center!important;padding:24px!important;color:#8b98aa!important}.detail-empty{margin:auto}.security-note{display:flex;gap:9px;align-items:flex-start;background:#fff8ea;border:1px solid #f1e2c3;color:#796844;padding:8px 10px;border-radius:6px;font-size:9px;line-height:1.5}.security-note strong{color:#936a20;white-space:nowrap}.page-footer{display:flex;justify-content:space-between;color:#93a0b0;font-size:9px;padding:0 2px}.modal-backdrop{position:fixed;inset:0;z-index:1000;background:#15243a88;display:grid;place-items:center;padding:20px;backdrop-filter:blur(2px)}.modal-card,.confirm-card{background:#fff;border-radius:11px;box-shadow:0 20px 65px #101e3450;width:min(620px,100%);max-height:90vh;overflow:auto;padding:18px}.modal-card>header{display:flex;align-items:flex-start;justify-content:space-between;margin-bottom:16px}.modal-card h2,.confirm-card h2{font-size:17px;margin:4px 0}.icon-button{width:28px;height:28px;border:0;border-radius:6px;background:#f1f4f8;color:#66768b;font-size:20px;cursor:pointer}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}.form-grid .wide{grid-column:1/-1}.form-grid .switch-field{display:flex;flex-direction:row;align-items:center;gap:9px}.switch-field input{accent-color:#176fc1}.switch-field small{display:block;color:#8491a2;font-weight:500;margin-top:3px}.form-hint{font-size:9px;color:#8090a3;line-height:1.5;margin:12px 0}.form-error{font-size:10px;color:#b23d46;background:#fff0f1;border-radius:5px;padding:8px 9px;margin:9px 0}.modal-card>footer,.confirm-card>footer{display:flex;justify-content:flex-end;gap:7px;padding-top:12px;border-top:1px solid #edf0f4}.synthetic-catalog{display:grid;grid-template-columns:1fr 1.5fr 1.3fr;gap:8px;align-items:center;background:#f3f8ff;border:1px solid #dceaff;border-radius:7px;padding:9px;margin-bottom:12px;font-size:9px;color:#71829a}.synthetic-catalog strong{color:#326b9e}.confirm-card{width:min(390px,100%)}.confirm-card p{font-size:11px;line-height:1.6;color:#68788e;margin:10px 0 18px}@media(max-width:1100px){.search-grid{grid-template-columns:repeat(3,minmax(120px,1fr))}}@media(max-width:700px){.monitor-page{padding:14px}.page-heading{align-items:flex-start}.heading-actions{flex-direction:column-reverse;align-items:flex-end}.page-heading h1{font-size:21px}.search-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.panel-title,.sub-toolbar{align-items:flex-start;flex-direction:column}.detail-heading{align-items:flex-start}.tabs{width:100%}.form-grid{grid-template-columns:1fr}.form-grid .wide{grid-column:auto}.synthetic-catalog{grid-template-columns:1fr}.page-footer{gap:8px;flex-direction:column}}
</style>
