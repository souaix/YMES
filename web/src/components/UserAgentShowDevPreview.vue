<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type UserOption = { userNo: string; userName: string }
type AgentRow = {
  id: string
  userNo: string
  agent: string
  agentDate: string
  agentCreateDate: string
}

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const users: UserOption[] = [
  { userNo: 'DEMO01', userName: '示範登入者' },
  { userNo: 'U000205', userName: '王怡婷' },
  { userNo: 'U000318', userName: '陳志明' },
  { userNo: 'U000427', userName: '林冠宇' },
  { userNo: 'U000512', userName: '張雅雯' },
]

// Fixture shape is illustrative only; the missing Core source has not established relation direction.
const sourceRows: AgentRow[] = [
  { id: 'agent-demo-01', userNo: 'DEMO01', agent: 'U000205', agentDate: '2026/12/18 23:59:59', agentCreateDate: '2026/11/21 09:14:32' },
  { id: 'agent-demo-02', userNo: 'DEMO01', agent: 'U000318', agentDate: '2026/12/31 17:30:00', agentCreateDate: '2026/11/28 16:42:05' },
  { id: 'agent-demo-03', userNo: 'U000205', agent: 'U000427', agentDate: '2027/01/15 23:59:59', agentCreateDate: '2026/12/01 10:03:18' },
  { id: 'agent-demo-04', userNo: 'U000205', agent: 'DEMO01', agentDate: '2026/12/10 18:00:00', agentCreateDate: '2026/11/20 08:34:11' },
  { id: 'agent-demo-05', userNo: 'U000318', agent: 'U000205', agentDate: '2026/12/22 12:00:00', agentCreateDate: '2026/11/25 15:20:44' },
  { id: 'agent-demo-06', userNo: 'U000427', agent: 'U000318', agentDate: '2027/01/02 23:59:59', agentCreateDate: '2026/12/01 11:11:11' },
]

const mode = ref<'user' | 'all'>('user')
const selectedUserNo = ref('')
const rows = ref<AgentRow[]>([])
const selectedRowKey = ref('')
const findUserNo = ref('')
const userPickerOpen = ref(false)
const userSearch = ref('')
const message = ref('預設為指定 UserNo 查詢；請先選擇使用者，或切換至全部代理設定。')
const messageTone = ref<'info' | 'success' | 'error'>('info')

const selectedRow = computed(() => rows.value.find(row => row.id === selectedRowKey.value))
const selectedUser = computed(() => users.find(user => user.userNo === selectedUserNo.value))
const filteredUsers = computed(() => {
  const keyword = userSearch.value.trim().toLocaleLowerCase()
  if (!keyword) return users
  return users.filter(user => `${user.userNo} ${user.userName}`.toLocaleLowerCase().includes(keyword))
})

function selectRow(row: AgentRow) {
  selectedRowKey.value = row.id
  message.value = `已選取 ${row.userNo} → ${row.agent}。`
  messageTone.value = 'info'
}

function chooseUser(user: UserOption) {
  mode.value = 'user'
  selectedUserNo.value = user.userNo
  rows.value = sourceRows.filter(row => row.userNo === user.userNo).map(row => ({ ...row }))
  selectedRowKey.value = ''
  userPickerOpen.value = false
  message.value = rows.value.length
    ? `已載入 ${user.userNo} 的 DEV 合成代理資料。`
    : `${user.userNo} 在 DEV 合成資料中沒有代理設定。`
  messageTone.value = 'info'
}

function showAll() {
  mode.value = 'all'
  rows.value = sourceRows.map(row => ({ ...row }))
  selectedRowKey.value = ''
  message.value = `已載入全部 ${rows.value.length} 筆 DEV 合成代理資料。舊 Service 未在表單提供分頁條件。`
  messageTone.value = 'info'
}

function selectUserMode() {
  mode.value = 'user'
  message.value = selectedUserNo.value
    ? `目前仍顯示 ${selectedUserNo.value} 的資料；可重新選擇 UserNo。`
    : '請選擇 UserNo 載入指定使用者資料。'
  messageTone.value = 'info'
}

