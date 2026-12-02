<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type ObjectRow = {
  objectId: string
  fileName: string
  formName: string
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
  descriptions: { en: string; cht: string; chs: string }
}

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const initialRows: ObjectRow[] = [
  {
    objectId: 'DEV-WP-LOT-DETAIL', fileName: 'WP_LotDetail.dll', formName: 'frmLotDetail',
    creator: 'DEV', createDate: '2026-11-28 09:15', reviser: 'DEV', reviseDate: '2026-12-01 16:20', dataStamp: 3,
    descriptions: { en: 'Production lot detail window', cht: '生產批明細視窗', chs: '生产批明细视窗' },
  },
  {
    objectId: 'DEV-QC-DEFECT', fileName: 'QC_DefectBasis.dll', formName: 'frmDefectBasis',
    creator: 'DEV', createDate: '2026-11-29 10:30', reviser: '', reviseDate: '', dataStamp: 1,
    descriptions: { en: 'Defect reason maintenance', cht: '不良原因維護', chs: '不良原因维护' },
  },
  {
    objectId: 'DEV-INV-LOCATOR', fileName: 'INV_Locator.dll', formName: 'frmLocatorLookup',
    creator: 'DEV', createDate: '2026-11-30 14:05', reviser: 'DEV', reviseDate: '2026-12-02 08:40', dataStamp: 2,
    descriptions: { en: 'Inventory locator lookup', cht: '庫存儲位查詢', chs: '库存储位查询' },
  },
  {
    objectId: 'DEV-PRD-ROUTE', fileName: 'PRD_RouteView.dll', formName: 'frmRouteView',
    creator: 'DEV', createDate: '2026-12-01 11:25', reviser: '', reviseDate: '', dataStamp: 1,
    descriptions: { en: 'Product route preview', cht: '產品路線預覽', chs: '产品路线预览' },
  },
]

const rows = ref<ObjectRow[]>(structuredClone(initialRows))
const filterText = ref('')
const activeId = ref('DEV-WP-LOT-DETAIL')
const selectedIds = ref<string[]>([])
const notice = ref('只使用 DEV 合成對應資料；DLL 與 FormName 僅作文字展示，不會載入或執行。')
const dialogOpen = ref(false)
const dialogMode = ref<'add' | 'edit'>('add')
const dialogError = ref('')
const editingId = ref('')
const deleteDialogOpen = ref(false)
const draft = reactive({
  objectId: '', fileName: '', formName: '',
  descriptionEn: '', descriptionCht: '', descriptionChs: '',
})

const visibleRows = computed(() => rows.value
  .filter(row => !filterText.value.trim() || row.objectId.toLocaleUpperCase().includes(filterText.value.trim().toLocaleUpperCase()))
  .sort((a, b) => a.objectId.localeCompare(b.objectId)))
const activeRow = computed(() => rows.value.find(row => row.objectId === activeId.value))
const targetRows = computed(() => selectedIds.value.length
  ? rows.value.filter(row => selectedIds.value.includes(row.objectId))
  : rows.value.filter(row => row.objectId === activeId.value))

watch(filterText, () => {
  if (!visibleRows.value.some(row => row.objectId === activeId.value)) activeId.value = visibleRows.value[0]?.objectId ?? ''
  selectedIds.value = []
}, { flush: 'sync' })

function selectRow(row: ObjectRow) { activeId.value = row.objectId }
function toggleRow(row: ObjectRow) {
  activeId.value = row.objectId
  selectedIds.value = selectedIds.value.includes(row.objectId)
    ? selectedIds.value.filter(value => value !== row.objectId)
    : [...selectedIds.value, row.objectId]
}

function openDialog(mode: 'add' | 'edit', row?: ObjectRow) {
  dialogMode.value = mode
  dialogError.value = ''
  editingId.value = mode === 'edit' ? row?.objectId ?? '' : ''
  draft.objectId = row?.objectId ?? ''
  draft.fileName = row?.fileName ?? ''
  draft.formName = row?.formName ?? ''
  draft.descriptionEn = row?.descriptions.en ?? ''
  draft.descriptionCht = row?.descriptions.cht ?? ''
  draft.descriptionChs = row?.descriptions.chs ?? ''
  dialogOpen.value = true
}

