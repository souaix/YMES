<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type TransferMode = 'rate' | 'function'
type UnitRecord = {
  unitNo: string; unitType: string; systemUnit: string; transferRate: number
  transferFunction: string; description: string; issueState: IssueState
  creator: string; createDate: string; reviser: string; reviseDate: string
  dataStamp: number; fixtureApprovalRoute: boolean
}
type UnitForm = {
  unitNo: string; unitType: string; systemUnit: string; transferRate: string
  transferFunction: string; description: string; transferMode: TransferMode
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const statusOptions: Array<{ value: IssueState; label: string }> = [
  { value: 0, label: 'Unfrozen' }, { value: 1, label: 'Pending' }, { value: 2, label: 'Active' }, { value: -1, label: 'Unused' },
]
const statusNames: Record<IssueState, string> = { 0: 'Unfrozen', 1: 'Pending', 2: 'Active', '-1': 'Unused' }
const transferFunctions = ['FunUT_DEMO_SCALE', 'FunUT_DEMO_ROUND', 'FunUTC_DEMO_CUSTOM']
const nowLabel = () => new Date().toLocaleString('zh-TW', { hour12: false })
const seedDate = '2026-12-02'
const units = ref<UnitRecord[]>([
  { unitNo: 'U-DEMO-BASE', unitType: 'DEMO_WEIGHT', systemUnit: 'U-DEMO-BASE', transferRate: 1, transferFunction: '', description: '合成基準單位', issueState: 2, creator: 'DEV01', createDate: seedDate + ' 08:30', reviser: 'DEV01', reviseDate: seedDate + ' 08:30', dataStamp: 3, fixtureApprovalRoute: false },
  { unitNo: 'U-DEMO-PART', unitType: 'DEMO_WEIGHT', systemUnit: 'U-DEMO-BASE', transferRate: 0.5, transferFunction: '', description: '合成比例轉換', issueState: 2, creator: 'DEV01', createDate: seedDate + ' 08:40', reviser: 'DEV02', reviseDate: seedDate + ' 09:05', dataStamp: 4, fixtureApprovalRoute: false },
  { unitNo: 'U-DEMO-CUSTOM', unitType: 'DEMO_WEIGHT', systemUnit: 'U-DEMO-BASE', transferRate: 0, transferFunction: 'FunUTC_DEMO_CUSTOM', description: '合成函式轉換', issueState: 0, creator: 'DEV02', createDate: seedDate + ' 09:10', reviser: 'DEV02', reviseDate: seedDate + ' 09:10', dataStamp: 1, fixtureApprovalRoute: true },
  { unitNo: 'U-DEMO-LENGTH', unitType: 'DEMO_LENGTH', systemUnit: 'U-DEMO-LENGTH', transferRate: 1, transferFunction: '', description: '合成長度基準', issueState: 0, creator: 'DEV03', createDate: seedDate + ' 09:20', reviser: 'DEV03', reviseDate: seedDate + ' 09:20', dataStamp: 1, fixtureApprovalRoute: false },
  { unitNo: 'U-DEMO-QUEUE', unitType: 'DEMO_LENGTH', systemUnit: 'U-DEMO-LENGTH', transferRate: 100, transferFunction: '', description: '簽核流程示意', issueState: 1, creator: 'DEV04', createDate: seedDate + ' 09:30', reviser: 'DEV04', reviseDate: seedDate + ' 09:35', dataStamp: 2, fixtureApprovalRoute: true },
  { unitNo: 'U-DEMO-OLD', unitType: 'DEMO_COUNT', systemUnit: 'U-DEMO-OLD', transferRate: 1, transferFunction: '', description: '合成未使用單位', issueState: -1, creator: 'DEV01', createDate: seedDate + ' 07:50', reviser: 'DEV02', reviseDate: seedDate + ' 08:00', dataStamp: 2, fixtureApprovalRoute: false },
])
const stateFilter = ref<IssueState>(0)
const searchUnitNo = ref('')
const selectedNos = ref<string[]>([])
const selectedNo = ref('')
const notice = ref('僅載入合成 DEV 資料；所有 CRUD、狀態變更與簽核均在本頁模擬。')
const audit = ref<string[]>(['DEV fixture 載入；單位轉換函式名稱為合成資料，未執行函式。'])
const formOpen = ref(false)
const confirmAction = ref<'delete' | 'approve' | null>(null)
const confirmTargets = ref<UnitRecord[]>([])
const formMode = ref<'add' | 'edit' | 'copy'>('add')
const editingNo = ref('')
const sourceNo = ref('')
const sourceSnapshot = ref('')
const formError = ref('')
const form = reactive<UnitForm>({ unitNo: '', unitType: '', systemUnit: '', transferRate: '1', transferFunction: '', description: '', transferMode: 'rate' })

const visibleUnits = computed(() => units.value.filter((row) => row.issueState === stateFilter.value && row.unitNo.toLowerCase().includes(searchUnitNo.value.trim().toLowerCase())))
const selectedRows = computed(() => visibleUnits.value.filter((row) => selectedNos.value.includes(row.unitNo)))
const selectedRow = computed(() => selectedRows.value.length === 1 ? selectedRows.value[0] : undefined)
const canEdit = computed(() => selectedRows.value.length === 1 && selectedRows.value[0].issueState === 0)
const canCopy = computed(() => selectedRows.value.length === 1)
const canApprove = computed(() => selectedRows.value.length > 0 && selectedRows.value.every((row) => row.issueState === 0))
const typeOptions = computed(() => Array.from(new Set(units.value.filter((row) => row.issueState === 2).map((row) => row.unitType))).sort())
const systemUnitOptions = computed(() => Array.from(new Set([
  ...units.value.filter((row) => row.issueState === 2).map((row) => row.unitNo),
  form.unitNo.trim(),
].filter(Boolean))))
const stateCounts = computed(() => Object.fromEntries(statusOptions.map((status) => [status.value, units.value.filter((row) => row.issueState === status.value).length])) as Record<IssueState, number>)

function stateLabel(state: IssueState): string { return statusNames[state] }

function onRowSelection(unitNo: string, event: Event): void {
  if (formOpen.value || confirmAction.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedNos.value = target.checked
    ? [...new Set([...selectedNos.value, unitNo])]
    : selectedNos.value.filter((value) => value !== unitNo)
  selectedNo.value = selectedNos.value.length === 1 ? selectedNos.value[0]! : ''
}

function onSelectAll(event: Event): void {
  if (formOpen.value || confirmAction.value) return
  const target = event.target
  if (target instanceof HTMLInputElement) {
    selectedNos.value = target.checked ? visibleUnits.value.map((row) => row.unitNo) : []
    selectedNo.value = selectedNos.value.length === 1 ? selectedNos.value[0]! : ''
  }
}

function selectRow(row: UnitRecord): void {
  if (formOpen.value || confirmAction.value) return
  selectedNos.value = [row.unitNo]; selectedNo.value = row.unitNo
}

function openForm(mode: 'add' | 'edit' | 'copy', row?: UnitRecord): void {
  if (!usesDevelopmentPreview.value || formOpen.value || confirmAction.value) return
  if (mode !== 'add' && (!row || selectedRows.value.length !== 1 || selectedRow.value?.unitNo !== row.unitNo)) return
  if (mode === 'edit' && (!row || row.issueState !== 0)) {
    notice.value = '僅 Unfrozen 單位可修改。'
    return
  }
  formMode.value = mode
  editingNo.value = mode === 'edit' && row ? row.unitNo : ''
  sourceNo.value = mode !== 'add' && row ? row.unitNo : ''
  sourceSnapshot.value = mode !== 'add' && row ? JSON.stringify(row) : ''
  formError.value = ''
  if (row && mode !== 'add') {
    Object.assign(form, {
      unitNo: mode === 'copy' ? '' : row.unitNo, unitType: row.unitType, systemUnit: row.systemUnit,
      transferRate: String(row.transferRate), transferFunction: row.transferFunction,
      description: row.description, transferMode: row.transferFunction ? 'function' : 'rate',
    })
  } else {
    Object.assign(form, { unitNo: '', unitType: '', systemUnit: '', transferRate: '1', transferFunction: '', description: '', transferMode: 'rate' })
  }
  formOpen.value = true
}

function chooseTransferMode(mode: TransferMode): void {
  form.transferMode = mode
  if (mode === 'function') {
    form.transferRate = '0'
  } else {
    form.transferFunction = ''
    if (!form.transferRate || Number(form.transferRate) <= 0) form.transferRate = '1'
  }
}

function validateForm(): string {
  const unitNo = form.unitNo.trim()
  const unitType = form.unitType.trim()
  const systemUnit = form.systemUnit.trim()
  if (!unitNo) return 'Unit No 必填。'
  if (!unitType) return 'Unit Type 必填。'
  if (!systemUnit) return 'System Unit 必填。'
  if (formMode.value !== 'edit' && units.value.some((row) => row.unitNo.toLowerCase() === unitNo.toLowerCase())) return 'Unit No 已存在。'
  if (form.transferMode === 'rate') {
    const rate = Number(form.transferRate)
    if (!form.transferRate.trim() || !Number.isFinite(rate) || rate <= 0) return 'Transfer Rate 必須是大於 0 的數值。'
    if (rate >= 100000000) return 'Transfer Rate 必須小於 100000000。'
    if (unitNo.toLowerCase() === systemUnit.toLowerCase() && rate !== 1) return 'Unit No 等於 System Unit 時，Transfer Rate 必須為 1。'
  } else {
    if (unitNo.toLowerCase() === systemUnit.toLowerCase()) return 'Unit No 等於 System Unit 時必須使用 Transfer Rate 1。'
    if (!form.transferFunction) return 'Transfer Function 必填。'
  }
  if (units.value.some((row) => row.unitType.toLowerCase() === unitType.toLowerCase() && row.unitNo !== editingNo.value && row.systemUnit.toLowerCase() !== systemUnit.toLowerCase())) {
    return '同一 Unit Type 必須使用相同的 System Unit。'
  }
  return ''
}

function persistForm(closeAfterSave: boolean): void {
  if (!usesDevelopmentPreview.value || !formOpen.value || confirmAction.value) return
  if (formMode.value !== 'add') {
    const source = selectedRow.value
    if (!source || source.unitNo !== sourceNo.value || JSON.stringify(source) !== sourceSnapshot.value) {
      formOpen.value = false; notice.value = '來源或選取已變更，請重新選取。'; return
    }
  }
  if (formMode.value === 'edit' && form.unitNo.trim() !== editingNo.value) { formError.value = '修改時不可變更 Unit No。'; return }
  formError.value = validateForm()
  if (formError.value) return
  const timestamp = nowLabel()
  const existing = units.value.find((row) => row.unitNo === editingNo.value)
  const newRow: UnitRecord = {
    unitNo: form.unitNo.trim(), unitType: form.unitType.trim(), systemUnit: form.systemUnit.trim(),
    transferRate: form.transferMode === 'rate' ? Number(form.transferRate) : 0,
    transferFunction: form.transferMode === 'function' ? form.transferFunction : '',
    description: form.description.trim(), issueState: existing?.issueState ?? 0,
    creator: existing?.creator ?? 'DEV01', createDate: existing?.createDate ?? timestamp,
    reviser: 'DEV01', reviseDate: timestamp, dataStamp: (existing?.dataStamp ?? 0) + 1,
    fixtureApprovalRoute: existing?.fixtureApprovalRoute ?? false,
  }
  if (existing) {
    const index = units.value.findIndex((row) => row.unitNo === existing.unitNo)
    units.value.splice(index, 1, newRow)
  } else {
    units.value.push(newRow)
    editingNo.value = newRow.unitNo
    formMode.value = 'edit'
  }
  selectedNo.value = newRow.unitNo
  selectedNos.value = [newRow.unitNo]
  audit.value.unshift(timestamp + ' · ' + (existing ? '修改' : '新增') + ' ' + newRow.unitNo + ' · DataStamp ' + newRow.dataStamp + ' · DEV 模擬')
  notice.value = '已在本頁模擬儲存 ' + newRow.unitNo + '；沒有呼叫 wsSYS 或執行轉換函式。'
  formError.value = ''
  if (!visibleUnits.value.some((row) => row.unitNo === newRow.unitNo)) {
    selectedNo.value = ''; selectedNos.value = []; formOpen.value = false
    notice.value = '已在 DEV 保存；此單位不符合目前篩選。'; return
  }
  sourceNo.value = newRow.unitNo; sourceSnapshot.value = JSON.stringify(newRow)
  if (closeAfterSave) formOpen.value = false
}

function requestConfirmation(action: 'delete' | 'approve'): void {
  if (!usesDevelopmentPreview.value || formOpen.value || confirmAction.value || !selectedRows.value.length) return
  if (action === 'approve' && !canApprove.value) return
  confirmTargets.value = selectedRows.value.map((row) => ({ ...row })); confirmAction.value = action
}

function runConfirmation(): void {
  if (!usesDevelopmentPreview.value || !confirmAction.value || formOpen.value) return
  const action = confirmAction.value; const targets = confirmTargets.value
  const same = targets.length === selectedRows.value.length && targets.every((snapshot) => selectedRows.value.some((row) => JSON.stringify(row) === JSON.stringify(snapshot)))
  confirmAction.value = null; confirmTargets.value = []
  if (!same) { notice.value = '選取或單位資料已變更，請重新確認。'; return }
  if (action === 'delete') deleteSelected(targets); else approveSelected(targets)
}

function deleteSelected(targets: UnitRecord[]): void {
  let changed = 0
  let blocked = ''
  for (const snapshot of targets) {
    const row = units.value.find((item) => item.unitNo === snapshot.unitNo)
    if (!row) { blocked = snapshot.unitNo + ' 已不存在。'; break }
    if (row.issueState === 0 || row.issueState === -1) {
      units.value = units.value.filter((item) => item.unitNo !== row.unitNo)
      audit.value.unshift(nowLabel() + ' · 實體刪除合成單位 ' + row.unitNo)
      changed += 1
    } else if (row.issueState === 2) {
      row.issueState = -1
      row.dataStamp += 1
      row.reviser = 'DEV01'
      row.reviseDate = nowLabel()
      audit.value.unshift(nowLabel() + ' · Active 單位退役 ' + row.unitNo + ' → Unused')
      changed += 1
    } else {
      blocked = row.unitNo + ' 為 Pending；舊表單不允許刪除。'
      break
    }
  }
  selectedNos.value = []
  selectedNo.value = ''
  notice.value = blocked ? '已處理 ' + changed + ' 筆後停止：' + blocked : '已在本頁模擬處理 ' + changed + ' 筆刪除。'
}

function approveSelected(targets: UnitRecord[]): void {
  let stopped = false
  for (const snapshot of targets) {
    const row = units.value.find((item) => item.unitNo === snapshot.unitNo)
    if (!row || row.issueState !== 0) { stopped = true; break }
    row.issueState = row.fixtureApprovalRoute ? 1 : 2
    row.dataStamp += 1
    row.reviser = 'DEV01'
    row.reviseDate = nowLabel()
    audit.value.unshift(nowLabel() + ' · ' + (row.fixtureApprovalRoute ? '送簽 Pending' : '直接核准 Active') + ' ' + row.unitNo)
  }
  notice.value = stopped ? '單位狀態已變更，已停止後續核准。' : '已依合成簽核路徑模擬核准；不建立簽核工作、不寄送通知。'
  selectedNos.value = []
  selectedNo.value = ''
}
const seedUnits = units.value.map((row) => ({ ...row }))
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  formOpen.value = false; confirmAction.value = null; confirmTargets.value = []; units.value = seedUnits.map((row) => ({ ...row })); stateFilter.value = 0; searchUnitNo.value = ''; selectedNos.value = []; selectedNo.value = ''
  notice.value = '僅載入合成 DEV 資料；所有 CRUD、狀態變更與簽核均在本頁模擬。'; audit.value = ['DEV fixture 載入；單位轉換函式名稱為合成資料，未執行函式。']
  formMode.value = 'add'; editingNo.value = ''; sourceNo.value = ''; sourceSnapshot.value = ''; formError.value = ''; Object.assign(form, { unitNo: '', unitType: '', systemUnit: '', transferRate: '1', transferFunction: '', description: '', transferMode: 'rate' })
}, { flush: 'sync' })
watch(visibleUnits, (visible) => {
  const valid = new Set(visible.map((row) => row.unitNo))
  selectedNos.value = selectedNos.value.filter((no) => valid.has(no))
  selectedNo.value = selectedNos.value.length === 1 ? selectedNos.value[0]! : ''
}, { flush: 'sync' })
</script>

