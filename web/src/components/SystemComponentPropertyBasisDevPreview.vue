<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type PropertyRow = {
  propertyNo: string
  propertyName: string
  dataType: number
  transferType: number
  updateType: number
  tableType: number
  tableName: string
  fieldName: string
  description: string
  issueState: IssueState
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
  hasApprovalDetail: boolean
}
type PropertyForm = Omit<PropertyRow, 'issueState' | 'creator' | 'createDate' | 'reviser' | 'reviseDate' | 'dataStamp' | 'hasApprovalDetail'>
const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUser = computed(() => props.currentUserNo?.trim() || 'DEV01')
const fixtureDay = '2026-12-02'

// All rows and table/field names here are synthetic and stay in browser memory.
const seedRows: PropertyRow[] = [
  { propertyNo: 'DEV_COMP_KIND', propertyName: '合成元件類型', dataType: 1, transferType: 1, updateType: 0, tableType: 0, tableName: '', fieldName: '', description: 'DEV 範例：系統元件屬性，字串轉大寫', issueState: 0, creator: 'DEV01', createDate: `${fixtureDay} 08:10:00`, reviser: 'DEV01', reviseDate: `${fixtureDay} 08:10:00`, dataStamp: 0, hasApprovalDetail: false },
  { propertyNo: 'DEV_COMP_QTY', propertyName: '合成元件良品數增量', dataType: 0, transferType: 0, updateType: 1, tableType: 1, tableName: 'tblWIPComponentState', fieldName: 'GOODQTY', description: 'DEV 範例：metadata 中的元件良品數欄位；累加只模擬表單驗證', issueState: 0, creator: 'DEV02', createDate: `${fixtureDay} 08:20:00`, reviser: 'DEV02', reviseDate: `${fixtureDay} 08:20:00`, dataStamp: 0, hasApprovalDetail: true },
  { propertyNo: 'DEV_COMP_MEMO', propertyName: '合成元件批號', dataType: 1, transferType: 0, updateType: 0, tableType: 1, tableName: 'tblWIPComponentState', fieldName: 'S_BATCHID', description: 'DEV 範例：使用 MESTEST DDL 已存在的欄位', issueState: 2, creator: 'DEV03', createDate: `${fixtureDay} 07:50:00`, reviser: 'DEV03', reviseDate: `${fixtureDay} 08:40:00`, dataStamp: 2, hasApprovalDetail: false },
  { propertyNo: 'DEV_COMP_DATE', propertyName: '合成元件檢測時間', dataType: 3, transferType: 0, updateType: 0, tableType: 0, tableName: '', fieldName: '', description: 'DEV 範例：Pending 簽核流程', issueState: 1, creator: 'DEV04', createDate: `${fixtureDay} 08:30:00`, reviser: 'DEV04', reviseDate: `${fixtureDay} 08:34:00`, dataStamp: 1, hasApprovalDetail: true },
  { propertyNo: 'DEV_COMP_OLD', propertyName: '合成舊元件標記', dataType: 4, transferType: 0, updateType: 0, tableType: 0, tableName: '', fieldName: '', description: 'DEV 範例：Unused 可重新實體刪除', issueState: -1, creator: 'DEV02', createDate: `${fixtureDay} 07:55:00`, reviser: 'DEV02', reviseDate: `${fixtureDay} 08:00:00`, dataStamp: 2, hasApprovalDetail: false },
]

