<script setup lang="ts">
import { computed, onBeforeUnmount, reactive, ref, watch } from 'vue'

type MapType = 1 | 2 | 3 | 6
type TemplateMode = 'add' | 'edit' | 'copy'
type ParameterRow = { parameterNo: string; parameterType: string; parameterValue: string; dataStamp: number; reviser: string; reviseDate: string }
type TemplateFieldSpec = { key: string; label: string; kind: 'text' | 'number'; required?: boolean; min?: number; max?: number }
type MapTemplate = {
  mapTemplateNo: string
  mapType: MapType
  mapContentType: number
  mapFileEncoding: number
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
  fields: Record<string, string | number>
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const isDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUserNo = computed(() => props.currentUserNo.trim() || 'DEV01')
const fixtureDate = '2026-12-02'
const mapTypeLabels: Record<MapType, string> = { 1: 'Bump MAP（Text）', 2: 'Standard MAP（Binary）', 3: 'Probed MAP（Binary）', 6: 'AOI MAP' }

const textFieldSpecs: TemplateFieldSpec[] = [
  { key: 'headerSplitSymbol', label: 'HeaderSplitSymbol', kind: 'text', required: true },
  { key: 'lotNoColName', label: 'LotNoColName', kind: 'text', required: true },
  { key: 'waferIDColName', label: 'WaferIDColName', kind: 'text', required: true },
  { key: 'notchColName', label: 'NotchColName', kind: 'text', required: true },
  { key: 'waferXColnName', label: 'WaferXColnName', kind: 'text', required: true },
  { key: 'waferYColName', label: 'WaferYColName', kind: 'text', required: true },
  { key: 'mapPrefixText', label: 'MAPPrefixText', kind: 'text', required: true },
  { key: 'dieTextLength', label: 'DieTextLength', kind: 'number', required: true, min: 1 },
  { key: 'dummyDieSymbol', label: 'DummyDieSymbol', kind: 'text', required: true },
  { key: 'markingDieSymbol', label: 'MarkingDieSymbol', kind: 'text', required: true },
  { key: 'goodDieSymbol', label: 'GoodDieSymbol', kind: 'text' },
  { key: 'scrapDieSymbol', label: 'ScrapDieSymbol', kind: 'text' },
]
const binaryFieldSpecs: TemplateFieldSpec[] = [
  { key: 'binaryFileFormat', label: 'BinaryFileFormat', kind: 'number', required: true, min: 0 },
  { key: 'lotNoStartPosition', label: 'LotNoStartPosition', kind: 'number', required: true, min: 1 },
  { key: 'lotNoDataLength', label: 'LotNoDataLength', kind: 'number', required: true, min: 1 },
  { key: 'lotNoDataType', label: 'LotNoDataType', kind: 'number', required: true, min: 0 },
  { key: 'waferIDStartPosition', label: 'WaferIDStartPosition', kind: 'number', required: true, min: 1 },
  { key: 'waferIDDataLength', label: 'WaferIDDataLength', kind: 'number', required: true, min: 1 },
  { key: 'waferIDDataType', label: 'WaferIDDataType', kind: 'number', required: true, min: 0 },
  { key: 'slotNoStartPosition', label: 'SlotNoStartPosition', kind: 'number', required: true, min: 1 },
  { key: 'slotNoDataLength', label: 'SlotNoDataLength', kind: 'number', required: true, min: 1 },
  { key: 'slotNoDataType', label: 'SlotNoDataType', kind: 'number', required: true, min: 0 },
  { key: 'testDiceStartPosition', label: 'TestDiceStartPosition', kind: 'number', min: 0 },
  { key: 'testDiceDataLength', label: 'TestDiceDataLength', kind: 'number', min: 0 },
  { key: 'testDiceDataType', label: 'TestDiceDataType', kind: 'number', min: 0 },
  { key: 'passDiceStartPosition', label: 'PassDiceStartPosition', kind: 'number', min: 0 },
  { key: 'passDiceDataLength', label: 'PassDiceDataLength', kind: 'number', min: 0 },
  { key: 'passDiceDataType', label: 'PassDiceDataType', kind: 'number', min: 0 },
  { key: 'failDiceStartPosition', label: 'FailDiceStartPosition', kind: 'number', min: 0 },
  { key: 'failDiceDataLength', label: 'FailDiceDataLength', kind: 'number', min: 0 },
  { key: 'failDiceDataType', label: 'FailDiceDataType', kind: 'number', min: 0 },
]
const aoiFieldSpecs: TemplateFieldSpec[] = [
  { key: 'headerSplitSymbol', label: 'HeaderSplitSymbol', kind: 'text', required: true },
  { key: 'equipmentColName', label: 'EquipmentColName', kind: 'text', required: true },
  { key: 'componentColName', label: 'ComponentColName', kind: 'text', required: true },
  { key: 'testTimeColName', label: 'TestTimeColName', kind: 'text', required: true },
  { key: 'mapDataStartRowIndex', label: 'MAPDataStartRowIndex', kind: 'number', required: true, min: 1, max: 999 },
  { key: 'mapCoordXColumnIndex', label: 'MAPCoordXColumnIndex', kind: 'number', required: true, min: 1, max: 999 },
  { key: 'mapCoordYColumnIndex', label: 'MAPCoordYColumnIndex', kind: 'number', required: true, min: 1, max: 999 },
  { key: 'binValueColumnIndex', label: 'BinValueColumnIndex', kind: 'number', required: true, min: 1, max: 999 },
]

function specsFor(type: MapType): TemplateFieldSpec[] {
  if (type === 1) return textFieldSpecs
  if (type === 2 || type === 3) return binaryFieldSpecs
  return aoiFieldSpecs
}

function defaultTemplateFields(type: MapType): Record<string, string | number> {
  const fields: Record<string, string | number> = {}
  for (const spec of specsFor(type)) fields[spec.key] = spec.kind === 'number' ? (spec.min ?? 0) : ''
  Object.assign(fields, {
    headerSplitSymbol: ',', lotNoColName: 'LOT_ID', waferIDColName: 'WAFER_ID', notchColName: 'NOTCH', waferXColnName: 'X', waferYColName: 'Y',
    mapPrefixText: 'MAP=', dieTextLength: 1, dummyDieSymbol: 'D', markingDieSymbol: 'M', goodDieSymbol: 'G', scrapDieSymbol: 'S',
    binaryFileFormat: 1, lotNoStartPosition: 1, lotNoDataLength: 18, lotNoDataType: 1, waferIDStartPosition: 19, waferIDDataLength: 2, waferIDDataType: 1,
    slotNoStartPosition: 21, slotNoDataLength: 2, slotNoDataType: 1, testDiceStartPosition: 23, testDiceDataLength: 4, testDiceDataType: 1,
    passDiceStartPosition: 27, passDiceDataLength: 4, passDiceDataType: 1, failDiceStartPosition: 31, failDiceDataLength: 4, failDiceDataType: 1,
    equipmentColName: 'EQUIPMENT', componentColName: 'COMPONENT', testTimeColName: 'TEST_TIME', mapDataStartRowIndex: 4,
    mapCoordXColumnIndex: 1, mapCoordYColumnIndex: 2, binValueColumnIndex: 3,
  })
  return fields
}

function makeTemplate(mapTemplateNo: string, mapType: MapType, creator: string, createDate: string, fields: Record<string, string | number>, dataStamp = 0): MapTemplate {
  return { mapTemplateNo, mapType, mapContentType: mapType === 2 || mapType === 3 ? 2 : 1, mapFileEncoding: 0, creator, createDate, reviser: '', reviseDate: '', dataStamp, fields: { ...defaultTemplateFields(mapType), ...fields } }
}

const templates = ref<MapTemplate[]>([
  makeTemplate('DEV_BUMP_TEXT_01', 1, 'DEV02', `${fixtureDate} 08:20:00`, { headerSplitSymbol: ',', lotNoColName: 'LOT_ID', waferIDColName: 'WAFER_ID', notchColName: 'NOTCH', waferXColnName: 'X', waferYColName: 'Y', mapPrefixText: 'MAP=', dieTextLength: 1, dummyDieSymbol: 'D', markingDieSymbol: 'M', goodDieSymbol: 'G', scrapDieSymbol: 'S' }, 3),
  makeTemplate('DEV_STANDARD_BIN_02', 2, 'DEV01', `${fixtureDate} 08:55:00`, { lotNoStartPosition: 8, lotNoDataLength: 18, waferIDStartPosition: 32, waferIDDataLength: 2, slotNoStartPosition: 36, slotNoDataLength: 2 }, 1),
  makeTemplate('DEV_PROBED_BIN_03', 3, 'DEV03', `${fixtureDate} 09:10:00`, { lotNoStartPosition: 1, lotNoDataLength: 16, waferIDStartPosition: 17, waferIDDataLength: 2, slotNoStartPosition: 19, slotNoDataLength: 2, testDiceStartPosition: 21, passDiceStartPosition: 25, failDiceStartPosition: 29 }, 0),
  makeTemplate('DEV_AOI_CSV_04', 6, 'DEV04', `${fixtureDate} 09:35:00`, { equipmentColName: 'EQP_ID', componentColName: 'COMP_ID', testTimeColName: 'TEST_TS', mapDataStartRowIndex: 5, mapCoordXColumnIndex: 2, mapCoordYColumnIndex: 4, binValueColumnIndex: 6 }, 2),
])

const parameterRows = ref<ParameterRow[]>([
  { parameterNo: 'FileServiceType_CP', parameterType: 'SysInfo', parameterValue: 'DEV', dataStamp: 2, reviser: 'DEV02', reviseDate: `${fixtureDate} 08:15:00` },
  { parameterNo: 'FileServiceHost_CP', parameterType: 'SysInfo', parameterValue: 'fileservice.example.invalid', dataStamp: 2, reviser: 'DEV02', reviseDate: `${fixtureDate} 08:15:00` },
  { parameterNo: 'FileServicePort_CP', parameterType: 'SysInfo', parameterValue: '2121', dataStamp: 0, reviser: '', reviseDate: '' },
  { parameterNo: 'FileServiceUserName_CP', parameterType: 'SysInfo', parameterValue: 'dev-file-user', dataStamp: 1, reviser: 'DEV01', reviseDate: `${fixtureDate} 08:12:00` },
  { parameterNo: 'FileServicePassword_CP', parameterType: 'SysInfo', parameterValue: '[MASKED DEV SECRET]', dataStamp: 1, reviser: '', reviseDate: '' },
  { parameterNo: 'GoldenMAPPathPatten', parameterType: 'SysInfo', parameterValue: '\\\\MES-FS\\DEV\\Golden\\{LotNo}\\', dataStamp: 1, reviser: 'DEV01', reviseDate: `${fixtureDate} 08:30:00` },
  { parameterNo: 'GoldenMAPPathPatten_BK', parameterType: 'SysInfo', parameterValue: '\\\\MES-FS\\DEV\\Golden\\Backup\\', dataStamp: 0, reviser: '', reviseDate: '' },
  { parameterNo: 'BumpMAPPathPatten', parameterType: 'SysInfo', parameterValue: '\\\\MES-FS\\DEV\\Bump\\{LotNo}\\', dataStamp: 2, reviser: 'DEV03', reviseDate: `${fixtureDate} 09:00:00` },
  { parameterNo: 'BumpMAPPathPatten_BK', parameterType: 'SysInfo', parameterValue: '\\\\MES-FS\\DEV\\Bump\\Backup\\', dataStamp: 0, reviser: '', reviseDate: '' },
  { parameterNo: 'MergeUFMAPPathPatten', parameterType: 'SysInfo', parameterValue: '\\\\MES-FS\\DEV\\UF\\{LotNo}\\', dataStamp: 1, reviser: 'DEV01', reviseDate: `${fixtureDate} 08:40:00` },
  { parameterNo: 'GoldenMAPFilePatten', parameterType: 'SysInfo', parameterValue: '{LotNo}_{WaferID}_GOLDEN.map', dataStamp: 1, reviser: '', reviseDate: '' },
  { parameterNo: 'BumpMAPFilePatten', parameterType: 'SysInfo', parameterValue: '{LotNo}_{WaferID}_BUMP.map', dataStamp: 2, reviser: 'DEV03', reviseDate: `${fixtureDate} 09:03:00` },
  { parameterNo: 'UFMAPFilePatten', parameterType: 'SysInfo', parameterValue: '{LotNo}_{WaferID}_UF.map', dataStamp: 1, reviser: '', reviseDate: '' },
  { parameterNo: 'P_LOTCREATE_MERGE_UFMAP', parameterType: 'SysInfo', parameterValue: '1', dataStamp: 0, reviser: '', reviseDate: '' },
  { parameterNo: 'P_StorageMergeSourceMAP', parameterType: 'SysInfo', parameterValue: '0', dataStamp: 1, reviser: 'DEV01', reviseDate: `${fixtureDate} 08:45:00` },
  { parameterNo: 'P_UploadMergedMAP', parameterType: 'SysInfo', parameterValue: '1', dataStamp: 0, reviser: '', reviseDate: '' },
  { parameterNo: 'P_MergedMAPPathPatten', parameterType: 'SysInfo', parameterValue: '\\\\MES-FS\\DEV\\Merged\\{LotNo}\\', dataStamp: 1, reviser: 'DEV02', reviseDate: `${fixtureDate} 09:05:00` },
  { parameterNo: 'P_MergedMAPFilePatten', parameterType: 'SysInfo', parameterValue: '{LotNo}_{WaferID}_MERGED.map', dataStamp: 1, reviser: '', reviseDate: '' },
])
function cloneTemplate(row: MapTemplate): MapTemplate { return { ...row, fields: { ...row.fields } } }
const seedTemplates = templates.value.map(cloneTemplate)
const seedParameters = parameterRows.value.map((row) => ({ ...row }))

const isSecretParameter = (row: ParameterRow) => row.parameterNo === 'FileServicePassword_CP'
const passwordDraft = ref('')
const parameterDraft = reactive<Record<string, string>>({})
for (const row of parameterRows.value) parameterDraft[row.parameterNo] = row.parameterValue

const activeTab = ref<'parameters' | 'templates'>('parameters')
const notice = ref('DEV 假資料；不連 File Service、Oracle、PostgreSQL，不讀寫檔案或傳輸 MAP。')
const audit = ref<string[]>(['載入 18 個參數假值及 4 個 MAP 範本假值。'])
const dirtyParameterCount = computed(() => parameterRows.value.filter((row) => !isSecretParameter(row) && parameterDraft[row.parameterNo] !== row.parameterValue).length + (passwordDraft.value ? 1 : 0))
watch(activeTab, (value) => { if (value !== 'parameters') passwordDraft.value = '' }, { flush: 'sync' })
onBeforeUnmount(() => { passwordDraft.value = '' })

function saveParameters(closeAfterSave: boolean): void {
  if (!isDevelopmentPreview.value || templateEditorOpen.value || deleteDialogOpen.value || activeTab.value !== 'parameters') return
  const port = parameterDraft.FileServicePort_CP?.trim() ?? ''
  if (port && (!/^\d+$/.test(port) || Number(port) < 0 || Number(port) > 65535)) {
    notice.value = 'FileServicePort_CP 必須介於 0–65535。'
    return
  }
  const changed: string[] = []
  const now = new Date().toLocaleString('sv-SE', { hour12: false }).replace('T', ' ')
  for (const row of parameterRows.value) {
    if (isSecretParameter(row)) {
      if (passwordDraft.value) {
        row.parameterValue = '[MASKED DEV SECRET]'
        row.dataStamp += 1
        row.reviser = currentUserNo.value
        row.reviseDate = now
        changed.push(row.parameterNo)
      }
      continue
    }
    const nextValue = parameterDraft[row.parameterNo] ?? row.parameterValue
    if (nextValue !== row.parameterValue) {
      row.parameterValue = nextValue
      row.dataStamp += 1
      row.reviser = currentUserNo.value
      row.reviseDate = now
      changed.push(row.parameterNo)
    }
  }
  passwordDraft.value = ''
  for (const row of parameterRows.value) parameterDraft[row.parameterNo] = row.parameterValue
  if (!changed.length) {
    notice.value = '沒有變更的參數。'
    return
  }
  audit.value.unshift(`模擬批次更新 ${changed.length} 個 SYSParameter；DataStamp 遞增。未記錄參數值。`)
  notice.value = `DEV 已更新 ${changed.length} 個參數。密碼仍以遮罩值表示，沒有儲存或回傳真實憑證。`
  if (closeAfterSave) activeTab.value = 'parameters'
}

const filterDraft = reactive({ mapTemplateNo: '', mapType: '', useMapType: false, useFromDate: false, fromDate: '', useEndDate: false, endDate: '' })
const filterApplied = reactive({ mapTemplateNo: '', mapType: '', useMapType: false, useFromDate: false, fromDate: '', useEndDate: false, endDate: '' })
const queryAvailable = ref(true)
const queryDirty = computed(() => JSON.stringify(filterDraft) !== JSON.stringify(filterApplied))
const selectedTemplateNos = ref<string[]>([])
const activeTemplateNo = ref('')
const allVisibleSelected = computed(() => filteredTemplates.value.length > 0 && filteredTemplates.value.every((row) => selectedTemplateNos.value.includes(row.mapTemplateNo)))
const filteredTemplates = computed(() => (queryAvailable.value ? templates.value : [])
  .filter((row) => !filterApplied.mapTemplateNo || row.mapTemplateNo.toUpperCase().startsWith(filterApplied.mapTemplateNo.toUpperCase()))
  .filter((row) => !filterApplied.useMapType || row.mapType === Number(filterApplied.mapType))
  .filter((row) => !filterApplied.useFromDate || row.createDate.slice(0, 10) >= filterApplied.fromDate)
  .filter((row) => !filterApplied.useEndDate || row.createDate.slice(0, 10) <= filterApplied.endDate)
  .sort((a, b) => a.mapTemplateNo.localeCompare(b.mapTemplateNo)))
const activeTemplate = computed(() => filteredTemplates.value.find((row) => row.mapTemplateNo === activeTemplateNo.value && selectedTemplateNos.value.length === 1 && selectedTemplateNos.value[0] === row.mapTemplateNo) ?? null)
const templateEditorOpen = ref(false)
const deleteDialogOpen = ref(false)
const templateMode = ref<TemplateMode>('add')
const templateSnapshot = ref<MapTemplate | null>(null)
const templateError = ref('')
const deleteSnapshot = ref<string[]>([])
const deleteFingerprint = ref('')
const templateForm = reactive({ mapTemplateNo: '', mapType: 1 as MapType, mapFileEncoding: 0, fields: defaultTemplateFields(1) as Record<string, string | number> })
const templateEditorTitle = computed(() => ({ add: '新增 MAP 範本', edit: '編輯 MAP 範本', copy: '複製 MAP 範本' })[templateMode.value])
const templateFields = computed(() => specsFor(templateForm.mapType))
const selectedTemplate = activeTemplate
const templateTypeChoices = ([1, 2, 3, 6] as MapType[])

function resetPreview(): void {
  templates.value = seedTemplates.map(cloneTemplate); parameterRows.value = seedParameters.map((row) => ({ ...row }))
  for (const key of Object.keys(parameterDraft)) delete parameterDraft[key]
  for (const row of parameterRows.value) parameterDraft[row.parameterNo] = row.parameterValue
  passwordDraft.value = ''; activeTab.value = 'parameters'
  const blank = { mapTemplateNo: '', mapType: '', useMapType: false, useFromDate: false, fromDate: '', useEndDate: false, endDate: '' }
  Object.assign(filterDraft, blank); Object.assign(filterApplied, blank); queryAvailable.value = true
  selectedTemplateNos.value = []; activeTemplateNo.value = ''; templateEditorOpen.value = false; deleteDialogOpen.value = false
  templateMode.value = 'add'; templateSnapshot.value = null; templateError.value = ''; deleteSnapshot.value = []; deleteFingerprint.value = ''
  Object.assign(templateForm, { mapTemplateNo: '', mapType: 1, mapFileEncoding: 0, fields: defaultTemplateFields(1) })
  notice.value = 'DEV 假資料；不連 File Service、Oracle、PostgreSQL，不讀寫檔案或傳輸 MAP。'
  audit.value = ['載入 18 個參數假值及 4 個 MAP 範本假值。']
}
watch([isDevelopmentPreview, () => props.currentUserNo], resetPreview, { flush: 'sync' })
watch(filterDraft, () => { selectedTemplateNos.value = []; activeTemplateNo.value = '' }, { deep: true, flush: 'sync' })
function validDate(value: string): boolean {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(value)) return false
  const parsed = new Date(`${value}T00:00:00Z`)
  return Number.isFinite(parsed.getTime()) && parsed.toISOString().slice(0, 10) === value
}
function selectionFingerprint(keys: string[]): string {
  return JSON.stringify(keys.map((key) => templates.value.find((row) => row.mapTemplateNo === key) ?? null))
}
function selectSaved(key: string): void {
  if (!queryDirty.value && filteredTemplates.value.some((row) => row.mapTemplateNo === key)) { selectedTemplateNos.value = [key]; activeTemplateNo.value = key }
  else { selectedTemplateNos.value = []; activeTemplateNo.value = '' }
}

