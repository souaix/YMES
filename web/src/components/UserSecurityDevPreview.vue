<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type UserLevel = 0 | 1 | 2 | 3
type UserType = 0 | 1 | 2
type EditorMode = 'add' | 'edit' | 'copy'
type Target = { userNo: string; issueState: IssueState; userLevel: UserLevel }

interface UserRecord {
  userNo: string
  userName: string
  userLevel: UserLevel
  userType: UserType
  departmentNo: string
  departmentName: string
  shiftNo: string
  customerNo: string
  mobileNo: string
  emailAddress: string
  lineId: string
  weChatId: string
  watchId: string
  description: string
  issueState: IssueState
  resetPassword: boolean
  creator: string
  createDate: string
  groups: string[]
}

interface UserDraft extends Omit<UserRecord, 'issueState' | 'creator' | 'createDate'> {
  issueState?: IssueState
  password: string
  confirmPassword: string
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
const levelNames: Record<UserLevel, string> = {
  0: 'Administrator',
  1: 'Group Leader',
  2: 'End User',
  3: 'Anonymous',
}
const typeNames: Record<UserType, string> = { 0: 'Employee', 1: 'Customer', 2: 'Others' }
const groupOptions = ['DEV-OPERATOR', 'DEV-QUALITY', 'DEV-READONLY']
const departmentOptions = [
  { no: 'DEV-FAB', name: 'DEV 測試部門' },
  { no: 'DEV-QA', name: 'DEV 品質部門' },
]
const shiftOptions = ['DEV-DAY', 'DEV-NIGHT']
const customerOptions = ['DEV-CUSTOMER', 'DEV-CUSTOMER-02']

const makeSeedRecords = (): UserRecord[] => [
  {
    userNo: 'DEV.ADMIN', userName: 'DEV 管理者', userLevel: 0, userType: 2,
    departmentNo: '', departmentName: '', shiftNo: '', customerNo: '', mobileNo: '',
    emailAddress: 'admin@example.invalid', lineId: '', weChatId: '', watchId: '',
    description: '合成管理者範例', issueState: 2, resetPassword: false,
    creator: 'DEV.SEED', createDate: '2026/12/02 08:00:00', groups: ['DEV-QUALITY'],
  },
  {
    userNo: 'DEV.OPR-01', userName: 'DEV 現場操作員', userLevel: 2, userType: 0,
    departmentNo: 'DEV-FAB', departmentName: 'DEV 測試部門', shiftNo: 'DEV-DAY', customerNo: '',
    mobileNo: '+886900000001', emailAddress: 'operator@example.invalid', lineId: '', weChatId: '', watchId: '',
    description: '合成員工範例', issueState: 0, resetPassword: false,
    creator: 'DEV.ADMIN', createDate: '2026/12/02 08:10:00', groups: ['DEV-OPERATOR'],
  },
  {
    userNo: 'DEV.CUS-01', userName: 'DEV 客戶檢視', userLevel: 2, userType: 1,
    departmentNo: '', departmentName: '', shiftNo: '', customerNo: 'DEV-CUSTOMER', mobileNo: '',
    emailAddress: 'customer@example.invalid', lineId: '', weChatId: '', watchId: '',
    description: '合成客戶範例', issueState: 1, resetPassword: true,
    creator: 'DEV.ADMIN', createDate: '2026/12/02 08:20:00', groups: ['DEV-READONLY'],
  },
  {
    userNo: 'DEV.OLD-01', userName: 'DEV 停用範例', userLevel: 3, userType: 2,
    departmentNo: '', departmentName: '', shiftNo: '', customerNo: '', mobileNo: '',
    emailAddress: '', lineId: '', weChatId: '', watchId: '',
    description: '合成停用範例', issueState: -1, resetPassword: false,
    creator: 'DEV.ADMIN', createDate: '2026/12/02 08:30:00', groups: [],
  },
]
const records = ref<UserRecord[]>(makeSeedRecords())

const activeState = ref<IssueState>(0)
const keyword = ref('')
const selectedUserNo = ref('DEV.OPR-01')
const pageMessage = ref('資料來自本機合成範例；所有變更只保留在目前頁面記憶體。')
const editorOpen = ref(false)
const editorMode = ref<EditorMode>('add')
const editorError = ref('')
const editorTab = ref<'basis' | 'groups'>('basis')
const approvalOpen = ref(false)
const deleteOpen = ref(false)
const resetOpen = ref(false)
const groupOpen = ref(false)
const modalTarget = ref<Target | null>(null)
const modalError = ref('')
const resetPassword = ref('')
const resetPasswordConfirm = ref('')
const resetOnFirstLogin = ref(false)
const selectedGroups = ref<string[]>([])
const simulatedActor = { userNo: 'DEV.ADMIN', userLevel: 0 as UserLevel }

const emptyDraft = (): UserDraft => ({
  userNo: '', userName: '', userLevel: 2, userType: 2,
  departmentNo: '', departmentName: '', shiftNo: '', customerNo: '',
  mobileNo: '', emailAddress: '', lineId: '', weChatId: '', watchId: '',
  description: '', resetPassword: false, groups: [], password: '', confirmPassword: '',
})
const draft = reactive<UserDraft>(emptyDraft())

const counts = computed(() => Object.fromEntries(stateOptions.map((option) => [
  option.value,
  records.value.filter((record) => record.issueState === option.value).length,
])) as Record<IssueState, number>)
const visibleRecords = computed(() => {
  const query = keyword.value.trim().toLocaleLowerCase()
  return records.value.filter((record) => {
    if (record.issueState !== activeState.value) return false
    if (!query) return true
    return [record.userNo, record.userName, record.departmentNo, record.departmentName,
      record.shiftNo, record.customerNo, record.emailAddress, record.mobileNo]
      .some((value) => value.toLocaleLowerCase().includes(query))
  })
})
const selectedUser = computed(() => visibleRecords.value.find((record) => record.userNo === selectedUserNo.value) ?? null)
const modalOpen = computed(() => editorOpen.value || approvalOpen.value || deleteOpen.value || resetOpen.value || groupOpen.value)
const editorTitle = computed(() => ({ add: '新增使用者', edit: '修改使用者', copy: '複製使用者' })[editorMode.value])
const lockedIdentityFields = computed(() => editorMode.value === 'edit' && draft.issueState !== 0)
const userNoReadOnly = computed(() => editorMode.value === 'edit')
const selectedGroupNames = computed(() => selectedUser.value?.groups ?? [])

function departmentNameFor(departmentNo: string) {
  return departmentOptions.find((item) => item.no === departmentNo)?.name ?? ''
}

watch([visibleRecords, selectedUserNo], () => {
  if (!visibleRecords.value.some((record) => record.userNo === selectedUserNo.value)) selectedUserNo.value = ''
}, { flush: 'sync' })

function targetFor(record: UserRecord): Target { return { userNo: record.userNo, issueState: record.issueState, userLevel: record.userLevel } }
function currentTarget(): UserRecord | null {
  const record = selectedUser.value
  const target = modalTarget.value
  return usesDevelopmentPreview.value && record && target && record.userNo === target.userNo && record.issueState === target.issueState && record.userLevel === target.userLevel ? record : null
}
function resetPreview(): void {
  editorOpen.value = false; approvalOpen.value = false; deleteOpen.value = false; groupOpen.value = false; resetOpen.value = false
  modalTarget.value = null; Object.assign(draft, emptyDraft()); resetPassword.value = ''; resetPasswordConfirm.value = ''
  selectedGroups.value = []; modalError.value = ''; editorError.value = ''; editorTab.value = 'basis'; editorMode.value = 'add'
  activeState.value = 0; keyword.value = ''; records.value = makeSeedRecords(); selectedUserNo.value = 'DEV.OPR-01'
  resetOnFirstLogin.value = false; pageMessage.value = '資料來自本機合成範例；所有變更只保留在目前頁面記憶體。'
}
watch(usesDevelopmentPreview, (enabled) => { if (!enabled) resetPreview() }, { flush: 'sync' })

function stateLabel(value: IssueState) {
  return stateOptions.find((option) => option.value === value)?.label ?? String(value)
}

function selectUser(record: UserRecord) {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  selectedUserNo.value = record.userNo
}

function closeEditor() {
  draft.password = ''
  draft.confirmPassword = ''
  editorOpen.value = false
  modalTarget.value = null
}

function beginEditor(mode: EditorMode) {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  if ((mode === 'edit' || mode === 'copy') && !selectedUser.value) return
  editorMode.value = mode
  editorError.value = ''
  editorTab.value = 'basis'
  const source = mode === 'add' ? null : selectedUser.value
  modalTarget.value = source ? targetFor(source) : null
  Object.assign(draft, emptyDraft(), {
    issueState: source?.issueState,
    ...(source ? {
    userNo: source.userNo,
    userName: source.userName,
    userLevel: source.userLevel,
    userType: source.userType,
    departmentNo: source.departmentNo,
    departmentName: source.departmentName,
    shiftNo: source.shiftNo,
    customerNo: source.customerNo,
    mobileNo: source.mobileNo,
    emailAddress: source.emailAddress,
    lineId: source.lineId,
    weChatId: source.weChatId,
    watchId: source.watchId,
    description: source.description,
    resetPassword: source.resetPassword,
    groups: [...source.groups],
    } : {}),
  })
  editorOpen.value = true
}

function validateDraft() {
  const userNo = draft.userNo.trim()
  if (!userNo) return '請輸入 UserNo。'
  if (userNo.toLocaleUpperCase() === 'NA') return 'UserNo 不可為 NA。'
  if (!draft.userName.trim()) return '請輸入 UserName。'
  if (records.value.some((record) => record.userNo.toLocaleLowerCase() === userNo.toLocaleLowerCase()
    && !(editorMode.value === 'edit' && record.userNo === selectedUserNo.value))) return 'UserNo 已存在。'
  if (draft.emailAddress.trim() && draft.emailAddress.trim().indexOf('@') <= 0) return 'Email 必須包含 @，且 @ 不可位於開頭。'
  if (draft.mobileNo.trim() && !/^\+?\d+$/.test(draft.mobileNo.trim())) return 'MobileNo 僅接受數字，可在最前方加 +。'
  if (draft.userType === 0 && !draft.departmentNo.trim()) return 'Employee 類型必須指定 DepartmentNo。'
  if (draft.userType === 1 && !draft.customerNo.trim()) return 'Customer 類型必須指定 CustomerNo。'
  if (editorMode.value !== 'edit' && !draft.password) return '新增或複製時請輸入 DEV 模擬密碼。'
  if (draft.password && draft.password.length > 25) return '密碼不可超過 25 個字元。'
  if ((draft.password || draft.confirmPassword) && draft.password !== draft.confirmPassword) return '密碼與確認密碼不一致。'
  return ''
}

function saveEditor() {
  if (!usesDevelopmentPreview.value || !editorOpen.value) return
  if (editorMode.value !== 'add' && !currentTarget()) { editorError.value = '操作目標已變更，請關閉視窗後重新選取。'; return }
  editorError.value = validateDraft()
  if (editorError.value) return
  const userNo = draft.userNo.trim()
  const common = {
    userNo,
    userName: draft.userName.trim(),
    userLevel: Number(draft.userLevel) as UserLevel,
    userType: Number(draft.userType) as UserType,
    departmentNo: draft.userType === 0 ? draft.departmentNo.trim() : '',
    departmentName: draft.userType === 0
      ? (departmentOptions.find((item) => item.no === draft.departmentNo)?.name ?? 'DEV 測試部門')
      : '',
    shiftNo: draft.userType === 0 ? draft.shiftNo.trim() : '',
    customerNo: draft.userType === 1 ? draft.customerNo.trim() : '',
    mobileNo: draft.mobileNo.trim(),
    emailAddress: draft.emailAddress.trim(),
    lineId: draft.lineId.trim(),
    weChatId: draft.weChatId.trim(),
    watchId: draft.watchId.trim(),
    description: draft.description,
    resetPassword: draft.resetPassword,
    groups: [...draft.groups],
  }
  const existing = editorMode.value === 'edit' ? currentTarget() : null
  if (editorMode.value === 'edit' && (!existing || existing.userNo !== userNo)) { editorError.value = '操作目標已變更，請重新選取。'; return }
  if (editorMode.value === 'edit' && existing) {
    if (existing.issueState === 0) Object.assign(existing, common)
    else Object.assign(existing, {
      mobileNo: common.mobileNo,
      emailAddress: common.emailAddress,
      lineId: common.lineId,
      weChatId: common.weChatId,
      watchId: common.watchId,
      description: common.description,
    })
    pageMessage.value = `已套用 ${existing.userNo} 的 DEV 修改。密碼未儲存。`
    selectedUserNo.value = existing.userNo
  } else {
    const created: UserRecord = {
      ...common,
      issueState: 0,
      creator: 'DEV.ADMIN',
      createDate: new Date().toLocaleString('zh-TW', { hour12: false }),
    }
    records.value.unshift(created)
    selectedUserNo.value = created.userNo
    activeState.value = 0
    pageMessage.value = `已新增 ${created.userNo} 的 DEV 合成資料；密碼未儲存。`
  }
  draft.password = ''
  draft.confirmPassword = ''
  editorOpen.value = false
  modalTarget.value = null
}

function openDelete() {
  if (!usesDevelopmentPreview.value || modalOpen.value || !selectedUser.value) return
  modalTarget.value = targetFor(selectedUser.value); deleteOpen.value = true
}
function openApproval() {
  if (!usesDevelopmentPreview.value || modalOpen.value || !selectedUser.value || selectedUser.value.issueState !== 0) return
  modalTarget.value = targetFor(selectedUser.value); approvalOpen.value = true
}
function deleteSelected(record: UserRecord) {
  if (!record) return
  if (record.issueState === 1) {
    pageMessage.value = 'Pending 狀態不可由此畫面刪除。'
    return
  }
  if (record.issueState === 2) {
    record.issueState = -1
    activeState.value = -1
    pageMessage.value = `${record.userNo} 已模擬移至 Unused。`
    return
  }
  records.value = records.value.filter((item) => item.userNo !== record.userNo)
  selectedUserNo.value = ''
  pageMessage.value = `${record.userNo} 已從本機 DEV 假資料移除。`
}

function confirmDelete() {
  const record = currentTarget()
  if (!record || !deleteOpen.value) { deleteOpen.value = false; modalTarget.value = null; pageMessage.value = '操作目標已變更，請重新選取。'; return }
  deleteOpen.value = false
  modalTarget.value = null
  deleteSelected(record)
}

function approveSelected(path: 'direct' | 'workflow') {
  const record = currentTarget()
  if (!record || !approvalOpen.value || record.issueState !== 0) { approvalOpen.value = false; modalTarget.value = null; pageMessage.value = '操作目標已變更，請重新選取。'; return }
  record.issueState = path === 'direct' ? 2 : 1
  activeState.value = record.issueState
  pageMessage.value = path === 'direct'
    ? `${record.userNo} 已模擬直接核准為 Active。`
    : `${record.userNo} 已模擬送入 Pending 核准流程。`
  approvalOpen.value = false
  modalTarget.value = null
}

function openReset() {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  if (!selectedUser.value || ![1, 2].includes(selectedUser.value.issueState)) return
  modalError.value = ''
  resetPassword.value = ''
  resetPasswordConfirm.value = ''
  resetOnFirstLogin.value = selectedUser.value.resetPassword
  modalTarget.value = targetFor(selectedUser.value)
  resetOpen.value = true
}

function closeReset() {
  resetPassword.value = ''
  resetPasswordConfirm.value = ''
  resetOpen.value = false
  modalTarget.value = null
}

function saveReset() {
  if (!resetPassword.value) modalError.value = '請輸入 DEV 模擬密碼。'
  else if (resetPassword.value.length > 25) modalError.value = '密碼不可超過 25 個字元。'
  else if (resetPassword.value !== resetPasswordConfirm.value) modalError.value = '密碼與確認密碼不一致。'
  else modalError.value = ''
  if (modalError.value) return
  const record = currentTarget()
  if (!record || !resetOpen.value) { modalError.value = '操作目標已變更，請重新選取。'; return }
  record.resetPassword = resetOnFirstLogin.value
  pageMessage.value = `已模擬重設 ${record.userNo} 密碼；輸入值不保存。`
  closeReset()
}

function openGroups() {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  if (simulatedActor.userLevel !== 0 || !selectedUser.value || selectedUser.value.userLevel === 3) return
  selectedGroups.value = [...selectedUser.value.groups]
  modalTarget.value = targetFor(selectedUser.value)
  modalError.value = ''
  groupOpen.value = true
}

function saveGroups() {
  const record = currentTarget()
  if (!record || !groupOpen.value || simulatedActor.userLevel !== 0 || record.userLevel === 3) { modalError.value = '操作目標已變更，請重新選取。'; return }
  record.groups = [...selectedGroups.value]
  pageMessage.value = `已套用 ${record.userNo} 的 DEV 群組設定。`
  groupOpen.value = false
  modalTarget.value = null
}
</script>

<template>
  <main class="user-security-page">
    <template v-if="usesDevelopmentPreview">
    <div :inert="modalOpen">
    <header class="page-header">
      <div>
        <p class="eyebrow">USR / UR101 · USER BASIS</p>
        <h1>使用者基本資料</h1>
        <p class="subtitle">帳號、使用者類型、權限層級、聯絡方式與簽核狀態管理</p>
      </div>
      <div class="header-actions">
        <span class="dev-chip actor-chip">{{ simulatedActor.userNo }} · {{ levelNames[simulatedActor.userLevel] }}（模擬）</span>
        <span class="dev-chip">DEV 合成資料</span>
        <button class="button quiet" type="button" @click="emit('close')">關閉</button>
      </div>
    </header>

