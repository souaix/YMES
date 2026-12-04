<script setup lang="ts">
import { computed, onBeforeUnmount, ref, watch } from 'vue'

type FunctionRow = { key: string; moduleNo: string; moduleName: string; functionNo: string; functionName: string; formName: string; executionFile: string; fullPath: string }
type ControlRow = { id: string; moduleNo: string; functionNo: string; formName: string; controlType: string; controlName: string; updateDbFlag: 0 | 1; description: string }
type ControlTemplate = Omit<ControlRow, 'id' | 'moduleNo' | 'functionNo' | 'formName'>

const props = withDefaults(defineProps<{ currentUserNo?: string }>(), { currentUserNo: '' })
defineEmits<{ close: [] }>()

const functions: FunctionRow[] = [
  { key: 'SYS|SYS MODULE', moduleNo: 'SYS', moduleName: '系統管理', functionNo: 'SYS MODULE', functionName: '系統模組', formName: 'frmSYSModuleBasis', executionFile: 'SS_ModuleBasis.dll', fullPath: '系統管理 → 模組 → 系統模組' },
  { key: 'SYS|SYS FUNCTION', moduleNo: 'SYS', moduleName: '系統管理', functionNo: 'SYS FUNCTION', functionName: '系統功能', formName: 'frmSystemFunction', executionFile: 'SS_SystemFunction.dll', fullPath: '系統管理 → 模組 → 系統功能' },
  { key: 'SYS|SYS FUNCTION CONTROL', moduleNo: 'SYS', moduleName: '系統管理', functionNo: 'SYS FUNCTION CONTROL', functionName: '表單控制項設定', formName: 'frmSYSFunctionControl', executionFile: 'SS_FunctionControl.dll', fullPath: '系統管理 → 工具 → 表單控制項設定' },
  { key: 'WIP|LOT BASIS', moduleNo: 'WIP', moduleName: '在製品管理', functionNo: 'LOT BASIS', functionName: '批號基本資料', formName: 'frmLotBasis', executionFile: 'WP_LotBasis.dll', fullPath: '在製品管理 → 批號管理 → 批號基本資料' },
  { key: 'PRD|PRODUCT BASIS', moduleNo: 'PRD', moduleName: '產品管理', functionNo: 'PRODUCT BASIS', functionName: '產品基本資料', formName: 'frmProductBasis', executionFile: 'PD_ProductBasis.dll', fullPath: '產品管理 → 基本資料 → 產品基本資料' },
]

function template(controlType: string, controlName: string, description: string, updateDbFlag: 0 | 1 = 0): ControlTemplate {
  return { controlType, controlName, description, updateDbFlag }
}
const templates: Record<string, ControlTemplate[]> = {
  'SYS|SYS MODULE': [template('Button', 'btnQuery', '查詢', 0), template('Button', 'btnAdd', '新增', 1), template('Button', 'btnEdit', '修改', 1), template('Button', 'btnDelete', '刪除', 1), template('UltraTextEditor', 'txtModuleNo', '模組代號', 0), template('ComboBox', 'cboModuleState', '模組狀態', 0), template('Button', 'btnClose', '關閉', 0)],
  'SYS|SYS FUNCTION': [template('Button', 'btnQuery', '查詢', 0), template('Button', 'btnAdd', '新增功能', 1), template('Button', 'btnSaveAll', '整批儲存', 1), template('TextBox', 'txtFunctionNo', '功能代號', 0), template('ComboBox', 'cboModuleNo', '模組', 0), template('Button', 'btnClose', '關閉', 0)],
  'SYS|SYS FUNCTION CONTROL': [template('Button', 'btnQuery', '查詢', 0), template('Button', 'btnGenerate', '產生控制項', 1), template('Button', 'btnSaveAll', '儲存全部', 1), template('TextBox', 'txtKeyWord', '功能關鍵字', 0), template('ComboBox', 'cboModuleNo', '模組', 0), template('TabPage', 'tabControls', '控制項清單', 0), template('Button', 'btnClose', '關閉', 0)],
  'WIP|LOT BASIS': [template('Button', 'btnQuery', '查詢', 0), template('Button', 'btnAdd', '新增批號', 1), template('Button', 'btnSplitLot', '拆批', 1), template('Button', 'btnHold', 'Hold', 1), template('TextBox', 'txtLotNo', '批號', 0), template('Button', 'btnClose', '關閉', 0)],
  'PRD|PRODUCT BASIS': [template('Button', 'btnQuery', '查詢', 0), template('Button', 'btnAdd', '新增產品', 1), template('Button', 'btnApprove', '核准', 1), template('RichTextBox', 'txtDescription', '產品說明', 0), template('CheckBox', 'chkControlled', 'Controlled', 0), template('Button', 'btnClose', '關閉', 0)],
}

