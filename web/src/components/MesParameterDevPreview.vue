<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type ParameterClass = 0 | 1
type ParameterType = 0 | 1 | 2
type Parameter = {
  parameterNo: string; parameterName: string; parameterClass: ParameterClass; parameterType: ParameterType
  tableName: string; fieldName: string; condition: string; functionName: string; description: string
  showName: string; issueState: IssueState; creator: string; createDate: string; reviser: string
  reviseDate: string; dataStamp: number; fixtureApprovalWorkflow: boolean
}
type SqlCommand = { id: string; fieldName: string; sql: string }
type ParameterForm = Pick<Parameter, 'parameterNo' | 'parameterName' | 'parameterClass' | 'parameterType' | 'tableName' | 'fieldName' | 'condition' | 'functionName' | 'description' | 'showName'>

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const statusLabels: Record<IssueState, string> = { 2: 'Active', 1: 'Pending', 0: 'Unfrozen', '-1': 'Unused' }
const typeLabels: Record<ParameterType, string> = { 0: 'Table', 1: 'Function', 2: 'None' }
const classLabels: Record<ParameterClass, string> = { 0: 'MES', 1: 'SPC' }
const nowLabel = () => new Date().toLocaleString('zh-TW', { hour12: false })

const parameters = ref<Parameter[]>([
  { parameterNo: 'LOT_TYPE', parameterName: '工單類型', parameterClass: 0, parameterType: 0, tableName: 'DEMO_LOT_TYPE', fieldName: 'LotType', condition: 'Enabled = 1', functionName: '', description: 'DEV 選項示例', showName: '', issueState: 0, creator: 'DEV01', createDate: '2026-11-26 09:15', reviser: 'DEV01', reviseDate: '2026-11-27 14:20', dataStamp: 3, fixtureApprovalWorkflow: false },
  { parameterNo: 'PRODUCT_CODE', parameterName: '產品編號', parameterClass: 0, parameterType: 0, tableName: 'DEMO_PRODUCT', fieldName: 'ProductNo', condition: 'Active = 1', functionName: '', description: 'DEV 選項示例', showName: '', issueState: 2, creator: 'DEV02', createDate: '2026-10-18 10:00', reviser: 'DEV02', reviseDate: '2026-10-19 11:30', dataStamp: 7, fixtureApprovalWorkflow: false },
  { parameterNo: 'SPC_DEFECT_CODE', parameterName: '缺點代碼', parameterClass: 1, parameterType: 0, tableName: 'DEMO_SPC_DEFECT', fieldName: 'DefectCode', condition: 'ValidFlag = 1', functionName: '', description: 'SPC 欄位選項範例', showName: 'DefectName,DefectGroup', issueState: 0, creator: 'DEV01', createDate: '2026-11-22 08:40', reviser: 'DEV01', reviseDate: '2026-11-22 08:40', dataStamp: 1, fixtureApprovalWorkflow: true },
  { parameterNo: 'SPC_SHIFT', parameterName: '檢驗班別', parameterClass: 1, parameterType: 0, tableName: 'DEMO_SHIFT', fieldName: 'ShiftNo', condition: '', functionName: '', description: 'SPC 班別範例', showName: '', issueState: 2, creator: 'DEV03', createDate: '2026-09-02 16:10', reviser: 'DEV04', reviseDate: '2026-09-04 09:00', dataStamp: 4, fixtureApprovalWorkflow: false },
  { parameterNo: 'SPC_MEASURE_VALUE', parameterName: '量測值', parameterClass: 1, parameterType: 1, tableName: '', fieldName: '', condition: '', functionName: 'DEMO_MEASURE_VALUE', description: '函式型參數示例', showName: '', issueState: 0, creator: 'DEV02', createDate: '2026-11-28 13:05', reviser: 'DEV02', reviseDate: '2026-11-28 13:05', dataStamp: 1, fixtureApprovalWorkflow: false },
  { parameterNo: 'SPC_OPTIONAL_NOTE', parameterName: '選填備註', parameterClass: 1, parameterType: 2, tableName: '', fieldName: '', condition: '', functionName: '', description: 'SPC 可使用 None 類型', showName: '', issueState: -1, creator: 'DEV01', createDate: '2026-08-01 12:00', reviser: 'DEV01', reviseDate: '2026-08-02 12:00', dataStamp: 2, fixtureApprovalWorkflow: false },
  { parameterNo: 'MES_APPROVAL_DEMO', parameterName: '核准流程示範', parameterClass: 0, parameterType: 0, tableName: 'DEMO_APPROVAL', fieldName: 'Code', condition: '', functionName: '', description: '送簽核路徑示意', showName: '', issueState: 1, creator: 'DEV05', createDate: '2026-11-29 10:10', reviser: 'DEV05', reviseDate: '2026-11-29 10:10', dataStamp: 2, fixtureApprovalWorkflow: true },
])

const selectedNo = ref('LOT_TYPE')
const selectedNos = ref<string[]>(['LOT_TYPE'])
const searchNo = ref('')
const stateFilter = ref<IssueState>(0)
const notice = ref('僅載入合成 DEV 資料；所有維護、核准、資料來源測試與檢視均在本頁模擬。')
const audit = ref<string[]>([])
const formOpen = ref(false)
const formMode = ref<'add' | 'edit' | 'copy'>('add')
const editingNo = ref('')
const formError = ref('')
const form = reactive<ParameterForm>({ parameterNo: '', parameterName: '', parameterClass: 0, parameterType: 0, tableName: '', fieldName: '', condition: '', functionName: '', description: '', showName: '' })
const showNameEnabled = ref(false)
const functionOptions = ['DEMO_MEASURE_VALUE', 'DEMO_ACTIVE_PRODUCT', 'DEMO_SHIFT_VALUE']
const valuePreviewOpen = ref(false)
const dataSourceOpen = ref(false)
const commandMapDraft = ref<string[]>([])
const commandEditorOpen = ref(false)
const commandMode = ref<'add' | 'edit' | 'copy'>('add')
const editingCommandId = ref('')
const commandError = ref('')
const commandForm = reactive<SqlCommand>({ id: '', fieldName: '', sql: '' })
const commandTestNotice = ref('')

