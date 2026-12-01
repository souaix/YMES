<script setup lang="ts">
import { computed, ref } from 'vue'

type Scenario = 'success' | 'erp-fail' | 'erp-timeout' | 'mes-fail-cancel-ok' | 'mes-fail-cancel-fail' | 'mes-timeout'
type Defect = { errorNo: string; reason: string; qty: number }
type BinQty = { binNo: string; qty: number }
type ScrapLot = {
  id: string; moNo: string; lotNo: string; orgLotNo: string; lotSerial: string; opNo: string
  productNo: string; productVersion: string; qty: number; unitNo: string; inventoryNo: string
  baseLotNo: string; inputDate: string; bookingFlag: 0 | 1; sourceKind: 0 | 1 | 2
  source: 'Lot Scrap' | 'Component Scrap' | 'FailBin'; defects: Defect[]; binRows: BinQty[]
}
type HistoryRow = { time: string; moNo: string; lots: string; qty: number; erpNo: string; erp: string; mes: string; cancel: string; booking: string; reconcile: string }

const props = defineProps<{ developmentPreview: boolean }>()
defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview)

function seedLots(): ScrapLot[] {
  return [
    { id: 's1', moNo: 'MO-DEV-618-01', lotNo: 'LOT-DEV-SCR-1801', orgLotNo: 'ORG-DEV-1801', lotSerial: 'SER-DEV-1801-01', opNo: 'OP-TEST', productNo: 'PRD-DEV-618-A', productVersion: 'A1', qty: 6, unitNo: 'PCS', inventoryNo: 'WIP-SCR-DEV-01', baseLotNo: 'BASE-DEV-618-01', inputDate: '2026-11-28 08:40:00', bookingFlag: 0, sourceKind: 0, source: 'Lot Scrap', defects: [{ errorNo: 'E-DEV-101', reason: '外觀刮傷', qty: 4 }, { errorNo: 'E-DEV-104', reason: '尺寸超差', qty: 2 }], binRows: [] },
    { id: 's2', moNo: 'MO-DEV-618-01', lotNo: 'LOT-DEV-SCR-1802', orgLotNo: 'ORG-DEV-1802', lotSerial: 'SER-DEV-1802-02', opNo: 'OP-ASSY', productNo: 'PRD-DEV-618-A', productVersion: 'A1', qty: 2, unitNo: 'PCS', inventoryNo: 'WIP-SCR-DEV-01', baseLotNo: 'BASE-DEV-618-01', inputDate: '2026-11-28 10:15:00', bookingFlag: 0, sourceKind: 1, source: 'Component Scrap', defects: [{ errorNo: 'E-DEV-208', reason: '元件短路', qty: 2 }], binRows: [] },
    { id: 's3', moNo: 'MO-DEV-618-01', lotNo: 'LOT-DEV-SCR-1803', orgLotNo: 'ORG-DEV-1803', lotSerial: 'SER-DEV-1803-01', opNo: 'OP-FT', productNo: 'PRD-DEV-618-A', productVersion: 'A1', qty: 3, unitNo: 'PCS', inventoryNo: 'WIP-SCR-DEV-02', baseLotNo: 'BASE-DEV-618-01', inputDate: '2026-11-29 13:22:00', bookingFlag: 1, sourceKind: 0, source: 'Lot Scrap', defects: [{ errorNo: 'E-DEV-301', reason: '電性測試失敗', qty: 3 }], binRows: [] },
    { id: 's4', moNo: 'MO-DEV-618-02', lotNo: 'LOT-DEV-SCR-1811', orgLotNo: 'ORG-DEV-1811', lotSerial: 'SER-DEV-1811-04', opNo: 'OP-PACK', productNo: 'PRD-DEV-618-B', productVersion: 'B2', qty: 5, unitNo: 'PCS', inventoryNo: 'WIP-SCR-DEV-03', baseLotNo: 'BASE-DEV-618-02', inputDate: '2026-11-30 15:00:00', bookingFlag: 0, sourceKind: 0, source: 'Lot Scrap', defects: [{ errorNo: 'E-DEV-406', reason: '包裝破損', qty: 5 }], binRows: [] },
    { id: 's5', moNo: 'MO-DEV-618-02', lotNo: 'LOT-DEV-SCR-1812', orgLotNo: 'ORG-DEV-1812', lotSerial: 'SER-DEV-1812-05', opNo: 'OP-PACK', productNo: 'PRD-DEV-618-B', productVersion: 'B2', qty: 3, unitNo: 'PCS', inventoryNo: 'WIP-SCR-DEV-03', baseLotNo: 'BASE-DEV-618-02', inputDate: '2026-11-30 15:12:00', bookingFlag: 0, sourceKind: 2, source: 'FailBin', defects: [], binRows: [{ binNo: 'DEV_BIN_A', qty: 2 }, { binNo: 'DEV_BIN_C', qty: 1 }] },
  ]
}

