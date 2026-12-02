<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type Mode = 'add' | 'edit' | 'copy'
type Group = {
  issueGroupNo: string
  issueGroupName: string
  description: string
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
  members: string[]
  proxyMembers: string[]
  usedByWorkflow: boolean
}
type GroupForm = Pick<Group, 'issueGroupNo' | 'issueGroupName' | 'description'>

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const isDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const userNo = computed(() => props.currentUserNo.trim() || 'DEV01')
const fixtureDate = '2026-12-03'
function initialGroups(): Group[] { return [
  { issueGroupNo: 'ISSUE_ADMIN', issueGroupName: '簽核系統管理群組', description: 'DEV 合成資料：已被簽核 Job 使用', creator: 'DEV02', createDate: `${fixtureDate} 08:15:00`, reviser: 'DEV01', reviseDate: `${fixtureDate} 09:05:00`, dataStamp: 4, members: ['DEV_USER_01', 'DEV_USER_02'], proxyMembers: ['DEV_PROXY_01'], usedByWorkflow: true },
  { issueGroupNo: 'QUALITY_REVIEW', issueGroupName: '品質審查群組', description: 'DEV 合成資料：品質簽核人員', creator: 'DEV03', createDate: `${fixtureDate} 08:40:00`, reviser: '', reviseDate: '', dataStamp: 1, members: ['DEV_QA_01', 'DEV_QA_02'], proxyMembers: [], usedByWorkflow: false },
  { issueGroupNo: 'PRODUCTION_LEAD', issueGroupName: '生產主管群組', description: 'DEV 合成資料：生產批次核准', creator: 'DEV04', createDate: `${fixtureDate} 09:10:00`, reviser: '', reviseDate: '', dataStamp: 0, members: ['DEV_PROD_01'], proxyMembers: [], usedByWorkflow: false },
] }
const groups = ref<Group[]>(initialGroups())
const activeUsers = ['DEV_USER_01', 'DEV_USER_02', 'DEV_QA_01', 'DEV_QA_02', 'DEV_PROD_01', 'DEV_PROD_02', 'DEV_ENG_01', 'DEV_PROXY_01'].sort()
const groupSearchDraft = ref('')
const groupSearchApplied = ref('')
const queryDirty = computed(() => groupSearchDraft.value.trim() !== groupSearchApplied.value)
const filteredGroups = computed(() => groups.value.filter((item) => !groupSearchApplied.value || item.issueGroupNo.toUpperCase().includes(groupSearchApplied.value.toUpperCase())).sort((a, b) => a.issueGroupNo.localeCompare(b.issueGroupNo)))
const activeGroupNo = ref('ISSUE_ADMIN')
const selectedGroupNos = ref<string[]>(['ISSUE_ADMIN'])
const activeGroup = computed(() => !queryDirty.value && selectedGroupNos.value.length === 1 && selectedGroupNos.value[0] === activeGroupNo.value ? filteredGroups.value.find((item) => item.issueGroupNo === activeGroupNo.value) ?? null : null)
const allVisibleSelected = computed(() => filteredGroups.value.length > 0 && filteredGroups.value.every((item) => selectedGroupNos.value.includes(item.issueGroupNo)))
const currentMembers = ref<string[]>([])
const availableSelection = ref<string[]>([])
const assignedSelection = ref<string[]>([])
const availableSearch = ref('')
const assignedSearch = ref('')
const memberSnapshot = ref<Group | null>(null)
const availableUsers = computed(() => activeUsers.filter((item) => !currentMembers.value.includes(item)))
const memberDirty = computed(() => Boolean(memberSnapshot.value) && JSON.stringify([...currentMembers.value].sort()) !== JSON.stringify([...(memberSnapshot.value?.members ?? [])].sort()))
const notice = ref('DEV 合成資料；不連資料庫或 Issue Service。簽核群組和成員異動只保存在本頁記憶體。')
const audit = ref<string[]>(['載入 3 個 DEV 合成簽核群組，啟用使用者選項僅含 IssueState=2。'])

