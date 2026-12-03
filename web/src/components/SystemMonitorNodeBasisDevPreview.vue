<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type EditMode = 'add' | 'edit' | 'copy'
type MonitorNode = {
  id: string; nodeIp: string; nodeName: string; serverName: string; port: string
  nodeEnable: 0 | 1; monitorFrequency: number; sendMail: 0 | 1; noticeGroupNo: string
  creator: string; createDate: string; reviser: string; reviseDate: string; dataStamp: number
}
type MonitorTarget = {
  id: string; nodeIp: string; nodeName: string; monitorNodeIp: string
  monitorNodeName: string; serverName: string; creator: string; createDate: string
}
type NodeDraft = {
  nodeIp: string; nodeName: string; serverName: string; port: string
  nodeEnable: boolean; monitorFrequency: string; sendMail: boolean; noticeGroups: string[]
}

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview && !!props.currentUserNo?.trim())
const userNo = computed(() => props.currentUserNo?.trim() || '')
const demoGroups = [
  { id: 'DEV-NOC', name: 'DEV-NOC｜監控中心（合成）' },
  { id: 'DEV-OPS', name: 'DEV-OPS｜系統維運（合成）' },
  { id: 'DEV-SYS', name: 'DEV-SYS｜系統管理（合成）' },
]

// Fabricated DEV fixtures. Leaving this page restores these initial rows.
const nodes = ref<MonitorNode[]>([
  { id: 'node-1', nodeIp: '192.0.2.10', nodeName: '監控代理－北區 A', serverName: 'node-a.demo.invalid', port: '443', nodeEnable: 1, monitorFrequency: 5, sendMail: 1, noticeGroupNo: 'DEV-NOC;DEV-OPS', creator: 'DEVUSER', createDate: '2026/11/25 09:10:00', reviser: 'DEVUSER', reviseDate: '2026/12/01 14:20:00', dataStamp: 3 },
  { id: 'node-2', nodeIp: '192.0.2.11', nodeName: '監控代理－北區 B', serverName: 'node-b.demo.invalid', port: '8443', nodeEnable: 1, monitorFrequency: 10, sendMail: 0, noticeGroupNo: '', creator: 'MOCK01', createDate: '2026/11/25 09:14:00', reviser: '', reviseDate: '', dataStamp: 1 },
  { id: 'node-3', nodeIp: '198.51.100.20', nodeName: '監控代理－中區', serverName: 'node-central.demo.invalid', port: '443', nodeEnable: 1, monitorFrequency: 3, sendMail: 1, noticeGroupNo: 'DEV-SYS', creator: 'DEVUSER', createDate: '2026/11/26 10:05:00', reviser: 'MOCK02', reviseDate: '2026/12/02 08:40:00', dataStamp: 4 },
  { id: 'node-4', nodeIp: '203.0.113.30', nodeName: '監控代理－南區', serverName: 'node-south.demo.invalid', port: '9443', nodeEnable: 0, monitorFrequency: 15, sendMail: 0, noticeGroupNo: '', creator: 'MOCK03', createDate: '2026/11/27 16:30:00', reviser: '', reviseDate: '', dataStamp: 0 },
])
const monitorTargets = ref<MonitorTarget[]>([
  { id: 'target-1', nodeIp: '192.0.2.10', nodeName: '監控代理－北區 A', monitorNodeIp: '192.0.2.11', monitorNodeName: '監控代理－北區 B', serverName: 'node-b.demo.invalid', creator: 'DEVUSER', createDate: '2026/11/25 09:18:00' },
  { id: 'target-2', nodeIp: '192.0.2.10', nodeName: '監控代理－北區 A', monitorNodeIp: '198.51.100.20', monitorNodeName: '監控代理－中區', serverName: 'node-central.demo.invalid', creator: 'DEVUSER', createDate: '2026/11/25 09:20:00' },
  { id: 'target-3', nodeIp: '198.51.100.20', nodeName: '監控代理－中區', monitorNodeIp: '192.0.2.10', monitorNodeName: '監控代理－北區 A', serverName: 'node-a.demo.invalid', creator: 'MOCK02', createDate: '2026/11/26 10:15:00' },
])

const initialNodes = nodes.value.map(row => ({ ...row }))
const initialTargets = monitorTargets.value.map(row => ({ ...row }))

const queryText = ref('')
const appliedQuery = ref('')
const activeNodeId = ref('node-1')
const selectedNodeIds = ref<string[]>(['node-1'])
const selectedTargetIds = ref<string[]>([])
const editorOpen = ref(false)
const targetEditorOpen = ref(false)
const deleteDialogOpen = ref(false)
const deleteTargetDialogOpen = ref(false)
const deleteNodesSnapshot = ref<MonitorNode[]>([])
const deleteTargetsSnapshot = ref<MonitorTarget[]>([])
const deleteSourceSnapshot = ref<MonitorNode | null>(null)
const editorSourceSnapshot = ref<MonitorNode | null>(null)
const targetSourceSnapshot = ref<MonitorNode | null>(null)
const targetCandidateSnapshot = ref<MonitorNode | null>(null)
const draftBaseline = ref('')
const targetBaseline = ref('')
const editorMode = ref<EditMode>('add')
const editingNodeId = ref('')
const formError = ref('')
const targetFormError = ref('')
let nextNodeId = 5
let nextTargetId = 4

