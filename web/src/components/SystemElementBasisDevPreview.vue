<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type ElementGroup = 'common' | 'property' | 'data'
type ElementRow = {
  elementNo: string
  elementName: string
  elementType: number
  dataType: number
  transferType: number
  valueType: number
  validValues: string[]
  minValue: string
  maxValue: string
  mesParameter: string
  defaultValue: string
  formatString: string
  elementSequence: number
  unit: number | null
  description: string
  controlled: number
  inputType: number
  allowNull: number
  issueState: IssueState
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
  hasApprovalDetail: boolean
}
type ElementForm = {
  elementNo: string
  elementName: string
  group: ElementGroup
  elementType: number | null
  dataType: number
  transferType: number
  valueType: number
  validValues: string[]
  newValidValue: string
  minValue: string
  maxValue: string
  mesParameter: string
  defaultValue: string
  formatString: string
  elementSequence: string
  description: string
  controlled: number
  inputType: number
  allowNull: number
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const fixtureDay = '2026-12-02'
const currentUser = computed(() => props.currentUserNo?.trim() || 'DEV01')

// Every row and option below is synthetic; runtime TBLSYSVALUELIST labels are not in this repo.
const seedRows: ElementRow[] = [
  { elementNo: 'DEV_EQP_TEMP', elementName: '合成設備溫度', elementType: 1, dataType: 0, transferType: 0, valueType: 2, validValues: [], minValue: '18', maxValue: '32', mesParameter: '', defaultValue: '25', formatString: '0.0', elementSequence: 10, unit: null, description: 'DEV 範例：設備屬性與數值範圍', controlled: 1, inputType: 0, allowNull: 0, issueState: 0, creator: 'DEV01', createDate: fixtureDay + ' 08:10:00', reviser: 'DEV01', reviseDate: fixtureDay + ' 08:10:00', dataStamp: 0, hasApprovalDetail: false },
  { elementNo: 'DEV_MTL_COLOR', elementName: '合成物料顏色', elementType: 2, dataType: 1, transferType: 1, valueType: 1, validValues: ['RED', 'BLUE', 'CLEAR'], minValue: '', maxValue: '', mesParameter: '', defaultValue: 'CLEAR', formatString: '', elementSequence: 20, unit: null, description: 'DEV 範例：物料屬性、指定有效值', controlled: 2, inputType: 1, allowNull: 0, issueState: 2, creator: 'DEV01', createDate: fixtureDay + ' 08:12:00', reviser: 'DEV02', reviseDate: fixtureDay + ' 08:40:00', dataStamp: 2, hasApprovalDetail: false },
  { elementNo: 'DEV_LOT_MEMO', elementName: '合成批次備註', elementType: 0, dataType: 1, transferType: 0, valueType: 0, validValues: [], minValue: '', maxValue: '', mesParameter: '', defaultValue: '', formatString: '', elementSequence: 30, unit: null, description: 'DEV 範例：Common 特性', controlled: 0, inputType: 0, allowNull: 1, issueState: -1, creator: 'DEV02', createDate: fixtureDay + ' 07:55:00', reviser: 'DEV02', reviseDate: fixtureDay + ' 08:00:00', dataStamp: 2, hasApprovalDetail: false },
  { elementNo: 'DEV_OP_ATTR', elementName: '合成作業站參數', elementType: 6, dataType: 1, transferType: 0, valueType: 3, validValues: [], minValue: '', maxValue: '', mesParameter: 'DEV_MES_TEMP_LIMIT', defaultValue: '', formatString: '', elementSequence: 40, unit: null, description: 'DEV 範例：EData／MES Parameter', controlled: 0, inputType: 0, allowNull: 0, issueState: 1, creator: 'DEV03', createDate: fixtureDay + ' 08:30:00', reviser: 'DEV03', reviseDate: fixtureDay + ' 08:34:00', dataStamp: 1, hasApprovalDetail: true },
  { elementNo: 'DEV_PRODUCT_CLASS', elementName: '合成產品分類', elementType: 5, dataType: 1, transferType: 0, valueType: 1, validValues: ['A', 'B'], minValue: '', maxValue: '', mesParameter: '', defaultValue: 'A', formatString: '', elementSequence: 50, unit: null, description: 'DEV 範例：產品屬性簽核情境', controlled: 0, inputType: 1, allowNull: 0, issueState: 0, creator: 'DEV02', createDate: fixtureDay + ' 08:45:00', reviser: 'DEV02', reviseDate: fixtureDay + ' 08:45:00', dataStamp: 0, hasApprovalDetail: true },
]

const rows = ref<ElementRow[]>(cloneRows(seedRows))
const stateOptions: Array<{ value: IssueState; label: string }> = [
  { value: 0, label: 'Unfrozen' }, { value: 1, label: 'Pending' }, { value: 2, label: 'Active' }, { value: -1, label: 'Unused' },
]
const stateNames: Record<IssueState, string> = { 0: 'Unfrozen', 1: 'Pending', 2: 'Active', '-1': 'Unused' }
const dataTypeOptions = [
  { value: 0, label: '0 · Numeric' }, { value: 1, label: '1 · String' }, { value: 2, label: '2 · Percent' }, { value: 3, label: '3 · DateTime' }, { value: 4, label: '4 · Boolean' },
]
const transferTypeOptions = [
  { value: 0, label: '0 · Not Change' }, { value: 1, label: '1 · Upper Case' }, { value: 2, label: '2 · Lower Case' },
]
const valueTypeOptions = [
  { value: 0, label: '0 · Not Limit' }, { value: 1, label: '1 · Assign Valid Value' }, { value: 2, label: '2 · Min/Max' }, { value: 3, label: '3 · Reference MES Parameter' },
]
const elementTypeOptions: Record<ElementGroup, Array<{ value: number; label: string }>> = {
  common: [{ value: 0, label: '0 · Common' }],
  property: [{ value: 1, label: '1 · Equipment' }, { value: 2, label: '2 · Material' }, { value: 3, label: '3 · OP' }, { value: 4, label: '4 · Process' }, { value: 5, label: '5 · Product' }, { value: 8, label: '8 · Inventory' }, { value: 10, label: '10 · ENG' }],
  data: [{ value: 6, label: '6 · OP Attrib' }, { value: 7, label: '7 · QCItem Parameter' }, { value: 9, label: '9 · Recipe' }],
}
const mesParameterFixtures = [
  { no: 'DEV_MES_TEMP_LIMIT', name: 'DEV 合成溫度上限', table: 'DEV_TABLE', field: 'DEV_FIELD' },
  { no: 'DEV_MES_LOT_FLAG', name: 'DEV 合成批次旗標', table: 'DEV_TABLE', field: 'DEV_FIELD' },
]
const searchElementNo = ref('')
const stateFilter = ref<IssueState>(0)
const selectedElementNos = ref<string[]>(['DEV_EQP_TEMP'])
const focusedElementNo = ref<string | null>('DEV_EQP_TEMP')
const notice = ref('合成 DEV 假資料；查詢、CRUD 與簽核狀態只在本頁記憶體模擬。')
const audit = ref<string[]>(['DEV fixture 載入；未呼叫 Service、資料庫或 Issue Management。'])
const visibleRows = computed(() => rows.value.filter((row) => row.issueState === stateFilter.value && row.elementNo.toUpperCase().includes(searchElementNo.value.trim().toUpperCase())))
const selectedRows = computed(() => selectedElementNos.value.map((no) => visibleRows.value.find((row) => row.elementNo === no)).filter((row): row is ElementRow => Boolean(row)))
const focusedRow = computed(() => selectedRows.value.length === 1 ? selectedRows.value[0] : undefined)
const stateCounts = computed(() => Object.fromEntries(stateOptions.map((state) => [state.value, rows.value.filter((row) => row.issueState === state.value).length])) as Record<IssueState, number>)

const modalOpen = ref(false)
const confirmAction = ref<'delete' | 'approve' | null>(null)
const confirmTargets = ref<ElementRow[]>([])
const formMode = ref<'add' | 'edit' | 'copy'>('add')
const editingElementNo = ref<string | null>(null)
const sourceNo = ref<string | null>(null)
const sourceSnapshot = ref('')
const editingDataStamp = ref<number | null>(null)
const formError = ref('')
const applySaved = ref(false)
const form = reactive<ElementForm>(emptyForm())

watch([usesDevelopmentPreview, () => props.currentUserNo], () => resetFixture(), { flush: 'sync' })

function cloneRows(source: ElementRow[]): ElementRow[] { return source.map((row) => ({ ...row, validValues: [...row.validValues] })) }
function emptyForm(group: ElementGroup = 'common'): ElementForm {
  return { elementNo: '', elementName: '', group, elementType: group === 'common' ? 0 : null, dataType: 1, transferType: 0, valueType: 0, validValues: [], newValidValue: '', minValue: '', maxValue: '', mesParameter: '', defaultValue: '', formatString: '', elementSequence: '0', description: '', controlled: 0, inputType: 0, allowNull: 0 }
}
function resetFixture(): void {
  rows.value = cloneRows(seedRows)
  searchElementNo.value = ''
  stateFilter.value = 0
  selectedElementNos.value = ['DEV_EQP_TEMP']
  focusedElementNo.value = 'DEV_EQP_TEMP'
  modalOpen.value = false
  confirmAction.value = null
  confirmTargets.value = []
  formMode.value = 'add'
  editingElementNo.value = null
  sourceNo.value = null
  sourceSnapshot.value = ''
  editingDataStamp.value = null
  formError.value = ''
  applySaved.value = false
  Object.assign(form, emptyForm())
  notice.value = '合成 DEV 假資料；查詢、CRUD 與簽核狀態只在本頁記憶體模擬。'
  audit.value = ['DEV fixture 載入；未呼叫 Service、資料庫或 Issue Management。']
}
function stateLabel(state: IssueState): string { return stateNames[state] }
function groupForType(type: number): ElementGroup { return type === 0 ? 'common' : [6, 7, 9].includes(type) ? 'data' : 'property' }
function elementTypeLabel(type: number): string { return Object.values(elementTypeOptions).flat().find((option) => option.value === type)?.label ?? String(type) }
function optionLabel(options: Array<{ value: number; label: string }>, value: number): string { return options.find((option) => option.value === value)?.label ?? String(value) }
function valueRuleLabel(row: ElementRow): string {
  if (row.valueType === 1) return row.validValues.join(', ') || '—'
  if (row.valueType === 2) return `${row.minValue || '…'} ～ ${row.maxValue || '…'}`
  if (row.valueType === 3) return row.mesParameter || 'MES Parameter'
  return '不限制'
}
watch(visibleRows, (visible) => {
  const valid = new Set(visible.map((row) => row.elementNo))
  selectedElementNos.value = selectedElementNos.value.filter((no) => valid.has(no))
  focusedElementNo.value = selectedElementNos.value.length === 1 ? selectedElementNos.value[0]! : null
}, { flush: 'sync' })
function selectRow(row: ElementRow): void {
  if (modalOpen.value || confirmAction.value) return
  selectedElementNos.value = [row.elementNo]; focusedElementNo.value = row.elementNo
}
function toggleSelection(elementNo: string, event: Event): void {
  if (modalOpen.value || confirmAction.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedElementNos.value = target.checked ? [...new Set([...selectedElementNos.value, elementNo])] : selectedElementNos.value.filter((no) => no !== elementNo)
  focusedElementNo.value = selectedElementNos.value.length === 1 ? selectedElementNos.value[0]! : null
}
function selectAllVisible(event: Event): void {
  if (modalOpen.value || confirmAction.value) return
  const target = event.target
  if (target instanceof HTMLInputElement) {
    selectedElementNos.value = target.checked ? visibleRows.value.map((row) => row.elementNo) : []
    focusedElementNo.value = selectedElementNos.value.length === 1 ? selectedElementNos.value[0]! : null
  }
}

function openForm(mode: 'add' | 'edit' | 'copy', row?: ElementRow): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || confirmAction.value) return
  if (mode !== 'add' && !row) return
  if (mode !== 'add' && (!focusedRow.value || focusedRow.value.elementNo !== row?.elementNo)) return
  if (mode === 'edit' && row?.issueState !== 0) { notice.value = '只有 Unfrozen 特性可以修改。'; return }
  formMode.value = mode
  editingElementNo.value = mode === 'edit' ? row?.elementNo ?? null : null
  sourceNo.value = mode !== 'add' ? row?.elementNo ?? null : null
  sourceSnapshot.value = mode !== 'add' && row ? JSON.stringify(row) : ''
  editingDataStamp.value = mode === 'edit' ? row?.dataStamp ?? null : null
  applySaved.value = false
  formError.value = ''
  Object.assign(form, emptyForm(row ? groupForType(row.elementType) : 'common'))
  if (row) {
    Object.assign(form, {
      elementNo: mode === 'copy' ? '' : row.elementNo,
      elementName: row.elementName,
      group: groupForType(row.elementType),
      elementType: row.elementType,
      dataType: row.dataType,
      transferType: row.transferType,
      valueType: row.valueType,
      validValues: [...row.validValues],
      minValue: row.minValue,
      maxValue: row.maxValue,
      mesParameter: row.mesParameter,
      defaultValue: row.defaultValue,
      formatString: row.formatString,
      elementSequence: String(row.elementSequence),
      description: row.description,
      controlled: row.controlled,
      inputType: row.inputType,
      allowNull: row.allowNull,
    })
  }
  modalOpen.value = true
}
function changeGroup(group: ElementGroup): void {
  form.group = group
  form.elementType = group === 'common' ? 0 : null
  if (group !== 'property' || ![1, 2, 5].includes(form.elementType ?? -1)) form.controlled = 0
}
function changeElementType(type: number | null): void {
  form.elementType = type
  if (form.group !== 'property' || ![1, 2, 5].includes(type ?? -1)) form.controlled = 0
}
function changeElementTypeFromEvent(event: Event): void {
  const target = event.target
  if (target instanceof HTMLSelectElement) changeElementType(target.value === '' ? null : Number(target.value))
}
function changeDataType(event: Event): void {
  const target = event.target
  if (!(target instanceof HTMLSelectElement)) return
  form.dataType = Number(target.value)
  if (form.valueType === 2 && [1, 4].includes(form.dataType)) form.valueType = 0
}
function addValidValue(): void {
  const value = form.newValidValue.trim()
  if (!value) return
  if (!form.validValues.some((item) => item === value)) form.validValues.push(value)
  form.newValidValue = ''
}
function removeValidValue(index: number): void { form.validValues.splice(index, 1) }
function defaultMatchesDataType(value: string): boolean {
  if (!value) return true
  if (form.dataType === 0) return value.trim() !== '' && Number.isFinite(Number(value))
  if (form.dataType === 1) return true
  if (form.dataType === 2) return Number.isFinite(Number(value.trim().endsWith('%') ? value.trim().slice(0, -1) : value))
  if (form.dataType === 3) return !Number.isNaN(Date.parse(value))
  return ['true', 'false'].includes(value.trim().toLowerCase())
}
function validateForm(): string {
  const elementNo = form.elementNo.trim()
  if (!elementNo) return 'ElementNo 必填。'
  if (elementNo.length > 20) return 'ElementNo 最長 20 字元。'
  if (/[()]/.test(elementNo)) return 'ElementNo 不可包含括號。'
  if (!form.elementName.trim()) return 'ElementName 必填。'
  if (form.elementName.trim().length > 50) return 'ElementName 最長 50 字元。'
  if (form.elementType === null || !elementTypeOptions[form.group].some((option) => option.value === form.elementType)) return '請選擇 ElementType。'
  if (!/^(?:0|[1-9]\d*)$/.test(form.elementSequence) || Number(form.elementSequence) > 99) return 'ElementSequence 必須介於 0–99。'
  if (form.valueType !== 0 && form.allowNull === 1) return '設定有效性檢查時，不可允許 Null。'
  if (form.defaultValue && !defaultMatchesDataType(form.defaultValue)) return 'DefaultValue 與所選 DataType 不符。'
  if (form.valueType === 1) {
    if (!form.validValues.length) return 'Assign Valid Value 至少需一筆有效值。'
    if (form.validValues.some((value) => !defaultMatchesDataType(value))) return 'ValidList 中有值與 DataType 不符。'
    if (form.dataType === 2 && form.defaultValue) {
      const defaultIsPercent = form.defaultValue.trim().endsWith('%')
      const defaultNumber = Number(defaultIsPercent ? form.defaultValue.trim().slice(0, -1) : form.defaultValue)
      const defaultRatio = defaultIsPercent ? defaultNumber / 100 : defaultNumber
      const containsDefault = form.validValues.some((value) => {
        const ratio = Number(value.trim().endsWith('%') ? value.trim().slice(0, -1) : value)
        return Number.isFinite(ratio) && (value.trim().endsWith('%') ? ratio / 100 : ratio) === defaultRatio
      })
      if (!containsDefault) return 'DefaultValue 必須存在於 ValidList。'
    } else if (form.dataType === 1 && !form.validValues.includes(form.defaultValue)) return 'DefaultValue 必須存在於 ValidList。'
    else if (form.defaultValue && !form.validValues.includes(form.defaultValue)) return 'DefaultValue 必須存在於 ValidList。'
  }
  if (form.valueType === 2) {
    if ([1, 4].includes(form.dataType)) return 'WinForms 不允許 String 或 Boolean 使用 Min/Max。'
    if (!form.minValue && !form.maxValue) return 'Min／Max 至少需提供一個界限。'
    if (form.dataType !== 0 && (!form.minValue || !form.maxValue)) return 'Percent／DateTime Min/Max 需同時提供上下界。'
    const isDateRange = form.dataType === 3
    const parseRange = (value: string): number | null => {
      if (!value) return null
      if (isDateRange) { const time = Date.parse(value); return Number.isNaN(time) ? Number.NaN : time }
      const percent = form.dataType === 2 && value.trim().endsWith('%')
      const raw = percent ? value.trim().slice(0, -1) : value
      const numeric = Number(raw)
      const parsed = percent ? numeric / 100 : numeric
      return Number.isFinite(parsed) ? parsed : Number.NaN
    }
    if ([form.minValue, form.maxValue].some((value) => value && Number.isNaN(parseRange(value)))) return 'Min/Max 值與 DataType 不符。'
    const min = parseRange(form.minValue); const max = parseRange(form.maxValue)
    if (min !== null && max !== null && min > max) return 'MinValue 不可大於 MaxValue。'
    if (form.defaultValue) {
      const defaultRangeValue = parseRange(form.defaultValue)
      if (defaultRangeValue === null || Number.isNaN(defaultRangeValue)) return 'DefaultValue 與 DataType 不符。'
      if (min !== null && defaultRangeValue < min) return 'DefaultValue 不可小於 MinValue。'
      if (max !== null && defaultRangeValue > max) return 'DefaultValue 不可大於 MaxValue。'
    }
  }
  if (form.valueType === 3 && !form.mesParameter) return 'Reference MES Parameter 必須選擇 MES Parameter。'
  return ''
}
function saveForm(keepOpen: boolean): void {
  if (!usesDevelopmentPreview.value || !modalOpen.value || confirmAction.value) return
  if (formMode.value !== 'add') {
    const source = focusedRow.value
    if (!source || source.elementNo !== sourceNo.value || JSON.stringify(source) !== sourceSnapshot.value) {
      modalOpen.value = false; notice.value = '來源特性或選取已變更，請重新選取。'; return
    }
  }
  if (formMode.value === 'edit' && form.elementNo.trim() !== editingElementNo.value) { formError.value = '修改時不可變更 ElementNo。'; return }
  const validation = validateForm()
  if (validation) { formError.value = validation; return }
  const elementNo = form.elementNo.trim()
  const duplicate = rows.value.some((row) => row.elementNo.toUpperCase() === elementNo.toUpperCase() && row.elementNo !== editingElementNo.value)
  if (duplicate) { formError.value = 'ElementNo 已存在（不分大小寫）。'; return }
  const now = new Date().toLocaleString('zh-TW', { hour12: false })
  if (formMode.value === 'edit') {
    const row = rows.value.find((item) => item.elementNo === editingElementNo.value)
    if (!row || row.issueState !== 0) { formError.value = '特性已不存在或狀態不再是 Unfrozen。'; return }
    if (row.dataStamp !== editingDataStamp.value) { formError.value = 'DataStamp 已變更；請重新載入後再修改。'; return }
    Object.assign(row, {
      elementName: form.elementName.trim(), elementType: form.elementType as number, dataType: form.dataType,
      transferType: form.transferType, valueType: form.valueType, validValues: [...form.validValues], minValue: form.minValue,
      maxValue: form.maxValue, mesParameter: form.mesParameter, defaultValue: form.defaultValue.trim(), formatString: form.formatString,
      elementSequence: Number(form.elementSequence), description: form.description, controlled: form.controlled,
      inputType: form.inputType, allowNull: form.allowNull, reviser: currentUser.value, reviseDate: now,
      dataStamp: row.dataStamp + 1,
    })
    focusedElementNo.value = row.elementNo
    audit.value.unshift(`修改 ${row.elementNo}；DataStamp 更新為 ${row.dataStamp}。`)
  } else {
    const row: ElementRow = {
      elementNo, elementName: form.elementName.trim(), elementType: form.elementType as number, dataType: form.dataType,
      transferType: form.transferType, valueType: form.valueType, validValues: [...form.validValues], minValue: form.minValue,
      maxValue: form.maxValue, mesParameter: form.mesParameter, defaultValue: form.defaultValue.trim(), formatString: form.formatString,
      elementSequence: Number(form.elementSequence), unit: null, description: form.description, controlled: form.controlled,
      inputType: form.inputType, allowNull: form.allowNull, issueState: 0, creator: currentUser.value, createDate: now,
      reviser: currentUser.value, reviseDate: now, dataStamp: 0, hasApprovalDetail: false,
    }
    rows.value.unshift(row)
    focusedElementNo.value = elementNo
    audit.value.unshift(`${formMode.value === 'copy' ? '複製' : '新增'} ${elementNo}；建立 Unfrozen fixture。`)
  }
  stateFilter.value = 0
  searchElementNo.value = ''
  selectedElementNos.value = [elementNo]
  focusedElementNo.value = elementNo
  notice.value = '主檔變更只在本機 DEV fixture 模擬；沒有寫入 Service 或資料庫。'
  formError.value = ''
  applySaved.value = keepOpen
  if (!keepOpen) modalOpen.value = false
  else if (formMode.value !== 'edit') {
    formMode.value = 'add'
    editingElementNo.value = null
    editingDataStamp.value = null
    sourceNo.value = null
    sourceSnapshot.value = ''
    Object.assign(form, emptyForm())
  } else {
    const row = rows.value.find((item) => item.elementNo === editingElementNo.value)
    editingDataStamp.value = row?.dataStamp ?? null
    sourceSnapshot.value = row ? JSON.stringify(row) : ''
  }
}
function requestConfirmation(action: 'delete' | 'approve'): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || confirmAction.value || !selectedRows.value.length) return
  confirmTargets.value = cloneRows(selectedRows.value); confirmAction.value = action
}
function runConfirmation(): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || !confirmAction.value) return
  const action = confirmAction.value; const targets = confirmTargets.value
  const same = targets.length === selectedRows.value.length && targets.every((snapshot, index) => JSON.stringify(selectedRows.value[index]) === JSON.stringify(snapshot))
  confirmAction.value = null; confirmTargets.value = []
  if (!same) { notice.value = '選取或特性資料已變更，請重新確認。'; return }
  if (action === 'delete') deleteSelected(targets); else approveSelected(targets)
}
function deleteSelected(targets: ElementRow[]): void {
  let stoppedReason = ''
  for (const snapshot of targets) {
    const row = rows.value.find((item) => item.elementNo === snapshot.elementNo)
    if (!row) { stoppedReason = '特性已不存在；已停止後續處理。'; break }
    if (row.issueState === 0 || row.issueState === -1) {
      rows.value = rows.value.filter((item) => item.elementNo !== row.elementNo)
      audit.value.unshift(`實體刪除 ${row.elementNo}；舊 Core 硬刪未使用 DataStamp 條件。`)
    } else if (row.issueState === 2) {
      row.issueState = -1; row.reviser = currentUser.value; row.reviseDate = new Date().toLocaleString('zh-TW', { hour12: false }); row.dataStamp += 1
      audit.value.unshift(`Active ${row.elementNo} 退役為 Unused；DataStamp=${row.dataStamp}。`)
    } else { stoppedReason = 'Pending 特性不可刪除；舊流程會停止後續逐筆處理。'; break }
  }
  selectedElementNos.value = []
  focusedElementNo.value = null
  notice.value = stoppedReason || '批次刪除已逐筆模擬；先前成功列不會回滾。'
}
function approveSelected(targets: ElementRow[]): void {
  let stoppedReason = ''
  for (const snapshot of targets) {
    const row = rows.value.find((item) => item.elementNo === snapshot.elementNo)
    if (!row) { stoppedReason = '特性已不存在；已停止後續處理。'; break }
    if (row.issueState !== 0) { stoppedReason = '只有 Unfrozen 特性可以簽核；已停止後續逐筆處理。'; break }
    row.reviser = currentUser.value; row.reviseDate = new Date().toLocaleString('zh-TW', { hour12: false }); row.dataStamp += 1
    if (row.hasApprovalDetail) { row.issueState = 1; audit.value.unshift(`${row.elementNo} 建立待簽核流程；IssueState=Pending。`) }
    else { row.issueState = 2; audit.value.unshift(`${row.elementNo} 無簽核 Job／Detail 示意，直接核准為 Active。`) }
  }
  selectedElementNos.value = []
  focusedElementNo.value = null
  notice.value = stoppedReason || '批次簽核已在 DEV fixture 逐筆模擬。'
}
</script>

