<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type NodeNoType = 0 | 1
type NodeMode = 'add' | 'edit' | 'copy'
type IssueNode = {
  id: string
  jobSerialNo: number
  nodeNoType: NodeNoType
  nodeNo: string
  nodeText: string
  webUrl: string
  formName: string
  allowChange: 0 | 1
  description: string
  dataStamp: number
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
}
type IssueJob = {
  jobNo: string
  description: string
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
  usedByMap: boolean
  details: IssueNode[]
}
type Stage = { id: string; nodes: IssueNode[] }
type JobDraft = Pick<IssueJob, 'jobNo' | 'description'>
type NodeDraft = Pick<IssueNode, 'jobSerialNo' | 'nodeNoType' | 'nodeNo' | 'webUrl' | 'formName' | 'allowChange' | 'description'>

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const isDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const userNo = computed(() => props.currentUserNo.trim() || 'DEV01')
const fixtureDate = '2026-12-03'
let idSeed = 20
const newId = () => `dev-node-${idSeed++}`
const initialJobs = (): IssueJob[] => [
  {
    jobNo: 'QUALITY_RELEASE', description: 'DEV：產品放行簽核流程', creator: 'DEV02', createDate: `${fixtureDate} 08:20:00`, reviser: 'DEV01', reviseDate: `${fixtureDate} 09:10:00`, dataStamp: 5, usedByMap: true,
    details: [
      { id: 'node-1', jobSerialNo: 1, nodeNoType: 0, nodeNo: 'QUALITY_REVIEW', nodeText: 'QUALITY_REVIEW', webUrl: '', formName: 'frmWFQualityReview', allowChange: 0, description: '', dataStamp: 2, creator: 'DEV02', createDate: `${fixtureDate} 08:20:00`, reviser: '', reviseDate: '' },
      { id: 'node-2', jobSerialNo: 1, nodeNoType: 0, nodeNo: 'LAB_REVIEW', nodeText: 'LAB_REVIEW', webUrl: '', formName: 'frmWFLabReview', allowChange: 1, description: '', dataStamp: 1, creator: 'DEV02', createDate: `${fixtureDate} 08:22:00`, reviser: '', reviseDate: '' },
      { id: 'node-3', jobSerialNo: 2, nodeNoType: 1, nodeNo: 'DEV_QC_RELEASE', nodeText: 'DEV_QC_RELEASE', webUrl: '/dev/quality/release', formName: 'frmWFQualityRelease', allowChange: 0, description: '', dataStamp: 0, creator: 'DEV02', createDate: `${fixtureDate} 08:25:00`, reviser: '', reviseDate: '' },
    ],
  },
  {
    jobNo: 'ENGINEERING_CHANGE', description: 'DEV：工程變更核准', creator: 'DEV03', createDate: `${fixtureDate} 08:45:00`, reviser: '', reviseDate: '', dataStamp: 2, usedByMap: false,
    details: [
      { id: 'node-4', jobSerialNo: 1, nodeNoType: 0, nodeNo: 'ENGINEERING_REVIEW', nodeText: 'ENGINEERING_REVIEW', webUrl: '', formName: 'frmWFEngineeringReview', allowChange: 1, description: '', dataStamp: 0, creator: 'DEV03', createDate: `${fixtureDate} 08:45:00`, reviser: '', reviseDate: '' },
      { id: 'node-5', jobSerialNo: 2, nodeNoType: 1, nodeNo: 'DEV_ECN_APPROVAL', nodeText: 'DEV_ECN_APPROVAL', webUrl: '/dev/engineering/change', formName: 'frmWFEcnApproval', allowChange: 0, description: '', dataStamp: 0, creator: 'DEV03', createDate: `${fixtureDate} 08:48:00`, reviser: '', reviseDate: '' },
    ],
  },
  { jobNo: 'SCRAP_APPROVAL', description: 'DEV：報廢申請簽核', creator: 'DEV04', createDate: `${fixtureDate} 09:00:00`, reviser: '', reviseDate: '', dataStamp: 0, usedByMap: false, details: [] },
]
const jobs = ref<IssueJob[]>(initialJobs())
const groupOptions = ['QUALITY_REVIEW', 'LAB_REVIEW', 'ENGINEERING_REVIEW', 'PRODUCTION_LEAD', 'FINANCE_REVIEW']
const functionOptions = ['DEV_QC_RELEASE', 'DEV_ECN_APPROVAL', 'DEV_SCRAP_APPROVAL', 'DEV_MO_HOLD_RELEASE']
const formOptions = ['frmWFQualityReview', 'frmWFLabReview', 'frmWFQualityRelease', 'frmWFEngineeringReview', 'frmWFEcnApproval', 'frmWFScrapApproval']
const searchDraft = ref('')
const searchApplied = ref('')
const queryDirty = computed(() => searchDraft.value.trim() !== searchApplied.value)
const filteredJobs = computed(() => jobs.value.filter((job) => !searchApplied.value || job.jobNo.toUpperCase().includes(searchApplied.value.toUpperCase())).sort((a, b) => a.jobNo.localeCompare(b.jobNo)))
const activeJobNo = ref('')
const activeJob = computed(() => !queryDirty.value && selectedJobNos.value.length === 1 ? filteredJobs.value.find((job) => job.jobNo === selectedJobNos.value[0] && job.jobNo === activeJobNo.value) ?? null : null)
const visibleDetails = computed(() => [...(activeJob.value?.details ?? [])].sort((a, b) => a.jobSerialNo - b.jobSerialNo || a.nodeNo.localeCompare(b.nodeNo)))
const selectedJobNos = ref<string[]>([])
const allVisibleJobsSelected = computed(() => filteredJobs.value.length > 0 && filteredJobs.value.every((job) => selectedJobNos.value.includes(job.jobNo)))
const overviewStages = computed<Stage[]>(() => {
  const grouped = new Map<number, IssueNode[]>()
  for (const node of visibleDetails.value) grouped.set(node.jobSerialNo, [...(grouped.get(node.jobSerialNo) ?? []), node])
  return [...grouped.entries()].sort(([a], [b]) => a - b).map(([serialNo, nodes]) => ({ id: `overview-stage-${serialNo}`, nodes }))
})
const selectedNodeId = ref('')
const notice = ref('DEV 合成資料；不連資料庫或 Issue Service。主檔、明細與流程圖異動只保存在本頁記憶體。')
const audit = ref<string[]>(['載入 3 個 DEV 簽核工作；QUALITY_RELEASE 的使用標記代表已被流程對應指定。'])
function recordAction(message: string): void { notice.value = message; audit.value = [message, ...audit.value].slice(0, 8) }
function selectJob(job: IssueJob): void { if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || !filteredJobs.value.includes(job)) return; selectedJobNos.value = [job.jobNo]; activeJobNo.value = job.jobNo; selectedNodeId.value = ''; recordAction(`已載入 ${job.jobNo} 及 ${job.details.length} 筆 DEV 流程節點。`) }
function runQuery(): void { if (!isDevelopmentPreview.value || modalOpen.value) return; searchApplied.value = searchDraft.value.trim(); selectedJobNos.value = []; activeJobNo.value = ''; selectedNodeId.value = ''; recordAction(`依 JobNo 查詢，DEV 顯示 ${filteredJobs.value.length} 個簽核工作。`) }
function resetQuery(): void { if (!isDevelopmentPreview.value || modalOpen.value) return; searchDraft.value = ''; searchApplied.value = ''; selectedJobNos.value = []; activeJobNo.value = ''; selectedNodeId.value = ''; recordAction('已清除 JobNo 查詢條件。') }
function toggleJob(job: IssueJob, event: Event): void { if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || !filteredJobs.value.includes(job)) return; const input = event.target; if (!(input instanceof HTMLInputElement)) return; selectedJobNos.value = input.checked ? [...new Set([...selectedJobNos.value, job.jobNo])] : selectedJobNos.value.filter((value) => value !== job.jobNo); activeJobNo.value = selectedJobNos.value.length === 1 ? selectedJobNos.value[0] : ''; selectedNodeId.value = '' }
function toggleAllJobs(event: Event): void { if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value) return; const input = event.target; if (!(input instanceof HTMLInputElement)) return; selectedJobNos.value = input.checked ? filteredJobs.value.map((job) => job.jobNo) : []; activeJobNo.value = selectedJobNos.value.length === 1 ? selectedJobNos.value[0] : ''; selectedNodeId.value = '' }

