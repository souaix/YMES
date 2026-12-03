<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type DeviceMaster = {
  customerNo: string; cusProductNo: string; cusProductVer: string; productNo: string
  status: number; cusDeviceDesc: string; cusDeviceSpec: string; country: string; sourceDevice: string
  creator: string; createDate: string; groupDevice: string; fgCode: string; cpCode: string; device: string
  cusDeviceProcess: string; cuDeviceWipPnCode: string
}
type DeviceBin = {
  dataSerial: string; customerNo: string; cusProductNo: string; cusProductVer: string; productNo: string
  binNo: string; binType: string; lotpackType: string; cassetteColor: string; pkgKind: string
  frameQty: number | string; frameSize: string; labelRemark: string; specialLabel: string
  creator: string; createDate: string; targetDevice: string
}
type LookupRow = { label: string; detail: string; raw?: Record<string, string> }
type MainMode = 'add' | 'edit' | null
type BinMode = 'add' | 'edit' | 'copy' | null
type LookupMode = 'customer' | 'material' | 'bin' | 'th-product' | null

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { currentUserNo: '', developmentPreview: false })
const emit = defineEmits<{ close: [] }>()

const mainRows = ref<DeviceMaster[]>([
  { customerNo: 'DEV-CUS-010', cusProductNo: 'ACME-DEV-A1', cusProductVer: 'A03', productNo: 'DEV-MTL-1001', status: 1, cusDeviceDesc: 'DEV 控制器主 DEVICE', cusDeviceSpec: 'QFN-48 / 3.3V', country: 'TW', sourceDevice: 'ACME-X1', creator: 'DEVUSER', createDate: '2026-11-28 09:30', groupDevice: 'DEV-GROUP-QFN', fgCode: 'DEV-FG-1001', cpCode: 'DEV-CP-1001', device: 'DEV-DEVICE-A', cusDeviceProcess: 'FT-A', cuDeviceWipPnCode: 'DEV-WIP-A1' },
  { customerNo: 'DEV-CUS-020', cusProductNo: 'NORTH-DEV-B2', cusProductVer: 'B01', productNo: 'DEV-MTL-2002', status: 0, cusDeviceDesc: 'DEV 感測器測試設定', cusDeviceSpec: 'SOT-23 / 1.8V', country: 'US', sourceDevice: 'NORTH-S2', creator: 'DEVUSER', createDate: '2026-11-26 14:10', groupDevice: 'DEV-GROUP-SOT', fgCode: 'DEV-FG-2002', cpCode: 'DEV-CP-2002', device: 'DEV-DEVICE-B', cusDeviceProcess: 'FT-B', cuDeviceWipPnCode: 'DEV-WIP-B2' },
])
const binRows = ref<DeviceBin[]>([
  { dataSerial: 'DEV-CD-0001', customerNo: 'DEV-CUS-010', cusProductNo: 'ACME-DEV-A1', cusProductVer: 'A03', productNo: 'DEV-MTL-1001', binNo: 'BIN-A01', binType: '良品', lotpackType: '好壞品分開整', cassetteColor: '黑色', pkgKind: 'CASSETTE', frameQty: 120, frameSize: '8', labelRemark: 'DEV 良品標籤', specialLabel: '', creator: 'DEVUSER', createDate: '2026-11-28 09:35', targetDevice: 'DEV-DEVICE-A' },
  { dataSerial: 'DEV-CD-0002', customerNo: 'DEV-CUS-010', cusProductNo: 'ACME-DEV-A1', cusProductVer: 'A03', productNo: 'DEV-MTL-1001', binNo: 'BIN-A99', binType: '不良品', lotpackType: '好壞品分開整', cassetteColor: '白色', pkgKind: 'TRAY', frameQty: 20, frameSize: '6', labelRemark: 'DEV 不良品標籤', specialLabel: '隔離', creator: 'DEVUSER', createDate: '2026-11-28 09:36', targetDevice: 'DEV-DEVICE-A' },
  { dataSerial: 'DEV-CD-0003', customerNo: 'DEV-CUS-020', cusProductNo: 'NORTH-DEV-B2', cusProductVer: 'B01', productNo: 'DEV-MTL-2002', binNo: 'BIN-B01', binType: '良品', lotpackType: '不受限制', cassetteColor: '', pkgKind: 'SINGLE BOX', frameQty: 80, frameSize: '12', labelRemark: '', specialLabel: '', creator: 'DEVUSER', createDate: '2026-11-26 14:14', targetDevice: 'DEV-DEVICE-B' },
])
const initialMainRows = mainRows.value.map(row => ({ ...row }))
const initialBinRows = binRows.value.map(row => ({ ...row }))
const customerOptions = [
  { customerNo: 'DEV-CUS-010', customerName: 'DEV ACME Electronics' },
  { customerNo: 'DEV-CUS-020', customerName: 'DEV Northstar Devices' },
]
const customerMaterialOptions = [
  { customerNo: 'DEV-CUS-010', cusProductNo: 'ACME-DEV-A1', cusProductVer: 'A03', productNo: 'DEV-MTL-1001', materialName: 'DEV QFN controller', groupDevice: 'DEV-GROUP-QFN', fgCode: 'DEV-FG-1001', device: 'DEV-DEVICE-A', process: 'FT-A', wipPnCode: 'DEV-WIP-A1' },
  { customerNo: 'DEV-CUS-010', cusProductNo: 'ACME-DEV-A2', cusProductVer: 'A01', productNo: 'DEV-MTL-1002', materialName: 'DEV power controller', groupDevice: 'DEV-GROUP-QFN', fgCode: 'DEV-FG-1002', device: 'DEV-DEVICE-A2', process: 'FT-A', wipPnCode: 'DEV-WIP-A2' },
  { customerNo: 'DEV-CUS-020', cusProductNo: 'NORTH-DEV-B2', cusProductVer: 'B01', productNo: 'DEV-MTL-2002', materialName: 'DEV sensor interface', groupDevice: 'DEV-GROUP-SOT', fgCode: 'DEV-FG-2002', device: 'DEV-DEVICE-B', process: 'FT-B', wipPnCode: 'DEV-WIP-B2' },
]
const thProducts = [
  { materialNo: 'DEV-MTL-1001', materialType: 'DEV-IC', materialName: 'DEV QFN controller', materialSpec: 'QFN-48', description: 'MTL_P_GROUPDEVICE = DEV-GROUP-QFN' },
  { materialNo: 'DEV-MTL-2002', materialType: 'DEV-IC', materialName: 'DEV sensor interface', materialSpec: 'SOT-23', description: 'MTL_P_GROUPDEVICE = DEV-GROUP-SOT' },
]
const knownBins = ['BIN-A01', 'BIN-A99', 'BIN-B01', 'NONE']

