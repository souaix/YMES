<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'

type SessionRow = {
  sessionId: string
  userNo: string
  userName: string
  computerName: string
  loginTime: string
  idleTime: string | null
  loginSource: string
}

const emit = defineEmits<{ close: [] }>()
const nowIso = (minutesAgo: number) => new Date(Date.now() - minutesAgo * 60_000).toISOString()
const sourceRows: SessionRow[] = [
  { sessionId: 'DEV-SESSION-A01', userNo: 'DEVUSER', userName: '開發測試者', computerName: 'DEV-WEB-01', loginTime: nowIso(185), idleTime: nowIso(2), loginSource: 'DEV Web' },
  { sessionId: 'DEV-SESSION-A02', userNo: 'MOCK01', userName: '合成使用者一', computerName: 'DEV-PC-02', loginTime: nowIso(122), idleTime: nowIso(11), loginSource: 'DEV Desktop' },
  { sessionId: 'DEV-SESSION-B01', userNo: 'MOCK02', userName: '合成使用者二', computerName: 'DEV-TERMINAL-03', loginTime: nowIso(57), idleTime: null, loginSource: 'DEV Mobile' },
  { sessionId: 'DEV-SESSION-C01', userNo: 'MOCK03', userName: '合成使用者三', computerName: 'DEV-WEB-04', loginTime: nowIso(18), idleTime: nowIso(4), loginSource: 'DEV Web' },
]

const sessions = ref<SessionRow[]>(sourceRows.map(row => ({ ...row })))
const selectedIds = ref<string[]>([])
const activeId = ref(sourceRows[0]?.sessionId ?? '')
const currentTime = ref(new Date())
const lastRefreshTime = ref(new Date())
const confirmDeleteOpen = ref(false)
const deleteSnapshot = ref<SessionRow[]>([])
const notice = ref('僅顯示本頁 DEV 合成 session 與 license 摘要；沒有呼叫 wsUSR。')
let clockTimer = 0
let refreshTimer = 0

const selectedRows = computed(() => sessions.value.filter(row => selectedIds.value.includes(row.sessionId)))
const activeRow = computed(() => sessions.value.find(row => row.sessionId === activeId.value) ?? null)
const deleteTargets = computed(() => selectedRows.value.length ? selectedRows.value : activeRow.value ? [activeRow.value] : [])

function formatTime(value: Date | string | null): string {
  if (!value) return '無資料'
  const date = value instanceof Date ? value : new Date(value)
  if (Number.isNaN(date.getTime())) return '無資料'
  const pad = (part: number) => String(part).padStart(2, '0')
  return `${date.getFullYear()}/${pad(date.getMonth() + 1)}/${pad(date.getDate())} ${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}`
}

function isIdleWarning(row: SessionRow): boolean {
  if (!row.idleTime) return true
  return currentTime.value.getTime() - new Date(row.idleTime).getTime() > 5 * 60_000
}

function setSelected(row: SessionRow, checked: boolean): void {
  activeId.value = row.sessionId
  selectedIds.value = checked
    ? [...new Set([...selectedIds.value, row.sessionId])]
    : selectedIds.value.filter(id => id !== row.sessionId)
}

function selectAll(checked: boolean): void {
  selectedIds.value = checked ? sessions.value.map(row => row.sessionId) : []
}

function refreshSessions(automatic = false): void {
  if (confirmDeleteOpen.value) return
  currentTime.value = new Date()
  lastRefreshTime.value = currentTime.value
  selectedIds.value = []
  if (!sessions.value.some(row => row.sessionId === activeId.value)) activeId.value = sessions.value[0]?.sessionId ?? ''
  if (!automatic) notice.value = '已刷新本頁合成 session；沒有呼叫 wsUSR.LoadLoginInfo。'
}

function openDelete(): void {
  if (confirmDeleteOpen.value) return
  if (!deleteTargets.value.length) {
    notice.value = '請先選取一筆在線 session。'
    return
  }
  deleteSnapshot.value = deleteTargets.value.map(row => ({ ...row }))
  confirmDeleteOpen.value = true
}

function closeDelete(): void {
  confirmDeleteOpen.value = false
  deleteSnapshot.value = []
}

function confirmDelete(): void {
  if (!confirmDeleteOpen.value || !deleteSnapshot.value.length) return
  const stale = deleteSnapshot.value.some(snapshot => {
    const matches = sessions.value.filter(row => row.sessionId === snapshot.sessionId)
    return matches.length !== 1 || JSON.stringify(matches[0]) !== JSON.stringify(snapshot)
  })
  if (stale) {
    closeDelete()
    notice.value = '確認目標已變更，請重新選取。'
    return
  }
  const ids = new Set(deleteSnapshot.value.map(row => row.sessionId))
  sessions.value = sessions.value.filter(row => !ids.has(row.sessionId))
  selectedIds.value = []
  if (ids.has(activeId.value)) activeId.value = sessions.value[0]?.sessionId ?? ''
  closeDelete()
  notice.value = `已在 DEV 合成資料中清除 ${ids.size} 筆 session；沒有呼叫 wsUSR.ClearLofinInfo。`
}

