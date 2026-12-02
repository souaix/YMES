<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type AlertType = 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8
type AlertBasis = {
  alertNo: string
  alertName: string
  alertDBType: 0 | 1
  alertType: AlertType
  alertScript: string
  description: string
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean }>(), { developmentPreview: true })
const emit = defineEmits<{ close: [] }>()

const currentUser = 'DEV-1001'
const alertTypeOptions: { value: AlertType; label: string; requiredField: string; sampleValues: string[] }[] = [
  { value: 1, label: 'ERF', requiredField: 'ERFNo', sampleValues: ['ERF-202612-0041', 'ERF-202612-0042'] },
  { value: 2, label: '生產批（LOT）', requiredField: 'LotNo', sampleValues: ['LOT-26A1201-01', 'LOT-26A1201-02'] },
  { value: 3, label: '設備（EQP）', requiredField: 'EquipmentNo', sampleValues: ['EQP-ETCH-03', 'EQP-CVD-08'] },
  { value: 4, label: '配件（ACCESSORY）', requiredField: 'AccessoryNo', sampleValues: ['ACC-VALVE-012', 'ACC-RING-044'] },
  { value: 5, label: '工單（MO）', requiredField: 'MONo', sampleValues: ['MO-261202-001', 'MO-261202-002'] },
  { value: 6, label: '產品（PRODUCT）', requiredField: 'ProductNo', sampleValues: ['PRD-ALPHA', 'PRD-BETA'] },
  { value: 7, label: '作業站（OP）', requiredField: 'OPNo', sampleValues: ['OP-ETCH', 'OP-CLEAN'] },
  { value: 8, label: '物料（MATERIAL）', requiredField: 'MaterialNo', sampleValues: ['MAT-RESIN-01', 'MAT-CHEM-12'] },
]
const databaseOptions = [
  { value: 0, label: '即時資料庫' },
  { value: 1, label: '歷史資料庫' },
] as const
const scriptExamples: Record<AlertType, string> = {
  1: 'SELECT ERFNo FROM <approved-source>',
  2: 'SELECT LotNo FROM <approved-source>',
  3: 'SELECT EquipmentNo FROM <approved-source>',
  4: 'SELECT AccessoryNo FROM <approved-source>',
  5: 'SELECT MONo FROM <approved-source>',
  6: 'SELECT ProductNo FROM <approved-source>',
  7: 'SELECT OPNo FROM <approved-source>',
  8: 'SELECT MaterialNo FROM <approved-source>',
}
const fixtures = ref<AlertBasis[]>([
  { alertNo: 'ERF_OPEN', alertName: '未結案 ERF 清單', alertDBType: 0, alertType: 1, alertScript: 'SELECT ERFNo FROM tblWIPERFBasis WHERE IssueState = 2', description: '回傳待處理 ERF 編號供警示事件使用。', creator: 'DEV-1001', createDate: '2026-11-20 09:10', reviser: 'DEV-1001', reviseDate: '2026-12-01 15:28', dataStamp: 4 },
  { alertNo: 'LOT_ACTIVE', alertName: '線上生產批', alertDBType: 1, alertType: 2, alertScript: 'SELECT LotNo FROM tblWIPLotBasis WHERE LotStatus = 1', description: '歷史資料庫的生產批範例。', creator: 'DEV-2044', createDate: '2026-10-12 10:25', reviser: '', reviseDate: '', dataStamp: 1 },
  { alertNo: 'EQP_IDLE', alertName: '閒置設備清單', alertDBType: 0, alertType: 3, alertScript: 'SELECT EquipmentNo FROM tblEQPEquipmentBasis WHERE IssueState = 0', description: '以設備編號作為警示對象。', creator: 'DEV-1001', createDate: '2026-09-03 13:40', reviser: '', reviseDate: '', dataStamp: 2 },
])

