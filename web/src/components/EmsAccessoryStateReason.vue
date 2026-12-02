<script setup lang="ts">
import { computed, ref, watch } from 'vue'

interface AccessoryFixture {
  accessoryNo: string
  accessoryCategory: string
  accessoryVersion: string
  state: number
}

interface ReasonFixture {
  reasonNo: string
  reasonName: string
  reasonLevel: number
  reasonSubType: string
  description: string
  checked: boolean
}

interface StateChangeLog {
  accessoryNo: string
  fromState: number
  toState: number
  at: string
  userNo: string
  description: string
  reasons: string[]
}

const props = defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>()
const emit = defineEmits<{ close: [] }>()
const isDev = computed(() => import.meta.env.DEV && props.developmentPreview === true && Boolean(props.currentUserNo?.trim()))
const userNo = computed(() => props.currentUserNo?.trim() ?? '')
const stateOptions = [
  { value: 1, label: 'DEV 可用' },
  { value: 2, label: 'DEV 待檢修' },
  { value: 3, label: 'DEV 隔離' },
]
const makeAccessories = (): AccessoryFixture[] => [
  { accessoryNo: 'DEV-ACC-001', accessoryCategory: 'DEV-CATEGORY-A', accessoryVersion: 'DEV-V1', state: 1 },
  { accessoryNo: 'DEV-ACC-002', accessoryCategory: 'DEV-CATEGORY-B', accessoryVersion: 'DEV-V2', state: 2 },
]
const accessoryRows = ref<AccessoryFixture[]>(isDev.value ? makeAccessories() : [])
const subtypeRows = [
  { reasonSubType: 'DEV-OPS', reasonSubTypeName: 'DEV 操作異常' },
  { reasonSubType: 'DEV-QUALITY', reasonSubTypeName: 'DEV 品質異常' },
  { reasonSubType: 'DEV-MAINT', reasonSubTypeName: 'DEV 保養檢查' },
]
const sortedSubtypeRows = [...subtypeRows].sort((a, b) => a.reasonSubType.localeCompare(b.reasonSubType))
const makeReasons = (): ReasonFixture[] => [
  { reasonNo: 'DEV-R8-001', reasonName: 'DEV 量測結果異常', reasonLevel: 1, reasonSubType: 'DEV-OPS', description: 'DEV 檢查目前量測結果', checked: false },
  { reasonNo: 'DEV-R8-002', reasonName: 'DEV 使用時發現異音', reasonLevel: 1, reasonSubType: 'DEV-OPS', description: 'DEV 使用時有異音', checked: false },
  { reasonNo: 'DEV-R8-003', reasonName: 'DEV 外觀損傷', reasonLevel: 1, reasonSubType: 'DEV-QUALITY', description: 'DEV 外觀需確認', checked: false },
  { reasonNo: 'DEV-R8-004', reasonName: 'DEV 校驗逾期', reasonLevel: 2, reasonSubType: 'DEV-QUALITY', description: 'DEV 校驗日期待確認', checked: false },
  { reasonNo: 'DEV-R8-005', reasonName: 'DEV 定期保養', reasonLevel: 1, reasonSubType: 'DEV-MAINT', description: 'DEV 依計畫安排保養', checked: false },
]
const reasonRows = ref<ReasonFixture[]>(isDev.value ? makeReasons() : [])

const accessoryNo = ref('DEV-ACC-001')
const targetState = ref(2)
const activeSubtype = ref('DEV-OPS')
const description = ref('')
const showReasonWindow = ref(false)
const error = ref('')
const notice = ref('')
const stateChangeLog = ref<StateChangeLog[]>([])
const stateAtDialogOpen = ref<number | null>(null)
const dialogContext = ref<{ accessoryNo: string; targetState: number; userNo: string } | null>(null)
function resetContext(): void {
  showReasonWindow.value = false; dialogContext.value = null; stateAtDialogOpen.value = null
  accessoryRows.value = isDev.value ? makeAccessories() : []; reasonRows.value = isDev.value ? makeReasons() : []
  accessoryNo.value = 'DEV-ACC-001'; targetState.value = 2; activeSubtype.value = 'DEV-OPS'
  description.value = ''; error.value = ''; notice.value = ''; stateChangeLog.value = []
}
watch(() => [props.developmentPreview, props.currentUserNo] as const, resetContext, { flush: 'sync' })
const selectedAccessory = computed(() => isDev.value ? accessoryRows.value.find((row) => row.accessoryNo === accessoryNo.value) : undefined)
const currentState = computed(() => selectedAccessory.value?.state ?? 0)
const visibleReasons = computed(() => isDev.value ? reasonRows.value.filter((row) => row.reasonSubType === activeSubtype.value).sort((a, b) => a.reasonNo.localeCompare(b.reasonNo)) : [])
const selectedReasons = computed(() => isDev.value ? reasonRows.value.filter((row) => row.checked) : [])
const stateName = (state: number) => stateOptions.find((item) => item.value === state)?.label ?? `DEV 狀態 ${state}`

