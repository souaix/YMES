<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type SerialMaxRow = { serialType: string; serialString: string; serialLength: number; decimalType: number; maxSerialNo: string | null; xxBu: string | null }
const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const serialTypes = ['MONO', 'LOTNO', 'ERFNO', 'COMPONENTNO']
const seedRows: SerialMaxRow[] = [
  { serialType: 'MONO', serialString: '2026', serialLength: 6, decimalType: 1, maxSerialNo: '12840', xxBu: null },
  { serialType: 'MONO', serialString: '2025', serialLength: 6, decimalType: 1, maxSerialNo: '980002', xxBu: null },
  { serialType: 'LOTNO', serialString: 'P1-26', serialLength: 5, decimalType: 1, maxSerialNo: '228', xxBu: 'DEV_BU1' },
  { serialType: 'LOTNO', serialString: 'FQ26', serialLength: 4, decimalType: 2, maxSerialNo: '4095', xxBu: null },
  { serialType: 'ERFNO', serialString: 'QC-26', serialLength: 5, decimalType: 1, maxSerialNo: '73', xxBu: null },
  { serialType: 'COMPONENTNO', serialString: 'C2026', serialLength: 7, decimalType: 3, maxSerialNo: '1379', xxBu: 'DEV_BU2' },
  { serialType: 'COMPONENTNO', serialString: 'LEGACY', serialLength: 5, decimalType: 1, maxSerialNo: '4294967296', xxBu: null },
  { serialType: 'ERFNO', serialString: 'NULL-MAX', serialLength: 4, decimalType: 1, maxSerialNo: null, xxBu: null },
]
const rows = ref<SerialMaxRow[]>(cloneRows(seedRows))
const selectedType = ref('MONO')
const queryType = ref('MONO')
const stringInput = ref('')
const queryString = ref('')
const hasQueried = ref(false)
const selectedKeys = ref<string[]>([])
const focusedKey = ref('')
const editOpen = ref(false)
const deleteConfirmOpen = ref(false)
const editingKey = ref('')
const editSnapshot = ref<SerialMaxRow | null>(null)
const deleteTargets = ref<SerialMaxRow[]>([])
const editBlocked = ref(false)
const newMaxValue = ref('')
const editError = ref('')
const notice = ref('DEV 合成資料；查詢、調整、刪除只在瀏覽器記憶體模擬，不呼叫 Service 或資料庫。')
const deletedCount = ref(0)

function cloneRows(source: SerialMaxRow[]): SerialMaxRow[] { return source.map((row) => ({ ...row })) }
function rowKey(row: SerialMaxRow): string { return JSON.stringify([row.serialType, row.serialString, row.serialLength, row.decimalType]) }
function baseName(decimalType: number): string { return ({ 1: 'Base 10', 2: 'Base 16', 3: 'Base 36', 4: 'Base 34' } as Record<number, string>)[decimalType] ?? `未知 (${decimalType})` }
const visibleRows = computed(() => hasQueried.value ? rows.value.filter((row) => row.serialType === queryType.value && (!queryString.value || row.serialString.includes(queryString.value))) : [])
const selectedRows = computed(() => visibleRows.value.filter((row) => selectedKeys.value.includes(rowKey(row))))
const focusedRow = computed(() => selectedRows.value.length === 1 ? selectedRows.value[0] : null)
const queryDirty = computed(() => hasQueried.value && (selectedType.value !== queryType.value || stringInput.value.trim() !== queryString.value))
const canEdit = computed(() => !!focusedRow.value && !queryDirty.value)
const maxInt32 = 2147483647n
const minInt32 = -2147483648n
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  editOpen.value = false; deleteConfirmOpen.value = false; rows.value = cloneRows(seedRows)
  selectedType.value = 'MONO'; queryType.value = 'MONO'; stringInput.value = ''; queryString.value = ''; hasQueried.value = false
  selectedKeys.value = []; focusedKey.value = ''; editingKey.value = ''; editSnapshot.value = null; deleteTargets.value = []
  newMaxValue.value = ''; editError.value = ''; editBlocked.value = false; deletedCount.value = 0
  notice.value = 'DEV 合成資料；查詢、調整、刪除只在瀏覽器記憶體模擬，不呼叫 Service 或資料庫。'
}, { flush: 'sync' })
watch(visibleRows, (visible) => {
  const valid = new Set(visible.map(rowKey)); selectedKeys.value = selectedKeys.value.filter((key) => valid.has(key))
  focusedKey.value = selectedKeys.value.length === 1 ? selectedKeys.value[0]! : ''
}, { flush: 'sync' })

