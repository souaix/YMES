<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type EditMode = 'add' | 'edit' | 'copy'
type ConvertRow = {
  documentField: string
  conversionField: string
  orgRecipeNo: string
  description: string
  issueState: IssueState
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const isDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUserNo = computed(() => props.currentUserNo.trim() || 'DEV01')
const fixtureDate = '2026-12-02'
const stateLabels: Record<IssueState, string> = { 0: 'Unfrozen', 1: 'Pending', 2: 'Active', '-1': 'Unused' }

function makeRow(documentField: string, conversionField: string, orgRecipeNo: string, description: string, issueState: IssueState, dataStamp: number, creator: string, time: string, reviser = ''): ConvertRow {
  return { documentField, conversionField, orgRecipeNo, description, issueState, creator, createDate: `${fixtureDate} ${time}`, reviser, reviseDate: reviser ? `${fixtureDate} ${time}` : '', dataStamp }
}

const rows = ref<ConvertRow[]>([
  makeRow('DEV_LOT_SOURCE', 'LOT_ID', 'DEV_RECIPE_A', 'DEV 樣板：生產批欄位對應', 0, 2, 'DEV02', '08:10:00'),
  makeRow('DEV_WAFER_SOURCE', 'WAFER_ID', 'DEV_RECIPE_A', 'DEV 樣板：晶圓欄位對應', 1, 1, 'DEV03', '08:30:00'),
  makeRow('DEV_EQUIPMENT_SOURCE', 'EQUIPMENT_NO', 'DEV_RECIPE_B', 'DEV 樣板：設備欄位對應', 2, 4, 'DEV01', '09:00:00', 'DEV02'),
  makeRow('DEV_UNUSED_SOURCE', 'OLD_FIELD', 'DEV_RECIPE_OLD', 'DEV 樣板：已停用的舊對應', -1, 6, 'DEV04', '09:20:00', 'DEV01'),
  makeRow('DEV_PARAMETER_SOURCE', 'PARAMETER_1', 'DEV_RECIPE_C', 'DEV 樣板：參數因子欄位', 0, 0, 'DEV01', '09:45:00'),
])
const seedRows = rows.value.map((row) => ({ ...row }))

const issueStateFilter = ref<IssueState>(0)
const searchDraft = ref('')
const searchApplied = ref('')
const selectedDocumentFields = ref<string[]>([])
const activeDocumentField = ref('')
const workflowConfigured = ref(true)
const notice = ref('DEV 假資料；不連資料庫、不執行 AutoLoader，也不讀取匯入檔案。')
const audit = ref<string[]>(['載入 5 筆合成欄名轉換資料。'])
const fixtureTime = () => new Date().toLocaleString('sv-SE', { hour12: false }).replace('T', ' ')
const filteredRows = computed(() => rows.value
  .filter((row) => row.issueState === issueStateFilter.value)
  .filter((row) => !searchApplied.value || row.documentField.toUpperCase().includes(searchApplied.value.toUpperCase()))
  .sort((a, b) => a.documentField.localeCompare(b.documentField)))
const selectedRows = computed(() => selectedDocumentFields.value.map((key) => filteredRows.value.find((row) => row.documentField === key)).filter((row): row is ConvertRow => Boolean(row)))
const activeRow = computed(() => selectedRows.value.length === 1 && selectedRows.value[0]?.documentField === activeDocumentField.value ? selectedRows.value[0] : null)
const allVisibleSelected = computed(() => filteredRows.value.length > 0 && filteredRows.value.every((row) => selectedDocumentFields.value.includes(row.documentField)))
const canApprove = computed(() => selectedRows.value.length > 0 && selectedRows.value.every((row) => row.issueState === 0))
const canDelete = computed(() => selectedRows.value.length > 0 && selectedRows.value.every((row) => row.issueState === 0 || row.issueState === 2 || row.issueState === -1))
const canCompleteWorkflow = computed(() => selectedRows.value.length > 0 && selectedRows.value.every((row) => row.issueState === 1))

const editorOpen = ref(false)
const deleteConfirmOpen = ref(false)
const approveConfirmOpen = ref(false)
const editMode = ref<EditMode>('add')
const editSnapshot = ref<ConvertRow | null>(null)
const editorError = ref('')
const deleteSnapshot = ref<string[]>([])
const workflowSnapshot = ref<string[]>([])
const deleteFingerprint = ref('')
const workflowFingerprint = ref('')
const workflowConfiguredSnapshot = ref(true)
const form = reactive({ documentField: '', conversionField: '', orgRecipeNo: '', description: '' })
const editorTitle = computed(() => ({ add: '新增欄名轉換', edit: '編輯欄名轉換', copy: '複製欄名轉換' })[editMode.value])
const queryDirty = computed(() => searchDraft.value.trim() !== searchApplied.value)
const modalOpen = computed(() => editorOpen.value || deleteConfirmOpen.value || approveConfirmOpen.value)

function resetPreview(): void {
  rows.value = seedRows.map((row) => ({ ...row })); issueStateFilter.value = 0; searchDraft.value = ''; searchApplied.value = ''
  selectedDocumentFields.value = []; activeDocumentField.value = ''; workflowConfigured.value = true
  editorOpen.value = false; deleteConfirmOpen.value = false; approveConfirmOpen.value = false; editMode.value = 'add'; editSnapshot.value = null
  editorError.value = ''; deleteSnapshot.value = []; workflowSnapshot.value = []; deleteFingerprint.value = ''; workflowFingerprint.value = ''; workflowConfiguredSnapshot.value = true
  Object.assign(form, { documentField: '', conversionField: '', orgRecipeNo: '', description: '' })
  notice.value = 'DEV 假資料；不連資料庫、不執行 AutoLoader，也不讀取匯入檔案。'
  audit.value = ['載入 5 筆合成欄名轉換資料。']
}
watch([isDevelopmentPreview, () => props.currentUserNo], resetPreview, { flush: 'sync' })
watch(searchDraft, () => { selectedDocumentFields.value = []; activeDocumentField.value = '' }, { flush: 'sync' })
function fingerprint(keys: string[]): string { return JSON.stringify(keys.map((key) => rows.value.find((row) => row.documentField === key) ?? null)) }
function sameSelection(keys: string[], expected: string): boolean {
  return JSON.stringify(selectedDocumentFields.value) === JSON.stringify(keys) && fingerprint(keys) === expected &&
    keys.every((key) => filteredRows.value.some((row) => row.documentField === key))
}

function runQuery(): void {
  if (!isDevelopmentPreview.value || modalOpen.value) return
  searchApplied.value = searchDraft.value.trim()
  selectedDocumentFields.value = []
  activeDocumentField.value = ''
  notice.value = `DEV 查詢 ${stateLabels[issueStateFilter.value]}：${filteredRows.value.length} 筆。`
  audit.value.unshift(`查詢 DocumentField，狀態=${stateLabels[issueStateFilter.value]}，條件=${searchApplied.value || '全部'}。`)
}

function resetQuery(): void {
  if (!isDevelopmentPreview.value || modalOpen.value) return
  searchDraft.value = ''
  searchApplied.value = ''
  selectedDocumentFields.value = []
  activeDocumentField.value = ''
  notice.value = `DEV 顯示 ${stateLabels[issueStateFilter.value]} 假資料。`
}

function changeIssueState(value: string): void {
  if (!isDevelopmentPreview.value || modalOpen.value || !['-1', '0', '1', '2'].includes(value)) return
  issueStateFilter.value = Number(value) as IssueState
  selectedDocumentFields.value = []
  activeDocumentField.value = ''
}

function selectRow(row: ConvertRow): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || !filteredRows.value.some((item) => item.documentField === row.documentField)) return
  activeDocumentField.value = row.documentField
  selectedDocumentFields.value = [row.documentField]
}

