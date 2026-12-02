<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type DepartmentRow = {
  departmentNo: string
  departmentName: string
  description: string
  creator: string
  createDate: string
  issueState: IssueState
  departmentSName: string
  costCenter: string
  erpNo: string
  controlDTConect: 0 | 1
  dtConectQty: number
  dataStamp: number
  reviser: string
  reviseDate: string
  hasShift: boolean
}
type EditMode = 'add' | 'edit' | 'copy'

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const currentUser = computed(() => props.currentUserNo?.trim() || 'DEMO')
const rows = ref<DepartmentRow[]>([
  { departmentNo: 'ASSY', departmentName: '組裝部', description: '產品組裝與包裝', creator: 'U01001', createDate: '2026/11/18 09:20:00', issueState: 2, departmentSName: '組裝', costCenter: 'CC-100', erpNo: 'ERP-A01', controlDTConect: 1, dtConectQty: 3, dataStamp: 4, reviser: 'U01002', reviseDate: '2026/11/25 16:45:00', hasShift: true },
  { departmentNo: 'ETCH', departmentName: '蝕刻部', description: '蝕刻製程區', creator: 'U01002', createDate: '2026/11/19 11:10:00', issueState: 0, departmentSName: '蝕刻', costCenter: 'CC-220', erpNo: '', controlDTConect: 0, dtConectQty: 0, dataStamp: 2, reviser: 'U01002', reviseDate: '2026/11/20 10:05:00', hasShift: false },
  { departmentNo: 'QA', departmentName: '品質保證部', description: '品質檢驗與異常處理', creator: 'U01003', createDate: '2026/11/17 08:30:00', issueState: 1, departmentSName: '品保', costCenter: 'CC-310', erpNo: 'ERP-QA', controlDTConect: 0, dtConectQty: 0, dataStamp: 3, reviser: 'U01004', reviseDate: '2026/11/27 13:12:00', hasShift: false },
  { departmentNo: 'MOLD', departmentName: '模具部', description: '模具維護與保養', creator: 'U01004', createDate: '2026/10/03 14:00:00', issueState: -1, departmentSName: '模具', costCenter: '', erpNo: '', controlDTConect: 0, dtConectQty: 0, dataStamp: 5, reviser: 'U01004', reviseDate: '2026/11/21 17:30:00', hasShift: false },
])

const seedRows = rows.value.map((row) => ({ ...row }))
const stateTabs: { value: IssueState; label: string }[] = [
  { value: 0, label: '未凍結' },
  { value: 1, label: '簽核中' },
  { value: 2, label: '啟用' },
  { value: -1, label: '停用' },
]
const selectedState = ref<IssueState>(0)
const searchNo = ref('')
const selectedNos = ref<string[]>([])
const visibleRows = computed(() => rows.value
  .filter(row => row.issueState === selectedState.value)
  .filter(row => !searchNo.value.trim() || row.departmentNo.toLowerCase().includes(searchNo.value.trim().toLowerCase()))
  .sort((a, b) => a.departmentNo.localeCompare(b.departmentNo)))
const allVisibleSelected = computed(() => visibleRows.value.length > 0 && visibleRows.value.every(row => selectedNos.value.includes(row.departmentNo)))
const selectedRows = computed(() => selectedNos.value.map(no => visibleRows.value.find(row => row.departmentNo === no)).filter((row): row is DepartmentRow => Boolean(row)))
const selectedSingle = computed(() => selectedRows.value.length === 1 ? selectedRows.value[0] : undefined)
const stateCounts = computed(() => Object.fromEntries(stateTabs.map(tab => [tab.value, rows.value.filter(row => row.issueState === tab.value).length])) as Record<IssueState, number>)

