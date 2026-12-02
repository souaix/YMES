<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type EditorMode = 'add' | 'edit' | 'copy'
type UserLevel = 0 | 1 | 2 | 3

interface GroupRecord {
  groupNo: string
  groupName: string
  groupLeader: string
  description: string
  issueState: IssueState
  dataStamp: number
  creator: string
  createDate: string
  memberNos: string[]
  groupPrivileges: string[]
  waitPrivileges: string[]
}

interface DevUser {
  userNo: string
  userName: string
  userLevel: UserLevel
  department: string
}

interface GroupDraft {
  groupNo: string
  groupName: string
  groupLeader: string
  description: string
  memberNos: string[]
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ (event: 'close'): void }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const stateOptions: { value: IssueState; label: string }[] = [
  { value: 0, label: 'Unfrozen' },
  { value: 1, label: 'Pending' },
  { value: 2, label: 'Active' },
  { value: -1, label: 'Unused' },
]

const users: DevUser[] = [
  { userNo: 'DEV.ADMIN', userName: 'DEV 管理者', userLevel: 0, department: 'DEV 管理部' },
  { userNo: 'DEV.LEAD-01', userName: 'DEV 生產組長', userLevel: 1, department: 'DEV 生產部' },
  { userNo: 'DEV.LEAD-02', userName: 'DEV 品質組長', userLevel: 1, department: 'DEV 品質部' },
  { userNo: 'DEV.OPR-01', userName: 'DEV 現場操作員', userLevel: 2, department: 'DEV 生產部' },
  { userNo: 'DEV.OPR-02', userName: 'DEV 夜班操作員', userLevel: 2, department: 'DEV 生產部' },
  { userNo: 'DEV.QA-01', userName: 'DEV 品質檢查員', userLevel: 2, department: 'DEV 品質部' },
  { userNo: 'DEV.ANON', userName: 'DEV 匿名帳號', userLevel: 3, department: 'DEV' },
]

const waitFunctionOptions = [
  { key: 'GO', label: 'Go' },
  { key: 'JUMP_OP', label: 'Jump OP' },
  { key: 'JUMP_MAIN', label: 'Jump Main' },
  { key: 'JUMP_PROCESS_01', label: 'Jump Process 01' },
  { key: 'JUMP_PROCESS_02', label: 'Jump Process 02' },
  { key: 'JUMP_MODULE', label: 'Jump Module' },
  { key: 'PROCESS_TURNING', label: 'Process Turning' },
  { key: 'INVENTORY', label: 'Inventory' },
  { key: 'SCRAP_INVENTORY', label: 'Scrap / Inventory' },
  { key: 'SPLIT', label: 'Split' },
  { key: 'MERGE', label: 'Merge' },
]

const groupFunctionOptions = [
  { key: 'WIP_QUERY', label: '在製品查詢' },
  { key: 'LOT_HOLD', label: '批號暫停' },
  { key: 'LOT_RELEASE', label: '批號解除' },
  { key: 'QUALITY_REVIEW', label: '品質覆核' },
  { key: 'REPORT_EXPORT', label: '報表匯出' },
]

const records = ref<GroupRecord[]>([
  {
    groupNo: 'DEV-PROD', groupName: 'DEV 生產作業群組', groupLeader: 'DEV.LEAD-01',
    description: '合成生產群組範例；不代表 MES 實際資料。', issueState: 2, dataStamp: 3,
    creator: 'DEV.SEED', createDate: '2026/12/02 08:00:00', memberNos: ['DEV.LEAD-01', 'DEV.OPR-01', 'DEV.OPR-02'],
    groupPrivileges: ['WIP_QUERY', 'LOT_HOLD'], waitPrivileges: ['GO', 'JUMP_OP', 'JUMP_PROCESS_01'],
  },
  {
    groupNo: 'DEV-QUALITY', groupName: 'DEV 品質檢查群組', groupLeader: 'DEV.LEAD-02',
    description: '合成品質群組範例。', issueState: 0, dataStamp: 2,
    creator: 'DEV.ADMIN', createDate: '2026/12/02 08:10:00', memberNos: ['DEV.LEAD-02', 'DEV.QA-01'],
    groupPrivileges: ['WIP_QUERY', 'QUALITY_REVIEW', 'REPORT_EXPORT'], waitPrivileges: ['GO', 'INVENTORY'],
  },
  {
    groupNo: 'DEV-REVIEW', groupName: 'DEV 待核准群組', groupLeader: 'DEV.LEAD-01',
    description: '合成群組，供 Pending 篩選展示。', issueState: 1, dataStamp: 1,
    creator: 'DEV.ADMIN', createDate: '2026/12/02 08:20:00', memberNos: ['DEV.LEAD-01'],
    groupPrivileges: [], waitPrivileges: [],
  },
  {
    groupNo: 'DEV-ARCHIVE', groupName: 'DEV 已停用群組', groupLeader: 'DEV.LEAD-02',
    description: '合成停用群組範例。', issueState: -1, dataStamp: 4,
    creator: 'DEV.ADMIN', createDate: '2026/12/02 08:30:00', memberNos: ['DEV.LEAD-02'],
    groupPrivileges: [], waitPrivileges: [],
  },
])
const seedRecords: GroupRecord[] = JSON.parse(JSON.stringify(records.value))

const activeState = ref<IssueState>(0)
const keyword = ref('')
const selectedGroupNo = ref('DEV-QUALITY')
const checkedGroupNos = ref<string[]>([])
const pageMessage = ref('資料來自本機 DEV 合成範例；變更只保留於目前頁面的記憶體。')
const editorOpen = ref(false)
const editorMode = ref<EditorMode>('add')
const editorTab = ref<'basis' | 'members'>('basis')
const editorError = ref('')
const editorMemberSearch = ref('')
const editorAvailableSelection = ref<string[]>([])
const editorAssignedSelection = ref<string[]>([])
const editor = reactive<GroupDraft>({ groupNo: '', groupName: '', groupLeader: '', description: '', memberNos: [] })
const memberEditorOpen = ref(false)
const memberSearch = ref('')
const memberSearchAssigned = ref('')
const assignedDraft = ref<string[]>([])
const availableSelection = ref<string[]>([])
const assignedSelection = ref<string[]>([])
const permissionOpen = ref(false)
const permissionDraft = ref<string[]>([])
const waitPermissionOpen = ref(false)
const waitPermissionDraft = ref<string[]>([])
const deleteOpen = ref(false)
const approveOpen = ref(false)
type TargetSnapshot = { groupNo: string; issueState: IssueState; dataStamp: number }
const modalTargets = ref<TargetSnapshot[]>([])

