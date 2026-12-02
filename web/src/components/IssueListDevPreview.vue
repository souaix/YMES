<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type Action = 0 | 1 | 2
type NodeNoType = 0 | 1
type Resolution = 0 | 1 | -1
type StepMode = 'add' | 'edit' | 'copy'
type WorkflowStep = { id: string; jobSerialNo: number; nodeNoType: NodeNoType; nodeNo: string; description: string; limitTime: number; timeUpAction: Action; hurryTime: number; allowChange: 0 | 1; webUrl: string; formName: string; checkInDate: string }
type HistoryEntry = { id: string; userNo: string; groupNo: string; state: Resolution; issueDate: string; description: string; actionFrom: 0 | 1 }
type Attachment = { docFileName: string; docFilePath: string; docSerialNo: number; description: string }
type Issue = { issueMasterNo: string; issueNo: string; jobNo: string; issueSubject: string; securityLevel: number; priority: number; limitTime: number; hurryTime: number; timeUpAction: Action; creator: string; createDate: string; description: string; status: Resolution; steps: WorkflowStep[]; history: HistoryEntry[]; attachments: Attachment[] }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo.trim()))
const userNo = computed(() => props.currentUserNo.trim())
const fixtureDate = '2026-12-03'
const groupOptions = ['QUALITY_REVIEW', 'LAB_REVIEW', 'ENGINEERING_REVIEW', 'PRODUCTION_LEAD', 'FINANCE_REVIEW', 'SHIFT_MANAGER']
const functionOptions = ['DEV_QC_RELEASE', 'DEV_ECN_APPROVAL', 'DEV_SCRAP_APPROVAL', 'DEV_MO_HOLD_RELEASE']
const formOptions = ['frmWFQualityReview', 'frmWFLabReview', 'frmWFQualityRelease', 'frmWFEngineeringReview', 'frmWFEcnApproval']
const userGroupNos = ['QUALITY_REVIEW', 'LAB_REVIEW', 'PRODUCTION_LEAD']
let stepId = 60
let historyId = 30
const nextStepId = () => `issue-step-${stepId++}`
const nextHistoryId = () => `issue-history-${historyId++}`
function nowText(): string { return `${fixtureDate} ${new Date().toLocaleTimeString('zh-TW', { hour12: false })}` }

const initialIssues = (): Issue[] => [
  {
    issueMasterNo: 'DEV-IU-26001', issueNo: 'DEV_WO_RELEASE', jobNo: 'QUALITY_RELEASE', issueSubject: '工單 MO26120101 放行簽核', securityLevel: 1, priority: 1, limitTime: 24, hurryTime: 4, timeUpAction: 0,
    creator: 'DEV02', createDate: `${fixtureDate} 08:30:00`, description: '試產首批完成終檢，請確認品質紀錄。', status: -1,
    steps: [
      { id: 'issue-step-1', jobSerialNo: 1, nodeNoType: 0, nodeNo: 'QUALITY_REVIEW', description: '品質審查', limitTime: 8, timeUpAction: 0, hurryTime: 2, allowChange: 1, webUrl: '/dev/quality/MO26120101', formName: 'frmWFQualityReview', checkInDate: `${fixtureDate} 09:10:00` },
      { id: 'issue-step-2', jobSerialNo: 1, nodeNoType: 0, nodeNo: 'LAB_REVIEW', description: '實驗室報告確認', limitTime: 8, timeUpAction: 0, hurryTime: 2, allowChange: 0, webUrl: '', formName: 'frmWFLabReview', checkInDate: `${fixtureDate} 09:10:00` },
      { id: 'issue-step-3', jobSerialNo: 2, nodeNoType: 0, nodeNo: 'PRODUCTION_LEAD', description: '生產主管放行', limitTime: 16, timeUpAction: 2, hurryTime: 0, allowChange: 0, webUrl: '', formName: 'frmWFQualityRelease', checkInDate: '' },
    ],
    history: [{ id: 'issue-history-1', userNo: 'DEV04', groupNo: 'REQUESTER', state: -1, issueDate: `${fixtureDate} 08:30:00`, description: '已送出簽核申請。', actionFrom: 0 }],
    attachments: [{ docFileName: 'FinalInspection.pdf', docFilePath: '\\dev-files\\quality\\', docSerialNo: 1, description: '終檢報告（DEV 合成）' }, { docFileName: 'LotPhoto.zip', docFilePath: '\\dev-files\\quality\\', docSerialNo: 2, description: '批次照片（DEV 合成）' }],
  },
  {
    issueMasterNo: 'DEV-IU-26002', issueNo: 'DEV_ECN_CHANGE', jobNo: 'ENGINEERING_CHANGE', issueSubject: 'ECN EC-260118 變更核准', securityLevel: 2, priority: 2, limitTime: 12, hurryTime: 2, timeUpAction: 1,
    creator: 'DEV03', createDate: `${fixtureDate} 10:12:00`, description: '新增替代材料，請確認影響評估。', status: -1,
    steps: [
      { id: 'issue-step-4', jobSerialNo: 1, nodeNoType: 0, nodeNo: 'ENGINEERING_REVIEW', description: '工程評估', limitTime: 4, timeUpAction: 0, hurryTime: 1, allowChange: 0, webUrl: '', formName: 'frmWFEngineeringReview', checkInDate: `${fixtureDate} 10:15:00` },
      { id: 'issue-step-5', jobSerialNo: 2, nodeNoType: 0, nodeNo: 'PRODUCTION_LEAD', description: '產線可行性確認', limitTime: 8, timeUpAction: 1, hurryTime: 2, allowChange: 0, webUrl: '', formName: 'frmWFEcnApproval', checkInDate: '' },
    ],
    history: [{ id: 'issue-history-2', userNo: 'DEV03', groupNo: 'REQUESTER', state: -1, issueDate: `${fixtureDate} 10:12:00`, description: '請核准 ECN。', actionFrom: 0 }],
    attachments: [{ docFileName: 'ImpactReview.xlsx', docFilePath: '\\dev-files\\ecn\\', docSerialNo: 1, description: '工程影響評估（DEV 合成）' }],
  },
]
const issues = ref<Issue[]>(initialIssues())

