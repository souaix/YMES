<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

interface WaferExportBasis {
  customerLotNo: string
  productNo: string
  functionFlag: number
  targetFolder: string
  backupFolder: string
  filePatten: string
  compressAllFile: boolean
  ftpFlag: boolean
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
}

interface WaferExportHeader {
  headerItemNo: number
  headerName: string
  headerType: string
  headerValue: string
  headerWidth: number
  headerAlligent: string
  headerKind: string
  headerKindField: string
}

interface WaferExportBinMapping {
  binNo: number
  mapSymbolText: string
  mapSymbolAscii: number
}

interface WaferExportDetail {
  basisKey: string
  itemNo: number
  exportFormat: string
  targetFolder: string
  backupFolder: string
  filePatten: string
  mapOutputFlat: string
  symbolChar: string
  categoryName: string
  showFailBin: string
  binSymbolType: number
  binbolCopyUp: number
  headers: WaferExportHeader[]
  binMappings: WaferExportBinMapping[]
}

type BasisMode = 'add' | 'edit' | 'copy'
type DetailMode = 'add' | 'edit' | 'copy'

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), {
  developmentPreview: false,
  currentUserNo: '',
})
const emit = defineEmits<{ close: [] }>()
const isDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUserNo = computed(() => props.currentUserNo.trim() || 'DEV01')
const fixtureDate = '2026-12-02'
const basisKey = (basis: Pick<WaferExportBasis, 'customerLotNo' | 'productNo' | 'functionFlag'>) =>
  `${basis.customerLotNo}\u0000${basis.productNo}\u0000${basis.functionFlag}`

const basisRows = ref<WaferExportBasis[]>([
  { customerLotNo: '*', productNo: 'PROBE-12', functionFlag: 1, targetFolder: '\\\\MES-FS\\Probe\\out', backupFolder: '\\\\MES-FS\\Probe\\backup', filePatten: 'CP_{LotNo}_{WaferId}_{Date}', compressAllFile: true, ftpFlag: false, creator: 'DEV02', createDate: `${fixtureDate} 08:10:00`, reviser: 'DEV04', reviseDate: `${fixtureDate} 09:15:00`, dataStamp: 2 },
  { customerLotNo: 'CUST-A100', productNo: 'P-CP-7310', functionFlag: 1, targetFolder: 'ftp://probe.example.invalid/incoming/', backupFolder: '\\\\MES-FS\\Probe\\archive', filePatten: 'A100_{LotNo}_{WaferId}', compressAllFile: false, ftpFlag: true, creator: 'DEV01', createDate: `${fixtureDate} 08:35:00`, reviser: '', reviseDate: '', dataStamp: 0 },
  { customerLotNo: 'CUST-B220', productNo: '*', functionFlag: 1, targetFolder: '\\\\MES-FS\\Probe\\common', backupFolder: '', filePatten: 'B220_{LotNo}_{Date}', compressAllFile: true, ftpFlag: false, creator: 'DEV03', createDate: `${fixtureDate} 09:05:00`, reviser: '', reviseDate: '', dataStamp: 0 },
])

const detailRows = ref<WaferExportDetail[]>([
  { basisKey: basisKey(basisRows.value[0]!), itemNo: 1, exportFormat: 'CP_MAP_TEXT', targetFolder: '\\\\MES-FS\\Probe\\out', backupFolder: '\\\\MES-FS\\Probe\\backup', filePatten: 'CP_{LotNo}_{WaferId}_{Date}', mapOutputFlat: '0°', symbolChar: '0', categoryName: 'BIN', showFailBin: '1,2,3', binSymbolType: 0, binbolCopyUp: 0, headers: [
    { headerItemNo: 1, headerName: 'LOT_ID', headerType: 'Name_Symbol_Data', headerValue: 'LotNo', headerWidth: 32, headerAlligent: 'Left', headerKind: '', headerKindField: '' },
    { headerItemNo: 2, headerName: 'WAFER_ID', headerType: 'Name_Symbol_Data', headerValue: 'WaferId', headerWidth: 24, headerAlligent: 'Left', headerKind: '', headerKindField: '' },
    { headerItemNo: 3, headerName: 'TEST_DATE', headerType: 'DataOnly', headerValue: 'StartTestTime', headerWidth: 20, headerAlligent: 'Center', headerKind: '', headerKindField: '' },
  ], binMappings: [] },
  { basisKey: basisKey(basisRows.value[0]!), itemNo: 2, exportFormat: 'CP_XLSX_SUMMARY', targetFolder: '\\\\MES-FS\\Probe\\out', backupFolder: '', filePatten: 'SUMMARY_{LotNo}_{Date}', mapOutputFlat: '90°', symbolChar: '0', categoryName: 'BIN', showFailBin: '', binSymbolType: 9, binbolCopyUp: 0, headers: [
    { headerItemNo: 1, headerName: 'PASS_QTY', headerType: 'Name_Symbol_Data', headerValue: 'PassQty', headerWidth: 12, headerAlligent: 'Right', headerKind: 'MO Property', headerKindField: 'PASS_QTY' },
  ], binMappings: [
    { binNo: 1, mapSymbolText: 'P', mapSymbolAscii: 80 },
    { binNo: 2, mapSymbolText: 'F', mapSymbolAscii: 70 },
    { binNo: 3, mapSymbolText: 'R', mapSymbolAscii: 82 },
  ] },
  { basisKey: basisKey(basisRows.value[1]!), itemNo: 1, exportFormat: 'CUSTOMER_A100_MAP', targetFolder: 'ftp://probe.example.invalid/incoming/', backupFolder: '\\\\MES-FS\\Probe\\archive', filePatten: 'A100_{LotNo}_{WaferId}', mapOutputFlat: '0°', symbolChar: '.', categoryName: 'BIN', showFailBin: '', binSymbolType: 1, binbolCopyUp: 0, headers: [], binMappings: [] },
])
function cloneDetail(row: WaferExportDetail): WaferExportDetail {
  return { ...row, headers: row.headers.map((item) => ({ ...item })), binMappings: row.binMappings.map((item) => ({ ...item })) }
}
const initialBasis = basisRows.value.map((row) => ({ ...row }))
const initialDetails = detailRows.value.map(cloneDetail)