const query = ref('')
const selectedMainId = ref('')
const selectedMainIds = ref<string[]>([])
const selectedBinIds = ref<string[]>([])
const selectedBinId = ref('')
const mainMode = ref<MainMode>(null)
const binMode = ref<BinMode>(null)
const pickerMode = ref<LookupMode>(null)
const pickerQuery = ref('')
const mainDraft = ref<DeviceMaster>(blankMain())
const binDraft = ref<DeviceBin>(blankBin())
const message = ref('')
const error = ref('')
const enabled = computed(() => import.meta.env.DEV && props.developmentPreview && !!props.currentUserNo.trim())
const mainSnapshot = ref<DeviceMaster | null>(null)
const mainDraftInitial = ref<DeviceMaster | null>(null)
const binDraftInitial = ref<DeviceBin | null>(null)
let contextEpoch = 0
const binSnapshot = ref<DeviceBin | null>(null)
const parentSnapshot = ref<DeviceMaster | null>(null)
function equalRow(a: unknown, b: unknown): boolean { return JSON.stringify(a) === JSON.stringify(b) }
function resetContext(): void {
  contextEpoch++
  mainRows.value = initialMainRows.map(row => ({ ...row })); binRows.value = initialBinRows.map(row => ({ ...row }))
  query.value = ''; selectedMainId.value = ''; selectedMainIds.value = []; selectedBinId.value = ''; selectedBinIds.value = []
  mainMode.value = null; binMode.value = null; pickerMode.value = null; pickerQuery.value = ''
  mainDraft.value = blankMain(); binDraft.value = blankBin(); mainSnapshot.value = null; binSnapshot.value = null; parentSnapshot.value = null; mainDraftInitial.value = null; binDraftInitial.value = null
  message.value = ''; error.value = ''
}
watch(() => [props.currentUserNo, props.developmentPreview], resetContext, { flush: 'sync' })
watch(query, () => { selectedMainId.value = ''; selectedMainIds.value = []; selectedBinId.value = ''; selectedBinIds.value = []; message.value = ''; error.value = '' }, { flush: 'sync' })
function syncMainSelection(): void {
  selectedMainId.value = selectedMainIds.value.length === 1 ? selectedMainIds.value[0] : ''
  selectedBinIds.value = []; selectedBinId.value = ''
}
function syncBinSelection(): void { selectedBinId.value = selectedBinIds.value.length === 1 ? selectedBinIds.value[0] : '' }
function toggleAllMain(checked: boolean): void { if (!enabled.value) return; selectedMainIds.value = checked ? visibleMainRows.value.map(mainKey) : []; syncMainSelection() }