function runTemplateQuery(): void {
  if (!isDevelopmentPreview.value || templateEditorOpen.value || deleteDialogOpen.value) return
  queryAvailable.value = false; selectedTemplateNos.value = []; activeTemplateNo.value = ''
  if (filterDraft.useMapType && !/^\d+$/.test(filterDraft.mapType.trim())) {
    notice.value = '啟用 MAPType 篩選時，請輸入整數 ValueList code。'
    return
  }
  if ((filterDraft.useFromDate && !validDate(filterDraft.fromDate)) || (filterDraft.useEndDate && !validDate(filterDraft.endDate))) {
    notice.value = '啟用日期篩選時請輸入有效日期。'; return
  }
  if (filterDraft.useFromDate && filterDraft.useEndDate && filterDraft.fromDate > filterDraft.endDate) {
    notice.value = '起始日期不可晚於結束日期。'; return
  }
  Object.assign(filterApplied, filterDraft)
  queryAvailable.value = true
  selectedTemplateNos.value = []
  activeTemplateNo.value = ''
  notice.value = `DEV 查詢 MAP 範本：${filteredTemplates.value.length} 筆，按 MAPTemplateNo 排序。`
  audit.value.unshift(`查詢 MAP 範本，TemplateNo prefix=${filterApplied.mapTemplateNo || '全部'}、MAPType=${filterApplied.useMapType ? filterApplied.mapType : '不限'}。`)
}