const queryDraft = reactive({ customerLotNo: '', productNo: '' })
const query = reactive({ customerLotNo: '', productNo: '' })
const selectedBasisKey = ref(basisKey(basisRows.value[0]!))
const selectedDetailItemNo = ref<number | null>(1)
const visibleBasisRows = computed(() => basisRows.value
  .filter((row) => row.functionFlag === 1)
  .filter((row) => !query.customerLotNo || row.customerLotNo.toUpperCase().includes(query.customerLotNo.toUpperCase()))
  .filter((row) => !query.productNo || row.productNo.toUpperCase().includes(query.productNo.toUpperCase()))
  .sort((a, b) => a.customerLotNo.localeCompare(b.customerLotNo) || a.productNo.localeCompare(b.productNo)))
const activeBasis = computed(() => visibleBasisRows.value.find((row) => basisKey(row) === selectedBasisKey.value) ?? null)
const visibleDetails = computed(() => detailRows.value.filter((row) => row.basisKey === selectedBasisKey.value).sort((a, b) => a.itemNo - b.itemNo))
const activeDetail = computed(() => visibleDetails.value.find((row) => row.itemNo === selectedDetailItemNo.value) ?? null)
const isBasisEditorOpen = ref(false)
const isDetailEditorOpen = ref(false)
const isDeleteDialogOpen = ref(false)
const deleteTarget = ref<'basis' | 'detail'>('basis')
const basisMode = ref<BasisMode>('add')
const detailMode = ref<DetailMode>('add')
const basisSnapshot = ref<WaferExportBasis | null>(null)
const detailSnapshot = ref<WaferExportDetail | null>(null)
const basisContext = ref('')
const detailContext = ref('')
const detailBasisKey = ref('')
type DeleteSnapshot = { kind: 'basis' | 'detail'; key: string; itemNo: number | null; fingerprint: string; label: string }
const deleteSnapshot = ref<DeleteSnapshot | null>(null)
const formError = ref('')
const notice = ref('DEV 合成資料；操作僅改本頁記憶體，不呼叫 MES Service 或資料庫。')
const audit = ref<string[]>(['載入 3 筆自動匯出設定與 3 筆格式明細。'])

const basisForm = reactive({ customerLotNo: '', productNo: '', targetFolder: '', backupFolder: '', filePatten: '', compressAllFile: true, ftpFlag: false })
const detailForm = reactive({ itemNo: 1, exportFormat: '', targetFolder: '', backupFolder: '', filePatten: '', mapOutputFlat: '0°', symbolChar: '0', categoryName: 'BIN', showFailBin: '', binSymbolType: 0, binbolCopyUp: 0, headers: [] as WaferExportHeader[], binMappings: [] as WaferExportBinMapping[] })
const headerDraft = reactive({ headerName: '', headerType: 'Name_Symbol_Data', headerValue: '', headerWidth: 24, headerAlligent: 'Left', headerKind: '', headerKindField: '' })

function fingerprint(key: string): string {
  return JSON.stringify([basisRows.value.find((row) => basisKey(row) === key) ?? null, detailRows.value.filter((row) => row.basisKey === key).map(cloneDetail)])
}
function resetPreview(): void {
  basisRows.value = initialBasis.map((row) => ({ ...row })); detailRows.value = initialDetails.map(cloneDetail)
  Object.assign(queryDraft, { customerLotNo: '', productNo: '' }); Object.assign(query, { customerLotNo: '', productNo: '' })
  selectedBasisKey.value = basisKey(basisRows.value[0]!); selectedDetailItemNo.value = 1
  isBasisEditorOpen.value = false; isDetailEditorOpen.value = false; isDeleteDialogOpen.value = false
  basisMode.value = 'add'; detailMode.value = 'add'; basisSnapshot.value = null; detailSnapshot.value = null
  basisContext.value = ''; detailContext.value = ''; detailBasisKey.value = ''; deleteSnapshot.value = null; deleteTarget.value = 'basis'
  Object.assign(basisForm, { customerLotNo: '', productNo: '', targetFolder: '', backupFolder: '', filePatten: '', compressAllFile: true, ftpFlag: false })
  Object.assign(detailForm, { itemNo: 1, exportFormat: '', targetFolder: '', backupFolder: '', filePatten: '', mapOutputFlat: '0°', symbolChar: '0', categoryName: 'BIN', showFailBin: '', binSymbolType: 0, binbolCopyUp: 0, headers: [], binMappings: [] })
  Object.assign(headerDraft, { headerName: '', headerType: 'Name_Symbol_Data', headerValue: '', headerWidth: 24, headerAlligent: 'Left', headerKind: '', headerKindField: '' })
  formError.value = ''; notice.value = 'DEV 合成資料；操作僅改本頁記憶體，不呼叫 MES Service 或資料庫。'
  audit.value = ['載入 3 筆自動匯出設定與 3 筆格式明細。']
}
watch([isDevelopmentPreview, () => props.currentUserNo], resetPreview, { flush: 'sync' })

const basisEditorTitle = computed(() => ({ add: '新增匯出設定', edit: '編輯匯出設定', copy: '複製匯出設定' })[basisMode.value])
const detailEditorTitle = computed(() => ({ add: '新增格式明細', edit: '編輯格式明細', copy: '複製格式明細' })[detailMode.value])
const canMutate = computed(() => isDevelopmentPreview.value && !isBasisEditorOpen.value && !isDetailEditorOpen.value && !isDeleteDialogOpen.value)

function runQuery(): void {
  if (!canMutate.value) return
  query.customerLotNo = queryDraft.customerLotNo.trim()
  query.productNo = queryDraft.productNo.trim()
  const found = visibleBasisRows.value.some((row) => basisKey(row) === selectedBasisKey.value)
  if (!found) {
    selectedBasisKey.value = visibleBasisRows.value.length ? basisKey(visibleBasisRows.value[0]!) : ''
    selectedDetailItemNo.value = null
  }
  notice.value = `DEV 查詢 FunctionFlag=1，共 ${visibleBasisRows.value.length} 筆符合設定。`
  audit.value.unshift(`查詢自動設定：CustomerLotNo=${query.customerLotNo || '全部'}、ProductNo=${query.productNo || '全部'}。`)
}

function resetQuery(): void {
  if (!canMutate.value) return
  queryDraft.customerLotNo = ''
  queryDraft.productNo = ''
  runQuery()
}

function selectBasis(row: WaferExportBasis): void {
  if (!canMutate.value || !visibleBasisRows.value.some((item) => basisKey(item) === basisKey(row))) return
  selectedBasisKey.value = basisKey(row)
  selectedDetailItemNo.value = detailRows.value.find((item) => item.basisKey === selectedBasisKey.value)?.itemNo ?? null
  notice.value = `${row.customerLotNo} / ${row.productNo}：載入格式明細與 Header。`
}

