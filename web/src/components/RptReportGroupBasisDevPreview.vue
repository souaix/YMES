<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'

interface ReportGroup {
  reportGroupNo: string
  reportGroupName: string
  description: string
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
}
interface ReportUser {
  userNo: string
  userName: string
}
type GroupMode = 'add' | 'edit' | 'copy' | null

const emit = defineEmits<{ close: [] }>()
const currentUserNo = 'DEV001'
const groupStoreKey = 'ymes-dev-mock:rpt-report-groups:v1'
const memberStoreKey = 'ymes-dev-mock:rpt-report-group-members:v1'
const seedGroups: ReportGroup[] = [
  { reportGroupNo: 'DEV-DAILY', reportGroupName: '開發用日報', description: '日常製程與產出報表範例', creator: 'DEV001', createDate: '2026-11-03T08:20:00+08:00', reviser: 'DEV002', reviseDate: '2026-11-18T14:10:00+08:00', dataStamp: 2 },
  { reportGroupNo: 'DEV-QUALITY', reportGroupName: '開發用品質報表', description: '品質追蹤與異常分析', creator: 'DEV001', createDate: '2026-11-05T09:10:00+08:00', reviser: '', reviseDate: '', dataStamp: 1 },
  { reportGroupNo: 'DEV-MANAGER', reportGroupName: '開發用主管報表', description: '管理用彙總報表', creator: 'DEV003', createDate: '2026-11-08T10:00:00+08:00', reviser: '', reviseDate: '', dataStamp: 0 },
]
// The legacy user grid only exposes UserNo, UserName, and CheckFlag for IssueState=2 users.
const seedUsers: ReportUser[] = [
  { userNo: 'DEV001', userName: '開發使用者一' },
  { userNo: 'DEV002', userName: '開發使用者二' },
  { userNo: 'DEV003', userName: '開發使用者三' },
  { userNo: 'DEV004', userName: '品質使用者四' },
  { userNo: 'DEV005', userName: '製程使用者五' },
  { userNo: 'DEV006', userName: '主管使用者六' },
]
const seedMembers: Record<string, string[]> = {
  'DEV-DAILY': ['DEV001', 'DEV002', 'DEV005'],
  'DEV-QUALITY': ['DEV002', 'DEV004'],
  'DEV-MANAGER': ['DEV003', 'DEV006'],
}

const groups = ref<ReportGroup[]>([])
const users = ref<ReportUser[]>([])
const memberships = ref<Record<string, string[]>>({})
const activeGroupNo = ref('')
const checkedUserNos = ref<string[]>([])
const savedUserNos = ref<string[]>([])
const selectedForDelete = ref<string[]>([])
const searchText = ref('')
const appliedSearch = ref('')
const showSelectedOnly = ref(false)
const groupMode = ref<GroupMode>(null)
const groupForm = ref({ reportGroupNo: '', reportGroupName: '', description: '', dataStamp: 0 })
const groupAudit = ref({ creator: '', createDate: '', reviser: '', reviseDate: '' })
const errorMessage = ref('')
const successMessage = ref('')
const groupBusy = ref(false)
const membersBusy = ref(false)

const visibleGroups = computed(() => {
  const keyword = appliedSearch.value.toLocaleLowerCase()
  return groups.value
    .filter((row) => !keyword || row.reportGroupNo.toLocaleLowerCase().includes(keyword))
    .slice()
    .sort((a, b) => a.reportGroupNo.localeCompare(b.reportGroupNo))
})
const activeGroup = computed(() => groups.value.find((row) => row.reportGroupNo === activeGroupNo.value) ?? null)
const visibleUsers = computed(() => showSelectedOnly.value
  ? users.value.filter((user) => checkedUserNos.value.includes(user.userNo))
  : users.value)
const membershipDirty = computed(() => {
  const current = [...checkedUserNos.value].sort()
  const saved = [...savedUserNos.value].sort()
  return current.length !== saved.length || current.some((userNo, index) => userNo !== saved[index])
})

