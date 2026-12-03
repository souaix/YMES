<script setup lang="ts">
import { computed, nextTick, ref, watch } from 'vue'

type SearchMode = 'user' | 'group' | 'all'

interface DirectoryUser {
  userNo: string
  userName: string
}

interface DirectoryGroup {
  groupNo: string
  groupName: string
}

interface UserGroupRow {
  userNo: string
  userName: string
  groupNo: string
  groupType: number
  agentOf: string
  agentDate: string
  agentCreateDate: string
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ (event: 'close'): void }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const users: DirectoryUser[] = [
  { userNo: 'DEV.U001', userName: '測試使用者甲' },
  { userNo: 'DEV.U002', userName: '測試使用者乙' },
  { userNo: 'DEV.U003', userName: '測試使用者丙' },
  { userNo: 'DEV.U004', userName: '測試使用者丁' },
]

const groups: DirectoryGroup[] = [
  { groupNo: 'DEV-G-OPS', groupName: '作業管理示例' },
  { groupNo: 'DEV-G-WIP', groupName: '製造管理示例' },
  { groupNo: 'DEV-G-EQP', groupName: '設備管理示例' },
  { groupNo: 'DEV-G-RPT', groupName: '報表使用示例' },
]

const groupTypes = [
  { value: 0, label: 'Function' },
  { value: 1, label: 'Issue' },
  { value: 2, label: 'Equipment' },
  { value: 3, label: 'Inventory' },
  { value: 4, label: 'Report' },
  { value: 5, label: 'ERF Disposition' },
  { value: 6, label: 'ERF Mail ccGroup' },
]

const membershipRows: UserGroupRow[] = [
  { userNo: 'DEV.U001', userName: '測試使用者甲', groupNo: 'DEV-G-OPS', groupType: 0, agentOf: '', agentDate: '', agentCreateDate: '' },
  { userNo: 'DEV.U001', userName: '測試使用者甲', groupNo: 'DEV-G-WIP', groupType: 2, agentOf: '', agentDate: '', agentCreateDate: '' },
  { userNo: 'DEV.U001', userName: '測試使用者甲', groupNo: 'DEV-G-RPT', groupType: 4, agentOf: '', agentDate: '', agentCreateDate: '' },
  { userNo: 'DEV.U002', userName: '測試使用者乙', groupNo: 'DEV-G-WIP', groupType: 0, agentOf: '', agentDate: '', agentCreateDate: '' },
  { userNo: 'DEV.U002', userName: '測試使用者乙', groupNo: 'DEV-G-EQP', groupType: 2, agentOf: 'DEV.U004', agentDate: '2026/12/01 09:00:00', agentCreateDate: '2026/11/29 16:20:00' },
  { userNo: 'DEV.U003', userName: '測試使用者丙', groupNo: 'DEV-G-OPS', groupType: 1, agentOf: '', agentDate: '', agentCreateDate: '' },
  { userNo: 'DEV.U003', userName: '測試使用者丙', groupNo: 'DEV-G-WIP', groupType: 3, agentOf: '', agentDate: '', agentCreateDate: '' },
  { userNo: 'DEV.U004', userName: '測試使用者丁', groupNo: 'DEV-G-EQP', groupType: 2, agentOf: '', agentDate: '', agentCreateDate: '' },
  { userNo: 'DEV.U004', userName: '測試使用者丁', groupNo: 'DEV-G-RPT', groupType: 6, agentOf: '', agentDate: '', agentCreateDate: '' },
  { userNo: 'DEV.U004', userName: '測試使用者丁', groupNo: 'DEV-G-OPS', groupType: 5, agentOf: '', agentDate: '', agentCreateDate: '' },
]