function saveRow() {
  const objectId = draft.objectId.trim()
  const fileName = draft.fileName.trim()
  const formName = draft.formName.trim()
  if (!objectId || !fileName || !formName) {
    dialogError.value = 'ObjectId、FileName 與 FormName 都是必填欄位。'
    return
  }
  if (rows.value.some(row => row.objectId.toLocaleUpperCase() === objectId.toLocaleUpperCase() && row.objectId !== editingId.value)) {
    dialogError.value = 'ObjectId 已存在於 DEV fixture。'
    return
  }

  const descriptions = {
    en: draft.descriptionEn.trim(),
    cht: draft.descriptionCht.trim(),
    chs: draft.descriptionChs.trim(),
  }
  if (dialogMode.value === 'edit') {
    const current = rows.value.find(row => row.objectId === editingId.value)
    if (!current) return
    current.fileName = fileName
    current.formName = formName
    current.descriptions = descriptions
    current.reviser = 'DEV'
    current.reviseDate = '2026-12-02 DEV'
    current.dataStamp += 1
    activeId.value = current.objectId
    notice.value = `${current.objectId} 已在本頁 DEV fixture 更新。`
  } else {
    const created: ObjectRow = {
      objectId, fileName, formName, descriptions,
      creator: 'DEV', createDate: '2026-12-02 DEV', reviser: '', reviseDate: '', dataStamp: 1,
    }
    rows.value = [...rows.value, created]
    activeId.value = created.objectId
    notice.value = `${objectId} 已加入 DEV fixture。`
  }
  selectedIds.value = []
  dialogOpen.value = false
}

function confirmDelete() {
  const deleting = new Set(targetRows.value.map(row => row.objectId))
  rows.value = rows.value.filter(row => !deleting.has(row.objectId))
  selectedIds.value = []
  deleteDialogOpen.value = false
  activeId.value = visibleRows.value[0]?.objectId ?? rows.value[0]?.objectId ?? ''
  notice.value = `已從 DEV fixture 移除 ${deleting.size} 筆對應資料；沒有呼叫 DLL、Service 或資料庫。`
}

function resetPreview() {
  rows.value = structuredClone(initialRows)
  activeId.value = initialRows[0].objectId
  selectedIds.value = []
  filterText.value = ''
  notice.value = '已還原 DEV 合成對應資料。'
}
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  dialogOpen.value = false; deleteDialogOpen.value = false; rows.value = structuredClone(initialRows); filterText.value = ''
  activeId.value = ''; selectedIds.value = []; dialogMode.value = 'add'; dialogError.value = ''; editingId.value = ''
  Object.assign(draft, { objectId: '', fileName: '', formName: '', descriptionEn: '', descriptionCht: '', descriptionChs: '' })
  notice.value = '只使用 DEV 合成對應資料；DLL 與 FormName 僅作文字展示，不會載入或執行。'
}, { flush: 'sync' })
</script>

