<script setup lang="ts">
import { computed, ref } from 'vue'

type QueryMode = 'print' | 'reprint'
type Outcome = 'normal' | 'printer-return-warning' | 'printer-exception' | 'audit-log-fail'
type LabelItem = { itemName: string; labelValue: string }
type PrintRow = {
  id: string; labelPrintId: string; labelSource: number; labelType: string; labelNo: string
  moNo: string; productNo: string; productVersion: string; opNo: string; lotNo: string
  printKeyField: string; printKeyValue: string; printUserNo: string; printComputerName: string
  printApplication: string; printDate: string; printLabelQty: number; rePrintStatus: number | null
  rePrintDescription: string; labelContent: string; labelItems: LabelItem[]; customerNo: string
}
type LabelChoice = { id: string; lotNo: string; componentNo: string; labelSource: number; labelType: string; labelNo: string; printerName: string; formatFileName: string; labelSoftware: string; description: string }
type FilterState = {
  customer: boolean; customerNo: string; product: boolean; productNo: string; op: boolean; opNo: string
  source: boolean; labelSource: string; type: boolean; labelType: string; label: boolean; labelNo: string
  mo: boolean; moNo: string; lot: boolean; lotNo: string; from: string; to: string; mode: QueryMode
}

const props = defineProps<{ developmentPreview: boolean }>()
defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview)

function snapshotXml(labelPrintId: string, labelNo: string, items: LabelItem[]): string {
  const rows = items.map(item => `<item_d itemname="${item.itemName}" itemvalue="${item.labelValue}" />`).join('')
  return `<?xml version="1.0" encoding="utf-8"?><labelcontent><labelheader><labelprintid>${labelPrintId}</labelprintid></labelheader><parameter><item name="labelno" value="${labelNo}" /><labeldata type="Detail">${rows}</labeldata></parameter></labelcontent>`
}

function initialPrintRows(): PrintRow[] {
  const one: LabelItem[] = [
    { itemName: 'LOTNO', labelValue: 'LOT-DEV-624-001' },
    { itemName: 'PRODUCTNO', labelValue: 'PRD-DEV-624-A' },
    { itemName: 'MONO', labelValue: 'MO-DEV-624-01' },
    { itemName: 'OPNO', labelValue: 'OP-DEV-20' },
  ]
  const two: LabelItem[] = [
    { itemName: 'LOTNO', labelValue: 'LOT-DEV-624-002' },
    { itemName: 'PRODUCTNO', labelValue: 'PRD-DEV-624-B' },
    { itemName: 'MONO', labelValue: 'MO-DEV-624-02' },
    { itemName: 'OPNO', labelValue: 'OP-DEV-30' },
  ]
  return [
    { id: 'p1', labelPrintId: 'DEV-PRD-624-PRINT-001', labelSource: 1, labelType: 'LOT LABEL', labelNo: 'LBL-DEV-LOT-A', moNo: 'MO-DEV-624-01', productNo: 'PRD-DEV-624-A', productVersion: 'A1', opNo: 'OP-DEV-20', lotNo: 'LOT-DEV-624-001', printKeyField: 'LOTNO', printKeyValue: 'LOT-DEV-624-001', printUserNo: 'DEV-USER', printComputerName: 'DEV-OFFICE', printApplication: 'CODESOFT', printDate: '2026-11-30 09:12:00', printLabelQty: 1, rePrintStatus: 0, rePrintDescription: '', labelContent: snapshotXml('DEV-PRD-624-PRINT-001', 'LBL-DEV-LOT-A', one), labelItems: one, customerNo: 'CUST-DEV-A' },
    { id: 'p2', labelPrintId: 'DEV-PRD-624-PRINT-002', labelSource: 1, labelType: 'LOT LABEL', labelNo: 'LBL-DEV-LOT-A', moNo: 'MO-DEV-624-01', productNo: 'PRD-DEV-624-A', productVersion: 'A1', opNo: 'OP-DEV-30', lotNo: 'LOT-DEV-624-001', printKeyField: 'LOTNO', printKeyValue: 'LOT-DEV-624-001', printUserNo: 'DEV-USER2', printComputerName: 'DEV-WS-02', printApplication: 'BARTENDER', printDate: '2026-11-28 15:44:00', printLabelQty: 1, rePrintStatus: 1, rePrintDescription: 'DEV 已補印外箱標示', labelContent: snapshotXml('DEV-PRD-624-PRINT-002', 'LBL-DEV-LOT-A', one), labelItems: one, customerNo: 'CUST-DEV-A' },
    { id: 'p3', labelPrintId: 'DEV-PRD-624-PRINT-003', labelSource: 1, labelType: 'PRODUCT LABEL', labelNo: 'LBL-DEV-UNIT-B', moNo: 'MO-DEV-624-02', productNo: 'PRD-DEV-624-B', productVersion: 'B2', opNo: 'OP-DEV-30', lotNo: 'LOT-DEV-624-002', printKeyField: 'LOTNO', printKeyValue: 'LOT-DEV-624-002', printUserNo: 'DEV-USER', printComputerName: 'DEV-OFFICE', printApplication: 'CODESOFT', printDate: '2026-11-27 11:06:00', printLabelQty: 1, rePrintStatus: 0, rePrintDescription: '', labelContent: '', labelItems: [], customerNo: 'CUST-DEV-B' },
    { id: 'p4', labelPrintId: 'DEV-PRD-624-PRINT-004', labelSource: 1, labelType: 'BOX LABEL', labelNo: 'LBL-DEV-BOX-C', moNo: 'MO-DEV-624-03', productNo: 'PRD-DEV-624-C', productVersion: 'C1', opNo: 'OP-DEV-40', lotNo: 'LOT-DEV-624-003', printKeyField: 'LOTNO', printKeyValue: 'LOT-DEV-624-003', printUserNo: 'DEV-USER', printComputerName: 'DEV-OFFICE', printApplication: 'CODESOFT', printDate: '2026-11-15 16:08:00', printLabelQty: 1, rePrintStatus: 0, rePrintDescription: '', labelContent: snapshotXml('DEV-PRD-624-PRINT-004', 'LBL-DEV-BOX-C', two), labelItems: two, customerNo: 'CUST-DEV-C' },
  ]
}

