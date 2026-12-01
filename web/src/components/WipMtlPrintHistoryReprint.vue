<script setup lang="ts">
import { computed, ref } from 'vue'

type Mode = 'print' | 'reprint'
type Outcome = 'success' | 'printer-warning' | 'printer-error' | 'log-error'
type LabelItem = { position: number; itemName: string; labelValue: string; memo: string; description: string }
type HistoryRow = {
  id: string; labelPrintId: string; labelSource: number; labelType: string; labelNo: string
  materialType: string; materialNo: string; materialLotNo: string; vendorNo: string; vendorName: string
  printKeyField: string; printKeyValue: string; printUserNo: string; printComputerName: string
  printApplication: string; printDate: string; printLabelQty: number; rePrintStatus: number | null
  rePrintDescription: string; customerNo: string
}
type FilterState = {
  materialTypeOn: boolean; materialType: string; materialNoOn: boolean; materialNo: string
  materialLotOn: boolean; materialLot: string; labelTypeOn: boolean; labelType: string
  labelNoOn: boolean; labelNo: string; from: string; to: string; mode: Mode
}

const props = defineProps<{ developmentPreview: boolean }>()
defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview)

function localDateInput(date: Date): string {
  const local = new Date(date.getTime() - date.getTimezoneOffset() * 60_000)
  return local.toISOString().slice(0, 10)
}
function defaultFilters(): FilterState {
  const now = new Date()
  return { materialTypeOn: false, materialType: '', materialNoOn: false, materialNo: '', materialLotOn: false, materialLot: '', labelTypeOn: false, labelType: '', labelNoOn: false, labelNo: '', from: localDateInput(new Date(now.getTime() - 7 * 86_400_000)), to: localDateInput(now), mode: 'print' }
}
function fixtureRows(): { print: HistoryRow[]; reprint: HistoryRow[] } {
  const common = {
    labelSource: 5, labelType: 'RAW MATERIAL LABEL', labelNo: 'MTL-LBL-CHEM-A', materialType: 'CHEMICAL',
    materialNo: 'MAT-DEV-625-A', materialLotNo: 'CHEM-LOT-625-001', vendorNo: 'VND-DEV-01', vendorName: '明曜材料',
    printKeyField: 'N/A', printKeyValue: 'N/A', printUserNo: 'DEV-USER', printComputerName: 'DEV-WIP-01',
    printApplication: 'CODESOFT', printLabelQty: 1,
  }
  const print: HistoryRow[] = [
    { ...common, id: 'p1', labelPrintId: 'DEV-MTL-625-PRINT-001', printDate: '2026-11-30 09:12:00', rePrintStatus: 0, rePrintDescription: '', customerNo: 'CUST-DEV-A' },
    { ...common, id: 'p2', labelPrintId: 'DEV-MTL-625-PRINT-002', materialNo: 'MAT-DEV-625-B', materialType: 'ELECTRONIC', materialLotNo: 'EL-LOT-625-002', labelNo: 'MTL-LBL-ELEC-B', printDate: '2026-11-28 15:44:00', printUserNo: 'DEV-USER2', printComputerName: 'DEV-MTL-02', printApplication: 'BARTENDER', rePrintStatus: 1, rePrintDescription: 'DEV 包裝破損', customerNo: 'CUST-DEV-B' },
    { ...common, id: 'p3', labelPrintId: 'DEV-MTL-625-PRINT-003', materialNo: 'MAT-DEV-625-C', materialType: 'CHEMICAL', materialLotNo: 'CHEM-LOT-625-003', labelNo: 'MTL-LBL-CHEM-C', printDate: '2026-11-18 11:06:00', printLabelQty: 2, rePrintStatus: 0, rePrintDescription: '', customerNo: 'CUST-DEV-C' },
    { ...common, id: 'p4', labelPrintId: 'DEV-MTL-625-PRINT-004', materialNo: 'MAT-DEV-625-A', materialLotNo: 'CHEM-LOT-625-004', printDate: '2026-11-12 16:08:00', rePrintStatus: 0, rePrintDescription: '', customerNo: 'CUST-DEV-A' },
  ]
  const reprint: HistoryRow[] = [
    { ...common, id: 'r1', labelPrintId: 'DEV-MTL-625-RP-001', printDate: '2026-11-30 09:25:00', printUserNo: 'DEV-USER', rePrintStatus: null, rePrintDescription: 'DEV 標籤刮傷補印', customerNo: 'CUST-DEV-A' },
  ]
  return { print, reprint }
}