const mode = ref<SearchMode>('user')
const selectedUserNo = ref('')
const selectedGroupNo = ref('')
const resultMode = ref<SearchMode | null>(null)
const results = ref<UserGroupRow[]>([])
const highlightedUserNo = ref('')
const tableScroll = ref<HTMLElement | null>(null)
const findUserNo = ref('')
const message = ref('本頁只讀取本機 DEV 合成群組成員資料，不呼叫 API 或資料庫。')
const userPickerOpen = ref(false)
const groupPickerOpen = ref(false)
const userSearch = ref('')
const groupSearch = ref('')
watch(usesDevelopmentPreview, (enabled) => {
  if (!enabled) {
    mode.value = 'user'; selectedUserNo.value = ''; selectedGroupNo.value = ''; resultMode.value = null; results.value = []
    highlightedUserNo.value = ''; findUserNo.value = ''; userPickerOpen.value = false; groupPickerOpen.value = false
    userSearch.value = ''; groupSearch.value = ''; message.value = '本頁只讀取本機 DEV 合成群組成員資料，不呼叫 API 或資料庫。'
  }
}, { flush: 'sync' })

const selectedUser = computed(() => users.find((item) => item.userNo === selectedUserNo.value) ?? null)
const selectedGroup = computed(() => groups.find((item) => item.groupNo === selectedGroupNo.value) ?? null)
const filteredUsers = computed(() => users.filter((item) => `${item.userNo} ${item.userName}`.toLowerCase().includes(userSearch.value.toLowerCase())))
const filteredGroups = computed(() => groups.filter((item) => `${item.groupNo} ${item.groupName}`.toLowerCase().includes(groupSearch.value.toLowerCase())))
const resultCaption = computed(() => {
  if (resultMode.value === 'user') return selectedUser.value ? `使用者：${selectedUser.value.userNo} · ${selectedUser.value.userName}` : '使用者群組'
  if (resultMode.value === 'group') return selectedGroup.value ? `群組：${selectedGroup.value.groupNo} · ${selectedGroup.value.groupName}` : '群組成員'
  if (resultMode.value === 'all') return '全部群組成員'
  return '尚未查詢'
})

function loadForUser(userNo: string) {
  selectedUserNo.value = userNo
  mode.value = 'user'
  resultMode.value = 'user'
  results.value = membershipRows.filter((item) => item.userNo === userNo)
  highlightedUserNo.value = ''
  findUserNo.value = ''
  message.value = `已載入使用者 ${userNo} 的 DEV 群組歸屬，共 ${results.value.length} 筆。`
  userPickerOpen.value = false
}

function loadForGroup(groupNo: string) {
  selectedGroupNo.value = groupNo
  mode.value = 'group'
  resultMode.value = 'group'
  results.value = membershipRows.filter((item) => item.groupNo === groupNo)
  highlightedUserNo.value = ''
  findUserNo.value = ''
  message.value = `已載入群組 ${groupNo} 的 DEV 成員，共 ${results.value.length} 筆。`
  groupPickerOpen.value = false
}

function loadAllGroups() {
  mode.value = 'all'
  resultMode.value = 'all'
  results.value = [...membershipRows]
  highlightedUserNo.value = ''
  findUserNo.value = ''
  message.value = `已載入所有 DEV 合成群組成員，共 ${results.value.length} 筆。`
}

function setMode(nextMode: SearchMode) {
  if (nextMode !== mode.value) {
    selectedUserNo.value = ''
    selectedGroupNo.value = ''
    resultMode.value = null
    results.value = []
    highlightedUserNo.value = ''
    findUserNo.value = ''
  }
  mode.value = nextMode
  if (nextMode === 'all') {
    loadAllGroups()
    return
  }
  message.value = nextMode === 'user'
    ? '請從使用者清單選取 UserNo，畫面會載入該使用者的群組。'
    : '請從群組清單選取 GroupNo，畫面會載入該群組的成員。'
}

async function findInResults() {
  const userNo = findUserNo.value.trim().toUpperCase()
  if (resultMode.value !== mode.value) {
    message.value = '請先依目前選取的使用者／群組載入結果，再定位 UserNo。'
    return
  }
  if (!userNo) {
    message.value = '請輸入要定位的 UserNo。'
    return
  }
  if (mode.value === 'user') return
  if (results.value.some((item) => item.userNo.toUpperCase() === userNo)) {
    highlightedUserNo.value = userNo
    message.value = `已定位 UserNo ${userNo}。`
    const currentResults = results.value
    await nextTick()
    if (results.value === currentResults && resultMode.value === mode.value && highlightedUserNo.value === userNo) {
      tableScroll.value?.querySelector<HTMLElement>('tr.highlighted')?.scrollIntoView({ block: 'nearest', inline: 'nearest' })
    }
  } else {
    highlightedUserNo.value = ''
    message.value = `目前結果中找不到 UserNo ${userNo}。`
  }
}

