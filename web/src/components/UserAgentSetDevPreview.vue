<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type UserOption = {
  userNo: string
  userName: string
  department: string
}

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const currentUserNo = computed(() => props.currentUserNo?.trim() || 'DEMO01')
const demoUsers: UserOption[] = [
  { userNo: 'DEMO01', userName: '示範登入者', department: '資訊部' },
  { userNo: 'U000205', userName: '王怡婷', department: '生產一課' },
  { userNo: 'U000318', userName: '陳志明', department: '生產二課' },
  { userNo: 'U000427', userName: '林冠宇', department: '設備課' },
  { userNo: 'U000512', userName: '張雅雯', department: '品保課' },
]

function localDateKey(date: Date) {
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
}

const agentUserNo = ref('')
const endAgentDate = ref(`${localDateKey(new Date())}T23:59:59`)
const pickerOpen = ref(false)
const searchText = ref('')
const errorMessage = ref('')
const successMessage = ref('')
const completed = ref(false)

const userOptions = computed(() => {
  if (demoUsers.some(user => user.userNo === currentUserNo.value)) return demoUsers
  return [{ userNo: currentUserNo.value, userName: '目前登入者', department: '目前使用者' }, ...demoUsers]
})
const filteredUsers = computed(() => {
  const keyword = searchText.value.trim().toLocaleLowerCase()
  if (!keyword) return userOptions.value
  return userOptions.value.filter(user =>
    `${user.userNo} ${user.userName} ${user.department}`.toLocaleLowerCase().includes(keyword),
  )
})
const chosenUser = computed(() => userOptions.value.find(user => user.userNo === agentUserNo.value))

function openPicker() {
  searchText.value = ''
  pickerOpen.value = true
}

function chooseUser(user: UserOption) {
  agentUserNo.value = user.userNo
  pickerOpen.value = false
  errorMessage.value = ''
}

function submit() {
  if (!usesDevelopmentPreview.value) return
  errorMessage.value = ''
  successMessage.value = ''

  if (!agentUserNo.value) {
    errorMessage.value = '請輸入代理人 UserNo。'
    return
  }
  if (!endAgentDate.value || endAgentDate.value.slice(0, 10) < localDateKey(new Date())) {
    errorMessage.value = '代理結束日期不可早於今天。'
    return
  }
  if (agentUserNo.value === currentUserNo.value) {
    errorMessage.value = '代理人不可與目前使用者相同。'
    return
  }

  completed.value = true
  successMessage.value = `DEV 已模擬將 ${currentUserNo.value} 的代理人設為 ${agentUserNo.value}，有效至 ${endAgentDate.value.replace('T', ' ')}。`
}
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  agentUserNo.value = ''; endAgentDate.value = `${localDateKey(new Date())}T23:59:59`; pickerOpen.value = false; searchText.value = ''
  errorMessage.value = ''; successMessage.value = ''; completed.value = false
}, { flush: 'sync' })
</script>

