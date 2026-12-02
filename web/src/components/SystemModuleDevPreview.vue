<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type ModuleRow = {
  id: string
  moduleNo: string
  moduleOrder: number
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
}

type EditMode = 'add' | 'edit' | 'copy'

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
let nextModuleId = 0

// ModuleNo/ModuleOrder use the known navigation catalog; audit values are DEV-only.
const initialRows: ModuleRow[] = [
  ['ENT', '客戶資料'], ['EQP', '設備資料'], ['SMD', '區域資料'], ['MTL', '物料資料'],
  ['QC', '品質資料'], ['OP', '作業站資料'], ['PRS', '流程資料'], ['PRD', '產品資料'],
  ['OE', '工單管理'], ['WIP', '在製品管理'], ['EMS', '設備管理'], ['SPC', '品質管理'],
  ['INV', '庫存管理'], ['PM', '維修保養管理'], ['RPT', '報表管理'], ['IEW', '預警管理'],
  ['USR', '使用者管理'], ['SYS', '系統管理'], ['ISU', '簽核管理'], ['AUT', '自動執行'],
].map(([moduleNo], index) => ({
  id: `module-${moduleNo}`,
  moduleNo,
  moduleOrder: index + 1,
  creator: index % 2 === 0 ? 'DEVUSER' : 'MOCK01',
  createDate: `2026/11/${String((index % 27) + 1).padStart(2, '0')} 09:00:00`,
  reviser: index % 4 === 0 ? 'MOCK02' : '',
  reviseDate: index % 4 === 0 ? `2026/12/${String((index % 2) + 1).padStart(2, '0')} 10:30:00` : '',
  dataStamp: index % 4 === 0 ? 1 : 0,
}))

const rows = ref<ModuleRow[]>(initialRows.map(row => ({ ...row })))
const searchText = ref('')
const appliedSearchText = ref('')
const activeRowId = ref('')
const checkedRowIds = ref<string[]>([])
const editorOpen = ref(false)
const deleteDialogOpen = ref(false)
const editMode = ref<EditMode>('add')
const editingRowId = ref('')
const formError = ref('')
const notice = ref('顯示元件記憶體中的 DEV 合成目錄；離開頁面會還原。')
const form = reactive({ moduleNo: '', moduleOrder: 99 })

const visibleRows = computed(() => {
  const keyword = appliedSearchText.value
  return [...rows.value]
    .sort((left, right) => left.moduleOrder - right.moduleOrder || left.moduleNo.localeCompare(right.moduleNo))
    .filter(row => !keyword || row.moduleNo.toLocaleUpperCase().includes(keyword))
})
watch(appliedSearchText, () => {
  activeRowId.value = ''
  checkedRowIds.value = []
})

const activeRow = computed(() => rows.value.find(row => row.id === activeRowId.value))
const deleteTargets = computed(() => {
  const selected = rows.value.filter(row => checkedRowIds.value.includes(row.id))
  if (selected.length) return selected
  return activeRow.value ? [activeRow.value] : []
})
const editorTitle = computed(() => ({ add: '新增系統模組', edit: '修改系統模組', copy: '複製系統模組' })[editMode.value])

function selectRow(row: ModuleRow) {
  activeRowId.value = row.id
}

function runSearch() {
  appliedSearchText.value = searchText.value.trim().toLocaleUpperCase()
}

function toggleRow(rowId: string) {
  activeRowId.value = rowId
  checkedRowIds.value = checkedRowIds.value.includes(rowId)
    ? checkedRowIds.value.filter(id => id !== rowId)
    : [...checkedRowIds.value, rowId]
}

function openAdd() {
  editMode.value = 'add'
  editingRowId.value = ''
  form.moduleNo = ''
  form.moduleOrder = 99
  formError.value = ''
  editorOpen.value = true
}

function openEdit() {
  if (!activeRow.value) return
  editMode.value = 'edit'
  editingRowId.value = activeRow.value.id
  form.moduleNo = activeRow.value.moduleNo
  form.moduleOrder = activeRow.value.moduleOrder
  formError.value = ''
  editorOpen.value = true
}

