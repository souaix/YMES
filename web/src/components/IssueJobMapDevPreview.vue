<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type TimeUpAction = 0 | 1 | 2
type MapNode = {
  id: string; issueNo: string; jobNo: string; jobSerialNo: number; nodeNoType: 0 | 1; nodeNo: string
  limitTime: number | null; timeUpAction: TimeUpAction | null; hurryTime: number | null
  webUrl: string; formName: string; dataStamp: number; creator: string; createDate: string; reviser: string; reviseDate: string
}
type IssueMap = {
  issueNo: string; jobNo: string; securityLevel: number; priority: number; limitTime: number; timeUpAction: TimeUpAction
  hurryTime: number; description: string; dataStamp: number; creator: string; createDate: string; reviser: string; reviseDate: string; details: MapNode[]
}
type JobNodeSeed = { jobSerialNo: number; nodeNoType: 0 | 1; nodeNo: string; webUrl: string; formName: string }
type MapMode = 'add' | 'edit' | 'copy'

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview)
const userNo = computed(() => props.currentUserNo.trim() || 'DEV01')
const fixtureDate = '2026-12-03'
let nodeId = 100
const nextNodeId = () => `dev-map-node-${nodeId++}`
const jobSeeds: Record<string, JobNodeSeed[]> = {
  QUALITY_RELEASE: [
    { jobSerialNo: 1, nodeNoType: 0, nodeNo: 'QUALITY_REVIEW', webUrl: '', formName: 'frmWFQualityReview' },
    { jobSerialNo: 1, nodeNoType: 0, nodeNo: 'LAB_REVIEW', webUrl: '', formName: 'frmWFLabReview' },
    { jobSerialNo: 2, nodeNoType: 1, nodeNo: 'DEV_QC_RELEASE', webUrl: '/dev/quality/release', formName: 'frmWFQualityRelease' },
  ],
  ENGINEERING_CHANGE: [
    { jobSerialNo: 1, nodeNoType: 0, nodeNo: 'ENGINEERING_REVIEW', webUrl: '', formName: 'frmWFEngineeringReview' },
    { jobSerialNo: 2, nodeNoType: 1, nodeNo: 'DEV_ECN_APPROVAL', webUrl: '/dev/engineering/change', formName: 'frmWFEcnApproval' },
  ],
  SCRAP_APPROVAL: [],
}
const functionOptions = ['DEV_WO_RELEASE', 'DEV_IQC_HOLD', 'DEV_ECN_CHANGE', 'DEV_SCRAP_REQUEST']
const jobOptions = Object.keys(jobSeeds)
const formOptions = ['frmWFQualityReview', 'frmWFLabReview', 'frmWFQualityRelease', 'frmWFEngineeringReview', 'frmWFEcnApproval', 'frmWFScrapApproval']
const initialMaps = (): IssueMap[] => [
  {
    issueNo: 'DEV_WO_RELEASE', jobNo: 'QUALITY_RELEASE', securityLevel: 1, priority: 5, limitTime: 24, timeUpAction: 0, hurryTime: 4,
    description: 'DEV：工單放行簽核流程', dataStamp: 3, creator: 'DEV02', createDate: `${fixtureDate} 08:30:00`, reviser: 'DEV01', reviseDate: `${fixtureDate} 09:10:00`,
    details: jobSeeds.QUALITY_RELEASE.map((item, index) => ({ ...item, id: `seed-map-node-${index + 1}`, issueNo: 'DEV_WO_RELEASE', jobNo: 'QUALITY_RELEASE', limitTime: index === 2 ? 8 : null, timeUpAction: index === 2 ? 0 : null, hurryTime: index === 2 ? 2 : null, dataStamp: index === 2 ? 1 : 0, creator: 'DEV02', createDate: `${fixtureDate} 08:30:00`, reviser: '', reviseDate: '' })),
  },
  {
    issueNo: 'DEV_IQC_HOLD', jobNo: 'ENGINEERING_CHANGE', securityLevel: 0, priority: 7, limitTime: 12, timeUpAction: 2, hurryTime: 0,
    description: 'DEV：來料檢驗暫停簽核', dataStamp: 1, creator: 'DEV03', createDate: `${fixtureDate} 08:50:00`, reviser: '', reviseDate: '',
    details: jobSeeds.ENGINEERING_CHANGE.map((item, index) => ({ ...item, id: `seed-iqc-node-${index + 1}`, issueNo: 'DEV_IQC_HOLD', jobNo: 'ENGINEERING_CHANGE', limitTime: null, timeUpAction: null, hurryTime: null, dataStamp: 0, creator: 'DEV03', createDate: `${fixtureDate} 08:50:00`, reviser: '', reviseDate: '' })),
  },
]
const maps = ref<IssueMap[]>(initialMaps())