<template>
  <section class="agent-set-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-heading">
      <div>
        <div class="eyebrow">USR / AGENT SET / UR301</div>
        <h1>使用者代理人設定</h1>
        <p>設定目前使用者的代理人與代理截止時間。</p>
      </div>
      <div class="heading-actions">
        <span class="dev-pill">DEV 合成資料</span>
        <button class="quiet-button" type="button" @click="emit('close')">關閉</button>
      </div>
    </header>

    <div class="context-strip">
      <span><b>目前使用者</b> {{ currentUserNo }}</span>
      <span><b>代理人候選</b> {{ userOptions.length }} 位啟用示範使用者</span>
      <span v-if="completed" class="saved-label">已模擬完成</span>
      <span v-else class="saved-label">尚未送出</span>
    </div>

    <div class="content-grid">
      <form class="agent-card" @submit.prevent="submit">
        <div class="card-title">
          <div>
            <span class="section-kicker">代理設定</span>
            <h2>代理人與有效期限</h2>
          </div>
          <span class="small-note">結束時間預設今天 23:59:59</span>
        </div>

        <fieldset :disabled="completed">
          <label class="field-label" for="current-user">目前使用者 UserNo</label>
          <input id="current-user" class="text-input readonly-input" :value="currentUserNo" readonly>

          <label class="field-label" for="agent-user">代理人 UserNo</label>
          <div class="input-with-button">
            <input
              id="agent-user"
              v-model="agentUserNo"
              class="text-input"
              type="text"
              maxlength="10"
              autocomplete="off"
              placeholder="輸入 UserNo，或從清單挑選"
              @input="errorMessage = ''"
            >
            <button class="secondary-button" type="button" @click="openPicker">查詢</button>
          </div>
          <p class="field-hint">可手動輸入，查詢清單依舊版載入的啟用使用者合成資料呈現。</p>

          <label class="field-label" for="agent-expiry">代理結束時間</label>
          <input
            id="agent-expiry"
            v-model="endAgentDate"
            class="text-input date-input"
            type="datetime-local"
            step="1"
            @input="errorMessage = ''"
          >
          <p class="field-hint">舊表單只檢查日期不可早於今天；同一天較早的時間仍可送出。</p>
        </fieldset>

        <div v-if="chosenUser && !completed" class="selected-user">
          <span class="avatar">{{ chosenUser.userName.slice(0, 1) }}</span>
          <span><b>{{ chosenUser.userName }}</b><small>{{ chosenUser.department }} · {{ chosenUser.userNo }}</small></span>
          <span class="active-tag">啟用</span>
        </div>

        <div v-if="errorMessage" class="feedback error-feedback" role="alert">{{ errorMessage }}</div>
        <div v-if="successMessage" class="feedback success-feedback" role="status">{{ successMessage }}</div>

        <footer class="form-actions">
          <span class="small-note">只在此頁記憶體模擬；不會寫入服務或資料庫。</span>
          <button class="primary-button" type="submit" :disabled="completed">{{ completed ? '已完成' : '確認設定' }}</button>
        </footer>
      </form>

      <aside class="source-card">
        <span class="section-kicker">來源行為</span>
        <h2>舊版表單檢查</h2>
        <ul>
          <li>目前使用者固定為登入者，唯讀顯示。</li>
          <li>代理人 UserNo 最長 10 字，可手動輸入或從清單選擇。</li>
          <li>截止日期不可早於今天，且不得代理自己。</li>
          <li>成功後呼叫 SetUserAgent 並關閉表單。</li>
        </ul>
        <div class="source-note">
          標準 Service 只檢查被代理人有效與自我代理；代理人存在性、截止時間政策及底層寫入規則須由缺少的 Core 實作確認。
        </div>
        <button class="quiet-button close-button" type="button" @click="emit('close')">關閉功能</button>
      </aside>
    </div>

    <div v-if="pickerOpen" class="modal-backdrop" @click.self="pickerOpen = false">
      <section class="picker-dialog" role="dialog" aria-modal="true" aria-labelledby="picker-title">
        <header class="picker-heading">
          <div>
            <span class="section-kicker">USER LOOKUP</span>
            <h2 id="picker-title">選取代理人</h2>
          </div>
          <button class="icon-button" type="button" aria-label="關閉" @click="pickerOpen = false">×</button>
        </header>
        <label class="search-label" for="agent-search">搜尋 UserNo、姓名或部門</label>
        <input id="agent-search" v-model="searchText" class="text-input" type="search" autofocus>
        <div class="user-list">
          <button v-for="user in filteredUsers" :key="user.userNo" class="user-option" type="button" @click="chooseUser(user)">
            <span class="avatar">{{ user.userName.slice(0, 1) }}</span>
            <span class="user-copy"><b>{{ user.userName }}</b><small>{{ user.userNo }} · {{ user.department }}</small></span>
            <span class="active-tag">啟用</span>
          </button>
          <p v-if="!filteredUsers.length" class="empty-state">沒有符合的合成使用者。</p>
        </div>
        <footer class="picker-footer">
          <span class="small-note">清單來自 LoadUserSecurity 的 DEV 合成回應。</span>
          <button class="quiet-button" type="button" @click="pickerOpen = false">取消</button>
        </footer>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </section>
</template>

