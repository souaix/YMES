<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type AgentRow = {
  agent: string
  agentDate: string
  agentCreateDate: string
  userNo: string
}

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const currentUserNo = computed(() => props.currentUserNo?.trim() || 'DEMO01')
const sourceRows: Omit<AgentRow, 'userNo'>[] = [
  { agent: 'U000205', agentDate: '2026/12/18 23:59:59', agentCreateDate: '2026/11/21 09:14:32' },
  { agent: 'U000318', agentDate: '2026/12/31 17:30:00', agentCreateDate: '2026/11/28 16:42:05' },
  { agent: 'U000427', agentDate: '2027/01/15 23:59:59', agentCreateDate: '2026/12/01 10:03:18' },
]

const rows = ref<AgentRow[]>(sourceRows.map(row => ({ ...row, userNo: currentUserNo.value })))
const selectedAgent = ref('')
const findValue = ref('')
const message = ref('這是目前使用者的 DEV 合成代理清單。選取一列後可用 Find 精確定位代理人。')
const messageTone = ref<'info' | 'success' | 'error'>('info')

const selectedRow = computed(() => rows.value.find(row => row.agent === selectedAgent.value))

function selectRow(row: AgentRow) {
  selectedAgent.value = row.agent
  message.value = `已選取 ${row.agent}。Find 會在目前資料中精確定位 Agent UserNo。`
  messageTone.value = 'info'
}

function findAgent() {
  if (!selectedRow.value) return
  const key = findValue.value.trim().toLocaleUpperCase()
  if (!key) return

  rows.value = sourceRows.map(row => ({ ...row, userNo: currentUserNo.value }))
  const found = rows.value.find(row => row.agent.toLocaleUpperCase() === key)
  if (found) {
    selectedAgent.value = found.agent
    message.value = `已找到並選取代理人 ${found.agent}。`
    messageTone.value = 'success'
  } else {
    selectedAgent.value = ''
    message.value = `找不到 Agent：${key}`
    messageTone.value = 'error'
  }
}
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  rows.value = sourceRows.map((row) => ({ ...row, userNo: currentUserNo.value }))
  selectedAgent.value = ''; findValue.value = ''
  message.value = '這是目前使用者的 DEV 合成代理清單。選取一列後可用 Find 精確定位代理人。'; messageTone.value = 'info'
}, { flush: 'sync' })
</script>

<template>
  <section class="agent-current-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-heading">
      <div>
        <div class="eyebrow">USR / SHOW CURRENT AGENT / UR303</div>
        <h1>代理現況查詢</h1>
        <p>查看目前使用者的代理資料與期限。</p>
      </div>
      <div class="heading-actions">
        <span class="dev-pill">DEV 合成資料</span>
        <button class="quiet-button" type="button" @click="emit('close')">關閉</button>
      </div>
    </header>

    <div class="context-strip">
      <span><b>目前使用者</b> {{ currentUserNo }}</span>
      <span><b>資料列</b> {{ rows.length }}</span>
      <span><b>選取代理人</b> {{ selectedAgent || '未選取' }}</span>
      <span class="readonly-label">唯讀查詢</span>
    </div>

    <section class="result-card">
      <div class="toolbar">
        <div>
          <span class="section-kicker">代理資料</span>
          <h2>目前使用者的代理人</h2>
        </div>
        <form class="find-form" @submit.prevent="findAgent">
          <label for="find-agent">Find Agent UserNo</label>
          <input
            id="find-agent"
            v-model="findValue"
            class="text-input"
            type="search"
            maxlength="10"
            placeholder="先選取一列，再輸入代理人"
            :disabled="!selectedRow"
          >
          <button class="secondary-button" type="submit" :disabled="!selectedRow">Find</button>
        </form>
      </div>

      <div class="table-wrap">
        <table>
          <thead>
            <tr><th>Agent</th><th>Agent Date</th><th>Agent Create Date</th></tr>
          </thead>
          <tbody>
            <tr v-for="row in rows" :key="`${row.userNo}:${row.agent}`" :class="{ selected: selectedAgent === row.agent }" @click="selectRow(row)">
              <td class="mono">{{ row.agent }}</td>
              <td>{{ row.agentDate }}</td>
              <td>{{ row.agentCreateDate }}</td>
            </tr>
            <tr v-if="!rows.length"><td colspan="3" class="empty-state">目前沒有代理資料。</td></tr>
          </tbody>
        </table>
      </div>

      <div class="notice-strip">
        <span class="notice-dot"></span>
        <span>日期是否仍有效依來源 Core 查詢規則判定；此 DEV 頁只呈現合成時間欄位。</span>
      </div>
      <div class="feedback" :class="messageTone === 'success' ? 'success-feedback' : messageTone === 'error' ? 'error-feedback' : 'info-feedback'" role="status">{{ message }}</div>
      <footer class="card-footer">
        <span>Find 是 UserNo 精確定位；不會篩除其他資料列。</span>
        <button class="quiet-button" type="button" @click="emit('close')">關閉</button>
      </footer>
    </section>

    <aside class="source-note">
      標準 Service 將目前 UserNo 傳給 LoadUserAgent；Core 實作未找到，故此畫面的有效期限篩選、代理方向與建立時間欄位來源仍待家用端核實。
    </aside>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </section>