onMounted(() => {
  clockTimer = window.setInterval(() => { currentTime.value = new Date() }, 1000)
  refreshTimer = window.setInterval(() => refreshSessions(true), 60_000)
})

onBeforeUnmount(() => {
  window.clearInterval(clockTimer)
  window.clearInterval(refreshTimer)
})
</script>

<template>
  <main class="connection-monitor-page">
    <div :inert="confirmDeleteOpen">
    <header class="page-head">
      <div><p class="eyebrow">SYS / SS508</p><h1>連線狀況</h1><p class="subhead">在線 session 與 license 摘要</p></div>
      <button class="quiet" type="button" @click="emit('close')">返回</button>
    </header>

    <section class="panel license-panel">
      <div class="panel-heading"><div><h2>License Information</h2><p>以下欄位均為固定合成值，沒有讀取伺服器 license 檔。</p></div><span class="dev-badge">DEV 合成資料</span></div>
      <div class="license-grid">
        <label>Database ID<input value="YMES-DEV" readonly></label>
        <label>User ID<input value="Unlimited" readonly></label>
        <label>License Limit<input value="Unlimited Users" readonly></label>
        <label>Expired Date<input value="Unlimited ExpiredDate" readonly></label>
        <label>Current Connection<input :value="sessions.length" readonly></label>
        <label>Last Refresh Time<input :value="formatTime(lastRefreshTime)" readonly></label>
        <label>Current Time<input :value="formatTime(currentTime)" readonly></label>
      </div>
    </section>

    <section class="panel online-panel">
      <div class="panel-heading toolbar-heading">
        <div><h2>On-Line User</h2><p>{{ sessions.length }} 筆合成 session；已選 {{ selectedIds.length }} 筆。有勾選時清除勾選列；未勾選時清除作用列。</p></div>
        <div class="toolbar"><button type="button" :disabled="!sessions.length" @click="selectAll(true)">全選</button><button type="button" :disabled="!selectedIds.length" @click="selectAll(false)">全不選</button><button type="button" @click="refreshSessions()">Refresh</button><button class="danger" type="button" :disabled="!activeRow" @click="openDelete">Delete</button></div>
      </div>
      <div class="table-scroll"><table><thead><tr><th><input type="checkbox" aria-label="全選在線 session" :checked="sessions.length > 0 && selectedIds.length === sessions.length" @change="selectAll(($event.target as HTMLInputElement).checked)"></th><th>UserNo</th><th>UserName</th><th>ComputerName</th><th>SessionID（合成）</th><th>LoginTime</th><th>Last Active Time</th><th>LoginSource（合成）</th></tr></thead><tbody>
        <tr v-for="row in sessions" :key="row.sessionId" :class="{ active: activeId === row.sessionId }" @click="activeId = row.sessionId"><td><input type="checkbox" :checked="selectedIds.includes(row.sessionId)" :aria-label="`選取 ${row.sessionId}`" @click.stop @change="setSelected(row, ($event.target as HTMLInputElement).checked)"></td><td>{{ row.userNo }}</td><td>{{ row.userName }}</td><td>{{ row.computerName }}</td><td class="session-id">{{ row.sessionId }}</td><td>{{ formatTime(row.loginTime) }}</td><td :class="{ 'idle-warning': isIdleWarning(row) }">{{ formatTime(row.idleTime) }}</td><td>{{ row.loginSource }}</td></tr>
        <tr v-if="!sessions.length"><td class="empty" colspan="8">沒有在線合成 session</td></tr>
      </tbody></table></div>
      <p class="message" role="status">{{ notice }}</p>
    </section>

    </div>

    <div v-if="confirmDeleteOpen" class="dialog-backdrop" role="presentation" @click.self="closeDelete">
      <section class="confirm-dialog" role="dialog" aria-modal="true" aria-labelledby="delete-title">
        <p class="eyebrow">DEV 模擬操作</p><h2 id="delete-title">清除在線 session？</h2>
        <p>即將從本頁合成資料移除 {{ deleteSnapshot.length }} 筆。這不會呼叫 `wsUSR.ClearLofinInfo`，也不會中斷任何實際連線。</p>
        <ul><li v-for="row in deleteSnapshot" :key="row.sessionId">{{ row.userNo }} · {{ row.computerName }} · {{ row.sessionId }}</li></ul>
        <div class="dialog-actions"><button type="button" @click="closeDelete">取消</button><button class="danger" type="button" @click="confirmDelete">確認清除 DEV 列</button></div>
      </section>
    </div>
  </main>
