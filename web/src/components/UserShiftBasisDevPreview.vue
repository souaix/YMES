<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type ShiftRow = {
  departmentNo: string; shiftNo: string; shiftName: string; fromTime: string; toTime: string; description: string
  creator: string; createDate: string; issueState: IssueState; erpNo: string; dataStamp: number; reviser: string; reviseDate: string
}
type ExceptionRow = { id: number; exceptionItemNo: string; excepReason: string; excepTime: string }
type EditMode = 'add' | 'edit' | 'copy'

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUser = computed(() => props.currentUserNo?.trim() || 'DEMO')
const departments = [
  { departmentNo: 'ASSY', departmentName: '組裝部' },
  { departmentNo: 'ETCH', departmentName: '蝕刻部' },
  { departmentNo: 'QA', departmentName: '品質保證部' },
]
const exceptionBasis = [
  { exceptionItemNo: 'EX01', excepReason: '教育訓練' },
  { exceptionItemNo: 'EX02', excepReason: '設備保養' },
  { exceptionItemNo: 'EX03', excepReason: '月底盤點' },
  { exceptionItemNo: 'EX04', excepReason: '停班調整' },
]
const rows = ref<ShiftRow[]>([
  { departmentNo: 'ASSY', shiftNo: 'DAY', shiftName: '日班', fromTime: '08:30:00', toTime: '17:30:00', description: '一般日班', creator: 'U01001', createDate: '2026/11/18 09:20:00', issueState: 2, erpNo: 'ERP-DAY', dataStamp: 4, reviser: 'U01002', reviseDate: '2026/11/25 16:45:00' },
  { departmentNo: 'ASSY', shiftNo: 'NIGHT', shiftName: '夜班', fromTime: '20:00:00', toTime: '08:00:00', description: '跨日夜班（僅為示意）', creator: 'U01002', createDate: '2026/11/19 11:10:00', issueState: 0, erpNo: '', dataStamp: 1, reviser: '', reviseDate: '' },
  { departmentNo: 'ETCH', shiftNo: 'DAY', shiftName: '蝕刻日班', fromTime: '07:30:00', toTime: '16:30:00', description: '製程日班', creator: 'U01003', createDate: '2026/11/17 08:30:00', issueState: 1, erpNo: '', dataStamp: 2, reviser: 'U01004', reviseDate: '2026/11/27 13:12:00' },
  { departmentNo: 'QA', shiftNo: 'DAY', shiftName: '品保日班', fromTime: '08:00:00', toTime: '17:00:00', description: '品保排班', creator: 'U01004', createDate: '2026/10/03 14:00:00', issueState: -1, erpNo: '', dataStamp: 5, reviser: 'U01004', reviseDate: '2026/11/21 17:30:00' },
])
const seedRows = rows.value.map((row) => ({ ...row }))
const stateTabs: { value: IssueState; label: string }[] = [
  { value: 0, label: '未凍結' }, { value: 1, label: '簽核中' }, { value: 2, label: '啟用' }, { value: -1, label: '停用' },
]
const selectedState = ref<IssueState>(0)
const searchDepartment = ref('')
const searchShift = ref('')
const selectedKeys = ref<string[]>([])
const shiftKey = (row: Pick<ShiftRow, 'departmentNo' | 'shiftNo'>) => `${row.departmentNo}::${row.shiftNo}`
const visibleRows = computed(() => rows.value
  .filter(row => row.issueState === selectedState.value)
  .filter(row => !searchDepartment.value.trim() || row.departmentNo.toLowerCase().includes(searchDepartment.value.trim().toLowerCase()))
  .filter(row => !searchShift.value.trim() || row.shiftNo.toLowerCase().includes(searchShift.value.trim().toLowerCase()))
  .sort((a, b) => a.departmentNo.localeCompare(b.departmentNo) || a.shiftNo.localeCompare(b.shiftNo)))
const selectedRows = computed(() => selectedKeys.value.map(key => rows.value.find(row => shiftKey(row) === key)).filter((row): row is ShiftRow => Boolean(row)))
const selectedSingle = computed(() => selectedRows.value.length === 1 ? selectedRows.value[0] : undefined)
const allVisibleSelected = computed(() => visibleRows.value.length > 0 && visibleRows.value.every(row => selectedKeys.value.includes(shiftKey(row))))
const stateCounts = computed(() => Object.fromEntries(stateTabs.map(tab => [tab.value, rows.value.filter(row => row.issueState === tab.value).length])) as Record<IssueState, number>)