const savedRows: Record<string, ControlRow[]> = {
  'SYS|SYS MODULE': [
    { id: 'SYS|SYS MODULE|btnQuery', moduleNo: 'SYS', functionNo: 'SYS MODULE', formName: 'frmSYSModuleBasis', controlType: 'Button', controlName: 'btnQuery', updateDbFlag: 0, description: '查詢' },
    { id: 'SYS|SYS MODULE|btnAdd', moduleNo: 'SYS', functionNo: 'SYS MODULE', formName: 'frmSYSModuleBasis', controlType: 'Button', controlName: 'btnAdd', updateDbFlag: 1, description: '新增' },
    { id: 'SYS|SYS MODULE|btnEdit', moduleNo: 'SYS', functionNo: 'SYS MODULE', formName: 'frmSYSModuleBasis', controlType: 'Button', controlName: 'btnEdit', updateDbFlag: 1, description: '修改' },
    { id: 'SYS|SYS MODULE|btnClose', moduleNo: 'SYS', functionNo: 'SYS MODULE', formName: 'frmSYSModuleBasis', controlType: 'Button', controlName: 'btnClose', updateDbFlag: 0, description: '關閉視窗' },
  ],
  'SYS|SYS FUNCTION': [
    { id: 'SYS|SYS FUNCTION|btnQuery', moduleNo: 'SYS', functionNo: 'SYS FUNCTION', formName: 'frmSystemFunction', controlType: 'Button', controlName: 'btnQuery', updateDbFlag: 0, description: '查詢' },
    { id: 'SYS|SYS FUNCTION|btnSaveAll', moduleNo: 'SYS', functionNo: 'SYS FUNCTION', formName: 'frmSystemFunction', controlType: 'Button', controlName: 'btnSaveAll', updateDbFlag: 1, description: '儲存全部' },
  ],
}

const moduleOptions = [
  { moduleNo: '', moduleName: '全部模組' },
  { moduleNo: 'SYS', moduleName: 'SYS · 系統管理' },
  { moduleNo: 'WIP', moduleName: 'WIP · 在製品管理' },
  { moduleNo: 'PRD', moduleName: 'PRD · 產品管理' },
]
const moduleFilter = ref('')
const keywordInput = ref('')
const appliedKeywords = ref<string[]>([])
const selectedFunctionKey = ref('SYS|SYS MODULE')
const initialControlRows = (savedRows['SYS|SYS MODULE'] ?? []).map(row => ({ ...row }))
const controlRows = ref<ControlRow[]>(initialControlRows)
const savedBaseline = ref(JSON.stringify(initialControlRows))
const notice = ref('清單與控制項均為合成資料。產生控制項不會載入或執行任何 MES DLL。')
const currentUser = computed(() => props.currentUserNo.trim())
const activeFunction = computed(() => functions.find(row => row.key === selectedFunctionKey.value) ?? null)
const filteredFunctions = computed(() => functions.filter(row => !moduleFilter.value || row.moduleNo === moduleFilter.value).filter(row => !appliedKeywords.value.length || appliedKeywords.value.some(token => [row.moduleNo, row.functionNo, row.functionName, row.formName].some(value => value.toLocaleLowerCase().includes(token.toLocaleLowerCase())))).sort((a, b) => (a.moduleNo + a.functionNo).localeCompare(b.moduleNo + b.functionNo)))
const dirtyCount = computed(() => {
  const baseline = JSON.parse(savedBaseline.value || '[]') as ControlRow[]
  const oldById = new Map(baseline.map(row => [row.id, row]))
  return controlRows.value.filter(row => {
    const old = oldById.get(row.id)
    return !old || old.updateDbFlag !== row.updateDbFlag || old.description !== row.description
  }).length
})
const hasChanges = computed(() => dirtyCount.value > 0)

function warnBeforeUnload(event: BeforeUnloadEvent): void {
  event.preventDefault()
  event.returnValue = ''
}
watch(hasChanges, dirty => {
  if (dirty) window.addEventListener('beforeunload', warnBeforeUnload)
  else window.removeEventListener('beforeunload', warnBeforeUnload)
}, { flush: 'sync' })
onBeforeUnmount(() => window.removeEventListener('beforeunload', warnBeforeUnload))