function recordAction(message: string): void { notice.value = message; audit.value = [message, ...audit.value].slice(0, 8) }
function loadGroupMembers(group: Group | null): void {
  currentMembers.value = group ? [...group.members] : []
  memberSnapshot.value = group ? { ...group, members: [...group.members], proxyMembers: [...group.proxyMembers] } : null
  availableSelection.value = []
  assignedSelection.value = []
  availableSearch.value = ''
  assignedSearch.value = ''
}
function selectGroup(group: Group): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || memberDirty.value || !filteredGroups.value.includes(group)) return
  selectedGroupNos.value = [group.issueGroupNo]
  activeGroupNo.value = group.issueGroupNo
  loadGroupMembers(group)
}
function runQuery(): void {
  if (!isDevelopmentPreview.value || modalOpen.value || memberDirty.value) return
  groupSearchApplied.value = groupSearchDraft.value.trim()
  selectedGroupNos.value = []
  const first = filteredGroups.value[0]
  activeGroupNo.value = first?.issueGroupNo ?? ''; selectedGroupNos.value = first ? [first.issueGroupNo] : []
  loadGroupMembers(first ?? null)
  recordAction(`依 IssueGroupNo 查詢，DEV 顯示 ${filteredGroups.value.length} 個群組。`)
}
function resetQuery(): void { if (!isDevelopmentPreview.value || modalOpen.value || memberDirty.value) return; groupSearchDraft.value = ''; groupSearchApplied.value = ''; const first = filteredGroups.value[0]; activeGroupNo.value = first?.issueGroupNo ?? ''; selectedGroupNos.value = first ? [first.issueGroupNo] : []; loadGroupMembers(first ?? null); recordAction('已清除 IssueGroupNo 查詢條件。') }
function toggleGroup(group: Group, event: Event): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || memberDirty.value || !filteredGroups.value.includes(group)) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedGroupNos.value = target.checked ? [...new Set([...selectedGroupNos.value, group.issueGroupNo])] : selectedGroupNos.value.filter((value) => value !== group.issueGroupNo)
  activeGroupNo.value = selectedGroupNos.value.length === 1 ? selectedGroupNos.value[0] : ''
  loadGroupMembers(activeGroup.value)
}
function toggleAllGroups(event: Event): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || memberDirty.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  const visible = filteredGroups.value.map((item) => item.issueGroupNo)
  selectedGroupNos.value = target.checked ? [...new Set([...selectedGroupNos.value.filter((item) => !visible.includes(item)), ...visible])] : selectedGroupNos.value.filter((item) => !visible.includes(item))
  activeGroupNo.value = selectedGroupNos.value.length === 1 ? selectedGroupNos.value[0] : ''
  loadGroupMembers(activeGroup.value)
}

