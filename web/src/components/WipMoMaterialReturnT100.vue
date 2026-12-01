<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type MaterialLine = {
  id: string
  materialNo: string
  materialLotNo: string
  unitNo: string
  erpUnitNo: string | null
  qty: number
  materialType: string
  inputDate: string
  opNo: string
}
type Scenario = 'success' | 'erp-fail' | 'mes-fail'
type HistoryRow = { time: string; moNo: string; returnNo: string; lines: number; qty: number; erp: string; mes: string; log: string; reconciliation: string }

const props = defineProps<{ developmentPreview: boolean }>()
defineEmits<{ close: [] }>()

const moOptions = ['MO-DEV-240317', 'MO-DEV-240318']
const sheetTypes = [
  { value: 'MR01', label: 'MR01｜原物料退料' },
  { value: 'MR02', label: 'MR02｜替代料退料' },
]
const inventoryOptions = ['RAW-DEV-A', 'RAW-DEV-B']
const locatorOptions = ['RACK-A01', 'RACK-A02', 'RACK-B11']
const form = ref({ sheetType: sheetTypes[0].value, moNo: '', inventoryNo: inventoryOptions[0], locatorNo: '', materialReturnNo: '' })
const scenario = ref<Scenario>('success')
const queried = ref(false)
const allLines = ref<MaterialLine[]>([])
const selectedIds = ref<string[]>([])
const activeId = ref('')
const busy = ref(false)
const error = ref('')
const info = ref('初始畫面為空；請選工單後載入 DEV 用料。')
const history = ref<HistoryRow[]>([])
const erpPayload = ref('尚未建立 T100 request。')

function fixtures(moNo: string): MaterialLine[] {
  const suffix = moNo.endsWith('318') ? 'B' : 'A'
  return [
    { id: suffix + '-1', materialNo: 'MTL-DEV-0068', materialLotNo: 'LOT-DEV-441', unitNo: 'EA', erpUnitNo: 'PCS', qty: 120, materialType: '原物料', inputDate: '2026-11-28', opNo: 'OP-120' },
    { id: suffix + '-2', materialNo: 'MTL-DEV-0068', materialLotNo: 'LOT-DEV-441', unitNo: 'EA', erpUnitNo: 'PCS', qty: 40, materialType: '原物料', inputDate: '2026-11-29', opNo: 'OP-120' },
    { id: suffix + '-3', materialNo: 'MTL-DEV-0103', materialLotNo: 'LOT-DEV-902', unitNo: 'KG', erpUnitNo: null, qty: 7.5, materialType: '化學品', inputDate: '2026-11-27', opNo: 'OP-210' },
    { id: suffix + '-4', materialNo: 'MTL-DEV-0215', materialLotNo: 'N/A', unitNo: 'BOX', erpUnitNo: 'BOX', qty: 3, materialType: '包材', inputDate: '2026-11-25', opNo: 'LOTCREATE' },
  ]
}
const availableRows = computed(() => allLines.value.filter(line => !selectedIds.value.includes(line.id)))
const selectedRows = computed(() => allLines.value.filter(line => selectedIds.value.includes(line.id)))
const totalQty = computed(() => selectedRows.value.reduce((sum, line) => sum + line.qty, 0))
const selectedSheetType = computed(() => sheetTypes.find(item => item.value === form.value.sheetType)?.label ?? '')
const selectedLine = computed(() => allLines.value.find(line => line.id === activeId.value) ?? selectedRows.value[0] ?? availableRows.value[0] ?? null)
const scenarioLabels: Record<Scenario, string> = { success: 'T100 與 MES 成功', 'erp-fail': 'T100 建單失敗', 'mes-fail': 'T100 成功／MES 退料失敗' }

watch(() => form.value.inventoryNo, () => { form.value.locatorNo = '' })

