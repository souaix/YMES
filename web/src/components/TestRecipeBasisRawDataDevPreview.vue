<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = 0 | 1 | 2 | -1
type RecipeClass = 1 | 2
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
const userNo = computed(() => props.currentUserNo.trim() || 'DEV01')
const fixtureDate = '2026-12-03'
const issueStateFilter = ref<IssueState>(0)
const stateLabels: Record<IssueState, string> = { 0: 'Unfrozen', 1: 'Pending', 2: 'Active', '-1': 'Unused' }
const classLabels: Record<RecipeClass, string> = { 1: '來料測試', 2: '廠內測試' }
const dataTypeLabels = ['String', 'Numeric', 'DateTime']
const transferTypeLabels = ['Not Change', 'Upper Case', 'Lower Case']
const psOptions = ['DEV_PS_COW', 'DEV_PS_CP', 'DEV_PS_FT', 'DEV_PS_EPI']
const conversionFixture: Record<string, string> = { 'SUPPLIER-LOT': 'SUPPLIER_LOT' }

function fixture(testRecipeType: string, testRecipeNo: string, testRecipeName: string, testRecipeClass: RecipeClass, psNo: string, dataType: 0 | 1 | 2, transferType: 0 | 1 | 2, defaultValue: string, description: string, conversionField: string, issueState: IssueState, creator: string, time: string, dataStamp: number, reviser = '', reviseTime = ''): RecipeRow {
  return { testRecipeType, testRecipeNo, testRecipeName, testRecipeClass, psNo, dataType, transferType, defaultValue, description, conversionField, issueState, creator, createDate: `${fixtureDate} ${time}`, reviser, reviseDate: reviser ? `${fixtureDate} ${reviseTime}` : '', dataStamp }
}

const initialRows = (): RecipeRow[] => [
  fixture('IQC_MATERIAL', 'MOISTURE', '含水率', 1, 'N/A', 1, 0, '0', 'DEV 合成資料：來料檢驗數值', 'N/A', 0, 'DEV02', '08:12:00', 0),
  fixture('IQC_MATERIAL', 'SUPPLIER-LOT', '供應商批號', 1, 'N/A', 0, 1, '', 'DEV 合成資料：需 SSB02 欄位轉換的來料批號', 'N/A', 2, 'DEV03', '08:34:00', 4, 'DEV01', '09:10:00'),
  fixture('FT_ELECTRICAL', 'LEAKAGE', '漏電流', 2, 'DEV_PS_FT', 1, 0, '0.05', 'DEV 合成資料：廠內電性測試', 'N/A', 0, 'DEV04', '09:05:00', 2),
  fixture('CP_PROBE', 'BIN_CODE', '測試分級', 2, 'DEV_PS_CP', 0, 1, '', 'DEV 合成資料：針測原始數據', 'BINCODE', 1, 'DEV02', '09:20:00', 1, 'DEV01', '10:02:00'),
  fixture('FT_ELECTRICAL', 'TEST_DATE', '測試日期', 2, 'DEV_PS_FT', 2, 0, '', 'DEV 合成資料：日期型測試欄位', 'N/A', -1, 'DEV03', '07:45:00', 3, 'DEV01', '08:15:00'),
]
const rows = ref<RecipeRow[]>(initialRows())

const searchDraft = ref('')
const searchApplied = ref('')
const queryDirty = computed(() => searchDraft.value.trim() !== searchApplied.value)
const selectedKeys = ref<string[]>([])
const activeKey = ref('')
const notice = ref('DEV 合成資料；不連資料庫、不執行簽核，也不建立或變更原始數據資料表。')
const audit = ref<string[]>(['載入 5 筆 DEV 合成原始數據項目。'])
const filteredRows = computed(() => rows.value
  .filter((item) => item.issueState === issueStateFilter.value)
  .filter((item) => !searchApplied.value || `${item.testRecipeType} ${item.testRecipeNo}`.toUpperCase().includes(searchApplied.value.toUpperCase()))
  .sort((a, b) => a.testRecipeType.localeCompare(b.testRecipeType) || a.testRecipeNo.localeCompare(b.testRecipeNo)))
