<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

interface CpSysBinRow {
  binNo: string
  binOrder: number
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
}

type EditorMode = 'add' | 'edit' | 'copy'

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), {
  developmentPreview: false,
  currentUserNo: '',
})
const emit = defineEmits<{ close: [] }>()
const isDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUserNo = computed(() => props.currentUserNo.trim() || 'DEV01')
const fixtureDate = '2026-12-02'

const rows = ref<CpSysBinRow[]>([
  { binNo: 'BIN001', binOrder: 1, creator: 'DEV01', createDate: fixtureDate + ' 08:10:00', reviser: '', reviseDate: '', dataStamp: 0 },
  { binNo: 'GLD001', binOrder: 10, creator: 'DEV02', createDate: fixtureDate + ' 08:25:00', reviser: 'DEV03', reviseDate: fixtureDate + ' 09:12:00', dataStamp: 2 },
  { binNo: 'FLA002', binOrder: 20, creator: 'DEV02', createDate: fixtureDate + ' 08:40:00', reviser: '', reviseDate: '', dataStamp: 0 },
  { binNo: 'OS001', binOrder: 25, creator: 'DEV04', createDate: fixtureDate + ' 09:05:00', reviser: '', reviseDate: '', dataStamp: 0 },
  { binNo: 'PAS001', binOrder: 50, creator: 'DEV01', createDate: fixtureDate + ' 09:24:00', reviser: '', reviseDate: '', dataStamp: 0 },
])
const seedRows = rows.value.map((row) => ({ ...row }))

const searchInput = ref('')
const searchText = ref('')
const selectedBinNos = ref<string[]>([])
const activeBinNo = ref('')
const editorOpen = ref(false)
const deleteConfirmOpen = ref(false)
const deleteSnapshot = ref<string[]>([])
const deleteFingerprint = ref('')
const editorMode = ref<EditorMode>('add')
const editSnapshot = ref<CpSysBinRow | null>(null)
const formError = ref('')
const dirty = ref(false)
const notice = ref('合成 DEV 假資料；查詢、新增、編輯、複製與刪除只改瀏覽器記憶體。')
const audit = ref<string[]>(['載入 5 筆合成 Bin；未呼叫 Service 或資料庫。'])
const form = reactive({ binNo: '', binOrder: 1 })

const visibleRows = computed(() => [...rows.value]
  .sort((a, b) => a.binOrder - b.binOrder || a.binNo.localeCompare(b.binNo))
  .filter((row) => !searchText.value || row.binNo.includes(searchText.value)))
const activeRow = computed(() => visibleRows.value.find((row) => row.binNo === activeBinNo.value && selectedBinNos.value.length === 1 && selectedBinNos.value[0] === row.binNo) || null)
const allVisibleSelected = computed(() => visibleRows.value.length > 0 && visibleRows.value.every((row) => selectedBinNos.value.includes(row.binNo)))
const editorTitle = computed(() => ({ add: '新增 Bin', edit: '編輯 Bin', copy: '複製 Bin' })[editorMode.value])
const queryDirty = computed(() => searchInput.value.trim().toUpperCase() !== searchText.value)

function resetPreview(): void {
  rows.value = seedRows.map((row) => ({ ...row })); searchInput.value = ''; searchText.value = ''
  selectedBinNos.value = []; activeBinNo.value = ''; editorOpen.value = false; deleteConfirmOpen.value = false
  deleteSnapshot.value = []; deleteFingerprint.value = ''; editorMode.value = 'add'; editSnapshot.value = null
  formError.value = ''; dirty.value = false; Object.assign(form, { binNo: '', binOrder: 1 })
  notice.value = '合成 DEV 假資料；查詢、新增、編輯、複製與刪除只改瀏覽器記憶體。'
  audit.value = ['載入 5 筆合成 Bin；未呼叫 Service 或資料庫。']
}
watch([isDevelopmentPreview, () => props.currentUserNo], resetPreview, { flush: 'sync' })
watch(searchInput, () => { selectedBinNos.value = []; activeBinNo.value = '' }, { flush: 'sync' })
function selectedFingerprint(keys: string[]): string {
  return JSON.stringify(keys.map((key) => rows.value.find((row) => row.binNo === key) ?? null))
}
function selectSaved(binNo: string): void {
  if (!queryDirty.value && visibleRows.value.some((row) => row.binNo === binNo)) { activeBinNo.value = binNo; selectedBinNos.value = [binNo] }
  else { activeBinNo.value = ''; selectedBinNos.value = [] }
}