const stateOptions: Array<{ value: IssueState; label: string }> = [
  { value: 0, label: 'Unfrozen' }, { value: 1, label: 'Pending' }, { value: 2, label: 'Active' }, { value: -1, label: 'Unused' },
]
const stateNames: Record<IssueState, string> = { '-1': 'Unused', 0: 'Unfrozen', 1: 'Pending', 2: 'Active' }
const dataTypeOptions = [
  { value: 0, label: 'Numeric' }, { value: 1, label: 'String' }, { value: 2, label: 'Percent' }, { value: 3, label: 'DateTime' }, { value: 4, label: 'Boolean' },
]
const transferTypeOptions = [
  { value: 0, label: 'Not Change' }, { value: 1, label: 'Upper Case' }, { value: 2, label: 'Lower Case' },
]
const updateTypeOptions = [{ value: 0, label: 'Override' }, { value: 1, label: 'Accumulate' }]
const componentTableOptions = ['tblWIPComponentState']
const componentStateFieldOptions = ['LOTNO', 'COMPONENTNO', 'GOODQTY', 'SCRAPQTY', 'UNITNO', 'EXECUTESTATE', 'STATUS', 'LOTSERIAL', 'COMPONENTLOTNO', 'SLOTNO', 'S_BATCHID', 'S_CASSETTENO', 'S_COLOR', 'S_CYCLENO', 'S_EPI_INVQPRUN', 'S_FEEDBACKSTATE', 'S_HOOPNO', 'S_LASERMARK', 'S_MOCVDEQPNO', 'S_POSITION', 'S_RUNNO', 'S_SUBSTRATE_ID', 'S_WAFERCODE', 'S_WAFERFEEDBACKSTATUS', 'S_WAFERSIZE', 'S_FORMBATCHSEQNO', 'S_GLOTSEQNO', 'S_GLOTID', 'S_GLOTSERIALNO', 'S_BATCHSEQNO', 'S_RUNGROUPID', 'S_RUNGROUPSEQNO', 'S_RUNGROUPSERIALNO', 'G_LASERMARK']
const rows = ref<PropertyRow[]>(cloneRows(seedRows))
const searchPropertyNo = ref('')
const stateFilter = ref<IssueState>(0)
const selectedPropertyNos = ref<string[]>(['DEV_COMP_KIND'])
const focusedPropertyNo = ref<string | null>('DEV_COMP_KIND')
const notice = ref('合成 DEV 假資料；查詢、CRUD、刪除與簽核只在本頁記憶體模擬。')
const audit = ref<string[]>(['DEV fixture 載入；未呼叫 Service、資料庫或 Issue Management。'])
const visibleRows = computed(() => rows.value.filter((row) => row.issueState === stateFilter.value && row.propertyNo.toUpperCase().includes(searchPropertyNo.value.trim().toUpperCase())))
const selectedRows = computed(() => selectedPropertyNos.value.map((no) => visibleRows.value.find((row) => row.propertyNo === no)).filter((row): row is PropertyRow => Boolean(row)))
const focusedRow = computed(() => selectedRows.value.length === 1 ? selectedRows.value[0] : undefined)
const stateCounts = computed(() => Object.fromEntries(stateOptions.map((state) => [state.value, rows.value.filter((row) => row.issueState === state.value).length])) as Record<IssueState, number>)

const modalOpen = ref(false)
const confirmAction = ref<'delete' | 'approve' | null>(null)
const confirmTargets = ref<PropertyRow[]>([])
const formMode = ref<'add' | 'edit' | 'copy'>('add')
const editingPropertyNo = ref<string | null>(null)
const sourceNo = ref<string | null>(null)
const sourceSnapshot = ref('')
const formError = ref('')
const formSaved = ref(false)
const form = reactive<PropertyForm>(emptyForm())
watch([usesDevelopmentPreview, () => props.currentUserNo], resetFixture, { flush: 'sync' })