const formOpen = ref(false)
const editMode = ref<EditMode>('add')
const formTitle = computed(() => ({ add: '新增班別', edit: '編輯班別', copy: '複製班別' })[editMode.value])
const form = reactive({ departmentNo: '', shiftNo: '', shiftName: '', fromTime: '08:30:00', toTime: '17:30:00', description: '' })
const formError = ref('')
const approvalOpen = ref(false)
const approvalRows = ref<ShiftRow[]>([])
const deleteOpen = ref(false)
const workTimeOpen = ref(false)
const exceptionOpen = ref(false)
const exceptionShift = ref<ShiftRow>()
const exceptionRows = ref<ExceptionRow[]>([])
const exceptionSelectedIds = ref<number[]>([])
const nextExceptionId = ref(3)
const exceptionsByShift = reactive<Record<string, ExceptionRow[]>>({
  'ASSY::DAY': [{ id: 1, exceptionItemNo: 'EX01', excepReason: '教育訓練', excepTime: '1.5' }],
  'ETCH::DAY': [{ id: 2, exceptionItemNo: 'EX02', excepReason: '設備保養', excepTime: '2' }],
})
const message = ref('此頁使用本機合成資料；主檔與班別異常時間只在目前頁面記憶體內模擬。')
const messageTone = ref<'info' | 'success' | 'error'>('info')