const filters = ref<FilterState>(defaultFilters())
const seed = fixtureRows()
const printRows = ref<HistoryRow[]>(dev.value ? seed.print : [])
const reprintRows = ref<HistoryRow[]>(dev.value ? seed.reprint : [])
const queried = ref(false)
const queryError = ref('')
const activeRow = ref<HistoryRow | null>(null)
const showDialog = ref(false)
const previewLoaded = ref(false)
const labelItems = ref<LabelItem[]>([])
const printerName = ref('DEV Preview')
const labelSoftware = ref('CodeSoft')
const formatFileName = ref('DEV_MTL_LABEL.LAB')
const encoding = ref('Unicode')
const description = ref('')
const outcome = ref<Outcome>('success')
const busy = ref(false)
const error = ref('')
const info = ref('預設查詢期間為近七日；選取列印歷程後可模擬物料標籤補印。')
const activity = ref<Array<{ time: string; id: string; lot: string; result: string; log: string; note: string }>>([])

const currentRows = computed(() => filters.value.mode === 'print' ? printRows.value : reprintRows.value)
const historyRows = computed(() => {
  if (!queried.value || queryError.value) return []
  const f = filters.value
  const equals = (value: string, expected: string) => value.toUpperCase() === expected.trim().toUpperCase()
  const lots = f.materialLot.split(',').map(value => value.trim().toUpperCase()).filter(Boolean)
  return currentRows.value.filter(row => {
    if (f.materialTypeOn && f.materialType.trim() && !equals(row.materialType, f.materialType)) return false
    if (f.materialNoOn && f.materialNo.trim() && !equals(row.materialNo, f.materialNo)) return false
    if (f.materialLotOn && lots.length && !lots.includes(row.materialLotNo.toUpperCase())) return false
    if (f.labelTypeOn && f.labelType.trim() && !equals(row.labelType, f.labelType)) return false
    if (f.labelNoOn && f.labelNo.trim() && !equals(row.labelNo, f.labelNo)) return false
    // The native Form sends PlanFinishDateFrom/To; wsMTL only reads PrintDate_Start/End.
    // Therefore the range is not applied by the active Form -> Service -> Core path.
    return true
  })
})
const activityRows = computed(() => activity.value)