    <aside class="dev-notice">
      本頁只在瀏覽器記憶體操作明確標示的 DEV 帳號，不連資料庫或 API。密碼輸入僅供當次欄位驗證，完成後不保存。
    </aside>

    <section class="state-cards" aria-label="IssueState 篩選">
      <button v-for="state in stateOptions" :key="state.value" type="button"
        class="state-card" :class="{ active: activeState === state.value }" @click="activeState = state.value">
        <span>{{ state.label }}</span><strong>{{ counts[state.value] }}</strong>
      </button>
    </section>

    <section class="panel list-panel">
      <div class="toolbar">
        <label class="search-field">
          <span>快速查詢</span>
          <input v-model="keyword" type="search" placeholder="UserNo、姓名、部門、客戶、Email" />
        </label>
        <div class="toolbar-actions">
          <button class="button primary" type="button" @click="beginEditor('add')">新增</button>
          <button class="button" type="button" :disabled="!selectedUser" @click="beginEditor('edit')">修改</button>
          <button class="button" type="button" :disabled="!selectedUser" @click="beginEditor('copy')">複製</button>
          <button class="button danger" type="button" :disabled="!selectedUser" @click="openDelete">刪除／停用</button>
          <button class="button" type="button" :disabled="selectedUser?.issueState !== 0" @click="openApproval">核准</button>
          <button class="button" type="button" :disabled="!selectedUser || simulatedActor.userLevel !== 0 || selectedUser.userLevel === 3" @click="openGroups">設定群組</button>
          <button class="button" type="button" :disabled="!selectedUser || ![1, 2].includes(selectedUser.issueState)" @click="openReset">重設密碼</button>
        </div>
      </div>