function cloneRows(source: PropertyRow[]): PropertyRow[] { return source.map((row) => ({ ...row })) }
function emptyForm(): PropertyForm {
  return { propertyNo: '', propertyName: '', dataType: 1, transferType: 0, updateType: 0, tableType: 0, tableName: '', fieldName: '', description: '' }
}
function resetFixture(): void {
  rows.value = cloneRows(seedRows)
  searchPropertyNo.value = ''
  stateFilter.value = 0
  selectedPropertyNos.value = ['DEV_COMP_KIND']
  focusedPropertyNo.value = 'DEV_COMP_KIND'
  modalOpen.value = false
  confirmAction.value = null
  confirmTargets.value = []
  formMode.value = 'add'
  editingPropertyNo.value = null
  sourceNo.value = null
  sourceSnapshot.value = ''
  formError.value = ''
  formSaved.value = false
  Object.assign(form, emptyForm())
  notice.value = '合成 DEV 假資料；查詢、CRUD、刪除與簽核只在本頁記憶體模擬。'
  audit.value = ['DEV fixture 載入；未呼叫 Service、資料庫或 Issue Management。']
}
function stateLabel(state: IssueState): string { return stateNames[state] }
function optionLabel(options: Array<{ value: number; label: string }>, value: number): string { return options.find((option) => option.value === value)?.label ?? String(value) }
watch(visibleRows, (visible) => {
  const valid = new Set(visible.map((row) => row.propertyNo))
  selectedPropertyNos.value = selectedPropertyNos.value.filter((no) => valid.has(no))
  focusedPropertyNo.value = selectedPropertyNos.value.length === 1 ? selectedPropertyNos.value[0]! : null
}, { flush: 'sync' })
function selectRow(row: PropertyRow): void {
  if (modalOpen.value || confirmAction.value) return
  selectedPropertyNos.value = [row.propertyNo]; focusedPropertyNo.value = row.propertyNo
}
function toggleSelection(propertyNo: string, event: Event): void {
  if (modalOpen.value || confirmAction.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedPropertyNos.value = target.checked ? [...new Set([...selectedPropertyNos.value, propertyNo])] : selectedPropertyNos.value.filter((no) => no !== propertyNo)
  focusedPropertyNo.value = selectedPropertyNos.value.length === 1 ? selectedPropertyNos.value[0]! : null
}
function selectAllVisible(event: Event): void {
  if (modalOpen.value || confirmAction.value) return
  const target = event.target
  if (target instanceof HTMLInputElement) {
    selectedPropertyNos.value = target.checked ? visibleRows.value.map((row) => row.propertyNo) : []
    focusedPropertyNo.value = selectedPropertyNos.value.length === 1 ? selectedPropertyNos.value[0]! : null
  }
}
function openForm(mode: 'add' | 'edit' | 'copy', row?: PropertyRow): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || confirmAction.value) return
  if (mode !== 'add' && !row) return
  if (mode !== 'add' && (!focusedRow.value || focusedRow.value.propertyNo !== row?.propertyNo)) return
  if (mode === 'edit' && row?.issueState !== 0) { notice.value = '只有 Unfrozen 元件屬性可以修改。'; return }
  formMode.value = mode
  editingPropertyNo.value = mode === 'edit' ? row?.propertyNo ?? null : null
  sourceNo.value = mode !== 'add' ? row?.propertyNo ?? null : null
  sourceSnapshot.value = mode !== 'add' && row ? JSON.stringify(row) : ''
  formError.value = ''
  formSaved.value = false
  Object.assign(form, emptyForm())
  if (row) Object.assign(form, {
    propertyNo: mode === 'copy' ? '' : row.propertyNo,
    propertyName: row.propertyName,
    dataType: row.dataType,
    transferType: row.transferType,
    updateType: row.updateType,
    tableType: row.tableType,
    tableName: row.tableName,
    fieldName: row.fieldName,
    description: row.description,
  })
  modalOpen.value = true
}
function validateForm(): string {
  const propertyNo = form.propertyNo.trim()
  if (!propertyNo) return 'PropertyNo 必填。'
  if (!form.propertyName.trim()) return 'PropertyName 必填。'
  if (rows.value.some((row) => row.propertyNo.toUpperCase() === propertyNo.toUpperCase() && row.propertyNo !== editingPropertyNo.value)) return 'PropertyNo 已存在（忽略大小寫）。'
  if (![0, 1, 2, 3, 4].includes(form.dataType)) return 'DataType 必須介於 0–4。'
  if (![0, 1, 2].includes(form.transferType)) return 'TransferType 必須介於 0–2。'
  if (![0, 1].includes(form.updateType)) return 'UpdateType 必須為 0 或 1。'
  if (![0, 1].includes(form.tableType)) return 'TableType 必須為 0 或 1。'
  if (form.tableType === 1 && !form.tableName.trim()) return 'Other Table 必須輸入 TableName。'
  if (form.tableType === 1 && !form.fieldName.trim()) return 'Other Table 必須輸入 FieldName。'
  if (form.updateType === 1 && form.dataType !== 0) return 'Accumulate 只接受 Numeric DataType。'
  return ''
}
function saveForm(keepOpen: boolean): void {
  if (!usesDevelopmentPreview.value || !modalOpen.value || confirmAction.value) return
  if (formMode.value !== 'add') {
    const source = focusedRow.value
    if (!source || source.propertyNo !== sourceNo.value || JSON.stringify(source) !== sourceSnapshot.value) {
      modalOpen.value = false; notice.value = '來源屬性或選取已變更，請重新選取。'; return
    }
  }
  if (formMode.value === 'edit' && form.propertyNo.trim() !== editingPropertyNo.value) { formError.value = '修改時不可變更 PropertyNo。'; return }
  formError.value = validateForm()
  if (formError.value) return
  const now = `${fixtureDay} 09:00:00`
  const propertyNo = form.propertyNo.trim()
  if (formMode.value === 'edit' && editingPropertyNo.value) {
    const row = rows.value.find((item) => item.propertyNo === editingPropertyNo.value)
    if (!row || row.issueState !== 0) { formError.value = '資料狀態已變更，請重新載入後再編輯。'; return }
    Object.assign(row, { ...form, propertyNo: editingPropertyNo.value, tableName: form.tableType === 0 ? '' : form.tableName.trim(), fieldName: form.tableType === 0 ? '' : form.fieldName.trim(), reviser: currentUser.value, reviseDate: now, dataStamp: row.dataStamp + 1 })
    sourceSnapshot.value = JSON.stringify(row)
    audit.value.unshift(`${row.propertyNo} 模擬 Edit；DataStamp → ${row.dataStamp}。`)
  } else {
    const row: PropertyRow = { ...form, propertyNo, propertyName: form.propertyName.trim(), tableName: form.tableType === 0 ? '' : form.tableName.trim(), fieldName: form.tableType === 0 ? '' : form.fieldName.trim(), issueState: 0, creator: currentUser.value, createDate: now, reviser: currentUser.value, reviseDate: now, dataStamp: 0, hasApprovalDetail: false }
    rows.value.unshift(row)
    audit.value.unshift(`${propertyNo} 模擬 ${formMode.value === 'copy' ? 'Copy' : 'Add'}；新資料 IssueState=Unfrozen。`)
    stateFilter.value = 0
    if (!visibleRows.value.some((item) => item.propertyNo === propertyNo)) {
      selectedPropertyNos.value = []; focusedPropertyNo.value = null; modalOpen.value = false
      notice.value = '已保存合成資料；新屬性不符合目前篩選。'; return
    }
    selectedPropertyNos.value = [propertyNo]
    focusedPropertyNo.value = propertyNo
  }
  notice.value = `${propertyNo} 已在瀏覽器記憶體中${formMode.value === 'edit' ? '更新' : '新增'}。`
  formSaved.value = true
  if (keepOpen) {
    if (formMode.value !== 'edit') { Object.assign(form, emptyForm()); formMode.value = 'add'; sourceNo.value = null; sourceSnapshot.value = '' }
  } else modalOpen.value = false
}
function requestConfirmation(action: 'delete' | 'approve'): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || confirmAction.value || !selectedRows.value.length) return
  confirmTargets.value = cloneRows(selectedRows.value); confirmAction.value = action
}
function runConfirmation(): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || !confirmAction.value) return
  const action = confirmAction.value; const targets = confirmTargets.value
  const same = targets.length === selectedRows.value.length && targets.every((snapshot, index) => JSON.stringify(snapshot) === JSON.stringify(selectedRows.value[index]))
  confirmAction.value = null; confirmTargets.value = []
  if (!same) { notice.value = '選取或屬性資料已變更，請重新確認。'; return }
  if (action === 'delete') deleteSelected(targets); else approveSelected(targets)
}
function deleteSelected(targets: PropertyRow[]): void {
  let changed = false
  let stopped = false
  for (const snapshot of targets) {
    const row = rows.value.find((item) => item.propertyNo === snapshot.propertyNo)
    if (!row) { notice.value = `${snapshot.propertyNo} 已不存在；逐筆處理已停止。`; stopped = true; break }
    if (row.issueState === 0 || row.issueState === -1) {
      rows.value = rows.value.filter((item) => item.propertyNo !== row.propertyNo)
      audit.value.unshift(`${row.propertyNo} 模擬實體刪除。`)
      changed = true
    } else if (row.issueState === 2) {
      row.issueState = -1
      row.dataStamp += 1
      row.reviser = currentUser.value
      row.reviseDate = `${fixtureDay} 09:05:00`
      audit.value.unshift(`${row.propertyNo} 模擬退役為 Unused；DataStamp → ${row.dataStamp}。`)
      changed = true
    } else {
      notice.value = `${row.propertyNo} 為 Pending，來源流程不允許刪除；逐筆處理已停止。`
      stopped = true
      break
    }
  }
  selectedPropertyNos.value = []
  focusedPropertyNo.value = null
  if (changed && !stopped) notice.value = `完成 ${targets.length} 筆合成刪除操作。`
}
function approveSelected(targets: PropertyRow[]): void {
  let changed = false
  let stopped = false
  for (const snapshot of targets) {
    const row = rows.value.find((item) => item.propertyNo === snapshot.propertyNo)
    if (!row) { notice.value = `${snapshot.propertyNo} 已不存在；逐筆處理已停止。`; stopped = true; break }
    if (row.issueState !== 0) {
      notice.value = `${row.propertyNo} 不是 Unfrozen；來源流程逐筆停止。`
      stopped = true
      break
    }
    if (row.hasApprovalDetail) {
      row.issueState = 1
      row.dataStamp += 1
      row.reviser = currentUser.value
      row.reviseDate = `${fixtureDay} 09:10:00`
      audit.value.unshift(`${row.propertyNo} 有合成 Issue Job/Detail；模擬建立流程並改為 Pending。`)
    } else {
      row.issueState = 2
      row.dataStamp += 1
      row.reviser = currentUser.value
      row.reviseDate = `${fixtureDay} 09:10:00`
      audit.value.unshift(`${row.propertyNo} 無合成 Issue Job/Detail；模擬直接啟用。`)
    }
    changed = true
  }
  selectedPropertyNos.value = []
  focusedPropertyNo.value = null
  if (changed && !stopped) notice.value = '簽核結果已在合成 DEV 資料中更新。'
}
</script>