const formOpen = ref(false)
const formMode = ref<Mode>('add')
const formSnapshot = ref<Group | null>(null)
const formError = ref('')
const form = reactive<GroupForm>({ issueGroupNo: '', issueGroupName: '', description: '' })
const formTitle = computed(() => ({ add: '新增簽核群組', edit: '編輯簽核群組', copy: '複製簽核群組' })[formMode.value])
function openForm(mode: Mode, source: Group | null = null): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || memberDirty.value || (mode !== 'add' && (!source || source !== activeGroup.value))) return
  formMode.value = mode
  formSnapshot.value = source ? { ...source, members: [...source.members], proxyMembers: [...source.proxyMembers] } : null
  formError.value = ''
  Object.assign(form, { issueGroupNo: source?.issueGroupNo ?? '', issueGroupName: source?.issueGroupName ?? '', description: source?.description ?? '' })
  formOpen.value = true
}
function normalizeGroupNo(): void { if (formMode.value !== 'edit') form.issueGroupNo = form.issueGroupNo.toUpperCase() }
function saveGroup(): void {
  if (!isDevelopmentPreview.value || !formOpen.value || deleteOpen.value || queryDirty.value) return
  if (formMode.value !== 'add') {
    const snap = formSnapshot.value
    const original = snap && groups.value.find(item => item.issueGroupNo === snap.issueGroupNo)
    if (!snap || !original || original !== activeGroup.value || JSON.stringify(original) !== JSON.stringify(snap)) { formError.value = '來源或選取已變更，請重新開啟。'; return }
    if (formMode.value === 'edit' && form.issueGroupNo !== snap.issueGroupNo) { formError.value = '不可變更原群組編號。'; return }
  }
  normalizeGroupNo()
  if (form.issueGroupNo === '') { formError.value = '請輸入 IssueGroupNo。'; return }
  const excluded = formMode.value === 'edit' ? formSnapshot.value?.issueGroupNo : ''
  if (groups.value.some((item) => item.issueGroupNo === form.issueGroupNo && item.issueGroupNo !== excluded)) { formError.value = 'IssueGroupNo 已存在。'; return }
  const now = `${fixtureDate} ${new Date().toLocaleTimeString('zh-TW', { hour12: false })}`
  if (formMode.value === 'edit' && formSnapshot.value) {
    const current = groups.value.find((item) => item.issueGroupNo === formSnapshot.value?.issueGroupNo)
    if (!current || current.dataStamp !== formSnapshot.value.dataStamp) { formError.value = '資料已被其他操作更新（DataStamp 不符），請重新載入。'; return }
    // The Service omits empty fields, so editing cannot clear Name and Description to empty.
    const hasWriteField = form.issueGroupName !== '' || form.description !== ''
    if (hasWriteField) {
      if (form.issueGroupName !== '') current.issueGroupName = form.issueGroupName
      if (form.description !== '') current.description = form.description
      current.reviser = userNo.value
      current.reviseDate = now
      current.dataStamp += 1
    }
    activeGroupNo.value = current.issueGroupNo
    loadGroupMembers(current)
    recordAction(hasWriteField ? `已更新 ${current.issueGroupNo}；DEV DataStamp 增加為 ${current.dataStamp}。` : `已送出 ${current.issueGroupNo}；兩個欄位皆空時來源 Service 不呼叫 Update。`)
  } else {
    const source = formMode.value === 'copy' ? formSnapshot.value : null
    const copyMembers = source ? [...new Set([...source.members, ...source.proxyMembers])] : []
    const created: Group = { issueGroupNo: form.issueGroupNo, issueGroupName: form.issueGroupName, description: form.description, creator: userNo.value, createDate: now, reviser: '', reviseDate: '', dataStamp: 0, members: copyMembers, proxyMembers: [], usedByWorkflow: false }
    groups.value.push(created)
    groupSearchDraft.value = ''
    groupSearchApplied.value = ''
    selectedGroupNos.value = [created.issueGroupNo]
    activeGroupNo.value = created.issueGroupNo
    loadGroupMembers(created)
    recordAction(source ? `已複製 ${source.issueGroupNo} 到 ${created.issueGroupNo}；來源所有 GroupType=1 成員在 DEV 合併為人工成員。` : `已新增 ${created.issueGroupNo}；DEV 成員清單為空。`)
  }
  formOpen.value = false
}
function closeForm(): void { formOpen.value = false; formError.value = '' }

const deleteOpen = ref(false)
const deleteSnapshot = ref<Group[]>([])
function askDelete(): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || memberDirty.value) return
  const ids = selectedGroupNos.value.filter(id => filteredGroups.value.some(group => group.issueGroupNo === id))
  if (!ids.length) return
  deleteSnapshot.value = ids.map((id) => groups.value.find((item) => item.issueGroupNo === id)).filter((item): item is Group => Boolean(item)).map((item) => ({ ...item, members: [...item.members], proxyMembers: [...item.proxyMembers] }))
  deleteOpen.value = true
}
function confirmDelete(): void {
  if (!isDevelopmentPreview.value || !deleteOpen.value || formOpen.value || queryDirty.value) return
  if (deleteSnapshot.value.length !== selectedGroupNos.value.length || deleteSnapshot.value.some((snap, i) => { const current = filteredGroups.value.find(item => item.issueGroupNo === snap.issueGroupNo); return selectedGroupNos.value[i] !== snap.issueGroupNo || !current || JSON.stringify(current) !== JSON.stringify(snap) })) { deleteOpen.value = false; recordAction('刪除目標已變更，請重新選取。'); return }
  let deleted = 0
  let blocked = ''
  for (const snapshot of deleteSnapshot.value) {
    const current = groups.value.find((item) => item.issueGroupNo === snapshot.issueGroupNo)
    if (!current) continue
    if (current.usedByWorkflow) { blocked = `${current.issueGroupNo} 已被簽核工作明細或進行中簽核指定，來源禁止刪除`; break }
    groups.value = groups.value.filter((item) => item.issueGroupNo !== current.issueGroupNo)
    deleted += 1
  }
  selectedGroupNos.value = []
  activeGroupNo.value = ''
  loadGroupMembers(null)
  recordAction(`依序刪除 ${deleted} 個群組${blocked ? `；${blocked}` : ''}。先前成功項目不會回復。`)
  deleteOpen.value = false
}