const jobFormOpen = ref(false)
const jobFormMode = ref<NodeMode>('add')
const jobSnapshot = ref<IssueJob | null>(null)
const jobDraft = reactive<JobDraft>({ jobNo: '', description: '' })
const jobFormError = ref('')
const jobFormTitle = computed(() => ({ add: '新增簽核工作', edit: '編輯簽核工作', copy: '複製簽核工作' })[jobFormMode.value])
function openJobForm(mode: NodeMode, source: IssueJob | null = null): void {
  if (!isDevelopmentPreview.value || modalOpen.value || (mode !== 'add' && (!source || source !== activeJob.value))) return
  jobFormMode.value = mode
  jobSnapshot.value = source ? { ...source, details: source.details.map((item) => ({ ...item })) } : null
  Object.assign(jobDraft, { jobNo: source?.jobNo ?? '', description: source?.description ?? '' })
  jobFormError.value = ''
  jobFormOpen.value = true
}
function normalizeJobNo(): void { jobDraft.jobNo = jobDraft.jobNo.toUpperCase() }
function saveJob(keepOpen = false): void {
  if (!isDevelopmentPreview.value || !jobFormOpen.value) return
  if (jobFormMode.value !== 'add' && (!jobSnapshot.value || !jobs.value.some(job => job.jobNo === jobSnapshot.value!.jobNo && JSON.stringify(job) === JSON.stringify(jobSnapshot.value)))) { jobFormError.value = '來源資料已變更，請重新開啟。'; return }
  normalizeJobNo()
  if (!jobDraft.jobNo.trim()) { jobFormError.value = '請輸入 JobNo。'; return }
  if (jobs.value.some((job) => job.jobNo === jobDraft.jobNo && job.jobNo !== (jobFormMode.value === 'edit' ? jobSnapshot.value?.jobNo : ''))) { jobFormError.value = 'JobNo 已存在。'; return }
  const now = `${fixtureDate} ${new Date().toLocaleTimeString('zh-TW', { hour12: false })}`
  if (jobFormMode.value === 'edit' && jobSnapshot.value) {
    const current = jobs.value.find((job) => job.jobNo === jobSnapshot.value?.jobNo)
    if (!current || current.dataStamp !== jobSnapshot.value.dataStamp) { jobFormError.value = '主檔已被其他操作更新（DataStamp 不符），請重新載入。'; return }
    if (jobDraft.description !== '') {
      current.description = jobDraft.description
      current.reviser = userNo.value
      current.reviseDate = now
      current.dataStamp += 1
      jobSnapshot.value = { ...current, details: current.details.map((item) => ({ ...item })) }
      recordAction(`已更新 ${current.jobNo}；DEV DataStamp 增加為 ${current.dataStamp}。`)
    } else {
      recordAction(`已送出 ${current.jobNo}；Description 空白時來源 Service 不呼叫 Update，無法清空舊值。`)
    }
  } else {
    const created: IssueJob = { jobNo: jobDraft.jobNo, description: jobDraft.description, creator: userNo.value, createDate: now, reviser: '', reviseDate: '', dataStamp: 0, usedByMap: false, details: [] }
    jobs.value.push(created)
    searchDraft.value = ''; searchApplied.value = ''; selectedJobNos.value = []; activeJobNo.value = created.jobNo
    recordAction(jobFormMode.value === 'copy' ? `已複製 ${jobSnapshot.value?.jobNo} 的主檔說明；來源 Copy 不會複製節點明細。` : `已新增 ${created.jobNo}；流程節點為空。`)
    jobFormMode.value = 'edit'; jobSnapshot.value = { ...created, details: [] }; selectedJobNos.value = [created.jobNo]
  }
  if (!keepOpen) jobFormOpen.value = false
}
const deleteJobsOpen = ref(false)
const deleteJobNos = ref<string[]>([])
const deleteJobSnapshot = ref<IssueJob[]>([])
function askDeleteJobs(): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value) return
  const ids = selectedJobNos.value.filter(id => filteredJobs.value.some(job => job.jobNo === id))
  if (!ids.length) return
  deleteJobNos.value = ids
  deleteJobSnapshot.value = jobs.value.filter(job => ids.includes(job.jobNo)).map(job => ({ ...job, details: job.details.map(node => ({ ...node })) }))
  deleteJobsOpen.value = true
}
function deleteJobs(): void {
  if (!isDevelopmentPreview.value || !deleteJobsOpen.value) return
  if (deleteJobSnapshot.value.length !== deleteJobNos.value.length || deleteJobSnapshot.value.some(snapshot => { const now = jobs.value.find(job => job.jobNo === snapshot.jobNo); return !now || JSON.stringify(now) !== JSON.stringify(snapshot) })) { deleteJobsOpen.value = false; recordAction('工作資料已變更，請重新確認。'); return }
  const ids = [...deleteJobNos.value]
  let deleted = 0; let blocked = ''
  for (const id of ids) {
    const job = jobs.value.find((item) => item.jobNo === id)
    if (!job) continue
    if (job.usedByMap) { blocked = `${id} 已被簽核流程對應使用，來源禁止刪除`; break }
    jobs.value = jobs.value.filter((item) => item.jobNo !== id)
    deleted += 1
  }
  selectedJobNos.value = []
  activeJobNo.value = ''; selectedNodeId.value = ''
  recordAction(`依序刪除 ${deleted} 個簽核工作；來源每筆會一起刪除其節點明細${blocked ? `；${blocked}` : ''}。先前成功項目不會回復。`)
  deleteJobsOpen.value = false
}

