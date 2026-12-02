<script setup lang="ts">
import { computed, onBeforeUnmount, reactive, ref, watch } from 'vue'

type Group = 'system' | 'privilege' | 'smtp' | 'sms' | 'password'
type Rule = { id: string; label: string; enabled: boolean; value: string }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const initialState = {
  system: {
    siteNo: 'TAOYUAN-01', issueWeb: 'https://mes.example.invalid/issue', enterpriseNo: 'YMES-DEV',
    allowExecuteLot: true, allowLotProductChange: '1',
    dynamic: [
      { parameterNo: 'SysMode', value: 'MES' },
      { parameterNo: 'AllowCalculateResource', value: '1' },
      { parameterNo: 'SelectAllAreaEqp', value: '0' },
      { parameterNo: 'WipEqpLockedLot', value: '1' },
    ],
  },
  privileges: [
    { parameterNo: 'SYSPriv', label: 'SYS 管理權限', enabled: true, visible: true },
    { parameterNo: 'OPPriv', label: 'OP 權限', enabled: true, visible: true },
    { parameterNo: 'PSPriv', label: 'PS 權限', enabled: false, visible: true },
    { parameterNo: 'ProductPriv', label: '產品權限', enabled: false, visible: true },
    { parameterNo: 'SITEPriv', label: '廠區權限', enabled: false, visible: true },
    { parameterNo: 'AreaPriv', label: '區域過帳權限', enabled: false, visible: true },
    { parameterNo: 'SPCOPPriv', label: 'SPC OP 權限', enabled: true, visible: true },
    { parameterNo: 'ACCStatePriv', label: 'ACC 權限', enabled: false, visible: true },
  ],
  smtp: {
    userNo: 'MES-NOTIFY', server: 'mail.example.invalid', port: '587', systemEmail: 'mes@example.invalid',
    alias: 'YMES DEV', mode: '1', passwordConfigured: true, passwordInput: '', testAddress: '',
  },
  sms: { server: 'sms.example.invalid', user: 'DEV-SMS', passwordConfigured: true, passwordInput: '', testRecipients: '' },
  passwordRules: [
    { id: 'DateFeq', label: '每隔 N 天需要換一次密碼', enabled: false, value: '' },
    { id: 'WrongNum', label: '禁止連續 N 次密碼輸入錯誤', enabled: true, value: '3' },
    { id: 'NeedWords', label: '密碼至少要有 N 個字元', enabled: true, value: '6' },
    { id: 'EnglishWords', label: '至少含 N 個英文字母', enabled: false, value: '' },
    { id: 'FiguresWords', label: '至少含 N 個阿拉伯數字', enabled: false, value: '' },
    { id: 'Differents', label: '新舊密碼需有 N 個字元不同', enabled: false, value: '' },
    { id: 'IDPSW', label: '密碼不可與帳號相同', enabled: true, value: '' },
    { id: 'SameWords', label: '密碼同一字元可出現 N 次', enabled: false, value: '' },
    { id: 'LimitString', label: '密碼中不可出現下列字串（逗點分隔）', enabled: false, value: '' },
  ] as Rule[],
}

const form = reactive(structuredClone(initialState))
const activeTab = ref<Group>('system')
const dirty = reactive<Record<Group, boolean>>({ system: false, privilege: false, smtp: false, sms: false, password: false })
const notice = ref('僅載入 DEV 合成設定；不會連線、儲存系統參數或傳送郵件／簡訊。')
const audit = ref<string[]>([])
const tabs: { id: Group; label: string; hint: string }[] = [
  { id: 'system', label: 'System Info', hint: '站台、企業識別與可見系統設定' },
  { id: 'privilege', label: 'Privilege', hint: '各子系統的功能權限旗標' },
  { id: 'smtp', label: 'SMTP Info', hint: '郵件伺服器與測試收件者' },
  { id: 'sms', label: 'SMS', hint: 'Hinet HiAir 服務與測試門號' },
  { id: 'password', label: 'Password Rule', hint: '密碼規則及預設組合' },
]

const dirtyGroups = computed(() => tabs.filter(tab => dirty[tab.id]).map(tab => tab.id))
const hasChanges = computed(() => dirtyGroups.value.length > 0)
const passwordRuleCount = computed(() => form.passwordRules.filter(rule => rule.enabled).length)

