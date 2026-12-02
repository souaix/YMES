<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type AgentRow = {
  agentUserNo: string
  userAgentName: string
  agentDate: string
  agentCreateDate: string
  userNo: string
}

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const currentUserNo = computed(() => props.currentUserNo?.trim() || 'DEMO01')
const initialAgents: Omit<AgentRow, 'userNo'>[] = [
  { agentUserNo: 'U000205', userAgentName: '王怡婷', agentDate: '2026/12/18 23:59:59', agentCreateDate: '2026/11/21 09:14:32' },
  { agentUserNo: 'U000318', userAgentName: '陳志明', agentDate: '2026/12/31 17:30:00', agentCreateDate: '2026/11/28 16:42:05' },
  { agentUserNo: 'U000427', userAgentName: '林冠宇', agentDate: '2027/01/15 23:59:59', agentCreateDate: '2026/12/01 10:03:18' },
]

const agents = ref<AgentRow[]>(initialAgents.map(agent => ({ ...agent, userNo: currentUserNo.value })))
const selectedAgentNo = ref('')
const mode = ref<'all' | 'one'>('all')
const pickerOpen = ref(false)
const confirmationOpen = ref(false)
const searchText = ref('')
const message = ref('選擇一位代理人取消，或取消目前使用者的全部代理設定。')
const messageTone = ref<'info' | 'success' | 'error'>('info')
const formError = ref('')
const lastAction = ref('')

const selectedAgent = computed(() => agents.value.find(agent => agent.agentUserNo === selectedAgentNo.value))
const filteredAgents = computed(() => {
  const keyword = searchText.value.trim().toLocaleLowerCase()
  if (!keyword) return agents.value
  return agents.value.filter(agent =>
    `${agent.agentUserNo} ${agent.userAgentName}`.toLocaleLowerCase().includes(keyword),
  )
})
const confirmationText = computed(() => mode.value === 'all'
  ? `將取消 ${currentUserNo.value} 目前的全部代理設定（DEV 清單 ${agents.value.length} 筆）。`
  : `將取消 ${currentUserNo.value} 指定的代理人 ${selectedAgentNo.value}。`)

function chooseAgent(agent: AgentRow) {
  selectedAgentNo.value = agent.agentUserNo
  mode.value = 'one'
  formError.value = ''
  pickerOpen.value = false
  message.value = `已選取代理人 ${agent.agentUserNo}；尚未取消。`
  messageTone.value = 'info'
}

function selectRow(agent: AgentRow) {
  selectedAgentNo.value = selectedAgentNo.value === agent.agentUserNo ? '' : agent.agentUserNo
  if (selectedAgentNo.value) mode.value = 'one'
  formError.value = ''
}

function requestDelete() {
  formError.value = ''
  if (mode.value === 'one' && !selectedAgentNo.value) {
    formError.value = '請先從代理清單選取一位代理人。'
    message.value = formError.value
    messageTone.value = 'error'
    return
  }
  confirmationOpen.value = true
}

function confirmDelete() {
  if (mode.value === 'all') {
    const removedCount = agents.value.length
    agents.value = []
    lastAction.value = `已在 DEV 記憶體模擬取消全部代理設定（${removedCount} 筆）。`
  } else {
    const removed = selectedAgent.value
    agents.value = agents.value.filter(agent => agent.agentUserNo !== selectedAgentNo.value)
    lastAction.value = removed
      ? `已在 DEV 記憶體模擬取消代理人 ${removed.agentUserNo}。`
      : `DEV 清單中找不到代理人 ${selectedAgentNo.value}。`
  }
  confirmationOpen.value = false
  selectedAgentNo.value = ''
  mode.value = 'all'
  formError.value = ''
  message.value = lastAction.value
  messageTone.value = 'success'
}

function cancelConfirmation() {
  confirmationOpen.value = false
}
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  agents.value = initialAgents.map((agent) => ({ ...agent, userNo: currentUserNo.value }))
  selectedAgentNo.value = ''; mode.value = 'all'; pickerOpen.value = false; confirmationOpen.value = false; searchText.value = ''
  message.value = '選擇一位代理人取消，或取消目前使用者的全部代理設定。'; messageTone.value = 'info'; formError.value = ''; lastAction.value = ''
}, { flush: 'sync' })
</script>