function initialReprintRows(): PrintRow[] {
  const items = [{ itemName: 'LOTNO', labelValue: 'LOT-DEV-624-001' }, { itemName: 'PRODUCTNO', labelValue: 'PRD-DEV-624-A' }, { itemName: 'MONO', labelValue: 'MO-DEV-624-01' }]
  return [{ id: 'r1', labelPrintId: 'DEV-PRD-624-REPRINT-001', labelSource: 1, labelType: 'LOT LABEL', labelNo: 'LBL-DEV-LOT-A', moNo: 'MO-DEV-624-01', productNo: 'PRD-DEV-624-A', productVersion: 'A1', opNo: 'OP-DEV-20', lotNo: 'LOT-DEV-624-001', printKeyField: 'LOTNO', printKeyValue: 'LOT-DEV-624-001', printUserNo: 'DEV-USER', printComputerName: 'DEV-OFFICE', printApplication: 'CODESOFT', printDate: '2026-11-30 09:25:00', printLabelQty: 1, rePrintStatus: null, rePrintDescription: 'DEV 因標籤污損補印', labelContent: snapshotXml('DEV-PRD-624-REPRINT-001', 'LBL-DEV-LOT-A', items), labelItems: items, customerNo: 'CUST-DEV-A' }]
}

const customers = [{ value: 'CUST-DEV-A', label: 'CUST-DEV-A｜星河電子' }, { value: 'CUST-DEV-B', label: 'CUST-DEV-B｜新曜科技' }, { value: 'CUST-DEV-C', label: 'CUST-DEV-C｜遠望工業' }]
const products = [{ value: 'PRD-DEV-624-A', label: 'PRD-DEV-624-A｜控制板' }, { value: 'PRD-DEV-624-B', label: 'PRD-DEV-624-B｜電源模組' }, { value: 'PRD-DEV-624-C', label: 'PRD-DEV-624-C｜外箱組' }]
const ops = [{ value: 'OP-DEV-20', label: 'OP-DEV-20｜SMT' }, { value: 'OP-DEV-30', label: 'OP-DEV-30｜組裝' }, { value: 'OP-DEV-40', label: 'OP-DEV-40｜包裝' }]
const labelSources = [{ value: '1', label: '1｜產品' }, { value: '2', label: '2｜元件' }]
const labelTypes = ['LOT LABEL', 'PRODUCT LABEL', 'BOX LABEL']
const labelNos = ['LBL-DEV-LOT-A', 'LBL-DEV-UNIT-B', 'LBL-DEV-BOX-C']
const mappingRows: LabelChoice[] = [
  { id: 'm1', lotNo: 'LOT-DEV-624-001', componentNo: '', labelSource: 1, labelType: 'LOT LABEL', labelNo: 'LBL-DEV-LOT-A', printerName: 'DEV Preview', formatFileName: 'DEV_LOT_A.LAB', labelSoftware: 'CodeSoft', description: '產品專屬標籤對照' },
  { id: 'm2', lotNo: 'LOT-DEV-624-002', componentNo: '', labelSource: 1, labelType: 'PRODUCT LABEL', labelNo: 'LBL-DEV-UNIT-B', printerName: 'DEV Zebra 01', formatFileName: 'DEV_UNIT_B.BTW', labelSoftware: 'BarTender', description: 'ProductNo=* 通用標籤對照' },
]