function allowDev(): boolean {
  if (props.developmentPreview) return true
  error.value = '本頁只提供 DEV 假資料預覽；未連接 T100、MES EAI 或資料庫。'
  return false
}
function loadMaterialState(): void {
  error.value = ''
  info.value = ''
  if (!allowDev()) return
  if (!form.value.moNo) {
    allLines.value = []
    selectedIds.value = []
    queried.value = false
    error.value = '請先選擇工單。'
    return
  }
  allLines.value = fixtures(form.value.moNo)
  selectedIds.value = []
  activeId.value = ''
  queried.value = true
  info.value = `已載入 ${form.value.moNo} 的 DEV Material State。`
}
function groupIds(line: MaterialLine, rows = allLines.value): string[] {
  return rows.filter(item => item.materialNo === line.materialNo && item.materialLotNo === line.materialLotNo).map(item => item.id)
}
function selectGroup(line: MaterialLine): void {
  selectedIds.value = [...new Set([...selectedIds.value, ...groupIds(line, availableRows.value)])]
  activeId.value = line.id
}
function unselectGroup(line: MaterialLine): void {
  const ids = new Set(groupIds(line, selectedRows.value))
  selectedIds.value = selectedIds.value.filter(id => !ids.has(id))
  activeId.value = line.id
}
function selectAll(): void { selectedIds.value = allLines.value.map(line => line.id) }
function clearSelected(): void { selectedIds.value = [] }
function resetFormAfterMes(): void {
  form.value.moNo = ''
  form.value.inventoryNo = ''
  form.value.locatorNo = ''
  form.value.materialReturnNo = ''
  allLines.value = []
  selectedIds.value = []
  activeId.value = ''
  queried.value = false
}
function resetPreview(): void {
  form.value = { sheetType: sheetTypes[0].value, moNo: '', inventoryNo: inventoryOptions[0], locatorNo: '', materialReturnNo: '' }
  allLines.value = []
  selectedIds.value = []
  history.value = []
  scenario.value = 'success'
  queried.value = false
  activeId.value = ''
  erpPayload.value = '尚未建立 T100 request。'
  error.value = ''
  info.value = '已還原 WP617 DEV 假資料。'
}
function confirmReturn(): void {
  error.value = ''
  info.value = ''
  if (!allowDev() || busy.value) return
  if (!form.value.sheetType) { error.value = '請選擇 T100 退料單別。'; return }
  if (!form.value.moNo) { error.value = '請選擇工單。'; return }
  if (!form.value.inventoryNo) { error.value = '請選擇原物料庫房。'; return }
  if (!selectedRows.value.length) { error.value = '請至少選一筆工單用料。'; return }

  busy.value = true
  const batch = [...selectedRows.value]
  const qty = batch.reduce((sum, line) => sum + line.qty, 0)
  const now = new Date()
  const erpNo = 'DEV-T100-MR-' + now.toISOString().replace(/[-:TZ.]/g, '').slice(0, 14)
  const fields = batch.map((line, index) => ({
    'sfdcseq ': String(index + 1), sfdc001: form.value.moNo, sfdc004: line.materialNo,
    sfdc005: '', sfdc006: line.erpUnitNo === null ? line.unitNo : line.erpUnitNo, sfdc007: String(line.qty),
    sfdc012: form.value.inventoryNo, sfdc013: form.value.locatorNo || '',
    sfdc014: line.materialLotNo === 'N/A' ? '' : line.materialLotNo, sfdc017: '1', ooff013: '',
  }))
  erpPayload.value = JSON.stringify({
    service: 'T100 IssueReturnDataCreate', auto: 'N',
    sfda_t: { sfdadocno: form.value.sheetType, sfdadocdt: now.toISOString().slice(0, 10).replaceAll('-', '/'), ooff013: '' },
    sfdc_t: fields,
  }, null, 2)

  window.setTimeout(() => {
    if (scenario.value === 'erp-fail') {
      error.value = 'DEV 模擬 T100 IssueReturnDataCreate 失敗；MES 未呼叫，表單保留供修正。'
      history.value.unshift({ time: new Date().toLocaleString(), moNo: form.value.moNo, returnNo: '—', lines: batch.length, qty, erp: '失敗', mes: '未呼叫', log: '未寫入', reconciliation: '無 ERP 單據，無 MES 異動' })
      busy.value = false
      return
    }

    // Legacy Form removes five leading characters from the parsed ERP response value.
    const responseValue = `sfp01${erpNo}`
    form.value.materialReturnNo = responseValue.slice(5)
    const mesFailed = scenario.value === 'mes-fail'
    history.value.unshift({
      time: new Date().toLocaleString(), moNo: form.value.moNo, returnNo: form.value.materialReturnNo,
      lines: batch.length, qty, erp: `成功（${form.value.materialReturnNo}）`,
      mes: mesFailed ? '失敗' : '成功', log: mesFailed ? '未寫入' : 'DEV 模擬寫入 TBLOEMOMATERIALTOERPLOG Status=0',
      reconciliation: mesFailed ? 'T100 單據已建立；舊 Form 沒有 ERP 取消呼叫，需人工對帳' : 'MES Material State 依全量 ReturnQty 扣減／刪除',
    })
    if (mesFailed) error.value = 'DEV 模擬 MES MOIssueReturn 失敗。T100 退料單已建立，舊 Form 未取消 ERP 單據；接著仍清空畫面。'
    else info.value = `DEV 模擬完成：T100 退料單 ${form.value.materialReturnNo}，MES 全量退料 ${qty}。`
    resetFormAfterMes()
    busy.value = false
  }, 180)
}
</script>