const searchDraft = ref('')
const searchApplied = ref('')
const queryDirty = computed(() => searchDraft.value.trim() !== searchApplied.value)
const filteredMaps = computed(() => maps.value.filter((item) => !searchApplied.value || item.issueNo.toUpperCase().includes(searchApplied.value.toUpperCase())).sort((a, b) => a.issueNo.localeCompare(b.issueNo)))
const activeIssueNo = ref('')
const activeMap = computed(() => !queryDirty.value && selectedIssueNos.value.length === 1 ? filteredMaps.value.find(item => item.issueNo === selectedIssueNos.value[0] && item.issueNo === activeIssueNo.value) ?? null : null)
const visibleDetails = computed(() => [...(activeMap.value?.details ?? [])].sort((a, b) => a.jobSerialNo - b.jobSerialNo || a.nodeNo.localeCompare(b.nodeNo)))
const selectedIssueNos = ref<string[]>([])
const selectedNodeId = ref('')
const allVisibleSelected = computed(() => filteredMaps.value.length > 0 && filteredMaps.value.every((item) => selectedIssueNos.value.includes(item.issueNo)))
const actionName = (value: number | null) => value === 0 ? 'Approve' : value === 1 ? 'Reject' : value === 2 ? 'No Action' : '—'
const notice = ref('DEV 合成資料；不連資料庫或 Issue Service。主檔與節點變更只保存在本頁記憶體。')
const audit = ref<string[]>(['載入 2 筆 DEV 流程對應；明細是由對應簽核工作複製的節點快照。'])
function recordAction(message: string): void { notice.value = message; audit.value = [message, ...audit.value].slice(0, 8) }
function selectMap(item: IssueMap): void { if (!dev.value || modalOpen.value || queryDirty.value || !filteredMaps.value.includes(item)) return; selectedIssueNos.value = [item.issueNo]; activeIssueNo.value = item.issueNo; selectedNodeId.value = ''; recordAction(`已載入 ${item.issueNo} → ${item.jobNo} 與 ${item.details.length} 筆節點快照。`) }
function runQuery(): void { if (!dev.value || modalOpen.value) return; searchApplied.value = searchDraft.value.trim(); selectedIssueNos.value = []; activeIssueNo.value = ''; selectedNodeId.value = ''; recordAction(`依 IssueNo 查詢，DEV 顯示 ${filteredMaps.value.length} 筆流程對應。`) }
function resetQuery(): void { if (!dev.value || modalOpen.value) return; searchDraft.value = ''; searchApplied.value = ''; selectedIssueNos.value = []; activeIssueNo.value = ''; selectedNodeId.value = ''; recordAction('已清除 IssueNo 查詢條件。') }
function toggleMap(item: IssueMap, event: Event): void { if (!dev.value || modalOpen.value || queryDirty.value || !filteredMaps.value.includes(item)) return; const input = event.target; if (!(input instanceof HTMLInputElement)) return; selectedIssueNos.value = input.checked ? [...new Set([...selectedIssueNos.value, item.issueNo])] : selectedIssueNos.value.filter((value) => value !== item.issueNo); activeIssueNo.value = selectedIssueNos.value.length === 1 ? selectedIssueNos.value[0] : ''; selectedNodeId.value = '' }
function toggleAll(event: Event): void { if (!dev.value || modalOpen.value || queryDirty.value) return; const input = event.target; if (!(input instanceof HTMLInputElement)) return; selectedIssueNos.value = input.checked ? filteredMaps.value.map(item => item.issueNo) : []; activeIssueNo.value = selectedIssueNos.value.length === 1 ? selectedIssueNos.value[0] : ''; selectedNodeId.value = '' }