</template>

<style scoped>
.agent-current-page { min-height: 100%; padding: 28px clamp(20px, 4vw, 54px) 40px; color: #24364a; background: #f4f7fb; }
.page-heading, .heading-actions, .context-strip, .toolbar, .find-form, .card-footer { display: flex; align-items: center; justify-content: space-between; gap: 14px; }
.page-heading { margin-bottom: 22px; }
.eyebrow, .section-kicker { color: #55718b; font-size: 11px; font-weight: 800; letter-spacing: .12em; }
h1, h2, p { margin: 0; }
h1 { margin-top: 7px; font-size: clamp(24px, 3vw, 32px); }
.page-heading p { margin-top: 7px; color: #708195; }
.dev-pill { padding: 6px 10px; border-radius: 999px; color: #22664c; background: #e4f4eb; font-size: 12px; font-weight: 700; }
.quiet-button, .secondary-button { border: 1px solid #cbd6e2; border-radius: 8px; padding: 9px 14px; color: #35506c; background: white; font: inherit; cursor: pointer; }
.secondary-button:disabled { opacity: .5; cursor: default; }
.context-strip { justify-content: flex-start; flex-wrap: wrap; padding: 13px 16px; border: 1px solid #dce5ef; border-radius: 12px; background: white; color: #657b91; font-size: 13px; }
.context-strip b { margin-right: 7px; color: #344c65; }
.readonly-label { margin-left: auto; color: #27805a; font-weight: 700; }
.result-card { margin-top: 18px; padding: 24px; border: 1px solid #dce5ef; border-radius: 14px; background: white; box-shadow: 0 8px 24px #2132470a; }
.toolbar { align-items: flex-end; margin-bottom: 18px; }
.toolbar h2 { margin-top: 5px; font-size: 18px; }
.find-form { flex-wrap: wrap; justify-content: flex-end; }
.find-form label { color: #536b82; font-size: 12px; font-weight: 700; }
.text-input { width: 220px; border: 1px solid #cbd7e4; border-radius: 8px; padding: 9px 11px; color: #24394e; background: white; font: inherit; }
.text-input:focus { outline: 3px solid #dcecff; border-color: #6699ca; }
.text-input:disabled { background: #f3f6f9; }
.table-wrap { overflow: auto; border: 1px solid #e0e8f0; border-radius: 10px; }
table { width: 100%; border-collapse: collapse; font-size: 13px; white-space: nowrap; }
th { padding: 12px 14px; color: #61768c; background: #f4f7fa; font-size: 11px; font-weight: 800; text-align: left; }
td { padding: 13px 14px; border-top: 1px solid #edf1f5; color: #536a81; }
tbody tr { cursor: pointer; }
tbody tr:hover { background: #f7fbff; }
tbody tr.selected { background: #edf6ff; }
.mono { color: #3d6185; font-family: ui-monospace, SFMono-Regular, Consolas, monospace; font-weight: 700; }
.empty-state { padding: 26px; color: #8a98a7; text-align: center; }
.notice-strip { display: flex; align-items: center; gap: 9px; margin-top: 15px; color: #728399; font-size: 12px; }
.notice-dot { width: 8px; height: 8px; flex: 0 0 8px; border-radius: 50%; background: #7c9bb6; }
.feedback { margin-top: 14px; padding: 11px 13px; border-radius: 9px; font-size: 13px; line-height: 1.55; }
.info-feedback { color: #51697f; background: #eff5fa; }
.success-feedback { color: #22664c; background: #eaf7ef; }
.error-feedback { color: #9b3434; background: #fff0ef; }
.card-footer { margin-top: 18px; padding-top: 16px; border-top: 1px solid #e8eef4; color: #7d8c9c; font-size: 12px; }
.source-note { margin-top: 17px; padding: 14px 16px; border-left: 3px solid #e0a44d; border-radius: 5px; color: #725a35; background: #fff8e9; font-size: 12px; line-height: 1.65; }
@media (max-width: 760px) {
  .agent-current-page { padding: 20px 14px 30px; }
  .page-heading, .toolbar, .card-footer { align-items: flex-start; flex-direction: column; }
  .heading-actions { width: 100%; justify-content: flex-end; }
  .find-form { width: 100%; justify-content: stretch; }
  .find-form .text-input { flex: 1; width: auto; }
  .readonly-label { margin-left: 0; }
}
</style>