function toggleRow(row: ConvertRow, event: Event): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || !filteredRows.value.some((item) => item.documentField === row.documentField)) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedDocumentFields.value = target.checked
    ? [...new Set([...selectedDocumentFields.value, row.documentField])]
    : selectedDocumentFields.value.filter((key) => key !== row.documentField)
  activeDocumentField.value = selectedDocumentFields.value.length === 1 ? selectedDocumentFields.value[0]! : ''
}

function toggleVisible(event: Event): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  const visibleKeys = filteredRows.value.map((row) => row.documentField)
  selectedDocumentFields.value = target.checked
    ? [...new Set([...selectedDocumentFields.value.filter((key) => !visibleKeys.includes(key)), ...visibleKeys])]
    : selectedDocumentFields.value.filter((key) => !visibleKeys.includes(key))
  activeDocumentField.value = selectedDocumentFields.value.length === 1 ? selectedDocumentFields.value[0]! : ''
}

function openEditor(mode: EditMode, source: ConvertRow | null = null): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || ((mode === 'edit' || mode === 'copy') && (!source || activeRow.value?.documentField !== source.documentField)) || (mode === 'edit' && source?.issueState !== 0)) return
  editMode.value = mode
  editSnapshot.value = source ? { ...source } : null
  form.documentField = source?.documentField ?? ''
  form.conversionField = source?.conversionField ?? ''
  form.orgRecipeNo = source?.orgRecipeNo ?? ''
  form.description = source?.description ?? ''
  editorError.value = ''
  editorOpen.value = true
}

