<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type Mode = 'add' | 'edit' | 'copy'
type Tab = 'map' | 'table' | 'form'
type TableDescRow = {
  id: string; tableName: string; columnName: string; dataType: 0 | 1
  descriptionCht: string; descriptionEn: string; descriptionChs: string
}
type FormDescRow = {
  id: string; moduleNo: string; formName: string; controlName: string; itemName: string
  descriptionCht: string; descriptionEn: string; descriptionChs: string
  attachmentCht: string; attachmentEn: string; attachmentChs: string
}
type TableMapRow = { id: string; moduleNo: string; formName: string; controlName: string; tableName: string }
type EditorKind = 'table' | 'form' | 'map'

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
let nextId = 0

const knownTables = ['TBLSYSFUNCTION', 'TBLSYSMODULE', 'TBLSYSTABLEDESC', 'TBLSYSFORMDESC', 'TBLSYSTABLEMAP']
const moduleOptions = ['SYS', 'USR', 'WIP']
const formCatalog = [
  { moduleNo: 'SYS', functionNo: 'SYS MODULE', functionName: '系統模組', formName: 'frmSYSModuleBasis', controls: ['frmSYSModuleBasis', 'iugSYSModule', 'btnAdd', 'btnEdit', 'btnDelete'] },
  { moduleNo: 'SYS', functionNo: 'SYS FUNCTION', functionName: '系統功能', formName: 'frmSystemFunction', controls: ['frmSystemFunction', 'iugSystemFunction', 'btnAdd', 'btnEdit', 'btnDel', 'btnCopy', 'btnHide_Enable'] },
  { moduleNo: 'SYS', functionNo: 'SYSTEM TABLE', functionName: '系統資料表', formName: 'frmSystemTable', controls: ['frmSystemTable', 'iugTableDesc', 'iugFormDesc', 'iugTableMap', 'btnDiffCompare'] },
  { moduleNo: 'SYS', functionNo: 'SYS FLOW', functionName: '系統建模', formName: 'frmFlowBasis', controls: ['frmFlowBasis', 'iugFlow', 'btnAdd', 'btnEdit', 'btnDelete'] },
  { moduleNo: 'WIP', functionNo: 'WIP SAMPLE', functionName: '在製品範例', formName: 'frmWIPSample', controls: ['frmWIPSample', 'iugLot', 'btnQuery'] },
  { moduleNo: 'USR', functionNo: 'USER SAMPLE', functionName: '使用者範例', formName: 'frmUserSample', controls: ['frmUserSample', 'iugUser', 'btnQuery'] },
]
const initialTableDesc: TableDescRow[] = [
  ['TBLSYSFUNCTION', 'TBLSYSFUNCTION', 1, '系統功能資料表', 'System function table', '系統功能資料表'],
  ['TBLSYSFUNCTION', 'FUNCTIONNO', 0, '功能編號', 'Function identifier', '功能编号'],
  ['TBLSYSFUNCTION', 'FUNCTIONNAME', 0, '功能名稱', 'Function name', '功能名称'],
  ['TBLSYSFUNCTION', 'FUNCTIONORDER', 0, '模組內顯示順序', 'Order within module', '模块内显示顺序'],
  ['TBLSYSFUNCTION', 'MODULENO', 0, '模組編號', 'Module identifier', '模块编号'],
  ['TBLSYSMODULE', 'TBLSYSMODULE', 1, '系統模組資料表', 'System module table', '系统模块资料表'],
  ['TBLSYSMODULE', 'MODULENO', 0, '模組編號', 'Module identifier', '模块编号'],
  ['TBLSYSMODULE', 'MODULEORDER', 0, '主選單順序', 'Main menu order', '主菜单顺序'],
].map(([tableName, columnName, dataType, descriptionCht, descriptionEn, descriptionChs], index) => ({
  id: `table-desc-${index + 1}`, tableName: String(tableName), columnName: String(columnName), dataType: Number(dataType) as 0 | 1,
  descriptionCht: String(descriptionCht), descriptionEn: String(descriptionEn), descriptionChs: String(descriptionChs),
}))
const initialFormDesc: FormDescRow[] = [
  { id: 'form-desc-1', moduleNo: 'SYS', formName: 'frmSystemFunction', controlName: 'txtFunctionNo', itemName: 'N/A', descriptionCht: '功能編號', descriptionEn: 'Function No', descriptionChs: '功能编号', attachmentCht: '', attachmentEn: '', attachmentChs: '' },
  { id: 'form-desc-2', moduleNo: 'SYS', formName: 'frmSystemFunction', controlName: 'btnAdd', itemName: 'N/A', descriptionCht: '新增系統功能', descriptionEn: 'Add System Function', descriptionChs: '新增系统功能', attachmentCht: '', attachmentEn: '', attachmentChs: '' },
  { id: 'form-desc-3', moduleNo: 'SYS', formName: 'frmSystemFunction', controlName: 'cboModuleNo', itemName: 'N/A', descriptionCht: '模組編號', descriptionEn: 'Module No', descriptionChs: '模块编号', attachmentCht: '', attachmentEn: '', attachmentChs: '' },
  { id: 'form-desc-4', moduleNo: 'SYS', formName: 'frmSystemFunction', controlName: 'frmSystemFunction', itemName: 'N/A', descriptionCht: '', descriptionEn: '', descriptionChs: '', attachmentCht: 'DEV 假資料：表單說明附件預覽', attachmentEn: 'DEV fixture: form description attachment preview', attachmentChs: '' },
  { id: 'form-desc-5', moduleNo: 'SYS', formName: 'frmSystemTable', controlName: 'btnDiffCompare', itemName: 'N/A', descriptionCht: '差異比對', descriptionEn: 'Compare differences', descriptionChs: '差异比对', attachmentCht: '', attachmentEn: '', attachmentChs: '' },
].map(row => ({ ...row }))
const initialTableMap: TableMapRow[] = [
  ['SYS', 'frmSYSModuleBasis', 'frmSYSModuleBasis', 'TBLSYSMODULE'],
  ['SYS', 'frmSYSModuleBasis', 'iugSYSModule', 'TBLSYSMODULE'],
  ['SYS', 'frmSystemFunction', 'frmSystemFunction', 'TBLSYSFUNCTION'],
  ['SYS', 'frmSystemFunction', 'iugSystemFunction', 'TBLSYSFUNCTION'],
  ['SYS', 'frmSystemTable', 'iugTableDesc', 'TBLSYSTABLEDESC'],
  ['SYS', 'frmSystemTable', 'iugFormDesc', 'TBLSYSFORMDESC'],
  ['SYS', 'frmSystemTable', 'iugTableMap', 'TBLSYSTABLEMAP'],
].map(([moduleNo, formName, controlName, tableName], index) => ({ id: `table-map-${index + 1}`, moduleNo: String(moduleNo), formName: String(formName), controlName: String(controlName), tableName: String(tableName) }))

