<script setup lang="ts">
import { computed, ref, watch } from 'vue'

interface IssueFormControl {
  id: string
  moduleNo: string
  formName: string
  controlType: string
  controlName: string
  editFlag: boolean
  executionFile: string
}

interface ControlDefinition {
  controlType: string
  controlName: string
}

interface FormDefinition {
  formName: string
  controls: ControlDefinition[]
}

interface AssemblyDefinition {
  moduleNo: string
  fileName: string
  forms: FormDefinition[]
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const isDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const assemblies: AssemblyDefinition[] = [
  {
    moduleNo: 'SYS',
    fileName: 'SS_IssueStateChange.dll',
    forms: [{
      formName: 'frmIssueStateChange',
      controls: [
        { controlType: 'ComboBox', controlName: 'cboModuleNo' },
        { controlType: 'TextBox', controlName: 'txtCondition' },
        { controlType: 'UltraButton', controlName: 'btnFind' },
        { controlType: 'UltraButton', controlName: 'btnNext' },
        { controlType: 'RadioButton', controlName: 'rdoToUnfrozen' },
        { controlType: 'RadioButton', controlName: 'rdoToPending' },
        { controlType: 'RadioButton', controlName: 'rdoToActive' },
        { controlType: 'RadioButton', controlName: 'rdoToUnused' },
        { controlType: 'UltraButton', controlName: 'btnSelectAll' },
        { controlType: 'UltraButton', controlName: 'btnUnSelectAll' },
      ],
    }],
  },
  {
    moduleNo: 'SYS',
    fileName: 'SS_IssueForm.dll',
    forms: [{
      formName: 'frmIssueForm',
      controls: [
        { controlType: 'ComboBox', controlName: 'cboModuleNo' },
        { controlType: 'UltraButton', controlName: 'btnAdd' },
        { controlType: 'UltraButton', controlName: 'btnEdit' },
        { controlType: 'UltraButton', controlName: 'btnDel' },
      ],
    }],
  },
]

const seedControls: IssueFormControl[] = [
  { id: 'rule-001', moduleNo: 'SYS', formName: 'frmIssueStateChange', controlType: 'ComboBox', controlName: 'cboModuleNo', editFlag: false, executionFile: 'SS_IssueStateChange.dll' },
  { id: 'rule-002', moduleNo: 'SYS', formName: 'frmIssueStateChange', controlType: 'TextBox', controlName: 'txtCondition', editFlag: true, executionFile: 'SS_IssueStateChange.dll' },
  { id: 'rule-003', moduleNo: 'SYS', formName: 'frmIssueStateChange', controlType: 'UltraButton', controlName: 'btnFind', editFlag: true, executionFile: 'SS_IssueStateChange.dll' },
  { id: 'rule-004', moduleNo: 'SYS', formName: 'frmIssueStateChange', controlType: 'RadioButton', controlName: 'rdoToActive', editFlag: false, executionFile: 'SS_IssueStateChange.dll' },
  { id: 'rule-005', moduleNo: 'SYS', formName: 'frmIssueForm', controlType: 'ComboBox', controlName: 'cboModuleNo', editFlag: false, executionFile: 'SS_IssueForm.dll' },
  { id: 'rule-006', moduleNo: 'SYS', formName: 'frmIssueForm', controlType: 'UltraButton', controlName: 'btnAdd', editFlag: true, executionFile: 'SS_IssueForm.dll' },
  { id: 'rule-007', moduleNo: 'SYS', formName: 'frmIssueForm', controlType: 'UltraButton', controlName: 'btnEdit', editFlag: true, executionFile: 'SS_IssueForm.dll' },
]

const issueControls = ref<IssueFormControl[]>(seedControls.map((row) => ({ ...row })))
const mode = ref<'list' | 'editor'>('list')
const moduleFilter = ref('')
const searchText = ref('')
const selectedId = ref('')
const editing = ref(false)
const editorModule = ref('SYS')
const editorFile = ref('')
const editorFormName = ref('')
const editorControls = ref<Array<ControlDefinition & { editFlag: boolean }>>([])
const editorError = ref('')
const confirmDeleteOpen = ref(false)
const notice = ref('DEV 合成資料；清單、編輯與刪除只修改瀏覽器記憶體。')
type FormSnapshot = { moduleNo: string; formName: string; fingerprint: string }
const editorSnapshot = ref<FormSnapshot | null>(null)
const deleteSnapshot = ref<(FormSnapshot & { selectedId: string; count: number }) | null>(null)

const moduleOptions = computed(() => [...new Set(assemblies.map((item) => item.moduleNo))].sort())
const visibleFiles = computed(() => assemblies.filter((item) => item.moduleNo === editorModule.value))
const visibleForms = computed(() => visibleFiles.value.find((item) => item.fileName === editorFile.value)?.forms || [])
const displayedRows = computed(() => issueControls.value.filter((row) => {
  if (moduleFilter.value && row.moduleNo !== moduleFilter.value) return false
  const query = searchText.value.trim().toLowerCase()
  return !query || [row.moduleNo, row.formName, row.controlType, row.controlName, row.executionFile].some((value) => value.toLowerCase().includes(query))
}))
const selectedRow = computed(() => displayedRows.value.find((row) => row.id === selectedId.value) || null)
const formControlCount = computed(() => editorControls.value.length)
const enabledCount = computed(() => editorControls.value.filter((row) => row.editFlag).length)

function resetPreview(): void {
  issueControls.value = seedControls.map((row) => ({ ...row })); mode.value = 'list'
  moduleFilter.value = ''; searchText.value = ''; selectedId.value = ''; editing.value = false
  editorModule.value = 'SYS'; editorFile.value = ''; editorFormName.value = ''; editorControls.value = []
  editorError.value = ''; confirmDeleteOpen.value = false; editorSnapshot.value = null; deleteSnapshot.value = null
  notice.value = 'DEV 合成資料；清單、編輯與刪除只修改瀏覽器記憶體。'
}
watch([isDevelopmentPreview, () => props.currentUserNo], resetPreview, { flush: 'sync' })
watch([moduleFilter, searchText], () => {
  if (selectedId.value && !displayedRows.value.some((row) => row.id === selectedId.value)) selectedId.value = ''
}, { flush: 'sync' })

function formFingerprint(moduleNo: string, formName: string): string {
  return JSON.stringify(issueControls.value.filter((row) => row.moduleNo === moduleNo && row.formName === formName))
}
function snapshotForm(moduleNo: string, formName: string): FormSnapshot {
  return { moduleNo, formName, fingerprint: formFingerprint(moduleNo, formName) }
}

function editFlagLabel(value: boolean): string { return value ? 'True · 可編輯' : 'False · 唯讀' }

function selectRow(id: string): void {
  if (!isDevelopmentPreview.value || mode.value !== 'list' || confirmDeleteOpen.value || !displayedRows.value.some((row) => row.id === id)) return
  selectedId.value = id
}

function openAdd(): void {
  if (!isDevelopmentPreview.value || mode.value !== 'list' || confirmDeleteOpen.value) return
  mode.value = 'editor'
  editing.value = false
  editorModule.value = moduleOptions.value[0] || ''
  editorFile.value = ''
  editorFormName.value = ''
  editorControls.value = []
  editorError.value = ''
  editorSnapshot.value = null
  notice.value = '新增範例：選擇 Module、ExecutionFile、Form，再設定每個控制項的 EditFlag。'
}

function loadFormControls(formName: string): void {
  if (!isDevelopmentPreview.value || mode.value !== 'editor' || confirmDeleteOpen.value || (editing.value && formName !== editorFormName.value)) return
  editorFormName.value = formName
  const definition = visibleForms.value.find((item) => item.formName === formName)
  if (!definition) {
    editorControls.value = []
    return
  }
  const saved = issueControls.value.filter((item) => item.moduleNo === editorModule.value && item.formName === formName)
  editorControls.value = definition.controls.map((item) => {
    const old = saved.find((entry) => entry.controlType === item.controlType && entry.controlName === item.controlName)
    return { ...item, editFlag: old?.editFlag ?? false }
  })
  editorError.value = ''
}

function openEdit(): void {
  if (!isDevelopmentPreview.value || mode.value !== 'list' || confirmDeleteOpen.value || !selectedRow.value) return
  const source = selectedRow.value
  mode.value = 'editor'
  editing.value = false
  editorModule.value = source.moduleNo
  editorFile.value = source.executionFile
  editorError.value = ''
  loadFormControls(source.formName)
  editing.value = true
  editorSnapshot.value = snapshotForm(source.moduleNo, source.formName)
  notice.value = '編輯範例：Module、ExecutionFile 和 Form 固定；更新整份 Form 的控制項設定。'
}

function changeEditorModule(): void {
  editorFile.value = ''
  editorFormName.value = ''
  editorControls.value = []
  editorError.value = ''
}

function changeEditorFile(): void {
  editorFormName.value = ''
  editorControls.value = []
  editorError.value = ''
}

function persistForm(closeAfterSave: boolean): void {
  if (!isDevelopmentPreview.value || mode.value !== 'editor' || confirmDeleteOpen.value) return
  editorError.value = ''
  if (!editorModule.value || !editorFile.value || !editorFormName.value) {
    editorError.value = '請先選擇 Module、ExecutionFile 與 Form。'
    return
  }
  if (!editorControls.value.length) {
    editorError.value = '此 Form 沒有可設定的控制項。'
    return
  }
  const definition = visibleForms.value.find((item) => item.formName === editorFormName.value)
  if (!definition || definition.controls.length !== editorControls.value.length || definition.controls.some((item, index) =>
    item.controlName !== editorControls.value[index]?.controlName || item.controlType !== editorControls.value[index]?.controlType)) {
    editorError.value = 'Form 或控制項已變更，請重新開啟。'; return
  }
  const current = formFingerprint(editorModule.value, editorFormName.value)
  if (editing.value) {
    if (!editorSnapshot.value || editorSnapshot.value.moduleNo !== editorModule.value || editorSnapshot.value.formName !== editorFormName.value || editorSnapshot.value.fingerprint !== current) {
      editorError.value = '原設定已變更，請重新開啟。'; return
    }
  } else if (issueControls.value.some((row) => row.moduleNo === editorModule.value && row.formName === editorFormName.value)) {
    editorError.value = '此 Form 已有設定，請使用 Edit。'; return
  }

  const nextRows = editorControls.value.map((item, index) => ({
    ...item,
    id: editorModule.value + '-' + editorFormName.value + '-' + item.controlName + '-' + String(Date.now()) + '-' + index,
    moduleNo: editorModule.value,
    formName: editorFormName.value,
    executionFile: editorFile.value,
  }))
  issueControls.value = [
    ...issueControls.value.filter((row) => row.moduleNo !== editorModule.value || row.formName !== editorFormName.value),
    ...nextRows,
  ]
  selectedId.value = nextRows.find((row) => displayedRows.value.some((visible) => visible.id === row.id))?.id || ''
  editing.value = true
  editorSnapshot.value = snapshotForm(editorModule.value, editorFormName.value)
  notice.value = 'DEV 模擬已儲存 ' + nextRows.length + ' 個控制項設定；EditFlag=1 為允許修改。'
  if (closeAfterSave) mode.value = 'list'
}

function closeEditor(): void {
  if (!isDevelopmentPreview.value || confirmDeleteOpen.value) return
  mode.value = 'list'
  editorError.value = ''
  editorSnapshot.value = null
}

function requestDelete(): void {
  if (!isDevelopmentPreview.value || mode.value !== 'list' || confirmDeleteOpen.value || !selectedRow.value) return
  const source = selectedRow.value
  deleteSnapshot.value = { ...snapshotForm(source.moduleNo, source.formName), selectedId: source.id,
    count: issueControls.value.filter((row) => row.moduleNo === source.moduleNo && row.formName === source.formName).length }
  confirmDeleteOpen.value = true
}

function confirmDelete(): void {
  const snapshot = deleteSnapshot.value
  if (!isDevelopmentPreview.value || !confirmDeleteOpen.value || !snapshot || !selectedRow.value || selectedRow.value.id !== snapshot.selectedId ||
      selectedRow.value.moduleNo !== snapshot.moduleNo || selectedRow.value.formName !== snapshot.formName ||
      formFingerprint(snapshot.moduleNo, snapshot.formName) !== snapshot.fingerprint) {
    confirmDeleteOpen.value = false; deleteSnapshot.value = null; notice.value = '刪除目標已變更，請重新選取。'; return
  }
  const moduleNo = snapshot.moduleNo
  const formName = snapshot.formName
  const deletedCount = issueControls.value.filter((row) => row.moduleNo === moduleNo && row.formName === formName).length
  issueControls.value = issueControls.value.filter((row) => row.moduleNo !== moduleNo || row.formName !== formName)
  selectedId.value = ''
  confirmDeleteOpen.value = false
  deleteSnapshot.value = null
  notice.value = 'DEV 模擬已刪除整份 Form 的 ' + deletedCount + ' 筆控制項設定。'
}
</script>

<template>
  <main v-if="isDevelopmentPreview" class="issue-form-page">
    <div :inert="confirmDeleteOpen">
    <header class="page-head">
      <div><p class="eyebrow">SYS SS503 · ISSUE FORM</p><h1>簽核控制表單</h1><p>設定 IssueState 為 Active／Unused 時可編輯的表單控制項。</p></div>
      <button class="close-button" @click="emit('close')">Close</button>
    </header>
    <p class="dev-banner">{{ notice }}<span>僅 DEV 範例；不載入本機程式集、不呼叫 Service 或資料庫。</span></p>