type WorkItem = { id: string; issue: Issue; step: WorkflowStep }
const workItems = computed<WorkItem[]>(() => {
  const result: WorkItem[] = []
  for (const issue of issues.value) {
    if (issue.status !== -1 || !issue.steps.length) continue
    const currentSerial = Math.min(...issue.steps.map((step) => step.jobSerialNo))
    for (const step of issue.steps) {
      if (step.jobSerialNo !== currentSerial || step.nodeNoType !== 0 || !userGroupNos.includes(step.nodeNo)) continue
      result.push({ id: `${issue.issueMasterNo}:${step.id}`, issue, step })
    }
  }
  return result.sort((a, b) => a.issue.priority - b.issue.priority || a.issue.createDate.localeCompare(b.issue.createDate) || a.step.nodeNo.localeCompare(b.step.nodeNo))
})
const activeWorkId = ref('DEV-IU-26001:issue-step-1')
const activeWork = computed(() => workItems.value.find((item) => item.id === activeWorkId.value) ?? null)
const timeActionLabel = (action: number | null) => action === 0 ? 'Approve' : action === 1 ? 'Reject' : action === 2 ? 'No Action' : '—'
const nodeTypeLabel = (type: NodeNoType) => type === 0 ? '簽核群組' : '簽核功能'
const allowChangeLabel = (value: number) => value === 1 ? 'Allow' : 'Not Allow'
const notice = ref('DEV 合成資料；依登入者的直接簽核群組篩選目前待簽節點，所有操作只在本頁記憶體內。')
const audit = ref<string[]>(['載入 DEV 待辦；同階多個群組需各自完成，全部完成後才進入下一階。'])
function recordAction(message: string): void { notice.value = message; audit.value = [message, ...audit.value].slice(0, 8) }
function selectWork(item: WorkItem): void { if (!dev.value || modalOpen.value || !workItems.value.some(row => row.id === item.id)) return; activeWorkId.value = item.id; recordAction(`已選取 ${item.issue.issueMasterNo}／${item.step.nodeNo}。`) }

const detailOpen = ref(false)
const decision = ref<0 | 1 | null>(null)
const decisionComment = ref('')
const decisionError = ref('')
const detailWork = ref<WorkItem | null>(null)
const detailStepSnapshot = ref<WorkflowStep | null>(null)
const detailIssue = computed(() => detailWork.value?.issue ?? null)
const detailStep = computed(() => detailWork.value?.step ?? null)
const historyRows = computed(() => [...(detailIssue.value?.history ?? [])].sort((a, b) => a.issueDate.localeCompare(b.issueDate)))
function openIssue(): void { if (!dev.value || modalOpen.value || !activeWork.value) return; detailWork.value = activeWork.value; detailStepSnapshot.value = { ...activeWork.value.step }; decision.value = null; decisionComment.value = ''; decisionError.value = ''; detailOpen.value = true }
function confirmDecision(): void {
  const item = detailWork.value
  if (!dev.value || !detailOpen.value || attachmentOpen.value || changeOpen.value || stepFormOpen.value || deleteConfirmOpen.value) return
  if (!item || decision.value === null) { decisionError.value = '請選擇 Approve 或 Reject。'; return }
  const live = workItems.value.find(row => row.id === item.id)
  if (!live || live.issue !== item.issue || !detailStepSnapshot.value || JSON.stringify(live.step) !== JSON.stringify(detailStepSnapshot.value)) { decisionError.value = '待簽節點已變更，請重新載入。'; return }
  const issue = live.issue
  const currentSerial = Math.min(...issue.steps.map((step) => step.jobSerialNo))
  if (item.step.jobSerialNo !== currentSerial || !userGroupNos.includes(item.step.nodeNo)) { decisionError.value = '此節點已不在目前待簽階段，或登入者不屬於負責群組。請重新載入。'; return }
  const at = nowText()
  issue.history.push({ id: nextHistoryId(), userNo: userNo.value, groupNo: item.step.nodeNo, state: decision.value, issueDate: at, description: decisionComment.value, actionFrom: 0 })
  issue.steps = issue.steps.filter((step) => step.id !== item.step.id)
  if (decision.value === 1) {
    issue.status = 1
    issue.steps = []
    recordAction(`${issue.issueMasterNo} 已退回；DEV 將流程結束並標記 Reject。`)
  } else if (issue.steps.some((step) => step.jobSerialNo === currentSerial)) {
    recordAction(`${issue.issueMasterNo} 的 ${item.step.nodeNo} 已核准；同階仍有其他群組待簽。`)
  } else if (issue.steps.length) {
    const nextSerial = Math.min(...issue.steps.map((step) => step.jobSerialNo))
    for (const step of issue.steps) if (step.jobSerialNo === nextSerial && !step.checkInDate) step.checkInDate = at
    recordAction(`${issue.issueMasterNo} 本階已完成；第 ${nextSerial} 階已啟用並通知負責群組（DEV 模擬）。`)
  } else {
    issue.status = 0
    recordAction(`${issue.issueMasterNo} 已完成全部簽核；DEV 標記 Approve，不執行正式業務 SQL。`)
  }
  detailOpen.value = false
  activeWorkId.value = workItems.value[0]?.id ?? ''
}

