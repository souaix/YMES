<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = 0 | 1 | 2 | -1
type RecipeClass = 1 | 2 | 3
type EditMode = 'add' | 'edit' | 'copy'
type RecipeRow = {
  testRecipeType: string
  testRecipeNo: string
  testRecipeName: string
  testRecipeClass: RecipeClass
  psNo: string
  dataType: 0 | 1 | 2
  transferType: 0 | 1 | 2
  defaultValue: string
  description: string
  summaryTableName: string
  conversionField: string
  issueState: IssueState
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
}
type EditorForm = Pick<RecipeRow, 'testRecipeType' | 'testRecipeNo' | 'testRecipeName' | 'testRecipeClass' | 'psNo' | 'dataType' | 'transferType' | 'defaultValue' | 'description'>

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const isDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUserNo = computed(() => props.currentUserNo.trim() || 'DEV01')
const issueStateFilter = ref<IssueState>(0)
const stateLabels: Record<IssueState, string> = { 0: 'Unfrozen', 1: 'Pending', 2: 'Active', '-1': 'Unused' }
const classLabels: Record<RecipeClass, string> = { 1: '來料測試', 2: '廠內測試', 3: 'EDC 製程' }
const dataTypeLabels = ['String', 'Numeric', 'DateTime']
const transferTypeLabels = ['Not Change', 'Upper Case', 'Lower Case']
const fixtureDate = '2026-12-03'
const psOptions = ['DEV_PS_COW', 'DEV_PS_CP', 'DEV_PS_FT', 'DEV_PS_EPI']

function row(testRecipeType: string, testRecipeNo: string, testRecipeName: string, testRecipeClass: RecipeClass, psNo: string, dataType: 0 | 1 | 2, transferType: 0 | 1 | 2, defaultValue: string, description: string, issueState: IssueState, summaryTableName: string, conversionField: string, creator: string, time: string, dataStamp: number, reviser = '', reviseTime = ''): RecipeRow {
  return { testRecipeType, testRecipeNo, testRecipeName, testRecipeClass, psNo, dataType, transferType, defaultValue, description, issueState, summaryTableName, conversionField, creator, createDate: `${fixtureDate} ${time}`, reviser, reviseDate: reviser ? `${fixtureDate} ${reviseTime}` : '', dataStamp }
}

const initialRows = (): RecipeRow[] => [
  row('MTL_INCOMING', 'MOISTURE', '含水率', 1, 'N/A', 1, 0, '0', 'DEV 合成資料：來料水分量測', 0, '', 'N/A', 'DEV02', '08:12:00', 0),
  row('FT_ELEC', 'LEAKAGE', '漏電流', 2, 'DEV_PS_FT', 1, 0, '0.05', 'DEV 合成資料：廠內電性測試', 0, '', 'N/A', 'DEV03', '08:40:00', 2),
  row('CP_PROBE', 'BIN_CODE', '測試分級', 2, 'DEV_PS_CP', 0, 1, '', 'DEV 合成資料：晶圓針測結果', 2, 'TBLWIPTESTSUM_CP_PROBE', 'N/A', 'DEV04', '09:05:00', 6, 'DEV01', '09:30:00'),
  row('EDC_ETCH', 'ETCH_RATE', '蝕刻速率', 3, 'N/A', 1, 0, '', 'DEV 合成資料：設備製程 EDC 欄位', 1, 'TBLWIPEQPEDC_EDC_ETCH', 'N/A', 'DEV02', '09:20:00', 1, 'DEV01', '10:01:00'),
  row('FT_ELEC', 'TEST_DATE', '測試日期', 2, 'DEV_PS_FT', 2, 0, '', 'DEV 合成資料：日期型電測欄位', -1, 'TBLWIPTESTSUM_FT_ELEC', 'N/A', 'DEV03', '07:45:00', 3, 'DEV01', '08:15:00'),
]
const rows = ref<RecipeRow[]>(initialRows())

const searchDraft = ref('')
const searchApplied = ref('')
const queryDirty = computed(() => searchDraft.value.trim() !== searchApplied.value)
const selectedKeys = ref<string[]>([])
const activeKey = ref('')
const notice = ref('DEV 合成資料；不連線資料庫、不執行簽核、建表或新增測試欄位。')
const audit = ref<string[]>(['載入 5 筆 DEV 合成測試項目。'])
const filteredRows = computed(() => rows.value
  .filter((item) => item.issueState === issueStateFilter.value)
  .filter((item) => !searchApplied.value || `${item.testRecipeType} ${item.testRecipeNo}`.toUpperCase().includes(searchApplied.value.toUpperCase()))
  .sort((a, b) => a.testRecipeType.localeCompare(b.testRecipeType) || a.testRecipeNo.localeCompare(b.testRecipeNo)))