const simulatedActor = { userNo: 'DEV.ADMIN', userLevel: 0 as UserLevel }
const eligibleMembers = computed(() => users.filter((user) => user.userLevel !== 0 && user.userLevel !== 3))
const eligibleLeaders = computed(() => users.filter((user) => user.userLevel === 0 || user.userLevel === 1))
const counts = computed(() => Object.fromEntries(stateOptions.map((option) => [
  option.value, records.value.filter((group) => group.issueState === option.value).length,
])) as Record<IssueState, number>)
const visibleGroups = computed(() => {
  const query = keyword.value.trim().toLocaleLowerCase()
  return records.value.filter((group) => group.issueState === activeState.value
    && (!query || group.groupNo.toLocaleLowerCase().includes(query)))
    .sort((a, b) => a.groupNo.localeCompare(b.groupNo))
})
const selectedGroup = computed(() => visibleGroups.value.find((group) => group.groupNo === selectedGroupNo.value) ?? null)
const modalOpen = computed(() => editorOpen.value || memberEditorOpen.value || permissionOpen.value || waitPermissionOpen.value || deleteOpen.value || approveOpen.value)
const editorTitle = computed(() => ({ add: '新增群組', edit: '修改群組', copy: '複製群組' })[editorMode.value])
const selectedTargetGroupNos = computed(() => checkedGroupNos.value.length
  ? checkedGroupNos.value.filter((groupNo) => visibleGroups.value.some((group) => group.groupNo === groupNo))
  : (selectedGroup.value ? [selectedGroup.value.groupNo] : []))
const availableUsers = computed(() => eligibleMembers.value.filter((user) => !assignedDraft.value.includes(user.userNo))
  .filter((user) => `${user.userNo} ${user.userName} ${user.department}`.toLocaleLowerCase().includes(memberSearch.value.trim().toLocaleLowerCase())))
const assignedUsers = computed(() => eligibleMembers.value.filter((user) => assignedDraft.value.includes(user.userNo))
  .filter((user) => `${user.userNo} ${user.userName} ${user.department}`.toLocaleLowerCase().includes(memberSearchAssigned.value.trim().toLocaleLowerCase())))
const editorAvailableUsers = computed(() => eligibleMembers.value.filter((user) => !editor.memberNos.includes(user.userNo))
  .filter((user) => `${user.userNo} ${user.userName} ${user.department}`.toLocaleLowerCase().includes(editorMemberSearch.value.trim().toLocaleLowerCase())))
const editorAssignedUsers = computed(() => eligibleMembers.value.filter((user) => editor.memberNos.includes(user.userNo))
  .filter((user) => `${user.userNo} ${user.userName} ${user.department}`.toLocaleLowerCase().includes(editorMemberSearch.value.trim().toLocaleLowerCase())))
const allVisibleChecked = computed(() => visibleGroups.value.length > 0
  && visibleGroups.value.every((group) => checkedGroupNos.value.includes(group.groupNo)))

watch([editorAvailableUsers, editorAssignedUsers], () => {
  const available = new Set(editorAvailableUsers.value.map((user) => user.userNo))
  const assigned = new Set(editorAssignedUsers.value.map((user) => user.userNo))
  editorAvailableSelection.value = editorAvailableSelection.value.filter((no) => available.has(no))
  editorAssignedSelection.value = editorAssignedSelection.value.filter((no) => assigned.has(no))
}, { flush: 'sync' })
watch([availableUsers, assignedUsers], () => {
  const available = new Set(availableUsers.value.map((user) => user.userNo))
  const assigned = new Set(assignedUsers.value.map((user) => user.userNo))
  availableSelection.value = availableSelection.value.filter((no) => available.has(no))
  assignedSelection.value = assignedSelection.value.filter((no) => assigned.has(no))
}, { flush: 'sync' })

watch([visibleGroups, selectedGroupNo], () => {
  if (!visibleGroups.value.some((group) => group.groupNo === selectedGroupNo.value)) selectedGroupNo.value = ''
  const visibleChecked = checkedGroupNos.value.filter((groupNo) => visibleGroups.value.some((group) => group.groupNo === groupNo))
  if (visibleChecked.length !== checkedGroupNos.value.length) checkedGroupNos.value = visibleChecked
}, { flush: 'sync' })

function snapshot(group: GroupRecord): TargetSnapshot { return { groupNo: group.groupNo, issueState: group.issueState, dataStamp: group.dataStamp } }
function currentModalTargets(): GroupRecord[] | null {
  if (!usesDevelopmentPreview.value || !modalTargets.value.length) return null
  const actual = selectedTargetGroupNos.value.slice().sort()
  const expected = modalTargets.value.map((target) => target.groupNo).sort()
  if (JSON.stringify(actual) !== JSON.stringify(expected)) return null
  const groups = modalTargets.value.map((target) => visibleGroups.value.find((group) => group.groupNo === target.groupNo && group.issueState === target.issueState && group.dataStamp === target.dataStamp))
  return groups.every(Boolean) ? groups as GroupRecord[] : null
}
function currentSingleTarget(): GroupRecord | null {
  const target = modalTargets.value[0]
  const group = selectedGroup.value
  return usesDevelopmentPreview.value && modalTargets.value.length === 1 && target && group && group.groupNo === target.groupNo && group.issueState === target.issueState && group.dataStamp === target.dataStamp ? group : null
}
watch(usesDevelopmentPreview, (enabled) => {
  if (!enabled) {
    editorOpen.value = false; memberEditorOpen.value = false; permissionOpen.value = false; waitPermissionOpen.value = false; deleteOpen.value = false; approveOpen.value = false
    modalTargets.value = []; activeState.value = 0; keyword.value = ''; records.value = JSON.parse(JSON.stringify(seedRecords)); selectedGroupNo.value = 'DEV-QUALITY'; checkedGroupNos.value = []
    editorMode.value = 'add'; editorTab.value = 'basis'; editorError.value = ''; Object.assign(editor, emptyDraft())
    editorMemberSearch.value = ''; editorAvailableSelection.value = []; editorAssignedSelection.value = []; memberSearch.value = ''; memberSearchAssigned.value = ''
    assignedDraft.value = []; availableSelection.value = []; assignedSelection.value = []; permissionDraft.value = []; waitPermissionDraft.value = []
    pageMessage.value = '資料來自本機 DEV 合成範例；變更只保留於目前頁面的記憶體。'
  }
}, { flush: 'sync' })