<template>
  <section class="object-file-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-heading">
      <div><div class="eyebrow">SYS / SYS OBJECT FILE FORM / SS105</div><h1>系統物件對應表</h1><p>管理舊 MES ObjectId 對應的 FileName 與 FormName 設定。</p></div>
      <div class="heading-actions"><span class="dev-pill">DEV 合成資料</span><button class="quiet-button" type="button" @click="emit('close')">關閉</button></div>
    </header>

    <section class="work-card">
      <div class="toolbar">
        <label class="search-field">ObjectId<input v-model="filterText" class="text-input" type="search" placeholder="依 ObjectId 搜尋"></label>
        <div class="actions">
          <button class="primary-button" type="button" @click="openDialog('add')">Add</button>
          <button class="secondary-button" type="button" :disabled="!activeRow" @click="openDialog('edit', activeRow)">Edit</button>
          <button class="danger-button" type="button" :disabled="!targetRows.length" @click="deleteDialogOpen = true">Del {{ selectedIds.length || '' }}</button>
        </div>
      </div>

      <div class="table-wrap">
        <table>
          <thead><tr><th class="check-col"></th><th>ObjectId</th><th>FileName</th><th>FormName</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th><th>ObjectDesc_en</th><th>ObjectDesc_cht</th><th>ObjectDesc_chs</th></tr></thead>
          <tbody>
            <tr v-for="row in visibleRows" :key="row.objectId" :class="{ active: row.objectId === activeId }" @click="selectRow(row)">
              <td class="check-col"><input :checked="selectedIds.includes(row.objectId)" type="checkbox" :aria-label="`選取 ${row.objectId}`" @click.stop="toggleRow(row)"></td>
              <td class="mono">{{ row.objectId }}</td><td class="mono">{{ row.fileName }}</td><td class="mono">{{ row.formName }}</td>
              <td>{{ row.creator }}</td><td>{{ row.createDate }}</td><td>{{ row.reviser || '—' }}</td><td>{{ row.reviseDate || '—' }}</td>
              <td class="description-cell">{{ row.descriptions.en }}</td><td class="description-cell">{{ row.descriptions.cht }}</td><td class="description-cell">{{ row.descriptions.chs }}</td>
            </tr>
            <tr v-if="!visibleRows.length"><td colspan="11" class="empty-state">沒有符合 ObjectId 的 DEV fixture。</td></tr>
          </tbody>
        </table>
      </div>
      <div class="feedback" role="status">{{ notice }}</div>
      <footer class="footer-actions"><span>{{ visibleRows.length }} 筆合成對應 · 已選 {{ selectedIds.length }} 筆</span><button class="quiet-button" type="button" @click="resetPreview">還原 DEV 假資料</button></footer>
      <p class="scope-note">ObjectId／FileName／FormName 與三語描述均為合成資料。舊端檔名對應供 WinForms runtime 使用；本頁只展示和模擬 CRUD，不會下載、載入或執行任何 assembly。</p>
    </section>

    <div v-if="dialogOpen" class="modal-backdrop" @click.self="dialogOpen = false">
      <section class="dialog" role="dialog" aria-modal="true" aria-labelledby="object-editor-title">
        <header class="dialog-heading"><div><span class="section-kicker">OBJECT FILE MAP / DEV</span><h2 id="object-editor-title">{{ dialogMode === 'add' ? '新增對應' : '修改對應' }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="dialogOpen = false">×</button></header>
        <div class="form-grid">
          <label class="field-label">ObjectId<input v-model="draft.objectId" class="text-input mono" :readonly="dialogMode === 'edit'" autocomplete="off"></label>
          <label class="field-label">FileName<input v-model="draft.fileName" class="text-input mono" autocomplete="off" placeholder="例如 WP_LotDetail.dll"></label>
          <label class="field-label">FormName<input v-model="draft.formName" class="text-input mono" autocomplete="off" placeholder="例如 frmLotDetail"></label>
          <label class="field-label">ObjectDesc_en<textarea v-model="draft.descriptionEn" class="text-input textarea" rows="3"></textarea></label>
          <label class="field-label">ObjectDesc_cht<textarea v-model="draft.descriptionCht" class="text-input textarea" rows="3"></textarea></label>
          <label class="field-label full-width">ObjectDesc_chs<textarea v-model="draft.descriptionChs" class="text-input textarea" rows="3"></textarea></label>
        </div>
        <p v-if="dialogError" class="form-error" role="alert">{{ dialogError }}</p><p v-else class="form-hint">必填欄位沿用 WinForms；編輯時 ObjectId 鎖定，所有變更只留在本次 DEV fixture。</p>
        <footer class="dialog-actions"><button class="quiet-button" type="button" @click="dialogOpen = false">取消</button><button class="primary-button" type="button" @click="saveRow">確認</button></footer>
      </section>
    </div>

    <div v-if="deleteDialogOpen" class="modal-backdrop" @click.self="deleteDialogOpen = false">
      <section class="dialog confirm-dialog" role="dialog" aria-modal="true" aria-labelledby="delete-title">
        <span class="section-kicker">DELETE OBJECT MAP</span><h2 id="delete-title">確認刪除 {{ targetRows.length }} 筆對應？</h2>
        <p class="form-hint">舊 WinForms 逐筆呼叫刪除，失敗時可能留下部分成功；正式系統須先確認 ObjectId 引用與 runtime 影響。此處只移除合成資料。</p>
        <footer class="dialog-actions"><button class="quiet-button" type="button" @click="deleteDialogOpen = false">取消</button><button class="danger-button" type="button" @click="confirmDelete">確認刪除</button></footer>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </section>
</template>

<style scoped>
.object-file-page { min-height: 100%; padding: 28px clamp(18px, 3vw, 42px) 40px; color: #25384c; background: #f4f7fb; }
.page-heading, .heading-actions, .toolbar, .actions, .dialog-heading, .dialog-actions, .footer-actions { display: flex; align-items: center; justify-content: space-between; gap: 12px; }
.page-heading { margin-bottom: 20px; }.eyebrow, .section-kicker { color: #5b748d; font-size: 11px; font-weight: 800; letter-spacing: .12em; }h1, h2, p { margin: 0; }h1 { margin-top: 7px; font-size: clamp(24px, 3vw, 32px); }h2 { margin-top: 5px; font-size: 19px; }.page-heading p { margin-top: 7px; color: #738396; }
.dev-pill { padding: 6px 10px; border-radius: 999px; color: #22664c; background: #e4f4eb; font-size: 12px; font-weight: 700; }.work-card { border: 1px solid #dce5ef; border-radius: 14px; padding: 18px; background: white; box-shadow: 0 8px 24px #2132470a; }
.quiet-button, .secondary-button, .primary-button, .danger-button, .icon-button { border: 1px solid #cbd6e2; border-radius: 8px; padding: 9px 13px; color: #36506a; background: white; font: inherit; cursor: pointer; white-space: nowrap; }.primary-button { border-color: #22699f; color: white; background: #22699f; }.danger-button { border-color: #edcfcd; color: #9d3834; background: #fff8f7; }button:disabled { opacity: .48; cursor: default; }
.toolbar { align-items: flex-end; flex-wrap: wrap; margin-bottom: 16px; }.search-field, .field-label { display: grid; gap: 7px; color: #50667d; font-size: 12px; font-weight: 700; }.search-field { flex: 1 1 260px; }.text-input { width: 100%; min-width: 0; box-sizing: border-box; border: 1px solid #cbd6e2; border-radius: 7px; padding: 9px 10px; color: #263d54; background: white; font: inherit; }.mono { font-family: Consolas, 'SFMono-Regular', monospace; }.actions { justify-content: flex-end; }
.table-wrap { max-height: 68vh; overflow: auto; border: 1px solid #e3eaf1; border-radius: 8px; }table { width: 100%; min-width: 1250px; border-collapse: collapse; font-size: 12px; }th, td { padding: 9px 8px; border-bottom: 1px solid #eaf0f5; text-align: left; white-space: nowrap; }th { position: sticky; top: 0; z-index: 1; color: #526b84; background: #f7f9fc; font-size: 11px; }tbody tr { cursor: pointer; }tbody tr.active { background: #e8f3fb; }tbody tr:hover { background: #f5f9fd; }.check-col { width: 28px; text-align: center; }.description-cell { max-width: 200px; overflow: hidden; text-overflow: ellipsis; }.empty-state { padding: 28px; color: #8291a1; text-align: center; }.feedback { margin-top: 14px; padding: 10px 12px; border-radius: 7px; color: #285e4a; background: #edf7f1; font-size: 12px; }.footer-actions { margin-top: 12px; color: #7b8997; font-size: 11px; }.scope-note { margin-top: 12px; color: #748497; font-size: 11px; line-height: 1.6; }
.modal-backdrop { position: fixed; z-index: 3000; inset: 0; display: grid; place-items: center; padding: 20px; background: #17283b66; }.dialog { width: min(760px, 100%); max-height: 88vh; overflow: auto; border: 1px solid #d8e2ec; border-radius: 14px; padding: 22px; background: white; box-shadow: 0 20px 70px #10243b35; }.dialog-heading { margin-bottom: 18px; }.form-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 14px; }.full-width { grid-column: 1 / -1; }.textarea { resize: vertical; }.form-hint { margin-top: 12px; color: #78899a; font-size: 11px; line-height: 1.55; }.form-error { margin-top: 12px; color: #a33e3b; font-size: 12px; }.dialog-actions { justify-content: flex-end; margin-top: 18px; }.confirm-dialog { width: min(560px, 100%); }.icon-button { width: 36px; height: 36px; padding: 0; font-size: 20px; }
@media (max-width: 760px) { .page-heading, .toolbar { align-items: flex-start; flex-direction: column; }.actions { justify-content: flex-start; }.form-grid { grid-template-columns: 1fr; }.full-width { grid-column: auto; } }
</style>