</template>

<style scoped>
.connection-monitor-page { --ink:#172033; --muted:#65738a; --line:#dce3ec; --teal:#0f766e; max-width:1500px; margin:0 auto; padding:22px 26px 36px; color:var(--ink); }
.page-head,.panel-heading,.toolbar-heading,.toolbar,.dialog-actions { display:flex; align-items:center; }
.page-head,.panel-heading,.toolbar-heading { justify-content:space-between; gap:16px; }
.page-head { margin-bottom:18px; }.page-head h1 { margin:2px 0 4px; font-size:1.65rem; }.eyebrow { margin:0; color:var(--teal); font-size:.72rem; font-weight:800; letter-spacing:.14em; }.subhead,.panel-heading p { margin:4px 0 0; color:var(--muted); font-size:.86rem; }
.panel { min-width:0; margin-bottom:16px; padding:18px; background:#fff; border:1px solid var(--line); border-radius:14px; box-shadow:0 5px 16px #1e293b0a; }.panel h2 { margin:0; font-size:1.05rem; }.panel-heading { margin-bottom:15px; }.dev-badge { padding:5px 9px; border-radius:999px; background:#e6f5f2; color:#0f766e; font-size:.72rem; font-weight:700; white-space:nowrap; }
.license-grid { display:grid; grid-template-columns:repeat(4,minmax(150px,1fr)); gap:12px; }.license-grid label { display:grid; gap:6px; color:#526178; font-size:.77rem; font-weight:650; }.license-grid input { min-width:0; height:36px; padding:0 9px; color:#263349; background:#f6f8fa; border:1px solid #d5dde7; border-radius:7px; font:inherit; font-weight:500; }
.toolbar-heading { align-items:flex-start; margin-bottom:14px; }.toolbar { flex-wrap:wrap; justify-content:flex-end; gap:7px; }
button { min-height:34px; padding:7px 11px; color:#243047; background:#fff; border:1px solid #ccd5e1; border-radius:7px; font:inherit; font-size:.8rem; font-weight:650; cursor:pointer; white-space:nowrap; }button:hover:not(:disabled) { border-color:#7aa9a2; color:var(--teal); }button:disabled { cursor:not-allowed; opacity:.45; }.quiet { padding-inline:16px; }.danger { color:#fff; background:#b42318; border-color:#b42318; }.danger:hover:not(:disabled) { color:#fff; background:#941f16; }
.table-scroll { overflow:auto; border:1px solid var(--line); border-radius:9px; }table { width:100%; min-width:1080px; border-collapse:collapse; font-size:.75rem; }th,td { padding:10px 9px; text-align:left; border-bottom:1px solid #edf1f5; white-space:nowrap; }th { position:sticky; top:0; color:#516078; background:#f4f7fa; font-size:.68rem; z-index:1; }tbody tr { cursor:pointer; }tbody tr:hover { background:#f5faf9; }tbody tr.active { background:#eaf5f3; }.session-id { color:#526178; font-family:Consolas,monospace; }.idle-warning { color:#b42318; font-weight:750; }.empty { padding:30px; color:var(--muted); text-align:center; }.message { min-height:20px; margin:11px 0 0; color:var(--teal); font-size:.78rem; }
.dialog-backdrop { position:fixed; inset:0; z-index:50; display:grid; place-items:center; padding:20px; background:#0f172a80; }.confirm-dialog { width:min(560px,100%); padding:22px; color:var(--ink); background:#fff; border:1px solid var(--line); border-radius:14px; box-shadow:0 20px 70px #0f172a40; }.confirm-dialog h2 { margin:6px 0 10px; font-size:1.2rem; }.confirm-dialog p:not(.eyebrow) { color:#526178; font-size:.84rem; line-height:1.55; }.confirm-dialog ul { max-height:180px; overflow:auto; margin:12px 0; padding-left:20px; color:#344156; font-size:.76rem; line-height:1.8; }.dialog-actions { justify-content:flex-end; gap:8px; margin-top:18px; }
@media(max-width:920px) { .license-grid { grid-template-columns:repeat(2,minmax(140px,1fr)); } }
@media(max-width:640px) { .connection-monitor-page { padding:14px; }.page-head,.toolbar-heading { align-items:flex-start; flex-direction:column; }.toolbar { justify-content:flex-start; }.license-grid { grid-template-columns:1fr; } }
</style>