<style scoped>
.agent-set-page { min-height: 100%; padding: 28px clamp(20px, 4vw, 54px) 40px; color: #213247; background: #f4f7fb; }
.page-heading, .heading-actions, .context-strip, .card-title, .input-with-button, .form-actions, .picker-heading, .picker-footer { display: flex; align-items: center; justify-content: space-between; gap: 16px; }
.page-heading { margin-bottom: 22px; }
.eyebrow, .section-kicker { color: #54718f; font-size: 11px; font-weight: 800; letter-spacing: .12em; }
h1, h2, p { margin: 0; }
h1 { margin-top: 7px; font-size: clamp(24px, 3vw, 32px); }
.page-heading p { margin-top: 7px; color: #6f8093; }
.heading-actions { flex-shrink: 0; }
.dev-pill, .active-tag { padding: 6px 10px; border-radius: 999px; color: #22664c; background: #e4f4eb; font-size: 12px; font-weight: 700; }
.quiet-button, .secondary-button, .primary-button, .icon-button { border: 1px solid #cbd6e2; border-radius: 8px; padding: 9px 14px; color: #35506c; background: white; font: inherit; cursor: pointer; }
.primary-button { border-color: #2563a6; color: white; background: #2563a6; font-weight: 700; }
.primary-button:disabled { opacity: .55; cursor: default; }
.context-strip { justify-content: flex-start; flex-wrap: wrap; padding: 13px 16px; border: 1px solid #dce5ef; border-radius: 12px; background: white; color: #667b90; font-size: 13px; }
.context-strip b { margin-right: 7px; color: #344c65; }
.saved-label { margin-left: auto; color: #27805a; font-weight: 700; }
.content-grid { display: grid; grid-template-columns: minmax(0, 1.45fr) minmax(270px, .8fr); gap: 18px; margin-top: 18px; align-items: start; }
.agent-card, .source-card { border: 1px solid #dce5ef; border-radius: 14px; background: white; box-shadow: 0 8px 24px #2132470a; }
.agent-card { padding: 24px; }
.source-card { padding: 22px; }
.card-title { align-items: flex-start; margin-bottom: 22px; }
.card-title h2, .source-card h2, .picker-heading h2 { margin-top: 5px; font-size: 18px; }
.small-note { color: #7b8b9c; font-size: 12px; }
fieldset { display: grid; gap: 9px; margin: 0; padding: 0; border: 0; }
fieldset:disabled { opacity: .65; }
.field-label, .search-label { margin-top: 6px; color: #425a72; font-size: 13px; font-weight: 700; }
.text-input { width: 100%; min-width: 0; box-sizing: border-box; border: 1px solid #cbd7e4; border-radius: 8px; padding: 11px 12px; color: #23384e; background: white; font: inherit; }
.text-input:focus { outline: 3px solid #dcecff; border-color: #6699ca; }
.readonly-input { color: #667b90; background: #f4f7fa; }
.input-with-button { justify-content: flex-start; }
.input-with-button .text-input { flex: 1; }
.field-hint { color: #8292a1; font-size: 12px; }
.selected-user { display: flex; align-items: center; gap: 11px; margin-top: 17px; padding: 12px; border: 1px solid #e2eaf2; border-radius: 10px; background: #f9fbfd; }
.selected-user > span:nth-child(2), .user-copy { display: grid; gap: 3px; }
.selected-user small, .user-copy small { color: #8292a1; font-size: 12px; }
.selected-user .active-tag { margin-left: auto; }
.avatar { display: grid; width: 36px; height: 36px; place-items: center; border-radius: 50%; color: #2d6598; background: #e6f1fb; font-weight: 800; }
.feedback { margin-top: 16px; padding: 12px 14px; border-radius: 9px; font-size: 13px; line-height: 1.6; }
.error-feedback { color: #9b3434; background: #fff0ef; }
.success-feedback { color: #22664c; background: #eaf7ef; }
.form-actions { margin-top: 24px; padding-top: 18px; border-top: 1px solid #e8eef4; }
.source-card h2 { margin-bottom: 16px; }
.source-card ul { display: grid; gap: 12px; margin: 0; padding-left: 19px; color: #5c7085; font-size: 13px; line-height: 1.55; }
.source-note { margin-top: 18px; padding: 13px; border-left: 3px solid #e0a44d; border-radius: 4px; color: #725a35; background: #fff8e9; font-size: 12px; line-height: 1.65; }
.close-button { margin-top: 18px; }
.modal-backdrop { position: fixed; z-index: 80; inset: 0; display: grid; place-items: center; padding: 20px; background: #15263a66; }
.picker-dialog { width: min(520px, 100%); max-height: min(700px, 90vh); overflow: auto; padding: 22px; border-radius: 16px; background: white; box-shadow: 0 24px 80px #10243d44; }
.picker-heading { margin-bottom: 18px; }
.icon-button { width: 36px; height: 36px; padding: 0; font-size: 24px; line-height: 1; }
.search-label { display: block; margin: 0 0 8px; }
.user-list { display: grid; gap: 6px; max-height: 340px; overflow: auto; margin-top: 12px; }
.user-option { display: flex; align-items: center; gap: 11px; border: 0; border-radius: 10px; padding: 10px; text-align: left; background: white; cursor: pointer; }
.user-option:hover { background: #f1f6fb; }
.user-copy { flex: 1; }
.empty-state { padding: 22px; color: #8292a1; text-align: center; }
.picker-footer { margin-top: 16px; padding-top: 14px; border-top: 1px solid #e8eef4; }
@media (max-width: 760px) {
  .agent-set-page { padding: 20px 14px 30px; }
  .page-heading, .form-actions { align-items: flex-start; flex-direction: column; }
  .heading-actions { width: 100%; justify-content: flex-end; }
  .content-grid { grid-template-columns: 1fr; }
  .card-title { align-items: flex-start; flex-direction: column; }
  .saved-label { margin-left: 0; }
  .date-input { font-size: 13px; }
}
</style>