function stateLabel(state: IssueState) {
  return stateOptions.find((option) => option.value === state)?.label ?? String(state)
}

function userName(userNo: string) {
  return users.find((user) => user.userNo === userNo)?.userName ?? userNo
}

function selectGroup(group: GroupRecord) {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  selectedGroupNo.value = group.groupNo
}

function toggleGroupCheck(groupNo: string) {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  checkedGroupNos.value = checkedGroupNos.value.includes(groupNo)
    ? checkedGroupNos.value.filter((value) => value !== groupNo)
    : [...checkedGroupNos.value, groupNo]
}

function toggleVisibleChecks() {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  checkedGroupNos.value = allVisibleChecked.value ? [] : visibleGroups.value.map((group) => group.groupNo)
}

function emptyDraft(): GroupDraft {
  return { groupNo: '', groupName: '', groupLeader: '', description: '', memberNos: [] }
}

function beginEditor(mode: EditorMode) {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  const source = selectedGroup.value
  if ((mode === 'edit' || mode === 'copy') && !source) return
  if (mode === 'edit' && source?.issueState !== 0) {
    pageMessage.value = '僅 Unfrozen 群組可修改。'
    return
  }
  editorMode.value = mode
  editorTab.value = 'basis'
  editorError.value = ''
  editorMemberSearch.value = ''
  editorAvailableSelection.value = []
  editorAssignedSelection.value = []
  const seed = mode === 'add' ? null : source
  modalTargets.value = seed ? [snapshot(seed)] : []
  Object.assign(editor, emptyDraft(), seed ? {
    groupNo: mode === 'copy' ? `${seed.groupNo}-COPY` : seed.groupNo,
    groupName: seed.groupName,
    groupLeader: seed.groupLeader,
    description: seed.description,
    memberNos: [...seed.memberNos],
  } : {})
  editorOpen.value = true
}

function validateEditor() {
  const groupNo = editor.groupNo.trim().toLocaleUpperCase()
  if (!groupNo) return '請輸入 GroupNo。'
  if (groupNo.length > 20) return 'GroupNo 最長 20 個字元。'
  if (!editor.groupName.trim()) return '請輸入 GroupName。'
  if (editor.groupName.trim().length > 50) return 'GroupName 最長 50 個字元。'
  if (!editor.groupLeader) return '請選擇 GroupLeader。'
  const leader = users.find((user) => user.userNo === editor.groupLeader)
  if (!leader || (leader.userLevel !== 0 && leader.userLevel !== 1)) return 'GroupLeader 必須是 Administrator 或 Group Leader。'
  if (records.value.some((group) => group.groupNo.toLocaleUpperCase() === groupNo
    && !(editorMode.value === 'edit' && group.groupNo === selectedGroupNo.value))) return 'GroupNo 已存在。'
  return ''
}

function saveBasis() {
  if (!usesDevelopmentPreview.value || !editorOpen.value) return
  if (editorMode.value !== 'add' && !currentSingleTarget()) { editorError.value = '操作目標已變更，請重新選取。'; return }
  editorError.value = validateEditor()
  if (editorError.value) return
  const groupNo = editor.groupNo.trim().toLocaleUpperCase()
  const groupName = editor.groupName.trim().toLocaleUpperCase()
  if (editorMode.value === 'edit') {
    const group = currentSingleTarget()
    if (!group || group.issueState !== 0) {
      editorError.value = '群組狀態已變更，請重新載入後再修改。'
      return
    }
    Object.assign(group, {
      groupName, groupLeader: editor.groupLeader, description: editor.description.trim(),
      dataStamp: group.dataStamp + 1,
    })
    pageMessage.value = `已模擬修改 ${groupNo}（DataStamp ${group.dataStamp}）。`
    selectedGroupNo.value = groupNo
  } else {
    const copied = editorMode.value === 'copy' ? currentSingleTarget() : null
    const group: GroupRecord = {
      groupNo, groupName, groupLeader: editor.groupLeader, description: editor.description.trim(),
      issueState: 0, dataStamp: 1, creator: simulatedActor.userNo,
      createDate: new Date().toLocaleString('zh-TW', { hour12: false }),
      memberNos: [...new Set([editor.groupLeader, ...editor.memberNos])],
      groupPrivileges: copied ? [...copied.groupPrivileges] : [],
      waitPrivileges: [],
    }
    records.value.unshift(group)
    if (copied) {
      // The source saves the copied basis and replacement member list through separate Service calls.
      group.memberNos = [...new Set([editor.groupLeader, ...editor.memberNos])]
      if (editor.memberNos.length) group.dataStamp += 1
    }
    activeState.value = 0
    keyword.value = ''
    selectedGroupNo.value = groupNo
    checkedGroupNos.value = []
    pageMessage.value = `${editorMode.value === 'copy' ? '已模擬複製' : '已模擬新增'} ${groupNo}；新群組狀態為 Unfrozen，GroupLeader 已自動加入群組。${copied && editor.memberNos.length ? ' Basis 與成員清單分兩步模擬儲存。' : ''}`
  }
  editorOpen.value = false
}