const tableRows = ref<TableDescRow[]>(initialTableDesc.map(row => ({ ...row })))
const formRows = ref<FormDescRow[]>(initialFormDesc.map(row => ({ ...row })))
const mapRows = ref<TableMapRow[]>(initialTableMap.map(row => ({ ...row })))
const tab = ref<Tab>('map')
const notice = ref('DEV 合成中繼資料只存在本頁記憶體；離開頁面會還原。')
const moduleFilter = ref('SYS')
const formFilter = ref('')
const functionFilter = ref('')
const tableFilter = ref('')
const tableSearch = ref('')
const appliedTableSearch = ref('')
const formSearch = ref('')
const mapSearch = ref('')
const activeIds = reactive<Record<Tab, string>>({ map: '', table: '', form: '' })
const selectedIds = reactive<Record<Tab, string[]>>({ map: [], table: [], form: [] })
const editorOpen = ref(false)
const editorKind = ref<EditorKind>('table')
const editMode = ref<Mode>('add')
const editingId = ref('')
const formError = ref('')
const deleteOpen = ref(false)
const exportOpen = ref(false)
const exportKind = ref<'table' | 'form'>('table')
const compareOpen = ref(false)
const checkedMissing = ref<string[]>([])

const tableForm = reactive({ tableName: '', columnName: '', dataType: 0 as 0 | 1, descriptionCht: '', descriptionEn: '', descriptionChs: '' })
const formForm = reactive({ moduleNo: 'SYS', formName: '', controlName: '', itemName: 'N/A', descriptionCht: '', descriptionEn: '', descriptionChs: '', attachLanguage: 'CHT' as 'CHT' | 'EN' | 'CHS', attachmentText: '' })
const mapForm = reactive({ moduleNo: 'SYS', formName: '', controlName: '', tableName: '' })

const selectedFunction = computed(() => formCatalog.find(item => item.functionNo === functionFilter.value))
const visibleTableRows = computed(() => tableRows.value
  .filter(row => !tableFilter.value || row.tableName === tableFilter.value)
  .filter(row => !appliedTableSearch.value || `${row.tableName} ${row.columnName} ${row.descriptionCht} ${row.descriptionEn}`.toLocaleUpperCase().includes(appliedTableSearch.value))
  .sort((a, b) => a.tableName.localeCompare(b.tableName) || a.dataType - b.dataType || a.columnName.localeCompare(b.columnName)))
const visibleFormRows = computed(() => formRows.value
  .filter(row => !moduleFilter.value || row.moduleNo === moduleFilter.value)
  .filter(row => !formFilter.value || row.formName === formFilter.value)
  .filter(row => !formSearch.value.trim() || `${row.formName} ${row.controlName} ${row.itemName} ${row.descriptionCht} ${row.descriptionEn}`.toLocaleUpperCase().includes(formSearch.value.trim().toLocaleUpperCase()))
  .sort((a, b) => a.formName.localeCompare(b.formName) || a.controlName.localeCompare(b.controlName) || a.itemName.localeCompare(b.itemName)))
const visibleMapRows = computed(() => mapRows.value
  .filter(row => !moduleFilter.value || row.moduleNo === moduleFilter.value)
  .filter(row => !formFilter.value || row.formName === formFilter.value)
  .filter(row => !mapSearch.value.trim() || `${row.formName} ${row.controlName} ${row.tableName}`.toLocaleUpperCase().includes(mapSearch.value.trim().toLocaleUpperCase()))
  .sort((a, b) => a.formName.localeCompare(b.formName) || a.controlName.localeCompare(b.controlName)))
const selectedTableRow = computed(() => tableRows.value.find(row => row.id === activeIds.table))
const selectedFormRow = computed(() => formRows.value.find(row => row.id === activeIds.form))
const selectedMapRow = computed(() => mapRows.value.find(row => row.id === activeIds.map))
const attachmentMode = computed(() => formForm.formName.trim().toLocaleUpperCase() === formForm.controlName.trim().toLocaleUpperCase() && formForm.itemName.trim().toLocaleUpperCase() === 'N/A')
const editorTitle = computed(() => ({ add: '新增', edit: '修改', copy: '複製' })[editMode.value] + ({ table: '資料表欄位說明', form: '表單／控制項說明', map: '表單與資料表對應' })[editorKind.value])
const missingControls = computed(() => {
  if (!moduleFilter.value) return []
  return formCatalog.filter(form => form.moduleNo === moduleFilter.value).flatMap(form => form.controls
    .filter(controlName => !mapRows.value.some(row => row.moduleNo === form.moduleNo && row.formName === form.formName && row.controlName.toLocaleUpperCase() === controlName.toLocaleUpperCase()))
    .map(controlName => ({ id: `${form.moduleNo}|${form.formName}|${controlName}`, moduleNo: form.moduleNo, formName: form.formName, controlName })))
})
const exportCount = computed(() => exportKind.value === 'table' ? visibleTableRows.value.length : visibleFormRows.value.length)

watch(moduleFilter, () => {
  if (formFilter.value && !formCatalog.some(row => row.moduleNo === moduleFilter.value && row.formName === formFilter.value)) formFilter.value = ''
  if (functionFilter.value && !formCatalog.some(row => row.moduleNo === moduleFilter.value && row.functionNo === functionFilter.value)) functionFilter.value = ''
  activeIds.map = ''; activeIds.form = ''; selectedIds.map = []; selectedIds.form = []
}, { flush: 'sync' })
watch(formFilter, () => { activeIds.map = ''; activeIds.form = ''; selectedIds.map = []; selectedIds.form = [] }, { flush: 'sync' })
watch([tableFilter, appliedTableSearch], () => { activeIds.table = ''; selectedIds.table = [] }, { flush: 'sync' })
watch(formSearch, () => { activeIds.form = ''; selectedIds.form = [] }, { flush: 'sync' })
watch(mapSearch, () => { activeIds.map = ''; selectedIds.map = [] }, { flush: 'sync' })