const moOptions = ['MO-DEV-618-01', 'MO-DEV-618-02']
const sheetTypes = [{ value: 'SCR01', label: 'SCR01｜工單報廢入庫' }, { value: 'SCR02', label: 'SCR02｜報廢批入庫' }]
const inventories = [
  { value: 'SCRAP-DEV-01', label: 'SCRAP-DEV-01｜報廢庫 A', type: 3, erpNo: 'ERP-SCRAP-A' },
  { value: 'SCRAP-DEV-02', label: 'SCRAP-DEV-02｜報廢庫 B', type: 3, erpNo: 'ERP-SCRAP-B' },
]
const locators = ['SCR-RACK-01', 'SCR-RACK-02', 'SCR-RACK-05']
const lots = ref<ScrapLot[]>(dev.value ? seedLots() : [])
const selectedMOs = ref<string[]>([])
const selectedIds = ref<string[]>([])
const activeId = ref('')
const queried = ref(false)
const scanMode = ref<'select' | 'remove'>('select')
const useOrgLotNo = ref(false) // DEV fixture for SysInfo.OrgLotNoToERP.
const scenario = ref<Scenario>('success')
const history = ref<HistoryRow[]>([])
const form = ref({ sheetType: sheetTypes[0].value, referenceLotNo: '', scanLotNo: '', scanInventoryNo: '', inventoryNo: inventories[0].value, locatorNo: '', scrInNo: '' })
const busy = ref(false)
const error = ref('')
const info = ref('初始畫面沒有已選工單；可多選 MO 或以 Reference Lot 對應工單。')
const erpPayload = ref('尚未建立 T100 報廢入庫 request。')
const mesPayload = ref('尚未建立 MES 入庫 request。')

const selectedSheetType = computed(() => sheetTypes.find(item => item.value === form.value.sheetType)?.label ?? '')
const destination = computed(() => inventories.find(item => item.value === form.value.inventoryNo) ?? null)
const destinationERPNo = computed(() => destination.value?.erpNo ?? '')
const availableRows = computed(() => queried.value
  ? lots.value.filter(row => selectedMOs.value.includes(row.moNo) && row.bookingFlag === 0 && !selectedIds.value.includes(row.id))
  : [])
const selectedRows = computed(() => selectedIds.value.map(id => lots.value.find(row => row.id === id)).filter((row): row is ScrapLot => !!row))
const selectedQty = computed(() => selectedRows.value.reduce((sum, row) => sum + row.qty, 0))
const activeLot = computed(() => lots.value.find(row => row.id === activeId.value) ?? selectedRows.value[0] ?? availableRows.value[0] ?? null)
const scenarioLabels: Record<Scenario, string> = {
  success: 'T100 與 MES 成功',
  'erp-fail': 'T100 明確失敗',
  'erp-timeout': 'T100 timeout（結果未知）',
  'mes-fail-cancel-ok': 'MES 失敗／T100 取消成功',
  'mes-fail-cancel-fail': 'MES 失敗／T100 取消失敗',
  'mes-timeout': 'MES timeout（舊 Form 不取消 T100）',
}