function allowDev(): boolean {
  if (dev.value) return true
  error.value = '本頁只提供 DEV 假資料預覽；未連 MES Service、標籤軟體、印表機或資料庫。'
  return false
}
function resetPreview(): void {
  filters.value = defaultFilters()
  const rows = fixtureRows()
  printRows.value = dev.value ? rows.print : []
  reprintRows.value = dev.value ? rows.reprint : []
  queried.value = false
  queryError.value = ''
  activeRow.value = null
  showDialog.value = false
  previewLoaded.value = false
  labelItems.value = []
  printerName.value = 'DEV Preview'
  labelSoftware.value = 'CodeSoft'
  formatFileName.value = 'DEV_MTL_LABEL.LAB'
  encoding.value = 'Unicode'
  description.value = ''
  outcome.value = 'success'
  activity.value = []
  error.value = ''
  info.value = '已還原 WP625 DEV 假資料。'
}
function runQuery(): void {
  error.value = ''
  queryError.value = ''
  if (!allowDev()) return
  queried.value = true
  activeRow.value = null
  if (filters.value.materialLotOn && filters.value.materialLot.trim()) {
    queryError.value = 'DEV 模擬舊 Core 查詢失敗：MaterialLotNo 條件字串缺少左側引號。'
    error.value = queryError.value
    info.value = '已停止顯示查詢列；原始 SQL 會因批號條件格式錯誤而失敗。'
    return
  }
  info.value = `${filters.value.mode === 'print' ? '原列印' : '補印'}歷程已載入 ${historyRows.value.length} 筆。日期欄位已保留，但原 Form／Service 參數名不一致，查詢實際沒有套用日期範圍。`
}
function selectRow(row: HistoryRow): void { activeRow.value = row }
function openReprint(): void {
  error.value = ''
  if (!allowDev()) return
  if (!activeRow.value) { error.value = '請先選取一筆物料列印歷程。'; return }
  showDialog.value = true
  previewLoaded.value = false
  labelItems.value = []
  description.value = ''
  printerName.value = 'DEV Preview'
  labelSoftware.value = 'CodeSoft'
  formatFileName.value = 'DEV_MTL_LABEL.LAB'
  outcome.value = 'success'
  info.value = `已帶入 ${activeRow.value.materialNo}／${activeRow.value.materialLotNo}／${activeRow.value.labelPrintId}。`
}
function loadOriginalAndCurrentLabelData(): void {
  error.value = ''
  if (!allowDev() || !activeRow.value) return
  const row = activeRow.value
  previewLoaded.value = true
  if (!printRows.value.some(item => item.labelPrintId === row.labelPrintId)) {
    labelItems.value = []
    error.value = '選取的是 RePrintProgress 記錄；子 Form 仍以 LabelPrintID 從原 TBLMTLLABELPRINTLOG 重載，找不到該原列，沒有標籤資料可列印。'
    info.value = '已呈現舊流程的來源列不一致；可關閉後改查 PrintProgress。'
    return
  }
  // Native child form reloads the selected print-log row, then calls GetLabelValue for current data.
  labelItems.value = [
    { position: 1, itemName: 'MATERIALNO', labelValue: row.materialNo, memo: '', description: '由目前物料主檔重取' },
    { position: 2, itemName: 'MATERIALLOTNO', labelValue: row.materialLotNo, memo: '', description: '目前物料批號' },
    { position: 3, itemName: 'MATERIALTYPE', labelValue: row.materialType, memo: '', description: '物料類別' },
    { position: 4, itemName: 'VENDORNAME', labelValue: row.vendorName, memo: '', description: '目前供應商資料' },
  ]
  printerName.value = 'DEV Preview'
  labelSoftware.value = row.printApplication.toUpperCase().includes('BARTENDER') ? 'BarTender' : 'CodeSoft'
  formatFileName.value = row.labelNo === 'MTL-LBL-CHEM-A' ? 'DEV_CHEM_A.LAB' : 'DEV_MATERIAL.BTW'
  info.value = '已依來源列重載示意資料；標籤值使用目前物料／批號資訊，不是原始列印快照。'
}
function nowText(): string {
  const now = new Date()
  return new Date(now.getTime() - now.getTimezoneOffset() * 60_000).toISOString().slice(0, 19).replace('T', ' ')
}
function simulatePrint(): void {
  error.value = ''
  if (!allowDev() || busy.value) return
  const source = activeRow.value
  if (!source) { error.value = '找不到來源列印歷程。'; return }
  if (!previewLoaded.value || !labelItems.value.length) { error.value = '請先按 Confirm 載入原列印記錄及目前標籤值。'; return }
  if (!description.value.trim()) { error.value = '補印原因 RePrintDesc 為必填。'; return }

  busy.value = true
  window.setTimeout(() => {
    if (outcome.value !== 'success') {
      const log = outcome.value === 'log-error' ? 'MES log 寫入失敗' : '未呼叫 log Service'
      const note = outcome.value === 'printer-warning'
        ? '列印 helper 回傳值不是「列印完成!」，舊 Form 不寫補印 log。'
        : outcome.value === 'printer-error'
          ? '列印未成功，舊 Form 不寫補印 log。'
          : '實體列印已返回成功，但補印 log Service 失敗；沒有復原已列印標籤。'
      activity.value.unshift({ time: nowText(), id: source.labelPrintId, lot: source.materialLotNo, result: outcome.value === 'log-error' ? '列印成功' : '列印未成功', log, note })
      error.value = outcome.value === 'log-error' ? 'DEV 模擬列印已成功，但補印記錄失敗；已印標籤不能回滾。' : 'DEV 模擬列印回傳非成功結果；依舊 Form 不新增補印記錄。'
      busy.value = false
      return
    }

    const newId = `DEV-MTL-625-RP-${Date.now().toString().slice(-8)}`
    const original = printRows.value.find(row => row.labelPrintId === source.labelPrintId)
    if (original) original.rePrintStatus = 1
    reprintRows.value.unshift({
      ...source, id: newId, labelPrintId: newId, labelSource: 5, printDate: nowText(), printUserNo: 'DEV-USER',
      printComputerName: 'DEV-WORKSTATION', printApplication: labelSoftware.value.toUpperCase(), printLabelQty: 1,
      rePrintStatus: null, rePrintDescription: description.value.trim(),
    })
    activity.value.unshift({ time: nowText(), id: newId, lot: source.materialLotNo, result: 'DEV 列印成功', log: '補印 log 成功', note: original ? '原 PrintLog.RePrintStatus=1，新增 MTL RePrintLog；內容取目前標籤值' : '來源是 RePrintLog；原 PrintLog 更新不檢查 affected rows，仍新增補印記錄' })
    info.value = `已模擬成功回覆並新增補印記錄 ${newId}；只改 DEV 記憶體假資料。`
    showDialog.value = false
    busy.value = false
  }, 180)
}
</script>