function openMemberEditor() {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  const group = selectedGroup.value
  if (!group) return
  if (!(simulatedActor.userLevel === 0 || (simulatedActor.userLevel === 1 && group.issueState === 2 && group.groupLeader === simulatedActor.userNo))) {
    pageMessage.value = '目前合成登入者是 Administrator；此 DEV 範例不模擬其他登入者的群組管理權。'
    return
  }
  assignedDraft.value = [...group.memberNos]
  modalTargets.value = [snapshot(group)]
  availableSelection.value = []
  assignedSelection.value = []
  memberSearch.value = ''
  memberSearchAssigned.value = ''
  memberEditorOpen.value = true
}

function moveEditorUsersToAssigned() {
  const visible = new Set(editorAvailableUsers.value.map((user) => user.userNo))
  editor.memberNos = [...new Set([...editor.memberNos, ...editorAvailableSelection.value.filter((no) => visible.has(no))])]
  editorAvailableSelection.value = []
}

function moveEditorUsersToAvailable() {
  const visible = new Set(editorAssignedUsers.value.map((user) => user.userNo))
  const selected = new Set(editorAssignedSelection.value.filter((no) => visible.has(no)))
  editor.memberNos = editor.memberNos.filter((userNo) => !selected.has(userNo))
  editorAssignedSelection.value = []
}

function saveEditorMembers() {
  const group = currentSingleTarget()
  if (!editorOpen.value || !group || editorMode.value !== 'edit') { editorError.value = '操作目標已變更，請重新選取。'; return }
  if (group.issueState !== 0) {
    editorError.value = '僅 Unfrozen 群組可修改成員。'
    return
  }
  group.memberNos = [...new Set([group.groupLeader, ...editor.memberNos])]
  group.dataStamp += 1
  pageMessage.value = `已模擬呼叫 UpdUserGroupByGroupNo 更新 ${group.groupNo} 成員清單（DataStamp ${group.dataStamp}）。`
  editorOpen.value = false
}

function moveSelectedToAssigned() {
  const visible = new Set(availableUsers.value.map((user) => user.userNo))
  assignedDraft.value = [...new Set([...assignedDraft.value, ...availableSelection.value.filter((no) => visible.has(no))])]
  availableSelection.value = []
}

function moveSelectedToAvailable() {
  const visible = new Set(assignedUsers.value.map((user) => user.userNo))
  const selected = new Set(assignedSelection.value.filter((no) => visible.has(no)))
  assignedDraft.value = assignedDraft.value.filter((userNo) => !selected.has(userNo))
  assignedSelection.value = []
}

function saveMembers() {
  const group = currentSingleTarget()
  if (!memberEditorOpen.value || !group) { pageMessage.value = '操作目標已變更，請重新選取。'; memberEditorOpen.value = false; return }
  group.memberNos = [...new Set([group.groupLeader, ...assignedDraft.value])]
  group.dataStamp += 1
  pageMessage.value = `已模擬替換 ${group.groupNo} 的成員清單（DataStamp ${group.dataStamp}）。`
  memberEditorOpen.value = false
}

function openGroupPrivileges() {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  if (!selectedGroup.value || activeState.value !== 2 || simulatedActor.userLevel !== 0) return
  permissionDraft.value = [...selectedGroup.value.groupPrivileges]
  modalTargets.value = [snapshot(selectedGroup.value)]
  permissionOpen.value = true
}

function saveGroupPrivileges() {
  const group = currentSingleTarget()
  if (!permissionOpen.value || !group || group.issueState !== 2 || simulatedActor.userLevel !== 0) { permissionOpen.value = false; pageMessage.value = '操作目標已變更，請重新選取。'; return }
  group.groupPrivileges = [...permissionDraft.value]
  group.dataStamp += 1
  pageMessage.value = `已模擬儲存 ${group.groupNo} 的一般權限（DataStamp ${group.dataStamp}）；此面板僅為 UR104 範圍的 DEV 示意。`
  permissionOpen.value = false
}

function openWaitPrivileges() {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  if (!selectedGroup.value) return
  waitPermissionDraft.value = [...selectedGroup.value.waitPrivileges]
  modalTargets.value = [snapshot(selectedGroup.value)]
  waitPermissionOpen.value = true
}

function setWaitSelection(mode: 'all' | 'none' | 'invert') {
  if (mode === 'all') waitPermissionDraft.value = waitFunctionOptions.map((option) => option.key)
  else if (mode === 'none') waitPermissionDraft.value = []
  else waitPermissionDraft.value = waitFunctionOptions.map((option) => option.key).filter((key) => !waitPermissionDraft.value.includes(key))
}

function saveWaitPrivileges() {
  const group = currentSingleTarget()
  if (!waitPermissionOpen.value || !group) { waitPermissionOpen.value = false; pageMessage.value = '操作目標已變更，請重新選取。'; return }
  group.waitPrivileges = [...waitPermissionDraft.value]
  group.dataStamp += 1
  pageMessage.value = `已模擬儲存 ${group.groupNo} 的等待處置權限旗標（DataStamp ${group.dataStamp}）；未連線資料庫。`
  waitPermissionOpen.value = false
}

function openDelete() {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  const targets = selectedTargetGroupNos.value.map((groupNo) => records.value.find((group) => group.groupNo === groupNo)).filter(Boolean) as GroupRecord[]
  if (!targets.length) return
  if (targets.some((group) => group.issueState === 1)) {
    pageMessage.value = 'Pending 群組不可刪除；請先篩選並選取 Unfrozen、Unused 或 Active 群組。'
    return
  }
  if (targets.some((group) => group.issueState !== 0 && group.issueState !== -1 && group.issueState !== 2)) return
  modalTargets.value = targets.map(snapshot); deleteOpen.value = true
}

