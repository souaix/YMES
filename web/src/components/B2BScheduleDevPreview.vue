<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type ProtocolType = 1 | 2 | 3 | 4 | 5
type FrequencyType = 0 | 1 | 99
type B2BJob = {
  customerNo: string; customerName: string; jobNo: string; jobName: string; description: string
  executionFile: string; libraryName: string; protocolType: ProtocolType; remoteIP: string; remoteURL: string
  remotePort: number | null; remoteAuthentication: number; remoteUserId: string; secretConfigured: boolean
  serverName: string; enabled: boolean; lastRunTime: string; frequencyType: FrequencyType
  runFrequent: string; frequencyValue: number; assignDateTime: string; avoidDuplication: boolean
  emailAddress: string; memo: string; parameters: string[]; parameterDescriptions: string[]
  createDate: string; creator: string; reviseDate: string; dataStamp: number
}
type QueueItem = { customerNo: string; jobNo: string; status: 'Standby' | 'Running' | 'Pause'; serverName: string; createdAt: string; hasCredentialReference: boolean }
type EditorMode = 'add' | 'edit' | 'copy'

const props = defineProps<{ developmentPreview: boolean }>()
const emit = defineEmits<{ close: [] }>()
const protocolOptions: { value: ProtocolType; label: string }[] = [
  { value: 1, label: 'FTP' }, { value: 2, label: 'Web Service' }, { value: 3, label: 'WebAPI' },
  { value: 4, label: 'Samba' }, { value: 5, label: 'B2B Service' },
]
const frequencyTypes: { value: FrequencyType; label: string }[] = [
  { value: 0, label: '依頻率與間隔執行' }, { value: 1, label: '指定時間並依頻率執行' }, { value: 99, label: '指定單次執行' },
]
const devJobOptions = [
  { name: 'funDEV_InventoryOutbound', file: 'B2BLibrary_Base.dll', library: 'B2BLibrary_Base' },
  { name: 'funDEV_PartnerHealthCheck', file: 'B2BLibrary_C.dll', library: 'B2BLibrary_C' },
  { name: 'funDEV_ReceiptSubmit', file: 'B2BLibrary_Base.dll', library: 'B2BLibrary_Base' },
]
const customers = [
  { no: 'DEV-CUST-A', name: 'DEV 合成客戶 Alpha' }, { no: 'DEV-CUST-B', name: 'DEV 合成客戶 Beta' },
]
const dateStamp = (deltaMinutes: number) => new Date(Date.now() - deltaMinutes * 60_000).toLocaleString('sv-SE').replace(' ', 'T')
function makeJob(input: Partial<B2BJob> & Pick<B2BJob, 'customerNo' | 'customerName' | 'jobNo' | 'jobName' | 'protocolType'>): B2BJob {
  const library = devJobOptions.find((option) => option.name === input.jobName)
  return {
    description: 'DEV 合成 B2B 工作', executionFile: library?.file ?? 'B2BLibrary_Base.dll', libraryName: library?.library ?? 'B2BLibrary_Base',
    remoteIP: '', remoteURL: '', remotePort: null, remoteAuthentication: 0, remoteUserId: '', secretConfigured: false,
    serverName: 'DEV-B2B-WORKER', enabled: true, lastRunTime: '', frequencyType: 0, runFrequent: 'DEV-DAILY',
    frequencyValue: 1, assignDateTime: dateStamp(0), avoidDuplication: false, emailAddress: '', memo: '僅供 DEV UI 示範',
    parameters: Array.from({ length: 10 }, (_, index) => `DEV-P${index + 1}`),
    parameterDescriptions: Array.from({ length: 10 }, (_, index) => `合成參數 ${index + 1}`),
    createDate: dateStamp(90), creator: 'DEV.USER', reviseDate: '', dataStamp: 1, ...input,
  }
}
const jobs = ref<B2BJob[]>([
  makeJob({ customerNo: 'DEV-CUST-A', customerName: 'DEV 合成客戶 Alpha', jobNo: 'DEV-B2B-001', jobName: 'funDEV_InventoryOutbound', protocolType: 1, remoteIP: '192.0.2.20', remotePort: 21, remoteUserId: 'DEV-ACCOUNT', secretConfigured: true, frequencyType: 0, runFrequent: 'DEV-MINUTE', frequencyValue: 15, serverName: 'DEV-B2B-FTP', lastRunTime: dateStamp(64), emailAddress: 'dev@example.invalid', memo: 'DEV 合成 FTP 排程；不會連線。' }),
  makeJob({ customerNo: 'DEV-CUST-A', customerName: 'DEV 合成客戶 Alpha', jobNo: 'DEV-B2B-002', jobName: 'funDEV_PartnerHealthCheck', protocolType: 3, remoteURL: 'https://api.example.invalid/dev/health', remoteAuthentication: 1, remoteUserId: 'DEV-SERVICE', secretConfigured: true, frequencyType: 1, runFrequent: 'DEV-HOURLY', assignDateTime: dateStamp(-30), avoidDuplication: true, serverName: 'DEV-B2B-WORKER', lastRunTime: dateStamp(119), memo: 'DEV 合成 WebAPI 端點；不會呼叫。' }),
  makeJob({ customerNo: 'DEV-CUST-B', customerName: 'DEV 合成客戶 Beta', jobNo: 'DEV-B2B-003', jobName: 'funDEV_ReceiptSubmit', protocolType: 4, remoteIP: '198.51.100.14', remoteAuthentication: 0, serverName: 'DEV-B2B-SAMBA', enabled: false, frequencyType: 99, runFrequent: 'DEV-ONCE', frequencyValue: -1, assignDateTime: dateStamp(240), memo: 'DEV 合成 Samba／停用排程。' }),
])
const queues = ref<QueueItem[]>([
  { customerNo: 'DEV-CUST-A', jobNo: 'DEV-B2B-002', status: 'Pause', serverName: 'DEV-B2B-WORKER', createdAt: dateStamp(37), hasCredentialReference: true },
])