function typeLabel(value: number) {
  return groupTypes.find((item) => item.value === value)?.label ?? String(value)
}

function openUserPicker() {
  userSearch.value = ''
  userPickerOpen.value = true
}

function openGroupPicker() {
  groupSearch.value = ''
  groupPickerOpen.value = true
}
</script>

<template>
  <main class="group-show-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-header">
      <div><p class="eyebrow">USR / UR105</p><h1>顯示群組使用者 <span>SHOW GROUP USER</span></h1><p class="subtitle">唯讀查詢使用者的群組歸屬，或列出群組成員</p></div>
      <button class="close-button" type="button" @click="emit('close')">關閉</button>
    </header>

    <div class="dev-banner"><strong>DEV 假資料</strong><span>使用者、群組與成員資料均為合成範例；此畫面僅查詢，不會新增或修改歸屬。</span></div>

    <section class="query-card">
      <div class="query-title"><div><h2>查詢條件</h2><span>選擇一種查詢範圍</span></div><span class="read-only-chip">唯讀</span></div>
      <div class="query-options">
        <div class="query-option" :class="{ active: mode === 'user' }">
          <label class="mode-label"><input type="radio" name="group-query-mode" :checked="mode === 'user'" @change="setMode('user')"><span>依使用者查詢</span></label>
          <div class="picker-field"><div><small>UserNo</small><strong>{{ selectedUser ? `${selectedUser.userNo} · ${selectedUser.userName}` : '尚未選取' }}</strong></div><button type="button" @click="openUserPicker">選取使用者…</button></div>
        </div>
        <div class="query-option" :class="{ active: mode === 'group' }">
          <label class="mode-label"><input type="radio" name="group-query-mode" :checked="mode === 'group'" @change="setMode('group')"><span>依群組查詢</span></label>
          <div class="picker-field"><div><small>GroupNo</small><strong>{{ selectedGroup ? `${selectedGroup.groupNo} · ${selectedGroup.groupName}` : '尚未選取' }}</strong></div><button type="button" @click="openGroupPicker">選取群組…</button></div>
        </div>
        <div class="query-option all-option" :class="{ active: mode === 'all' }">
          <label class="mode-label"><input type="radio" name="group-query-mode" :checked="mode === 'all'" @change="setMode('all')"><span>顯示所有群組使用者</span></label>
          <p>載入全部合成成員清單</p>
          <button class="primary" type="button" @click="loadAllGroups">載入全部</button>
        </div>
      </div>
    </section>

    <section class="results-card">
      <div class="results-heading"><div><p class="eyebrow">查詢結果</p><h2>{{ resultCaption }}</h2></div><div class="result-count">{{ results.length }} <span>筆</span></div></div>
      <div v-if="mode !== 'user'" class="find-bar"><label for="find-user">定位 UserNo</label><input id="find-user" v-model="findUserNo" type="search" placeholder="輸入 UserNo"><button type="button" :disabled="resultMode !== mode" @click="findInResults">尋找</button></div>
      <div ref="tableScroll" class="table-scroll"><table>
        <thead><tr><th>UserNo</th><th>UserName</th><th>GroupNo</th><th>GroupType</th><th>AgentOf</th><th>AgentDate</th><th>AgentCreateDate</th></tr></thead>
        <tbody>
          <tr v-for="(row, index) in results" :key="`${row.userNo}:${row.groupNo}:${row.groupType}:${row.agentOf}:${index}`" :class="{ highlighted: row.userNo.toUpperCase() === highlightedUserNo }">
            <td>{{ row.userNo }}</td><td>{{ row.userName }}</td><td>{{ row.groupNo }}</td><td><span class="type-chip">{{ typeLabel(row.groupType) }}</span></td><td>{{ row.agentOf || '—' }}</td><td>{{ row.agentDate || '—' }}</td><td>{{ row.agentCreateDate || '—' }}</td>
          </tr>
          <tr v-if="resultMode !== null && results.length === 0"><td colspan="7" class="empty-cell">此條件沒有群組成員資料。</td></tr>
          <tr v-if="resultMode === null"><td colspan="7" class="empty-cell">請選擇使用者或群組，或載入全部群組成員。</td></tr>
        </tbody>
      </table></div>
      <p class="page-message" role="status">{{ message }}</p>
    </section>

    <div v-if="userPickerOpen" class="modal-backdrop" @click.self="userPickerOpen = false">
      <section class="picker-dialog" role="dialog" aria-modal="true" aria-labelledby="user-picker-title">
        <header><div><p class="eyebrow">USER BASIS</p><h2 id="user-picker-title">選取使用者</h2></div><button type="button" @click="userPickerOpen = false">×</button></header>
        <input v-model="userSearch" class="search" type="search" placeholder="搜尋 UserNo 或 UserName">
        <div class="picker-list"><button v-for="user in filteredUsers" :key="user.userNo" type="button" @click="loadForUser(user.userNo)"><strong>{{ user.userNo }}</strong><span>{{ user.userName }}</span><b>選取</b></button><p v-if="!filteredUsers.length" class="empty-cell">沒有符合的使用者。</p></div>
      </section>
    </div>

    <div v-if="groupPickerOpen" class="modal-backdrop" @click.self="groupPickerOpen = false">
      <section class="picker-dialog" role="dialog" aria-modal="true" aria-labelledby="group-picker-title">
        <header><div><p class="eyebrow">GROUP BASIS</p><h2 id="group-picker-title">選取群組</h2></div><button type="button" @click="groupPickerOpen = false">×</button></header>
        <input v-model="groupSearch" class="search" type="search" placeholder="搜尋 GroupNo 或群組名稱">
        <div class="picker-list"><button v-for="group in filteredGroups" :key="group.groupNo" type="button" @click="loadForGroup(group.groupNo)"><strong>{{ group.groupNo }}</strong><span>{{ group.groupName }}</span><b>選取</b></button><p v-if="!filteredGroups.length" class="empty-cell">沒有符合的群組。</p></div>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </main>