const dialogOpen = ref(false)
const editMode = ref<EditMode>('add')
const dialogTitle = computed(() => ({ add: '新增部門', edit: '編輯部門', copy: '複製部門' })[editMode.value])
const form = reactive({ departmentNo: '', departmentName: '', departmentSName: '', description: '', costCenter: '', controlDTConect: 0 as 0 | 1, dtConectQty: '0' })
const formError = ref('')
const message = ref('此頁使用本機合成資料；新增、修改與簽核只在目前頁面記憶體中模擬。')
const messageTone = ref<'info' | 'success' | 'error'>('info')
const approvalOpen = ref(false)
const approvalRows = ref<DepartmentRow[]>([])
const workTimeOpen = ref(false)
const workTimeRow = ref<DepartmentRow>()
const deleteOpen = ref(false)
const editTargetNo = ref('')
const sourceNo = ref('')
const sourceSnapshot = ref('')
const deleteTargets = ref<DepartmentRow[]>([])
const modalOpen = computed(() => dialogOpen.value || approvalOpen.value || workTimeOpen.value || deleteOpen.value)

watch(visibleRows, (visible) => {
  const ids = new Set(visible.map(row => row.departmentNo))
  selectedNos.value = selectedNos.value.filter(no => ids.has(no))
}, { flush: 'sync' })