function openReasonWindow(): void {
  error.value = ''
  notice.value = ''
  if (!isDev.value || !selectedAccessory.value || showReasonWindow.value) return
  if (!stateOptions.some((item) => item.value === targetState.value)) { error.value = '目標狀態無效。'; return }
  if (currentState.value === targetState.value) {
    error.value = '目標狀態與目前狀態相同，無需變更。'
    return
  }
  reasonRows.value = reasonRows.value.map((row) => ({ ...row, checked: false }))
  activeSubtype.value = subtypeRows[0]?.reasonSubType ?? ''
  description.value = ''
  stateAtDialogOpen.value = currentState.value
  dialogContext.value = { accessoryNo: accessoryNo.value, targetState: targetState.value, userNo: userNo.value }
  showReasonWindow.value = true
}

function fillDescription(): void {
  if (!isDev.value || !showReasonWindow.value) return
  error.value = ''
  if (selectedReasons.value.length === 0) {
    error.value = '請至少勾選一筆原因代碼。'
    return
  }
  description.value = selectedReasons.value
    .slice()
    .sort((a, b) => a.reasonNo.localeCompare(b.reasonNo))
    .map((row, index) => `(${index + 1})${row.reasonNo} : ${row.reasonName}`)
    .join('\r\n')
}

function confirmStateChange(): void {
  error.value = ''
  if (!isDev.value || !showReasonWindow.value || !selectedAccessory.value || !dialogContext.value) return
  if (dialogContext.value.accessoryNo !== accessoryNo.value || dialogContext.value.targetState !== targetState.value || dialogContext.value.userNo !== userNo.value || !stateOptions.some((item) => item.value === targetState.value) || targetState.value === selectedAccessory.value.state) { error.value = '配件、使用者或目標狀態已變更，請重新開啟。'; return }
  if (description.value.trim() === '') {
    error.value = '原因描述不可為空。'
    return
  }
  if (selectedReasons.value.length === 0) {
    error.value = '請至少勾選一筆原因代碼。'
    return
  }
  if (stateAtDialogOpen.value === null || selectedAccessory.value.state !== stateAtDialogOpen.value) {
    error.value = '配件目前狀態已被其他操作變更，請重新載入後再試。'
    return
  }

  const accessory = selectedAccessory.value
  const oldState = accessory.state
  const selectedReasonNames = selectedReasons.value.map((row) => `${row.reasonNo} ${row.reasonName}`)
  const finalDescription = `${description.value.trim()} Accessory State Change by User:${userNo.value}`
  accessory.state = targetState.value
  stateChangeLog.value = [{
    accessoryNo: accessory.accessoryNo,
    fromState: oldState,
    toState: targetState.value,
    at: new Date().toLocaleString('sv-SE', { timeZone: 'Asia/Taipei', hour12: false }),
    userNo: userNo.value,
    description: finalDescription,
    reasons: selectedReasonNames,
  }, ...stateChangeLog.value]
  notice.value = `DEV 模擬狀態變更完成：${accessory.accessoryNo}，${stateName(oldState)} → ${stateName(targetState.value)}。`
  showReasonWindow.value = false
}
</script>