const nodeFormOpen = ref(false)
const nodeFormMode = ref<NodeMode>('add')
const nodeSnapshot = ref<IssueNode | null>(null)
const nodeDraft = reactive<NodeDraft>({ jobSerialNo: 1, nodeNoType: 0, nodeNo: '', webUrl: '', formName: '', allowChange: 0, description: '' })
const nodeFormError = ref('')
const nodeJobNo = ref('')
const nodeFormTitle = computed(() => ({ add: '新增流程節點', edit: '編輯流程節點', copy: '複製流程節點' })[nodeFormMode.value])
const nodeOptions = computed(() => nodeDraft.nodeNoType === 0 ? groupOptions : functionOptions)
function openNodeForm(mode: NodeMode, source: IssueNode | null = null): void {
  if (!isDevelopmentPreview.value || modalOpen.value || !activeJob.value || (mode !== 'add' && (!source || source.id !== selectedNodeId.value || !visibleDetails.value.includes(source)))) return
  nodeJobNo.value = activeJob.value.jobNo
  nodeFormMode.value = mode
  nodeSnapshot.value = source ? { ...source } : null
  Object.assign(nodeDraft, { jobSerialNo: source?.jobSerialNo ?? Math.max(1, ...visibleDetails.value.map((item) => item.jobSerialNo)), nodeNoType: source?.nodeNoType ?? 0, nodeNo: source?.nodeNo ?? '', webUrl: source?.webUrl ?? '', formName: source?.formName ?? '', allowChange: source?.allowChange ?? 0, description: source?.description ?? '' })
  nodeFormError.value = ''
  nodeFormOpen.value = true
}
function changeNodeType(): void { nodeDraft.nodeNo = '' }
function saveNode(keepOpen = false): void {
  if (!isDevelopmentPreview.value || !nodeFormOpen.value || !activeJob.value || activeJob.value.jobNo !== nodeJobNo.value) return
  if (nodeFormMode.value !== 'add' && (!nodeSnapshot.value || !activeJob.value.details.some(node => node.id === nodeSnapshot.value!.id && JSON.stringify(node) === JSON.stringify(nodeSnapshot.value)))) { nodeFormError.value = '來源節點已變更，請重新開啟。'; return }
  const serialText = String(nodeDraft.jobSerialNo).trim()
  if (!serialText || !Number.isFinite(Number(serialText))) { nodeFormError.value = 'JobSerialNo 必須是數字。'; return }
  if (!nodeDraft.nodeNo) { nodeFormError.value = nodeDraft.nodeNoType === 0 ? '請選擇簽核群組。' : '請選擇簽核功能。'; return }
  const maxSerial = Math.max(0, ...activeJob.value.details.map((item) => item.jobSerialNo))
  const normalizedSerial = Math.round(Number(serialText))
  if (nodeFormMode.value !== 'edit' && normalizedSerial > maxSerial + 1) { nodeFormError.value = `來源限制新增節點的 JobSerialNo 不可大於 ${maxSerial + 1}。`; return }
  const now = `${fixtureDate} ${new Date().toLocaleTimeString('zh-TW', { hour12: false })}`
  if (nodeFormMode.value === 'edit' && nodeSnapshot.value) {
    const current = activeJob.value.details.find((item) => item.id === nodeSnapshot.value?.id)
    if (!current || current.dataStamp !== nodeSnapshot.value.dataStamp) { nodeFormError.value = '節點已被其他操作更新（DataStamp 不符），請重新載入。'; return }
    if (nodeDraft.webUrl !== '') current.webUrl = nodeDraft.webUrl
    if (nodeDraft.formName !== '') current.formName = nodeDraft.formName
    if (nodeDraft.description !== '') current.description = nodeDraft.description
    current.allowChange = nodeDraft.allowChange
    current.reviser = userNo.value; current.reviseDate = now; current.dataStamp += 1
    nodeSnapshot.value = { ...current }
    recordAction(`已更新 ${activeJob.value.jobNo} / ${current.jobSerialNo} / ${current.nodeNo}；URL／FormName／Description 空白時依來源 Service 視為略過，無法清空舊值。`)
  } else {
    const created: IssueNode = { id: newId(), jobSerialNo: normalizedSerial, nodeNoType: nodeDraft.nodeNoType, nodeNo: nodeDraft.nodeNo, nodeText: nodeDraft.nodeNo, webUrl: nodeDraft.webUrl, formName: nodeDraft.formName, allowChange: nodeDraft.allowChange, description: nodeDraft.description, dataStamp: 0, creator: userNo.value, createDate: now, reviser: '', reviseDate: '' }
    activeJob.value.details.push(created)
    selectedNodeId.value = created.id
    recordAction(nodeFormMode.value === 'copy' ? `已複製節點到 ${created.jobSerialNo} 階段；DEV 保留新節點的識別值。` : `已新增 ${created.nodeNoType === 0 ? '群組' : '功能'}節點 ${created.nodeNo} 至第 ${created.jobSerialNo} 階段。`)
    nodeDraft.jobSerialNo = created.jobSerialNo; nodeFormMode.value = 'edit'; nodeSnapshot.value = { ...created }
  }
  if (!keepOpen) nodeFormOpen.value = false
}
function deleteNode(node: IssueNode): void { if (!activeJob.value) return; activeJob.value.details = activeJob.value.details.filter((item) => item.id !== node.id); if (selectedNodeId.value === node.id) selectedNodeId.value = ''; recordAction(`已刪除節點 ${node.jobSerialNo} / ${node.nodeNo}；這是來源逐筆刪除的 DEV 模擬。`) }
const nodeDeleteTarget = ref<IssueNode | null>(null)
const nodeDeleteOpen = ref(false)
function askDeleteSelectedNode(): void { if (!isDevelopmentPreview.value || modalOpen.value || !activeJob.value) return; const node = visibleDetails.value.find((item) => item.id === selectedNodeId.value); if (node) { nodeJobNo.value = activeJob.value.jobNo; nodeDeleteTarget.value = { ...node }; nodeDeleteOpen.value = true } }
function deleteSelectedNode(): void { if (!isDevelopmentPreview.value || !nodeDeleteOpen.value || !activeJob.value || activeJob.value.jobNo !== nodeJobNo.value || !nodeDeleteTarget.value) return; const current = activeJob.value.details.find(node => node.id === nodeDeleteTarget.value!.id); if (!current || JSON.stringify(current) !== JSON.stringify(nodeDeleteTarget.value)) { nodeDeleteOpen.value = false; recordAction('節點資料已變更，請重新確認。'); return }; deleteNode(current); nodeDeleteOpen.value = false; nodeDeleteTarget.value = null }