const searchInput = ref('')
const appliedSearch = ref('')
const selectedIds = ref<string[]>([])
const feedback = ref('')
const editorOpen = ref(false)
const deleteConfirmOpen = ref(false)
const deleteTargetIds = ref<string[]>([])
const testResult = ref<{ ok: boolean; message: string; rows: Record<string, string>[] } | null>(null)
const mode = ref<'add' | 'edit' | 'copy'>('add')
const editor = ref<AlertBasis>(emptyBasis())
const mockHasRequiredField = ref(true)

function emptyBasis(): AlertBasis {
  return {
    alertNo: '', alertName: '', alertDBType: 0, alertType: 1,
    alertScript: scriptExamples[1], description: '', creator: currentUser, createDate: nowLabel(), reviser: '', reviseDate: '', dataStamp: 0,
  }
}
function nowLabel() {
  const value = new Date()
  return `${value.getFullYear()}-${String(value.getMonth() + 1).padStart(2, '0')}-${String(value.getDate()).padStart(2, '0')} ${String(value.getHours()).padStart(2, '0')}:${String(value.getMinutes()).padStart(2, '0')}`
}
function cloneBasis(row: AlertBasis): AlertBasis {
  return JSON.parse(JSON.stringify(row)) as AlertBasis
}

const typeInfo = computed(() => alertTypeOptions.find((item) => item.value === editor.value.alertType) ?? alertTypeOptions[0])
const filteredRows = computed(() => {
  const query = appliedSearch.value.trim().toLocaleUpperCase()
  return fixtures.value.filter((row) => !query || row.alertNo.toLocaleUpperCase().includes(query))
})
const selectedRows = computed(() => filteredRows.value.filter((row) => selectedIds.value.includes(row.alertNo)))
const singleSelected = computed(() => selectedRows.value.length === 1 ? selectedRows.value[0] : null)
const isDevPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const canOperateList = computed(() => isDevPreview.value && !editorOpen.value && !deleteConfirmOpen.value)
watch(isDevPreview, (enabled) => {
  if (!enabled) { editorOpen.value = false; deleteConfirmOpen.value = false; deleteTargetIds.value = []; selectedIds.value = []; testResult.value = null; feedback.value = '' }
}, { flush: 'sync' })
watch([editor, mockHasRequiredField], () => { testResult.value = null }, { deep: true, flush: 'sync' })
const requiredTypeLabel = (value: number) => alertTypeOptions.find((item) => item.value === value)?.label ?? '未定義'
const requiredFieldFor = (value: number) => alertTypeOptions.find((item) => item.value === value)?.requiredField ?? '—'
const databaseLabel = (value: number) => databaseOptions.find((item) => item.value === value)?.label ?? '—'