const selectedRows = computed(() => filteredRows.value.filter((item) => selectedKeys.value.includes(keyOf(item))))
const activeRow = computed(() => !queryDirty.value && selectedRows.value.length === 1 ? selectedRows.value[0] : null)
const allVisibleSelected = computed(() => filteredRows.value.length > 0 && filteredRows.value.every((item) => selectedKeys.value.includes(keyOf(item))) )
const canDelete = computed(() => !queryDirty.value && selectedRows.value.length > 0 && selectedRows.value.every((item) => item.issueState === 0 || item.issueState === 2 || item.issueState === -1))
const canApprove = computed(() => !queryDirty.value && selectedRows.value.length > 0 && selectedRows.value.every((item) => item.issueState === 0))

function keyOf(item: Pick<RecipeRow, 'testRecipeType' | 'testRecipeNo'>): string { return `${item.testRecipeType}::${item.testRecipeNo}` }
function recordAction(message: string): void { notice.value = message; audit.value = [message, ...audit.value].slice(0, 8) }
function runQuery(): void {
  if (!isDevelopmentPreview.value || modalOpen.value) return
  searchApplied.value = searchDraft.value.trim()
  selectedKeys.value = []
  activeKey.value = ''
  recordAction(`以 TestRecipeType／TestRecipeNo 查詢，DEV 顯示 ${filteredRows.value.length} 筆。`)
}
function resetQuery(): void { if (!isDevelopmentPreview.value || modalOpen.value) return; searchDraft.value = ''; searchApplied.value = ''; selectedKeys.value = []; activeKey.value = ''; recordAction('已清除查詢條件。') }
function changeState(value: IssueState): void { if (!isDevelopmentPreview.value || modalOpen.value) return; issueStateFilter.value = value; selectedKeys.value = []; activeKey.value = '' }
function changeStateFromMenu(value: string): void { changeState(Number(value) as IssueState) }
function selectRow(item: RecipeRow): void { if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || !filteredRows.value.includes(item)) return; activeKey.value = keyOf(item); selectedKeys.value = [activeKey.value] }
function toggleRow(item: RecipeRow, event: Event): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || !filteredRows.value.includes(item)) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  const key = keyOf(item)
  selectedKeys.value = target.checked ? [...new Set([...selectedKeys.value, key])] : selectedKeys.value.filter((selected) => selected !== key)
  activeKey.value = selectedKeys.value.length === 1 ? selectedKeys.value[0] : ''
}
function toggleVisible(event: Event): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  const visible = filteredRows.value.map(keyOf)
  selectedKeys.value = target.checked ? visible : []
  activeKey.value = selectedKeys.value.length === 1 ? selectedKeys.value[0] : ''
}

const editorOpen = ref(false)
const editMode = ref<EditMode>('add')
const editSnapshot = ref<RecipeRow | null>(null)
const editorError = ref('')
const form = reactive<EditorForm>({ testRecipeType: '', testRecipeNo: '', testRecipeName: '', testRecipeClass: 1, psNo: 'N/A', dataType: 0, transferType: 0, defaultValue: '', description: '' })
const editorTitle = computed(() => ({ add: '新增原始數據項目', edit: '編輯原始數據項目', copy: '複製原始數據項目' })[editMode.value])
const activeTypeOptions = computed(() => [...new Set(rows.value.filter((item) => item.issueState === 2 && item.testRecipeClass === form.testRecipeClass).map((item) => item.testRecipeType))])
const isEditing = computed(() => editMode.value === 'edit')
const formConversionField = computed(() => conversionFixture[form.testRecipeNo.toUpperCase()] || editSnapshot.value?.conversionField || 'N/A')

