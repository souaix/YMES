<script setup lang="ts">
import { computed, ref } from 'vue'

type SourceKind = 0 | 1 | 2
type Scenario = 'success' | 'erp-fail' | 'mes-fail-cancel-ok' | 'mes-fail-cancel-fail'
type ScrapLot = {
  id: string; moNo: string; lotNo: string; lotSerial: string; opNo: string; productNo: string; erpNo: string
  source: SourceKind; qty: number; unitNo: string; inventoryNo: string; baseLotNo: string; inputDate: string
  bookingFlag: 0 | 1; processed: boolean; allIn: boolean; lossQty: number; scrapQty: number
  errorRows: Array<{ errorNo: string; reason: string; qty: number }>
  componentRows: Array<{ componentNo: string; goodQty: number; scrapQty: number; unitNo: string }>
  binRows: Array<{ binNo: string; qty: number }>
}
type StockInHistory = { time: string; erpNo: string; moNo: string; source0: number; source1: number; source2: number; qty: number; erpPayload: string; erp: string; mes: string; compensation: string }

const props = defineProps<{ developmentPreview?: boolean }>()
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview === true)

function seedRows(): ScrapLot[] {
  return [
    { id: 'lot-01', moNo: 'DEV-MO-627-01', lotNo: 'DEV-LOT-627-001', lotSerial: 'DEV-SERIAL-627-001', opNo: 'DEV-OP-TEST', productNo: 'DEV-PRD-627-01', erpNo: 'DEV-ERP-627-A', source: 0, qty: 8, unitNo: 'PCS', inventoryNo: 'DEV-WIP-SCRAP-01', baseLotNo: 'DEV-BASE-627-001', inputDate: '2026-11-30 08:35:10', bookingFlag: 0, processed: false, allIn: true, lossQty: 2, scrapQty: 6, errorRows: [{ errorNo: 'DEV-ERR-11', reason: '外觀刮傷', qty: 6 }], componentRows: [], binRows: [] },
    { id: 'lot-02', moNo: 'DEV-MO-627-01', lotNo: 'DEV-LOT-627-002', lotSerial: 'DEV-SERIAL-627-002', opNo: 'DEV-OP-ASSY', productNo: 'DEV-PRD-627-01', erpNo: 'DEV-ERP-627-A', source: 1, qty: 3, unitNo: 'PCS', inventoryNo: 'DEV-WIP-SCRAP-01', baseLotNo: 'DEV-BASE-627-001', inputDate: '2026-11-30 09:16:42', bookingFlag: 0, processed: false, allIn: true, lossQty: 0, scrapQty: 3, errorRows: [{ errorNo: 'DEV-ERR-22', reason: '元件不良', qty: 3 }], componentRows: [{ componentNo: 'DEV-COMP-627-01', goodQty: 1, scrapQty: 2, unitNo: 'PCS' }, { componentNo: 'DEV-COMP-627-02', goodQty: 0, scrapQty: 1, unitNo: 'PCS' }], binRows: [] },
    { id: 'lot-03', moNo: 'DEV-MO-627-01', lotNo: 'DEV-LOT-627-003', lotSerial: 'DEV-SERIAL-627-003', opNo: 'DEV-OP-FT', productNo: 'DEV-PRD-627-01', erpNo: 'DEV-ERP-627-A', source: 2, qty: 5, unitNo: 'PCS', inventoryNo: 'DEV-WIP-SCRAP-02', baseLotNo: 'DEV-BASE-627-001', inputDate: '2026-11-30 11:04:30', bookingFlag: 0, processed: false, allIn: true, lossQty: 0, scrapQty: 5, errorRows: [{ errorNo: 'DEV-ERR-28', reason: '電性測試失敗', qty: 5 }], componentRows: [], binRows: [{ binNo: 'DEV-BIN-A', qty: 3 }, { binNo: 'DEV-BIN-B', qty: 2 }] },
    { id: 'lot-04', moNo: 'DEV-MO-627-02', lotNo: 'DEV-LOT-627-004', lotSerial: 'DEV-SERIAL-627-004', opNo: 'DEV-OP-TEST', productNo: 'DEV-PRD-627-02', erpNo: 'DEV-ERP-627-B', source: 0, qty: 4, unitNo: 'PCS', inventoryNo: 'DEV-WIP-SCRAP-01', baseLotNo: 'DEV-BASE-627-004', inputDate: '2026-11-29 15:20:00', bookingFlag: 0, processed: false, allIn: true, lossQty: 1, scrapQty: 3, errorRows: [{ errorNo: 'DEV-ERR-16', reason: '尺寸超差', qty: 3 }], componentRows: [], binRows: [] },
    { id: 'lot-05', moNo: 'DEV-MO-627-02', lotNo: 'DEV-LOT-627-005', lotSerial: 'DEV-SERIAL-627-005', opNo: 'DEV-OP-ASSY', productNo: 'DEV-PRD-627-02', erpNo: 'DEV-ERP-627-B', source: 1, qty: 2, unitNo: 'PCS', inventoryNo: 'DEV-WIP-SCRAP-03', baseLotNo: 'DEV-BASE-627-004', inputDate: '2026-11-29 16:05:22', bookingFlag: 1, processed: false, allIn: true, lossQty: 0, scrapQty: 2, errorRows: [{ errorNo: 'DEV-ERR-22', reason: '元件破損', qty: 2 }], componentRows: [{ componentNo: 'DEV-COMP-627-05', goodQty: 0, scrapQty: 2, unitNo: 'PCS' }], binRows: [] },
  ]
}