<template>
  <section class="agent-delete-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-heading">
      <div>
        <div class="eyebrow">USR / AGENT DELETE / UR302</div>
        <h1>取消使用者代理人</h1>
        <p>檢視目前登入者的代理設定，選擇取消單一代理或全部代理。</p>
      </div>
      <div class="heading-actions">
        <span class="dev-pill">DEV 合成資料</span>
        <button class="quiet-button" type="button" @click="emit('close')">關閉</button>
      </div>
    </header>

    <div class="context-strip">
      <span><b>目前使用者</b> {{ currentUserNo }}</span>
      <span><b>代理設定</b> {{ agents.length }} 筆</span>
      <span v-if="selectedAgent"><b>目前選取</b> {{ selectedAgent.agentUserNo }}／{{ selectedAgent.userAgentName }}</span>
      <span class="dev-state">{{ mode === 'all' ? '取消全部' : '取消單一代理' }}</span>
    </div>

    <div class="content-grid">
      <section class="agent-card">
        <div class="card-heading">
          <div>
            <span class="section-kicker">代理設定清單</span>
            <h2>目前代理人</h2>
          </div>
          <span class="small-note">清單從目前使用者載入</span>
        </div>

        <div class="mode-panel">
          <label class="mode-option" :class="{ 'is-active': mode === 'all' }">
            <input v-model="mode" type="radio" value="all">
            <span><b>取消全部代理設定</b><small>送出時只傳目前使用者，不傳 Agent。</small></span>
          </label>
          <label class="mode-option" :class="{ 'is-active': mode === 'one' }">
            <input v-model="mode" type="radio" value="one">
            <span><b>取消指定代理人</b><small>先從目前代理清單挑一位。</small></span>
          </label>
          <div class="pick-agent">
            <input class="text-input readonly-input" :value="selectedAgentNo" readonly placeholder="尚未選取代理人">
            <button class="secondary-button" type="button" @click="pickerOpen = true">選取代理人</button>
          </div>
        </div>

        <div class="table-wrap">
          <table>
            <thead>
              <tr><th aria-label="選取"></th><th>代理人 UserNo</th><th>代理人姓名</th><th>代理截止時間</th><th>建立時間</th></tr>
            </thead>
            <tbody>
              <tr v-for="agent in agents" :key="agent.agentUserNo" :class="{ selected: selectedAgentNo === agent.agentUserNo }" @click="selectRow(agent)">
                <td><input type="radio" name="agent-row" :checked="selectedAgentNo === agent.agentUserNo" :aria-label="`選取 ${agent.agentUserNo}`"></td>
                <td class="mono">{{ agent.agentUserNo }}</td>
                <td>{{ agent.userAgentName }}</td>
                <td class="date-cell">{{ agent.agentDate }}</td>
                <td class="date-cell">{{ agent.agentCreateDate }}</td>
              </tr>
              <tr v-if="!agents.length"><td colspan="5" class="empty-state">目前沒有代理設定。</td></tr>
            </tbody>
          </table>
        </div>

        <div v-if="formError" class="feedback error-feedback" role="alert">{{ formError }}</div>
        <div v-if="message" class="feedback" :class="messageTone === 'success' ? 'success-feedback' : messageTone === 'error' ? 'error-feedback' : 'info-feedback'" role="status">{{ message }}</div>

        <footer class="form-actions">
          <span class="small-note">確認後只更新本頁合成清單；不呼叫 API 或資料庫。</span>
          <button class="danger-button" type="button" @click="requestDelete">確認取消</button>
        </footer>
      </section>

      <aside class="source-card">
        <span class="section-kicker">來源行為</span>
        <h2>舊版表單規則</h2>
        <ul>
          <li>開啟時以目前 UserNo 查詢代理清單，預設勾選「全部取消」。</li>
          <li>可改選指定代理人；清單欄位含代理人、姓名、截止時間、建立時間。</li>
          <li>確認對話框接受後呼叫 DelUserAgent，成功會重新載入清單並留在表單。</li>
        </ul>
        <div class="source-note">
          全部取消時 Service 收到空 Agent；底層 Core 的刪除條件不可讀，家用端須確認空值會限定在登入者，並釐清單一代理是否會刪除多個 GroupType 關聯。
        </div>
        <button class="quiet-button close-button" type="button" @click="emit('close')">關閉功能</button>
      </aside>
    </div>

    <div v-if="pickerOpen" class="modal-backdrop" @click.self="pickerOpen = false">
      <section class="dialog-card picker-dialog" role="dialog" aria-modal="true" aria-labelledby="picker-title">
        <header class="dialog-heading">
          <div><span class="section-kicker">AGENT LOOKUP</span><h2 id="picker-title">選取要取消的代理人</h2></div>
          <button class="icon-button" type="button" aria-label="關閉" @click="pickerOpen = false">×</button>
        </header>
        <label class="field-label" for="agent-search">搜尋 UserNo 或姓名</label>
        <input id="agent-search" v-model="searchText" class="text-input" type="search" autofocus>
        <div class="lookup-list">
          <button v-for="agent in filteredAgents" :key="agent.agentUserNo" class="lookup-row" type="button" @click="chooseAgent(agent)">
            <span class="agent-avatar">{{ agent.userAgentName.slice(0, 1) }}</span>
            <span><b>{{ agent.agentUserNo }} · {{ agent.userAgentName }}</b><small>截止 {{ agent.agentDate }}</small></span>
          </button>
          <p v-if="!filteredAgents.length" class="empty-state">沒有符合的代理人。</p>
        </div>
      </section>
    </div>

    <div v-if="confirmationOpen" class="modal-backdrop" @click.self="cancelConfirmation">
      <section class="dialog-card confirm-dialog" role="alertdialog" aria-modal="true" aria-labelledby="confirm-title" aria-describedby="confirm-copy">
        <div class="confirm-icon">!</div>
        <span class="section-kicker">CONFIRM CANCELLATION</span>
        <h2 id="confirm-title">確認取消代理設定？</h2>
        <p id="confirm-copy">{{ confirmationText }}</p>
        <p class="confirm-note">此 DEV 動作只會修改畫面中的合成資料。</p>
        <footer class="dialog-actions">
          <button class="quiet-button" type="button" @click="cancelConfirmation">返回</button>
          <button class="danger-button" type="button" @click="confirmDelete">確認取消</button>
        </footer>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </section>