function selectRow(kind: Tab, id: string) { activeIds[kind] = id }
function toggleRow(kind: Tab, id: string) {
  activeIds[kind] = id
  selectedIds[kind] = selectedIds[kind].includes(id) ? selectedIds[kind].filter(value => value !== id) : [...selectedIds[kind], id]
}
function currentTargets(kind: Tab) {
  const ids = selectedIds[kind]
  if (kind === 'table') return tableRows.value.filter(row => ids.length ? ids.includes(row.id) : row.id === activeIds.table)
  if (kind === 'form') return formRows.value.filter(row => ids.length ? ids.includes(row.id) : row.id === activeIds.form)
  return mapRows.value.filter(row => ids.length ? ids.includes(row.id) : row.id === activeIds.map)
}
function runFunctionLookup() {
  const match = formCatalog.find(row => row.functionNo === functionFilter.value)
  if (match) formFilter.value = match.formName
}

function openEditor(kind: EditorKind, mode: Mode, row?: TableDescRow | FormDescRow | TableMapRow) {
  editorKind.value = kind; editMode.value = mode; editingId.value = mode === 'edit' ? (row?.id ?? '') : ''; formError.value = ''
  if (kind === 'table') {
    const current = row as TableDescRow | undefined
    tableForm.tableName = current?.tableName ?? (tableFilter.value || 'TBLSYSFUNCTION')
    tableForm.columnName = mode === 'add' ? '' : current?.columnName ?? ''
    tableForm.dataType = current?.dataType ?? 0
    tableForm.descriptionCht = current?.descriptionCht ?? ''; tableForm.descriptionEn = current?.descriptionEn ?? ''; tableForm.descriptionChs = current?.descriptionChs ?? ''
  } else if (kind === 'form') {
    const current = row as FormDescRow | undefined
    const selected = selectedFunction.value
    formForm.moduleNo = current?.moduleNo ?? (moduleFilter.value || 'SYS')
    formForm.formName = current?.formName ?? selected?.formName ?? (formFilter.value || (formCatalog.find(item => item.moduleNo === moduleFilter.value)?.formName ?? ''))
    formForm.controlName = mode === 'add' ? '' : current?.controlName ?? ''
    formForm.itemName = mode === 'add' ? 'N/A' : current?.itemName ?? 'N/A'
    formForm.descriptionCht = current?.descriptionCht ?? ''; formForm.descriptionEn = current?.descriptionEn ?? ''; formForm.descriptionChs = current?.descriptionChs ?? ''
    formForm.attachLanguage = 'CHT'; formForm.attachmentText = current?.attachmentCht ?? ''
  } else {
    const current = row as TableMapRow | undefined
    const selected = selectedFunction.value
    mapForm.moduleNo = current?.moduleNo ?? (moduleFilter.value || 'SYS')
    mapForm.formName = current?.formName ?? selected?.formName ?? (formFilter.value || (formCatalog.find(item => item.moduleNo === moduleFilter.value)?.formName ?? ''))
    mapForm.controlName = mode === 'add' ? '' : current?.controlName ?? ''
    mapForm.tableName = current?.tableName ?? ''
  }
  editorOpen.value = true
}
function openDelete() { if (currentTargets(tab.value).length) deleteOpen.value = true }
function confirmDelete() {
  const targets = currentTargets(tab.value)
  const ids = new Set(targets.map(row => row.id))
  if (tab.value === 'table') tableRows.value = tableRows.value.filter(row => !ids.has(row.id))
  if (tab.value === 'form') formRows.value = formRows.value.filter(row => !ids.has(row.id))
  if (tab.value === 'map') mapRows.value = mapRows.value.filter(row => !ids.has(row.id))
  activeIds[tab.value] = ''; selectedIds[tab.value] = []; deleteOpen.value = false
  notice.value = `已在 DEV 合成資料中刪除 ${targets.length} 筆${tab.value === 'table' ? '欄位說明' : tab.value === 'form' ? '表單說明' : '資料表對應'}。`
}
function nowId(prefix: string) { return `${prefix}-${Date.now()}-${++nextId}` }

