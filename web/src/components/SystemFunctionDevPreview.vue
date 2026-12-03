<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type MenuState = -1 | 0 | 1
type ExecutionMode = 0 | 1 | 2
type FunctionRow = {
  id: string
  functionNo: string
  functionName: string
  moduleNo: string
  functionOrder: number
  menuState: MenuState
  privOption: boolean
  issueOption: boolean
  issueTable: string
  executionMode: ExecutionMode
  executionFile: string
  formName: string
  webUrl: string
  functionKey: string
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
}

type EditMode = 'add' | 'edit' | 'copy'
type FunctionForm = Omit<FunctionRow, 'id' | 'creator' | 'createDate' | 'reviser' | 'reviseDate' | 'dataStamp' | 'menuState'>

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
let nextId = 0

// The catalog identifiers follow the checked-in menu inventory; all other values are DEV-only fixtures.
const initialRows: FunctionRow[] = [
  ['SYS MODULE', '系統模組', 'SYS', 1, 1, 0, 'frmSYSModuleBasis', 'SS_ModuleBasis.dll', 'SS101'],
  ['SYS FUNCTION', '系統功能', 'SYS', 2, 1, 0, 'frmSystemFunction', 'SS_SystemFunction.dll', 'SS102'],
  ['SYSTEM TABLE', '系統資料表', 'SYS', 3, 1, 0, 'frmSystemTable', 'SS_SystemTable.dll', 'SS103'],
  ['SYS FLOW', '系統建模', 'SYS', 4, 0, 0, 'frmFlowBasis', 'SS_FlowBasis.dll', 'SS104'],
  ['SYS OBJECT FILE FORM', '系統物件對應表', 'SYS', 5, 0, 0, 'frmObjectFileForm', 'SS_ObjectFileForm.dll', 'SS105'],
  ['SYS PARAMETER', '系統參數', 'SYS', 6, 0, 0, 'frmSYSParameterBasis', 'SS_ParameterBasis.dll', 'SS201'],
  ['SYS FUNCTION CONTROL', '表單控制項設定', 'SYS', 7, 0, 0, 'frmSYSFunctionControl', 'SS_FunctionControl.dll', 'SS510'],
  ['DATA ARCHIVE', '數據封存', 'SYS', 14, 0, 0, 'frmDataArchive', 'SS_DataArchive.dll', 'SS511'],
  ['PASSWORD ECODE BASE64', 'BASE64 密碼編解譯', 'SYS', 15, 0, 0, 'frmPasswordEncode_Base64', 'SS_PasswordEncode_Base64.dll', 'SS512'],
  ['INTEGRATED TESTING', '外部集成測試', 'SYS', 16, 0, 0, 'frmIntegratedTesting', 'SS_IntegratedTesting.dll', 'SS513'],
  ['MES PARAMETER', 'MES參數', 'SYS', 8, 0, 0, 'frmMesParameter', 'SS_MesParameter.dll', 'SS202'],
  ['ERP SETTING', '外部系統整合設定', 'SYS', 9, 0, 0, 'frmERPSetting', 'SS_ERPSetting.dll', 'SS203'],
  ['UNIT BASIS', '單位設定', 'SYS', 10, 0, 0, 'frmUnitBasis', 'SS_UnitBasis.dll', 'SS204'],
  ['YEAR BASIS', '年度定義', 'SYS', 11, 0, 0, 'frmYearBasis', 'SS_YearBasis.dll', 'SS205'],
  ['MONITOR NODE BASIS', '監控節點設定', 'SYS', 12, 0, 0, 'frmMonitorNodeBasis', 'SS_MonitorNodeBasis.dll', 'SS601'],
  ['SYS FUNCTION DEMO URL', '範例外部頁面', 'SYS', 13, 0, 2, '', '', 'SS999'],
  ['TESTDLLWIPLBL0610', '測試', 'WIP', 1, -1, 1, 'frmNewFun', 'UR_NewFun.dll', 'SSC01'],
  ['WIP LOT QUERY', '在製批查詢', 'WIP', 2, 1, 0, 'frmWIPLotQuery', 'WP_LotQuery.dll', 'WP101'],
  ['USER SECURITY', '使用者權限', 'USR', 1, 1, 0, 'frmUserSecurity', 'UR_UserSecurity.dll', 'UR101'],
  ['PRODUCT BASIS', '產品主檔', 'PRD', 1, 1, 0, 'frmProductBasis', 'PD_ProductBasis.dll', 'PD101'],
  ['LOT QUERY REPORT', '生產批查詢', 'RPT', 1, 1, 0, 'frmLotQuery', 'RT_LotQuery.dll', 'RT101'],
].map(([functionNo, functionName, moduleNo, functionOrder, menuState, executionMode, formName, executionFile, functionKey], index) => ({
  id: `function-${String(functionNo).replace(/[^A-Z0-9]+/gi, '-').toLowerCase()}`,
  functionNo: String(functionNo),
  functionName: String(functionName),
  moduleNo: String(moduleNo),
  functionOrder: Number(functionOrder),
  menuState: Number(menuState) as MenuState,
  privOption: index % 3 === 0,
  issueOption: index === 2,
  issueTable: index === 2 ? 'TBLSYSFUNCTION' : '',
  executionMode: Number(executionMode) as ExecutionMode,
  executionFile: String(executionFile),
  formName: String(formName),
  webUrl: Number(executionMode) === 2 ? '../demo/system-function' : '',
  functionKey: String(functionKey),
  creator: index % 2 === 0 ? 'DEVUSER' : 'MOCK01',
  createDate: `2026/11/${String((index % 27) + 1).padStart(2, '0')} 09:00:00`,
  reviser: index % 4 === 0 ? 'MOCK02' : '',
  reviseDate: index % 4 === 0 ? `2026/12/${String((index % 2) + 1).padStart(2, '0')} 10:30:00` : '',
  dataStamp: index % 4 === 0 ? 1 : 0,
}))