function blankMain(): DeviceMaster {
  return { customerNo: '', cusProductNo: '', cusProductVer: '', productNo: '', status: 1, cusDeviceDesc: '', cusDeviceSpec: '', country: '', sourceDevice: '', creator: '', createDate: '', groupDevice: '', fgCode: '', cpCode: '', device: '', cusDeviceProcess: '', cuDeviceWipPnCode: '' }
}
function blankBin(): DeviceBin {
  return { dataSerial: '', customerNo: '', cusProductNo: '', cusProductVer: '', productNo: '', binNo: '', binType: '良品', lotpackType: '', cassetteColor: '', pkgKind: '', frameQty: '', frameSize: '', labelRemark: '', specialLabel: '', creator: '', createDate: '', targetDevice: '' }
}
function mainKey(row: Pick<DeviceMaster, 'customerNo' | 'cusProductNo' | 'cusProductVer' | 'productNo'>): string {
  return JSON.stringify([row.customerNo, row.cusProductNo, row.cusProductVer, row.productNo])
}
const visibleMainRows = computed(() => {
  const term = query.value.trim().toLowerCase()
  if (!term) return mainRows.value
  return mainRows.value.filter(row => Object.values(row).some(value => String(value).toLowerCase().includes(term)))
})
const activeMain = computed(() => mainRows.value.find(row => mainKey(row) === selectedMainId.value) ?? null)
const activeBinRows = computed(() => activeMain.value ? binRows.value.filter(row => mainKey(row) === mainKey(activeMain.value!)) : [])
const activeBin = computed(() => activeBinRows.value.find(row => row.dataSerial === selectedBinId.value) ?? null)
const lookupRows = computed<LookupRow[]>(() => {
  const term = pickerQuery.value.trim().toLowerCase()
  let rows: LookupRow[] = []
  if (pickerMode.value === 'customer') rows = customerOptions.map(row => ({ label: row.customerNo, detail: row.customerName, raw: row }))
  if (pickerMode.value === 'material') rows = customerMaterialOptions.filter(row => !mainDraft.value.customerNo || row.customerNo === mainDraft.value.customerNo).map(row => ({ label: `${row.cusProductNo} / ${row.cusProductVer}`, detail: `${row.productNo} · ${row.materialName}`, raw: row }))
  if (pickerMode.value === 'bin') rows = knownBins.map(binNo => ({ label: binNo, detail: binNo === 'NONE' ? 'Core fallback option' : 'DEV receipt history' }))
  if (pickerMode.value === 'th-product') rows = thProducts.filter(row => row.description.endsWith(activeMain.value?.groupDevice ?? '')).map(row => ({ label: `${row.materialNo} · ${row.materialName}`, detail: `${row.materialType} / ${row.materialSpec}` }))
  if (!term) return rows
  return rows.filter(row => `${row.label} ${row.detail}`.toLowerCase().includes(term))
})