function moveUsers(direction: 'assign' | 'unassign', users: string[]): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || !activeGroup.value) return
  if (direction === 'assign') {
    const moved = users.filter((item) => availableUsers.value.includes(item))
    currentMembers.value = [...new Set([...currentMembers.value, ...moved])]
    availableSelection.value = []
    recordAction(`已將 ${moved.length} 個帳號移至目前群組的待儲存成員清單。`)
  } else {
    const moved = users.filter(item => currentMembers.value.includes(item))
    currentMembers.value = currentMembers.value.filter((item) => !moved.includes(item))
    assignedSelection.value = []
    recordAction(`已將 ${moved.length} 個帳號從待儲存成員清單移除。`)
  }
}
function moveOne(direction: 'assign' | 'unassign', user: string): void { moveUsers(direction, [user]) }
function moveFromInput(direction: 'assign' | 'unassign'): void {
  const input = direction === 'assign' ? availableSearch : assignedSearch
  const candidate = input.value.trim().toUpperCase()
  if (!candidate) return
  const source = direction === 'assign' ? availableUsers.value : currentMembers.value
  if (source.includes(candidate)) moveUsers(direction, [candidate])
  input.value = ''
}
function saveMembers(): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || !activeGroup.value || !memberDirty.value) return
  if (!memberSnapshot.value || JSON.stringify(activeGroup.value) !== JSON.stringify(memberSnapshot.value)) { recordAction('群組資料已變更，請重新選取。'); return }
  activeGroup.value.members = [...currentMembers.value]
  // The real Service also rebuilds proxy rows through AddUserAgentToGroup.
  activeGroup.value.proxyMembers = []
  memberSnapshot.value = { ...activeGroup.value, members: [...activeGroup.value.members], proxyMembers: [...activeGroup.value.proxyMembers] }
  recordAction(`已儲存 ${activeGroup.value.issueGroupNo} 的 ${currentMembers.value.length} 位 DEV 手動成員。來源先刪除所有 GroupType=1 記錄再逐筆重建。`)
}
function discardMembers(): void { if (!isDevelopmentPreview.value || modalOpen.value || !activeGroup.value) return; loadGroupMembers(activeGroup.value); recordAction('已放棄未儲存的成員變更。') }
const modalOpen = computed(() => formOpen.value || deleteOpen.value)
watch(groupSearchDraft, () => { if (queryDirty.value && memberDirty.value) { groupSearchDraft.value = groupSearchApplied.value; return } if (queryDirty.value) { selectedGroupNos.value = []; activeGroupNo.value = ''; loadGroupMembers(null) } }, { flush: 'sync' })
watch([isDevelopmentPreview, () => props.currentUserNo], () => {
  formOpen.value = false; deleteOpen.value = false; formSnapshot.value = null; deleteSnapshot.value = []; formError.value = ''; formMode.value = 'add'
  Object.assign(form, { issueGroupNo: '', issueGroupName: '', description: '' }); memberSnapshot.value = null; currentMembers.value = []; groups.value = initialGroups(); groupSearchApplied.value = ''; groupSearchDraft.value = ''
  activeGroupNo.value = 'ISSUE_ADMIN'; selectedGroupNos.value = ['ISSUE_ADMIN']; loadGroupMembers(groups.value[0]); notice.value = 'DEV 合成資料；不連資料庫或 Issue Service。簽核群組和成員異動只保存在本頁記憶體。'; audit.value = ['載入 3 個 DEV 合成簽核群組，啟用使用者選項僅含 IssueState=2。']
}, { flush: 'sync' })
loadGroupMembers(groups.value[0])
</script>