<template>
  <main class="acc-reason-page">
    <div :inert="showReasonWindow">
    <header class="acc-reason-header">
      <div><p class="acc-reason-eyebrow">EMS · 配件狀態 · DEV</p><h1>配件狀態變更原因</h1><p>模擬配件狀態監控開啟的原因輸入視窗</p></div>
      <div class="acc-reason-header-actions"><span v-if="isDev" class="acc-reason-dev">DEV 合成資料</span><button type="button" class="acc-reason-button" @click="emit('close')">關閉</button></div>
    </header>

    <section v-if="!isDev" class="acc-reason-unavailable" role="status">正式環境尚未開放此功能。</section>
    <template v-else>
      <section class="acc-reason-panel">
        <div class="acc-reason-panel-head"><div><h2>配件狀態監控 · DEV 呼叫端</h2><p>原生功能是狀態監控按下狀態動作後開啟的模態子窗；此入口只提供 DEV 測試上下文。</p></div><span class="acc-reason-status">原因輸入</span></div>
        <div class="acc-reason-form">
          <label>配件編號<select v-model="accessoryNo"><option v-for="row in accessoryRows" :key="row.accessoryNo" :value="row.accessoryNo">{{ row.accessoryNo }}</option></select></label>
          <label>配件分類<input :value="selectedAccessory?.accessoryCategory ?? ''" readonly></label>
          <label>版本<input :value="selectedAccessory?.accessoryVersion ?? ''" readonly></label>
          <label>目前狀態<input :value="stateName(currentState)" readonly></label>
          <label>目標狀態<select v-model.number="targetState"><option v-for="item in stateOptions" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
          <label>使用者<input :value="userNo" readonly></label>
        </div>
        <div class="acc-reason-actions"><button type="button" class="acc-reason-button acc-reason-primary" @click="openReasonWindow">開啟原因輸入子窗</button></div>
        <p v-if="error" class="acc-reason-error" role="alert">{{ error }}</p>
        <p v-if="notice" class="acc-reason-notice" role="status">{{ notice }}</p>
      </section>

      <section class="acc-reason-panel">
        <div class="acc-reason-panel-head"><div><h2>DEV 狀態變更歷程</h2><p>Core 的變更會保存舊狀態 log、更新目前狀態並寫入所選原因。本頁只呈現記憶體中的模擬結果。</p></div></div>
        <div class="acc-reason-grid-wrap"><table class="acc-reason-grid"><thead><tr><th>配件</th><th>原狀態</th><th>新狀態</th><th>時間</th><th>使用者</th><th>選取原因</th><th>描述</th></tr></thead><tbody>
          <tr v-for="(row, index) in stateChangeLog" :key="`${row.accessoryNo}-${index}`"><td>{{ row.accessoryNo }}</td><td>{{ stateName(row.fromState) }}</td><td>{{ stateName(row.toState) }}</td><td>{{ row.at }}</td><td>{{ row.userNo }}</td><td>{{ row.reasons.join('、') }}</td><td class="acc-reason-description-cell">{{ row.description }}</td></tr>
          <tr v-if="stateChangeLog.length === 0"><td colspan="7" class="acc-reason-empty">尚無 DEV 模擬紀錄。</td></tr>
        </tbody></table></div>
      </section>
    </template>

    </div>
    <div v-if="isDev && showReasonWindow" class="acc-reason-backdrop" role="presentation">
      <section class="acc-reason-dialog" role="dialog" aria-modal="true" aria-labelledby="acc-reason-dialog-title">
        <header class="acc-reason-dialog-head"><div><p class="acc-reason-eyebrow">ACC State Change Description · DEV</p><h2 id="acc-reason-dialog-title">Adjust Reason</h2><p>{{ selectedAccessory?.accessoryNo }} · {{ stateName(currentState) }} → {{ stateName(targetState) }}</p></div><button type="button" class="acc-reason-button" @click="showReasonWindow = false">Close</button></header>
        <div class="acc-reason-dialog-grids">
          <div class="acc-reason-grid-wrap"><table class="acc-reason-grid acc-reason-subtypes"><thead><tr><th>ReasonSubType</th><th>ReasonSubTypeName</th></tr></thead><tbody>
            <tr v-for="row in sortedSubtypeRows" :key="row.reasonSubType" :class="{ 'acc-reason-active': activeSubtype === row.reasonSubType }" @click="activeSubtype = row.reasonSubType"><td>{{ row.reasonSubType }}</td><td>{{ row.reasonSubTypeName }}</td></tr>
          </tbody></table></div>
          <div class="acc-reason-grid-wrap"><table class="acc-reason-grid"><thead><tr><th>Check</th><th>ReasonNo</th><th>ReasonName</th><th>Level</th><th>Description</th></tr></thead><tbody>
            <tr v-for="row in visibleReasons" :key="row.reasonNo"><td><input v-model="row.checked" type="checkbox" :aria-label="`選取 ${row.reasonNo}`"></td><td>{{ row.reasonNo }}</td><td>{{ row.reasonName }}</td><td>{{ row.reasonLevel }}</td><td>{{ row.description }}</td></tr>
            <tr v-if="visibleReasons.length === 0"><td colspan="5" class="acc-reason-empty">此分類沒有 DEV 假原因。</td></tr>
          </tbody></table></div>
        </div>
        <div class="acc-reason-description"><label for="acc-reason-description">Description</label><textarea id="acc-reason-description" v-model="description" rows="5" placeholder="按 Get Description 填入所選原因，或自行補充描述"></textarea></div>
        <p v-if="error" class="acc-reason-error" role="alert">{{ error }}</p>
        <footer class="acc-reason-actions"><button type="button" class="acc-reason-button" @click="fillDescription">Get Description</button><button type="button" class="acc-reason-button acc-reason-primary" @click="confirmStateChange">OK</button><button type="button" class="acc-reason-button" @click="showReasonWindow = false">Close</button></footer>
      </section>
    </div>
  </main>
</template>

