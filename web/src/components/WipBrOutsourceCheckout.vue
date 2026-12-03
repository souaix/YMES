<script setup lang="ts">
import { computed, ref, watch } from 'vue'

interface OutsourceLot {
  lotNo: string
  checked: boolean
  inputQty: number
  goodQty: number
  scrapQty: number
  otherQty: number
  unitPrice: number
  rcvDate: string
  inputUnitNo: string
  status: 0 | 10
  description: string
  lotStamp: number
  transferMock: 'ready' | 'not-complete' | 'error'
  transferMessage: string
}

interface ComponentReturn {
  lotNo: string
  componentNo: string
  goodQty: number
  scrapQty: number
  unitNo: string
  status: 0 | 1 | 2 | 3
}

const props = defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>()
const emit = defineEmits<{ close: [] }>()
const isDev = computed(() => import.meta.env.DEV && props.developmentPreview === true && Boolean(props.currentUserNo?.trim()))
const currentUser = computed(() => props.currentUserNo?.trim() ?? '')
const now = () => new Date().toLocaleString('sv-SE', { timeZone: 'Asia/Taipei', hour12: false }).replace(' ', 'T')

const os = ref({
  osNo: 'DEV-OS-COOS-0001',
  opNo: 'DEV-OS-OP-20',
  prepareName: currentUser.value,
  osQty: 56,
  needByDate: '2026-12-05',
  description: 'BR 外包回貨 DEV 合成資料',
})

const makeLots = (): OutsourceLot[] => [
  { lotNo: 'DEV-LOT-COOS-001', checked: true, inputQty: 24, goodQty: 24, scrapQty: 0, otherQty: 0, unitPrice: 3.5, rcvDate: now(), inputUnitNo: 'PCS', status: 0, description: 'BR 目前批號（預選）', lotStamp: 1201, transferMock: 'ready', transferMessage: '' },
  { lotNo: 'DEV-LOT-COOS-002', checked: false, inputQty: 20, goodQty: 20, scrapQty: 0, otherQty: 0, unitPrice: 3.25, rcvDate: now(), inputUnitNo: 'PCS', status: 0, description: '同外包單待回貨批', lotStamp: 1202, transferMock: 'ready', transferMessage: '' },
  { lotNo: 'DEV-LOT-COOS-003', checked: true, inputQty: 12, goodQty: 11, scrapQty: 1, otherQty: 0, unitPrice: 3, rcvDate: '2026-12-02T16:20:00', inputUnitNo: 'PCS', status: 10, description: '已回貨；唯讀', lotStamp: 1198, transferMock: 'ready', transferMessage: '已回貨', },
]
const lots = ref<OutsourceLot[]>(isDev.value ? makeLots() : [])

const makeComponents = (): ComponentReturn[] => [
  { lotNo: 'DEV-LOT-COOS-001', componentNo: 'DEV-COMP-001', goodQty: 24, scrapQty: 0, unitNo: 'PCS', status: 0 },
  { lotNo: 'DEV-LOT-COOS-001', componentNo: 'DEV-COMP-002', goodQty: 12, scrapQty: 0, unitNo: 'PCS', status: 0 },
  { lotNo: 'DEV-LOT-COOS-002', componentNo: 'DEV-COMP-003', goodQty: 20, scrapQty: 0, unitNo: 'PCS', status: 0 },
]
const components = ref<ComponentReturn[]>(isDev.value ? makeComponents() : [])

const erpSystem = ref<'off' | 'WorkFlow' | 'TIPTOPICD' | 'E10ICD' | 'unsupported'>('off')
const erpOutcome = ref<'success' | 'fail'>('success')
const sheetType = ref('6: 託外進貨')
const prepareName = ref(os.value.prepareName)
const error = ref('')
const notice = ref('')
const returnedAt = ref('')
const returnedBy = ref('')
const erpReceiptNo = ref('')
const showZeroPriceConfirm = ref(false)
const componentLotNo = ref('')
const activeLotNo = ref('DEV-LOT-COOS-001')
const componentError = ref('')
const confirmationSnapshot = ref('')
function resetContext(): void {
  showZeroPriceConfirm.value = false; confirmationSnapshot.value = ''; componentLotNo.value = ''; componentError.value = ''
  lots.value = isDev.value ? makeLots() : []; components.value = isDev.value ? makeComponents() : []
  os.value.prepareName = currentUser.value; prepareName.value = currentUser.value
  erpSystem.value = 'off'; erpOutcome.value = 'success'; sheetType.value = '6: 託外進貨'
  error.value = ''; notice.value = ''; returnedAt.value = ''; returnedBy.value = ''; erpReceiptNo.value = ''
  activeLotNo.value = 'DEV-LOT-COOS-001'
}
watch(() => [props.developmentPreview, props.currentUserNo] as const, resetContext, { flush: 'sync' })