const designerOpen = ref(false)
const designerStamp = ref(0)
const designerJobNo = ref('')
const designerOriginalDetails = ref('')
const designerError = ref('')
const designerStages = ref<Stage[]>([])
const activeStageId = ref('')
const designerSelectedNodeId = ref('')
const designerDraft = reactive<Omit<NodeDraft, 'jobSerialNo'>>({ nodeNoType: 0, nodeNo: '', webUrl: '', formName: '', allowChange: 0, description: '' })
const designerNodeOptions = computed(() => designerDraft.nodeNoType === 0 ? groupOptions : functionOptions)
const selectedDesignerStage = computed(() => designerStages.value.find((stage) => stage.id === activeStageId.value) ?? null)
const designerDraftDirty = computed(() => {
  const selected = selectedDesignerStage.value?.nodes.find(node => node.id === designerSelectedNodeId.value)
  if (selected) return selected.nodeNoType !== designerDraft.nodeNoType || selected.nodeNo !== designerDraft.nodeNo || selected.webUrl !== designerDraft.webUrl || selected.formName !== designerDraft.formName || selected.allowChange !== designerDraft.allowChange || selected.description !== designerDraft.description
  return designerDraft.nodeNoType !== 0 || designerDraft.nodeNo !== '' || designerDraft.webUrl !== '' || designerDraft.formName !== '' || designerDraft.allowChange !== 0 || designerDraft.description !== ''
})
function clearDesignerDraft(): void { designerSelectedNodeId.value = ''; designerError.value = ''; Object.assign(designerDraft, { nodeNoType: 0, nodeNo: '', webUrl: '', formName: '', allowChange: 0, description: '' }) }
function canLeaveDesignerDraft(): boolean { if (!designerDraftDirty.value) return true; designerError.value = '尚有未儲存的節點設定，請先儲存或取消節點編輯。'; return false }
function openDesigner(): void {
  if (!isDevelopmentPreview.value || modalOpen.value || !activeJob.value) return
  designerJobNo.value = activeJob.value.jobNo; designerOriginalDetails.value = JSON.stringify(activeJob.value.details); designerError.value = ''
  designerStamp.value = activeJob.value.dataStamp
  const grouped = new Map<number, IssueNode[]>()
  for (const node of [...activeJob.value.details].sort((a, b) => a.jobSerialNo - b.jobSerialNo)) grouped.set(node.jobSerialNo, [...(grouped.get(node.jobSerialNo) ?? []), { ...node }])
  designerStages.value = [...grouped.entries()].map(([serial, nodes]) => ({ id: `stage-${serial}-${newId()}`, nodes }))
  activeStageId.value = designerStages.value[0]?.id ?? ''
  designerSelectedNodeId.value = ''
  Object.assign(designerDraft, { nodeNoType: 0, nodeNo: '', webUrl: '', formName: '', allowChange: 0, description: '' })
  designerOpen.value = true
}
function selectDesignerStage(stage: Stage): void { if (!canLeaveDesignerDraft()) return; clearDesignerDraft(); activeStageId.value = stage.id }
function addDesignerStage(): void { if (!canLeaveDesignerDraft()) return; clearDesignerDraft(); const stage: Stage = { id: `stage-new-${newId()}`, nodes: [] }; designerStages.value.push(stage); activeStageId.value = stage.id }
function moveDesignerStage(index: number, offset: -1 | 1): void { if (!canLeaveDesignerDraft()) return; const target = index + offset; if (target < 0 || target >= designerStages.value.length) return; const list = [...designerStages.value]; const [stage] = list.splice(index, 1); list.splice(target, 0, stage); designerStages.value = list; activeStageId.value = stage.id; clearDesignerDraft() }
function removeDesignerStage(stage: Stage): void { if (!canLeaveDesignerDraft()) return; designerStages.value = designerStages.value.filter((item) => item.id !== stage.id); activeStageId.value = designerStages.value[0]?.id ?? ''; clearDesignerDraft() }
function selectDesignerNode(node: IssueNode, stage: Stage): void {
  if (!canLeaveDesignerDraft()) return
  designerError.value = ''
  activeStageId.value = stage.id; designerSelectedNodeId.value = node.id
  Object.assign(designerDraft, { nodeNoType: node.nodeNoType, nodeNo: node.nodeNo, webUrl: node.webUrl, formName: node.formName, allowChange: node.allowChange, description: node.description })
}
function saveDesignerNode(): void {
  if (!selectedDesignerStage.value) { designerError.value = '請先新增或選取流程階段。'; return }
  if (!designerDraft.nodeNo) { designerError.value = designerDraft.nodeNoType === 0 ? '請選擇簽核群組後再加入階段。' : '請選擇簽核功能後再加入階段。'; return }
  const selected = selectedDesignerStage.value.nodes.find((node) => node.id === designerSelectedNodeId.value)
  if (selected) {
    Object.assign(selected, { nodeNoType: designerDraft.nodeNoType, nodeNo: designerDraft.nodeNo, nodeText: designerDraft.nodeNo, webUrl: designerDraft.webUrl, formName: designerDraft.formName, allowChange: designerDraft.allowChange, description: designerDraft.description })
    recordAction(`已更新流程圖節點 ${selected.nodeNo} 的 DEV 設定。`)
  } else {
    const now = `${fixtureDate} ${new Date().toLocaleTimeString('zh-TW', { hour12: false })}`
    selectedDesignerStage.value.nodes.push({ id: newId(), jobSerialNo: designerStages.value.indexOf(selectedDesignerStage.value) + 1, nodeNoType: designerDraft.nodeNoType, nodeNo: designerDraft.nodeNo, nodeText: designerDraft.nodeNo, webUrl: designerDraft.webUrl, formName: designerDraft.formName, allowChange: designerDraft.allowChange, description: designerDraft.description, dataStamp: 0, creator: userNo.value, createDate: now, reviser: '', reviseDate: '' })
    recordAction(`已把 ${designerDraft.nodeNo} 加入同階並行節點。`)
  }
  designerSelectedNodeId.value = ''; designerError.value = ''
  Object.assign(designerDraft, { nodeNoType: 0, nodeNo: '', webUrl: '', formName: '', allowChange: 0, description: '' })
}
function deleteDesignerNode(node: IssueNode, stage: Stage): void { if (!canLeaveDesignerDraft()) return; stage.nodes = stage.nodes.filter((item) => item.id !== node.id); if (designerSelectedNodeId.value === node.id) clearDesignerDraft(); recordAction(`已從 DEV 流程圖移除 ${node.nodeNo}。`) }
function applyDesigner(): void {
  if (!isDevelopmentPreview.value || !designerOpen.value || !activeJob.value || activeJob.value.jobNo !== designerJobNo.value || !canLeaveDesignerDraft()) return
  if (JSON.stringify(activeJob.value.details) !== designerOriginalDetails.value) { designerError.value = '流程節點已變更，請關閉後重新載入。'; return }
  if (activeJob.value.dataStamp !== designerStamp.value) { designerError.value = '流程主檔 DataStamp 已變更；請關閉後重新載入。'; return }
  const flattened: IssueNode[] = []
  let serialNo = 0
  for (const stage of designerStages.value) {
    if (stage.nodes.length === 0) continue
    serialNo += 1
    stage.nodes.forEach((node) => flattened.push({ ...node, jobSerialNo: serialNo, nodeText: node.nodeNo, description: '', dataStamp: 0, creator: '', createDate: '', reviser: '', reviseDate: '' }))
  }
  activeJob.value.details = flattened
  activeJob.value.dataStamp += 1
  activeJob.value.reviser = userNo.value
  activeJob.value.reviseDate = `${fixtureDate} ${new Date().toLocaleTimeString('zh-TW', { hour12: false })}`
  recordAction(`已整份替換 ${activeJob.value.jobNo} 流程；重建 ${flattened.length} 個節點，DataStamp 增加為 ${activeJob.value.dataStamp}。`)
  designerOpen.value = false
}
const modalOpen = computed(() => jobFormOpen.value || nodeFormOpen.value || deleteJobsOpen.value || nodeDeleteOpen.value || designerOpen.value)
watch(queryDirty, dirty => { if (dirty) { selectedJobNos.value = []; activeJobNo.value = ''; selectedNodeId.value = '' } }, { flush: 'sync' })
watch([isDevelopmentPreview, () => props.currentUserNo], () => {
  jobFormOpen.value = false; nodeFormOpen.value = false; deleteJobsOpen.value = false; nodeDeleteOpen.value = false; designerOpen.value = false
  jobs.value = initialJobs(); idSeed = 20; selectedJobNos.value = []; activeJobNo.value = ''; selectedNodeId.value = ''
  searchDraft.value = ''; searchApplied.value = ''; jobSnapshot.value = null; nodeSnapshot.value = null; deleteJobNos.value = []; deleteJobSnapshot.value = []; nodeDeleteTarget.value = null
  designerStages.value = []; designerSelectedNodeId.value = ''; activeStageId.value = ''; designerJobNo.value = ''; designerOriginalDetails.value = ''; designerError.value = ''
  Object.assign(jobDraft, { jobNo: '', description: '' }); Object.assign(nodeDraft, { jobSerialNo: 1, nodeNoType: 0, nodeNo: '', webUrl: '', formName: '', allowChange: 0, description: '' }); Object.assign(designerDraft, { nodeNoType: 0, nodeNo: '', webUrl: '', formName: '', allowChange: 0, description: '' })
  notice.value = 'DEV 合成資料；不連資料庫或 Issue Service。主檔、明細與流程圖異動只保存在本頁記憶體。'; audit.value = ['載入 3 個 DEV 簽核工作；QUALITY_RELEASE 的使用標記代表已被流程對應指定。']
}, { flush: 'sync' })
</script>