const rows = ref<FunctionRow[]>(initialRows.map(row => ({ ...row })))
const searchText = ref('')
const appliedSearchText = ref('')
const moduleFilter = ref('')
const activeRowId = ref('')
const checkedRowIds = ref<string[]>([])
const editorOpen = ref(false)
const deleteDialogOpen = ref(false)
const editMode = ref<EditMode>('add')
const editingRowId = ref('')
const formError = ref('')
const notice = ref('顯示本頁記憶體中的 DEV 合成資料；離開頁面會還原。')
const systemAdmin = ref(true)
const modules = ['SYS', 'WIP', 'USR', 'PRD', 'RPT', 'INV', 'EQP']
const issueTables = ['TBLSYSFUNCTION', 'TBLSYSMODULE', 'TBLSYSMENUITEM', 'TBLUSRUSERSECURITY', 'TBLWIPMO']
const form = reactive<FunctionForm>({
  functionNo: '', functionName: '', moduleNo: 'SYS', functionOrder: 99, privOption: false,
  issueOption: false, issueTable: '', executionMode: 0, executionFile: '', formName: '', webUrl: '', functionKey: '',
})

const visibleRows = computed(() => {
  const keyword = appliedSearchText.value
  return [...rows.value]
    .filter(row => !moduleFilter.value || row.moduleNo === moduleFilter.value)
    .filter(row => !keyword || [row.functionNo, row.functionName, row.functionKey].some(value => value.toLocaleUpperCase().includes(keyword)))
    .sort((left, right) => left.moduleNo.localeCompare(right.moduleNo) || left.functionOrder - right.functionOrder || left.functionNo.localeCompare(right.functionNo))
})
watch([appliedSearchText, moduleFilter], () => {
  activeRowId.value = ''
  checkedRowIds.value = []
})

const activeRow = computed(() => rows.value.find(row => row.id === activeRowId.value))
const deleteTargets = computed(() => {
  const selected = rows.value.filter(row => checkedRowIds.value.includes(row.id))
  if (selected.length) return selected
  return activeRow.value ? [activeRow.value] : []
})
const editorTitle = computed(() => ({ add: '新增系統功能', edit: '修改系統功能', copy: '複製系統功能' })[editMode.value])
function menuStateLabel(state: MenuState) {
  if (state === -1) return '非選單功能'
  return state === 0 ? '已隱藏' : '已啟用'
}
function executionLabel(mode: ExecutionMode) {
  if (mode === 0) return '內部執行'
  return mode === 1 ? '外部執行' : 'Web URL'
}