const blankDraft = (): NodeDraft => ({ nodeIp: '', nodeName: '', serverName: '', port: '', nodeEnable: false, monitorFrequency: '5', sendMail: true, noticeGroups: [] })
const draft = reactive<NodeDraft>(blankDraft())
const targetDraft = reactive({ candidateId: '' })
const visibleNodes = computed(() => {
  const keyword = appliedQuery.value.trim().toLocaleLowerCase()
  return nodes.value.filter(node => !keyword || [node.nodeIp, node.nodeName].some(value => value.toLocaleLowerCase().includes(keyword)))
    .sort((left, right) => left.nodeIp.localeCompare(right.nodeIp) || left.nodeName.localeCompare(right.nodeName))
})
const queryDirty = computed(() => queryText.value.trim().toLocaleLowerCase() !== appliedQuery.value)
const activeNode = computed(() => visibleNodes.value.find(node => node.id === activeNodeId.value && selectedNodeIds.value.length === 1 && selectedNodeIds.value[0] === node.id) ?? null)
const visibleTargets = computed(() => activeNode.value ? monitorTargets.value
  .filter(target => target.nodeIp === activeNode.value?.nodeIp && target.nodeName === activeNode.value?.nodeName)
  .filter(target => nodes.value.some(node => node.nodeIp === target.monitorNodeIp && node.nodeName === target.monitorNodeName))
  .map(target => ({ ...target, serverName: nodes.value.find(node => node.nodeIp === target.monitorNodeIp && node.nodeName === target.monitorNodeName)!.serverName }))
  .sort((left, right) => left.monitorNodeIp.localeCompare(right.monitorNodeIp) || left.monitorNodeName.localeCompare(right.monitorNodeName)) : [])
const candidateNodes = computed(() => nodes.value.filter(node => !activeNode.value || node.id !== activeNode.value.id)
  .sort((left, right) => left.nodeIp.localeCompare(right.nodeIp) || left.nodeName.localeCompare(right.nodeName)))
const enabledCount = computed(() => nodes.value.filter(node => node.nodeEnable === 1).length)
const mailCount = computed(() => nodes.value.filter(node => node.sendMail === 1).length)
const selectedNodeCount = computed(() => visibleNodes.value.filter(node => selectedNodeIds.value.includes(node.id)).length)
const selectedTargetCount = computed(() => visibleTargets.value.filter(row => selectedTargetIds.value.includes(row.id)).length)
const isEditingNode = computed(() => editorMode.value === 'edit')
const editorTitle = computed(() => ({ add: '新增監控節點', edit: '修改監控節點', copy: '複製監控節點' }[editorMode.value]))

function toggleSelection(ids: string[], id: string): string[] {
  return ids.includes(id) ? ids.filter(value => value !== id) : [...ids, id]
}
function formatDate(value: string): string { return value || '—' }
function clearNodeSelection(): void { activeNodeId.value = ''; selectedNodeIds.value = []; selectedTargetIds.value = [] }
watch(queryText, () => { clearNodeSelection() }, { flush: 'sync' })
watch(() => [props.currentUserNo, usesDevelopmentPreview.value], () => {
  nodes.value = initialNodes.map(row => ({ ...row }))
  monitorTargets.value = initialTargets.map(row => ({ ...row }))
  queryText.value = ''; appliedQuery.value = ''; clearNodeSelection()
  if (usesDevelopmentPreview.value) { activeNodeId.value = 'node-1'; selectedNodeIds.value = ['node-1'] }
  editorOpen.value = false; targetEditorOpen.value = false; deleteDialogOpen.value = false; deleteTargetDialogOpen.value = false
  deleteNodesSnapshot.value = []; deleteTargetsSnapshot.value = []; deleteSourceSnapshot.value = null
  editorSourceSnapshot.value = null; targetSourceSnapshot.value = null; targetCandidateSnapshot.value = null
  Object.assign(draft, blankDraft()); targetDraft.candidateId = ''; formError.value = ''; targetFormError.value = ''
  nextNodeId = 5; nextTargetId = 4
}, { flush: 'sync' })
watch(() => targetDraft.candidateId, id => {
  const row = candidateNodes.value.find(node => node.id === id)
  targetCandidateSnapshot.value = row ? { ...row } : null
}, { flush: 'sync' })
function applySearch(): void {
  appliedQuery.value = queryText.value.trim().toLocaleLowerCase()
  clearNodeSelection()
}
function clearSearch(): void { queryText.value = ''; appliedQuery.value = ''; clearNodeSelection() }
function activateNode(id: string): void {
  if (!visibleNodes.value.some(row => row.id === id) || queryText.value.trim().toLocaleLowerCase() !== appliedQuery.value) return
  activeNodeId.value = id; selectedNodeIds.value = [id]; selectedTargetIds.value = []
}
function toggleNodeSelection(id: string): void {
  if (!visibleNodes.value.some(row => row.id === id) || queryText.value.trim().toLocaleLowerCase() !== appliedQuery.value) return
  selectedNodeIds.value = toggleSelection(selectedNodeIds.value, id)
  activeNodeId.value = selectedNodeIds.value.length === 1 ? selectedNodeIds.value[0] : ''
  selectedTargetIds.value = []
}