function setMessage(text: string, tone: 'info' | 'success' | 'error' = 'info') { message.value = text; messageTone.value = tone }
function setState(value: IssueState) { selectedState.value = value; selectedKeys.value = [] }
function toggleOne(row: ShiftRow) {
  const key = shiftKey(row)
  selectedKeys.value = selectedKeys.value.includes(key) ? selectedKeys.value.filter(item => item !== key) : [...selectedKeys.value, key]
}
function toggleAll() {
  const keys = visibleRows.value.map(shiftKey)
  selectedKeys.value = allVisibleSelected.value ? selectedKeys.value.filter(key => !keys.includes(key)) : [...new Set([...selectedKeys.value, ...keys])]
}
function resetForm() { Object.assign(form, { departmentNo: '', shiftNo: '', shiftName: '', fromTime: '08:30:00', toTime: '17:30:00', description: '' }); formError.value = '' }
function openAdd() { resetForm(); editMode.value = 'add'; formOpen.value = true }
function openEdit() {
  const row = selectedSingle.value
  if (!row || row.issueState !== 0) return
  resetForm(); Object.assign(form, { departmentNo: row.departmentNo, shiftNo: row.shiftNo, shiftName: row.shiftName, fromTime: row.fromTime.slice(0, 8), toTime: row.toTime.slice(0, 8), description: row.description })
  editMode.value = 'edit'; formOpen.value = true
}
function openCopy() {
  const row = selectedSingle.value
  if (!row) return
  resetForm(); Object.assign(form, { departmentNo: row.departmentNo, shiftNo: row.shiftNo, shiftName: row.shiftName, fromTime: row.fromTime.slice(0, 8), toTime: row.toTime.slice(0, 8), description: row.description })
  editMode.value = 'copy'; formOpen.value = true
}
function validateForm() {
  form.departmentNo = form.departmentNo.trim()
  form.shiftNo = form.shiftNo.trim().toUpperCase()
  form.shiftName = form.shiftName.trim()
  if (!form.departmentNo || !form.shiftNo || !form.shiftName) return '部門代號、班別代號與班別名稱為必填。'
  if (form.departmentNo.length > 20 || form.shiftNo.length > 20 || form.shiftName.length > 50) return '欄位長度超出畫面限制。'
  const editedKey = editMode.value === 'edit' ? shiftKey({ departmentNo: selectedSingle.value?.departmentNo || '', shiftNo: selectedSingle.value?.shiftNo || '' }) : ''
  if (rows.value.some(row => shiftKey(row) === `${form.departmentNo}::${form.shiftNo}` && shiftKey(row) !== editedKey)) return '同一部門下已有此班別代號。'
  return ''
}
function saveForm(confirm: boolean) {
  const error = validateForm()
  if (error) { formError.value = error; return }
  const mode = editMode.value
  const when = new Date().toLocaleString('sv-SE').replace('T', ' ')
  const stamp = when.slice(0, 16) + ':00'
  const existing = mode === 'edit' ? rows.value.find(row => shiftKey(row) === shiftKey(selectedSingle.value || { departmentNo: '', shiftNo: '' })) : undefined
  const fromTime = form.fromTime.length === 5 ? `${form.fromTime}:00` : form.fromTime
  const toTime = form.toTime.length === 5 ? `${form.toTime}:00` : form.toTime
  if (existing) {
    existing.shiftName = form.shiftName; existing.fromTime = fromTime; existing.toTime = toTime; existing.description = form.description
    existing.reviser = currentUser.value; existing.reviseDate = stamp; existing.dataStamp += 1
    setMessage(`已在 DEV 記憶體更新 ${existing.departmentNo}/${existing.shiftNo}。`, 'success')
  } else {
    const created: ShiftRow = { departmentNo: form.departmentNo, shiftNo: form.shiftNo, shiftName: form.shiftName, fromTime, toTime, description: form.description, creator: currentUser.value, createDate: stamp, issueState: 0, erpNo: '', dataStamp: 0, reviser: '', reviseDate: '' }
    rows.value.push(created); setState(0); selectedKeys.value = [shiftKey(created)]
    setMessage(mode === 'copy' ? `已複製為新的合成班別 ${created.departmentNo}/${created.shiftNo}。` : `已新增合成班別 ${created.departmentNo}/${created.shiftNo}。`, 'success')
  }
  formError.value = ''
  if (confirm) formOpen.value = false
}
function requestDelete() { if (selectedRows.value.length) deleteOpen.value = true }
function deleteSelected() {
  let removed = 0; let deactivated = 0; const blocked: string[] = []
  for (const row of [...selectedRows.value]) {
    if (row.issueState === 1) { blocked.push(`${row.departmentNo}/${row.shiftNo} 簽核中不可刪除`); continue }
    if (row.issueState === 2) { row.issueState = -1; row.reviser = currentUser.value; row.reviseDate = new Date().toLocaleString('sv-SE').replace('T', ' '); row.dataStamp += 1; deactivated += 1 }
    else { rows.value = rows.value.filter(item => shiftKey(item) !== shiftKey(row)); removed += 1 }
  }
  deleteOpen.value = false; selectedKeys.value = []
  setMessage([`${removed} 筆合成班別已刪除`, `${deactivated} 筆啟用班別已停用`, ...blocked].filter(Boolean).join('；') || '沒有資料異動。', blocked.length ? 'error' : 'success')
}
function openApproval() {
  const pending = selectedRows.value
  if (!pending.length || pending.some(row => row.issueState !== 0)) return
  approvalRows.value = pending; approvalOpen.value = true
}
function submitApproval(route: 'direct' | 'workflow') {
  if (!approvalRows.value.length) return
  const when = new Date().toLocaleString('sv-SE').replace('T', ' ')
  for (const row of approvalRows.value) { row.issueState = route === 'direct' ? 2 : 1; row.reviser = currentUser.value; row.reviseDate = when; row.dataStamp += 1 }
  const names = approvalRows.value.map(row => `${row.departmentNo}/${row.shiftNo}`).join('、')
  approvalRows.value = []; approvalOpen.value = false; selectedKeys.value = []
  setMessage(route === 'direct' ? `${names} 已模擬直接核准。` : `${names} 已模擬送簽；後續由外部 Issue Management 完成。`, 'success')
}
function openWorkTime() { if (selectedSingle.value?.issueState === 2) workTimeOpen.value = true }
function openExceptions() {
  if (!selectedSingle.value) return
  exceptionShift.value = selectedSingle.value
  exceptionRows.value = (exceptionsByShift[shiftKey(selectedSingle.value)] || []).map(item => ({ ...item }))
  exceptionSelectedIds.value = []; exceptionOpen.value = true
}
function addExceptionRow() {
  if (exceptionRows.value.some(item => !item.exceptionItemNo || !item.excepReason || !item.excepTime)) { setMessage('請先完成目前班別異常列的項目與時數，再新增下一列。', 'error'); return }
  exceptionRows.value.push({ id: nextExceptionId.value++, exceptionItemNo: '', excepReason: '', excepTime: '' })
}
function selectException(row: ExceptionRow, code: string) {
  if (code && exceptionRows.value.some(item => item.id !== row.id && item.exceptionItemNo === code)) { setMessage('相同 ExceptionItemNo 不可重複選取。', 'error'); return }
  const basis = exceptionBasis.find(item => item.exceptionItemNo === code)
  row.exceptionItemNo = basis?.exceptionItemNo || ''; row.excepReason = basis?.excepReason || ''
}
function handleExceptionSelection(row: ExceptionRow, event: Event) { selectException(row, (event.target as HTMLSelectElement).value) }
function deleteExceptionRows() {
  if (!exceptionSelectedIds.value.length) return
  const selected = exceptionRows.value.filter(item => exceptionSelectedIds.value.includes(item.id))
  if (selected.some(item => !item.exceptionItemNo)) { setMessage('尚未選定 Exception Item 的空白列不可刪除。', 'error'); return }
  exceptionRows.value = exceptionRows.value.filter(item => !exceptionSelectedIds.value.includes(item.id)); exceptionSelectedIds.value = []
}
function saveExceptions(confirm: boolean) {
  const duplicated = exceptionRows.value.some((item, index, all) => all.findIndex(other => other.exceptionItemNo === item.exceptionItemNo) !== index)
  const invalid = exceptionRows.value.find(item => !item.exceptionItemNo || !item.excepReason || !/^\d+(\.\d+)?$/.test(item.excepTime) || Number(item.excepTime) <= 0 || Number(item.excepTime) > 24)
  if (duplicated) { setMessage('ExceptionItemNo 不可重複。', 'error'); return }
  if (invalid) { setMessage('每列需選擇異常項目並填寫大於 0 且不超過 24 小時的數值。', 'error'); return }
  const key = exceptionShift.value ? shiftKey(exceptionShift.value) : ''
  exceptionsByShift[key] = exceptionRows.value.map(item => ({ ...item }))
  setMessage(`${exceptionShift.value?.departmentNo}/${exceptionShift.value?.shiftNo} 的班別異常時數已更新（DEV）。`, 'success')
  if (confirm) exceptionOpen.value = false
}
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  formOpen.value = false; approvalOpen.value = false; deleteOpen.value = false; workTimeOpen.value = false; exceptionOpen.value = false
  approvalRows.value = []; exceptionShift.value = undefined; exceptionRows.value = []; exceptionSelectedIds.value = []; nextExceptionId.value = 3
  for (const key of Object.keys(exceptionsByShift)) delete exceptionsByShift[key]
  Object.assign(exceptionsByShift, {
    'ASSY::DAY': [{ id: 1, exceptionItemNo: 'EX01', excepReason: '教育訓練', excepTime: '1.5' }],
    'ETCH::DAY': [{ id: 2, exceptionItemNo: 'EX02', excepReason: '設備保養', excepTime: '2' }],
  })
  selectedKeys.value = []; selectedState.value = 0; searchDepartment.value = ''; searchShift.value = ''
  rows.value = seedRows.map((row) => ({ ...row })); editMode.value = 'add'; resetForm()
  message.value = '此頁使用本機合成資料；主檔與班別異常時間只在目前頁面記憶體內模擬。'; messageTone.value = 'info'
}, { flush: 'sync' })
</script>