<template>
  <main v-if="isDevelopmentPreview" class="issue-job-page">
    <div :inert="modalOpen">
    <header class="page-heading"><div><p class="eyebrow">ISU · IU102</p><h1>簽核工作定義</h1><p class="subtitle">維護簽核工作主檔、節點明細及階段流程。來源隱藏簽核狀態欄。</p></div><div class="header-actions"><span class="dev-badge">DEV 合成資料</span><button @click="emit('close')">關閉功能</button></div></header>
    <section class="notice" role="status">{{ notice }} <span v-if="queryDirty">查詢條件已修改，請重新查詢。</span></section>
    <section class="impact-note"><strong>DEV 邊界</strong><span>來源 Draw 以 JobSerialNo 表示先後階段，同一階段可有多個並行群組／功能節點；套用會以 expected DataStamp 整份刪除並重建明細。本頁以階段欄位模擬流程圖，沒有連資料庫或執行 Issue Service。</span></section>
    <section class="panel query-panel"><div class="query-row"><label>JobNo<input v-model="searchDraft" placeholder="輸入簽核工作編號" @keyup.enter="runQuery" /></label><button class="primary" @click="runQuery">查詢</button><button @click="resetQuery">清除</button></div></section>
    <section class="panel master-panel">
      <div class="panel-heading"><div><h2>簽核工作主檔</h2><p>搜尋欄位：JobNo；DataStamp 不顯示。</p></div><span>{{ filteredJobs.length }} 個工作 · 已選 {{ selectedJobNos.length }} 個</span></div>
      <div class="toolbar"><div><button @click="openJobForm('add')">新增</button><button :disabled="!activeJob" @click="openJobForm('edit', activeJob)">編輯</button><button :disabled="!activeJob" @click="openJobForm('copy', activeJob)">複製</button><button class="danger-outline" :disabled="queryDirty || !selectedJobNos.length" @click="askDeleteJobs">刪除選取</button></div><button class="primary" :disabled="!activeJob" @click="openDesigner">流程圖 Draw</button></div>
      <div class="table-wrap"><table><thead><tr><th><input type="checkbox" :checked="allVisibleJobsSelected" :disabled="queryDirty" aria-label="全選簽核工作" @change="toggleAllJobs" /></th><th>JobNo</th><th>Description</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th><th>用途</th></tr></thead><tbody><tr v-for="job in filteredJobs" :key="job.jobNo" :class="{ active: activeJobNo === job.jobNo }" @click="selectJob(job)"><td><input type="checkbox" :checked="selectedJobNos.includes(job.jobNo)" :disabled="queryDirty" :aria-label="`選取 ${job.jobNo}`" @click.stop @change="toggleJob(job, $event)" /></td><td class="mono">{{ job.jobNo }}</td><td>{{ job.description || '—' }}</td><td>{{ job.creator }}</td><td>{{ job.createDate }}</td><td>{{ job.reviser || '—' }}</td><td>{{ job.reviseDate || '—' }}</td><td><span :class="job.usedByMap ? 'usage-used' : 'usage-free'">{{ job.usedByMap ? '已被流程對應' : '尚未對應' }}</span></td></tr><tr v-if="filteredJobs.length === 0"><td colspan="8" class="empty">沒有符合條件的 DEV 簽核工作。</td></tr></tbody></table></div>
    </section>
    <section class="panel detail-panel">
      <div class="panel-heading"><div><h2>簽核節點明細</h2><p v-if="activeJob">目前工作：<span class="mono">{{ activeJob.jobNo }}</span> · 同一 JobSerialNo 表示並行簽核階段。</p><p v-else>先選取一個簽核工作。</p></div><div class="toolbar-inline"><button :disabled="!activeJob" @click="openNodeForm('add')">新增節點</button><button :disabled="!visibleDetails.find(node => node.id === selectedNodeId)" @click="openNodeForm('edit', visibleDetails.find((node) => node.id === selectedNodeId))">編輯節點</button><button :disabled="!visibleDetails.find(node => node.id === selectedNodeId)" @click="openNodeForm('copy', visibleDetails.find((node) => node.id === selectedNodeId))">複製節點</button><button class="danger-outline" :disabled="!visibleDetails.find((node) => node.id === selectedNodeId)" @click="askDeleteSelectedNode">刪除節點</button></div></div>
      <div class="table-wrap"><table><thead><tr><th>JobSerialNo</th><th>類型</th><th>NodeNo</th><th>NodeText</th><th>WebURL</th><th>FormName</th><th>AllowChange</th><th>Description</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th></tr></thead><tbody><tr v-for="node in visibleDetails" :key="node.id" :class="{ active: selectedNodeId === node.id }" @click="selectedNodeId = node.id"><td>{{ node.jobSerialNo }}</td><td>{{ node.nodeNoType === 0 ? '簽核群組' : '簽核功能' }}</td><td class="mono">{{ node.nodeNo }}</td><td>{{ node.nodeText }}</td><td>{{ node.webUrl || '—' }}</td><td>{{ node.formName || '—' }}</td><td>{{ node.allowChange === 1 ? 'Allow' : 'Not Allow' }}</td><td>{{ node.description || '—' }}</td><td>{{ node.creator }}</td><td>{{ node.createDate }}</td><td>{{ node.reviser || '—' }}</td><td>{{ node.reviseDate || '—' }}</td></tr><tr v-if="activeJob && !visibleDetails.length"><td colspan="12" class="empty">目前工作沒有節點；可由明細新增，或在 Draw 內建立階段。</td></tr><tr v-if="!activeJob"><td colspan="12" class="empty">沒有選取工作。</td></tr></tbody></table></div>
    </section>
    <section class="panel flow-overview"><div class="panel-heading"><div><h2>流程圖預覽</h2><p>同一階段的所有節點會被視為並行簽核；Draw 可整份調整階段與節點。</p></div><button class="primary" :disabled="!activeJob" @click="openDesigner">Draw／編輯流程</button></div><div v-if="overviewStages.length" class="overview-stages"><template v-for="(stage, index) in overviewStages" :key="stage.id"><article class="overview-stage"><strong>階段 {{ index + 1 }}</strong><div><span v-for="node in stage.nodes" :key="node.id" class="overview-node"><small>{{ node.nodeNoType === 0 ? 'GROUP' : 'FUNCTION' }}</small>{{ node.nodeText }}</span></div></article><span v-if="index < overviewStages.length - 1" class="overview-arrow">→</span></template></div><p v-else class="empty">目前沒有流程節點。</p></section>
    <section class="panel audit-panel"><div class="panel-heading"><div><h2>操作紀錄</h2><p>只記錄本頁 DEV 合成資料。</p></div></div><ul><li v-for="(entry, index) in audit" :key="`${entry}-${index}`">{{ entry }}</li></ul></section>

    </div>
    <div v-if="jobFormOpen" class="modal-backdrop" @click.self="jobFormOpen = false"><section class="modal" role="dialog" aria-modal="true" :aria-label="jobFormTitle"><header class="modal-heading"><div><p class="eyebrow">IU102 工作主檔</p><h2>{{ jobFormTitle }}</h2></div><button class="icon-button" aria-label="關閉" @click="jobFormOpen = false">×</button></header><div class="form-grid"><label>JobNo<input v-model="jobDraft.jobNo" :readonly="jobFormMode === 'edit'" @blur="normalizeJobNo" /></label><label class="wide">Description<textarea v-model="jobDraft.description" rows="4" /></label></div><p v-if="jobFormError" class="form-error" role="alert">{{ jobFormError }}</p><p class="hint">來源只驗 JobNo 不可空白，離開欄位時轉大寫。主檔 Copy 只新增 JobNo／Description，不複製明細；編輯依 DataStamp 更新。</p><footer class="modal-actions"><button @click="jobFormOpen = false">取消</button><button @click="saveJob(true)">Apply</button><button class="primary" @click="saveJob(false)">Confirm</button></footer></section></div>
    <div v-if="nodeFormOpen" class="modal-backdrop" @click.self="nodeFormOpen = false"><section class="modal" role="dialog" aria-modal="true" :aria-label="nodeFormTitle"><header class="modal-heading"><div><p class="eyebrow">IU102 節點明細</p><h2>{{ nodeFormTitle }}</h2></div><button class="icon-button" aria-label="關閉" @click="nodeFormOpen = false">×</button></header><div class="form-grid"><label>JobNo<input :value="activeJob?.jobNo" readonly /></label><label>JobSerialNo<input v-model.number="nodeDraft.jobSerialNo" type="number" step="any" :readonly="nodeFormMode === 'edit'" /></label><fieldset class="type-choice"><legend>節點類型</legend><label><input v-model.number="nodeDraft.nodeNoType" type="radio" :value="0" :disabled="nodeFormMode === 'edit'" @change="changeNodeType" />簽核群組</label><label><input v-model.number="nodeDraft.nodeNoType" type="radio" :value="1" :disabled="nodeFormMode === 'edit'" @change="changeNodeType" />簽核功能</label></fieldset><label>{{ nodeDraft.nodeNoType === 0 ? 'IssueGroupNo' : 'FunctionName' }}<select v-model="nodeDraft.nodeNo" :disabled="nodeFormMode === 'edit'"><option value="">請選擇</option><option v-for="option in nodeOptions" :key="option" :value="option">{{ option }}</option></select></label><label>WebURL<input v-model="nodeDraft.webUrl" /></label><label>FormName<select v-model="nodeDraft.formName"><option value="">（無）</option><option v-for="formName in formOptions" :key="formName" :value="formName">{{ formName }}</option></select></label><label>AllowChange<select v-model.number="nodeDraft.allowChange"><option :value="0">Not Allow</option><option :value="1">Allow</option></select></label><label class="wide">Description<textarea v-model="nodeDraft.description" rows="3" /></label></div><p v-if="nodeFormError" class="form-error" role="alert">{{ nodeFormError }}</p><p class="hint">來源只驗 JobNo、數字 JobSerialNo、NodeNoType 與群組／功能選項，並轉整數；Edit 鎖定階段及節點識別欄。新增 serial 不可超過現有最大值 + 1。</p><footer class="modal-actions"><button @click="nodeFormOpen = false">取消</button><button @click="saveNode(true)">Apply</button><button class="primary" @click="saveNode(false)">Confirm</button></footer></section></div>
    <div v-if="deleteJobsOpen" class="modal-backdrop" @click.self="deleteJobsOpen = false"><section class="modal confirm-modal" role="dialog" aria-modal="true" aria-label="確認刪除簽核工作"><p class="eyebrow">確認刪除</p><h2>刪除 {{ deleteJobNos.length }} 個簽核工作？</h2><ul><li v-for="jobNo in deleteJobNos" :key="jobNo">{{ jobNo }} · {{ jobs.find((job) => job.jobNo === jobNo)?.usedByMap ? '已被流程對應使用，來源會拒絕刪除' : '來源可刪除並一併移除節點明細' }}</li></ul><p>來源逐筆處理多筆刪除；中途失敗時，之前成功的項目不會復原。</p><footer class="modal-actions"><button @click="deleteJobsOpen = false">取消</button><button class="danger" @click="deleteJobs">確認刪除</button></footer></section></div>
    <div v-if="nodeDeleteOpen" class="modal-backdrop" @click.self="nodeDeleteOpen = false"><section class="modal confirm-modal" role="dialog" aria-modal="true" aria-label="確認刪除節點"><p class="eyebrow">確認刪除</p><h2>刪除流程節點？</h2><p>{{ nodeDeleteTarget?.jobSerialNo }} · {{ nodeDeleteTarget?.nodeNo }}</p><footer class="modal-actions"><button @click="nodeDeleteOpen = false">取消</button><button class="danger" @click="deleteSelectedNode">確認刪除</button></footer></section></div>

    <div v-if="designerOpen" class="modal-backdrop designer-backdrop" @click.self="designerOpen = false"><section class="designer-modal" role="dialog" aria-modal="true" aria-label="簽核流程圖 Draw"><header class="modal-heading"><div><p class="eyebrow">IU102 Draw</p><h2>{{ activeJob?.jobNo }} · 簽核流程</h2><p class="subtitle">從左至右依階段執行；同一階段中的節點並行。</p></div><button class="icon-button" aria-label="關閉" @click="designerOpen = false">×</button></header>
      <div class="designer-toolbar"><button @click="addDesignerStage">新增階段</button><span>階段順序代表重新計算後的 JobSerialNo。空階段套用時不會寫入節點。</span><button class="primary" @click="applyDesigner">套用整份流程</button></div>
      <div class="designer-body"><div class="stage-canvas"><template v-for="(stage, index) in designerStages" :key="stage.id"><article class="stage-card" :class="{ selected: activeStageId === stage.id }" @click="selectDesignerStage(stage)"><header><strong>階段 {{ index + 1 }}</strong><span>{{ stage.nodes.length }} 個並行節點</span></header><div v-if="stage.nodes.length" class="stage-nodes"><button v-for="node in stage.nodes" :key="node.id" class="flow-node" :class="{ selected: designerSelectedNodeId === node.id }" @click.stop="selectDesignerNode(node, stage)"><span class="node-kind">{{ node.nodeNoType === 0 ? 'GROUP' : 'FUNCTION' }}</span><strong>{{ node.nodeText }}</strong><small>{{ node.formName || '未指定 Form' }}</small><span class="allow-tag">{{ node.allowChange ? 'Allow' : 'Not Allow' }}</span><span class="node-delete" role="button" tabindex="0" aria-label="刪除節點" @click.stop="deleteDesignerNode(node, stage)" @keydown.enter.stop="deleteDesignerNode(node, stage)">×</span></button></div><p v-else class="stage-empty">此階段尚無節點</p><footer class="stage-actions"><button :disabled="index === 0" @click.stop="moveDesignerStage(index, -1)">← 前移</button><button :disabled="index === designerStages.length - 1" @click.stop="moveDesignerStage(index, 1)">後移 →</button><button class="danger-outline" @click.stop="removeDesignerStage(stage)">刪除階段</button></footer></article><span v-if="index < designerStages.length - 1" class="stage-arrow" aria-hidden="true">→</span></template><p v-if="!designerStages.length" class="canvas-empty">目前是空流程。新增階段以開始設計，空流程套用會清除所有節點。</p></div>
        <aside class="designer-editor"><h3>{{ designerSelectedNodeId ? '編輯選取節點' : '新增並行節點' }}</h3><p v-if="selectedDesignerStage">目標：階段 {{ designerStages.indexOf(selectedDesignerStage) + 1 }}</p><p v-else>請先新增或選取階段。</p><fieldset class="type-choice"><legend>節點類型</legend><label><input v-model.number="designerDraft.nodeNoType" type="radio" :value="0" @change="designerDraft.nodeNo = ''" />簽核群組</label><label><input v-model.number="designerDraft.nodeNoType" type="radio" :value="1" @change="designerDraft.nodeNo = ''" />簽核功能</label></fieldset><label>{{ designerDraft.nodeNoType === 0 ? 'IssueGroupNo' : 'FunctionName' }}<select v-model="designerDraft.nodeNo"><option value="">請選擇</option><option v-for="option in designerNodeOptions" :key="option" :value="option">{{ option }}</option></select></label><label>FormName<select v-model="designerDraft.formName"><option value="">（無）</option><option v-for="formName in formOptions" :key="formName" :value="formName">{{ formName }}</option></select></label><label>WebURL<input v-model="designerDraft.webUrl" /></label><label>AllowChange<select v-model.number="designerDraft.allowChange"><option :value="0">Not Allow</option><option :value="1">Allow</option></select></label><label>Description<textarea v-model="designerDraft.description" rows="2" /></label><button class="primary" :disabled="!selectedDesignerStage" @click="saveDesignerNode">{{ designerSelectedNodeId ? '儲存節點修改' : '加入此階段' }}</button><button v-if="designerSelectedNodeId || designerDraftDirty" @click="designerSelectedNodeId = ''; designerError = ''; Object.assign(designerDraft, { nodeNoType: 0, nodeNo: '', formName: '', webUrl: '', allowChange: 0, description: '' })">取消節點編輯</button><div class="designer-risk"><strong>來源規則</strong><span>多個同階節點代表並行核准；各階段按序相接。套用會把 NodeText 設成 NodeNo、Description 設空，再以主檔 DataStamp 保護整份替換。</span></div></aside></div>
      <p v-if="designerError" class="form-error" role="alert">{{ designerError }}</p><footer class="modal-actions"><button @click="designerOpen = false">取消</button><button class="primary" @click="applyDesigner">套用整份流程</button></footer>
    </section></div>
  </main>
  <main v-else class="issue-job-page">此模組只提供 DEV 合成資料預覽。</main>