      <div class="table-scroll">
        <table>
          <thead>
            <tr>
              <th>UserNo</th><th>UserName</th><th>UserLevel</th><th>UserType</th>
              <th>Department</th><th>Shift</th><th>CustomerNo</th><th>MobileNo</th>
              <th>EmailAddress</th><th>IssueState</th><th>首次登入改密碼</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="record in visibleRecords" :key="record.userNo"
              :class="{ selected: selectedUserNo === record.userNo }" @click="selectUser(record)">
              <td class="mono">{{ record.userNo }}</td><td>{{ record.userName }}</td>
              <td>{{ levelNames[record.userLevel] }}</td><td>{{ typeNames[record.userType] }}</td>
              <td>{{ record.departmentNo }}<small v-if="record.departmentName">{{ record.departmentName }}</small></td>
              <td>{{ record.shiftNo || '—' }}</td><td>{{ record.customerNo || '—' }}</td>
              <td>{{ record.mobileNo || '—' }}</td><td>{{ record.emailAddress || '—' }}</td>
              <td><span class="status-pill" :class="`state-${record.issueState}`">{{ stateLabel(record.issueState) }}</span></td>
              <td>{{ record.resetPassword ? '是' : '否' }}</td>
            </tr>
            <tr v-if="visibleRecords.length === 0"><td class="empty" colspan="11">目前條件沒有合成資料。</td></tr>
          </tbody>
        </table>
      </div>
      <footer class="table-footer">
        <span>{{ pageMessage }}</span>
        <span>目前顯示 {{ visibleRecords.length }} 筆；資料只存在本頁記憶體</span>
      </footer>
    </section>