const currentLot = computed(() => lots.value.find((row) => row.lotNo === componentLotNo.value))
const componentRows = computed(() => isDev.value ? components.value.filter((row) => row.lotNo === componentLotNo.value) : [])
const activeHasComponents = computed(() => isDev.value && lots.value.some(row => row.lotNo === activeLotNo.value && row.status === 0) && components.value.some((row) => row.lotNo === activeLotNo.value))
const selectedPending = computed(() => isDev.value ? lots.value.filter((row) => row.checked && row.status === 0) : [])
const osTotal = computed(() => isDev.value ? lots.value.filter((row) => row.checked).reduce((sum, row) => sum + row.inputQty * row.unitPrice, 0) : 0)
const returnedCount = computed(() => isDev.value ? lots.value.filter((row) => row.status === 10).length : 0)
const osStatus = computed(() => returnedCount.value === lots.value.length ? '11 · 全部回貨' : returnedCount.value > 0 ? '10 · 部分回貨' : '0 · 待回貨')
const statusText = (status: number) => status === 10 ? '10 · 已回貨' : '0 · 待回貨'
const componentStatuses = [
  { value: 0, label: 'Pass' }, { value: 1, label: 'Not Pass' }, { value: 2, label: 'Hold' }, { value: 3, label: 'Wait' },
]

function recalculate(row: OutsourceLot): void {
  if (!isDev.value || row.status !== 0) return
  row.otherQty = Math.round((row.inputQty - row.goodQty - row.scrapQty) * 10000) / 10000
  row.checked = true
}

function openComponents(row: OutsourceLot): void {
  if (!isDev.value || showZeroPriceConfirm.value || componentLotNo.value || row.status !== 0 || !components.value.some((part) => part.lotNo === row.lotNo)) return
  componentLotNo.value = row.lotNo
  componentError.value = ''
}

function openActiveComponents(): void {
  const row = lots.value.find((item) => item.lotNo === activeLotNo.value)
  if (row) openComponents(row)
}

function validateComponentQty(part: ComponentReturn, field: 'goodQty' | 'scrapQty'): void {
  if (!Number.isFinite(part[field]) || part[field] < 0) {
    part[field] = 0
    componentError.value = `${field === 'goodQty' ? 'GoodQty' : 'ScrapQty'} 必須是大於或等於 0 的數值。`
    return
  }
  componentError.value = ''
}

function validate(): boolean {
  error.value = ''
  if (!isDev.value) return false
  if (selectedPending.value.length === 0) {
    error.value = '請至少勾選一筆 Status=0 的待回貨明細。'
    return false
  }
  for (const row of selectedPending.value) {
    const quantities = [row.goodQty, row.scrapQty, row.otherQty, row.unitPrice]
    if (quantities.some((value) => !Number.isFinite(value) || value < 0)) {
      error.value = `${row.lotNo} 的良品、報廢、其他數量及單價必須是大於或等於 0 的數值。`
      return false
    }
    if (Math.abs(row.goodQty + row.scrapQty + row.otherQty - row.inputQty) > 0.00001) {
      error.value = `${row.lotNo} 數量不平：良品＋報廢＋其他必須等於投入數量。`
      return false
    }
  }
  for (const part of components.value.filter(item => selectedPending.value.some(row => row.lotNo === item.lotNo))) {
    if (![part.goodQty, part.scrapQty].every(value => typeof value === 'number' && Number.isFinite(value) && value >= 0) || ![0, 1, 2, 3].includes(part.status)) {
      error.value = `${part.lotNo} / ${part.componentNo} 的零件數量或狀態無效。`; return false
    }
  }
  if (erpSystem.value === 'unsupported') {
    error.value = '目前 DEV ERP 設定不支援此 ERP 名稱；舊程式只接受 WorkFlow、TIPTOPICD 或 E10ICD。'
    return false
  }
  if (erpSystem.value === 'WorkFlow' && !sheetType.value.trim()) {
    error.value = 'WorkFlow 整合必須選擇託外進貨單別。'
    return false
  }
  return true
}