function query(): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteConfirmOpen.value) return
  queryType.value = selectedType.value
  queryString.value = stringInput.value.trim()
  hasQueried.value = true
  focusedKey.value = visibleRows.value[0] ? rowKey(visibleRows.value[0]) : ''
  selectedKeys.value = focusedKey.value ? [focusedKey.value] : []
  notice.value = queryString.value ? `查詢 ${selectedType.value}；SerialString 包含「${queryString.value}」的 DEV 假資料。` : `查詢全部 ${selectedType.value} 的 DEV 假資料。`
}
function selectRow(row: SerialMaxRow): void { if (!usesDevelopmentPreview.value || editOpen.value || deleteConfirmOpen.value || queryDirty.value) return; focusedKey.value = rowKey(row); selectedKeys.value = [focusedKey.value] }
function toggleSelection(row: SerialMaxRow, event: Event): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteConfirmOpen.value || queryDirty.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  const key = rowKey(row)
  selectedKeys.value = target.checked ? [...new Set([...selectedKeys.value, key])] : selectedKeys.value.filter((value) => value !== key)
  focusedKey.value = selectedKeys.value.length === 1 ? selectedKeys.value[0]! : ''
}
function toggleAll(event: Event): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteConfirmOpen.value || queryDirty.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  const keys = visibleRows.value.map(rowKey)
  selectedKeys.value = target.checked ? keys : []
  focusedKey.value = selectedKeys.value.length === 1 ? selectedKeys.value[0]! : ''
}
function openEdit(): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteConfirmOpen.value || !canEdit.value) return
  const row = focusedRow.value
  if (!row) return
  editingKey.value = rowKey(row)
  editSnapshot.value = { ...row }
  editError.value = ''
  editBlocked.value = false
  if (row.maxSerialNo === null) {
    editError.value = 'MaxSerialNo 為 NULL；來源 Def 會以 Integer.Parse 讀取舊值，因此無法開啟編輯。'
    editOpen.value = true
    editBlocked.value = true
    newMaxValue.value = ''
    return
  }
  if (!/^-?\d+$/.test(row.maxSerialNo)) { editError.value = '舊值不是有效的 Int32 整數，無法編輯。'; editBlocked.value = true; editOpen.value = true; newMaxValue.value = ''; return }
  const oldValue = BigInt(row.maxSerialNo)
  if (oldValue > maxInt32 || oldValue < minInt32) {
    editError.value = '舊值超過 32 位元 Integer 範圍；來源 Def 的 Integer.Parse 會溢位，不能完成編輯。'
    editOpen.value = true
    editBlocked.value = true
    newMaxValue.value = ''
    return
  }
  newMaxValue.value = (oldValue + 1n).toString()
  editOpen.value = true
}
function saveEdit(): void {
  if (!usesDevelopmentPreview.value || !editOpen.value || deleteConfirmOpen.value || editBlocked.value) return
  const row = focusedRow.value
  if (queryDirty.value || !row || rowKey(row) !== editingKey.value || !editSnapshot.value || JSON.stringify(row) !== JSON.stringify(editSnapshot.value)) { editOpen.value = false; notice.value = '查詢條件或資料已變更，請重新選取。'; return }
  if (!/^\d+$/.test(newMaxValue.value)) { editError.value = 'New Max Value 必須是非負整數。'; return }
  const parsed = BigInt(newMaxValue.value)
  if (parsed > maxInt32) { editError.value = '新值超過來源 Service 的 Int32 上限 2147483647。'; return }
  const oldValue = row.maxSerialNo === null ? 0n : BigInt(row.maxSerialNo)
  if (parsed < oldValue) { editError.value = '新最大值不得低於舊最大值。舊 Form 允許相等。'; return }
  row.maxSerialNo = parsed.toString()
  editOpen.value = false
  editError.value = ''
  notice.value = `DEV 假資料已調整 ${row.serialType} / ${row.serialString} 的最大流水值；來源以 SerialType + SerialString + SerialLength + DecimalType 更新。`
  const key = rowKey(row)
  focusedKey.value = key
  selectedKeys.value = [key]
}
function removeSelected(): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteConfirmOpen.value || queryDirty.value) return
  const targets = selectedRows.value
  if (!targets.length) return
  selectedKeys.value = targets.map(rowKey)
  deleteTargets.value = cloneRows(targets)
  deleteConfirmOpen.value = true
}
function confirmDelete(): void {
  if (!usesDevelopmentPreview.value || !deleteConfirmOpen.value || editOpen.value) return
  const same = !queryDirty.value && deleteTargets.value.length === selectedRows.value.length && deleteTargets.value.every((snapshot, index) => JSON.stringify(snapshot) === JSON.stringify(selectedRows.value[index]))
  if (!same || !deleteTargets.value.length) { deleteConfirmOpen.value = false; deleteTargets.value = []; notice.value = '查詢條件或選取資料已變更，請重新確認。'; return }
  const keys = new Set(deleteTargets.value.map(rowKey))
  const countBefore = rows.value.length
  rows.value = rows.value.filter((row) => !keys.has(rowKey(row)))
  deletedCount.value = countBefore - rows.value.length
  selectedKeys.value = []
  deleteConfirmOpen.value = false
  deleteTargets.value = []
  hasQueried.value = true
  focusedKey.value = ''
  notice.value = `DEV 假資料已逐筆刪除 ${deletedCount.value} 筆；舊 Form 遇第一筆失敗會停止，之前成功的刪除不回復。`
}
function cancelDelete(): void { deleteConfirmOpen.value = false; deleteTargets.value = [] }
</script>