<template>
  <main v-if="isDevelopmentPreview" class="issue-group-page">
    <div :inert="modalOpen">
    <header class="page-heading"><div><p class="eyebrow">ISU · IU101</p><h1>簽核群組資料</h1><p class="subtitle">維護簽核群組主檔及群組使用者。未簽核狀態欄依 WinForms 設定隱藏。</p></div><div class="header-actions"><span class="dev-badge">DEV 合成資料</span><button @click="emit('close')">關閉功能</button></div></header>
    <section class="notice" role="status">{{ notice }}</section>
    <section class="impact-note"><strong>DEV 邊界</strong><span>本頁只修改記憶體內的假資料；正式來源儲存群組成員會先清空 GroupType=1，再逐筆重建，另呼叫代理人群組更新。多筆更新失敗可能留下部分結果。</span></section>
    <section class="panel master-panel">
      <div class="query-row"><label>IssueGroupNo<input v-model="groupSearchDraft" :disabled="memberDirty" placeholder="輸入群組編號" @keyup.enter="runQuery" /></label><button class="primary" :disabled="memberDirty" @click="runQuery">查詢</button><button :disabled="memberDirty" @click="resetQuery">清除</button></div>
      <p v-if="queryDirty" role="status">查詢條件已變更，請重新查詢。</p>
      <p v-if="memberDirty" role="status">請先 Confirm 或放棄成員變更，再切換群組或查詢。</p>
      <div class="toolbar"><div><button :disabled="queryDirty || memberDirty" @click="openForm('add')">新增</button><button :disabled="queryDirty || memberDirty || !activeGroup" @click="openForm('edit', activeGroup)">編輯</button><button :disabled="queryDirty || memberDirty || !activeGroup" @click="openForm('copy', activeGroup)">複製</button><button class="danger-outline" :disabled="queryDirty || memberDirty || !selectedGroupNos.length" @click="askDelete">刪除選取</button></div><span>{{ filteredGroups.length }} 個群組 · 已選 {{ selectedGroupNos.length }} 個</span></div>
      <div class="table-wrap"><table><thead><tr><th><input type="checkbox" :checked="allVisibleSelected" :disabled="queryDirty || memberDirty" aria-label="全選目前群組" @change="toggleAllGroups" /></th><th>IssueGroupNo</th><th>IssueGroupName</th><th>Description</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th></tr></thead><tbody><tr v-for="item in filteredGroups" :key="item.issueGroupNo" :class="{ active: activeGroupNo === item.issueGroupNo }" @click="selectGroup(item)"><td><input type="checkbox" :checked="selectedGroupNos.includes(item.issueGroupNo)" :disabled="queryDirty || memberDirty" :aria-label="`選取 ${item.issueGroupNo}`" @click.stop @change="toggleGroup(item, $event)" /></td><td class="mono">{{ item.issueGroupNo }}</td><td>{{ item.issueGroupName || '—' }}</td><td>{{ item.description || '—' }}</td><td>{{ item.creator }}</td><td>{{ item.createDate }}</td><td>{{ item.reviser || '—' }}</td><td>{{ item.reviseDate || '—' }}</td></tr><tr v-if="filteredGroups.length === 0"><td colspan="8" class="empty">沒有符合條件的 DEV 群組。</td></tr></tbody></table></div>
    </section>
    <section class="panel members-panel"><div class="panel-heading"><div><h2>Group-User</h2><p v-if="activeGroup">目前群組：<span class="mono">{{ activeGroup.issueGroupNo }}</span> · 啟用使用者可加入；系統代理人列不出現在選取清單。</p><p v-else>先選取一個簽核群組。</p></div><div class="member-actions"><span v-if="memberDirty" class="dirty-pill">尚未儲存</span><button v-if="memberDirty" @click="discardMembers">放棄變更</button><button class="primary" :disabled="!activeGroup || !memberDirty" @click="saveMembers">Confirm</button></div></div>
      <div v-if="activeGroup" class="member-editor"><section class="member-list"><h3>Unselected User <span>{{ availableUsers.length }}</span></h3><input v-model="availableSearch" aria-label="輸入使用者編號後按 Enter 加入" placeholder="輸入 UserNo 後按 Enter" @keyup.enter="moveFromInput('assign')" /><select v-model="availableSelection" multiple aria-label="未選取使用者"><option v-for="item in availableUsers" :key="item" :value="item" @dblclick="moveOne('assign', item)">{{ item }}</option></select><button :disabled="!availableSelection.length" @click="moveUsers('assign', availableSelection)">移至 Selected →</button></section>
        <div class="move-arrows"><span>⇄</span><small>多選或雙擊移動</small></div>
        <section class="member-list"><h3>Selected User <span>{{ currentMembers.length }}</span></h3><input v-model="assignedSearch" aria-label="輸入使用者編號後按 Enter 移除" placeholder="輸入 UserNo 後按 Enter" @keyup.enter="moveFromInput('unassign')" /><select v-model="assignedSelection" multiple aria-label="已選取使用者"><option v-for="item in currentMembers" :key="item" :value="item" @dblclick="moveOne('unassign', item)">{{ item }}</option></select><button :disabled="!assignedSelection.length" @click="moveUsers('unassign', assignedSelection)">← 移回 Unselected</button></section>
      </div>
      <p v-else class="empty">目前查無群組資料。</p>
    </section>
    <section class="panel audit-panel"><div class="panel-heading"><div><h2>操作紀錄</h2><p>只記錄本頁 DEV 合成資料。</p></div></div><ul><li v-for="(entry, index) in audit" :key="`${entry}-${index}`">{{ entry }}</li></ul></section>
    </div>

    <div v-if="formOpen" class="modal-backdrop" @click.self="closeForm"><section class="modal" role="dialog" aria-modal="true" :aria-label="formTitle"><header class="modal-heading"><div><p class="eyebrow">IU101 群組主檔</p><h2>{{ formTitle }}</h2></div><button class="icon-button" aria-label="關閉" @click="closeForm">×</button></header><div class="form-grid"><label>IssueGroupNo<input v-model="form.issueGroupNo" :readonly="formMode === 'edit'" @blur="normalizeGroupNo" /></label><label>IssueGroupName<input v-model="form.issueGroupName" /></label><label class="wide">Description<textarea v-model="form.description" rows="4" /></label></div><p v-if="formError" class="form-error" role="alert">{{ formError }}</p><p class="hint">來源只驗 IssueGroupNo 不可空白，離開欄位時轉大寫；沒有在 Form 內驗證長度或名稱。編輯不允許清空 Name／Description，Copy 會保留舊編號並複製原群組成員。</p><footer class="modal-actions"><button @click="closeForm">取消</button><button class="primary" @click="saveGroup">Confirm</button></footer></section></div>
    <div v-if="deleteOpen" class="modal-backdrop" @click.self="deleteOpen = false"><section class="modal confirm-modal" role="dialog" aria-modal="true" aria-label="確認刪除群組"><p class="eyebrow">確認刪除</p><h2>刪除 {{ deleteSnapshot.length }} 個簽核群組？</h2><ul><li v-for="item in deleteSnapshot" :key="item.issueGroupNo">{{ item.issueGroupNo }} · {{ item.usedByWorkflow ? 'DEV 標記為已被簽核流程使用' : 'DEV 未被使用' }}</li></ul><p>來源會先檢查 Issue Job Detail 與進行中 Issue State Detail；已使用群組會拒絕刪除，逐筆處理遇錯停止。</p><footer class="modal-actions"><button @click="deleteOpen = false">取消</button><button class="danger" @click="confirmDelete">確認</button></footer></section></div>
  </main>
  <main v-else class="issue-group-page">此模組只提供 DEV 合成資料預覽。</main>