    <section v-if="mode === 'list'" class="panel">
      <div class="toolbar">
        <label>Module No<select v-model="moduleFilter"><option value="">ALL</option><option v-for="module in moduleOptions" :key="module" :value="module">{{ module }}</option></select></label>
        <label class="search">Find<input v-model="searchText" placeholder="Module／Form／Control／File"></label>
        <span class="spacer"></span>
        <button class="primary" @click="openAdd">Add</button>
        <button :disabled="!selectedRow" @click="openEdit">Edit</button>
        <button class="danger" :disabled="!selectedRow" @click="requestDelete">Delete</button>
        <button @click="emit('close')">Close</button>
      </div>
      <div class="table-wrap main-grid"><table><thead><tr><th>ModuleNo</th><th>FormName</th><th>ControlType</th><th>ControlName</th><th>EditFlag</th><th>ExecutionFile</th></tr></thead><tbody>
        <tr v-for="row in displayedRows" :key="row.id" :class="{ selected: selectedId === row.id }" @click="selectRow(row.id)" @dblclick="openEdit">
          <td>{{ row.moduleNo }}</td><td>{{ row.formName }}</td><td>{{ row.controlType }}</td><td>{{ row.controlName }}</td><td><span class="flag" :class="{ allowed: row.editFlag }">{{ editFlagLabel(row.editFlag) }}</span></td><td>{{ row.executionFile }}</td>
        </tr>
        <tr v-if="!displayedRows.length"><td colspan="6" class="empty">沒有符合篩選的合成資料。</td></tr>
      </tbody></table></div>
      <div class="grid-footer"><span>{{ displayedRows.length }} 筆控制項規則</span><span>新增與編輯以 ModuleNo + FormName 替換整份設定；刪除也按整份 Form 執行。</span></div>
    </section>