function dateInput(date: Date): string {
  return new Date(date.getTime() - date.getTimezoneOffset() * 60_000).toISOString().slice(0, 16)
}
function defaultFilters(): FilterState {
  const now = new Date()
  return { customer: false, customerNo: '', product: false, productNo: '', op: false, opNo: '', source: false, labelSource: '', type: false, labelType: '', label: false, labelNo: '', mo: false, moNo: '', lot: false, lotNo: '', from: dateInput(new Date(now.getTime() - 7 * 86_400_000)), to: dateInput(now), mode: 'print' }
}

const filters = ref<FilterState>(defaultFilters())
const printRows = ref<PrintRow[]>(dev.value ? initialPrintRows() : [])
const reprintRows = ref<PrintRow[]>(dev.value ? initialReprintRows() : [])
const queried = ref(false)
const activeRow = ref<PrintRow | null>(null)
const showReprint = ref(false)
const candidateLoaded = ref(false)
const candidates = ref<LabelChoice[]>([])
const selectedCandidateId = ref('')
const description = ref('')
const printerName = ref('DEV Preview')
const componentNo = ref('')
const software = ref('CodeSoft')
const encoding = ref('Unicode')
const outcome = ref<Outcome>('normal')
const busy = ref(false)
const error = ref('')
const info = ref('預設查詢期間為近七天；選取歷程列後可開啟 DEV 補印模擬。')
const activity = ref<Array<{ time: string; labelPrintId: string; lotNo: string; printer: string; print: string; log: string; note: string }>>([])

const currentRows = computed(() => filters.value.mode === 'print' ? printRows.value : reprintRows.value)
const historyRows = computed(() => {
  if (!queried.value) return []
  const f = filters.value
  const from = new Date(f.from).getTime()
  const to = new Date(f.to).getTime()
  const eq = (actual: string, expected: string) => actual.toLocaleUpperCase() === expected.trim().toLocaleUpperCase()
  return currentRows.value.filter(row => {
    const printTime = new Date(row.printDate.replace(' ', 'T')).getTime()
    if (Number.isNaN(from) || Number.isNaN(to) || printTime < from || printTime > to) return false
    // Legacy Core accepts CustomerNo but its SQL condition is commented out; preserve that observable behavior.
    if (f.product && f.productNo.trim() && !eq(row.productNo, f.productNo)) return false
    if (f.op && f.opNo.trim() && !eq(row.opNo, f.opNo)) return false
    if (f.source && f.labelSource && String(row.labelSource) !== f.labelSource) return false
    if (f.type && f.labelType.trim() && !eq(row.labelType, f.labelType)) return false
    if (f.label && f.labelNo.trim() && !eq(row.labelNo, f.labelNo)) return false
    if (f.mo && f.moNo.trim() && !eq(row.moNo, f.moNo)) return false
    if (f.lot && f.lotNo.trim() && !eq(row.lotNo, f.lotNo)) return false
    return true
  })
})
const selectedCandidate = computed(() => candidates.value.find(item => item.id === selectedCandidateId.value) ?? null)
const activeSnapshot = computed(() => activeRow.value?.labelItems ?? [])