<template>
  <div class="unit-basis-page">
    <template v-if="usesDevelopmentPreview">
    <div :inert="formOpen || confirmAction !== null">
    <header class="page-header">
      <div><div class="breadcrumb">SYSTEM / SETTINGS / SS204</div><div class="title-row"><div class="title-mark">⚖</div><div><h1>單位設定</h1><p>Unit Basis · 單位類型、基準單位與轉換方式</p></div></div></div>
      <button class="icon-close" type="button" aria-label="關閉" @click="emit('close')">×</button>
    </header>
    <div class="dev-banner"><b>DEV 假資料</b><span>清單、Unit Type、Transfer Function 名稱與簽核路徑均為合成資料。本頁不連資料庫、不呼叫 Service，也不執行反射取得的轉換函式。</span></div>

    <section class="summary-grid">
      <button v-for="status in statusOptions" :key="status.value" type="button" class="summary-card" :class="{ active: stateFilter === status.value }" @click="stateFilter = status.value; selectedNos = []">
        <span>{{ status.label }}</span><b>{{ stateCounts[status.value] ?? 0 }}</b><small>{{ status.value === 0 ? '可編輯／可送簽' : status.value === 1 ? '簽核中' : status.value === 2 ? '使用中' : '已退役' }}</small>
      </button>
    </section>

    <section class="card toolbar-card">
      <div class="toolbar"><div class="search-wrap"><span>⌕</span><input v-model="searchUnitNo" placeholder="搜尋 Unit No" aria-label="搜尋 Unit No"></div><div class="toolbar-actions">
        <button class="primary-button" type="button" @click="openForm('add')">＋ 新增</button>
        <button class="secondary-button" type="button" :disabled="!canEdit" @click="openForm('edit', selectedRows[0])">修改</button>
        <button class="secondary-button" type="button" :disabled="!canCopy" @click="openForm('copy', selectedRows[0])">複製</button>
        <button class="secondary-button" type="button" :disabled="selectedRows.length === 0" @click="requestConfirmation('delete')">刪除／退役</button>
        <button class="secondary-button approve-button" type="button" :disabled="!canApprove" @click="requestConfirmation('approve')">核准</button>
      </div></div>
      <div class="selection-note">{{ stateFilter === 0 ? 'Unfrozen：可修改、複製、刪除或送簽' : stateFilter === 2 ? 'Active：不可修改；刪除會轉為 Unused' : stateFilter === 1 ? 'Pending：不可修改、刪除或核准' : 'Unused：可複製或實體刪除' }}<span>{{ visibleUnits.length }} 筆 · 已選 {{ selectedNos.length }} 筆</span></div>
    </section>

    <section class="card table-card">
      <div class="table-scroll"><table><thead><tr><th class="check-col"><input type="checkbox" :checked="visibleUnits.length > 0 && visibleUnits.every((row) => selectedNos.includes(row.unitNo))" aria-label="全選目前清單" @change="onSelectAll"></th><th>Unit No</th><th>Unit Type</th><th>System Unit</th><th class="numeric">Transfer Rate</th><th>Transfer Function</th><th>Description</th><th>狀態</th><th>修改者</th><th>修改時間</th></tr></thead><tbody>
        <tr v-for="row in visibleUnits" :key="row.unitNo" :class="{ selected: selectedNo === row.unitNo }" @click="selectRow(row)">
          <td class="check-col"><input type="checkbox" :checked="selectedNos.includes(row.unitNo)" :aria-label="'選取 ' + row.unitNo" @click.stop @change="onRowSelection(row.unitNo, $event)"></td>
          <td class="unit-code">{{ row.unitNo }}</td><td><span class="type-pill">{{ row.unitType }}</span></td><td>{{ row.systemUnit }}</td><td class="numeric">{{ row.transferRate }}</td><td class="function-code">{{ row.transferFunction || '—' }}</td><td class="description-cell">{{ row.description || '—' }}</td><td><span class="state-pill" :class="'state-' + row.issueState">{{ stateLabel(row.issueState) }}</span></td><td>{{ row.reviser || row.creator }}</td><td>{{ row.reviseDate || row.createDate }}</td>
        </tr>
        <tr v-if="visibleUnits.length === 0"><td colspan="10" class="empty-row">沒有符合狀態與 Unit No 搜尋條件的資料。</td></tr>
      </tbody></table></div>
      <footer class="table-footer"><span>DataStamp 隱藏於舊清單欄位，供修改／狀態更新使用。</span><span>唯一鍵：Unit No（忽略大小寫查詢）</span></footer>
    </section>

    <section class="bottom-grid">
      <article class="card detail-card"><div class="section-heading"><div><span class="eyebrow">UNIT DETAIL</span><h2>選取單位摘要</h2></div><span v-if="selectedRow" class="state-pill" :class="'state-' + selectedRow.issueState">{{ stateLabel(selectedRow.issueState) }}</span></div>
        <div v-if="selectedRow" class="detail-grid"><div><small>Unit No</small><b>{{ selectedRow.unitNo }}</b></div><div><small>Unit Type</small><b>{{ selectedRow.unitType }}</b></div><div><small>System Unit</small><b>{{ selectedRow.systemUnit }}</b></div><div><small>Transfer Rate</small><b>{{ selectedRow.transferRate }}</b></div><div class="wide-detail"><small>Transfer Function</small><b>{{ selectedRow.transferFunction || '未設定（倍率模式）' }}</b></div><div class="wide-detail"><small>建立／修改</small><b>{{ selectedRow.creator }} · {{ selectedRow.createDate }}　→　{{ selectedRow.reviser }} · {{ selectedRow.reviseDate }}</b></div></div>
        <p v-else class="muted">從清單選取單位以檢視詳細資料。</p>
      </article>
      <article class="card audit-card"><div class="section-heading"><div><span class="eyebrow">LOCAL SIMULATION</span><h2>DEV 操作紀錄</h2></div><span class="tag">NO SERVICE</span></div><p>{{ notice }}</p><ul><li v-for="(entry, index) in audit.slice(0, 5)" :key="entry + index">{{ entry }}</li></ul></article>
    </section>
    </div>

    <div v-if="formOpen" class="modal-backdrop" @click.self="formOpen = false">
      <section class="dialog form-dialog" role="dialog" aria-modal="true" aria-label="單位定義">
        <header class="dialog-header"><div><span class="eyebrow">UNIT DEFINITION</span><h2>{{ formMode === 'add' ? '新增' : formMode === 'edit' ? '修改' : '複製' }}單位</h2><p>新資料以 Unfrozen 建立；Edit 僅開放 Unfrozen。</p></div><button class="icon-close" type="button" aria-label="關閉" @click="formOpen = false">×</button></header>
        <div class="form-grid">
          <label class="field"><span>Unit No <em>*</em></span><input v-model="form.unitNo" :readonly="formMode === 'edit'" placeholder="輸入單位代碼" @blur="formMode !== 'edit' && (form.unitNo = form.unitNo.toLowerCase())"></label>
          <label class="field"><span>Unit Type <em>*</em></span><input v-model="form.unitType" list="unit-type-options" placeholder="輸入或選擇類型"><datalist id="unit-type-options"><option v-for="option in typeOptions" :key="option" :value="option"></option></datalist><small>「取得 Unit Type」來源為 Active 單位的 Distinct UnitType。</small></label>
          <label class="field"><span>System Unit <em>*</em></span><input v-model="form.systemUnit" list="system-unit-options" placeholder="輸入或選擇基準單位"><datalist id="system-unit-options"><option v-for="option in systemUnitOptions" :key="option" :value="option"></option></datalist><small>「取得 SYS Unit」舊畫面只從 Active 單位清單挑選。</small></label>
          <fieldset class="full-field transfer-mode"><legend>轉換方式</legend><label><input type="radio" name="transfer-mode" :checked="form.transferMode === 'rate'" @change="chooseTransferMode('rate')"> Transfer Rate</label><label><input type="radio" name="transfer-mode" :checked="form.transferMode === 'function'" @change="chooseTransferMode('function')"> Transfer Function</label></fieldset>
          <label class="field"><span>Transfer Rate <em v-if="form.transferMode === 'rate'">*</em></span><input v-model="form.transferRate" type="text" inputmode="decimal" maxlength="13" :disabled="form.transferMode === 'function'" placeholder="大於 0 且小於 100000000"><small>使用函式模式時舊表單將此值設為 0。</small></label>
          <label class="field"><span>Transfer Function <em v-if="form.transferMode === 'function'">*</em></span><select v-model="form.transferFunction" :disabled="form.transferMode === 'rate'"><option value="">請選擇</option><option v-for="name in transferFunctions" :key="name" :value="name">{{ name }}</option></select><small>僅顯示合成函式名稱；不執行、不載入程式組件。</small></label>
          <label class="field full-field"><span>Description</span><textarea v-model="form.description" rows="3" placeholder="選填說明"></textarea></label>
        </div>
        <p class="form-rule">同一 Unit Type 的所有單位須共用相同 System Unit。若 Unit No = System Unit，來源表單要求 Transfer Rate = 1。</p>
        <p v-if="formError" class="error-banner" role="alert">{{ formError }}</p>
        <footer class="dialog-footer"><span class="muted">DataStamp：{{ units.find((row) => row.unitNo === editingNo)?.dataStamp ?? 0 }}</span><div class="actions"><button class="secondary-button" type="button" @click="formOpen = false">取消</button><button class="secondary-button" type="button" @click="persistForm(true)">確認</button><button class="primary-button" type="button" @click="persistForm(false)">套用</button></div></footer>
      </section>
    </div>
    <div v-if="confirmAction" class="modal-backdrop">
      <section class="dialog" role="dialog" aria-modal="true" :aria-label="confirmAction === 'delete' ? '確認刪除或退役' : '確認核准'">
        <header class="dialog-header"><h2>{{ confirmAction === 'delete' ? '確認刪除／退役' : '確認核准' }}</h2></header>
        <div class="form-grid"><p class="full-field">僅作用於以下可見的已選單位：</p><ul class="full-field"><li v-for="target in confirmTargets" :key="target.unitNo">{{ target.unitNo }} · {{ stateLabel(target.issueState) }}</li></ul></div>
        <footer class="dialog-footer"><span>依狀態逐筆處理。</span><div class="actions"><button class="secondary-button" type="button" @click="confirmAction = null; confirmTargets = []">取消</button><button class="primary-button" type="button" @click="runConfirmation">確認</button></div></footer>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </div>