<template>
  <section class="wp625-page">
    <header class="page-head"><div><p class="eyebrow">WIP / WP625</p><h1>物料列印歷程查詢及補印作業</h1><p class="subtitle">依 MaterialType／MaterialNo／MaterialLotNo 查詢原列印或補印紀錄，使用目前標籤資料模擬補印。</p></div><div class="head-actions"><span class="dev-pill">DEV 假資料｜不啟動印表工具</span><button type="button" @click="resetPreview">還原 DEV</button><button type="button" @click="$emit('close')">關閉</button></div></header>
    <div class="source-strip"><span><b>Native</b> frmMTLPrtHisAndRePrt</span><span><b>Reprint</b> WP_MTLLabelRePrint.frmMTLLabelRePrint</span><span><b>Source</b> LabelSource=5／物料</span><span><b>Tables</b> TBLMTLLABELPRINTLOG／TBLMTLLABELREPRINTLOG</span></div>

    <section class="panel filters-panel">
      <div class="mode-row"><b>Progress</b><label><input v-model="filters.mode" type="radio" value="print" /> PrintProgress</label><label><input v-model="filters.mode" type="radio" value="reprint" /> RePrintProgress</label><span>預設 PrintProgress；日期範圍依 Form 原值保留</span></div>
      <div class="filters-grid">
        <label class="check-filter"><input v-model="filters.materialTypeOn" type="checkbox" /><span>MaterialType</span><select v-model="filters.materialType" :disabled="!filters.materialTypeOn"><option value="">全部物料類型</option><option>CHEMICAL</option><option>ELECTRONIC</option><option>PACKAGING</option></select></label>
        <label class="check-filter"><input v-model="filters.materialNoOn" type="checkbox" /><span>MaterialNo</span><select v-model="filters.materialNo" :disabled="!filters.materialNoOn"><option value="">全部物料</option><option>MAT-DEV-625-A</option><option>MAT-DEV-625-B</option><option>MAT-DEV-625-C</option></select></label>
        <label class="check-filter"><input v-model="filters.materialLotOn" type="checkbox" /><span>MaterialLotNo</span><input v-model="filters.materialLot" :disabled="!filters.materialLotOn" placeholder="可用逗號輸入多筆" /></label>
        <label class="check-filter"><input v-model="filters.labelTypeOn" type="checkbox" /><span>LabelType</span><select v-model="filters.labelType" :disabled="!filters.labelTypeOn"><option value="">全部標籤類型</option><option>RAW MATERIAL LABEL</option><option>COMPONENT LABEL</option><option>CHEMICAL LABEL</option></select></label>
        <label class="check-filter"><input v-model="filters.labelNoOn" type="checkbox" /><span>LabelNo</span><select v-model="filters.labelNo" :disabled="!filters.labelNoOn"><option value="">全部標籤</option><option>MTL-LBL-CHEM-A</option><option>MTL-LBL-ELEC-B</option><option>MTL-LBL-CHEM-C</option></select></label>
        <label class="date-filter"><span>PrintDate From</span><input v-model="filters.from" type="date" /></label>
        <label class="date-filter"><span>PrintDate To</span><input v-model="filters.to" type="date" /></label>
      </div>
      <div class="filter-footer"><p>來源缺陷：Form 傳 PlanFinishDateFrom／To，但 wsMTL 讀 PrintDate_Start／End，舊查詢不套日期。輸入 MaterialLotNo 時 Core SQL 少左引號，DEV 會示範查詢失敗。</p><button class="primary" type="button" :disabled="!developmentPreview" @click="runQuery">Query</button></div>
    </section>

    <section class="panel results-panel"><div class="section-title"><div><h2>{{ filters.mode === 'print' ? '物料原列印歷程' : '物料補印歷程' }}（{{ historyRows.length }}）</h2><p>Legacy Core 以 SELECT * 查詢；無穩定排序、分頁與上限。選列後按 RePrint_1。</p></div><button type="button" :disabled="!activeRow || !developmentPreview" @click="openReprint">RePrint_1</button></div>
      <div class="table-wrap"><table><thead><tr><th>LabelPrintID</th><th>LabelSource</th><th>LabelType</th><th>LabelNo</th><th>MaterialType</th><th>MaterialNo</th><th>MaterialLotNo</th><th>VendorNo</th><th>VendorName</th><th>PrintKeyField</th><th>PrintKeyValue</th><th>PrintUserNo</th><th>PrintComputerName</th><th>PrintApplication</th><th>PrintDate</th><th>PrintLabelQty</th><th>RePrintStatus</th><th>RePrintDescription</th></tr></thead><tbody>
        <tr v-for="row in historyRows" :key="row.id" :class="{ active: activeRow?.id === row.id }" @click="selectRow(row)" @dblclick="openReprint"><td>{{ row.labelPrintId }}</td><td>{{ row.labelSource }}</td><td>{{ row.labelType }}</td><td>{{ row.labelNo }}</td><td>{{ row.materialType }}</td><td>{{ row.materialNo }}</td><td>{{ row.materialLotNo }}</td><td>{{ row.vendorNo }}</td><td>{{ row.vendorName }}</td><td>{{ row.printKeyField }}</td><td>{{ row.printKeyValue }}</td><td>{{ row.printUserNo }}</td><td>{{ row.printComputerName }}</td><td>{{ row.printApplication }}</td><td>{{ row.printDate }}</td><td class="num">{{ row.printLabelQty }}</td><td>{{ row.rePrintStatus ?? '—' }}</td><td>{{ row.rePrintDescription }}</td></tr>
        <tr v-if="!historyRows.length"><td colspan="18" class="empty">{{ queryError || (queried ? '查無符合歷程' : '設定條件後按 Query') }}</td></tr>
      </tbody></table></div>
    </section>

    <section class="panel activity-panel"><div class="section-title"><div><h2>DEV 補印結果</h2><p>原生 Form 只在列印 helper 回傳「列印完成!」時寫 log。</p></div><label>情境<select v-model="outcome"><option value="success">成功訊息「列印完成!」</option><option value="printer-warning">列印回傳警告字串</option><option value="printer-error">列印失敗／非成功訊息</option><option value="log-error">列印成功但 log 失敗</option></select></label></div><div class="table-wrap activity-wrap"><table><thead><tr><th>時間</th><th>LabelPrintID</th><th>MaterialLotNo</th><th>列印結果</th><th>Log 結果</th><th>說明</th></tr></thead><tbody><tr v-for="(row,index) in activityRows" :key="row.id + index"><td>{{ row.time }}</td><td>{{ row.id }}</td><td>{{ row.lot }}</td><td>{{ row.result }}</td><td>{{ row.log }}</td><td>{{ row.note }}</td></tr><tr v-if="!activityRows.length"><td colspan="6" class="empty">尚未執行補印模擬</td></tr></tbody></table></div></section>
    <p v-if="error" class="feedback error" role="alert">{{ error }}</p><p v-else-if="info" class="feedback success" role="status">{{ info }}</p>
    <footer class="boundary">公司端 DEV only：不連 MES Service、Oracle、PostgreSQL、實體標籤機或 CodeSoft／BarTender。原生流程先印後寫補印歷程，列印成功而 DB 寫入失敗時不能回滾實體標籤。</footer>

    <div v-if="showDialog" class="modal-backdrop" role="presentation"><section class="reprint-dialog" role="dialog" aria-modal="true" aria-labelledby="reprint-title"><header><div><p class="eyebrow">WP_MTLLabelRePrint / DEV</p><h2 id="reprint-title">物料標籤補印</h2><p>{{ activeRow?.labelPrintId }}｜{{ activeRow?.materialNo }}｜{{ activeRow?.materialLotNo }}｜LabelSource=5</p></div><button type="button" :disabled="busy" @click="showDialog = false">關閉</button></header>
      <div class="reprint-fields"><label><span>MaterialNo</span><input :value="activeRow?.materialNo" readonly /></label><label><span>MaterialLotNo</span><input :value="activeRow?.materialLotNo" readonly /></label><label><span>LabelType／LabelNo</span><input :value="`${activeRow?.labelType ?? ''}／${activeRow?.labelNo ?? ''}`" readonly /></label><label><span>PrinterName</span><input v-model="printerName" /></label><label><span>LabelSoftware</span><select v-model="labelSoftware"><option>CodeSoft</option><option>BarTender</option></select></label><label><span>FormatFileName</span><input v-model="formatFileName" /></label><label><span>Encoding</span><select v-model="encoding"><option>Default</option><option>ASCII</option><option>BigEndianUnicode</option><option>Unicode</option><option>UTF7</option><option>UTF8</option></select></label><label class="description-field"><span>RePrintDesc（必填）</span><textarea v-model="description" rows="2" /></label></div>
      <div class="confirm-row"><button type="button" :disabled="busy" @click="loadOriginalAndCurrentLabelData">Confirm／重載列印列與目前標籤值</button><span v-if="previewLoaded">已載入 {{ labelItems.length }} 個值；這是目前資料，不是歷史 snapshot。</span><span v-else>尚未載入</span></div>
      <div class="table-wrap"><table><thead><tr><th>Position</th><th>ItemName</th><th>目前 LabelValue</th><th>Memo</th><th>Description</th></tr></thead><tbody><tr v-for="item in labelItems" :key="item.position"><td>{{ item.position }}</td><td>{{ item.itemName }}</td><td>{{ item.labelValue }}</td><td>{{ item.memo }}</td><td>{{ item.description }}</td></tr><tr v-if="!labelItems.length"><td colspan="5" class="empty">按 Confirm 讀取標籤值</td></tr></tbody></table></div>
      <div class="print-action"><span>DEV 使用本機預覽值；不呼叫本機列印程式。</span><div><button type="button" :disabled="busy" @click="showDialog = false">取消</button><button class="primary" type="button" :disabled="busy || !developmentPreview" @click="simulatePrint">{{ busy ? '處理中…' : '模擬列印並寫 DEV 歷程' }}</button></div></div>
    </section></div>
  </section>