function selectMain(row: DeviceMaster, event?: MouseEvent): void {
  const key = mainKey(row)
  if (!enabled.value) return
  message.value = ''
  error.value = ''
  if (event?.ctrlKey || event?.metaKey) {
    selectedMainIds.value = selectedMainIds.value.includes(key) ? selectedMainIds.value.filter(item => item !== key) : [...selectedMainIds.value, key]
  } else selectedMainIds.value = [key]
  syncMainSelection()
}
function toggleMain(row: DeviceMaster, checked: boolean): void {
  if (!enabled.value) return
  const key = mainKey(row)
  selectedMainIds.value = checked ? [...new Set([...selectedMainIds.value, key])] : selectedMainIds.value.filter(item => item !== key)
  syncMainSelection()
}
function selectBin(row: DeviceBin, event?: MouseEvent): void {
  if (!enabled.value) return
  if (event?.ctrlKey || event?.metaKey) selectedBinIds.value = selectedBinIds.value.includes(row.dataSerial) ? selectedBinIds.value.filter(item => item !== row.dataSerial) : [...selectedBinIds.value, row.dataSerial]
  else selectedBinIds.value = [row.dataSerial]
  syncBinSelection()
}
function toggleBin(row: DeviceBin, checked: boolean): void {
  if (!enabled.value) return
  selectedBinIds.value = checked ? [...new Set([...selectedBinIds.value, row.dataSerial])] : selectedBinIds.value.filter(item => item !== row.dataSerial)
  syncBinSelection()
}
function openMain(mode: Exclude<MainMode, null>): void {
  if (!enabled.value) return
  error.value = ''; message.value = ''
  if (mode === 'edit' && !activeMain.value) { error.value = '請先選取客戶 DEVICE 主檔。'; return }
  mainSnapshot.value = mode === 'edit' && activeMain.value ? { ...activeMain.value } : null
  mainDraft.value = mode === 'edit' && activeMain.value ? { ...activeMain.value } : blankMain()
  mainDraftInitial.value = { ...mainDraft.value }
  mainMode.value = mode
}
function saveMain(): void {
  if (!enabled.value || !mainMode.value) return
  if (mainMode.value === 'edit' && (!mainSnapshot.value || !equalRow(mainRows.value.find(item => mainKey(item) === mainKey(mainSnapshot.value!)), mainSnapshot.value))) { error.value = '原主檔已變更，請重新選取。'; return }
  const row = { ...mainDraft.value, customerNo: mainDraft.value.customerNo.trim(), cusProductNo: mainDraft.value.cusProductNo.trim(), cusProductVer: mainDraft.value.cusProductVer.trim(), productNo: mainDraft.value.productNo.trim() }
  if (!row.customerNo || !row.cusProductNo || !row.cusProductVer || !row.productNo) { error.value = 'CustomerNo、CusProductNo、CusProductVer、ProductNo 都是必填欄位。'; return }
  const previousKey = mainMode.value === 'edit' && mainSnapshot.value ? mainKey(mainSnapshot.value) : ''
  if (mainMode.value === 'add' && mainRows.value.some(item => mainKey(item) === mainKey(row))) { error.value = '這組 Customer／產品鍵值已存在。'; return }
  if (mainMode.value === 'edit' && mainRows.value.some(item => mainKey(item) === mainKey(row) && mainKey(item) !== previousKey)) { error.value = '修改後的鍵值與另一筆主檔重複。'; return }
  if (mainMode.value === 'add') {
    row.creator = props.currentUserNo; row.createDate = new Date().toLocaleString('sv-SE')
    mainRows.value.unshift(row)
  } else {
    const index = mainRows.value.findIndex(item => mainKey(item) === previousKey)
    if (index >= 0) mainRows.value[index] = row
    if (previousKey !== mainKey(row)) binRows.value = binRows.value.map(bin => mainKey(bin) === previousKey ? { ...bin, customerNo: row.customerNo, cusProductNo: row.cusProductNo, cusProductVer: row.cusProductVer, productNo: row.productNo } : bin)
  }
  selectedMainId.value = visibleMainRows.value.some(item => mainKey(item) === mainKey(row)) ? mainKey(row) : ''
  selectedMainIds.value = selectedMainId.value ? [selectedMainId.value] : []
  selectedBinId.value = ''; selectedBinIds.value = []
  mainMode.value = null; message.value = 'DEV 假資料已儲存客戶 DEVICE 主檔。'
}
function deleteMain(): void {
  if (!enabled.value) return
  const actor = props.currentUserNo
  const keys = [...selectedMainIds.value]
  const snapshot = mainRows.value.filter(row => keys.includes(mainKey(row))).map(row => ({ ...row }))
  const binSnapshotRows = binRows.value.filter(row => keys.includes(mainKey(row))).map(row => ({ ...row }))
  if (!keys.length) { error.value = '請先選取要刪除的主檔。'; return }
  if (snapshot.length !== keys.length) { error.value = '選取主檔已變更。'; return }
  if (!window.confirm(`刪除以下主檔及其 BIN 明細？\n${snapshot.map(row => [row.customerNo, row.cusProductNo, row.cusProductVer, row.productNo].join(' / ')).join('\n')}`)) return
  if (!enabled.value || actor !== props.currentUserNo || !equalRow(keys, selectedMainIds.value) || !equalRow(snapshot, mainRows.value.filter(row => keys.includes(mainKey(row)))) || !equalRow(binSnapshotRows, binRows.value.filter(row => keys.includes(mainKey(row))))) { error.value = '刪除目標已變更，請重新選取。'; return }
  mainRows.value = mainRows.value.filter(row => !keys.includes(mainKey(row)))
  binRows.value = binRows.value.filter(row => !keys.includes(mainKey(row)))
  selectedMainId.value = ''; selectedMainIds.value = []
  selectedBinId.value = ''; selectedBinIds.value = []; error.value = ''; message.value = `已在 DEV 移除 ${keys.length} 筆主檔與相依 BIN 明細。`
}
function openBin(mode: Exclude<BinMode, null>): void {
  if (!enabled.value) return
  error.value = ''; message.value = ''
  if (!activeMain.value) { error.value = '請先選取客戶 DEVICE 主檔。'; return }
  if ((mode === 'edit' || mode === 'copy') && !activeBin.value) { error.value = '請先選取 BIN 明細。'; return }
  parentSnapshot.value = { ...activeMain.value }
  binSnapshot.value = mode === 'add' ? null : { ...activeBin.value! }
  const source = mode === 'add' ? blankBin() : { ...activeBin.value! }
  binDraft.value = { ...source, dataSerial: mode === 'edit' ? source.dataSerial : `DEV-CD-${Date.now()}`, customerNo: activeMain.value.customerNo, cusProductNo: activeMain.value.cusProductNo, cusProductVer: activeMain.value.cusProductVer, productNo: activeMain.value.productNo }
  if (mode !== 'edit') { binDraft.value.creator = props.currentUserNo; binDraft.value.createDate = new Date().toLocaleString('sv-SE') }
  binDraftInitial.value = { ...binDraft.value }
  binMode.value = mode
}
function saveBin(): void {
  if (!enabled.value || !binMode.value) return
  if (!parentSnapshot.value || !equalRow(mainRows.value.find(row => mainKey(row) === mainKey(parentSnapshot.value!)), parentSnapshot.value) || (binSnapshot.value && !equalRow(binRows.value.find(row => row.dataSerial === binSnapshot.value!.dataSerial), binSnapshot.value))) { error.value = '主檔或來源明細已變更，請重新選取。'; return }
  const rawFrameQty = String(binDraft.value.frameQty).trim()
  const row = { ...binDraft.value, binNo: binDraft.value.binNo.trim(), frameQty: Number(rawFrameQty) }
  if (!row.binNo) { error.value = 'Bin_No 為必填欄位。'; return }
  if (!row.lotpackType || !row.frameSize) { error.value = 'Lotpack_Type 與 Frame_Size 為必填欄位。'; return }
  if (!/^[0-9]+$/.test(rawFrameQty) || !Number.isSafeInteger(row.frameQty)) { error.value = 'Frame_Qty 必須是可精確表示的非負整數，且不可空白。'; return }
  if (binMode.value !== 'edit' && binRows.value.some(item => item.dataSerial === row.dataSerial)) { error.value = 'DEV DataSerial 重複，請重新開啟新增表單。'; return }
  if (binMode.value === 'edit') {
    const index = binRows.value.findIndex(item => item.dataSerial === row.dataSerial)
    if (index >= 0) binRows.value[index] = row
  } else binRows.value.unshift(row)
  selectedBinId.value = row.dataSerial; selectedBinIds.value = [row.dataSerial]
  binMode.value = null; message.value = 'DEV 假資料已儲存 BIN 明細。'
}
function deleteBins(): void {
  if (!enabled.value || !activeMain.value) return
  const actor = props.currentUserNo
  const parent = { ...activeMain.value }
  const ids = [...selectedBinIds.value]
  const snapshot = activeBinRows.value.filter(row => ids.includes(row.dataSerial)).map(row => ({ ...row }))
  if (!ids.length) { error.value = '請先選取要刪除的 BIN 明細。'; return }
  if (snapshot.length !== ids.length) { error.value = '選取明細已變更。'; return }
  if (!window.confirm(`刪除以下 BIN 明細？\n${snapshot.map(row => `${row.dataSerial} / ${row.binNo}`).join('\n')}`)) return
  if (!enabled.value || actor !== props.currentUserNo || !equalRow(parent, activeMain.value) || !equalRow(ids, selectedBinIds.value) || !equalRow(snapshot, activeBinRows.value.filter(row => ids.includes(row.dataSerial)))) { error.value = '刪除目標已變更，請重新選取。'; return }
  binRows.value = binRows.value.filter(row => !ids.includes(row.dataSerial))
  selectedBinIds.value = []; selectedBinId.value = ''; message.value = `已在 DEV 移除 ${ids.length} 筆 BIN 明細。`
}
function openPicker(kind: Exclude<LookupMode, null>): void {
  if (!enabled.value) return
  if (kind === 'material' && !mainDraft.value.customerNo) { error.value = '先選 CustomerNo，再查詢客戶料號。'; return }
  pickerQuery.value = ''; pickerMode.value = kind
}
function chooseLookup(row: LookupRow): void {
  if (!enabled.value || !pickerMode.value) return
  if (pickerMode.value === 'customer' && row.raw) {
    mainDraft.value.customerNo = row.raw.customerNo
    mainDraft.value.cusProductNo = ''; mainDraft.value.cusProductVer = ''; mainDraft.value.productNo = ''
    mainDraft.value.groupDevice = ''; mainDraft.value.fgCode = ''; mainDraft.value.device = ''; mainDraft.value.cusDeviceProcess = ''; mainDraft.value.cuDeviceWipPnCode = ''
  }
  if (pickerMode.value === 'material' && row.raw) {
    mainDraft.value.cusProductNo = row.raw.cusProductNo; mainDraft.value.cusProductVer = row.raw.cusProductVer; mainDraft.value.productNo = row.raw.productNo
    mainDraft.value.groupDevice = row.raw.groupDevice; mainDraft.value.fgCode = row.raw.fgCode; mainDraft.value.device = row.raw.device
    mainDraft.value.cusDeviceProcess = row.raw.process; mainDraft.value.cuDeviceWipPnCode = row.raw.wipPnCode
  }
  if (pickerMode.value === 'bin') binDraft.value.binNo = row.label
  if (pickerMode.value === 'th-product') message.value = `已依 GroupDevice=${activeMain.value?.groupDevice || '(空白)'} 查詢 DEV Material 清單。`
  pickerMode.value = null
}
function closeMain(): void {
  if (!enabled.value || !mainMode.value) return
  const epoch = contextEpoch, snapshot = { ...mainDraft.value }
  if (!equalRow(snapshot, mainDraftInitial.value) && !window.confirm('放棄未儲存的主檔草稿？')) return
  if (!enabled.value || epoch !== contextEpoch || !equalRow(snapshot, mainDraft.value)) return
  mainMode.value = null; mainSnapshot.value = null; mainDraftInitial.value = null; error.value = ''
}
function closeBin(): void {
  if (!enabled.value || !binMode.value) return
  const epoch = contextEpoch, snapshot = { ...binDraft.value }
  if (!equalRow(snapshot, binDraftInitial.value) && !window.confirm('放棄未儲存的 BIN 草稿？')) return
  if (!enabled.value || epoch !== contextEpoch || !equalRow(snapshot, binDraft.value)) return
  binMode.value = null; parentSnapshot.value = null; binSnapshot.value = null; binDraftInitial.value = null; error.value = ''
}
</script>