function resetTemplateQuery(): void {
  if (!isDevelopmentPreview.value || templateEditorOpen.value || deleteDialogOpen.value) return
  filterDraft.mapTemplateNo = ''
  filterDraft.mapType = ''
  filterDraft.useMapType = false
  filterDraft.useFromDate = false
  filterDraft.useEndDate = false
  filterDraft.fromDate = ''; filterDraft.endDate = ''
  runTemplateQuery()
}

function selectTemplate(row: MapTemplate): void {
  if (!isDevelopmentPreview.value || templateEditorOpen.value || deleteDialogOpen.value || queryDirty.value || !filteredTemplates.value.some((item) => item.mapTemplateNo === row.mapTemplateNo)) return
  activeTemplateNo.value = row.mapTemplateNo
  selectedTemplateNos.value = [row.mapTemplateNo]
}

function toggleTemplate(row: MapTemplate, event: Event): void {
  if (!isDevelopmentPreview.value || templateEditorOpen.value || deleteDialogOpen.value || queryDirty.value || !filteredTemplates.value.some((item) => item.mapTemplateNo === row.mapTemplateNo)) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedTemplateNos.value = target.checked ? [...new Set([...selectedTemplateNos.value, row.mapTemplateNo])] : selectedTemplateNos.value.filter((key) => key !== row.mapTemplateNo)
  activeTemplateNo.value = selectedTemplateNos.value.length === 1 ? selectedTemplateNos.value[0]! : ''
}