function openCopy() {
  if (!activeRow.value) return
  editMode.value = 'copy'
  editingRowId.value = ''
  form.moduleNo = activeRow.value.moduleNo
  form.moduleOrder = activeRow.value.moduleOrder
  formError.value = '複製會沿用原編號；請先輸入新的 ModuleNo 再儲存。'
  editorOpen.value = true
}

function updateModuleNo(event: Event) {
  form.moduleNo = (event.target as HTMLInputElement).value.toLocaleUpperCase()
  formError.value = ''
}

function reorderAt(rowsToOrder: ModuleRow[], rowId: string, requestedOrder: number) {
  const targetIndex = Math.max(0, Math.min(rowsToOrder.length - 1, requestedOrder - 1))
  const currentIndex = rowsToOrder.findIndex(row => row.id === rowId)
  if (currentIndex < 0) return rowsToOrder
  const [moved] = rowsToOrder.splice(currentIndex, 1)
  rowsToOrder.splice(Math.min(targetIndex, rowsToOrder.length), 0, moved)
  return rowsToOrder.map((row, index) => ({ ...row, moduleOrder: index + 1 }))
}

function nowText() {
  const date = new Date()
  const two = (value: number) => String(value).padStart(2, '0')
  return `${date.getFullYear()}/${two(date.getMonth() + 1)}/${two(date.getDate())} ${two(date.getHours())}:${two(date.getMinutes())}:${two(date.getSeconds())}`
}

function save(closeAfterSave: boolean) {
  const moduleNo = form.moduleNo.trim().toLocaleUpperCase()
  const moduleOrder = Number(form.moduleOrder)
  if (!moduleNo) {
    formError.value = 'ModuleNo 為必填。'
    return
  }
  if (moduleNo.length > 10) {
    formError.value = 'ModuleNo 長度不可超過 10 個字元。'
    return
  }
  if (!Number.isInteger(moduleOrder) || moduleOrder < 1 || moduleOrder > 99999) {
    formError.value = 'ModuleOrder 請輸入 1–99999 的整數。'
    return
  }
  const duplicate = rows.value.some(row => row.moduleNo === moduleNo && row.id !== editingRowId.value)
  if (duplicate) {
    formError.value = `ModuleNo ${moduleNo} 已存在。`
    return
  }

  const timestamp = nowText()
  let updated = rows.value.map(row => ({ ...row }))
  if (editMode.value === 'edit') {
    updated = updated.map(row => row.id === editingRowId.value
      ? { ...row, moduleOrder, reviser: 'DEMO01', reviseDate: timestamp, dataStamp: row.dataStamp + 1 }
      : row)
  } else {
    const newRow: ModuleRow = {
      id: `module-dev-${Date.now()}-${++nextModuleId}`,
      moduleNo,
      moduleOrder,
      creator: 'DEMO01',
      createDate: timestamp,
      reviser: '',
      reviseDate: '',
      dataStamp: 0,
    }
    updated.push(newRow)
    activeRowId.value = newRow.id
    if (closeAfterSave) editingRowId.value = newRow.id
  }

  const movingId = editMode.value === 'edit'
    ? editingRowId.value
    : updated.find(row => row.id === activeRowId.value)?.id ?? updated[updated.length - 1].id
  rows.value = reorderAt(updated, movingId, moduleOrder)
  checkedRowIds.value = checkedRowIds.value.filter(id => rows.value.some(row => row.id === id))
  form.moduleNo = moduleNo
  formError.value = ''
  notice.value = `${moduleNo} 已在 DEV 合成資料中${editMode.value === 'edit' ? '更新' : '新增'}；ModuleOrder 已重新排序。`

  if (closeAfterSave) editorOpen.value = false
}

function requestDelete() {
  if (!deleteTargets.value.length) return
  deleteDialogOpen.value = true
}