    <section v-else class="panel editor-panel">
      <div class="section-head"><div><h2>{{ editing ? 'Edit Form Controls' : 'Add Form Controls' }}</h2><p>先選 Module、程式集與 Form，再勾選 EditFlag。</p></div><button @click="closeEditor">Close</button></div>
      <div class="editor-pickers">
        <label>Module No<select v-model="editorModule" :disabled="editing" @change="changeEditorModule"><option v-for="module in moduleOptions" :key="module" :value="module">{{ module }}</option></select></label>
        <label>ExecutionFile<select v-model="editorFile" :disabled="editing" @change="changeEditorFile"><option value="">請選擇</option><option v-for="file in visibleFiles" :key="file.fileName" :value="file.fileName">{{ file.fileName }}</option></select></label>
      </div>
      <div class="editor-columns">
        <article class="inner-card"><h3>Form Name <small>只列出 frm 開頭的 Form</small></h3><div class="form-list">
          <button v-for="form in visibleForms" :key="form.formName" :class="{ active: editorFormName === form.formName }" :disabled="!editorFile || editing" @click="loadFormControls(form.formName)">{{ form.formName }}</button>
          <p v-if="editorFile && !visibleForms.length" class="empty">所選程式集沒有合成 Form。</p>
          <p v-if="!editorFile" class="empty">請先選擇 ExecutionFile。</p>
        </div></article>
        <article class="inner-card control-list"><h3>Editable Controls <small>{{ formControlCount }} 項可設定 · {{ enabledCount }} 項允許修改</small></h3>
          <div class="table-wrap"><table><thead><tr><th>EditFlag</th><th>ControlType</th><th>ControlName</th></tr></thead><tbody>
            <tr v-for="control in editorControls" :key="control.controlType + control.controlName">
              <td><label class="check-cell"><input v-model="control.editFlag" type="checkbox"><span>{{ control.editFlag ? 'True' : 'False' }}</span></label></td><td>{{ control.controlType }}</td><td>{{ control.controlName }}</td>
            </tr>
            <tr v-if="!editorControls.length"><td colspan="3" class="empty">選擇 Form 後載入控制項。</td></tr>
          </tbody></table></div>
        </article>
      </div>
      <p class="helper">來源排除 Creator／CreateDate／Reviser／ReviseDate 文字欄與 Close／Cancel／Exit／Confirm／Apply／OK 按鈕；其他支援控制項遞迴列出。</p>
      <p v-if="editorError" class="error">{{ editorError }}</p>
      <div class="actions"><span class="helper">EditFlag=1：允許編輯；0：保持唯讀。</span><span class="spacer"></span><button @click="closeEditor">Cancel</button><button @click="persistForm(false)">Apply</button><button class="primary" @click="persistForm(true)">Confirm</button></div>
    </section>