function findUser() {
  if (mode.value === 'user' || !selectedRow.value) return
  const key = findUserNo.value.trim().toLocaleUpperCase()
  if (!key) return

  rows.value = sourceRows.map(row => ({ ...row }))
  const found = rows.value.find(row => row.userNo.toLocaleUpperCase() === key)
  if (found) {
    selectedRowKey.value = found.id
    message.value = `已找到並選取 UserNo ${found.userNo}。`
    messageTone.value = 'success'
  } else {
    selectedRowKey.value = ''
    message.value = `找不到 UserNo：${key}`
    messageTone.value = 'error'
  }
}
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  mode.value = 'user'; selectedUserNo.value = ''; rows.value = []; selectedRowKey.value = ''; findUserNo.value = ''
  userPickerOpen.value = false; userSearch.value = ''
  message.value = '預設為指定 UserNo 查詢；請先選擇使用者，或切換至全部代理設定。'; messageTone.value = 'info'
}, { flush: 'sync' })
</script>

<template>
  <section class="agent-show-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-heading">
      <div>
        <div class="eyebrow">USR / SHOW USER AGENT / UR304</div>
        <h1>代理人查詢</h1>
        <p>依指定 UserNo 查詢代理資料，或查看合成的全部代理設定。</p>
      </div>
      <div class="heading-actions">
        <span class="dev-pill">DEV 合成資料</span>
        <button class="quiet-button" type="button" @click="emit('close')">關閉</button>
      </div>
    </header>

    <section class="query-card">
      <div class="query-heading">
        <div><span class="section-kicker">查詢條件</span><h2>選擇資料範圍</h2></div>
        <span class="readonly-label">唯讀查詢</span>
      </div>

      <div class="query-controls">
        <label class="mode-option" :class="{ active: mode === 'user' }">
          <input type="radio" name="query-mode" :checked="mode === 'user'" @change="selectUserMode">
          <span>指定 UserNo</span>
        </label>
        <div class="user-select">
          <input class="text-input readonly-input" :value="selectedUserNo" readonly placeholder="選取 UserNo">
          <button class="secondary-button" type="button" @click="userPickerOpen = true">選取使用者</button>
          <span v-if="selectedUser" class="selected-name">{{ selectedUser.userName }}</span>
        </div>
        <label class="mode-option all-option" :class="{ active: mode === 'all' }">
          <input type="radio" name="query-mode" :checked="mode === 'all'" @change="showAll">
          <span>全部代理設定</span>
        </label>
      </div>
    </section>

    <section class="result-card">
      <div class="toolbar">
        <div>
          <span class="section-kicker">查詢結果</span>
          <h2>{{ mode === 'all' ? '全部代理設定' : (selectedUserNo ? `${selectedUserNo} 的代理設定` : '指定使用者') }}</h2>
        </div>
        <form class="find-form" @submit.prevent="findUser">
          <label for="find-user">Find UserNo</label>
          <input id="find-user" v-model="findUserNo" class="text-input find-input" type="search" maxlength="10" placeholder="全部模式，先選取一列" :disabled="mode === 'user' || !selectedRow">
          <button class="secondary-button" type="submit" :disabled="mode === 'user' || !selectedRow">Find</button>
        </form>
      </div>

      <div class="table-wrap">
        <table>
          <thead><tr><th>UserNo</th><th>Agent</th><th>Agent Date</th><th>Agent Create Date</th></tr></thead>
          <tbody>
            <tr v-for="row in rows" :key="row.id" :class="{ selected: selectedRowKey === row.id }" @click="selectRow(row)">
              <td class="mono">{{ row.userNo }}</td><td class="mono">{{ row.agent }}</td><td>{{ row.agentDate }}</td><td>{{ row.agentCreateDate }}</td>
            </tr>
            <tr v-if="!rows.length"><td colspan="4" class="empty-state">{{ mode === 'user' && !selectedUserNo ? '請選擇 UserNo 後查詢。' : '目前沒有符合的 DEV 合成資料。' }}</td></tr>
          </tbody>
        </table>
      </div>

      <div class="feedback" :class="messageTone === 'success' ? 'success-feedback' : messageTone === 'error' ? 'error-feedback' : 'info-feedback'" role="status">{{ message }}</div>
      <div class="scope-note"><b>範圍提醒</b> 舊 Form 的「全部」模式不傳 UserNo 給 LoadUserAgent；此處僅展示 6 筆合成資料，不連資料庫。</div>
    </section>

    <div v-if="userPickerOpen" class="modal-backdrop" @click.self="userPickerOpen = false">
      <section class="picker-dialog" role="dialog" aria-modal="true" aria-labelledby="user-picker-title">
        <header class="dialog-heading">
          <div><span class="section-kicker">USER LOOKUP</span><h2 id="user-picker-title">選取查詢 UserNo</h2></div>
          <button class="icon-button" type="button" aria-label="關閉" @click="userPickerOpen = false">×</button>
        </header>
        <label class="field-label" for="user-search">搜尋 UserNo 或姓名</label>
        <input id="user-search" v-model="userSearch" class="text-input" type="search" autofocus>
        <div class="user-list">
          <button v-for="user in filteredUsers" :key="user.userNo" class="user-option" type="button" @click="chooseUser(user)">
            <span class="avatar">{{ user.userName.slice(0, 1) }}</span>
            <span><b>{{ user.userNo }}</b><small>{{ user.userName }}</small></span>
          </button>
          <p v-if="!filteredUsers.length" class="empty-state">沒有符合的合成使用者。</p>
        </div>
        <footer class="dialog-footer"><span>清單來自 LoadUserSecurity 的合成資料。</span><button class="quiet-button" type="button" @click="userPickerOpen = false">取消</button></footer>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </section>