function openEditor(mode: EditMode, source: RecipeRow | null = null): void {
  if (!isDevelopmentPreview.value || modalOpen.value || (mode !== 'add' && (queryDirty.value || !source || source !== activeRow.value)) || (mode === 'edit' && source?.issueState !== 0)) return
  editMode.value = mode
  editSnapshot.value = source ? { ...source } : null
  editorError.value = ''
  Object.assign(form, {
    testRecipeType: source?.testRecipeType ?? '', testRecipeNo: source?.testRecipeNo ?? '', testRecipeName: source?.testRecipeName ?? '',
    testRecipeClass: source?.testRecipeClass ?? 1, psNo: source?.psNo ?? 'N/A', dataType: source?.dataType ?? 0,
    transferType: source?.transferType ?? 0, defaultValue: source?.defaultValue ?? '', description: source?.description ?? '',
  })
  editorOpen.value = true
}
function setClass(value: RecipeClass): void { if (!isEditing.value) { form.testRecipeClass = value; if (value === 1) form.psNo = 'N/A' } }
function validateForm(): string {
  const type = form.testRecipeType.trim().toUpperCase()
  const no = form.testRecipeNo.toUpperCase()
  if (!no) return '請輸入 TestRecipeNo。'
  if (no === 'N/A') return 'TestRecipeNo 不可為 N/A。'
  if (/[\u4e00-\u9fff]/.test(no)) return 'TestRecipeNo 不可包含中文字。'
  if (!type || !/^[A-Z][A-Z0-9_]*$/.test(type)) return 'TestRecipeType 必須以英文字母開頭，並由英數字或底線組成。'
  if (type.length + 1 + no.length > 30) return 'TestRecipeType_TestRecipeNo 組合不可超過 30 個字元。'
  if (/[\u4e00-\u9fff]/.test(no)) return 'TestRecipeNo 不可包含中文字。'
  if (/[^A-Z0-9_]/.test(no) && !conversionFixture[no]) return '特殊字元 TestRecipeNo 必須先有 SSB02 的 Active 欄位轉換設定。'
  if (form.testRecipeName === '') return '請輸入 TestRecipeName。'
  if (form.dataType === 1 && form.defaultValue.trim() && !Number.isFinite(Number(form.defaultValue))) return 'Numeric 的 DefaultValue 必須為數值。'
  if (form.dataType === 2 && form.defaultValue.trim() && Number.isNaN(Date.parse(form.defaultValue))) return 'DateTime 的 DefaultValue 必須為日期時間。'
  if (form.dataType === 0 && form.defaultValue.trim() && Number.isFinite(Number(form.defaultValue))) return 'String 的 DefaultValue 不可為純數字。'
  if (form.testRecipeClass === 2 && !psOptions.includes(form.psNo)) return '廠內測試需選擇有效的 PSNo。'
  const excludedKey = editMode.value === 'edit' && editSnapshot.value ? keyOf(editSnapshot.value) : ''
  const otherTypes = rows.value.filter((item) => item.testRecipeType === type && keyOf(item) !== excludedKey)
  if (otherTypes.some((item) => item.testRecipeClass !== form.testRecipeClass)) return '同一 TestRecipeType 不可設定不同 TestRecipeClass。'
  if (rows.value.some((item) => item.testRecipeType === type && item.testRecipeNo === no && keyOf(item) !== excludedKey)) return '相同 TestRecipeType／TestRecipeNo 已存在。'
  return ''
}
function saveRecord(closeAfterSave: boolean): void {
  if (!isDevelopmentPreview.value || !editorOpen.value) return
  if (editMode.value !== 'add' && (!editSnapshot.value || !rows.value.some((item) => keyOf(item) === keyOf(editSnapshot.value!) && item.dataStamp === editSnapshot.value!.dataStamp && item.issueState === editSnapshot.value!.issueState))) { editorError.value = '來源資料已變更，請重新載入。'; return }
  editorError.value = validateForm()
  if (editorError.value) return
  const type = form.testRecipeType.trim().toUpperCase()
  const no = form.testRecipeNo.toUpperCase()
  const stamp = new Date().toLocaleTimeString('zh-TW', { hour12: false })
  const now = `${fixtureDate} ${stamp}`
  if (editMode.value === 'edit' && editSnapshot.value) {
    const index = rows.value.findIndex((item) => keyOf(item) === keyOf(editSnapshot.value!) && item.dataStamp === editSnapshot.value!.dataStamp && item.issueState === 0)
    if (index < 0) { editorError.value = '資料已變更或狀態不再是 Unfrozen，請重新載入。'; return }
    const current = rows.value[index]
    rows.value[index] = { ...current, testRecipeName: form.testRecipeName, dataType: form.dataType, transferType: form.transferType, defaultValue: form.defaultValue, description: form.description, reviser: userNo.value, reviseDate: now, dataStamp: current.dataStamp + 1 }
    recordAction(`已編輯 ${type}/${no}；DEV DataStamp 增加為 ${current.dataStamp + 1}。`)
  } else {
    const newRow: RecipeRow = { testRecipeType: type, testRecipeNo: no, testRecipeName: form.testRecipeName, testRecipeClass: form.testRecipeClass, psNo: form.testRecipeClass === 1 && !form.psNo.trim() ? 'N/A' : form.psNo.trim(), dataType: form.dataType, transferType: form.transferType, defaultValue: form.defaultValue, description: form.description, conversionField: 'N/A', issueState: 0, creator: userNo.value, createDate: now, reviser: '', reviseDate: '', dataStamp: 0 }
    rows.value.push(newRow)
    editMode.value = 'edit'
    editSnapshot.value = { ...newRow }
    selectedKeys.value = []
    issueStateFilter.value = 0
    searchApplied.value = ''
    searchDraft.value = ''
    activeKey.value = ''; selectedKeys.value = []
    recordAction(`已新增 ${type}/${no}，初始狀態為 Unfrozen。`)
  }
  if (closeAfterSave) editorOpen.value = false
  else if (editMode.value === 'edit') editSnapshot.value = { ...rows.value.find((item) => item.testRecipeType === type && item.testRecipeNo === no)! }
}
function closeEditor(): void { editorOpen.value = false; editorError.value = '' }