const mapFormOpen = ref(false)
const mapMode = ref<MapMode>('add')
const mapSnapshot = ref<IssueMap | null>(null)
const mapDraft = reactive({ issueNo: '', jobNo: '', securityLevel: 0, priority: 5, limitTime: 0, timeUpAction: 0 as TimeUpAction, hurryTime: 0, description: '' })
const mapError = ref('')
const acknowledgeReset = ref(false)
const mapFormTitle = computed(() => ({ add: '新增流程對應', edit: '編輯流程對應', copy: '複製流程對應' })[mapMode.value])
function openMapForm(mode: MapMode, source: IssueMap | null = null): void {
  if (!dev.value || modalOpen.value || (mode !== 'add' && (!source || source !== activeMap.value))) return
  mapMode.value = mode
  mapSnapshot.value = source ? { ...source, details: source.details.map((item) => ({ ...item })) } : null
  Object.assign(mapDraft, { issueNo: source?.issueNo ?? '', jobNo: source?.jobNo ?? '', securityLevel: source?.securityLevel ?? 0, priority: source?.priority ?? 5, limitTime: source?.limitTime ?? 0, timeUpAction: source?.timeUpAction ?? 0, hurryTime: source?.hurryTime ?? 0, description: source?.description ?? '' })
  mapError.value = ''; acknowledgeReset.value = false
  mapFormOpen.value = true
}
function makeDetails(issueNo: string, jobNo: string): MapNode[] {
  return (jobSeeds[jobNo] ?? []).map((item) => ({ ...item, id: nextNodeId(), issueNo, jobNo, limitTime: null, timeUpAction: null, hurryTime: null, dataStamp: 0, creator: userNo.value, createDate: nowText(), reviser: '', reviseDate: '' }))
}
function nowText(): string { return `${fixtureDate} ${new Date().toLocaleTimeString('zh-TW', { hour12: false })}` }
function validateMap(): boolean {
  mapDraft.issueNo = mapDraft.issueNo.trim().toUpperCase()
  if (!mapDraft.issueNo) { mapError.value = '請輸入 IssueNo。'; return false }
  if (!functionOptions.includes(mapDraft.issueNo)) { mapError.value = 'IssueNo 必須是系統 Function 清單中的功能編號。'; return false }
  if (!jobOptions.includes(mapDraft.jobNo)) { mapError.value = '請選擇有效的 JobNo。'; return false }
  if (mapMode.value === 'edit' && mapSnapshot.value && mapDraft.jobNo !== mapSnapshot.value.jobNo && !acknowledgeReset.value) { mapError.value = '變更 JobNo 將重建節點並清除覆寫；請先確認。'; return false }
  if (!Number.isFinite(mapDraft.limitTime) || !Number.isFinite(mapDraft.hurryTime)) { mapError.value = 'LimitTime 與 HurryTime 必須是數值。'; return false }
  if (mapDraft.limitTime !== 0 && mapDraft.hurryTime !== 0 && mapDraft.hurryTime > mapDraft.limitTime) { mapError.value = 'HurryTime 不可大於 LimitTime。'; return false }
  if (!Number.isInteger(mapDraft.securityLevel) || mapDraft.securityLevel < 0 || mapDraft.securityLevel > 2) { mapError.value = 'SecurityLevel 範圍為 0–2。'; return false }
  if (!Number.isInteger(mapDraft.priority) || mapDraft.priority < 0 || mapDraft.priority > 10) { mapError.value = 'Priority 範圍為 0–10。'; return false }
  if (mapMode.value !== 'edit' && maps.value.some((item) => item.issueNo === mapDraft.issueNo)) { mapError.value = '此 IssueNo 已有流程對應。'; return false }
  return true
}
function saveMap(keepOpen = false): void {
  if (!dev.value || !mapFormOpen.value) return
  if (mapMode.value !== 'add' && (!mapSnapshot.value || !maps.value.some(item => item.issueNo === mapSnapshot.value!.issueNo && JSON.stringify(item) === JSON.stringify(mapSnapshot.value)))) { mapError.value = '來源對應或節點已變更，請重新載入。'; return }
  if (!validateMap()) return
  const now = nowText()
  if (mapMode.value === 'edit' && mapSnapshot.value) {
    const current = maps.value.find((item) => item.issueNo === mapSnapshot.value?.issueNo)
    if (!current || current.dataStamp !== mapSnapshot.value.dataStamp) { mapError.value = '主檔 DataStamp 已變更，請重新載入後再編輯。'; return }
    const jobChanged = current.jobNo !== mapDraft.jobNo
    current.jobNo = mapDraft.jobNo
    current.securityLevel = mapDraft.securityLevel; current.priority = mapDraft.priority; current.limitTime = mapDraft.limitTime
    current.timeUpAction = mapDraft.timeUpAction; current.hurryTime = mapDraft.hurryTime; if (mapDraft.description !== '') current.description = mapDraft.description
    if (jobChanged) current.details = makeDetails(current.issueNo, current.jobNo)
    current.dataStamp += 1; current.reviser = userNo.value; current.reviseDate = now
    mapSnapshot.value = { ...current, details: current.details.map((item) => ({ ...item })) }
    recordAction(jobChanged ? `已更新 ${current.issueNo} 並將節點快照重建為 ${current.jobNo} 的工作定義；原節點逾時覆寫已清除。` : `已更新 ${current.issueNo}；DEV DataStamp 為 ${current.dataStamp}。`)
  } else {
    const created: IssueMap = { issueNo: mapDraft.issueNo, jobNo: mapDraft.jobNo, securityLevel: mapDraft.securityLevel, priority: mapDraft.priority, limitTime: mapDraft.limitTime, timeUpAction: mapDraft.timeUpAction, hurryTime: mapDraft.hurryTime, description: mapDraft.description, dataStamp: 0, creator: userNo.value, createDate: now, reviser: '', reviseDate: '', details: makeDetails(mapDraft.issueNo, mapDraft.jobNo) }
    maps.value.push(created); searchDraft.value = ''; searchApplied.value = ''; selectedIssueNos.value = []; activeIssueNo.value = created.issueNo
    recordAction(`${mapMode.value === 'copy' ? '已複製' : '已新增'} ${created.issueNo} → ${created.jobNo}；依來源由工作定義建立 ${created.details.length} 筆明細，未複製原對應的節點覆寫。`)
    mapSnapshot.value = { ...created, details: created.details.map((item) => ({ ...item })) }; mapMode.value = 'edit'; selectedIssueNos.value = [created.issueNo]
  }
  mapError.value = ''
  if (!keepOpen) mapFormOpen.value = false
}