function markDirty(group: Group) { dirty[group] = true }
function updateRule(rule: Rule, enabled: boolean) {
  rule.enabled = enabled
  if (!enabled) rule.value = ''
  markDirty('password')
}
function handleRuleChange(rule: Rule, event: Event) {
  const target = event.target
  if (target instanceof HTMLInputElement) updateRule(rule, target.checked)
}

function validate(): string {
  if (!form.system.siteNo.trim()) return 'Site No 為必填。'
  if (!form.system.enterpriseNo.trim()) return 'Enterprise No 為必填。'
  if (!form.smtp.alias.trim()) return 'SMTP Alias 為必填。'
  if (!form.smtp.server.trim()) return 'SMTP Server 為必填。'
  if (!form.smtp.port.trim() || !/^\d+$/.test(form.smtp.port.trim())) return 'SMTP Port 為必填數字。'
  if (!form.smtp.systemEmail.trim()) return 'SYS EMail 為必填。'
  for (const rule of form.passwordRules) {
    if (rule.enabled && rule.id !== 'IDPSW' && !rule.value.trim()) return `${rule.label}：啟用時必須輸入設定值。`
    if (rule.enabled && rule.id === 'LimitString' && rule.value.split(',').some(part => !part.trim())) return 'LimitString 每個逗號前後都必須有內容。'
  }
  return ''
}

function persist(closeAfterSave: boolean) {
  const error = validate()
  if (error) { notice.value = error; return }
  if (!hasChanges.value) {
    notice.value = '目前沒有尚未套用的 DEV 變更；WinForms Confirm 在沒有變更時不會關閉視窗。'
    return
  }

  const changed = [...dirtyGroups.value]
  const names = changed.map(group => tabs.find(tab => tab.id === group)?.label ?? group)
  const timestamp = new Date().toLocaleString('zh-TW', { hour12: false })
  audit.value = [`${timestamp} · ${names.join('、')} · DEV fixture 已套用`, ...audit.value].slice(0, 5)
  if (changed.includes('password')) {
    // Legacy flow deletes non-Default PasswordRule rows, then batch inserts the enabled rules.
    // The preview only changes its local fixture and keeps the protected Default row implicit.
    notice.value = `已在本頁模擬套用 ${names.join('、')}；密碼規則採整組重建示意，未呼叫 Service。`
  } else {
    notice.value = `已在本頁模擬套用 ${names.join('、')}；資料只留在 DEV fixture。`
  }
  if (changed.includes('smtp')) {
    if (!form.smtp.userNo.trim()) form.smtp.userNo = 'N/A'
    if (form.smtp.passwordInput) form.smtp.passwordConfigured = true
  }
  if (changed.includes('sms')) {
    if (!form.sms.server.trim()) form.sms.server = 'N/A'
    if (!form.sms.user.trim()) form.sms.user = 'N/A'
    if (form.sms.passwordInput) form.sms.passwordConfigured = true
  }
  for (const group of changed) dirty[group] = false
  form.smtp.passwordInput = ''
  form.sms.passwordInput = ''
  if (closeAfterSave) emit('close')
}

function applyDefaults() {
  const defaults: Record<string, string> = { WrongNum: '3', NeedWords: '6' }
  for (const rule of form.passwordRules) {
    rule.enabled = rule.id in defaults || rule.id === 'IDPSW'
    rule.value = defaults[rule.id] ?? ''
  }
  markDirty('password')
  notice.value = '已載入 WinForms Default 組合：錯誤 3 次鎖定、至少 6 字元、不可與帳號相同；尚未套用。'
}

function resetPreview() {
  Object.assign(form, structuredClone(initialState))
  for (const tab of tabs) dirty[tab.id] = false
  audit.value = []
  notice.value = '已還原 DEV 合成設定。'
}

function testEmail() {
  if (!form.smtp.testAddress.trim()) { notice.value = '請輸入測試收件者；此處只會顯示本機模擬結果。'; return }
  const pending = dirty.smtp ? ' SMTP 尚有未套用變更。' : ''
  notice.value = `DEV 模擬：郵件測試已排入 ${form.smtp.testAddress.trim()}（未送出）。${pending}`
}