</template>

<style scoped>
.agent-delete-page { min-height: 100%; padding: 28px clamp(20px, 4vw, 54px) 40px; color: #24364a; background: #f4f7fb; }
.page-heading, .heading-actions, .context-strip, .card-heading, .pick-agent, .form-actions, .dialog-heading, .dialog-actions { display: flex; align-items: center; justify-content: space-between; gap: 14px; }
.page-heading { margin-bottom: 22px; }
.eyebrow, .section-kicker { color: #55718b; font-size: 11px; font-weight: 800; letter-spacing: .12em; }
h1, h2, p { margin: 0; }
h1 { margin-top: 7px; font-size: clamp(24px, 3vw, 32px); }
.page-heading p { margin-top: 7px; color: #708195; }
.dev-pill { padding: 6px 10px; border-radius: 999px; color: #22664c; background: #e4f4eb; font-size: 12px; font-weight: 700; }
.quiet-button, .secondary-button, .danger-button, .icon-button { border: 1px solid #cbd6e2; border-radius: 8px; padding: 9px 14px; color: #35506c; background: white; font: inherit; cursor: pointer; }
.danger-button { border-color: #b63e3e; color: white; background: #b63e3e; font-weight: 700; }
.context-strip { justify-content: flex-start; flex-wrap: wrap; padding: 13px 16px; border: 1px solid #dce5ef; border-radius: 12px; background: white; color: #657b91; font-size: 13px; }
.context-strip b { margin-right: 7px; color: #344c65; }
.dev-state { margin-left: auto; color: #a13c3c; font-weight: 700; }
.content-grid { display: grid; grid-template-columns: minmax(0, 1.6fr) minmax(270px, .78fr); gap: 18px; margin-top: 18px; align-items: start; }
.agent-card, .source-card { border: 1px solid #dce5ef; border-radius: 14px; background: white; box-shadow: 0 8px 24px #2132470a; }
.agent-card { padding: 24px; }
.source-card { padding: 22px; }
.card-heading { align-items: flex-start; margin-bottom: 17px; }
.card-heading h2, .source-card h2, .dialog-heading h2, .confirm-dialog h2 { margin-top: 5px; font-size: 18px; }
.small-note { color: #7d8c9c; font-size: 12px; }
.mode-panel { display: grid; grid-template-columns: 1fr 1fr; gap: 10px; margin-bottom: 17px; padding: 14px; border: 1px solid #e1e9f1; border-radius: 11px; background: #f9fbfd; }
.mode-option { display: flex; align-items: flex-start; gap: 9px; padding: 10px; border: 1px solid transparent; border-radius: 9px; cursor: pointer; }
.mode-option.is-active { border-color: #a7c6e5; background: #edf6ff; }
.mode-option input { margin-top: 2px; accent-color: #2b6ca6; }
.mode-option span { display: grid; gap: 4px; }
.mode-option b { color: #35506b; font-size: 13px; }
.mode-option small { color: #8291a0; font-size: 11px; line-height: 1.45; }
.pick-agent { grid-column: 1 / -1; justify-content: flex-start; }
.pick-agent .text-input { flex: 1; }
.text-input { width: 100%; min-width: 0; box-sizing: border-box; border: 1px solid #cbd7e4; border-radius: 8px; padding: 10px 12px; color: #24394e; background: white; font: inherit; }
.text-input:focus { outline: 3px solid #dcecff; border-color: #6699ca; }
.readonly-input { color: #697f94; background: #f3f6f9; }
.table-wrap { max-width: 100%; overflow: auto; border: 1px solid #e0e8f0; border-radius: 10px; }
table { width: 100%; border-collapse: collapse; font-size: 13px; white-space: nowrap; }
th { padding: 11px 12px; color: #61768c; background: #f4f7fa; font-size: 11px; font-weight: 800; text-align: left; }
td { padding: 12px; border-top: 1px solid #edf1f5; color: #42586e; }
tbody tr:not(:has(.empty-state)) { cursor: pointer; }
tbody tr:not(:has(.empty-state)):hover { background: #f7fbff; }
tbody tr.selected { background: #edf6ff; }
td input { accent-color: #2b6ca6; pointer-events: none; }
.mono { color: #3d6185; font-family: ui-monospace, SFMono-Regular, Consolas, monospace; font-weight: 700; }
.date-cell { color: #62778d; font-size: 12px; }
.empty-state { padding: 26px; color: #8a98a7; text-align: center; }
.feedback { margin-top: 14px; padding: 11px 13px; border-radius: 9px; font-size: 13px; line-height: 1.55; }
.error-feedback { color: #9b3434; background: #fff0ef; }
.success-feedback { color: #22664c; background: #eaf7ef; }
.info-feedback { color: #51697f; background: #eff5fa; }
.form-actions { margin-top: 19px; padding-top: 17px; border-top: 1px solid #e8eef4; }
.source-card h2 { margin-bottom: 16px; }
.source-card ul { display: grid; gap: 12px; margin: 0; padding-left: 19px; color: #5c7085; font-size: 13px; line-height: 1.55; }
.source-note { margin-top: 18px; padding: 13px; border-left: 3px solid #e0a44d; border-radius: 4px; color: #725a35; background: #fff8e9; font-size: 12px; line-height: 1.65; }
.close-button { margin-top: 18px; }
.modal-backdrop { position: fixed; z-index: 80; inset: 0; display: grid; place-items: center; padding: 20px; background: #15263a66; }
.dialog-card { width: min(540px, 100%); max-height: 88vh; overflow: auto; padding: 22px; border-radius: 16px; background: white; box-shadow: 0 24px 80px #10243d44; }
.dialog-heading { margin-bottom: 17px; }
.icon-button { width: 36px; height: 36px; padding: 0; font-size: 24px; line-height: 1; }
.field-label { display: block; margin-bottom: 8px; color: #425a72; font-size: 13px; font-weight: 700; }
.lookup-list { display: grid; gap: 5px; max-height: 340px; overflow: auto; margin-top: 12px; }
.lookup-row { display: flex; align-items: center; gap: 11px; border: 0; border-radius: 10px; padding: 11px; text-align: left; background: white; cursor: pointer; }
.lookup-row:hover { background: #f1f6fb; }
.lookup-row > span:nth-child(2) { display: grid; gap: 4px; }
.lookup-row small { color: #8292a1; font-size: 12px; }
.agent-avatar { display: grid; flex: 0 0 36px; height: 36px; place-items: center; border-radius: 50%; color: #2d6598; background: #e6f1fb; font-weight: 800; }
.confirm-dialog { width: min(430px, 100%); text-align: center; }
.confirm-icon { display: grid; width: 46px; height: 46px; place-items: center; margin: 0 auto 14px; border-radius: 50%; color: #a13c3c; background: #fff0ef; font-size: 24px; font-weight: 800; }
.confirm-dialog h2 { margin: 7px 0 11px; }
.confirm-dialog > p { color: #586d82; line-height: 1.6; }
.confirm-dialog .confirm-note { margin-top: 11px; color: #8795a2; font-size: 12px; }
.dialog-actions { justify-content: center; margin-top: 21px; }
@media (max-width: 900px) {
  .content-grid { grid-template-columns: 1fr; }
  .mode-panel { grid-template-columns: 1fr; }
  .pick-agent { grid-column: auto; }
}
@media (max-width: 650px) {
  .agent-delete-page { padding: 20px 14px 30px; }
  .page-heading, .form-actions { align-items: flex-start; flex-direction: column; }
  .heading-actions { width: 100%; justify-content: flex-end; }
  .card-heading { align-items: flex-start; flex-direction: column; }
  .pick-agent { align-items: stretch; flex-direction: column; }
  .pick-agent button { width: 100%; }
  .form-actions .danger-button { width: 100%; }
  .dev-state { margin-left: 0; }
}
</style>
