<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type Frequency = 'OnlyOnce' | 'EveryYear' | 'EveryMonth' | 'EveryWeek' | 'EveryDay' | 'EveryHour' | 'Each10Min' | 'Each5Min' | 'Each3Min' | 'Each1Min' | 'UserDefine'
type EditorMode = 'add' | 'edit' | 'copy'
type QueueStatus = 'Standby' | 'Running' | 'Pause'
interface AutoRunJob {
  jobNo: string; jobName: string; serverName: string; enabled: boolean; frequency: Frequency
  runMin: string; runHour: string; runWeek: string; runDay: string; runMonth: string; runYear: string
  eachNSec: number | null; lastRunTime: string; emailAddress: string; memo: string
  creator: string; createDate: string; reviser: string; reviseDate: string
  parameters: string[]; parameterDescriptions: string[]
}
interface QueueItem { jobNo: string; jobName: string; serverName: string; status: QueueStatus; startTime: string }

const emit = defineEmits<{ close: [] }>()
const props = withDefaults(defineProps<{ developmentPreview?: boolean }>(), { developmentPreview: true })
const frequencyOptions: { value: Frequency; label: string }[] = [
  { value: 'OnlyOnce', label: '只執行一次' }, { value: 'EveryYear', label: '每年' },
  { value: 'EveryMonth', label: '每月' }, { value: 'EveryWeek', label: '每週' },
  { value: 'EveryDay', label: '每日' }, { value: 'EveryHour', label: '每小時' },
  { value: 'Each10Min', label: '每 10 分鐘' }, { value: 'Each5Min', label: '每 5 分鐘' },
  { value: 'Each3Min', label: '每 3 分鐘' }, { value: 'Each1Min', label: '每 1 分鐘' },
  { value: 'UserDefine', label: '自訂秒數' },
]
const jobCatalog = [
  { value: 'funDEV_ShiftSummary', label: 'DEV 班別彙總（合成）', descriptions: ['廠別代碼', '班別', '資料日期'] },
  { value: 'funDEV_QueueDigest', label: 'DEV 佇列摘要（合成）', descriptions: ['寄送群組', '資料範圍', '最多筆數'] },
  { value: 'funDEV_DashboardRefresh', label: 'DEV 看板快取更新（合成）', descriptions: ['看板代碼', '廠別代碼'] },
  { value: 'funDEV_ArchivePreview', label: 'DEV 歷程封存預覽（合成）', descriptions: ['保留天數', '資料類型'] },
]
const parameterSlots = Array.from({ length: 10 }, (_, index) => index)
const years = Array.from({ length: 111 }, (_, index) => 1990 + index)
const emptyParameters = () => Array.from({ length: 10 }, () => '')
function descriptionsFor(jobName: string): string[] {
  const found = jobCatalog.find((item) => item.value === jobName)
  return Array.from({ length: 10 }, (_, index) => found?.descriptions[index] ?? '')
}
const blankJob = (): AutoRunJob => ({
  jobNo: '', jobName: jobCatalog[0].value, serverName: '', enabled: true, frequency: 'EveryDay',
  runMin: '05', runHour: '07', runWeek: 'Monday', runDay: '01', runMonth: '01', runYear: '2026', eachNSec: null,
  lastRunTime: '', emailAddress: '', memo: '', creator: 'DEV.USER', createDate: '', reviser: '', reviseDate: '',
  parameters: emptyParameters(), parameterDescriptions: descriptionsFor(jobCatalog[0].value),
})
const jobs = ref<AutoRunJob[]>([
  { ...blankJob(), jobNo: 'DEV-AR-001', jobName: 'funDEV_ShiftSummary', serverName: 'DEV-WORKER-01', enabled: true,
    frequency: 'EveryDay', runMin: '05', runHour: '07', lastRunTime: '2026/12/02 07:05:12',
    emailAddress: 'ops-dev@example.test', memo: '合成班別摘要排程', createDate: '2026/11/18 09:20:00',
    parameters: ['F1', 'DAY', '昨日', '', '', '', '', '', '', ''], parameterDescriptions: descriptionsFor('funDEV_ShiftSummary') },
  { ...blankJob(), jobNo: 'DEV-AR-002', jobName: 'funDEV_QueueDigest', serverName: 'DEV-WORKER-02', enabled: true,
    frequency: 'Each10Min', lastRunTime: '2026/12/02 10:20:04', emailAddress: 'queue-dev@example.test',
    memo: '合成佇列摘要，不會寄送郵件', createDate: '2026/11/20 13:40:00',
    parameters: ['DEV-OPS', 'CURRENT', '50', '', '', '', '', '', '', ''], parameterDescriptions: descriptionsFor('funDEV_QueueDigest') },
  { ...blankJob(), jobNo: 'DEV-AR-003', jobName: 'funDEV_DashboardRefresh', serverName: 'DEV-WORKER-01', enabled: false,
    frequency: 'EveryWeek', runMin: '30', runHour: '06', runWeek: 'Monday', lastRunTime: '2026/11/30 06:30:00',
    memo: '停用中的合成看板更新', createDate: '2026/11/22 16:05:00', reviser: 'DEV.USER', reviseDate: '2026/11/29 10:12:00',
    parameters: ['OPS-BOARD', 'F1', '', '', '', '', '', '', '', ''], parameterDescriptions: descriptionsFor('funDEV_DashboardRefresh') },
  { ...blankJob(), jobNo: 'DEV-AR-004', jobName: 'funDEV_ArchivePreview', enabled: true, frequency: 'UserDefine',
    eachNSec: 90, memo: '自訂間隔示例；只模擬排程設定', createDate: '2026/11/25 11:10:00',
    parameters: ['30', 'DEV-LOG', '', '', '', '', '', '', '', ''], parameterDescriptions: descriptionsFor('funDEV_ArchivePreview') },
])
const queue = ref<QueueItem[]>([
  { jobNo: 'DEV-AR-002', jobName: 'funDEV_QueueDigest', serverName: 'DEV-WORKER-02', status: 'Pause', startTime: '2026/12/02 10:25:00' },
])
const searchText = ref('')
const selectedJobNos = ref<string[]>([])
const activeJobNo = ref('DEV-AR-001')
const editorOpen = ref(false)
const editorMode = ref<EditorMode>('add')
const editorJob = ref<AutoRunJob>(blankJob())
const editingOriginalJobNo = ref('')
watch(() => props.developmentPreview, (enabled) => {
  if (!enabled) { editorOpen.value = false; editingOriginalJobNo.value = '' }
}, { flush: 'sync' })
const notice = ref('DEV 合成資料只存在目前頁面；所有操作都不會呼叫 API、資料庫或工作服務。')
const noticeTone = ref<'info' | 'success' | 'warning'>('info')
const visibleJobs = computed(() => {
  const query = searchText.value.trim().toLowerCase()
  return query ? jobs.value.filter((job) => [job.jobNo, job.jobName, job.serverName, job.memo].some((value) => value.toLowerCase().includes(query))) : jobs.value
})
const activeJob = computed(() => jobs.value.find((job) => job.jobNo === activeJobNo.value) ?? null)
const enabledCount = computed(() => jobs.value.filter((job) => job.enabled).length)
const activeQueueCount = computed(() => queue.value.filter((item) => item.status === 'Standby' || item.status === 'Running').length)
const selectedJobs = computed(() => jobs.value.filter((job) => selectedJobNos.value.includes(job.jobNo)))
const canEditSelection = computed(() => selectedJobs.value.length === 1)
const allVisibleSelected = computed(() => visibleJobs.value.length > 0 && visibleJobs.value.every((job) => selectedJobNos.value.includes(job.jobNo)))
watch(visibleJobs, (items) => {
  const visibleIds = new Set(items.map((job) => job.jobNo))
  selectedJobNos.value = selectedJobNos.value.filter((jobNo) => visibleIds.has(jobNo))
  if (!visibleIds.has(activeJobNo.value) || (selectedJobNos.value.length > 0 && !selectedJobNos.value.includes(activeJobNo.value)))
    activeJobNo.value = selectedJobNos.value.at(-1) ?? ''
  if (editorOpen.value && editorMode.value === 'edit' && !selectedJobNos.value.includes(editingOriginalJobNo.value)) {
    editorOpen.value = false
    editingOriginalJobNo.value = ''
    showNotice('搜尋條件已改變，原排程不再選取；請重新選取後編輯。', 'warning')
  }
}, { flush: 'sync' })
watch(selectedJobNos, (ids) => {
  if (editorOpen.value && editorMode.value === 'edit' && !ids.includes(editingOriginalJobNo.value)) {
    editorOpen.value = false
    editingOriginalJobNo.value = ''
    showNotice('原排程不再選取；請重新選取後編輯。', 'warning')
  }
}, { flush: 'sync' })
const scheduleFields = computed(() => ({
  year: editorJob.value.frequency === 'OnlyOnce',
  month: ['OnlyOnce', 'EveryYear'].includes(editorJob.value.frequency),
  day: ['OnlyOnce', 'EveryYear', 'EveryMonth'].includes(editorJob.value.frequency),
  week: editorJob.value.frequency === 'EveryWeek',
  hour: ['OnlyOnce', 'EveryYear', 'EveryMonth', 'EveryWeek', 'EveryDay'].includes(editorJob.value.frequency),
  minute: ['OnlyOnce', 'EveryYear', 'EveryMonth', 'EveryWeek', 'EveryDay', 'EveryHour'].includes(editorJob.value.frequency),
  seconds: editorJob.value.frequency === 'UserDefine',
}))
function showNotice(message: string, tone: 'info' | 'success' | 'warning' = 'info'): void {
  notice.value = message; noticeTone.value = tone
}
function toggleSelection(jobNo: string): void {
  const removing = selectedJobNos.value.includes(jobNo)
  selectedJobNos.value = removing ? selectedJobNos.value.filter((item) => item !== jobNo) : [...selectedJobNos.value, jobNo]
  activeJobNo.value = removing ? (selectedJobNos.value.at(-1) ?? '') : jobNo
}
function activateJob(jobNo: string): void {
  activeJobNo.value = jobNo
  selectedJobNos.value = [jobNo]
}
function toggleAllVisible(): void {
  if (allVisibleSelected.value) {
    const visibleIds = new Set(visibleJobs.value.map((job) => job.jobNo))
    selectedJobNos.value = selectedJobNos.value.filter((jobNo) => !visibleIds.has(jobNo))
  } else selectedJobNos.value = Array.from(new Set([...selectedJobNos.value, ...visibleJobs.value.map((job) => job.jobNo)]))
  if (!selectedJobNos.value.includes(activeJobNo.value)) activeJobNo.value = selectedJobNos.value.at(-1) ?? ''
}
function nextJobNo(): string {
  let number = jobs.value.length + 1
  let candidate = 'DEV-AR-' + String(number).padStart(3, '0')
  while (jobs.value.some((job) => job.jobNo === candidate)) { number += 1; candidate = 'DEV-AR-' + String(number).padStart(3, '0') }
  return candidate
}
function openEditor(mode: EditorMode): void {
  if ((mode === 'edit' || mode === 'copy') && !canEditSelection.value) return
  editorMode.value = mode
  editingOriginalJobNo.value = mode === 'edit' ? selectedJobs.value[0].jobNo : ''
  if (mode === 'add') { editorJob.value = blankJob(); editorJob.value.jobNo = nextJobNo() }
  else {
    const source = selectedJobs.value[0]
    editorJob.value = { ...source, parameters: [...source.parameters], parameterDescriptions: [...source.parameterDescriptions] }
    if (mode === 'copy') editorJob.value.jobNo = nextJobNo()
  }
  editorOpen.value = true
}
function changeJobName(jobName: string): void {
  editorJob.value.jobName = jobName
  editorJob.value.parameterDescriptions = descriptionsFor(jobName)
}
function saveEditor(): void {
  const jobNo = editorJob.value.jobNo.trim()
  if (!jobNo) { showNotice('JobNo 為必填欄位。', 'warning'); return }
  if (!editorJob.value.jobName) { showNotice('請選擇 JobName。', 'warning'); return }
  if (editorJob.value.frequency === 'UserDefine' && (!Number.isInteger(editorJob.value.eachNSec) || Number(editorJob.value.eachNSec) <= 0)) {
    showNotice('自訂秒數必須是大於 0 的整數。', 'warning'); return
  }
  if (editorMode.value === 'edit' && (jobNo !== editingOriginalJobNo.value || !selectedJobNos.value.includes(editingOriginalJobNo.value) || !visibleJobs.value.some((job) => job.jobNo === editingOriginalJobNo.value))) {
    showNotice('原始排程已變更或不存在，請重新選取。', 'warning'); return
  }
  if (jobs.value.some((job) => job.jobNo === jobNo && (editorMode.value !== 'edit' || job.jobNo !== editingOriginalJobNo.value))) {
    showNotice('JobNo 已存在，請使用不同的編號。', 'warning'); return
  }
  const timestamp = new Date().toLocaleString('zh-TW', { hour12: false }).replaceAll('/', '-')
  const updated: AutoRunJob = {
    ...editorJob.value, jobNo, serverName: editorJob.value.serverName.trim().toUpperCase(),
    createDate: editorMode.value === 'edit' ? editorJob.value.createDate : timestamp,
    creator: editorMode.value === 'edit' ? editorJob.value.creator : 'DEV.USER',
    reviser: editorMode.value === 'edit' ? 'DEV.USER' : '',
    reviseDate: editorMode.value === 'edit' ? timestamp : '',
    lastRunTime: editorMode.value === 'add' ? '' : editorJob.value.lastRunTime,
    parameters: [...editorJob.value.parameters], parameterDescriptions: descriptionsFor(editorJob.value.jobName),
  }
  if (editorMode.value === 'edit') {
    jobs.value = jobs.value.map((job) => job.jobNo === editingOriginalJobNo.value ? updated : job)
    showNotice('已在本頁更新合成排程設定。', 'success')
  } else {
    jobs.value = [updated, ...jobs.value]
    showNotice(editorMode.value === 'copy' ? '已複製為新的合成排程。' : '已新增合成排程。', 'success')
  }
  if (visibleJobs.value.some((job) => job.jobNo === updated.jobNo)) {
    activeJobNo.value = updated.jobNo
    selectedJobNos.value = [updated.jobNo]
  } else {
    activeJobNo.value = ''
    selectedJobNos.value = []
    showNotice(notice.value + ' 此排程不符合目前搜尋條件。', 'success')
  }
  editorOpen.value = false
}
function deleteSelected(): void {
  if (!selectedJobs.value.length) return
  const names = selectedJobs.value.map((job) => job.jobNo).join('、')
  if (!window.confirm('刪除選取的排程設定 ' + names + '？DEV 佇列項目會保留，以呈現原始來源未同步刪除佇列的行為。')) return
  const removed = new Set(selectedJobNos.value)
  jobs.value = jobs.value.filter((job) => !removed.has(job.jobNo))
  selectedJobNos.value = []; activeJobNo.value = ''
  showNotice('已移除合成排程主檔；既有合成佇列保持原樣。', 'success')
}
function toggleEnabled(): void {
  if (!canEditSelection.value) return
  const target = selectedJobs.value[0].jobNo
  jobs.value = jobs.value.map((job) => job.jobNo === target
    ? { ...job, enabled: !job.enabled, reviser: 'DEV.USER', reviseDate: new Date().toLocaleString('zh-TW', { hour12: false }) } : job)
  showNotice(activeJob.value?.enabled ? '已在 DEV 模擬啟用排程。' : '已在 DEV 模擬停用排程。', 'success')
}
function runSelected(): void {
  if (!canEditSelection.value) return
  const selected = selectedJobs.value[0]
  const existing = queue.value.find((item) => item.jobNo === selected.jobNo)
  if (existing?.status === 'Running' || existing?.status === 'Standby') {
    showNotice('此 Job 已在執行或等待中，模擬不會重複加入佇列。', 'warning'); return
  }
  if (existing?.status === 'Pause') {
    if (!window.confirm('此 Job 目前為 Pause；要在 DEV 佇列中模擬恢復為 Running 嗎？不會執行實際工作。')) return
    existing.status = 'Running'; showNotice('已將合成佇列狀態改為 Running；沒有啟動實際工作。', 'success'); return
  }
  queue.value = [{ jobNo: selected.jobNo, jobName: selected.jobName,
    serverName: selected.serverName || 'DEV-WORKER-AUTO', status: 'Standby',
    startTime: new Date().toLocaleString('zh-TW', { hour12: false }) }, ...queue.value]
  showNotice('已建立合成 Standby 佇列項目；未呼叫 worker、API、資料庫或工作 DLL。', 'success')
}
function setQueueStatus(item: QueueItem, status: QueueStatus): void {
  item.status = status; showNotice('已在記憶體中將 ' + item.jobNo + ' 佇列狀態設為 ' + status + '。', 'success')
}
function frequencyLabel(frequency: Frequency): string { return frequencyOptions.find((item) => item.value === frequency)?.label ?? frequency }
function scheduleSummary(job: AutoRunJob): string {
  switch (job.frequency) {
    case 'OnlyOnce': return job.runYear + '/' + job.runMonth + '/' + job.runDay + ' ' + job.runHour + ':' + job.runMin
    case 'EveryYear': return '每年 ' + job.runMonth + '/' + job.runDay + ' ' + job.runHour + ':' + job.runMin
    case 'EveryMonth': return '每月 ' + job.runDay + ' 日 ' + job.runHour + ':' + job.runMin
    case 'EveryWeek': return '每週' + job.runWeek + ' ' + job.runHour + ':' + job.runMin
    case 'EveryDay': return '每日 ' + job.runHour + ':' + job.runMin
    case 'EveryHour': return '每小時第 ' + job.runMin + ' 分鐘'
    case 'UserDefine': return '每 ' + (job.eachNSec ?? '—') + ' 秒'
    default: return frequencyLabel(job.frequency)
  }
}
function queueForJob(jobNo: string): QueueItem | undefined { return queue.value.find((item) => item.jobNo === jobNo) }
</script>