function validateForm(): string {
  const key = form.documentField.toUpperCase()
  if (!key) return 'DocumentField 為必填。'
  if (!form.conversionField.trim()) return 'ConversionField 為必填。'
  const conversionField = form.conversionField.trim()
  if (conversionField === 'N/A') return 'ConversionField 不可為 N/A。'
  if (!/^\p{L}[\p{L}\p{N}_]*$/u.test(conversionField)) return 'ConversionField 必須以英文字母開頭，後續只可包含字母、數字或底線。'
  if (editMode.value !== 'edit' && rows.value.some((row) => row.documentField.toUpperCase() === key)) return 'DocumentField 已存在於 DEV 假資料。'
  return ''
}

function saveRecord(closeAfterSave: boolean): void {
  if (!isDevelopmentPreview.value || !editorOpen.value) return
  editorError.value = validateForm()
  if (editorError.value) return
  const key = editMode.value === 'edit' ? editSnapshot.value?.documentField ?? '' : form.documentField.toUpperCase()
  if (editMode.value !== 'add') {
    const source = editSnapshot.value && rows.value.find((row) => row.documentField === editSnapshot.value?.documentField)
    if (!source || JSON.stringify(source) !== JSON.stringify(editSnapshot.value)) { editorError.value = '來源資料已變更或不存在，請重新載入。'; return }
  }
  if (editMode.value === 'edit' && form.documentField !== key) { editorError.value = '編輯時不可變更 DocumentField。'; return }
  form.documentField = key
  const now = fixtureTime()
  if (editMode.value === 'edit') {
    const snapshot = editSnapshot.value
    const current = snapshot && rows.value.find((row) => row.documentField === snapshot.documentField)
    if (!snapshot || !current || current.issueState !== 0 || current.dataStamp !== snapshot.dataStamp) {
      editorError.value = '欄位對應已變更或不存在，請重新載入。'
      return
    }
    current.conversionField = form.conversionField.trim()
    current.orgRecipeNo = form.orgRecipeNo.trim() || key
    current.description = form.description
    current.reviser = currentUserNo.value
    current.reviseDate = now
    current.dataStamp += 1
    editSnapshot.value = { ...current }
    activeDocumentField.value = current.documentField
    audit.value.unshift(`更新 DocumentField=${current.documentField}，DataStamp=${current.dataStamp}。`)
  } else {
    const created = makeRow(key, form.conversionField.trim(), form.orgRecipeNo.trim() || key, form.description, 0, 0, currentUserNo.value, now.slice(11))
    created.createDate = now
    rows.value.push(created)
    issueStateFilter.value = 0
    searchDraft.value = ''
    searchApplied.value = ''
    selectedDocumentFields.value = [created.documentField]
    activeDocumentField.value = created.documentField
    audit.value.unshift(`${editMode.value === 'copy' ? '複製' : '新增'} DocumentField=${created.documentField}，狀態=Unfrozen。`)
    if (!closeAfterSave) {
      editMode.value = 'edit'
      editSnapshot.value = { ...created }
    }
  }
  notice.value = 'DEV 已更新記憶體中的欄名轉換假資料，DataStamp／IssueState 僅作互動示意。'
  editorError.value = ''
  if (closeAfterSave) editorOpen.value = false
}

function requestDelete(): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || !canDelete.value) return
  deleteSnapshot.value = selectedRows.value.map((row) => row.documentField)
  deleteFingerprint.value = fingerprint(deleteSnapshot.value)
  deleteConfirmOpen.value = true
}