const deleteConfirmOpen = ref(false)
const deleteSnapshot = ref<RecipeRow[]>([])
function askDelete(): void { if (!isDevelopmentPreview.value || modalOpen.value || !canDelete.value) return; deleteSnapshot.value = selectedRows.value.map((item) => ({ ...item })); deleteConfirmOpen.value = true }
function confirmDelete(): void {
  if (!isDevelopmentPreview.value || !deleteConfirmOpen.value) return
  let changed = 0
  let stoppedAt = ''
  for (const snapshot of deleteSnapshot.value) {
    const index = rows.value.findIndex((item) => keyOf(item) === keyOf(snapshot))
    if (index < 0 || rows.value[index].issueState !== snapshot.issueState || rows.value[index].dataStamp !== snapshot.dataStamp) { stoppedAt = `${snapshot.testRecipeType}/${snapshot.testRecipeNo} 遇到狀態或 DataStamp 衝突，停止後續資料`; break }
    const current = rows.value[index]
    if (current.issueState === 2) rows.value[index] = { ...current, issueState: -1, reviser: userNo.value, reviseDate: `${fixtureDate} ${new Date().toLocaleTimeString('zh-TW', { hour12: false })}`, dataStamp: current.dataStamp + 1 }
    else if (current.issueState === 0 || current.issueState === -1) rows.value.splice(index, 1)
    changed += 1
  }
  if (changed || stoppedAt) recordAction(`已依序處理 ${changed} 筆刪除${stoppedAt ? `；${stoppedAt}` : ''}。Active 轉 Unused，Unfrozen／Unused 硬刪除；不回復先前成功項目。`)
  deleteConfirmOpen.value = false; deleteSnapshot.value = []; selectedKeys.value = []; activeKey.value = ''
}