function runQuery(): void {
  if (!isDevelopmentPreview.value || editorOpen.value || deleteConfirmOpen.value) return
  searchText.value = searchInput.value.trim().toUpperCase()
  selectedBinNos.value = []
  activeBinNo.value = ''
  notice.value = searchText.value ? 'DEV 查詢 BinNo 含「' + searchText.value + '」的資料。' : 'DEV 顯示全部資料，依 BinOrder 排序。'
}

function chooseRow(row: CpSysBinRow): void {
  if (!isDevelopmentPreview.value || editorOpen.value || deleteConfirmOpen.value || queryDirty.value || !visibleRows.value.some((item) => item.binNo === row.binNo)) return
  activeBinNo.value = row.binNo
  selectedBinNos.value = [row.binNo]
}

function toggleRow(row: CpSysBinRow, event: Event): void {
  if (!isDevelopmentPreview.value || editorOpen.value || deleteConfirmOpen.value || queryDirty.value || !visibleRows.value.some((item) => item.binNo === row.binNo)) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedBinNos.value = target.checked
    ? [...new Set([...selectedBinNos.value, row.binNo])]
    : selectedBinNos.value.filter((item) => item !== row.binNo)
  activeBinNo.value = selectedBinNos.value.length === 1 ? selectedBinNos.value[0]! : ''
}