const attachmentOpen = ref(false)
function openAttachments(): void { if (!dev.value || !detailOpen.value || attachmentOpen.value || changeOpen.value || !detailIssue.value?.attachments.length) return; attachmentOpen.value = true }
function previewAttachment(item: Attachment): void { recordAction(`已選取附件 ${item.docFileName}；DEV 僅顯示假檔資訊，不啟動 IE／外部檔案服務。`) }

const changeOpen = ref(false)
const selectedFutureStepIds = ref<string[]>([])
const futureSteps = computed(() => {
  const item = detailWork.value
  if (!item) return []
  return [...item.issue.steps].filter((step) => step.jobSerialNo > item.step.jobSerialNo).sort((a, b) => a.jobSerialNo - b.jobSerialNo || a.nodeNo.localeCompare(b.nodeNo))
})
const allFutureSelected = computed(() => futureSteps.value.length > 0 && futureSteps.value.every((step) => selectedFutureStepIds.value.includes(step.id)))
function openChangeIssue(): void { if (!dev.value || !detailOpen.value || attachmentOpen.value || changeOpen.value || !currentWorkValid() || detailWork.value?.step.allowChange !== 1) return; selectedFutureStepIds.value = []; changeOpen.value = true }
function toggleFutureStep(step: WorkflowStep, event: Event): void { if (!dev.value || !changeOpen.value || stepFormOpen.value || deleteConfirmOpen.value || !futureSteps.value.includes(step)) return; const input = event.target; if (!(input instanceof HTMLInputElement)) return; selectedFutureStepIds.value = input.checked ? [...new Set([...selectedFutureStepIds.value, step.id])] : selectedFutureStepIds.value.filter((id) => id !== step.id) }
function toggleAllFuture(event: Event): void { if (!dev.value || !changeOpen.value || stepFormOpen.value || deleteConfirmOpen.value) return; const input = event.target; if (!(input instanceof HTMLInputElement)) return; selectedFutureStepIds.value = input.checked ? futureSteps.value.map((step) => step.id) : [] }