function testSms() {
  const recipients = form.sms.testRecipients.split(',').map(value => value.trim()).filter(Boolean)
  if (!recipients.length) { notice.value = '請輸入一個或多個測試門號；此處只會顯示本機模擬結果。'; return }
  const pending = dirty.sms ? ' SMS 尚有未套用變更。' : ''
  notice.value = `DEV 模擬：簡訊測試對象 ${recipients.length} 個（未送出）。${pending}`
}
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  resetPreview(); activeTab.value = 'system'; form.smtp.passwordInput = ''; form.sms.passwordInput = ''
  notice.value = '僅載入 DEV 合成設定；不會連線、儲存系統參數或傳送郵件／簡訊。'
}, { flush: 'sync' })
onBeforeUnmount(() => { form.smtp.passwordInput = ''; form.sms.passwordInput = '' })
</script>

<template>
  <section class="parameter-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-heading">
      <div><div class="eyebrow">SYS / SYS PARAMETER / SS201</div><h1>系統參數</h1><p>集中檢視 System Info、權限、郵件／簡訊服務與密碼規則。</p></div>
      <div class="heading-actions"><span class="dev-pill">DEV 合成資料</span><button class="quiet-button" type="button" @click="emit('close')">關閉</button></div>
    </header>

    <section class="work-card">
      <div class="tab-strip" role="tablist" aria-label="系統參數分類">
        <button v-for="tab in tabs" :key="tab.id" class="tab-button" :class="{ active: activeTab === tab.id }" type="button" role="tab" :aria-selected="activeTab === tab.id" @click="activeTab = tab.id">
          {{ tab.label }}<span v-if="dirty[tab.id]" class="dirty-dot" aria-label="未套用"></span>
        </button>
      </div>

      <div v-if="activeTab === 'system'" class="tab-content">
        <div class="section-heading"><div><span class="section-kicker">SYSTEM INFO</span><h2>站台與一般設定</h2></div><span class="subtle">儲存時只提交有變更的分類</span></div>
        <div class="form-grid three-columns">
          <label class="field-label">Site No<input v-model="form.system.siteNo" class="text-input" autocomplete="off" @input="markDirty('system')"></label>
          <label class="field-label">Enterprise No<input v-model="form.system.enterpriseNo" class="text-input" autocomplete="off" @input="markDirty('system')"></label>
          <label class="field-label">Issue Web URL<input v-model="form.system.issueWeb" class="text-input" autocomplete="off" @input="markDirty('system')"></label>
          <label class="field-label">AllowLotProductChange<select v-model="form.system.allowLotProductChange" class="text-input" @change="markDirty('system')"><option value="0">0 · 否（DEV 選項）</option><option value="1">1 · 是（DEV 選項）</option><option value="2">2 · 依流程限制（DEV 選項）</option></select></label>
          <fieldset class="choice-field"><legend>AllowExecuteLot</legend><label><input v-model="form.system.allowExecuteLot" type="radio" :value="true" @change="markDirty('system')"> Yes</label><label><input v-model="form.system.allowExecuteLot" type="radio" :value="false" @change="markDirty('system')"> No</label></fieldset>
        </div>
        <div class="subsection-heading"><div><h3>可見的 SystemInfo 參數</h3><p>WinForms 將 ParameterVisable = 1 的其他列放入可編輯 Grid。</p></div><span class="count-pill">{{ form.system.dynamic.length }} 筆</span></div>
        <div class="table-wrap"><table><thead><tr><th>ParameterNo</th><th>ParameterValue</th><th>ParameterType</th><th>ParameterVisable</th></tr></thead><tbody><tr v-for="row in form.system.dynamic" :key="row.parameterNo"><td class="mono">{{ row.parameterNo }}</td><td><input v-model="row.value" class="table-input" :aria-label="`${row.parameterNo} 值`" @input="markDirty('system')"></td><td>SysInfo</td><td><span class="state-tag">1 · 顯示</span></td></tr></tbody></table></div>
      </div>

      <div v-else-if="activeTab === 'privilege'" class="tab-content">
        <div class="section-heading"><div><span class="section-kicker">PRIVTYPE</span><h2>子系統權限旗標</h2></div><span class="subtle">可見項目由載入的 ParameterNo 決定</span></div>
        <div class="privilege-grid"><label v-for="item in form.privileges.filter(item => item.visible)" :key="item.parameterNo" class="privilege-card"><span><strong>{{ item.label }}</strong><small class="mono">{{ item.parameterNo }}</small></span><input v-model="item.enabled" type="checkbox" @change="markDirty('privilege')"></label></div>
        <p class="scope-note">舊 Form 在未載入任何 PrivType 時會移除此頁籤；Product／Site／Area／ACC 權限只在有對應參數列時顯示。</p>
      </div>

      <div v-else-if="activeTab === 'smtp'" class="tab-content">
        <div class="section-heading"><div><span class="section-kicker">SMTP INFO</span><h2>郵件服務設定</h2></div><span class="security-tag">密碼不顯示</span></div>
        <div class="form-grid three-columns">
          <label class="field-label">UserNo<input v-model="form.smtp.userNo" class="text-input" @input="markDirty('smtp')"></label>
          <label class="field-label">SMTP Server<input v-model="form.smtp.server" class="text-input" @input="markDirty('smtp')"></label>
          <label class="field-label">SMTP Port<input v-model="form.smtp.port" class="text-input" inputmode="numeric" @input="markDirty('smtp')"></label>
          <label class="field-label">SYS EMail<input v-model="form.smtp.systemEmail" class="text-input" type="email" @input="markDirty('smtp')"></label>
          <label class="field-label">SMTP Alias<input v-model="form.smtp.alias" class="text-input" @input="markDirty('smtp')"></label>
          <label class="field-label">Encryption Mode<select v-model="form.smtp.mode" class="text-input" @change="markDirty('smtp')"><option value="0">0 · DEV</option><option value="1">1 · DEV</option></select></label>
          <div class="field-label secret-field"><span>Password</span><span v-if="form.smtp.passwordConfigured && !form.smtp.passwordInput" class="secret-state">已設定（值不提供）</span><input v-model="form.smtp.passwordInput" class="text-input" type="password" autocomplete="new-password" placeholder="只有要更換時才輸入" @input="markDirty('smtp')"><small>合成資料；不讀取、不保存真實密碼。</small></div>
        </div>
        <div class="test-panel"><div><strong>Send Email Test</strong><p>WinForms 會呼叫郵件 Service；此 DEV 預覽只模擬提示。</p></div><div class="test-controls"><input v-model="form.smtp.testAddress" class="text-input" type="email" placeholder="test@example.invalid" aria-label="測試收件者"><button class="secondary-button" type="button" @click="testEmail">模擬 Test</button></div></div>
      </div>

      <div v-else-if="activeTab === 'sms'" class="tab-content">
        <div class="section-heading"><div><span class="section-kicker">HINET HIAIR</span><h2>簡訊服務設定</h2></div><span class="security-tag">密碼不顯示</span></div>
        <div class="form-grid three-columns">
          <label class="field-label">HiAir Server<input v-model="form.sms.server" class="text-input" @input="markDirty('sms')"></label>
          <label class="field-label">HiAir User<input v-model="form.sms.user" class="text-input" @input="markDirty('sms')"></label>
          <div class="field-label secret-field"><span>HiAir Password</span><span v-if="form.sms.passwordConfigured && !form.sms.passwordInput" class="secret-state">已設定（值不提供）</span><input v-model="form.sms.passwordInput" class="text-input" type="password" autocomplete="new-password" placeholder="只有要更換時才輸入" @input="markDirty('sms')"><small>合成資料；不讀取、不保存真實密碼。</small></div>
        </div>
        <div class="test-panel"><div><strong>Send SMS Test</strong><p>可輸入逗號分隔多個門號；此 DEV 預覽不會送出簡訊。</p></div><div class="test-controls"><input v-model="form.sms.testRecipients" class="text-input" placeholder="09xxxxxxxx, 09yyyyyyyy" aria-label="測試門號"><button class="secondary-button" type="button" @click="testSms">模擬 Test</button></div></div>
      </div>

      <div v-else class="tab-content">
        <div class="section-heading"><div><span class="section-kicker">PASSWORD RULE</span><h2>密碼規則</h2></div><span class="count-pill">已啟用 {{ passwordRuleCount }} 項</span></div>
        <div class="rule-grid"><label v-for="rule in form.passwordRules" :key="rule.id" class="rule-card" :class="{ enabled: rule.enabled }"><span class="rule-toggle"><input :checked="rule.enabled" type="checkbox" @change="handleRuleChange(rule, $event)"><span>{{ rule.label }}</span></span><input v-if="rule.id !== 'IDPSW'" v-model="rule.value" class="text-input rule-value" :disabled="!rule.enabled" :placeholder="rule.id === 'LimitString' ? '例：user,company' : '輸入數值'" :aria-label="`${rule.label}設定值`" @input="markDirty('password')"><span v-else class="rule-value-note">啟用時寫入值 1</span></label></div>
        <div class="password-footer"><p class="scope-note">停用規則會清空本頁值。舊 Core 先刪除非 Default 的 PasswordRule，再批次重建啟用項目。</p><button class="secondary-button" type="button" @click="applyDefaults">Default</button></div>
      </div>

      <div class="feedback" role="status"><span>{{ notice }}</span><span v-if="hasChanges" class="pending-pill">未套用：{{ dirtyGroups.length }} 分類</span></div>
      <div class="audit-strip"><span><strong>DEV audit</strong> · 最近套用記錄</span><ul v-if="audit.length"><li v-for="entry in audit" :key="entry">{{ entry }}</li></ul><span v-else class="subtle">尚無</span></div>
      <footer class="footer-actions"><span>僅本頁狀態 · 不連 Service／資料庫／郵件或 SMS provider</span><div><button class="quiet-button" type="button" @click="resetPreview">還原 DEV 假資料</button><button class="secondary-button" type="button" :disabled="!hasChanges" @click="persist(false)">Apply</button><button class="primary-button" type="button" @click="persist(true)">Confirm</button></div></footer>
    </section>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </section>