const rows = ref<ScrapLot[]>(dev.value ? seedRows() : [])
const history = ref<StockInHistory[]>([])
const moChoices = computed(() => [...new Set(rows.value.map(row => row.moNo))])
const selectedMoNos = ref<string[]>(dev.value ? ['DEV-MO-627-01'] : [])
const selectedIds = ref<string[]>([])
const availableSelection = ref<string[]>([])
const chosenSelection = ref<string[]>([])
const form = ref({ sheetType: dev.value ? 'DEV-TP-SCR' : '', inventoryNo: dev.value ? 'DEV-SCRAP-01' : '', locatorNo: '', referenceLot: '', scanLotNo: '', scanInventoryNo: '' })
const chooseWipInventory = ref(false) // DEV stand-in for TPERPCANCHOOSEFGDINV=0.
const processCostFlag = ref('0') // DEV stand-in for TPERPProcessCost; 1 omits time/cost ERP fields.
const scenario = ref<Scenario>('success')
const scannedMode = ref<'select' | 'cancel'>('select')
const queried = ref(false)
const working = ref(false)
const activeRowId = ref('')
const error = ref('')
const info = ref('')

const inventoryChoices = computed(() => chooseWipInventory.value
  ? [{ no: 'DEV-SCRAP-01', type: 3, erpNo: 'TP-SCR-A' }, { no: 'DEV-WIP-06', type: 6, erpNo: 'TP-WIP-A' }, { no: 'DEV-SCRAP-02', type: 3, erpNo: 'TP-SCR-B' }]
  : [{ no: 'DEV-SCRAP-01', type: 3, erpNo: 'TP-SCR-A' }, { no: 'DEV-SCRAP-02', type: 3, erpNo: 'TP-SCR-B' }])
const locatorChoices = computed(() => form.value.inventoryNo === 'DEV-WIP-06' ? ['DEV-LOC-WIP-01', 'DEV-LOC-WIP-02'] : ['DEV-LOC-SCR-01', 'DEV-LOC-SCR-02'])
const mappedErpInventoryNo = computed(() => inventoryChoices.value.find(item => item.no === form.value.inventoryNo)?.erpNo ?? '')
const activeMoRows = computed(() => rows.value.filter(row => selectedMoNos.value.includes(row.moNo) && !row.processed))
const availableRows = computed(() => queried.value ? activeMoRows.value.filter(row => row.qty > 0 && row.bookingFlag === 0 && !selectedIds.value.includes(row.id)) : [])
const selectedRows = computed(() => selectedIds.value.map(id => rows.value.find(row => row.id === id)).filter((row): row is ScrapLot => !!row && !row.processed))
const activeRow = computed(() => rows.value.find(row => row.id === activeRowId.value) ?? null)
const sourceCounts = computed(() => [0, 1, 2].map(source => selectedRows.value.filter(row => row.source === source).length))
const totalQty = computed(() => selectedRows.value.reduce((sum, row) => sum + row.qty, 0))
const sourceLabels: Record<SourceKind, string> = { 0: 'Lot Scrap', 1: 'Component Scrap', 2: 'Fail Bin' }
const scenarioLabels: Record<Scenario, string> = {
  success: 'ERP 與 MES 成功',
  'erp-fail': 'TipTopICD 建單失敗',
  'mes-fail-cancel-ok': 'MES 失敗／TipTopICD 取消成功',
  'mes-fail-cancel-fail': 'MES 失敗／TipTopICD 取消失敗',
}