const stepFormOpen = ref(false)
const stepMode = ref<StepMode>('add')
const stepSnapshot = ref<WorkflowStep | null>(null)
const stepDraft = reactive({ jobSerialNo: 1, nodeNoType: 0 as NodeNoType, nodeNo: '', description: '', limitTime: 0, timeUpAction: 0 as Action, hurryTime: 0, allowChange: 0 as 0 | 1, webUrl: '', formName: '' })
const stepError = ref('')
const stepFormTitle = computed(() => ({ add: '新增後續簽核節點', edit: '編輯後續簽核節點', copy: '複製後續簽核節點' })[stepMode.value])
const stepNodeOptions = computed(() => stepDraft.nodeNoType === 0 ? groupOptions : functionOptions)
function openStepForm(mode: StepMode, source: WorkflowStep | null = null): void {
  if (!dev.value || !changeOpen.value || stepFormOpen.value || deleteConfirmOpen.value || !currentWorkValid() || detailWork.value?.step.allowChange !== 1 || (mode !== 'add' && (!source || selectedFutureStepIds.value.length !== 1 || selectedFutureStepIds.value[0] !== source.id || !futureSteps.value.includes(source)))) return
  stepMode.value = mode; stepSnapshot.value = source ? { ...source } : null
  Object.assign(stepDraft, { jobSerialNo: source?.jobSerialNo ?? detailWork.value.step.jobSerialNo + 1, nodeNoType: source?.nodeNoType ?? 0, nodeNo: source?.nodeNo ?? '', description: source?.description ?? '', limitTime: source?.limitTime ?? 0, timeUpAction: source?.timeUpAction ?? 0, hurryTime: source?.hurryTime ?? 0, allowChange: source?.allowChange ?? 0, webUrl: source?.webUrl ?? '', formName: source?.formName ?? '' })
  stepError.value = ''; stepFormOpen.value = true
}
function saveStep(): void {
  const item = detailWork.value
  if (!dev.value || !changeOpen.value || !stepFormOpen.value || !currentWorkValid() || item?.step.allowChange !== 1) return
  if (!item || !stepDraft.nodeNo || !Number.isInteger(stepDraft.jobSerialNo)) { stepError.value = '請填入有效的 JobSerialNo 與節點。'; return }
  if (stepMode.value !== 'edit' && stepDraft.jobSerialNo <= item.step.jobSerialNo) { stepError.value = `新增／複製節點的 JobSerialNo 必須大於目前階段 ${item.step.jobSerialNo}。`; return }
  if (!Number.isFinite(stepDraft.limitTime) || !Number.isFinite(stepDraft.hurryTime)) { stepError.value = 'LimitTime 與 HurryTime 必須是數字。'; return }
  if (stepDraft.limitTime !== 0 && stepDraft.hurryTime !== 0 && stepDraft.hurryTime > stepDraft.limitTime) { stepError.value = 'HurryTime 不可大於 LimitTime。'; return }
  const maxSerial = Math.max(...item.issue.steps.map((step) => step.jobSerialNo))
  if (stepMode.value !== 'edit' && stepDraft.jobSerialNo > maxSerial + 1) { stepError.value = `來源限制 JobSerialNo 不可大於 ${maxSerial + 1}。`; return }
  if (stepMode.value !== 'add' && (!stepSnapshot.value || !futureSteps.value.some(step => step.id === stepSnapshot.value!.id && JSON.stringify(step) === JSON.stringify(stepSnapshot.value)))) { stepError.value = '來源節點已變更，請重新載入。'; return }
  if (stepMode.value === 'edit' && stepSnapshot.value) {
    const current = item.issue.steps.find((step) => step.id === stepSnapshot.value?.id)
    if (!current) { stepError.value = '節點已不存在，請重新載入。'; return }
    Object.assign(current, { description: stepDraft.description, limitTime: stepDraft.limitTime, timeUpAction: stepDraft.timeUpAction, hurryTime: stepDraft.hurryTime, allowChange: stepDraft.allowChange, webUrl: stepDraft.webUrl, formName: stepDraft.formName })
    recordAction(`已更新後續節點 ${current.jobSerialNo}／${current.nodeNo}；來源沒有 state detail DataStamp。`)
  } else {
    const created: WorkflowStep = { id: nextStepId(), jobSerialNo: stepDraft.jobSerialNo, nodeNoType: stepDraft.nodeNoType, nodeNo: stepDraft.nodeNo, description: stepDraft.description, limitTime: stepDraft.limitTime, timeUpAction: stepDraft.timeUpAction, hurryTime: stepDraft.hurryTime, allowChange: stepDraft.allowChange, webUrl: stepDraft.webUrl, formName: stepDraft.formName, checkInDate: '' }
    item.issue.steps.push(created)
    recordAction(`${stepMode.value === 'copy' ? '已複製' : '已新增'}後續節點 ${created.jobSerialNo}／${created.nodeNo}。`)
  }
  stepFormOpen.value = false; stepError.value = ''; selectedFutureStepIds.value = []
}
const deleteConfirmOpen = ref(false)
const deleteStepSnapshot = ref<WorkflowStep[]>([])
function askDeleteFutureSteps(): void {
  if (!dev.value || !changeOpen.value || stepFormOpen.value || deleteConfirmOpen.value || !currentWorkValid() || detailWork.value?.step.allowChange !== 1) return
  const visible = futureSteps.value.filter(step => selectedFutureStepIds.value.includes(step.id))
  if (!visible.length || visible.length !== selectedFutureStepIds.value.length) return
  deleteStepSnapshot.value = visible.map(step => ({ ...step })); deleteConfirmOpen.value = true
}
function deleteFutureSteps(): void {
  const item = detailWork.value
  if (!dev.value || !deleteConfirmOpen.value || !changeOpen.value || stepFormOpen.value || !item || !currentWorkValid() || item.step.allowChange !== 1) return
  if (!deleteStepSnapshot.value.length || deleteStepSnapshot.value.some(snapshot => !futureSteps.value.some(step => step.id === snapshot.id && JSON.stringify(step) === JSON.stringify(snapshot)))) { deleteConfirmOpen.value = false; recordAction('後續節點已變更，請重新確認。'); return }
  const ids = deleteStepSnapshot.value.map(step => step.id)
  const removed = item.issue.steps.filter(step => ids.includes(step.id))
  const emptiedSerials = [...new Set(removed.map(step => step.jobSerialNo))].filter(serial => item.issue.steps.filter(step => step.jobSerialNo === serial).every(step => ids.includes(step.id)))
  item.issue.steps = item.issue.steps.filter(step => !ids.includes(step.id))
  for (const step of item.issue.steps) step.jobSerialNo -= emptiedSerials.filter(serial => serial < step.jobSerialNo).length
  recordAction(`已逐筆刪除 ${removed.length} 個後續節點；空掉的階段移除後，後續 JobSerialNo 依來源遞減。`)
  selectedFutureStepIds.value = []; deleteStepSnapshot.value = []; deleteConfirmOpen.value = false
}
function currentWorkValid(): boolean {
  const item = detailWork.value
  if (!item || !detailOpen.value || !detailStepSnapshot.value) return false
  const live = workItems.value.find(row => row.id === item.id)
  return Boolean(live && live.issue === item.issue && JSON.stringify(live.step) === JSON.stringify(detailStepSnapshot.value))
}
const modalOpen = computed(() => detailOpen.value || attachmentOpen.value || changeOpen.value || stepFormOpen.value || deleteConfirmOpen.value)
watch([dev, () => props.currentUserNo], () => {
  detailOpen.value = false; attachmentOpen.value = false; changeOpen.value = false; stepFormOpen.value = false; deleteConfirmOpen.value = false
  issues.value = initialIssues(); stepId = 60; historyId = 30; activeWorkId.value = 'DEV-IU-26001:issue-step-1'
  detailWork.value = null; detailStepSnapshot.value = null; stepSnapshot.value = null; selectedFutureStepIds.value = []; deleteStepSnapshot.value = []
  decision.value = null; decisionComment.value = ''; decisionError.value = ''; stepError.value = ''
  Object.assign(stepDraft, { jobSerialNo: 1, nodeNoType: 0, nodeNo: '', description: '', limitTime: 0, timeUpAction: 0, hurryTime: 0, allowChange: 0, webUrl: '', formName: '' })
  notice.value = 'DEV 合成資料；依登入者的直接簽核群組篩選目前待簽節點，所有操作只在本頁記憶體內。'
  audit.value = ['載入 DEV 待辦；同階多個群組需各自完成，全部完成後才進入下一階。']
}, { flush: 'sync' })