function readMock<T>(key: string, seed: T): T {
  try {
    const saved = window.localStorage.getItem(key)
    return saved ? JSON.parse(saved) as T : structuredClone(seed)
  } catch { return structuredClone(seed) }
}
function writeMock<T>(key: string, value: T): void {
  window.localStorage.setItem(key, JSON.stringify(value))
}
function displayDate(value: string): string {
  if (!value) return '—'
  const date = new Date(value)
  return Number.isNaN(date.valueOf()) ? value : date.toLocaleString('zh-TW', { hour12: false })
}
function setActiveGroup(groupNo: string, discardPending = false): void {
  if (membershipDirty.value && !discardPending && !window.confirm('使用者勾選尚未確認，切換群組會放棄這些變更。要繼續嗎？')) return
  activeGroupNo.value = groupNo
  checkedUserNos.value = [...(memberships.value[groupNo] ?? [])]
  savedUserNos.value = [...checkedUserNos.value]
  users.value = structuredClone(seedUsers)
  errorMessage.value = ''
  successMessage.value = ''
}
function queryGroups(): void {
  appliedSearch.value = searchText.value.trim()
  if (!visibleGroups.value.some((row) => row.reportGroupNo === activeGroupNo.value)) {
    setActiveGroup(visibleGroups.value[0]?.reportGroupNo ?? '', true)
  }
}
function findGroup(): void {
  const targetNo = searchText.value.trim().toLocaleUpperCase()
  if (!targetNo) return
  const target = visibleGroups.value.find((row) => row.reportGroupNo.toLocaleUpperCase() === targetNo)
  if (!target) {
    errorMessage.value = '找不到相符的報表群組代碼。'
    return
  }
  appliedSearch.value = ''
  searchText.value = target.reportGroupNo
  setActiveGroup(target.reportGroupNo)
  successMessage.value = '已定位至 ' + target.reportGroupNo + '。'
}
function toggleDeleteSelection(groupNo: string): void {
  selectedForDelete.value = selectedForDelete.value.includes(groupNo)
    ? selectedForDelete.value.filter((item) => item !== groupNo)
    : [...selectedForDelete.value, groupNo]
}
function openGroupForm(mode: Exclude<GroupMode, null>): void {
  const row = activeGroup.value
  if ((mode === 'edit' || mode === 'copy') && !row) return
  groupMode.value = mode
  groupForm.value = mode === 'edit' && row
    ? { reportGroupNo: row.reportGroupNo, reportGroupName: row.reportGroupName, description: row.description, dataStamp: row.dataStamp }
    : mode === 'copy' && row
      ? { reportGroupNo: row.reportGroupNo, reportGroupName: row.reportGroupName, description: row.description, dataStamp: 0 }
      : { reportGroupNo: '', reportGroupName: '', description: '', dataStamp: 0 }
  groupAudit.value = mode === 'edit' && row
    ? { creator: row.creator, createDate: displayDate(row.createDate), reviser: currentUserNo, reviseDate: displayDate(new Date().toISOString()) }
    : { creator: currentUserNo, createDate: displayDate(new Date().toISOString()), reviser: '', reviseDate: '' }
  errorMessage.value = ''
}
function saveGroup(): void {
  if (groupBusy.value || !groupMode.value) return
  const groupNo = groupForm.value.reportGroupNo.trim().toLocaleUpperCase()
  const groupName = groupForm.value.reportGroupName.trim()
  if (!groupNo || !groupName) {
    errorMessage.value = '報表群組代碼與名稱不可空白。'
    return
  }
  groupBusy.value = true
  try {
    const mode = groupMode.value
    const rows = readMock<ReportGroup[]>(groupStoreKey, seedGroups)
    const index = rows.findIndex((row) => row.reportGroupNo.toLocaleUpperCase() === groupNo)
    if (mode !== 'edit' && index >= 0) throw new Error('報表群組代碼已存在。')
    const now = new Date().toISOString()
    if (mode === 'edit') {
      if (index < 0) throw new Error('找不到要修改的報表群組。')
      const original = rows[index]
      rows[index] = { ...original, reportGroupName: groupName, description: groupForm.value.description.trim(), reviser: currentUserNo, reviseDate: now, dataStamp: original.dataStamp + 1 }
    } else {
      rows.push({ reportGroupNo: groupNo, reportGroupName: groupName, description: groupForm.value.description.trim(), creator: currentUserNo, createDate: now, reviser: '', reviseDate: '', dataStamp: 0 })
      memberships.value[groupNo] = []
      writeMock(memberStoreKey, memberships.value)
    }
    groups.value = rows
    writeMock(groupStoreKey, rows)
    groupMode.value = null
    searchText.value = ''
    appliedSearch.value = ''
    setActiveGroup(groupNo, true)
    successMessage.value = mode === 'edit' ? '報表群組資料已修改。' : mode === 'copy' ? '報表群組資料已複製；成員需另行設定。' : '報表群組資料已新增。'
  } catch (error) {
    errorMessage.value = error instanceof Error ? error.message : '報表群組資料儲存失敗。'
  } finally { groupBusy.value = false }
}
function deleteGroups(): void {
  const targets = selectedForDelete.value.length
    ? selectedForDelete.value
    : activeGroup.value ? [activeGroup.value.reportGroupNo] : []
  if (!targets.length || groupBusy.value || !window.confirm('確定刪除選取的 ' + targets.length + ' 筆報表群組及其成員設定？')) return
  groupBusy.value = true
  try {
    const removed = new Set(targets)
    groups.value = groups.value.filter((row) => !removed.has(row.reportGroupNo))
    for (const groupNo of targets) delete memberships.value[groupNo]
    writeMock(groupStoreKey, groups.value)
    writeMock(memberStoreKey, memberships.value)
    selectedForDelete.value = []
    if (removed.has(activeGroupNo.value)) {
      checkedUserNos.value = []
      savedUserNos.value = []
      setActiveGroup(visibleGroups.value[0]?.reportGroupNo ?? '', true)
    }
    successMessage.value = '報表群組及其成員假資料已刪除。'
  } catch (error) {
    errorMessage.value = error instanceof Error ? error.message : '報表群組刪除失敗。'
  } finally { groupBusy.value = false }
}
function toggleUser(userNo: string): void {
  checkedUserNos.value = checkedUserNos.value.includes(userNo)
    ? checkedUserNos.value.filter((item) => item !== userNo)
    : [...checkedUserNos.value, userNo]
}
function saveMembers(): void {
  if (!activeGroup.value || membersBusy.value || !membershipDirty.value) return
  membersBusy.value = true
  try {
    memberships.value[activeGroup.value.reportGroupNo] = [...checkedUserNos.value]
    writeMock(memberStoreKey, memberships.value)
    savedUserNos.value = [...checkedUserNos.value]
    successMessage.value = '報表群組使用者假資料已更新。'
  } catch (error) {
    errorMessage.value = error instanceof Error ? error.message : '使用者設定儲存失敗。'
  } finally { membersBusy.value = false }
}
function resetMockData(): void {
  if (!window.confirm('重設此頁 DEV 假資料？只會清除本機此頁的報表群組與成員資料。')) return
  window.localStorage.removeItem(groupStoreKey)
  window.localStorage.removeItem(memberStoreKey)
  groups.value = structuredClone(seedGroups)
  memberships.value = structuredClone(seedMembers)
  searchText.value = ''
  appliedSearch.value = ''
  selectedForDelete.value = []
  setActiveGroup(seedGroups[0].reportGroupNo, true)
  successMessage.value = 'DEV 假資料已重設。'
}
function simulatePrint(): void {
  successMessage.value = 'WinForms 的列印事件目前沒有有效內容；此處只顯示模擬提示，未送出列印。'
}