function selectRow(row: FunctionRow) { activeRowId.value = row.id }
function runSearch() { appliedSearchText.value = searchText.value.trim().toLocaleUpperCase() }
function toggleRow(rowId: string) {
  activeRowId.value = rowId
  checkedRowIds.value = checkedRowIds.value.includes(rowId)
    ? checkedRowIds.value.filter(id => id !== rowId)
    : [...checkedRowIds.value, rowId]
}

function loadForm(row?: FunctionRow) {
  form.functionNo = row?.functionNo ?? ''
  form.functionName = row?.functionName ?? ''
  form.moduleNo = row?.moduleNo ?? 'SYS'
  form.functionOrder = row?.functionOrder ?? 99
  form.privOption = row?.privOption ?? false
  form.issueOption = row?.issueOption ?? false
  form.issueTable = row?.issueTable ?? ''
  form.executionMode = row?.executionMode ?? 0
  form.executionFile = row?.executionFile ?? ''
  form.formName = row?.formName ?? ''
  form.webUrl = row?.webUrl ?? ''
  form.functionKey = row?.functionKey ?? ''
  formError.value = ''
}
function openAdd() { editMode.value = 'add'; editingRowId.value = ''; loadForm(); editorOpen.value = true }
function openEdit() {
  if (!activeRow.value) return
  editMode.value = 'edit'; editingRowId.value = activeRow.value.id; loadForm(activeRow.value); editorOpen.value = true
}
function openCopy() {
  if (!activeRow.value) return
  editMode.value = 'copy'; editingRowId.value = ''; loadForm(activeRow.value)
  formError.value = '複製會帶入來源內容；請指定尚未使用的 FunctionNo 再儲存。'
  editorOpen.value = true
}
function normalizeFunctionNo(event: Event) {
  form.functionNo = (event.target as HTMLInputElement).value.toLocaleUpperCase()
  formError.value = ''
}
function changeExecutionMode(event: Event) {
  const nextMode = Number((event.target as HTMLSelectElement).value) as ExecutionMode
  form.executionMode = nextMode
  if (nextMode === 0) form.webUrl = ''
  if (nextMode === 1) form.webUrl = ''
  if (nextMode === 2) { form.executionFile = ''; form.formName = '' }
  formError.value = ''
}

function reorderModule(moduleNo: string, rowId: string, requestedOrder: number) {
  const group = rows.value.filter(row => row.moduleNo === moduleNo).sort((a, b) => a.functionOrder - b.functionOrder || a.functionNo.localeCompare(b.functionNo))
  const currentIndex = group.findIndex(row => row.id === rowId)
  if (currentIndex < 0) return
  const [target] = group.splice(currentIndex, 1)
  group.splice(Math.max(0, Math.min(group.length, requestedOrder - 1)), 0, target)
  const orderById = new Map(group.map((row, index) => [row.id, index + 1]))
  rows.value = rows.value.map(row => orderById.has(row.id) ? { ...row, functionOrder: orderById.get(row.id)! } : row)
}
function nowText() {
  const date = new Date()
  const two = (value: number) => String(value).padStart(2, '0')
  return `${date.getFullYear()}/${two(date.getMonth() + 1)}/${two(date.getDate())} ${two(date.getHours())}:${two(date.getMinutes())}:${two(date.getSeconds())}`
}