</template>

<style scoped>
.parameter-page { min-height: 100%; padding: 28px clamp(18px, 3vw, 42px) 40px; color: #25384c; background: #f4f7fb; }
.page-heading, .heading-actions, .section-heading, .subsection-heading, .footer-actions, .footer-actions > div, .test-panel, .test-controls, .password-footer, .audit-strip { display: flex; align-items: center; justify-content: space-between; gap: 14px; }
.page-heading { margin-bottom: 20px; }.eyebrow, .section-kicker { color: #5b748d; font-size: 11px; font-weight: 800; letter-spacing: .12em; }h1, h2, h3, p { margin: 0; }h1 { margin-top: 7px; font-size: clamp(24px, 3vw, 32px); }h2 { margin-top: 5px; font-size: 19px; }h3 { font-size: 14px; }.page-heading p, .subsection-heading p { margin-top: 6px; color: #738396; font-size: 12px; }
.dev-pill, .count-pill, .state-tag, .security-tag, .pending-pill { padding: 6px 10px; border-radius: 999px; color: #22664c; background: #e4f4eb; font-size: 11px; font-weight: 700; white-space: nowrap; }.security-tag { color: #58677b; background: #edf1f6; }.pending-pill { color: #8c5b16; background: #fff2d8; }.work-card { overflow: hidden; border: 1px solid #dce5ef; border-radius: 14px; background: white; box-shadow: 0 8px 24px #2132470a; }
.tab-strip { display: flex; gap: 4px; overflow-x: auto; padding: 12px 16px 0; border-bottom: 1px solid #e3eaf1; background: #fbfcfe; }.tab-button { position: relative; padding: 12px 16px; border: 0; border-bottom: 2px solid transparent; color: #738396; background: transparent; font: inherit; font-size: 12px; font-weight: 700; white-space: nowrap; cursor: pointer; }.tab-button.active { border-bottom-color: #22699f; color: #22699f; }.dirty-dot { display: inline-block; width: 7px; height: 7px; margin-left: 7px; border-radius: 50%; background: #d28a23; vertical-align: middle; }.tab-content { min-height: 420px; padding: 22px; }.section-heading { margin-bottom: 20px; }.subtle { color: #7e8c9b; font-size: 11px; }.form-grid { display: grid; gap: 14px; }.three-columns { grid-template-columns: repeat(3, minmax(0, 1fr)); }.field-label { display: grid; align-content: start; gap: 7px; color: #50667d; font-size: 12px; font-weight: 700; }.text-input, .table-input { width: 100%; min-width: 0; box-sizing: border-box; border: 1px solid #cbd6e2; border-radius: 7px; padding: 9px 10px; color: #263d54; background: white; font: inherit; font-weight: 400; }.text-input:disabled { color: #9ba6b1; background: #f4f6f8; }.choice-field { display: flex; align-items: center; gap: 16px; min-width: 0; margin: 0; border: 1px solid #dce5ef; border-radius: 8px; padding: 10px 12px; color: #50667d; font-size: 12px; }.choice-field legend { padding: 0 4px; font-weight: 700; }.choice-field label { display: inline-flex; align-items: center; gap: 5px; }.subsection-heading { margin: 28px 0 12px; }.table-wrap { overflow: auto; border: 1px solid #e3eaf1; border-radius: 8px; }table { width: 100%; border-collapse: collapse; font-size: 12px; }th, td { padding: 9px 10px; border-bottom: 1px solid #eaf0f5; text-align: left; }th { color: #526b84; background: #f7f9fc; font-size: 11px; }tr:last-child td { border-bottom: 0; }.mono { font-family: Consolas, 'SFMono-Regular', monospace; }.state-tag { padding: 4px 8px; }
.privilege-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 10px; }.privilege-card, .rule-card { display: flex; align-items: center; justify-content: space-between; gap: 16px; border: 1px solid #e1e8ef; border-radius: 9px; padding: 14px; background: #fbfcfe; }.privilege-card span { display: grid; gap: 5px; }.privilege-card strong { font-size: 13px; }.privilege-card small { color: #8492a1; }.scope-note { margin-top: 14px; color: #748497; font-size: 11px; line-height: 1.6; }
.secret-field { position: relative; }.secret-state { color: #46745e; font-size: 11px; }.secret-field small { color: #8492a1; font-size: 10px; font-weight: 400; }.test-panel { margin-top: 24px; border: 1px solid #e3eaf1; border-radius: 9px; padding: 14px; background: #f9fbfd; }.test-panel strong { font-size: 12px; }.test-panel p { margin-top: 5px; color: #78899a; font-size: 11px; }.test-controls { flex: 0 1 450px; }.test-controls .text-input { flex: 1; }.quiet-button, .secondary-button, .primary-button { border: 1px solid #cbd6e2; border-radius: 8px; padding: 9px 13px; color: #36506a; background: white; font: inherit; font-size: 12px; cursor: pointer; white-space: nowrap; }.primary-button { border-color: #22699f; color: white; background: #22699f; }.secondary-button { color: #22699f; border-color: #b8cddd; }.quiet-button:disabled, .secondary-button:disabled { opacity: .48; cursor: default; }
.rule-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 10px; }.rule-card { align-items: flex-start; flex-direction: column; }.rule-card.enabled { border-color: #b9d8c8; background: #f8fcf9; }.rule-toggle { display: flex; align-items: flex-start; gap: 9px; color: #425b73; font-size: 12px; line-height: 1.5; }.rule-value { max-width: 260px; }.rule-value-note { color: #7c8a98; font-size: 10px; }.password-footer { align-items: flex-end; margin-top: 18px; }.password-footer .scope-note { max-width: 75%; margin: 0; }.feedback { display: flex; align-items: center; justify-content: space-between; gap: 12px; margin: 0 22px; padding: 11px 13px; border-radius: 7px; color: #285e4a; background: #edf7f1; font-size: 12px; }.audit-strip { justify-content: flex-start; align-items: flex-start; margin: 16px 22px 0; padding: 12px 0; border-top: 1px solid #edf1f5; color: #687c90; font-size: 10px; }.audit-strip ul { display: flex; flex-wrap: wrap; gap: 8px 16px; margin: 0; padding-left: 16px; }.audit-strip li { max-width: 280px; }.footer-actions { flex-wrap: wrap; margin-top: 14px; padding: 16px 22px; border-top: 1px solid #e3eaf1; color: #7b8997; font-size: 10px; }.footer-actions > div { justify-content: flex-end; flex-wrap: wrap; }
@media (max-width: 850px) { .three-columns { grid-template-columns: repeat(2, minmax(0, 1fr)); } }@media (max-width: 650px) { .page-heading, .section-heading, .test-panel, .footer-actions { align-items: flex-start; flex-direction: column; }.three-columns, .privilege-grid, .rule-grid { grid-template-columns: 1fr; }.test-controls { width: 100%; flex-direction: column; align-items: stretch; }.feedback { align-items: flex-start; flex-direction: column; }.password-footer { align-items: flex-start; flex-direction: column; }.password-footer .scope-note { max-width: none; } }
</style>