function historyStateLabel(state: Resolution): string { return state === 0 ? 'Approve' : state === 1 ? 'Reject' : '送簽' }
</script>

<template>
  <main v-if="dev" class="issue-list-page">
    <div :inert="modalOpen">
    <header class="page-heading"><div><p class="eyebrow">ISU · IU104</p><h1>簽核明細列表</h1><p class="subtitle">顯示登入者直接所屬群組中，已到目前簽核階段的待辦。</p></div><div class="header-actions"><span class="dev-badge">DEV 合成資料</span><span class="user-pill">{{ userNo }}</span><button @click="emit('close')">關閉功能</button></div></header>
    <section class="notice" role="status">{{ notice }}</section>
    <section class="impact-note"><strong>目前假資料權限</strong><span>DEV 假設 {{ userNo }} 直接屬於：{{ userGroupNos.join('、') }}。來源查 `tblUSRUserGroup` 的 GroupType=1，並只列出 IssueMasterNo 尚存且 JobSerialNo 最小的簽核節點。</span></section>
    <section class="panel list-panel"><div class="panel-heading"><div><h2>我的簽核待辦</h2><p>依 Priority 由小到大排序；查詢／Find 按鈕在 WinForms 隱藏。</p></div><span>{{ workItems.length }} 個可簽核節點</span></div>
      <div class="toolbar"><div><button class="primary" :disabled="!activeWork" @click="openIssue">Issue／開啟簽核</button><button @click="activeWork && selectWork(activeWork)">重新選取</button></div></div>
      <div class="table-wrap"><table><thead><tr><th>IssueMasterNo</th><th>IssueNo</th><th>JobNo</th><th>IssueSubject</th><th>JobSerialNo</th><th>NodeNo（群組）</th><th>SecurityLevel</th><th>CheckInDate</th><th>Priority</th><th>LimitTime</th><th>HurryTime</th><th>TimeUpAction</th><th>AllowChange</th><th>Creator</th><th>CreateDate</th><th>Description</th></tr></thead><tbody><tr v-for="item in workItems" :key="item.id" :class="{ active: activeWorkId === item.id }" @click="selectWork(item)" @dblclick="selectWork(item); openIssue()"><td class="mono">{{ item.issue.issueMasterNo }}</td><td class="mono">{{ item.issue.issueNo }}</td><td class="mono">{{ item.issue.jobNo }}</td><td>{{ item.issue.issueSubject }}</td><td>{{ item.step.jobSerialNo }}</td><td>{{ item.step.nodeNo }}</td><td>{{ item.issue.securityLevel }}</td><td>{{ item.step.checkInDate || '—' }}</td><td>{{ item.issue.priority }}</td><td>{{ item.step.limitTime }}</td><td>{{ item.step.hurryTime }}</td><td>{{ timeActionLabel(item.step.timeUpAction) }}</td><td>{{ allowChangeLabel(item.step.allowChange) }}</td><td>{{ item.issue.creator }}</td><td>{{ item.issue.createDate }}</td><td>{{ item.issue.description }}</td></tr><tr v-if="!workItems.length"><td colspan="16" class="empty">目前沒有屬於 DEV 登入者群組的待簽節點。</td></tr></tbody></table></div>
    </section>
    <section class="panel audit-panel"><div class="panel-heading"><div><h2>操作紀錄</h2><p>只記錄本頁 DEV 合成資料；不執行正式 SQL、Email 或檔案服務。</p></div></div><ul><li v-for="(entry, index) in audit" :key="`${entry}-${index}`">{{ entry }}</li></ul></section>

    </div>
    <div v-if="detailOpen && detailIssue && detailStep" class="modal-backdrop" @click.self="detailOpen = false"><section class="modal issue-detail-modal" :inert="attachmentOpen || changeOpen || stepFormOpen || deleteConfirmOpen" role="dialog" aria-modal="true" aria-label="簽核內容"><header class="modal-heading"><div><p class="eyebrow">IU104 簽核執行</p><h2>{{ detailIssue.issueSubject }}</h2></div><button class="icon-button" aria-label="關閉" @click="detailOpen = false">×</button></header>
      <section class="issue-data"><div><small>IssueMasterNo</small><strong>{{ detailIssue.issueMasterNo }}</strong></div><div><small>JobNo</small><strong>{{ detailIssue.jobNo }}</strong></div><div><small>IssueNo</small><strong>{{ detailIssue.issueNo }}</strong></div><div><small>Issue Group No</small><strong>{{ detailStep.nodeNo }}</strong></div><div><small>JobSerialNo</small><strong>{{ detailStep.jobSerialNo }}</strong></div><div><small>CheckInDate</small><strong>{{ detailStep.checkInDate || '—' }}</strong></div><div class="wide"><small>IssueSubject</small><strong>{{ detailIssue.issueSubject }}</strong></div><div class="wide"><small>申請說明</small><strong>{{ detailIssue.description }}</strong></div></section>
      <div class="detail-actions"><button :disabled="!detailIssue.attachments.length" @click="openAttachments">View Attach File（{{ detailIssue.attachments.length }}）</button><button v-if="detailStep.allowChange === 1" @click="openChangeIssue">Edit Issue…（調整後續節點）</button><span v-else class="muted">AllowChange：Not Allow</span></div>
      <section class="decision-box"><h3>本次簽核</h3><fieldset class="decision-choice"><legend>請選擇結果</legend><label><input v-model.number="decision" type="radio" :value="0" />Approve／核准</label><label><input v-model.number="decision" type="radio" :value="1" />Reject／退回</label></fieldset><label class="comment-field">Description／簽核意見<textarea v-model="decisionComment" rows="3" placeholder="可輸入簽核說明" /></label><p v-if="decisionError" class="form-error" role="alert">{{ decisionError }}</p></section>
      <section class="history-section"><h3>簽核紀錄</h3><div v-if="historyRows.length" class="history-list"><article v-for="entry in historyRows" :key="entry.id"><div><strong>{{ entry.userNo }}</strong><span>{{ entry.groupNo }}</span><span :class="entry.state === 1 ? 'state-reject' : entry.state === 0 ? 'state-approve' : 'state-pending'">{{ historyStateLabel(entry.state) }}</span></div><time>{{ entry.issueDate }}</time><p>{{ entry.description || '（無意見）' }}</p></article></div><p v-else class="empty">尚無簽核歷程。</p></section>
      <footer class="modal-actions"><button @click="detailOpen = false">Close</button><button class="primary" @click="confirmDecision">Confirm 簽核</button></footer>
    </section></div>

    <div v-if="attachmentOpen && detailIssue" class="modal-backdrop" @click.self="attachmentOpen = false"><section class="modal attachment-modal" role="dialog" aria-modal="true" aria-label="簽核附件"><header class="modal-heading"><div><p class="eyebrow">IU104 附件</p><h2>{{ detailIssue.issueMasterNo }} 附件清單</h2></div><button class="icon-button" aria-label="關閉" @click="attachmentOpen = false">×</button></header><div class="table-wrap"><table><thead><tr><th>DocFileName</th><th>DocFilePath</th><th>DocSerialNo</th><th>Description</th><th></th></tr></thead><tbody><tr v-for="file in detailIssue.attachments" :key="file.docSerialNo"><td class="mono">{{ file.docFileName }}</td><td class="mono">{{ file.docFilePath }}</td><td>{{ file.docSerialNo }}</td><td>{{ file.description }}</td><td><button @click="previewAttachment(file)">View</button></td></tr></tbody></table></div><p class="hint">WinForms 依 WebHardDiskUrl／IssueDocVirtualPath 開啟 IE。DEV 僅顯示合成檔案資訊，不連外部檔案伺服器。</p><footer class="modal-actions"><button @click="attachmentOpen = false">Close</button></footer></section></div>

    <div v-if="changeOpen && detailWork && detailStep" class="modal-backdrop change-backdrop" @click.self="changeOpen = false"><section class="modal change-modal" :inert="stepFormOpen || deleteConfirmOpen" role="dialog" aria-modal="true" aria-label="調整後續簽核節點"><header class="modal-heading"><div><p class="eyebrow">IU104 AllowChange</p><h2>調整後續簽核節點</h2><p>目前階段 {{ detailStep.jobSerialNo }}／{{ detailStep.nodeNo }} 不可變更；清單只顯示其他 JobSerialNo。</p></div><button class="icon-button" aria-label="關閉" @click="changeOpen = false">×</button></header><div class="toolbar"><div><button @click="openStepForm('add')">Add</button><button :disabled="selectedFutureStepIds.length !== 1" @click="openStepForm('edit', futureSteps.find((step) => step.id === selectedFutureStepIds[0]) ?? null)">Edit</button><button :disabled="selectedFutureStepIds.length !== 1" @click="openStepForm('copy', futureSteps.find((step) => step.id === selectedFutureStepIds[0]) ?? null)">Copy</button><button class="danger-outline" :disabled="!selectedFutureStepIds.length" @click="askDeleteFutureSteps">DEL</button></div><span>{{ futureSteps.length }} 個後續節點 · 已選 {{ selectedFutureStepIds.length }}</span></div><div class="table-wrap"><table><thead><tr><th><input type="checkbox" :checked="allFutureSelected" aria-label="全選後續節點" @change="toggleAllFuture" /></th><th>JobSerialNo</th><th>NodeNoType</th><th>NodeNo</th><th>Description</th><th>LimitTime</th><th>HurryTime</th><th>TimeUpAction</th><th>AllowChange</th></tr></thead><tbody><tr v-for="step in futureSteps" :key="step.id" :class="{ active: selectedFutureStepIds.includes(step.id) }" @click="selectedFutureStepIds = [step.id]"><td><input type="checkbox" :checked="selectedFutureStepIds.includes(step.id)" :aria-label="`選取第 ${step.jobSerialNo} 階 ${step.nodeNo}`" @click.stop @change="toggleFutureStep(step, $event)" /></td><td>{{ step.jobSerialNo }}</td><td>{{ nodeTypeLabel(step.nodeNoType) }}</td><td>{{ step.nodeNo }}</td><td>{{ step.description }}</td><td>{{ step.limitTime }}</td><td>{{ step.hurryTime }}</td><td>{{ timeActionLabel(step.timeUpAction) }}</td><td>{{ allowChangeLabel(step.allowChange) }}</td></tr><tr v-if="!futureSteps.length"><td colspan="9" class="empty">沒有後續節點。</td></tr></tbody></table></div><footer class="modal-actions"><button @click="changeOpen = false">Close</button></footer></section></div>

    <div v-if="deleteConfirmOpen" class="modal-backdrop step-form-backdrop"><section class="modal step-form-modal" role="dialog" aria-modal="true" aria-label="確認刪除後續節點"><h2>刪除 {{ deleteStepSnapshot.length }} 個後續節點？</h2><ul><li v-for="step in deleteStepSnapshot" :key="step.id">{{ step.jobSerialNo }} · {{ step.nodeNo }}</li></ul><p>空階段移除後會重新排列後續階段；僅操作 DEV 合成資料。</p><footer class="modal-actions"><button @click="deleteConfirmOpen = false">取消</button><button class="danger-outline" @click="deleteFutureSteps">確認刪除</button></footer></section></div>
    <div v-if="stepFormOpen" class="modal-backdrop step-form-backdrop" @click.self="stepFormOpen = false"><section class="modal step-form-modal" role="dialog" aria-modal="true" :aria-label="stepFormTitle"><header class="modal-heading"><div><p class="eyebrow">簽核流程後續節點</p><h2>{{ stepFormTitle }}</h2></div><button class="icon-button" aria-label="關閉" @click="stepFormOpen = false">×</button></header><div class="form-grid"><label>IssueMasterNo<input :value="detailIssue?.issueMasterNo" readonly /></label><label>JobSerialNo<input v-model.number="stepDraft.jobSerialNo" type="number" step="1" :readonly="stepMode === 'edit'" /></label><fieldset class="type-choice"><legend>NodeNoType</legend><label><input v-model.number="stepDraft.nodeNoType" type="radio" :value="0" :disabled="stepMode === 'edit'" @change="stepDraft.nodeNo = ''" />簽核群組</label><label><input v-model.number="stepDraft.nodeNoType" type="radio" :value="1" :disabled="stepMode === 'edit'" @change="stepDraft.nodeNo = ''" />簽核功能</label></fieldset><label>{{ stepDraft.nodeNoType === 0 ? 'IssueGroupNo' : 'FunctionName' }}<select v-model="stepDraft.nodeNo" :disabled="stepMode === 'edit'"><option value="">請選擇</option><option v-for="option in stepNodeOptions" :key="option" :value="option">{{ option }}</option></select></label><label>LimitTime（小時）<input v-model.number="stepDraft.limitTime" type="number" step="0.01" /></label><label>HurryTime（小時）<input v-model.number="stepDraft.hurryTime" type="number" step="0.01" /></label><label>逾時處置<select v-model.number="stepDraft.timeUpAction"><option :value="0">Approve</option><option :value="1">Reject</option><option :value="2">No Action</option></select></label><label>AllowChange<select v-model.number="stepDraft.allowChange"><option :value="0">Not Allow</option><option :value="1">Allow</option></select></label><label>FormName<select v-model="stepDraft.formName"><option value="">（無）</option><option v-for="name in formOptions" :key="name" :value="name">{{ name }}</option></select></label><label>WebURL<input v-model="stepDraft.webUrl" /></label><label class="wide">Description<textarea v-model="stepDraft.description" rows="3" /></label></div><p v-if="stepError" class="form-error" role="alert">{{ stepError }}</p><p class="hint">新增／Copy 的 JobSerialNo 必須大於目前階段，且不可跳過下一個流水階段；同一 serial 可有並行節點。</p><footer class="modal-actions"><button @click="stepFormOpen = false">取消</button><button class="primary" @click="saveStep">Confirm</button></footer></section></div>
  </main>
  <main v-else class="issue-list-page">此模組只提供 DEV 合成資料預覽。</main>