onMounted(() => {
  groups.value = readMock(groupStoreKey, seedGroups)
  memberships.value = readMock(memberStoreKey, seedMembers)
  users.value = structuredClone(seedUsers)
  setActiveGroup(visibleGroups.value[0]?.reportGroupNo ?? '', true)
})
</script>

<template>
  <main class="report-group-page">
    <header class="page-heading">
      <div>
        <p class="eyebrow">RPT · RT101 · DEVELOPMENT DATA</p>
        <h1>報表群組基本資料</h1>
        <p class="subtitle">維護報表群組，並設定 IssueState=2 的使用者成員。</p>
      </div>
      <button type="button" class="quiet" @click="emit('close')">Close (X)</button>
    </header>

    <div class="dev-note"><strong>DEV 假資料</strong><span>變更只存於此瀏覽器的 localStorage；不呼叫 API 或資料庫。</span><button type="button" @click="resetMockData">重設假資料</button></div>

    <section class="panel group-panel" aria-labelledby="group-list-heading">
      <div class="panel-heading">
        <div><p class="section-kicker">REPORT GROUP BASIS</p><h2 id="group-list-heading">報表群組</h2></div>
        <div class="toolbar">
          <button type="button" class="primary" @click="openGroupForm('add')">新增</button>
          <button type="button" :disabled="!activeGroup" @click="openGroupForm('edit')">修改</button>
          <button type="button" :disabled="!activeGroup" @click="openGroupForm('copy')">複製</button>
          <button type="button" class="danger" :disabled="!activeGroup && selectedForDelete.length === 0" @click="deleteGroups">刪除</button>
          <button type="button" @click="simulatePrint">列印</button>
        </div>
      </div>

      <form class="search-row" @submit.prevent="queryGroups">
        <label for="report-group-search">ReportGroupNo</label>
        <input id="report-group-search" v-model="searchText" autocomplete="off" placeholder="輸入群組代碼" />
        <button type="submit" class="primary">查詢</button>
        <button type="button" :disabled="!activeGroup" @click="findGroup">Find</button>
        <button type="button" class="quiet-button" @click="searchText = ''; queryGroups()">清除</button>
        <span class="row-count">{{ visibleGroups.length }} 筆</span>
      </form>

      <div class="table-wrap">
        <table class="data-grid">
          <thead><tr><th class="select-col">刪除</th><th>ReportGroupNo</th><th>ReportGroupName</th><th>Description</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th></tr></thead>
          <tbody>
            <tr v-for="row in visibleGroups" :key="row.reportGroupNo" :class="{ active: activeGroupNo === row.reportGroupNo }" @click="setActiveGroup(row.reportGroupNo)">
              <td class="select-col"><input type="checkbox" :checked="selectedForDelete.includes(row.reportGroupNo)" :aria-label="'選取刪除 ' + row.reportGroupNo" @click.stop="toggleDeleteSelection(row.reportGroupNo)" /></td>
              <td class="mono">{{ row.reportGroupNo }}</td><td>{{ row.reportGroupName }}</td><td class="description-cell">{{ row.description || '—' }}</td>
              <td class="mono">{{ row.creator || '—' }}</td><td>{{ displayDate(row.createDate) }}</td><td class="mono">{{ row.reviser || '—' }}</td><td>{{ displayDate(row.reviseDate) }}</td>
            </tr>
            <tr v-if="visibleGroups.length === 0"><td colspan="8" class="empty">沒有符合條件的報表群組。</td></tr>
          </tbody>
        </table>
      </div>
      <div class="table-foot"><span>排序：ReportGroupNo</span><span>資料戳記：{{ activeGroup?.dataStamp ?? '—' }}</span></div>
    </section>

    <section class="panel members-panel" aria-labelledby="members-heading">
      <div class="panel-heading member-heading">
        <div><p class="section-kicker">REPORT GROUP'S USER · GroupType 4</p><h2 id="members-heading">群組使用者 <span v-if="activeGroup" class="group-chip">{{ activeGroup.reportGroupNo }}</span></h2></div>
        <div class="member-actions">
          <label class="toggle-selected"><input v-model="showSelectedOnly" type="checkbox" />只顯示已選</label>
          <button type="button" class="primary" :disabled="!activeGroup || !membershipDirty || membersBusy" @click="saveMembers">{{ membersBusy ? '儲存中…' : '確認使用者設定' }}</button>
        </div>
      </div>
      <p class="member-help">勾選直接成員後按「確認使用者設定」；儲存的是直接成員，代理人關聯由舊 Service 另行處理。</p>
      <div v-if="!activeGroup" class="empty member-empty">請先選取報表群組。</div>
      <div v-else class="member-grid">
        <label v-for="user in visibleUsers" :key="user.userNo" class="member-row">
          <input type="checkbox" :checked="checkedUserNos.includes(user.userNo)" @change="toggleUser(user.userNo)" />
          <span class="mono">{{ user.userNo }}</span><span>{{ user.userName }}</span>
          <span v-if="checkedUserNos.includes(user.userNo)" class="member-state">已加入</span>
        </label>
        <div v-if="visibleUsers.length === 0" class="empty">目前沒有符合顯示條件的使用者。</div>
      </div>
      <div class="table-foot"><span>使用者來源：IssueState=2</span><span>直接成員：{{ checkedUserNos.length }} 人</span></div>
    </section>

    <p v-if="errorMessage" class="notice error" role="alert">{{ errorMessage }}</p>
    <p v-if="successMessage" class="notice success" role="status">{{ successMessage }}</p>

    <div v-if="groupMode" class="modal-backdrop" @click.self="groupMode = null">
      <section class="editor" role="dialog" aria-modal="true" aria-labelledby="editor-title">
        <header class="editor-heading"><div><p class="section-kicker">REPORT GROUP BASIS</p><h2 id="editor-title">{{ groupMode === 'add' ? '新增報表群組' : groupMode === 'edit' ? '修改報表群組' : '複製報表群組' }}</h2></div><button type="button" class="icon-close" aria-label="關閉" @click="groupMode = null">×</button></header>
        <form class="editor-form" @submit.prevent="saveGroup">
          <label>ReportGroupNo <span class="required">*</span><input v-model="groupForm.reportGroupNo" :readonly="groupMode === 'edit'" autocomplete="off" /></label>
          <label>ReportGroupName <span class="required">*</span><input v-model="groupForm.reportGroupName" autocomplete="off" /></label>
          <label class="wide">Description<textarea v-model="groupForm.description" rows="4" /></label>
          <div class="audit wide"><span>Creator：{{ groupAudit.creator || '—' }}</span><span>CreateDate：{{ groupAudit.createDate || '—' }}</span><span>Reviser：{{ groupAudit.reviser || '—' }}</span><span>ReviseDate：{{ groupAudit.reviseDate || '—' }}</span></div>
          <p v-if="errorMessage" class="notice error wide" role="alert">{{ errorMessage }}</p>
          <footer class="editor-actions"><button type="button" @click="groupMode = null">取消</button><button type="submit" class="primary" :disabled="groupBusy">{{ groupBusy ? '儲存中…' : '確認' }}</button></footer>
        </form>
      </section>
    </div>
  </main>
