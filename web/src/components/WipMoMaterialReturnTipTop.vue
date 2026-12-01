<script setup lang="ts">
import { computed, ref } from 'vue'

type Scenario = 'success' | 'erp-fail' | 'mes-fail'
type MaterialLine = {
  id: string
  moNo: string
  materialNo: string
  materialLotNo: string
  substituteMaterialNo: string
  materialLevel: 0 | 1
  erpNo: string
  unitNo: string
  erpUnitNo: string
  qty: number
  materialType: string
  inputDate: string
  opNo: string
}

type ReturnHistory = {
  time: string
  moNo: string
  erpNo: string
  lineCount: number
  qty: number
  erp: string
  mes: string
  mesLog: string
  reconciliation: string
}

const props = defineProps<{ developmentPreview?: boolean }>()
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview === true)

const moChoices = ['DEV-MO-612-01', 'DEV-MO-612-02']
const sheetTypes = ['DEV-TP-MR', 'DEV-TP-RETURN']
const inventoryChoices = ['DEV-RAW-01', 'DEV-RAW-02']
const locatorChoices = ['DEV-LOC-01', 'DEV-LOC-02']

function seedLines(): MaterialLine[] {
  return [
    { id: '612-01', moNo: moChoices[0], materialNo: 'DEV-MTL-612-01', materialLotNo: 'DEV-ML-612-A', substituteMaterialNo: 'DEV-MTL-612-01', materialLevel: 0, erpNo: 'DEV-ERP-MTL-A', unitNo: 'PCS', erpUnitNo: 'EA', qty: 12, materialType: 'RAW', inputDate: '2026-11-28 09:15:00', opNo: 'DEV-OP-10' },
    { id: '612-02', moNo: moChoices[0], materialNo: 'DEV-MTL-612-02', materialLotNo: 'DEV-ML-612-B', substituteMaterialNo: 'DEV-MTL-612-02-SUB', materialLevel: 0, erpNo: '', unitNo: 'M', erpUnitNo: '', qty: 4, materialType: 'RAW', inputDate: '2026-11-28 11:20:00', opNo: 'DEV-OP-20' },
    { id: '612-03', moNo: moChoices[0], materialNo: 'DEV-PRD-612-03', materialLotNo: 'DEV-ML-612-C', substituteMaterialNo: 'DEV-PRD-612-03', materialLevel: 1, erpNo: 'DEV-ERP-PRD-C', unitNo: 'PCS', erpUnitNo: 'EA', qty: 3, materialType: 'PRODUCT', inputDate: '2026-11-27 15:45:00', opNo: 'DEV-OP-30' },
    { id: '612-04', moNo: moChoices[1], materialNo: 'DEV-MTL-612-04', materialLotNo: 'DEV-ML-612-D', substituteMaterialNo: 'DEV-MTL-612-04', materialLevel: 0, erpNo: 'DEV-ERP-MTL-D', unitNo: 'KG', erpUnitNo: 'KG', qty: 2.5, materialType: 'RAW', inputDate: '2026-11-29 08:40:00', opNo: 'DEV-OP-10' },
  ]
}

const lines = ref<MaterialLine[]>(dev.value ? seedLines() : [])
const history = ref<ReturnHistory[]>([])
const form = ref({ sheetType: dev.value ? sheetTypes[0] : '', moNo: '', inventoryNo: dev.value ? inventoryChoices[0] : '', locatorNo: '' })
const scenario = ref<Scenario>('success')
const queried = ref(false)
const activeId = ref('')
const submitting = ref(false)
const error = ref('')
const info = ref('')

const visibleRows = computed(() => queried.value ? lines.value.filter(line => line.moNo === form.value.moNo) : [])
const selectedIds = ref<string[]>([])
const selectedRows = computed(() => selectedIds.value.map(id => lines.value.find(line => line.id === id)).filter((line): line is MaterialLine => !!line))
const availableRows = computed(() => visibleRows.value.filter(line => !selectedIds.value.includes(line.id)))
const activeLine = computed(() => lines.value.find(line => line.id === activeId.value) ?? null)
const totalQty = computed(() => selectedRows.value.reduce((sum, line) => sum + line.qty, 0))
const scenarios: Record<Scenario, string> = {
  success: 'ERP 與 MES 成功',
  'erp-fail': 'TipTop 建單失敗',
  'mes-fail': 'TipTop 成功／MES 退料失敗',
}