function allowDev(): boolean {
  if (dev.value) return true
  error.value = '本頁僅提供 DEV 假資料預覽；未連 MES Service、標籤軟體或資料庫。'
  return false
}
function resetPreview(): void {
  filters.value = defaultFilters()
  printRows.value = dev.value ? initialPrintRows() : []
  reprintRows.value = dev.value ? initialReprintRows() : []
  queried.value = false
  activeRow.value = null
  showReprint.value = false
  candidateLoaded.value = false
  candidates.value = []
  selectedCandidateId.value = ''
  description.value = ''
  printerName.value = 'DEV Preview'
  componentNo.value = ''
  software.value = 'CodeSoft'
  encoding.value = 'Unicode'
  outcome.value = 'normal'
  activity.value = []
  error.value = ''
  info.value = '已還原 WP624 DEV 假資料。'
}
function runQuery(): void {
  error.value = ''
  if (!allowDev()) return
  const from = new Date(filters.value.from).getTime()
  const to = new Date(filters.value.to).getTime()
  if (Number.isNaN(from) || Number.isNaN(to) || from > to) { error.value = '請確認列印日期起訖。'; return }
  queried.value = true
  activeRow.value = null
  const ignoredCustomer = filters.value.customer && filters.value.customerNo.trim()
  info.value = `${filters.value.mode === 'print' ? '原列印' : '補印'}歷程已載入 ${historyRows.value.length} 筆。${ignoredCustomer ? '注意：原始 Core 接受 CustomerNo 但未套用此條件。' : ''}`
}
function chooseRow(row: PrintRow): void { activeRow.value = row }
function openReprint(): void {
  error.value = ''
  if (!allowDev()) return
  if (!activeRow.value) { error.value = '請先選取一筆列印歷程。'; return }
  showReprint.value = true
  candidateLoaded.value = false
  candidates.value = []
  selectedCandidateId.value = ''
  description.value = ''
  printerName.value = 'DEV Preview'
  software.value = 'CodeSoft'
  componentNo.value = ''
  outcome.value = 'normal'
  info.value = `已帶入 ${activeRow.value.lotNo}、LabelPrintID ${activeRow.value.labelPrintId} 及原列印內容快照。`
}
function loadLabelMapping(): void {
  error.value = ''
  if (!allowDev() || !activeRow.value) return
  const lotNo = activeRow.value.lotNo.trim().toUpperCase()
  const matched = mappingRows.filter(item => item.lotNo.toUpperCase() === lotNo)
  const fallback = matched.length ? matched : (activeRow.value.productNo === 'PRD-DEV-624-C' ? [] : mappingRows.filter(item => item.lotNo === 'LOT-DEV-624-002'))
  candidates.value = fallback.map(item => ({ ...item, lotNo: activeRow.value!.lotNo, componentNo: componentNo.value.trim() }))
  candidateLoaded.value = true
  selectedCandidateId.value = ''
  if (!candidates.value.length) {
    error.value = '找不到此批號可用的產品標籤對照；原 Core 先查產品專屬 mapping，再查 ProductNo=* 通用 mapping。'
    return
  }
  info.value = `載入 ${candidates.value.length} 筆 LabelSource=1 對照；請選取標籤列並核對保存的原列印快照。`
}
function selectMapping(item: LabelChoice): void {
  selectedCandidateId.value = item.id
  printerName.value = item.printerName
  software.value = item.labelSoftware
  if (!activeRow.value?.labelContent) error.value = '選取的列印歷程沒有 LabelContent 快照，無法依原流程重建補印內容。'
  else error.value = ''
}
function formatNow(): string {
  const now = new Date()
  return new Date(now.getTime() - now.getTimezoneOffset() * 60_000).toISOString().slice(0, 16).replace('T', ' ')
}
function addActivity(print: string, log: string, note: string): void {
  const row = activeRow.value
  if (!row) return
  activity.value.unshift({ time: formatNow(), labelPrintId: row.labelPrintId, lotNo: row.lotNo, printer: printerName.value, print, log, note })
}
function simulateReprint(): void {
  error.value = ''
  if (!allowDev() || busy.value) return
  const source = activeRow.value
  const mapping = selectedCandidate.value
  if (!source) { error.value = '請先選取來源列。'; return }
  if (!mapping) { error.value = '請先載入並選取標籤對照列。'; return }
  if (!description.value.trim()) { error.value = '補印原因為必填。'; return }
  if (!source.labelItems.length || !source.labelContent) { error.value = '原列印 LabelContent 快照為空；不產生新快照。'; return }

  busy.value = true
  window.setTimeout(() => {
    if (outcome.value === 'printer-exception') {
      addActivity('例外／中止', '未呼叫', '列印工具拋出 exception，舊 Form 不執行補印記錄 Service。')
      error.value = 'DEV 模擬標籤列印工具拋出 exception；未寫補印歷程。'
      busy.value = false
      return
    }
    const printResult = outcome.value === 'printer-return-warning' ? '回傳警告字串' : '列印呼叫返回'
    if (outcome.value === 'audit-log-fail') {
      addActivity(printResult, 'Service 失敗', '本機列印已返回，但歷程寫入失敗；舊 Form 呼叫端忽略 helper return 值。')
      error.value = 'DEV 模擬列印已返回、AddLabelRePrintLogByProduct 失敗；原 Form 不會回滾已列印標籤。'
      busy.value = false
      return
    }

    const newId = `DEV-PRD-624-RP-${Date.now().toString().slice(-8)}`
    const items = source.labelItems.map(item => ({ ...item }))
    const newRow: PrintRow = {
      ...source, id: newId, labelPrintId: newId, labelSource: 1, labelType: mapping.labelType,
      labelNo: mapping.labelNo, printKeyField: 'LOTNO', printKeyValue: source.lotNo,
      printUserNo: 'DEV-USER', printComputerName: 'DEV-WORKSTATION', printApplication: mapping.labelSoftware.toUpperCase(),
      printDate: formatNow(), printLabelQty: 1, rePrintStatus: null, rePrintDescription: description.value.trim(),
      labelContent: snapshotXml(newId, mapping.labelNo, items), labelItems: items,
    }
    reprintRows.value.unshift(newRow)
    const originalPrint = printRows.value.find(row => row.labelPrintId === source.labelPrintId)
    if (originalPrint) originalPrint.rePrintStatus = 1
    addActivity(printResult, '成功', originalPrint ? '原列印 RePrintStatus=1，新增補印快照' : '來源是補印歷程列；Core UPDATE 原列印表無 affected-row 檢查，仍新增補印紀錄')
    info.value = outcome.value === 'printer-return-warning'
      ? `列印工具回傳警告字串；舊 Form 未檢查 return value，仍新增補印紀錄 ${newId}。`
      : `已模擬列印及補印紀錄 ${newId}；只更新 DEV 假資料，沒有呼叫實體列印或 MES Service。`
    showReprint.value = false
    busy.value = false
  }, 180)
}
</script>