function allowDev(): boolean {
  if (dev.value) return true
  error.value = '本頁只提供 DEV 假資料；未連接 T100、MES EAI 或資料庫。'
  return false
}
function toggleMO(moNo: string): void {
  selectedMOs.value = selectedMOs.value.includes(moNo) ? selectedMOs.value.filter(value => value !== moNo) : [...selectedMOs.value, moNo]
}
function queryByMO(): void {
  error.value = ''
  info.value = ''
  if (!allowDev()) return
  if (!selectedMOs.value.length) { queried.value = false; selectedIds.value = []; error.value = '請至少選擇一筆工單。'; return }
  queried.value = true
  selectedIds.value = []
  activeId.value = ''
  info.value = `已載入所選 ${selectedMOs.value.length} 筆 MO 的 Lot Scrap／Component Scrap；列表只顯示 BookingFlag=0。`
}
function findByReferenceLot(): void {
  error.value = ''
  const lotNo = form.value.referenceLotNo.trim().toUpperCase()
  if (!lotNo) { error.value = '請輸入 Reference Lot。'; return }
  const row = lots.value.find(item => item.lotNo.toUpperCase() === lotNo || item.orgLotNo.toUpperCase() === lotNo)
  if (!row) { selectedMOs.value = []; queried.value = false; selectedIds.value = []; error.value = 'DEV 找不到此 Reference Lot；原 Form 會清空 MO 並載入空結果。'; return }
  selectedMOs.value = [row.moNo]
  queryByMO()
  activeId.value = row.id
  info.value = `已模擬 LoadLotBasisJoinState，取該 lot 第一筆 MO ${row.moNo}，再載入同工單全部可用報廢 lot。`
}
function groupKey(row: ScrapLot): string { return `${row.lotNo}|${row.inventoryNo}|${row.lotSerial}` }
function selectLot(row: ScrapLot): void {
  selectedIds.value = [...new Set([...selectedIds.value, ...availableRows.value.filter(item => groupKey(item) === groupKey(row)).map(item => item.id)])]
  activeId.value = row.id
}
function removeLot(row: ScrapLot): void {
  const remove = new Set(selectedRows.value.filter(item => groupKey(item) === groupKey(row)).map(item => item.id))
  selectedIds.value = selectedIds.value.filter(id => !remove.has(id))
  activeId.value = row.id
}
function selectAll(): void { selectedIds.value = [...new Set([...selectedIds.value, ...availableRows.value.map(row => row.id)])] }
function clearSelection(): void { selectedIds.value = [] }
function scanLot(): void {
  error.value = ''
  if (!allowDev()) return
  const lotNo = form.value.scanLotNo.trim().toUpperCase()
  if (!lotNo) { error.value = '請輸入或刷入 LotNo。'; return }
  const matches = lots.value.filter(row => row.lotNo.toUpperCase() === lotNo && (!form.value.scanInventoryNo || row.inventoryNo === form.value.scanInventoryNo))
  if (!matches.length) { error.value = '找不到符合 LotNo／來源庫房的 DEV 列。'; return }
  const row = matches[0]
  if (!selectedMOs.value.includes(row.moNo)) selectedMOs.value = [...selectedMOs.value, row.moNo]
  queried.value = true
  if (scanMode.value === 'select') {
    const eligible = matches.filter(item => item.bookingFlag === 0)
    selectedIds.value = [...new Set([...selectedIds.value, ...eligible.map(item => item.id)])]
    info.value = eligible.length ? `已選入 ${eligible.length} 筆 LotSerial；數量以完整來源列入庫。` : '該 lot 已預約，不可選取。'
  } else {
    const keys = new Set(matches.map(groupKey))
    const byId = new Map<string, ScrapLot>(lots.value.map(item => [item.id, item] as const))
    selectedIds.value = selectedIds.value.filter(id => {
      const selected = byId.get(id)
      return !selected || !keys.has(groupKey(selected))
    })
    info.value = `已移除 Lot ${lotNo} 的已選列。`
  }
  activeId.value = row.id
  form.value.scanLotNo = ''
}
function resetAfterSuccess(): void {
  form.value.referenceLotNo = ''
  form.value.scanLotNo = ''
  form.value.inventoryNo = ''
  form.value.locatorNo = ''
  form.value.scrInNo = ''
  selectedMOs.value = []
  selectedIds.value = []
  activeId.value = ''
  queried.value = false
}
function resetPreview(): void {
  lots.value = dev.value ? seedLots() : []
  form.value = { sheetType: sheetTypes[0].value, referenceLotNo: '', scanLotNo: '', scanInventoryNo: '', inventoryNo: inventories[0].value, locatorNo: '', scrInNo: '' }
  selectedMOs.value = []
  selectedIds.value = []
  activeId.value = ''
  queried.value = false
  useOrgLotNo.value = false
  scenario.value = 'success'
  history.value = []
  erpPayload.value = '尚未建立 T100 報廢入庫 request。'
  mesPayload.value = '尚未建立 MES 入庫 request。'
  error.value = ''
  info.value = '已還原 WP618 DEV 假資料。'
}
function addHistory(row: HistoryRow): void { history.value.unshift(row) }
function confirmStockIn(): void {
  error.value = ''
  info.value = ''
  if (!allowDev() || busy.value) return
  if (!form.value.sheetType) { error.value = '請選擇 T100 報廢入庫單別。'; return }
  if (!selectedMOs.value.length) { error.value = '請至少選擇一筆工單。'; return }
  if (!form.value.inventoryNo) { error.value = '請選擇報廢庫。'; return }
  if (!selectedRows.value.length) { error.value = '請至少選擇一筆報廢 Lot／Serial。'; return }
  busy.value = true
  const batch = [...selectedRows.value]
  batch.forEach(row => { row.bookingFlag = 1 }) // ERP integration reserves eligible source rows; failure finally releases them.
  const qty = batch.reduce((sum, row) => sum + row.qty, 0)
  const erpRows = batch.map(row => ({
    inventoryno: row.inventoryNo, productno: row.productNo, unitno: row.unitNo,
    lotno: useOrgLotNo.value ? row.orgLotNo : row.lotNo, locatorno: 'N/A', qty: row.qty,
    belongtotype: -1, belongtono: 'N/A', inputdate: row.inputDate,
    productversion: row.productVersion, lotserial: row.lotSerial, opno: row.opNo, baselotno: row.baseLotNo,
  }))
  erpPayload.value = JSON.stringify({ service: 'T100 ERP_Stock_IN', requestType: '1', erpDocType: form.value.sheetType, warehouse: destinationERPNo.value, storage: form.value.locatorNo || 'N/A', loginEmpNo: 'DEV-USER', lots: erpRows }, null, 2)
  mesPayload.value = JSON.stringify({ service: 'wsMES.MOStockIn_Scrap_TP', mono: [...new Set(batch.map(row => row.moNo))].join(','), scrinno: 'T100 response: fgdinno', inventoryno: form.value.inventoryNo, lots: batch.map(row => ({ inventoryno: row.inventoryNo, productno: row.productNo, unitno: row.unitNo, lotno: row.lotNo, locatorno: 'N/A', qty: row.qty, belongtotype: -1, belongtono: 'N/A', inputdate: row.inputDate, productversion: row.productVersion, lotserial: row.lotSerial, opno: row.opNo, baselotno: row.baseLotNo })) }, null, 2)
  const stamp = () => new Date().toLocaleString()
  const moLabel = [...new Set(batch.map(row => row.moNo))].join(', ')
  const lotLabel = batch.map(row => `${row.lotNo}/${row.lotSerial}`).join(', ')
  const resetBookings = () => batch.forEach(row => { row.bookingFlag = 0 })

  window.setTimeout(() => {
    if (scenario.value === 'erp-fail' || scenario.value === 'erp-timeout') {
      const timeout = scenario.value === 'erp-timeout'
      resetBookings()
      addHistory({ time: stamp(), moNo: moLabel, lots: lotLabel, qty, erpNo: timeout ? '未知' : '—', erp: timeout ? 'timeout／結果未知' : '明確失敗', mes: '未呼叫', cancel: '未呼叫', booking: '失敗路徑更新 BookingFlag=0', reconcile: timeout ? '可能已建 ERP 單；需對帳後再重送' : '無 MES 寫入' })
      error.value = timeout ? 'T100 回覆逾時；舊 Form 未判定 ERP 是否已建單，MES 未呼叫，仍會重設 BookingFlag。' : 'T100 建單失敗；MES 未呼叫，已模擬釋放 BookingFlag。'
      busy.value = false
      return
    }

    const erpNo = `DEV-T100-SCR-${Date.now().toString().slice(-8)}`
    form.value.scrInNo = erpNo
    if (scenario.value === 'mes-timeout') {
      resetBookings()
      addHistory({ time: stamp(), moNo: moLabel, lots: lotLabel, qty, erpNo, erp: '成功', mes: 'timeout／結果未知', cancel: '未呼叫（exception path）', booking: '已模擬更新 BookingFlag=0', reconcile: 'MES 可能已部分完成；需 ERP／MES 對帳' })
      error.value = 'MES 呼叫逾時進入 exception path；舊 Form 沒有呼叫 T100 取消，並會重設 BookingFlag。'
      busy.value = false
      return
    }

    if (scenario.value === 'mes-fail-cancel-ok' || scenario.value === 'mes-fail-cancel-fail') {
      const canceled = scenario.value === 'mes-fail-cancel-ok'
      resetBookings()
      addHistory({ time: stamp(), moNo: moLabel, lots: lotLabel, qty, erpNo, erp: '成功', mes: '明確失敗', cancel: canceled ? 'T100 取消成功' : 'T100 取消失敗／結果未知', booking: 'MES 未成功後更新 BookingFlag=0', reconcile: canceled ? 'ERP 已取消，來源 lot 保留' : 'ERP 可能仍有單；來源 lot 保留且再次可選，需人工對帳' })
      error.value = canceled ? 'MES 明確回覆失敗；DEV 模擬 T100 取消成功，工單與選取資料保留。' : 'MES 明確回覆失敗，T100 取消也失敗；Form 仍更新 BookingFlag=0，需先對帳，避免重複建單。'
      busy.value = false
      return
    }

    const completedIds = new Set(batch.map(row => row.id))
    lots.value = lots.value.filter(row => !completedIds.has(row.id)) // Core deletes/moves the consumed source rows.
    addHistory({ time: stamp(), moNo: moLabel, lots: lotLabel, qty, erpNo, erp: '成功', mes: '成功：報廢庫入庫並結批', cancel: '不需要', booking: '來源 Scrap rows 已移除', reconcile: 'TBLINVSCRINBASIS State=2；依全量 Qty 模擬' })
    info.value = `DEV 模擬完成：T100 報廢入庫單 ${erpNo}，共 ${batch.length} 筆／${qty} ${batch[0]?.unitNo ?? ''}。`
    resetAfterSuccess()
    busy.value = false
  }, 220)
}
</script>