function confirmDelete(): void {
  if (!isDevelopmentPreview.value || !deleteConfirmOpen.value || queryDirty.value || !sameSelection(deleteSnapshot.value, deleteFingerprint.value) || !canDelete.value) {
    deleteConfirmOpen.value = false; deleteSnapshot.value = []; deleteFingerprint.value = ''; notice.value = '刪除目標已變更，請重新選取。'; return
  }
  const keys = new Set(deleteSnapshot.value)
  const now = fixtureTime()
  const softDeleted = rows.value.filter((row) => keys.has(row.documentField) && row.issueState === 2)
  for (const row of softDeleted) {
    row.issueState = -1
    row.reviser = currentUserNo.value
    row.reviseDate = now
    row.dataStamp += 1
  }
  rows.value = rows.value.filter((row) => !keys.has(row.documentField) || row.issueState === -1 && softDeleted.includes(row))
  selectedDocumentFields.value = []
  activeDocumentField.value = filteredRows.value[0]?.documentField ?? ''
  audit.value.unshift(`刪除處理 ${keys.size} 筆：Unfrozen／Unused 直接刪除，Active 改為 Unused。`)
  notice.value = 'DEV 已模擬來源刪除規則；多筆操作僅為記憶體示意。'
  deleteConfirmOpen.value = false
  deleteSnapshot.value = []; deleteFingerprint.value = ''
}

function requestApprove(): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || !canApprove.value) return
  workflowSnapshot.value = selectedRows.value.map((row) => row.documentField)
  workflowFingerprint.value = fingerprint(workflowSnapshot.value)
  workflowConfiguredSnapshot.value = workflowConfigured.value
  approveConfirmOpen.value = true
}

function confirmApprove(): void {
  if (!isDevelopmentPreview.value || !approveConfirmOpen.value || queryDirty.value || !sameSelection(workflowSnapshot.value, workflowFingerprint.value) || !canApprove.value || workflowConfigured.value !== workflowConfiguredSnapshot.value) {
    approveConfirmOpen.value = false; workflowSnapshot.value = []; workflowFingerprint.value = ''; notice.value = '簽核目標已變更，請重新選取。'; return
  }
  const targetState: IssueState = workflowConfiguredSnapshot.value ? 1 : 2
  const now = fixtureTime()
  const changed = rows.value.filter((row) => workflowSnapshot.value.includes(row.documentField) && row.issueState === 0)
  for (const row of changed) {
    row.issueState = targetState
    row.reviser = currentUserNo.value
    row.reviseDate = now
    row.dataStamp += 1
  }
  audit.value.unshift(`${workflowConfigured.value ? '送入簽核' : '直接核准'} ${changed.length} 筆欄名轉換。`)
  notice.value = workflowConfigured.value ? 'DEV 已模擬送簽；正式簽核由 Issue workflow 處理。' : 'DEV 已模擬直接核准。'
  selectedDocumentFields.value = []
  issueStateFilter.value = targetState
  activeDocumentField.value = changed[0]?.documentField ?? filteredRows.value[0]?.documentField ?? ''
  approveConfirmOpen.value = false
  workflowSnapshot.value = []; workflowFingerprint.value = ''
}

function requestWorkflowAction(action: 'complete' | 'return'): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || !canCompleteWorkflow.value) return
  workflowSnapshot.value = selectedRows.value.map((row) => row.documentField)
  const now = fixtureTime()
  const nextState: IssueState = action === 'complete' ? 2 : 0
  const changed = rows.value.filter((row) => workflowSnapshot.value.includes(row.documentField) && row.issueState === 1)
  for (const row of changed) {
    row.issueState = nextState
    row.reviser = currentUserNo.value
    row.reviseDate = now
    row.dataStamp += 1
  }
  audit.value.unshift(`${action === 'complete' ? '簽核完成' : '簽核退回'} ${changed.length} 筆。`)
  notice.value = action === 'complete' ? 'DEV 已模擬簽核 callback：Pending → Active。' : 'DEV 已模擬簽核 callback：Pending → Unfrozen。'
  selectedDocumentFields.value = []
  issueStateFilter.value = nextState
  activeDocumentField.value = changed[0]?.documentField ?? filteredRows.value[0]?.documentField ?? ''
}

function closeEditor(): void {
  editorOpen.value = false
  editSnapshot.value = null
  editorError.value = ''
}
</script>