function save(closeAfterSave: boolean) {
  const functionNo = form.functionNo.trim().toLocaleUpperCase()
  const functionName = form.functionName.trim()
  const moduleNo = form.moduleNo.trim().toLocaleUpperCase()
  const functionOrder = Number(form.functionOrder)
  const duplicate = rows.value.some(row => row.functionNo === functionNo && row.id !== editingRowId.value)
  if (!functionNo) { formError.value = 'FunctionNo 為必填。'; return }
  if (functionNo.length > 50) { formError.value = 'FunctionNo 長度不可超過 50 個字元。'; return }
  if (duplicate) { formError.value = `FunctionNo ${functionNo} 已存在。`; return }
  if (!functionName || functionName.length > 50) { formError.value = 'FunctionName 為必填，且不可超過 50 個字元。'; return }
  if (!moduleNo || moduleNo.length > 10 || !modules.includes(moduleNo)) { formError.value = '請選擇有效的 ModuleNo。'; return }
  if (!Number.isInteger(functionOrder) || functionOrder < 1 || functionOrder > 99999) { formError.value = 'FunctionOrder 請輸入 1–99,999 的整數。'; return }
  if (form.issueOption && (!form.issueTable || !issueTables.includes(form.issueTable))) { formError.value = '啟用 Issue Option 時，請選擇已存在的 tbl 資料表。'; return }
  if (form.executionMode === 0 && !form.formName.trim()) { formError.value = '內部執行模式必須填寫 FormName。'; return }
  if (form.executionMode === 1 && !form.executionFile.trim()) { formError.value = '外部執行模式必須填寫 ExecutionFile。'; return }
  if (form.executionMode === 2 && (form.webUrl.trim().length < 7 || (!form.webUrl.startsWith('../') && !form.webUrl.toLocaleLowerCase().startsWith('http')))) {
    formError.value = 'Web URL 需至少 7 個字元，並以 ../ 或 http 開頭。'; return
  }

  const stamp = nowText()
  let targetId = editingRowId.value
  if (editMode.value === 'edit') {
    rows.value = rows.value.map(row => row.id === targetId ? {
      ...row, ...form, functionNo, functionName, moduleNo, functionOrder,
      reviser: 'DEMO01', reviseDate: stamp, dataStamp: row.dataStamp + 1,
    } : row)
  } else {
    targetId = `function-dev-${Date.now()}-${++nextId}`
    rows.value = [...rows.value, {
      id: targetId, ...form, functionNo, functionName, moduleNo, functionOrder,
      menuState: -1, creator: 'DEMO01', createDate: stamp, reviser: '', reviseDate: '', dataStamp: 0,
    }]
    activeRowId.value = targetId
  }
  reorderModule(moduleNo, targetId, functionOrder)
  if (editMode.value === 'edit' && activeRow.value) {
    activeRowId.value = targetId
  }
  checkedRowIds.value = checkedRowIds.value.filter(id => rows.value.some(row => row.id === id))
  formError.value = ''
  notice.value = `${functionNo} 已在 DEV 合成資料中${editMode.value === 'edit' ? '更新' : '新增'}；ModuleNo 內的 FunctionOrder 已重排。`
  if (closeAfterSave) editorOpen.value = false
}

function requestDelete() { if (deleteTargets.value.length) deleteDialogOpen.value = true }
function confirmDelete() {
  const targetIds = new Set(deleteTargets.value.map(row => row.id))
  const affectedModules = new Set(deleteTargets.value.map(row => row.moduleNo))
  const removedCount = targetIds.size
  rows.value = rows.value.filter(row => !targetIds.has(row.id))
  for (const moduleNo of affectedModules) {
    const group = rows.value.filter(row => row.moduleNo === moduleNo).sort((a, b) => a.functionOrder - b.functionOrder)
    const orderById = new Map(group.map((row, index) => [row.id, index + 1]))
    rows.value = rows.value.map(row => orderById.has(row.id) ? { ...row, functionOrder: orderById.get(row.id)! } : row)
  }
  activeRowId.value = ''; checkedRowIds.value = []; deleteDialogOpen.value = false
  notice.value = `已從 DEV 合成資料刪除 ${removedCount} 筆功能，並重排受影響模組的 FunctionOrder。`
}