    <section v-if="selectedUser" class="panel detail-panel">
      <div class="section-title"><div><p class="eyebrow">選取資料</p><h2>{{ selectedUser.userNo }} · {{ selectedUser.userName }}</h2></div>
        <span class="status-pill" :class="`state-${selectedUser.issueState}`">{{ stateLabel(selectedUser.issueState) }}</span>
      </div>
      <dl class="detail-grid">
        <div><dt>Department / Shift</dt><dd>{{ selectedUser.departmentNo || '—' }} / {{ selectedUser.shiftNo || '—' }}</dd></div>
        <div><dt>CustomerNo</dt><dd>{{ selectedUser.customerNo || '—' }}</dd></div>
        <div><dt>Line ID / WeChat ID / Watch ID</dt><dd>{{ [selectedUser.lineId, selectedUser.weChatId, selectedUser.watchId].filter(Boolean).join(' / ') || '—' }}</dd></div>
        <div><dt>群組</dt><dd>{{ selectedGroupNames.join('、') || '未設定' }}</dd></div>
        <div><dt>Creator / CreateDate</dt><dd>{{ selectedUser.creator }} / {{ selectedUser.createDate }}</dd></div>
        <div><dt>Description</dt><dd>{{ selectedUser.description || '—' }}</dd></div>
      </dl>
    </section>