</template>

<style scoped>
.report-group-page { display: grid; gap: 1rem; padding: clamp(1rem, 2vw, 1.6rem); color: #182333; background: #f4f7fb; min-height: 100%; }
.page-heading, .panel-heading, .editor-heading { display: flex; justify-content: space-between; align-items: center; gap: 1rem; }
.page-heading h1, .panel-heading h2, .editor-heading h2 { margin: .2rem 0; }
.page-heading h1 { font-size: clamp(1.45rem, 2vw, 2rem); }
.subtitle { margin: .35rem 0 0; color: #607086; }
.eyebrow, .section-kicker { margin: 0; color: #147c77; font-size: .72rem; font-weight: 800; letter-spacing: .1em; }
.panel { padding: 1rem; background: #fff; border: 1px solid #dce3ed; border-radius: 14px; box-shadow: 0 8px 24px #1a35500a; }
.panel-heading h2 { font-size: 1.1rem; }
.toolbar, .member-actions, .search-row { display: flex; align-items: center; gap: .5rem; flex-wrap: wrap; }
button { padding: .52rem .8rem; color: #2f4054; font: inherit; font-size: .85rem; font-weight: 650; background: #fff; border: 1px solid #cad4e1; border-radius: 8px; cursor: pointer; }
button:hover:not(:disabled) { border-color: #8397ae; background: #f8fafc; }
button:disabled { opacity: .45; cursor: not-allowed; }
button.primary { color: #fff; background: #117c75; border-color: #117c75; }
button.primary:hover:not(:disabled) { background: #0c6862; }
button.danger { color: #a52b32; border-color: #e7b9bc; }
button.quiet, .quiet-button { color: #526276; background: #f8fafc; }
.dev-note { display: flex; align-items: center; gap: .8rem; padding: .7rem .9rem; color: #684d12; background: #fff8e2; border: 1px solid #f0dda0; border-radius: 10px; font-size: .84rem; }
.dev-note strong { padding: .2rem .45rem; color: #fff; background: #a97811; border-radius: 5px; }
.dev-note span { flex: 1; }
.dev-note button { padding: .35rem .6rem; font-size: .78rem; }
.search-row { margin: .8rem 0; }
.search-row label { color: #56677c; font-size: .82rem; font-weight: 700; }
input:not([type=checkbox]), textarea { min-width: 0; padding: .58rem .68rem; color: #1d2b3e; font: inherit; background: #fff; border: 1px solid #cbd5e1; border-radius: 7px; }
.search-row input { width: min(22rem, 48vw); }
.row-count { margin-left: auto; color: #65758a; font-size: .82rem; }
.table-wrap { overflow: auto; border: 1px solid #e0e6ee; border-radius: 9px; }
.data-grid { width: 100%; border-collapse: collapse; white-space: nowrap; font-size: .82rem; }
.data-grid th { position: sticky; top: 0; z-index: 1; padding: .67rem .65rem; color: #56677b; text-align: left; background: #f4f7fa; border-bottom: 1px solid #dce3ed; }
.data-grid td { padding: .65rem; border-bottom: 1px solid #edf0f4; }
.data-grid tbody tr { cursor: pointer; }
.data-grid tbody tr:hover { background: #f6fbfb; }
.data-grid tbody tr.active { background: #e6f5f3; }
.data-grid tbody tr:last-child td { border-bottom: 0; }
.data-grid input[type=checkbox], .member-row input, .toggle-selected input { width: 1rem; height: 1rem; accent-color: #117c75; }
.select-col { width: 3.6rem; text-align: center !important; }
.description-cell { max-width: 20rem; overflow: hidden; text-overflow: ellipsis; }
.mono { font-family: ui-monospace, SFMono-Regular, Menlo, monospace; }
.table-foot { display: flex; justify-content: space-between; gap: .8rem; padding-top: .65rem; color: #758398; font-size: .76rem; }
.member-heading { align-items: flex-start; }
.toggle-selected { display: inline-flex; align-items: center; gap: .4rem; color: #596a7e; font-size: .82rem; }
.member-help { margin: .2rem 0 .7rem; color: #64748b; font-size: .82rem; }
.group-chip, .member-state { display: inline-block; padding: .22rem .5rem; color: #0f706a; background: #e5f4f2; border-radius: 99px; font-size: .74rem; font-weight: 700; vertical-align: middle; }
.member-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: .35rem .8rem; }
.member-row { display: grid; grid-template-columns: 1.25rem minmax(5rem, .65fr) 1fr auto; align-items: center; gap: .55rem; min-height: 2.8rem; padding: .45rem .6rem; border: 1px solid #e4e9f0; border-radius: 8px; cursor: pointer; }
.member-row:hover { background: #f7fafc; }
.member-row .mono { font-size: .8rem; }
.member-state { color: #64748b; background: #eef2f6; }
.empty { padding: 1.3rem; color: #77869a; text-align: center; }
.member-empty { border: 1px dashed #d5dde7; border-radius: 8px; }
.notice { margin: 0; padding: .7rem .85rem; border-radius: 8px; font-size: .85rem; }
.notice.error { color: #9b262d; background: #fff0f0; border: 1px solid #f2c4c7; }
.notice.success { color: #176447; background: #eaf8f1; border: 1px solid #b9e5d1; }
.modal-backdrop { position: fixed; inset: 0; z-index: 40; display: grid; place-items: center; padding: 1rem; background: #13243b88; }
.editor { width: min(680px, 100%); padding: 1.2rem; background: #fff; border-radius: 14px; box-shadow: 0 24px 80px #0b1c3370; }
.editor-heading { padding-bottom: .8rem; border-bottom: 1px solid #e4e9f0; }
.editor-heading h2 { font-size: 1.12rem; }
.icon-close { padding: .15rem .5rem; font-size: 1.4rem; line-height: 1; }
.editor-form { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: .85rem; padding-top: 1rem; }
.editor-form label { display: grid; gap: .35rem; color: #526276; font-size: .8rem; font-weight: 700; }
.editor-form label input, .editor-form textarea { width: 100%; box-sizing: border-box; }
.editor-form input[readonly] { background: #f0f3f7; color: #65758a; }
.editor-form .wide { grid-column: 1 / -1; }
.required { color: #ba373e; }
.audit { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: .35rem .8rem; padding: .7rem; color: #68788d; background: #f6f8fb; border-radius: 8px; font-size: .75rem; }
.editor-actions { grid-column: 1 / -1; display: flex; justify-content: flex-end; gap: .5rem; padding-top: .4rem; }
@media (max-width: 900px) { .page-heading, .panel-heading { align-items: flex-start; flex-direction: column; } .member-grid { grid-template-columns: 1fr; } .toolbar { width: 100%; } }
@media (max-width: 560px) { .dev-note { align-items: flex-start; flex-wrap: wrap; } .dev-note span { flex-basis: 100%; order: 3; } .search-row input { width: min(100%, 12rem); } .row-count { width: 100%; margin-left: 0; } .editor-form { grid-template-columns: 1fr; } .editor-form .wide { grid-column: auto; } .audit { grid-template-columns: 1fr; } }
</style>