</template>

<style scoped>
.issue-list-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f3f6fa;color:#182230;font:14px/1.45 "Segoe UI","Microsoft JhengHei",sans-serif}.page-heading,.header-actions,.toolbar,.toolbar>div,.panel-heading,.modal-heading,.modal-actions,.detail-actions{display:flex;align-items:center;gap:10px}.page-heading{justify-content:space-between;max-width:1800px;margin:0 auto 16px}.page-heading h1{margin:2px 0;font-size:25px}.eyebrow{margin:0;color:#53708f;font-size:11px;font-weight:700;letter-spacing:.08em;text-transform:uppercase}.subtitle,.panel-heading p,.modal-heading p{margin:4px 0 0;color:#64748b}.dev-badge,.user-pill{border-radius:999px;background:#e8f3ff;color:#135b9c;padding:5px 10px;font-size:12px;font-weight:700}.user-pill{background:#eef2f7;color:#536274}.notice,.impact-note,.panel{max-width:1800px;margin:0 auto 14px;border:1px solid #dbe3ed;border-radius:10px;background:#fff}.notice{padding:10px 14px;background:#f0f8ff;color:#24557c}.impact-note{display:flex;gap:10px;padding:11px 14px;background:#fff9e8;color:#66501d}.panel{padding:16px}.issue-list-page label{display:grid;gap:5px;color:#526174;font-size:12px;font-weight:600}.issue-list-page input:not([type=checkbox]):not([type=radio]),.issue-list-page textarea,.issue-list-page select{width:100%;min-width:0;border:1px solid #cbd5e1;border-radius:6px;padding:8px 9px;background:#fff;color:#172033;font:inherit}.issue-list-page button{border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#243244;padding:8px 11px;font:inherit;cursor:pointer}.issue-list-page button:hover:not(:disabled){border-color:#6c8db2;background:#f8fbff}.issue-list-page button:disabled{cursor:not-allowed;opacity:.48}.issue-list-page button.primary{border-color:#2268a8;background:#2268a8;color:#fff}.issue-list-page button.danger-outline{color:#a62f26}.panel-heading{justify-content:space-between}.panel-heading h2{margin:0;font-size:17px}.panel-heading>span{color:#64748b}.toolbar{justify-content:space-between;padding:12px 0}.toolbar>div{flex-wrap:wrap}.toolbar>span,.muted{color:#718096;font-size:12px}.table-wrap{overflow:auto;border:1px solid #e2e8f0;border-radius:8px}table{width:100%;border-collapse:collapse;white-space:nowrap}th,td{padding:9px 10px;border-bottom:1px solid #edf1f5;text-align:left}th{position:sticky;top:0;background:#f7f9fc;color:#536274;font-size:12px}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.active{background:#eaf3fb}.mono{font-family:Consolas,"Courier New",monospace}.empty{text-align:center;color:#78879a;padding:26px}.audit-panel ul{margin:10px 0 0;padding-left:20px;color:#58677a}.audit-panel li{padding:3px 0}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:#14213280}.modal{width:min(900px,96vw);max-height:94vh;overflow:auto;border-radius:12px;background:#fff;padding:22px;box-shadow:0 24px 80px #0e1b2d40}.modal-heading{justify-content:space-between;margin-bottom:14px}.modal-heading h2{margin:3px 0}.issue-list-page button.icon-button{font-size:22px;line-height:1;padding:5px 10px}.issue-detail-modal{width:min(820px,96vw)}.issue-data{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:10px;padding:13px;border:1px solid #e2e8f0;border-radius:8px;background:#f8fafc}.issue-data>div{display:grid;gap:3px}.issue-data small{color:#718096}.issue-data strong{overflow-wrap:anywhere}.wide{grid-column:1/-1}.detail-actions{flex-wrap:wrap;padding:12px 0}.decision-box,.history-section{margin-top:12px;padding:14px;border:1px solid #e2e8f0;border-radius:8px}.decision-box h3,.history-section h3{margin:0 0 10px;font-size:15px}.decision-choice,.type-choice{display:flex;align-items:center;gap:16px;border:1px solid #dbe3ed;border-radius:7px;padding:8px 10px}.decision-choice legend,.type-choice legend{padding:0 5px;color:#526174;font-size:12px}.decision-choice label,.type-choice label{display:flex;align-items:center;gap:6px}.decision-choice input,.type-choice input{width:auto}.comment-field{margin-top:10px}.form-error{color:#b42318;font-weight:600}.history-list{display:grid;gap:8px}.history-list article{padding:10px;border:1px solid #e2e8f0;border-radius:7px;background:#fbfcfe}.history-list article>div{display:flex;align-items:center;gap:10px}.history-list time{color:#718096;font-size:12px}.history-list p{margin:7px 0 0;color:#465467}.state-approve{color:#28733d}.state-reject{color:#a0392d}.state-pending{color:#667085}.modal-actions{justify-content:flex-end;margin-top:16px}.attachment-modal{width:min(1000px,96vw)}.hint{padding:10px;border-radius:6px;background:#f5f8fb;color:#64748b;font-size:12px}.change-backdrop{z-index:1100}.change-modal{width:min(1200px,98vw)}.step-form-backdrop{z-index:1200}.step-form-modal{width:min(740px,96vw)}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}.change-modal .toolbar{padding:4px 0 12px}.change-modal .table-wrap{max-height:52vh}.audit-panel p{color:#64748b}@media(max-width:950px){.issue-list-page{padding:16px}.page-heading{align-items:flex-start}.header-actions{flex-direction:column}.impact-note{display:block}.impact-note span{display:block;margin-top:5px}.panel-heading,.toolbar{align-items:flex-start;flex-direction:column}.issue-data{grid-template-columns:repeat(2,minmax(0,1fr))}.form-grid{grid-template-columns:1fr}.wide{grid-column:auto}}@media(max-width:560px){.issue-data{grid-template-columns:1fr}.modal{padding:14px}.decision-choice,.type-choice{align-items:flex-start;flex-direction:column}}
</style>