function openNodeEditor(mode: EditMode, node: MonitorNode | null = activeNode.value): void {
  if (!usesDevelopmentPreview.value || (mode !== 'add' && !activeNode.value)) return
  formError.value = ''
  editorMode.value = mode
  editorSourceSnapshot.value = node && mode !== 'add' ? { ...node } : null
  editingNodeId.value = mode === 'edit' ? node?.id ?? '' : ''
  const base = node && mode !== 'add' ? node : null
  Object.assign(draft, base ? {
    nodeIp: base.nodeIp, nodeName: base.nodeName, serverName: base.serverName, port: base.port,
    nodeEnable: base.nodeEnable === 1, monitorFrequency: String(base.monitorFrequency),
    sendMail: base.sendMail === 1, noticeGroups: base.noticeGroupNo ? base.noticeGroupNo.split(';').filter(Boolean) : [],
  } : blankDraft())
  draftBaseline.value = JSON.stringify(draft)
  editorOpen.value = true
}
function closeNodeEditor(): void {
  if (JSON.stringify(draft) !== draftBaseline.value && !window.confirm('表單尚有未保存的內容，是否放棄？')) return
  editorOpen.value = false; editorSourceSnapshot.value = null
}
function toggleGroup(groupId: string): void { draft.noticeGroups = toggleSelection(draft.noticeGroups, groupId) }
function validateNodeDraft(): string {
  const nodeIp = draft.nodeIp.trim()
  const nodeName = draft.nodeName.trim()
  const serverName = draft.serverName.trim()
  const port = draft.port.trim()
  const frequency = Number(draft.monitorFrequency)
  const ipv4Pattern = /^(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}$/
  if (!nodeIp) return '請輸入節點 IP。'
  if (!ipv4Pattern.test(nodeIp)) return '節點 IP 格式不正確，請輸入有效的 IPv4 位址。'
  if (!nodeName) return '請輸入節點名稱。'
  if (!serverName) return '請輸入服務主機名稱。'
  if (!/^\d+$/.test(port) || port.length > 5) return 'Port 必須是 5 位數以內的非負整數。'
  if (!/^\d+$/.test(draft.monitorFrequency) || !Number.isInteger(frequency) || frequency < 1 || frequency >= 99) return '監控頻率必須是 1 至 98 分鐘的整數。'
  if (draft.sendMail && draft.noticeGroups.length === 0) return '啟用告警郵件時，至少選擇一個通知群組。'
  if (nodes.value.some(node => node.id !== editingNodeId.value && node.nodeIp === nodeIp && node.nodeName === nodeName)) return '合成資料的節點 IP 與名稱不可重複，避免關聯來源無法區分。'
  if (nodes.value.some(node => node.id !== editingNodeId.value && node.nodeIp === nodeIp && node.port === port)) return '節點 IP 與 Port 已被其他監控節點使用。'
  if (nodes.value.some(node => node.id !== editingNodeId.value && node.nodeName === nodeName && node.serverName === serverName)) return '節點名稱與服務主機組合已存在。'
  return ''
}
function saveNode(closeAfterSave: boolean): void {
  if (!usesDevelopmentPreview.value || !editorOpen.value) return
  if (editorMode.value !== 'add' && (!editorSourceSnapshot.value || activeNode.value?.id !== editorSourceSnapshot.value.id || JSON.stringify(activeNode.value) !== JSON.stringify(editorSourceSnapshot.value))) { formError.value = '來源已變更，請重新開啟。'; return }
  formError.value = validateNodeDraft()
  if (formError.value) return
  const now = new Date().toLocaleString('zh-TW', { hour12: false })
  const groupNo = draft.sendMail ? draft.noticeGroups.join(';') : ''
  if (editorMode.value === 'edit') {
    const existing = nodes.value.find(node => node.id === editingNodeId.value)
    if (!existing) { formError.value = '找不到要修改的節點，請重新選取。'; return }
    Object.assign(existing, { serverName: draft.serverName.trim(), port: draft.port.trim(), nodeEnable: draft.nodeEnable ? 1 : 0,
      monitorFrequency: Number(draft.monitorFrequency), sendMail: draft.sendMail ? 1 : 0, noticeGroupNo: groupNo,
      reviser: userNo.value, reviseDate: now, dataStamp: existing.dataStamp + 1 })
    activeNodeId.value = existing.id
    selectedNodeIds.value = [existing.id]
    editorSourceSnapshot.value = { ...existing }
  } else {
    const created: MonitorNode = { id: 'node-' + nextNodeId++, nodeIp: draft.nodeIp.trim(), nodeName: draft.nodeName.trim(),
      serverName: draft.serverName.trim(), port: draft.port.trim(), nodeEnable: draft.nodeEnable ? 1 : 0,
      monitorFrequency: Number(draft.monitorFrequency), sendMail: draft.sendMail ? 1 : 0, noticeGroupNo: groupNo,
      creator: userNo.value, createDate: now, reviser: '', reviseDate: '', dataStamp: 0 }
    nodes.value.push(created)
    queryText.value = ''; appliedQuery.value = ''
    activeNodeId.value = created.id
    selectedNodeIds.value = [created.id]
    editorMode.value = 'edit'
    editingNodeId.value = created.id
    editorSourceSnapshot.value = { ...created }
  }
  draftBaseline.value = JSON.stringify(draft)
  if (closeAfterSave) { editorOpen.value = false; editorSourceSnapshot.value = null }
}
function requestDeleteNodes(): void {
  const rows = visibleNodes.value.filter(node => selectedNodeIds.value.includes(node.id))
  if (!usesDevelopmentPreview.value || !rows.length || rows.length !== selectedNodeIds.value.length || queryText.value.trim().toLocaleLowerCase() !== appliedQuery.value) return
  deleteNodesSnapshot.value = rows.map(row => ({ ...row }))
  deleteDialogOpen.value = true
}
function confirmDeleteNodes(): void {
  const snapshot = deleteNodesSnapshot.value
  const current = visibleNodes.value.filter(node => selectedNodeIds.value.includes(node.id))
  if (!usesDevelopmentPreview.value || !deleteDialogOpen.value || !snapshot.length || JSON.stringify(snapshot) !== JSON.stringify(current)) { deleteDialogOpen.value = false; return }
  const removing = new Set(snapshot.map(node => node.id))
  const removedKeys = new Set(snapshot.map(node => JSON.stringify([node.nodeIp, node.nodeName])))
  nodes.value = nodes.value.filter(node => !removing.has(node.id))
  monitorTargets.value = monitorTargets.value.filter(target => !removedKeys.has(JSON.stringify([target.nodeIp, target.nodeName])))
  clearNodeSelection(); deleteDialogOpen.value = false; deleteNodesSnapshot.value = []
}