function copyRows(rows: ControlRow[]): ControlRow[] { return rows.map(row => ({ ...row })) }
function setBaseline(): void { savedBaseline.value = JSON.stringify(controlRows.value) }
function confirmDiscard(): boolean {
  return !hasChanges.value || window.confirm('目前有未儲存的控制項修改，繼續將放棄草稿。是否繼續？')
}
defineExpose({ confirmLeave: confirmDiscard })
function loadFunction(row: FunctionRow, confirmed = false): void {
  if (!filteredFunctions.value.some(item => item.key === row.key) || row.key === selectedFunctionKey.value) return
  if (!confirmed && !confirmDiscard()) return
  selectedFunctionKey.value = row.key
  controlRows.value = copyRows(savedRows[row.key] ?? [])
  setBaseline()
  notice.value = row.formName + '：載入 ' + controlRows.value.length + ' 筆 DEV 合成設定；沒有呼叫 wsSYS.LoadSYSFunctionControl。'
}
function runQuery(): void {
  const nextKeywords = keywordInput.value.split(',').map(value => value.trim()).filter(Boolean)
  const matches = functions.filter(row => !moduleFilter.value || row.moduleNo === moduleFilter.value).filter(row => !nextKeywords.length || nextKeywords.some(token => [row.moduleNo, row.functionNo, row.functionName, row.formName].some(value => value.toLocaleLowerCase().includes(token.toLocaleLowerCase())))).sort((a, b) => (a.moduleNo + a.functionNo).localeCompare(b.moduleNo + b.functionNo))
  const stillVisible = matches.some(row => row.key === selectedFunctionKey.value)
  if (!stillVisible && !confirmDiscard()) return
  appliedKeywords.value = nextKeywords
  if (!stillVisible) {
    const first = matches[0]
    if (first) loadFunction(first, true)
    else { selectedFunctionKey.value = ''; controlRows.value = []; setBaseline() }
  }
}
function changeModule(event: Event): void {
  const select = event.target as HTMLSelectElement
  const next = select.value
  if (next === moduleFilter.value) return
  const visible = functions.some(row => row.key === selectedFunctionKey.value && (!next || row.moduleNo === next))
  if (!visible && !confirmDiscard()) { select.value = moduleFilter.value; return }
  moduleFilter.value = next
  if (!visible) {
    const first = filteredFunctions.value[0]
    if (first) loadFunction(first, true)
    else { selectedFunctionKey.value = ''; controlRows.value = []; setBaseline() }
  }
}
function clearSearch(): void { keywordInput.value = ''; appliedKeywords.value = []; moduleFilter.value = '' }

function generateControls(): void {
  const selected = activeFunction.value
  if (!selected || !filteredFunctions.value.some(row => row.key === selected.key) || !currentUser.value) return
  if (!confirmDiscard()) return
  if (!selected.formName || !selected.executionFile) { notice.value = 'Function 缺 FormName 或 ExecutionFile。'; return }
  const existing = copyRows(savedRows[selected.key] ?? [])
  const generated = templates[selected.key] ?? []
  for (const candidate of generated) {
    const current = existing.find(row => row.controlName === candidate.controlName)
    if (current) {
      // 原 Upd Core 對已存在列只更新 Description，不更新 UpdateDBFlag。
      current.description = candidate.description
    } else {
      existing.push({ id: selected.key + '|' + candidate.controlName, moduleNo: selected.moduleNo, functionNo: selected.functionNo, formName: selected.formName, ...candidate })
    }
  }
  savedRows[selected.key] = existing
  controlRows.value = copyRows(existing)
  setBaseline()
  notice.value = '已用固定 DEV manifest 模擬產生 ' + generated.length + ' 個控制項；新列已加入本頁記憶體，既有列只更新說明。沒有載入 DLL 或呼叫 wsSYS.UpdSYSFunctionControl。'
}
function saveChanges(): void {
  if (!currentUser.value || !activeFunction.value || !filteredFunctions.value.some(row => row.key === activeFunction.value?.key) || !hasChanges.value) { notice.value = '沒有待儲存的 DEV 變更。'; return }
  const savedCount = dirtyCount.value
  savedRows[activeFunction.value.key] = copyRows(controlRows.value)
  setBaseline()
  notice.value = '使用者 ' + currentUser.value + ' 的 ' + savedCount + ' 筆修改只已保存在本頁記憶體；沒有呼叫 wsSYS.EditSYSFunctionControl。'
}
function discardChanges(): void {
  if (activeFunction.value) controlRows.value = copyRows(savedRows[activeFunction.value.key] ?? [])
  setBaseline()
  notice.value = '已還原到本頁合成設定。'
}
</script>