const deleteOpen = ref(false)
const deleteTargets = ref<string[]>([])
const deleteSnapshot = ref<IssueMap[]>([])
function askDelete(): void { if (!dev.value || modalOpen.value || queryDirty.value) return; const ids = selectedIssueNos.value.filter(id => filteredMaps.value.some(item => item.issueNo === id)); if (ids.length) { deleteTargets.value = ids; deleteSnapshot.value = maps.value.filter(item => ids.includes(item.issueNo)).map(item => ({ ...item, details: item.details.map(node => ({ ...node })) })); deleteOpen.value = true } }
function deleteMaps(): void {
  if (!dev.value || !deleteOpen.value) return
  if (deleteSnapshot.value.length !== deleteTargets.value.length || deleteSnapshot.value.some(snapshot => { const current = maps.value.find(item => item.issueNo === snapshot.issueNo); return !current || JSON.stringify(current) !== JSON.stringify(snapshot) })) { deleteOpen.value = false; recordAction('資料已變更，請重新確認。'); return }
  let removed = 0
  for (const issueNo of deleteTargets.value) { if (!maps.value.some((item) => item.issueNo === issueNo)) continue; maps.value = maps.value.filter((item) => item.issueNo !== issueNo); removed += 1 }
  selectedIssueNos.value = []; activeIssueNo.value = ''; selectedNodeId.value = ''; deleteSnapshot.value = []
  recordAction(`已逐筆刪除 ${removed} 筆對應及其節點明細；來源沒有在此刪除流程中檢查使用狀態。`); deleteOpen.value = false
}

const detailFormOpen = ref(false)
const detailSnapshot = ref<MapNode | null>(null)
const detailDraft = reactive<{ limitTime: string; timeUpAction: TimeUpAction | ''; hurryTime: string; webUrl: string; formName: string }>({ limitTime: '', timeUpAction: '', hurryTime: '', webUrl: '', formName: '' })
const detailError = ref('')
function openDetailForm(node: MapNode | null): void {
  if (!dev.value || modalOpen.value || !activeMap.value || !node || node.id !== selectedNodeId.value || !visibleDetails.value.includes(node)) return
  detailSnapshot.value = { ...node }
  Object.assign(detailDraft, { limitTime: node.limitTime === null ? '' : String(node.limitTime), timeUpAction: node.timeUpAction ?? '', hurryTime: node.hurryTime === null ? '' : String(node.hurryTime), webUrl: node.webUrl, formName: node.formName })
  detailError.value = ''; detailFormOpen.value = true
}
function saveDetail(keepOpen = false): void {
  const snap = detailSnapshot.value
  const current = activeMap.value?.details.find((item) => item.id === snap?.id)
  if (!dev.value || !detailFormOpen.value || !snap || !current || activeMap.value?.issueNo !== snap.issueNo) return
  if (JSON.stringify(current) !== JSON.stringify(snap)) { detailError.value = '節點資料已變更，請重新載入。'; return }
  const limit = detailDraft.limitTime.trim() === '' ? snap.limitTime : Number(detailDraft.limitTime)
  const hurry = detailDraft.hurryTime.trim() === '' ? snap.hurryTime : Number(detailDraft.hurryTime)
  if ((limit !== null && !Number.isFinite(limit)) || (hurry !== null && !Number.isFinite(hurry))) { detailError.value = 'LimitTime 與 HurryTime 必須是數值。'; return }
  if (limit !== null && hurry !== null && limit !== 0 && hurry !== 0 && hurry > limit) { detailError.value = 'HurryTime 不可大於 LimitTime。'; return }
  if (current.dataStamp !== snap.dataStamp) { detailError.value = '節點 DataStamp 已變更，請重新載入。'; return }
  current.limitTime = limit
  current.hurryTime = hurry
  current.timeUpAction = detailDraft.timeUpAction === '' ? snap.timeUpAction : detailDraft.timeUpAction
  current.webUrl = detailDraft.webUrl.trim() || current.webUrl
  current.formName = detailDraft.formName.trim() || current.formName
  current.reviser = userNo.value; current.reviseDate = nowText(); current.dataStamp += 1
  detailSnapshot.value = { ...current }
  recordAction(`已更新 ${current.issueNo} / ${current.jobSerialNo} / ${current.nodeNo} 的逾時處置與表單導向；空白 URL／FormName／時間依來源不會清除既有值。`)
  detailError.value = ''; if (!keepOpen) detailFormOpen.value = false
}