const searchText = ref('')
const activeKey = ref('')
const selectedKeys = ref<string[]>([])
const editorOpen = ref(false)
const editorMode = ref<EditorMode>('add')
const editingKey = ref('')
const editorSelection = ref<string[]>([])
const editor = ref<B2BJob>(makeJob({ customerNo: '', customerName: '', jobNo: '', jobName: devJobOptions[0].name, protocolType: 1 }))
const secretInput = ref('')
const notice = ref('本頁僅使用合成客戶與排程資料；不會送出 B2B 請求、寫入資料庫或執行 worker。')
const noticeTone = ref<'info' | 'success' | 'warning'>('info')
const deleteDialogOpen = ref(false)
const deleteUserNo = ref('DEV.ADMIN')
const deleteIdentityRechecked = ref(false)
const deleteInAdminGroup = ref(true)
const deleteTargetKeys = ref<string[]>([])

function jobKey(job: Pick<B2BJob, 'customerNo' | 'jobNo'>): string { return `${job.customerNo}|${job.jobNo}` }
function showNotice(message: string, tone: 'info' | 'success' | 'warning' = 'info'): void { notice.value = message; noticeTone.value = tone }
const visibleJobs = computed(() => {
  const query = searchText.value.trim().toLowerCase()
  return query ? jobs.value.filter((job) => [job.customerNo, job.customerName, job.jobNo, job.jobName, job.serverName].some((value) => value.toLowerCase().includes(query))) : jobs.value
})
const selectedJobs = computed(() => visibleJobs.value.filter((job) => selectedKeys.value.includes(jobKey(job))))
const activeJob = computed(() => selectedJobs.value.find((job) => jobKey(job) === activeKey.value) ?? null)
const deleteTargetJobs = computed(() => selectedJobs.value.filter((job) => deleteTargetKeys.value.includes(jobKey(job))))
const activeQueue = computed(() => queues.value.find((queue) => activeJob.value && queue.jobNo === activeJob.value.jobNo && queue.customerNo === activeJob.value.customerNo) ?? null)
const enabledCount = computed(() => jobs.value.filter((job) => job.enabled).length)
const allVisibleSelected = computed(() => visibleJobs.value.length > 0 && visibleJobs.value.every((job) => selectedKeys.value.includes(jobKey(job))))
function sameKeys(left: readonly string[], right: readonly string[]): boolean {
  const sorted = [...right].sort()
  return left.length === right.length && [...left].sort().every((key, index) => key === sorted[index])
}
function closeStaleDialogs(): void {
  let closed = false
  if (editorOpen.value && editorMode.value !== 'add') {
    editorOpen.value = false; editingKey.value = ''; secretInput.value = ''; closed = true
  }
  if (deleteDialogOpen.value) {
    deleteDialogOpen.value = false; deleteTargetKeys.value = []; closed = true
  }
  if (closed) showNotice('搜尋或選取已變更，請重新選取後操作。', 'warning')
}
watch(searchText, () => {
  closeStaleDialogs()
  const visible = new Set(visibleJobs.value.map(jobKey))
  selectedKeys.value = selectedKeys.value.filter((key) => visible.has(key))
  if (!selectedKeys.value.includes(activeKey.value)) activeKey.value = selectedKeys.value.at(-1) ?? ''
}, { flush: 'sync' })
watch(selectedKeys, (keys) => {
  if ((editorOpen.value && editorMode.value !== 'add' && !sameKeys(keys, editorSelection.value)) ||
      (deleteDialogOpen.value && !sameKeys(keys, deleteTargetKeys.value))) closeStaleDialogs()
  if (!keys.includes(activeKey.value)) activeKey.value = keys.at(-1) ?? ''
}, { flush: 'sync' })
watch(() => props.developmentPreview, (enabled) => {
  if (!enabled) { editorOpen.value = false; deleteDialogOpen.value = false; editingKey.value = ''; secretInput.value = ''; deleteTargetKeys.value = [] }
}, { flush: 'sync' })
const protocolLabel = (value: ProtocolType) => protocolOptions.find((option) => option.value === value)?.label ?? `DEV protocol ${value}`
const frequencyLabel = (job: B2BJob) => {
  if (job.frequencyType === 99) return `單次 · ${formatTime(job.assignDateTime)}`
  if (job.frequencyType === 1) return `固定 ${job.runFrequent} · ${formatTime(job.assignDateTime)}${job.avoidDuplication ? ' · 防重複' : ''}`
  return `每 ${job.frequencyValue} · ${job.runFrequent}`
}
function formatTime(value: string): string { return value ? value.replace('T', ' ') : '—' }
function toggleSelection(job: B2BJob): void {
  if (editorOpen.value || deleteDialogOpen.value) return
  const key = jobKey(job)
  const removing = selectedKeys.value.includes(key)
  selectedKeys.value = removing ? selectedKeys.value.filter((item) => item !== key) : [...selectedKeys.value, key]
  activeKey.value = removing ? (selectedKeys.value.at(-1) ?? '') : key
}
function activate(job: B2BJob): void { if (editorOpen.value || deleteDialogOpen.value) return; const key = jobKey(job); selectedKeys.value = [key]; activeKey.value = key }
function toggleAllVisible(): void {
  if (editorOpen.value || deleteDialogOpen.value) return
  if (allVisibleSelected.value) {
    const visible = new Set(visibleJobs.value.map(jobKey))
    selectedKeys.value = selectedKeys.value.filter((key) => !visible.has(key))
  } else selectedKeys.value = Array.from(new Set([...selectedKeys.value, ...visibleJobs.value.map(jobKey)]))
  if (!selectedKeys.value.includes(activeKey.value)) activeKey.value = selectedKeys.value.at(-1) ?? ''
}
function nextJobNo(customerNo: string): string {
  let number = jobs.value.filter((job) => job.customerNo === customerNo).length + 1
  let candidate = `DEV-B2B-${String(number).padStart(3, '0')}`
  while (jobs.value.some((job) => job.customerNo === customerNo && job.jobNo === candidate)) { number += 1; candidate = `DEV-B2B-${String(number).padStart(3, '0')}` }
  return candidate
}
function customerNameFor(customerNo: string): string { return customers.find((customer) => customer.no === customerNo)?.name ?? '' }
function openEditor(mode: EditorMode): void {
  if (editorOpen.value || deleteDialogOpen.value) return
  if ((mode === 'edit' || mode === 'copy') && !activeJob.value) return
  editorMode.value = mode
  editingKey.value = ''
  editorSelection.value = [...selectedKeys.value]
  secretInput.value = ''
  if (mode === 'add') editor.value = makeJob({ customerNo: customers[0].no, customerName: customers[0].name, jobNo: nextJobNo(customers[0].no), jobName: devJobOptions[0].name, protocolType: 1 })
  else if (activeJob.value) {
    const source = activeJob.value
    editor.value = { ...source, parameters: [...source.parameters], parameterDescriptions: [...source.parameterDescriptions] }
    if (mode === 'copy') { editor.value.jobNo = nextJobNo(source.customerNo); editor.value.secretConfigured = false; editor.value.createDate = dateStamp(0); editor.value.creator = 'DEV.USER' }
    editingKey.value = jobKey(source)
  }
  editorOpen.value = true
}
function setJobName(value: string): void {
  editor.value.jobName = value
  const option = devJobOptions.find((item) => item.name === value)
  if (option) { editor.value.executionFile = option.file; editor.value.libraryName = option.library }
}
function onJobNameChange(event: Event): void {
  if (event.target instanceof HTMLSelectElement) setJobName(event.target.value)
}
function applyProtocolType(): void {
  if (editor.value.protocolType === 1 && !editor.value.remotePort) editor.value.remotePort = 21
}
function validUrl(value: string): boolean {
  try { const parsed = new URL(value); return ['http:', 'https:', 'ftp:'].includes(parsed.protocol) && Boolean(parsed.hostname) } catch { return false }
}
function validIpv4(value: string): boolean {
  const parts = value.trim().split('.')
  return parts.length === 4 && parts.every((part) => /^\d{1,3}$/.test(part) && Number(part) >= 0 && Number(part) <= 255)
}
function applyFrequencyType(): void {
  if (editor.value.frequencyType === 99) {
    editor.value.runFrequent = 'DEV-ONCE'
    editor.value.frequencyValue = -1
    editor.value.avoidDuplication = false
  } else if (editor.value.frequencyType === 1) {
    editor.value.runFrequent = 'DEV-DAILY'
    editor.value.frequencyValue = 1
  } else {
    editor.value.runFrequent = 'DEV-MINUTE'
    editor.value.frequencyValue = 1
    editor.value.avoidDuplication = false
  }
}
function saveEditor(): void {
  if (!editorOpen.value || deleteDialogOpen.value) return
  const job = editor.value
  const original = editorMode.value === 'edit' ? selectedJobs.value.find((item) => jobKey(item) === editingKey.value) : null
  if (editorMode.value !== 'add' && (!editorOpen.value || !sameKeys(selectedKeys.value, editorSelection.value) || activeKey.value !== editingKey.value || !activeJob.value)) {
    closeStaleDialogs(); showNotice('原工作不再是目前選取，請重新選取後操作。', 'warning'); return
  }
  if (editorMode.value === 'edit' && jobKey({ customerNo: job.customerNo.trim(), jobNo: job.jobNo.trim() }) !== editingKey.value) {
    showNotice('編輯時不可變更 CustomerNo 或 JobNo。', 'warning'); return
  }
  if (!job.customerNo.trim() || !customerNameFor(job.customerNo)) { showNotice('CustomerNo 必須是 DEV 合成客戶清單中的有效值。', 'warning'); return }
  if (!job.jobNo.trim() || !job.jobName || !job.executionFile || !job.libraryName) { showNotice('JobNo、JobName、ExecutionFile 與 LibraryName 為必填。', 'warning'); return }
  if (protocolOptions.some((item) => item.value === job.protocolType) === false) { showNotice('請選擇通訊協定。', 'warning'); return }
  if ([1, 4].includes(job.protocolType) && !validIpv4(job.remoteIP)) { showNotice(`${protocolLabel(job.protocolType)} 示範需要有效的 CalledIP。`, 'warning'); return }
  if ([2, 3, 5].includes(job.protocolType) && !validUrl(job.remoteURL)) { showNotice(`${protocolLabel(job.protocolType)} 示範需要格式有效的 Web URL。`, 'warning'); return }
  if (job.protocolType === 1 && (!job.remotePort || job.remotePort < 1 || job.remotePort > 65535)) { showNotice('FTP 示範需要有效 Port。', 'warning'); return }
  if (job.frequencyType === 0 && (!Number.isInteger(job.frequencyValue) || job.frequencyValue < 1 || job.frequencyValue > 999)) { showNotice('間隔值須為 1 到 999 的整數。', 'warning'); return }
  if (job.frequencyType !== 0 && !fromDateTime(job.assignDateTime)) { showNotice('請輸入有效的 AssignDateTime。', 'warning'); return }
  const customerName = customerNameFor(job.customerNo)
  const normalized = { ...job, customerNo: job.customerNo.trim(), customerName, jobNo: job.jobNo.trim(), serverName: job.serverName.trim().toUpperCase(),
    secretConfigured: job.secretConfigured || Boolean(secretInput.value), dataStamp: (editorMode.value === 'edit' ? (original?.dataStamp ?? 0) + 1 : 1),
    reviseDate: editorMode.value === 'edit' ? dateStamp(0) : '', creator: editorMode.value === 'edit' ? job.creator : 'DEV.USER', createDate: editorMode.value === 'edit' ? job.createDate : dateStamp(0),
    parameters: [...job.parameters], parameterDescriptions: [...job.parameterDescriptions] } as B2BJob
  const duplicate = jobs.value.some((item) => jobKey(item) === jobKey(normalized) && (editorMode.value !== 'edit' || jobKey(item) !== editingKey.value))
  if (duplicate) { showNotice('同一 CustomerNo 下的 JobNo 已存在。', 'warning'); return }
  if (editorMode.value === 'edit') jobs.value = jobs.value.map((item) => jobKey(item) === editingKey.value ? normalized : item)
  else jobs.value = [normalized, ...jobs.value]
  editorOpen.value = false
  secretInput.value = ''
  const key = jobKey(normalized)
  if (visibleJobs.value.some((item) => jobKey(item) === key)) { selectedKeys.value = [key]; activeKey.value = key }
  else { selectedKeys.value = []; activeKey.value = '' }
  showNotice('已儲存本頁合成設定。敏感欄位只記錄「已設定」狀態，輸入值不會儲存。', 'success')
}
function fromDateTime(value: string): Date | null { const parsed = new Date(value); return Number.isNaN(parsed.getTime()) ? null : parsed }
function toggleEnabled(): void {
  if (editorOpen.value || deleteDialogOpen.value) return
  if (!activeJob.value) return
  const key = jobKey(activeJob.value)
  const wasEnabled = activeJob.value.enabled
  jobs.value = jobs.value.map((job) => jobKey(job) === key ? { ...job, enabled: !job.enabled, dataStamp: job.dataStamp + 1, reviseDate: dateStamp(0) } : job)
  showNotice(`已在 DEV 將 ${wasEnabled ? '停用' : '啟用'} 狀態切換。`, 'success')
}
function requestDelete(): void {
  if (editorOpen.value || deleteDialogOpen.value) return
  if (!selectedJobs.value.length) { showNotice('請先選取排程。', 'warning'); return }
  deleteUserNo.value = 'DEV.ADMIN'
  deleteIdentityRechecked.value = false
  deleteInAdminGroup.value = true
  deleteTargetKeys.value = selectedJobs.value.map(jobKey)
  deleteDialogOpen.value = true
}
function confirmDelete(): void {
  if (editorOpen.value) return
  if (!deleteDialogOpen.value || !sameKeys(selectedKeys.value, deleteTargetKeys.value) || deleteTargetJobs.value.length !== deleteTargetKeys.value.length) {
    closeStaleDialogs(); showNotice('刪除目標已變更，請重新選取。', 'warning'); return
  }
  if (!deleteUserNo.value.trim() || !deleteIdentityRechecked.value || !deleteInAdminGroup.value) { showNotice('DEV 模擬需要重新確認身份及 B2BADMIN 群組資格。', 'warning'); return }
  const keys = new Set(deleteTargetKeys.value)
  const targets = deleteTargetJobs.value.map((job) => `${job.customerNo} / ${job.jobNo}`).join('\n')
  if (!window.confirm(`以 DEV 合成使用者 ${deleteUserNo.value.trim()} 確認刪除以下 ${keys.size} 筆設定？\n${targets}\nQueue 資料會保留，符合原 Core 只刪 Job 主檔的行為。`)) return
  jobs.value = jobs.value.filter((job) => !keys.has(jobKey(job)))
  deleteDialogOpen.value = false
  deleteTargetKeys.value = []
  selectedKeys.value = []
  activeKey.value = ''
  showNotice('已從 DEV 頁面移除設定；Queue 未修改，也未呼叫正式服務。', 'success')
}
function runSelected(): void {
  if (editorOpen.value || deleteDialogOpen.value) return
  const job = activeJob.value
  if (!job) return
  const queued = queues.value.find((item) => item.customerNo === job.customerNo && item.jobNo === job.jobNo)
  if (queued && (queued.status === 'Standby' || queued.status === 'Running')) { showNotice('此客戶與工作已在 Standby／Running Queue，來源 Form 不允許重複入列。', 'warning'); return }
  if (queued?.status === 'Pause') {
    if (!window.confirm('DEV 模擬：將 Pause Queue 更新為 Standby？不會啟動或呼叫工作。')) return
    queued.status = 'Standby'
    queued.serverName = job.serverName || queued.serverName
    showNotice('已在 DEV 把 Pause Queue 改為 Standby，沒有執行 B2B 工作。', 'success')
    return
  }
  queues.value = [{ customerNo: job.customerNo, jobNo: job.jobNo, status: 'Standby', serverName: job.serverName || 'DEV-B2B-WORKER', createdAt: dateStamp(0), hasCredentialReference: job.secretConfigured }, ...queues.value]
  showNotice('已建立合成 Standby Queue；未連 FTP／Web／Samba，也未呼叫 worker 或 MES Service。', 'success')
}
</script>

