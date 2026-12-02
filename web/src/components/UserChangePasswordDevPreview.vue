<script setup lang="ts">
import { computed, onBeforeUnmount, ref, watch } from 'vue'

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { currentUserNo: 'DEV.U001', developmentPreview: false })
const emit = defineEmits<{ (event: 'close'): void }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const oldPassword = ref('')
const newPassword = ref('')
const confirmPassword = ref('')
const revealOld = ref(false)
const revealNew = ref(false)
const revealConfirm = ref(false)
const message = ref('請輸入舊密碼與新密碼。DEV 預覽不會連線驗證或變更帳號密碼。')
const result = ref<'idle' | 'success' | 'error'>('idle')

const userNo = computed(() => props.currentUserNo?.trim().toUpperCase() || 'DEV.U001')
const checks = computed(() => [
  { label: '已輸入舊密碼（僅 DEV 示意，不會驗證）', passed: oldPassword.value.length > 0 },
  { label: '新密碼為 4–128 個字元', passed: [...newPassword.value.normalize('NFC')].length >= 4 && [...newPassword.value.normalize('NFC')].length <= 128 },
  { label: '新密碼與確認欄完全相同', passed: newPassword.value.length > 0 && newPassword.value === confirmPassword.value },
])
const valid = computed(() => checks.value.every((item) => item.passed))

function clearFields() {
  oldPassword.value = ''
  newPassword.value = ''
  confirmPassword.value = ''
  revealOld.value = false
  revealNew.value = false
  revealConfirm.value = false
}

onBeforeUnmount(clearFields)
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  clearFields(); result.value = 'idle'; message.value = '請輸入舊密碼與新密碼。DEV 預覽不會連線驗證或變更帳號密碼。'
}, { flush: 'sync' })

function submitChange() {
  if (!usesDevelopmentPreview.value) return
  result.value = 'idle'
  if (!valid.value) {
    result.value = 'error'
    message.value = '尚未符合所有示意檢查條件；請依右側清單修正。'
    return
  }

  // DEV-only simulation: never call an API, persist, or log password values.
  clearFields()
  result.value = 'success'
  message.value = 'DEV 模擬完成：沒有呼叫 API、驗證舊密碼或變更任何帳號資料。'
}

function cancel() {
  clearFields()
  emit('close')
}
</script>

<template>
  <main class="change-password-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-header">
      <div>
        <p class="eyebrow">USR / UR106</p>
        <h1>變更密碼 <span>CHANGE PASSWORD</span></h1>
        <p class="subtitle">由目前登入者變更自己的密碼</p>
      </div>
      <button class="close-button" type="button" @click="cancel">關閉</button>
    </header>

    <div class="dev-banner"><strong>DEV 假資料</strong><span>本頁只模擬表單檢核，不會送出密碼、呼叫 API 或寫入任何資料。</span></div>

    <section class="password-layout">
      <form class="password-card" @submit.prevent="submitChange" autocomplete="off">
        <div class="card-heading"><div><p class="eyebrow">ACCOUNT SECURITY</p><h2>更新登入密碼</h2></div><span class="user-chip">{{ userNo }}</span></div>

        <label class="field-label" for="ur106-old-password">舊密碼</label>
        <div class="password-input"><input id="ur106-old-password" v-model="oldPassword" :type="revealOld ? 'text' : 'password'" maxlength="4096" autocomplete="off" placeholder="輸入目前密碼"><button type="button" :aria-label="revealOld ? '隱藏舊密碼' : '顯示舊密碼'" @click="revealOld = !revealOld">{{ revealOld ? '隱藏' : '顯示' }}</button></div>

        <label class="field-label" for="ur106-new-password">新密碼</label>
        <div class="password-input"><input id="ur106-new-password" v-model="newPassword" :type="revealNew ? 'text' : 'password'" maxlength="4096" autocomplete="off" placeholder="4–128 個字元"><button type="button" :aria-label="revealNew ? '隱藏新密碼' : '顯示新密碼'" @click="revealNew = !revealNew">{{ revealNew ? '隱藏' : '顯示' }}</button></div>

        <label class="field-label" for="ur106-confirm-password">確認新密碼</label>
        <div class="password-input"><input id="ur106-confirm-password" v-model="confirmPassword" :type="revealConfirm ? 'text' : 'password'" maxlength="4096" autocomplete="off" placeholder="再次輸入新密碼"><button type="button" :aria-label="revealConfirm ? '隱藏確認密碼' : '顯示確認密碼'" @click="revealConfirm = !revealConfirm">{{ revealConfirm ? '隱藏' : '顯示' }}</button></div>

        <div class="form-actions"><button class="secondary-button" type="button" @click="cancel">取消</button><button class="primary-button" type="submit">模擬變更</button></div>
        <p class="page-message" :class="result" role="status">{{ message }}</p>
      </form>

      <aside class="rules-card">
        <div class="rules-heading"><div><p class="eyebrow">PASSWORD RULE</p><h2>密碼條件</h2></div><span class="demo-chip">合成示意值</span></div>
        <p class="rules-note">以下為 DEV 預覽檢查；正式密碼規則由伺服器決定。</p>
        <ul class="check-list"><li v-for="item in checks" :key="item.label" :class="{ passed: item.passed }"><span aria-hidden="true">{{ item.passed ? '✓' : '○' }}</span>{{ item.label }}</li></ul>
        <div class="source-note"><strong>來源行為</strong><p>WinForms 以登入快取中的 gPassword 比對舊密碼；ChangePassword Service 收到的參數沒有舊密碼。本頁不模擬這項認證。</p></div>
      </aside>
    </section>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="cancel">關閉</button></section>
  </main>