function returnSnapshot(): string { return JSON.stringify([currentUser.value, prepareName.value, erpSystem.value, erpOutcome.value, sheetType.value, selectedPending.value, components.value.filter(part => selectedPending.value.some(row => row.lotNo === part.lotNo))]) }
function requestReturn(): void {
  if (!isDev.value || showZeroPriceConfirm.value || componentLotNo.value) return
  notice.value = ''
  if (!validate()) return
  if (selectedPending.value.some((row) => row.unitPrice === 0)) {
    confirmationSnapshot.value = returnSnapshot()
    showZeroPriceConfirm.value = true
    return
  }
  completeReturn()
}

function completeReturn(): void {
  if (!isDev.value || componentLotNo.value) return
  if (showZeroPriceConfirm.value && confirmationSnapshot.value !== returnSnapshot()) { showZeroPriceConfirm.value = false; confirmationSnapshot.value = ''; error.value = '選取明細、零件或 ERP 條件已變更，請重新確認。'; return }
  showZeroPriceConfirm.value = false; confirmationSnapshot.value = ''
  if (!validate()) return
  notice.value = ''
  erpReceiptNo.value = ''
  const returnedLotCount = selectedPending.value.length

  // ERP is represented as a local simulation. A failed external step prevents the MES return step.
  if (erpSystem.value !== 'off' && erpOutcome.value === 'fail') {
    error.value = 'DEV 模擬：ERP 託外進貨失敗，因此未執行 MES 回貨。'
    return
  }

  const receiptTime = now()
  returnedAt.value = receiptTime
  returnedBy.value = currentUser.value
  if (erpSystem.value !== 'off') erpReceiptNo.value = 'DEV-ERP-RCV-0001'

  for (const row of selectedPending.value) {
    row.status = 10
    row.checked = true
    row.rcvDate = receiptTime
    row.transferMessage = row.transferMock === 'ready'
      ? 'DEV 模擬：TransferLot_Multi 已轉站'
      : row.transferMock === 'not-complete'
        ? 'DEV 模擬：批狀態不是 Complete (4)，略過轉站'
        : 'DEV 模擬：該批轉站錯誤；來源會吞掉逐批錯誤，回貨不回復'
  }
  error.value = ''
  notice.value = `DEV 模擬回貨完成：${returnedLotCount} 筆已更新為 Status=10。外包單狀態：${osStatus.value}。`
}

function closeComponentDialog(): void {
  componentLotNo.value = ''
}
</script>