const selectedRows = computed(() => queryDirty.value ? [] : selectedKeys.value.map((key) => filteredRows.value.find((item) => keyOf(item) === key)).filter((item): item is RecipeRow => Boolean(item)))
const activeRow = computed(() => rows.value.find((item) => keyOf(item) === activeKey.value) ?? null)
const allVisibleSelected = computed(() => filteredRows.value.length > 0 && filteredRows.value.every((item) => selectedKeys.value.includes(keyOf(item))))
const canDelete = computed(() => selectedRows.value.length > 0 && selectedRows.value.every((item) => item.issueState === 0 || item.issueState === 2 || item.issueState === -1))
const canApprove = computed(() => selectedRows.value.length > 0 && selectedRows.value.every((item) => item.issueState === 0))

function keyOf(item: Pick<RecipeRow, 'testRecipeType' | 'testRecipeNo'>): string {
  return `${item.testRecipeType}::${item.testRecipeNo}`
}

function recordAction(message: string): void {
  notice.value = message
  audit.value.unshift(message)
  audit.value = audit.value.slice(0, 8)
}

function runQuery(): void {
  if (!isDevelopmentPreview.value) return
  searchApplied.value = searchDraft.value.trim()
  selectedKeys.value = []
  activeKey.value = filteredRows.value[0] ? keyOf(filteredRows.value[0]) : ''
  recordAction(`依 TestRecipeType／TestRecipeNo 查詢，DEV 顯示 ${filteredRows.value.length} 筆。`)
}

function resetQuery(): void {
  searchDraft.value = ''
  searchApplied.value = ''
  selectedKeys.value = []
  activeKey.value = filteredRows.value[0] ? keyOf(filteredRows.value[0]) : ''
  recordAction('已清除測試類別／測試項目編號查詢條件。')
}

function changeState(value: IssueState): void {
  issueStateFilter.value = value
  selectedKeys.value = []
  activeKey.value = filteredRows.value[0] ? keyOf(filteredRows.value[0]) : ''
}

function selectRow(item: RecipeRow): void {
  if (queryDirty.value) return
  selectedKeys.value = [keyOf(item)]
  activeKey.value = keyOf(item)
}