function selectDetail(row: WaferExportDetail): void {
  if (!canMutate.value || !visibleDetails.value.some((item) => item.itemNo === row.itemNo)) return
  selectedDetailItemNo.value = row.itemNo
}

function openBasisEditor(mode: BasisMode, source: WaferExportBasis | null = null): void {
  if (!canMutate.value || ((mode === 'edit' || mode === 'copy') && (!source || basisKey(source) !== selectedBasisKey.value || !activeBasis.value))) return
  basisMode.value = mode
  basisSnapshot.value = (mode === 'edit' || mode === 'copy') && source ? { ...source } : null
  basisContext.value = source ? fingerprint(basisKey(source)) : ''
  basisForm.customerLotNo = source?.customerLotNo ?? ''
  basisForm.productNo = source?.productNo ?? ''
  basisForm.targetFolder = source?.targetFolder ?? ''
  basisForm.backupFolder = source?.backupFolder ?? ''
  basisForm.filePatten = source?.filePatten ?? ''
  basisForm.compressAllFile = source?.compressAllFile ?? true
  basisForm.ftpFlag = source?.ftpFlag ?? false
  formError.value = ''
  isBasisEditorOpen.value = true
}

function normalizeFolder(value: string): string {
  const folder = value.trim()
  if (!folder) return ''
  if (folder.includes('ftp://')) return folder.endsWith('/') ? folder : `${folder}/`
  return folder.endsWith('\\') || folder.endsWith('/') ? folder : `${folder}\\`
}

function saveBasis(closeAfterSave: boolean): void {
  if (!isDevelopmentPreview.value || !isBasisEditorOpen.value) return
  const customerLotNo = basisForm.customerLotNo.trim().toUpperCase()
  const productNo = basisForm.productNo.trim().toUpperCase()
  const targetFolder = normalizeFolder(basisForm.targetFolder)
  const backupFolder = basisForm.backupFolder.trim() ? normalizeFolder(basisForm.backupFolder) : ''
  const filePatten = basisForm.filePatten.trim()
  if (!customerLotNo || !productNo || !targetFolder || !filePatten) {
    formError.value = 'CustomerLotNo、ProductNo、TargetFolder、FilePatten 為必填。'
    return
  }
  if ((customerLotNo.includes('*') && customerLotNo !== '*') || (productNo.includes('*') && productNo !== '*')) {
    formError.value = '萬用字元只允許欄位值整體為 *。'
    return
  }
  const existing = basisRows.value.find((row) => row.customerLotNo === customerLotNo && row.productNo === productNo && row.functionFlag === 1)
  if (basisMode.value !== 'edit' && existing) {
    formError.value = 'DEV 中已有相同 CustomerLotNo／ProductNo 的自動設定。'
    return
  }
  const now = new Date().toLocaleString('sv-SE', { hour12: false }).replace('T', ' ')
  if (basisMode.value !== 'add' && (!basisSnapshot.value || selectedBasisKey.value !== basisKey(basisSnapshot.value) ||
      fingerprint(basisKey(basisSnapshot.value)) !== basisContext.value)) {
    formError.value = '來源設定已變更，請重新開啟。'; return
  }
  if (basisMode.value === 'edit') {
    if (customerLotNo !== basisSnapshot.value?.customerLotNo || productNo !== basisSnapshot.value?.productNo) {
      formError.value = '編輯時不可變更主檔識別。'; return
    }
    const old = basisSnapshot.value && basisRows.value.find((row) => basisKey(row) === basisKey(basisSnapshot.value!))
    if (!basisSnapshot.value || !old || old.dataStamp !== basisSnapshot.value.dataStamp) {
      formError.value = '設定已變更或不存在，請關閉視窗後重新載入。'
      return
    }
    old.targetFolder = targetFolder
    old.backupFolder = backupFolder
    old.filePatten = filePatten
    old.compressAllFile = basisForm.compressAllFile
    old.ftpFlag = basisForm.ftpFlag
    old.reviser = currentUserNo.value
    old.reviseDate = now
    old.dataStamp += 1
    basisSnapshot.value = { ...old }
    basisContext.value = fingerprint(basisKey(old))
    audit.value.unshift(`編輯 ${old.customerLotNo} / ${old.productNo}；DataStamp=${old.dataStamp}。`)
    selectedBasisKey.value = basisKey(old)
  } else {
    const created: WaferExportBasis = { customerLotNo, productNo, functionFlag: 1, targetFolder, backupFolder, filePatten, compressAllFile: basisForm.compressAllFile, ftpFlag: basisForm.ftpFlag, creator: currentUserNo.value, createDate: now, reviser: '', reviseDate: '', dataStamp: 0 }
    const copyDetails = basisMode.value === 'copy' && basisSnapshot.value
      ? detailRows.value.filter((item) => item.basisKey === basisKey(basisSnapshot.value!)).map((item) => ({ ...cloneDetail(item), basisKey: basisKey(created) })) : []
    basisRows.value.push(created)
    selectedBasisKey.value = basisKey(created)
    if (basisMode.value === 'copy' && basisSnapshot.value) {
      detailRows.value.push(...copyDetails)
      audit.value.unshift(`複製 ${basisSnapshot.value.customerLotNo} / ${basisSnapshot.value.productNo} 到 ${customerLotNo} / ${productNo}，含 Detail、Header 和 Bin 對應。`)
    } else {
      audit.value.unshift(`新增自動匯出設定 ${customerLotNo} / ${productNo}。`)
    }
    if (!closeAfterSave) {
      basisMode.value = 'edit'
      basisSnapshot.value = { ...created }
      basisContext.value = fingerprint(basisKey(created))
    }
    selectedDetailItemNo.value = detailRows.value.find((item) => item.basisKey === selectedBasisKey.value)?.itemNo ?? null
  }
  queryDraft.customerLotNo = ''
  queryDraft.productNo = ''
  query.customerLotNo = ''
  query.productNo = ''
  notice.value = 'DEV 已儲存；設定為 FunctionFlag=1。資料只存在本頁記憶體。'
  formError.value = ''
  if (closeAfterSave) isBasisEditorOpen.value = false
}

function closeBasisEditor(): void {
  isBasisEditorOpen.value = false
  basisSnapshot.value = null
  basisContext.value = ''
  formError.value = ''
}