function applySearch() {
  if (!canOperateList.value) return
  appliedSearch.value = searchInput.value
  selectedIds.value = []
}
function toggleRow(alertNo: string) {
  if (!canOperateList.value || !filteredRows.value.some((row) => row.alertNo === alertNo)) return
  selectedIds.value = selectedIds.value.includes(alertNo) ? selectedIds.value.filter((item) => item !== alertNo) : [...selectedIds.value, alertNo]
}
function toggleAll() {
  if (!canOperateList.value) return
  selectedIds.value = filteredRows.value.length > 0 && filteredRows.value.every((row) => selectedIds.value.includes(row.alertNo)) ? [] : filteredRows.value.map((row) => row.alertNo)
}
function beginAdd() {
  if (!canOperateList.value) return
  mode.value = 'add'
  editor.value = emptyBasis()
  mockHasRequiredField.value = true
  testResult.value = null
  feedback.value = ''
  editorOpen.value = true
}
function beginEdit() {
  if (!canOperateList.value || !singleSelected.value) return
  mode.value = 'edit'
  editor.value = cloneBasis(singleSelected.value)
  editor.value.reviser = currentUser
  editor.value.reviseDate = nowLabel()
  mockHasRequiredField.value = true
  testResult.value = null
  feedback.value = ''
  editorOpen.value = true
}
function beginCopy() {
  if (!canOperateList.value || !singleSelected.value) return
  mode.value = 'copy'
  editor.value = cloneBasis(singleSelected.value)
  editor.value.alertNo = ''
  editor.value.creator = currentUser
  editor.value.createDate = nowLabel()
  editor.value.reviser = ''
  editor.value.reviseDate = ''
  editor.value.dataStamp = 0
  mockHasRequiredField.value = true
  testResult.value = null
  feedback.value = ''
  editorOpen.value = true
}
function closeEditor() {
  editorOpen.value = false
  testResult.value = null
}
function changeAlertType(value: AlertType) {
  editor.value.alertType = value
  editor.value.alertScript = scriptExamples[value]
  mockHasRequiredField.value = true
  testResult.value = null
}
function validateScript(): string {
  const alertNo = editor.value.alertNo.trim().toUpperCase()
  const script = editor.value.alertScript.trim()
  if (!alertNo) return '請輸入警示編號。'
  if (mode.value !== 'edit' && fixtures.value.some((row) => row.alertNo.toUpperCase() === alertNo)) return '警示編號已存在，請輸入其他編號。'
  if (!editor.value.alertName.trim()) return '請輸入警示名稱。'
  if (!databaseOptions.some((item) => item.value === editor.value.alertDBType)) return '請選擇資料庫類型。'
  if (!script) return '請輸入 Script。'
  const lowered = script.toLowerCase()
  if (!lowered.includes('select') || !lowered.includes('from') || lowered.lastIndexOf('from') === script.length - 4) return 'Script 需包含 SELECT 與 FROM，且 FROM 後需有資料來源。'
  if (!mockHasRequiredField.value) return `DEV 假資料結果缺少警示類型必要欄位 ${typeInfo.value.requiredField}。`
  return ''
}
function runDevValidation() {
  const error = validateScript()
  if (error) {
    testResult.value = { ok: false, message: error, rows: [] }
    return false
  }
  testResult.value = {
    ok: true,
    message: `DEV 只驗證 SELECT/FROM 文字及合成欄位 ${typeInfo.value.requiredField}；沒有執行或解析 Script。以下為固定假資料。`,
    rows: typeInfo.value.sampleValues.map((value) => ({ [typeInfo.value.requiredField]: value })),
  }
  return true
}
function saveBasis(closeAfterSave: boolean) {
  if (!isDevPreview.value || !editorOpen.value || deleteConfirmOpen.value) return
  if (!runDevValidation()) return
  const savingMode = mode.value
  const saved = cloneBasis(editor.value)
  saved.alertNo = saved.alertNo.trim().toUpperCase()
  saved.alertName = saved.alertName.trim()
  saved.alertScript = saved.alertScript.trim()
  saved.creator = mode.value === 'edit' ? saved.creator : currentUser
  saved.createDate = mode.value === 'edit' ? saved.createDate : nowLabel()
  if (savingMode === 'edit') {
    saved.reviser = currentUser
    saved.reviseDate = nowLabel()
    saved.dataStamp += 1
    fixtures.value = fixtures.value.map((row) => row.alertNo === editor.value.alertNo ? saved : row)
  } else {
    saved.reviser = ''
    saved.reviseDate = ''
    saved.dataStamp = 0
    fixtures.value.unshift(saved)
  }
  editor.value = cloneBasis(saved)
  mode.value = 'edit'
  selectedIds.value = filteredRows.value.some((row) => row.alertNo === saved.alertNo) ? [saved.alertNo] : []
  feedback.value = '已在本頁 DEV 假資料儲存警示設定；SQL 與查詢結果沒有送到資料庫。'
  if (closeAfterSave) closeEditor()
}
function requestDelete() {
  if (!canOperateList.value || !selectedRows.value.length) return
  deleteTargetIds.value = selectedRows.value.map((row) => row.alertNo)
  deleteConfirmOpen.value = true
}
function deleteSelected() {
  if (!isDevPreview.value || !deleteConfirmOpen.value) return
  let removed = 0
  for (const row of fixtures.value.filter((candidate) => deleteTargetIds.value.includes(candidate.alertNo))) {
    if (fixtures.value.some((candidate) => candidate.alertNo.toUpperCase() === row.alertNo.toUpperCase())) {
      fixtures.value = fixtures.value.filter((candidate) => candidate.alertNo !== row.alertNo)
      removed += 1
    }
  }
  feedback.value = `已在本頁 DEV 假資料刪除 ${removed} 筆警示設定。舊 Core 只刪警示資料主檔，未在此方法清理引用事件。`
  selectedIds.value = []
  deleteTargetIds.value = []
  deleteConfirmOpen.value = false
}