<template>
  <section class="b2b-page">
    <template v-if="props.developmentPreview">
      <div class="background-content" :inert="editorOpen || deleteDialogOpen">
      <header class="page-header"><div><p class="eyebrow">B2B PLATFORM / ATB01 · DEVELOPMENT PREVIEW</p><h1>B2B排程設定</h1><p class="subtitle">依客戶管理 B2B 工作、傳輸協定、排程與手動 Queue</p></div><button class="close-button" type="button" @click="emit('close')">返回</button></header>
      <div class="dev-banner" :class="'tone-' + noticeTone"><b>DEV</b><span>{{ notice }}</span></div>
      <section class="summary-row"><article><span>合成工作</span><strong>{{ jobs.length }}</strong></article><article><span>啟用中</span><strong>{{ enabledCount }}</strong></article><article><span>目前 Queue</span><strong>{{ queues.length }}</strong></article><small>RemotePassword 永不顯示或保存；所有端點使用保留測試網域／位址。</small></section>

      <section class="workspace-card">
        <div class="toolbar"><label class="search-field"><span>搜尋 CustomerNo／JobNo</span><input v-model="searchText" type="search" placeholder="輸入關鍵字…" /></label><div class="actions"><button class="button primary" type="button" @click="openEditor('add')">＋ 新增</button><button class="button" type="button" :disabled="!activeJob" @click="openEditor('edit')">編輯</button><button class="button" type="button" :disabled="!activeJob" @click="openEditor('copy')">複製</button><button class="button danger" type="button" :disabled="!selectedJobs.length" @click="requestDelete">刪除</button><button class="button" type="button" :disabled="!activeJob" @click="toggleEnabled">{{ activeJob?.enabled ? '停用' : '啟用' }}</button><button class="button run" type="button" :disabled="!activeJob" @click="runSelected">EXECUTE</button></div></div>
        <div class="table-wrap"><table><thead><tr><th class="check"><input type="checkbox" aria-label="全選可見工作" :checked="allVisibleSelected" @change="toggleAllVisible" /></th><th>CustomerNo</th><th>JobNo</th><th>JobName</th><th>Protocol</th><th>Target</th><th>Remote account</th><th>Secret</th><th>Enable</th><th>LastRunTime</th><th>Schedule</th></tr></thead><tbody>
          <tr v-for="job in visibleJobs" :key="jobKey(job)" :class="{ active: activeKey === jobKey(job) }" @click="activate(job)" @dblclick="openEditor('edit')"><td class="check" @click.stop><input type="checkbox" :checked="selectedKeys.includes(jobKey(job))" :aria-label="`選取 ${job.customerNo} ${job.jobNo}`" @change="toggleSelection(job)" /></td><td class="mono">{{ job.customerNo }}</td><td class="mono job-no">{{ job.jobNo }}</td><td>{{ job.jobName.replace(/^fun_?/, '') }}</td><td><span class="protocol-pill">{{ protocolLabel(job.protocolType) }}</span></td><td class="target">{{ job.remoteURL || (job.remoteIP ? `${job.remoteIP}${job.remotePort ? ':' + job.remotePort : ''}` : '—') }}</td><td>{{ job.remoteUserId || '—' }}</td><td><span v-if="job.secretConfigured" class="secret-mask" aria-label="已設定，內容隱藏">••••••</span><span v-else class="muted">未設定</span></td><td><span class="state-pill" :class="job.enabled ? 'enabled' : 'disabled'">{{ job.enabled ? 'Enabled' : 'Disabled' }}</span></td><td class="mono">{{ formatTime(job.lastRunTime) }}</td><td>{{ frequencyLabel(job) }}</td></tr>
          <tr v-if="!visibleJobs.length"><td colspan="11" class="empty">沒有符合條件的合成工作。</td></tr>
        </tbody></table></div>
        <div class="table-foot"><span>JobName 目錄以 DEV 合成選項代替舊 B2BLibrary 反射結果。</span><span>雙擊工作可開啟編輯視窗。</span></div>
      </section>

      <section v-if="activeJob" class="lower-grid">
        <article class="detail-card"><header><div><p class="eyebrow">SELECTED JOB</p><h2>{{ activeJob.customerNo }} · {{ activeJob.jobNo }}</h2></div><span class="state-pill" :class="activeJob.enabled ? 'enabled' : 'disabled'">{{ activeJob.enabled ? 'Enabled' : 'Disabled' }}</span></header><dl class="detail-list"><div><dt>客戶</dt><dd>{{ activeJob.customerName }}</dd></div><div><dt>ExecutionFile／Library</dt><dd class="mono">{{ activeJob.executionFile }} · {{ activeJob.libraryName }}</dd></div><div><dt>Remote auth</dt><dd>DEV lookup code {{ activeJob.remoteAuthentication }}</dd></div><div><dt>Credentials</dt><dd>{{ activeJob.remoteUserId || '未設定帳號' }} · {{ activeJob.secretConfigured ? '密碼已設定（遮罩）' : '未設定密碼' }}</dd></div><div><dt>Email／Server</dt><dd>{{ activeJob.emailAddress || '—' }} · {{ activeJob.serverName || '—' }}</dd></div><div><dt>說明</dt><dd>{{ activeJob.memo || activeJob.description || '—' }}</dd></div></dl><div class="parameters"><h3>Parameter 01–10</h3><div v-for="(value, index) in activeJob.parameters" :key="index"><span>P{{ String(index + 1).padStart(2, '0') }} · {{ activeJob.parameterDescriptions[index] || '未提供說明' }}</span><code>{{ value || '—' }}</code></div></div></article>
        <article class="queue-card"><header><div><p class="eyebrow">LOCAL QUEUE PREVIEW</p><h2>手動入列狀態</h2></div><span v-if="activeQueue" class="queue-pill" :class="activeQueue.status.toLowerCase()">{{ activeQueue.status }}</span><span v-else class="muted">尚無 Queue</span></header><p v-if="activeQueue">{{ activeQueue.customerNo }} / {{ activeQueue.jobNo }} 已建立於 {{ formatTime(activeQueue.createdAt) }}，Server：{{ activeQueue.serverName }}。</p><p v-else>按 EXECUTE 可在本頁模擬加入 Standby；不會啟動執行服務。</p><div v-if="activeQueue" class="queue-secret">憑證參考：{{ activeQueue.hasCredentialReference ? '隨 Queue 合成帶入（內容不保留）' : '未設定' }}</div><div class="queue-note">舊 Form 會先查 CustomerNo＋JobNo。Standby／Running 會阻擋重複入列；Pause 可確認後恢復。其他已存在狀態在舊 Form 沒有明確處理分支。</div></article>
      </section>
      <section class="queue-list"><h2>DEV Queue 快照</h2><div v-if="queues.length" class="queue-items"><article v-for="item in queues" :key="`${item.customerNo}|${item.jobNo}`"><span class="queue-pill" :class="item.status.toLowerCase()">{{ item.status }}</span><strong>{{ item.customerNo }} / {{ item.jobNo }}</strong><span>{{ item.serverName }}</span><small>{{ formatTime(item.createdAt) }} · {{ item.hasCredentialReference ? '敏感值不顯示' : '無憑證' }}</small></article></div><p v-else class="muted">目前沒有合成佇列項目。</p></section>

      </div>
      <div v-if="editorOpen" class="overlay" @click.self="editorOpen = false"><section class="dialog editor-dialog" role="dialog" aria-modal="true" aria-labelledby="editor-title"><header class="dialog-header"><div><p class="eyebrow">{{ editorMode.toUpperCase() }} · DEV ONLY</p><h2 id="editor-title">{{ editorMode === 'add' ? '新增 B2B 排程' : editorMode === 'copy' ? '複製 B2B 排程' : '編輯 B2B 排程' }}</h2></div><button class="icon-button" aria-label="關閉" type="button" @click="editorOpen = false">×</button></header><div class="form-body">
          <section><h3>工作與客戶</h3><div class="form-grid"><label>CustomerNo<select v-model="editor.customerNo" :disabled="editorMode === 'edit'" @change="editor.customerName = customerNameFor(editor.customerNo)"><option v-for="customer in customers" :key="customer.no" :value="customer.no">{{ customer.no }} · {{ customer.name }}</option></select></label><label>JobNo<input v-model="editor.jobNo" :readonly="editorMode === 'edit'" /></label><label>JobName · DEV library<select :value="editor.jobName" @change="onJobNameChange"><option v-for="option in devJobOptions" :key="option.name" :value="option.name">{{ option.name }}</option></select></label><label>ExecutionFile<input :value="editor.executionFile" readonly /></label><label>LibraryName<input :value="editor.libraryName" readonly /></label><label>ServerName<input v-model="editor.serverName" /></label><label class="check-field"><input v-model="editor.enabled" type="checkbox" /> Enable</label><label>EmailAddress<input v-model="editor.emailAddress" type="email" /></label></div></section>
          <section><h3>傳輸與授權</h3><div class="form-grid"><label>Protocol<select v-model.number="editor.protocolType" @change="applyProtocolType"><option v-for="protocol in protocolOptions" :key="protocol.value" :value="protocol.value">{{ protocol.value }} · {{ protocol.label }}</option></select></label><label>RemoteAuthentication · DEV code<input v-model.number="editor.remoteAuthentication" type="number" min="0" max="9" /></label><label>CalledIP<input v-model="editor.remoteIP" placeholder="192.0.2.x／198.51.100.x" /></label><label>Web URL<input v-model="editor.remoteURL" placeholder="https://example.invalid/..." /></label><label>Port<input v-model.number="editor.remotePort" type="number" min="1" max="65535" /></label><label>Remote account<input v-model="editor.remoteUserId" autocomplete="off" /></label><label>Password<input v-model="secretInput" type="password" autocomplete="new-password" :placeholder="editor.secretConfigured ? '已設定；留白保留遮罩狀態' : '僅本次輸入，不會保存'" /></label><p class="secret-hint">{{ editor.secretConfigured ? '現有密碼只顯示已設定狀態。' : '此欄位只供 DEV 示範；輸入值不會寫入或送出。' }} {{ editorMode === 'copy' ? '複製時不帶入原密碼。' : '' }}</p></div></section>
          <section><h3>排程</h3><div class="form-grid"><label>FrequenceType<select v-model.number="editor.frequencyType" @change="applyFrequencyType"><option v-for="item in frequencyTypes" :key="item.value" :value="item.value">{{ item.value }} · {{ item.label }}</option></select></label><label>RunFrequent · DEV lookup<select v-model="editor.runFrequent"><option value="DEV-MINUTE">DEV-MINUTE</option><option value="DEV-HOURLY">DEV-HOURLY</option><option value="DEV-DAILY">DEV-DAILY</option><option value="DEV-WEEKLY">DEV-WEEKLY</option><option value="DEV-ONCE">DEV-ONCE</option></select></label><label>FrequenceValue<input v-model.number="editor.frequencyValue" type="number" :disabled="editor.frequencyType !== 0" min="1" max="999" /></label><label>AssignDateTime<input v-model="editor.assignDateTime" type="datetime-local" step="1" :disabled="editor.frequencyType === 0" /></label><label v-if="editor.frequencyType === 1" class="check-field"><input v-model="editor.avoidDuplication" type="checkbox" /> AvoidDuplication</label><label class="wide">Memo／Description<textarea v-model="editor.memo" rows="2" /></label></div><p class="form-note">FrequenceType 0／1／99 來自 Form；RunFrequent 的 DEV 清單只是本機示範，不代表正式 ValueList。</p></section>
          <section><h3>Parameter 01–10</h3><div class="parameter-grid"><label v-for="(_, index) in editor.parameters" :key="index">P{{ String(index + 1).padStart(2, '0') }} 說明<input v-model="editor.parameterDescriptions[index]" /></label><label v-for="(_, index) in editor.parameters" :key="`v${index}`">P{{ String(index + 1).padStart(2, '0') }} 值<input v-model="editor.parameters[index]" /></label></div></section>
        </div><footer class="dialog-footer"><button class="button" type="button" @click="editorOpen = false">取消</button><button class="button primary" type="button" @click="saveEditor">{{ editorMode === 'edit' ? '套用' : '新增' }}</button></footer></section></div>

      <div v-if="deleteDialogOpen" class="overlay" @click.self="deleteDialogOpen = false"><section class="dialog compact-dialog" role="dialog" aria-modal="true" aria-labelledby="delete-title"><header class="dialog-header"><div><p class="eyebrow">DEV REAUTHORIZATION</p><h2 id="delete-title">刪除 B2B 排程</h2></div><button class="icon-button" aria-label="關閉" type="button" @click="deleteDialogOpen = false">×</button></header><div class="form-body"><p>舊 Form 要求重新驗證身份，並確認使用者屬於 B2BADMIN 群組。</p><p>以下 {{ deleteTargetJobs.length }} 筆為本次刪除目標：</p><ul><li v-for="job in deleteTargetJobs" :key="jobKey(job)">{{ job.customerNo }} / {{ job.jobNo }}</li></ul><label>DEV 使用者編號<input v-model="deleteUserNo" /></label><label class="check-field"><input v-model="deleteIdentityRechecked" type="checkbox" /> 已完成 DEV 模擬身份複核</label><label class="check-field"><input v-model="deleteInAdminGroup" type="checkbox" /> 模擬屬於 B2BADMIN 群組</label><p class="form-note">這是純前端示意，不驗證真實帳密／群組。</p></div><footer class="dialog-footer"><button class="button" type="button" @click="deleteDialogOpen = false">取消</button><button class="button danger" type="button" @click="confirmDelete">確認刪除</button></footer></section></div>
    </template>
    <section v-else class="not-ready"><p class="eyebrow">ATB01</p><h1>B2B排程設定</h1><p>此頁目前只提供 DEV 合成資料預覽；尚未連接正式服務。</p><button class="button" type="button" @click="emit('close')">返回</button></section>
  </section>