const commands = ref<SqlCommand[]>([
  { id: 'SPC001', fieldName: 'DefectCode', sql: 'SELECT DefectCode FROM DEMO_SPC_DEFECT WHERE ValidFlag = 1' },
  { id: 'SPC002', fieldName: 'DefectName', sql: 'SELECT DefectName FROM DEMO_SPC_DEFECT WHERE ValidFlag = 1' },
  { id: 'SPC003', fieldName: 'ShiftNo', sql: 'SELECT ShiftNo FROM DEMO_SHIFT' },
])
const commandMaps = reactive<Record<string, string[]>>({
  SPC_DEFECT_CODE: ['SPC001', 'SPC002'],
  SPC_SHIFT: ['SPC003'],
})

const filteredRows = computed(() => parameters.value
  .filter(row => row.issueState === stateFilter.value)
  .filter(row => row.parameterNo.toLocaleLowerCase().includes(searchNo.value.trim().toLocaleLowerCase()))
  .sort((a, b) => a.parameterClass - b.parameterClass || a.parameterNo.localeCompare(b.parameterNo)))
const counts = computed(() => ({
  unfrozen: parameters.value.filter(row => row.issueState === 0).length,
  pending: parameters.value.filter(row => row.issueState === 1).length,
  active: parameters.value.filter(row => row.issueState === 2).length,
  unused: parameters.value.filter(row => row.issueState === -1).length,
}))
const currentRow = computed(() => parameters.value.find(row => row.parameterNo === selectedNo.value))
const selectedRow = computed(() => parameters.value.find(row => row.parameterNo === selectedNo.value))
const mappedCommands = computed(() => {
  const ids = commandMapDraft.value
  return ids.map(id => commands.value.find(command => command.id === id)).filter((item): item is SqlCommand => Boolean(item))
})
const availableCommands = computed(() => commands.value.filter(command => !commandMapDraft.value.includes(command.id)))
const demoOptions = computed(() => {
  const row = parameters.value.find(item => item.parameterNo === selectedNo.value)
  if (!row || row.parameterType !== 0) return []
  const fixtures: Record<string, string[]> = {
    LOT_TYPE: ['量產', '工程', '重工'], PRODUCT_CODE: ['YM-1001', 'YM-1002', 'YM-2001'],
    SPC_DEFECT_CODE: ['D01 · 刮傷', 'D02 · 污點', 'D03 · 偏移'], SPC_SHIFT: ['A', 'B', 'C'],
  }
  return fixtures[row.parameterNo] ?? ['DEV-OPTION-01', 'DEV-OPTION-02', 'DEV-OPTION-03']
})