function toggleVisibleTemplates(event: Event): void {
  if (!isDevelopmentPreview.value || templateEditorOpen.value || deleteDialogOpen.value || queryDirty.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  const visible = filteredTemplates.value.map((row) => row.mapTemplateNo)
  selectedTemplateNos.value = target.checked ? [...new Set([...selectedTemplateNos.value.filter((key) => !visible.includes(key)), ...visible])] : selectedTemplateNos.value.filter((key) => !visible.includes(key))
  activeTemplateNo.value = selectedTemplateNos.value.length === 1 ? selectedTemplateNos.value[0]! : ''
}

function openTemplateEditor(mode: TemplateMode, source: MapTemplate | null = null): void {
  if (!isDevelopmentPreview.value || queryDirty.value || !queryAvailable.value || templateEditorOpen.value || deleteDialogOpen.value || ((mode === 'edit' || mode === 'copy') && (!source || source.mapTemplateNo !== activeTemplate.value?.mapTemplateNo))) return
  templateMode.value = mode
  templateSnapshot.value = source ? cloneTemplate(source) : null
  const mapType = source?.mapType ?? 1
  templateForm.mapTemplateNo = mode === 'copy' ? `${source?.mapTemplateNo ?? ''}_COPY` : source?.mapTemplateNo ?? ''
  templateForm.mapType = mapType
  templateForm.mapFileEncoding = source?.mapFileEncoding ?? 0
  templateForm.fields = source ? { ...source.fields } : defaultTemplateFields(mapType)
  templateError.value = ''
  templateEditorOpen.value = true
}

function changeTemplateType(value: string): void {
  const type = Number(value) as MapType
  if (!templateEditorOpen.value || templateMode.value === 'edit' || !templateTypeChoices.includes(type)) return
  if (type === templateForm.mapType) return
  templateForm.mapType = type
  templateForm.fields = defaultTemplateFields(type)
}

function validateTemplate(): string {
  if (!templateForm.mapTemplateNo.trim()) return 'MAPTemplateNo 為必填。'
  if (!templateTypeChoices.includes(templateForm.mapType)) return 'MAPType 不在 DEV 範例中。'
  if (String(templateForm.mapFileEncoding).trim() === '' || !Number.isSafeInteger(Number(templateForm.mapFileEncoding)) || Number(templateForm.mapFileEncoding) < 0) return 'MAPFileEncoding 須為非負整數。'
  for (const spec of templateFields.value) {
    const value = templateForm.fields[spec.key]
    if (spec.required && (value === undefined || String(value).trim() === '')) return `${spec.label} 為必填。`
    if (spec.kind === 'number' && value !== undefined && String(value).trim() !== '' && (!Number.isSafeInteger(Number(value)) || Number(value) < (spec.min ?? 0) || (spec.max !== undefined && Number(value) > spec.max))) return `${spec.label} 須為允許範圍內的整數。`
  }
  if (templateForm.mapType === 6) {
    for (const key of ['equipmentColName', 'componentColName', 'testTimeColName']) if (String(templateForm.fields[key] ?? '').includes(',')) return `${key} 不可包含逗號。`
    const indices = ['mapCoordXColumnIndex', 'mapCoordYColumnIndex', 'binValueColumnIndex'].map((key) => Number(templateForm.fields[key]))
    if (new Set(indices).size !== indices.length) return 'AOI X、Y 與 Bin 欄位索引不可相同。'
  }
  if (templateMode.value !== 'edit' && templates.value.some((row) => row.mapTemplateNo.toUpperCase() === templateForm.mapTemplateNo.trim().toUpperCase())) return 'MAPTemplateNo 已存在於 DEV 假資料。'
  return ''
}

function saveTemplate(closeAfterSave: boolean): void {
  if (!isDevelopmentPreview.value || !templateEditorOpen.value) return
  templateError.value = validateTemplate()
  if (templateError.value) return
  const now = new Date().toLocaleString('sv-SE', { hour12: false }).replace('T', ' ')
  const source = templateSnapshot.value
  if (templateMode.value !== 'add') {
    const current = source && templates.value.find((row) => row.mapTemplateNo === source.mapTemplateNo)
    if (!source || !current || JSON.stringify(cloneTemplate(current)) !== JSON.stringify(source)) { templateError.value = '來源範本已變更或不存在，請重新載入。'; return }
  }
  if (templateMode.value === 'edit') {
    const current = source && templates.value.find((row) => row.mapTemplateNo === source.mapTemplateNo)
    if (!source || !current || templateForm.mapTemplateNo !== source.mapTemplateNo || templateForm.mapType !== source.mapType) { templateError.value = '編輯時不可變更範本識別與型別。'; return }
    current.mapFileEncoding = Number(templateForm.mapFileEncoding)
    current.fields = { ...templateForm.fields }
    current.reviser = currentUserNo.value
    current.reviseDate = now
    current.dataStamp += 1
    templateSnapshot.value = cloneTemplate(current)
    audit.value.unshift(`更新 MAPTemplateNo=${current.mapTemplateNo}，DataStamp=${current.dataStamp}。`)
    selectSaved(current.mapTemplateNo)
  } else {
    const mapType = templateForm.mapType
    const created = makeTemplate(templateForm.mapTemplateNo.trim(), mapType, currentUserNo.value, now, { ...templateForm.fields })
    created.mapFileEncoding = Number(templateForm.mapFileEncoding)
    templates.value.push(created)
    selectSaved(created.mapTemplateNo)
    audit.value.unshift(`${templateMode.value === 'copy' ? '複製' : '新增'} MAPTemplateNo=${created.mapTemplateNo}，MAPType=${created.mapType}。`)
    if (!closeAfterSave) {
      templateMode.value = 'edit'
      templateSnapshot.value = cloneTemplate(created)
      templateForm.mapTemplateNo = created.mapTemplateNo
    }
  }
  notice.value = 'DEV 已儲存 MAP 範本與對應明細；只更新本頁合成資料。'
  templateError.value = ''
  if (closeAfterSave) templateEditorOpen.value = false
}

function requestTemplateDelete(): void {
  if (!selectedTemplateNos.value.length || !isDevelopmentPreview.value || queryDirty.value || !queryAvailable.value || templateEditorOpen.value || deleteDialogOpen.value) return
  const visible = new Set(filteredTemplates.value.map((row) => row.mapTemplateNo))
  deleteSnapshot.value = selectedTemplateNos.value.filter((key) => visible.has(key))
  if (!deleteSnapshot.value.length) return
  deleteFingerprint.value = selectionFingerprint(deleteSnapshot.value)
  deleteDialogOpen.value = true
}

function confirmTemplateDelete(): void {
  if (!isDevelopmentPreview.value || !deleteDialogOpen.value || queryDirty.value || !queryAvailable.value ||
      JSON.stringify(selectedTemplateNos.value) !== JSON.stringify(deleteSnapshot.value) || selectionFingerprint(deleteSnapshot.value) !== deleteFingerprint.value ||
      deleteSnapshot.value.some((key) => !filteredTemplates.value.some((row) => row.mapTemplateNo === key))) {
    deleteDialogOpen.value = false; deleteSnapshot.value = []; deleteFingerprint.value = ''; notice.value = '刪除目標已變更，請重新選取。'; return
  }
  const targets = new Set(deleteSnapshot.value)
  templates.value = templates.value.filter((row) => !targets.has(row.mapTemplateNo))
  selectedTemplateNos.value = []
  activeTemplateNo.value = ''
  audit.value.unshift(`刪除 ${targets.size} 個 MAP 範本；來源另刪 Basis、Text／Binary／AOI 明細。`)
  notice.value = 'DEV 已移除所選範本與合成明細。'
  deleteDialogOpen.value = false
  deleteSnapshot.value = []; deleteFingerprint.value = ''
}

function closeTemplateEditor(): void {
  templateEditorOpen.value = false
  templateSnapshot.value = null
  templateError.value = ''
}
</script>

<template>
  <main v-if="isDevelopmentPreview" class="merge-map-page">
    <div :inert="templateEditorOpen || deleteDialogOpen">
    <header class="page-heading">
      <div><p class="eyebrow">SYS · SSP03</p><h1>晶圓疊圖參數設定</h1><p class="subtitle">維護 CP File Service／MAP 路徑參數，以及 Bump、Standard、Probed、AOI MAP 範本。</p></div>
      <div class="header-actions"><span class="dev-badge">DEV 合成資料</span><button @click="emit('close')">關閉功能</button></div>
    </header>
    <section class="notice" role="status">{{ notice }}</section>
    <nav class="tabs" aria-label="功能分頁"><button :class="{ active: activeTab === 'parameters' }" @click="activeTab = 'parameters'">疊圖與 File Service 參數</button><button :class="{ active: activeTab === 'templates' }" @click="activeTab = 'templates'">MAP 範本</button></nav>

    <section v-if="activeTab === 'parameters'" class="panel">
      <div class="panel-heading"><div><h2>CP File Service 與 MAP 設定</h2><p>來源以 ParameterNo 逐欄載入，只送出有變更且帶 DataStamp 的參數。</p></div><span class="count-pill">{{ parameterRows.length }} 個參數 · {{ dirtyParameterCount }} 個變更</span></div>
      <div class="security-note"><strong>密碼欄位採遮罩假值。</strong>正式來源會將 Base64 值解碼到密碼欄；此 DEV 不載入、不記錄、不回傳真實憑證。</div>
      <section class="form-section"><div class="section-title"><div><h3>File Service CP</h3><p>此服務值只作合成設定，不會連線或傳送檔案。</p></div></div>
        <div class="form-grid">
          <label>FileServiceType_CP<input v-model="parameterDraft.FileServiceType_CP" maxlength="80" /></label>
          <label>FileServiceHost_CP<input v-model="parameterDraft.FileServiceHost_CP" maxlength="255" /></label>
          <label>FileServicePort_CP<input v-model="parameterDraft.FileServicePort_CP" inputmode="numeric" maxlength="5" /></label>
          <label>FileServiceUserName_CP<input v-model="parameterDraft.FileServiceUserName_CP" maxlength="100" autocomplete="off" /></label>
          <label class="wide">FileServicePassword_CP<input v-model="passwordDraft" type="password" maxlength="200" autocomplete="new-password" placeholder="留白表示不變；輸入僅在 DEV 記憶體中短暫處理" /></label>
        </div>
      </section>
      <section class="form-section"><div class="section-title"><div><h3>Golden／Bump／UF MAP 目錄與檔名</h3><p>Folder／FilePatten 以字串展示，不驗證實際路徑或 token。</p></div></div>
        <div class="form-grid">
          <label>GoldenMAPPathPatten<input v-model="parameterDraft.GoldenMAPPathPatten" /></label><label>GoldenMAPPathPatten_BK<input v-model="parameterDraft.GoldenMAPPathPatten_BK" /></label>
          <label>BumpMAPPathPatten<input v-model="parameterDraft.BumpMAPPathPatten" /></label><label>BumpMAPPathPatten_BK<input v-model="parameterDraft.BumpMAPPathPatten_BK" /></label>
          <label class="wide">MergeUFMAPPathPatten<input v-model="parameterDraft.MergeUFMAPPathPatten" /></label>
          <label>GoldenMAPFilePatten<input v-model="parameterDraft.GoldenMAPFilePatten" /></label><label>BumpMAPFilePatten<input v-model="parameterDraft.BumpMAPFilePatten" /></label>
          <label class="wide">UFMAPFilePatten<input v-model="parameterDraft.UFMAPFilePatten" /></label>
        </div>
      </section>
      <section class="form-section"><div class="section-title"><div><h3>Lot 建立／合併 MAP 行為</h3><p>沿用來源參數字串，不推測各旗標的部署值。</p></div></div>
        <div class="form-grid">
          <label>P_LOTCREATE_MERGE_UFMAP<input v-model="parameterDraft.P_LOTCREATE_MERGE_UFMAP" /></label><label>P_StorageMergeSourceMAP<input v-model="parameterDraft.P_StorageMergeSourceMAP" /></label>
          <label>P_UploadMergedMAP<input v-model="parameterDraft.P_UploadMergedMAP" /></label><label>P_MergedMAPPathPatten<input v-model="parameterDraft.P_MergedMAPPathPatten" /></label>
          <label class="wide">P_MergedMAPFilePatten<input v-model="parameterDraft.P_MergedMAPFilePatten" /></label>
        </div>
      </section>
      <div class="toolbar"><div class="button-row"><button :disabled="!isDevelopmentPreview || !dirtyParameterCount" @click="saveParameters(false)">Apply</button><button class="primary" :disabled="!isDevelopmentPreview || !dirtyParameterCount" @click="saveParameters(true)">Confirm 儲存</button></div><span class="scope-note">每筆變更各自遞增 DataStamp；本頁僅記錄參數名稱。</span></div>
      <div class="table-wrap audit-params"><table><thead><tr><th>ParameterNo</th><th>DataStamp</th><th>Reviser</th><th>ReviseDate</th></tr></thead><tbody><tr v-for="row in parameterRows" :key="row.parameterNo"><td class="mono">{{ row.parameterNo }}</td><td>{{ row.dataStamp }}</td><td>{{ row.reviser || '—' }}</td><td>{{ row.reviseDate || '—' }}</td></tr></tbody></table></div>
    </section>

    <section v-else class="panel">
      <div class="panel-heading"><div><h2>MAP 範本</h2><p>以 MAPTemplateNo prefix、MAPType、Createdate 區間查詢；未勾選篩選條件視為不限制。</p></div><span class="count-pill">{{ filteredTemplates.length }} 筆</span></div>
      <form class="query-grid" @submit.prevent="runTemplateQuery">
        <label>MAPTemplateNo prefix<input v-model="filterDraft.mapTemplateNo" maxlength="50" /></label>
        <label class="map-type-filter"><span><input v-model="filterDraft.useMapType" type="checkbox" />MAPType code</span><input v-model="filterDraft.mapType" type="text" inputmode="numeric" maxlength="2" placeholder="ValueList code" :disabled="!filterDraft.useMapType" /></label>
        <label class="check-label"><input v-model="filterDraft.useFromDate" type="checkbox" />Createdate From<input v-model="filterDraft.fromDate" type="date" :disabled="!filterDraft.useFromDate" /></label>
        <label class="check-label"><input v-model="filterDraft.useEndDate" type="checkbox" />Createdate To<input v-model="filterDraft.endDate" type="date" :disabled="!filterDraft.useEndDate" /></label>
        <div class="button-row"><button class="primary" type="submit" :disabled="!isDevelopmentPreview">查詢</button><button type="button" :disabled="!isDevelopmentPreview" @click="resetTemplateQuery">清除</button></div>
      </form>
      <p v-if="queryDirty" class="hint">條件已變更，請重新查詢後再操作。</p>
      <div class="toolbar"><div class="button-row"><button class="primary" :disabled="queryDirty || !queryAvailable" @click="openTemplateEditor('add')">新增</button><button :disabled="queryDirty || !queryAvailable || !selectedTemplate" @click="openTemplateEditor('edit', selectedTemplate)">編輯</button><button :disabled="queryDirty || !queryAvailable || !selectedTemplate" @click="openTemplateEditor('copy', selectedTemplate)">複製</button><button class="danger" :disabled="queryDirty || !queryAvailable || !selectedTemplateNos.length" @click="requestTemplateDelete">刪除所選</button></div><span class="scope-note">所選 {{ selectedTemplateNos.length }} 筆</span></div>
      <div class="table-wrap"><table><thead><tr><th><input type="checkbox" :checked="allVisibleSelected" :disabled="queryDirty || !queryAvailable" aria-label="全選目前結果" @change="toggleVisibleTemplates" /></th><th>MAPTemplateNo</th><th>MAPType</th><th>MAPContentType</th><th>MAPFileEncoding</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>DataStamp</th></tr></thead><tbody>
        <tr v-for="row in filteredTemplates" :key="row.mapTemplateNo" :class="{ selected: row.mapTemplateNo === activeTemplateNo }" @click="selectTemplate(row)"><td><input type="checkbox" :checked="selectedTemplateNos.includes(row.mapTemplateNo)" :disabled="queryDirty || !queryAvailable" :aria-label="`選取 ${row.mapTemplateNo}`" @click.stop @change="toggleTemplate(row, $event)" /></td><td class="mono">{{ row.mapTemplateNo }}</td><td>{{ row.mapType }} · {{ mapTypeLabels[row.mapType] }}</td><td>{{ row.mapContentType }}</td><td>{{ row.mapFileEncoding }}</td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td><td>{{ row.reviser || '—' }}</td><td>{{ row.dataStamp }}</td></tr>
        <tr v-if="!filteredTemplates.length"><td colspan="9" class="empty">沒有符合的 MAP 範本。</td></tr>
      </tbody></table></div>
      <div v-if="selectedTemplate" class="selected-summary"><div><strong>選取範本：</strong><span class="mono">{{ selectedTemplate.mapTemplateNo }}</span> · {{ mapTypeLabels[selectedTemplate.mapType] }}</div><p>依 MAPType 使用 Text、Binary 或 AOI 專用明細。AOI 的部署表 metadata 尚缺，見規格交接。</p></div>
    </section>

    <section class="panel audit-panel"><div class="panel-heading"><div><h2>DEV 操作紀錄</h2><p>只記錄欄位名稱與假資料動作，不記錄 password／parameter values。</p></div></div><ul><li v-for="(entry, index) in audit.slice(0, 8)" :key="`${entry}-${index}`">{{ entry }}</li></ul></section>
    </div>

    <div v-if="templateEditorOpen" class="modal-backdrop" @click.self="closeTemplateEditor"><section class="modal template-modal" role="dialog" aria-modal="true" :aria-label="templateEditorTitle">
      <header class="modal-heading"><div><p class="eyebrow">MAP 範本定義 · {{ templateForm.mapType }} / {{ mapTypeLabels[templateForm.mapType] }}</p><h2>{{ templateEditorTitle }}</h2></div><button class="icon-button" aria-label="關閉" @click="closeTemplateEditor">×</button></header>
      <div class="form-grid"><label>MAPTemplateNo<input v-model="templateForm.mapTemplateNo" :readonly="templateMode === 'edit'" maxlength="50" /></label><label>MAPType<select :value="templateForm.mapType" :disabled="templateMode === 'edit'" @change="changeTemplateType(($event.target as HTMLSelectElement).value)"><option v-for="type in templateTypeChoices" :key="type" :value="type">{{ type }} · {{ mapTypeLabels[type] }}</option></select></label><label>MAPFileEncoding（ValueList code）<input v-model.number="templateForm.mapFileEncoding" type="number" min="0" /></label><label>MAPContentType（依 MAPType 推導）<input :value="templateForm.mapType === 2 || templateForm.mapType === 3 ? 2 : 1" readonly /></label></div>
      <section class="form-section editor-fields"><div class="section-title"><div><h3>{{ templateForm.mapType === 1 ? 'Text MAP 欄位' : templateForm.mapType === 6 ? 'AOI MAP 欄位' : 'Binary MAP 欄位' }}</h3><p>欄位命名沿用 MES 專用模板表；ValueList 數值用 DEV 假值示範。</p></div></div><div class="form-grid"><label v-for="spec in templateFields" :key="spec.key" :class="{ wide: spec.key === 'headerSplitSymbol' }">{{ spec.label }}<input v-model="templateForm.fields[spec.key]" :type="spec.kind === 'number' ? 'number' : 'text'" :min="spec.min" :max="spec.max" /></label></div></section>
      <p v-if="templateError" class="form-error" role="alert">{{ templateError }}</p><p class="hint">DEV 僅模擬設定資料；不讀／寫 MAP 檔、不連 File Service、不檢查範本是否被 runtime 引用。</p>
      <footer class="modal-actions"><button @click="closeTemplateEditor">取消</button><button @click="saveTemplate(false)">Apply</button><button class="primary" @click="saveTemplate(true)">Confirm</button></footer>
    </section></div>

    <div v-if="deleteDialogOpen" class="modal-backdrop" @click.self="deleteDialogOpen = false; deleteSnapshot = []; deleteFingerprint = ''"><section class="modal confirm-modal" role="dialog" aria-modal="true" aria-label="刪除 MAP 範本"><p class="eyebrow">確認刪除</p><h2>刪除 {{ deleteSnapshot.length }} 個 MAP 範本？</h2><p>目標：{{ deleteSnapshot.join('、') }}</p><p>來源會連帶刪除 Basis、Text／Binary／AOI 明細；這個動作不會檢查既有 runtime 引用。</p><footer class="modal-actions"><button @click="deleteDialogOpen = false; deleteSnapshot = []; deleteFingerprint = ''">取消</button><button class="danger" @click="confirmTemplateDelete">確認刪除</button></footer></section></div>
  </main>
  <main v-else class="merge-map-page">此模組只提供 DEV 假資料預覽。</main>
</template>

<style scoped>
.merge-map-page{height:100%;min-height:0;overflow:auto;padding:24px;background:#f4f7fb;color:#17243b;font:14px/1.5 "Segoe UI",Arial,sans-serif}.page-heading,.panel-heading,.section-title,.toolbar,.modal-heading,.modal-actions,.button-row,.header-actions{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-heading{max-width:1400px;margin:0 auto 16px}.eyebrow{margin:0 0 4px;color:#657690;font-size:11px;font-weight:800;letter-spacing:.12em;text-transform:uppercase}.page-heading h1,.modal-heading h2{margin:0;font-size:24px}.subtitle,.panel-heading p,.section-title p{margin:4px 0 0;color:#6d7c92}.dev-badge,.count-pill{border-radius:999px;background:#e4efff;color:#24579b;padding:6px 11px;font-size:12px;font-weight:700;white-space:nowrap}.notice,.panel{max-width:1400px;margin:0 auto 14px;border:1px solid #dce4ef;border-radius:12px;background:white;box-shadow:0 5px 18px #233b5b0a}.notice{padding:11px 14px;background:#f0f7ff;color:#325b8c}.tabs{display:flex;max-width:1400px;margin:0 auto 12px;border-bottom:1px solid #d5deea;gap:5px}.tabs button{border:0;border-radius:8px 8px 0 0;background:transparent;color:#61718a;padding:10px 15px}.tabs button.active{background:#fff;color:#205da8;box-shadow:0 -2px 0 #3476c7 inset}.panel{padding:18px}.panel-heading{margin-bottom:16px}.panel-heading h2,.section-title h3{margin:0;font-size:17px}.section-title{margin-bottom:12px}.security-note{margin:0 0 16px;padding:11px 13px;border:1px solid #efdba8;border-radius:8px;background:#fff9e8;color:#72551a}.form-section{margin-top:16px;padding:15px;border:1px solid #e3e9f1;border-radius:10px}.form-grid{display:grid;grid-template-columns:1fr 1fr;gap:12px}.form-grid label,.query-grid label{display:flex;flex-direction:column;gap:5px;color:#596981;font-size:12px;font-weight:700}.form-grid input,.query-grid input,.query-grid select{min-width:0;border:1px solid #cfd8e5;border-radius:7px;background:#fff;color:#17243b;padding:8px 9px;font:inherit}.form-grid .wide{grid-column:1/-1}.toolbar{border-top:1px solid #e8edf4;margin-top:16px;padding:14px 0}.button-row{justify-content:flex-start;flex-wrap:wrap}.scope-note,.hint{color:#7b8798;font-size:12px}button{border:1px solid #c9d4e2;border-radius:7px;background:white;color:#273b59;padding:8px 12px;font:inherit;font-weight:650;cursor:pointer}button:hover:not(:disabled){border-color:#6694d0;background:#f6f9ff}button:disabled{cursor:not-allowed;opacity:.48}button.primary{border-color:#276cc0;background:#276cc0;color:white}.danger{border-color:#d7a0a0;color:#a33333}.query-grid{display:grid;grid-template-columns:1.2fr 1.1fr 1fr 1fr auto;gap:10px;align-items:end}.query-grid .check-label{display:grid;grid-template-columns:auto 1fr;align-items:center;gap:6px}.query-grid .check-label input[type=checkbox]{grid-row:1;grid-column:1}.query-grid .check-label select,.query-grid .check-label input[type=date]{grid-column:2}.table-wrap{width:100%;overflow:auto;border:1px solid #e5eaf1;border-radius:8px}table{width:100%;border-collapse:collapse;text-align:left;white-space:nowrap}th,td{padding:9px 10px;border-bottom:1px solid #edf0f4}th{background:#f6f8fb;color:#61718a;font-size:11px;font-weight:800;text-transform:uppercase;letter-spacing:.04em}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.selected{background:#eaf3ff}tbody tr:last-child td{border-bottom:0}.mono{font-family:Consolas,"Courier New",monospace;font-size:12px}.empty{text-align:center;color:#8793a4;padding:22px}.selected-summary{margin-top:14px;padding:11px 13px;border-radius:8px;background:#f7f9fc;color:#536782}.selected-summary p{margin:4px 0 0;font-size:12px}.audit-panel ul{display:grid;gap:7px;margin:0;padding-left:18px;color:#64738a;font-size:12px}.audit-params{margin-top:10px;max-height:205px}.modal-backdrop{position:fixed;z-index:1000;inset:0;display:grid;place-items:center;padding:20px;background:#12233e80}.modal{width:min(800px,100%);max-height:calc(100vh - 40px);overflow:auto;border-radius:14px;background:white;padding:22px;box-shadow:0 22px 70px #0d1d3780}.template-modal{width:min(1040px,100%)}.modal-heading{margin-bottom:18px}.modal-heading h2{font-size:20px}.icon-button{border:0;padding:2px 8px;font-size:24px}.editor-fields{max-height:44vh;overflow:auto}.modal-actions{justify-content:flex-end;margin-top:18px;padding-top:14px;border-top:1px solid #e8edf4}.form-error{color:#a33333;font-weight:700}.confirm-modal{width:min(480px,100%)}.confirm-modal h2{margin:0 0 8px;font-size:20px}.confirm-modal p{color:#596981}
@media(max-width:900px){.merge-map-page{padding:14px}.page-heading{align-items:flex-start}.form-grid,.query-grid{grid-template-columns:1fr}.form-grid .wide{grid-column:auto}.toolbar,.panel-heading{align-items:flex-start;flex-direction:column}.panel{padding:13px}}
</style>