const modalOpen = computed(() => mapFormOpen.value || detailFormOpen.value || deleteOpen.value)
watch(queryDirty, dirty => { if (dirty) { selectedIssueNos.value = []; activeIssueNo.value = ''; selectedNodeId.value = '' } }, { flush: 'sync' })
watch(() => mapDraft.jobNo, () => { acknowledgeReset.value = false }, { flush: 'sync' })
watch([dev, () => props.currentUserNo], () => {
  mapFormOpen.value = false; detailFormOpen.value = false; deleteOpen.value = false
  maps.value = initialMaps(); nodeId = 100; searchDraft.value = ''; searchApplied.value = ''; selectedIssueNos.value = []; activeIssueNo.value = ''; selectedNodeId.value = ''
  mapSnapshot.value = null; detailSnapshot.value = null; deleteTargets.value = []; deleteSnapshot.value = []; mapError.value = ''; detailError.value = ''; acknowledgeReset.value = false
  Object.assign(mapDraft, { issueNo: '', jobNo: '', securityLevel: 0, priority: 5, limitTime: 0, timeUpAction: 0, hurryTime: 0, description: '' }); Object.assign(detailDraft, { limitTime: '', timeUpAction: '', hurryTime: '', webUrl: '', formName: '' })
  notice.value = 'DEV 合成資料；不連資料庫或 Issue Service。主檔與節點變更只保存在本頁記憶體。'; audit.value = ['載入 2 筆 DEV 流程對應；明細是由對應簽核工作複製的節點快照。']
}, { flush: 'sync' })
function nodeTypeName(value: 0 | 1): string { return value === 0 ? 'Group' : 'Function' }
</script>