</template>

<style scoped>
.background-content{display:contents}
.b2b-page{--ink:#1c3040;--muted:#718391;--line:#dbe4eb;display:flex;flex-direction:column;gap:16px;min-height:100%;padding:22px;background:#f4f7f9;color:var(--ink)}.page-header,.toolbar,.dialog-header,.detail-card header,.queue-card header{display:flex;align-items:center;justify-content:space-between;gap:14px}.page-header h1,.dialog-header h2{margin:3px 0;font-size:24px}.eyebrow{margin:0;color:#397b83;font-size:10px;font-weight:800;letter-spacing:.13em}.subtitle,.muted{color:var(--muted);font-size:12px}.subtitle{margin:5px 0}.close-button,.button,.icon-button{border:1px solid #ccd8e0;border-radius:8px;background:#fff;color:#2b4051;font:inherit;font-size:12px;font-weight:650;cursor:pointer}.close-button{padding:9px 15px}.button{padding:8px 11px}.button:hover,.close-button:hover{border-color:#8bb8be;background:#f5fbfb}.button:disabled{cursor:not-allowed;opacity:.45}.primary{border-color:#176d78;background:#176d78;color:#fff}.primary:hover{background:#0f5b65;color:#fff}.danger{border-color:#e3c6c2;color:#a34d42}.run{border-color:#bee0ce;background:#f1faf4;color:#286343}.dev-banner{display:flex;align-items:center;gap:11px;border:1px solid #b8d9db;border-radius:9px;padding:11px 14px;background:#eaf6f6;color:#315c63;font-size:12px}.dev-banner b{border-radius:4px;padding:4px 6px;background:#d1e9e9;color:#125d68;font-size:10px}.tone-success{border-color:#bddfc9;background:#eef8f1;color:#366347}.tone-warning{border-color:#ead4aa;background:#fff8e8;color:#775b29}.summary-row{display:grid;grid-template-columns:repeat(3,minmax(110px,150px)) 1fr;align-items:center;gap:10px}.summary-row article,.workspace-card,.detail-card,.queue-card,.queue-list,.not-ready{border:1px solid var(--line);border-radius:11px;background:#fff;box-shadow:0 4px 14px #1c344009}.summary-row article{display:flex;flex-direction:column;gap:4px;padding:12px 14px;color:#687b89;font-size:11px}.summary-row article strong{color:#1d384b;font-size:21px}.summary-row small{justify-self:end;color:#86949e;font-size:10px}.workspace-card{overflow:hidden}.toolbar{align-items:end;padding:14px;border-bottom:1px solid var(--line)}.search-field{display:flex;min-width:200px;flex-direction:column;gap:5px;color:#617482;font-size:11px;font-weight:700}.search-field input,.form-body input,.form-body select,.form-body textarea{width:100%;min-width:0;border:1px solid #d2dde5;border-radius:7px;padding:8px 9px;background:#fff;color:#20384b;font:inherit;font-size:12px}.search-field input{height:35px}.actions{display:flex;flex-wrap:wrap;justify-content:flex-end;gap:6px}.table-wrap{overflow:auto;max-height:380px}table{width:100%;min-width:1300px;border-collapse:collapse;font-size:11px;white-space:nowrap}thead{position:sticky;top:0;z-index:1;background:#f2f6f8;color:#586c7b}th,td{padding:9px 8px;border-bottom:1px solid #e9eef2;text-align:left}th{font-size:10px}tbody tr{cursor:pointer}tbody tr:hover{background:#f7fbfc}tbody tr.active{background:#edf7f8}.check{width:32px;text-align:center}.check input,.check-field input{accent-color:#176d78}.mono{font-family:Consolas,'SFMono-Regular',monospace;font-size:10px}.job-no{color:#155f70;font-weight:750}.target{max-width:230px;overflow:hidden;text-overflow:ellipsis}.protocol-pill,.state-pill,.queue-pill{display:inline-flex;border-radius:999px;padding:4px 7px;font-size:9px;font-weight:750}.protocol-pill{background:#eaf2f6;color:#486779}.enabled{background:#e8f5ec;color:#34714a}.disabled{background:#f1f3f5;color:#71808b}.secret-mask{color:#71808b;letter-spacing:.12em}.empty{padding:36px;text-align:center;color:#84939e}.table-foot{display:flex;justify-content:space-between;gap:12px;padding:9px 14px;color:#84939e;font-size:10px}.lower-grid{display:grid;grid-template-columns:minmax(0,1.2fr) minmax(260px,.8fr);gap:14px}.detail-card,.queue-card,.queue-list{padding:15px}.detail-card h2,.queue-card h2,.queue-list h2{margin:2px 0;font-size:15px}.detail-list{display:grid;grid-template-columns:1fr 1fr;gap:0 14px;margin:10px 0}.detail-list div{padding:7px 0;border-bottom:1px solid #edf1f4}.detail-list dt{margin-bottom:3px;color:#7a8994;font-size:10px;font-weight:700}.detail-list dd{margin:0;font-size:11px;overflow-wrap:anywhere}.parameters h3,.form-body h3{margin:12px 0 7px;font-size:12px}.parameters>div{display:grid;grid-template-columns:1.2fr 1fr;gap:8px;border-top:1px solid #edf1f4;padding:5px 0;font-size:10px}.parameters code{color:#3e6072}.queue-pill{background:#edf2f5;color:#4a6576}.queue-pill.standby{background:#fff5df;color:#856324}.queue-pill.running{background:#e7f2fb;color:#2e668c}.queue-pill.pause{background:#f1edf9;color:#7053a0}.queue-card p{color:#637887;font-size:12px;line-height:1.6}.queue-secret,.queue-note,.form-note,.secret-hint{border-radius:7px;padding:9px 10px;background:#f3f6f8;color:#71818c;font-size:10px;line-height:1.55}.queue-note{margin-top:9px}.queue-items{display:flex;flex-direction:column;gap:7px;margin-top:10px}.queue-items article{display:grid;grid-template-columns:80px 1fr 1fr auto;align-items:center;gap:10px;border:1px solid #e7edf1;border-radius:8px;padding:9px;font-size:10px}.queue-items small{color:#82919c}.overlay{position:fixed;inset:0;z-index:60;display:grid;place-items:center;padding:18px;background:#11243288}.dialog{width:min(960px,100%);max-height:92vh;overflow:hidden;border-radius:13px;background:#fff;box-shadow:0 20px 65px #10233244}.compact-dialog{width:min(480px,100%)}.dialog-header{padding:17px 20px;border-bottom:1px solid var(--line)}.dialog-header h2{font-size:19px}.icon-button{width:32px;height:32px;font-size:21px;line-height:1}.form-body{max-height:calc(92vh - 130px);overflow:auto;padding:12px 20px}.form-body section{padding:4px 0 12px;border-bottom:1px solid #edf1f4}.form-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:9px 12px}.form-body label{display:flex;min-width:0;flex-direction:column;gap:5px;color:#5f7280;font-size:10px;font-weight:700}.form-body input,.form-body select{height:34px}.form-body input:disabled{background:#f2f4f5;color:#85939c}.check-field{display:flex!important;flex-direction:row!important;align-items:center;gap:7px!important}.check-field input{width:auto}.wide{grid-column:1/-1}.form-body textarea{resize:vertical}.parameter-grid{display:grid;grid-template-columns:repeat(5,minmax(0,1fr));gap:8px}.secret-hint{grid-column:1/-1;margin:0;background:#fff8e8;color:#7b602e}.dialog-footer{display:flex;justify-content:flex-end;gap:8px;padding:12px 20px 17px}.not-ready{margin:auto;padding:32px;max-width:500px}.not-ready h1{margin:5px 0}.not-ready p:not(.eyebrow){color:var(--muted)}
@media(max-width:1050px){.toolbar{align-items:stretch;flex-direction:column}.actions{justify-content:flex-start}.summary-row{grid-template-columns:repeat(3,1fr)}.summary-row small{grid-column:1/-1;justify-self:start}.lower-grid{grid-template-columns:1fr}.table-wrap{max-height:none}}
@media(max-width:680px){.b2b-page{padding:13px}.page-header{align-items:flex-start}.page-header h1{font-size:21px}.summary-row{grid-template-columns:1fr 1fr 1fr}.summary-row article{padding:9px}.actions .button{flex:1 0 auto}.table-foot{flex-direction:column;gap:5px}.detail-list{grid-template-columns:1fr}.queue-items article{grid-template-columns:70px 1fr}.queue-items article span:nth-of-type(2),.queue-items small{grid-column:2}.form-grid{grid-template-columns:1fr 1fr}.parameter-grid{grid-template-columns:1fr 1fr}.dialog-header{padding:14px}.form-body{padding:10px 14px}}
</style>