function openDetailEditor(mode: DetailMode, source: WaferExportDetail | null = null): void {
  if (!canMutate.value || !activeBasis.value || ((mode === 'edit' || mode === 'copy') && (!source || source.itemNo !== selectedDetailItemNo.value || source.basisKey !== selectedBasisKey.value))) return
  detailMode.value = mode
  detailBasisKey.value = selectedBasisKey.value
  detailContext.value = fingerprint(detailBasisKey.value)
  detailSnapshot.value = mode === 'edit' && source ? cloneDetail(source) : null
  detailForm.itemNo = mode === 'copy' || mode === 'add' ? Math.max(0, ...visibleDetails.value.map((row) => row.itemNo)) + 1 : source!.itemNo
  detailForm.exportFormat = source?.exportFormat ?? ''
  detailForm.targetFolder = source?.targetFolder ?? activeBasis.value.targetFolder
  detailForm.backupFolder = source?.backupFolder ?? activeBasis.value.backupFolder
  detailForm.filePatten = source?.filePatten ?? activeBasis.value.filePatten
  detailForm.mapOutputFlat = source?.mapOutputFlat ?? '0°'
  detailForm.symbolChar = source?.symbolChar ?? '0'
  detailForm.categoryName = source?.categoryName ?? 'BIN'
  detailForm.showFailBin = source?.showFailBin ?? ''
  detailForm.binSymbolType = source?.binSymbolType ?? 0
  detailForm.binbolCopyUp = source?.binbolCopyUp ?? 0
  detailForm.headers = source ? source.headers.map((item) => ({ ...item })) : []
  detailForm.binMappings = source ? source.binMappings.map((item) => ({ ...item })) : []
  headerDraft.headerName = ''
  headerDraft.headerType = 'Name_Symbol_Data'
  headerDraft.headerValue = ''
  headerDraft.headerWidth = 24
  headerDraft.headerAlligent = 'Left'
  headerDraft.headerKind = ''
  headerDraft.headerKindField = ''
  formError.value = ''
  isDetailEditorOpen.value = true
}

function addHeader(): void {
  const headerValueOptional = ['WaferMAPText', 'InkSummaryData'].includes(headerDraft.headerType)
  if (!headerDraft.headerName.trim() || !headerDraft.headerType || (!headerValueOptional && !headerDraft.headerValue.trim())) {
    formError.value = 'HeaderName、HeaderType 為必填；一般 HeaderType 也必須輸入 HeaderValue。'
    return
  }
  if (headerDraft.headerKind && !headerDraft.headerKindField.trim()) {
    formError.value = '選擇 HeaderKind 時，Kind Field 必填。'
    return
  }
  detailForm.headers.push({ headerItemNo: detailForm.headers.length + 1, headerName: headerDraft.headerName.trim(), headerType: headerDraft.headerType, headerValue: headerDraft.headerValue.trim(), headerWidth: Math.max(0, Number(headerDraft.headerWidth) || 0), headerAlligent: headerDraft.headerAlligent, headerKind: headerDraft.headerKind, headerKindField: headerDraft.headerKindField.trim() })
  headerDraft.headerName = ''
  headerDraft.headerValue = ''
  formError.value = ''
}

function removeHeader(index: number): void {
  detailForm.headers.splice(index, 1)
  detailForm.headers.forEach((header, i) => { header.headerItemNo = i + 1 })
}

function moveHeader(index: number, offset: number): void {
  const target = index + offset
  if (target < 0 || target >= detailForm.headers.length) return
  const [header] = detailForm.headers.splice(index, 1)
  if (header) detailForm.headers.splice(target, 0, header)
  detailForm.headers.forEach((row, i) => { row.headerItemNo = i + 1 })
}

function addBinMapping(): void {
  const nextNo = Math.max(0, ...detailForm.binMappings.map((row) => row.binNo)) + 1
  detailForm.binMappings.push({ binNo: nextNo, mapSymbolText: '', mapSymbolAscii: 0 })
}

function saveDetail(closeAfterSave: boolean): void {
  if (!isDevelopmentPreview.value || !activeBasis.value || !isDetailEditorOpen.value) return
  if (selectedBasisKey.value !== detailBasisKey.value || fingerprint(detailBasisKey.value) !== detailContext.value) {
    formError.value = '主檔或明細已變更，請重新開啟。'; return
  }
  if (!detailForm.exportFormat.trim() || !detailForm.targetFolder.trim() || !detailForm.filePatten.trim()) {
    formError.value = 'ExportFormat、TargetFolder、FilePatten 為必填。'
    return
  }
  if (detailForm.binSymbolType === 9 && (!detailForm.binMappings.length || detailForm.binMappings.some((row) => !row.mapSymbolText.trim() || row.mapSymbolAscii < 0 || row.mapSymbolAscii > 255))) {
    formError.value = '自訂 Bin 模式需設定每個 Bin 的字元和 0–255 ASCII 值。'
    return
  }
  const itemNo = detailMode.value === 'edit' ? detailSnapshot.value?.itemNo : Math.max(0, ...visibleDetails.value.map((row) => row.itemNo)) + 1
  if (!itemNo) { formError.value = 'ItemNo 無效。'; return }
  const saved: WaferExportDetail = { basisKey: selectedBasisKey.value, itemNo, exportFormat: detailForm.exportFormat.trim(), targetFolder: normalizeFolder(detailForm.targetFolder), backupFolder: detailForm.backupFolder.trim() ? normalizeFolder(detailForm.backupFolder) : '', filePatten: detailForm.filePatten.trim(), mapOutputFlat: detailForm.mapOutputFlat, symbolChar: detailForm.symbolChar.trim(), categoryName: detailForm.categoryName.trim(), showFailBin: detailForm.showFailBin.trim(), binSymbolType: detailForm.binSymbolType, binbolCopyUp: detailForm.binbolCopyUp, headers: detailForm.headers.map((item) => ({ ...item })), binMappings: detailForm.binMappings.map((item) => ({ ...item })) }
  if (detailMode.value === 'edit') {
    const index = detailRows.value.findIndex((row) => row.basisKey === selectedBasisKey.value && row.itemNo === itemNo)
    if (index < 0) { formError.value = '明細已不存在，請重新載入。'; return }
    detailRows.value[index] = saved
    audit.value.unshift(`以整筆替換方式更新 ItemNo=${itemNo}、Header ${saved.headers.length} 筆及 Bin 對應 ${saved.binMappings.length} 筆。`)
  } else {
    detailRows.value.push(saved)
    audit.value.unshift(`${detailMode.value === 'copy' ? '複製' : '新增'} ItemNo=${itemNo}、${saved.exportFormat}；含 Header ${saved.headers.length} 筆。`)
  }
  selectedDetailItemNo.value = itemNo
  detailMode.value = 'edit'; detailSnapshot.value = cloneDetail(saved); detailContext.value = fingerprint(detailBasisKey.value)
  notice.value = `DEV 已儲存 ItemNo ${itemNo}；Header 與自訂 Bin 對應一併更新。`
  formError.value = ''
  if (closeAfterSave) isDetailEditorOpen.value = false
}