<template>
  <main class="function-control-page">
    <header class="page-head"><div><p class="eyebrow">SYS / SS510 · DEV MOCK DATA</p><h1>表單控制項設定</h1><p class="subhead">依 Function 檢視控制項，設定是否納入群組控制與顯示說明。</p></div><span class="dev-badge">正式 API 未接</span></header>

    <section class="panel query-panel">
      <div class="query-grid">
        <label>模組<select :value="moduleFilter" @change="changeModule"><option v-for="option in moduleOptions" :key="option.moduleNo || 'all'" :value="option.moduleNo">{{ option.moduleName }}</option></select></label>
        <label>關鍵字（逗號分隔）<input v-model="keywordInput" type="search" placeholder="ModuleNo、FunctionNo、FormName 或名稱" @keydown.enter.prevent="runQuery" /></label>
        <div class="query-actions"><button type="button" class="primary" @click="runQuery">查詢</button><button type="button" @click="clearSearch">清除</button></div>
      </div>
      <p class="hint">原 Form 由 Module／關鍵字篩選 FunctionNo、FunctionName、FormName；每個關鍵字採 OR 比對。本頁 Function 和路徑都是合成範例。</p>
    </section>

    <section class="panel function-panel">
      <div class="section-head"><div><h2>Function 清單</h2><p>選取 Function 後載入控制項設定；依 ModuleNo、FunctionNo 排序。</p></div><span class="count-chip">{{ filteredFunctions.length }} 筆合成 Function</span></div>
      <div class="table-scroll function-table"><table><thead><tr><th>ModuleNo</th><th>FunctionNo</th><th>功能名稱</th><th>Full Path</th><th>FormName</th><th>ExecutionFile</th></tr></thead><tbody>
        <tr v-for="row in filteredFunctions" :key="row.key" :class="{ active: selectedFunctionKey === row.key }" @click="loadFunction(row)"><td>{{ row.moduleNo }}</td><td class="mono">{{ row.functionNo }}</td><td>{{ row.functionName }}</td><td>{{ row.fullPath }}</td><td class="mono">{{ row.formName }}</td><td class="mono">{{ row.executionFile }}</td></tr>
        <tr v-if="!filteredFunctions.length"><td colspan="6" class="empty">沒有符合條件的合成 Function</td></tr>
      </tbody></table></div>
    </section>

    <section class="panel control-panel">
      <div class="section-head control-heading"><div><h2>控制項設定</h2><p v-if="activeFunction">{{ activeFunction.moduleNo }} / {{ activeFunction.functionNo }} · {{ activeFunction.formName }} · {{ activeFunction.executionFile }}</p><p v-else>請選取 Function</p></div><div class="toolbar"><button type="button" :disabled="!activeFunction" @click="generateControls">產生控制項（DEV manifest）</button><button type="button" :disabled="!hasChanges" @click="discardChanges">還原</button><button type="button" class="primary" :disabled="!hasChanges" @click="saveChanges">儲存全部<span v-if="hasChanges">（{{ dirtyCount }}）</span></button></div></div>
      <div class="flag-explanation"><span class="flag-one">UpdateDB=1</span><span>納入群組控制清單：預設停用，使用者群組授予該 ControlName 後才啟用。</span><span class="flag-zero">UpdateDB=0</span><span>不受這項群組控制設定管理。</span></div>
      <div class="table-scroll"><table class="controls-table"><thead><tr><th>ControlType</th><th>ControlName</th><th>UpdateDB</th><th>Description</th></tr></thead><tbody>
        <tr v-for="row in controlRows" :key="row.id"><td>{{ row.controlType }}</td><td class="mono">{{ row.controlName }}</td><td><select v-model.number="row.updateDbFlag" :aria-label="'UpdateDB ' + row.controlName"><option :value="0">0 · 不受群組控制</option><option :value="1">1 · 群組可授權</option></select></td><td><input v-model="row.description" :aria-label="'Description ' + row.controlName" maxlength="300" /></td></tr>
        <tr v-if="!controlRows.length"><td colspan="4" class="empty">尚無設定列；可用 DEV manifest 模擬產生控制項。</td></tr>
      </tbody></table></div>
      <p class="message" role="status">{{ notice }}</p>
    </section>
  </main>