function allowDev(): boolean {
  if (dev.value) return true
  error.value = '此頁只提供 DEV 假資料預覽；未連接 TipTopICD、MES EAI 或資料庫。'
  return false
}
function clearMessage(): void { error.value = ''; info.value = '' }
function normalizeInventoryChoice(): void {
  if (!inventoryChoices.value.some(item => item.no === form.value.inventoryNo)) form.value.inventoryNo = inventoryChoices.value[0]?.no ?? ''
}
function query(): void {
  clearMessage()
  if (!allowDev()) return
  if (!selectedMoNos.value.length) { queried.value = false; error.value = '請至少選擇一筆工單。'; return }
  queried.value = true
  availableSelection.value = []
  chosenSelection.value = []
  activeRowId.value = ''
  info.value = `已載入 ${availableRows.value.length} 筆 BookingFlag=0 且數量大於 0 的不良 Lot／Serial。`
}
function toggleMo(moNo: string): void {
  selectedMoNos.value = selectedMoNos.value.includes(moNo)
    ? selectedMoNos.value.filter(value => value !== moNo)
    : [...selectedMoNos.value, moNo]
}
function selectAllAvailable(checked: boolean): void { availableSelection.value = checked ? availableRows.value.map(row => row.id) : [] }
function selectAllChosen(checked: boolean): void { chosenSelection.value = checked ? selectedRows.value.map(row => row.id) : [] }
function moveToChosen(): void {
  clearMessage()
  const ids = availableSelection.value.filter(id => availableRows.value.some(row => row.id === id))
  selectedIds.value = [...new Set([...selectedIds.value, ...ids])]
  availableSelection.value = []
}
function moveToAvailable(): void {
  clearMessage()
  selectedIds.value = selectedIds.value.filter(id => !chosenSelection.value.includes(id))
  chosenSelection.value = []
}
function scanLot(): void {
  clearMessage()
  if (!allowDev()) return
  const lotNo = form.value.scanLotNo.trim().toUpperCase()
  if (!lotNo) { error.value = '請輸入或刷入 LotNo。'; return }
  const row = rows.value.find(item => item.lotNo.toUpperCase() === lotNo && (!form.value.scanInventoryNo || item.inventoryNo === form.value.scanInventoryNo) && !item.processed)
  if (!row) { error.value = '沒有相符的 DEV 不良品來源列。'; return }
  if (!selectedMoNos.value.includes(row.moNo)) selectedMoNos.value = [...selectedMoNos.value, row.moNo]
  if (scannedMode.value === 'select') {
    if (row.bookingFlag !== 0 || row.qty <= 0) { error.value = '此 Lot 已預約、已處理或沒有可入庫數量。'; return }
    if (!selectedIds.value.includes(row.id)) selectedIds.value.push(row.id)
    activeRowId.value = row.id
    info.value = `已選入 ${row.lotNo}／${row.lotSerial}，將以全量 ${row.qty} ${row.unitNo} 入庫。`
  } else {
    selectedIds.value = selectedIds.value.filter(id => id !== row.id)
    chosenSelection.value = chosenSelection.value.filter(id => id !== row.id)
    info.value = `已從選取清單移除 ${row.lotNo}／${row.lotSerial}。`
  }
  queried.value = true
  form.value.scanLotNo = ''
}
function referenceLotEnter(): void {
  clearMessage()
  if (!allowDev()) return
  const lotNo = form.value.referenceLot.trim().toUpperCase()
  if (!lotNo) { error.value = '請輸入 ReferenceLotNo。'; return }
  const row = rows.value.find(item => item.lotNo.toUpperCase() === lotNo)
  if (!row) {
    selectedMoNos.value = []
    queried.value = false
    selectedIds.value = []
    availableSelection.value = []
    chosenSelection.value = []
    error.value = 'DEV 找不到此 Lot；原程式會清空 MONo 並以空值重載不良庫存。'
    return
  }
  selectedMoNos.value = [row.moNo]
  selectedIds.value = []
  availableSelection.value = []
  chosenSelection.value = []
  activeRowId.value = row.id
  queried.value = true
  info.value = `已模擬 LoadLotBasisJoinState(${lotNo})，取第一筆 MONo ${row.moNo} 後載入該工單可用不良庫存；清單仍包含此 MO 的其他 Lot。`
}
function validate(): string {
  if (!form.value.sheetType) return '請選擇 TipTopICD 入庫單別。'
  if (!selectedMoNos.value.length) return '請至少選擇一筆工單。'
  if (!form.value.inventoryNo) return '請選擇不良品庫。'
  if (!selectedRows.value.length) return '請至少將一筆 Lot／Serial 移至已選入庫清單。'
  if (!selectedRows.value.every(row => selectedMoNos.value.includes(row.moNo))) return '所選 Lot 不屬於目前所選工單。'
  if (selectedRows.value.some(row => row.bookingFlag !== 0 || row.qty <= 0)) return '所選 Lot 已被預約或沒有可入庫數量，請重新查詢。'
  return ''
}
function countSource(source: SourceKind): number { return selectedRows.value.filter(row => row.source === source).length }
function resetPreview(): void {
  rows.value = dev.value ? seedRows() : []
  history.value = []
  selectedMoNos.value = dev.value ? ['DEV-MO-627-01'] : []
  selectedIds.value = []
  availableSelection.value = []
  chosenSelection.value = []
  form.value = { sheetType: dev.value ? 'DEV-TP-SCR' : '', inventoryNo: dev.value ? 'DEV-SCRAP-01' : '', locatorNo: '', referenceLot: '', scanLotNo: '', scanInventoryNo: '' }
  scenario.value = 'success'
  scannedMode.value = 'select'
  chooseWipInventory.value = false
  processCostFlag.value = '0'
  queried.value = false
  activeRowId.value = ''
  info.value = '已還原 WP627 DEV 假資料。'
  error.value = ''
}