</template>

<style scoped>
.agent-show-page { min-height: 100%; padding: 28px clamp(20px, 4vw, 54px) 40px; color: #24364a; background: #f4f7fb; }
.page-heading, .heading-actions, .query-heading, .query-controls, .user-select, .toolbar, .find-form, .dialog-heading, .dialog-footer { display: flex; align-items: center; justify-content: space-between; gap: 14px; }
.page-heading { margin-bottom: 20px; }
.eyebrow, .section-kicker { color: #55718b; font-size: 11px; font-weight: 800; letter-spacing: .12em; }
h1, h2, p { margin: 0; }
h1 { margin-top: 7px; font-size: clamp(24px, 3vw, 32px); }
h2 { margin-top: 5px; font-size: 18px; }
.page-heading p { margin-top: 7px; color: #708195; }
.dev-pill { padding: 6px 10px; border-radius: 999px; color: #22664c; background: #e4f4eb; font-size: 12px; font-weight: 700; }
.quiet-button, .secondary-button, .icon-button { border: 1px solid #cbd6e2; border-radius: 8px; padding: 9px 14px; color: #35506c; background: white; font: inherit; cursor: pointer; }
.secondary-button:disabled { opacity: .5; cursor: default; }
.query-card, .result-card { border: 1px solid #dce5ef; border-radius: 14px; background: white; box-shadow: 0 8px 24px #2132470a; }
.query-card { padding: 20px 22px; }
.result-card { margin-top: 16px; padding: 22px; }
.query-heading { justify-content: flex-start; }
.readonly-label { margin-left: auto; color: #27805a; font-size: 12px; font-weight: 700; }
.query-controls { justify-content: flex-start; flex-wrap: wrap; margin-top: 16px; }
.mode-option { display: inline-flex; align-items: center; gap: 8px; padding: 9px 12px; border: 1px solid transparent; border-radius: 9px; color: #445c74; font-size: 13px; cursor: pointer; }
.mode-option.active { border-color: #a7c6e5; background: #edf6ff; }
.mode-option input { accent-color: #2b6ca6; }
.user-select { flex: 1; justify-content: flex-start; min-width: min(100%, 420px); }
.text-input { min-width: 0; border: 1px solid #cbd7e4; border-radius: 8px; padding: 10px 12px; color: #24394e; background: white; font: inherit; }
.text-input:focus { outline: 3px solid #dcecff; border-color: #6699ca; }
.readonly-input { flex: 0 1 210px; background: #f3f6f9; }
.selected-name { color: #687e93; font-size: 12px; }
.all-option { flex: 0 0 auto; }
.toolbar { align-items: flex-end; margin-bottom: 16px; }
.find-form { flex-wrap: wrap; justify-content: flex-end; }
.find-form label { color: #536b82; font-size: 12px; font-weight: 700; }
.find-input { width: 210px; }
.table-wrap { overflow: auto; border: 1px solid #e0e8f0; border-radius: 10px; }
table { width: 100%; border-collapse: collapse; font-size: 13px; white-space: nowrap; }
th { padding: 12px 14px; color: #61768c; background: #f4f7fa; font-size: 11px; font-weight: 800; text-align: left; }
td { padding: 13px 14px; border-top: 1px solid #edf1f5; color: #536a81; }
tbody tr { cursor: pointer; }
tbody tr:hover { background: #f7fbff; }
tbody tr.selected { background: #edf6ff; }
.mono { color: #3d6185; font-family: ui-monospace, SFMono-Regular, Consolas, monospace; font-weight: 700; }
.empty-state { padding: 26px; color: #8a98a7; text-align: center; }
.feedback { margin-top: 14px; padding: 11px 13px; border-radius: 9px; font-size: 13px; line-height: 1.55; }
.info-feedback { color: #51697f; background: #eff5fa; }
.success-feedback { color: #22664c; background: #eaf7ef; }
.error-feedback { color: #9b3434; background: #fff0ef; }
.scope-note { margin-top: 14px; padding: 12px 14px; border-left: 3px solid #e0a44d; border-radius: 4px; color: #725a35; background: #fff8e9; font-size: 12px; line-height: 1.6; }
.modal-backdrop { position: fixed; z-index: 80; inset: 0; display: grid; place-items: center; padding: 20px; background: #15263a66; }
.picker-dialog { width: min(500px, 100%); max-height: 88vh; overflow: auto; padding: 22px; border-radius: 16px; background: white; box-shadow: 0 24px 80px #10243d44; }
.dialog-heading { margin-bottom: 17px; }
.icon-button { width: 36px; height: 36px; padding: 0; font-size: 24px; line-height: 1; }
.field-label { display: block; margin-bottom: 8px; color: #425a72; font-size: 13px; font-weight: 700; }
.user-list { display: grid; gap: 5px; max-height: 340px; overflow: auto; margin-top: 12px; }
.user-option { display: flex; align-items: center; gap: 11px; border: 0; border-radius: 10px; padding: 10px; text-align: left; background: white; cursor: pointer; }
.user-option:hover { background: #f1f6fb; }
.user-option > span:nth-child(2) { display: grid; gap: 4px; }
.user-option small { color: #8292a1; font-size: 12px; }
.avatar { display: grid; width: 36px; height: 36px; place-items: center; border-radius: 50%; color: #2d6598; background: #e6f1fb; font-weight: 800; }
.dialog-footer { margin-top: 16px; padding-top: 14px; border-top: 1px solid #e8eef4; color: #7e8d9b; font-size: 12px; }
@media (max-width: 760px) {
  .agent-show-page { padding: 20px 14px 30px; }
  .page-heading, .query-controls, .toolbar { align-items: flex-start; flex-direction: column; }
  .heading-actions { width: 100%; justify-content: flex-end; }
  .query-controls, .user-select { width: 100%; }
  .user-select { flex-wrap: wrap; justify-content: stretch; }
  .user-select .readonly-input { flex: 1; }
  .find-form { width: 100%; justify-content: stretch; }
  .find-input { flex: 1; width: auto; }
  .readonly-label { margin-left: auto; }
}
</style>