<template>
  <section class="wp624-page">
    <header class="page-head"><div><p class="eyebrow">WIP / WP624</p><h1>產品列印歷程查詢及補印作業</h1><p class="subtitle">查詢產品標籤原列印／補印歷程；選取原列印列後，使用保存的 LabelContent 快照模擬補印。</p></div><div class="head-actions"><span class="dev-pill">DEV 假資料｜不啟動印表工具</span><button type="button" @click="resetPreview">還原 DEV</button><button type="button" @click="$emit('close')">關閉</button></div></header>
    <div class="source-strip"><span><b>Native</b> frmPRDPrtHisAndRePrt</span><span><b>Read</b> tblWIPLabelPrintLog／tblWIPLabelRePrintLog</span><span><b>Reprint</b> WP_LabelRePrint.frmLabelRePrint</span><span><b>Scope</b> LabelSource=1 產品</span></div>

    <section class="panel filters-panel">
      <div class="mode-row"><b>歷程類型</b><label><input v-model="filters.mode" type="radio" value="print" /> PrintProgress（原列印）</label><label><input v-model="filters.mode" type="radio" value="reprint" /> RePrintProgress（補印）</label><span>預設近七天；Core 以 PRINTDATE BETWEEN 起訖時間查詢</span></div>
      <div class="filters-grid">
        <label class="check-filter"><input v-model="filters.customer" type="checkbox" /><span>CustomerNo</span><select v-model="filters.customerNo" :disabled="!filters.customer"><option value="">選取客戶</option><option v-for="item in customers" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
        <label class="check-filter"><input v-model="filters.product" type="checkbox" /><span>ProductNo</span><select v-model="filters.productNo" :disabled="!filters.product"><option value="">選取產品</option><option v-for="item in products" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
        <label class="check-filter"><input v-model="filters.op" type="checkbox" /><span>OPNo</span><select v-model="filters.opNo" :disabled="!filters.op"><option value="">選取站別</option><option v-for="item in ops" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
        <label class="check-filter"><input v-model="filters.source" type="checkbox" /><span>LabelSource</span><select v-model="filters.labelSource" :disabled="!filters.source"><option value="">選取來源</option><option v-for="item in labelSources" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
        <label class="check-filter"><input v-model="filters.type" type="checkbox" /><span>LabelType</span><select v-model="filters.labelType" :disabled="!filters.type"><option value="">選取類型</option><option v-for="item in labelTypes" :key="item" :value="item">{{ item }}</option></select></label>
        <label class="check-filter"><input v-model="filters.label" type="checkbox" /><span>LabelNo</span><select v-model="filters.labelNo" :disabled="!filters.label"><option value="">選取標籤</option><option v-for="item in labelNos" :key="item" :value="item">{{ item }}</option></select></label>
        <label class="check-filter"><input v-model="filters.mo" type="checkbox" /><span>MONo</span><input v-model="filters.moNo" :disabled="!filters.mo" placeholder="輸入工單" @blur="filters.moNo = filters.moNo.toUpperCase()" /></label>
        <label class="check-filter"><input v-model="filters.lot" type="checkbox" /><span>LotNo</span><input v-model="filters.lotNo" :disabled="!filters.lot" placeholder="輸入批號" @blur="filters.lotNo = filters.lotNo.toUpperCase()" /></label>
        <label class="date-filter"><span>PrintDate From</span><input v-model="filters.from" type="datetime-local" /></label>
        <label class="date-filter"><span>PrintDate To</span><input v-model="filters.to" type="datetime-local" /></label>
      </div>
      <div class="filter-footer"><p>CustomerNo 欄位保留原 Form 查詢條件；目前 Core 的 CustomerNo SQL 條件為註解，執行時不會篩選客戶。</p><button class="primary" type="button" :disabled="!developmentPreview" @click="runQuery">Query</button></div>
    </section>

    <section class="panel results-panel"><div class="section-title"><div><h2>{{ filters.mode === 'print' ? '產品原列印歷程' : '產品補印歷程' }}（{{ historyRows.length }}）</h2><p>來源 Core 使用 SELECT *，無 ORDER BY、分頁或資料筆數上限；LabelContent 等未顯示欄位仍供補印。</p></div><button type="button" :disabled="!activeRow || !developmentPreview" @click="openReprint">RePrint_1</button></div>
      <div class="table-wrap"><table><thead><tr><th>LabelPrintID</th><th>LabelSource</th><th>LabelType</th><th>LabelNo</th><th>MONo</th><th>ProductNo</th><th>ProductVersion</th><th>OPNo</th><th>LotNo</th><th>PrintKeyField</th><th>PrintKeyValue</th><th>PrintUserNo</th><th>PrintComputerName</th><th>PrintApplication</th><th>PrintDate</th><th>PrintLabelQty</th><th>RePrintStatus</th><th>RePrintDescription</th></tr></thead><tbody>
        <tr v-for="row in historyRows" :key="row.id" :class="{ active: activeRow?.id === row.id }" @click="chooseRow(row)" @dblclick="openReprint"><td>{{ row.labelPrintId }}</td><td>{{ row.labelSource }}</td><td>{{ row.labelType }}</td><td>{{ row.labelNo }}</td><td>{{ row.moNo }}</td><td>{{ row.productNo }}</td><td>{{ row.productVersion }}</td><td>{{ row.opNo }}</td><td>{{ row.lotNo }}</td><td>{{ row.printKeyField }}</td><td>{{ row.printKeyValue }}</td><td>{{ row.printUserNo }}</td><td>{{ row.printComputerName }}</td><td>{{ row.printApplication }}</td><td>{{ row.printDate }}</td><td class="num">{{ row.printLabelQty }}</td><td>{{ row.rePrintStatus ?? '—' }}</td><td>{{ row.rePrintDescription }}</td></tr>
        <tr v-if="!historyRows.length"><td colspan="18" class="empty">{{ queried ? '查無符合歷程' : '設定條件後按 Query' }}</td></tr>
      </tbody></table></div>
    </section>

    <section class="panel activity-panel"><div class="section-title"><div><h2>DEV 補印動作記錄</h2><p>列印成功與資料庫稽核是兩個步驟；若第二步失敗，實體標籤無法回收。</p></div></div><div class="table-wrap activity-wrap"><table><thead><tr><th>時間</th><th>原 LabelPrintID</th><th>LotNo</th><th>Printer</th><th>列印結果</th><th>補印記錄</th><th>說明</th></tr></thead><tbody><tr v-for="(row, index) in activity" :key="row.time + row.labelPrintId + index"><td>{{ row.time }}</td><td>{{ row.labelPrintId }}</td><td>{{ row.lotNo }}</td><td>{{ row.printer }}</td><td>{{ row.print }}</td><td>{{ row.log }}</td><td>{{ row.note }}</td></tr><tr v-if="!activity.length"><td colspan="7" class="empty">尚無 DEV 補印動作</td></tr></tbody></table></div></section>

    <div v-if="showReprint" class="modal-backdrop" role="presentation"><section class="reprint-dialog" role="dialog" aria-modal="true" aria-labelledby="reprint-title"><header><div><p class="eyebrow">WP_LabelRePrint / DEV</p><h2 id="reprint-title">產品標籤補印</h2><p>來源 {{ activeRow?.labelPrintId }}｜{{ activeRow?.lotNo }}｜LabelSource=1（產品）</p></div><button type="button" @click="showReprint = false">關閉</button></header>
      <div class="reprint-fields"><label><span>LotNo（唯讀）</span><input :value="activeRow?.lotNo" readonly /></label><label><span>ComponentNo（可空）</span><input v-model="componentNo" /></label><label><span>標籤來源</span><select disabled><option>1｜產品</option></select></label><label><span>LabelSoftware</span><input v-model="software" readonly /></label><label><span>PrinterName</span><select v-model="printerName"><option>DEV Preview</option><option>DEV Zebra 01</option><option>DEV Office Printer</option></select></label><label><span>Encoding</span><select v-model="encoding"><option>Default</option><option>ASCII</option><option>BigEndianUnicode</option><option>Unicode</option><option>UTF7</option><option>UTF8</option></select></label><label class="description-field"><span>補印原因（必填）</span><textarea v-model="description" rows="2" placeholder="說明補印原因" /></label></div>
      <div class="confirm-map"><button type="button" :disabled="busy" @click="loadLabelMapping">Confirm／依 Lot 載入標籤</button><span v-if="candidateLoaded">{{ candidates.length }} 筆對照</span><span v-else>尚未載入</span></div>
      <div class="reprint-columns"><div class="list-card"><h3>可用產品標籤對照</h3><div class="table-wrap"><table><thead><tr><th>LotNo</th><th>LabelType</th><th>LabelNo</th><th>Printer</th><th>FormatFileName</th><th>Software</th><th>Description</th></tr></thead><tbody><tr v-for="row in candidates" :key="row.id" :class="{ active: selectedCandidateId === row.id }" @click="selectMapping(row)"><td>{{ row.lotNo }}</td><td>{{ row.labelType }}</td><td>{{ row.labelNo }}</td><td>{{ row.printerName }}</td><td>{{ row.formatFileName }}</td><td>{{ row.labelSoftware }}</td><td>{{ row.description }}</td></tr><tr v-if="candidateLoaded && !candidates.length"><td colspan="7" class="empty">沒有產品標籤 mapping</td></tr><tr v-if="!candidateLoaded"><td colspan="7" class="empty">按 Confirm 後載入</td></tr></tbody></table></div></div><div class="list-card"><h3>保存的原列印內容快照（LabelPrintID {{ activeRow?.labelPrintId }}）</h3><div class="table-wrap"><table><thead><tr><th>Position</th><th>ItemName</th><th>LabelValue</th></tr></thead><tbody><tr v-for="(item, index) in activeSnapshot" :key="item.itemName + index"><td>{{ index + 1 }}</td><td>{{ item.itemName }}</td><td>{{ item.labelValue }}</td></tr><tr v-if="!activeSnapshot.length"><td colspan="3" class="empty">原記錄沒有 LabelContent</td></tr></tbody></table></div></div></div>
      <div class="print-action"><label><span>DEV 路徑模擬</span><select v-model="outcome" :disabled="busy"><option value="normal">列印返回／補印 log 成功</option><option value="printer-return-warning">列印工具回傳警告字串（舊碼仍記錄）</option><option value="printer-exception">列印工具 exception（不寫 log）</option><option value="audit-log-fail">列印返回但補印 log 失敗</option></select></label><div><button type="button" :disabled="busy" @click="showReprint = false">取消</button><button class="primary" type="button" :disabled="busy || !developmentPreview || !selectedCandidate" @click="simulateReprint">{{ busy ? '處理中…' : '模擬列印並記 DEV 歷程' }}</button></div></div>
      <p class="modal-note">僅模擬 CodeSoft／BarTender 與 Service 結果；不讀本機印表機／格式檔、不呼叫外部程式、不送 MES Service。</p>
    </section></div>

    <p v-if="error" class="feedback error" role="alert">{{ error }}</p><p v-else-if="info" class="feedback success" role="status">{{ info }}</p>
    <footer class="boundary">公司端 DEV only：沒有連 MES Service、Oracle、PostgreSQL 或實體標籤列印程式。原始補印先列印、後寫資料庫；生產端需有冪等／補償與列印結果對帳。</footer>
  </section>