<template>
  <main v-if="isDevelopmentPreview" class="field-convert-page">
    <div :inert="modalOpen">
    <header class="page-heading">
      <div><p class="eyebrow">SYS · SSB02</p><h1>Autoloader 欄名轉換設定</h1><p class="subtitle">管理匯入文件欄名、系統轉換欄名、原始 Recipe 編號與簽核狀態。</p></div>
      <div class="header-actions"><span class="dev-badge">DEV 合成資料</span><button @click="emit('close')">關閉功能</button></div>
    </header>
    <section class="notice" role="status">{{ notice }}</section>
    <section class="panel">
      <div class="panel-heading"><div><h2>欄名對應清單</h2><p>來源以 DocumentField 作搜尋欄；預設載入 Unfrozen。簽核狀態按頁籤切換。</p></div><span class="count-pill">{{ filteredRows.length }} 筆 · 已選 {{ selectedRows.length }} 筆</span></div>
      <div class="state-tabs" role="tablist" aria-label="簽核狀態">
        <button v-for="state in ([0, 1, 2, -1] as IssueState[])" :key="state" role="tab" :aria-selected="issueStateFilter === state" :class="{ active: issueStateFilter === state }" @click="changeIssueState(String(state))">{{ stateLabels[state] }}<span>{{ rows.filter((row) => row.issueState === state).length }}</span></button>
      </div>
      <form class="query-bar" @submit.prevent="runQuery"><label>DocumentField 搜尋<input v-model="searchDraft" placeholder="輸入文件欄位名稱" /></label><div class="button-row"><button class="primary" type="submit" :disabled="!isDevelopmentPreview">查詢</button><button type="button" :disabled="!isDevelopmentPreview" @click="resetQuery">清除</button></div></form>
      <p v-if="queryDirty" class="hint">條件已變更，請重新查詢後再操作。</p>
      <div class="toolbar">
        <div class="button-row"><button class="primary" :disabled="queryDirty" @click="openEditor('add')">新增</button><button :disabled="queryDirty || selectedRows.length !== 1 || selectedRows[0]?.issueState !== 0" @click="openEditor('edit', activeRow)">編輯</button><button :disabled="queryDirty || selectedRows.length !== 1" @click="openEditor('copy', activeRow)">複製</button><button class="danger" :disabled="queryDirty || !canDelete" @click="requestDelete">刪除所選</button><button :disabled="queryDirty || !canApprove" @click="requestApprove">Approve</button><button :disabled="queryDirty || !canCompleteWorkflow" @click="requestWorkflowAction('complete')">DEV 簽核完成</button><button :disabled="queryDirty || !canCompleteWorkflow" @click="requestWorkflowAction('return')">DEV 退回</button></div>
        <label class="workflow-mode"><input v-model="workflowConfigured" type="checkbox" :disabled="!isDevelopmentPreview" />DEV 模擬已設定簽核流程</label>
      </div>
      <div class="table-wrap"><table><thead><tr><th><input type="checkbox" :checked="allVisibleSelected" :disabled="queryDirty" aria-label="全選目前結果" @change="toggleVisible" /></th><th>DocumentField</th><th>ConversionField</th><th>OrgRecipeNo</th><th>Description</th><th>IssueState</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th><th>DataStamp</th></tr></thead><tbody>
        <tr v-for="row in filteredRows" :key="row.documentField" :class="{ selected: row.documentField === activeDocumentField }" @click="selectRow(row)"><td><input type="checkbox" :checked="selectedDocumentFields.includes(row.documentField)" :disabled="queryDirty" :aria-label="`選取 ${row.documentField}`" @click.stop @change="toggleRow(row, $event)" /></td><td class="mono">{{ row.documentField }}</td><td class="mono">{{ row.conversionField }}</td><td class="mono">{{ row.orgRecipeNo }}</td><td>{{ row.description || '—' }}</td><td><span class="state-chip" :class="`state-${row.issueState}`">{{ stateLabels[row.issueState] }}</span></td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td><td>{{ row.reviser || '—' }}</td><td>{{ row.reviseDate || '—' }}</td><td>{{ row.dataStamp }}</td></tr>
        <tr v-if="!filteredRows.length"><td colspan="11" class="empty">目前狀態沒有符合條件的欄名轉換。</td></tr>
      </tbody></table></div>
      <p class="hint">來源狀態：Unfrozen 可編輯；Approve 依 Issue 設定直接變 Active 或送 Pending；Active 刪除會改成 Unused，Unfrozen／Unused 刪除為硬刪除。DEV 不連 AutoLoader 或資料庫。</p>
    </section>
    <section class="panel audit-panel"><div class="panel-heading"><div><h2>DEV 操作紀錄</h2><p>只記錄假資料操作與欄位識別。</p></div></div><ul><li v-for="(entry, index) in audit.slice(0, 8)" :key="`${entry}-${index}`">{{ entry }}</li></ul></section>

    </div>
    <div v-if="editorOpen" class="modal-backdrop" @click.self="closeEditor"><section class="modal" role="dialog" aria-modal="true" :aria-label="editorTitle">
      <header class="modal-heading"><div><p class="eyebrow">欄位轉換定義</p><h2>{{ editorTitle }}</h2></div><button class="icon-button" aria-label="關閉" @click="closeEditor">×</button></header>
      <div class="form-grid"><label>DocumentField<input v-model="form.documentField" :readonly="editMode === 'edit'" autocomplete="off" /></label><label>ConversionField<input v-model="form.conversionField" autocomplete="off" placeholder="字母開頭；允許字母、數字、底線" /></label><label>OrgRecipeNo<input v-model="form.orgRecipeNo" placeholder="留白時沿用 DocumentField" /></label><label class="wide">Description<textarea v-model="form.description" rows="4" /></label></div>
      <p v-if="editorError" class="form-error" role="alert">{{ editorError }}</p><p class="hint">儲存後狀態為 Unfrozen；欄位 key 會轉成大寫。DEV 假資料不會套用 AutoLoader 轉換。</p>
      <footer class="modal-actions"><button @click="closeEditor">取消</button><button :disabled="!isDevelopmentPreview" @click="saveRecord(false)">Apply</button><button class="primary" :disabled="!isDevelopmentPreview" @click="saveRecord(true)">Confirm</button></footer>
    </section></div>

    <div v-if="deleteConfirmOpen" class="modal-backdrop" @click.self="deleteConfirmOpen = false"><section class="modal confirm-modal" role="dialog" aria-modal="true" aria-label="確認刪除"><p class="eyebrow">確認刪除</p><h2>處理 {{ deleteSnapshot.length }} 筆欄名對應？</h2><p>目標：{{ deleteSnapshot.join('、') }}</p><p>Unfrozen／Unused 將硬刪除；Active 會改為 Unused。Pending 不可刪除。</p><footer class="modal-actions"><button @click="deleteConfirmOpen = false">取消</button><button class="danger" @click="confirmDelete">確認</button></footer></section></div>

    <div v-if="approveConfirmOpen" class="modal-backdrop" @click.self="approveConfirmOpen = false"><section class="modal confirm-modal" role="dialog" aria-modal="true" aria-label="確認簽核"><p class="eyebrow">Approve</p><h2>處理 {{ workflowSnapshot.length }} 筆欄名對應？</h2><p>目標：{{ workflowSnapshot.join('、') }}</p><p>{{ workflowConfiguredSnapshot ? 'DEV 將模擬送入簽核流程，狀態變成 Pending。' : 'DEV 將模擬直接核准，狀態變成 Active。' }}</p><footer class="modal-actions"><button @click="approveConfirmOpen = false">取消</button><button class="primary" @click="confirmApprove">確認</button></footer></section></div>
  </main>
  <main v-else class="field-convert-page">此模組只提供 DEV 假資料預覽。</main>