<template>
  <main class="customer-device-page">
    <div :inert="!!(mainMode || binMode || pickerMode)">
    <header class="page-heading">
      <div><div class="eyebrow">PRD · DEVELOPMENT PREVIEW</div><h1>客戶 DEVICE 維護</h1><p>依客戶產品維護 DEVICE 主檔與 BIN 包裝明細。所有資料均為本機 DEV 假資料。</p></div>
      <button class="quiet-button" type="button" @click="emit('close')">關閉</button>
    </header>

    <section v-if="!enabled" class="notice">此功能目前只有 Vue DEV 假資料預覽。</section>
    <template v-else>
      <section class="panel master-panel">
        <div class="panel-heading"><div><h2>Customer Device Master</h2><span>{{ visibleMainRows.length }} 筆 / {{ mainRows.length }} 筆</span></div><div class="toolbar"><button type="button" @click="openMain('add')">新增</button><button type="button" :disabled="!activeMain" @click="openMain('edit')">修改</button><button type="button" class="danger" :disabled="!selectedMainIds.length" @click="deleteMain">刪除</button><button type="button" :disabled="!activeMain" @click="openPicker('th-product')">查詢 TH Product</button></div></div>
        <div class="filter-row"><label>快速查詢<input v-model="query" type="search" placeholder="Customer / 客戶料號 / DEVICE / GroupDevice"></label><span class="hint">點選一列載入下方 BIN 明細；Ctrl／⌘ 可多選刪除。</span></div>
        <div class="grid-wrap"><table><thead><tr><th class="check-col"><input type="checkbox" aria-label="選取目前畫面主檔" :checked="visibleMainRows.length > 0 && visibleMainRows.every(row => selectedMainIds.includes(mainKey(row)))" @change="toggleAllMain(($event.target as HTMLInputElement).checked)"></th><th>CustomerNo</th><th>CusProductNo</th><th>Ver</th><th>ProductNo</th><th>描述</th><th>GroupDevice</th><th>Device</th><th>Process</th><th>狀態</th><th>Country</th><th>Creator / CreateDate</th></tr></thead><tbody>
          <tr v-for="row in visibleMainRows" :key="mainKey(row)" :class="{ active: selectedMainId === mainKey(row) }" @click="selectMain(row, $event)"><td class="check-col" @click.stop><input type="checkbox" :checked="selectedMainIds.includes(mainKey(row))" :aria-label="`選取 ${row.cusProductNo}`" @change="toggleMain(row, ($event.target as HTMLInputElement).checked)"></td><td>{{ row.customerNo }}</td><td>{{ row.cusProductNo }}</td><td>{{ row.cusProductVer }}</td><td>{{ row.productNo }}</td><td>{{ row.cusDeviceDesc }}</td><td>{{ row.groupDevice }}</td><td>{{ row.device }}</td><td>{{ row.cusDeviceProcess }}</td><td><span class="status" :class="row.status === 1 ? 'enabled' : 'disabled'">{{ row.status === 1 ? '啟用' : '不啟用' }}</span></td><td>{{ row.country }}</td><td>{{ row.creator }}<small>{{ row.createDate }}</small></td></tr>
          <tr v-if="!visibleMainRows.length"><td colspan="12" class="empty">沒有符合條件的 DEV 主檔。</td></tr>
        </tbody></table></div>
      </section>

      <section class="panel detail-panel">
        <div class="panel-heading"><div><h2>Customer Device BIN</h2><span v-if="activeMain">{{ activeMain.customerNo }} / {{ activeMain.cusProductNo }} / {{ activeMain.cusProductVer }} / {{ activeMain.productNo }} · {{ activeBinRows.length }} 筆</span><span v-else>請先選取主檔</span></div><div class="toolbar"><button type="button" :disabled="!activeMain" @click="openBin('add')">新增明細</button><button type="button" :disabled="!activeBin" @click="openBin('edit')">修改</button><button type="button" :disabled="!activeBin" @click="openBin('copy')">複製</button><button type="button" class="danger" :disabled="!selectedBinIds.length" @click="deleteBins">刪除</button></div></div>
        <div class="grid-wrap"><table><thead><tr><th class="check-col"></th><th>DataSerial</th><th>Bin_No</th><th>Bin_Type</th><th>Lotpack_Type</th><th>Cassette_Color</th><th>Pkg_Kind</th><th>Frame_Qty</th><th>Frame_Size</th><th>Label_Remark</th><th>Special_Label</th><th>TargetDevice</th></tr></thead><tbody>
          <tr v-for="row in activeBinRows" :key="row.dataSerial" :class="{ active: selectedBinId === row.dataSerial }" @click="selectBin(row, $event)"><td class="check-col" @click.stop><input type="checkbox" :checked="selectedBinIds.includes(row.dataSerial)" :aria-label="`選取 ${row.binNo}`" @change="toggleBin(row, ($event.target as HTMLInputElement).checked)"></td><td>{{ row.dataSerial }}</td><td>{{ row.binNo }}</td><td>{{ row.binType }}</td><td>{{ row.lotpackType }}</td><td>{{ row.cassetteColor || '—' }}</td><td>{{ row.pkgKind || '—' }}</td><td>{{ row.frameQty }}</td><td>{{ row.frameSize }}</td><td>{{ row.labelRemark || '—' }}</td><td>{{ row.specialLabel || '—' }}</td><td>{{ row.targetDevice || '—' }}</td></tr>
          <tr v-if="!activeBinRows.length"><td colspan="12" class="empty">{{ activeMain ? '此主檔尚無 BIN 明細。' : '選取主檔後載入 BIN 明細。' }}</td></tr>
        </tbody></table></div>
      </section>
      <p v-if="error" class="feedback error" role="alert">{{ error }}</p><p v-else-if="message" class="feedback success" role="status">{{ message }}</p>
      <p class="source-note">DEV 模擬不呼叫 API。正式資料來源與交易需求請參閱 PDCUSTOMERDEVICE 模組規格。</p>
    </template>
    </div>

    <div v-if="mainMode" class="dialog-backdrop" @click.self="closeMain"><form class="dialog" :inert="!!pickerMode" @submit.prevent="saveMain"><header><div><span class="eyebrow">{{ mainMode === 'add' ? 'ADD' : 'EDIT' }}</span><h2>{{ mainMode === 'add' ? '新增 Customer Device' : '修改 Customer Device' }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeMain">×</button></header>
      <div class="form-grid"><label>CustomerNo <span class="required">*</span><div class="picker-field"><input v-model="mainDraft.customerNo" :readonly="mainMode === 'edit'" required><button type="button" :disabled="mainMode === 'edit'" @click="openPicker('customer')">選取</button></div></label><label>CusProductNo <span class="required">*</span><div class="picker-field"><input v-model="mainDraft.cusProductNo" :readonly="mainMode === 'edit'" required><button type="button" :disabled="mainMode === 'edit' || !mainDraft.customerNo" @click="openPicker('material')">客戶料號</button></div></label><label>CusProductVer <span class="required">*</span><input v-model="mainDraft.cusProductVer" :readonly="mainMode === 'edit'" required></label><label>ProductNo <span class="required">*</span><input v-model="mainDraft.productNo" :readonly="mainMode === 'edit'" required></label><label>DEVICE 描述<input v-model="mainDraft.cusDeviceDesc"></label><label>DEVICE 規格<input v-model="mainDraft.cusDeviceSpec"></label><label>Country<input v-model="mainDraft.country"></label><label>Source_Device<input v-model="mainDraft.sourceDevice"></label><label>GroupDevice<input v-model="mainDraft.groupDevice"></label><label>FGCode<input v-model="mainDraft.fgCode"></label><label>CPCode<input v-model="mainDraft.cpCode"></label><label>Device<input v-model="mainDraft.device"></label><label>客戶製程<input v-model="mainDraft.cusDeviceProcess"></label><label>CU_Device_WIPPNCode<input v-model="mainDraft.cuDeviceWipPnCode"></label><label>狀態<select v-model.number="mainDraft.status"><option :value="1">啟用</option><option :value="0">不啟用</option></select></label><label>Creator<input :value="mainMode === 'edit' ? mainDraft.creator : props.currentUserNo" disabled></label></div>
      <p v-if="error" class="feedback error" role="alert">{{ error }}</p><footer><button type="button" class="quiet-button" @click="closeMain">取消</button><button type="submit">套用</button></footer></form></div>

    <div v-if="binMode" class="dialog-backdrop" @click.self="closeBin"><form class="dialog" :inert="!!pickerMode" @submit.prevent="saveBin"><header><div><span class="eyebrow">{{ binMode.toUpperCase() }}</span><h2>{{ binMode === 'edit' ? '修改 BIN 明細' : binMode === 'copy' ? '複製 BIN 明細' : '新增 BIN 明細' }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeBin">×</button></header>
      <div class="key-strip">{{ binDraft.customerNo }} / {{ binDraft.cusProductNo }} / {{ binDraft.cusProductVer }} / {{ binDraft.productNo }}</div><div class="form-grid"><label>Bin_No<div class="picker-field"><input v-model="binDraft.binNo" :readonly="binMode === 'edit'"><button type="button" :disabled="binMode === 'edit'" @click="openPicker('bin')">查詢</button></div></label><label>Bin_Type <span class="required">*</span><select v-model="binDraft.binType"><option>良品</option><option>不良品</option></select></label><label>Lotpack_Type <span class="required">*</span><select v-model="binDraft.lotpackType"><option value="">請選擇</option><option>好壞品分開整</option><option>好壞品一起整</option><option>不受限制</option></select></label><label>Cassette_Color<select v-model="binDraft.cassetteColor"><option value="">未指定</option><option>黑色</option><option>白色</option></select></label><label>Pkg_Kind<select v-model="binDraft.pkgKind"><option value="">未指定</option><option>CASSETTE</option><option>SINGLE BOX</option><option>OTHER</option><option>SPECIAL DEFINE</option><option>TRAY</option></select></label><label>Frame_Qty <span class="required">*</span><input v-model="binDraft.frameQty" type="text" inputmode="numeric"></label><label>Frame_Size <span class="required">*</span><select v-model="binDraft.frameSize"><option value="">請選擇</option><option>0</option><option>6</option><option>8</option><option>12</option></select></label><label>TargetDevice<input v-model="binDraft.targetDevice"></label><label>Label_Remark<input v-model="binDraft.labelRemark"></label><label>Special_Label<input v-model="binDraft.specialLabel"></label><label>Creator<input :value="binDraft.creator" disabled></label><label>CreateDate<input :value="binDraft.createDate" disabled></label></div>
      <p v-if="error" class="feedback error" role="alert">{{ error }}</p><footer><button type="button" class="quiet-button" @click="closeBin">取消</button><button type="submit">套用</button></footer></form></div>

    <div v-if="pickerMode" class="dialog-backdrop" @click.self="pickerMode = null"><section class="dialog lookup-dialog"><header><div><span class="eyebrow">DEV LOOKUP</span><h2>{{ pickerMode === 'customer' ? 'CustomerNo' : pickerMode === 'material' ? 'Customer Material' : pickerMode === 'bin' ? 'BINNUM' : 'TH Product' }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="pickerMode = null">×</button></header><p v-if="pickerMode === 'th-product'" class="hint">依選取主檔 GroupDevice 查詢 MaterialNo、MaterialType、MaterialName、MaterialSpec、Description。</p><input v-model="pickerQuery" class="lookup-search" type="search" placeholder="搜尋 DEV 假資料"><div class="lookup-list"><button v-for="row in lookupRows" :key="row.label" type="button" @click="chooseLookup(row)"><strong>{{ row.label }}</strong><span>{{ row.detail }}</span></button><p v-if="!lookupRows.length" class="empty">沒有符合的 DEV 假資料。</p></div><footer><button type="button" class="quiet-button" @click="pickerMode = null">關閉</button></footer></section></div>
  </main>
</template>

<style scoped>
.customer-device-page{height:100%;min-height:0;display:flex;flex-direction:column;gap:14px;padding:20px 24px 24px;overflow:auto;color:var(--text-primary,#202a37);background:var(--surface-page,#f4f6f9);font:14px/1.45 "Segoe UI",sans-serif}.page-heading,.panel-heading{display:flex;align-items:center;justify-content:space-between;gap:16px}.page-heading h1{margin:3px 0;font-size:24px}.page-heading p{margin:0;color:var(--text-secondary,#667085)}.eyebrow{font-size:10px;letter-spacing:.12em;font-weight:700;color:#5672a7}.quiet-button,.toolbar button,.dialog button,.dialog select{border:1px solid #d4dae4;border-radius:6px;background:#fff;padding:7px 11px;color:#27364a;font:inherit}.toolbar{display:flex;gap:7px;flex-wrap:wrap}.toolbar button:not(:disabled):hover,.dialog button:not(:disabled):hover{background:#edf3fb}.toolbar button:disabled{opacity:.45}.toolbar .danger{color:#a52e3b}.panel{border:1px solid #dce2ea;border-radius:9px;background:#fff;box-shadow:0 2px 7px #23334b0a}.panel-heading{padding:14px 16px 12px}.panel-heading h2{margin:0 0 2px;font-size:16px}.panel-heading span,.hint,.source-note{color:#687487;font-size:12px}.filter-row{display:flex;align-items:end;gap:14px;padding:0 16px 12px}.filter-row label{display:flex;align-items:center;gap:10px;color:#4f5e72}.filter-row input,.dialog input,.dialog select,.lookup-search{border:1px solid #cdd5e0;border-radius:5px;padding:8px 10px;font:inherit;background:white;color:#243247}.filter-row input{width:min(440px,48vw)}.hint{margin:0}.grid-wrap{overflow:auto;border-top:1px solid #e3e7ee}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{padding:9px 10px;border-bottom:1px solid #edf0f4;text-align:left}th{position:sticky;top:0;background:#f6f8fb;color:#566276;font-weight:650;z-index:1}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.active{background:#e9f2ff}.check-col{width:32px;text-align:center}input[type=checkbox]{accent-color:#3f6eb7}.status{display:inline-block;padding:2px 7px;border-radius:10px;font-size:11px}.enabled{background:#e6f5ed;color:#20744b}.disabled{background:#f1f2f4;color:#666}.empty{text-align:center;color:#7a8492;padding:22px}.empty small,td small{display:block;color:#798395;font-size:10px}.feedback{margin:0;padding:9px 12px;border-radius:6px}.feedback.error{background:#fff0f0;color:#a52836}.feedback.success{background:#eef8f1;color:#24774d}.source-note{margin:0}.notice{padding:18px;border:1px solid #e6d8a7;border-radius:7px;background:#fff9e7;color:#6e5b1f}.dialog-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:24px;background:#16223880}.dialog{width:min(860px,96vw);max-height:92vh;overflow:auto;padding:20px;border-radius:10px;background:#fff;box-shadow:0 20px 60px #14213a40}.dialog header{display:flex;justify-content:space-between;align-items:center;margin-bottom:16px}.dialog header h2{margin:2px 0 0;font-size:19px}.dialog .icon-button{border:0;font-size:24px;line-height:1;padding:2px 8px}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px 16px}.form-grid label{display:flex;flex-direction:column;gap:5px;color:#516075;font-size:12px}.form-grid input,.form-grid select{width:100%;min-width:0;box-sizing:border-box}.form-grid input:disabled{background:#f3f5f8;color:#747e8e}.picker-field{display:flex;gap:6px}.picker-field input{flex:1}.picker-field button{white-space:nowrap}.required{color:#b42331}.dialog footer{display:flex;justify-content:flex-end;gap:8px;margin-top:18px}.dialog footer button[type=submit]{background:#285f9c;border-color:#285f9c;color:white}.key-strip{margin:-4px 0 14px;padding:8px 10px;border-radius:5px;background:#f3f6fa;color:#5c6b80;font-size:12px}.lookup-dialog{width:min(640px,95vw)}.lookup-search{width:100%;box-sizing:border-box;margin:0 0 10px}.lookup-list{max-height:48vh;overflow:auto;border:1px solid #e5e9ef;border-radius:6px}.lookup-list button{display:flex;width:100%;justify-content:space-between;text-align:left;border:0;border-bottom:1px solid #edf0f4;border-radius:0;padding:11px 12px}.lookup-list button span{color:#687487}.lookup-list button:hover{background:#f4f8fd}.lookup-list .empty{margin:0}@media(max-width:820px){.customer-device-page{padding:14px}.page-heading,.panel-heading{align-items:flex-start;flex-direction:column}.filter-row{align-items:flex-start;flex-direction:column}.filter-row input{width:calc(100vw - 70px)}.form-grid{grid-template-columns:1fr}.toolbar{width:100%}}
</style>