    </div>
    <div v-if="editorOpen" class="modal-backdrop" @click.self="closeEditor">
      <section class="modal editor-modal" role="dialog" aria-modal="true" :aria-label="editorTitle">
        <header class="modal-header"><div><p class="eyebrow">UR101</p><h2>{{ editorTitle }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeEditor">×</button></header>
        <div class="tabs"><button type="button" :class="{ active: editorTab === 'basis' }" @click="editorTab = 'basis'">基本資料</button><button type="button" :disabled="editorMode === 'edit'" :class="{ active: editorTab === 'groups' }" @click="editorTab = 'groups'">群組</button></div>
        <div v-if="editorTab === 'basis'" class="form-grid">
          <label>UserNo <input v-model="draft.userNo" maxlength="10" :readonly="userNoReadOnly" /></label>
          <label>UserName <input v-model="draft.userName" maxlength="50" :readonly="lockedIdentityFields" /></label>
          <label>UserLevel <select v-model.number="draft.userLevel" :disabled="lockedIdentityFields"><option v-for="(name, value) in levelNames" :key="value" :value="Number(value)">{{ name }}</option></select></label>
          <label>UserType <select v-model.number="draft.userType" :disabled="lockedIdentityFields"><option v-for="(name, value) in typeNames" :key="value" :value="Number(value)">{{ name }}</option></select></label>
          <label v-if="draft.userType === 0">DepartmentNo <select v-model="draft.departmentNo" :disabled="lockedIdentityFields"><option value="">請選擇</option><option v-for="item in departmentOptions" :key="item.no" :value="item.no">{{ item.no }} · {{ item.name }}</option></select></label>
          <label v-if="draft.userType === 0">DepartmentName（DEV）<input :value="departmentNameFor(draft.departmentNo)" readonly /></label>
          <label v-if="draft.userType === 0">ShiftNo <select v-model="draft.shiftNo" :disabled="lockedIdentityFields"><option value="">未指定</option><option v-for="shift in shiftOptions" :key="shift" :value="shift">{{ shift }}</option></select></label>
          <label v-if="draft.userType === 1">CustomerNo <select v-model="draft.customerNo" :disabled="lockedIdentityFields"><option value="">請選擇</option><option v-for="customer in customerOptions" :key="customer" :value="customer">{{ customer }}</option></select></label>
          <label>MobileNo <input v-model="draft.mobileNo" maxlength="50" /></label>
          <label>EmailAddress <input v-model="draft.emailAddress" maxlength="100" type="email" /></label>
          <label>LineID <input v-model="draft.lineId" maxlength="50" /></label>
          <label>WeChatID <input v-model="draft.weChatId" maxlength="50" /></label>
          <label>WatchID <input v-model="draft.watchId" maxlength="50" /></label>
          <label class="check-field"><input v-model="draft.resetPassword" type="checkbox" />首次登入需變更密碼</label>
          <label class="wide">Description <textarea v-model="draft.description" maxlength="255" rows="3" /></label>
          <template v-if="editorMode !== 'edit' || !lockedIdentityFields">
            <label>DEV 模擬密碼 <input v-model="draft.password" type="password" maxlength="25" autocomplete="new-password" /></label>
            <label>確認密碼 <input v-model="draft.confirmPassword" type="password" maxlength="25" autocomplete="new-password" /></label>
          </template>
          <p class="form-note wide">密碼輸入只在送出前於本機記憶體檢查，不寫入 fixture、日誌、瀏覽器儲存或 API。舊程式其他動態密碼規則依系統參數，本頁不模擬其政策。</p>
        </div>
        <div v-else class="group-choice-list">
          <p class="form-note">以下群組是 DEV 範例。正式群組主檔與權限由 UR102／UR104 模組處理。</p>
          <label v-for="group in groupOptions" :key="group" class="group-option"><input v-model="draft.groups" type="checkbox" :value="group" />{{ group }}</label>
        </div>
        <p v-if="editorError" class="validation">{{ editorError }}</p>
        <footer class="modal-actions"><button class="button" type="button" @click="closeEditor">取消</button><button class="button primary" type="button" @click="saveEditor">套用 DEV 變更</button></footer>
      </section>
    </div>

    <div v-if="deleteOpen" class="modal-backdrop" @click.self="deleteOpen = false">
      <section class="modal compact-modal" role="dialog" aria-modal="true" aria-label="確認刪除使用者">
        <header class="modal-header"><div><p class="eyebrow">UR101</p><h2>確認刪除／停用</h2></div><button class="icon-button" type="button" @click="deleteOpen = false">×</button></header>
        <p v-if="modalTarget?.issueState === 2">{{ modalTarget.userNo }} 為 Active，將模擬移至 Unused。</p>
        <p v-else-if="modalTarget?.issueState === 1">{{ modalTarget.userNo }} 為 Pending，依舊 Service 規則不可刪除。</p>
        <p v-else>{{ modalTarget?.userNo }} 將從本機合成資料移除。</p>
        <div class="modal-actions"><button class="button" type="button" @click="deleteOpen = false">取消</button><button class="button danger" type="button" :disabled="modalTarget?.issueState === 1" @click="confirmDelete">確認</button></div>
      </section>
    </div>

    <div v-if="approvalOpen" class="modal-backdrop" @click.self="approvalOpen = false">
      <section class="modal compact-modal" role="dialog" aria-modal="true" aria-label="核准路徑模擬">
        <header class="modal-header"><div><p class="eyebrow">IssueManagement · USER BASIS</p><h2>核准路徑模擬</h2></div><button class="icon-button" type="button" @click="approvalOpen = false">×</button></header>
        <p>操作帳號：{{ modalTarget?.userNo }}</p>
        <p>舊 Service 會依 USER BASIS Issue 設定決定直接核准為 Active 或送入 Pending。本機不讀簽核設定，請選擇要演示的 DEV 路徑。</p>
        <div class="modal-actions spread"><button class="button" type="button" @click="approveSelected('workflow')">模擬送簽 → Pending</button><button class="button primary" type="button" @click="approveSelected('direct')">模擬直接核准 → Active</button></div>
      </section>
    </div>

    <div v-if="groupOpen" class="modal-backdrop" @click.self="groupOpen = false">
      <section class="modal compact-modal" role="dialog" aria-modal="true" aria-label="設定群組">
        <header class="modal-header"><div><p class="eyebrow">{{ modalTarget?.userNo }}</p><h2>設定群組</h2></div><button class="icon-button" type="button" @click="groupOpen = false">×</button></header>
        <p>WinForms 將此動作交由 UR_UserGroupDef；此處只模擬群組成員勾選。</p>
        <label v-for="group in groupOptions" :key="group" class="group-option"><input v-model="selectedGroups" type="checkbox" :value="group" />{{ group }}</label>
        <p v-if="modalError" class="validation">{{ modalError }}</p>
        <div class="modal-actions"><button class="button" type="button" @click="groupOpen = false">取消</button><button class="button primary" type="button" @click="saveGroups">套用 DEV 群組</button></div>
      </section>
    </div>

    <div v-if="resetOpen" class="modal-backdrop" @click.self="closeReset">
      <section class="modal compact-modal" role="dialog" aria-modal="true" aria-label="重設密碼">
        <header class="modal-header"><div><p class="eyebrow">{{ modalTarget?.userNo }}</p><h2>重設密碼</h2></div><button class="icon-button" type="button" @click="closeReset">×</button></header>
        <label class="stacked-field">DEV 模擬新密碼<input v-model="resetPassword" type="password" maxlength="25" autocomplete="new-password" /></label>
        <label class="stacked-field">確認密碼<input v-model="resetPasswordConfirm" type="password" maxlength="25" autocomplete="new-password" /></label>
        <label class="check-field"><input v-model="resetOnFirstLogin" type="checkbox" />首次登入需變更密碼</label>
        <p class="form-note">輸入值不會保存。正式動態密碼政策由系統參數決定，本頁不讀取該設定。</p>
        <p v-if="modalError" class="validation">{{ modalError }}</p>
        <div class="modal-actions"><button class="button" type="button" @click="closeReset">取消</button><button class="button primary" type="button" @click="saveReset">模擬重設</button></div>
      </section>
    </div>
    </template>
    <section v-else class="dev-notice">使用者基本資料目前僅提供開發預覽，正式功能尚未開放。<button class="button quiet" type="button" @click="emit('close')">關閉</button></section>
  </main>
</template>

<style scoped>
.user-security-page{height:100%;min-height:0;overflow:auto;padding:24px;background:#f4f7fa;color:#26394d;font:13px/1.5 "Segoe UI",Arial,sans-serif}.page-header,.section-title,.modal-header,.table-footer,.toolbar,.header-actions,.toolbar-actions,.modal-actions,.state-cards{display:flex;align-items:center}.page-header,.section-title,.modal-header{justify-content:space-between;gap:18px}.page-header{margin:0 auto 17px;max-width:1600px}.page-header h1,.section-title h2,.modal-header h2{margin:0;color:#23384e}.page-header h1{font-size:25px}.subtitle{margin:5px 0 0;color:#728398}.eyebrow{margin:0 0 4px;color:#7890a5;font-size:10px;font-weight:800;letter-spacing:.1em}.header-actions{gap:12px}.dev-chip{padding:6px 10px;border:1px solid #cfe3d7;border-radius:20px;background:#effaf3;color:#287045;font-size:11px;font-weight:800}.dev-notice{max-width:1600px;margin:0 auto 14px;padding:11px 14px;border:1px solid #f1dda7;border-radius:8px;background:#fff9e8;color:#806426;font-size:12px}.state-cards{max-width:1600px;margin:0 auto 14px;gap:10px}.state-card{display:flex;flex:1;justify-content:space-between;align-items:center;padding:12px 15px;border:1px solid #dfe6ec;border-radius:8px;background:#fff;color:#607488;cursor:pointer}.state-card strong{font-size:18px;color:#30475e}.state-card.active{border-color:#73a6c8;background:#f0f8fe;box-shadow:0 0 0 2px #d9ebf8}.panel{max-width:1600px;margin:0 auto 14px;border:1px solid #e0e7ed;border-radius:10px;background:white;box-shadow:0 4px 16px #2b45610b}.list-panel{padding:16px}.toolbar{justify-content:space-between;align-items:flex-end;gap:15px;margin-bottom:14px}.search-field,.form-grid label,.stacked-field{display:flex;flex-direction:column;gap:5px;color:#536a7f;font-size:11px;font-weight:700}.search-field{min-width:240px}.search-field input,.form-grid input,.form-grid select,.form-grid textarea,.stacked-field input{box-sizing:border-box;width:100%;min-height:34px;padding:7px 9px;border:1px solid #d8e1e8;border-radius:6px;background:#fff;color:#30475d;font:inherit}.form-grid input[readonly],.form-grid input:disabled,.form-grid select:disabled{background:#f1f4f6;color:#778899}.toolbar-actions{flex-wrap:wrap;justify-content:flex-end;gap:7px}.button{min-height:32px;padding:6px 11px;border:1px solid #cbd7e0;border-radius:6px;background:#fff;color:#41596e;font:700 11px "Segoe UI",Arial,sans-serif;cursor:pointer}.button:hover:not(:disabled){border-color:#8eacc2;background:#f6f9fb}.button:disabled{opacity:.42;cursor:not-allowed}.button.primary{border-color:#377da9;background:#377da9;color:#fff}.button.primary:hover:not(:disabled){background:#286b95}.button.danger{border-color:#ead0d1;color:#a04449}.button.quiet{background:transparent}.table-scroll{overflow:auto;border:1px solid #e1e7ec;border-radius:7px}table{width:100%;min-width:1180px;border-collapse:collapse;font-size:11px}th{position:sticky;top:0;padding:10px 9px;background:#eef3f7;color:#536a7f;text-align:left;white-space:nowrap}td{max-width:210px;padding:9px;border-top:1px solid #edf1f4;color:#354b61;overflow-wrap:anywhere}tbody tr{cursor:pointer}tbody tr:hover{background:#f7fafc}tbody tr.selected{background:#edf7fe}td small{display:block;color:#8795a4}.mono{font-family:Consolas,monospace}.status-pill{display:inline-block;padding:3px 7px;border-radius:12px;background:#f1f3f5;color:#5f6d7a;font-size:10px;font-weight:800}.state-0{background:#fff4d9;color:#87610c}.state-1{background:#eee9fb;color:#6550a1}.state-2{background:#e4f4e9;color:#2c7042}.state--1{background:#edf0f2;color:#75818a}.table-footer{justify-content:space-between;gap:15px;margin-top:11px;color:#667d91;font-size:10px}.table-footer span:last-child{color:#8b99a6}.empty{text-align:center;color:#8794a2;padding:28px}.detail-panel{padding:17px}.detail-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:12px 18px;margin:15px 0 0}.detail-grid div{min-width:0}.detail-grid dt{color:#7c8e9e;font-size:10px}.detail-grid dd{margin:3px 0 0;color:#344c61;overflow-wrap:anywhere}.modal-backdrop{position:fixed;z-index:1000;inset:0;display:grid;place-items:center;overflow:auto;padding:24px;background:#1d2b3c80}.modal{box-sizing:border-box;width:min(760px,100%);max-height:calc(100vh - 48px);overflow:auto;padding:20px;border:1px solid #dce5ec;border-radius:12px;background:#fff;box-shadow:0 22px 70px #182a3b45}.compact-modal{width:min(500px,100%)}.modal-header{margin-bottom:14px}.modal-header h2{font-size:19px}.icon-button{width:30px;height:30px;border:0;border-radius:6px;background:#f0f3f6;color:#607486;font-size:21px;cursor:pointer}.tabs{display:flex;gap:4px;margin-bottom:14px;border-bottom:1px solid #e0e7ed}.tabs button{padding:8px 11px;border:0;border-bottom:2px solid transparent;background:transparent;color:#708397;font:700 11px "Segoe UI",Arial,sans-serif;cursor:pointer}.tabs button.active{border-bottom-color:#377da9;color:#2e6f98}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}.form-grid .wide{grid-column:1/-1}.form-grid textarea{resize:vertical}.check-field{display:flex;align-items:center;gap:8px;color:#536a7f;font-size:11px}.check-field input,.group-option input{width:15px;height:15px;accent-color:#377da9}.form-note{margin:0;color:#75879a;font-size:10px;line-height:1.6}.group-choice-list{display:grid;gap:10px}.group-option{display:flex;align-items:center;gap:9px;padding:8px 0;color:#435c71;font-size:12px}.validation{margin:12px 0 0;color:#a23d46;font-size:11px}.modal-actions{justify-content:flex-end;gap:8px;margin-top:17px}.modal-actions.spread{justify-content:space-between}.stacked-field{margin:12px 0}.compact-modal>p{color:#61768a;font-size:12px;line-height:1.65}
@media(max-width:1050px){.toolbar{align-items:stretch;flex-direction:column}.toolbar-actions{justify-content:flex-start}.state-cards{display:grid;grid-template-columns:repeat(2,minmax(0,1fr))}.detail-grid{grid-template-columns:repeat(2,minmax(0,1fr))}}
@media(max-width:620px){.user-security-page{padding:14px}.page-header,.table-footer{align-items:flex-start;flex-direction:column}.header-actions{width:100%;justify-content:space-between}.form-grid,.detail-grid{grid-template-columns:1fr}.form-grid .wide{grid-column:auto}.modal{padding:15px}.modal-actions.spread{align-items:stretch;flex-direction:column}.search-field{min-width:0}}
</style>