</template>

<style scoped>
.field-convert-page{height:100%;min-height:0;overflow:auto;padding:24px;background:#f4f7fb;color:#17243b;font:14px/1.5 "Segoe UI",Arial,sans-serif}.page-heading,.panel-heading,.toolbar,.modal-heading,.modal-actions,.button-row,.header-actions{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-heading{max-width:1500px;margin:0 auto 16px}.eyebrow{margin:0 0 4px;color:#657690;font-size:11px;font-weight:800;letter-spacing:.12em;text-transform:uppercase}.page-heading h1,.modal-heading h2{margin:0;font-size:24px}.subtitle,.panel-heading p{margin:4px 0 0;color:#6d7c92}.dev-badge,.count-pill{border-radius:999px;background:#e4efff;color:#24579b;padding:6px 11px;font-size:12px;font-weight:700;white-space:nowrap}.notice,.panel{max-width:1500px;margin:0 auto 14px;border:1px solid #dce4ef;border-radius:12px;background:white;box-shadow:0 5px 18px #233b5b0a}.notice{padding:11px 14px;background:#f0f7ff;color:#325b8c}.panel{padding:18px}.panel-heading{margin-bottom:14px}.panel-heading h2{margin:0;font-size:17px}.state-tabs{display:flex;flex-wrap:wrap;gap:7px;border-bottom:1px solid #e5eaf1;padding-bottom:12px}.state-tabs button{display:flex;align-items:center;gap:9px;border:1px solid #d8e1ec;border-radius:999px;background:white;color:#61718a;padding:7px 12px}.state-tabs button.active{border-color:#3476c7;background:#eaf3ff;color:#205da8}.state-tabs button span{font-size:11px;opacity:.75}.query-bar{display:flex;align-items:end;justify-content:space-between;gap:14px;padding:14px 0}.query-bar label,.form-grid label{display:flex;flex-direction:column;gap:5px;color:#596981;font-size:12px;font-weight:700}.query-bar label{width:min(480px,100%)}input,textarea{min-width:0;border:1px solid #cfd8e5;border-radius:7px;background:#fff;color:#17243b;padding:8px 9px;font:inherit}input[type=checkbox]{min-width:auto;padding:0}.button-row{justify-content:flex-start;flex-wrap:wrap}button{border:1px solid #c9d4e2;border-radius:7px;background:white;color:#273b59;padding:8px 12px;font:inherit;font-weight:650;cursor:pointer}button:hover:not(:disabled){border-color:#6694d0;background:#f6f9ff}button:disabled{cursor:not-allowed;opacity:.48}button.primary{border-color:#276cc0;background:#276cc0;color:white}.danger{border-color:#d7a0a0;color:#a33333}.toolbar{align-items:flex-start;border-top:1px solid #e8edf4;padding:13px 0}.workflow-mode{display:flex;align-items:center;gap:7px;color:#6b7789;font-size:12px;white-space:nowrap}.table-wrap{width:100%;overflow:auto;border:1px solid #e5eaf1;border-radius:8px}table{width:100%;border-collapse:collapse;text-align:left;white-space:nowrap}th,td{padding:9px 10px;border-bottom:1px solid #edf0f4}th{background:#f6f8fb;color:#61718a;font-size:11px;font-weight:800;text-transform:uppercase;letter-spacing:.04em}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.selected{background:#eaf3ff}tbody tr:last-child td{border-bottom:0}.mono{font-family:Consolas,"Courier New",monospace;font-size:12px}.state-chip{display:inline-block;border-radius:999px;padding:3px 9px;font-size:11px;font-weight:750}.state-0{background:#fff3d9;color:#896319}.state-1{background:#e9e2ff;color:#6245a0}.state-2{background:#dff3e8;color:#287048}.state--1{background:#edf0f4;color:#6d7887}.empty{text-align:center;color:#8793a4;padding:22px}.hint{margin:12px 0 0;color:#7b8798;font-size:12px}.audit-panel ul{display:grid;gap:7px;margin:0;padding-left:18px;color:#64738a;font-size:12px}.modal-backdrop{position:fixed;z-index:1000;inset:0;display:grid;place-items:center;padding:20px;background:#12233e80}.modal{width:min(760px,100%);max-height:calc(100vh - 40px);overflow:auto;border-radius:14px;background:white;padding:22px;box-shadow:0 22px 70px #0d1d3780}.modal-heading{margin-bottom:18px}.modal-heading h2{font-size:20px}.icon-button{border:0;padding:2px 8px;font-size:24px}.form-grid{display:grid;grid-template-columns:1fr 1fr;gap:12px}.form-grid .wide{grid-column:1/-1}.form-error{color:#a33333;font-weight:700}.modal-actions{justify-content:flex-end;margin-top:18px;padding-top:14px;border-top:1px solid #e8edf4}.confirm-modal{width:min(480px,100%)}.confirm-modal h2{margin:0 0 8px;font-size:20px}.confirm-modal p{color:#596981}
@media(max-width:1050px){.field-convert-page{padding:14px}.page-heading{align-items:flex-start}.toolbar,.panel-heading,.query-bar{align-items:flex-start;flex-direction:column}.workflow-mode{white-space:normal}.form-grid{grid-template-columns:1fr}.form-grid .wide{grid-column:auto}.panel{padding:13px}}
</style>