function allowDev(): boolean {
  if (dev.value) return true
  error.value = '此頁只提供 DEV 假資料；未連接 TipTop、MES EAI 或資料庫。'
  return false
}
function clearMessage(): void { error.value = ''; info.value = '' }
function loadMaterialState(): void {
  clearMessage()
  if (!allowDev()) return
  if (!form.value.moNo) { queried.value = false; selectedIds.value = []; error.value = '請先選擇工單。'; return }
  queried.value = true
  selectedIds.value = []
  activeId.value = ''
  info.value = '已載入此工單的 Material State；資料只來自 DEV fixtures。'
}
function groupKey(line: MaterialLine): string { return line.materialNo + '|' + line.materialLotNo }
function selectGroup(line: MaterialLine): void {
  const key = groupKey(line)
  const ids = availableRows.value.filter(item => groupKey(item) === key).map(item => item.id)
  selectedIds.value = [...new Set([...selectedIds.value, ...ids])]
  activeId.value = line.id
}
function unselectGroup(line: MaterialLine): void {
  const key = groupKey(line)
  const ids = new Set(selectedRows.value.filter(item => groupKey(item) === key).map(item => item.id))
  selectedIds.value = selectedIds.value.filter(id => !ids.has(id))
  activeId.value = line.id
}
function selectAll(): void {
  selectedIds.value = [...new Set([...selectedIds.value, ...availableRows.value.map(line => line.id)])]
}
function clearSelected(): void {
  selectedIds.value = []
}
function clearAfterErpSuccess(): void {
  form.value.moNo = ''
  form.value.inventoryNo = ''
  form.value.locatorNo = ''
  queried.value = false
  selectedIds.value = []
  activeId.value = ''
}
function resetPreview(): void {
  lines.value = dev.value ? seedLines() : []
  history.value = []
  form.value = { sheetType: dev.value ? sheetTypes[0] : '', moNo: '', inventoryNo: dev.value ? inventoryChoices[0] : '', locatorNo: '' }
  scenario.value = 'success'
  queried.value = false
  selectedIds.value = []
  activeId.value = ''
  error.value = ''
  info.value = '已還原 WP612 DEV 假資料。'
}
function confirmReturn(): void {
  clearMessage()
  if (!allowDev() || submitting.value) return
  if (!form.value.sheetType) { error.value = '請選擇 TipTop 退料單別。'; return }
  if (!form.value.moNo) { error.value = '請選擇工單。'; return }
  if (!form.value.inventoryNo) { error.value = '請選擇原物料庫房。'; return }
  if (!selectedRows.value.length) { error.value = '請至少選一筆工單用料。'; return }

  submitting.value = true
  const batch = [...selectedRows.value]
  const qty = batch.reduce((sum, line) => sum + line.qty, 0)
  const erpNo = 'DEV-TP-MR-' + new Date().toISOString().replace(/[-:TZ.]/g, '').slice(0, 14)
  const erp = scenario.value === 'erp-fail' ? 'DEV 模擬 CreateIssueReturnData 失敗' : 'DEV 模擬 TipTop 建單成功（' + erpNo + '）'
  const mes = scenario.value === 'erp-fail' ? '未呼叫' : scenario.value === 'success' ? 'DEV 模擬 MOIssueReturn 成功' : 'DEV 模擬 MOIssueReturn 失敗'
  const mesLog = scenario.value === 'success' ? 'DEV 模擬寫入 TBLOEMOMATERIALTOERPLOG Status=0' : '未寫入'
  const reconciliation = scenario.value === 'mes-fail'
    ? 'ERP 退料單已建立；舊 Form 未呼叫 ERP Undo，需人工對帳'
    : scenario.value === 'erp-fail' ? 'ERP 未建單；MES 未呼叫' : 'ERP 與 MES DEV 假資料同步'
  history.value.unshift({
    time: new Date().toLocaleString('sv-SE'),
    moNo: form.value.moNo,
    erpNo: scenario.value === 'erp-fail' ? '—' : erpNo,
    lineCount: batch.length,
    qty,
    erp,
    mes,
    mesLog,
    reconciliation,
  })

  if (scenario.value === 'success') {
    const batchIds = new Set(batch.map(line => line.id))
    lines.value = lines.value.filter(line => !batchIds.has(line.id))
    info.value = 'DEV 模擬完成：全量工單用料已寫入 ERP／MES 假歷程。舊 Form 成功後會清空 MO、庫房與 Locator。'
    clearAfterErpSuccess()
  } else if (scenario.value === 'mes-fail') {
    error.value = 'MES 退料失敗；TipTop 單已建立，舊 Form 沒有 ERP 取消呼叫，畫面仍會清空。請檢視歷程並人工對帳。'
    clearAfterErpSuccess()
  } else {
    error.value = 'TipTop 建單失敗；MES 未執行，原選取仍保留供修正後重試。'
  }
  submitting.value = false
}
</script>