function setMessage(text: string, tone: 'info' | 'success' | 'error' = 'info') {
  message.value = text
  messageTone.value = tone
}
function toggleAll() {
  if (modalOpen.value) return
  const ids = visibleRows.value.map(row => row.departmentNo)
  selectedNos.value = allVisibleSelected.value ? selectedNos.value.filter(no => !ids.includes(no)) : [...new Set([...selectedNos.value, ...ids])]
}
function setState(value: IssueState) { if (modalOpen.value) return; selectedState.value = value; selectedNos.value = [] }
function toggleOne(no: string) { if (modalOpen.value) return; selectedNos.value = selectedNos.value.includes(no) ? selectedNos.value.filter(item => item !== no) : [...selectedNos.value, no] }
function resetForm() {
  Object.assign(form, { departmentNo: '', departmentName: '', departmentSName: '', description: '', costCenter: '', controlDTConect: 0, dtConectQty: '0' })
  formError.value = ''
}
function openAdd() { if (!usesDevelopmentPreview.value || modalOpen.value) return; resetForm(); editTargetNo.value = ''; sourceNo.value = ''; sourceSnapshot.value = ''; editMode.value = 'add'; dialogOpen.value = true }
function openEdit() {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  if (!selectedSingle.value || selectedSingle.value.issueState !== 0) return
  const row = selectedSingle.value
  resetForm()
  Object.assign(form, { departmentNo: row.departmentNo, departmentName: row.departmentName, departmentSName: row.departmentSName, description: row.description, costCenter: row.costCenter, controlDTConect: row.controlDTConect, dtConectQty: String(row.dtConectQty) })
  editTargetNo.value = row.departmentNo; sourceNo.value = row.departmentNo; sourceSnapshot.value = JSON.stringify(row); editMode.value = 'edit'; dialogOpen.value = true
}
function openCopy() {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  if (!selectedSingle.value) return
  const row = selectedSingle.value
  resetForm()
  Object.assign(form, { departmentNo: row.departmentNo, departmentName: row.departmentName, departmentSName: row.departmentSName, description: row.description, costCenter: row.costCenter, controlDTConect: row.controlDTConect, dtConectQty: String(row.dtConectQty) })
  editTargetNo.value = ''; sourceNo.value = row.departmentNo; sourceSnapshot.value = JSON.stringify(row); editMode.value = 'copy'; dialogOpen.value = true
}
function validateForm() {
  form.departmentNo = editMode.value === 'edit' ? form.departmentNo.trim() : form.departmentNo.trim().toUpperCase()
  form.departmentName = form.departmentName.trim()
  form.departmentSName = form.departmentSName.trim()
  form.costCenter = form.costCenter.trim()
  if (!form.departmentNo || !form.departmentName || !form.departmentSName) return '部門代號、部門名稱及部門簡稱為必填。'
  if (form.departmentNo.length > 20 || form.departmentName.length > 50 || form.departmentSName.length > 20 || form.costCenter.length > 20) return '欄位長度超出畫面限制。'
  if (rows.value.some(row => row.departmentNo === form.departmentNo && (editMode.value !== 'edit' || row.departmentNo !== editTargetNo.value))) return '部門代號已存在；複製時請輸入新的代號。'
  if (form.controlDTConect === 1 && !/^\d{1,3}$/.test(form.dtConectQty)) return '啟用 DT Conect 時，連線數量必須填寫 1 至 3 位數字。'
  return ''
}
function saveForm(confirm: boolean) {
  if (!usesDevelopmentPreview.value || !dialogOpen.value || approvalOpen.value || workTimeOpen.value || deleteOpen.value) return
  if (editMode.value !== 'add') {
    const source = selectedSingle.value
    if (!source || source.departmentNo !== sourceNo.value || JSON.stringify(source) !== sourceSnapshot.value) {
      dialogOpen.value = false; setMessage('來源部門或選取已變更，請重新選取。', 'error'); return
    }
  }
  if (editMode.value === 'edit' && form.departmentNo.trim() !== editTargetNo.value) { formError.value = '修改時不可變更部門代號。'; return }
  const error = validateForm()
  if (error) { formError.value = error; return }
  const creationMode = editMode.value
  const now = new Date().toLocaleString('sv-SE').replace('T', ' ')
  const stamp = now.slice(0, 16) + ':00'
  const existing = editMode.value === 'edit' ? rows.value.find(row => row.departmentNo === editTargetNo.value) : undefined
  if (editMode.value === 'edit' && (!existing || existing.issueState !== 0)) { formError.value = '原部門資料已不存在或狀態已變更，請關閉後重新選擇。'; return }
  if (existing) {
    existing.departmentName = form.departmentName
    existing.departmentSName = form.departmentSName
    existing.description = form.description
    existing.costCenter = form.costCenter
    existing.reviser = currentUser.value
    existing.reviseDate = stamp
    existing.dataStamp += 1
    // Native Apply omits ControlDTConect/DTConectQty; Confirm includes them.
    if (confirm) { existing.controlDTConect = form.controlDTConect; if (form.dtConectQty !== '') existing.dtConectQty = Number(form.dtConectQty) }
    sourceSnapshot.value = JSON.stringify(existing)
    setMessage(confirm ? '部門資料已在本頁合成資料中更新。' : '已模擬 Apply；維持視窗開啟，且沿用原畫面未送出的 DT Conect 欄位。', 'success')
  } else {
    rows.value.push({ departmentNo: form.departmentNo, departmentName: form.departmentName, departmentSName: form.departmentSName, description: form.description, costCenter: form.costCenter, creator: currentUser.value, createDate: stamp, issueState: 0, erpNo: '', controlDTConect: confirm ? form.controlDTConect : 0, dtConectQty: confirm ? Number(form.dtConectQty) : 0, dataStamp: 0, reviser: '', reviseDate: '', hasShift: false })
    selectedState.value = 0
    const added = visibleRows.value.find(row => row.departmentNo === form.departmentNo)
    if (!added) { selectedNos.value = []; dialogOpen.value = false; formError.value = ''; setMessage('已保存合成部門；該部門不符合目前篩選。', 'success'); return }
    selectedNos.value = [added.departmentNo]
    if (!confirm) { editTargetNo.value = added.departmentNo; sourceNo.value = added.departmentNo; sourceSnapshot.value = JSON.stringify(added); editMode.value = 'edit' }
    setMessage(creationMode === 'copy' ? '已建立新的合成部門資料；ERP No 不會由原表單複製。' : '已新增合成部門資料。', 'success')
  }
  formError.value = ''
  if (confirm) dialogOpen.value = false
}
function requestDelete() {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  if (!selectedRows.value.length) return
  deleteTargets.value = selectedRows.value.map(row => ({ ...row }))
  deleteOpen.value = true
}
function deleteSelected() {
  if (!usesDevelopmentPreview.value || !deleteOpen.value || dialogOpen.value || approvalOpen.value || workTimeOpen.value) return
  const same = deleteTargets.value.length === selectedRows.value.length && deleteTargets.value.every((snapshot, index) => JSON.stringify(snapshot) === JSON.stringify(selectedRows.value[index]))
  if (!same) { deleteOpen.value = false; deleteTargets.value = []; setMessage('選取或部門資料已變更，請重新確認。', 'error'); return }
  let deleted = 0
  let deactivated = 0
  const blocked: string[] = []
  for (const snapshot of deleteTargets.value) {
    const row = rows.value.find(item => item.departmentNo === snapshot.departmentNo)
    if (!row) { blocked.push(`${snapshot.departmentNo}：部門已不存在`); break }
    if (row.issueState === 1) { blocked.push(`${row.departmentNo}：簽核中不可刪除`); continue }
    if (row.issueState === 2) { row.issueState = -1; row.reviser = currentUser.value; row.reviseDate = new Date().toLocaleString('sv-SE').replace('T', ' '); row.dataStamp += 1; deactivated += 1; continue }
    if (row.hasShift) { blocked.push(`${row.departmentNo}：示意班別資料已先隨部門刪除`); row.hasShift = false }
    rows.value = rows.value.filter(item => item.departmentNo !== row.departmentNo)
    deleted += 1
  }
  selectedNos.value = []
  deleteOpen.value = false
  deleteTargets.value = []
  setMessage([`${deleted} 筆已從合成資料刪除`, `${deactivated} 筆啟用部門已停用`, ...blocked].filter(Boolean).join('；') || '沒有資料異動。', blocked.length ? 'error' : 'success')
}
function openApproval() {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  const rowsToApprove = selectedRows.value
  if (!rowsToApprove.length || rowsToApprove.some(row => row.issueState !== 0)) return
  approvalRows.value = rowsToApprove.map(row => ({ ...row }))
  approvalOpen.value = true
}
function submitApproval(route: 'direct' | 'workflow') {
  if (!usesDevelopmentPreview.value || !approvalOpen.value || dialogOpen.value || workTimeOpen.value || deleteOpen.value) return
  if (!approvalRows.value.length) return
  const same = approvalRows.value.length === selectedRows.value.length && approvalRows.value.every((snapshot, index) => JSON.stringify(snapshot) === JSON.stringify(selectedRows.value[index]))
  if (!same) { approvalOpen.value = false; approvalRows.value = []; setMessage('選取或部門資料已變更，請重新確認。', 'error'); return }
  const when = new Date().toLocaleString('sv-SE').replace('T', ' ')
  for (const snapshot of approvalRows.value) {
    const row = rows.value.find(item => item.departmentNo === snapshot.departmentNo)
    if (!row || row.issueState !== 0) { setMessage('部門狀態已變更，請重新查詢。', 'error'); approvalOpen.value = false; approvalRows.value = []; selectedNos.value = []; return }
    row.issueState = route === 'direct' ? 2 : 1
    row.reviser = currentUser.value
    row.reviseDate = when
    row.dataStamp += 1
  }
  const departmentNos = approvalRows.value.map(row => row.departmentNo).join('、')
  approvalOpen.value = false
  approvalRows.value = []
  setMessage(route === 'direct' ? `${departmentNos} 已模擬直接核准並啟用。` : `${departmentNos} 已模擬送簽；待簽狀態需由外部 Issue Management 完成。`, 'success')
  selectedNos.value = []
}
function openWorkTime() { if (!usesDevelopmentPreview.value || modalOpen.value || selectedSingle.value?.issueState !== 2) return; workTimeRow.value = { ...selectedSingle.value }; workTimeOpen.value = true }
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  dialogOpen.value = false; approvalOpen.value = false; workTimeOpen.value = false; deleteOpen.value = false
  approvalRows.value = []; workTimeRow.value = undefined; selectedNos.value = []; selectedState.value = 0; searchNo.value = ''; editTargetNo.value = ''; sourceNo.value = ''; sourceSnapshot.value = ''; deleteTargets.value = []
  rows.value = seedRows.map((row) => ({ ...row })); editMode.value = 'add'; resetForm()
  message.value = '此頁使用本機合成資料；新增、修改與簽核只在目前頁面記憶體中模擬。'; messageTone.value = 'info'
}, { flush: 'sync' })
</script>