function saveEditor(closeAfterSave: boolean) {
  if (editorKind.value === 'table') {
    const tableName = tableForm.tableName.trim().toLocaleUpperCase(); const columnName = tableForm.columnName.trim().toLocaleUpperCase()
    if (!tableName || !knownTables.includes(tableName)) { formError.value = '請選擇 DEV 資料字典中的 TableName。'; return }
    if (!columnName) { formError.value = 'ColumnName 為必填。'; return }
    if (tableForm.dataType === 1 && tableName !== columnName) { formError.value = 'For Table 的 TableName 必須等於 ColumnName。'; return }
    if (tableForm.dataType === 0 && tableName === columnName) { formError.value = 'For Schema 的 TableName 與 ColumnName 必須不同。'; return }
    const duplicate = tableRows.value.some(row => row.tableName === tableName && row.columnName === columnName && row.id !== editingId.value)
    if (duplicate) { formError.value = '相同 TableName／ColumnName 已存在。'; return }
    const value: TableDescRow = { id: editingId.value || nowId('table-desc'), tableName, columnName, dataType: tableForm.dataType, descriptionCht: tableForm.descriptionCht, descriptionEn: tableForm.descriptionEn, descriptionChs: tableForm.descriptionChs }
    if (editMode.value === 'edit') tableRows.value = tableRows.value.map(row => row.id === editingId.value ? value : row)
    else tableRows.value = [...tableRows.value, value]
    tableFilter.value = tableName; activeIds.table = value.id
    notice.value = `${tableName}.${columnName} 已在 DEV 合成資料中${editMode.value === 'edit' ? '更新' : '新增'}。`
  } else if (editorKind.value === 'form') {
    const moduleNo = formForm.moduleNo.trim().toLocaleUpperCase(); const formName = formForm.formName.trim().toLocaleUpperCase(); const controlName = formForm.controlName.trim().toLocaleUpperCase(); const itemName = formForm.itemName.trim().toLocaleUpperCase() || 'N/A'
    if (!moduleNo || !formName || !controlName || !itemName) { formError.value = 'ModuleNo、FormName、ControlName、ItemName 皆為必填。'; return }
    if (!formName.startsWith('FRM')) { formError.value = 'FormName 必須以 FRM 開頭。'; return }
    const duplicate = formRows.value.some(row => row.moduleNo === moduleNo && row.formName === formName && row.controlName === controlName && row.itemName === itemName && row.id !== editingId.value)
    if (duplicate) { formError.value = '相同 ModuleNo／FormName／ControlName／ItemName 已存在。'; return }
    const current = formRows.value.find(row => row.id === editingId.value)
    const value: FormDescRow = {
      id: editingId.value || nowId('form-desc'), moduleNo, formName, controlName, itemName,
      descriptionCht: attachmentMode.value ? current?.descriptionCht ?? '' : formForm.descriptionCht,
      descriptionEn: attachmentMode.value ? current?.descriptionEn ?? '' : formForm.descriptionEn,
      descriptionChs: attachmentMode.value ? current?.descriptionChs ?? '' : formForm.descriptionChs,
      attachmentCht: current?.attachmentCht ?? '', attachmentEn: current?.attachmentEn ?? '', attachmentChs: current?.attachmentChs ?? '',
    }
    if (attachmentMode.value) {
      if (!formForm.attachmentText.trim() && editMode.value !== 'edit') { formError.value = '新增附件內容不可空白。'; return }
      if (formForm.attachLanguage === 'CHT') value.attachmentCht = formForm.attachmentText
      if (formForm.attachLanguage === 'EN') value.attachmentEn = formForm.attachmentText
      if (formForm.attachLanguage === 'CHS') value.attachmentChs = formForm.attachmentText
    }
    if (editMode.value === 'edit') formRows.value = formRows.value.map(row => row.id === editingId.value ? value : row)
    else formRows.value = [...formRows.value, value]
    moduleFilter.value = moduleNo; formFilter.value = formName; activeIds.form = value.id
    notice.value = `${formName}／${controlName} 已在 DEV 合成資料中${editMode.value === 'edit' ? '更新' : '新增'}。`
  } else {
    const moduleNo = mapForm.moduleNo.trim().toLocaleUpperCase(); const formName = mapForm.formName.trim().toLocaleUpperCase(); const controlName = mapForm.controlName.trim().toLocaleUpperCase(); const tableName = mapForm.tableName.trim().toLocaleUpperCase()
    if (!moduleNo || !formName || !controlName) { formError.value = 'ModuleNo、FormName、ControlName 為必填。'; return }
    if (tableName && !knownTables.includes(tableName)) { formError.value = 'TableName 必須來自 DEV 資料字典，或留空表示尚未指定。'; return }
    const duplicate = mapRows.value.some(row => row.moduleNo === moduleNo && row.formName === formName && row.controlName === controlName && row.id !== editingId.value)
    if (duplicate) { formError.value = '相同 ModuleNo／FormName／ControlName 對應已存在。'; return }
    const value: TableMapRow = { id: editingId.value || nowId('table-map'), moduleNo, formName, controlName, tableName }
    if (editMode.value === 'edit') mapRows.value = mapRows.value.map(row => row.id === editingId.value ? value : row)
    else mapRows.value = [...mapRows.value, value]
    moduleFilter.value = moduleNo; formFilter.value = formName; activeIds.map = value.id
    notice.value = `${formName}.${controlName} 對應已在 DEV 合成資料中${editMode.value === 'edit' ? '更新' : '新增'}。`
  }
  formError.value = ''
  if (closeAfterSave) editorOpen.value = false
}

function selectFunction() { if (selectedFunction.value) formFilter.value = selectedFunction.value.formName }
function runTableSearch() { appliedTableSearch.value = tableSearch.value.trim().toLocaleUpperCase() }
function changeAttachLanguage(event: Event) {
  formForm.attachLanguage = (event.target as HTMLSelectElement).value as 'CHT' | 'EN' | 'CHS'
  const current = formRows.value.find(row => row.id === editingId.value)
  formForm.attachmentText = current ? ({ CHT: current.attachmentCht, EN: current.attachmentEn, CHS: current.attachmentChs })[formForm.attachLanguage] : ''
}
function openCompare() { checkedMissing.value = []; compareOpen.value = true }
function toggleMissing(id: string) { checkedMissing.value = checkedMissing.value.includes(id) ? checkedMissing.value.filter(value => value !== id) : [...checkedMissing.value, id] }
function selectAllMissing(checked: boolean) { checkedMissing.value = checked ? missingControls.value.map(row => row.id) : [] }
function onSelectAllMissing(event: Event) { selectAllMissing((event.target as HTMLInputElement).checked) }
function addMissingMappings() {
  const selected = missingControls.value.filter(row => checkedMissing.value.includes(row.id))
  const newRows = selected.map(row => ({ id: nowId('table-map'), moduleNo: row.moduleNo, formName: row.formName, controlName: row.controlName, tableName: '' }))
  mapRows.value = [...mapRows.value, ...newRows]
  compareOpen.value = false; checkedMissing.value = []; activeIds.map = newRows[0]?.id ?? ''
  notice.value = `已把 ${newRows.length} 個未對應的 DEV 合成控制項加入 TableMap；TableName 留空待設定。`
}
function openExport(kind: 'table' | 'form') { exportKind.value = kind; exportOpen.value = true }
function resetPreview() {
  tableRows.value = initialTableDesc.map(row => ({ ...row })); formRows.value = initialFormDesc.map(row => ({ ...row })); mapRows.value = initialTableMap.map(row => ({ ...row }))
  moduleFilter.value = 'SYS'; formFilter.value = ''; functionFilter.value = ''; tableFilter.value = ''; tableSearch.value = ''; appliedTableSearch.value = ''; formSearch.value = ''; mapSearch.value = ''
  activeIds.map = ''; activeIds.table = ''; activeIds.form = ''; selectedIds.map = []; selectedIds.table = []; selectedIds.form = []
  notice.value = '已還原 DEV 合成資料。'
}
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  editorOpen.value = false; deleteOpen.value = false; exportOpen.value = false; compareOpen.value = false
  tableRows.value = initialTableDesc.map((row) => ({ ...row })); formRows.value = initialFormDesc.map((row) => ({ ...row })); mapRows.value = initialTableMap.map((row) => ({ ...row })); nextId = 0
  tab.value = 'map'; moduleFilter.value = 'SYS'; formFilter.value = ''; functionFilter.value = ''; tableFilter.value = ''
  tableSearch.value = ''; appliedTableSearch.value = ''; formSearch.value = ''; mapSearch.value = ''
  Object.assign(activeIds, { map: '', table: '', form: '' }); Object.assign(selectedIds, { map: [], table: [], form: [] })
  editorKind.value = 'table'; editMode.value = 'add'; editingId.value = ''; formError.value = ''; exportKind.value = 'table'; checkedMissing.value = []
  Object.assign(tableForm, { tableName: '', columnName: '', dataType: 0, descriptionCht: '', descriptionEn: '', descriptionChs: '' })
  Object.assign(formForm, { moduleNo: 'SYS', formName: '', controlName: '', itemName: 'N/A', descriptionCht: '', descriptionEn: '', descriptionChs: '', attachLanguage: 'CHT', attachmentText: '' })
  Object.assign(mapForm, { moduleNo: 'SYS', formName: '', controlName: '', tableName: '' })
  notice.value = 'DEV 合成中繼資料只存在本頁記憶體；離開頁面會還原。'
}, { flush: 'sync' })
</script>