<template>
  <section class="wp612-page">
    <header class="page-head">
      <div><p class="eyebrow">WIP · ERP INTEGRATION · WP612</p><h1>工單退料至 TipTop ERP</h1><p class="subtitle">TipTop Issue Return · 先建 ERP 退料單，再回寫 MES 工單用料狀態</p></div>
      <div class="head-actions"><span class="dev-pill">{{ dev ? 'DEV 假資料' : 'Production 未接線' }}</span><button type="button" @click="emit('close')">Close (&amp;X)</button></div>
    </header>

    <section class="source-strip"><span><b>Form</b> frmMOMaterialReturnERP_TP</span><span><b>ERP</b> CreateIssueReturnData</span><span><b>MES EAI</b> MOIssueReturn</span><span><b>Core</b> clsOE.MOIssueReturn</span></section>

    <fieldset class="panel form-grid">
      <legend>ERP Return</legend>
      <label><span>Sheet Type *</span><select v-model="form.sheetType" :disabled="!dev"><option value="">請選擇</option><option v-for="sheet in sheetTypes" :key="sheet">{{ sheet }}</option></select></label>
      <label><span>TipTop Return No</span><input value="ERP response sfp01" readonly></label>
      <label><span>MO No *</span><select v-model="form.moNo" :disabled="!dev" @change="queried = false; selectedIds = []"><option value="">請選擇</option><option v-for="mo in moChoices" :key="mo">{{ mo }}</option></select></label>
      <label><span>RAW Inventory *</span><select v-model="form.inventoryNo" :disabled="!dev"><option value="">請選擇</option><option v-for="inventory in inventoryChoices" :key="inventory">{{ inventory }}</option></select></label>
      <label><span>Locator No（可空）</span><select v-model="form.locatorNo" :disabled="!dev"><option value="">N/A</option><option v-for="locator in locatorChoices" :key="locator">{{ locator }}</option></select></label>
      <button type="button" class="primary load-button" :disabled="!dev" @click="loadMaterialState">Load MO Material</button>
    </fieldset>

    <section class="panel grid-panel">
      <div class="section-title"><div><h2>Material State</h2><p>MO {{ form.moNo || '—' }} · {{ availableRows.length }} 筆可選</p></div><div class="toolbar"><button type="button" :disabled="!dev || !availableRows.length" @click="selectAll">Select All</button><button type="button" :disabled="!dev || !selectedRows.length" @click="clearSelected">Clear</button><span>雙擊資料列可移動</span></div></div>
      <div class="duo-grid">
        <section class="list-card"><h3>Available</h3><div class="table-wrap"><table><thead><tr><th>Material No</th><th>Material Lot No</th><th>Unit</th><th>Qty</th><th>Type</th><th>Input Date</th><th>OP No</th></tr></thead><tbody>
          <tr v-for="line in availableRows" :key="line.id" :class="{ active: line.id === activeId }" @click="activeId = line.id" @dblclick="selectGroup(line)"><td>{{ line.materialNo }}<small>ERP {{ line.erpNo || '同 MaterialNo' }}</small></td><td>{{ line.materialLotNo }}</td><td>{{ line.unitNo }}</td><td class="num">{{ line.qty }}</td><td>{{ line.materialType }}</td><td>{{ line.inputDate }}</td><td>{{ line.opNo }}</td></tr>
          <tr v-if="!availableRows.length"><td colspan="7" class="empty">{{ queried ? '此 MO 沒有可選用料' : '選擇 MO 後按 Load MO Material' }}</td></tr>
        </tbody></table></div></section>
        <div class="transfer-mark">⇢</div>
        <section class="list-card"><h3>Selected · {{ selectedRows.length }} 筆 · {{ totalQty }}</h3><div class="table-wrap"><table><thead><tr><th>Material No</th><th>Material Lot No</th><th>Unit</th><th>Qty</th><th>Type</th><th>Input Date</th><th>OP No</th></tr></thead><tbody>
          <tr v-for="line in selectedRows" :key="line.id" :class="{ active: line.id === activeId }" @click="activeId = line.id" @dblclick="unselectGroup(line)"><td>{{ line.materialNo }}<small>Substitute {{ line.substituteMaterialNo }}</small></td><td>{{ line.materialLotNo }}</td><td>{{ line.unitNo }}</td><td class="num">{{ line.qty }}</td><td>{{ line.materialType }}</td><td>{{ line.inputDate }}</td><td>{{ line.opNo }}</td></tr>
          <tr v-if="!selectedRows.length"><td colspan="7" class="empty">由左側雙擊加入要退回的工單用料</td></tr>
        </tbody></table></div></section>
      </div>
    </section>

    <section v-if="activeLine" class="panel detail-panel">
      <div><b>{{ activeLine.materialNo }}</b><span>MaterialLevel {{ activeLine.materialLevel }} · Substitute {{ activeLine.substituteMaterialNo }}</span></div>
      <div><b>ERP Item</b><span>{{ activeLine.erpNo || activeLine.materialNo }}</span></div>
      <div><b>ERP Unit</b><span>{{ activeLine.erpUnitNo || activeLine.unitNo }}</span></div>
      <div><b>ReturnQty</b><span>{{ activeLine.qty }} {{ activeLine.unitNo }} · DEV 全量示範</span></div>
    </section>

    <section class="panel transaction-panel">
      <div class="section-title"><div><h2>ERP → MES Return Flow</h2><p>ERP auto=N · MES failure has no TipTop Undo in the native Form</p></div><div class="transaction-actions">
        <label><span>DEV outcome</span><select v-model="scenario" :disabled="!dev"><option v-for="(label, key) in scenarios" :key="key" :value="key">{{ label }}</option></select></label>
        <button type="button" class="primary" :disabled="!dev || submitting" @click="confirmReturn">{{ submitting ? '處理中…' : 'Confirm Return' }}</button>
        <button type="button" :disabled="!dev || submitting" @click="resetPreview">還原 DEV</button>
      </div></div>
      <div class="summary-chips"><span>MO {{ form.moNo || '—' }}</span><span>Selected {{ selectedRows.length }}</span><span>Total Qty {{ totalQty }}</span><span>RAW {{ form.inventoryNo || '—' }}</span><span>Locator {{ form.locatorNo || 'N/A' }}</span></div>
      <div class="table-wrap history-wrap"><table><thead><tr><th>時間</th><th>MO</th><th>TipTop Return No</th><th>Lines</th><th>Qty</th><th>ERP</th><th>MES</th><th>MES Log</th><th>Reconciliation</th></tr></thead><tbody>
        <tr v-for="(item, index) in history" :key="item.time + item.erpNo + index"><td>{{ item.time }}</td><td>{{ item.moNo }}</td><td>{{ item.erpNo }}</td><td>{{ item.lineCount }}</td><td class="num">{{ item.qty }}</td><td>{{ item.erp }}</td><td>{{ item.mes }}</td><td>{{ item.mesLog }}</td><td>{{ item.reconciliation }}</td></tr>
        <tr v-if="!history.length"><td colspan="9" class="empty">尚無 DEV 退料歷程</td></tr>
      </tbody></table></div>
    </section>
    <p v-if="error" class="feedback error" role="alert">{{ error }}</p><p v-else-if="info" class="feedback success" role="status">{{ info }}</p>
    <footer class="boundary">DEV only：本頁只在記憶體模擬 TipTop CreateIssueReturnData、MES MOIssueReturn 與 TBLOEMOMATERIALTOERPLOG；未傳 XML、未呼叫 ERP／MES、未改資料庫。不能用此 DEV 模擬代表正式 ERP/MES 交易成功。</footer>
  </section>