function requestDelete(kind: 'basis' | 'detail'): void {
  if (!canMutate.value) return
  if (kind === 'basis' && !activeBasis.value) return
  if (kind === 'detail' && !activeDetail.value) return
  deleteTarget.value = kind
  deleteSnapshot.value = { kind, key: selectedBasisKey.value, itemNo: kind === 'detail' ? selectedDetailItemNo.value : null,
    fingerprint: fingerprint(selectedBasisKey.value), label: `${activeBasis.value!.customerLotNo} / ${activeBasis.value!.productNo}` }
  isDeleteDialogOpen.value = true
}

function confirmDelete(): void {
  const snapshot = deleteSnapshot.value
  if (!isDevelopmentPreview.value || !isDeleteDialogOpen.value || !snapshot || !activeBasis.value || snapshot.kind !== deleteTarget.value ||
      snapshot.key !== selectedBasisKey.value || snapshot.fingerprint !== fingerprint(snapshot.key) ||
      (snapshot.kind === 'detail' && (!activeDetail.value || snapshot.itemNo !== selectedDetailItemNo.value))) {
    isDeleteDialogOpen.value = false; deleteSnapshot.value = null; notice.value = '刪除目標已變更，請重新選取。'; return
  }
  if (snapshot.kind === 'basis') {
    const removedKey = snapshot.key
    const label = snapshot.label
    basisRows.value = basisRows.value.filter((row) => basisKey(row) !== removedKey)
    detailRows.value = detailRows.value.filter((row) => row.basisKey !== removedKey)
    selectedBasisKey.value = visibleBasisRows.value.length ? basisKey(visibleBasisRows.value[0]!) : ''
    selectedDetailItemNo.value = visibleDetails.value[0]?.itemNo ?? null
    audit.value.unshift(`刪除 ${label}；連帶清除其 Detail、Header 與 Bin 對應。`)
    notice.value = 'DEV 已刪除主檔及全部子設定。'
  } else if (snapshot.itemNo !== null) {
    const removedNo = snapshot.itemNo
    const key = snapshot.key
    detailRows.value = detailRows.value.filter((row) => !(row.basisKey === key && row.itemNo === removedNo))
    for (const row of detailRows.value.filter((item) => item.basisKey === key && item.itemNo > removedNo)) row.itemNo -= 1
    selectedDetailItemNo.value = visibleDetails.value[0]?.itemNo ?? null
    audit.value.unshift(`刪除 ItemNo=${removedNo}；來源會連動刪 Header／Bin 對應並將後續 ItemNo 減 1。`)
    notice.value = 'DEV 已刪除格式明細並重排 ItemNo。'
  }
  isDeleteDialogOpen.value = false
  deleteSnapshot.value = null
}

function closeDetailEditor(): void {
  isDetailEditorOpen.value = false
  detailSnapshot.value = null
  detailContext.value = ''; detailBasisKey.value = ''
  formError.value = ''
}

function binSymbolLabel(value: number): string {
  return ({ 0: '標準 Bin64', 1: 'Bin36', 2: 'Bin78', 9: '自訂字元' } as Record<number, string>)[value] ?? `類型 ${value}`
}
</script>