const modeLabel = computed(() => mode.value === 'edit' ? '修改警示資料' : mode.value === 'copy' ? '複製警示資料' : '新增警示資料')
</script>

<template>
  <main v-if="isDevPreview" class="basis-page">
    <div :inert="editorOpen || deleteConfirmOpen">
    <header class="page-head"><div><p class="eyebrow">IEW · IW102 · DEVELOPMENT PREVIEW</p><h1>警示資料設定</h1><p class="subtitle">維護事件類型、資料庫來源與對象查詢 Script</p></div><div class="head-actions"><span class="dev-pill">DEV 假資料</span><button class="button quiet" type="button" @click="emit('close')">返回選單</button></div></header>
    <div class="source-note"><strong>僅限 DEV 合成資料。</strong> 表單接受 SQL 文字但不會執行、解析或傳送至 Oracle／PostgreSQL；Test 與儲存均只做 SELECT/FROM 文字檢查和假資料欄位驗證。</div>
    <section class="toolbar panel"><form class="search" @submit.prevent="applySearch"><label for="basis-search">警示編號</label><input id="basis-search" v-model="searchInput" type="search" placeholder="輸入 AlertNo"/><button class="button primary" type="submit">查詢</button><button class="button" type="button" @click="searchInput = ''; applySearch()">清除</button></form><div class="toolbar-actions"><button class="button" type="button" @click="beginAdd">新增</button><button class="button" type="button" :disabled="!singleSelected" @click="beginEdit">修改</button><button class="button" type="button" :disabled="!singleSelected" @click="beginCopy">複製</button><button class="button danger" type="button" :disabled="selectedRows.length === 0" @click="requestDelete">刪除</button></div></section>
    <p v-if="feedback" class="feedback" role="status">{{ feedback }}</p>
    <section class="panel grid-panel"><div class="grid-heading"><div><p class="section-label">ALERT BASIS</p><h2>警示資料清單</h2></div><span>{{ filteredRows.length }} 筆合成資料</span></div><div class="table-scroll"><table><thead><tr><th><input aria-label="全選可見警示資料" type="checkbox" :checked="filteredRows.length > 0 && selectedIds.length === filteredRows.length" @change="toggleAll"/></th><th>警示編號</th><th>警示名稱</th><th>資料庫</th><th>警示類型</th><th>Script 摘要</th><th>說明</th><th>建立者</th><th>建立時間</th><th>修改者</th><th>修改時間</th><th>DataStamp</th></tr></thead><tbody>
      <tr v-for="row in filteredRows" :key="row.alertNo" :class="{ selected: selectedIds.includes(row.alertNo) }" @click="toggleRow(row.alertNo)"><td><input :aria-label="`選取 ${row.alertNo}`" type="checkbox" :checked="selectedIds.includes(row.alertNo)" @click.stop="toggleRow(row.alertNo)"/></td><td><strong>{{ row.alertNo }}</strong></td><td>{{ row.alertName }}</td><td>{{ databaseLabel(row.alertDBType) }}</td><td>{{ requiredTypeLabel(row.alertType) }} · {{ requiredFieldFor(row.alertType) }}</td><td><code class="script-summary">{{ row.alertScript }}</code></td><td>{{ row.description || '—' }}</td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td><td>{{ row.reviser || '—' }}</td><td>{{ row.reviseDate || '—' }}</td><td>{{ row.dataStamp }}</td></tr>
      <tr v-if="filteredRows.length === 0"><td class="empty" colspan="12">沒有符合 AlertNo 的警示資料。</td></tr>
    </tbody></table></div><footer class="grid-footer"><span>查詢欄位：AlertNo；多筆刪除逐筆執行。</span><span>舊 Form 的 Test 與儲存都會執行 Script；本 DEV 頁不會執行。</span></footer></section>
    </div>

    <div v-if="editorOpen" class="backdrop" role="presentation" @click.self="closeEditor"><section class="editor" role="dialog" aria-modal="true" :aria-label="modeLabel"><header class="editor-head"><div><p class="eyebrow">ALERT BASIS · {{ mode.toUpperCase() }}</p><h2>{{ modeLabel }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeEditor">×</button></header><div class="editor-body">
      <div class="form-grid"><label>警示編號<span class="required">*</span><input v-model="editor.alertNo" :readonly="mode === 'edit'" maxlength="80" @blur="editor.alertNo = editor.alertNo.toUpperCase()"/></label><label>警示名稱<span class="required">*</span><input v-model="editor.alertName" maxlength="120"/></label>
        <fieldset class="radio-group"><legend>資料庫類型<span class="required">*</span></legend><label v-for="db in databaseOptions" :key="db.value"><input v-model.number="editor.alertDBType" type="radio" :value="db.value"/>{{ db.label }}</label></fieldset>
        <label>警示類型<span class="required">*</span><select :value="editor.alertType" @change="changeAlertType(Number(($event.target as HTMLSelectElement).value) as AlertType)"><option v-for="option in alertTypeOptions" :key="option.value" :value="option.value">{{ option.label }}（{{ option.requiredField }}）</option></select></label>
        <label class="span-two">描述語言 Script<span class="required">*</span><textarea v-model="editor.alertScript" rows="7" spellcheck="false" placeholder="輸入 SELECT ... FROM ..."></textarea><small class="helper">舊 Form 依警示類型要求查詢結果包含 {{ typeInfo.requiredField }}。此 SQL 會在正式舊流程連接所選資料庫執行；本 DEV 頁只檢查文字與獨立的合成欄位開關。</small></label>
        <label class="span-two">說明<textarea v-model="editor.description" rows="3" maxlength="1000"></textarea></label>
        <div class="readonly-field"><span>建立者／建立時間</span><strong>{{ editor.creator }} · {{ editor.createDate }}</strong></div><div class="readonly-field"><span>修改者／修改時間 · DataStamp</span><strong>{{ editor.reviser || '—' }} · {{ editor.reviseDate || '—' }} · {{ editor.dataStamp }}</strong></div>
      </div>
      <section class="mock-section"><div class="mock-heading"><div><h3>DEV 假資料結果欄位</h3><p>此選項代替舊 Form 實際查詢後檢查 DataSet 欄位的步驟。</p></div><span class="mock-badge">NO SQL EXECUTION</span></div><label class="mock-field"><input v-model="mockHasRequiredField" type="checkbox"/> 合成結果包含必要欄位 <code>{{ typeInfo.requiredField }}</code></label><div v-if="testResult" class="test-result" :class="testResult.ok ? 'success' : 'failure'"><strong>{{ testResult.ok ? 'DEV 檢核通過' : 'DEV 檢核未通過' }}</strong><p>{{ testResult.message }}</p><div v-if="testResult.rows.length" class="result-table"><table><thead><tr><th>{{ typeInfo.requiredField }}</th></tr></thead><tbody><tr v-for="(row, index) in testResult.rows" :key="index"><td>{{ row[typeInfo.requiredField] }}</td></tr></tbody></table></div></div></section>
    </div><footer class="editor-foot"><span class="foot-note">儲存時會再執行同一組本機 DEV 檢核，不會連資料庫。</span><div class="footer-actions"><button class="button" type="button" @click="closeEditor">取消</button><button class="button" type="button" @click="saveBasis(false)">套用</button><button class="button primary" type="button" @click="saveBasis(true)">確定</button></div></footer></section></div>

    <div v-if="deleteConfirmOpen" class="backdrop confirm-backdrop" role="presentation" @click.self="deleteConfirmOpen = false"><section class="confirm-dialog" role="alertdialog" aria-modal="true"><p class="eyebrow">DELETE ALERT BASIS</p><h2>刪除選取警示資料？</h2><p>將在本頁 DEV 假資料逐筆刪除 {{ deleteTargetIds.length }} 筆。舊 Core 的 `DelAlertBasis` 只刪警示資料表，不負責移除事件引用。</p><ul><li v-for="id in deleteTargetIds" :key="id">{{ id }}</li></ul><footer><button class="button" type="button" @click="deleteConfirmOpen = false">取消</button><button class="button danger" type="button" @click="deleteSelected">確認刪除</button></footer></section></div>
    <footer class="page-footer">Development preview · local synthetic data · 不呼叫 QueryScript_Test、不讀取即時或歷史資料庫。</footer>
  </main>
  <section v-else class="basis-page"><h1>警示資料設定</h1><p>正式警示資料服務尚未接通。</p><button class="button quiet" type="button" @click="emit('close')">返回選單</button></section>
</template>

<style scoped>
.basis-page{min-height:100%;padding:28px 32px 22px;background:#f4f6fa;color:#182230;font-family:inherit}.page-head,.head-actions,.toolbar,.search,.toolbar-actions,.grid-heading,.grid-footer,.editor-head,.editor-foot,.footer-actions,.mock-heading{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-head{margin-bottom:18px}.eyebrow,.section-label{margin:0 0 7px;color:#52708d;font-size:11px;font-weight:800;letter-spacing:.13em}.page-head h1,.editor-head h2,.grid-heading h2,.confirm-dialog h2{margin:0;color:#172b42}.page-head h1{font-size:28px}.subtitle{margin:7px 0 0;color:#66788d}.dev-pill,.mock-badge{padding:5px 10px;border-radius:999px;background:#e4f3ec;color:#1d6948;font-size:11px;font-weight:800}.button{min-height:36px;padding:0 13px;border:1px solid #cad4df;border-radius:7px;background:#fff;color:#283b50;font:inherit;font-size:13px;font-weight:700;cursor:pointer}.button:hover:not(:disabled){border-color:#6b8dad;background:#f4f8fc}.button:disabled{cursor:not-allowed;opacity:.46}.button.primary{border-color:#1d5d88;background:#1d5d88;color:#fff}.button.primary:hover:not(:disabled){background:#174c71}.button.quiet{border-color:transparent;background:transparent;color:#536a80}.button.danger{border-color:#efced0;color:#a4353c}.button.danger:hover:not(:disabled){background:#fff4f4}.source-note{margin-bottom:14px;padding:12px 15px;border:1px solid #efdcaa;border-radius:10px;background:#fff8e5;color:#705a21;font-size:13px;line-height:1.6}.panel{border:1px solid #e0e6ee;border-radius:12px;background:#fff;box-shadow:0 4px 14px #172b4208}.toolbar{margin-bottom:14px;padding:13px 16px;flex-wrap:wrap}.search{justify-content:flex-start}.search label{font-size:13px;font-weight:700}.search input{width:230px;min-height:36px;padding:8px 10px;border:1px solid #ccd6e0;border-radius:7px;font:inherit}.toolbar-actions{flex-wrap:wrap}.feedback{margin:0 0 12px;padding:10px 13px;border-radius:8px;background:#fff8dd;color:#785b16;font-size:13px}.grid-panel{overflow:hidden}.grid-heading{padding:16px 18px 12px}.grid-heading h2{font-size:17px}.grid-heading>span{color:#718197;font-size:12px}.table-scroll{overflow:auto;max-height:calc(100vh - 335px)}table{width:100%;min-width:1280px;border-collapse:collapse;font-size:12px}th,td{padding:10px 9px;border-top:1px solid #e8edf2;text-align:left;vertical-align:middle;white-space:nowrap}th{position:sticky;top:0;z-index:1;background:#f6f8fb;color:#63758a;font-size:11px;font-weight:800}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbfe}tbody tr.selected{background:#edf5fc}td strong{color:#243b52}.script-summary{display:block;max-width:260px;overflow:hidden;color:#506579;text-overflow:ellipsis}.empty{text-align:center;color:#8290a1;padding:30px}.grid-footer{padding:11px 16px;color:#718197;font-size:11px}.backdrop{position:fixed;inset:0;z-index:40;display:grid;place-items:center;padding:24px;background:#14233880}.editor{display:flex;width:min(920px,100%);max-height:min(880px,94vh);flex-direction:column;overflow:hidden;border-radius:14px;background:#fff;box-shadow:0 24px 80px #071a2c45}.editor-head{padding:20px 24px 16px;border-bottom:1px solid #e8edf2}.editor-head h2{font-size:21px}.icon-button{width:34px;height:34px;border:1px solid #d7dfe8;border-radius:7px;background:#fff;color:#5d6c7c;font-size:22px;cursor:pointer}.editor-body{overflow:auto;padding:20px 24px}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:15px 18px}.form-grid label{display:flex;min-width:0;flex-direction:column;gap:6px;color:#53677c;font-size:12px;font-weight:700}.form-grid input,.form-grid select,.form-grid textarea{min-height:36px;box-sizing:border-box;padding:8px 10px;border:1px solid #ccd6e0;border-radius:7px;background:#fff;color:#24384e;font:inherit;font-size:13px}.form-grid textarea{resize:vertical}.form-grid input:read-only{background:#f2f4f6}.span-two{grid-column:span 2}.required{margin-left:4px;color:#be3c45}.radio-group{display:flex;align-items:center;gap:16px;margin:0;padding:10px 12px;border:1px solid #dce3eb;border-radius:8px}.radio-group legend{padding:0 5px;color:#53677c;font-size:12px;font-weight:700}.radio-group label{display:flex;flex-direction:row;align-items:center;gap:6px}.radio-group input,.mock-field input{min-height:auto}.helper{color:#75869a;font-size:11px;font-weight:400;line-height:1.6}.readonly-field{display:flex;flex-direction:column;gap:5px;color:#748397;font-size:11px}.readonly-field strong{color:#344a60;font-size:13px}.mock-section{margin-top:18px;padding:14px;border:1px solid #dfe7ed;border-radius:10px;background:#f9fbfc}.mock-heading h3{margin:0;color:#26435b;font-size:14px}.mock-heading p{margin:5px 0 0;color:#75869a;font-size:11px}.mock-badge{background:#e9eef3;color:#586e81;font-size:10px}.mock-field{display:flex;align-items:center;gap:8px;margin-top:14px;color:#445c72;font-size:12px}.mock-field code{padding:3px 6px;border-radius:5px;background:#e9eff5;color:#274966}.test-result{margin-top:12px;padding:11px 12px;border-radius:8px;font-size:12px}.test-result.success{border:1px solid #cce6d8;background:#f0faf4;color:#285f45}.test-result.failure{border:1px solid #efcece;background:#fff4f4;color:#8b3636}.test-result p{margin:6px 0 0;line-height:1.6}.result-table{margin-top:9px;overflow:hidden;border:1px solid #dce7df;border-radius:6px;background:#fff}.result-table table{min-width:0}.result-table th,.result-table td{padding:7px 9px}.editor-foot{min-height:58px;padding:10px 22px;border-top:1px solid #e8edf2}.footer-actions{justify-content:flex-end}.foot-note{color:#75869a;font-size:11px}.confirm-dialog{width:min(440px,100%);padding:22px;border-radius:12px;background:#fff;box-shadow:0 20px 70px #071a2c55}.confirm-dialog h2{font-size:19px}.confirm-dialog>p:not(.eyebrow){color:#6c7d90;font-size:13px;line-height:1.6}.confirm-dialog footer{display:flex;justify-content:flex-end;gap:9px;margin-top:20px}.page-footer{padding:16px 2px 0;color:#8190a2;font-size:11px}
@media(max-width:820px){.basis-page{padding:18px}.page-head,.toolbar{align-items:flex-start;flex-direction:column}.toolbar-actions{width:100%}.form-grid{grid-template-columns:1fr}.span-two{grid-column:auto}.grid-footer{align-items:flex-start;flex-direction:column}.editor-foot{align-items:flex-start;flex-direction:column}}
</style>