const approveConfirmOpen = ref(false)
const approveSnapshot = ref<RecipeRow[]>([])
const approvalMode = ref<'direct' | 'workflow'>('direct')
const workflowHasDetail = ref(true)
function askApprove(): void { if (!isDevelopmentPreview.value || modalOpen.value || !canApprove.value) return; approveSnapshot.value = selectedRows.value.map((item) => ({ ...item })); approveConfirmOpen.value = true }
function confirmApprove(): void {
  if (!isDevelopmentPreview.value || !approveConfirmOpen.value) return
  for (const snapshot of approveSnapshot.value) {
    const index = rows.value.findIndex((item) => keyOf(item) === keyOf(snapshot))
    if (index < 0 || rows.value[index].dataStamp !== snapshot.dataStamp || rows.value[index].issueState !== 0) { recordAction(`核准在 ${snapshot.testRecipeType}/${snapshot.testRecipeNo} 遇到狀態或 DataStamp 衝突，停止後續資料。`); break }
    const current = rows.value[index]
    const toPending = approvalMode.value === 'workflow' && workflowHasDetail.value
    rows.value[index] = { ...current, issueState: toPending ? 1 : 2, conversionField: conversionFixture[current.testRecipeNo] || (current.testRecipeNo === 'BIN_CODE' ? 'BINCODE' : 'N/A'), reviser: userNo.value, reviseDate: `${fixtureDate} ${new Date().toLocaleTimeString('zh-TW', { hour12: false })}`, dataStamp: current.dataStamp + 1 }
    if (!toPending && current.testRecipeClass === 2) recordAction(`DEV 模擬 ${current.testRecipeType} 核准；正式來源會檢查／配置 TBLWIPRAWDATA_${current.testRecipeType} 與 TBLWIPRAWRECORD_${current.testRecipeType}，本頁不執行 DDL。`)
    else if (toPending) recordAction(`DEV 模擬 ${current.testRecipeType}/${current.testRecipeNo} 送入 Issue workflow，狀態為 Pending。`)
    else recordAction(`DEV 模擬 ${current.testRecipeType}/${current.testRecipeNo} 直接核准為 Active。`)
  }
  approveConfirmOpen.value = false; approveSnapshot.value = []; selectedKeys.value = []; changeState(issueStateFilter.value)
}
function workflowReturned(item: RecipeRow, result: 'approved' | 'returned'): void {
  if (!isDevelopmentPreview.value || modalOpen.value || queryDirty.value || item.issueState !== 1 || !filteredRows.value.includes(item)) return
  const index = rows.value.findIndex((row) => keyOf(row) === keyOf(item))
  if (index < 0 || rows.value[index].issueState !== 1 || rows.value[index].dataStamp !== item.dataStamp) return
  rows.value[index] = { ...rows.value[index], issueState: result === 'approved' ? 2 : 0 }
  recordAction(`DEV workflow callback：${item.testRecipeType}/${item.testRecipeNo} → ${stateLabels[rows.value[index].issueState]}。`)
  changeState(issueStateFilter.value)
}
const modalOpen = computed(() => editorOpen.value || deleteConfirmOpen.value || approveConfirmOpen.value)
watch(queryDirty, (dirty) => { if (dirty) { selectedKeys.value = []; activeKey.value = '' } }, { flush: 'sync' })
watch([isDevelopmentPreview, () => props.currentUserNo], () => {
  editorOpen.value = false; deleteConfirmOpen.value = false; approveConfirmOpen.value = false
  editSnapshot.value = null; deleteSnapshot.value = []; approveSnapshot.value = []; editorError.value = ''
  selectedKeys.value = []; activeKey.value = ''; searchDraft.value = ''; searchApplied.value = ''
  issueStateFilter.value = 0; approvalMode.value = 'direct'; workflowHasDetail.value = true
  Object.assign(form, { testRecipeType: '', testRecipeNo: '', testRecipeName: '', testRecipeClass: 1, psNo: 'N/A', dataType: 0, transferType: 0, defaultValue: '', description: '' })
  rows.value = initialRows()
  notice.value = 'DEV 合成資料；不連資料庫、不執行簽核，也不建立或變更原始數據資料表。'
  audit.value = ['載入 5 筆 DEV 合成原始數據項目。']
}, { flush: 'sync' })
</script>