<template>
  <section class="wp618-page">
    <header class="page-head"><div><p class="eyebrow">WIP / WP618</p><h1>不良品入庫至 T100 ERP</h1><p class="subtitle">選取工單報廢批與 LotSerial，T100 建立報廢入庫單後由 MES 寫入報廢庫並結批。</p></div><div class="head-actions"><span class="dev-pill">DEV 假資料｜不呼叫 ERP／MES</span><button type="button" @click="resetPreview">還原 DEV</button><button type="button" @click="$emit('close')">關閉</button></div></header>
    <div class="source-strip"><span><b>Native</b> frmInventory_ScrapStockIN_T100</span><span><b>T100</b> ERP_Stock_IN RequestType=1</span><span><b>MES</b> MOStockIn_Scrap_TP</span><span><b>Scope</b> Source 0／1／2：Lot Scrap／Component Scrap／FailBin</span></div>

    <section class="panel filter-panel">
      <div class="form-grid">
        <label><span>T100 報廢入庫單別（DocType=2）</span><select v-model="form.sheetType" :disabled="busy"><option v-for="type in sheetTypes" :key="type.value" :value="type.value">{{ type.label }}</option></select></label>
        <label><span>報廢庫（InventoryType=3）</span><select v-model="form.inventoryNo" :disabled="busy"><option value="">請選擇報廢庫</option><option v-for="inventory in inventories" :key="inventory.value" :value="inventory.value">{{ inventory.label }}</option></select></label>
        <label><span>ERP 庫房代碼（ERPInventoryNo）</span><input :value="destinationERPNo || '—'" readonly /></label>
        <label><span>儲位（可空；傳給 T100）</span><select v-model="form.locatorNo" :disabled="busy || !form.inventoryNo"><option value="">不指定（N/A）</option><option v-for="locator in locators" :key="locator" :value="locator">{{ locator }}</option></select></label>
        <label><span>T100 入庫單號（唯讀）</span><input v-model="form.scrInNo" readonly placeholder="ERP 建單後回填" /></label>
        <label><span>ERP LotNo 系統參數</span><select v-model="useOrgLotNo" :disabled="busy"><option :value="false">OrgLotNoToERP=0：傳 MES LotNo</option><option :value="true">OrgLotNoToERP=1：傳 OrgLotNo</option></select></label>
      </div>
      <div class="mo-toolbar"><div><b>工單候選</b><span>允許多選；Reference Lot 會取其第一筆 MO，再載入該 MO 的全部報廢 Lot。</span></div><div class="mo-options"><label v-for="mo in moOptions" :key="mo"><input type="checkbox" :checked="selectedMOs.includes(mo)" :disabled="busy" @change="toggleMO(mo)" />{{ mo }}</label></div><button class="primary" type="button" :disabled="busy || !developmentPreview" @click="queryByMO">載入工單報廢批</button></div>
      <div class="reference-row"><label><span>Reference Lot（掃描後按 Enter 或查詢）</span><input v-model="form.referenceLotNo" :disabled="busy" placeholder="LOT-DEV-SCR-1801" @keyup.enter="findByReferenceLot" /></label><button type="button" :disabled="busy" @click="findByReferenceLot">依批號載入</button><label><span>Lot 掃描模式</span><select v-model="scanMode" :disabled="busy"><option value="select">選入</option><option value="remove">移除</option></select></label><label><span>LotNo 條碼</span><input v-model="form.scanLotNo" :disabled="busy" placeholder="掃描 LotNo" @keyup.enter="scanLot" /></label><label><span>來源庫房（可空）</span><input v-model="form.scanInventoryNo" :disabled="busy" placeholder="InventoryNo" /></label><button type="button" :disabled="busy" @click="scanLot">執行掃描</button></div>
    </section>

    <section class="panel grid-panel"><div class="section-title"><div><h2>不良批選取</h2><p>來源資料以 LotNo＋InventoryNo＋LotSerial 識別；雙擊移動單筆。包含 Source 0／1／2 三類來源。</p></div><div class="toolbar"><button type="button" :disabled="busy || !queried" @click="selectAll">全選可用列</button><button type="button" :disabled="busy || !selectedRows.length" @click="clearSelection">清除已選</button></div></div>
      <div class="duo-grid"><div class="list-card"><h3>可入庫（{{ availableRows.length }}）｜BookingFlag=0</h3><div class="table-wrap"><table><thead><tr><th>工單</th><th>LotNo</th><th>LotSerial</th><th>ProductNo</th><th>Qty</th><th>Unit</th><th>來源庫房</th><th>OPNo</th><th>來源類型</th></tr></thead><tbody><tr v-for="row in availableRows" :key="row.id" :class="{ active: activeId === row.id }" @click="activeId = row.id" @dblclick="selectLot(row)"><td>{{ row.moNo }}</td><td>{{ row.lotNo }}</td><td>{{ row.lotSerial }}</td><td>{{ row.productNo }}</td><td class="num">{{ row.qty }}</td><td>{{ row.unitNo }}</td><td>{{ row.inventoryNo }}</td><td>{{ row.opNo }}</td><td>{{ row.source }}</td></tr><tr v-if="!availableRows.length"><td colspan="9" class="empty">{{ queried ? '沒有可入庫報廢批（已預約列不顯示）' : '請選擇工單後載入' }}</td></tr></tbody></table></div></div><div class="transfer-mark"><button type="button" title="移除已選" :disabled="busy || !selectedRows.length" @click="clearSelection">↑</button><button type="button" title="選入全部可用列" :disabled="busy || !availableRows.length" @click="selectAll">↓</button></div><div class="list-card"><h3>已選報廢批（{{ selectedRows.length }}）</h3><div class="table-wrap"><table><thead><tr><th>工單</th><th>LotNo</th><th>LotSerial</th><th>ProductNo</th><th>Qty</th><th>Unit</th><th>來源庫房</th><th>OPNo</th></tr></thead><tbody><tr v-for="row in selectedRows" :key="row.id" :class="{ active: activeId === row.id }" @click="activeId = row.id" @dblclick="removeLot(row)"><td>{{ row.moNo }}</td><td>{{ row.lotNo }}</td><td>{{ row.lotSerial }}</td><td>{{ row.productNo }}</td><td class="num">{{ row.qty }}</td><td>{{ row.unitNo }}</td><td>{{ row.inventoryNo }}</td><td>{{ row.opNo }}</td></tr><tr v-if="!selectedRows.length"><td colspan="8" class="empty">尚未選取報廢批</td></tr></tbody></table></div></div></div>
    </section>

    <section class="detail-grid"><div class="panel detail-panel"><h2>LotSerial 不良原因（TBLWIPCONT_ERROR relation）</h2><div><b>MO／Lot</b><span>{{ activeLot ? `${activeLot.moNo} / ${activeLot.lotNo}` : '—' }}</span></div><div><b>LotSerial</b><span>{{ activeLot?.lotSerial || '—' }}</span></div><div><b>Product／Version</b><span>{{ activeLot ? `${activeLot.productNo} / ${activeLot.productVersion}` : '—' }}</span></div><div><b>數量／單位</b><span>{{ activeLot ? `${activeLot.qty} ${activeLot.unitNo}` : '—' }}</span></div><div class="defect-table"><table><thead><tr><th>ErrorNo</th><th>ReasonName</th><th>ErrorQty</th></tr></thead><tbody><tr v-for="item in activeLot?.defects ?? []" :key="item.errorNo"><td>{{ item.errorNo }}</td><td>{{ item.reason }}</td><td class="num">{{ item.qty }}</td></tr><tr v-if="!activeLot?.defects.length"><td colspan="3" class="empty">無原因資料</td></tr></tbody></table></div><div v-if="activeLot?.sourceKind === 2" class="defect-table"><b>FailBin 欄位（DEV 動態示意）</b><table><thead><tr><th>BinNo</th><th>Qty</th></tr></thead><tbody><tr v-for="bin in activeLot.binRows" :key="bin.binNo"><td>{{ bin.binNo }}</td><td class="num">{{ bin.qty }}</td></tr></tbody></table><small>正式 Bin 欄位由 TBL_SYSBIN.BinOrder 與來源表 metadata 決定，DEV 名稱不是 schema。</small></div></div>
      <div class="panel payload-panel"><div class="section-title"><div><h2>DEV T100／MES 模擬</h2><p>MES 使用 LotNo（不受 OrgLotNoToERP 設定影響）；儲位只傳 T100，舊 Core 不寫 Locator。Form 傳 MES list 時不帶 Source，Core 依來源表反查 Source 0／1／2。</p></div><label class="scenario"><span>模擬路徑</span><select v-model="scenario" :disabled="busy"><option value="success">{{ scenarioLabels.success }}</option><option value="erp-fail">{{ scenarioLabels['erp-fail'] }}</option><option value="erp-timeout">{{ scenarioLabels['erp-timeout'] }}</option><option value="mes-fail-cancel-ok">{{ scenarioLabels['mes-fail-cancel-ok'] }}</option><option value="mes-fail-cancel-fail">{{ scenarioLabels['mes-fail-cancel-fail'] }}</option><option value="mes-timeout">{{ scenarioLabels['mes-timeout'] }}</option></select></label></div><div class="payload-columns"><div><h3>T100 ERP_Stock_IN</h3><pre>{{ erpPayload }}</pre></div><div><h3>MES MOStockIn_Scrap_TP</h3><pre>{{ mesPayload }}</pre></div></div><div class="summary"><span>工單 {{ [...new Set(selectedRows.map(row => row.moNo))].join(', ') || '—' }}</span><span>Selected {{ selectedRows.length }}</span><span>合計 {{ selectedQty }}</span><span>ERP Warehouse {{ destinationERPNo || '—' }}</span><span>Storage {{ form.locatorNo || 'N/A' }}</span></div><div class="confirm-row"><span>確認條件：單別、至少一個 MO、報廢庫、至少一筆 LotSerial。</span><button class="primary" type="button" :disabled="busy || !developmentPreview" @click="confirmStockIn">{{ busy ? '處理中…' : '確認報廢入庫' }}</button></div></div></section>

    <section class="panel history-panel"><div class="section-title"><div><h2>DEV 入庫歷程</h2><p>失敗後舊 Form 保留 MO／Lot 選取並呼叫 BookingFlag 回復；MES exception path 不會執行 ERP 取消。</p></div></div><div class="table-wrap history-wrap"><table><thead><tr><th>時間</th><th>MO</th><th>Lot／Serial</th><th>Qty</th><th>T100 單號</th><th>ERP</th><th>MES</th><th>T100 Cancel</th><th>BookingFlag</th><th>對帳</th></tr></thead><tbody><tr v-for="(row, index) in history" :key="row.time + row.erpNo + index"><td>{{ row.time }}</td><td>{{ row.moNo }}</td><td>{{ row.lots }}</td><td class="num">{{ row.qty }}</td><td>{{ row.erpNo }}</td><td>{{ row.erp }}</td><td>{{ row.mes }}</td><td>{{ row.cancel }}</td><td>{{ row.booking }}</td><td>{{ row.reconcile }}</td></tr><tr v-if="!history.length"><td colspan="10" class="empty">尚無 DEV 報廢入庫歷程</td></tr></tbody></table></div></section>
    <p v-if="error" class="feedback error" role="alert">{{ error }}</p><p v-else-if="info" class="feedback success" role="status">{{ info }}</p>
    <footer class="boundary">DEV only：本頁僅變更瀏覽器假資料；未送 T100 EAI request、未呼叫 MES Service、未更改 BookingFlag／Lot State／報廢庫。Oracle DDL 缺項已交接，不以 fixture 推造 schema。</footer>
  </section>