<template>
  <main class="shift-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-header"><div><p class="eyebrow">USER / SHIFT MASTER</p><h1>班別基本資料 <span>UR202</span></h1><p class="subtitle">維護部門班別、起訖時間與班別異常時數</p></div><button class="button quiet" type="button" @click="emit('close')">關閉</button></header>
    <div class="dev-banner"><strong>DEV 假資料</strong><span>主檔與異常時數僅在目前頁面的記憶體中模擬，不呼叫 API 或資料庫。</span></div>

    <nav class="state-tabs" aria-label="簽核狀態"><button v-for="tab in stateTabs" :key="tab.value" type="button" :class="{ active: selectedState === tab.value }" @click="setState(tab.value)">{{ tab.label }} <span>{{ stateCounts[tab.value] ?? 0 }}</span></button></nav>
    <section class="filter-card"><label for="shift-department-search">部門代號</label><input id="shift-department-search" v-model="searchDepartment" maxlength="20" placeholder="DepartmentNo" @input="selectedKeys = []"><label for="shift-no-search">班別代號</label><input id="shift-no-search" v-model="searchShift" maxlength="20" placeholder="ShiftNo" @input="selectedKeys = []"><button class="button primary" type="button" @click="selectedKeys = []">查詢</button><button class="button quiet" type="button" @click="searchDepartment = ''; searchShift = ''; selectedKeys = []">清除</button><span class="result-count">{{ visibleRows.length }} 筆資料</span></section>
    <section class="toolbar"><button class="button primary" type="button" @click="openAdd">＋ 新增</button><button class="button" type="button" :disabled="!selectedSingle || selectedSingle.issueState !== 0" @click="openEdit">編輯</button><button class="button" type="button" :disabled="selectedRows.length !== 1" @click="openCopy">複製</button><button class="button danger-outline" type="button" :disabled="!selectedRows.length" @click="requestDelete">刪除</button><button class="button" type="button" :disabled="!selectedRows.length || selectedRows.some(row => row.issueState !== 0)" @click="openApproval">核准</button><button class="button" type="button" :disabled="selectedSingle?.issueState !== 2" @click="openWorkTime">工作時間</button><button class="button" type="button" :disabled="selectedRows.length !== 1" @click="openExceptions">班別異常</button><span class="toolbar-hint">已選 {{ selectedRows.length }} 筆</span></section>

    <section class="grid-card"><div class="grid-scroll"><table><thead><tr><th class="check-col"><input type="checkbox" :checked="allVisibleSelected" aria-label="全選本頁" @change="toggleAll"></th><th>部門代號</th><th>班別代號</th><th>班別名稱</th><th>起始時間</th><th>結束時間</th><th>說明</th><th>建立者</th><th>建立時間</th><th>ERP No</th><th>修改者</th><th>修改時間</th></tr></thead><tbody>
      <tr v-for="row in visibleRows" :key="shiftKey(row)" :class="{ chosen: selectedKeys.includes(shiftKey(row)) }" @click="toggleOne(row)"><td class="check-col" @click.stop><input type="checkbox" :checked="selectedKeys.includes(shiftKey(row))" :aria-label="`選取 ${row.departmentNo}/${row.shiftNo}`" @change="toggleOne(row)"></td><td class="code-cell">{{ row.departmentNo }}</td><td class="code-cell">{{ row.shiftNo }}</td><td>{{ row.shiftName }}</td><td>{{ row.fromTime }}</td><td>{{ row.toTime }}</td><td class="description-cell">{{ row.description }}</td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td><td>{{ row.erpNo || '—' }}</td><td>{{ row.reviser || '—' }}</td><td>{{ row.reviseDate || '—' }}</td></tr>
      <tr v-if="!visibleRows.length"><td colspan="12" class="empty-state">此狀態沒有符合條件的合成班別</td></tr></tbody></table></div><p class="grid-note">IssueState 與 DataStamp 依原 Form 隱藏；資料列按 DepartmentNo、ShiftNo 排序。原 Form 的 Work Time 及 Shift Exception 按鈕在 SPK 模式會隱藏；本 DEV 預設一般模式。</p></section>
    <p class="page-message" :class="messageTone" role="status">{{ message }}</p>

    <div v-if="formOpen" class="modal-backdrop" @click.self="formOpen = false"><section class="dialog large-dialog" role="dialog" aria-modal="true" :aria-label="formTitle"><header class="dialog-header"><div><p class="eyebrow">SHIFT DEFINITION</p><h2>{{ formTitle }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="formOpen = false">×</button></header>
      <div class="form-grid"><label>部門代號 <em>*</em><input v-model="form.departmentNo" list="ur202-departments" maxlength="20" :readonly="editMode === 'edit'" autocomplete="off"></label><datalist id="ur202-departments"><option v-for="department in departments" :key="department.departmentNo" :value="department.departmentNo">{{ department.departmentName }}</option></datalist><label>班別代號 <em>*</em><input v-model="form.shiftNo" maxlength="20" :readonly="editMode === 'edit'" autocomplete="off" @blur="form.shiftNo = form.shiftNo.trim().toUpperCase()"></label><label>班別名稱 <em>*</em><input v-model="form.shiftName" maxlength="50" autocomplete="off"></label><label>開始時間<input v-model="form.fromTime" type="time" step="1"></label><label>結束時間<input v-model="form.toTime" type="time" step="1"></label><label class="wide-field">說明<textarea v-model="form.description" rows="3"></textarea></label><p v-if="formError" class="form-error wide-field" role="alert">{{ formError }}</p><p class="form-hint wide-field">編輯時主鍵唯讀；複製沿用原班別資料但需建立新的部門／班別組合。原始碼未在此視窗編輯 ERP No。</p></div>
      <footer class="dialog-actions"><button class="button quiet" type="button" @click="formOpen = false">取消</button><button class="button" type="button" @click="saveForm(false)">Apply</button><button class="button primary" type="button" @click="saveForm(true)">Confirm</button></footer>
    </section></div>

    <div v-if="approvalOpen && approvalRows.length" class="modal-backdrop" @click.self="approvalOpen = false"><section class="dialog" role="dialog" aria-modal="true" aria-label="核准班別"><header class="dialog-header"><div><p class="eyebrow">APPROVAL ROUTE</p><h2>核准 {{ approvalRows.map(row => `${row.departmentNo}/${row.shiftNo}`).join('、') }}</h2></div><button class="icon-button" type="button" @click="approvalOpen = false">×</button></header><p class="dialog-copy">舊 Service 依 Issue Job Map「SHIFT BASIS」判斷直接啟用或建立簽核。本頁的兩個選項僅為合成情境。</p><footer class="dialog-actions"><button class="button quiet" type="button" @click="approvalOpen = false">取消</button><button class="button" type="button" @click="submitApproval('workflow')">模擬送簽</button><button class="button primary" type="button" @click="submitApproval('direct')">模擬直接核准</button></footer></section></div>

    <div v-if="deleteOpen" class="modal-backdrop" @click.self="deleteOpen = false"><section class="dialog" role="dialog" aria-modal="true" aria-label="刪除班別"><header class="dialog-header"><div><p class="eyebrow">DELETE / DEACTIVATE</p><h2>處理所選班別？</h2></div><button class="icon-button" type="button" @click="deleteOpen = false">×</button></header><p class="dialog-copy">未凍結／停用資料會模擬實體刪除，啟用資料改為停用，簽核中資料拒絕。原 Core 刪除沒有明確處理班別異常明細；資料庫關聯 DDL 尚缺。</p><footer class="dialog-actions"><button class="button quiet" type="button" @click="deleteOpen = false">取消</button><button class="button danger" type="button" @click="deleteSelected">確認處理</button></footer></section></div>

    <div v-if="workTimeOpen && selectedSingle" class="modal-backdrop" @click.self="workTimeOpen = false"><section class="dialog" role="dialog" aria-modal="true" aria-label="工作時間"><header class="dialog-header"><div><p class="eyebrow">WORK TIME ENTRY</p><h2>{{ selectedSingle.departmentNo }}/{{ selectedSingle.shiftNo }} 工作時間</h2></div><button class="icon-button" type="button" @click="workTimeOpen = false">×</button></header><p class="dialog-copy">原 Form 呼叫 ObjectFileHandler.Execute("UR_WorkTime", { objType: 2, objNo: ShiftNo })。實際工作日曆不屬 UR202，本頁只顯示導覽參數。</p><footer class="dialog-actions"><button class="button primary" type="button" @click="workTimeOpen = false">返回班別資料</button></footer></section></div>

    <div v-if="exceptionOpen && exceptionShift" class="modal-backdrop" @click.self="exceptionOpen = false"><section class="dialog exception-dialog" role="dialog" aria-modal="true" aria-label="班別異常時間"><header class="dialog-header"><div><p class="eyebrow">SHIFT EXCEPTION TIME</p><h2>{{ exceptionShift.departmentNo }}/{{ exceptionShift.shiftNo }} 班別異常時間</h2><p class="dialog-subtitle">建立者 {{ currentUser }}・{{ new Date().toLocaleDateString() }}（合成示意）</p></div><button class="icon-button" type="button" aria-label="關閉" @click="exceptionOpen = false">×</button></header>
      <div class="exception-toolbar"><button class="button primary" type="button" @click="addExceptionRow">＋ 新增列</button><button class="button danger-outline" type="button" :disabled="!exceptionSelectedIds.length" @click="deleteExceptionRows">刪除所選</button><span>時數需大於 0 且不超過 24</span></div>
      <div class="grid-scroll exception-scroll"><table class="exception-table"><thead><tr><th class="check-col">選取</th><th>ExceptionItemNo</th><th>異常原因</th><th>時數</th></tr></thead><tbody><tr v-for="item in exceptionRows" :key="item.id"><td class="check-col"><input v-model="exceptionSelectedIds" type="checkbox" :value="item.id" :aria-label="`選取 ${item.exceptionItemNo || '空白列'}`"></td><td><select :value="item.exceptionItemNo" @change="handleExceptionSelection(item, $event)"><option value="">選擇異常項目</option><option v-for="basis in exceptionBasis" :key="basis.exceptionItemNo" :value="basis.exceptionItemNo">{{ basis.exceptionItemNo }}・{{ basis.excepReason }}</option></select></td><td>{{ item.excepReason || '—' }}</td><td><input v-model="item.excepTime" inputmode="decimal" placeholder="例如 1.5"></td></tr><tr v-if="!exceptionRows.length"><td colspan="4" class="empty-state">此班別沒有合成異常時數</td></tr></tbody></table></div>
      <p class="dialog-hint">原 Service/Core 會以 DepartmentNo + ShiftNo 全量重寫異常列；正式端須讓刪除舊列與新增明細在同一交易內完成。</p><footer class="dialog-actions"><button class="button quiet" type="button" @click="exceptionOpen = false">取消</button><button class="button" type="button" @click="saveExceptions(false)">Apply</button><button class="button primary" type="button" @click="saveExceptions(true)">Confirm</button></footer>
    </section></div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </main>
</template>

<style scoped>
.shift-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f4f7fb;color:#172b4d}.page-header,.dialog-header{display:flex;align-items:center;justify-content:space-between;gap:16px}.page-header{margin-bottom:18px}.eyebrow{margin:0 0 5px;color:#6b7d92;font-size:10px;font-weight:800;letter-spacing:.12em}.page-header h1{margin:0;font-size:25px}.page-header h1 span{margin-left:8px;color:#70839b;font-size:13px}.subtitle,.dialog-subtitle{margin:6px 0 0;color:#63758b;font-size:12px}.button,.icon-button{border:1px solid #d5deea;border-radius:7px;background:#fff;color:#334b66;padding:9px 13px;font:inherit;font-size:12px;font-weight:700;cursor:pointer}.button:hover:not(:disabled){border-color:#94afd0;background:#f7faff}.button:disabled{cursor:not-allowed;opacity:.45}.button.primary{border-color:#2768ad;background:#2768ad;color:#fff}.button.quiet{background:#edf1f6}.button.danger-outline{border-color:#edc7c4;color:#a9443d}.button.danger{border-color:#b63d37;background:#b63d37;color:#fff}.dev-banner{display:flex;align-items:center;gap:12px;margin-bottom:16px;padding:11px 14px;border:1px solid #f0d08b;border-radius:9px;background:#fff8e7;color:#765a20;font-size:12px}.dev-banner strong{white-space:nowrap}.state-tabs{display:flex;gap:7px;margin-bottom:12px;border-bottom:1px solid #dce4ee}.state-tabs button{border:0;border-bottom:2px solid transparent;background:transparent;padding:10px 13px;color:#60738b;font:inherit;font-size:12px;font-weight:700;cursor:pointer}.state-tabs button.active{border-bottom-color:#2e70b5;color:#215d9b}.state-tabs span{display:inline-block;min-width:19px;margin-left:5px;border-radius:10px;background:#edf2f8;padding:2px 5px;text-align:center;font-size:10px}.filter-card,.toolbar,.grid-card{border:1px solid #e0e7f0;border-radius:10px;background:#fff;box-shadow:0 4px 14px #263b5708}.filter-card{display:flex;align-items:center;gap:8px;margin-bottom:12px;padding:13px 14px}.filter-card label{color:#546a83;font-size:11px;font-weight:700;white-space:nowrap}.filter-card input{width:min(180px,20vw);min-width:100px;border:1px solid #cdd7e3;border-radius:7px;padding:9px 10px;font:inherit;font-size:11px}.result-count{margin-left:auto;color:#77879a;font-size:11px;white-space:nowrap}.toolbar{display:flex;align-items:center;gap:7px;margin-bottom:12px;padding:10px}.toolbar-hint{margin-left:auto;color:#74859a;font-size:11px}.grid-scroll{max-height:calc(100vh - 440px);min-height:220px;overflow:auto}table{width:100%;min-width:1250px;border-collapse:collapse;font-size:11px}th{position:sticky;top:0;z-index:1;background:#f2f5f9;color:#566b83;text-align:left;font-size:10px;white-space:nowrap}th,td{border-bottom:1px solid #e9edf3;padding:10px 9px}tbody tr{cursor:pointer}tbody tr:hover,tbody tr.chosen{background:#f2f7ff}.check-col{width:34px;text-align:center}.code-cell{color:#2c5e95;font-weight:800}.description-cell{max-width:180px;white-space:normal}.empty-state{height:100px;text-align:center;color:#8290a1}.grid-note{margin:0;padding:10px 12px;color:#7a899b;font-size:10px;line-height:1.5}.page-message{min-height:18px;margin:12px 0;padding:10px 12px;border-radius:7px;font-size:11px;line-height:1.5}.page-message.info{background:#edf3fa;color:#536a83}.page-message.success{background:#e9f6ed;color:#287144}.page-message.error{background:#fff0ee;color:#a63f35}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;overflow:auto;padding:20px;background:#13243a77}.dialog{width:min(590px,96vw);max-height:94vh;overflow:auto;border-radius:12px;background:#fff;padding:22px;box-shadow:0 18px 60px #0b1d3440}.large-dialog{width:min(720px,96vw)}.exception-dialog{width:min(840px,96vw)}.dialog-header{margin-bottom:18px}.dialog-header h2{margin:0;font-size:19px}.icon-button{border:0;background:#f0f3f7;padding:5px 11px;font-size:21px}.form-grid{display:grid;grid-template-columns:1fr 1fr;gap:14px}.form-grid>label{display:grid;gap:6px;color:#4b6078;font-size:12px;font-weight:700}.form-grid input:not([type=radio]),.form-grid textarea{width:100%;box-sizing:border-box;border:1px solid #cdd7e3;border-radius:7px;padding:10px 11px;color:#1b3048;font:inherit;font-size:12px}.form-grid input:focus,.form-grid textarea:focus{outline:2px solid #4d88c555;border-color:#4d88c5}.form-grid input:read-only{background:#f1f4f8;color:#718197}.form-grid em{color:#bf4b42;font-style:normal}.wide-field{grid-column:1/-1}.form-hint,.form-error,.dialog-hint{margin:0;color:#78889a;font-size:11px;line-height:1.5}.form-error{border-radius:7px;background:#fff0ee;padding:9px 11px;color:#a63f35}.dialog-actions{display:flex;justify-content:flex-end;gap:8px;margin-top:18px}.dialog-copy{margin:0;color:#596f87;font-size:13px;line-height:1.7}.exception-toolbar{display:flex;align-items:center;gap:8px;margin-bottom:10px}.exception-toolbar span{margin-left:auto;color:#718197;font-size:11px}.exception-scroll{max-height:45vh;min-height:120px;border:1px solid #e3e9f0;border-radius:8px}.exception-table{min-width:590px}.exception-table input:not([type=checkbox]),.exception-table select{width:100%;box-sizing:border-box;border:1px solid #cdd7e3;border-radius:6px;padding:8px;color:#29415d;font:inherit;font-size:11px}.dialog-hint{margin-top:10px;color:#8a6a24}@media(max-width:900px){.shift-page{padding:17px}.filter-card{flex-wrap:wrap}.filter-card input{flex:1}.toolbar{flex-wrap:wrap}.toolbar-hint{width:100%;margin-top:4px}.grid-scroll{max-height:55vh}.state-tabs{overflow:auto}.state-tabs button{white-space:nowrap}.form-grid{grid-template-columns:1fr}.wide-field{grid-column:auto}}
</style>