<template>
  <main v-if="isDevelopmentPreview" class="raw-page">
    <div :inert="modalOpen">
    <header class="page-heading">
      <div><p class="eyebrow">SYS · SSB04</p><h1>測試項目主檔_測試原始數據</h1><p class="subtitle">維護來料／廠內測試的 raw data 欄位定義與 SSB02 欄位轉換。</p></div>
      <div class="header-actions"><span class="dev-badge">DEV 合成資料</span><button @click="emit('close')">關閉功能</button></div>
    </header>
    <section class="notice" role="status">{{ notice }} <span v-if="queryDirty">查詢條件已修改，請重新查詢。</span></section>
    <section class="impact-note"><strong>正式來源提醒</strong><span>廠內類別直接核准會檢查或建立依 TestRecipeType 命名的 raw data／raw record 結構；DEV 僅記錄模擬結果，不執行 DDL。原生 Oracle DDL／metadata 尚缺。</span></section>
    <section class="panel query-panel">
      <div class="query-fields"><label>TestRecipeType／TestRecipeNo<input v-model="searchDraft" placeholder="輸入測試類別或項目編號" @keyup.enter="runQuery" /></label><button class="primary" @click="runQuery">查詢</button><button @click="resetQuery">清除</button></div>
      <nav class="state-tabs" aria-label="簽核狀態"><button v-for="(label, rawState) in stateLabels" :key="rawState" :class="{ active: issueStateFilter === Number(rawState) }" @click="changeStateFromMenu(rawState)">{{ label }} <span>{{ rows.filter((item) => item.issueState === Number(rawState)).length }}</span></button></nav>
      <div class="toolbar"><div><button @click="openEditor('add')">新增</button><button :disabled="!activeRow || activeRow.issueState !== 0" @click="openEditor('edit', activeRow || undefined)">編輯</button><button :disabled="!activeRow" @click="openEditor('copy', activeRow || undefined)">複製</button><button :disabled="!canDelete" @click="askDelete">刪除選取</button><button :disabled="!canApprove" @click="askApprove">核准選取</button></div><span>{{ filteredRows.length }} 筆 · 已選 {{ selectedRows.length }} 筆</span></div>
      <div class="table-wrap"><table><thead><tr><th><input type="checkbox" :checked="allVisibleSelected" :disabled="queryDirty" aria-label="全選目前結果" @change="toggleVisible" /></th><th>類別</th><th>PSNo</th><th>TestRecipeType</th><th>TestRecipeNo</th><th>名稱</th><th>型別</th><th>Description</th><th>ConversionField</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th></tr></thead><tbody><tr v-for="item in filteredRows" :key="keyOf(item)" :class="{ selected: activeKey === keyOf(item) }" @click="selectRow(item)"><td><input type="checkbox" :checked="selectedKeys.includes(keyOf(item))" :disabled="queryDirty" :aria-label="`選取 ${item.testRecipeType}/${item.testRecipeNo}`" @click.stop @change="toggleRow(item, $event)" /></td><td>{{ classLabels[item.testRecipeClass] }}</td><td class="mono">{{ item.psNo }}</td><td class="mono">{{ item.testRecipeType }}</td><td class="mono">{{ item.testRecipeNo }}</td><td>{{ item.testRecipeName }}</td><td>{{ dataTypeLabels[item.dataType] }}</td><td>{{ item.description }}</td><td class="mono">{{ item.conversionField }}</td><td>{{ item.creator }}</td><td>{{ item.createDate }}</td><td>{{ item.reviser || '—' }}</td><td>{{ item.reviseDate || '—' }}</td></tr><tr v-if="filteredRows.length === 0"><td colspan="13" class="empty">沒有符合條件的合成資料。</td></tr></tbody></table></div>
      <footer class="table-foot">顯示建立／修改者：{{ activeRow?.creator || '—' }} · {{ activeRow?.createDate || '—' }}　{{ activeRow?.reviser ? `最後修改 ${activeRow.reviser} · ${activeRow.reviseDate}` : '' }}</footer>
    </section>
    <section v-if="issueStateFilter === 1 && filteredRows.length" class="panel workflow-panel"><div class="panel-heading"><div><h2>DEV 簽核回覆</h2><p>來源由 Issue workflow callback 更新簽核狀態；這裡只變更合成資料。</p></div></div><div v-for="item in filteredRows" :key="keyOf(item)" class="workflow-row"><span class="mono">{{ item.testRecipeType }}/{{ item.testRecipeNo }}</span><div class="button-row"><button :disabled="queryDirty" @click="workflowReturned(item, 'approved')">DEV 核准完成</button><button :disabled="queryDirty" @click="workflowReturned(item, 'returned')">DEV 退回</button></div></div></section>
    <section class="panel audit-panel"><div class="panel-heading"><div><h2>操作紀錄</h2><p>僅記錄本頁合成資料操作。</p></div></div><ul><li v-for="(entry, index) in audit" :key="`${entry}-${index}`">{{ entry }}</li></ul></section>

    </div>
    <div v-if="editorOpen" class="modal-backdrop" @click.self="closeEditor"><section class="modal" role="dialog" aria-modal="true" :aria-label="editorTitle"><header class="modal-heading"><div><p class="eyebrow">SSB04 欄位定義</p><h2>{{ editorTitle }}</h2></div><button class="icon-button" aria-label="關閉" @click="closeEditor">×</button></header>
      <div class="form-grid"><fieldset class="class-choice"><legend>TestRecipeClass</legend><label><input type="radio" :checked="form.testRecipeClass === 1" :disabled="isEditing" @change="setClass(1)" /> 來料測試</label><label><input type="radio" :checked="form.testRecipeClass === 2" :disabled="isEditing" @change="setClass(2)" /> 廠內測試</label></fieldset>
        <label>PSNo<select v-model="form.psNo" :disabled="isEditing || form.testRecipeClass === 1"><option value="N/A">N/A</option><option v-for="ps in psOptions" :key="ps" :value="ps">{{ ps }}</option></select></label>
        <label>TestRecipeType<input v-model="form.testRecipeType" list="ssb04-types" :disabled="isEditing" /><datalist id="ssb04-types"><option v-for="type in activeTypeOptions" :key="type" :value="type" /></datalist></label>
        <label>TestRecipeNo<input v-model="form.testRecipeNo" maxlength="30" :disabled="isEditing" /></label>
        <label class="wide">TestRecipeName<input v-model="form.testRecipeName" /></label>
        <label>DataType<select v-model.number="form.dataType"><option :value="0">String</option><option :value="1">Numeric</option><option :value="2">DateTime</option></select></label>
        <label>TransferType<select v-model.number="form.transferType"><option :value="0">Not Change</option><option :value="1">Upper Case</option><option :value="2">Lower Case</option></select></label>
        <label>DefaultValue<input v-model="form.defaultValue" /></label>
        <label>ConversionField<input :value="formConversionField" disabled /></label>
        <label class="wide">Description<textarea v-model="form.description" rows="3" /></label>
      </div>
      <p v-if="editorError" class="form-error" role="alert">{{ editorError }}</p><p class="hint">編輯僅允許 Unfrozen，並鎖定類別、PSNo、Type、No；Copy 保留來源 key，需改成新的 TestRecipeNo。新增／複製存為 Unfrozen。PSNo、欄位長度以實際 Oracle metadata 為準。</p>
      <footer class="modal-actions"><button @click="closeEditor">取消</button><button @click="saveRecord(false)">Apply</button><button class="primary" @click="saveRecord(true)">Confirm</button></footer>
    </section></div>
    <div v-if="deleteConfirmOpen" class="modal-backdrop" @click.self="deleteConfirmOpen = false"><section class="modal confirm-modal" role="dialog" aria-modal="true" aria-label="確認刪除"><p class="eyebrow">確認刪除</p><h2>處理 {{ deleteSnapshot.length }} 筆項目？</h2><ul><li v-for="item in deleteSnapshot" :key="keyOf(item)">{{ item.testRecipeType }}/{{ item.testRecipeNo }} · {{ stateLabels[item.issueState] }}</li></ul><p>Active 轉 Unused；Unfrozen／Unused 硬刪除。來源逐筆處理，遇錯會停止，先前成功不回復。</p><footer class="modal-actions"><button @click="deleteConfirmOpen = false">取消</button><button class="danger" @click="confirmDelete">確認</button></footer></section></div>
    <div v-if="approveConfirmOpen" class="modal-backdrop" @click.self="approveConfirmOpen = false"><section class="modal confirm-modal" role="dialog" aria-modal="true" aria-label="確認核准"><p class="eyebrow">Approve</p><h2>處理 {{ approveSnapshot.length }} 筆項目？</h2><ul><li v-for="item in approveSnapshot" :key="keyOf(item)">{{ item.testRecipeType }}/{{ item.testRecipeNo }} · {{ classLabels[item.testRecipeClass] }}</li></ul><label class="choice-line">核准流程<select v-model="approvalMode"><option value="direct">無簽核 Job／無 Detail：直接 Active</option><option value="workflow">有簽核 Job</option></select></label><label v-if="approvalMode === 'workflow'" class="choice-line"><input v-model="workflowHasDetail" type="checkbox" /> Job 有 Detail（送入 Pending）</label><p>DEV 不連 Issue Service 或資料庫。直接核准廠內類別時，只記錄來源 runtime table side effect，不執行 DDL。</p><footer class="modal-actions"><button @click="approveConfirmOpen = false">取消</button><button class="primary" @click="confirmApprove">確認</button></footer></section></div>
  </main>
  <main v-else class="raw-page">此模組只提供 DEV 合成資料預覽。</main>