<template>
  <main class="element-page">
    <template v-if="usesDevelopmentPreview">
      <div :inert="modalOpen || confirmAction !== null">
      <header class="element-header">
        <div><div class="element-eyebrow">SYS · SS302 · ELEMENT BASIS</div><h1>特性設定</h1><p>特性定義與值限制 · 原生選項為資料庫 ValueList</p></div>
        <div class="element-header-actions"><span class="element-dev-badge">DEV 假資料預覽</span><button class="element-button secondary" type="button" @click="emit('close')">關閉</button></div>
      </header>
      <aside class="element-notice"><strong>來源限制</strong><span>ValueList 實際值與繁中標籤依執行環境資料庫載入；畫面中的選項名稱、資料列與 MES Parameter 都是合成示意。</span></aside>
      <section class="element-summary">
        <button v-for="state in stateOptions" :key="state.value" type="button" class="element-state-card" :class="{ active: stateFilter === state.value }" @click="stateFilter = state.value; selectedElementNos = []"><span>{{ state.label }}</span><strong>{{ stateCounts[state.value] }}</strong></button>
      </section>
      <section class="element-card">
        <div class="element-toolbar-row">
          <label class="element-search">ElementNo 搜尋<input v-model="searchElementNo" placeholder="輸入特性代碼" /></label>
          <p class="element-count">{{ visibleRows.length }} 筆 · 已選 {{ selectedRows.length }} 筆</p>
          <div class="element-toolbar">
            <button class="element-button primary" type="button" @click="openForm('add')">新增</button>
            <button class="element-button secondary" type="button" :disabled="!focusedRow || focusedRow.issueState !== 0" @click="focusedRow && openForm('edit', focusedRow)">修改</button>
            <button class="element-button secondary" type="button" :disabled="!focusedRow" @click="focusedRow && openForm('copy', focusedRow)">複製</button>
            <button class="element-button danger" type="button" :disabled="!selectedRows.length" @click="requestConfirmation('delete')">刪除</button>
            <button class="element-button secondary" type="button" :disabled="!selectedRows.length" @click="requestConfirmation('approve')">簽核</button>
          </div>
        </div>
        <div class="element-table-wrap"><table>
          <thead><tr><th class="element-check-col"><input type="checkbox" :checked="visibleRows.length > 0 && visibleRows.every((row) => selectedElementNos.includes(row.elementNo))" aria-label="全選可見項目" @change="selectAllVisible" /></th><th>ElementNo</th><th>ElementName</th><th>ElementType</th><th>DataType</th><th>Transfer</th><th>ValueType／限制</th><th>DefaultValue</th><th>Controlled</th><th>Sequence</th><th>狀態</th><th>Creator／CreateDate</th><th>Reviser／ReviseDate</th></tr></thead>
          <tbody>
            <tr v-for="row in visibleRows" :key="row.elementNo" :class="{ focused: focusedElementNo === row.elementNo }" @click="selectRow(row)">
              <td @click.stop><input type="checkbox" :checked="selectedElementNos.includes(row.elementNo)" :aria-label="`選取 ${row.elementNo}`" @change="toggleSelection(row.elementNo, $event)" /></td>
              <td class="element-code">{{ row.elementNo }}</td><td class="element-name">{{ row.elementName }}<small>{{ row.description || '—' }}</small></td><td>{{ elementTypeLabel(row.elementType) }}</td><td>{{ optionLabel(dataTypeOptions, row.dataType) }}</td><td>{{ optionLabel(transferTypeOptions, row.transferType) }}</td><td>{{ optionLabel(valueTypeOptions, row.valueType) }}<small>{{ valueRuleLabel(row) }}</small></td><td>{{ row.defaultValue || '—' }}</td><td>{{ row.controlled }} · {{ ['Not Control', 'Check', 'Note'][row.controlled] ?? 'DEV' }}</td><td class="element-number">{{ row.elementSequence }}</td><td><span class="element-status" :class="`state-${row.issueState}`">{{ stateLabel(row.issueState) }}</span></td><td>{{ row.creator }}<small>{{ row.createDate }}</small></td><td>{{ row.reviser }}<small>{{ row.reviseDate }}</small></td>
            </tr>
            <tr v-if="visibleRows.length === 0"><td colspan="13" class="element-empty">目前狀態沒有符合的合成資料。</td></tr>
          </tbody>
        </table></div>
        <p class="element-help">IssueState／DataStamp 在 WinForms Grid 隱藏；ElementNo 唯讀於修改視窗。Unit 欄存在於 Service／資料表，但原生 Def 沒有編輯控制項。</p>
      </section>
      <section class="element-card element-audit"><div><h2>本機操作紀錄</h2><p>僅 DEV fixture，不是 MES 稽核紀錄。</p></div><ol><li v-for="(entry, index) in audit.slice(0, 8)" :key="index">{{ entry }}</li></ol></section>
      </div>

      <div v-if="modalOpen" class="element-modal-backdrop" @click.self="modalOpen = false">
        <section class="element-modal" role="dialog" aria-modal="true" aria-label="特性資料">
          <div class="element-modal-heading"><div><h2>{{ formMode === 'edit' ? '修改特性' : formMode === 'copy' ? '複製特性' : '新增特性' }}</h2><p>Def 欄位與有效性規則的 DEV 假資料互動。</p></div><button class="element-icon-button" type="button" aria-label="關閉" @click="modalOpen = false">×</button></div>
          <div class="element-form-grid">
            <label>ElementNo <input v-model="form.elementNo" maxlength="20" :disabled="formMode === 'edit'" /></label>
            <label>ElementName <input v-model="form.elementName" maxlength="50" /></label>
            <fieldset class="element-group-field"><legend>ElementType 分類</legend><label><input v-model="form.group" type="radio" value="common" @change="changeGroup('common')" /> Common</label><label><input v-model="form.group" type="radio" value="property" @change="changeGroup('property')" /> Property</label><label><input v-model="form.group" type="radio" value="data" @change="changeGroup('data')" /> EData</label></fieldset>
            <label>ElementType <select :value="form.elementType ?? ''" @change="changeElementTypeFromEvent"><option value="" disabled>請選擇</option><option v-for="option in elementTypeOptions[form.group]" :key="option.value" :value="option.value">{{ option.label }} · DEV 示意</option></select></label>
            <label>DataType <select :value="form.dataType" @change="changeDataType"><option v-for="option in dataTypeOptions" :key="option.value" :value="option.value">{{ option.label }} · DEV 示意</option></select></label>
            <label>TransferType <select v-model.number="form.transferType"><option v-for="option in transferTypeOptions" :key="option.value" :value="option.value">{{ option.label }} · DEV 示意</option></select></label>
            <label>ValueType <select v-model.number="form.valueType"><option v-for="option in valueTypeOptions" :key="option.value" :value="option.value" :disabled="option.value === 2 && [1, 4].includes(form.dataType)">{{ option.label }} · DEV 示意</option></select></label>
            <label>DefaultValue <input v-model="form.defaultValue" maxlength="255" /></label>
            <label>FormatString <input v-model="form.formatString" maxlength="4000" /></label>
            <label>ElementSequence <input v-model="form.elementSequence" inputmode="numeric" /></label>
            <label>Controlled <select v-model.number="form.controlled" :disabled="form.group !== 'property' || ![1, 2, 5].includes(form.elementType ?? -1)"><option :value="0">0 · Not Control · DEV 示意</option><option :value="1">1 · Check · DEV 示意</option><option :value="2">2 · Note · DEV 示意</option></select></label>
            <label>Description <textarea v-model="form.description" rows="2" maxlength="255" /></label>
            <fieldset class="element-choice-field"><legend>InputType</legend><label><input v-model.number="form.inputType" type="radio" :value="0" /> Key In</label><label><input v-model.number="form.inputType" type="radio" :value="1" /> Select List</label></fieldset>
            <fieldset class="element-choice-field"><legend>AllowNull</legend><label><input v-model.number="form.allowNull" type="radio" :value="0" /> Not Null</label><label><input v-model.number="form.allowNull" type="radio" :value="1" /> Null</label></fieldset>
          </div>

          <section v-if="form.valueType === 1" class="element-rule-panel"><div class="element-rule-heading"><div><h3>ValidList</h3><p>逐筆加入；有效值 label 僅為 DEV 合成資料。</p></div></div><div class="element-inline-add"><input v-model="form.newValidValue" placeholder="新增有效值" @keydown.enter.prevent="addValidValue" /><button class="element-button secondary" type="button" @click="addValidValue">加入</button></div><ul class="element-value-list"><li v-for="(value, index) in form.validValues" :key="`${value}-${index}`"><span>{{ value }}</span><button type="button" aria-label="移除有效值" @click="removeValidValue(index)">移除</button></li><li v-if="form.validValues.length === 0" class="element-rule-empty">尚未加入有效值。</li></ul></section>
          <section v-else-if="form.valueType === 2" class="element-rule-panel"><div class="element-rule-heading"><div><h3>Min／Max</h3><p>依來源僅 Numeric／Percent／DateTime 可使用；DEV 做基本範圍驗證。</p></div></div><div class="element-form-grid"><label>MinValue <input v-model="form.minValue" /></label><label>MaxValue <input v-model="form.maxValue" /></label></div></section>
          <section v-else-if="form.valueType === 3" class="element-rule-panel"><div class="element-rule-heading"><div><h3>MES Parameter</h3><p>來源只載入 ParameterClass=0；以下項目為合成示意。</p></div></div><label>Parameter <select v-model="form.mesParameter"><option value="">請選擇合成參數</option><option v-for="parameter in mesParameterFixtures" :key="parameter.no" :value="parameter.no">{{ parameter.no }} · {{ parameter.name }}</option></select></label><p v-if="form.mesParameter" class="element-parameter-summary">{{ mesParameterFixtures.find((parameter) => parameter.no === form.mesParameter)?.table }} / {{ mesParameterFixtures.find((parameter) => parameter.no === form.mesParameter)?.field }}</p></section>

          <p v-if="formError" class="element-error">{{ formError }}</p>
          <p class="element-help">DataStamp 編輯採本地衝突示意；實際 Unit 欄不在原生表單。ValueList 來源為 TBLSYSVALUELIST，正式代碼／語系未載入。</p>
          <div class="element-modal-actions"><button class="element-button secondary" type="button" @click="modalOpen = false">取消</button><button class="element-button secondary" type="button" @click="saveForm(true)">Apply{{ applySaved ? '（可繼續）' : '' }}</button><button class="element-button primary" type="button" @click="saveForm(false)">Confirm</button></div>
        </section>
      </div>
      <div v-if="confirmAction" class="element-modal-backdrop">
        <section class="element-modal" role="dialog" aria-modal="true" :aria-label="confirmAction === 'delete' ? '確認刪除或退役' : '確認簽核'">
          <h2>{{ confirmAction === 'delete' ? '確認刪除／退役' : '確認簽核' }}</h2>
          <p>依下列選取順序逐筆處理，遇錯即停止：</p>
          <ol><li v-for="target in confirmTargets" :key="target.elementNo">{{ target.elementNo }} · {{ target.elementName }} · {{ stateLabel(target.issueState) }}</li></ol>
          <div class="element-modal-actions"><button class="element-button secondary" type="button" @click="confirmAction = null; confirmTargets = []">取消</button><button class="element-button primary" type="button" @click="runConfirmation">確認</button></div>
        </section>
      </div>
    </template>
    <section v-else class="element-closed-preview">此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </main>