</template>

<style scoped>
.unit-basis-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f4f6fa;color:#22324a;font-family:Inter,"Segoe UI","Noto Sans TC",sans-serif;font-size:12px}.page-header,.title-row,.toolbar,.toolbar-actions,.section-heading,.dialog-header,.dialog-footer,.actions{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-header{max-width:1380px;margin:0 auto 18px;align-items:flex-start}.breadcrumb,.eyebrow{color:#8592a5;font-size:9px;font-weight:800;letter-spacing:.13em}.title-row{justify-content:flex-start;margin-top:8px}.title-mark{display:grid;place-items:center;width:42px;height:42px;border-radius:12px;background:#eaf0fb;color:#3567ad;font-size:22px}.page-header h1{margin:0;font-size:22px;letter-spacing:-.03em}.page-header p{margin:4px 0 0;color:#7d8999;font-size:11px}.icon-close{display:grid;place-items:center;width:34px;height:34px;border:1px solid #e0e6ee;border-radius:9px;background:white;color:#66758a;font-size:23px;cursor:pointer}.dev-banner{display:flex;gap:10px;align-items:flex-start;max-width:1380px;margin:0 auto 14px;padding:11px 14px;border:1px solid #d3e3fa;border-radius:9px;background:#edf5ff;color:#526a87;font-size:10px;line-height:1.5}.dev-banner b{flex:none;color:#2f68b5}.summary-grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:10px;max-width:1380px;margin:0 auto 13px}.summary-card{display:grid;grid-template-columns:1fr auto;gap:3px 8px;padding:12px 14px;border:1px solid #e1e7ef;border-radius:9px;background:white;color:#68788d;text-align:left;cursor:pointer}.summary-card.active{border-color:#9ebbe4;background:#f5f9ff;box-shadow:0 0 0 2px #e5effc}.summary-card span{font-size:10px;font-weight:800}.summary-card b{grid-row:span 2;color:#2e5f9f;font-size:20px}.summary-card small{color:#929eac;font-size:9px}.card{min-width:0;border:1px solid #e2e7ef;border-radius:10px;background:white;box-shadow:0 3px 12px #26395508}.toolbar-card{max-width:1380px;margin:0 auto 12px;padding:13px 15px}.toolbar{flex-wrap:wrap}.search-wrap{display:flex;align-items:center;gap:7px;width:min(280px,100%);height:34px;padding:0 9px;border:1px solid #dce3ec;border-radius:7px;color:#8290a2}.search-wrap input{width:100%;border:0;outline:0;color:#2d405a;font-size:11px}.toolbar-actions{justify-content:flex-end;flex-wrap:wrap}.secondary-button,.primary-button{border:1px solid #d9e1ec;border-radius:7px;padding:8px 12px;background:white;color:#43546b;font-size:10px;font-weight:700;cursor:pointer}.primary-button{border-color:#316dc7;background:#316dc7;color:#fff}.secondary-button:disabled,.primary-button:disabled{opacity:.45;cursor:not-allowed}.approve-button{border-color:#c9dfd3;color:#3e8060}.selection-note{display:flex;justify-content:space-between;gap:12px;margin-top:11px;padding-top:10px;border-top:1px solid #edf0f4;color:#8190a2;font-size:9px}.table-card{max-width:1380px;margin:0 auto 14px;overflow:hidden}.table-scroll{overflow:auto}.table-scroll table{width:100%;border-collapse:collapse;white-space:nowrap}.table-scroll th{padding:11px 9px;background:#f7f9fb;color:#748297;text-align:left;font-size:9px;font-weight:800}.table-scroll td{padding:10px 9px;border-top:1px solid #edf0f4;color:#57697f;font-size:10px}.table-scroll tbody tr{cursor:pointer}.table-scroll tbody tr:hover,.table-scroll tbody tr.selected{background:#f4f8fe}.check-col{width:32px;text-align:center!important}.check-col input{accent-color:#3671c3}.unit-code{color:#2e5f9f!important;font-family:Consolas,monospace;font-weight:700}.type-pill{padding:4px 6px;border-radius:5px;background:#eef2f8;color:#667790;font:9px Consolas,monospace}.numeric{text-align:right!important;font-variant-numeric:tabular-nums}.function-code{color:#6d639e!important;font:9px Consolas,monospace}.description-cell{max-width:230px;overflow:hidden;text-overflow:ellipsis}.state-pill{display:inline-block;padding:4px 7px;border-radius:5px;font-size:9px;font-weight:800}.state-0{background:#fff4dd;color:#a97820}.state-1{background:#eee9fb;color:#7658a7}.state-2{background:#e7f4ec;color:#43805e}.state--1{background:#f0f2f5;color:#7d8999}.empty-row{text-align:center;color:#8794a4!important;padding:28px!important}.table-footer{display:flex;justify-content:space-between;gap:10px;padding:9px 13px;border-top:1px solid #edf0f4;color:#8a96a5;font-size:9px}.bottom-grid{display:grid;grid-template-columns:1fr 1fr;gap:13px;max-width:1380px;margin:0 auto}.detail-card,.audit-card{padding:15px 17px}.section-heading{align-items:flex-start;margin-bottom:12px}.section-heading h2{margin:3px 0 0;font-size:14px}.detail-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:13px}.detail-grid div{display:grid;gap:5px;min-width:0}.detail-grid small,.muted{color:#8a97a6;font-size:9px}.detail-grid b{overflow-wrap:anywhere;color:#43556d;font-size:10px}.wide-detail{grid-column:1/-1}.audit-card p{margin:0 0 10px;color:#738196;font-size:10px;line-height:1.5}.audit-card ul{display:grid;gap:7px;margin:0;padding:0;list-style:none}.audit-card li{padding-bottom:7px;border-bottom:1px solid #edf0f4;color:#738196;font-size:9px;line-height:1.5}.tag{padding:5px 8px;border-radius:5px;background:#f0f3f7;color:#768599;font-size:9px;font-weight:800;letter-spacing:.08em}.modal-backdrop{position:fixed;inset:0;z-index:7100;display:grid;place-items:center;padding:20px;background:#17233880;backdrop-filter:blur(2px)}.dialog{width:min(790px,100%);max-height:calc(100vh - 40px);overflow:auto;border:1px solid #dce3ec;border-radius:12px;background:white;box-shadow:0 20px 70px #101e3555}.dialog-header{align-items:flex-start;padding:17px 20px;border-bottom:1px solid #e9edf3}.dialog-header h2{margin:4px 0;font-size:16px}.dialog-header p{margin:0;color:#8490a1;font-size:10px}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:13px 15px;padding:17px 20px}.field{display:grid;gap:6px;color:#586a80;font-size:10px;font-weight:700}.field em{color:#ba5551;font-style:normal}.field input,.field select,.field textarea{width:100%;box-sizing:border-box;border:1px solid #dce3ec;border-radius:6px;padding:8px 9px;background:white;color:#2d405a;font:inherit;font-size:11px;outline:none}.field input,.field select{height:34px}.field input:focus,.field select:focus,.field textarea:focus{border-color:#7da5dd;box-shadow:0 0 0 2px #dfeafb}.field input:disabled{background:#f4f6f9;color:#a0aab7}.field input[readonly]{background:#f5f7fa}.field small{color:#8995a5;font-size:9px;font-weight:500}.full-field{grid-column:1/-1}.transfer-mode{display:flex;align-items:center;gap:17px;margin:0;padding:9px 12px;border:1px solid #dce3ec;border-radius:7px}.transfer-mode legend{padding:0 4px;color:#586a80;font-size:10px;font-weight:700}.transfer-mode label{display:flex;align-items:center;gap:6px;color:#596b81;font-size:10px}.transfer-mode input{accent-color:#3974c8}.form-rule{margin:0 20px 12px;padding:10px 12px;border-radius:7px;background:#f4f7fb;color:#687a91;font-size:9px;line-height:1.5}.error-banner{margin:0 20px 12px;padding:9px 11px;border:1px solid #f0d1ce;border-radius:7px;background:#fff4f2;color:#a5443e;font-size:10px}.dialog-footer{margin:0 20px 17px;padding-top:12px;border-top:1px solid #edf0f4}.actions{justify-content:flex-end}
@media(max-width:980px){.unit-basis-page{padding:18px 14px}.summary-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.bottom-grid{grid-template-columns:1fr}.toolbar{align-items:stretch}.toolbar-actions{justify-content:flex-start}}
@media(max-width:600px){.summary-grid{gap:7px}.summary-card{padding:10px}.form-grid,.detail-grid{grid-template-columns:1fr}.full-field,.wide-detail{grid-column:1}.dialog-footer{align-items:flex-start;flex-direction:column}.table-footer{align-items:flex-start;flex-direction:column}.selection-note{align-items:flex-start;flex-direction:column}}
</style>