function confirmStockIn(): void {
  clearMessage()
  if (!allowDev() || working.value) return
  const message = validate()
  if (message) { error.value = message; return }
  const batch = [...selectedRows.value]
  const lotNos = new Set(batch.map(row => row.lotNo))
  // The original checker reserves all selected rows in source tables by LotSerial (AllIn=true).
  for (const row of batch) row.bookingFlag = 1
  working.value = true
  const erpNo = `DEV-TP-SCR-${new Date().toISOString().replace(/[-:TZ.]/g, '').slice(0, 14)}`
  const qty = batch.reduce((sum, row) => sum + row.qty, 0)
  const statuses = { source0: countSource(0), source1: countSource(1), source2: countSource(2) }
  let erp = '未呼叫'
  let mes = '已略過'
  let compensation = '不需補償'

  if (scenario.value === 'erp-fail') {
    erp = 'DEV 模擬 TipTopICD CreateStockInData 失敗'
    for (const row of batch) row.bookingFlag = 0
    compensation = 'MES 尚未呼叫；解除 booking flag'
    error.value = 'TipTopICD 建單失敗；MES 未入庫，已模擬釋放不良來源預約。'
  } else if (scenario.value === 'mes-fail-cancel-ok' || scenario.value === 'mes-fail-cancel-fail') {
    erp = `DEV 模擬 ERP 建單成功（${erpNo}）`
    mes = 'DEV 模擬 MOStockIn_Scrap_TP 失敗'
    const cancelOk = scenario.value === 'mes-fail-cancel-ok'
    compensation = cancelOk ? 'DEV 模擬 UndoCreateStockInData 成功；解除 booking flag' : 'DEV 模擬 UndoCreateStockInData 失敗；需人工對帳；解除 booking flag'
    for (const row of batch) row.bookingFlag = 0
    error.value = cancelOk
      ? `MES 入庫失敗；已模擬 TipTopICD 取消單 ${erpNo}，來源預約已釋放。`
      : `MES 入庫失敗且 TipTopICD 取消單 ${erpNo} 失敗；已釋放來源預約，ERP/MES 需人工對帳。`
  } else {
    erp = `DEV 模擬 TipTopICD 建單成功（${erpNo}）`
    mes = 'DEV 模擬 MES 不良入庫成功'
    for (const row of batch) row.processed = true
    selectedIds.value = selectedIds.value.filter(id => !batch.some(row => row.id === id))
    chosenSelection.value = []
    info.value = `DEV 模擬入庫完成：${batch.length} 筆 LotSerial、${qty} ${batch[0]?.unitNo ?? ''}；實際 TipTopICD／MES 均未呼叫。`
  }

  history.value.unshift({
    time: new Date().toLocaleString('sv-SE'), erpNo: scenario.value === 'erp-fail' ? '—' : erpNo,
    moNo: [...lotNos].length ? [...new Set(batch.map(row => row.moNo))].join(', ') : selectedMoNos.value.join(', '),
    source0: statuses.source0, source1: statuses.source1, source2: statuses.source2, qty,
    erpPayload: `${batch.length} detail(s): sfv04=${batch.map(row => `${row.erpNo || row.productNo}×${row.qty}`).join(', ')}；sfv05=${mappedErpInventoryNo}、sfv06=${form.value.locatorNo || 'empty'}、sfv07=OrgLotNo／LotNo、sfv11=MONo${processCostFlag.value === '1' ? '；略過成本欄位' : '；含 ccj05／ccj07／ccj071／ccj051'}`,
    erp, mes, compensation,
  })
  working.value = false
}
</script>