function deleteSelected() {
  const targets = currentModalTargets()
  if (!deleteOpen.value || !targets) { deleteOpen.value = false; pageMessage.value = '操作目標已變更，請重新選取。'; return }
  const hardDeleteNos = targets.filter((group) => group.issueState === 0 || group.issueState === -1).map((group) => group.groupNo)
  const softDeleteNos = targets.filter((group) => group.issueState === 2).map((group) => group.groupNo)
  records.value = records.value.filter((group) => !hardDeleteNos.includes(group.groupNo))
  for (const group of records.value.filter((item) => softDeleteNos.includes(item.groupNo))) {
    group.issueState = -1
    group.dataStamp += 1
  }
  selectedGroupNo.value = visibleGroups.value[0]?.groupNo ?? ''
  checkedGroupNos.value = []
  pageMessage.value = `已模擬刪除 ${hardDeleteNos.length} 筆 Unfrozen/Unused 群組，並將 ${softDeleteNos.length} 筆 Active 群組標成 Unused。`
  deleteOpen.value = false
}

function openApprove() {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  const targets = records.value.filter((group) => selectedTargetGroupNos.value.includes(group.groupNo))
  if (!targets.length || targets.some((group) => group.issueState !== 0)) {
    pageMessage.value = '核准只接受 Unfrozen 群組。'
    return
  }
  modalTargets.value = targets.map(snapshot); approveOpen.value = true
}

function approveSelected() {
  const targets = currentModalTargets()
  if (!approveOpen.value || !targets || targets.some((group) => group.issueState !== 0)) { approveOpen.value = false; pageMessage.value = '操作目標已變更，請重新選取。'; return }
  for (const group of targets) {
    group.issueState = 2
    group.dataStamp += 1
  }
  activeState.value = 0
  checkedGroupNos.value = []
  pageMessage.value = `已模擬核准 ${targets.length} 筆群組並將狀態設為 Active；未執行正式 IssueManagement 簽核流程。`
  approveOpen.value = false
}

function closeEditor() {
  editorOpen.value = false
  editorError.value = ''
}
</script>