</template>

<style scoped>
.wp625-page{height:100%;min-height:680px;display:flex;flex-direction:column;gap:8px;overflow:auto;padding:10px 12px;background:#f5f6f8;color:#253142;font:12px/1.4 "Segoe UI",Arial,sans-serif;box-sizing:border-box}.page-head{display:flex;justify-content:space-between;align-items:flex-start;gap:12px}.eyebrow{margin:0;color:#738092;font-size:11px;letter-spacing:.08em}.page-head h1{margin:2px 0;font-size:20px;font-weight:600}.subtitle{margin:2px 0;color:#687486}.head-actions,.section-title,.filter-footer,.mode-row,.confirm-row,.print-action,.print-action>div{display:flex;align-items:center;gap:8px;flex-wrap:wrap}.head-actions button,.panel button,.reprint-dialog button{height:28px;padding:0 9px;border:1px solid #aeb6c2;border-radius:3px;background:linear-gradient(#fff,#f3f5f6);color:#263548;font:inherit;cursor:pointer;white-space:nowrap}.panel button:disabled,.head-actions button:disabled,.reprint-dialog button:disabled{opacity:.5;cursor:not-allowed}.dev-pill{padding:5px 9px;border:1px solid #e5d09a;border-radius:12px;background:#fff7df;color:#795c18;font-size:11px}.source-strip{display:flex;gap:7px;flex-wrap:wrap}.source-strip span,.panel{border:1px solid #c8ced7;border-radius:3px;background:#fff;box-shadow:0 1px 2px #1520310d}.source-strip span{padding:4px 7px;color:#667386;font-size:10px}.source-strip b{margin-right:4px;color:#34445c}.panel{min-width:0;padding:8px 9px}.filters-panel{display:flex;flex-direction:column;gap:8px}.mode-row{padding:5px 7px;border:1px solid #d9dee5;background:#f7f8fa}.mode-row>b{margin-right:5px}.mode-row>span{margin-left:auto;color:#778393;font-size:10px}.mode-row label{display:flex;align-items:center;gap:3px}.filters-grid{display:grid;grid-template-columns:repeat(4,minmax(180px,1fr));gap:7px}.check-filter,.date-filter,.reprint-fields label{display:grid;grid-template-columns:20px 1fr;align-items:center;gap:4px;min-width:0}.check-filter>span,.date-filter>span,.reprint-fields label>span{color:#5c6674;font-size:10px}.check-filter select,.check-filter input:not([type=checkbox]),.date-filter input,.reprint-fields input,.reprint-fields select,.reprint-fields textarea,.activity-panel select{grid-column:2;min-width:0;height:27px;padding:3px 6px;border:1px solid #aeb6c2;border-radius:2px;background:#fff;color:#243246;font:inherit}.check-filter input[type=checkbox]{grid-column:1;grid-row:1}.check-filter select,.check-filter input:not([type=checkbox]){grid-row:2}.date-filter{grid-template-columns:1fr}.date-filter input{grid-column:1}.filter-footer{justify-content:space-between}.filter-footer p{margin:0;color:#795c18;font-size:10px;max-width:82%}.primary{border-color:#426a9c!important;background:#4c76aa!important;color:#fff!important}.results-panel,.activity-panel{display:flex;flex-direction:column;gap:7px;flex:1;min-height:250px}.section-title{justify-content:space-between}.section-title h2{margin:0;font-size:13px;color:#334156}.section-title p{margin:1px 0;color:#718095;font-size:10px}.section-title label{display:flex;align-items:center;gap:5px}.table-wrap{min-height:100px;overflow:auto;border:1px solid #d5dae1}.table-wrap table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:10px}.table-wrap th,.table-wrap td{padding:4px 6px;border:1px solid #d2d8e0;text-align:left}.table-wrap th{position:sticky;top:0;background:#eef1f5;color:#48566a;z-index:1}.table-wrap tbody tr{cursor:pointer}.table-wrap tbody tr:hover td{background:#f3f7fb}.table-wrap tbody tr.active td{background:#fff0ad}.num{text-align:right!important}.empty{text-align:center!important;color:#828d9b!important;padding:13px!important;cursor:default}.activity-wrap{max-height:150px}.feedback{margin:0;padding:6px 8px;border-radius:3px;font-size:11px}.feedback.error{color:#922d26;background:#fff0ef;border:1px solid #e7c1bd}.feedback.success{color:#25623d;background:#edf8f0;border:1px solid #bbddc4}.boundary{margin:0;color:#876b2d;font-size:10px}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:flex;align-items:center;justify-content:center;padding:20px;background:#15203185}.reprint-dialog{display:flex;flex-direction:column;gap:9px;width:min(1180px,96vw);max-height:94vh;overflow:auto;padding:12px;border:1px solid #9da9b8;border-radius:5px;background:#f5f6f8;color:#253142;box-shadow:0 16px 50px #10182055}.reprint-dialog>header{display:flex;justify-content:space-between;align-items:flex-start;gap:12px}.reprint-dialog h2{margin:2px 0;font-size:18px}.reprint-dialog header p:last-child{margin:2px 0;color:#687486}.reprint-fields{display:grid;grid-template-columns:repeat(4,minmax(160px,1fr));gap:7px}.reprint-fields label{grid-template-columns:1fr}.reprint-fields input,.reprint-fields select,.reprint-fields textarea{grid-column:1}.reprint-fields textarea{height:auto;resize:vertical}.description-field{grid-column:span 2}.confirm-row span,.print-action>span{color:#718095;font-size:10px}.print-action{justify-content:space-between;padding-top:7px;border-top:1px solid #d9dee5}.print-action>div{justify-content:flex-end}
@media(max-width:1050px){.filters-grid{grid-template-columns:repeat(2,minmax(180px,1fr))}.reprint-fields{grid-template-columns:repeat(2,minmax(160px,1fr))}}
@media(max-width:680px){.filters-grid,.reprint-fields{grid-template-columns:1fr}.description-field{grid-column:span 1}.mode-row>span{margin-left:0}.filter-footer,.print-action{align-items:stretch;flex-direction:column}.filter-footer p{max-width:none}.print-action>div{justify-content:flex-end}}
</style>