<template>
  <main v-if="dev" class="issue-map-page">
    <div :inert="modalOpen">
    <header class="page-heading"><div><p class="eyebrow">ISU · IU103</p><h1>簽核流程對應</h1><p class="subtitle">將系統功能對應到簽核工作，並設定整體與各節點的逾時行為。</p></div><div class="header-actions"><span class="dev-badge">DEV 合成資料</span><button @click="emit('close')">關閉功能</button></div></header>
    <section class="notice" role="status">{{ notice }} <span v-if="queryDirty">查詢條件已修改，請重新查詢。</span></section>
    <section class="impact-note"><strong>執行效果</strong><span>LimitTime／HurryTime 以小時設定。TimeUpAction：0 自動核准、1 自動駁回、2 不處理。節點設定會在建立簽核執行資料時套用。</span></section>
    <section class="panel query-panel"><div class="query-row"><label>IssueNo<input v-model="searchDraft" placeholder="輸入功能編號" @keyup.enter="runQuery" /></label><button class="primary" @click="runQuery">查詢</button><button @click="resetQuery">清除</button></div></section>
    <section class="panel master-panel">
      <div class="panel-heading"><div><h2>流程對應主檔</h2><p>搜尋欄位：IssueNo；Function 清單及簽核工作皆為 DEV 假資料。</p></div><span>{{ filteredMaps.length }} 筆 · 已選 {{ selectedIssueNos.length }} 筆</span></div>
      <div class="toolbar"><div><button @click="openMapForm('add')">新增</button><button :disabled="!activeMap" @click="openMapForm('edit', activeMap)">編輯</button><button :disabled="!activeMap" @click="openMapForm('copy', activeMap)">複製</button><button class="danger-outline" :disabled="queryDirty || !selectedIssueNos.length" @click="askDelete">刪除選取</button></div></div>
      <div class="table-wrap"><table><thead><tr><th><input type="checkbox" :checked="allVisibleSelected" :disabled="queryDirty" aria-label="全選流程對應" @change="toggleAll" /></th><th>IssueNo</th><th>JobNo</th><th>SecurityLevel</th><th>Priority</th><th>LimitTime (hr)</th><th>HurryTime (hr)</th><th>TimeUpAction</th><th>Description</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th></tr></thead><tbody><tr v-for="item in filteredMaps" :key="item.issueNo" :class="{ active: activeIssueNo === item.issueNo }" @click="selectMap(item)"><td><input type="checkbox" :checked="selectedIssueNos.includes(item.issueNo)" :disabled="queryDirty" :aria-label="`選取 ${item.issueNo}`" @click.stop @change="toggleMap(item, $event)" /></td><td class="mono">{{ item.issueNo }}</td><td class="mono">{{ item.jobNo }}</td><td>{{ item.securityLevel }}</td><td>{{ item.priority }}</td><td>{{ item.limitTime }}</td><td>{{ item.hurryTime }}</td><td>{{ actionName(item.timeUpAction) }}</td><td>{{ item.description || '—' }}</td><td>{{ item.creator }}</td><td>{{ item.createDate }}</td><td>{{ item.reviser || '—' }}</td><td>{{ item.reviseDate || '—' }}</td></tr><tr v-if="!filteredMaps.length"><td colspan="13" class="empty">沒有符合條件的 DEV 流程對應。</td></tr></tbody></table></div>
    </section>
    <section class="panel detail-panel">
      <div class="panel-heading"><div><h2>流程節點對應明細</h2><p v-if="activeMap">{{ activeMap.issueNo }} → {{ activeMap.jobNo }} · 同一 JobSerialNo 為並行節點；設定覆寫只影響這筆流程對應。</p><p v-else>先選取一筆流程對應。</p></div><div class="toolbar-inline"><button :disabled="!visibleDetails.find(item => item.id === selectedNodeId)" @click="openDetailForm(visibleDetails.find((item) => item.id === selectedNodeId) ?? null)">編輯節點設定</button></div></div>
      <div class="table-wrap"><table><thead><tr><th>JobNo</th><th>JobSerialNo</th><th>NodeNoType</th><th>NodeNo</th><th>LimitTime (hr)</th><th>HurryTime (hr)</th><th>TimeUpAction</th><th>FormName</th><th>WebURL</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th></tr></thead><tbody><tr v-for="node in visibleDetails" :key="node.id" :class="{ active: selectedNodeId === node.id }" @click="selectedNodeId = node.id"><td class="mono">{{ node.jobNo }}</td><td>{{ node.jobSerialNo }}</td><td>{{ nodeTypeName(node.nodeNoType) }}</td><td class="mono">{{ node.nodeNo }}</td><td>{{ node.limitTime ?? '—' }}</td><td>{{ node.hurryTime ?? '—' }}</td><td>{{ actionName(node.timeUpAction) }}</td><td>{{ node.formName || '—' }}</td><td>{{ node.webUrl || '—' }}</td><td>{{ node.creator }}</td><td>{{ node.createDate }}</td><td>{{ node.reviser || '—' }}</td><td>{{ node.reviseDate || '—' }}</td></tr><tr v-if="activeMap && !visibleDetails.length"><td colspan="13" class="empty">此簽核工作沒有節點；來源不提供直接新增或刪除對應明細的按鈕。</td></tr><tr v-if="!activeMap"><td colspan="13" class="empty">沒有選取對應。</td></tr></tbody></table></div>
    </section>
    <section class="panel audit-panel"><div class="panel-heading"><div><h2>操作紀錄</h2><p>只記錄本頁 DEV 合成資料。</p></div></div><ul><li v-for="(entry, index) in audit" :key="`${entry}-${index}`">{{ entry }}</li></ul></section>

    </div>
    <div v-if="mapFormOpen" class="modal-backdrop" @click.self="mapFormOpen = false"><section class="modal" role="dialog" aria-modal="true" :aria-label="mapFormTitle"><header class="modal-heading"><div><p class="eyebrow">IU103 流程對應</p><h2>{{ mapFormTitle }}</h2></div><button class="icon-button" aria-label="關閉" @click="mapFormOpen = false">×</button></header><div class="form-grid"><label>IssueNo／FunctionNo<select v-model="mapDraft.issueNo" :disabled="mapMode === 'edit'"><option value="">請選擇系統功能</option><option v-for="option in functionOptions" :key="option" :value="option">{{ option }}</option></select></label><label>JobNo<select v-model="mapDraft.jobNo"><option value="">請選擇簽核工作</option><option v-for="option in jobOptions" :key="option" :value="option">{{ option }}</option></select></label><label>SecurityLevel<input v-model.number="mapDraft.securityLevel" type="number" min="0" max="2" step="1" /></label><label>Priority<input v-model.number="mapDraft.priority" type="number" min="0" max="10" step="1" /></label><label>LimitTime（小時）<input v-model.number="mapDraft.limitTime" type="number" step="0.01" /></label><label>HurryTime（小時）<input v-model.number="mapDraft.hurryTime" type="number" step="0.01" /></label><label>逾時處置<select v-model.number="mapDraft.timeUpAction"><option :value="0">Approve／自動核准</option><option :value="1">Reject／自動駁回</option><option :value="2">No Action／不處理</option></select></label><label class="wide">Description<textarea v-model="mapDraft.description" rows="3" /></label></div><label v-if="mapMode === 'edit' && mapSnapshot && mapDraft.jobNo !== mapSnapshot.jobNo"><input v-model="acknowledgeReset" type="checkbox" /> 我確認將 {{ mapSnapshot.jobNo }} 改為 {{ mapDraft.jobNo }}，重建 {{ mapSnapshot.details.length }} 筆現有節點並清除原有覆寫</label><p v-if="mapError" class="form-error" role="alert">{{ mapError }}</p><p class="hint">來源只接受系統 Function 清單中的 IssueNo；新增及 Copy 會由所選 JobNo 複製節點。編輯更換 JobNo 時會刪除原對應明細，再從新工作重建，不保留原節點覆寫。</p><footer class="modal-actions"><button @click="mapFormOpen = false">取消</button><button @click="saveMap(true)">Apply</button><button class="primary" @click="saveMap()">Confirm</button></footer></section></div>
    <div v-if="detailFormOpen" class="modal-backdrop" @click.self="detailFormOpen = false"><section class="modal" role="dialog" aria-modal="true" aria-label="編輯節點設定"><header class="modal-heading"><div><p class="eyebrow">IU103 節點覆寫</p><h2>編輯節點設定</h2></div><button class="icon-button" aria-label="關閉" @click="detailFormOpen = false">×</button></header><div v-if="detailSnapshot" class="form-grid"><label>IssueNo<input :value="detailSnapshot.issueNo" readonly /></label><label>JobNo<input :value="detailSnapshot.jobNo" readonly /></label><label>JobSerialNo<input :value="detailSnapshot.jobSerialNo" readonly /></label><label>NodeNo<input :value="detailSnapshot.nodeNo" readonly /></label><label>LimitTime（小時）<input v-model="detailDraft.limitTime" type="number" step="0.01" /></label><label>HurryTime（小時）<input v-model="detailDraft.hurryTime" type="number" step="0.01" /></label><label>逾時處置<select v-model.number="detailDraft.timeUpAction"><option value="">（保留原設定）</option><option :value="0">Approve／自動核准</option><option :value="1">Reject／自動駁回</option><option :value="2">No Action／不處理</option></select></label><label>FormName<select v-model="detailDraft.formName"><option value="">（留白不變）</option><option v-for="item in formOptions" :key="item" :value="item">{{ item }}</option></select></label><label class="wide">WebURL<input v-model="detailDraft.webUrl" placeholder="留白保留既有值" /></label></div><p v-if="detailError" class="form-error" role="alert">{{ detailError }}</p><p class="hint">原表單只允許編輯 LimitTime、HurryTime、TimeUpAction、WebURL、FormName；節點識別欄位唯讀。留白保留原值；原本無設定的時間及處置維持未設定，更新使用 DataStamp。</p><footer class="modal-actions"><button @click="detailFormOpen = false">取消</button><button @click="saveDetail(true)">Apply</button><button class="primary" @click="saveDetail()">Confirm</button></footer></section></div>
    <div v-if="deleteOpen" class="modal-backdrop" @click.self="deleteOpen = false"><section class="modal confirm-modal" role="dialog" aria-modal="true" aria-label="確認刪除流程對應"><header class="modal-heading"><div><p class="eyebrow">IU103 刪除</p><h2>確認刪除 {{ deleteTargets.length }} 筆對應？</h2></div><button class="icon-button" aria-label="關閉" @click="deleteOpen = false">×</button></header><p class="hint">來源逐筆刪除流程對應主檔及明細，未先檢查簽核使用狀態；多筆處理遇錯會停止，先前成功項目不回復。</p><ul><li v-for="item in deleteTargets" :key="item">{{ item }}</li></ul><footer class="modal-actions"><button @click="deleteOpen = false">取消</button><button class="danger" @click="deleteMaps">確認刪除</button></footer></section></div>
  </main>
  <main v-else class="issue-map-page">此模組只提供 DEV 合成資料預覽。</main>