</template>

<style scoped>
.wp618-page{height:100%;min-height:680px;display:flex;flex-direction:column;gap:8px;overflow:auto;padding:10px 12px;background:#f5f6f8;color:#253142;font:12px/1.4 "Segoe UI",Arial,sans-serif;box-sizing:border-box}.page-head{display:flex;justify-content:space-between;align-items:flex-start;gap:12px}.eyebrow{margin:0;color:#738092;font-size:11px;letter-spacing:.08em}.page-head h1{margin:2px 0;font-size:20px;font-weight:600}.subtitle{margin:2px 0;color:#687486}.head-actions,.toolbar,.confirm-row,.mo-options{display:flex;align-items:center;gap:7px;flex-wrap:wrap}.head-actions button,.panel button{height:28px;padding:0 9px;border:1px solid #aeb6c2;border-radius:3px;background:linear-gradient(#fff,#f3f5f6);color:#263548;font:inherit;cursor:pointer;white-space:nowrap}.panel button:disabled,.head-actions button:disabled{opacity:.5;cursor:not-allowed}.dev-pill{padding:5px 9px;border:1px solid #e5d09a;border-radius:12px;background:#fff7df;color:#795c18;font-size:11px}.source-strip{display:flex;gap:7px;flex-wrap:wrap}.source-strip span,.panel{border:1px solid #c8ced7;border-radius:3px;background:#fff;box-shadow:0 1px 2px #1520310d}.source-strip span{padding:4px 7px;color:#667386;font-size:10px}.source-strip b{margin-right:4px;color:#34445c}.panel{min-width:0;padding:8px 9px}.form-grid{display:grid;grid-template-columns:repeat(3,minmax(160px,1fr));gap:7px}.form-grid label,.reference-row label,.scenario{display:flex;flex-direction:column;gap:3px;min-width:0}.form-grid span,.reference-row span,.scenario span{color:#5c6674;font-size:10px}.form-grid input,.form-grid select,.reference-row input,.reference-row select,.scenario select{height:27px;min-width:0;padding:3px 6px;border:1px solid #aeb6c2;border-radius:2px;background:#fff;color:#243246;font:inherit}.mo-toolbar{display:flex;align-items:center;gap:10px;flex-wrap:wrap;margin-top:8px;padding:6px;background:#f7f8fa;border:1px solid #d9dee5}.mo-toolbar>div:first-child{display:flex;flex-direction:column;gap:2px}.mo-toolbar>div:first-child span{color:#778393;font-size:10px}.mo-options label{display:flex;align-items:center;gap:4px}.primary{border-color:#426a9c!important;background:#4c76aa!important;color:#fff!important}.reference-row{display:grid;grid-template-columns:1.3fr auto 120px 1fr 1fr auto;align-items:end;gap:7px;margin-top:8px}.grid-panel{display:flex;flex-direction:column;gap:7px;min-height:270px;flex:1}.section-title{display:flex;align-items:center;justify-content:space-between;gap:8px}.section-title h2,.detail-panel h2{margin:0;font-size:13px;color:#334156}.section-title p{margin:1px 0;color:#718095;font-size:10px}.duo-grid{display:grid;grid-template-columns:minmax(0,1fr) 42px minmax(0,1fr);gap:7px;flex:1;min-height:220px}.list-card{display:flex;flex-direction:column;min-width:0;min-height:0;border:1px solid #d1d7df;background:#fff}.list-card h3{margin:0;padding:5px 7px;background:#eef1f5;font-size:11px;color:#425168}.table-wrap{flex:1;min-height:85px;overflow:auto;border:1px solid #d5dae1}.table-wrap table,.defect-table table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:10px}.table-wrap th,.table-wrap td,.defect-table th,.defect-table td{padding:4px 6px;border:1px solid #d2d8e0;text-align:left}.table-wrap th,.defect-table th{position:sticky;top:0;background:#eef1f5;color:#48566a}.table-wrap tbody tr{cursor:pointer}.table-wrap tbody tr:hover td{background:#f3f7fb}.table-wrap tbody tr.active td{background:#fff0ad}.transfer-mark{display:flex;flex-direction:column;justify-content:center;gap:6px}.transfer-mark button{width:34px;padding:0!important;font-size:17px!important}.num{text-align:right!important}.empty{text-align:center!important;color:#828d9b!important;padding:13px!important;cursor:default}.detail-grid{display:grid;grid-template-columns:minmax(280px,1fr) minmax(480px,1.7fr);gap:8px}.detail-panel{display:flex;flex-direction:column;gap:7px}.detail-panel>div:not(.defect-table){display:flex;justify-content:space-between;gap:8px;padding:3px 6px;border-left:2px solid #d4dbe3}.detail-panel b{color:#47566b;font-size:10px}.detail-panel span{color:#27364b}.defect-table{max-height:110px;overflow:auto}.payload-panel{display:flex;flex-direction:column;gap:7px}.scenario{min-width:220px}.payload-panel pre{max-height:125px;overflow:auto;margin:0;padding:6px;border:1px solid #d5dae1;background:#f6f7f9;color:#34445a;font:9px/1.4 Consolas,monospace;white-space:pre-wrap}.summary{display:flex;gap:6px;flex-wrap:wrap}.summary span{padding:3px 6px;border:1px solid #d8dde4;border-radius:9px;background:#f7f8fa;color:#5c6879;font-size:9px}.confirm-row{justify-content:space-between}.confirm-row span{color:#687486;font-size:10px}.history-wrap{max-height:115px}.feedback{margin:0;padding:6px 8px;border-radius:3px;font-size:11px}.feedback.error{color:#922d26;background:#fff0ef;border:1px solid #e7c1bd}.feedback.success{color:#25623d;background:#edf8f0;border:1px solid #bbddc4}.boundary{margin:0;color:#876b2d;font-size:10px}@media(max-width:1100px){.form-grid,.detail-grid{grid-template-columns:1fr}.reference-row{grid-template-columns:1fr 1fr}.duo-grid{grid-template-columns:1fr;min-height:440px}.transfer-mark{flex-direction:row;justify-content:center}.transfer-mark button{transform:rotate(90deg)}.history-wrap{max-height:220px}}
.payload-columns{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:7px}.payload-columns>div{min-width:0}.payload-columns h3{margin:0 0 3px;font-size:10px;color:#526176}.payload-columns pre{max-height:105px}.defect-table b{display:block;margin:4px 0;color:#47566b;font-size:10px}.detail-panel small{color:#778393;font-size:9px}.history-panel p{color:#718095;font-size:10px}@media(max-width:760px){.payload-columns{grid-template-columns:1fr}}
</style>