<template>
  <div class="component-property-page">
    <div v-if="!usesDevelopmentPreview" class="preview-off">此模組只提供 DEV 假資料預覽。</div>
    <template v-else>
      <div :inert="modalOpen || confirmAction !== null">
      <header class="page-head">
        <div><div class="eyebrow">SYS · SS306 · COMPONENT PROPERTY BASIS</div><h1>元件屬性設定</h1><p>維護元件屬性定義，模擬 System Table 與外部欄位的轉換設定。</p></div>
        <div class="head-actions"><span class="dev-badge">DEV 假資料</span><button class="btn ghost" @click="emit('close')">返回</button></div>
      </header>
      <div class="notice"><span class="notice-dot"></span>{{ notice }}</div>
      <section class="state-strip" aria-label="IssueState 篩選">
        <button v-for="state in stateOptions" :key="state.value" class="state-chip" :class="{ active: stateFilter === state.value }" @click="stateFilter = state.value; selectedPropertyNos = []; focusedPropertyNo = null">
          <span>{{ state.label }}</span><b>{{ stateCounts[state.value] }}</b>
        </button>
      </section>
      <section class="toolbar">
        <label class="search-box"><span>⌕</span><input v-model="searchPropertyNo" placeholder="搜尋 PropertyNo" @input="selectedPropertyNos = []; focusedPropertyNo = null" /></label>
        <div class="toolbar-actions">
          <button class="btn primary" @click="openForm('add')">＋ 新增</button>
          <button class="btn" :disabled="!focusedRow || focusedRow.issueState !== 0" @click="openForm('edit', focusedRow)">編輯</button>
          <button class="btn" :disabled="!focusedRow" @click="openForm('copy', focusedRow)">複製</button>
          <button class="btn" :disabled="!selectedRows.length" @click="requestConfirmation('delete')">刪除<span v-if="selectedRows.length" class="action-count">{{ selectedRows.length }}</span></button>
          <button class="btn approve" :disabled="!selectedRows.length" @click="requestConfirmation('approve')">核准<span v-if="selectedRows.length" class="action-count">{{ selectedRows.length }}</span></button>
        </div>
      </section>
      <div class="table-wrap">
        <table>
          <thead><tr><th class="check-col"><input type="checkbox" :checked="visibleRows.length > 0 && visibleRows.every((row) => selectedPropertyNos.includes(row.propertyNo))" aria-label="全選可見項目" @change="selectAllVisible" /></th><th>Property No</th><th>Property Name</th><th>Data Type</th><th>Transfer</th><th>Update</th><th>Table Type</th><th>Table / Field</th><th>Description</th><th>Creator / Create Date</th><th>Reviser / Revise Date</th></tr></thead>
          <tbody>
            <tr v-for="row in visibleRows" :key="row.propertyNo" :class="{ focused: focusedPropertyNo === row.propertyNo }" @click="selectRow(row)">
              <td class="check-col" @click.stop><input type="checkbox" :checked="selectedPropertyNos.includes(row.propertyNo)" :aria-label="`選取 ${row.propertyNo}`" @change="toggleSelection(row.propertyNo, $event)" /></td>
              <td class="mono strong">{{ row.propertyNo }}</td><td>{{ row.propertyName }}</td><td><span class="code-tag">{{ row.dataType }} · {{ optionLabel(dataTypeOptions, row.dataType) }}</span></td><td>{{ row.transferType }} · {{ optionLabel(transferTypeOptions, row.transferType) }}</td><td>{{ row.updateType }} · {{ optionLabel(updateTypeOptions, row.updateType) }}</td><td>{{ row.tableType }} · {{ row.tableType === 0 ? 'System Table' : 'Other Table' }}</td><td class="mono small">{{ row.tableName || '—' }}<span v-if="row.fieldName"> / {{ row.fieldName }}</span><small v-if="row.tableType === 1">欄位依 MESTEST DDL snapshot</small></td><td class="description">{{ row.description || '—' }}</td><td>{{ row.creator }}<small>{{ row.createDate }}</small></td><td>{{ row.reviser }}<small>{{ row.reviseDate }}</small></td>
            </tr>
            <tr v-if="!visibleRows.length"><td colspan="11" class="empty">此狀態沒有符合 PropertyNo 的資料。</td></tr>
          </tbody>
        </table>
      </div>
      <footer class="table-foot"><span>顯示 {{ visibleRows.length }} 筆合成資料</span><span>選取 {{ selectedPropertyNos.length }} 筆</span><span>IssueState / DataStamp 僅供 DEV 模擬</span></footer>
      <section class="lower-grid">
        <article class="info-card"><div class="card-title"><div><span class="eyebrow">RUNTIME BEHAVIOR</span><h2>元件屬性值寫入路徑</h2></div><span class="mini-icon">↳</span></div><div class="behavior-row"><span class="step-no">01</span><p><b>呼叫端提供值</b><br />Runtime 以 LotNo、ComponentNo 及屬性值集合呼叫 `clsLot.UpdComponentProperty`。</p></div><div class="behavior-row"><span class="step-no">02</span><p><b>System Table</b><br />依 TransferType 轉換 PropertyValue，按 LotNo + ComponentNo + PropertyNo 寫入 `tblWIPComponentProperty`；UpdateType 可覆寫或累加。</p></div><div class="behavior-row"><span class="step-no">03</span><p><b>Other Table</b><br />來源 runtime 只實作 `tblWIPComponentState` 分支，按 LotNo + ComponentNo 更新指定 FieldName；沒有對應列時不會建立元件狀態列。</p></div><div class="inline-caution">Web 正式版須以伺服器端 allowlist 驗證表名和欄名，並在參數化交易中檢查更新列數；不可執行前端傳入的任意 SQL identifier。</div></article>
        <article class="info-card audit-card"><div class="card-title"><div><span class="eyebrow">DEV ACTIVITY</span><h2>本頁操作記錄</h2></div><span class="mini-icon">◷</span></div><div v-for="(item, index) in audit.slice(0, 6)" :key="`${item}-${index}`" class="audit-row"><span class="audit-dot"></span><span>{{ item }}</span></div></article>
      </section>
      </div>
      <div v-if="modalOpen" class="modal-backdrop" @click.self="modalOpen = false">
        <section class="form-modal" role="dialog" aria-modal="true" aria-labelledby="property-form-title">
          <header class="modal-head"><div><span class="eyebrow">{{ formMode === 'edit' ? 'EDIT PROPERTY' : formMode === 'copy' ? 'COPY PROPERTY' : 'NEW PROPERTY' }}</span><h2 id="property-form-title">{{ formMode === 'edit' ? '編輯元件屬性' : formMode === 'copy' ? '複製元件屬性' : '新增元件屬性' }}</h2></div><button class="close-btn" aria-label="關閉" @click="modalOpen = false">×</button></header>
          <div class="form-body">
            <div v-if="formSaved" class="saved-note">上一筆已保存到 DEV 記憶體；Apply 可繼續新增。</div>
            <div class="form-grid">
              <label>PropertyNo <i>*</i><input v-model="form.propertyNo" :readonly="formMode === 'edit'" placeholder="例如 DEV_COMPONENT_TAG" /></label>
              <label>PropertyName <i>*</i><input v-model="form.propertyName" placeholder="元件屬性名稱" /></label>
              <label>DataType <i>*</i><select v-model.number="form.dataType"><option v-for="option in dataTypeOptions" :key="option.value" :value="option.value">{{ option.value }} · {{ option.label }}</option></select></label>
              <label>TransferType <i>*</i><select v-model.number="form.transferType"><option v-for="option in transferTypeOptions" :key="option.value" :value="option.value">{{ option.value }} · {{ option.label }}</option></select></label>
              <label>UpdateType <i>*</i><select v-model.number="form.updateType"><option v-for="option in updateTypeOptions" :key="option.value" :value="option.value">{{ option.value }} · {{ option.label }}</option></select></label>
            </div>
            <fieldset><legend>寫入目的</legend><div class="radio-line"><label><input v-model.number="form.tableType" type="radio" :value="0" /> System Table <small>TableName / FieldName 會送空值</small></label><label><input v-model.number="form.tableType" type="radio" :value="1" /> Other Table <small>需指定表名與欄名</small></label></div></fieldset>
            <div v-if="form.tableType === 1" class="form-grid table-target"><label>TableName <i>*</i><select v-model="form.tableName"><option value="">選擇表名</option><option v-for="tableName in componentTableOptions" :key="tableName" :value="tableName">{{ tableName }}</option></select><small>來源 Form 僅列此一張 Other Table。</small></label><label>FieldName <i>*</i><select v-model="form.fieldName"><option value="">選擇欄位</option><option v-for="fieldName in componentStateFieldOptions" :key="fieldName" :value="fieldName">{{ fieldName }}</option></select><small>欄位清單沿用 repo 內 MESTEST ComponentState DDL。</small></label></div>
            <label class="description-field">Description<textarea v-model="form.description" rows="3" placeholder="描述此元件屬性的用途" /></label>
            <p v-if="formError" class="form-error">{{ formError }}</p>
            <p class="source-note">選項來自 Service 的代碼驗證與 Form 註解；TBLSYSVALUELIST 的正式顯示文字未在 repo。</p>
          </div>
          <footer class="modal-actions"><button class="btn ghost" @click="modalOpen = false">取消</button><button class="btn" @click="saveForm(true)">Apply</button><button class="btn primary" @click="saveForm(false)">Confirm</button></footer>
        </section>
      </div>
      <div v-if="confirmAction" class="modal-backdrop">
        <section class="form-modal" role="dialog" aria-modal="true" :aria-label="confirmAction === 'delete' ? '確認刪除或退役' : '確認核准'">
          <header class="modal-head"><h2>{{ confirmAction === 'delete' ? '確認刪除／退役' : '確認核准' }}</h2></header>
          <div class="form-body"><p>依下列選取順序逐筆處理，遇錯即停止：</p><ol><li v-for="target in confirmTargets" :key="target.propertyNo">{{ target.propertyNo }} · {{ target.propertyName }} · {{ stateLabel(target.issueState) }}</li></ol></div>
          <footer class="modal-actions"><button class="btn ghost" @click="confirmAction = null; confirmTargets = []">取消</button><button class="btn primary" @click="runConfirmation">確認</button></footer>
        </section>
      </div>
    </template>
  </div>