</template>

<style scoped>
.wp612-page{height:100%;min-height:600px;display:flex;flex-direction:column;gap:9px;overflow:auto;padding:10px 12px;background:#f5f6f8;color:#253142;font:12px/1.4 "Segoe UI",Arial,sans-serif;box-sizing:border-box}.page-head{display:flex;justify-content:space-between;align-items:flex-start;gap:12px}.eyebrow{margin:0;color:#738092;font-size:11px;letter-spacing:.08em}.page-head h1{margin:2px 0;font-size:20px;font-weight:600}.subtitle{margin:2px 0;color:#687486}.head-actions{display:flex;align-items:center;gap:8px}.dev-pill{padding:5px 9px;border:1px solid #e5d09a;border-radius:12px;background:#fff7df;color:#795c18;font-size:11px}.head-actions button,.panel button{height:29px;padding:0 10px;border:1px solid #aeb6c2;border-radius:3px;background:linear-gradient(#fff,#f3f5f6);color:#263548;font:inherit;cursor:pointer;white-space:nowrap}.panel button:disabled{opacity:.5;cursor:not-allowed}.source-strip{display:flex;gap:7px;flex-wrap:wrap}.source-strip span,.panel{border:1px solid #c8ced7;border-radius:3px;background:#fff;box-shadow:0 1px 2px #1520310d}.source-strip span{padding:4px 7px;color:#667386;font-size:10px}.source-strip b{margin-right:4px;color:#34445c}.panel{min-width:0;padding:8px 9px}.form-grid{display:grid;grid-template-columns:repeat(3,minmax(150px,1fr));gap:8px;margin:0}.form-grid legend{padding:0 5px;color:#435066;font-weight:600}.form-grid label,.transaction-actions label{display:flex;flex-direction:column;gap:3px;min-width:0}.form-grid label span,.transaction-actions label span{color:#5c6674;font-size:10px}.form-grid input,.form-grid select,.transaction-actions select{height:28px;min-width:0;padding:3px 6px;border:1px solid #aeb6c2;border-radius:2px;background:#fff;color:#243246;font:inherit}.load-button{align-self:end}.primary{border-color:#426a9c!important;background:#4c76aa!important;color:#fff!important}.grid-panel{display:flex;flex-direction:column;gap:7px;min-height:260px}.section-title{display:flex;align-items:center;justify-content:space-between;gap:8px}.section-title h2{margin:0;font-size:13px;color:#334156}.section-title p{margin:1px 0 0;color:#718095;font-size:10px}.toolbar,.transaction-actions{display:flex;align-items:end;gap:7px;flex-wrap:wrap}.toolbar span{color:#718095;font-size:10px}.duo-grid{flex:1;min-height:210px;display:grid;grid-template-columns:minmax(0,1fr) 26px minmax(0,1fr);gap:7px}.list-card{display:flex;flex-direction:column;min-width:0;min-height:0;border:1px solid #d1d7df;background:#fff}.list-card h3{margin:0;padding:5px 7px;background:#eef1f5;font-size:11px;color:#425168}.table-wrap{flex:1;min-height:90px;overflow:auto;border:1px solid #d5dae1}.table-wrap table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:10px}.table-wrap th,.table-wrap td{padding:4px 6px;border:1px solid #d2d8e0;text-align:left}.table-wrap th{position:sticky;top:0;z-index:1;background:#eef1f5;color:#48566a}.table-wrap tbody tr{cursor:pointer}.table-wrap tbody tr:hover td{background:#f3f7fb}.table-wrap tbody tr.active td{background:#fff0ad}.table-wrap small{display:block;color:#7b8795;font-size:9px}.transfer-mark{display:flex;align-items:center;justify-content:center;color:#738095;font-size:18px}.num{text-align:right!important}.empty{text-align:center!important;color:#828d9b!important;padding:14px!important;cursor:default}.detail-panel{display:grid;grid-template-columns:1.5fr 1fr 1fr 1fr;gap:8px}.detail-panel>div{display:flex;flex-direction:column;gap:2px;padding:3px 6px;border-left:2px solid #d4dbe3}.detail-panel b{color:#47566b;font-size:10px}.detail-panel span{color:#27364b}.transaction-panel{display:flex;flex-direction:column;gap:7px;max-height:220px}.transaction-actions label{min-width:190px}.summary-chips{display:flex;gap:6px;flex-wrap:wrap}.summary-chips span{padding:3px 7px;border:1px solid #d8dde4;border-radius:10px;background:#f7f8fa;color:#5c6879;font-size:10px}.history-wrap{max-height:120px}.feedback{margin:0;padding:6px 8px;border-radius:3px;font-size:11px}.feedback.error{color:#922d26;background:#fff0ef;border:1px solid #e7c1bd}.feedback.success{color:#25623d;background:#edf8f0;border:1px solid #bbddc4}.boundary{margin:0;color:#876b2d;font-size:10px}@media(max-width:1100px){.duo-grid{grid-template-columns:1fr;min-height:420px}.transfer-mark{transform:rotate(90deg)}.detail-panel{grid-template-columns:1fr 1fr}.transaction-panel{max-height:none}}
</style>