function openTargetEditor(): void {
  if (!usesDevelopmentPreview.value || !activeNode.value) return
  targetFormError.value = ''
  targetSourceSnapshot.value = { ...activeNode.value }
  targetDraft.candidateId = candidateNodes.value[0]?.id ?? ''
  const candidate = candidateNodes.value.find(node => node.id === targetDraft.candidateId)
  targetCandidateSnapshot.value = candidate ? { ...candidate } : null
  targetBaseline.value = JSON.stringify(targetDraft)
  targetEditorOpen.value = true
}
function closeTargetEditor(): void {
  if (JSON.stringify(targetDraft) !== targetBaseline.value && !window.confirm('表單尚有未保存的內容，是否放棄？')) return
  targetEditorOpen.value = false; targetSourceSnapshot.value = null; targetCandidateSnapshot.value = null
}
function saveTarget(closeAfterSave: boolean): void {
  targetFormError.value = ''
  const source = activeNode.value
  const candidate = candidateNodes.value.find(node => node.id === targetDraft.candidateId)
  if (!usesDevelopmentPreview.value || !targetEditorOpen.value || !source || JSON.stringify(source) !== JSON.stringify(targetSourceSnapshot.value)) { targetFormError.value = '來源已變更，請重新開啟。'; return }
  if (!candidate || JSON.stringify(candidate) !== JSON.stringify(targetCandidateSnapshot.value)) { targetFormError.value = '目標已變更，請重新選擇。'; return }
  if (monitorTargets.value.some(target => target.nodeIp === source.nodeIp && target.nodeName === source.nodeName
    && target.monitorNodeIp === candidate.nodeIp && target.monitorNodeName === candidate.nodeName)) {
    targetFormError.value = '這個監控對象已經存在。'
    return
  }
  monitorTargets.value.push({ id: 'target-' + nextTargetId++, nodeIp: source.nodeIp, nodeName: source.nodeName,
    monitorNodeIp: candidate.nodeIp, monitorNodeName: candidate.nodeName, serverName: candidate.serverName,
    creator: userNo.value, createDate: new Date().toLocaleString('zh-TW', { hour12: false }) })
  source.reviser = userNo.value
  source.reviseDate = new Date().toLocaleString('zh-TW', { hour12: false })
  source.dataStamp += 1
  selectedTargetIds.value = []
  targetSourceSnapshot.value = { ...source }
  targetBaseline.value = JSON.stringify(targetDraft)
  if (closeAfterSave) { targetEditorOpen.value = false; targetSourceSnapshot.value = null; targetCandidateSnapshot.value = null }
}
function requestDeleteTargets(): void {
  const rows = visibleTargets.value.filter(row => selectedTargetIds.value.includes(row.id))
  if (!usesDevelopmentPreview.value || !activeNode.value || !rows.length || rows.length !== selectedTargetIds.value.length) return
  deleteSourceSnapshot.value = { ...activeNode.value }
  deleteTargetsSnapshot.value = rows.map(row => ({ ...row }))
  deleteTargetDialogOpen.value = true
}
function confirmDeleteTargets(): void {
  const rows = visibleTargets.value.filter(row => selectedTargetIds.value.includes(row.id))
  if (!usesDevelopmentPreview.value || !deleteTargetDialogOpen.value || !activeNode.value || JSON.stringify(activeNode.value) !== JSON.stringify(deleteSourceSnapshot.value) || !rows.length || JSON.stringify(rows) !== JSON.stringify(deleteTargetsSnapshot.value)) { deleteTargetDialogOpen.value = false; return }
  const removing = new Set(deleteTargetsSnapshot.value.map(row => row.id))
  monitorTargets.value = monitorTargets.value.filter(target => !removing.has(target.id))
  activeNode.value.reviser = userNo.value
  activeNode.value.reviseDate = new Date().toLocaleString('zh-TW', { hour12: false })
  activeNode.value.dataStamp += 1
  selectedTargetIds.value = []; deleteTargetDialogOpen.value = false; deleteTargetsSnapshot.value = []; deleteSourceSnapshot.value = null
}

</script>