</template>

<style scoped>
.component-property-page{--ink:#172b46;--muted:#72839a;--line:#e3eaf2;--blue:#2a6fca;--pale:#f4f8fc;color:var(--ink);height:100%;min-height:0;overflow:auto;background:#f8fafd;padding:24px 28px 30px;font-family:Inter,"Segoe UI",sans-serif}.preview-off{margin:28px auto;max-width:520px;padding:24px;border:1px solid var(--line);border-radius:12px;background:#fff;text-align:center;color:var(--muted)}.page-head{display:flex;align-items:flex-start;justify-content:space-between;gap:20px;margin:0 auto 18px;max-width:1600px}.eyebrow{font-size:10px;letter-spacing:.13em;font-weight:800;color:#7390b2}.page-head h1{font-size:26px;line-height:1.2;margin:5px 0 6px;letter-spacing:-.03em}.page-head p{margin:0;color:var(--muted);font-size:13px}.head-actions,.toolbar-actions{display:flex;align-items:center;gap:8px}.dev-badge{font-size:11px;padding:7px 10px;background:#eaf5ff;color:#1e68bd;border:1px solid #cee4fa;border-radius:20px;font-weight:700}.btn{border:1px solid #d7e0eb;border-radius:7px;background:#fff;color:#334963;font-size:12px;font-weight:650;padding:8px 12px;cursor:pointer;white-space:nowrap}.btn:hover:not(:disabled){border-color:#85aad4;background:#f7fbff}.btn:disabled{opacity:.45;cursor:not-allowed}.btn.primary{color:white;background:#2874c8;border-color:#2874c8}.btn.approve{color:#237b62;border-color:#c8e6dc;background:#f4fbf8}.btn.ghost{background:transparent}.action-count{margin-left:6px;border-radius:9px;background:#edf2f8;padding:1px 6px;font-size:10px}.notice{max-width:1600px;margin:0 auto 14px;padding:10px 13px;border:1px solid #dae7f4;background:#f1f7fd;border-radius:8px;font-size:12px;color:#496884}.notice-dot{display:inline-block;width:7px;height:7px;border-radius:50%;margin-right:8px;background:#5c9bde}.state-strip{max-width:1600px;margin:0 auto 12px;display:flex;gap:8px}.state-chip{display:flex;align-items:center;gap:10px;border:1px solid var(--line);border-radius:8px;background:#fff;padding:8px 12px;color:#64758b;font-size:12px;cursor:pointer}.state-chip b{font-size:11px;color:#8092a7;background:#f1f4f8;border-radius:12px;padding:2px 7px}.state-chip.active{color:#1f65b0;border-color:#a8c9ed;background:#f3f8fe}.state-chip.active b{color:#1d66b5;background:#deedfc}.toolbar{max-width:1600px;margin:0 auto 12px;display:flex;align-items:center;justify-content:space-between;gap:14px}.search-box{display:flex;align-items:center;gap:9px;height:34px;width:270px;padding:0 10px;border:1px solid #dce5ee;border-radius:7px;background:#fff;color:#8294a9}.search-box span{font-size:21px;line-height:1}.search-box input{width:100%;border:0;outline:0;color:var(--ink);font-size:12px}.toolbar-actions{flex-wrap:wrap}.table-wrap{max-width:1600px;margin:0 auto;overflow:auto;border:1px solid var(--line);border-radius:10px;background:white;box-shadow:0 3px 14px #1c41630a}table{border-collapse:collapse;width:100%;min-width:1320px;font-size:11px}th{padding:11px 9px;border-bottom:1px solid var(--line);background:#f6f9fc;color:#708198;text-align:left;font-size:10px;font-weight:750;white-space:nowrap}td{padding:10px 9px;border-bottom:1px solid #edf1f5;vertical-align:top;color:#344a63}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.focused{background:#f0f7ff}.check-col{width:34px;text-align:center}.mono{font-family:ui-monospace,Consolas,monospace}.strong{font-weight:750;color:#205d9f}.small{font-size:10px}.small small,td small{display:block;margin-top:4px;color:#8998aa;font-size:10px;white-space:nowrap}.code-tag{color:#325e8d;background:#edf5fc;border-radius:4px;padding:3px 5px;white-space:nowrap}.description{max-width:190px;color:#75869a;line-height:1.45}.empty{text-align:center;padding:36px;color:#8a99aa}.table-foot{max-width:1600px;margin:8px auto 18px;display:flex;gap:20px;color:#8a99aa;font-size:10px}.lower-grid{max-width:1600px;margin:auto;display:grid;grid-template-columns:1.05fr .95fr;gap:14px}.info-card{padding:17px 19px;border:1px solid var(--line);border-radius:10px;background:white}.card-title{display:flex;justify-content:space-between;align-items:center;margin-bottom:13px}.card-title h2{font-size:15px;margin:4px 0 0}.mini-icon{display:grid;place-items:center;width:30px;height:30px;border-radius:8px;color:#5588bd;background:#eef5fc}.behavior-row{display:flex;gap:12px;align-items:flex-start;margin:10px 0}.step-no{display:grid;place-items:center;width:24px;height:24px;flex:none;border-radius:50%;background:#edf5fc;color:#3473b4;font-size:10px;font-weight:800}.behavior-row p{margin:1px 0 0;color:#74869b;font-size:11px;line-height:1.55}.behavior-row b{color:#354d68}.inline-caution{margin-top:12px;padding:9px 10px;border-left:3px solid #e7b65c;background:#fffaf0;color:#8a7243;font-size:10px;line-height:1.5}.audit-row{display:flex;align-items:flex-start;gap:9px;padding:8px 0;border-bottom:1px solid #f0f3f6;color:#72839a;font-size:10px;line-height:1.45}.audit-row:last-child{border-bottom:0}.audit-dot{width:6px;height:6px;flex:none;margin-top:4px;border-radius:50%;background:#72a5d9}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:#10253c73}.form-modal{width:min(760px,96vw);max-height:92vh;display:flex;flex-direction:column;overflow:hidden;border-radius:12px;background:#fff;box-shadow:0 20px 70px #081a2e45}.modal-head{display:flex;justify-content:space-between;align-items:center;padding:20px 24px 15px;border-bottom:1px solid var(--line)}.modal-head h2{font-size:19px;margin:4px 0 0}.close-btn{width:30px;height:30px;border:0;border-radius:7px;background:#f1f4f7;color:#68798e;font-size:22px;cursor:pointer}.form-body{padding:18px 24px;overflow:auto}.form-grid{display:grid;grid-template-columns:1fr 1fr;gap:14px 16px}.form-body label{display:flex;flex-direction:column;gap:6px;color:#50657d;font-size:11px;font-weight:700}.form-body label i{display:inline;color:#cf5a50;font-style:normal}.form-body input:not([type=radio]),.form-body select,.form-body textarea{box-sizing:border-box;width:100%;min-height:36px;border:1px solid #dce5ee;border-radius:6px;padding:8px 9px;background:#fff;color:#263e59;font:12px Inter,"Segoe UI",sans-serif;outline:none}.form-body input:focus,.form-body select:focus,.form-body textarea:focus{border-color:#7eafe1;box-shadow:0 0 0 2px #dcecff}.form-body input[readonly]{background:#f3f6f9;color:#8291a2}.form-body fieldset{margin:18px 0 14px;border:1px solid var(--line);border-radius:8px;padding:12px}.form-body legend{padding:0 6px;color:#667a90;font-size:11px;font-weight:750}.radio-line{display:flex;gap:22px;flex-wrap:wrap}.form-body .radio-line label{display:flex;flex-direction:row;align-items:center;gap:7px}.radio-line small{font-weight:400;color:#8998a9}.table-target{margin-bottom:14px}.table-target small{color:#8a9aac;font-size:10px;font-weight:400;line-height:1.4}.description-field{margin-top:13px}.form-body textarea{resize:vertical}.source-note{margin:12px 0 0;color:#8b9aaa;font-size:10px;line-height:1.5}.form-error{margin:12px 0 0;padding:9px 11px;border-radius:6px;background:#fff1ef;color:#b44940;font-size:11px}.saved-note{margin:0 0 14px;padding:9px 11px;border-radius:6px;background:#eef9f4;color:#357a5a;font-size:11px}.modal-actions{display:flex;justify-content:flex-end;gap:8px;padding:13px 24px;border-top:1px solid var(--line);background:#fbfcfd}@media(max-width:900px){.component-property-page{padding:18px 14px}.page-head{flex-direction:column}.toolbar{align-items:flex-start;flex-direction:column}.toolbar-actions{width:100%}.lower-grid{grid-template-columns:1fr}.table-foot{flex-wrap:wrap}.search-box{width:min(270px,100%)}.form-modal{max-height:96vh}.form-grid{grid-template-columns:1fr}}
</style>