<template>
  <main v-if="usesDevelopmentPreview" class="serial-max-page">
    <div :inert="editOpen || deleteConfirmOpen">
    <header class="page-head"><div><p class="eyebrow">SYS · SS311 · ENGINEERING SETUP</p><h1>序號調整</h1><p>查詢並維護目前流水號最大值。</p></div><button class="quiet" @click="emit('close')">關閉</button></header>
    <div class="dev-note">DEV 假資料預覽 · {{ notice }}</div>

    <section class="query-panel"><label>Serial Type<select v-model="selectedType"><option v-for="type in serialTypes" :key="type" :value="type">{{ type }}</option></select></label><label>Serial String<input v-model="stringInput" maxlength="50" placeholder="部分字串" @keyup.enter="query" /></label><button class="primary" @click="query">查詢</button></section>
    <p v-if="queryDirty" role="status">查詢條件已變更，請重新查詢後操作。</p>

    <section class="panel list-panel"><div class="panel-title"><div><h2>流水號最大值</h2><small>{{ hasQueried ? `查詢結果 ${visibleRows.length} 筆` : '請選擇 Serial Type 後查詢' }}</small></div><div class="actions"><button :disabled="!canEdit" @click="openEdit">編輯最大值</button><button class="danger" :disabled="queryDirty || !selectedRows.length" @click="removeSelected">刪除</button></div></div>
      <div class="table-wrap"><table><thead><tr><th><input type="checkbox" :checked="!!visibleRows.length && selectedKeys.length === visibleRows.length" :disabled="!visibleRows.length || queryDirty" aria-label="全選目前查詢結果" @change="toggleAll" /></th><th>SerialType</th><th>SerialString</th><th>SerialLength</th><th>DecimalType</th><th>MaxSerialNo</th><th>XX_BU</th></tr></thead><tbody><tr v-for="row in visibleRows" :key="rowKey(row)" :class="{ selected: focusedKey === rowKey(row) }" @click="selectRow(row)"><td><input type="checkbox" :checked="selectedKeys.includes(rowKey(row))" :disabled="queryDirty" :aria-label="`選取 ${row.serialType} ${row.serialString} ${row.serialLength} ${row.decimalType}`" @click.stop @change="toggleSelection(row, $event)" /></td><td>{{ row.serialType }}</td><td class="mono">{{ row.serialString }}</td><td>{{ row.serialLength }}</td><td>{{ row.decimalType }} · {{ baseName(row.decimalType) }}</td><td class="numeric">{{ row.maxSerialNo ?? 'NULL' }}</td><td>{{ row.xxBu || '—' }}</td></tr><tr v-if="hasQueried && !visibleRows.length"><td colspan="7" class="empty">沒有符合條件的 DEV 假資料。</td></tr><tr v-if="!hasQueried"><td colspan="7" class="empty">尚未查詢。</td></tr></tbody></table></div>
      <div class="panel-foot"><span>可查 SerialType：MONO、LOTNO、ERFNO、COMPONENTNO</span><span>DecimalType 1/2/3/4：Base 10/16/36/34</span></div>
    </section>

    <footer class="source-foot">來源：STD frmSerialMaxAdjust／Def、wsSYS.Load/Edit/DelSerialCreateMax、clsSYSEng.Show/Edit/DelSerialCreateMax。此 DEV 頁不連 Service、Oracle 或 PostgreSQL。</footer>
    </div>

    <div v-if="editOpen" class="overlay" @click.self="editOpen = false"><section class="dialog" role="dialog" aria-modal="true" aria-label="編輯最大流水值"><header><div><p class="eyebrow">EDIT SERIAL MAX</p><h2>編輯最大流水值</h2></div><button class="quiet" @click="editOpen = false">✕</button></header><div class="form-grid"><label>SerialType<input :value="editSnapshot?.serialType" readonly /></label><label>SerialString<input :value="editSnapshot?.serialString" readonly /></label><label>SerialLength<input :value="editSnapshot?.serialLength" readonly /></label><label>DecimalType<input :value="editSnapshot ? baseName(editSnapshot.decimalType) : ''" readonly /></label><label>Old Max Value<input :value="editSnapshot?.maxSerialNo ?? 'NULL'" readonly /></label><label>New Max Value<input v-model="newMaxValue" inputmode="numeric" autocomplete="off" :disabled="editBlocked" @input="editError = ''" /></label></div><p v-if="editError" class="error">{{ editError }}</p><p v-else class="hint">預設值是舊值 + 1。來源只拒絕小於舊值，因此允許輸入相同值。</p><footer class="dialog-actions"><button class="quiet" @click="editOpen = false">取消</button><button :disabled="editBlocked" @click="saveEdit">確認</button></footer></section></div>
    <div v-if="deleteConfirmOpen" class="overlay" @click.self="cancelDelete"><section class="dialog confirm-dialog" role="dialog" aria-modal="true" aria-label="確認刪除最大流水值"><header><div><p class="eyebrow">DELETE SERIAL MAX</p><h2>確認刪除</h2></div></header><p>即將逐筆刪除 {{ deleteTargets.length }} 筆最大流水值記錄。遇到錯誤時，已成功的刪除不會復原。</p><ul><li v-for="row in deleteTargets" :key="rowKey(row)">{{ row.serialType }} / {{ row.serialString }} / {{ row.serialLength }} / {{ row.decimalType }} · {{ row.maxSerialNo ?? 'NULL' }}</li></ul><footer class="dialog-actions"><button class="quiet" @click="cancelDelete">取消</button><button class="danger-button" @click="confirmDelete">確認刪除</button></footer></section></div>
  </main>
  <main v-else class="preview-off">此模組只提供 DEV 假資料預覽。</main>