<template>
  <section class="autorun-page">
    <template v-if="props.developmentPreview">
      <header class="page-header">
        <div><p class="eyebrow">AUTORUN / AT101 · DEVELOPMENT PREVIEW</p><h1>排程設定</h1><p class="page-subtitle">管理合成 AutoRun Job、排程頻率與手動佇列狀態</p></div>
        <button class="close-button" type="button" @click="emit('close')">返回</button>
      </header>
      <div class="dev-banner" :class="'tone-' + noticeTone" role="status"><span class="banner-mark">DEV</span><span>{{ notice }}</span></div>
      <section class="summary-grid" aria-label="排程摘要">
        <article class="summary-card"><span class="summary-label">排程總數</span><strong>{{ jobs.length }}</strong><small>目前頁面的合成 Job</small></article>
        <article class="summary-card"><span class="summary-label">啟用中</span><strong>{{ enabledCount }}</strong><small>啟用狀態只在記憶體中切換</small></article>
        <article class="summary-card"><span class="summary-label">執行佇列</span><strong>{{ activeQueueCount }}</strong><small>Standby 或 Running 的合成項目</small></article>
      </section>
      <section class="workspace-card">
        <div class="toolbar">
          <label class="search-box"><span>搜尋 JobNo、JobName、Server 或備註</span><input v-model="searchText" type="search" placeholder="輸入關鍵字…" /></label>
          <div class="toolbar-actions">
            <button class="button button-primary" type="button" @click="openEditor('add')">＋ 新增</button>
            <button class="button" type="button" :disabled="!canEditSelection" @click="openEditor('edit')">編輯</button>
            <button class="button" type="button" :disabled="!canEditSelection" @click="openEditor('copy')">複製</button>
            <button class="button button-danger" type="button" :disabled="!selectedJobs.length" @click="deleteSelected">刪除</button>
            <button class="button" type="button" :disabled="!canEditSelection" @click="toggleEnabled">{{ activeJob?.enabled ? '停用' : '啟用' }}</button>
            <button class="button button-run" type="button" :disabled="!canEditSelection" @click="runSelected">手動排程</button>
          </div>
        </div>
        <div class="selection-hint"><span>已選取 {{ selectedJobs.length }} 筆</span><span>選取一列後可編輯、複製、啟停或模擬手動排程；可多選刪除。</span></div>
        <div class="table-wrap"><table class="jobs-table">
          <thead><tr><th class="check-cell"><input aria-label="全選目前結果" type="checkbox" :checked="allVisibleSelected" @change="toggleAllVisible" /></th><th>JobNo</th><th>JobName</th><th>ServerName</th><th>排程頻率</th><th>啟用</th><th>LastRunTime</th><th>佇列狀態</th><th>Memo</th></tr></thead>
          <tbody>
            <tr v-for="job in visibleJobs" :key="job.jobNo" :class="{ selected: activeJobNo === job.jobNo, checked: selectedJobNos.includes(job.jobNo) }" @click="activateJob(job.jobNo)">
              <td class="check-cell" @click.stop><input :aria-label="'選取 ' + job.jobNo" type="checkbox" :checked="selectedJobNos.includes(job.jobNo)" @change="toggleSelection(job.jobNo)" /></td>
              <td class="mono job-no">{{ job.jobNo }}</td>
              <td><strong>{{ jobCatalog.find((item) => item.value === job.jobName)?.label ?? job.jobName }}</strong><small class="subvalue mono">{{ job.jobName }}</small></td>
              <td class="mono">{{ job.serverName || '—' }}</td>
              <td><span class="frequency-pill">{{ frequencyLabel(job.frequency) }}</span><small class="subvalue">{{ scheduleSummary(job) }}</small></td>
              <td><span class="state-pill" :class="job.enabled ? 'state-enabled' : 'state-disabled'">{{ job.enabled ? '啟用' : '停用' }}</span></td>
              <td class="date-cell">{{ job.lastRunTime || '—' }}</td>
              <td><span v-if="queueForJob(job.jobNo)" class="state-pill" :class="'queue-' + queueForJob(job.jobNo)?.status.toLowerCase()">{{ queueForJob(job.jobNo)?.status }}</span><span v-else class="muted">—</span></td>
              <td class="memo-cell">{{ job.memo || '—' }}</td>
            </tr>
            <tr v-if="!visibleJobs.length"><td colspan="9" class="empty-row">沒有符合條件的合成排程。</td></tr>
          </tbody>
        </table></div>
      </section>
      <section class="lower-grid">
        <article class="detail-card">
          <div class="section-heading"><div><p class="eyebrow">SELECTED JOB</p><h2>{{ activeJob?.jobNo ?? '尚未選取' }}</h2></div><span v-if="activeJob" class="state-pill" :class="activeJob.enabled ? 'state-enabled' : 'state-disabled'">{{ activeJob.enabled ? '啟用' : '停用' }}</span></div>
          <template v-if="activeJob">
            <dl class="detail-grid">
              <div><dt>JobName</dt><dd class="mono">{{ activeJob.jobName }}</dd></div><div><dt>執行排程</dt><dd>{{ scheduleSummary(activeJob) }}</dd></div>
              <div><dt>ServerName</dt><dd>{{ activeJob.serverName || '自動選擇' }}</dd></div><div><dt>EmailAddress</dt><dd>{{ activeJob.emailAddress || '—' }}</dd></div>
              <div><dt>建立者／時間</dt><dd>{{ activeJob.creator }} · {{ activeJob.createDate }}</dd></div><div><dt>修改者／時間</dt><dd>{{ activeJob.reviser || '—' }}<span v-if="activeJob.reviseDate"> · {{ activeJob.reviseDate }}</span></dd></div>
            </dl>
            <div class="parameter-preview"><h3>參數預覽</h3><div class="parameter-list"><div v-for="index in parameterSlots" :key="index" class="parameter-item"><span>{{ activeJob.parameterDescriptions[index] || 'Parameter ' + String(index + 1).padStart(2, '0') }}</span><code>{{ activeJob.parameters[index] || '—' }}</code></div></div></div>
            <p class="memo-note">{{ activeJob.memo || '沒有備註。' }}</p>
          </template><p v-else class="empty-copy">請從上方選擇一筆排程。</p>
        </article>
        <article class="queue-card">
          <div class="section-heading"><div><p class="eyebrow">DEV QUEUE SIMULATION</p><h2>手動佇列</h2></div><span class="queue-count">{{ queue.length }} 筆</span></div>
          <p class="queue-description">原始按鈕只寫入 AutoRun Queue 或把 Pause 改為 Running；此處只模擬狀態，不啟動工作服務。</p>
          <div v-if="queue.length" class="queue-list"><div v-for="item in queue" :key="item.jobNo" class="queue-item">
            <div class="queue-item-main"><strong class="mono">{{ item.jobNo }}</strong><span class="state-pill" :class="'queue-' + item.status.toLowerCase()">{{ item.status }}</span></div>
            <span class="queue-name mono">{{ item.jobName }}</span><span class="queue-meta">{{ item.serverName }} · {{ item.startTime }}</span>
            <div class="queue-actions"><button type="button" @click="setQueueStatus(item, item.status === 'Pause' ? 'Running' : 'Pause')">{{ item.status === 'Pause' ? '恢復' : '暫停' }}</button></div>
          </div></div><p v-else class="empty-copy">目前沒有合成佇列項目。</p>
        </article>
      </section>
    </template>
    <div v-else class="not-ready-card"><p class="eyebrow">AT101 · API NOT CONNECTED</p><h1>排程設定</h1><p>此頁目前只有公司端 DEV 假資料交付。正式 API 尚未接通，因此不顯示或修改資料。</p><button class="button" type="button" @click="emit('close')">返回</button></div>

    <div v-if="props.developmentPreview && editorOpen" class="modal-backdrop" @click.self="editorOpen = false">
      <form class="job-editor" @submit.prevent="saveEditor">
        <header class="editor-header"><div><p class="eyebrow">{{ editorMode === 'edit' ? 'EDIT JOB' : editorMode === 'copy' ? 'COPY JOB' : 'NEW JOB' }} · DEV ONLY</p><h2>{{ editorMode === 'edit' ? '編輯排程' : editorMode === 'copy' ? '複製排程' : '新增排程' }}</h2></div><button class="icon-close" type="button" aria-label="關閉" @click="editorOpen = false">×</button></header>
        <div class="editor-body">
          <div class="form-grid">
            <label>JobNo <em>*</em><input v-model="editorJob.jobNo" :disabled="editorMode === 'edit'" required maxlength="40" autocomplete="off" /></label>
            <label>JobName <em>*</em><select :value="editorJob.jobName" required @change="changeJobName(($event.target as HTMLSelectElement).value)"><option v-for="item in jobCatalog" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
            <label>排程頻率 <select v-model="editorJob.frequency"><option v-for="item in frequencyOptions" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
            <label class="checkbox-label"><input v-model="editorJob.enabled" type="checkbox" />啟用排程</label>
            <label v-if="scheduleFields.year">年份 <select v-model="editorJob.runYear"><option v-for="year in years" :key="year" :value="String(year)">{{ year }}</option></select></label>
            <label v-if="scheduleFields.month">月份 <select v-model="editorJob.runMonth"><option v-for="month in 12" :key="month" :value="String(month).padStart(2, '0')">{{ String(month).padStart(2, '0') }}</option></select></label>
            <label v-if="scheduleFields.day">日期 <select v-model="editorJob.runDay"><option v-for="day in 31" :key="day" :value="String(day).padStart(2, '0')">{{ String(day).padStart(2, '0') }}</option><option value="EndDay">月底</option></select></label>
            <label v-if="scheduleFields.week">星期 <select v-model="editorJob.runWeek"><option v-for="day in ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday']" :key="day" :value="day">{{ day }}</option></select></label>
            <label v-if="scheduleFields.hour">小時 <select v-model="editorJob.runHour"><option v-for="hour in 24" :key="hour" :value="String(hour - 1).padStart(2, '0')">{{ String(hour - 1).padStart(2, '0') }}</option></select></label>
            <label v-if="scheduleFields.minute">分鐘 <select v-model="editorJob.runMin"><option v-for="minute in 60" :key="minute" :value="String(minute - 1).padStart(2, '0')">{{ String(minute - 1).padStart(2, '0') }}</option></select></label>
            <label v-if="scheduleFields.seconds">間隔秒數 <input v-model.number="editorJob.eachNSec" type="number" min="1" step="1" required /></label>
            <label>ServerName<input v-model="editorJob.serverName" maxlength="100" placeholder="留白由 worker 選擇" /></label>
            <label>EmailAddress<input v-model="editorJob.emailAddress" maxlength="200" type="text" placeholder="選填" /></label>
            <label class="full-width">Memo<input v-model="editorJob.memo" maxlength="500" /></label>
          </div>
          <section class="parameter-editor"><div class="parameter-heading"><h3>Job 參數</h3><p>合成 Job 最多顯示 10 個參數；實際欄位說明由原生 AutoRun library 提供。</p></div>
            <div class="parameter-fields"><label v-for="index in parameterSlots" :key="index"><span>{{ String(index + 1).padStart(2, '0') }} · {{ editorJob.parameterDescriptions[index] || '未使用' }}</span><input v-model="editorJob.parameters[index]" :disabled="!editorJob.parameterDescriptions[index]" :placeholder="editorJob.parameterDescriptions[index] ? '參數值' : '此合成 Job 未使用'" /></label></div>
          </section>
        </div>
        <footer class="editor-footer"><button class="button" type="button" @click="editorOpen = false">取消</button><button class="button button-primary" type="submit">{{ editorMode === 'edit' ? '儲存修改' : '建立排程' }}</button></footer>
      </form>
    </div>
  </section>