</template>

<style scoped>
.issue-map-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f3f6fa;color:#182230;font:14px/1.45 "Segoe UI","Microsoft JhengHei",sans-serif}.page-heading,.header-actions,.query-row,.toolbar,.toolbar>div,.panel-heading,.modal-heading,.modal-actions,.toolbar-inline{display:flex;align-items:center;gap:10px}.page-heading{justify-content:space-between;max-width:1700px;margin:0 auto 16px}.page-heading h1{margin:2px 0;font-size:25px}.eyebrow{margin:0;color:#53708f;font-size:11px;font-weight:700;letter-spacing:.08em;text-transform:uppercase}.subtitle,.panel-heading p{margin:4px 0 0;color:#64748b}.dev-badge{border-radius:999px;background:#e8f3ff;color:#135b9c;padding:5px 10px;font-size:12px;font-weight:700}.notice,.impact-note,.panel{max-width:1700px;margin:0 auto 14px;border:1px solid #dbe3ed;border-radius:10px;background:#fff}.notice{padding:10px 14px;background:#f0f8ff;color:#24557c}.impact-note{display:flex;gap:10px;padding:11px 14px;background:#fff9e8;color:#66501d}.panel{padding:16px}.query-row{align-items:end}.query-row label{flex:1}.issue-map-page label{display:grid;gap:5px;color:#526174;font-size:12px;font-weight:600}.issue-map-page input:not([type=checkbox]),.issue-map-page textarea,.issue-map-page select{width:100%;min-width:0;border:1px solid #cbd5e1;border-radius:6px;padding:8px 9px;background:#fff;color:#172033;font:inherit}.issue-map-page button{border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#243244;padding:8px 11px;font:inherit;cursor:pointer}.issue-map-page button:hover:not(:disabled){border-color:#6c8db2;background:#f8fbff}.issue-map-page button:disabled{cursor:not-allowed;opacity:.48}.issue-map-page button.primary{border-color:#2268a8;background:#2268a8;color:#fff}.issue-map-page button.danger-outline{color:#a62f26}.issue-map-page button.danger{border-color:#c0392b;background:#c0392b;color:#fff}.panel-heading{justify-content:space-between}.panel-heading h2{margin:0;font-size:17px}.panel-heading>span{color:#64748b}.toolbar{justify-content:space-between;padding:12px 0}.toolbar>div,.toolbar-inline{flex-wrap:wrap}.table-wrap{overflow:auto;border:1px solid #e2e8f0;border-radius:8px}table{width:100%;border-collapse:collapse;white-space:nowrap}th,td{padding:9px 10px;border-bottom:1px solid #edf1f5;text-align:left}th{position:sticky;top:0;background:#f7f9fc;color:#536274;font-size:12px}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.active{background:#eaf3fb}.mono{font-family:Consolas,"Courier New",monospace}.empty{text-align:center;color:#78879a;padding:26px}.audit-panel ul{margin:10px 0 0;padding-left:20px;color:#58677a}.audit-panel li{padding:3px 0}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:#14213280}.modal{width:min(760px,96vw);max-height:92vh;overflow:auto;border-radius:12px;background:#fff;padding:22px;box-shadow:0 24px 80px #0e1b2d40}.modal-heading{justify-content:space-between;margin-bottom:14px}.modal-heading h2{margin:3px 0}.issue-map-page button.icon-button{font-size:22px;line-height:1;padding:5px 10px}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}.wide{grid-column:1/-1}.form-error{color:#b42318;font-weight:600}.hint{padding:10px;border-radius:6px;background:#f5f8fb;color:#64748b;font-size:12px}.modal-actions{justify-content:flex-end;margin-top:16px}.confirm-modal{width:min(580px,96vw)}.confirm-modal ul{margin:10px 0 0;padding-left:20px;color:#58677a}@media(max-width:950px){.issue-map-page{padding:16px}.page-heading{align-items:flex-start}.header-actions{flex-direction:column}.impact-note{display:block}.impact-note span{display:block;margin-top:5px}.toolbar,.panel-heading{align-items:flex-start;flex-direction:column}.form-grid{grid-template-columns:1fr}.wide{grid-column:auto}}@media(max-width:560px){.query-row{flex-wrap:wrap}.query-row label{flex-basis:100%}}
</style>