<template>
  <main class="monitor-node-page">
    <div class="page-heading" :inert="editorOpen || targetEditorOpen || deleteDialogOpen || deleteTargetDialogOpen">
      <div><p class="eyebrow">SYSTEM MONITORING · SS601</p><h1>監控節點設定</h1><p class="page-summary">維護監控代理節點、監控頻率、告警群組與節點間的監控對象。</p></div>
      <button class="quiet-button" type="button" @click="emit('close')">關閉</button>
    </div>
    <template v-if="usesDevelopmentPreview">
    <div class="dev-banner"><span class="dev-dot"></span>DEV 假資料｜只在記憶體模擬，不呼叫 MES Service、Oracle、PostgreSQL 或正式 API；離開頁面後還原。</div>


    <div :inert="editorOpen || targetEditorOpen || deleteDialogOpen || deleteTargetDialogOpen" style="display: contents">
    <section class="summary-grid">
      <article class="summary-card"><span>節點總數</span><strong>{{ nodes.length }}</strong><small>包含啟用與停用節點</small></article>
      <article class="summary-card"><span>監控中</span><strong>{{ enabledCount }}</strong><small>NodeEnable = 1</small></article>
      <article class="summary-card"><span>郵件告警</span><strong>{{ mailCount }}</strong><small>已設定通知群組</small></article>
      <article class="summary-card"><span>目前監控對象</span><strong>{{ visibleTargets.length }}</strong><small>{{ activeNode?.nodeName || '尚未選取節點' }}</small></article>
    </section>

    <section class="panel">
      <div class="panel-heading"><div><h2>監控節點主檔</h2><p>依節點 IP 或名稱篩選；選取節點後，下方顯示其監控對象。</p></div><span class="record-count">{{ visibleNodes.length }} / {{ nodes.length }} 筆</span></div>
      <div class="toolbar">
        <form class="search-form" @submit.prevent="applySearch">
          <label class="search-box"><span aria-hidden="true">⌕</span><input v-model="queryText" type="search" placeholder="搜尋節點 IP 或名稱" /></label>
          <button class="primary-button" type="submit">查詢</button><button class="quiet-button" type="button" @click="clearSearch">清除</button>
        </form>
        <div class="toolbar-actions">
          <button class="primary-button" type="button" @click="openNodeEditor('add', null)">＋ 新增</button>
          <button class="quiet-button" type="button" :disabled="!activeNode" @click="openNodeEditor('edit')">修改</button>
          <button class="quiet-button" type="button" :disabled="!activeNode" @click="openNodeEditor('copy')">複製</button>
          <button class="danger-button" type="button" :disabled="!selectedNodeCount && !activeNode" @click="requestDeleteNodes">刪除{{ selectedNodeCount > 1 ? ' (' + selectedNodeCount + ')' : '' }}</button>
        </div>
      </div>
      <div class="table-scroll">
        <table class="data-table master-table">
          <thead><tr><th class="check-col">選取</th><th>節點 IP / 名稱</th><th>服務主機</th><th class="number-col">Port</th><th>狀態</th><th class="number-col">頻率</th><th>郵件</th><th>通知群組</th><th>異動資訊</th></tr></thead>
          <tbody>
            <tr v-for="node in visibleNodes" :key="node.id" :class="{ active: activeNodeId === node.id }" @click="activateNode(node.id)">
              <td class="check-col" @click.stop><input :checked="selectedNodeIds.includes(node.id)" :disabled="queryDirty" type="checkbox" :aria-label="'選取 ' + node.nodeName" @change="toggleNodeSelection(node.id)" /></td>
              <td><strong class="primary-cell">{{ node.nodeIp }}</strong><span class="secondary-cell">{{ node.nodeName }}</span></td>
              <td class="mono-cell">{{ node.serverName }}</td><td class="number-col">{{ node.port }}</td>
              <td><span class="state-pill" :class="node.nodeEnable ? 'enabled' : 'disabled'">{{ node.nodeEnable ? '啟用' : '停用' }}</span></td>
              <td class="number-col">{{ node.monitorFrequency }} 分</td><td><span class="mail-state" :class="{ on: node.sendMail === 1 }">{{ node.sendMail ? '啟用' : '關閉' }}</span></td>
              <td class="group-cell">{{ node.noticeGroupNo || '—' }}</td>
              <td><span class="secondary-cell">{{ node.reviser || node.creator }}</span><span class="tertiary-cell">{{ formatDate(node.reviseDate || node.createDate) }}</span></td>
            </tr>
            <tr v-if="visibleNodes.length === 0"><td colspan="9" class="empty-cell">沒有符合條件的監控節點。</td></tr>
          </tbody>
        </table>
      </div>
      <div class="panel-footnote">來源鍵：NodeIPAddress + NodeName。Core 另以 IP + Port、名稱 + ServerName 檢查重複。</div>
    </section>

    <section class="panel">
      <div class="panel-heading detail-heading">
        <div><p class="eyebrow">NODE RELATIONSHIPS</p><h2>監控對象 <span v-if="activeNode" class="selected-node-label">{{ activeNode.nodeIp }} · {{ activeNode.nodeName }}</span></h2><p>目標節點名稱與 ServerName 由節點主檔帶入。</p></div>
        <div class="toolbar-actions"><button class="primary-button" type="button" :disabled="!activeNode || candidateNodes.length === 0" @click="openTargetEditor">＋ 新增對象</button><button class="danger-button" type="button" :disabled="!selectedTargetCount" @click="requestDeleteTargets">刪除{{ selectedTargetCount ? ' (' + selectedTargetCount + ')' : '' }}</button></div>
      </div>
      <div class="table-scroll">
        <table class="data-table target-table">
          <thead><tr><th class="check-col">選取</th><th>監控節點 IP / 名稱</th><th>ServerName</th><th>建立者</th><th>建立時間</th></tr></thead>
          <tbody>
            <tr v-for="target in visibleTargets" :key="target.id">
              <td class="check-col"><input :checked="selectedTargetIds.includes(target.id)" type="checkbox" :aria-label="'選取監控對象 ' + target.monitorNodeName" @change="selectedTargetIds = toggleSelection(selectedTargetIds, target.id)" /></td>
              <td><strong class="primary-cell">{{ target.monitorNodeIp }}</strong><span class="secondary-cell">{{ target.monitorNodeName }}</span></td>
              <td class="mono-cell">{{ target.serverName }}</td><td>{{ target.creator }}</td><td>{{ formatDate(target.createDate) }}</td>
            </tr>
            <tr v-if="!activeNode || visibleTargets.length === 0"><td colspan="5" class="empty-cell">{{ activeNode ? '這個節點尚未設定監控對象。' : '請先從上方選取監控節點。' }}</td></tr>
          </tbody>
        </table>
      </div>
      <div class="panel-footnote">刪除主節點時，DEV 模擬來源方向的明細刪除；WinForms Core 會清除該節點的其他監控資料，目標方向殘留明細則會被查詢的 inner join 隱藏。</div>
    </section>

    </div>
    <div v-if="editorOpen" class="modal-backdrop" @click.self="closeNodeEditor">
      <section class="editor-modal" role="dialog" aria-modal="true" :aria-label="editorTitle">
        <header class="modal-heading"><div><p class="eyebrow">SS601 · {{ editorMode.toUpperCase() }}</p><h2>{{ editorTitle }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeNodeEditor">×</button></header>
        <div class="modal-content">
          <div class="form-grid">
            <label class="field"><span>節點 IP <b>*</b></span><input v-model.trim="draft.nodeIp" :disabled="isEditingNode" placeholder="例如 192.0.2.40" autocomplete="off" /></label>
            <label class="field"><span>節點名稱 <b>*</b></span><input v-model.trim="draft.nodeName" :disabled="isEditingNode" placeholder="輸入節點名稱" /></label>
            <label class="field"><span>服務主機名稱 <b>*</b></span><input v-model.trim="draft.serverName" placeholder="例如 node.demo.invalid" /></label>
            <label class="field"><span>Port <b>*</b></span><input v-model.trim="draft.port" inputmode="numeric" placeholder="0–99999" /></label>
            <label class="field"><span>監控頻率（分鐘）<b>*</b></span><input v-model.trim="draft.monitorFrequency" inputmode="numeric" placeholder="1–98" /></label>
            <fieldset class="field option-field"><legend>節點監控</legend><label class="radio-option"><input v-model="draft.nodeEnable" type="radio" :value="true" />啟用</label><label class="radio-option"><input v-model="draft.nodeEnable" type="radio" :value="false" />停用</label></fieldset>
            <fieldset class="field option-field"><legend>寄送告警郵件</legend><label class="radio-option"><input v-model="draft.sendMail" type="radio" :value="true" />是</label><label class="radio-option"><input v-model="draft.sendMail" type="radio" :value="false" />否</label></fieldset>
            <fieldset class="field group-field" :disabled="!draft.sendMail">
              <legend>通知群組 <b v-if="draft.sendMail">*</b></legend>
              <label v-for="group in demoGroups" :key="group.id" class="check-option"><input :checked="draft.noticeGroups.includes(group.id)" :disabled="!draft.sendMail" type="checkbox" @change="toggleGroup(group.id)" /><span>{{ group.name }}</span></label>
              <small>已選：{{ draft.noticeGroups.length ? draft.noticeGroups.join(';') : '尚未選擇' }}</small>
            </fieldset>
          </div>
          <p v-if="formError" class="form-error" role="alert">{{ formError }}</p>
          <p class="form-note">修改時節點 IP 與名稱鎖定。Port 限 5 位數內非負整數；監控頻率限 1–98 分鐘。</p>
        </div>
        <footer class="modal-actions"><button class="quiet-button" type="button" @click="closeNodeEditor">取消</button><button class="quiet-button" type="button" @click="saveNode(false)">套用</button><button class="primary-button" type="button" @click="saveNode(true)">確認</button></footer>
      </section>
    </div>

    <div v-if="targetEditorOpen" class="modal-backdrop" @click.self="closeTargetEditor">
      <section class="editor-modal compact-modal" role="dialog" aria-modal="true" aria-label="新增監控對象">
        <header class="modal-heading"><div><p class="eyebrow">SS601 · ADD RELATIONSHIP</p><h2>新增監控對象</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeTargetEditor">×</button></header>
        <div class="modal-content">
          <div v-if="activeNode" class="source-node-card"><span>來源節點</span><strong>{{ activeNode.nodeIp }} · {{ activeNode.nodeName }}</strong></div>
          <label class="field"><span>目標監控節點 <b>*</b></span><select v-model="targetDraft.candidateId"><option value="" disabled>請選擇目標節點</option><option v-for="node in candidateNodes" :key="node.id" :value="node.id">{{ node.nodeIp }} · {{ node.nodeName }}（{{ node.serverName }}）</option></select></label>
          <p v-if="targetFormError" class="form-error" role="alert">{{ targetFormError }}</p><p class="form-note">不可將節點加入自己的監控清單。新增或刪除對象會更新主檔 DataStamp。</p>
        </div>
        <footer class="modal-actions"><button class="quiet-button" type="button" @click="closeTargetEditor">取消</button><button class="quiet-button" type="button" @click="saveTarget(false)">套用</button><button class="primary-button" type="button" @click="saveTarget(true)">確認</button></footer>
      </section>
    </div>

    <div v-if="deleteDialogOpen" class="modal-backdrop" @click.self="deleteDialogOpen = false">
      <section class="confirm-modal" role="dialog" aria-modal="true" aria-label="確認刪除監控節點"><div class="confirm-icon">!</div><h2>刪除 {{ deleteNodesSnapshot.length }} 個監控節點？</h2><p>WinForms Core 會移除此節點作為來源的明細與其他監控設定。DEV 只更動記憶體假資料。</p><p>{{ deleteNodesSnapshot.map(row => row.nodeIp + " / " + row.nodeName).join("、") }}</p><footer class="modal-actions"><button class="quiet-button" type="button" @click="deleteDialogOpen = false">取消</button><button class="danger-button" type="button" @click="confirmDeleteNodes">確認刪除</button></footer></section>
    </div>
    <div v-if="deleteTargetDialogOpen" class="modal-backdrop" @click.self="deleteTargetDialogOpen = false">
      <section class="confirm-modal" role="dialog" aria-modal="true" aria-label="確認刪除監控對象"><div class="confirm-icon">!</div><h2>刪除 {{ deleteTargetsSnapshot.length }} 個監控對象？</h2><p>來源：{{ deleteSourceSnapshot?.nodeIp }} / {{ deleteSourceSnapshot?.nodeName }}。目標：{{ deleteTargetsSnapshot.map(row => row.monitorNodeIp + " / " + row.monitorNodeName).join("、") }}。這會更新合成 DataStamp。</p><footer class="modal-actions"><button class="quiet-button" type="button" @click="deleteTargetDialogOpen = false">取消</button><button class="danger-button" type="button" @click="confirmDeleteTargets">確認刪除</button></footer></section>
    </div>
    </template>
    <div v-else class="dev-banner pending-banner">此功能目前僅提供 DEV 假資料預覽，請確認登入身分；正式 API 與資料庫尚未接入。</div>
  </main>
</template>

<style scoped>
.monitor-node-page { --ink:#1b2738; --muted:#718096; --line:#e2e8f0; --blue:#2563eb; display:flex; flex-direction:column; gap:18px; min-height:100%; padding:24px clamp(16px,2vw,32px) 36px; color:var(--ink); background:#f7f9fc; }
.page-heading,.panel-heading,.toolbar,.search-form,.toolbar-actions,.modal-heading,.modal-actions { display:flex; align-items:center; justify-content:space-between; gap:12px; }
.page-heading { align-items:flex-start; } .eyebrow { margin:0 0 6px; color:#687b96; font-size:11px; font-weight:800; letter-spacing:.12em; }
h1,h2,p { margin-top:0; } h1 { margin-bottom:6px; font-size:clamp(23px,2.2vw,30px); letter-spacing:-.025em; } h2 { margin-bottom:4px; font-size:18px; }
.page-summary,.panel-heading p { margin:0; color:var(--muted); font-size:13px; }
.dev-banner { display:flex; align-items:center; gap:9px; padding:11px 14px; border:1px solid #b9ddcf; border-radius:10px; color:#176246; background:#effaf5; font-size:12px; }
.pending-banner { border-color:#f0d9a8; color:#785515; background:#fff9e9; } .dev-dot { width:8px; height:8px; flex:0 0 8px; border-radius:50%; background:#22a06b; box-shadow:0 0 0 3px #d6f2e5; }
.summary-grid { display:grid; grid-template-columns:repeat(4,minmax(130px,1fr)); gap:12px; } .summary-card,.panel { border:1px solid var(--line); border-radius:12px; background:#fff; box-shadow:0 3px 12px #24365308; }
.summary-card { display:flex; flex-direction:column; gap:5px; padding:15px 17px; } .summary-card span { color:#6c7b90; font-size:12px; font-weight:650; } .summary-card strong { font-size:25px; line-height:1.1; } .summary-card small { overflow:hidden; color:#8491a4; font-size:11px; text-overflow:ellipsis; white-space:nowrap; }
.panel { overflow:hidden; } .panel-heading { padding:18px 20px 14px; } .record-count { flex:0 0 auto; padding:5px 9px; border-radius:20px; color:#47617d; background:#eef3f9; font-size:11px; font-weight:700; }
.toolbar { flex-wrap:wrap; padding:0 20px 14px; } .search-form { justify-content:flex-start; flex:1 1 360px; } .search-box { display:flex; align-items:center; gap:8px; width:min(430px,100%); height:36px; padding:0 10px; border:1px solid var(--line); border-radius:8px; color:#7990aa; background:#fff; }
.search-box span { font-size:20px; line-height:1; } .search-box input { width:100%; min-width:0; border:0; outline:0; color:var(--ink); background:transparent; font:inherit; font-size:12px; } .toolbar-actions { justify-content:flex-end; flex-wrap:wrap; }
button { border:0; font:inherit; cursor:pointer; } button:disabled { cursor:not-allowed; opacity:.45; } .primary-button,.quiet-button,.danger-button { min-height:34px; padding:0 13px; border:1px solid transparent; border-radius:7px; font-size:12px; font-weight:700; }
.primary-button { color:#fff; background:var(--blue); } .primary-button:hover:not(:disabled) { background:#1d4ed8; } .quiet-button { border-color:#dce4ee; color:#42536a; background:#fff; } .quiet-button:hover:not(:disabled) { border-color:#afc1d8; background:#f7f9fc; }
.danger-button { border-color:#f1d4d2; color:#b42318; background:#fff8f7; } .danger-button:hover:not(:disabled) { border-color:#e5aaa5; background:#fff0ee; }
.table-scroll { width:100%; overflow-x:auto; } .data-table { width:100%; border-collapse:collapse; font-size:12px; text-align:left; } .data-table th { padding:10px 12px; border-top:1px solid #edf1f6; border-bottom:1px solid #e6ebf2; color:#69798e; background:#fafbfd; font-size:10px; font-weight:800; letter-spacing:.04em; white-space:nowrap; }
.data-table td { padding:11px 12px; border-bottom:1px solid #edf1f5; color:#38485e; vertical-align:middle; } .data-table tbody tr { transition:background .12s ease; } .data-table tbody tr:not(.active):hover { background:#fafcff; } .data-table tbody tr.active { background:#eef5ff; } .data-table tbody tr.active td:first-child { box-shadow:inset 3px 0 0 #4285f4; }
.check-col { width:45px; padding-right:3px!important; padding-left:16px!important; } input[type=checkbox],input[type=radio] { accent-color:#2768d8; } .primary-cell,.secondary-cell,.tertiary-cell { display:block; } .primary-cell { color:#22354d; font-size:12px; font-weight:750; } .secondary-cell { margin-top:4px; color:#62748b; font-size:11px; } .tertiary-cell { margin-top:3px; color:#8693a4; font-size:10px; white-space:nowrap; }
.mono-cell { color:#51647d!important; font-family:ui-monospace,SFMono-Regular,Consolas,monospace; font-size:11px!important; white-space:nowrap; } .number-col { text-align:right!important; white-space:nowrap; } .group-cell { max-width:170px; color:#657790!important; font-family:ui-monospace,SFMono-Regular,Consolas,monospace; font-size:10px!important; overflow-wrap:anywhere; }
.state-pill { display:inline-flex; padding:4px 8px; border-radius:20px; font-size:10px; font-weight:750; } .state-pill.enabled { color:#13754f; background:#e1f6ec; } .state-pill.disabled { color:#707d8d; background:#edf0f4; } .mail-state { color:#8190a3; font-size:11px; } .mail-state.on { color:#23734f; font-weight:700; }
.empty-cell { padding:28px!important; color:#8290a3!important; text-align:center; } .panel-footnote { padding:10px 20px 13px; color:#8390a2; font-size:10px; } .detail-heading { align-items:flex-end; } .selected-node-label { margin-left:6px; color:#6a7f9a; font-size:12px; font-weight:500; } .target-table { min-width:690px; } .master-table { min-width:1100px; }
.modal-backdrop { position:fixed; z-index:1000; inset:0; display:grid; place-items:center; overflow:auto; padding:22px; background:#12213980; backdrop-filter:blur(3px); } .editor-modal,.confirm-modal { width:min(650px,100%); border:1px solid #dce4ed; border-radius:14px; background:#fff; box-shadow:0 24px 70px #0e203a3d; } .compact-modal { width:min(480px,100%); }
.modal-heading { padding:20px 22px 16px; border-bottom:1px solid #edf1f5; } .modal-heading h2 { margin:0; font-size:20px; } .icon-button { width:32px; height:32px; border-radius:7px; color:#748197; background:transparent; font-size:24px; line-height:1; } .icon-button:hover { color:#25344a; background:#f0f3f7; }
.modal-content { display:flex; flex-direction:column; gap:14px; max-height:min(66vh,640px); overflow:auto; padding:20px 22px; } .form-grid { display:grid; grid-template-columns:repeat(2,minmax(0,1fr)); gap:14px 16px; } .field { display:flex; flex-direction:column; gap:7px; min-width:0; color:#465970; font-size:12px; font-weight:700; }
.field>span,.field legend { color:#42546c; font-size:11px; font-weight:750; } .field b { color:#d0453f; } .field input:not([type=checkbox]):not([type=radio]),.field select { width:100%; height:37px; padding:0 10px; border:1px solid #dbe3ed; border-radius:7px; outline:none; color:#26384f; background:#fff; font:inherit; font-weight:500; }
.field input:focus,.field select:focus { border-color:#69a0ef; box-shadow:0 0 0 3px #dceaff; } .field input:disabled { color:#738095; background:#f3f5f8; } .option-field { display:flex; flex-direction:row; align-items:center; gap:14px; min-height:46px; margin:0; padding:7px 0; border:0; } .option-field legend { float:left; width:100%; margin-bottom:8px; }
.radio-option,.check-option { display:inline-flex; align-items:center; gap:6px; color:#52647b; font-size:11px; font-weight:500; } .group-field { grid-column:1/-1; display:grid; grid-template-columns:repeat(2,minmax(0,1fr)); gap:10px; margin:0; padding:13px; border:1px solid #e3e9f1; border-radius:9px; background:#fafbfd; } .group-field legend { padding:0 5px; } .group-field small { grid-column:1/-1; color:#7e8ca0; font-size:10px; font-weight:500; overflow-wrap:anywhere; }
.form-error { margin:0; padding:10px 12px; border:1px solid #f0c7c3; border-radius:7px; color:#a52822; background:#fff4f3; font-size:11px; } .form-note { margin:0; color:#8290a3; font-size:10px; line-height:1.55; } .modal-actions { justify-content:flex-end; padding:14px 22px 18px; border-top:1px solid #edf1f5; }
.source-node-card { display:flex; flex-direction:column; gap:5px; padding:12px 13px; border:1px solid #e2e9f2; border-radius:8px; background:#f8fafd; } .source-node-card span { color:#7a899d; font-size:10px; } .source-node-card strong { color:#314760; font-size:12px; }
.confirm-modal { width:min(410px,100%); padding:22px; } .confirm-icon { display:grid; place-items:center; width:34px; height:34px; border-radius:50%; color:#b54708; background:#fff0d6; font-size:18px; font-weight:800; } .confirm-modal h2 { margin:14px 0 7px; font-size:18px; } .confirm-modal p { margin-bottom:18px; color:#718096; font-size:12px; line-height:1.6; } .confirm-modal .modal-actions { padding:14px 0 0; }
.sr-only { position:absolute; width:1px; height:1px; overflow:hidden; clip:rect(0,0,0,0); white-space:nowrap; }
@media(max-width:900px) { .summary-grid { grid-template-columns:repeat(2,minmax(0,1fr)); } .toolbar { align-items:flex-start; } .toolbar-actions { justify-content:flex-start; } .detail-heading { align-items:flex-start; flex-direction:column; } }
@media(max-width:620px) { .monitor-node-page { padding:16px 12px 26px; } .summary-grid { gap:8px; } .summary-card { padding:12px; } .toolbar { padding-right:12px; padding-left:12px; } .search-form { flex-wrap:wrap; } .search-box { flex-basis:100%; } .form-grid { grid-template-columns:1fr; } .group-field { grid-column:auto; } .modal-backdrop { padding:12px; } .modal-heading,.modal-content { padding-right:16px; padding-left:16px; } .modal-actions { padding-right:16px; padding-left:16px; } .page-heading { align-items:center; } }
</style>