<template>
  <div v-if="isDevelopmentPreview" class="wafer-export-page">
    <div :inert="isBasisEditorOpen || isDetailEditorOpen || isDeleteDialogOpen">
    <header class="page-heading">
      <div>
        <p class="eyebrow">SYS · SSP01</p>
        <h1>晶圓針測資料匯出設定</h1>
        <p class="subtitle">設定自動匯出的檔案位置、格式明細、輸出欄位及 Bin 字元映射。</p>
      </div>
      <div class="button-row"><span class="dev-badge">DEV 合成資料</span><button type="button" @click="emit('close')">關閉功能</button></div>
    </header>

    <section class="notice" role="status">{{ notice }}</section>

    <section class="panel query-panel">
      <div class="panel-title"><div><h2>自動匯出主檔</h2><p>來源載入 FunctionFlag = 1；CustomerLotNo／ProductNo 可使用整欄萬用值 *</p></div><span class="count-pill">{{ visibleBasisRows.length }} 筆</span></div>
      <form class="query-fields" @submit.prevent="runQuery">
        <label>CustomerLotNo<input v-model="queryDraft.customerLotNo" maxlength="80" placeholder="全部或 *" /></label>
        <label>ProductNo<input v-model="queryDraft.productNo" maxlength="80" placeholder="全部或 *" /></label>
        <div class="button-row"><button class="primary" type="submit" :disabled="!isDevelopmentPreview">查詢</button><button type="button" :disabled="!isDevelopmentPreview" @click="resetQuery">清除條件</button></div>
      </form>
      <div class="toolbar">
        <div class="button-row">
          <button class="primary" :disabled="!isDevelopmentPreview" @click="openBasisEditor('add')">新增</button>
          <button :disabled="!isDevelopmentPreview || !activeBasis" @click="openBasisEditor('edit', activeBasis)">編輯</button>
          <button :disabled="!isDevelopmentPreview || !activeBasis" @click="openBasisEditor('copy', activeBasis)">複製</button>
          <button class="danger" :disabled="!isDevelopmentPreview || !activeBasis" @click="requestDelete('basis')">刪除</button>
        </div>
        <span class="scope-note">刪除主檔會連帶移除格式明細、Header 與 Bin 對應</span>
      </div>
      <div class="table-wrap">
        <table>
          <thead><tr><th>CustomerLotNo</th><th>ProductNo</th><th>Function</th><th>TargetFolder</th><th>BackupFolder</th><th>FilePatten</th><th>壓縮</th><th>FTP</th><th>DataStamp</th></tr></thead>
          <tbody>
            <tr v-for="row in visibleBasisRows" :key="basisKey(row)" :class="{ selected: basisKey(row) === selectedBasisKey }" @click="selectBasis(row)">
              <td class="mono">{{ row.customerLotNo }}</td><td class="mono">{{ row.productNo }}</td><td>Automatic (1)</td><td class="path-cell">{{ row.targetFolder }}</td><td class="path-cell">{{ row.backupFolder || '—' }}</td><td class="mono">{{ row.filePatten }}</td><td>{{ row.compressAllFile ? 'Yes' : 'No' }}</td><td>{{ row.ftpFlag ? 'Yes' : 'No' }}</td><td>{{ row.dataStamp }}</td>
            </tr>
            <tr v-if="!visibleBasisRows.length"><td colspan="9" class="empty">沒有符合的自動匯出設定。</td></tr>
          </tbody>
        </table>
      </div>
    </section>

    <section class="panel detail-panel">
      <div class="panel-title"><div><h2>格式明細與輸出欄位</h2><p v-if="activeBasis">目前設定：<strong>{{ activeBasis.customerLotNo }} / {{ activeBasis.productNo }}</strong></p><p v-else>請先選擇一筆自動匯出設定。</p></div><span class="count-pill">{{ visibleDetails.length }} 個格式</span></div>
      <div class="toolbar">
        <div class="button-row">
          <button class="primary" :disabled="!isDevelopmentPreview || !activeBasis" @click="openDetailEditor('add')">新增格式</button>
          <button :disabled="!isDevelopmentPreview || !activeDetail" @click="openDetailEditor('edit', activeDetail)">編輯</button>
          <button :disabled="!isDevelopmentPreview || !activeDetail" @click="openDetailEditor('copy', activeDetail)">複製</button>
          <button class="danger" :disabled="!isDevelopmentPreview || !activeDetail" @click="requestDelete('detail')">刪除</button>
        </div>
        <span class="scope-note">刪除明細會重排後續 ItemNo</span>
      </div>
      <div class="table-wrap">
        <table>
          <thead><tr><th>ItemNo</th><th>ExportFormat</th><th>TargetFolder</th><th>FilePatten</th><th>MAP 角度</th><th>Bin 字元</th><th>Header 數</th></tr></thead>
          <tbody>
            <tr v-for="row in visibleDetails" :key="row.itemNo" :class="{ selected: row.itemNo === selectedDetailItemNo }" @click="selectDetail(row)">
              <td>{{ row.itemNo }}</td><td class="mono">{{ row.exportFormat }}</td><td class="path-cell">{{ row.targetFolder }}</td><td class="mono">{{ row.filePatten }}</td><td>{{ row.mapOutputFlat }}</td><td>{{ binSymbolLabel(row.binSymbolType) }}<small v-if="row.binSymbolType === 9"> · {{ row.binMappings.length }} 個對應</small></td><td>{{ row.headers.length }}</td>
            </tr>
            <tr v-if="!visibleDetails.length"><td colspan="7" class="empty">此設定尚無格式明細。</td></tr>
          </tbody>
        </table>
      </div>
      <div v-if="activeDetail" class="header-preview">
        <div class="subheading"><div><h3>Header 設定</h3><p>依 HeaderItemNo 輸出，可調整順序。</p></div><span>{{ activeDetail.headers.length }} 筆</span></div>
        <div class="table-wrap">
          <table>
            <thead><tr><th>順序</th><th>HeaderName</th><th>HeaderType</th><th>HeaderValue</th><th>HeaderKind</th><th>寬度</th><th>對齊</th></tr></thead>
            <tbody><tr v-for="header in activeDetail.headers" :key="header.headerItemNo"><td>{{ header.headerItemNo }}</td><td>{{ header.headerName }}</td><td class="mono">{{ header.headerType }}</td><td>{{ header.headerValue }}</td><td>{{ header.headerKind || '—' }}<small v-if="header.headerKindField"> · {{ header.headerKindField }}</small></td><td>{{ header.headerWidth }}</td><td>{{ header.headerAlligent }}</td></tr><tr v-if="!activeDetail.headers.length"><td colspan="7" class="empty">無 Header 欄位。</td></tr></tbody>
          </table>
        </div>
        <p v-if="activeDetail.binSymbolType === 9" class="mapping-summary">自訂 Bin 字元：{{ activeDetail.binMappings.map((row) => `${row.binNo}=${row.mapSymbolText} (${row.mapSymbolAscii})`).join('、') || '尚未設定' }}</p>
      </div>
    </section>

    <section class="panel audit-panel"><div class="panel-title"><div><h2>本頁操作紀錄</h2><p>僅供 DEV 檢視，不是 MES EventLog。</p></div></div><ul><li v-for="(entry, index) in audit.slice(0, 8)" :key="`${entry}-${index}`">{{ entry }}</li></ul></section>

    </div>
    <div v-if="isBasisEditorOpen" class="modal-backdrop" @click.self="closeBasisEditor">
      <section class="modal" role="dialog" aria-modal="true" :aria-label="basisEditorTitle">
        <header class="modal-heading"><div><p class="eyebrow">自動匯出主檔 · FunctionFlag 1</p><h2>{{ basisEditorTitle }}</h2></div><button class="icon-button" aria-label="關閉" @click="closeBasisEditor">×</button></header>
        <div class="form-grid">
          <label>CustomerLotNo<input v-model="basisForm.customerLotNo" :readonly="basisMode === 'edit'" maxlength="80" /></label>
          <label>ProductNo<input v-model="basisForm.productNo" :readonly="basisMode === 'edit'" maxlength="80" /></label>
          <label class="wide">TargetFolder<input v-model="basisForm.targetFolder" placeholder="本機／網路資料夾或 ftp:// URL" /></label>
          <label class="wide">BackupFolder<input v-model="basisForm.backupFolder" placeholder="選填" /></label>
          <label class="wide">FilePatten<input v-model="basisForm.filePatten" maxlength="255" placeholder="例：CP_{LotNo}_{WaferId}_{Date}" /></label>
          <label class="check-field"><input v-model="basisForm.compressAllFile" type="checkbox" /> CompressAllFile</label>
          <label class="check-field"><input v-model="basisForm.ftpFlag" type="checkbox" /> SaveToFTP</label>
        </div>
        <p class="hint">路徑只作文字驗證；瀏覽器不檢查實際資料夾、不存取檔案或 FTP。</p>
        <p v-if="formError" class="form-error" role="alert">{{ formError }}</p>
        <footer class="modal-actions"><button @click="closeBasisEditor">取消</button><button @click="saveBasis(false)">Apply</button><button class="primary" @click="saveBasis(true)">Confirm</button></footer>
      </section>
    </div>

    <div v-if="isDetailEditorOpen" class="modal-backdrop detail-backdrop" @click.self="closeDetailEditor">
      <section class="modal detail-modal" role="dialog" aria-modal="true" :aria-label="detailEditorTitle">
        <header class="modal-heading"><div><p class="eyebrow">{{ activeBasis?.customerLotNo }} / {{ activeBasis?.productNo }} · ItemNo {{ detailForm.itemNo }}</p><h2>{{ detailEditorTitle }}</h2></div><button class="icon-button" aria-label="關閉" @click="closeDetailEditor">×</button></header>
        <div class="form-grid detail-fields">
          <label>ExportFormat<input v-model="detailForm.exportFormat" maxlength="50" placeholder="選擇格式識別名稱" /></label>
          <label>MAPOutputFlat<select v-model="detailForm.mapOutputFlat"><option>0°</option><option>90°</option><option>180°</option><option>270°</option></select></label>
          <label class="wide">TargetFolder<input v-model="detailForm.targetFolder" /></label>
          <label class="wide">BackupFolder<input v-model="detailForm.backupFolder" /></label>
          <label class="wide">FilePatten<input v-model="detailForm.filePatten" maxlength="255" /></label>
          <label>SymbolChar<input v-model="detailForm.symbolChar" maxlength="8" /></label>
          <label>CategoryName<input v-model="detailForm.categoryName" /></label>
          <label>ShowFailBin<input v-model="detailForm.showFailBin" placeholder="選填" /></label>
          <label>BinSymbolType<select v-model.number="detailForm.binSymbolType"><option :value="0">標準 Bin64</option><option :value="1">Bin36</option><option :value="2">Bin78</option><option :value="9">自訂字元</option></select></label>
        </div>
        <section class="editor-subpanel">
          <div class="subheading"><div><h3>輸出 Header</h3><p>新增欄位後可上移／下移調整 HeaderItemNo。</p></div><span>{{ detailForm.headers.length }} 筆</span></div>
          <div class="header-entry">
            <label>HeaderName<input v-model="headerDraft.headerName" /></label><label>HeaderType<select v-model="headerDraft.headerType"><option>Name_Symbol_Data</option><option>Name_Symbol</option><option>Name_Symbol_AssignString</option><option>DataOnly</option><option>NameOnly</option><option>WaferMAPText</option><option>InkSummaryData</option></select></label>
            <label>HeaderValue<input v-model="headerDraft.headerValue" /></label><label>HeaderKind<select v-model="headerDraft.headerKind"><option value="">無</option><option>Product Property</option><option>MO Property</option><option>Lot Property</option></select></label>
            <label>Kind Field<input v-model="headerDraft.headerKindField" /></label><label>Width<input v-model.number="headerDraft.headerWidth" type="number" min="0" max="9999" /></label><label>Align<select v-model="headerDraft.headerAlligent"><option>Left</option><option>Center</option><option>Right</option></select></label><button type="button" @click="addHeader">加入 Header</button>
          </div>
          <div class="table-wrap compact-table"><table><thead><tr><th>序</th><th>名稱</th><th>類型</th><th>值</th><th>Kind / Field</th><th>寬度</th><th>操作</th></tr></thead><tbody><tr v-for="(header, index) in detailForm.headers" :key="`${header.headerItemNo}-${header.headerName}`"><td>{{ header.headerItemNo }}</td><td>{{ header.headerName }}</td><td class="mono">{{ header.headerType }}</td><td>{{ header.headerValue }}</td><td>{{ header.headerKind || '—' }} {{ header.headerKindField }}</td><td>{{ header.headerWidth }}</td><td class="row-actions"><button type="button" :disabled="index === 0" @click="moveHeader(index, -1)">↑</button><button type="button" :disabled="index === detailForm.headers.length - 1" @click="moveHeader(index, 1)">↓</button><button type="button" class="danger-text" @click="removeHeader(index)">移除</button></td></tr><tr v-if="!detailForm.headers.length"><td colspan="7" class="empty">尚未設定 Header。</td></tr></tbody></table></div>
        </section>
        <section v-if="detailForm.binSymbolType === 9" class="editor-subpanel">
          <div class="subheading"><div><h3>自訂 Bin 字元對應</h3><p>儲存前必須有對應列；ASCII 值 0–255。</p></div><button type="button" @click="addBinMapping">新增 Bin</button></div>
          <p class="mapping-summary">Bin 數：{{ detailForm.binMappings.length }}；來源要求 mapping 筆數與 Bin 數一致。</p>
          <div class="table-wrap compact-table"><table><thead><tr><th>BinNo</th><th>MAPSymbolText</th><th>MAPSymbolAscii</th><th></th></tr></thead><tbody><tr v-for="(mapping, index) in detailForm.binMappings" :key="index"><td><input v-model.number="mapping.binNo" type="number" min="0" /></td><td><input v-model="mapping.mapSymbolText" maxlength="8" /></td><td><input v-model.number="mapping.mapSymbolAscii" type="number" min="0" max="255" /></td><td><button type="button" class="danger-text" @click="detailForm.binMappings.splice(index, 1)">移除</button></td></tr><tr v-if="!detailForm.binMappings.length"><td colspan="4" class="empty">尚未設定 Bin 對應。</td></tr></tbody></table></div>
        </section>
        <p class="hint">路徑和格式只在 DEV 假資料中保存。實際 Header 屬性選項、ExportFormat 目錄、MAP 模板及 Bin 模板需由正式 Service／metadata 提供。</p>
        <p v-if="formError" class="form-error" role="alert">{{ formError }}</p>
        <footer class="modal-actions"><button @click="closeDetailEditor">取消</button><button @click="saveDetail(false)">Apply</button><button class="primary" @click="saveDetail(true)">Confirm</button></footer>
      </section>
    </div>

    <div v-if="isDeleteDialogOpen" class="modal-backdrop" @click.self="isDeleteDialogOpen = false; deleteSnapshot = null">
      <section class="modal confirm-modal" role="dialog" aria-modal="true" aria-label="確認刪除">
        <p class="eyebrow">確認刪除</p><h2>{{ deleteTarget === 'basis' ? '刪除自動匯出設定？' : '刪除格式明細？' }}</h2>
        <p>目標：{{ deleteSnapshot?.label }} <span v-if="deleteSnapshot?.kind === 'detail'">／ ItemNo {{ deleteSnapshot?.itemNo }}</span></p>
        <p v-if="deleteTarget === 'basis'">將連帶刪除此主檔下的 Detail、Header 與 Bin 字元對應。此操作無法復原。</p><p v-else>將刪除明細與其 Header／Bin 對應，並將後續 ItemNo 減 1。</p>
        <footer class="modal-actions"><button @click="isDeleteDialogOpen = false; deleteSnapshot = null">取消</button><button class="danger" @click="confirmDelete">確認刪除</button></footer>
      </section>
    </div>
  </div>
  <div v-else class="wafer-export-page">此模組只提供 DEV 假資料預覽。</div>