<template>
  <main class="coos-page">
    <div :inert="Boolean(componentLotNo) || showZeroPriceConfirm">
    <header class="coos-header">
      <div>
        <p class="coos-eyebrow">WIP · BUSINESS RULE · DEV</p>
        <h1>BR_L_COOS_GEN 外包回貨商務規則</h1>
        <p class="coos-subtitle">依目前生產批載入外包單，回貨後逐批模擬 BR 轉站</p>
      </div>
      <div class="coos-header-actions">
        <span v-if="isDev" class="coos-dev-tag">DEV 合成資料</span>
        <button type="button" class="coos-button" @click="emit('close')">關閉</button>
      </div>
    </header>

    <section v-if="!isDev" class="coos-unavailable" role="status">正式環境尚未開放此功能。</section>

    <template v-else>
      <section class="coos-panel">
        <div class="coos-panel-heading"><div><h2>外包單資訊</h2><p>BR 模式以目前 LotNo 載入未回貨外包單</p></div><span class="coos-status">{{ osStatus }}</span></div>
        <div class="coos-fields">
          <label>外包單號<input :value="os.osNo" readonly></label>
          <label>外包站<input :value="os.opNo" readonly></label>
          <label>建立人員<input :value="os.prepareName" readonly></label>
          <label>外包總數<input :value="os.osQty" readonly></label>
          <label>需求日期<input :value="os.needByDate" readonly></label>
          <label>目前批號<input value="DEV-LOT-COOS-001" readonly></label>
          <label class="coos-description">說明<input :value="os.description" readonly></label>
          <label>回貨人員<input :value="currentUser" readonly></label>
          <label>已選金額<input :value="osTotal.toFixed(2)" readonly></label>
        </div>
      </section>

      <section class="coos-panel">
        <div class="coos-panel-heading"><div><h2>外包單明細</h2><p>已回貨列唯讀；編輯待回貨列時會自動勾選，其他數量由投入量扣除良品與報廢量。</p></div><button type="button" class="coos-button coos-secondary" :disabled="!activeHasComponents" @click="openActiveComponents">零件資料</button></div>
        <div class="coos-grid-wrap">
          <table class="coos-grid">
            <thead><tr><th>選取</th><th>批號</th><th>投入量</th><th>良品</th><th>報廢</th><th>其他</th><th>單價</th><th>回貨時間</th><th>單位</th><th>狀態</th><th>轉站模擬</th><th>說明</th></tr></thead>
            <tbody>
              <tr v-for="row in lots" :key="row.lotNo" :class="{ 'coos-returned-row': row.status === 10 }" @click="activeLotNo = row.lotNo">
                <td><input v-model="row.checked" type="checkbox" :disabled="row.status === 10" :aria-label="`選取 ${row.lotNo}`"></td>
                <td class="coos-mono">{{ row.lotNo }}</td>
                <td class="coos-number">{{ row.inputQty }}</td>
                <td><input v-model.number="row.goodQty" type="number" min="0" step="0.0001" :disabled="row.status === 10" @input="recalculate(row)"></td>
                <td><input v-model.number="row.scrapQty" type="number" min="0" step="0.0001" :disabled="row.status === 10" @input="recalculate(row)"></td>
                <td class="coos-number">{{ row.otherQty.toFixed(4) }}</td>
                <td><input v-model.number="row.unitPrice" type="number" min="0" step="0.0001" :disabled="row.status === 10" @input="recalculate(row)"></td>
                <td class="coos-nowrap">{{ row.rcvDate.replace('T', ' ') }}</td>
                <td>{{ row.inputUnitNo }}</td>
                <td><span :class="row.status === 10 ? 'coos-pill coos-pill-done' : 'coos-pill'">{{ statusText(row.status) }}</span></td>
                <td>
                  <select v-if="row.status === 0" v-model="row.transferMock" aria-label="DEV 模擬轉站結果">
                    <option value="ready">Complete (4) · 轉站</option>
                    <option value="not-complete">非 Complete · 略過</option>
                    <option value="error">逐批錯誤 · 吞掉</option>
                  </select>
                  <span v-else>{{ row.transferMessage || '—' }}</span>
                </td>
                <td>{{ row.description }}</td>
              </tr>
            </tbody>
          </table>
        </div>
        <div class="coos-erp-grid">
          <label>ERP 整合模擬
            <select v-model="erpSystem"><option value="off">關閉</option><option value="WorkFlow">WorkFlow</option><option value="TIPTOPICD">TIPTOPICD</option><option value="E10ICD">E10ICD</option><option value="unsupported">不支援的名稱</option></select>
          </label>
          <label v-if="erpSystem === 'WorkFlow'">託外進貨單別<input v-model="sheetType" placeholder="例如 6: 託外進貨"></label>
          <label v-if="erpSystem !== 'off' && erpSystem !== 'unsupported'">ERP 回覆模擬
            <select v-model="erpOutcome"><option value="success">成功</option><option value="fail">失敗</option></select>
          </label>
          <div class="coos-erp-explain">本頁不連 ERP 或 MES。選 ERP 失敗時，模擬停止在 MES 回貨前。</div>
        </div>
        <p v-if="error" class="coos-error" role="alert">{{ error }}</p>
        <p v-if="notice" class="coos-notice" role="status">{{ notice }}<span v-if="erpReceiptNo"> ERP 收貨單：{{ erpReceiptNo }}。</span></p>
        <p v-if="returnedAt" class="coos-meta">最近模擬回貨：{{ returnedAt.replace('T', ' ') }}，人員 {{ returnedBy }}；ERP 單號只在 ERP 成功模擬時出現。</p>
        <footer class="coos-actions"><button type="button" class="coos-button coos-primary" @click="requestReturn">確認回貨並模擬轉站</button><button type="button" class="coos-button" @click="emit('close')">取消</button></footer>
      </section>
    </template>

    </div>
    <div v-if="isDev && componentLotNo" class="coos-backdrop" role="presentation" @click.self="closeComponentDialog">
      <section class="coos-dialog coos-component-dialog" role="dialog" aria-modal="true" aria-labelledby="coos-component-title">
        <header><div><p class="coos-eyebrow">WP_OSReturnComponent</p><h2 id="coos-component-title">外包回貨零件資料</h2><p>批號：{{ currentLot?.lotNo }}</p></div><button type="button" class="coos-button" @click="closeComponentDialog">關閉</button></header>
        <div class="coos-grid-wrap"><table class="coos-grid"><thead><tr><th>元件</th><th>良品</th><th>報廢</th><th>單位</th><th>狀態</th></tr></thead><tbody>
          <tr v-for="part in componentRows" :key="part.componentNo"><td>{{ part.componentNo }}</td><td><input v-model.number="part.goodQty" :disabled="currentLot?.status !== 0" type="number" min="0" step="0.0001" @change="validateComponentQty(part, 'goodQty')"></td><td><input v-model.number="part.scrapQty" :disabled="currentLot?.status !== 0" type="number" min="0" step="0.0001" @change="validateComponentQty(part, 'scrapQty')"></td><td>{{ part.unitNo }}</td><td><select v-model.number="part.status" :disabled="currentLot?.status !== 0"><option v-for="state in componentStatuses" :key="state.value" :value="state.value">{{ state.label }}</option></select></td></tr>
          <tr v-if="componentRows.length === 0"><td colspan="5" class="coos-empty">這筆批號沒有元件回貨資料。</td></tr>
        </tbody></table></div>
        <p v-if="componentError" class="coos-error" role="alert">{{ componentError }}</p>
        <p class="coos-meta">依來源子窗顯示 GoodQty、ScrapQty 與 Pass／Not Pass／Hold／Wait 狀態；變更僅存在本頁 DEV 記憶體。</p>
      </section>
    </div>

    <div v-if="isDev && showZeroPriceConfirm" class="coos-backdrop" role="presentation">
      <section class="coos-dialog" role="alertdialog" aria-modal="true" aria-labelledby="coos-zero-title">
        <h2 id="coos-zero-title">有明細單價為 0</h2><p>來源 Form 會再次確認是否繼續回貨。是否繼續 DEV 模擬？</p>
        <footer class="coos-actions"><button type="button" class="coos-button coos-primary" @click="completeReturn">繼續</button><button type="button" class="coos-button" @click="showZeroPriceConfirm = false">返回修改</button></footer>
      </section>
    </div>
  </main>