</template>

<style scoped>
.serial-max-page{height:100%;overflow:auto;padding:22px 26px 26px;background:#f4f7fb;color:#17243a;font:14px/1.45 "Segoe UI",Arial,sans-serif}.page-head,.panel-title,.actions,.query-panel,.dialog header,.dialog-actions{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-head{margin-bottom:14px}.page-head h1{margin:2px 0;font-size:26px}.page-head p{margin:3px 0;color:#64748b}.eyebrow{margin:0;color:#587399;font-size:11px;font-weight:700;letter-spacing:.11em}.dev-note{padding:10px 12px;border:1px solid #c9d9eb;border-radius:8px;background:#edf5ff;color:#31557b}.query-panel{justify-content:flex-start;margin:14px 0;padding:13px;border:1px solid #d9e1eb;border-radius:9px;background:#fff}.query-panel label,.form-grid label{display:flex;flex-direction:column;gap:5px;color:#586b82;font-size:12px}.query-panel select,.query-panel input,.form-grid input{min-width:190px;border:1px solid #ccd6e2;border-radius:6px;padding:8px;background:#fff;color:#1d2d43;font:inherit}.query-panel input{width:250px}.panel{border:1px solid #d9e1eb;border-radius:9px;background:#fff;box-shadow:0 2px 8px #21354a0a}.panel-title{padding:13px 14px;border-bottom:1px solid #edf0f4}.panel-title h2{margin:0;font-size:16px}.panel-title small{display:block;color:#718096;font-size:11px}.actions button,button{border:1px solid #c7d2df;border-radius:6px;background:#fff;color:#24415e;padding:8px 12px;cursor:pointer;font:inherit}.actions button:hover,button:hover:not(:disabled){border-color:#7e9bb9;background:#f5f9fd}.actions .danger,.danger-button{color:#a32e31}.primary{border-color:#225d9b;background:#225d9b;color:#fff}.actions button:disabled,button:disabled{opacity:.45;cursor:not-allowed}.table-wrap{overflow:auto}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th{text-align:left;background:#f7f9fc;color:#68798e;font-weight:600}td,th{padding:10px 11px;border-bottom:1px solid #edf0f4}tbody tr{cursor:pointer}tbody tr.selected{background:#eaf3ff}tbody tr:hover{background:#f5f9fe}.mono{font-family:Consolas,monospace}.numeric{text-align:right;font-variant-numeric:tabular-nums}.empty{text-align:center;color:#8996a5;padding:28px}.panel-foot{display:flex;justify-content:space-between;gap:10px;padding:10px 13px;color:#7a899b;font-size:11px}.source-foot{padding-top:12px;color:#8290a1;font-size:11px}.overlay{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:22px;background:#14223788}.dialog{width:min(620px,95vw);padding:20px;border-radius:12px;background:#fff;box-shadow:0 18px 55px #10243d44}.dialog header{align-items:flex-start;margin-bottom:16px}.dialog h2{margin:2px 0;font-size:21px}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(190px,1fr));gap:12px}.hint{color:#718096;font-size:12px}.error{color:#a32e31;font-size:12px}.dialog-actions{justify-content:flex-end;margin-top:15px;padding-top:12px;border-top:1px solid #edf0f4}.confirm-dialog{max-width:480px}.confirm-dialog>p{color:#5f7084}@media(max-width:700px){.serial-max-page{padding:14px}.query-panel{align-items:stretch;flex-direction:column}.query-panel input,.query-panel select{width:100%}.panel-title{align-items:flex-start;flex-direction:column}.form-grid{grid-template-columns:1fr}.panel-foot{flex-direction:column}}
</style>