</template>

<style scoped>
.group-show-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 30px;color:#182b3a;background:#f4f7f9;font:14px/1.45 "Segoe UI","Noto Sans TC",sans-serif}.page-header{display:flex;justify-content:space-between;align-items:flex-start;gap:20px;margin-bottom:16px}.eyebrow{margin:0 0 4px;color:#548097;font-size:11px;font-weight:800;letter-spacing:.12em}.page-header h1{margin:0;color:#17354a;font-size:25px}.page-header h1 span{margin-left:8px;color:#718692;font-size:13px;font-weight:600}.subtitle{margin:5px 0 0;color:#687e8c}.close-button,button{border:1px solid #c9d6dd;border-radius:7px;padding:8px 12px;color:#355166;background:white;font:inherit;font-weight:650;cursor:pointer}.close-button{min-width:72px}.dev-banner{display:flex;align-items:center;gap:10px;margin-bottom:14px;padding:10px 13px;border:1px solid #f0d393;border-radius:8px;background:#fff9e9;color:#765618}.dev-banner strong{padding:2px 7px;border-radius:4px;color:#714c05;background:#f7e5b6;font-size:11px}.query-card,.results-card{margin-bottom:14px;border:1px solid #dce5ea;border-radius:10px;background:white;box-shadow:0 2px 8px #1c344208}.query-card{padding:16px 18px}.query-title,.results-heading{display:flex;align-items:center;justify-content:space-between;gap:16px}.query-title h2,.results-heading h2{margin:0;color:#1b394d;font-size:17px}.query-title>div>span{color:#82939d;font-size:12px}.read-only-chip{padding:4px 9px;border:1px solid #c9dfe8;border-radius:99px;color:#316f88;background:#eff8fb;font-size:11px;font-weight:750}.query-options{display:grid;grid-template-columns:1fr 1fr .75fr;gap:10px;margin-top:13px}.query-option{min-width:0;padding:12px;border:1px solid #e1e8ec;border-radius:8px;background:#fbfcfd}.query-option.active{border-color:#4b8eaa;background:#f1f8fb;box-shadow:inset 0 0 0 1px #4b8eaa}.mode-label{display:flex;align-items:center;gap:8px;color:#355469;font-weight:750;cursor:pointer}.picker-field{display:flex;justify-content:space-between;align-items:center;gap:10px;margin-top:12px;padding:9px;border:1px solid #e4eaee;border-radius:6px;background:white}.picker-field>div{display:flex;min-width:0;flex-direction:column}.picker-field small{color:#84969e;font-size:10px}.picker-field strong{overflow:hidden;color:#31556a;font-size:11px;text-overflow:ellipsis;white-space:nowrap}.picker-field button{padding:6px 8px;color:#2b708b;font-size:11px;white-space:nowrap}.all-option p{margin:10px 0;color:#82939d;font-size:11px}.all-option .primary{width:100%;padding:7px}.results-card{overflow:hidden}.results-heading{padding:15px 18px 12px}.results-heading h2{font-size:16px}.results-heading .eyebrow{margin-bottom:3px}.result-count{color:#275e77;font-size:22px;font-weight:800}.result-count span{color:#84949d;font-size:11px;font-weight:500}.find-bar{display:flex;align-items:center;gap:8px;padding:10px 18px;border-top:1px solid #eef2f4;border-bottom:1px solid #e5ecef;background:#fafcfd}.find-bar label{color:#5c7482;font-size:12px;font-weight:700}.find-bar input,.search{min-width:170px;padding:7px 9px;border:1px solid #d7e1e6;border-radius:6px;font:inherit;font-size:12px;outline-color:#70a9bf}.find-bar button{padding:7px 11px;font-size:12px}.find-bar button:disabled{opacity:.45;cursor:not-allowed}.table-scroll{overflow:auto}table{width:100%;border-collapse:collapse;white-space:nowrap}th,td{padding:10px 13px;border-bottom:1px solid #e8edf0;text-align:left}th{position:sticky;top:0;color:#597181;background:#f7fafb;font-size:11px;font-weight:750}td{color:#375668;font-size:12px}tbody tr:hover{background:#f8fbfc}tbody tr.highlighted{background:#fff4d4;box-shadow:inset 3px 0 #d59e32}.type-chip{display:inline-block;padding:3px 7px;border:1px solid #d8e5ea;border-radius:99px;color:#527487;background:#f5fafb;font-size:10px}.empty-cell{padding:28px!important;color:#8b9ba3;text-align:center}.page-message{min-height:18px;margin:0;padding:10px 18px;color:#708590;font-size:11px}.modal-backdrop{position:fixed;inset:0;z-index:50;display:grid;place-items:center;padding:20px;background:#14263380}.picker-dialog{width:min(560px,100%);padding:17px;border:1px solid #d8e2e7;border-radius:12px;background:white;box-shadow:0 18px 50px #0c202b35}.picker-dialog header{display:flex;justify-content:space-between;align-items:flex-start;margin-bottom:12px}.picker-dialog h2{margin:0;color:#203f53;font-size:19px}.picker-dialog header button{padding:2px 9px;font-size:20px}.picker-dialog .search{width:calc(100% - 20px);margin:0 0 10px}.picker-list{max-height:340px;overflow:auto;border:1px solid #e0e8ec;border-radius:8px}.picker-list button{display:flex;width:100%;align-items:center;gap:12px;padding:11px;border:0;border-bottom:1px solid #edf1f3;border-radius:0;text-align:left}.picker-list button:hover{background:#f3f9fb}.picker-list strong{min-width:120px;color:#31576d;font-size:12px}.picker-list span{flex:1;color:#687f8b;font-size:12px}.picker-list b{color:#397c95;font-size:11px}@media(max-width:900px){.group-show-page{padding:16px}.query-options{grid-template-columns:1fr}.query-option{display:block}.table-scroll{max-height:55vh}}
</style>