<template>
  <section class="wp627-page">
    <header class="page-head"><div><p class="eyebrow">WIP · ERP INTEGRATION · WP627</p><h1>不良品入庫至 TipTopICD ERP</h1><p class="subtitle">TipTopICD Scrap Stock In · 先 ERP 建單，再 MES 不良品入庫</p></div><div class="head-actions"><span class="dev-pill">{{ dev ? 'DEV 假資料' : 'Production 未接線' }}</span><button type="button" @click="emit('close')">Close (&amp;X)</button></div></header>
    <section class="source-strip"><span><b>Form</b> frmInventory_ScrapStockIN_TP</span><span><b>ERP</b> CreateStockInData / UndoCreateStockInData</span><span><b>MES EAI</b> MOStockIn_Scrap_TP</span><span><b>Core</b> clsWIP / clsINV</span></section>

    <fieldset class="panel form-grid"><legend>ERP Stock In</legend>
      <label><span>SheetType *</span><select v-model="form.sheetType" :disabled="!dev"><option value="">請選擇</option><option>DEV-TP-SCR</option><option>DEV-TP-REJECT</option></select></label>
      <label><span>TipTopICD SCRInNo</span><input value="ERP 回傳；Confirm 前未產生" readonly></label>
      <label><span>InventoryNo *</span><select v-model="form.inventoryNo" :disabled="!dev"><option value="">請選擇</option><option v-for="inventory in inventoryChoices" :key="inventory.no" :value="inventory.no">{{ inventory.no }} · Type {{ inventory.type }}</option></select></label>
      <label><span>ERP InventoryNo</span><input :value="mappedErpInventoryNo || '—'" readonly></label>
      <label><span>LocatorNo（可空）</span><select v-model="form.locatorNo" :disabled="!dev"><option value="">N/A</option><option v-for="locator in locatorChoices" :key="locator">{{ locator }}</option></select></label>
      <div class="param-cell"><span>DEV System Parameters</span><label><input v-model="chooseWipInventory" type="checkbox" :disabled="!dev" @change="normalizeInventoryChoice"> TPERPCANCHOOSEFGDINV=1（允許 Type 3／6）</label><label><span>TPERPProcessCost</span><select v-model="processCostFlag" :disabled="!dev"><option value="0">0 · 傳入工時／機時欄位</option><option value="1">1 · 略過工時／機時欄位</option></select></label></div>
    </fieldset>

    <section class="panel workorder-panel"><div class="section-title"><div><h2>Manufacturing Orders</h2><p>TipTopICD scrap eligible MO · 支援多選</p></div><button type="button" class="primary" :disabled="!dev" @click="query">Load MO inventory</button></div>
      <div class="mo-list"><label v-for="mo in moChoices" :key="mo"><input type="checkbox" :checked="selectedMoNos.includes(mo)" :disabled="!dev" @change="toggleMo(mo)">{{ mo }}</label><span v-if="!moChoices.length" class="empty-text">Production 不載入假工單</span></div>
      <div class="reference-row"><label><span>ReferenceLotNo（Enter）</span><input v-model="form.referenceLot" :disabled="!dev" placeholder="DEV LotNo" @keydown.enter.prevent="referenceLotEnter"></label><button type="button" :disabled="!dev" @click="referenceLotEnter">Load reference</button><span class="legacy-note">先以 LotNo 查 LotState，再取第一筆 MONo 載入該 MO 全部可用不良列。</span></div>
    </section>

    <section class="panel scan-panel"><div class="section-title"><div><h2>Lot Scan / Selection</h2><p>BookingFlag=0、Qty&gt;0；以整個 LotSerial 入庫，不提供部分數量</p></div><div class="scan-mode"><label><input v-model="scannedMode" type="radio" value="select" :disabled="!dev"> Select</label><label><input v-model="scannedMode" type="radio" value="cancel" :disabled="!dev"> UnSelect</label></div></div>
      <div class="scan-row"><label><span>LotNo</span><input v-model="form.scanLotNo" :disabled="!dev" placeholder="輸入或刷入 LotNo" @keydown.enter.prevent="scanLot"></label><label><span>InventoryNo</span><input v-model="form.scanInventoryNo" :disabled="!dev" placeholder="可選來源庫房"></label><button type="button" :disabled="!dev" @click="scanLot">{{ scannedMode === 'select' ? '選入' : '取消選取' }}</button></div>
    </section>

    <div class="transfer-grid">
      <section class="panel list-panel"><div class="section-title"><div><h2>WIP Scrap Inventory</h2><p>可選 {{ availableRows.length }} 筆</p></div><label class="select-all"><input type="checkbox" :checked="!!availableRows.length && availableSelection.length === availableRows.length" :disabled="!dev" @change="selectAllAvailable(($event.target as HTMLInputElement).checked)">全選</label></div>
        <div class="table-scroll"><table><thead><tr><th>選取</th><th>Source</th><th>MONo</th><th>LotNo / LotSerial</th><th>OPNo</th><th>Qty</th><th>Unit</th><th>Source Inventory</th><th>Booking</th></tr></thead><tbody>
          <tr v-for="row in availableRows" :key="row.id" :class="{ active: row.id === activeRowId }" @click="activeRowId = row.id"><td><input type="checkbox" :checked="availableSelection.includes(row.id)" :disabled="!dev" @click.stop @change="availableSelection = ($event.target as HTMLInputElement).checked ? [...availableSelection, row.id] : availableSelection.filter(id => id !== row.id)"></td><td>{{ row.source }} · {{ sourceLabels[row.source] }}</td><td>{{ row.moNo }}</td><td>{{ row.lotNo }}<small>{{ row.lotSerial }}</small></td><td>{{ row.opNo }}</td><td class="num">{{ row.qty }}</td><td>{{ row.unitNo }}</td><td>{{ row.inventoryNo }}</td><td>{{ row.bookingFlag }}</td></tr>
          <tr v-if="!availableRows.length"><td colspan="9" class="empty">{{ queried ? '沒有可選的未預約不良列' : '選工單後按 Load MO inventory' }}</td></tr>
        </tbody></table></div>
      </section>
      <div class="transfer-buttons"><button type="button" title="移至已選" :disabled="!dev || !availableSelection.length" @click="moveToChosen">→</button><button type="button" title="移回可選" :disabled="!dev || !chosenSelection.length" @click="moveToAvailable">←</button></div>
      <section class="panel list-panel"><div class="section-title"><div><h2>Selected Lots</h2><p>{{ selectedRows.length }} 筆 · {{ totalQty }} {{ selectedRows[0]?.unitNo || 'PCS' }}</p></div><label class="select-all"><input type="checkbox" :checked="!!selectedRows.length && chosenSelection.length === selectedRows.length" :disabled="!dev" @change="selectAllChosen(($event.target as HTMLInputElement).checked)">全選</label></div>
        <div class="table-scroll"><table><thead><tr><th>選取</th><th>Source</th><th>MONo</th><th>LotNo / LotSerial</th><th>OPNo</th><th>Qty</th><th>Unit</th><th>Source Inventory</th></tr></thead><tbody>
          <tr v-for="row in selectedRows" :key="row.id" :class="{ active: row.id === activeRowId }" @click="activeRowId = row.id"><td><input type="checkbox" :checked="chosenSelection.includes(row.id)" :disabled="!dev" @click.stop @change="chosenSelection = ($event.target as HTMLInputElement).checked ? [...chosenSelection, row.id] : chosenSelection.filter(id => id !== row.id)"></td><td>{{ row.source }} · {{ sourceLabels[row.source] }}</td><td>{{ row.moNo }}</td><td>{{ row.lotNo }}<small>{{ row.lotSerial }}</small></td><td>{{ row.opNo }}</td><td class="num">{{ row.qty }}</td><td>{{ row.unitNo }}</td><td>{{ row.inventoryNo }}</td></tr>
          <tr v-if="!selectedRows.length"><td colspan="8" class="empty">用箭頭或刷入 LotNo 選取不良批次</td></tr>
        </tbody></table></div>
      </section>
    </div>

    <section v-if="activeRow" class="detail-grid"><section class="panel"><div class="section-title"><div><h2>Scrap Reason</h2><p>{{ activeRow.lotNo }} · {{ activeRow.lotSerial }}</p></div></div><div class="detail-list"><div v-for="item in activeRow.errorRows" :key="item.errorNo"><span>{{ item.errorNo }}</span><span>{{ item.reason }}</span><b>{{ item.qty }}</b></div><p v-if="!activeRow.errorRows.length" class="empty-text">沒有不良原因明細</p></div></section>
      <section class="panel"><div class="section-title"><div><h2>{{ activeRow.source === 1 ? 'Component Scrap' : activeRow.source === 2 ? 'Fail Bin' : 'Lot Scrap Qty' }}</h2><p>Source {{ activeRow.source }} · 全量 {{ activeRow.qty }} {{ activeRow.unitNo }}</p></div></div><div v-if="activeRow.source === 1" class="detail-list"><div v-for="item in activeRow.componentRows" :key="item.componentNo"><span>{{ item.componentNo }}</span><span>Good {{ item.goodQty }} / Scrap {{ item.scrapQty }}</span><b>{{ item.unitNo }}</b></div></div><div v-else-if="activeRow.source === 2" class="detail-list"><div v-for="item in activeRow.binRows" :key="item.binNo"><span>{{ item.binNo }}</span><span>Fail Bin Qty</span><b>{{ item.qty }}</b></div></div><div v-else class="detail-list"><div><span>LossQty</span><span>Lot loss amount</span><b>{{ activeRow.lossQty }}</b></div><div><span>ScrapQty</span><span>可入庫不良數量</span><b>{{ activeRow.scrapQty }}</b></div></div></section></section>

    <section class="panel transaction-panel"><div class="section-title"><div><h2>ERP → MES Transaction Preview</h2><p>ERP auto=N；TPERPProcessCost=1 時不傳入時間／成本欄位</p></div><div class="transaction-actions"><label><span>DEV outcome</span><select v-model="scenario" :disabled="!dev"><option v-for="(label, key) in scenarioLabels" :key="key" :value="key">{{ label }}</option></select></label><button type="button" :disabled="!dev || working" @click="confirmStockIn">{{ working ? '處理中…' : 'Confirm Stock In' }}</button><button type="button" :disabled="!dev || working" @click="resetPreview">還原 DEV</button></div></div>
      <div class="summary-chips"><span>選取 MO {{ [...new Set(selectedRows.map(row => row.moNo))].length }}</span><span>Source 0 / 1 / 2：{{ sourceCounts.join(' / ') }}</span><span>總量 {{ totalQty }} {{ selectedRows[0]?.unitNo || 'PCS' }}</span><span>TipTopICD Wh {{ mappedErpInventoryNo || '未選' }}</span></div>
      <div class="table-scroll"><table><thead><tr><th>時間</th><th>TipTopICD SCRInNo</th><th>MONo</th><th>Source 0 / 1 / 2</th><th>總量</th><th>ERP payload</th><th>ERP CreateStockInData</th><th>MES MOStockIn_Scrap_TP</th><th>UndoCreateStockInData／預約</th></tr></thead><tbody><tr v-for="(item, index) in history" :key="item.time + item.erpNo + index"><td>{{ item.time }}</td><td>{{ item.erpNo }}</td><td>{{ item.moNo }}</td><td>{{ item.source0 }} / {{ item.source1 }} / {{ item.source2 }}</td><td class="num">{{ item.qty }}</td><td>{{ item.erpPayload }}</td><td>{{ item.erp }}</td><td>{{ item.mes }}</td><td>{{ item.compensation }}</td></tr><tr v-if="!history.length"><td colspan="9" class="empty">尚無 DEV 過帳模擬</td></tr></tbody></table></div>
    </section>
    <p v-if="error" class="feedback error" role="alert">{{ error }}</p><p v-else-if="info" class="feedback success" role="status">{{ info }}</p>
    <footer class="boundary">DEV only：本頁只在記憶體模擬 TipTopICD `CreateStockInData`／`UndoCreateStockInData`、MES EAI 預約與不良入庫；未傳送 XML、未呼叫 ERP／MES、未改資料庫。Lot／Component／Fail Bin 均以全量入庫。</footer>
  </section>