<template>
  <section class="system-table-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-heading">
      <div><div class="eyebrow">SYS / SYSTEM TABLE / SS103</div><h1>系統資料表</h1><p>維護資料表欄位說明、表單欄位說明與 Form Control 對應。</p></div>
      <div class="heading-actions"><span class="dev-pill">DEV 合成資料</span><button class="quiet-button" type="button" @click="emit('close')">關閉</button></div>
    </header>
    <section class="work-card">
      <nav class="tabs" aria-label="系統資料表功能">
        <button type="button" :class="{ active: tab === 'map' }" @click="tab = 'map'">TableMap</button>
        <button type="button" :class="{ active: tab === 'table' }" @click="tab = 'table'">TableDesc</button>
        <button type="button" :class="{ active: tab === 'form' }" @click="tab = 'form'">FormDesc</button>
      </nav>

      <section v-if="tab === 'map'" class="tab-panel">
        <div class="toolbar">
          <label class="filter-field">ModuleNo<select v-model="moduleFilter" class="text-input"><option v-for="value in moduleOptions" :key="value" :value="value">{{ value }}</option></select></label>
          <label class="filter-field">FunctionNo<select v-model="functionFilter" class="text-input" @change="selectFunction"><option value="">直接選 Form</option><option v-for="entry in formCatalog.filter(item => item.moduleNo === moduleFilter)" :key="entry.functionNo" :value="entry.functionNo">{{ entry.functionNo }} — {{ entry.functionName }}</option></select></label>
          <label class="filter-field">FormName<select v-model="formFilter" class="text-input"><option value="">本模組全部 Form</option><option v-for="entry in formCatalog.filter(item => item.moduleNo === moduleFilter)" :key="entry.formName" :value="entry.formName">{{ entry.formName }}</option></select></label>
          <label class="search-field">Control／Table<input v-model="mapSearch" class="text-input" type="search" placeholder="搜尋對應內容"></label>
        </div>
        <div class="toolbar action-toolbar">
          <span class="result-count">{{ visibleMapRows.length }} 筆對應・選取 {{ selectedIds.map.length }} 筆</span>
          <div class="actions"><button class="secondary-button" type="button" @click="openCompare">Diff Compare</button><button class="primary-button" type="button" @click="openEditor('map', 'add')">Add</button><button class="secondary-button" type="button" :disabled="!selectedMapRow" @click="openEditor('map', 'edit', selectedMapRow)">Edit</button><button class="secondary-button" type="button" :disabled="!selectedMapRow" @click="openEditor('map', 'copy', selectedMapRow)">Copy</button><button class="danger-button" type="button" :disabled="!currentTargets('map').length" @click="openDelete">Delete</button></div>
        </div>
        <div class="table-wrap"><table><thead><tr><th class="check-col"></th><th>ModuleNo</th><th>FormName</th><th>ControlName</th><th>TableName</th></tr></thead><tbody>
          <tr v-for="row in visibleMapRows" :key="row.id" :class="{ active: activeIds.map === row.id }" @click="selectRow('map', row.id)"><td class="check-col"><input :checked="selectedIds.map.includes(row.id)" type="checkbox" :aria-label="`選取 ${row.formName}.${row.controlName}`" @click.stop="toggleRow('map', row.id)"></td><td>{{ row.moduleNo }}</td><td class="mono">{{ row.formName }}</td><td class="mono">{{ row.controlName }}</td><td class="mono">{{ row.tableName || '尚未指定' }}</td></tr>
          <tr v-if="!visibleMapRows.length"><td colspan="5" class="empty-state">沒有符合的 TableMap 對應。</td></tr>
        </tbody></table></div>
        <div class="scope-note"><b>來源行為</b> 新增／複製可先建立空 TableName 對應；Edit 只改 TableName。Diff Compare 會列出模組 Form 中尚未登記的表單／Grid／Tree／Tab 控制項。</div>
      </section>

      <section v-else-if="tab === 'table'" class="tab-panel">
        <div class="toolbar">
          <label class="filter-field">TableName<select v-model="tableFilter" class="text-input"><option value="">全部 DEV 表格</option><option v-for="value in knownTables" :key="value" :value="value">{{ value }}</option></select></label>
          <form class="search-field" @submit.prevent="runTableSearch"><label for="table-search">資料表查詢</label><div class="search-row"><input id="table-search" v-model="tableSearch" class="text-input" type="search" placeholder="輸入 TableName 或欄位"><button class="secondary-button" type="submit">查詢</button></div></form>
        </div>
        <div class="toolbar action-toolbar"><span class="result-count">{{ visibleTableRows.length }} 筆欄位說明・選取 {{ selectedIds.table.length }} 筆</span><div class="actions"><button class="secondary-button" type="button" @click="openExport('table')">Export Word（DEV 預覽）</button><button class="primary-button" type="button" @click="openEditor('table', 'add')">Add</button><button class="secondary-button" type="button" :disabled="!selectedTableRow" @click="openEditor('table', 'edit', selectedTableRow)">Edit</button><button class="secondary-button" type="button" :disabled="!selectedTableRow" @click="openEditor('table', 'copy', selectedTableRow)">Copy</button><button class="danger-button" type="button" :disabled="!currentTargets('table').length" @click="openDelete">Delete</button></div></div>
        <div class="table-wrap"><table><thead><tr><th class="check-col"></th><th>TableName</th><th>ColumnName</th><th>DataType</th><th>繁體中文</th><th>English</th><th>简体中文</th></tr></thead><tbody>
          <tr v-for="row in visibleTableRows" :key="row.id" :class="{ active: activeIds.table === row.id }" @click="selectRow('table', row.id)"><td class="check-col"><input :checked="selectedIds.table.includes(row.id)" type="checkbox" :aria-label="`選取 ${row.tableName}.${row.columnName}`" @click.stop="toggleRow('table', row.id)"></td><td class="mono">{{ row.tableName }}</td><td class="mono">{{ row.columnName }}</td><td>{{ row.dataType === 1 ? 'For Table' : 'For Schema' }}</td><td>{{ row.descriptionCht || '—' }}</td><td>{{ row.descriptionEn || '—' }}</td><td>{{ row.descriptionChs || '—' }}</td></tr>
          <tr v-if="!visibleTableRows.length"><td colspan="7" class="empty-state">沒有符合的 TableDesc 說明。</td></tr>
        </tbody></table></div>
        <div class="scope-note"><b>來源行為</b> TableDesc 以資料庫實際 TableName 為查詢清單；For Schema 與 For Table 是說明範圍代碼，不是實際 DB 欄位型別。</div>
      </section>

      <section v-else class="tab-panel">
        <div class="toolbar">
          <label class="filter-field">ModuleNo<select v-model="moduleFilter" class="text-input"><option v-for="value in moduleOptions" :key="value" :value="value">{{ value }}</option></select></label>
          <label class="filter-field">FunctionNo<select v-model="functionFilter" class="text-input" @change="selectFunction"><option value="">選擇 Form</option><option v-for="entry in formCatalog.filter(item => item.moduleNo === moduleFilter)" :key="entry.functionNo" :value="entry.functionNo">{{ entry.functionNo }} — {{ entry.functionName }}</option></select></label>
          <label class="filter-field">FormName<select v-model="formFilter" class="text-input"><option value="">本模組全部 Form</option><option v-for="entry in formCatalog.filter(item => item.moduleNo === moduleFilter)" :key="entry.formName" :value="entry.formName">{{ entry.formName }}</option></select></label>
          <label class="search-field">Control／Item<input v-model="formSearch" class="text-input" type="search" placeholder="搜尋控制項、項目或說明"></label>
        </div>
        <div class="toolbar action-toolbar"><span class="result-count">{{ visibleFormRows.length }} 筆說明・選取 {{ selectedIds.form.length }} 筆</span><div class="actions"><button class="secondary-button" type="button" @click="openExport('form')">Export Word（DEV 預覽）</button><button class="primary-button" type="button" @click="openEditor('form', 'add')">Add</button><button class="secondary-button" type="button" :disabled="!selectedFormRow" @click="openEditor('form', 'edit', selectedFormRow)">Edit</button><button class="secondary-button" type="button" :disabled="!selectedFormRow || selectedFormRow.formName === selectedFormRow.controlName" @click="openEditor('form', 'copy', selectedFormRow)">Copy</button><button class="danger-button" type="button" :disabled="!currentTargets('form').length" @click="openDelete">Delete</button></div></div>
        <div class="table-wrap"><table><thead><tr><th class="check-col"></th><th>ModuleNo</th><th>FormName</th><th>ControlName</th><th>ItemName</th><th>繁體中文</th><th>English</th><th>简体中文</th><th>附件</th></tr></thead><tbody>
          <tr v-for="row in visibleFormRows" :key="row.id" :class="{ active: activeIds.form === row.id }" @click="selectRow('form', row.id)"><td class="check-col"><input :checked="selectedIds.form.includes(row.id)" type="checkbox" :aria-label="`選取 ${row.formName}.${row.controlName}`" @click.stop="toggleRow('form', row.id)"></td><td>{{ row.moduleNo }}</td><td class="mono">{{ row.formName }}</td><td class="mono">{{ row.controlName }}</td><td>{{ row.itemName }}</td><td>{{ row.descriptionCht || '—' }}</td><td>{{ row.descriptionEn || '—' }}</td><td>{{ row.descriptionChs || '—' }}</td><td>{{ [row.attachmentCht, row.attachmentEn, row.attachmentChs].filter(Boolean).length ? '有' : '—' }}</td></tr>
          <tr v-if="!visibleFormRows.length"><td colspan="9" class="empty-state">沒有符合的 FormDesc 說明。</td></tr>
        </tbody></table></div>
        <div class="scope-note"><b>來源行為</b> FormDesc 以 ModuleNo／FormName／ControlName／ItemName 為鍵；FormName=ControlName 且 ItemName=N/A 代表多語系附件紀錄。舊版附件是壓縮 RTF BLOB。</div>
      </section>

      <div class="feedback" role="status">{{ notice }}</div>
      <div class="footer-actions"><button class="quiet-button" type="button" @click="resetPreview">還原 DEV 假資料</button><span>本頁不載入 Oracle metadata、不執行 WinForms Assembly、不寫入資料庫。</span></div>
    </section>

    <div v-if="editorOpen" class="modal-backdrop" @click.self="editorOpen = false">
      <section class="dialog editor-dialog" role="dialog" aria-modal="true" aria-labelledby="ss103-editor-title">
        <header class="dialog-heading"><div><span class="section-kicker">SYSTEM TABLE DATA</span><h2 id="ss103-editor-title">{{ editorTitle }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="editorOpen = false">×</button></header>
        <div v-if="editorKind === 'table'" class="form-grid">
          <label class="field-label">TableName<select v-model="tableForm.tableName" class="text-input" :disabled="editMode !== 'add'"><option v-for="value in knownTables" :key="value" :value="value">{{ value }}</option></select></label>
          <label class="field-label">ColumnName<input v-model="tableForm.columnName" class="text-input" :readonly="editMode === 'edit'"></label>
          <label class="field-label">DataType<select v-model.number="tableForm.dataType" class="text-input" :disabled="editMode === 'edit'"><option :value="0">For Schema</option><option :value="1">For Table</option></select></label>
          <label class="field-label">繁體中文<input v-model="tableForm.descriptionCht" class="text-input"></label><label class="field-label">English<input v-model="tableForm.descriptionEn" class="text-input"></label><label class="field-label">简体中文<input v-model="tableForm.descriptionChs" class="text-input"></label>
        </div>
        <div v-else-if="editorKind === 'map'" class="form-grid">
          <label class="field-label">ModuleNo<select v-model="mapForm.moduleNo" class="text-input" disabled><option v-for="value in moduleOptions" :key="value" :value="value">{{ value }}</option></select></label>
          <label class="field-label">FormName<select v-model="mapForm.formName" class="text-input" :disabled="editMode !== 'add'"><option v-for="entry in formCatalog.filter(item => item.moduleNo === mapForm.moduleNo)" :key="entry.formName" :value="entry.formName">{{ entry.formName }}</option></select></label>
          <label class="field-label">ControlName<input v-model="mapForm.controlName" class="text-input" :readonly="editMode === 'edit'"></label>
          <label class="field-label">TableName<select v-model="mapForm.tableName" class="text-input"><option value="">未指定</option><option v-for="value in knownTables" :key="value" :value="value">{{ value }}</option></select></label>
        </div>
        <div v-else class="form-grid">
          <label class="field-label">ModuleNo<select v-model="formForm.moduleNo" class="text-input" disabled><option v-for="value in moduleOptions" :key="value" :value="value">{{ value }}</option></select></label>
          <label class="field-label">FormName<select v-model="formForm.formName" class="text-input" :disabled="editMode !== 'add'"><option v-for="entry in formCatalog.filter(item => item.moduleNo === formForm.moduleNo)" :key="entry.formName" :value="entry.formName">{{ entry.formName }}</option></select></label>
          <label class="field-label">ControlName<input v-model="formForm.controlName" class="text-input" :readonly="editMode === 'edit'"></label>
          <label class="field-label">ItemName<input v-model="formForm.itemName" class="text-input" :readonly="editMode === 'edit'"></label>
          <template v-if="attachmentMode">
            <label class="field-label">附件語系<select :value="formForm.attachLanguage" class="text-input" @change="changeAttachLanguage"><option value="CHT">繁體中文</option><option value="EN">English</option><option value="CHS">简体中文</option></select></label>
            <label class="field-label full-width">附件內容（DEV 預覽）<textarea v-model="formForm.attachmentText" class="text-input textarea" rows="6"></textarea></label>
            <p class="form-hint full-width">正式附件為 ZIP 壓縮後的 RTF BLOB；本頁僅保留純文字預覽。</p>
          </template>
          <template v-else><label class="field-label">繁體中文<input v-model="formForm.descriptionCht" class="text-input"></label><label class="field-label">English<input v-model="formForm.descriptionEn" class="text-input"></label><label class="field-label">简体中文<input v-model="formForm.descriptionChs" class="text-input"></label></template>
        </div>
        <p v-if="formError" class="form-error" role="alert">{{ formError }}</p>
        <p v-else-if="editorKind !== 'form' || !attachmentMode" class="form-hint">儲存只改本頁 DEV fixture；不呼叫 Service 或資料庫。</p>
        <footer class="dialog-actions"><button class="quiet-button" type="button" @click="editorOpen = false">取消</button><button class="secondary-button" type="button" @click="saveEditor(false)">套用</button><button class="primary-button" type="button" @click="saveEditor(true)">確認</button></footer>
      </section>
    </div>

    <div v-if="deleteOpen" class="modal-backdrop" @click.self="deleteOpen = false"><section class="dialog" role="dialog" aria-modal="true"><span class="section-kicker">DELETE METADATA</span><h2>確認刪除 {{ currentTargets(tab).length }} 筆資料？</h2><p class="form-hint">只會移除 DEV 合成資料，沒有正式資料庫寫入。</p><footer class="dialog-actions"><button class="quiet-button" type="button" @click="deleteOpen = false">取消</button><button class="danger-button" type="button" @click="confirmDelete">確認刪除</button></footer></section></div>

    <div v-if="compareOpen" class="modal-backdrop" @click.self="compareOpen = false"><section class="dialog compare-dialog" role="dialog" aria-modal="true"><span class="section-kicker">TABLEMAP DIFF</span><h2>尚未對應的 Form Control</h2><p class="form-hint">依目前載入的 DEV 表單／控制項 fixture 比對本機 TableMap。</p><label class="select-all"><input type="checkbox" :checked="missingControls.length > 0 && checkedMissing.length === missingControls.length" @change="onSelectAllMissing"> 全選 {{ missingControls.length }} 筆</label><div class="missing-list"><label v-for="row in missingControls" :key="row.id"><input :checked="checkedMissing.includes(row.id)" type="checkbox" @change="toggleMissing(row.id)"><span>{{ row.moduleNo }} / {{ row.formName }} / {{ row.controlName }}</span></label><p v-if="!missingControls.length" class="empty-state">目前 fixture 沒有差異。</p></div><p class="form-hint">加入後 TableName 留空，需再用 Edit 指定資料表。</p><footer class="dialog-actions"><button class="quiet-button" type="button" @click="compareOpen = false">關閉</button><button class="primary-button" type="button" :disabled="!checkedMissing.length" @click="addMissingMappings">新增所選對應</button></footer></section></div>

    <div v-if="exportOpen" class="modal-backdrop" @click.self="exportOpen = false"><section class="dialog" role="dialog" aria-modal="true"><span class="section-kicker">WORD EXPORT</span><h2>{{ exportKind === 'table' ? '資料表規格匯出' : '表單說明匯出' }}預覽</h2><p class="form-hint">舊 WinForms 使用 Microsoft Word COM 產生文件；DEV 只呈現資料範圍，不啟動 Word。</p><div class="export-summary"><b>預覽範圍</b><span>{{ exportKind === 'table' ? tableFilter || '目前符合條件的資料表欄位' : `${moduleFilter} / ${formFilter || '本模組全部 Form'}` }}</span><b>資料筆數</b><span>{{ exportCount }}</span><b>語系</b><span>繁體中文、English、简体中文</span><b>狀態</b><span>DEV 預覽，未產生檔案</span></div><footer class="dialog-actions"><button class="quiet-button" type="button" @click="exportOpen = false">關閉</button></footer></section></div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </section>
</template>

<style scoped>
.system-table-page { min-height: 100%; padding: 28px clamp(18px, 3vw, 42px) 40px; color: #25384c; background: #f4f7fb; }
.page-heading, .heading-actions, .toolbar, .actions, .dialog-heading, .dialog-actions, .footer-actions { display: flex; align-items: center; justify-content: space-between; gap: 12px; }
.page-heading { margin-bottom: 20px; }.eyebrow, .section-kicker { color: #5b748d; font-size: 11px; font-weight: 800; letter-spacing: .12em; }
h1, h2, p { margin: 0; }h1 { margin-top: 7px; font-size: clamp(24px, 3vw, 32px); }h2 { margin-top: 5px; font-size: 19px; }.page-heading p { margin-top: 7px; color: #738396; }
.dev-pill { padding: 6px 10px; border-radius: 999px; color: #22664c; background: #e4f4eb; font-size: 12px; font-weight: 700; }
.quiet-button, .secondary-button, .primary-button, .danger-button, .icon-button { border: 1px solid #cbd6e2; border-radius: 8px; padding: 9px 13px; color: #36506a; background: white; font: inherit; cursor: pointer; white-space: nowrap; }.primary-button { border-color: #22699f; color: white; background: #22699f; }.danger-button { border-color: #edcfcd; color: #9d3834; background: #fff8f7; }button:disabled { opacity: .48; cursor: default; }
.work-card { overflow: hidden; border: 1px solid #dce5ef; border-radius: 14px; padding: 0 22px 18px; background: white; box-shadow: 0 8px 24px #2132470a; }.tabs { display: flex; gap: 4px; margin: 0 -22px 18px; padding: 9px 18px 0; border-bottom: 1px solid #dce5ef; }.tabs button { border: 0; border-bottom: 3px solid transparent; padding: 12px 15px; color: #738396; background: transparent; font: inherit; cursor: pointer; }.tabs button.active { border-bottom-color: #22699f; color: #225e8d; font-weight: 700; }
.tab-panel { min-height: 420px; }.toolbar { align-items: flex-end; flex-wrap: wrap; }.filter-field, .search-field, .field-label { display: grid; gap: 7px; color: #50667d; font-size: 12px; font-weight: 700; }.filter-field { min-width: 145px; }.search-field { flex: 1 1 230px; }.search-row { display: flex; gap: 8px; }.text-input { width: 100%; min-width: 0; box-sizing: border-box; border: 1px solid #cbd6e2; border-radius: 7px; padding: 9px 10px; color: #263d54; background: white; font: inherit; }.action-toolbar { margin: 16px 0 10px; }.actions { justify-content: flex-end; flex-wrap: wrap; }.result-count { color: #708196; font-size: 12px; }
.table-wrap { overflow: auto; max-height: 60vh; border: 1px solid #dce5ef; border-radius: 9px; }table { width: 100%; min-width: 900px; border-collapse: collapse; font-size: 12px; }th, td { padding: 10px 11px; border-bottom: 1px solid #e8eef4; text-align: left; white-space: nowrap; }th { position: sticky; top: 0; color: #526b84; background: #f7f9fc; font-size: 11px; }tbody tr { cursor: pointer; }tbody tr:hover { background: #f5f9fd; }tbody tr.active { background: #e8f3fb; }tbody tr:last-child td { border-bottom: 0; }.check-col { width: 34px; text-align: center; }.mono { font-family: Consolas, 'SFMono-Regular', monospace; }.empty-state { padding: 32px; color: #8291a1; text-align: center; }
.scope-note { margin-top: 11px; color: #748497; font-size: 11px; line-height: 1.65; }.feedback { margin-top: 14px; padding: 10px 12px; border-radius: 7px; color: #285e4a; background: #edf7f1; font-size: 12px; }.footer-actions { margin-top: 12px; color: #7b8997; font-size: 11px; }.footer-actions span { text-align: right; }
.modal-backdrop { position: fixed; z-index: 3000; inset: 0; display: grid; place-items: center; padding: 20px; background: #17283b66; }.dialog { width: min(560px, 100%); max-height: min(88vh, 780px); overflow: auto; border: 1px solid #dbe4ed; border-radius: 14px; padding: 22px; background: white; box-shadow: 0 24px 75px #14273b33; }.editor-dialog { width: min(760px, 100%); }.dialog-heading { margin-bottom: 20px; }.icon-button { padding: 3px 10px; font-size: 22px; }.form-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 14px; }.full-width { grid-column: 1 / -1; }.textarea { resize: vertical; }.form-error { margin-top: 14px; color: #a33732; font-size: 12px; }.form-hint { margin-top: 10px; color: #748497; font-size: 12px; line-height: 1.6; }.dialog-actions { justify-content: flex-end; margin-top: 20px; }.select-all { display: flex; align-items: center; gap: 8px; margin-top: 14px; color: #526b84; font-size: 12px; }.missing-list { max-height: 48vh; overflow: auto; margin-top: 9px; border: 1px solid #e2e9f0; border-radius: 8px; }.missing-list label { display: flex; gap: 9px; padding: 9px 11px; border-bottom: 1px solid #edf1f5; font: 12px Consolas, monospace; }.export-summary { display: grid; grid-template-columns: 120px 1fr; gap: 10px; margin-top: 16px; padding: 13px; border-radius: 8px; background: #f5f8fb; font-size: 12px; }.export-summary b { color: #526b84; }
@media (max-width: 760px) { .page-heading, .footer-actions { align-items: flex-start; flex-direction: column; }.work-card { padding-right: 14px; padding-left: 14px; }.tabs { margin-right: -14px; margin-left: -14px; overflow-x: auto; }.tabs button { padding-right: 11px; padding-left: 11px; }.form-grid { grid-template-columns: 1fr; }.full-width { grid-column: auto; }.actions { justify-content: flex-start; }.footer-actions span { text-align: left; } }
</style>