<template>
  <section class="wp617-page">
    <header class="page-head">
      <div><p class="eyebrow">WIP / WP617</p><h1>工單退料至 T100 ERP</h1><p class="subtitle">依工單 Material State 選取用料，先建立 T100 退料單，再呼叫 MES MOIssueReturn。</p></div>
      <div class="head-actions"><span class="dev-pill">DEV 假資料｜不呼叫 ERP／MES</span><button type="button" @click="resetPreview">還原 DEV</button><button type="button" @click="$emit('close')">關閉</button></div>
    </header>
    <div class="source-strip"><span><b>Native</b> frmMOMaterialReturnERP_T100</span><span><b>ERP</b> IssueReturnDataCreate</span><span><b>MES</b> LoadMOMaterialState → MOIssueReturn</span><span><b>Mode</b> auto=N</span></div>

    <section class="panel form-panel">
      <div class="form-grid">
        <label><span>T100 退料單別</span><select v-model="form.sheetType" :disabled="busy"><option v-for="item in sheetTypes" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
        <label><span>工單</span><select v-model="form.moNo" :disabled="busy"><option value="">請選擇工單</option><option v-for="mo in moOptions" :key="mo" :value="mo">{{ mo }}</option></select></label>
        <button class="primary load-button" type="button" :disabled="busy || !developmentPreview" @click="loadMaterialState">載入工單用料</button>
        <label><span>原物料庫房（RAW）</span><select v-model="form.inventoryNo" :disabled="busy"><option value="">請選擇庫房</option><option v-for="inventory in inventoryOptions" :key="inventory" :value="inventory">{{ inventory }}</option></select></label>
        <label><span>儲位（可空）</span><select v-model="form.locatorNo" :disabled="busy || !form.inventoryNo"><option value="">不指定</option><option v-for="locator in locatorOptions" :key="locator" :value="locator">{{ locator }}</option></select></label>
        <label><span>T100 退料單號（唯讀）</span><input v-model="form.materialReturnNo" readonly placeholder="ERP 建單後回填" /></label>
      </div>
    </section>

    <section class="panel grid-panel">
      <div class="section-title"><div><h2>工單用料選取</h2><p>雙擊列依 MaterialNo＋MaterialLotNo 成組移動；DEV 完全退料，不提供部分數量輸入。</p></div><div class="toolbar"><button type="button" :disabled="!queried || busy" @click="selectAll">全選</button><button type="button" :disabled="!selectedRows.length || busy" @click="clearSelected">清除已選</button></div></div>
      <div class="duo-grid">
        <div class="list-card"><h3>Material State（{{ availableRows.length }}）</h3><div class="table-wrap"><table><thead><tr><th>料號</th><th>料批</th><th>單位</th><th>數量</th><th>料別</th><th>投入日</th><th>製程</th></tr></thead><tbody><tr v-for="line in availableRows" :key="line.id" :class="{ active: activeId === line.id }" @click="activeId = line.id" @dblclick="selectGroup(line)"><td>{{ line.materialNo }}</td><td>{{ line.materialLotNo }}</td><td>{{ line.unitNo }}</td><td class="num">{{ line.qty }}</td><td>{{ line.materialType }}</td><td>{{ line.inputDate }}</td><td>{{ line.opNo }}</td></tr><tr v-if="!availableRows.length"><td colspan="7" class="empty">{{ queried ? '目前無可選用料' : '請先載入工單用料' }}</td></tr></tbody></table></div></div>
        <div class="transfer-mark">⇄</div>
        <div class="list-card"><h3>Material Selected（{{ selectedRows.length }}）</h3><div class="table-wrap"><table><thead><tr><th>料號</th><th>料批</th><th>ERP 單位</th><th>全量退料數</th><th>料別</th><th>投入日</th><th>製程</th></tr></thead><tbody><tr v-for="line in selectedRows" :key="line.id" :class="{ active: activeId === line.id }" @click="activeId = line.id" @dblclick="unselectGroup(line)"><td>{{ line.materialNo }}</td><td>{{ line.materialLotNo }}</td><td>{{ line.erpUnitNo === null ? line.unitNo : line.erpUnitNo }}</td><td class="num">{{ line.qty }}</td><td>{{ line.materialType }}</td><td>{{ line.inputDate }}</td><td>{{ line.opNo }}</td></tr><tr v-if="!selectedRows.length"><td colspan="7" class="empty">尚未選取工單用料</td></tr></tbody></table></div></div>
      </div>
    </section>

    <section class="detail-grid">
      <div class="panel detail-panel"><h2>選取明細</h2><div><b>工單</b><span>{{ form.moNo || '—' }}</span></div><div><b>T100 單別</b><span>{{ selectedSheetType || '—' }}</span></div><div><b>料號／料批</b><span>{{ selectedLine ? `${selectedLine.materialNo} / ${selectedLine.materialLotNo}` : '—' }}</span></div><div><b>ERPUnitNo</b><span>{{ selectedLine ? (selectedLine.erpUnitNo === null ? selectedLine.unitNo : selectedLine.erpUnitNo) : '—' }}</span></div><div><b>退料數</b><span>{{ selectedLine?.qty ?? '—' }}（Core 回傳 ReturnQty=Qty）</span></div><div><b>所選合計</b><span>{{ selectedRows.length }} 筆 / {{ totalQty }}</span></div></div>
      <div class="panel payload-panel"><div class="section-title"><div><h2>DEV T100 request 預覽</h2><p>Master sfda_t；明細 sfdc_t；退料正負欄位 sfdc017=1。</p></div><label class="scenario"><span>模擬結果</span><select v-model="scenario" :disabled="busy"><option value="success">{{ scenarioLabels.success }}</option><option value="erp-fail">{{ scenarioLabels['erp-fail'] }}</option><option value="mes-fail">{{ scenarioLabels['mes-fail'] }}</option></select></label></div><pre>{{ erpPayload }}</pre><div class="confirm-row"><span>確認條件：單別、工單、RAW 庫房、至少一筆已選用料。</span><button class="primary" type="button" :disabled="busy || !developmentPreview" @click="confirmReturn">{{ busy ? '處理中…' : '確認退料' }}</button></div></div>
    </section>

    <section class="panel history-panel"><div class="section-title"><div><h2>DEV 退料歷程</h2><p>MES 失敗後，舊 Form 仍清空輸入並以空工單重載，未呼叫 T100 Undo。</p></div></div><div class="table-wrap history-wrap"><table><thead><tr><th>時間</th><th>工單</th><th>T100 退料單號</th><th>筆數</th><th>數量</th><th>T100</th><th>MES</th><th>MES Log</th><th>對帳提示</th></tr></thead><tbody><tr v-for="(row, index) in history" :key="row.time + row.returnNo + index"><td>{{ row.time }}</td><td>{{ row.moNo }}</td><td>{{ row.returnNo }}</td><td>{{ row.lines }}</td><td class="num">{{ row.qty }}</td><td>{{ row.erp }}</td><td>{{ row.mes }}</td><td>{{ row.log }}</td><td>{{ row.reconciliation }}</td></tr><tr v-if="!history.length"><td colspan="9" class="empty">尚無 DEV 退料歷程</td></tr></tbody></table></div></section>
    <p v-if="error" class="feedback error" role="alert">{{ error }}</p><p v-else-if="info" class="feedback success" role="status">{{ info }}</p>
    <footer class="boundary">DEV only：所有資料均為瀏覽器記憶體假資料；未送 T100 XML、未呼叫 MES Service、未寫 ERP／MES 資料庫。成功訊息不代表正式系統交易結果。</footer>
  </section>