</template>

<style scoped>
.wafer-export-page{height:100%;min-height:0;overflow:auto;padding:24px;background:#f4f7fb;color:#17243b;font:14px/1.5 "Segoe UI",Arial,sans-serif}.page-heading,.panel-title,.toolbar,.subheading,.modal-heading,.modal-actions,.button-row{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-heading{margin:0 auto 18px;max-width:1500px}.eyebrow{margin:0 0 4px;color:#61738f;font-size:11px;font-weight:800;letter-spacing:.12em;text-transform:uppercase}.page-heading h1,.modal-heading h2{margin:0;font-size:24px}.subtitle,.panel-title p,.subheading p{margin:4px 0 0;color:#69788f}.dev-badge,.count-pill{border-radius:999px;background:#e4efff;color:#24579b;padding:6px 11px;font-size:12px;font-weight:700;white-space:nowrap}.notice,.panel{max-width:1500px;margin:0 auto 14px;border:1px solid #dce4ef;border-radius:12px;background:white;box-shadow:0 5px 18px #233b5b0a}.notice{padding:11px 14px;background:#f0f7ff;color:#325b8c}.panel{padding:18px}.panel-title{margin-bottom:14px}.panel-title h2,.subheading h3{margin:0;font-size:16px}.query-fields{display:grid;grid-template-columns:1fr 1fr auto;gap:12px;align-items:end;padding:0 0 16px}.query-fields label,.form-grid label,.header-entry label{display:flex;flex-direction:column;gap:5px;color:#596981;font-size:12px;font-weight:700}.query-fields input,.form-grid input,.form-grid select,.header-entry input,.header-entry select,.compact-table input{min-width:0;border:1px solid #cfd8e5;border-radius:7px;background:#fff;color:#17243b;padding:8px 9px;font:inherit}.toolbar{border-top:1px solid #e8edf4;padding:14px 0}.button-row{justify-content:flex-start;flex-wrap:wrap}button{border:1px solid #c9d4e2;border-radius:7px;background:white;color:#273b59;padding:8px 12px;font:inherit;font-weight:650;cursor:pointer}button:hover:not(:disabled){border-color:#6694d0;background:#f6f9ff}button:disabled{cursor:not-allowed;opacity:.48}button.primary{border-color:#276cc0;background:#276cc0;color:white}button.primary:hover:not(:disabled){background:#1f5da8}.danger{border-color:#d7a0a0;color:#a33333}.danger:hover:not(:disabled){background:#fff5f5}.scope-note,.hint{color:#7b8798;font-size:12px}.table-wrap{width:100%;overflow:auto;border:1px solid #e5eaf1;border-radius:8px}table{width:100%;border-collapse:collapse;text-align:left;white-space:nowrap}th,td{padding:9px 11px;border-bottom:1px solid #edf0f4}th{background:#f6f8fb;color:#61718a;font-size:11px;font-weight:800;text-transform:uppercase;letter-spacing:.04em}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.selected{background:#eaf3ff}tbody tr:last-child td{border-bottom:0}.mono{font-family:Consolas,"Courier New",monospace;font-size:12px}.path-cell{max-width:230px;overflow:hidden;text-overflow:ellipsis}.empty{text-align:center;color:#8793a4;padding:22px}.header-preview{margin-top:20px;padding-top:18px;border-top:1px solid #e8edf4}.subheading{margin-bottom:10px}.subheading span{color:#75839a;font-size:12px}.mapping-summary{margin:10px 0 0;padding:9px 11px;border-radius:7px;background:#f7f9fc;color:#536782;font-size:12px}.audit-panel ul{display:grid;gap:7px;margin:0;padding-left:18px;color:#64738a;font-size:12px}.modal-backdrop{position:fixed;z-index:1000;inset:0;display:grid;place-items:center;padding:20px;background:#12233e80}.modal{width:min(760px,100%);max-height:calc(100vh - 40px);overflow:auto;border-radius:14px;background:white;padding:22px;box-shadow:0 22px 70px #0d1d3780}.detail-modal{width:min(1120px,100%)}.detail-backdrop{z-index:1010}.modal-heading{margin-bottom:18px}.modal-heading h2{font-size:20px}.icon-button{border:0;padding:2px 8px;font-size:24px}.form-grid{display:grid;grid-template-columns:1fr 1fr;gap:13px}.form-grid .wide{grid-column:1/-1}.check-field{flex-direction:row!important;align-items:center}.check-field input{accent-color:#276cc0}.hint{margin:12px 0}.form-error{margin:10px 0;color:#a33333;font-weight:700}.modal-actions{justify-content:flex-end;margin-top:18px;padding-top:14px;border-top:1px solid #e8edf4}.editor-subpanel{margin-top:17px;padding:13px;border:1px solid #e2e8f0;border-radius:9px}.header-entry{display:grid;grid-template-columns:1fr 1.2fr 1fr .9fr .8fr .55fr .7fr auto;gap:7px;align-items:end;margin-bottom:10px}.header-entry label{font-size:10px}.header-entry input,.header-entry select{padding:6px;font-size:11px}.header-entry button{padding:7px;font-size:11px}.compact-table{max-height:220px}.compact-table th,.compact-table td{padding:7px;font-size:11px}.compact-table td input{width:100px;padding:5px;font-size:11px}.row-actions{display:flex;gap:4px}.row-actions button{padding:3px 7px;font-size:11px}.danger-text{border:0;color:#a33333;padding:3px 6px}.confirm-modal{width:min(480px,100%)}.confirm-modal h2{margin:0 0 8px;font-size:20px}.confirm-modal p{color:#596981}
@media(max-width:800px){.wafer-export-page{padding:14px}.page-heading{align-items:flex-start}.query-fields,.form-grid{grid-template-columns:1fr}.form-grid .wide{grid-column:auto}.header-entry{grid-template-columns:1fr 1fr}.toolbar{align-items:flex-start;flex-direction:column}.scope-note{padding-left:2px}.panel{padding:13px}}
</style>