function confirmDelete() {
  const targetIds = new Set(deleteTargets.value.map(row => row.id))
  const removedCount = targetIds.size
  rows.value = rows.value
    .filter(row => !targetIds.has(row.id))
    .sort((left, right) => left.moduleOrder - right.moduleOrder || left.moduleNo.localeCompare(right.moduleNo))
    .map((row, index) => ({ ...row, moduleOrder: index + 1 }))
  activeRowId.value = ''
  checkedRowIds.value = []
  deleteDialogOpen.value = false
  notice.value = `已在 DEV 合成資料中刪除 ${removedCount} 筆，並重新排列 ModuleOrder。`
}

function resetPreview() {
  rows.value = initialRows.map(row => ({ ...row }))
  searchText.value = ''
  appliedSearchText.value = ''
  activeRowId.value = ''
  checkedRowIds.value = []
  notice.value = '已還原 20 筆 DEV 合成模組。'
}
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  editorOpen.value = false; deleteDialogOpen.value = false; rows.value = initialRows.map((row) => ({ ...row })); nextModuleId = 0
  searchText.value = ''; appliedSearchText.value = ''; activeRowId.value = ''; checkedRowIds.value = []
  editMode.value = 'add'; editingRowId.value = ''; formError.value = ''; Object.assign(form, { moduleNo: '', moduleOrder: 99 })
  notice.value = '顯示元件記憶體中的 DEV 合成目錄；離開頁面會還原。'
}, { flush: 'sync' })
</script>

<template>
  <section class="system-module-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-heading">
      <div>
        <div class="eyebrow">SYS / SYS MODULE / SS101</div>
        <h1>系統模組</h1>
        <p>維護主選單第一層 ModuleNo 與顯示順序。</p>
      </div>
      <div class="heading-actions">
        <span class="dev-pill">DEV 合成資料</span>
        <button class="quiet-button" type="button" @click="emit('close')">關閉</button>
      </div>
    </header>

    <section class="catalog-card">
      <div class="toolbar">
        <form class="search-field" @submit.prevent="runSearch">
          <label for="module-search">ModuleNo 查詢</label>
          <div class="search-controls"><input id="module-search" v-model="searchText" class="text-input" type="search" maxlength="10" placeholder="輸入 ModuleNo"><button class="secondary-button" type="submit">查詢</button></div>
        </form>
        <div class="actions">
          <button class="primary-button" type="button" @click="openAdd">新增</button>
          <button class="secondary-button" type="button" :disabled="!activeRow" @click="openEdit">修改</button>
          <button class="secondary-button" type="button" :disabled="!activeRow" @click="openCopy">複製</button>
          <button class="danger-button" type="button" :disabled="!deleteTargets.length" @click="requestDelete">刪除 <span v-if="checkedRowIds.length">({{ checkedRowIds.length }})</span></button>
          <button class="quiet-button" type="button" @click="resetPreview">還原 DEV</button>
        </div>
      </div>

      <div class="table-meta">
        <span>共 {{ visibleRows.length }} 筆</span>
        <span>選取 {{ checkedRowIds.length }} 筆</span>
      </div>
      <div class="table-wrap">
        <table>
          <thead>
            <tr>
              <th class="check-col"><span class="sr-only">選取</span></th>
              <th>ModuleNo</th>
              <th>ModuleOrder</th>
              <th>Creator</th>
              <th>CreateDate</th>
              <th>Reviser</th>
              <th>ReviseDate</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="row in visibleRows" :key="row.id" :class="{ active: activeRowId === row.id }" @click="selectRow(row)">
              <td class="check-col"><input :checked="checkedRowIds.includes(row.id)" type="checkbox" :aria-label="`選取 ${row.moduleNo}`" @click.stop="toggleRow(row.id)"></td>
              <td class="mono">{{ row.moduleNo }}</td>
              <td class="order-cell">{{ row.moduleOrder }}</td>
              <td>{{ row.creator || '—' }}</td>
              <td>{{ row.createDate || '—' }}</td>
              <td>{{ row.reviser || '—' }}</td>
              <td>{{ row.reviseDate || '—' }}</td>
            </tr>
            <tr v-if="!visibleRows.length"><td colspan="7" class="empty-state">沒有符合的 ModuleNo。</td></tr>
          </tbody>
        </table>
      </div>
      <div class="feedback" role="status">{{ notice }}</div>
      <div class="scope-note"><b>來源範圍</b> ModuleNo／ModuleOrder 來源欄位是系統目錄；主選單中文名稱來自資源檔，不是 TBLSYSMODULE 欄位。所有變更只存在本頁記憶體。</div>
    </section>

    <div v-if="editorOpen" class="modal-backdrop" @click.self="editorOpen = false">
      <section class="dialog" role="dialog" aria-modal="true" aria-labelledby="module-dialog-title">
        <header class="dialog-heading">
          <div><span class="section-kicker">MODULE DATA</span><h2 id="module-dialog-title">{{ editorTitle }}</h2></div>
          <button class="icon-button" type="button" aria-label="關閉" @click="editorOpen = false">×</button>
        </header>
        <label class="field-label" for="module-no">ModuleNo <span class="required">*</span></label>
        <input id="module-no" :value="form.moduleNo" class="text-input" type="text" maxlength="10" :readonly="editMode === 'edit'" @input="updateModuleNo">
        <label class="field-label" for="module-order">ModuleOrder</label>
        <input id="module-order" v-model.number="form.moduleOrder" class="text-input" type="number" min="1" max="99999" step="1">
        <p v-if="formError" class="form-error" role="alert">{{ formError }}</p>
        <p v-else class="form-hint">儲存後系統會依指定順序將 ModuleOrder 重新排列為連續整數。</p>
        <footer class="dialog-actions">
          <button class="quiet-button" type="button" @click="editorOpen = false">取消</button>
          <button class="secondary-button" type="button" @click="save(false)">套用</button>
          <button class="primary-button" type="button" @click="save(true)">確認</button>
        </footer>
      </section>
    </div>

    <div v-if="deleteDialogOpen" class="modal-backdrop" @click.self="deleteDialogOpen = false">
      <section class="dialog confirm-dialog" role="dialog" aria-modal="true" aria-labelledby="delete-title">
        <span class="section-kicker">DELETE MODULE</span>
        <h2 id="delete-title">確認刪除 {{ deleteTargets.length }} 筆模組？</h2>
        <p>這只會移除 DEV 合成資料並重排順序；正式資料及關聯不會被觸碰。</p>
        <div class="target-list">{{ deleteTargets.map(row => row.moduleNo).join('、') }}</div>
        <footer class="dialog-actions">
          <button class="quiet-button" type="button" @click="deleteDialogOpen = false">取消</button>
          <button class="danger-button" type="button" @click="confirmDelete">確認刪除</button>
        </footer>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </section>