</template>

<style scoped>
.wp617-page{height:100%;min-height:620px;display:flex;flex-direction:column;gap:9px;overflow:auto;padding:10px 12px;background:#f5f6f8;color:#253142;font:12px/1.4 "Segoe UI",Arial,sans-serif;box-sizing:border-box}.page-head{display:flex;justify-content:space-between;align-items:flex-start;gap:12px}.eyebrow{margin:0;color:#738092;font-size:11px;letter-spacing:.08em}.page-head h1{margin:2px 0;font-size:20px;font-weight:600}.subtitle{margin:2px 0;color:#687486}.head-actions,.toolbar,.confirm-row{display:flex;align-items:center;gap:7px;flex-wrap:wrap}.dev-pill{padding:5px 9px;border:1px solid #e5d09a;border-radius:12px;background:#fff7df;color:#795c18;font-size:11px}.head-actions button,.panel button{height:29px;padding:0 10px;border:1px solid #aeb6c2;border-radius:3px;background:linear-gradient(#fff,#f3f5f6);color:#263548;font:inherit;cursor:pointer;white-space:nowrap}.panel button:disabled,.head-actions button:disabled{opacity:.5;cursor:not-allowed}.source-strip{display:flex;gap:7px;flex-wrap:wrap}.source-strip span,.panel{border:1px solid #c8ced7;border-radius:3px;background:#fff;box-shadow:0 1px 2px #1520310d}.source-strip span{padding:4px 7px;color:#667386;font-size:10px}.source-strip b{margin-right:4px;color:#34445c}.panel{min-width:0;padding:8px 9px}.form-grid{display:grid;grid-template-columns:repeat(3,minmax(150px,1fr));gap:8px;margin:0}.form-grid label,.scenario{display:flex;flex-direction:column;gap:3px;min-width:0}.form-grid label span,.scenario span{color:#5c6674;font-size:10px}.form-grid input,.form-grid select,.scenario select{height:28px;min-width:0;padding:3px 6px;border:1px solid #aeb6c2;border-radius:2px;background:#fff;color:#243246;font:inherit}.load-button{align-self:end}.primary{border-color:#426a9c!important;background:#4c76aa!important;color:#fff!important}.grid-panel{display:flex;flex-direction:column;gap:7px;min-height:260px;flex:1}.section-title{display:flex;align-items:center;justify-content:space-between;gap:8px}.section-title h2,.detail-panel h2{margin:0;font-size:13px;color:#334156}.section-title p{margin:1px 0;color:#718095;font-size:10px}.duo-grid{flex:1;min-height:220px;display:grid;grid-template-columns:minmax(0,1fr) 24px minmax(0,1fr);gap:7px}.list-card{display:flex;flex-direction:column;min-width:0;min-height:0;border:1px solid #d1d7df;background:#fff}.list-card h3{margin:0;padding:5px 7px;background:#eef1f5;font-size:11px;color:#425168}.table-wrap{flex:1;min-height:90px;overflow:auto;border:1px solid #d5dae1}.table-wrap table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:10px}.table-wrap th,.table-wrap td{padding:4px 6px;border:1px solid #d2d8e0;text-align:left}.table-wrap th{position:sticky;top:0;z-index:1;background:#eef1f5;color:#48566a}.table-wrap tbody tr{cursor:pointer}.table-wrap tbody tr:hover td{background:#f3f7fb}.table-wrap tbody tr.active td{background:#fff0ad}.transfer-mark{display:flex;align-items:center;justify-content:center;color:#738095;font-size:18px}.num{text-align:right!important}.empty{text-align:center!important;color:#828d9b!important;padding:14px!important;cursor:default}.detail-grid{display:grid;grid-template-columns:minmax(310px,1fr) minmax(480px,1.7fr);gap:9px}.detail-panel{display:grid;grid-template-columns:1fr 1fr;gap:7px;align-content:start}.detail-panel h2{grid-column:1/-1}.detail-panel>div{display:flex;flex-direction:column;gap:2px;padding:3px 6px;border-left:2px solid #d4dbe3}.detail-panel b{color:#47566b;font-size:10px}.detail-panel span{color:#27364b}.payload-panel{display:flex;flex-direction:column;gap:7px}.scenario{min-width:180px}.payload-panel pre{max-height:142px;overflow:auto;margin:0;padding:7px;border:1px solid #d5dae1;background:#f6f7f9;color:#34445a;font:10px/1.45 Consolas,monospace;white-space:pre-wrap}.confirm-row{justify-content:space-between}.confirm-row span{color:#687486;font-size:10px}.history-wrap{max-height:135px}.feedback{margin:0;padding:6px 8px;border-radius:3px;font-size:11px}.feedback.error{color:#922d26;background:#fff0ef;border:1px solid #e7c1bd}.feedback.success{color:#25623d;background:#edf8f0;border:1px solid #bbddc4}.boundary{margin:0;color:#876b2d;font-size:10px}@media(max-width:1100px){.duo-grid{grid-template-columns:1fr;min-height:420px}.transfer-mark{transform:rotate(90deg)}.form-grid,.detail-grid{grid-template-columns:1fr}.history-wrap{max-height:260px}}
</style>