function logAction(message: string) {
  audit.value = [`${nowLabel()} · ${message}（DEV）`, ...audit.value].slice(0, 6)
}
function selectRow(row: Parameter) {
  selectedNo.value = row.parameterNo
  if (!selectedNos.value.includes(row.parameterNo)) selectedNos.value = [row.parameterNo]
}
function changeStateFilter(state: IssueState) {
  stateFilter.value = state
  selectedNos.value = []
  if (!filteredRows.value.some(row => row.parameterNo === selectedNo.value)) selectedNo.value = filteredRows.value[0]?.parameterNo ?? ''
}
function updateSearch() {
  selectedNos.value = []
  if (!filteredRows.value.some(row => row.parameterNo === selectedNo.value)) selectedNo.value = filteredRows.value[0]?.parameterNo ?? ''
}
function toggleSelected(row: Parameter, event: Event) {
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  if (target.checked) {
    if (!selectedNos.value.includes(row.parameterNo)) selectedNos.value = [...selectedNos.value, row.parameterNo]
    selectedNo.value = row.parameterNo
  } else {
    selectedNos.value = selectedNos.value.filter(item => item !== row.parameterNo)
    if (selectedNo.value === row.parameterNo) selectedNo.value = selectedNos.value[0] ?? ''
  }
}
function resetForm() {
  Object.assign(form, { parameterNo: '', parameterName: '', parameterClass: 0, parameterType: 0, tableName: '', fieldName: '', condition: '', functionName: '', description: '', showName: '' })
  showNameEnabled.value = false
  formError.value = ''
}
function openForm(mode: 'add' | 'edit' | 'copy', row = selectedRow.value) {
  if (mode !== 'add' && !row) return
  if (mode === 'edit' && row?.issueState !== 0) return
  formMode.value = mode
  editingNo.value = mode === 'edit' ? (row?.parameterNo ?? '') : ''
  resetForm()
  if (row) {
    Object.assign(form, {
      parameterNo: mode === 'copy' ? '' : row.parameterNo,
      parameterName: row.parameterName,
      parameterClass: row.parameterClass,
      parameterType: row.parameterType,
      tableName: row.tableName,
      fieldName: row.fieldName,
      condition: row.condition,
      functionName: row.functionName,
      description: row.description,
      showName: row.showName,
    })
    showNameEnabled.value = Boolean(row.showName)
  }
  if (mode === 'add') form.parameterType = 0
  formOpen.value = true
}
function validateForm(): string {
  const parameterNo = form.parameterNo.trim()
  if (!parameterNo) return 'ParameterNo 為必填。'
  if (!/^[A-Za-z][A-Za-z0-9_]*$/.test(parameterNo)) return 'ParameterNo 必須以英文字母開頭，後續限英文字母、數字或底線。'
  if (!form.parameterName.trim()) return 'ParameterName 為必填。'
  if (form.parameterClass === 0 && form.parameterType === 2) return 'MES 類不可選擇 None。'
  if (form.parameterType === 0) {
    if (!form.tableName.trim()) return 'TableName 為必填。'
    if (!form.fieldName.trim()) return 'FieldName 為必填。'
    if (parameterNo.toLocaleUpperCase() === form.fieldName.trim().toLocaleUpperCase()) return 'ParameterNo 不可與 FieldName 相同。'
    if (showNameEnabled.value) {
      const names = form.showName.split(',').map(name => name.trim()).filter(Boolean)
      if (!names.length) return '勾選 ShowName 時必須輸入欄位名稱。'
      if (names.some(name => name === form.fieldName.trim() || name === 'IssueState')) return 'ShowName 不可包含 FieldName 或 IssueState。'
    }
  }
  if (form.parameterType === 1 && !form.functionName.trim()) return 'FunctionName 為必填。'
  if (modeRequiresUnique() && parameters.value.some(row => row.parameterNo.toLocaleUpperCase() === parameterNo.toLocaleUpperCase())) return 'ParameterNo 已存在。'
  return ''
}
function modeRequiresUnique() {
  return formMode.value !== 'edit' || form.parameterNo.toLocaleUpperCase() !== editingNo.value.toLocaleUpperCase()
}
function saveForm(closeAfterSave: boolean) {
  formError.value = validateForm()
  if (formError.value) return
  const timestamp = nowLabel()
  const no = form.parameterNo.trim()
  const existing = parameters.value.find(row => row.parameterNo === editingNo.value)
  if (formMode.value === 'edit' && existing) {
    Object.assign(existing, form, {
      parameterNo: editingNo.value,
      tableName: form.parameterType === 0 ? form.tableName.trim() : '',
      fieldName: form.parameterType === 0 ? form.fieldName.trim() : '',
      condition: form.parameterType === 0 ? form.condition.trim() : '',
      functionName: form.parameterType === 1 ? form.functionName : '',
      showName: form.parameterType === 0 && form.parameterClass === 1 && showNameEnabled.value ? form.showName.trim() : '',
      reviser: 'DEVUSER', reviseDate: timestamp, dataStamp: existing.dataStamp + 1,
    })
    logAction(`編輯 ${existing.parameterNo}`)
  } else {
    const created: Parameter = {
      ...form, parameterNo: no,
      tableName: form.parameterType === 0 ? form.tableName.trim() : '',
      fieldName: form.parameterType === 0 ? form.fieldName.trim() : '',
      condition: form.parameterType === 0 ? form.condition.trim() : '',
      functionName: form.parameterType === 1 ? form.functionName : '',
      showName: form.parameterType === 0 && form.parameterClass === 1 && showNameEnabled.value ? form.showName.trim() : '',
      issueState: 0, creator: 'DEVUSER', createDate: timestamp, reviser: 'DEVUSER', reviseDate: timestamp,
      dataStamp: 0, fixtureApprovalWorkflow: false,
    }
    parameters.value.unshift(created)
    logAction(`${formMode.value === 'copy' ? '複製建立' : '新增'} ${created.parameterNo}`)
    if (created.parameterClass === 1) commandMaps[created.parameterNo] = []
    selectedNo.value = created.parameterNo
    selectedNos.value = [created.parameterNo]
  }
  notice.value = `已在 DEV 假資料中${formMode.value === 'edit' ? '套用修改' : '新增未凍結參數'} ${no}。`
  stateFilter.value = 0
  if (closeAfterSave) formOpen.value = false
}
function deleteSelected() {
  const rows = parameters.value.filter(row => selectedNos.value.includes(row.parameterNo))
  if (!rows.length) return
  const removable = rows.filter(row => row.issueState === 0 || row.issueState === -1)
  const retire = rows.filter(row => row.issueState === 2)
  const ignored = rows.filter(row => row.issueState === 1)
  for (const row of removable) {
    parameters.value = parameters.value.filter(item => item.parameterNo !== row.parameterNo)
    delete commandMaps[row.parameterNo]
  }
  for (const row of retire) {
    row.issueState = -1
    row.reviser = 'DEVUSER'
    row.reviseDate = nowLabel()
    row.dataStamp += 1
  }
  selectedNos.value = []
  if (removable.some(row => row.parameterNo === selectedNo.value)) selectedNo.value = ''
  const messages = [removable.length ? `刪除 ${removable.length} 筆未凍結／未使用` : '', retire.length ? `將 ${retire.length} 筆啟用中參數標為未使用` : '', ignored.length ? `略過 ${ignored.length} 筆簽核中參數` : ''].filter(Boolean)
  notice.value = `${messages.join('；')}。以上僅為 DEV 模擬。`
  logAction(`刪除／停用 ${rows.map(row => row.parameterNo).join(', ')}`)
}
function approveSelected() {
  const targets = parameters.value.filter(row => selectedNos.value.includes(row.parameterNo) && row.issueState === 0)
  if (!targets.length) {
    notice.value = '只有 Unfrozen 參數可送出核准。'
    return
  }
  for (const row of targets) {
    row.issueState = row.fixtureApprovalWorkflow ? 1 : 2
    row.reviser = 'DEVUSER'
    row.reviseDate = nowLabel()
    row.dataStamp += 1
  }
  notice.value = targets.map(row => `${row.parameterNo} → ${statusLabels[row.issueState]}`).join('；') + '。依 DEV fixture 示意直接啟用或送入 Pending。'
  logAction(`核准 ${targets.map(row => row.parameterNo).join(', ')}`)
  selectedNos.value = []
}
function openValuePreview() {
  if (!currentRow.value) return
  valuePreviewOpen.value = true
}
function openDataSource() {
  if (!currentRow.value || currentRow.value.parameterClass !== 1) return
  commandTestNotice.value = ''
  commandMapDraft.value = [...(commandMaps[selectedNo.value] ?? [])]
  dataSourceOpen.value = true
}
function closeDataSource() {
  commandMapDraft.value = [...(commandMaps[selectedNo.value] ?? [])]
  dataSourceOpen.value = false
}
function moveMappedCommand(id: string, direction: -1 | 1) {
  const ids = [...commandMapDraft.value]
  const index = ids.indexOf(id)
  const target = index + direction
  if (index < 0 || target < 0 || target >= ids.length) return
  ;[ids[index], ids[target]] = [ids[target], ids[index]]
  commandMapDraft.value = ids
  commandTestNotice.value = '順序已於本頁假資料調整；請按「儲存對應」套用 DEV 示意。'
}
function mapCommand(id: string, add: boolean) {
  const ids = [...commandMapDraft.value]
  if (add && !ids.includes(id)) ids.push(id)
  if (!add) {
    commandMapDraft.value = ids.filter(item => item !== id)
    commandTestNotice.value = '對應清單已變更，尚未模擬儲存。'
    return
  }
  commandMapDraft.value = ids
  commandTestNotice.value = '對應清單已變更，尚未模擬儲存。'
}
function openCommandForm(mode: 'add' | 'edit' | 'copy', command?: SqlCommand) {
  commandMode.value = mode
  commandError.value = ''
  editingCommandId.value = mode === 'edit' ? (command?.id ?? '') : ''
  Object.assign(commandForm, command ? { id: mode === 'copy' ? '' : command.id, fieldName: command.fieldName, sql: command.sql } : { id: '', fieldName: '', sql: '' })
  commandEditorOpen.value = true
}
function saveCommand(closeAfterSave: boolean) {
  commandError.value = !commandForm.id.trim() ? 'SQLCMDID 為必填。'
    : !commandForm.fieldName.trim() ? 'SQLFieldName 為必填。'
      : !commandForm.sql.trim() ? 'SQL Command 為必填。'
        : commandForm.id.length > 30 ? 'SQLCMDID 最長 30 個字元。'
          : commandForm.sql.length > 500 ? 'SQL Command 最長 500 個字元。'
            : commandMode.value !== 'edit' && commands.value.some(item => item.id.toLocaleUpperCase() === commandForm.id.trim().toLocaleUpperCase()) ? 'SQLCMDID 已存在。' : ''
  if (commandError.value) return
  const saved = { id: commandForm.id.trim(), fieldName: commandForm.fieldName.trim(), sql: commandForm.sql.trim() }
  if (commandMode.value === 'edit') {
    const existing = commands.value.find(item => item.id === editingCommandId.value)
    if (existing) Object.assign(existing, { ...saved, id: editingCommandId.value })
    logAction(`編輯 SQLCMD ${editingCommandId.value}`)
  } else {
    commands.value.push(saved)
    logAction(`${commandMode.value === 'copy' ? '複製建立' : '新增'} SQLCMD ${saved.id}`)
  }
  commandTestNotice.value = 'SQLCMD 定義已在 DEV 假資料中儲存；測試不會執行 SQL。'
  if (closeAfterSave) commandEditorOpen.value = false
}
function deleteCommand(command: SqlCommand) {
  commands.value = commands.value.filter(item => item.id !== command.id)
  for (const key of Object.keys(commandMaps)) commandMaps[key] = commandMaps[key].filter(id => id !== command.id)
  commandMapDraft.value = commandMapDraft.value.filter(id => id !== command.id)
  commandTestNotice.value = `已從本頁 DEV 假資料移除 ${command.id}；正式關聯刪除規則需由 API 交易處理。`
}
function testMappedCommands() {
  if (!mappedCommands.value.length) {
    commandTestNotice.value = '目前沒有已對應的 SQLCMD。'
    return
  }
  commandTestNotice.value = `已為 ${selectedNo.value} 顯示 ${mappedCommands.value.length} 筆本機合成結果；沒有呼叫 Service、資料庫或執行 SQL。`
}
function saveCommandMap() {
  commandMaps[selectedNo.value] = [...commandMapDraft.value]
  commandTestNotice.value = `已在 DEV 假資料套用 ${selectedNo.value} 的順序對應：${mappedCommands.value.map(item => item.id).join(' → ') || '（空）'}。`
  logAction(`儲存 ${selectedNo.value} 的 SQLCMD 對應`)
}
const seedParameters = parameters.value.map((row) => ({ ...row }))
const seedCommands = commands.value.map((row) => ({ ...row }))
const seedCommandMaps: Record<string, string[]> = Object.fromEntries(Object.entries(commandMaps).map(([key, value]) => [key, [...value]]))
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  formOpen.value = false; valuePreviewOpen.value = false; dataSourceOpen.value = false; commandEditorOpen.value = false
  parameters.value = seedParameters.map((row) => ({ ...row })); commands.value = seedCommands.map((row) => ({ ...row }))
  for (const key of Object.keys(commandMaps)) delete commandMaps[key]
  for (const [key, value] of Object.entries(seedCommandMaps)) commandMaps[key] = [...value]
  selectedNo.value = ''; selectedNos.value = []; searchNo.value = ''; stateFilter.value = 0; audit.value = []
  formMode.value = 'add'; editingNo.value = ''; resetForm(); commandMapDraft.value = []; commandMode.value = 'add'; editingCommandId.value = ''; commandError.value = ''; commandTestNotice.value = ''
  Object.assign(commandForm, { id: '', fieldName: '', sql: '' })
  notice.value = '僅載入合成 DEV 資料；所有維護、核准、資料來源測試與檢視均在本頁模擬。'
}, { flush: 'sync' })
</script>