</template>

<style scoped>
.system-module-page { min-height: 100%; padding: 28px clamp(20px, 4vw, 54px) 40px; color: #25384c; background: #f4f7fb; }
.page-heading, .heading-actions, .toolbar, .actions, .dialog-heading, .dialog-actions { display: flex; align-items: center; justify-content: space-between; gap: 12px; }
.page-heading { margin-bottom: 20px; }
.eyebrow, .section-kicker { color: #5b748d; font-size: 11px; font-weight: 800; letter-spacing: .12em; }
h1, h2, p { margin: 0; }
h1 { margin-top: 7px; font-size: clamp(24px, 3vw, 32px); }
h2 { margin-top: 5px; font-size: 19px; }
.page-heading p { margin-top: 7px; color: #738396; }
.dev-pill { padding: 6px 10px; border-radius: 999px; color: #22664c; background: #e4f4eb; font-size: 12px; font-weight: 700; }
.quiet-button, .secondary-button, .primary-button, .danger-button, .icon-button { border: 1px solid #cbd6e2; border-radius: 8px; padding: 9px 13px; color: #36506a; background: white; font: inherit; cursor: pointer; white-space: nowrap; }
.primary-button { border-color: #22699f; color: white; background: #22699f; }
.danger-button { border-color: #edcfcd; color: #9d3834; background: #fff8f7; }
button:disabled { opacity: .48; cursor: default; }
.catalog-card { border: 1px solid #dce5ef; border-radius: 14px; padding: 20px 22px; background: white; box-shadow: 0 8px 24px #2132470a; }
.toolbar { align-items: flex-end; flex-wrap: wrap; }
.search-field { display: grid; gap: 7px; width: min(360px, 100%); }
.search-controls { display: flex; gap: 8px; }
.search-controls .text-input { flex: 1; width: 100px; }
.search-field label, .field-label { color: #536b82; font-size: 12px; font-weight: 700; }
.text-input { min-width: 0; border: 1px solid #cbd7e4; border-radius: 8px; padding: 10px 12px; color: #24394e; background: white; font: inherit; }
.text-input:focus { outline: 3px solid #dcecff; border-color: #6699ca; }
.text-input[readonly] { background: #f4f6f8; }
.actions { justify-content: flex-end; flex-wrap: wrap; }
.table-meta { display: flex; justify-content: space-between; margin: 20px 1px 8px; color: #8291a0; font-size: 12px; }
.table-wrap { overflow: auto; border: 1px solid #e0e8f0; border-radius: 10px; }
table { width: 100%; border-collapse: collapse; font-size: 13px; white-space: nowrap; }
th { padding: 12px 13px; color: #61768c; background: #f4f7fa; font-size: 11px; font-weight: 800; text-align: left; }
td { padding: 11px 13px; border-top: 1px solid #edf1f5; color: #536a81; }
tbody tr { cursor: pointer; }
tbody tr:hover { background: #f7fbff; }
tbody tr.active { background: #edf6ff; }
.check-col { width: 42px; text-align: center; }
input[type='checkbox'] { accent-color: #2b6ca6; }
.mono { color: #315e86; font-family: ui-monospace, SFMono-Regular, Consolas, monospace; font-weight: 700; }
.order-cell { color: #273e53; font-variant-numeric: tabular-nums; font-weight: 700; }
.empty-state { padding: 26px; color: #8796a5; text-align: center; }
.feedback { margin-top: 14px; padding: 11px 13px; border-radius: 9px; color: #526a80; background: #eff5fa; font-size: 13px; line-height: 1.55; }
.scope-note { margin-top: 14px; padding: 12px 14px; border-left: 3px solid #e0a44d; border-radius: 4px; color: #725a35; background: #fff8e9; font-size: 12px; line-height: 1.6; }
.modal-backdrop { position: fixed; z-index: 80; inset: 0; display: grid; place-items: center; padding: 20px; background: #15263a66; }
.dialog { width: min(480px, 100%); padding: 22px; border-radius: 16px; background: white; box-shadow: 0 24px 80px #10243d44; }
.dialog-heading { margin-bottom: 18px; }
.icon-button { width: 36px; height: 36px; padding: 0; font-size: 24px; line-height: 1; }
.field-label { display: block; margin: 14px 0 7px; }
.dialog > .text-input { width: 100%; }
.required { color: #bb4740; }
.form-error { margin-top: 12px; color: #a33f38; font-size: 13px; line-height: 1.5; }
.form-hint { margin-top: 12px; color: #718397; font-size: 12px; line-height: 1.5; }
.dialog-actions { justify-content: flex-end; margin-top: 20px; padding-top: 14px; border-top: 1px solid #e8eef4; }
.confirm-dialog > h2 { margin: 8px 0 10px; }
.confirm-dialog > p { color: #718397; font-size: 13px; line-height: 1.6; }
.target-list { margin-top: 13px; padding: 10px 12px; border-radius: 8px; color: #435d75; background: #f2f6fa; font-family: ui-monospace, SFMono-Regular, Consolas, monospace; font-size: 13px; overflow-wrap: anywhere; }
.sr-only { position: absolute; width: 1px; height: 1px; padding: 0; margin: -1px; overflow: hidden; clip: rect(0, 0, 0, 0); white-space: nowrap; border: 0; }
@media (max-width: 900px) { .toolbar, .page-heading { align-items: flex-start; flex-direction: column; } .actions, .heading-actions { width: 100%; justify-content: flex-end; } .search-field { width: 100%; } }
</style>