</template>

<style scoped>
.coos-page{height:100%;min-height:0;overflow:auto;padding:22px 24px 30px;background:#f3f6fa;color:#233044;font:14px/1.45 "Segoe UI",sans-serif}.coos-header,.coos-panel-heading,.coos-header-actions,.coos-actions,.coos-dialog>header{display:flex;align-items:center;justify-content:space-between;gap:16px}.coos-header{margin:0 auto 18px;max-width:1500px}.coos-header h1{margin:2px 0;font-size:24px}.coos-eyebrow{margin:0;color:#58718e;font-size:11px;font-weight:700;letter-spacing:.08em}.coos-subtitle,.coos-panel-heading p,.coos-dialog header p{margin:4px 0 0;color:#6b7889}.coos-dev-tag,.coos-status,.coos-pill{display:inline-flex;align-items:center;border-radius:999px;background:#e7eef8;color:#3b5e86;padding:5px 10px;font-size:12px;font-weight:700;white-space:nowrap}.coos-status{background:#edf2e7;color:#526b32}.coos-panel{max-width:1500px;margin:0 auto 16px;padding:18px;background:#fff;border:1px solid #dce4ee;border-radius:10px;box-shadow:0 2px 8px #253c5710}.coos-panel-heading{margin-bottom:14px}.coos-panel-heading h2,.coos-dialog h2{margin:0;font-size:17px}.coos-fields{display:grid;grid-template-columns:repeat(4,minmax(140px,1fr));gap:12px}.coos-fields label,.coos-erp-grid label{display:grid;gap:5px;color:#526176;font-size:12px;font-weight:600}.coos-fields input,.coos-erp-grid input,.coos-grid input:not([type=checkbox]),.coos-erp-grid select,.coos-grid select{width:100%;min-width:74px;border:1px solid #cbd5e1;border-radius:5px;background:white;color:#26364a;padding:7px 8px;font:inherit}.coos-fields input[readonly]{background:#f4f6f8;color:#566273}.coos-description{grid-column:span 2}.coos-grid-wrap{overflow:auto;border:1px solid #dce4ee;border-radius:6px}.coos-grid{width:100%;border-collapse:collapse;min-width:1120px;font-size:12px}.coos-grid th,.coos-grid td{padding:8px 9px;border-bottom:1px solid #e7edf3;text-align:left;white-space:nowrap}.coos-grid th{position:sticky;top:0;background:#f4f7fa;color:#526176;font-weight:700}.coos-grid tbody tr:last-child td{border-bottom:0}.coos-grid input[type=checkbox]{width:16px;height:16px}.coos-grid input:disabled{background:#f1f3f5;color:#788391}.coos-returned-row{background:#f6f7f8;color:#6b7480}.coos-pill-done{background:#e8f4ec;color:#31724c}.coos-mono{font-family:ui-monospace,Consolas,monospace}.coos-number{text-align:right!important;font-variant-numeric:tabular-nums}.coos-nowrap{font-variant-numeric:tabular-nums}.coos-secondary{white-space:nowrap}.coos-erp-grid{display:grid;grid-template-columns:190px 210px 190px 190px minmax(220px,1fr);align-items:end;gap:12px;margin-top:18px}.coos-erp-explain,.coos-meta{color:#738092;font-size:12px}.coos-erp-explain{padding:8px 0}.coos-error,.coos-notice{margin:14px 0 0;padding:10px 12px;border-radius:6px}.coos-error{background:#fff0ee;color:#a23b32}.coos-notice{background:#eaf5ee;color:#286743}.coos-meta{margin:10px 0 0}.coos-actions{justify-content:flex-end;margin-top:16px}.coos-button{border:1px solid #c4cfdd;border-radius:6px;background:#fff;color:#34465d;padding:8px 14px;font:inherit;cursor:pointer}.coos-button:hover:not(:disabled){background:#f0f4f8}.coos-button:disabled{opacity:.5;cursor:not-allowed}.coos-primary{border-color:#315d91;background:#315d91;color:#fff}.coos-primary:hover:not(:disabled){background:#264d79}.coos-unavailable{max-width:1500px;margin:auto;padding:18px;border:1px solid #dce4ee;border-radius:8px;background:white;color:#677487}.coos-backdrop{position:fixed;inset:0;z-index:40;display:grid;place-items:center;padding:20px;background:#16233580}.coos-dialog{width:min(460px,100%);padding:22px;border-radius:10px;background:#fff;box-shadow:0 18px 50px #10243c40}.coos-component-dialog{width:min(850px,100%)}.coos-dialog>header{align-items:flex-start;margin-bottom:16px}.coos-empty{text-align:center!important;color:#7a8797}
@media(max-width:900px){.coos-fields{grid-template-columns:repeat(2,minmax(130px,1fr))}.coos-erp-grid{grid-template-columns:repeat(2,minmax(150px,1fr))}.coos-erp-explain{grid-column:span 2}}
@media(max-width:580px){.coos-page{padding:14px}.coos-header{align-items:flex-start}.coos-header h1{font-size:20px}.coos-fields{grid-template-columns:1fr 1fr}.coos-description{grid-column:span 2}.coos-erp-grid{grid-template-columns:1fr}.coos-erp-explain{grid-column:auto}}
</style>