function toggleMenuState(row: FunctionRow) {
  if (row.menuState === -1 || !systemAdmin.value) return
  const nextState: MenuState = row.menuState === 1 ? 0 : 1
  rows.value = rows.value.map(item => item.id === row.id ? { ...item, menuState: nextState, reviser: 'DEMO01', reviseDate: nowText(), dataStamp: item.dataStamp + 1 } : item)
  notice.value = `${row.functionNo} 已在 DEV 中${nextState === 0 ? '移入停用選單' : '恢復至啟用選單'}。`
}
function resetPreview() {
  rows.value = initialRows.map(row => ({ ...row }))
  searchText.value = ''; appliedSearchText.value = ''; moduleFilter.value = ''; activeRowId.value = ''; checkedRowIds.value = []
  notice.value = '已還原 18 筆 DEV 合成功能。'
}
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  editorOpen.value = false; deleteDialogOpen.value = false; rows.value = initialRows.map((row) => ({ ...row })); nextId = 0
  searchText.value = ''; appliedSearchText.value = ''; moduleFilter.value = ''; activeRowId.value = ''; checkedRowIds.value = []
  editMode.value = 'add'; editingRowId.value = ''; formError.value = ''; systemAdmin.value = true
  Object.assign(form, { functionNo: '', functionName: '', moduleNo: 'SYS', functionOrder: 99, privOption: false, issueOption: false, issueTable: '', executionMode: 0, executionFile: '', formName: '', webUrl: '', functionKey: '' })
  notice.value = '顯示本頁記憶體中的 DEV 合成資料；離開頁面會還原。'
}, { flush: 'sync' })
</script>