<template>
  <main class="group-page">
    <template v-if="usesDevelopmentPreview">
    <div :inert="modalOpen">
    <header class="page-header">
      <div>
        <p class="eyebrow">USR / UR102</p>
        <h1>群組基本資料 <span>GROUP BASIS</span></h1>
        <p class="subtitle">群組主檔、成員與權限設定</p>
      </div>
      <button class="close-button" type="button" @click="emit('close')">關閉</button>
    </header>

    <div class="dev-banner"><strong>DEV 假資料</strong><span>本頁不呼叫 API；所有修改只存在目前頁面記憶體。</span></div>

    <nav class="state-tabs" aria-label="群組狀態">
      <button v-for="option in stateOptions" :key="option.value" type="button" :class="{ active: activeState === option.value }" @click="activeState = option.value">
        {{ option.label }} <span>{{ counts[option.value] }}</span>
      </button>
    </nav>

    <section class="toolbar">
      <label class="search-field"><span>GroupNo</span><input v-model="keyword" maxlength="20" placeholder="輸入群組代碼" /></label>
      <div class="toolbar-actions">
        <button class="primary" type="button" @click="beginEditor('add')">新增</button>
        <button type="button" :disabled="!selectedGroup || selectedGroup.issueState !== 0" @click="beginEditor('edit')">修改</button>
        <button type="button" :disabled="!selectedGroup" @click="beginEditor('copy')">複製</button>
        <button type="button" :disabled="!selectedTargetGroupNos.length || activeState !== 0" @click="openApprove">核准</button>
        <button type="button" :disabled="!selectedGroup" @click="openMemberEditor">設定使用者</button>
        <button type="button" :disabled="!selectedGroup || activeState !== 2 || simulatedActor.userLevel !== 0" @click="openGroupPrivileges">設定一般權限</button>
        <button type="button" :disabled="!selectedGroup" @click="openWaitPrivileges">等待權限</button>
        <button class="danger" type="button" :disabled="!selectedTargetGroupNos.length" @click="openDelete">刪除</button>
      </div>
    </section>

    <p class="page-message" role="status">{{ pageMessage }}</p>

    <section class="workspace">
      <div class="table-card">
        <div class="table-heading"><h2>群組清單</h2><span>{{ visibleGroups.length }} 筆</span></div>
        <div class="table-scroll">
          <table>
            <thead><tr><th class="check-cell"><input type="checkbox" :checked="allVisibleChecked" aria-label="全選目前清單" @change="toggleVisibleChecks" /></th><th>群組代碼</th><th>群組名稱</th><th>GroupLeader</th><th>狀態</th></tr></thead>
            <tbody>
              <tr v-for="group in visibleGroups" :key="group.groupNo" :class="{ selected: selectedGroupNo === group.groupNo }" @click="selectGroup(group)">
                <td class="check-cell" @click.stop><input type="checkbox" :checked="checkedGroupNos.includes(group.groupNo)" :aria-label="`選取 ${group.groupNo}`" @change="toggleGroupCheck(group.groupNo)" /></td>
                <td class="code-cell">{{ group.groupNo }}</td><td>{{ group.groupName }}</td><td>{{ userName(group.groupLeader) }}</td>
                <td><span class="state-pill" :class="`state-${group.issueState}`">{{ stateLabel(group.issueState) }}</span></td>
              </tr>
              <tr v-if="visibleGroups.length === 0"><td colspan="5" class="empty-cell">此狀態沒有符合的群組。</td></tr>
            </tbody>
          </table>
        </div>
      </div>

      <aside v-if="selectedGroup" class="detail-card">
        <div class="detail-heading"><div><p class="eyebrow">群組明細</p><h2>{{ selectedGroup.groupName }}</h2></div><span class="state-pill" :class="`state-${selectedGroup.issueState}`">{{ stateLabel(selectedGroup.issueState) }}</span></div>
        <dl>
          <div><dt>GroupNo</dt><dd>{{ selectedGroup.groupNo }}</dd></div>
          <div><dt>GroupLeader</dt><dd>{{ userName(selectedGroup.groupLeader) }} <small>{{ selectedGroup.groupLeader }}</small></dd></div>
          <div><dt>成員</dt><dd>{{ selectedGroup.memberNos.length }} 人</dd></div>
          <div><dt>建立者 / 時間</dt><dd>{{ selectedGroup.creator }} <small>{{ selectedGroup.createDate }}</small></dd></div>
          <div><dt>DataStamp</dt><dd>{{ selectedGroup.dataStamp }}</dd></div>
        </dl>
        <p class="description">{{ selectedGroup.description || '（無描述）' }}</p>
        <section class="detail-subsection"><h3>群組成員</h3><ul><li v-for="member in selectedGroup.memberNos" :key="member">{{ userName(member) }} <small>{{ member }}</small></li><li v-if="selectedGroup.memberNos.length === 0" class="muted">尚未設定成員</li></ul></section>
        <section class="detail-subsection"><h3>權限摘要</h3><p>一般權限 {{ selectedGroup.groupPrivileges.length }} 項 · 等待處置 {{ selectedGroup.waitPrivileges.length }} 項</p></section>
      </aside>
      <aside v-else class="detail-card empty-detail">選取群組以檢視明細。</aside>
    </section>

    </div>
    <div v-if="editorOpen" class="overlay" @click.self="closeEditor">
      <section class="dialog editor-dialog" role="dialog" aria-modal="true" :aria-label="editorTitle">
        <header class="dialog-header"><div><p class="eyebrow">UR102</p><h2>{{ editorTitle }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeEditor">×</button></header>
        <nav class="dialog-tabs"><button type="button" :class="{ active: editorTab === 'basis' }" @click="editorTab = 'basis'">Basis</button><button type="button" :class="{ active: editorTab === 'members' }" :disabled="editorMode === 'add'" @click="editorTab = 'members'">Set User</button></nav>
        <div v-if="editorTab === 'basis'" class="form-grid">
          <label>GroupNo <input v-model="editor.groupNo" :readonly="editorMode === 'edit'" maxlength="20" @blur="editor.groupNo = editor.groupNo.trim().toLocaleUpperCase()" /></label>
          <label>GroupName <input v-model="editor.groupName" maxlength="50" @blur="editor.groupName = editor.groupName.trim().toLocaleUpperCase()" /></label>
          <label>GroupLeader <select v-model="editor.groupLeader"><option value="">請選擇 GroupLeader</option><option v-for="user in eligibleLeaders" :key="user.userNo" :value="user.userNo">{{ user.userNo }} — {{ user.userName }} (Level {{ user.userLevel }})</option></select><small>來源 Service 僅接受 Administrator 或 Group Leader。</small></label>
          <label class="wide-field">Description <textarea v-model="editor.description" rows="4" /></label>
        </div>
        <div v-else class="editor-members">
          <p>來源表單載入群組成員與使用者清單；Administrator 與 Anonymous 不列入可配置清單。Basis 與成員批次更新分開儲存。</p>
          <label class="member-search">搜尋成員<input v-model="editorMemberSearch" placeholder="UserNo / 使用者名稱 / 部門" /></label>
          <div class="dual-list">
            <section><strong class="list-title">未選取使用者</strong><select v-model="editorAvailableSelection" multiple size="9"><option v-for="user in editorAvailableUsers" :key="user.userNo" :value="user.userNo">{{ user.userNo }} — {{ user.userName }}</option></select></section>
            <div class="move-buttons"><button type="button" @click="moveEditorUsersToAssigned">加入 →</button><button type="button" @click="moveEditorUsersToAvailable">← 移除</button></div>
            <section><strong class="list-title">已選取使用者</strong><select v-model="editorAssignedSelection" multiple size="9"><option v-for="user in editorAssignedUsers" :key="user.userNo" :value="user.userNo">{{ user.userNo }} — {{ user.userName }}</option></select></section>
          </div>
          <p class="muted">GroupLeader 會自動保留在最終成員清單。複製時，按下方按鈕依序模擬新增主檔及成員清單更新。</p>
        </div>
        <p v-if="editorError" class="error-message">{{ editorError }}</p>
        <footer class="dialog-footer"><button type="button" @click="closeEditor">取消</button><button v-if="editorTab === 'basis'" class="primary" type="button" @click="saveBasis">儲存主檔</button><button v-else-if="editorMode === 'edit'" class="primary" type="button" @click="saveEditorMembers">更新成員清單</button><button v-else class="primary" type="button" @click="saveBasis">新增主檔與成員</button></footer>
      </section>
    </div>

    <div v-if="memberEditorOpen" class="overlay" @click.self="memberEditorOpen = false">
      <section class="dialog wide-dialog" role="dialog" aria-modal="true" aria-label="設定群組使用者">
        <header class="dialog-header"><div><p class="eyebrow">{{ modalTargets[0]?.groupNo }}</p><h2>設定使用者</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="memberEditorOpen = false">×</button></header>
        <p class="helper-copy">允許配置 UserLevel 1、2；GroupLeader 由新增流程自動納入。兩個清單支援多選，使用箭頭按鈕移動。</p>
        <div class="dual-list">
          <section><label class="list-label">未選取使用者<input v-model="memberSearch" placeholder="搜尋使用者" /></label><select v-model="availableSelection" multiple size="10"><option v-for="user in availableUsers" :key="user.userNo" :value="user.userNo">{{ user.userNo }} — {{ user.userName }}</option></select></section>
          <div class="move-buttons"><button type="button" @click="moveSelectedToAssigned">加入 →</button><button type="button" @click="moveSelectedToAvailable">← 移除</button></div>
          <section><label class="list-label">已選取使用者<input v-model="memberSearchAssigned" placeholder="搜尋使用者" /></label><select v-model="assignedSelection" multiple size="10"><option v-for="user in assignedUsers" :key="user.userNo" :value="user.userNo">{{ user.userNo }} — {{ user.userName }}</option></select></section>
        </div>
        <footer class="dialog-footer"><button type="button" @click="memberEditorOpen = false">取消</button><button class="primary" type="button" @click="saveMembers">替換成員清單</button></footer>
      </section>
    </div>

    <div v-if="permissionOpen" class="overlay" @click.self="permissionOpen = false">
      <section class="dialog compact-dialog" role="dialog" aria-modal="true" aria-label="一般群組權限">
        <header class="dialog-header"><div><p class="eyebrow">{{ modalTargets[0]?.groupNo }} · UR104</p><h2>設定一般權限</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="permissionOpen = false">×</button></header>
        <p class="helper-copy">僅 Active 群組的管理員可開啟。權限項目為示意清單，尚未對照 UR104 權限定義。</p>
        <label v-for="option in groupFunctionOptions" :key="option.key" class="check-option"><input v-model="permissionDraft" type="checkbox" :value="option.key" />{{ option.label }}</label>
        <footer class="dialog-footer"><button type="button" @click="permissionOpen = false">取消</button><button class="primary" type="button" @click="saveGroupPrivileges">儲存 DEV 權限</button></footer>
      </section>
    </div>

    <div v-if="waitPermissionOpen" class="overlay" @click.self="waitPermissionOpen = false">
      <section class="dialog compact-dialog" role="dialog" aria-modal="true" aria-label="等待處置權限">
        <header class="dialog-header"><div><p class="eyebrow">{{ modalTargets[0]?.groupNo }} · THEIL BU1</p><h2>等待處置權限</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="waitPermissionOpen = false">×</button></header>
        <p class="helper-copy">對應 THEIL.wsUSR.LoadWaitPriv / UpdWaitPriv；DEV 使用合成 FunctionNo 欄位，不寫入資料庫。</p>
        <div class="selection-tools"><button type="button" @click="setWaitSelection('all')">全選</button><button type="button" @click="setWaitSelection('none')">全不選</button><button type="button" @click="setWaitSelection('invert')">反向選取</button></div>
        <label v-for="option in waitFunctionOptions" :key="option.key" class="check-option"><input v-model="waitPermissionDraft" type="checkbox" :value="option.key" /><span>{{ option.label }}</span><code>{{ option.key }}</code></label>
        <footer class="dialog-footer"><button type="button" @click="waitPermissionOpen = false">取消</button><button class="primary" type="button" @click="saveWaitPrivileges">儲存 DEV 旗標</button></footer>
      </section>
    </div>

    <div v-if="deleteOpen" class="overlay" @click.self="deleteOpen = false">
      <section class="dialog compact-dialog" role="alertdialog" aria-modal="true" aria-label="確認刪除群組">
        <header class="dialog-header"><div><p class="eyebrow">刪除確認</p><h2>確認刪除群組？</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="deleteOpen = false">×</button></header>
        <p>選取 {{ modalTargets.length }} 筆：{{ modalTargets.map((target) => target.groupNo).join('、') }}。Unfrozen/Unused 會模擬實體刪除；Active 會改為 Unused。服務端會帶入 IssueState 與 DataStamp。</p>
        <footer class="dialog-footer"><button type="button" @click="deleteOpen = false">取消</button><button class="danger" type="button" @click="deleteSelected">確認刪除</button></footer>
      </section>
    </div>

    <div v-if="approveOpen" class="overlay" @click.self="approveOpen = false">
      <section class="dialog compact-dialog" role="alertdialog" aria-modal="true" aria-label="確認核准群組">
        <header class="dialog-header"><div><p class="eyebrow">簽核模擬</p><h2>核准選取群組？</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="approveOpen = false">×</button></header>
        <p>來源使用 IssueNo「GROUP BASIS」查 IssueManagement；DEV 將直接把 Unfrozen 狀態模擬為 Active。</p>
        <p>操作群組：{{ modalTargets.map((target) => target.groupNo).join('、') }}</p>
        <footer class="dialog-footer"><button type="button" @click="approveOpen = false">取消</button><button class="primary" type="button" @click="approveSelected">模擬核准</button></footer>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </main>
</template>

<style scoped>
.group-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f4f6f9;color:#1e293b;font-family:inherit}.page-header,.toolbar,.table-heading,.detail-heading,.dialog-header,.dialog-footer,.toolbar-actions,.state-tabs,.selection-tools{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-header{margin-bottom:16px}.eyebrow{margin:0 0 5px;color:#64748b;font-size:11px;font-weight:700;letter-spacing:.1em;text-transform:uppercase}.page-header h1{margin:0;font-size:25px}.page-header h1 span{margin-left:8px;color:#64748b;font-size:14px;font-weight:600}.subtitle{margin:5px 0 0;color:#64748b;font-size:13px}.close-button,.toolbar button,.dialog button,.state-tabs button,.selection-tools button{border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#334155;padding:8px 12px;font:inherit;font-size:13px;cursor:pointer}.toolbar button:disabled{cursor:not-allowed;opacity:.45}.close-button:hover,.toolbar button:hover:not(:disabled),.dialog button:hover,.selection-tools button:hover{background:#f1f5f9}.dev-banner{display:flex;gap:10px;align-items:center;margin-bottom:14px;padding:10px 13px;border:1px solid #f6d27d;border-radius:7px;background:#fffbeb;color:#765311;font-size:12px}.dev-banner strong{padding:3px 7px;border-radius:4px;background:#fef0c2}.state-tabs{justify-content:flex-start;gap:6px;margin:0 0 14px;border-bottom:1px solid #dbe2ea}.state-tabs button{border:0;border-radius:6px 6px 0 0;background:transparent;color:#64748b}.state-tabs button.active{border-bottom:2px solid #2563eb;color:#1d4ed8;font-weight:700}.state-tabs button span{margin-left:5px;color:#94a3b8}.toolbar{align-items:flex-end;margin-bottom:10px}.search-field{display:grid;gap:5px;min-width:205px;color:#475569;font-size:12px;font-weight:600}.search-field input,.form-grid input,.form-grid select,.form-grid textarea,.list-label input{width:100%;border:1px solid #cbd5e1;border-radius:5px;background:#fff;padding:8px 9px;color:#1e293b;font:inherit;font-size:13px;box-sizing:border-box}.toolbar-actions{justify-content:flex-end;flex-wrap:wrap}.toolbar .primary,.dialog .primary{border-color:#2563eb;background:#2563eb;color:white}.toolbar .primary:hover,.dialog .primary:hover{background:#1d4ed8}.toolbar .danger,.dialog .danger{border-color:#dc2626;background:#fff;color:#b91c1c}.page-message{min-height:18px;margin:0 0 12px;color:#64748b;font-size:12px}.workspace{display:grid;grid-template-columns:minmax(0,1.5fr) minmax(310px,.8fr);gap:16px;align-items:start}.table-card,.detail-card{overflow:hidden;border:1px solid #dbe2ea;border-radius:8px;background:#fff;box-shadow:0 1px 2px #0f172a0a}.table-heading{padding:13px 15px;border-bottom:1px solid #e2e8f0}.table-heading h2,.detail-heading h2{margin:0;font-size:15px}.table-heading>span{color:#64748b;font-size:12px}.table-scroll{overflow:auto}table{width:100%;border-collapse:collapse;font-size:12px}th,td{padding:10px 9px;border-bottom:1px solid #eef2f6;text-align:left;white-space:nowrap}th{background:#f8fafc;color:#64748b;font-size:11px;font-weight:700}tbody tr{cursor:pointer}tbody tr:hover,tbody tr.selected{background:#eff6ff}.check-cell{width:30px;text-align:center}input[type=checkbox]{accent-color:#2563eb}.code-cell{font-weight:700;color:#1d4ed8}.state-pill{display:inline-block;border-radius:999px;padding:3px 8px;background:#e2e8f0;color:#475569;font-size:10px;font-weight:700}.state-0{background:#e0f2fe;color:#075985}.state-1{background:#fef3c7;color:#92400e}.state-2{background:#dcfce7;color:#166534}.state--1{background:#f1f5f9;color:#64748b}.empty-cell{text-align:center;color:#94a3b8;padding:30px}.detail-card{padding:15px}.detail-heading{align-items:flex-start;margin-bottom:12px}.detail-heading h2{font-size:17px}.detail-card dl{display:grid;gap:0;margin:0}.detail-card dl>div{display:grid;grid-template-columns:115px 1fr;gap:8px;padding:8px 0;border-bottom:1px solid #f1f5f9;font-size:12px}.detail-card dt{color:#64748b}.detail-card dd{margin:0;font-weight:600}.detail-card small,.member-summary small{display:block;color:#94a3b8;font-size:10px;font-weight:400}.description{margin:12px 0;color:#475569;font-size:12px;line-height:1.55}.detail-subsection{padding-top:11px;border-top:1px solid #eef2f6}.detail-subsection h3{margin:0 0 8px;font-size:12px}.detail-subsection ul,.member-summary ul{display:grid;gap:6px;margin:0;padding:0;list-style:none}.detail-subsection li{font-size:11px}.detail-subsection li small{display:inline;margin-left:5px}.detail-subsection p{margin:0;color:#64748b;font-size:11px}.empty-detail{display:grid;min-height:170px;place-items:center;color:#94a3b8;font-size:13px}.overlay{position:fixed;z-index:1000;inset:0;display:grid;place-items:center;overflow:auto;padding:20px;background:#0f172a70}.dialog{width:min(100%,600px);max-height:min(92vh,850px);overflow:auto;border-radius:10px;background:white;padding:20px;box-shadow:0 20px 60px #0f172a40}.wide-dialog{width:min(100%,840px)}.compact-dialog{width:min(100%,470px)}.dialog-header{margin-bottom:14px}.dialog-header h2{margin:0;font-size:19px}.icon-button{width:32px;height:32px;padding:0!important;font-size:22px!important}.dialog-tabs{display:flex;gap:18px;margin-bottom:16px;border-bottom:1px solid #e2e8f0}.dialog-tabs button{border:0;border-radius:0;background:transparent;color:#64748b}.dialog-tabs button.active{border-bottom:2px solid #2563eb;color:#1d4ed8;font-weight:700}.dialog-tabs button:disabled{opacity:.4}.form-grid{display:grid;grid-template-columns:1fr 1fr;gap:14px}.form-grid label,.list-label{display:grid;gap:6px;color:#475569;font-size:12px;font-weight:600}.form-grid label small{color:#94a3b8;font-size:10px;font-weight:400}.wide-field{grid-column:1/-1}.form-grid textarea{resize:vertical}.dialog-footer{justify-content:flex-end;margin-top:18px;padding-top:13px;border-top:1px solid #eef2f6}.error-message{margin:12px 0 0;color:#b91c1c;font-size:12px}.member-summary,.helper-copy,.compact-dialog>p{color:#64748b;font-size:12px;line-height:1.6}.member-summary ul{margin:12px 0}.muted{color:#94a3b8}.dual-list{display:grid;grid-template-columns:1fr auto 1fr;gap:12px;align-items:center}.dual-list section{min-width:0}.list-label{margin-bottom:7px}.dual-list select{width:100%;border:1px solid #cbd5e1;border-radius:5px;padding:6px;background:white;color:#334155}.dual-list option{padding:4px}.move-buttons{display:grid;gap:8px}.selection-tools{justify-content:flex-start;margin:8px 0 12px}.selection-tools button{padding:6px 9px;font-size:11px}.check-option{display:flex;align-items:center;gap:9px;padding:8px 2px;border-bottom:1px solid #f1f5f9;color:#334155;font-size:12px}.check-option code{margin-left:auto;color:#94a3b8;font-size:10px}
.list-title{display:block;margin-bottom:6px;color:#475569;font-size:12px}.editor-members>p{margin:0 0 12px;color:#64748b;font-size:12px;line-height:1.55}.member-search{display:grid;gap:6px;margin-bottom:12px;color:#475569;font-size:12px;font-weight:600}.member-search input{border:1px solid #cbd5e1;border-radius:5px;padding:8px;font:inherit}.editor-members .muted{margin-top:10px;font-size:11px}
@media(max-width:980px){.workspace{grid-template-columns:1fr}.toolbar{align-items:stretch;flex-direction:column}.toolbar-actions{justify-content:flex-start}}
@media(max-width:620px){.group-page{padding:16px}.page-header h1{font-size:21px}.state-tabs{overflow:auto}.toolbar-actions{display:grid;grid-template-columns:repeat(2,minmax(0,1fr))}.toolbar-actions button{width:100%}.form-grid{grid-template-columns:1fr}.wide-field{grid-column:auto}.dual-list{grid-template-columns:1fr}.move-buttons{grid-template-columns:1fr 1fr}.detail-card dl>div{grid-template-columns:100px 1fr}}
</style>