    </div>
    <div v-if="confirmDeleteOpen" class="overlay">
      <section class="confirm-dialog" role="dialog" aria-modal="true" aria-labelledby="delete-title">
        <p class="eyebrow">DEV MOCK ONLY</p><h2 id="delete-title">刪除整份表單設定？</h2>
        <p>來源按 ModuleNo + FormName 刪除該 Form 的全部控制項規則。選取的控制項只是定位整份設定。</p>
        <p>目標：{{ deleteSnapshot?.moduleNo }} / {{ deleteSnapshot?.formName }}，共 {{ deleteSnapshot?.count }} 筆 DEV 規則。</p>
        <div class="actions"><button @click="confirmDeleteOpen = false; deleteSnapshot = null">Cancel</button><button class="danger" @click="confirmDelete">Delete Form Rules</button></div>
      </section>
    </div>
  </main>
  <main v-else class="preview-off">此模組只提供 DEV 假資料預覽。</main>
</template>

<style scoped>
.issue-form-page{height:100%;overflow:auto;padding:22px 25px;background:#f2f5f8;color:#273b4d;font:13px/1.45 "Segoe UI",Arial,sans-serif}
.page-head,.toolbar,.section-head,.actions{display:flex;align-items:center;gap:10px}.page-head,.section-head{justify-content:space-between}.page-head{margin-bottom:12px}.page-head h1{margin:2px 0;font-size:25px}.page-head p{margin:3px 0;color:#748597}.eyebrow{margin:0;color:#6e879a;font-size:10px;font-weight:800;letter-spacing:.13em}
button,select,input{font:inherit}button{border:1px solid #c9d4dd;border-radius:5px;padding:7px 11px;background:#fff;color:#344e63;cursor:pointer}button:hover:not(:disabled){background:#f4f8fa}button:disabled{opacity:.48;cursor:not-allowed}.primary{border-color:#2875a9;background:#2875a9;color:white}.danger{border-color:#d4a6a2;color:#a74640;background:#fffafa}.close-button{align-self:flex-start}
.dev-banner{display:flex;flex-direction:column;gap:3px;margin:8px 0 13px;padding:9px 12px;border:1px solid #c8d9e4;border-radius:6px;background:#eaf3f8;color:#3f6078;font-size:11px}.dev-banner span{color:#6d8597;font-size:10px}
.panel{padding:15px;border:1px solid #d6dfe6;border-radius:7px;background:white;box-shadow:0 2px 8px #29445b0a}.toolbar{flex-wrap:wrap;margin-bottom:12px}.toolbar label,.editor-pickers label{display:flex;flex-direction:column;gap:4px;color:#6e8191;font-size:10px}.toolbar select,.editor-pickers select,.toolbar input{min-width:145px;border:1px solid #cad5dd;border-radius:4px;padding:7px;background:#fff;color:#354c60}.toolbar .search input{min-width:210px}.spacer{flex:1}
.table-wrap{width:100%;overflow:auto;border:1px solid #dce3e8;border-radius:5px}.table-wrap table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:10px}.table-wrap th{position:sticky;top:0;z-index:1;background:#edf2f5;color:#5e7487;text-align:left;font-size:9px}.table-wrap th,.table-wrap td{padding:8px 10px;border-bottom:1px solid #edf0f2}.main-grid tbody tr{cursor:pointer}.main-grid tbody tr:hover,.main-grid tbody tr.selected{background:#eef7fb}.main-grid tbody tr.selected{box-shadow:inset 3px 0 #3887b1}.flag{color:#748493}.flag.allowed{color:#2a8060;font-weight:650}.grid-footer{display:flex;justify-content:space-between;gap:12px;margin-top:8px;color:#87949f;font-size:9px}.empty{padding:18px!important;text-align:center;color:#8996a1}
.section-head{align-items:flex-start;margin-bottom:14px}.section-head h2{margin:0;font-size:15px}.section-head p{margin:3px 0;color:#7b8c99;font-size:10px}.editor-pickers{display:flex;gap:12px;margin-bottom:12px}.editor-pickers select{min-width:220px}.editor-columns{display:grid;grid-template-columns:minmax(190px,.7fr) minmax(0,1.5fr);gap:10px}.inner-card{min-width:0;padding:11px;border:1px solid #dce3e8;border-radius:6px;background:#fbfcfd}.inner-card h3{display:flex;justify-content:space-between;gap:8px;margin:0 0 9px;font-size:11px}.inner-card h3 small{color:#87949f;font-size:9px;font-weight:400}.form-list{display:grid;gap:5px}.form-list button{text-align:left}.form-list button.active{border-color:#90b2c8;background:#edf6fb;color:#1e618a}.control-list .table-wrap{max-height:340px}.check-cell{display:flex;align-items:center;gap:6px}.check-cell input{accent-color:#2875a9}.helper{margin:10px 0;color:#7d8c98;font-size:10px}.error{color:#b34540;font-size:11px}.actions{margin-top:13px}.actions .spacer{flex:1}
.overlay{position:fixed;inset:0;z-index:1200;display:grid;place-items:center;padding:18px;background:#17293b99}.confirm-dialog{width:min(480px,94vw);padding:20px;border:1px solid #bbc8d1;border-radius:8px;background:#fff;box-shadow:0 18px 55px #10243755}.confirm-dialog h2{margin:5px 0 12px;font-size:17px}.confirm-dialog p{color:#52687a;font-size:12px}.confirm-dialog .actions{justify-content:flex-end}.preview-off{height:100%;display:grid;place-items:center;color:#83919c}
@media(max-width:760px){.issue-form-page{padding:12px}.toolbar,.editor-pickers{align-items:stretch;flex-direction:column}.toolbar .search input,.editor-pickers select{width:100%;box-sizing:border-box}.editor-columns{grid-template-columns:1fr}.grid-footer{flex-direction:column}.actions{flex-wrap:wrap}.actions .spacer{display:none}}
</style>