function toggleRow(item: RecipeRow, event: Event): void {
  if (queryDirty.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  const key = keyOf(item)
  selectedKeys.value = target.checked ? [...new Set([...selectedKeys.value, key])] : selectedKeys.value.filter((selected) => selected !== key)
  activeKey.value = selectedKeys.value.length === 1 ? selectedKeys.value[0] : ''
}

function toggleVisible(event: Event): void {
  if (queryDirty.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  const visibleKeys = filteredRows.value.map(keyOf)
  selectedKeys.value = target.checked ? [...new Set([...selectedKeys.value.filter((key) => !visibleKeys.includes(key)), ...visibleKeys])] : selectedKeys.value.filter((key) => !visibleKeys.includes(key))
  activeKey.value = selectedKeys.value.length === 1 ? selectedKeys.value[0] : ''
}

const editorOpen = ref(false)
const editMode = ref<EditMode>('add')
const editSnapshot = ref<RecipeRow | null>(null)
const editorError = ref('')
const form = reactive<EditorForm>({ testRecipeType: '', testRecipeNo: '', testRecipeName: '', testRecipeClass: 1, psNo: 'N/A', dataType: 0, transferType: 0, defaultValue: '', description: '' })
const editorTitle = computed(() => ({ add: '新增測試項目', edit: '編輯測試項目', copy: '複製測試項目' })[editMode.value])
const suggestedTypes = computed(() => rows.value.filter((item) => item.issueState === 2 && (form.testRecipeClass === 3 || item.testRecipeClass === form.testRecipeClass)).map((item) => item.testRecipeType).filter((type, index, all) => all.indexOf(type) === index))
const generatedSummaryTable = computed(() => form.testRecipeClass === 3 ? `TBLWIPEQPEDC_${form.testRecipeType.toUpperCase() || 'TYPE'}` : `TBLWIPTESTSUM_${form.testRecipeType.toUpperCase() || 'TYPE'}`)
const isEditing = computed(() => editMode.value === 'edit')

function openEditor(mode: EditMode, source: RecipeRow | null = null): void {
  if (!isDevelopmentPreview.value || editorOpen.value || deleteConfirmOpen.value || approveConfirmOpen.value) return
  if (mode !== 'add' && (!source || selectedRows.value.length !== 1 || keyOf(source) !== keyOf(selectedRows.value[0]))) return
  if (mode === 'edit' && source?.issueState !== 0) return
  editMode.value = mode
  editSnapshot.value = source ? { ...source } : null
  editorError.value = ''
  const seed = source
  Object.assign(form, {
    testRecipeType: seed?.testRecipeType ?? '',
    testRecipeNo: seed?.testRecipeNo ?? '',
    testRecipeName: seed?.testRecipeName ?? '',
    testRecipeClass: seed?.testRecipeClass ?? 1,
    psNo: seed?.psNo ?? 'N/A',
    dataType: seed?.dataType ?? 0,
    transferType: seed?.transferType ?? 0,
    defaultValue: seed?.defaultValue ?? '',
    description: seed?.description ?? '',
  })
  editorOpen.value = true
}

function changeClass(): void {
  form.psNo = form.testRecipeClass === 2 ? '' : 'N/A'
}

function closeEditor(): void {
  editorOpen.value = false
  editorError.value = ''
}

function validateForm(): string {
  form.testRecipeType = form.testRecipeType.trim().toUpperCase()
  form.testRecipeNo = form.testRecipeNo.trim().toUpperCase()
  if (!form.testRecipeType || !form.testRecipeNo || !form.testRecipeName.trim()) return 'TestRecipeType、TestRecipeNo、TestRecipeName 為必填。'
  if (!/^[A-Z][A-Z0-9_]*$/.test(form.testRecipeType) || form.testRecipeType.length > 10) return 'TestRecipeType 需英文字母開頭，只能包含英文字母、數字、底線，長度最多 10。'
  if (!/^[A-Z][A-Z0-9_]*$/.test(form.testRecipeNo) || form.testRecipeNo.length > 50) return 'TestRecipeNo 需英文字母開頭，只能包含英文字母、數字、底線。'
  if (`${form.testRecipeType}_${form.testRecipeNo}`.length > 30) return 'TestRecipeType_TestRecipeNo 組合長度不可超過 30。'
  if (form.testRecipeName.trim().length > 100 || form.description.length > 255 || form.defaultValue.length > 255) return '名稱、描述或預設值超過來源欄位長度。'
  if (form.testRecipeClass === 2 && !form.psNo.trim()) return '廠內測試必須選擇 PSNo。'
  if (form.testRecipeClass !== 2 && !form.psNo.trim()) form.psNo = 'N/A'
  if (form.dataType === 0 && form.defaultValue !== '' && !Number.isNaN(Number(form.defaultValue))) return 'String 型別的 DefaultValue 不可為純數字。'
  if (form.dataType === 1 && form.defaultValue !== '' && !Number.isFinite(Number(form.defaultValue))) return 'Numeric 型別的 DefaultValue 必須是數值。'
  if (form.dataType === 2 && form.defaultValue !== '' && Number.isNaN(Date.parse(form.defaultValue))) return 'DateTime 型別的 DefaultValue 必須是有效日期。'
  const inconsistentClass = rows.value.some((item) => item.testRecipeType === form.testRecipeType && item.testRecipeClass !== form.testRecipeClass && !(editMode.value === 'edit' && editSnapshot.value && keyOf(item) === keyOf(editSnapshot.value)))
  if (inconsistentClass) return '相同 TestRecipeType 不可使用不同 TestRecipeClass。'
  const duplicate = rows.value.some((item) => item.testRecipeType === form.testRecipeType && item.testRecipeNo === form.testRecipeNo && !(editMode.value === 'edit' && editSnapshot.value && keyOf(item) === keyOf(editSnapshot.value)))
  if (duplicate) return '相同 TestRecipeType + TestRecipeNo 已存在。'
  return ''
}

function saveRecord(closeAfterSave: boolean): void {
  if (!isDevelopmentPreview.value || !editorOpen.value) return
  if (editSnapshot.value) {
    const source = rows.value.find((item) => keyOf(item) === keyOf(editSnapshot.value!))
    if (!source || JSON.stringify(source) !== JSON.stringify(editSnapshot.value)) { editorError.value = '來源資料已變更，請重新開啟。'; return }
  }
  const error = validateForm()
  if (error) { editorError.value = error; return }
  const now = new Date().toLocaleTimeString('zh-TW', { hour12: false })
  if (editMode.value === 'edit' && editSnapshot.value) {
    const index = rows.value.findIndex((item) => keyOf(item) === keyOf(editSnapshot.value!))
    if (index < 0 || rows.value[index].dataStamp !== editSnapshot.value.dataStamp) { editorError.value = '資料已由其他人修改（DataStamp 衝突），請重新載入。'; return }
    const saved: RecipeRow = { ...rows.value[index], testRecipeName: form.testRecipeName.trim(), dataType: form.dataType, transferType: form.transferType, defaultValue: form.defaultValue, description: form.description, reviser: currentUserNo.value, reviseDate: `${fixtureDate} ${now}`, dataStamp: rows.value[index].dataStamp + 1 }
    rows.value[index] = saved
    editSnapshot.value = { ...saved }
    recordAction(`已模擬編輯 ${saved.testRecipeType}/${saved.testRecipeNo}；DataStamp 更新為 ${saved.dataStamp}。`)
  } else {
    const wasCopy = editMode.value === 'copy'
    const created = row(form.testRecipeType, form.testRecipeNo, form.testRecipeName.trim(), form.testRecipeClass, form.testRecipeClass === 2 ? form.psNo.trim().toUpperCase() : (form.psNo.trim().toUpperCase() || 'N/A'), form.dataType, form.transferType, form.defaultValue, form.description, 0, '', 'N/A', currentUserNo.value, now, 0)
    rows.value.unshift(created)
    issueStateFilter.value = 0
    searchDraft.value = ''
    searchApplied.value = ''
    selectedKeys.value = []
    activeKey.value = keyOf(created)
    editMode.value = 'edit'
    editSnapshot.value = { ...created }
    recordAction(`${wasCopy ? '已複製' : '已新增'} ${created.testRecipeType}/${created.testRecipeNo}；狀態為 Unfrozen。`)
  }
  editorError.value = ''
  if (closeAfterSave) closeEditor()
}

const deleteConfirmOpen = ref(false)
const deleteSnapshot = ref<RecipeRow[]>([])
function requestDelete(): void {
  if (!isDevelopmentPreview.value || editorOpen.value || deleteConfirmOpen.value || approveConfirmOpen.value || !canDelete.value) return
  deleteSnapshot.value = selectedRows.value.map((item) => ({ ...item }))
  deleteConfirmOpen.value = true
}

function confirmDelete(): void {
  if (!isDevelopmentPreview.value || !deleteConfirmOpen.value) return
  if (deleteSnapshot.value.length !== selectedRows.value.length || deleteSnapshot.value.some((item, i) => JSON.stringify(item) !== JSON.stringify(selectedRows.value[i]))) { deleteConfirmOpen.value = false; recordAction('選取或資料已變更，請重新確認。'); return }
  let processed = 0
  for (const snapshot of deleteSnapshot.value) {
    const index = rows.value.findIndex((item) => keyOf(item) === keyOf(snapshot))
    if (index < 0 || rows.value[index].dataStamp !== snapshot.dataStamp) { recordAction(`刪除在 ${snapshot.testRecipeType}/${snapshot.testRecipeNo} 遇到 DataStamp 衝突，停止後續資料。`); break }
    const current = rows.value[index]
    if (current.issueState === 2) rows.value[index] = { ...current, issueState: -1, reviser: currentUserNo.value, reviseDate: `${fixtureDate} ${new Date().toLocaleTimeString('zh-TW', { hour12: false })}`, dataStamp: current.dataStamp + 1 }
    else if (current.issueState === 0 || current.issueState === -1) rows.value.splice(index, 1)
    else continue
    processed += 1
  }
  deleteConfirmOpen.value = false
  selectedKeys.value = []
  recordAction(`依來源逐筆處理刪除 ${processed} 筆：Active 轉 Unused；Unfrozen／Unused 硬刪。`)
}

const approvalMode = ref<'bypass' | 'job-no-detail' | 'job-detail'>('bypass')
const approveConfirmOpen = ref(false)
const approveSnapshot = ref<RecipeRow[]>([])
const approvalModeSnapshot = ref<'bypass' | 'job-no-detail' | 'job-detail'>('bypass')
const approvalOutcome = computed(() => approvalMode.value === 'job-detail' ? 'Pending（送入簽核）' : 'Active（直接核准）')

function requestApprove(): void {
  if (!isDevelopmentPreview.value || editorOpen.value || deleteConfirmOpen.value || approveConfirmOpen.value || !canApprove.value) return
  const invalid = selectedRows.value.find((item) => !/^[A-Z][A-Z0-9_]*$/.test(item.testRecipeNo))
  if (invalid) { recordAction(`${invalid.testRecipeNo} 不符合核准所需的英文字母開頭及英數底線格式。`); return }
  approveSnapshot.value = selectedRows.value.map (item => ({ ...item }))
  approvalModeSnapshot.value = approvalMode.value
  approveConfirmOpen.value = true
}

function confirmApprove(): void {
  if (!isDevelopmentPreview.value || !approveConfirmOpen.value) return
  if (approvalMode.value !== approvalModeSnapshot.value || approveSnapshot.value.length !== selectedRows.value.length || approveSnapshot.value.some((item, i) => JSON.stringify(item) !== JSON.stringify(selectedRows.value[i]))) { approveConfirmOpen.value = false; recordAction('選取、資料或核准路徑已變更，請重新確認。'); return }
  let approved = 0
  for (const snapshot of approveSnapshot.value) {
    const index = rows.value.findIndex((item) => keyOf(item) === keyOf(snapshot))
    if (index < 0 || rows.value[index].dataStamp !== snapshot.dataStamp || rows.value[index].issueState !== 0) { recordAction(`核准在 ${snapshot.testRecipeType}/${snapshot.testRecipeNo} 遇到狀態或 DataStamp 衝突，停止後續資料。`); break }
    const current = rows.value[index]
    const summaryTableName = current.testRecipeClass === 3 ? `TBLWIPEQPEDC_${current.testRecipeType}` : `TBLWIPTESTSUM_${current.testRecipeType}`
    rows.value[index] = { ...current, issueState: approvalMode.value === 'job-detail' ? 1 : 2, summaryTableName: approvalMode.value === 'job-detail' ? current.summaryTableName : summaryTableName, reviser: currentUserNo.value, reviseDate: `${fixtureDate} ${new Date().toLocaleTimeString('zh-TW', { hour12: false })}`, dataStamp: current.dataStamp + 1 }
    approved += 1
  }
  approveConfirmOpen.value = false
  selectedKeys.value = []
  recordAction(`已模擬核准 ${approved} 筆，結果為 ${approvalOutcome.value}；正式摘要表／動態欄位副作用未執行。`)
}

function workflowReturned(item: RecipeRow, result: 'approved' | 'returned'): void {
  if (!isDevelopmentPreview.value || queryDirty.value || editorOpen.value || deleteConfirmOpen.value || approveConfirmOpen.value || item.issueState !== 1) return
  const index = rows.value.findIndex((candidate) => keyOf(candidate) === keyOf(item))
  if (index < 0) return
  rows.value[index] = { ...item, issueState: result === 'approved' ? 2 : 0 }
  recordAction(`DEV 簽核${result === 'approved' ? '完成，轉 Active' : '退回，回 Unfrozen'}：${item.testRecipeType}/${item.testRecipeNo}。`)
}

watch(searchDraft, () => { if (queryDirty.value) { selectedKeys.value = []; activeKey.value = '' } }, { flush: 'sync' })
watch(() => [isDevelopmentPreview.value, props.currentUserNo] as const, () => {
  rows.value = initialRows()
  issueStateFilter.value = 0
  searchDraft.value = ''
  searchApplied.value = ''
  selectedKeys.value = []
  activeKey.value = ''
  editorOpen.value = false
  deleteConfirmOpen.value = false
  approveConfirmOpen.value = false
  editSnapshot.value = null
  deleteSnapshot.value = []
  approveSnapshot.value = []
  editorError.value = ''
  approvalMode.value = 'bypass'
  Object.assign(form, { testRecipeType: '', testRecipeNo: '', testRecipeName: '', testRecipeClass: 1, psNo: 'N/A', dataType: 0, transferType: 0, defaultValue: '', description: '' })
  notice.value = 'DEV 合成資料；不連線資料庫、不執行簽核、建表或新增測試欄位。'
  audit.value = ['載入 5 筆 DEV 合成測試項目。']
}, { flush: 'sync' })
</script>

<template>
  <main v-if="isDevelopmentPreview" class="recipe-page">
    <div :inert="editorOpen || deleteConfirmOpen || approveConfirmOpen">
    <header class="page-heading">
      <div><p class="eyebrow">SYS · SSB01</p><h1>測試項目主檔</h1><p class="subtitle">設定來料測試、廠內測試與 EDC 製程的測試項目，模擬簽核狀態與欄位規則。</p></div>
      <div class="header-actions"><span class="dev-badge">DEV 合成資料</span><button @click="emit('close')">關閉功能</button></div>
    </header>

    <section class="notice" role="status">{{ notice }}</section>
    <section class="impact-note"><strong>正式來源提醒</strong><span>Approve 會建立或補齊摘要表與測試欄位，EDC 類別另涉及 Raw Data DB。這個畫面只改瀏覽器假資料，不會執行這些資料庫副作用。</span></section>

    <section class="panel">
      <div class="panel-heading"><div><h2>測試項目清單</h2><p>預設顯示 Unfrozen；依狀態切換，搜尋欄位為 TestRecipeType 與 TestRecipeNo。</p></div><span class="count-pill">{{ filteredRows.length }} 筆 · 已選 {{ selectedRows.length }} 筆</span></div>
      <div class="state-tabs" role="tablist" aria-label="簽核狀態"><button v-for="state in ([0, 1, 2, -1] as IssueState[])" :key="state" role="tab" :aria-selected="issueStateFilter === state" :class="{ active: issueStateFilter === state }" @click="changeState(state)">{{ stateLabels[state] }}<span>{{ rows.filter((item) => item.issueState === state).length }}</span></button></div>
      <form class="query-bar" @submit.prevent="runQuery"><label>測試類別／測試項目編號<input v-model="searchDraft" placeholder="例如 FT_ELEC 或 LEAKAGE" /></label><div class="button-row"><button class="primary" type="submit">查詢</button><button type="button" @click="resetQuery">清除</button></div></form>
      <div class="toolbar"><div class="button-row"><button class="primary" @click="openEditor('add')">新增</button><button :disabled="selectedRows.length !== 1 || selectedRows[0]?.issueState !== 0" @click="openEditor('edit', selectedRows[0])">編輯</button><button :disabled="selectedRows.length !== 1" @click="openEditor('copy', selectedRows[0])">複製</button><button class="danger" :disabled="!canDelete" @click="requestDelete">刪除所選</button><button :disabled="!canApprove" @click="requestApprove">Approve</button></div><label class="workflow-mode">DEV 核准路徑<select v-model="approvalMode"><option value="bypass">沒有 Issue Job：直接 Active</option><option value="job-no-detail">有 Issue Job、無簽核明細：直接 Active</option><option value="job-detail">有簽核明細：送 Pending</option></select></label></div>
      <p v-if="queryDirty" class="hint">查詢條件已變更，請重新查詢後操作結果。</p>
      <div class="table-wrap"><table><thead><tr><th><input type="checkbox" :disabled="queryDirty" :checked="allVisibleSelected" aria-label="全選目前結果" @change="toggleVisible" /></th><th>TestRecipeClass</th><th>PSNo</th><th>TestRecipeType</th><th>TestRecipeNo</th><th>TestRecipeName</th><th>DataType</th><th>SummaryTableName</th><th>IssueState</th><th>Creator／CreateDate</th><th>Reviser／ReviseDate</th><th>DataStamp</th></tr></thead><tbody>
        <tr v-for="item in filteredRows" :key="keyOf(item)" :class="{ selected: keyOf(item) === activeKey }" @click="selectRow(item)"><td><input type="checkbox" :disabled="queryDirty" :checked="selectedKeys.includes(keyOf(item))" :aria-label="`選取 ${item.testRecipeType}/${item.testRecipeNo}`" @click.stop @change="toggleRow(item, $event)" /></td><td>{{ classLabels[item.testRecipeClass] }}</td><td class="mono">{{ item.psNo }}</td><td class="mono">{{ item.testRecipeType }}</td><td class="mono">{{ item.testRecipeNo }}</td><td>{{ item.testRecipeName }}</td><td>{{ dataTypeLabels[item.dataType] }}</td><td class="mono">{{ item.summaryTableName || '—' }}</td><td><span class="state-chip" :class="`state-${item.issueState}`">{{ stateLabels[item.issueState] }}</span></td><td>{{ item.creator }}<small>{{ item.createDate }}</small></td><td>{{ item.reviser || '—' }}<small>{{ item.reviseDate || '—' }}</small></td><td>{{ item.dataStamp }}</td></tr>
        <tr v-if="!filteredRows.length"><td colspan="12" class="empty">此狀態沒有符合條件的測試項目。</td></tr>
      </tbody></table></div>
      <p class="hint">DataType：0 String、1 Numeric、2 DateTime；TransferType：0 Not Change、1 Upper Case、2 Lower Case。編輯僅限 Unfrozen；Active 刪除轉 Unused，Unfrozen／Unused 硬刪。</p>
    </section>

    <section class="panel audit-panel"><div class="panel-heading"><div><h2>DEV 操作紀錄</h2><p>僅記錄本頁假資料操作。</p></div></div><ul><li v-for="(entry, index) in audit" :key="`${entry}-${index}`">{{ entry }}</li></ul></section>

    <section v-if="issueStateFilter === 1 && filteredRows.length" class="panel"><div class="panel-heading"><div><h2>DEV 簽核回覆</h2><p>真實系統由 Issue workflow callback 更新狀態；這裡只模擬狀態轉換。</p></div></div><div class="workflow-list"><div v-for="item in filteredRows" :key="keyOf(item)" class="workflow-row"><span class="mono">{{ item.testRecipeType }}/{{ item.testRecipeNo }}</span><span>Pending</span><div class="button-row"><button :disabled="queryDirty" @click="workflowReturned(item, 'approved')">DEV 核准完成</button><button :disabled="queryDirty" @click="workflowReturned(item, 'returned')">DEV 退回</button></div></div></div></section>

    </div>
    <div v-if="editorOpen" class="modal-backdrop" @click.self="closeEditor"><section class="modal" role="dialog" aria-modal="true" :aria-label="editorTitle">
      <header class="modal-heading"><div><p class="eyebrow">測試項目定義</p><h2>{{ editorTitle }}</h2></div><button class="icon-button" aria-label="關閉" @click="closeEditor">×</button></header>
      <div class="form-grid">
        <label>TestRecipeClass<select v-model.number="form.testRecipeClass" :disabled="isEditing" @change="changeClass"><option :value="1">1 · 來料測試</option><option :value="2">2 · 廠內測試</option><option :value="3">3 · EDC 製程</option></select></label>
        <label>PSNo<select v-model="form.psNo" :disabled="isEditing"><option v-if="form.testRecipeClass !== 2" value="N/A">N/A（預設，可選 PS）</option><option v-for="ps in psOptions" :key="ps" :value="ps">{{ ps }}</option></select></label>
        <label>TestRecipeType<input v-model="form.testRecipeType" :readonly="isEditing" list="ssb01-type-options" maxlength="10" placeholder="英文字母開頭；最多 10 碼" autocomplete="off" /><datalist id="ssb01-type-options"><option v-for="type in suggestedTypes" :key="type" :value="type" /></datalist></label>
        <label>TestRecipeNo<input v-model="form.testRecipeNo" :readonly="isEditing" maxlength="50" placeholder="英文字母開頭；英數與底線" autocomplete="off" /></label>
        <label class="wide">TestRecipeName<input v-model="form.testRecipeName" maxlength="100" /></label>
        <label>DataType<select v-model.number="form.dataType"><option :value="0">0 · String</option><option :value="1">1 · Numeric</option><option :value="2">2 · DateTime</option></select></label>
        <label>TransferType<select v-model.number="form.transferType"><option :value="0">0 · Not Change</option><option :value="1">1 · Upper Case</option><option :value="2">2 · Lower Case</option></select></label>
        <label>DefaultValue<input v-model="form.defaultValue" maxlength="255" /></label>
        <label>核准後摘要表預覽<input :value="generatedSummaryTable" readonly /></label>
        <label class="wide">Description<textarea v-model="form.description" maxlength="255" rows="3" /></label>
      </div>
      <p v-if="editorError" class="form-error" role="alert">{{ editorError }}</p><p class="hint">TestRecipeType 由 Active recipe type 提供建議；同一 type 不可跨類別。Copy 會保留來源 key，需改成新的 TestRecipeNo。編輯鎖定類別、PSNo、Type、No。儲存後為 Unfrozen。</p>
      <footer class="modal-actions"><button @click="closeEditor">取消</button><button @click="saveRecord(false)">Apply</button><button class="primary" @click="saveRecord(true)">Confirm</button></footer>
    </section></div>

    <div v-if="deleteConfirmOpen" class="modal-backdrop" @click.self="deleteConfirmOpen = false"><section class="modal confirm-modal" role="dialog" aria-modal="true" aria-label="確認刪除"><p class="eyebrow">確認刪除</p><h2>處理 {{ deleteSnapshot.length }} 筆測試項目？</h2><ul><li v-for="item in deleteSnapshot" :key="keyOf(item)">{{ item.testRecipeType }}/{{ item.testRecipeNo }} · {{ stateLabels[item.issueState] }}</li></ul><p>Active 轉 Unused；Unfrozen／Unused 硬刪除。來源逐筆處理，前筆成功後遇錯即停止。</p><footer class="modal-actions"><button @click="deleteConfirmOpen = false">取消</button><button class="danger" @click="confirmDelete">確認</button></footer></section></div>

    <div v-if="approveConfirmOpen" class="modal-backdrop" @click.self="approveConfirmOpen = false"><section class="modal confirm-modal" role="dialog" aria-modal="true" aria-label="確認核准"><p class="eyebrow">Approve</p><h2>處理 {{ approveSnapshot.length }} 筆測試項目？</h2><ul><li v-for="item in approveSnapshot" :key="keyOf(item)">{{ item.testRecipeType }}/{{ item.testRecipeNo }} · {{ classLabels[item.testRecipeClass] }}</li></ul><p>DEV 結果：{{ approvalOutcome }}。正式系統核准會建立或更新摘要表、記錄表與動態欄位；本頁不執行 DDL。</p><footer class="modal-actions"><button @click="approveConfirmOpen = false">取消</button><button class="primary" @click="confirmApprove">確認</button></footer></section></div>
  </main>
  <main v-else class="recipe-page">此模組只提供 DEV 合成資料預覽。</main>
</template>

<style scoped>
.recipe-page{height:100%;overflow:auto;padding:20px 24px 32px;color:#182230;background:#f3f6fa;font:14px/1.45 "Segoe UI",Arial,sans-serif}.page-heading,.panel-heading,.modal-heading,.toolbar,.query-bar,.header-actions,.button-row,.modal-actions{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-heading{margin-bottom:16px}.page-heading h1,.panel h2,.modal h2{margin:0}.page-heading h1{font-size:24px}.subtitle,.panel-heading p{margin:4px 0 0;color:#667085}.eyebrow{margin:0 0 5px;color:#536b86;font-size:11px;font-weight:700;letter-spacing:.08em;text-transform:uppercase}.header-actions{justify-content:flex-end}.dev-badge,.count-pill{border-radius:999px;padding:6px 10px;background:#e7f1ff;color:#1554a0;font-weight:700}.notice,.impact-note,.panel{margin-bottom:14px;border:1px solid #d9e1eb;border-radius:8px;background:#fff}.notice{padding:10px 14px;color:#175b43;background:#edfaf4;border-color:#b7e4ce}.impact-note{display:flex;gap:10px;padding:11px 14px;background:#fff8e8;border-color:#f0d693;color:#6c4e0c}.panel{padding:16px}.panel-heading{margin-bottom:14px}.panel h2{font-size:17px}.state-tabs{display:flex;gap:7px;margin:12px 0}.state-tabs button{display:flex;gap:10px;align-items:center;border:1px solid #d0d8e2;background:#f8fafc;border-radius:6px;padding:8px 12px}.state-tabs button.active{border-color:#2870c4;background:#eaf3ff;color:#1458a1}.state-tabs span{font-size:11px;color:#64748b}.query-bar{justify-content:flex-start;padding:12px 0;border-top:1px solid #edf0f4}.query-bar label{width:min(420px,65%)}label{display:flex;flex-direction:column;gap:5px;font-size:12px;font-weight:600;color:#475467}input,select,textarea{min-width:0;border:1px solid #cbd5e1;border-radius:5px;background:#fff;color:#182230;padding:8px 9px;font:inherit}input:focus,select:focus,textarea:focus{outline:2px solid #9cc7f5;border-color:#4386ce}button{border:1px solid #cbd5e1;border-radius:5px;background:#fff;color:#253449;padding:8px 11px;font:inherit;cursor:pointer}button:hover:not(:disabled){background:#f0f5fb}button:disabled{opacity:.48;cursor:not-allowed}.button-row{justify-content:flex-start;flex-wrap:wrap}.button-row .primary,.primary{background:#1769aa;border-color:#1769aa;color:#fff}.button-row .primary:hover:not(:disabled),.primary:hover:not(:disabled){background:#0e548b}.danger{color:#a12a2a;border-color:#e3aaaa}.toolbar{padding:8px 0 13px}.workflow-mode{min-width:265px}.table-wrap{overflow:auto;border:1px solid #e3e8ef;border-radius:6px}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{padding:8px 9px;border-bottom:1px solid #edf0f4;text-align:left}th{position:sticky;top:0;background:#f5f7fa;color:#536174;font-weight:700}tbody tr{cursor:pointer}tbody tr:hover,tbody tr.selected{background:#eef6ff}td small{display:block;color:#738094;font-size:10px}.mono{font-family:Consolas,"Courier New",monospace}.state-chip{display:inline-block;border-radius:999px;padding:3px 8px;background:#eef2f7;color:#475467}.state-0{background:#fff2cc;color:#815b00}.state-1{background:#e9ddff;color:#542d90}.state-2{background:#d9f4e5;color:#17633c}.state--1{background:#e8ebef;color:#5e6876}.empty{text-align:center;color:#7b8797;padding:28px}.hint{margin:10px 0 0;color:#667085;font-size:12px}.audit-panel ul,.confirm-modal ul{margin:8px 0 0;padding-left:20px}.audit-panel li{padding:2px 0;color:#586579;font-size:12px}.workflow-list{display:grid;gap:8px}.workflow-row{display:grid;grid-template-columns:1fr 100px auto;align-items:center;gap:12px;padding:9px;border:1px solid #e4e9f0;border-radius:5px}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:#15223580}.modal{width:min(760px,96vw);max-height:90vh;overflow:auto;padding:20px;border-radius:9px;background:#fff;box-shadow:0 20px 70px #0d1b2b40}.modal-heading{margin-bottom:16px}.icon-button{font-size:22px;line-height:1;padding:4px 9px}.form-grid{display:grid;grid-template-columns:1fr 1fr;gap:12px}.wide{grid-column:1/-1}.form-error{padding:9px 11px;border-radius:5px;background:#fff0f0;color:#a12626}.modal-actions{justify-content:flex-end;margin-top:16px;padding-top:13px;border-top:1px solid #edf0f4}.confirm-modal{width:min(540px,96vw)}.workflow-row .button-row{justify-content:flex-end}
@media(max-width:800px){.recipe-page{padding:14px}.page-heading,.toolbar{align-items:flex-start;flex-direction:column}.header-actions{justify-content:flex-start}.query-bar{align-items:flex-start;flex-direction:column}.query-bar label{width:100%}.workflow-mode{width:100%}.form-grid{grid-template-columns:1fr}.wide{grid-column:auto}.workflow-row{grid-template-columns:1fr}.workflow-row .button-row{justify-content:flex-start}}
</style>