</template>

<style scoped>
.autorun-page{display:flex;flex-direction:column;gap:18px;min-height:100%;padding:24px 28px 32px;color:#182535;background:#f3f6fa}
.page-header,.section-heading,.toolbar,.toolbar-actions,.selection-hint,.editor-header,.editor-footer,.parameter-heading,.queue-item-main,.queue-actions{display:flex;align-items:center}
.page-header,.section-heading,.editor-header{justify-content:space-between}.page-header h1,.not-ready-card h1{margin:3px 0 5px;font-size:28px;letter-spacing:-.025em}.page-subtitle,.queue-description{margin:0;color:#66758a;font-size:13px}
.eyebrow{margin:0;color:#687d98;font-size:10px;font-weight:800;letter-spacing:.13em}.close-button,.icon-close{border:1px solid #d8e0eb;color:#40516a;background:#fff;cursor:pointer}.close-button{padding:8px 14px;border-radius:9px;font-weight:700}.icon-close{width:32px;height:32px;border-radius:50%;font-size:20px}
.dev-banner{display:flex;align-items:center;gap:11px;padding:12px 14px;border:1px solid #c9ddf4;border-radius:11px;color:#285074;background:#eaf4ff;font-size:12px}.dev-banner.tone-success{border-color:#b9e2d0;color:#1f6448;background:#ebf8f1}.dev-banner.tone-warning{border-color:#f0d4a3;color:#7a5414;background:#fff8e8}.banner-mark{padding:4px 7px;border-radius:5px;color:#fff;background:#3877b8;font-size:9px;font-weight:900}
.summary-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:12px}.summary-card,.workspace-card,.detail-card,.queue-card{border:1px solid #e1e7ef;border-radius:13px;background:#fff;box-shadow:0 4px 16px rgb(27 53 83 / 4%)}.summary-card{display:grid;grid-template-columns:1fr auto;align-items:center;gap:5px 10px;padding:14px 17px}.summary-label{color:#63758d;font-size:11px;font-weight:700}.summary-card strong{grid-column:2;grid-row:1/span 2;color:#1f3d5b;font-size:28px;font-variant-numeric:tabular-nums}.summary-card small{color:#8a98a9;font-size:10px}
.workspace-card{overflow:hidden}.toolbar{justify-content:space-between;gap:18px;padding:16px 17px 13px}.search-box{display:grid;gap:5px;width:min(310px,100%);color:#728199;font-size:10px;font-weight:700}.search-box input,.form-grid input,.form-grid select,.parameter-fields input{min-width:0;padding:8px 10px;border:1px solid #d9e1eb;border-radius:8px;color:#26384d;background:#fff;font:inherit;font-size:12px;outline:none}.search-box input:focus,.form-grid input:focus,.form-grid select:focus,.parameter-fields input:focus{border-color:#6b9dd0;box-shadow:0 0 0 3px rgb(79 139 199 / 13%)}
.toolbar-actions{flex-wrap:wrap;justify-content:flex-end;gap:7px}.button{padding:8px 11px;border:1px solid #d5dee9;border-radius:8px;color:#344963;background:#fff;font:inherit;font-size:11px;font-weight:750;cursor:pointer;transition:background .15s ease,border-color .15s ease,transform .15s ease}.button:hover:not(:disabled),.close-button:hover{border-color:#a8bed6;background:#f6f9fc}.button:active:not(:disabled){transform:translateY(1px)}.button:disabled{cursor:not-allowed;opacity:.42}.button-primary{border-color:#2d6fae;color:#fff;background:#2d6fae}.button-primary:hover:not(:disabled){border-color:#245c91;background:#245c91}.button-danger{color:#9b4350}.button-run{border-color:#bdd7c8;color:#286344;background:#f2faf5}
.selection-hint{justify-content:space-between;gap:12px;padding:0 18px 11px;color:#8996a7;font-size:10px}.selection-hint span:first-child{color:#52667e;font-weight:800}.table-wrap{overflow:auto;border-top:1px solid #e9edf3}.jobs-table{width:100%;min-width:1050px;border-collapse:collapse;text-align:left}.jobs-table th{position:sticky;top:0;z-index:1;padding:10px 11px;color:#75849a;background:#f8fafc;font-size:9px;font-weight:800;letter-spacing:.04em;white-space:nowrap}.jobs-table td{padding:11px;border-top:1px solid #eff2f6;color:#35465c;font-size:11px;vertical-align:middle}.jobs-table tbody tr{cursor:pointer;transition:background .12s ease}.jobs-table tbody tr:hover{background:#f8fbff}.jobs-table tbody tr.selected{background:#edf5fd}.jobs-table tbody tr.checked{box-shadow:inset 3px 0 #4387c2}.jobs-table input[type=checkbox]{width:14px;height:14px;accent-color:#397eb8;cursor:pointer}.check-cell{width:34px;text-align:center}.mono,code{font-family:ui-monospace,SFMono-Regular,Menlo,Consolas,monospace;font-size:10px}.job-no{color:#2c5d89!important;font-weight:800;white-space:nowrap}.subvalue{display:block;margin-top:3px;color:#8291a3;font-size:9px}.frequency-pill,.state-pill,.queue-count{display:inline-flex;align-items:center;border-radius:99px;font-size:9px;font-weight:800;white-space:nowrap}.frequency-pill{padding:4px 7px;color:#436686;background:#eef4fa}.state-pill{padding:4px 8px}.state-enabled{color:#26734d;background:#e8f7ef}.state-disabled{color:#7a8593;background:#f0f2f5}.queue-standby{color:#8a5e17;background:#fff4dc}.queue-running{color:#28649a;background:#e6f2ff}.queue-pause{color:#80539a;background:#f5eafa}.date-cell{white-space:nowrap;font-variant-numeric:tabular-nums}.memo-cell{max-width:170px;color:#748297!important;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.muted{color:#a0abba}.empty-row{padding:32px!important;color:#8996a7!important;text-align:center}
.lower-grid{display:grid;grid-template-columns:minmax(0,1.15fr) minmax(280px,.85fr);gap:14px}.detail-card,.queue-card{padding:17px}.section-heading{gap:12px}.section-heading h2{margin:4px 0 0;color:#233b55;font-size:16px}.detail-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:13px 18px;margin:18px 0}.detail-grid div{min-width:0}.detail-grid dt{margin-bottom:4px;color:#8995a5;font-size:9px;font-weight:800;text-transform:uppercase}.detail-grid dd{margin:0;color:#33465e;font-size:11px;overflow-wrap:anywhere}.parameter-preview{padding-top:12px;border-top:1px solid #edf0f4}.parameter-preview h3,.parameter-heading h3{margin:0;color:#384d65;font-size:11px}.parameter-list{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:5px 12px;margin-top:9px}.parameter-item{display:flex;justify-content:space-between;gap:8px;padding:5px 0;border-bottom:1px dashed #e9edf2;color:#78879a;font-size:9px}.parameter-item code{color:#3c5874;text-align:right;overflow-wrap:anywhere}.memo-note{margin:12px 0 0;color:#748297;font-size:10px}.queue-count{padding:5px 8px;color:#536f8a;background:#edf3f8}.queue-description{margin:10px 0 13px;font-size:10px;line-height:1.6}.queue-list{display:grid;gap:9px;max-height:300px;overflow:auto}.queue-item{padding:11px;border:1px solid #e7edf3;border-radius:10px;background:#fbfcfe}.queue-item-main{justify-content:space-between;gap:10px}.queue-name,.queue-meta{display:block;margin-top:6px;color:#64758a;font-size:9px}.queue-meta{color:#97a2b0}.queue-actions{justify-content:flex-end;margin-top:8px}.queue-actions button{padding:4px 8px;border:1px solid #dbe4ed;border-radius:6px;color:#4e627a;background:#fff;font-size:9px;cursor:pointer}.empty-copy{margin:20px 0 4px;color:#929dad;font-size:11px;text-align:center}
.modal-backdrop{position:fixed;inset:0;z-index:1500;display:grid;place-items:center;padding:22px;background:rgb(16 28 42 / 48%)}.job-editor{display:flex;flex-direction:column;width:min(850px,100%);max-height:min(92vh,940px);overflow:hidden;border:1px solid #dce4ed;border-radius:16px;background:#fff;box-shadow:0 28px 80px rgb(10 26 43 / 28%)}.editor-header,.editor-footer{flex:none;padding:16px 20px}.editor-header{border-bottom:1px solid #edf1f5}.editor-header h2{margin:4px 0 0;color:#223951;font-size:18px}.editor-body{overflow:auto;padding:18px 20px 22px}.form-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:12px}.form-grid label{display:grid;align-content:start;gap:6px;color:#65758a;font-size:10px;font-weight:800}.form-grid label em{color:#bc4f53;font-style:normal}.form-grid .full-width{grid-column:1/-1}.form-grid .checkbox-label{display:flex;align-items:center;gap:8px;align-self:end;min-height:34px}.checkbox-label input{width:15px;height:15px;accent-color:#397eb8}
.parameter-editor{margin-top:20px;padding-top:14px;border-top:1px solid #edf1f5}.parameter-heading{justify-content:space-between;gap:12px;margin-bottom:10px}.parameter-heading p{margin:0;color:#91a0b1;font-size:9px}.parameter-fields{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:9px 12px}.parameter-fields label{display:grid;gap:5px;color:#66768b;font-size:9px;font-weight:700}.parameter-fields input:disabled{color:#a3adba;background:#f5f7fa}.editor-footer{justify-content:flex-end;gap:8px;border-top:1px solid #edf1f5;background:#fbfcfe}.not-ready-card{max-width:620px;margin:12vh auto;padding:28px;border:1px solid #e1e7ef;border-radius:14px;background:#fff;box-shadow:0 8px 30px rgb(27 53 83 / 7%)}.not-ready-card p:not(.eyebrow){margin:8px 0 18px;color:#66758a;font-size:13px;line-height:1.7}
@media(max-width:980px){.toolbar{align-items:flex-start;flex-direction:column}.toolbar-actions{justify-content:flex-start}.lower-grid{grid-template-columns:1fr}}
@media(max-width:640px){.autorun-page{padding:18px 12px 24px}.page-header{align-items:flex-start;gap:12px}.page-header h1{font-size:23px}.summary-grid{grid-template-columns:1fr}.selection-hint{align-items:flex-start;flex-direction:column}.detail-grid,.parameter-list,.form-grid,.parameter-fields{grid-template-columns:1fr}.parameter-heading{align-items:flex-start;flex-direction:column}}
</style>
