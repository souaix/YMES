<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type EventLogRow = {
  id: string
  userId: string
  recordDate: string
  serviceName: string
  keyField: string | null
  keyValue: string | null
  description: string | null
  computerName: string | null
}
type EventLogFilter = {
  userId: string
  serviceName: string
  keyField: string
  keyValue: string
  fromDate: string
  toDate: string
  useFromDate: boolean
  useToDate: boolean
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

function pad(value: number): string { return String(value).padStart(2, '0') }
function toLocalInput(value: Date): string {
  return `${value.getFullYear()}-${pad(value.getMonth() + 1)}-${pad(value.getDate())}T${pad(value.getHours())}:${pad(value.getMinutes())}:${pad(value.getSeconds())}`
}
function todayStart(): Date { const date = new Date(); date.setHours(0, 0, 0, 0); return date }
function ago(hours: number): string { return new Date(Date.now() - hours * 60 * 60 * 1000).toISOString() }
function formatRecordDate(value: string): string { return new Date(value).toLocaleString('zh-TW', { hour12: false }) }
function cloneRows(source: EventLogRow[]): EventLogRow[] { return source.map((row) => ({ ...row })) }

const now = new Date()
const startOfToday = todayStart()
const seedRows: EventLogRow[] = [
  { id: 'dev-001', userId: '11019', recordDate: ago(0.3), serviceName: 'wsSYS', keyField: 'ParameterNo', keyValue: 'PasswordRule', description: 'EditMesParameter:PasswordRule', computerName: 'OFFICE-PC' },
  { id: 'dev-002', userId: '11019', recordDate: ago(0.6), serviceName: 'wsSYS', keyField: 'SerialString', keyValue: 'P1-26001', description: 'EditSerialCreateMax:LOTNO,229', computerName: 'OFFICE-PC' },
  { id: 'dev-003', userId: '22008', recordDate: ago(1.2), serviceName: 'wsWIP', keyField: 'LotNo', keyValue: 'LOT26012001', description: 'SplitLot:LOT26012001', computerName: 'LINE-PC-02' },
  { id: 'dev-004', userId: '11019', recordDate: ago(2.1), serviceName: 'wsSYS', keyField: 'ParameterNo', keyValue: 'PasswordRule', description: 'EditMesParameter:PasswordRule', computerName: 'OFFICE-PC' },
  { id: 'dev-005', userId: '22008', recordDate: ago(25), serviceName: 'wsWIP', keyField: 'LotNo', keyValue: 'LOT26011908', description: 'HoldLot:LOT26011908', computerName: 'LINE-PC-02' },
  { id: 'dev-006', userId: '33012', recordDate: new Date(startOfToday.getTime() + 5_000).toISOString(), serviceName: 'wsSYS', keyField: 'SystemModuleNo', keyValue: 'WIP', description: 'EditSYSModule:WIP', computerName: 'OFFICE-PC' },
  { id: 'dev-007', userId: '33012', recordDate: new Date(startOfToday.getTime() + 5_000).toISOString(), serviceName: 'wsSYS', keyField: 'SystemModuleNo', keyValue: 'WIP', description: 'EditSYSModule:WIP (same-second fixture)', computerName: 'OFFICE-PC' },
  { id: 'dev-008', userId: '11019', recordDate: ago(0.9), serviceName: 'wsWIP', keyField: null, keyValue: null, description: 'Run process with no key field', computerName: null },
]
const rows = ref<EventLogRow[]>(cloneRows(seedRows))
const userIdInput = ref('')
const serviceNameInput = ref('')
const keyFieldInput = ref('')
const keyValueInput = ref('')
const fromDateInput = ref(toLocalInput(startOfToday))
const toDateInput = ref(toLocalInput(now))
const queryFilter = ref<EventLogFilter | null>(null)
const selectedIds = ref<string[]>([])
const deleteMode = ref<'selected' | 'all' | null>(null)
const notice = ref('DEV 合成資料；查詢與刪除只在瀏覽器記憶體模擬，不呼叫 Service 或資料庫。')
const validationError = ref('')

const queryInputs = () => JSON.stringify([userIdInput.value, serviceNameInput.value, keyFieldInput.value, keyValueInput.value, fromDateInput.value, toDateInput.value])
const queriedInputs = ref('')
const queryDirty = computed(() => !!queryFilter.value && queryInputs() !== queriedInputs.value)
type DeleteSnapshot = { mode: 'selected' | 'all'; selected: string[]; affected: string[]; fingerprint: string }
const deleteSnapshot = ref<DeleteSnapshot | null>(null)
function resetPreview(): void {
  rows.value = cloneRows(seedRows)
  userIdInput.value = ''; serviceNameInput.value = ''; keyFieldInput.value = ''; keyValueInput.value = ''
  fromDateInput.value = toLocalInput(todayStart()); toDateInput.value = toLocalInput(new Date())
  queryFilter.value = null; queriedInputs.value = ''; selectedIds.value = []
  deleteMode.value = null; deleteSnapshot.value = null; validationError.value = ''
  notice.value = 'DEV 合成資料；查詢與刪除只在瀏覽器記憶體模擬，不呼叫 Service 或資料庫。'
}
watch([usesDevelopmentPreview, () => props.currentUserNo], resetPreview, { flush: 'sync' })
watch([userIdInput, serviceNameInput, keyFieldInput, keyValueInput, fromDateInput, toDateInput], () => {
  selectedIds.value = []; deleteMode.value = null; deleteSnapshot.value = null
}, { flush: 'sync' })


const visibleRows = computed(() => queryFilter.value ? rows.value.filter((row) => matchesQuery(row, queryFilter.value!)).sort((a, b) => a.recordDate.localeCompare(b.recordDate)) : [])
const selectedRows = computed(() => visibleRows.value.filter((row) => selectedIds.value.includes(row.id)))
const allVisibleSelected = computed(() => visibleRows.value.length > 0 && selectedIds.value.length === visibleRows.value.length)

function likePrefixMatches(value: string | null, input: string): boolean {
  if (!input) return true
  const pattern = `${input}%`
  const regexText = pattern.replace(/[.*+?^${}()|[\]\\]/g, '\\$&').replace(/%/g, '.*').replace(/_/g, '.')
  return value !== null && new RegExp(`^${regexText}$`, 'i').test(value)
}
function matchesQuery(row: EventLogRow, filter: EventLogFilter): boolean {
  if (!row.userId) return false
  if (filter.userId && row.userId !== filter.userId) return false
  if (filter.serviceName && row.serviceName !== filter.serviceName) return false
  if (filter.keyField && row.keyField !== filter.keyField) return false
  if (!likePrefixMatches(row.keyValue, filter.keyValue)) return false
  const recordTime = new Date(row.recordDate).getTime()
  if (filter.useFromDate && recordTime < new Date(filter.fromDate).getTime()) return false
  if (filter.useToDate && recordTime > new Date(filter.toDate).getTime()) return false
  return true
}
function query(): void {
  if (!usesDevelopmentPreview.value || deleteMode.value) return
  queryFilter.value = null; queriedInputs.value = ''; selectedIds.value = []
  validationError.value = ''
  const from = new Date(fromDateInput.value)
  const to = new Date(toDateInput.value)
  const current = new Date()
  if (Number.isNaN(from.getTime()) || Number.isNaN(to.getTime())) { validationError.value = '請輸入有效日期。'; return }
  if (from > current || to > current) { validationError.value = '日期不可晚於現在。'; return }
  if (from > to) { validationError.value = 'From Date 不可晚於 End Date。'; return }
  queryFilter.value = {
    userId: userIdInput.value.trim(),
    serviceName: serviceNameInput.value.trim(),
    keyField: keyFieldInput.value.trim(),
    keyValue: keyValueInput.value.trim(),
    fromDate: from.toISOString(),
    toDate: to.toISOString(),
    useFromDate: true,
    useToDate: true,
  }
  queriedInputs.value = queryInputs()
  selectedIds.value = []
  notice.value = `查詢完成：${visibleRows.value.length} 筆 DEV 假資料；KeyValue 依舊程式以輸入值加 % 做前綴 LIKE。`
}
function toggleRow(row: EventLogRow): void {
  if (!usesDevelopmentPreview.value || deleteMode.value || queryDirty.value || !visibleRows.value.some((item) => item.id === row.id)) return
  selectedIds.value = selectedIds.value.includes(row.id) ? selectedIds.value.filter((id) => id !== row.id) : [...selectedIds.value, row.id]
}
function toggleAll(): void { if (!usesDevelopmentPreview.value || deleteMode.value || queryDirty.value) return;
  selectedIds.value = allVisibleSelected.value ? [] : visibleRows.value.map((row) => row.id)
}
function selectAll(): void { if (!usesDevelopmentPreview.value || deleteMode.value || queryDirty.value) return; selectedIds.value = visibleRows.value.map((row) => row.id) }
function confirmSelectedDelete(): void { prepareDelete('selected') }
function confirmAllDelete(): void { prepareDelete('all') }
function matchesDeleteAll(row: EventLogRow, filter: EventLogFilter): boolean {
  if (!row.userId) return false
  if (filter.userId && row.userId !== filter.userId) return false
  if (filter.serviceName && row.serviceName !== filter.serviceName) return false
  if (filter.keyField && row.keyField !== filter.keyField) return false
  // Form stores raw strKeyValue, sends input + '%' only to LoadEventLog, and Delete Core uses equality.
  if (filter.keyValue && row.keyValue !== filter.keyValue) return false
  const recordTime = new Date(row.recordDate).getTime()
  if (filter.useFromDate && recordTime < new Date(filter.fromDate).getTime()) return false
  if (filter.useToDate && recordTime > new Date(filter.toDate).getTime()) return false
  return true
}
function affectedFor(mode: 'selected' | 'all'): EventLogRow[] {
  if (mode === 'selected') {
    const keys = new Set(selectedRows.value.map((row) => JSON.stringify([row.userId, row.serviceName, Math.floor(new Date(row.recordDate).getTime() / 1000)])))
    return rows.value.filter((row) => keys.has(JSON.stringify([row.userId, row.serviceName, Math.floor(new Date(row.recordDate).getTime() / 1000)])))
  }
  return queryFilter.value ? rows.value.filter((row) => matchesDeleteAll(row, queryFilter.value!)) : []
}
function deleteFingerprint(): string {
  return JSON.stringify([queryFilter.value, queriedInputs.value, selectedIds.value, rows.value])
}
function prepareDelete(mode: 'selected' | 'all'): void {
  if (!usesDevelopmentPreview.value || deleteMode.value || queryDirty.value || !queryFilter.value) return
  if (mode === 'selected' ? !selectedRows.value.length : !visibleRows.value.length) return
  deleteSnapshot.value = { mode, selected: selectedRows.value.map((row) => row.id), affected: affectedFor(mode).map((row) => row.id), fingerprint: deleteFingerprint() }
  deleteMode.value = mode
}
function cancelDelete(): void { deleteMode.value = null; deleteSnapshot.value = null }
function applyDelete(): void {
  const snapshot = deleteSnapshot.value
  if (!usesDevelopmentPreview.value || !snapshot || snapshot.mode !== deleteMode.value || queryDirty.value || snapshot.fingerprint !== deleteFingerprint()) {
    cancelDelete(); validationError.value = '刪除目標或查詢條件已變更，請重新查詢並確認。'; return
  }
  const ids = new Set(snapshot.affected)
  rows.value = rows.value.filter((row) => !ids.has(row.id))
  notice.value = `DEV 模擬刪除：選取 ${snapshot.selected.length} 列，依來源條件實際移除 ${snapshot.affected.length} 列。`
  selectedIds.value = []
  cancelDelete()
}
</script>

<template>
  <main v-if="usesDevelopmentPreview" class="event-log-page">
    <div :inert="!!deleteMode">
    <header class="page-head"><div><p class="eyebrow">SYS · SS401 · SYSTEM LOG</p><h1>事件記錄</h1><p>依條件查詢使用者事件並維護保留資料。</p></div><button class="quiet" @click="emit('close')">關閉</button></header>
    <div class="dev-note">DEV 假資料預覽 · {{ notice }}</div>

    <section class="filter-panel">
      <label>User No<input v-model="userIdInput" maxlength="10" placeholder="使用者代號" @keyup.enter="query" /></label>
      <label>Service Name<input v-model="serviceNameInput" maxlength="30" placeholder="服務名稱" @keyup.enter="query" /></label>
      <label>Key Field<input v-model="keyFieldInput" maxlength="1000" placeholder="欄位名稱" @keyup.enter="query" /></label>
      <label>Key Value<input v-model="keyValueInput" maxlength="1000" placeholder="前綴查詢" @keyup.enter="query" /></label>
      <label class="date-filter">From Date<input v-model="fromDateInput" type="datetime-local" step="1" /></label>
      <label class="date-filter">End Date<input v-model="toDateInput" type="datetime-local" step="1" /></label>
      <button class="primary" @click="query">查詢</button>
      <p v-if="queryDirty" class="validation-error">條件已變更，請重新查詢後再操作。</p>
      <p v-if="validationError" class="validation-error">{{ validationError }}</p>
    </section>

    <section class="panel list-panel">
      <div class="panel-title"><div><h2>Event Log</h2><small>{{ queryFilter ? `查詢結果 ${visibleRows.length} 筆` : '請設定條件後查詢' }}</small></div><div class="actions"><button :disabled="queryDirty || !queryFilter || !visibleRows.length" @click="selectAll">全選</button><button :disabled="queryDirty || !selectedRows.length" @click="confirmSelectedDelete">刪除選取</button><button class="danger" :disabled="queryDirty || !visibleRows.length" @click="confirmAllDelete">Delete All</button></div></div>
      <div class="table-wrap"><table><thead><tr><th><input type="checkbox" :checked="allVisibleSelected" :disabled="queryDirty || !visibleRows.length" @change="toggleAll" /></th><th>Record Date</th><th>User ID</th><th>Computer Name</th><th>Service Name</th><th>Key Field</th><th>Key Value</th><th>Description</th></tr></thead><tbody>
        <tr v-for="row in visibleRows" :key="row.id" :class="{ selected: selectedIds.includes(row.id) }" @click="toggleRow(row)"><td><input type="checkbox" :checked="selectedIds.includes(row.id)" :disabled="queryDirty" @click.stop @change="toggleRow(row)" /></td><td class="date-cell">{{ formatRecordDate(row.recordDate) }}</td><td>{{ row.userId }}</td><td>{{ row.computerName || '—' }}</td><td>{{ row.serviceName }}</td><td>{{ row.keyField || '—' }}</td><td class="key-cell">{{ row.keyValue || '—' }}</td><td class="description-cell">{{ row.description || '—' }}</td></tr>
        <tr v-if="queryFilter && !visibleRows.length"><td colspan="8" class="empty">沒有符合條件的 DEV 假資料。</td></tr><tr v-if="!queryFilter"><td colspan="8" class="empty">尚未查詢。</td></tr>
      </tbody></table></div>
      <div class="panel-foot"><span>結果依 RecordDate 由舊到新排序；來源沒有分頁。</span><span>Print 按鈕在來源 Designer 中隱藏。</span></div>
    </section>

    <footer class="source-foot">來源：STD `frmUserEventLog`（含 inline Designer）、Standard／Customer Production `wsSYS.LoadEventLog`／`DelEventLog`、Core `clsSYSUserLog`。本 DEV 頁不連 Service、Oracle 或 PostgreSQL；合成 id 不代表資料庫主鍵。</footer>

    </div>
    <div v-if="deleteMode" class="overlay" @click.self="cancelDelete"><section class="dialog"><p class="eyebrow">DELETE EVENT LOG</p><h2>{{ deleteMode === 'all' ? `刪除目前查詢條件的記錄（${visibleRows.length}）` : '刪除選取記錄' }}</h2><p v-if="deleteMode === 'selected'">選取 {{ selectedRows.length }} 列。舊 Service 使用 UserID、ServiceName 與 RecordDate 秒級條件，可能連帶刪除同秒事件。</p><p v-else>這會套用上次查詢條件；Key Value 查詢是前綴 LIKE，刪除則以原始輸入值做等號比較，可能只刪除部分查詢結果。</p><p>依來源刪除條件，本次實際影響 {{ deleteSnapshot?.affected.length ?? 0 }} 筆 DEV 合成記錄：{{ deleteSnapshot?.affected.join('、') || '無' }}。</p><footer class="dialog-actions"><button class="quiet" @click="cancelDelete">取消</button><button class="danger-button" @click="applyDelete">確認刪除</button></footer></section></div>
  </main>
  <main v-else class="preview-off">此模組只提供 DEV 假資料預覽。</main>
</template>

<style scoped>
.event-log-page{height:100%;overflow:auto;padding:22px 26px 26px;background:#f4f7fb;color:#17243a;font:14px/1.45 "Segoe UI",Arial,sans-serif}.page-head,.panel-title,.actions,.dialog-actions{display:flex;align-items:center;justify-content:space-between;gap:10px}.page-head{margin-bottom:14px}.page-head h1{margin:2px 0;font-size:26px}.page-head p{margin:3px 0;color:#64748b}.eyebrow{margin:0;color:#587399;font-size:11px;font-weight:700;letter-spacing:.11em}.dev-note{padding:10px 12px;border:1px solid #c9d9eb;border-radius:8px;background:#edf5ff;color:#31557b}.filter-panel{display:grid;grid-template-columns:repeat(4,minmax(150px,1fr));gap:12px;margin:14px 0;padding:14px;border:1px solid #d9e1eb;border-radius:9px;background:#fff}.filter-panel label{display:flex;flex-direction:column;gap:5px;color:#586b82;font-size:12px}.filter-panel input{min-width:0;border:1px solid #ccd6e2;border-radius:6px;padding:8px;background:#fff;color:#1d2d43;font:inherit}.filter-panel .date-filter input[type=datetime-local]{font-size:12px}.filter-panel button{align-self:end;justify-self:start}.validation-error{grid-column:1/-1;margin:0;color:#a32e31;font-size:12px}.panel{border:1px solid #d9e1eb;border-radius:9px;background:#fff;box-shadow:0 2px 8px #21354a0a}.panel-title{padding:13px 14px;border-bottom:1px solid #edf0f4}.panel-title h2{margin:0;font-size:16px}.panel-title small{display:block;color:#718096;font-size:11px}.actions button,button{border:1px solid #c7d2df;border-radius:6px;background:#fff;color:#24415e;padding:8px 12px;cursor:pointer;font:inherit}.actions button:hover,button:hover:not(:disabled){border-color:#7e9bb9;background:#f5f9fd}.primary{border-color:#225d9b;background:#225d9b;color:#fff}.actions .danger,.danger-button{color:#a32e31}.actions button:disabled,button:disabled{opacity:.45;cursor:not-allowed}.table-wrap{overflow:auto;max-height:calc(100% - 100px)}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th{text-align:left;background:#f7f9fc;color:#68798e;font-weight:600;position:sticky;top:0;z-index:1}td,th{padding:9px 10px;border-bottom:1px solid #edf0f4}tbody tr{cursor:pointer}tbody tr.selected{background:#eaf3ff}tbody tr:hover{background:#f5f9fe}.date-cell{font-variant-numeric:tabular-nums}.key-cell,.description-cell{max-width:260px;overflow:hidden;text-overflow:ellipsis}.empty{text-align:center;color:#8996a5;padding:28px}.panel-foot{display:flex;justify-content:space-between;gap:10px;padding:10px 13px;color:#7a899b;font-size:11px}.source-foot{padding-top:12px;color:#8290a1;font-size:11px}.overlay{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:22px;background:#14223788}.dialog{width:min(520px,95vw);padding:20px;border-radius:12px;background:#fff;box-shadow:0 18px 55px #10243d44}.dialog h2{margin:4px 0 14px;font-size:21px}.dialog p:not(.eyebrow){color:#5f7084}.dialog-actions{justify-content:flex-end;margin-top:15px;padding-top:12px;border-top:1px solid #edf0f4}.preview-off{height:100%;display:grid;place-items:center;color:#8290a1}@media(max-width:1000px){.filter-panel{grid-template-columns:repeat(2,minmax(160px,1fr))}}@media(max-width:620px){.event-log-page{padding:14px}.filter-panel{grid-template-columns:1fr}.panel-title{align-items:flex-start;flex-direction:column}.actions{flex-wrap:wrap}.panel-foot{flex-direction:column}}
</style>