<style scoped>
.acc-reason-page{height:100%;min-height:0;overflow:auto;padding:22px 24px 30px;background:#f3f6fa;color:#233044;font:14px/1.45 "Segoe UI",sans-serif}.acc-reason-header,.acc-reason-header-actions,.acc-reason-panel-head,.acc-reason-actions,.acc-reason-dialog-head{display:flex;align-items:center;justify-content:space-between;gap:16px}.acc-reason-header,.acc-reason-panel{max-width:1300px;margin-left:auto;margin-right:auto}.acc-reason-header{margin-bottom:18px}.acc-reason-header h1{margin:2px 0;font-size:24px}.acc-reason-header p,.acc-reason-panel-head p,.acc-reason-dialog-head p{margin:4px 0 0;color:#6b7889}.acc-reason-eyebrow{margin:0!important;color:#58718e!important;font-size:11px;font-weight:700;letter-spacing:.08em}.acc-reason-dev,.acc-reason-status{display:inline-flex;border-radius:999px;background:#e7eef8;color:#3b5e86;padding:5px 10px;font-size:12px;font-weight:700;white-space:nowrap}.acc-reason-panel{margin-bottom:16px;padding:18px;background:#fff;border:1px solid #dce4ee;border-radius:10px;box-shadow:0 2px 8px #253c5710}.acc-reason-panel-head{margin-bottom:14px}.acc-reason-panel-head h2,.acc-reason-dialog h2{margin:0;font-size:17px}.acc-reason-form{display:grid;grid-template-columns:repeat(3,minmax(160px,1fr));gap:12px}.acc-reason-form label,.acc-reason-description label{display:grid;gap:5px;color:#526176;font-size:12px;font-weight:600}.acc-reason-form input,.acc-reason-form select,.acc-reason-description textarea{width:100%;border:1px solid #cbd5e1;border-radius:5px;background:#fff;color:#26364a;padding:8px;font:inherit}.acc-reason-form input[readonly]{background:#f4f6f8;color:#566273}.acc-reason-actions{justify-content:flex-end;margin-top:16px}.acc-reason-button{border:1px solid #c4cfdd;border-radius:6px;background:#fff;color:#34465d;padding:8px 14px;font:inherit;cursor:pointer}.acc-reason-button:hover{background:#f0f4f8}.acc-reason-primary{border-color:#315d91;background:#315d91;color:#fff}.acc-reason-primary:hover{background:#264d79}.acc-reason-error,.acc-reason-notice{margin:14px 0 0;padding:10px 12px;border-radius:6px}.acc-reason-error{background:#fff0ee;color:#a23b32}.acc-reason-notice{background:#eaf5ee;color:#286743}.acc-reason-grid-wrap{overflow:auto;border:1px solid #dce4ee;border-radius:6px}.acc-reason-grid{width:100%;border-collapse:collapse;min-width:760px;font-size:12px}.acc-reason-grid th,.acc-reason-grid td{padding:8px 9px;border-bottom:1px solid #e7edf3;text-align:left;vertical-align:top}.acc-reason-grid th{position:sticky;top:0;background:#f4f7fa;color:#526176;font-weight:700;white-space:nowrap}.acc-reason-grid tbody tr:last-child td{border-bottom:0}.acc-reason-description-cell{min-width:240px;white-space:pre-wrap}.acc-reason-empty{text-align:center!important;color:#788596}.acc-reason-backdrop{position:fixed;inset:0;z-index:40;display:grid;place-items:center;padding:20px;background:#16233580}.acc-reason-dialog{width:min(1100px,100%);max-height:calc(100vh - 40px);overflow:auto;padding:20px;border-radius:10px;background:#fff;box-shadow:0 18px 50px #10243c40}.acc-reason-dialog-head{align-items:flex-start;margin-bottom:16px}.acc-reason-dialog-grids{display:grid;grid-template-columns:minmax(250px,32%) minmax(0,68%);gap:12px}.acc-reason-subtypes{min-width:300px}.acc-reason-subtypes tbody tr{cursor:pointer}.acc-reason-active{background:#eaf1fa}.acc-reason-grid input[type=checkbox]{width:16px;height:16px}.acc-reason-description{display:grid;gap:6px;margin-top:14px}.acc-reason-description textarea{resize:vertical;white-space:pre-wrap}.acc-reason-unavailable{max-width:1300px;margin:auto;padding:18px;border:1px solid #dce4ee;border-radius:8px;background:white;color:#677487}
@media(max-width:840px){.acc-reason-form{grid-template-columns:repeat(2,minmax(145px,1fr))}.acc-reason-dialog-grids{grid-template-columns:1fr}.acc-reason-dialog-head{align-items:flex-start}}
@media(max-width:560px){.acc-reason-page{padding:14px}.acc-reason-header{align-items:flex-start}.acc-reason-header h1{font-size:20px}.acc-reason-form{grid-template-columns:1fr 1fr}.acc-reason-dialog{padding:14px}}
</style>