<template>
  <main class="mes-parameter-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-header">
      <div>
        <p class="eyebrow">SYS · SS202 · MES PARAMETER</p>
        <h1>MES參數</h1>
        <p class="subtitle">維護 MES／SPC 參數定義、狀態與 SPC 資料來源對應。</p>
      </div>
      <div class="header-tags"><span class="dev-tag">DEV 假資料</span><button class="quiet-button" @click="emit('close')">關閉</button></div>
    </header>

    <div class="dev-notice"><span class="notice-dot"></span>{{ notice }}</div>
    <section class="summary-grid" aria-label="參數狀態筆數">
      <button class="summary-card" :class="{ active: stateFilter === 0 }" @click="changeStateFilter(0)"><span>Unfrozen</span><strong>{{ counts.unfrozen }}</strong><small>可編輯、可送核准</small></button>
      <button class="summary-card" :class="{ active: stateFilter === 1 }" @click="changeStateFilter(1)"><span>Pending</span><strong>{{ counts.pending }}</strong><small>簽核處理中</small></button>
      <button class="summary-card" :class="{ active: stateFilter === 2 }" @click="changeStateFilter(2)"><span>Active</span><strong>{{ counts.active }}</strong><small>啟用中</small></button>
      <button class="summary-card" :class="{ active: stateFilter === -1 }" @click="changeStateFilter(-1)"><span>Unused</span><strong>{{ counts.unused }}</strong><small>已停用</small></button>
    </section>

    <section class="work-card">
      <div class="toolbar">
        <div class="search-wrap"><label for="parameter-search">ParameterNo</label><input id="parameter-search" v-model="searchNo" placeholder="搜尋參數編號" @input="updateSearch" @keydown.enter="notice = '已依 ParameterNo 篩選目前 DEV 假資料。'"></div>
        <div class="toolbar-actions">
          <button class="primary-button" @click="openForm('add')">＋ 新增</button>
          <button :disabled="!selectedRow || selectedRow.issueState !== 0" @click="openForm('edit')">編輯</button>
          <button :disabled="!selectedRow" @click="openForm('copy')">複製</button>
          <button :disabled="!selectedNos.length" @click="deleteSelected">刪除／停用</button>
          <button :disabled="!selectedNos.length" @click="approveSelected">核准</button>
          <button :disabled="!currentRow || currentRow.parameterType === 1" @click="openValuePreview">檢視值</button>
          <button :disabled="!currentRow || currentRow.parameterClass !== 1" @click="openDataSource">DataSource</button>
        </div>
      </div>
      <div class="table-scroll">
        <table>
          <thead><tr><th class="check-col"></th><th>ParameterNo</th><th>ParameterName</th><th>Class</th><th>Type</th><th>TableName</th><th>FieldName</th><th>Condition</th><th>FunctionName</th><th>Description</th><th>狀態</th><th>Creator／CreateDate</th><th>Reviser／ReviseDate</th></tr></thead>
          <tbody>
            <tr v-for="row in filteredRows" :key="row.parameterNo" :class="{ focused: selectedNo === row.parameterNo }" @click="selectRow(row)">
              <td><input type="checkbox" :checked="selectedNos.includes(row.parameterNo)" :aria-label="`選取 ${row.parameterNo}`" @click.stop @change="toggleSelected(row, $event)"></td>
              <td class="mono strong-cell">{{ row.parameterNo }}</td><td>{{ row.parameterName }}</td><td>{{ classLabels[row.parameterClass] }}</td><td>{{ typeLabels[row.parameterType] }}</td>
              <td class="mono">{{ row.tableName || '—' }}</td><td class="mono">{{ row.fieldName || '—' }}</td><td class="condition-cell">{{ row.condition || '—' }}</td><td class="mono">{{ row.functionName || '—' }}</td><td class="description-cell">{{ row.description || '—' }}</td>
              <td><span class="state-badge" :class="`state-${row.issueState}`">{{ statusLabels[row.issueState] }}</span></td><td>{{ row.creator }}<small>{{ row.createDate }}</small></td><td>{{ row.reviser }}<small>{{ row.reviseDate }}</small></td>
            </tr>
            <tr v-if="filteredRows.length === 0"><td colspan="13" class="empty-row">此狀態沒有符合條件的 DEV 假資料。</td></tr>
          </tbody>
        </table>
      </div>
      <footer class="table-footer"><span>顯示 {{ filteredRows.length }} 筆 · 搜尋欄位：ParameterNo</span><span>排序：ParameterClass、ParameterNo</span></footer>
    </section>

    <section class="bottom-grid">
      <article class="work-card detail-card">
        <div class="section-title"><div><p class="eyebrow">SELECTED PARAMETER</p><h2>{{ currentRow?.parameterNo || '尚未選取' }}</h2></div><span v-if="currentRow" class="state-badge" :class="`state-${currentRow.issueState}`">{{ statusLabels[currentRow.issueState] }}</span></div>
        <div v-if="currentRow" class="detail-grid"><div><small>參數類別</small><b>{{ classLabels[currentRow.parameterClass] }}</b></div><div><small>參數型態</small><b>{{ typeLabels[currentRow.parameterType] }}</b></div><div><small>資料表／欄位</small><b>{{ currentRow.tableName || '—' }} / {{ currentRow.fieldName || '—' }}</b></div><div><small>ShowName</small><b>{{ currentRow.showName || '—' }}</b></div><div class="wide-detail"><small>Condition</small><b>{{ currentRow.condition || '—' }}</b></div><div class="wide-detail"><small>Description</small><b>{{ currentRow.description || '—' }}</b></div></div>
        <p v-else class="muted">請從清單選擇一筆參數。</p>
      </article>
      <article class="work-card audit-card"><div class="section-title"><div><p class="eyebrow">LOCAL ACTIVITY</p><h2>DEV 操作紀錄</h2></div><span class="local-tag">LOCAL ONLY</span></div><ul v-if="audit.length"><li v-for="(item, index) in audit" :key="`${item}-${index}`">{{ item }}</li></ul><p v-else class="muted">操作回饋只保存在目前頁面，不會寫入資料庫。</p></article>
    </section>

    <Teleport to="body">
      <div v-if="formOpen" class="modal-backdrop" @click.self="formOpen = false">
        <section class="dialog form-dialog" role="dialog" aria-modal="true" aria-labelledby="form-title">
          <header class="dialog-header"><div><p class="eyebrow">{{ formMode.toUpperCase() }} · SS202</p><h2 id="form-title">{{ formMode === 'edit' ? '編輯 MES 參數' : formMode === 'copy' ? '複製 MES 參數' : '新增 MES 參數' }}</h2></div><button class="icon-button" aria-label="關閉" @click="formOpen = false">×</button></header>
          <div class="form-grid">
            <label>ParameterNo <em>*</em><input v-model="form.parameterNo" :readonly="formMode === 'edit'" maxlength="30" autocomplete="off"></label>
            <label>ParameterName <em>*</em><input v-model="form.parameterName" maxlength="50"></label>
            <fieldset><legend>ParameterClass</legend><label class="radio-label"><input v-model.number="form.parameterClass" type="radio" :value="0"> MES</label><label class="radio-label"><input v-model.number="form.parameterClass" type="radio" :value="1"> SPC</label></fieldset>
            <fieldset><legend>ParameterType</legend><label class="radio-label"><input v-model.number="form.parameterType" type="radio" :value="0"> Table</label><label class="radio-label"><input v-model.number="form.parameterType" type="radio" :value="1"> Function</label><label v-if="form.parameterClass === 1" class="radio-label"><input v-model.number="form.parameterType" type="radio" :value="2"> None</label></fieldset>
            <template v-if="form.parameterType === 0"><label>TableName <em>*</em><input v-model="form.tableName" maxlength="50"></label><label>FieldName <em>*</em><input v-model="form.fieldName" maxlength="50"></label><label class="full-field">Condition<input v-model="form.condition" maxlength="50" placeholder="舊版組成動態查詢條件"></label><label v-if="form.parameterClass === 1" class="check-field"><input v-model="showNameEnabled" type="checkbox"> 啟用 ShowName</label><label v-if="form.parameterClass === 1 && showNameEnabled" class="full-field">ShowName（逗號分隔）<input v-model="form.showName" maxlength="50" placeholder="例如：DisplayName,GroupName"></label></template>
            <label v-if="form.parameterType === 1" class="full-field">FunctionName <em>*</em><select v-model="form.functionName"><option value="">請選擇 DEV 函式</option><option v-for="item in functionOptions" :key="item" :value="item">{{ item }}</option></select><small>函式名稱為合成清單；正式函式目錄與授權由家用端確認。</small></label>
            <label class="full-field">Description<textarea v-model="form.description" rows="3" maxlength="255"></textarea></label>
          </div>
          <p v-if="formError" class="form-error">{{ formError }}</p>
          <p class="inline-hint">儲存後狀態為 Unfrozen。Apply 保留視窗；Confirm 套用並關閉。DEV 不呼叫 Service。</p>
          <footer class="dialog-actions"><button @click="formOpen = false">取消</button><button @click="saveForm(false)">Apply</button><button class="primary-button" @click="saveForm(true)">Confirm</button></footer>
        </section>
      </div>

      <div v-if="valuePreviewOpen" class="modal-backdrop" @click.self="valuePreviewOpen = false">
        <section class="dialog compact-dialog" role="dialog" aria-modal="true" aria-labelledby="value-title"><header class="dialog-header"><div><p class="eyebrow">VALUE PREVIEW · LOCAL FIXTURE</p><h2 id="value-title">{{ currentRow?.parameterNo }} 參數值</h2></div><button class="icon-button" aria-label="關閉" @click="valuePreviewOpen = false">×</button></header><p class="inline-hint">舊版 Table 型態依 TableName、FieldName、Condition 組查詢；這裡僅顯示合成值。</p><div v-if="demoOptions.length" class="option-list"><span v-for="option in demoOptions" :key="option">{{ option }}</span></div><div v-else class="empty-preview">此型態沒有可顯示的本機假資料；未呼叫 Function 或執行 SQL。</div><footer class="dialog-actions"><button class="primary-button" @click="valuePreviewOpen = false">關閉</button></footer></section>
      </div>

      <div v-if="dataSourceOpen" class="modal-backdrop" @click.self="closeDataSource">
        <section class="dialog datasource-dialog" role="dialog" aria-modal="true" aria-labelledby="source-title"><header class="dialog-header"><div><p class="eyebrow">SPC DATA SOURCE · {{ selectedNo }}</p><h2 id="source-title">{{ currentRow?.parameterName }} · SQLCMD 對應</h2></div><button class="icon-button" aria-label="關閉" @click="closeDataSource">×</button></header>
          <div class="security-callout"><b>本機模擬</b><span>舊版 Test 會要求 Service 執行 SQLCMD。此頁只呈現假資料與合成結果，不會連資料庫或執行指令。</span></div>
          <div class="datasource-grid"><section class="source-panel"><div class="panel-heading"><div><h3>未對應 SQLCMD</h3><small>可新增、編輯、複製或刪除命令</small></div><button class="primary-button small-button" @click="openCommandForm('add')">＋ 新增命令</button></div><div class="command-list"><article v-for="command in availableCommands" :key="command.id" class="command-card"><div class="command-meta"><b>{{ command.id }}</b><span>{{ command.fieldName }}</span></div><pre>{{ command.sql }}</pre><div class="card-actions"><button @click="openCommandForm('edit', command)">編輯</button><button @click="openCommandForm('copy', command)">複製</button><button class="danger-text" @click="deleteCommand(command)">刪除</button><button class="primary-text" @click="mapCommand(command.id, true)">加入 →</button></div></article><p v-if="!availableCommands.length" class="muted">所有命令都已在對應清單中。</p></div></section>
            <div class="map-controls"><button :disabled="!availableCommands.length" aria-label="加入所選命令" @click="availableCommands[0] && mapCommand(availableCommands[0].id, true)">→</button><button :disabled="!mappedCommands.length" aria-label="移除第一筆對應" @click="mappedCommands[0] && mapCommand(mappedCommands[0].id, false)">←</button></div>
            <section class="source-panel"><div class="panel-heading"><div><h3>已對應 SQLCMD</h3><small>順序由上而下；使用箭頭調整</small></div><button class="test-button" :disabled="!mappedCommands.length" @click="testMappedCommands">測試（DEV）</button></div><div class="command-list mapped-list"><article v-for="(command, index) in mappedCommands" :key="command.id" class="command-card mapped-card"><div class="command-meta"><span class="order-number">{{ index + 1 }}</span><b>{{ command.id }}</b><span>{{ command.fieldName }}</span></div><pre>{{ command.sql }}</pre><div class="card-actions"><button :disabled="index === 0" @click="moveMappedCommand(command.id, -1)">↑ 上移</button><button :disabled="index === mappedCommands.length - 1" @click="moveMappedCommand(command.id, 1)">↓ 下移</button><button class="danger-text" @click="mapCommand(command.id, false)">移除</button></div></article><p v-if="!mappedCommands.length" class="muted">尚未對應命令。</p></div></section></div>
          <p v-if="commandTestNotice" class="notice-line">{{ commandTestNotice }}</p><footer class="dialog-actions"><button @click="closeDataSource">關閉</button><button class="primary-button" @click="saveCommandMap">儲存對應</button></footer>
        </section>
      </div>

      <div v-if="commandEditorOpen" class="modal-backdrop nested-backdrop" @click.self="commandEditorOpen = false">
        <section class="dialog command-dialog" role="dialog" aria-modal="true" aria-labelledby="command-title"><header class="dialog-header"><div><p class="eyebrow">SQLCMD · {{ commandMode.toUpperCase() }}</p><h2 id="command-title">{{ commandMode === 'edit' ? '編輯命令' : commandMode === 'copy' ? '複製命令' : '新增命令' }}</h2></div><button class="icon-button" aria-label="關閉" @click="commandEditorOpen = false">×</button></header><div class="form-grid one-column"><label>SQLCMDID <em>*</em><input v-model="commandForm.id" :readonly="commandMode === 'edit'" maxlength="30"></label><label>SQLFieldName <em>*</em><input v-model="commandForm.fieldName"></label><label>SQL Command <em>*</em><textarea v-model="commandForm.sql" rows="6" maxlength="500"></textarea><small>{{ commandForm.sql.length }}/500 個字元。內容只存於目前 DEV 頁面，不會執行。</small></label></div><p v-if="commandError" class="form-error">{{ commandError }}</p><footer class="dialog-actions"><button @click="commandEditorOpen = false">取消</button><button @click="saveCommand(false)">Apply</button><button class="primary-button" @click="saveCommand(true)">Confirm</button></footer></section>
      </div>
    </Teleport>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </main>