<template>
  <main class="department-page">
    <template v-if="usesDevelopmentPreview">
    <div :inert="modalOpen">
    <header class="page-header">
      <div><p class="eyebrow">USER / DEPARTMENT MASTER</p><h1>部門基本資料 <span>UR201</span></h1><p class="subtitle">部門代號、名稱、成本中心及簽核狀態維護</p></div>
      <button class="button quiet" type="button" @click="emit('close')">關閉</button>
    </header>

    <div class="dev-banner"><strong>DEV 假資料</strong><span>所有異動只存在目前頁面的記憶體；不呼叫 API，也不寫入資料庫。</span></div>

    <nav class="state-tabs" aria-label="簽核狀態">
      <button v-for="tab in stateTabs" :key="tab.value" type="button" :class="{ active: selectedState === tab.value }" @click="setState(tab.value)">
        {{ tab.label }} <span>{{ stateCounts[tab.value] ?? 0 }}</span>
      </button>
    </nav>

    <section class="filter-card">
      <label for="department-search">部門代號</label>
      <input id="department-search" v-model="searchNo" maxlength="20" placeholder="輸入部門代號" @keydown.enter.prevent>
      <button class="button primary" type="button" @click="selectedNos = []">查詢</button>
      <button class="button quiet" type="button" @click="searchNo = ''; selectedNos = []">清除</button>
      <span class="result-count">{{ visibleRows.length }} 筆資料</span>
    </section>

    <section class="toolbar" aria-label="部門操作">
      <button class="button primary" type="button" @click="openAdd">＋ 新增</button>
      <button class="button" type="button" :disabled="!selectedSingle || selectedSingle.issueState !== 0" @click="openEdit">編輯</button>
      <button class="button" type="button" :disabled="selectedRows.length !== 1" @click="openCopy">複製</button>
      <button class="button danger-outline" type="button" :disabled="!selectedRows.length" @click="requestDelete">刪除</button>
      <button class="button" type="button" :disabled="!selectedRows.length || selectedRows.some(row => row.issueState !== 0)" @click="openApproval">核准</button>
      <button class="button" type="button" :disabled="!selectedSingle || selectedSingle.issueState !== 2" @click="openWorkTime">工作時間</button>
      <span class="toolbar-hint">已選 {{ selectedRows.length }} 筆</span>
    </section>

    <section class="grid-card">
      <div class="grid-scroll">
        <table>
          <thead><tr>
            <th class="check-col"><input type="checkbox" :checked="allVisibleSelected" aria-label="全選本頁" @change="toggleAll"></th>
            <th>部門代號</th><th>部門名稱</th><th>說明</th><th>建立者</th><th>建立時間</th><th>部門簡稱</th><th>成本中心</th><th>ERP No</th><th>DT Conect</th><th>連線數量</th><th>修改者</th><th>修改時間</th>
          </tr></thead>
          <tbody>
            <tr v-for="row in visibleRows" :key="row.departmentNo" :class="{ chosen: selectedNos.includes(row.departmentNo) }" @click="toggleOne(row.departmentNo)">
              <td class="check-col" @click.stop><input type="checkbox" :checked="selectedNos.includes(row.departmentNo)" :aria-label="`選取 ${row.departmentNo}`" @change="toggleOne(row.departmentNo)"></td>
              <td class="code-cell">{{ row.departmentNo }}</td><td>{{ row.departmentName }}</td><td class="description-cell">{{ row.description }}</td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td>
              <td>{{ row.departmentSName }}</td><td>{{ row.costCenter || '—' }}</td><td>{{ row.erpNo || '—' }}</td><td>{{ row.controlDTConect ? '是' : '否' }}</td><td>{{ row.dtConectQty }}</td><td>{{ row.reviser || '—' }}</td><td>{{ row.reviseDate || '—' }}</td>
            </tr>
            <tr v-if="!visibleRows.length"><td colspan="13" class="empty-state">此狀態沒有符合條件的合成資料</td></tr>
          </tbody>
        </table>
      </div>
      <p class="grid-note">依原 Form 顯示建立／修改資訊、ERP No 與 DT Conect 欄位；部門查詢條件僅使用 DepartmentNo。本 DEV 預設一般模式，因此顯示 Work Time。</p>
    </section>
    <p class="page-message" :class="messageTone" role="status">{{ message }}</p>
    </div>

    <div v-if="dialogOpen" class="modal-backdrop" @click.self="dialogOpen = false">
      <section class="dialog large-dialog" role="dialog" aria-modal="true" :aria-label="dialogTitle">
        <header class="dialog-header"><div><p class="eyebrow">DEPARTMENT DEFINITION</p><h2>{{ dialogTitle }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="dialogOpen = false">×</button></header>
        <div class="form-grid">
          <label>部門代號 <em>*</em><input v-model="form.departmentNo" maxlength="20" :readonly="editMode === 'edit'" autocomplete="off" @input="form.departmentNo = form.departmentNo.toUpperCase()"></label>
          <label>部門名稱 <em>*</em><input v-model="form.departmentName" maxlength="50" autocomplete="off"></label>
          <label>部門簡稱 <em>*</em><input v-model="form.departmentSName" maxlength="20" autocomplete="off"></label>
          <label>成本中心<input v-model="form.costCenter" maxlength="20" autocomplete="off"></label>
          <label class="wide-field">說明<textarea v-model="form.description" rows="3"></textarea></label>
          <fieldset class="wide-field"><legend>DT Conect 設定</legend><label class="radio-label"><input v-model.number="form.controlDTConect" type="radio" :value="0">否</label><label class="radio-label"><input v-model.number="form.controlDTConect" type="radio" :value="1">是</label><label class="quantity-label">連線數量 <input v-model="form.dtConectQty" :disabled="form.controlDTConect === 0" inputmode="numeric" maxlength="3" @input="form.dtConectQty = form.dtConectQty.replace(/\D/g, '').slice(0, 3)"></label></fieldset>
          <p v-if="editMode === 'edit'" class="stamp-note">資料版本 DataStamp：{{ rows.find(row => row.departmentNo === editTargetNo)?.dataStamp ?? '—' }}（DEV 示意）</p>
          <p v-if="formError" class="form-error wide-field" role="alert">{{ formError }}</p>
          <p class="form-hint wide-field">ERP No 由原系統資料維護路徑管理，不在此表單編輯。部門簡稱／成本中心的畫面長度短於資料表欄寬。</p>
          <p class="apply-warning wide-field">原 Form 的 Apply 不會送出 DT Conect 與連線數量；Confirm 才會送出這兩欄。</p>
        </div>
        <footer class="dialog-actions"><button class="button quiet" type="button" @click="dialogOpen = false">取消</button><button class="button" type="button" @click="saveForm(false)">Apply</button><button class="button primary" type="button" @click="saveForm(true)">Confirm</button></footer>
      </section>
    </div>

    <div v-if="approvalOpen && approvalRows.length" class="modal-backdrop" @click.self="approvalOpen = false">
      <section class="dialog" role="dialog" aria-modal="true" aria-label="核准部門"><header class="dialog-header"><div><p class="eyebrow">APPROVAL ROUTE</p><h2>核准 {{ approvalRows.map(row => row.departmentNo).join('、') }}</h2></div><button class="icon-button" type="button" @click="approvalOpen = false">×</button></header>
        <p class="dialog-copy">舊 Service 依 Issue Job Map「DEPARTMENT BASIS」判斷直接啟用或建立簽核流程。本頁提供兩種合成情境。</p>
        <div class="dialog-actions"><button class="button quiet" type="button" @click="approvalOpen = false">取消</button><button class="button" type="button" @click="submitApproval('workflow')">模擬送簽</button><button class="button primary" type="button" @click="submitApproval('direct')">模擬直接核准</button></div>
      </section>
    </div>

    <div v-if="deleteOpen" class="modal-backdrop" @click.self="deleteOpen = false"><section class="dialog" role="dialog" aria-modal="true" aria-label="確認刪除"><header class="dialog-header"><div><p class="eyebrow">DELETE / DEACTIVATE</p><h2>處理所選部門？</h2></div><button class="icon-button" type="button" @click="deleteOpen = false">×</button></header><p class="dialog-copy">對象：{{ deleteTargets.map(row => row.departmentNo).join('、') }}。啟用資料會轉為停用；未凍結或停用資料會模擬刪除。簽核中的資料會拒絕處理。</p><footer class="dialog-actions"><button class="button quiet" type="button" @click="deleteOpen = false">取消</button><button class="button danger" type="button" @click="deleteSelected">確認處理</button></footer></section></div>

    <div v-if="workTimeOpen && workTimeRow" class="modal-backdrop" @click.self="workTimeOpen = false"><section class="dialog" role="dialog" aria-modal="true" aria-label="工作時間"><header class="dialog-header"><div><p class="eyebrow">WORK TIME ENTRY</p><h2>{{ workTimeRow.departmentNo }} 工作時間</h2></div><button class="icon-button" type="button" @click="workTimeOpen = false">×</button></header><p class="dialog-copy">原 Form 僅透過 ObjectFileHandler 開啟 UR_WorkTime（objType=1、objNo=DepartmentNo）。工作時間明細不屬 UR201，本頁不載入或修改班別時段。</p><footer class="dialog-actions"><button class="button primary" type="button" @click="workTimeOpen = false">返回部門資料</button></footer></section></div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </main>
</template>

<style scoped>
.department-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f4f7fb;color:#172b4d}.page-header,.dialog-header{display:flex;align-items:center;justify-content:space-between;gap:16px}.page-header{margin-bottom:18px}.eyebrow{margin:0 0 5px;color:#6b7d92;font-size:10px;font-weight:800;letter-spacing:.12em}.page-header h1{margin:0;font-size:25px}.page-header h1 span{margin-left:8px;color:#70839b;font-size:13px}.subtitle{margin:6px 0 0;color:#63758b;font-size:13px}.button,.icon-button{border:1px solid #d5deea;border-radius:7px;background:#fff;color:#334b66;padding:9px 13px;font:inherit;font-size:12px;font-weight:700;cursor:pointer}.button:hover:not(:disabled){border-color:#94afd0;background:#f7faff}.button:disabled{cursor:not-allowed;opacity:.45}.button.primary{border-color:#2768ad;background:#2768ad;color:#fff}.button.primary:hover:not(:disabled){background:#1e558f}.button.quiet{background:#edf1f6}.button.danger-outline{border-color:#edc7c4;color:#a9443d}.button.danger{border-color:#b63d37;background:#b63d37;color:#fff}.dev-banner{display:flex;align-items:center;gap:12px;margin-bottom:16px;padding:11px 14px;border:1px solid #f0d08b;border-radius:9px;background:#fff8e7;color:#765a20;font-size:12px}.dev-banner strong{white-space:nowrap}.state-tabs{display:flex;gap:7px;margin-bottom:12px;border-bottom:1px solid #dce4ee}.state-tabs button{border:0;border-bottom:2px solid transparent;background:transparent;padding:10px 13px;color:#60738b;font:inherit;font-size:12px;font-weight:700;cursor:pointer}.state-tabs button.active{border-bottom-color:#2e70b5;color:#215d9b}.state-tabs span{display:inline-block;min-width:19px;margin-left:5px;border-radius:10px;background:#edf2f8;padding:2px 5px;text-align:center;font-size:10px}.filter-card,.toolbar,.grid-card{border:1px solid #e0e7f0;border-radius:10px;background:#fff;box-shadow:0 4px 14px #263b5708}.filter-card{display:flex;align-items:center;gap:9px;margin-bottom:12px;padding:13px 15px}.filter-card label{color:#546a83;font-size:12px;font-weight:700}.filter-card input{width:min(290px,38vw);border:1px solid #cdd7e3;border-radius:7px;padding:9px 11px;font:inherit;font-size:12px}.result-count{margin-left:auto;color:#77879a;font-size:11px}.toolbar{display:flex;align-items:center;gap:7px;margin-bottom:12px;padding:10px}.toolbar-hint{margin-left:auto;color:#74859a;font-size:11px}.grid-scroll{max-height:calc(100vh - 440px);min-height:220px;overflow:auto}table{width:100%;min-width:1430px;border-collapse:collapse;font-size:11px}th{position:sticky;top:0;z-index:1;background:#f2f5f9;color:#566b83;text-align:left;font-size:10px;white-space:nowrap}th,td{border-bottom:1px solid #e9edf3;padding:10px 9px}tbody tr{cursor:pointer}tbody tr:hover,tbody tr.chosen{background:#f2f7ff}.check-col{width:32px;text-align:center}.code-cell{color:#2c5e95;font-weight:800}.description-cell{max-width:180px;white-space:normal}.state-badge{display:inline-block;border-radius:12px;padding:4px 8px;font-size:10px;font-weight:800;white-space:nowrap}.state-0{background:#fff2d7;color:#8d6516}.state-1{background:#e9e3ff;color:#6145a5}.state-2{background:#e3f5e9;color:#287144}.state-minus1{background:#edf0f4;color:#68778a}.empty-state{height:120px;text-align:center;color:#8290a1}.grid-note{margin:0;padding:10px 12px;color:#7a899b;font-size:10px}.page-message{min-height:18px;margin:12px 0;padding:10px 12px;border-radius:7px;font-size:11px;line-height:1.5}.page-message.info{background:#edf3fa;color:#536a83}.page-message.success{background:#e9f6ed;color:#287144}.page-message.error{background:#fff0ee;color:#a63f35}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;overflow:auto;padding:20px;background:#13243a77}.dialog{width:min(570px,96vw);max-height:94vh;overflow:auto;border-radius:12px;background:#fff;padding:22px;box-shadow:0 18px 60px #0b1d3440}.large-dialog{width:min(760px,96vw)}.dialog-header{margin-bottom:20px}.dialog-header h2{margin:0;font-size:19px}.icon-button{border:0;background:#f0f3f7;padding:5px 11px;font-size:21px}.form-grid{display:grid;grid-template-columns:1fr 1fr;gap:14px}.form-grid>label{display:grid;gap:6px;color:#4b6078;font-size:12px;font-weight:700}.form-grid input:not([type=radio]),.form-grid textarea{width:100%;box-sizing:border-box;border:1px solid #cdd7e3;border-radius:7px;padding:10px 11px;color:#1b3048;font:inherit;font-size:12px}.form-grid input:focus,.form-grid textarea:focus{outline:2px solid #4d88c555;border-color:#4d88c5}.form-grid input:read-only,.form-grid input:disabled{background:#f1f4f8;color:#718197}.form-grid em{color:#bf4b42;font-style:normal}.wide-field{grid-column:1/-1}fieldset.wide-field{display:flex;align-items:center;gap:17px;border:1px solid #e0e6ee;border-radius:8px;padding:12px}.wide-field legend{padding:0 5px;color:#536980;font-size:11px;font-weight:700}.radio-label{display:flex;align-items:center;gap:5px;color:#52677f;font-size:12px}.quantity-label{display:flex;align-items:center;gap:8px;margin-left:auto;color:#52677f;font-size:11px}.quantity-label input{width:88px!important}.stamp-note,.form-hint,.apply-warning,.form-error{margin:0;color:#78889a;font-size:11px;line-height:1.5}.apply-warning{border-radius:7px;background:#fff7e4;padding:9px 11px;color:#806326}.form-error{border-radius:7px;background:#fff0ee;padding:9px 11px;color:#a63f35}.dialog-actions{display:flex;justify-content:flex-end;gap:8px;margin-top:20px}.dialog-copy{margin:0;color:#596f87;font-size:13px;line-height:1.7}@media(max-width:760px){.department-page{padding:17px}.filter-card{flex-wrap:wrap}.filter-card input{flex:1}.toolbar{flex-wrap:wrap}.toolbar-hint{width:100%;margin:3px 0 0}.form-grid{grid-template-columns:1fr}.wide-field{grid-column:auto}.grid-scroll{max-height:55vh}.state-tabs{overflow:auto}.state-tabs button{white-space:nowrap}}
</style>