function toggleVisible(event: Event): void {
  if (!isDevelopmentPreview.value || editorOpen.value || deleteConfirmOpen.value || queryDirty.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  const visible = visibleRows.value.map((row) => row.binNo)
  selectedBinNos.value = target.checked
    ? [...new Set([...selectedBinNos.value.filter((key) => !visible.includes(key)), ...visible])]
    : selectedBinNos.value.filter((key) => !visible.includes(key))
  activeBinNo.value = selectedBinNos.value.length === 1 ? selectedBinNos.value[0]! : ''
}

function openEditor(mode: EditorMode, source?: CpSysBinRow): void {
  if (!isDevelopmentPreview.value || editorOpen.value || deleteConfirmOpen.value || queryDirty.value) return
  if ((mode === 'edit' || mode === 'copy') && (!source || !activeRow.value || activeRow.value.binNo !== source.binNo)) return
  editorMode.value = mode
  editSnapshot.value = mode !== 'add' && source ? { ...source } : null
  form.binNo = source?.binNo || ''
  form.binOrder = source?.binOrder ?? 1
  formError.value = ''
  dirty.value = false
  editorOpen.value = true
}

function markDirty(): void {
  dirty.value = true
  formError.value = ''
}

function closeEditor(): void {
  editorOpen.value = false
  editSnapshot.value = null
  formError.value = ''
  dirty.value = false
}

function validateBinNo(value: string): string {
  const binNo = value.trim().toUpperCase()
  if (!binNo) return 'BinNo 為必填。'
  if (!/^\p{L}/u.test(binNo)) return 'BinNo 第一碼必須是英文字母。'
  const suffix = binNo.slice(3)
  if (!suffix.trim() || !Number.isFinite(Number(suffix))) return 'BinNo 第四碼起必須為數字。'
  if (editorMode.value !== 'edit' && rows.value.some((row) => row.binNo === binNo)) return '此 BinNo 已存在於 DEV 清單。'
  return ''
}

function saveForm(closeAfterSave: boolean): void {
  if (!isDevelopmentPreview.value || !editorOpen.value) return
  const binNo = editorMode.value === 'edit' ? editSnapshot.value?.binNo ?? '' : form.binNo.trim().toUpperCase()
  const binOrder = Number(form.binOrder)
  const binNoError = editorMode.value === 'edit' ? '' : validateBinNo(binNo)
  if (binNoError) { formError.value = binNoError; return }
  if (!String(form.binOrder).trim() || !Number.isInteger(binOrder) || binOrder < 0 || binOrder > 99999) {
    formError.value = 'BinOrder 須為 0–99999 的整數。'
    return
  }

  const now = new Date().toLocaleString('sv-SE', { hour12: false }).replace('T', ' ')
  if (editorMode.value === 'copy') {
    const source = editSnapshot.value && rows.value.find((row) => row.binNo === editSnapshot.value?.binNo)
    if (!source || JSON.stringify(source) !== JSON.stringify(editSnapshot.value)) { formError.value = '複製來源已變更，請重新開啟。'; return }
  }
  if (editorMode.value === 'edit') {
    const current = editSnapshot.value && rows.value.find((row) => row.binNo === editSnapshot.value?.binNo)
    if (!editSnapshot.value || !current || form.binNo !== editSnapshot.value.binNo || JSON.stringify(current) !== JSON.stringify(editSnapshot.value)) {
      formError.value = '此 Bin 已變更或不存在，請關閉後重新載入。'
      return
    }
    current.binOrder = binOrder
    current.reviser = currentUserNo.value
    current.reviseDate = now
    current.dataStamp += 1
    editSnapshot.value = { ...current }
    audit.value.unshift('編輯 ' + current.binNo + '；DataStamp=' + current.dataStamp + '。')
    notice.value = 'DEV 已更新 ' + current.binNo + '，DataStamp 遞增。'
    selectSaved(current.binNo)
  } else {
    const newRow: CpSysBinRow = {
      binNo,
      binOrder,
      creator: currentUserNo.value,
      createDate: now,
      reviser: '',
      reviseDate: '',
      dataStamp: 0,
    }
    rows.value.push(newRow)
    selectSaved(binNo)
    audit.value.unshift((editorMode.value === 'copy' ? '複製新增 ' : '新增 ') + binNo + '，BinOrder=' + binOrder + '。')
    notice.value = 'DEV 已新增 ' + binNo + '；只寫入本頁合成資料。'
    if (!closeAfterSave) { editorMode.value = 'edit'; editSnapshot.value = { ...newRow } }
  }
  form.binNo = binNo
  dirty.value = false
  formError.value = ''
  if (closeAfterSave) closeEditor()
}

function requestDelete(): void {
  if (!isDevelopmentPreview.value || queryDirty.value || !selectedBinNos.value.length || editorOpen.value || deleteConfirmOpen.value) return
  const visible = new Set(visibleRows.value.map((row) => row.binNo))
  deleteSnapshot.value = selectedBinNos.value.filter((key) => visible.has(key))
  if (!deleteSnapshot.value.length) return
  deleteFingerprint.value = selectedFingerprint(deleteSnapshot.value)
  deleteConfirmOpen.value = true
}

function deleteSelected(): void {
  if (!isDevelopmentPreview.value || !deleteConfirmOpen.value || queryDirty.value ||
      JSON.stringify(selectedBinNos.value) !== JSON.stringify(deleteSnapshot.value) || selectedFingerprint(deleteSnapshot.value) !== deleteFingerprint.value ||
      deleteSnapshot.value.some((key) => !visibleRows.value.some((row) => row.binNo === key))) {
    deleteConfirmOpen.value = false; deleteSnapshot.value = []; deleteFingerprint.value = ''
    notice.value = '刪除目標已變更，請重新選取。'; return
  }
  const targets = deleteSnapshot.value
  let deleted = 0
  for (const binNo of targets) {
    if (!rows.value.some((row) => row.binNo === binNo)) {
      notice.value = (deleted ? '前 ' + deleted + ' 筆已刪除；' : '') + binNo + ' 已不存在，來源逐筆呼叫遇錯即停止；之前成功項目不回復。'
      break
    }
    rows.value = rows.value.filter((row) => row.binNo !== binNo)
    deleted += 1
    audit.value.unshift('刪除 ' + binNo + '；DEV 逐筆模擬。')
  }
  if (deleted === targets.length) notice.value = 'DEV 已刪除 ' + deleted + ' 筆 Bin。'
  selectedBinNos.value = []
  activeBinNo.value = ''
  deleteSnapshot.value = []
  deleteFingerprint.value = ''
  deleteConfirmOpen.value = false
}

function close(): void { emit('close') }
</script>

<template>
  <main v-if="isDevelopmentPreview" class="cp-bin-page">
    <div :inert="editorOpen || deleteConfirmOpen">
    <header class="page-head">
      <div><p class="eyebrow">SYS SSP02 · P_CP BIN BASIS</p><h1>晶圓針測等級基本資料</h1><p>維護晶圓針測 Bin 代碼及排序。</p></div>
      <button @click="close">Close</button>
    </header>
    <p class="dev-banner">{{ notice }}<span>全部操作只作用於合成資料；來源 DDL 未取得，BinNo 欄位長度及唯一性尚待核實。</span></p>

    <section class="panel">
      <div class="toolbar">
        <label>Find BinNo<input v-model="searchInput" placeholder="輸入 BinNo" @keyup.enter="runQuery"></label>
        <button class="primary" @click="runQuery">Query</button>
        <span class="spacer"></span>
        <button class="primary" :disabled="queryDirty" @click="openEditor('add')">Add</button>
        <button :disabled="queryDirty || !activeRow || selectedBinNos.length !== 1" @click="activeRow && openEditor('edit', activeRow)">Edit</button>
        <button :disabled="queryDirty || !activeRow || selectedBinNos.length !== 1" @click="activeRow && openEditor('copy', activeRow)">Copy</button>
        <button class="danger" :disabled="queryDirty || !selectedBinNos.length" @click="requestDelete">Delete ({{ selectedBinNos.length }})</button>
        <button @click="close">Close</button>
      </div>
      <p v-if="queryDirty" class="helper">條件已變更，請重新查詢後再操作。</p>
      <div class="table-wrap"><table><thead><tr><th class="check"><input type="checkbox" :checked="allVisibleSelected" :disabled="queryDirty" aria-label="選取可見資料" @change="toggleVisible"></th><th>BinNo</th><th>BinOrder</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th></tr></thead><tbody>
        <tr v-for="row in visibleRows" :key="row.binNo" :class="{ selected: activeBinNo === row.binNo }" @click="chooseRow(row)">
          <td class="check" @click.stop><input type="checkbox" :checked="selectedBinNos.includes(row.binNo)" :disabled="queryDirty" :aria-label="'選取 ' + row.binNo" @change="toggleRow(row, $event)"></td>
          <td class="code">{{ row.binNo }}</td><td class="number">{{ row.binOrder }}</td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td><td>{{ row.reviser || '—' }}</td><td>{{ row.reviseDate || '—' }}</td>
        </tr>
        <tr v-if="!visibleRows.length"><td colspan="7" class="empty">沒有符合條件的 DEV 假資料。</td></tr>
      </tbody></table></div>
      <footer class="grid-footer"><span>{{ visibleRows.length }} 筆 / 已選 {{ selectedBinNos.length }} 筆</span><span>BinOrder 由小到大排列；DataStamp 僅用於 DEV 樂觀鎖模擬，不顯示在來源 Grid。</span></footer>
    </section>

    <section class="audit-panel"><h2>DEV 操作紀錄</h2><ul><li v-for="(item, index) in audit.slice(0, 5)" :key="index">{{ item }}</li></ul></section>

    </div>
    <div v-if="editorOpen" class="overlay">
      <section class="dialog" role="dialog" aria-modal="true" aria-labelledby="editor-title">
        <header class="dialog-head"><div><p class="eyebrow">{{ editorMode.toUpperCase() }}</p><h2 id="editor-title">{{ editorTitle }}</h2></div><button @click="closeEditor">Close</button></header>
        <div class="form-grid">
          <label>BinNo<input v-model="form.binNo" :readonly="editorMode === 'edit'" autocomplete="off" @input="markDirty" @blur="editorMode !== 'edit' && (form.binNo = form.binNo.toUpperCase())" @keyup.enter="Number.isFinite(Number(form.binNo.slice(3))) && form.binNo.length > 3 && (form.binOrder = Number(form.binNo.slice(3)))"></label>
          <label>BinOrder<input v-model.number="form.binOrder" type="number" min="0" max="99999" step="1" @input="markDirty"></label>
          <label v-if="editorMode === 'edit'" class="wide">DataStamp<input :value="editSnapshot?.dataStamp ?? 0" readonly></label>
        </div>
        <p class="helper">BinNo 依來源檢查：第一碼須為英文字母，第四碼起須可解析為數字；編輯時 BinNo 固定。排序值範圍依來源 NumericUpDown 上限 99999。</p>
        <p v-if="formError" class="error">{{ formError }}</p>
        <div class="actions"><span class="helper">DEV 登錄使用者：{{ currentUserNo }}</span><span class="spacer"></span><button @click="closeEditor">Cancel</button><button :disabled="!dirty" @click="saveForm(false)">Apply</button><button class="primary" @click="saveForm(true)">Confirm</button></div>
      </section>
    </div>

    <div v-if="deleteConfirmOpen" class="overlay">
      <section class="dialog confirm" role="dialog" aria-modal="true" aria-labelledby="delete-title">
        <p class="eyebrow">DEV MOCK ONLY</p><h2 id="delete-title">刪除 {{ deleteSnapshot.length }} 筆 Bin？</h2>
        <p>來源會依 BinNo 逐筆呼叫刪除；若中途失敗，先前已成功的資料不會復原。</p>
        <p>目標：{{ deleteSnapshot.join('、') }}</p>
        <div class="actions"><button @click="deleteConfirmOpen = false; deleteSnapshot = []; deleteFingerprint = ''">Cancel</button><button class="danger" @click="deleteSelected">Delete selected</button></div>
      </section>
    </div>
  </main>
  <main v-else class="preview-off">此模組只提供 DEV 假資料預覽。</main>
</template>

<style scoped>
.cp-bin-page{height:100%;overflow:auto;padding:22px 25px;background:#f2f5f8;color:#273b4d;font:13px/1.45 "Segoe UI",Arial,sans-serif}.page-head,.toolbar,.dialog-head,.actions{display:flex;align-items:center;gap:10px}.page-head,.dialog-head{justify-content:space-between}.page-head{margin-bottom:12px}.page-head h1{margin:2px 0;font-size:25px}.page-head p{margin:3px 0;color:#748597}.eyebrow{margin:0;color:#6e879a;font-size:10px;font-weight:800;letter-spacing:.13em}button,input{font:inherit}button{border:1px solid #c9d4dd;border-radius:5px;padding:7px 11px;background:#fff;color:#344e63;cursor:pointer}button:hover:not(:disabled){background:#f4f8fa}button:disabled{opacity:.48;cursor:not-allowed}.primary{border-color:#2875a9;background:#2875a9;color:#fff}.danger{border-color:#d4a6a2;color:#a74640;background:#fffafa}.dev-banner{display:flex;flex-direction:column;gap:3px;margin:8px 0 13px;padding:9px 12px;border:1px solid #c8d9e4;border-radius:6px;background:#eaf3f8;color:#3f6078;font-size:11px}.dev-banner span{color:#6d8597;font-size:10px}.panel,.audit-panel{margin-bottom:12px;padding:15px;border:1px solid #d6dfe6;border-radius:7px;background:#fff;box-shadow:0 2px 8px #29445b0a}.toolbar{flex-wrap:wrap;margin-bottom:12px}.toolbar label,.form-grid label{display:flex;flex-direction:column;gap:4px;color:#6e8191;font-size:10px}.toolbar input,.form-grid input{min-width:170px;border:1px solid #cad5dd;border-radius:4px;padding:7px;background:#fff;color:#354c60}.spacer{flex:1}.table-wrap{width:100%;overflow:auto;border:1px solid #dce3e8;border-radius:5px}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:10px}th{position:sticky;top:0;z-index:1;background:#edf2f5;color:#5e7487;text-align:left;font-size:9px}th,td{padding:8px 10px;border-bottom:1px solid #edf0f2}tbody tr{cursor:pointer}tbody tr:hover,tbody tr.selected{background:#eef7fb}tbody tr.selected{box-shadow:inset 3px 0 #3887b1}.check{width:30px;text-align:center}.check input{accent-color:#2875a9}.code{font-weight:700;letter-spacing:.04em}.number{text-align:right;font-variant-numeric:tabular-nums}.empty{padding:18px!important;text-align:center;color:#8996a1}.grid-footer{display:flex;justify-content:space-between;gap:12px;margin-top:8px;color:#87949f;font-size:9px}.audit-panel h2{margin:0 0 8px;font-size:12px}.audit-panel ul{display:grid;gap:4px;margin:0;padding-left:18px;color:#758594;font-size:10px}.overlay{position:fixed;inset:0;z-index:1200;display:grid;place-items:center;padding:18px;background:#17293b99}.dialog{width:min(570px,95vw);padding:20px;border:1px solid #bbc8d1;border-radius:8px;background:#fff;box-shadow:0 18px 55px #10243755}.dialog-head{align-items:flex-start}.dialog-head h2,.confirm h2{margin:4px 0 13px;font-size:17px}.form-grid{display:grid;grid-template-columns:1.3fr 1fr;gap:12px}.form-grid input[readonly]{background:#f1f4f6;color:#73818b}.form-grid .wide{grid-column:1/-1}.helper{margin:10px 0;color:#7d8c98;font-size:10px}.error{margin:10px 0;color:#b34540;font-size:11px}.actions{margin-top:13px}.confirm .actions{justify-content:flex-end}.confirm p{color:#52687a;font-size:12px}.preview-off{height:100%;display:grid;place-items:center;color:#83919c}@media(max-width:760px){.cp-bin-page{padding:12px}.toolbar{align-items:stretch;flex-direction:column}.grid-footer{flex-direction:column}.form-grid{grid-template-columns:1fr}.actions{flex-wrap:wrap}.actions .spacer{display:none}}
</style>