</template>

<style scoped>
.function-control-page { --ink:#172033; --muted:#65738a; --line:#dce3ec; --teal:#0f766e; max-width:1550px; margin:0 auto; padding:22px 26px 36px; color:var(--ink); }.page-head,.section-head,.toolbar { display:flex; align-items:center; }.page-head,.section-head { justify-content:space-between; gap:16px; }.page-head { margin-bottom:18px; }.page-head h1 { margin:2px 0 4px; font-size:1.65rem; }.eyebrow { margin:0; color:var(--teal); font-size:.72rem; font-weight:800; letter-spacing:.14em; }.subhead,.section-head p { margin:4px 0 0; color:var(--muted); font-size:.84rem; }.dev-badge,.count-chip { padding:6px 10px; border-radius:999px; color:#0f766e; background:#e6f5f2; font-size:.72rem; font-weight:750; white-space:nowrap; }.count-chip { color:#526178; background:#f1f4f8; }
.panel { min-width:0; margin-bottom:16px; padding:18px; background:#fff; border:1px solid var(--line); border-radius:14px; box-shadow:0 5px 16px #1e293b0a; }.query-grid { display:grid; grid-template-columns:220px minmax(260px,1fr) auto; align-items:end; gap:12px; }.query-grid label { display:grid; gap:6px; color:#47566d; font-size:.78rem; font-weight:700; }.query-grid select,.query-grid input,.controls-table select,.controls-table input { min-width:0; min-height:36px; padding:7px 9px; color:#263349; background:#fff; border:1px solid #ccd5e1; border-radius:7px; font:inherit; font-size:.78rem; font-weight:500; }.query-actions,.toolbar { display:flex; flex-wrap:wrap; gap:7px; }.hint { margin:10px 0 0; color:var(--muted); font-size:.74rem; line-height:1.5; }.section-head { margin-bottom:13px; }.section-head h2 { margin:0; font-size:1.03rem; }.function-table { max-height:280px; }
button { min-height:34px; padding:7px 11px; color:#243047; background:#fff; border:1px solid #ccd5e1; border-radius:7px; font:inherit; font-size:.77rem; font-weight:650; cursor:pointer; white-space:nowrap; }button:hover:not(:disabled) { border-color:#7aa9a2; color:var(--teal); }button:disabled { cursor:not-allowed; opacity:.45; }.primary { color:#fff; background:#0f766e; border-color:#0f766e; }.primary:hover:not(:disabled) { color:#fff; background:#0b615b; }
.table-scroll { overflow:auto; border:1px solid var(--line); border-radius:9px; }table { width:100%; min-width:860px; border-collapse:collapse; font-size:.74rem; }th,td { padding:9px 9px; text-align:left; border-bottom:1px solid #edf1f5; white-space:nowrap; }th { position:sticky; top:0; z-index:1; color:#516078; background:#f4f7fa; font-size:.68rem; }tbody tr { cursor:pointer; }tbody tr:hover { background:#f5faf9; }tbody tr.active { background:#eaf5f3; }.mono { color:#43516a; font-family:Consolas,monospace; font-size:.71rem; }.controls-table { min-width:760px; }.controls-table th:nth-child(1) { width:170px; }.controls-table th:nth-child(2) { width:210px; }.controls-table th:nth-child(3) { width:200px; }.controls-table select { width:190px; }.controls-table input { width:100%; }.flag-explanation { display:flex; flex-wrap:wrap; align-items:center; gap:8px; margin:0 0 12px; color:#526178; font-size:.73rem; }.flag-one,.flag-zero { padding:4px 7px; border-radius:6px; font-weight:750; }.flag-one { color:#854d0e; background:#fef3c7; }.flag-zero { color:#475569; background:#e2e8f0; }.empty { padding:28px; color:var(--muted); text-align:center; }.message { min-height:20px; margin:11px 0 0; color:var(--teal); font-size:.78rem; line-height:1.5; }
@media(max-width:900px) { .query-grid { grid-template-columns:1fr; }.section-head { align-items:flex-start; flex-direction:column; }.control-heading .toolbar { justify-content:flex-start; } }
@media(max-width:640px) { .function-control-page { padding:14px; }.page-head { align-items:flex-start; flex-direction:column; } }
</style>