</template>

<style scoped>
.wp624-page{height:100%;min-height:680px;display:flex;flex-direction:column;gap:8px;overflow:auto;padding:10px 12px;background:#f5f6f8;color:#253142;font:12px/1.4 "Segoe UI",Arial,sans-serif;box-sizing:border-box}.page-head{display:flex;justify-content:space-between;align-items:flex-start;gap:12px}.eyebrow{margin:0;color:#738092;font-size:11px;letter-spacing:.08em}.page-head h1{margin:2px 0;font-size:20px;font-weight:600}.subtitle{margin:2px 0;color:#687486}.head-actions,.section-title,.filter-footer,.mode-row,.print-action,.print-action>div{display:flex;align-items:center;gap:8px;flex-wrap:wrap}.head-actions button,.panel button,.reprint-dialog button{height:28px;padding:0 9px;border:1px solid #aeb6c2;border-radius:3px;background:linear-gradient(#fff,#f3f5f6);color:#263548;font:inherit;cursor:pointer;white-space:nowrap}.panel button:disabled,.head-actions button:disabled,.reprint-dialog button:disabled{opacity:.5;cursor:not-allowed}.dev-pill{padding:5px 9px;border:1px solid #e5d09a;border-radius:12px;background:#fff7df;color:#795c18;font-size:11px}.source-strip{display:flex;gap:7px;flex-wrap:wrap}.source-strip span,.panel{border:1px solid #c8ced7;border-radius:3px;background:#fff;box-shadow:0 1px 2px #1520310d}.source-strip span{padding:4px 7px;color:#667386;font-size:10px}.source-strip b{margin-right:4px;color:#34445c}.panel{min-width:0;padding:8px 9px}.filters-panel{display:flex;flex-direction:column;gap:8px}.mode-row{padding:5px 7px;border:1px solid #d9dee5;background:#f7f8fa}.mode-row>b{margin-right:5px}.mode-row>span{margin-left:auto;color:#778393;font-size:10px}.mode-row label{display:flex;align-items:center;gap:3px}.filters-grid{display:grid;grid-template-columns:repeat(4,minmax(180px,1fr));gap:7px}.check-filter,.date-filter,.reprint-fields label,.print-action label{display:grid;grid-template-columns:20px 1fr;align-items:center;gap:4px;min-width:0}.check-filter>span,.date-filter>span,.reprint-fields label>span,.print-action label>span{color:#5c6674;font-size:10px}.check-filter select,.check-filter input:not([type=checkbox]),.date-filter input,.reprint-fields input,.reprint-fields select,.reprint-fields textarea,.print-action select{grid-column:2;min-width:0;height:27px;padding:3px 6px;border:1px solid #aeb6c2;border-radius:2px;background:#fff;color:#243246;font:inherit}.check-filter input[type=checkbox]{grid-column:1;grid-row:1}.check-filter select,.check-filter input:not([type=checkbox]){grid-row:2}.date-filter{grid-template-columns:1fr}.date-filter input{grid-column:1}.filter-footer{justify-content:space-between}.filter-footer p{margin:0;color:#795c18;font-size:10px}.primary{border-color:#426a9c!important;background:#4c76aa!important;color:#fff!important}.results-panel{display:flex;flex-direction:column;gap:7px;flex:1;min-height:300px}.section-title{justify-content:space-between}.section-title h2{margin:0;font-size:13px;color:#334156}.section-title p{margin:1px 0;color:#718095;font-size:10px}.table-wrap{min-height:100px;overflow:auto;border:1px solid #d5dae1}.table-wrap table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:10px}.table-wrap th,.table-wrap td{padding:4px 6px;border:1px solid #d2d8e0;text-align:left}.table-wrap th{position:sticky;top:0;background:#eef1f5;color:#48566a;z-index:1}.table-wrap tbody tr{cursor:pointer}.table-wrap tbody tr:hover td{background:#f3f7fb}.table-wrap tbody tr.active td{background:#fff0ad}.num{text-align:right!important}.empty{text-align:center!important;color:#828d9b!important;padding:13px!important;cursor:default}.activity-wrap{max-height:150px}.feedback{margin:0;padding:6px 8px;border-radius:3px;font-size:11px}.feedback.error{color:#922d26;background:#fff0ef;border:1px solid #e7c1bd}.feedback.success{color:#25623d;background:#edf8f0;border:1px solid #bbddc4}.boundary{margin:0;color:#876b2d;font-size:10px}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:flex;align-items:center;justify-content:center;padding:20px;background:#15203185}.reprint-dialog{display:flex;flex-direction:column;gap:9px;width:min(1180px,96vw);max-height:94vh;overflow:auto;padding:12px;border:1px solid #9da9b8;border-radius:5px;background:#f5f6f8;color:#253142;box-shadow:0 16px 50px #10182055}.reprint-dialog>header{display:flex;justify-content:space-between;align-items:flex-start;gap:12px}.reprint-dialog h2{margin:2px 0;font-size:18px}.reprint-dialog header p:last-child{margin:2px 0;color:#687486}.reprint-fields{display:grid;grid-template-columns:repeat(3,minmax(180px,1fr));gap:7px}.reprint-fields label{grid-template-columns:1fr}.reprint-fields input,.reprint-fields select,.reprint-fields textarea{grid-column:1}.reprint-fields textarea{height:auto;resize:vertical}.description-field{grid-column:span 2}.confirm-map{display:flex;align-items:center;gap:8px}.confirm-map span{color:#718095;font-size:10px}.reprint-columns{display:grid;grid-template-columns:minmax(400px,1.2fr) minmax(300px,.8fr);gap:8px;min-height:190px}.list-card{display:flex;flex-direction:column;min-width:0;min-height:0;border:1px solid #d1d7df;background:#fff}.list-card h3{margin:0;padding:6px 8px;background:#eef1f5;font-size:11px;color:#425168}.reprint-columns .table-wrap{flex:1;min-height:140px}.print-action{justify-content:space-between;padding-top:7px;border-top:1px solid #d9dee5}.print-action label{grid-template-columns:1fr;min-width:280px}.print-action select{grid-column:1}.modal-note{margin:0;color:#876b2d;font-size:10px}
@media(max-width:1050px){.filters-grid{grid-template-columns:repeat(2,minmax(180px,1fr))}.reprint-columns{grid-template-columns:1fr}.reprint-fields{grid-template-columns:repeat(2,minmax(160px,1fr))}}
@media(max-width:680px){.filters-grid,.reprint-fields{grid-template-columns:1fr}.description-field{grid-column:span 1}.mode-row>span{margin-left:0}.filter-footer,.print-action{align-items:stretch;flex-direction:column}.print-action>div{justify-content:flex-end}}
</style>