</template>

<style scoped>
.change-password-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;color:#172b4d;background:#f4f7fb}.page-header,.card-heading,.rules-heading{display:flex;align-items:center;justify-content:space-between;gap:18px}.page-header{margin-bottom:18px}.eyebrow{margin:0 0 5px;color:#60738b;font-size:11px;font-weight:800;letter-spacing:.12em}.page-header h1{margin:0;font-size:25px;letter-spacing:.01em}.page-header h1 span{margin-left:8px;color:#74859a;font-size:13px;font-weight:600}.subtitle{margin:7px 0 0;color:#60738b;font-size:13px}.close-button,.secondary-button,.primary-button{border:0;border-radius:8px;padding:10px 15px;font-weight:700;cursor:pointer}.close-button,.secondary-button{background:#e9eef5;color:#334760}.dev-banner{display:flex;align-items:center;gap:12px;margin-bottom:18px;padding:12px 15px;border:1px solid #f0d08b;border-radius:10px;background:#fff8e7;color:#72551a;font-size:13px}.dev-banner strong{white-space:nowrap}.password-layout{display:grid;grid-template-columns:minmax(320px,1.1fr) minmax(300px,.9fr);gap:18px;align-items:start}.password-card,.rules-card{padding:22px;border:1px solid #e0e7f0;border-radius:12px;background:#fff;box-shadow:0 5px 18px #2538580b}.card-heading{margin-bottom:22px}.card-heading h2,.rules-heading h2{margin:0;font-size:18px}.user-chip,.demo-chip{border-radius:999px;padding:6px 10px;background:#edf3ff;color:#315c96;font-size:12px;font-weight:800}.field-label{display:block;margin:16px 0 7px;color:#415771;font-size:13px;font-weight:700}.password-input{display:flex;overflow:hidden;border:1px solid #cdd7e3;border-radius:8px;background:#fff}.password-input:focus-within{border-color:#5383c5;box-shadow:0 0 0 3px #5383c522}.password-input input{width:100%;min-width:0;border:0;outline:0;padding:12px 13px;color:#172b4d;font:inherit}.password-input button{border:0;background:#f3f6fa;color:#536a84;padding:0 12px;font-size:12px;font-weight:700;cursor:pointer}.form-actions{display:flex;justify-content:flex-end;gap:10px;margin-top:22px}.primary-button{background:#2563a8;color:white}.primary-button:hover{background:#1d528f}.page-message{min-height:40px;margin:15px 0 0;padding:11px 12px;border-radius:8px;background:#f1f5fa;color:#556a82;font-size:13px;line-height:1.5}.page-message.error{background:#fff0ee;color:#a63f35}.page-message.success{background:#eaf7ef;color:#287146}.rules-note{margin:12px 0 17px;color:#6b7c90;font-size:12px;line-height:1.6}.check-list{display:grid;gap:10px;margin:0;padding:0;list-style:none}.check-list li{display:flex;align-items:flex-start;gap:9px;color:#8491a1;font-size:13px;line-height:1.45}.check-list li span{flex:none;width:18px;height:18px;border:1px solid #bdc7d3;border-radius:50%;text-align:center;font-size:12px;line-height:16px}.check-list li.passed{color:#287146}.check-list li.passed span{border-color:#77bb90;background:#eaf7ef;color:#287146}.demo-chip{background:#fff4dc;color:#8a651d}.source-note{margin-top:20px;padding:13px;border-left:3px solid #88a8cc;border-radius:0 8px 8px 0;background:#f4f7fb}.source-note strong{font-size:12px}.source-note p{margin:5px 0 0;color:#667a91;font-size:12px;line-height:1.6}@media(max-width:820px){.password-layout{grid-template-columns:1fr}.change-password-page{padding:18px}.page-header h1 span{display:block;margin:4px 0 0}}
</style>