</template>

<style scoped>
.raw-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f3f6fa;color:#182230;font:14px/1.45 "Segoe UI","Microsoft JhengHei",sans-serif}.page-heading,.header-actions,.panel-heading,.toolbar,.toolbar>div,.query-fields,.state-tabs,.button-row,.modal-heading,.modal-actions,.workflow-row{display:flex;align-items:center;gap:10px}.page-heading{justify-content:space-between;margin:0 auto 16px;max-width:1600px}.page-heading h1{margin:2px 0;font-size:25px}.eyebrow{margin:0;color:#53708f;font-size:11px;font-weight:700;letter-spacing:.08em;text-transform:uppercase}.subtitle,.panel-heading p,.hint,.table-foot{margin:4px 0 0;color:#64748b}.header-actions{align-self:flex-start}.dev-badge,.state-pill{border-radius:999px;background:#e8f3ff;color:#135b9c;padding:5px 10px;font-size:12px;font-weight:700}.notice,.impact-note,.panel{max-width:1600px;margin:0 auto 14px;border:1px solid #dbe3ed;border-radius:10px;background:#fff}.notice{padding:10px 14px;background:#f0f8ff;color:#24557c}.impact-note{display:flex;gap:10px;padding:11px 14px;background:#fff9e8;color:#66501d}.panel{padding:16px}.query-fields{align-items:end}.query-fields label{flex:1}.raw-page label{display:grid;gap:5px;color:#526174;font-size:12px;font-weight:600}.raw-page input:not([type=checkbox]):not([type=radio]),.raw-page select,.raw-page textarea{width:100%;min-width:0;border:1px solid #cbd5e1;border-radius:6px;padding:8px 9px;background:#fff;color:#172033;font:inherit}.raw-page input:disabled,.raw-page select:disabled{background:#f1f5f9;color:#64748b}button{border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#243244;padding:8px 11px;font:inherit;cursor:pointer}button:hover:not(:disabled){border-color:#6c8db2;background:#f8fbff}button:disabled{cursor:not-allowed;opacity:.48}.primary{border-color:#2268a8;background:#2268a8;color:#fff}.primary:hover:not(:disabled){background:#185589;color:#fff}.danger{border-color:#c0392b;background:#c0392b;color:white}.state-tabs{margin-top:16px;border-bottom:1px solid #e2e8f0;gap:4px}.state-tabs button{border:0;border-radius:6px 6px 0 0;background:transparent;color:#64748b}.state-tabs button.active{background:#eaf2fb;color:#174d7d;font-weight:700}.state-tabs span{margin-left:4px;color:#8492a3}.toolbar{justify-content:space-between;padding:14px 0 10px}.toolbar>div{flex-wrap:wrap}.toolbar>span{color:#64748b;white-space:nowrap}.table-wrap{overflow:auto;border:1px solid #e2e8f0;border-radius:8px}table{width:100%;border-collapse:collapse;white-space:nowrap}th,td{padding:9px 10px;border-bottom:1px solid #edf1f5;text-align:left}th{position:sticky;top:0;background:#f7f9fc;color:#536274;font-size:12px}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.selected{background:#eaf3fb}.mono{font-family:Consolas,"Courier New",monospace}.empty{text-align:center;color:#78879a;padding:28px}.state-0{background:#fff4d8;color:#8a6214}.state-1{background:#f0eaff;color:#6945a0}.state-2{background:#e5f6eb;color:#217241}.state-unused{background:#eef0f3;color:#616b78}.table-foot{padding-top:10px;font-size:12px}.panel-heading{justify-content:space-between}.panel-heading h2{margin:0;font-size:17px}.audit-panel ul,.confirm-modal ul{margin:10px 0 0;padding-left:20px;color:#58677a}.audit-panel li{padding:3px 0}.workflow-row{justify-content:space-between;padding:10px 0;border-top:1px solid #edf1f5}.button-row{flex-wrap:wrap}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:#14213280}.modal{width:min(760px,96vw);max-height:92vh;overflow:auto;border-radius:12px;background:white;padding:22px;box-shadow:0 24px 80px #0e1b2d40}.confirm-modal{width:min(600px,96vw)}.modal-heading{justify-content:space-between;margin-bottom:14px}.modal-heading h2,.confirm-modal h2{margin:3px 0 0}.icon-button{font-size:22px;line-height:1;padding:5px 10px}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}.wide{grid-column:1/-1}.class-choice{grid-column:1/-1;display:flex;gap:18px;border:1px solid #dbe3ed;border-radius:7px}.class-choice legend{padding:0 4px;color:#526174;font-size:12px}.class-choice label,.choice-line{display:flex!important;align-items:center;gap:8px}.class-choice input,.choice-line input{width:auto}.form-error{color:#b42318;font-weight:600}.hint{padding:10px;border-radius:6px;background:#f5f8fb;font-size:12px}.modal-actions{justify-content:flex-end;margin-top:16px}.choice-line{margin:12px 0}.choice-line select{max-width:360px}@media(max-width:780px){.raw-page{padding:16px}.page-heading{align-items:flex-start}.header-actions{flex-direction:column}.query-fields{align-items:stretch;flex-wrap:wrap}.query-fields label{flex-basis:100%}.toolbar{align-items:flex-start;flex-direction:column}.form-grid{grid-template-columns:1fr}.wide,.class-choice{grid-column:auto}.class-choice{flex-direction:column}.impact-note{display:block}.impact-note span{display:block;margin-top:5px}}
</style>