</template>

<style scoped>
.wp627-page{height:100%;min-height:600px;display:flex;flex-direction:column;gap:8px;overflow:auto;padding:10px 12px;background:#f5f6f8;color:#253142;font:12px/1.4 "Segoe UI",Arial,sans-serif;box-sizing:border-box}.page-head{display:flex;justify-content:space-between;align-items:flex-start;gap:12px}.eyebrow{margin:0;color:#738092;font-size:11px;letter-spacing:.08em}.page-head h1{margin:2px 0;font-size:20px;font-weight:600}.subtitle{margin:2px 0;color:#687486}.head-actions{display:flex;align-items:center;gap:8px}.dev-pill{padding:5px 9px;border:1px solid #e5d09a;border-radius:12px;background:#fff7df;color:#795c18;font-size:11px}.head-actions button,.panel button{height:29px;padding:0 10px;border:1px solid #aeb6c2;border-radius:3px;background:linear-gradient(#fff,#f3f5f6);color:#263548;font:inherit;cursor:pointer;white-space:nowrap}.panel button:disabled{opacity:.5;cursor:not-allowed}.source-strip{display:flex;gap:7px;flex-wrap:wrap}.source-strip span,.panel{border:1px solid #c8ced7;border-radius:3px;background:#fff;box-shadow:0 1px 2px #1520310d}.source-strip span{padding:4px 7px;color:#667386;font-size:10px}.source-strip b{margin-right:4px;color:#34445c}.panel{min-width:0;padding:7px 9px}.form-grid{display:grid;grid-template-columns:1fr 1fr 1fr 1fr 1fr 1.25fr;gap:7px;margin:0}.form-grid legend{padding:0 5px;color:#435066;font-weight:600}.form-grid label,.reference-row label,.scan-row label,.transaction-actions label{display:flex;flex-direction:column;gap:3px;min-width:0}.form-grid label span,.reference-row label span,.scan-row label span,.transaction-actions label span{color:#5c6674;font-size:10px}.form-grid input,.form-grid select,.reference-row input,.scan-row input,.transaction-actions select{height:27px;min-width:0;padding:3px 6px;border:1px solid #aeb6c2;border-radius:2px;background:#fff;color:#243246;font:inherit}.param-cell{display:flex;flex-direction:column;gap:3px;justify-content:flex-end}.param-cell>span{color:#5c6674;font-size:10px}.param-cell>label:first-of-type{flex-direction:row;align-items:center;gap:4px}.param-cell small{color:#677587;font-size:10px}.workorder-panel,.scan-panel,.list-panel,.transaction-panel{display:flex;flex-direction:column;gap:6px}.section-title{display:flex;align-items:center;justify-content:space-between;gap:8px}.section-title h2{margin:0;font-size:13px;color:#334156}.section-title p{margin:1px 0 0;color:#718095;font-size:10px}.section-title .primary,.transaction-actions button{border-color:#426a9c;background:#4c76aa;color:#fff}.section-title button:disabled,.transaction-actions button:disabled{opacity:.5}.mo-list{display:flex;gap:8px 16px;flex-wrap:wrap}.mo-list label,.scan-mode label,.select-all{display:flex;align-items:center;gap:5px;color:#46556b}.reference-row,.scan-row{display:flex;align-items:end;gap:7px;flex-wrap:wrap}.reference-row label{min-width:230px}.reference-row button,.scan-row button{height:27px}.legacy-note{padding-bottom:5px;color:#866c30;font-size:10px}.scan-row label{min-width:210px}.scan-mode{display:flex;gap:10px}.transfer-grid{flex:1;min-height:210px;display:grid;grid-template-columns:minmax(0,1fr) 38px minmax(0,1fr);gap:6px}.list-panel{min-height:0}.transfer-buttons{display:flex;flex-direction:column;align-items:center;justify-content:center;gap:8px}.transfer-buttons button{width:30px;height:30px;padding:0;font-size:17px}.table-scroll{flex:1;min-height:70px;overflow:auto;border:1px solid #d5dae1}.table-scroll table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:10px}.table-scroll th,.table-scroll td{padding:4px 6px;border:1px solid #d2d8e0;text-align:left}.table-scroll th{position:sticky;top:0;z-index:1;background:#eef1f5;color:#48566a}.table-scroll tbody tr:hover td{background:#f3f7fb}.table-scroll tbody tr.active td{background:#fff0ad}.table-scroll small{display:block;color:#7b8795;font-size:9px}.num{text-align:right!important}.empty{text-align:center!important;color:#828d9b!important;padding:13px!important}.empty-text{color:#828d9b}.detail-grid{display:grid;grid-template-columns:1fr 1fr;gap:7px}.detail-list{display:grid;gap:3px}.detail-list>div{display:grid;grid-template-columns:1fr 1.4fr auto;gap:8px;padding:5px 6px;border-bottom:1px solid #e2e6eb}.detail-list b{text-align:right;font-weight:500}.transaction-panel{max-height:180px}.transaction-actions{display:flex;align-items:end;gap:7px}.transaction-actions label{min-width:210px}.summary-chips{display:flex;gap:6px;flex-wrap:wrap}.summary-chips span{padding:3px 7px;border:1px solid #d8dde4;border-radius:10px;background:#f7f8fa;color:#5c6879;font-size:10px}.feedback{margin:0;padding:6px 8px;border-radius:3px;font-size:11px}.feedback.error{color:#922d26;background:#fff0ef;border:1px solid #e7c1bd}.feedback.success{color:#25623d;background:#edf8f0;border:1px solid #bbddc4}.boundary{margin:0;color:#876b2d;font-size:10px}@media(max-width:1200px){.form-grid{grid-template-columns:repeat(3,minmax(135px,1fr))}.transfer-grid{grid-template-columns:1fr;min-height:460px}.transfer-buttons{flex-direction:row}.detail-grid{grid-template-columns:1fr}.transaction-actions{flex-wrap:wrap}}
</style>