</template>

<style scoped>
.mes-parameter-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f4f7fb;color:#243247;font:13px/1.45 "Segoe UI",Arial,sans-serif}.page-header,.header-tags,.toolbar,.toolbar-actions,.section-title,.dialog-header,.dialog-actions,.panel-heading,.card-actions{display:flex;align-items:center;justify-content:space-between;gap:10px}.page-header{margin-bottom:17px}.eyebrow{margin:0 0 5px;color:#647992;font-size:10px;font-weight:800;letter-spacing:.13em}.page-header h1{margin:0;font-size:27px;line-height:1.15}.subtitle{margin:7px 0 0;color:#728197}.header-tags{gap:8px}.dev-tag,.local-tag{padding:7px 11px;border-radius:999px;color:#146044;background:#e0f4e9;font-size:11px;font-weight:800;white-space:nowrap}.quiet-button,.toolbar-actions button,.dialog-actions button,.card-actions button,.test-button,.map-controls button{border:1px solid #d6e0eb;border-radius:8px;background:#fff;color:#34445b;padding:8px 11px;font:inherit;font-weight:700;cursor:pointer}.quiet-button{padding:7px 12px}.toolbar-actions button:disabled,.dialog-actions button:disabled,.card-actions button:disabled,.test-button:disabled,.map-controls button:disabled{opacity:.42;cursor:not-allowed}.primary-button{border:1px solid #225cc5!important;background:#2d68d7!important;color:white!important}.primary-button:disabled{opacity:.45}.dev-notice{display:flex;align-items:center;gap:9px;margin-bottom:15px;padding:11px 14px;border:1px solid #d7e4f3;border-radius:10px;background:#edf4fc;color:#4e617b}.notice-dot{width:8px;height:8px;border-radius:50%;background:#4b86d8;flex:none}.summary-grid{display:grid;grid-template-columns:repeat(4,minmax(125px,1fr));gap:11px;margin-bottom:16px}.summary-card{display:grid;grid-template-columns:1fr auto;align-items:center;text-align:left;padding:12px 15px;border:1px solid #dce5ef;border-radius:11px;background:#fff;color:#576a80;cursor:pointer}.summary-card.active{border-color:#4d7fd0;box-shadow:0 0 0 2px #4d7fd01a}.summary-card strong{grid-row:1/3;grid-column:2;color:#233c60;font-size:25px}.summary-card span{font-size:12px;font-weight:800}.summary-card small{font-size:10px;color:#8a98a8}.work-card{overflow:hidden;border:1px solid #dce5ef;border-radius:12px;background:#fff;box-shadow:0 5px 18px #20324708}.toolbar{align-items:flex-end;flex-wrap:wrap;padding:14px 16px;border-bottom:1px solid #e6edf4}.search-wrap{display:flex;align-items:center;gap:9px}.search-wrap label{font-size:11px;font-weight:800;color:#61738a}.search-wrap input{width:200px}.toolbar-actions{justify-content:flex-end;flex-wrap:wrap}.toolbar-actions button{padding:8px 10px;font-size:11px}input:not([type=checkbox]):not([type=radio]),select,textarea{width:100%;box-sizing:border-box;padding:9px 10px;border:1px solid #ced8e4;border-radius:7px;background:#fff;color:#243247;font:inherit;outline:none}input:focus,select:focus,textarea:focus{border-color:#5184d5;box-shadow:0 0 0 3px #5184d51a}input[readonly]{background:#f0f3f7;color:#718198}.table-scroll{overflow:auto;max-height:420px}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:11px}th{position:sticky;top:0;z-index:1;padding:10px 9px;background:#f7f9fc;color:#65758a;text-align:left;font-weight:800;border-bottom:1px solid #e3eaf1}td{padding:10px 9px;border-bottom:1px solid #edf1f5;color:#405066}tbody tr{cursor:pointer}tbody tr:hover,tbody tr.focused{background:#f0f6ff}.check-col{width:32px}input[type=checkbox],input[type=radio]{accent-color:#336bd1}.mono{font-family:Consolas,"Courier New",monospace}.strong-cell{font-weight:800;color:#25436d}.condition-cell,.description-cell{max-width:180px;overflow:hidden;text-overflow:ellipsis}.state-badge{display:inline-flex;padding:4px 8px;border-radius:999px;font-size:10px;font-weight:800}.state-0{background:#fff2d8;color:#8e5b10}.state-1{background:#eee9ff;color:#6149a1}.state-2{background:#e2f4e9;color:#28734f}.state--1{background:#edf0f4;color:#68798e}td small{display:block;margin-top:3px;color:#8795a5;font-size:10px}.empty-row{text-align:center;padding:30px;color:#8290a2}.table-footer{display:flex;justify-content:space-between;padding:9px 15px;color:#8290a2;font-size:10px}.bottom-grid{display:grid;grid-template-columns:1.15fr .85fr;gap:14px;margin-top:15px}.detail-card,.audit-card{padding:15px 17px}.section-title{align-items:flex-start;margin-bottom:14px}.section-title h2{margin:0;font-size:16px}.detail-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:11px 16px}.detail-grid div{display:grid;gap:3px}.detail-grid small{color:#8492a3;font-size:10px}.detail-grid b{font-size:11px;font-weight:700;overflow-wrap:anywhere}.detail-grid .wide-detail{grid-column:1/-1}.muted{color:#8794a4;font-size:11px}.audit-card ul{display:grid;gap:9px;margin:0;padding:0;list-style:none}.audit-card li{padding-bottom:8px;border-bottom:1px solid #edf1f5;color:#56677e;font-size:10px}.local-tag{background:#edf1f6;color:#68788d;font-size:9px}.modal-backdrop{position:fixed;inset:0;z-index:7000;display:grid;place-items:center;padding:20px;background:#14213680;backdrop-filter:blur(2px)}.nested-backdrop{z-index:7010}.dialog{max-height:calc(100vh - 40px);overflow:auto;border:1px solid #d8e1ec;border-radius:14px;background:#fff;box-shadow:0 20px 70px #101e3555}.form-dialog{width:min(730px,100%);padding:21px 23px}.compact-dialog{width:min(500px,100%);padding:21px 23px}.datasource-dialog{width:min(1180px,100%);padding:21px 23px}.command-dialog{width:min(600px,100%);padding:21px 23px}.dialog-header{align-items:flex-start;padding-bottom:14px;border-bottom:1px solid #e7edf4}.dialog-header h2{margin:0;font-size:19px}.icon-button{width:32px;height:32px;border:0;border-radius:8px;background:#f1f4f8;color:#516176;font-size:21px;cursor:pointer}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:13px 15px;padding:17px 0}.form-grid label{display:grid;gap:6px;color:#5d6e83;font-size:11px;font-weight:800}.form-grid label em{color:#bf4c45;font-style:normal}.form-grid fieldset{display:flex;align-items:center;gap:13px;margin:0;padding:9px 11px;border:1px solid #dce4ee;border-radius:8px}.form-grid legend{padding:0 4px;color:#66778c;font-size:10px;font-weight:800}.form-grid .radio-label{display:flex;align-items:center;gap:5px;font-size:11px;font-weight:600}.form-grid .radio-label input{width:auto}.full-field{grid-column:1/-1}.check-field{display:flex!important;align-items:center;gap:7px!important}.check-field input{width:auto}.form-grid small{color:#8a97a6;font-size:10px;font-weight:500}.form-grid textarea{resize:vertical}.inline-hint,.security-callout{margin:0;padding:10px 12px;border-radius:8px;background:#f3f6fa;color:#758398;font-size:10px}.form-error{margin:0 0 10px;color:#a33b35;font-size:11px;font-weight:700}.dialog-actions{justify-content:flex-end;margin-top:14px;padding-top:13px;border-top:1px solid #e8edf3}.option-list{display:grid;gap:7px;margin-top:16px}.option-list span{padding:10px 12px;border:1px solid #e3e9f0;border-radius:8px;background:#fafbfd;color:#40536b}.empty-preview{margin-top:14px;padding:18px;border:1px dashed #d1dbe7;border-radius:8px;color:#8090a1;text-align:center;font-size:11px}.security-callout{display:flex;gap:10px;margin:14px 0;color:#586a80;background:#eef4fb}.security-callout b{flex:none;color:#2f5f9a}.datasource-grid{display:grid;grid-template-columns:minmax(0,1fr) 54px minmax(0,1fr);gap:10px;min-height:285px}.source-panel{min-width:0;padding:12px;border:1px solid #e2e8f0;border-radius:10px;background:#fbfcfe}.panel-heading{align-items:flex-start;margin-bottom:10px}.panel-heading h3{margin:0;font-size:13px}.panel-heading small{color:#8a97a6;font-size:10px}.small-button,.test-button{padding:7px 9px;font-size:10px}.test-button{border-color:#c9d8ec;color:#3568ae;background:#f2f7fd}.command-list{display:grid;gap:8px;max-height:350px;overflow:auto}.command-card{padding:10px;border:1px solid #e3e9f0;border-radius:8px;background:#fff}.command-meta{display:flex;align-items:center;gap:8px;color:#4f6178;font-size:10px}.command-meta b{color:#29466d;font-family:Consolas,monospace}.command-meta span:last-child{margin-left:auto}.order-number{display:grid;place-items:center;width:20px;height:20px;border-radius:50%;background:#edf2fa;color:#567399;font-weight:800}.command-card pre{max-height:60px;overflow:auto;margin:8px 0;color:#687b91;font:10px/1.4 Consolas,monospace;white-space:pre-wrap;overflow-wrap:anywhere}.card-actions{justify-content:flex-start;flex-wrap:wrap;gap:6px}.card-actions button{padding:5px 7px;font-size:9px}.danger-text{color:#a74440!important}.primary-text{margin-left:auto;color:#2d68c9!important}.map-controls{display:flex;flex-direction:column;justify-content:center;align-items:center;gap:8px}.map-controls button{width:37px;padding:8px 0;font-size:15px}.notice-line{margin:12px 0 0;padding:9px 11px;border-radius:8px;background:#edf5fe;color:#456587;font-size:10px}.one-column{grid-template-columns:1fr}.one-column label{grid-column:1}.one-column small{font-weight:500}
@media(max-width:900px){.mes-parameter-page{padding:18px 14px}.bottom-grid{grid-template-columns:1fr}.toolbar{align-items:stretch}.toolbar-actions{justify-content:flex-start}.datasource-grid{grid-template-columns:1fr}.map-controls{flex-direction:row;min-height:42px}.map-controls button{width:44px}.summary-grid{grid-template-columns:repeat(2,minmax(0,1fr))}}
@media(max-width:560px){.page-header{align-items:flex-start;flex-direction:column}.summary-grid{gap:7px}.summary-card{padding:10px}.form-grid,.detail-grid{grid-template-columns:1fr}.form-grid .full-field,.detail-grid .wide-detail{grid-column:1}.dialog{max-height:calc(100vh - 20px)}.modal-backdrop{padding:10px}}
</style>