</template>

<style scoped>
.issue-job-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f3f6fa;color:#182230;font:14px/1.45 "Segoe UI","Microsoft JhengHei",sans-serif}.page-heading,.header-actions,.query-row,.toolbar,.toolbar>div,.panel-heading,.modal-heading,.modal-actions,.toolbar-inline{display:flex;align-items:center;gap:10px}.page-heading{justify-content:space-between;max-width:1700px;margin:0 auto 16px}.page-heading h1{margin:2px 0;font-size:25px}.eyebrow{margin:0;color:#53708f;font-size:11px;font-weight:700;letter-spacing:.08em;text-transform:uppercase}.subtitle,.panel-heading p{margin:4px 0 0;color:#64748b}.dev-badge{border-radius:999px;background:#e8f3ff;color:#135b9c;padding:5px 10px;font-size:12px;font-weight:700}.notice,.impact-note,.panel{max-width:1700px;margin:0 auto 14px;border:1px solid #dbe3ed;border-radius:10px;background:#fff}.notice{padding:10px 14px;background:#f0f8ff;color:#24557c}.impact-note{display:flex;gap:10px;padding:11px 14px;background:#fff9e8;color:#66501d}.panel{padding:16px}.query-row{align-items:end}.query-row label{flex:1}.issue-job-page label{display:grid;gap:5px;color:#526174;font-size:12px;font-weight:600}.issue-job-page input:not([type=checkbox]):not([type=radio]),.issue-job-page textarea,.issue-job-page select{width:100%;min-width:0;border:1px solid #cbd5e1;border-radius:6px;padding:8px 9px;background:#fff;color:#172033;font:inherit}.issue-job-page button{border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#243244;padding:8px 11px;font:inherit;cursor:pointer}.issue-job-page button:hover:not(:disabled){border-color:#6c8db2;background:#f8fbff}.issue-job-page button:disabled{cursor:not-allowed;opacity:.48}.issue-job-page button.primary{border-color:#2268a8;background:#2268a8;color:#fff}.issue-job-page button.danger-outline{color:#a62f26}.panel-heading{justify-content:space-between}.panel-heading h2{margin:0;font-size:17px}.panel-heading>span{color:#64748b}.toolbar{justify-content:space-between;padding:12px 0}.toolbar>div,.toolbar-inline{flex-wrap:wrap}.table-wrap{overflow:auto;border:1px solid #e2e8f0;border-radius:8px}table{width:100%;border-collapse:collapse;white-space:nowrap}th,td{padding:9px 10px;border-bottom:1px solid #edf1f5;text-align:left}th{position:sticky;top:0;background:#f7f9fc;color:#536274;font-size:12px}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.active{background:#eaf3fb}.mono{font-family:Consolas,"Courier New",monospace}.empty,.canvas-empty{text-align:center;color:#78879a;padding:26px}.usage-used,.usage-free{display:inline-block;border-radius:999px;padding:3px 8px;font-size:11px}.usage-used{background:#fff0ed;color:#a0392d}.usage-free{background:#eaf8ef;color:#28733d}.audit-panel ul{margin:10px 0 0;padding-left:20px;color:#58677a}.audit-panel li{padding:3px 0}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:#14213280}.modal{width:min(680px,96vw);max-height:92vh;overflow:auto;border-radius:12px;background:#fff;padding:22px;box-shadow:0 24px 80px #0e1b2d40}.modal-heading{justify-content:space-between;margin-bottom:14px}.modal-heading h2{margin:3px 0 0}.icon-button{font-size:22px;line-height:1;padding:5px 10px}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}.wide{grid-column:1/-1}.form-error{color:#b42318;font-weight:600}.hint{padding:10px;border-radius:6px;background:#f5f8fb;color:#64748b;font-size:12px}.modal-actions{justify-content:flex-end;margin-top:16px}.type-choice{display:flex;align-items:center;gap:16px;border:1px solid #dbe3ed;border-radius:7px;padding:8px 10px}.type-choice legend{padding:0 5px;color:#526174;font-size:12px}.type-choice label{display:flex;align-items:center;gap:6px}.type-choice input{width:auto}.designer-backdrop{z-index:1100}.designer-modal{width:min(1500px,98vw);max-height:94vh;overflow:auto;border-radius:12px;background:#fff;padding:22px;box-shadow:0 24px 80px #0e1b2d40}.designer-modal>.modal-heading{align-items:flex-start}.designer-toolbar{display:flex;align-items:center;justify-content:space-between;gap:12px;margin:12px 0;padding:10px;border:1px solid #e2e8f0;border-radius:8px;background:#f7f9fc}.designer-toolbar span{flex:1;color:#64748b;font-size:12px}.designer-body{display:grid;grid-template-columns:minmax(0,1fr) 300px;gap:16px;min-height:340px}.stage-canvas{display:flex;align-items:flex-start;gap:14px;min-height:340px;overflow:auto;padding:18px;border:1px solid #dbe3ed;border-radius:8px;background:linear-gradient(#f9fbfd,#f2f6fa)}.stage-card{flex:0 0 230px;min-height:220px;border:1px dashed #315f91;border-radius:12px;background:#f8fbff;padding:12px}.stage-card.selected{box-shadow:0 0 0 2px #89b7df;background:#f1f8ff}.stage-card>header{display:flex;justify-content:space-between;gap:8px;color:#334b65}.stage-card>header span{color:#6b7d90;font-size:11px}.stage-nodes{display:grid;gap:8px;margin-top:12px}.flow-node{position:relative;display:grid;width:100%;gap:3px;padding:11px 25px 10px 11px!important;text-align:left;border-color:#8da8c4!important;background:#fff!important}.flow-node.selected{border-color:#2268a8!important;box-shadow:0 0 0 2px #bad8f0}.flow-node strong{overflow:hidden;text-overflow:ellipsis}.node-kind,.flow-node small,.allow-tag{color:#64748b;font-size:10px}.node-delete{position:absolute;top:6px;right:7px;color:#a0392d;font-size:18px}.stage-empty{margin:32px 0;text-align:center;color:#8492a2;font-size:12px}.stage-actions{display:flex;flex-wrap:wrap;gap:5px;margin-top:12px}.stage-actions button{padding:5px 7px;font-size:11px}.stage-arrow{padding-top:108px;color:#6083a4;font-size:24px}.designer-editor{display:grid;align-content:start;gap:10px;padding:14px;border:1px solid #dbe3ed;border-radius:8px}.designer-editor h3{margin:0;font-size:15px}.designer-editor p{margin:0;color:#64748b;font-size:12px}.designer-risk{display:grid;gap:5px;padding:10px;border-radius:7px;background:#fff8e7;color:#6b551c;font-size:11px}.designer-risk strong{font-size:12px}.canvas-empty{min-width:100%}@media(max-width:950px){.issue-job-page{padding:16px}.page-heading{align-items:flex-start}.header-actions{flex-direction:column}.impact-note{display:block}.impact-note span{display:block;margin-top:5px}.toolbar,.panel-heading{align-items:flex-start;flex-direction:column}.designer-body{grid-template-columns:1fr}.designer-toolbar{align-items:stretch;flex-direction:column}.stage-canvas{min-height:250px}.designer-editor{grid-row:1}.form-grid{grid-template-columns:1fr}.wide{grid-column:auto}}@media(max-width:560px){.query-row{flex-wrap:wrap}.query-row label{flex-basis:100%}.stage-card{flex-basis:195px}.designer-modal{padding:14px}}
.flow-overview .panel-heading{margin-bottom:12px}.overview-stages{display:flex;align-items:flex-start;gap:12px;overflow:auto;padding:8px}.overview-stage{flex:0 0 220px;border:1px dashed #315f91;border-radius:10px;background:#f8fbff;padding:12px}.overview-stage>strong{display:block;margin-bottom:10px;color:#334b65}.overview-stage>div{display:grid;gap:7px}.overview-node{display:grid;gap:3px;border:1px solid #b7c9da;border-radius:6px;background:#fff;padding:8px;font-family:Consolas,"Courier New",monospace}.overview-node small{color:#64748b;font:10px "Segoe UI",sans-serif}.overview-arrow{padding:48px 0;color:#6083a4;font-size:22px}.confirm-modal{width:min(580px,96vw)}.confirm-modal ul{margin:10px 0 0;padding-left:20px;color:#58677a}.issue-job-page button.danger{border-color:#c0392b;background:#c0392b;color:#fff}
</style>