</template>

<style scoped>
.element-page{height:100%;min-height:0;overflow:auto;padding:24px clamp(16px,2.2vw,34px) 36px;background:#f3f6fa;color:#172b43;font-family:Inter,"Segoe UI",sans-serif}.element-header,.element-header-actions,.element-toolbar-row,.element-toolbar,.element-modal-heading,.element-modal-actions,.element-rule-heading,.element-inline-add{display:flex;align-items:center;justify-content:space-between;gap:12px}.element-header{max-width:1500px;margin:0 auto 18px}.element-eyebrow{font-size:11px;font-weight:800;letter-spacing:.13em;color:#5b6e84}.element-header h1{margin:6px 0;font-size:25px}.element-header p,.element-audit p,.element-modal-heading p,.element-rule-heading p{margin:0;color:#61738a;font-size:13px}.element-header-actions{flex-shrink:0}.element-dev-badge{padding:7px 10px;border:1px solid #c8d8ef;border-radius:999px;background:#edf5ff;color:#245b9a;font-size:12px;font-weight:800;white-space:nowrap}.element-notice{max-width:1500px;margin:0 auto 14px;display:flex;gap:10px;align-items:flex-start;padding:11px 14px;border:1px solid #d9e5f4;border-radius:9px;background:#eef5fd;color:#3d5878;font-size:13px}.element-notice strong{color:#245b9a;white-space:nowrap}.element-summary{max-width:1500px;margin:0 auto 14px;display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:10px}.element-state-card{display:flex;align-items:center;justify-content:space-between;min-height:58px;padding:10px 14px;border:1px solid #dce4ed;border-radius:9px;background:#fff;color:#52677e;cursor:pointer}.element-state-card.active{border-color:#8bb3e2;background:#edf5ff;color:#225b9c}.element-state-card span{font-size:12px;font-weight:700}.element-state-card strong{font-size:21px}.element-card{max-width:1500px;margin:0 auto 16px;padding:17px 18px;border:1px solid #dce4ed;border-radius:12px;background:#fff;box-shadow:0 2px 8px #17375e0a}.element-toolbar-row{align-items:flex-end;margin-bottom:13px;flex-wrap:wrap}.element-search{display:flex;flex-direction:column;gap:6px;min-width:180px;color:#52667d;font-size:12px;font-weight:700}.element-search input,.element-modal input:not([type=radio]),.element-modal select,.element-modal textarea{min-height:36px;padding:7px 9px;border:1px solid #ccd7e3;border-radius:6px;background:#fff;color:#20374f;font:inherit}.element-search input:focus,.element-modal input:focus,.element-modal select:focus,.element-modal textarea:focus{outline:2px solid #96bce9;outline-offset:1px}.element-count{margin:0 auto 8px 3px;color:#667b92;font-size:12px}.element-toolbar{justify-content:flex-end;flex-wrap:wrap}.element-button{min-height:34px;padding:7px 12px;border:1px solid transparent;border-radius:6px;font-size:12px;font-weight:750;cursor:pointer;white-space:nowrap}.element-button:disabled{opacity:.45;cursor:not-allowed}.element-button.primary{background:#215da5;color:#fff}.element-button.secondary{border-color:#cdd8e4;background:#fff;color:#334c66}.element-button.danger{border-color:#e1c2c0;background:#fff8f7;color:#a53c35}.element-table-wrap{width:100%;overflow:auto;border:1px solid #e1e7ee;border-radius:8px}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{padding:10px 11px;border-bottom:1px solid #e8edf2;text-align:left}th{background:#f5f8fb;color:#52677e;font-size:11px;font-weight:800}tbody tr{cursor:pointer}tbody tr:hover{background:#f6faff}tbody tr.focused{background:#edf5ff}.element-check-col{width:36px}input[type=checkbox],input[type=radio]{width:15px;height:15px;accent-color:#2767ae;vertical-align:middle}.element-code{font-weight:800;color:#284f7c}.element-name{font-weight:700;color:#223d5a}td small{display:block;max-width:250px;overflow:hidden;text-overflow:ellipsis;margin-top:3px;color:#718198;font-size:10px}.element-number{text-align:right}.element-status{display:inline-block;padding:4px 8px;border-radius:999px;background:#edf1f5;color:#506174;font-size:10px;font-weight:800}.element-status.state-0{background:#eaf3ff;color:#255e9d}.element-status.state-1{background:#fff5df;color:#926310}.element-status.state-2{background:#e7f5ed;color:#287445}.element-status.state--1{background:#f0eef3;color:#6f637b}.element-empty{text-align:center;color:#77879a;padding:28px}.element-help{margin:10px 0 0;color:#74849a;font-size:11px;line-height:1.6}.element-audit h2{margin:0 0 4px;font-size:16px}.element-audit ol{display:grid;gap:6px;margin:13px 0 0;padding-left:20px;color:#5d7187;font-size:11px}.element-modal-backdrop{position:fixed;z-index:1000;inset:0;display:grid;place-items:center;padding:20px;background:#15283f88}.element-modal{width:min(920px,100%);max-height:92vh;overflow:auto;padding:22px;border:1px solid #d4dfea;border-radius:12px;background:#fff;box-shadow:0 22px 70px #10243b44}.element-modal-heading{margin-bottom:18px}.element-modal h2{margin:0 0 4px;font-size:18px}.element-icon-button{width:32px;height:32px;border:0;border-radius:50%;background:#eff3f7;color:#52667e;font-size:22px;cursor:pointer}.element-form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}.element-form-grid>label,.element-rule-panel>label{display:flex;flex-direction:column;gap:6px;color:#52667d;font-size:12px;font-weight:700}.element-form-grid textarea{resize:vertical}.element-group-field,.element-choice-field{display:flex;align-items:center;gap:16px;min-width:0;margin:0;padding:8px 10px;border:1px solid #d9e1ea;border-radius:7px;color:#52667d;font-size:12px}.element-group-field legend,.element-choice-field legend{padding:0 5px;font-weight:750}.element-group-field label,.element-choice-field label{white-space:nowrap}.element-rule-panel{margin-top:14px;padding:13px;border:1px solid #dce5ef;border-radius:9px;background:#f8fafc}.element-rule-heading{margin-bottom:10px}.element-rule-heading h3{margin:0 0 3px;font-size:14px}.element-rule-heading p{font-size:11px}.element-inline-add{justify-content:flex-start}.element-inline-add input{flex:1}.element-value-list{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:6px 10px;margin:10px 0 0;padding:0;list-style:none}.element-value-list li{display:flex;align-items:center;justify-content:space-between;gap:10px;padding:7px 9px;border:1px solid #e3e9f0;border-radius:6px;background:#fff;color:#334d67;font-size:12px}.element-value-list button{border:0;background:none;color:#a53c35;font-size:11px;cursor:pointer}.element-value-list .element-rule-empty{grid-column:1/-1;color:#77879a}.element-parameter-summary{margin:8px 0 0;color:#74849a;font-size:11px}.element-error{margin:12px 0 0;color:#ac352f;font-size:12px}.element-modal-actions{justify-content:flex-end;margin-top:18px;padding-top:14px;border-top:1px solid #e7edf3}.element-closed-preview{padding:28px;color:#5d7187}.element-closed-preview button{margin-left:8px}.element-modal input:disabled,.element-modal select:disabled{background:#edf1f5;color:#718198}@media(max-width:760px){.element-page{padding:16px 11px 28px}.element-header{align-items:flex-start}.element-header h1{font-size:21px}.element-header-actions{align-items:flex-end;flex-direction:column}.element-summary{grid-template-columns:repeat(2,minmax(0,1fr))}.element-toolbar-row{align-items:flex-start;flex-direction:column}.element-count{margin:0}.element-toolbar{justify-content:flex-start}.element-card{padding:13px}.element-modal{padding:17px}.element-form-grid{grid-template-columns:1fr}.element-group-field,.element-choice-field{flex-wrap:wrap}.element-value-list{grid-template-columns:1fr}}
</style>