<template>
  <section class="system-function-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-heading">
      <div>
        <div class="eyebrow">SYS / SYS FUNCTION / SS102</div>
        <h1>系統功能</h1>
        <p>維護功能路由、模組排序與選單顯示狀態。</p>
      </div>
      <div class="heading-actions">
        <span class="dev-pill">DEV 合成資料</span>
        <button class="quiet-button" type="button" @click="emit('close')">關閉</button>
      </div>
    </header>

    <section class="catalog-card">
      <div class="toolbar">
        <form class="search-field" @submit.prevent="runSearch">
          <label for="function-search">FunctionNo／名稱／Key</label>
          <div class="search-controls"><input id="function-search" v-model="searchText" class="text-input" type="search" placeholder="輸入功能代碼、名稱或 FunctionKey"><button class="secondary-button" type="submit">查詢</button></div>
        </form>
        <label class="module-filter">ModuleNo
          <select v-model="moduleFilter" class="text-input"><option value="">全部模組</option><option v-for="moduleNo in modules" :key="moduleNo" :value="moduleNo">{{ moduleNo }}</option></select>
        </label>
        <div class="actions">
          <button class="primary-button" type="button" @click="openAdd">新增</button>
          <button class="secondary-button" type="button" :disabled="!activeRow" @click="openEdit">修改</button>
          <button class="secondary-button" type="button" :disabled="!activeRow" @click="openCopy">複製</button>
          <button class="danger-button" type="button" :disabled="!deleteTargets.length" @click="requestDelete">刪除 <span v-if="checkedRowIds.length">({{ checkedRowIds.length }})</span></button>
          <button class="quiet-button" type="button" @click="resetPreview">還原 DEV</button>
        </div>
      </div>

      <div class="table-meta">
        <span>共 {{ visibleRows.length }} 筆</span>
        <span>選取 {{ checkedRowIds.length }} 筆</span>
        <label class="admin-indicator"><input v-model="systemAdmin" type="checkbox"> 系統管理員權限示意</label>
      </div>
      <div class="table-wrap">
        <table>
          <thead><tr>
            <th class="check-col"><span class="sr-only">選取</span></th><th>FunctionNo</th><th>FunctionName</th><th>ModuleNo</th><th>MenuState</th><th>FunctionOrder</th><th>PrivOption</th><th>IssueOption</th><th>IssueTable</th><th>Execution</th><th>FormName</th><th>ExecutionFile</th><th>WebURL</th><th>FunctionKey</th><th>Creator／CreateDate</th><th>Reviser／ReviseDate</th>
          </tr></thead>
          <tbody>
            <tr v-for="row in visibleRows" :key="row.id" :class="{ active: activeRowId === row.id, disabled: row.menuState !== 1 }" @click="selectRow(row)">
              <td class="check-col"><input :checked="checkedRowIds.includes(row.id)" type="checkbox" :aria-label="`選取 ${row.functionNo}`" @click.stop="toggleRow(row.id)"></td>
              <td class="mono">{{ row.functionNo }}</td><td>{{ row.functionName }}</td><td class="mono">{{ row.moduleNo }}</td>
              <td><span class="state-chip" :class="`state-${String(row.menuState).replace('-', 'off')}`">{{ menuStateLabel(row.menuState) }}</span></td>
              <td class="order-cell">{{ row.functionOrder }}</td><td>{{ row.privOption ? '是' : '否' }}</td><td>{{ row.issueOption ? '是' : '否' }}</td><td class="mono">{{ row.issueTable || '—' }}</td>
              <td>{{ executionLabel(row.executionMode) }}</td><td class="mono">{{ row.formName || '—' }}</td><td class="mono">{{ row.executionFile || '—' }}</td><td class="url-cell">{{ row.webUrl || '—' }}</td><td class="mono">{{ row.functionKey || '—' }}</td><td>{{ row.creator }}<small>{{ row.createDate }}</small></td><td>{{ row.reviser || '—' }}<small>{{ row.reviseDate || '—' }}</small></td>
            </tr>
            <tr v-if="!visibleRows.length"><td colspan="16" class="empty-state">沒有符合的系統功能。</td></tr>
          </tbody>
        </table>
      </div>
      <div v-if="activeRow" class="row-actions">
        <span>選取：<b>{{ activeRow.functionNo }}</b></span>
        <button v-if="systemAdmin && activeRow.menuState !== -1" class="secondary-button" type="button" @click="toggleMenuState(activeRow)">{{ activeRow.menuState === 1 ? '隱藏選單項目' : '啟用選單項目' }}</button>
        <span v-else class="hint-inline">非選單功能不可切換；隱藏／啟用按鈕僅系統管理員可見。</span>
      </div>
      <div class="feedback" role="status">{{ notice }}</div>
      <div class="scope-note"><b>來源範圍</b> 選單狀態由 `TBLSYSMENUITEM` 與 `TBLSYSMENUITEM_DISABLE` 比對；所有互動只存在本頁記憶體，不會載入或執行 DLL、EXE、Form 或 URL。</div>
    </section>

    <div v-if="editorOpen" class="modal-backdrop" @click.self="editorOpen = false">
      <section class="dialog editor-dialog" role="dialog" aria-modal="true" aria-labelledby="function-dialog-title">
        <header class="dialog-heading"><div><span class="section-kicker">FUNCTION DATA</span><h2 id="function-dialog-title">{{ editorTitle }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="editorOpen = false">×</button></header>
        <div class="form-grid">
          <label class="field-label" for="function-no">FunctionNo <span class="required">*</span><input id="function-no" :value="form.functionNo" class="text-input" maxlength="50" :readonly="editMode === 'edit'" @input="normalizeFunctionNo"></label>
          <label class="field-label" for="function-name">FunctionName <span class="required">*</span><input id="function-name" v-model="form.functionName" class="text-input" maxlength="50"></label>
          <label class="field-label" for="function-module">ModuleNo <span class="required">*</span><select id="function-module" v-model="form.moduleNo" class="text-input"><option v-for="moduleNo in modules" :key="moduleNo" :value="moduleNo">{{ moduleNo }}</option></select></label>
          <label class="field-label" for="function-order">FunctionOrder <span class="required">*</span><input id="function-order" v-model.number="form.functionOrder" class="text-input" type="number" min="1" max="99999" step="1"></label>
          <label class="field-label" for="function-key">FunctionKey<input id="function-key" v-model="form.functionKey" class="text-input" maxlength="10" placeholder="例如 SS102"></label>
          <label class="field-label" for="execution-mode">ExecutionMode<select id="execution-mode" :value="form.executionMode" class="text-input" @change="changeExecutionMode"><option :value="0">內部執行</option><option :value="1">外部執行</option><option :value="2">Web URL</option></select></label>
          <label class="field-label" for="execution-file">ExecutionFile<input id="execution-file" v-model="form.executionFile" class="text-input" maxlength="50" :placeholder="form.executionMode === 0 ? '選填；由模組 DLL 清單帶入' : '外部執行必填'"></label>
          <label class="field-label" for="form-name">FormName<input id="form-name" v-model="form.formName" class="text-input" maxlength="50" :placeholder="form.executionMode === 0 ? '內部執行必填' : '選填'"></label>
          <label v-if="form.executionMode === 2" class="field-label full-width" for="web-url">WebURL <span class="required">*</span><input id="web-url" v-model="form.webUrl" class="text-input" maxlength="100" placeholder="../path 或 http(s)://…"></label>
          <label class="field-label check-field"><input v-model="form.privOption" type="checkbox"> PrivOption</label>
          <label class="field-label check-field"><input v-model="form.issueOption" type="checkbox"> IssueOption</label>
          <label v-if="form.issueOption" class="field-label" for="issue-table">IssueTable <span class="required">*</span><select id="issue-table" v-model="form.issueTable" class="text-input"><option value="">選擇 tbl 資料表</option><option v-for="tableName in issueTables" :key="tableName" :value="tableName">{{ tableName }}</option></select></label>
        </div>
        <p v-if="formError" class="form-error" role="alert">{{ formError }}</p>
        <p v-else class="form-hint">欄位驗證依 Form／DDL；路由內容僅顯示，DEV 不會執行。FunctionOrder 儲存後會依模組重排。</p>
        <footer class="dialog-actions"><button class="quiet-button" type="button" @click="editorOpen = false">取消</button><button class="secondary-button" type="button" @click="save(false)">套用</button><button class="primary-button" type="button" @click="save(true)">確認</button></footer>
      </section>
    </div>

    <div v-if="deleteDialogOpen" class="modal-backdrop" @click.self="deleteDialogOpen = false">
      <section class="dialog confirm-dialog" role="dialog" aria-modal="true" aria-labelledby="delete-function-title">
        <span class="section-kicker">DELETE FUNCTION</span><h2 id="delete-function-title">確認刪除 {{ deleteTargets.length }} 筆系統功能？</h2>
        <p>只會移除 DEV 合成資料並重排模組內順序；正式資料及關聯不會被觸碰。</p>
        <div class="target-list">{{ deleteTargets.map(row => row.functionNo).join('、') }}</div>
        <footer class="dialog-actions"><button class="quiet-button" type="button" @click="deleteDialogOpen = false">取消</button><button class="danger-button" type="button" @click="confirmDelete">確認刪除</button></footer>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </section>
</template>

<style scoped>
.system-function-page { min-height: 100%; padding: 28px clamp(18px, 3vw, 42px) 40px; color: #25384c; background: #f4f7fb; }
.page-heading, .heading-actions, .toolbar, .actions, .dialog-heading, .dialog-actions, .table-meta, .row-actions { display: flex; align-items: center; justify-content: space-between; gap: 12px; }
.page-heading { margin-bottom: 20px; }
.eyebrow, .section-kicker { color: #5b748d; font-size: 11px; font-weight: 800; letter-spacing: .12em; }
h1, h2, p { margin: 0; }
h1 { margin-top: 7px; font-size: clamp(24px, 3vw, 32px); }
h2 { margin-top: 5px; font-size: 19px; }
.page-heading p { margin-top: 7px; color: #738396; }
.dev-pill { padding: 6px 10px; border-radius: 999px; color: #22664c; background: #e4f4eb; font-size: 12px; font-weight: 700; }
.quiet-button, .secondary-button, .primary-button, .danger-button, .icon-button { border: 1px solid #cbd6e2; border-radius: 8px; padding: 9px 13px; color: #36506a; background: white; font: inherit; cursor: pointer; white-space: nowrap; }
.primary-button { border-color: #22699f; color: white; background: #22699f; }
.danger-button { border-color: #edcfcd; color: #9d3834; background: #fff8f7; }
button:disabled { opacity: .48; cursor: default; }
.catalog-card { border: 1px solid #dce5ef; border-radius: 14px; padding: 20px 22px; background: white; box-shadow: 0 8px 24px #2132470a; }
.toolbar { align-items: flex-end; flex-wrap: wrap; }
.search-field { flex: 1 1 330px; }
.search-field > label, .module-filter, .field-label { display: grid; gap: 7px; color: #50667d; font-size: 12px; font-weight: 700; }
.search-controls { display: flex; gap: 8px; margin-top: 6px; }
.text-input { width: 100%; min-width: 0; box-sizing: border-box; border: 1px solid #cbd6e2; border-radius: 7px; padding: 9px 10px; color: #263d54; background: white; font: inherit; }
.search-controls .text-input { max-width: 390px; }
.module-filter { min-width: 130px; }
.actions { justify-content: flex-end; flex-wrap: wrap; }
.table-meta { justify-content: flex-start; margin: 16px 0 9px; color: #708196; font-size: 12px; }
.admin-indicator { margin-left: auto; display: inline-flex; align-items: center; gap: 6px; }
.table-wrap { overflow: auto; border: 1px solid #dce5ef; border-radius: 9px; }
table { width: 100%; min-width: 1650px; border-collapse: collapse; font-size: 12px; }
th, td { padding: 10px 11px; border-bottom: 1px solid #e8eef4; text-align: left; white-space: nowrap; }
th { position: sticky; top: 0; color: #526b84; background: #f7f9fc; font-size: 11px; }
tbody tr { cursor: pointer; }
tbody tr:hover { background: #f5f9fd; }
tbody tr.active { background: #e8f3fb; }
tbody tr.disabled { color: #8996a4; }
tbody tr:last-child td { border-bottom: 0; }
.check-col { width: 32px; text-align: center; }
.mono { font-family: Consolas, 'SFMono-Regular', monospace; }
.order-cell { text-align: right; }
.state-chip { display: inline-block; padding: 3px 7px; border-radius: 99px; color: #28664d; background: #e8f6ee; font-size: 11px; }
.state-0 { color: #8a5a1e; background: #fff4dc; }
.state-off1 { color: #7c8792; background: #edf0f3; }
small { display: block; margin-top: 3px; color: #8190a0; font-size: 10px; }
.url-cell { max-width: 180px; overflow: hidden; text-overflow: ellipsis; }
.empty-state { padding: 32px; color: #8291a1; text-align: center; }
.row-actions { justify-content: flex-start; margin-top: 12px; color: #708196; font-size: 12px; }
.hint-inline { color: #7b8997; }
.feedback { margin-top: 12px; padding: 10px 12px; border-radius: 7px; color: #285e4a; background: #edf7f1; font-size: 12px; }
.scope-note { margin-top: 10px; color: #748497; font-size: 11px; line-height: 1.65; }
.modal-backdrop { position: fixed; z-index: 3000; inset: 0; display: grid; place-items: center; padding: 20px; background: #17283b66; }
.dialog { width: min(520px, 100%); max-height: min(88vh, 760px); overflow: auto; border: 1px solid #dbe4ed; border-radius: 14px; padding: 22px; background: white; box-shadow: 0 24px 75px #14273b33; }
.editor-dialog { width: min(760px, 100%); }
.dialog-heading { margin-bottom: 20px; }
.icon-button { padding: 3px 10px; font-size: 22px; }
.form-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 14px; }
.full-width { grid-column: 1 / -1; }
.check-field { display: flex; align-items: center; gap: 8px; min-height: 40px; }
.required { color: #b24a43; }
.form-error { margin-top: 14px; color: #a33732; font-size: 12px; }
.form-hint { margin-top: 14px; color: #748497; font-size: 12px; line-height: 1.6; }
.dialog-actions { justify-content: flex-end; margin-top: 20px; }
.confirm-dialog p { margin-top: 10px; color: #708196; line-height: 1.6; }
.target-list { margin-top: 14px; padding: 10px; border-radius: 7px; color: #465d73; background: #f4f7fb; font: 12px Consolas, monospace; }
.sr-only { position: absolute; width: 1px; height: 1px; padding: 0; margin: -1px; overflow: hidden; clip: rect(0, 0, 0, 0); white-space: nowrap; border: 0; }
@media (max-width: 760px) {
  .page-heading, .row-actions { align-items: flex-start; flex-direction: column; }
  .catalog-card { padding: 14px; }
  .actions { justify-content: flex-start; }
  .form-grid { grid-template-columns: 1fr; }
  .full-width { grid-column: auto; }
  .dialog-actions { flex-wrap: wrap; }
}
</style>