</template>

<style scoped>
.issue-group-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f3f6fa;color:#182230;font:14px/1.45 "Segoe UI","Microsoft JhengHei",sans-serif}.page-heading,.header-actions,.query-row,.toolbar,.toolbar>div,.panel-heading,.modal-heading,.modal-actions,.member-actions{display:flex;align-items:center;gap:10px}.page-heading{justify-content:space-between;max-width:1600px;margin:0 auto 16px}.page-heading h1{margin:2px 0;font-size:25px}.eyebrow{margin:0;color:#53708f;font-size:11px;font-weight:700;letter-spacing:.08em;text-transform:uppercase}.subtitle,.panel-heading p{margin:4px 0 0;color:#64748b}.dev-badge,.dirty-pill{border-radius:999px;background:#e8f3ff;color:#135b9c;padding:5px 10px;font-size:12px;font-weight:700}.dirty-pill{background:#fff4d8;color:#8a6214}.notice,.impact-note,.panel{max-width:1600px;margin:0 auto 14px;border:1px solid #dbe3ed;border-radius:10px;background:#fff}.notice{padding:10px 14px;background:#f0f8ff;color:#24557c}.impact-note{display:flex;gap:10px;padding:11px 14px;background:#fff9e8;color:#66501d}.panel{padding:16px}.query-row{align-items:end}.query-row label{flex:1}.issue-group-page label{display:grid;gap:5px;color:#526174;font-size:12px;font-weight:600}.issue-group-page input:not([type=checkbox]),.issue-group-page textarea,.issue-group-page select{width:100%;min-width:0;border:1px solid #cbd5e1;border-radius:6px;padding:8px 9px;background:#fff;color:#172033;font:inherit}.issue-group-page select[multiple]{min-height:230px;padding:5px}.issue-group-page select[multiple] option{padding:7px 5px}.issue-group-page button{border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#243244;padding:8px 11px;font:inherit;cursor:pointer}.issue-group-page button:hover:not(:disabled){border-color:#6c8db2;background:#f8fbff}.issue-group-page button:disabled{cursor:not-allowed;opacity:.48}.issue-group-page button.primary{border-color:#2268a8;background:#2268a8;color:#fff}.issue-group-page button.primary:hover:not(:disabled){background:#185589}.issue-group-page button.danger{border-color:#c0392b;background:#c0392b;color:#fff}.issue-group-page button.danger-outline{color:#a62f26}.toolbar{justify-content:space-between;padding:13px 0 10px}.toolbar>div{flex-wrap:wrap}.toolbar>span{color:#64748b;white-space:nowrap}.table-wrap{overflow:auto;border:1px solid #e2e8f0;border-radius:8px}table{width:100%;border-collapse:collapse;white-space:nowrap}th,td{padding:9px 10px;border-bottom:1px solid #edf1f5;text-align:left}th{position:sticky;top:0;background:#f7f9fc;color:#536274;font-size:12px}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.active{background:#eaf3fb}.mono{font-family:Consolas,"Courier New",monospace}.empty{text-align:center;color:#78879a;padding:26px}.panel-heading{justify-content:space-between}.panel-heading h2{margin:0;font-size:17px}.member-actions{white-space:nowrap}.member-editor{display:grid;grid-template-columns:minmax(0,1fr) auto minmax(0,1fr);gap:16px;align-items:center;margin-top:14px}.member-list{display:grid;gap:9px}.member-list h3{display:flex;justify-content:space-between;margin:0;font-size:14px}.member-list h3 span{color:#718198}.move-arrows{display:grid;justify-items:center;gap:4px;color:#53708f;font-size:24px}.move-arrows small{font-size:11px;writing-mode:vertical-rl}.audit-panel ul,.confirm-modal ul{margin:10px 0 0;padding-left:20px;color:#58677a}.audit-panel li{padding:3px 0}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:#14213280}.modal{width:min(640px,96vw);max-height:92vh;overflow:auto;border-radius:12px;background:#fff;padding:22px;box-shadow:0 24px 80px #0e1b2d40}.confirm-modal{width:min(580px,96vw)}.modal-heading{justify-content:space-between;margin-bottom:14px}.modal-heading h2,.confirm-modal h2{margin:3px 0 0}.icon-button{font-size:22px;line-height:1;padding:5px 10px}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}.wide{grid-column:1/-1}.form-error{color:#b42318;font-weight:600}.hint{padding:10px;border-radius:6px;background:#f5f8fb;color:#64748b;font-size:12px}.modal-actions{justify-content:flex-end;margin-top:16px}@media(max-width:760px){.issue-group-page{padding:16px}.page-heading{align-items:flex-start}.header-actions{flex-direction:column}.impact-note{display:block}.impact-note span{display:block;margin-top:5px}.query-row{flex-wrap:wrap}.query-row label{flex-basis:100%}.toolbar,.panel-heading{align-items:flex-start;flex-direction:column}.member-editor{grid-template-columns:1fr;gap:12px}.move-arrows{display:none}.form-grid{grid-template-columns:1fr}.wide{grid-column:auto}}
</style>
