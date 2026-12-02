<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type SplitDetail = { itemNo: number; sourceType: string; serialLength: number; searchStart: number; decimalType: number; userDefine: string; serialCodeFlag: boolean; description: string; getData: number; functionName: string; padLeft: boolean }
type Mode = 'follow' | 'standard' | 'custom'

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUser = computed(() => props.currentUserNo?.trim() || 'DEV01')
const sourceTypes = ['Custom', 'Sequence Number', 'Year-1', 'Year-2', 'Year-4', 'Month-1', 'Month-2', 'Month-3', 'Day-1', 'Day-2', 'Week', 'MO No', 'Fab Code', 'MO Type Code', 'Product No', 'Product Code', 'Product Type Code', 'Function']
const functionFixtures = ['DEV_SYNTHETIC_SERIAL_FUNCTION']
const dateFixture = '2026-12-02'
const makeDetail = (itemNo: number, sourceType: string, serialLength: number, extra: Partial<SplitDetail> = {}): SplitDetail => ({ itemNo, sourceType, serialLength, searchStart: -1, decimalType: 1, userDefine: '', serialCodeFlag: true, description: '', getData: 0, functionName: '', padLeft: false, ...extra })
const seedDetails = [
  makeDetail(1, 'Y2', 2, { description: '年碼' }),
  makeDetail(2, 'M1', 1, { description: '月份碼' }),
  makeDetail(3, 'UD', 1, { userDefine: '-', description: '分批符號' }),
  makeDetail(4, 'SN', 3, { description: '分批流水號' }),
]
const details = ref<SplitDetail[]>(cloneDetails(seedDetails))
const mode = ref<Mode>('custom')
const savedMode = ref<Mode>('custom')
const savedDetails = ref<SplitDetail[]>(cloneDetails(seedDetails))
const selectedItemNos = ref<number[]>([1])
const focusedItemNo = ref<number | null>(1)
const editOpen = ref(false)
const editIndex = ref(-1)
const editSnapshot = ref<SplitDetail | null>(null)
const deleteTargets = ref<SplitDetail[]>([])
const deleteOpen = ref(false)
const saveError = ref('')
const notice = ref('DEV 合成規則；本頁修改只在瀏覽器記憶體模擬，不呼叫 Service 或資料庫。')
const serialSample = ref(102)
const editor = reactive<SplitDetail>(makeDetail(1, 'Sequence Number', 3))

function cloneDetails(rows: SplitDetail[]): SplitDetail[] { return rows.map((row) => ({ ...row })) }
function codeFor(sourceType: string): string {
  const codes: Record<string, string> = { Custom: 'UD', 'Sequence Number': 'SN', 'Year-1': 'Y1', 'Year-2': 'Y2', 'Year-4': 'Y4', 'Month-1': 'M1', 'Month-2': 'M2', 'Month-3': 'M3', 'Day-1': 'D1', 'Day-2': 'D2', Week: 'W2', 'MO No': 'MO', 'Fab Code': 'FC', 'MO Type Code': 'MTC', 'Product No': 'PN', 'Product Code': 'PC', 'Product Type Code': 'PTC', Function: 'FUN' }
  return codes[sourceType] ?? sourceType
}
function labelFor(sourceType: string): string {
  const labels: Record<string, string> = { UD: 'Custom', SN: 'Sequence Number', Y1: 'Year-1', Y2: 'Year-2', Y4: 'Year-4', M1: 'Month-1', M2: 'Month-2', M3: 'Month-3', D1: 'Day-1', D2: 'Day-2', W2: 'Week', MO: 'MO No', FC: 'Fab Code', MTC: 'MO Type Code', PN: 'Product No', PC: 'Product Code', PTC: 'Product Type Code', FUN: 'Function' }
  return labels[sourceType] ?? sourceType
}
function sampleFor(row: SplitDetail): string {
  const code = codeFor(row.sourceType)
  const value: Record<string, string> = { Y1: '6', Y2: '26', Y4: '2026', M1: 'C', M2: '12', M3: 'DEC', D1: 'V', D2: '02', W2: '49', UD: row.userDefine, SN: String(serialSample.value).padStart(row.serialLength, '0').slice(-row.serialLength), MO: 'MO260001', FC: 'FC', MTC: 'MT', PN: 'PN-001', PC: 'P1', PTC: 'PT', FUN: 'F' }
  const source = value[code] ?? 'DEV'
  if (row.getData === 1) return source
  if (row.getData === 2) return source.slice(-row.serialLength)
  return source.slice(Math.max(0, row.searchStart - 1), Math.max(0, row.searchStart - 1) + row.serialLength)
}
const orderedDetails = computed(() => [...details.value].sort((a, b) => a.itemNo - b.itemNo))
const sampleRule = computed(() => orderedDetails.value.filter((row) => row.serialCodeFlag).map(sampleFor).join(''))
const selectedDetail = computed(() => selectedItemNos.value.length === 1 ? details.value.find((row) => row.itemNo === selectedItemNos.value[0]) ?? null : null)
const editorSourceIsVariable = computed(() => ['Fab Code', 'MO No', 'MO Type Code', 'Product No', 'Product Code', 'Product Type Code'].includes(editor.sourceType))
const hasUnappliedChanges = computed(() => mode.value !== savedMode.value || JSON.stringify(details.value) !== JSON.stringify(savedDetails.value))
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  details.value = cloneDetails(seedDetails); savedDetails.value = cloneDetails(seedDetails)
  mode.value = 'custom'; savedMode.value = 'custom'; selectedItemNos.value = [1]; focusedItemNo.value = 1
  editOpen.value = false; editIndex.value = -1; editSnapshot.value = null; deleteOpen.value = false; deleteTargets.value = []
  Object.assign(editor, makeDetail(1, 'Sequence Number', 3)); serialSample.value = 102; saveError.value = ''
  notice.value = 'DEV 合成規則；本頁修改只在瀏覽器記憶體模擬，不呼叫 Service 或資料庫。'
}, { flush: 'sync' })
function fixedLength(sourceType: string): number {
  const lengths: Record<string, number> = { 'Year-1': 1, 'Year-2': 2, 'Year-4': 4, 'Month-1': 1, 'Month-2': 2, 'Month-3': 3, 'Day-1': 1, 'Day-2': 2, Week: 2 }
  return lengths[sourceType] ?? 0
}

function setMode(next: Mode): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteOpen.value) return
  mode.value = next
  notice.value = next === 'follow' ? '將新分批批號交由原批號規則續編；按套用後會停用並清除 SPLITLOTNO 明細。' : next === 'standard' ? '使用 SPLITLOTNO 明細，並在原批號後附加設定字元與流水號。' : '改由 InitNewSerialRuleSplitLot 使用本頁 SPLITLOTNO 明細與 Function 產生序號。'
}
function openAdd(): void {
  if (!usesDevelopmentPreview.value || mode.value === 'follow' || editOpen.value || deleteOpen.value) return
  if (details.value.length >= 99) { saveError.value = '規則明細最多 99 項。'; return }
  editIndex.value = -1
  editSnapshot.value = null
  Object.assign(editor, makeDetail(details.value.length + 1, 'Sequence Number', 1, { serialCodeFlag: false }))
  saveError.value = ''
  editOpen.value = true
}
function changeSource(event: Event): void {
  if (!usesDevelopmentPreview.value || !editOpen.value || deleteOpen.value) return
  const target = event.target
  if (!(target instanceof HTMLSelectElement)) return
  editor.sourceType = target.value
  editor.serialLength = target.value === 'Sequence Number' ? 1 : fixedLength(target.value) || 1
  editor.searchStart = editorSourceIsVariable.value || target.value === 'Function' ? 1 : -1
  editor.getData = editorSourceIsVariable.value || target.value === 'Function' ? 1 : 0
  editor.serialCodeFlag = target.value !== 'Sequence Number'
  if (target.value === 'Sequence Number') { editor.padLeft = false; editor.decimalType = 1 }
}
function openEdit(row?: SplitDetail): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteOpen.value) return
  const current = row ?? selectedDetail.value
  if (!current || mode.value === 'follow' || selectedItemNos.value.length !== 1 || selectedItemNos.value[0] !== current.itemNo) return
  editIndex.value = details.value.findIndex((item) => item.itemNo === current.itemNo)
  editSnapshot.value = { ...current }
  Object.assign(editor, current, { sourceType: labelFor(current.sourceType) })
  saveError.value = ''
  editOpen.value = true
}
function saveDetail(): void {
  if (!usesDevelopmentPreview.value || !editOpen.value || deleteOpen.value || mode.value === 'follow') return
  if (editIndex.value >= 0 && (!editSnapshot.value || JSON.stringify(details.value[editIndex.value]) !== JSON.stringify(editSnapshot.value))) {
    saveError.value = '來源項目已變更，請取消後重新選取。'; return
  }
  const type = editor.sourceType
  if (!type) { saveError.value = '請選擇資料來源。'; return }
  const years = ['Year-1', 'Year-2', 'Year-4', 'Y1', 'Y2', 'Y4']
  const months = ['Month-1', 'Month-2', 'Month-3', 'M1', 'M2', 'M3']
  const dateParts = ['Day-1', 'Day-2', 'Week', 'D1', 'D2', 'W2']
  const uniqueSources = ['Sequence Number', 'SN', ...dateParts, 'Fab Code', 'MO No', 'MO Type Code', 'Product No', 'Product Code', 'Product Type Code', 'FC', 'MO', 'MTC', 'PN', 'PC', 'PTC']
  const existing = details.value.filter((_, index) => index !== editIndex.value)
  const codesToCheck = new Set([type, codeFor(type)])
  if (years.includes(type) && existing.some((row) => years.includes(row.sourceType))) { saveError.value = '年份來源只能設定一項。'; return }
  if (months.includes(type) && existing.some((row) => months.includes(row.sourceType))) { saveError.value = '月份來源只能設定一項。'; return }
  if (uniqueSources.includes(type) && existing.some((row) => codesToCheck.has(row.sourceType) || uniqueSources.includes(row.sourceType) && codeFor(row.sourceType) === codeFor(type))) { saveError.value = '此資料來源只能設定一項。'; return }
  if (type === 'Sequence Number' && (!Number.isInteger(editor.serialLength) || editor.serialLength < 1 || editor.serialLength > 99)) { saveError.value = '流水號長度須為 1–99 的整數。'; return }
  const forbidden = ['~', '`', '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '_', '+', '=', '{', '}', '[', ']', '|', '\\', ':', ';', '"', "'", '<', '>', ',', '?', '/', 'enter']
  if (type === 'Custom' && (!editor.userDefine.trim() || forbidden.some((symbol) => editor.userDefine.includes(symbol)))) { saveError.value = '自訂文字必填，且不可包含來源程式列出的特殊符號。'; return }
  if ((editorSourceIsVariable.value || type === 'Function') && editor.getData !== 1 && (!Number.isInteger(editor.searchStart) || editor.searchStart < 1 || editor.searchStart > 99 || !Number.isInteger(editor.serialLength) || editor.serialLength < 1 || editor.serialLength > 99)) { saveError.value = '取碼起點與長度須為 1–99 的整數。'; return }
  if (type === 'Function' && !editor.functionName.trim()) { saveError.value = 'Function 名稱為必填。'; return }
  const usesStart = editorSourceIsVariable.value || type === 'Function'
  const row: SplitDetail = { ...editor, itemNo: editIndex.value < 0 ? details.value.length + 1 : details.value[editIndex.value].itemNo, sourceType: codeFor(type), serialLength: type === 'Custom' ? editor.userDefine.length : fixedLength(type) || editor.serialLength, searchStart: usesStart && editor.getData !== 1 ? editor.searchStart : -1, serialCodeFlag: type === 'Sequence Number' ? false : editor.serialCodeFlag }
  if (!Number.isInteger(row.serialLength) || row.serialLength < 1 || row.serialLength > 99) { saveError.value = '來源長度須為 1–99 的整數。'; return }
  if (editIndex.value < 0) details.value.push(row)
  else details.value.splice(editIndex.value, 1, row)
  reindex()
  focusedItemNo.value = row.itemNo
  selectedItemNos.value = [row.itemNo]
  editOpen.value = false
  editSnapshot.value = null
}
function reindex(): void { details.value.forEach((row, index) => { row.itemNo = index + 1 }) }
function toggleSelection(itemNo: number, event: Event): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteOpen.value || mode.value === 'follow') return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedItemNos.value = target.checked ? [...new Set([...selectedItemNos.value, itemNo])] : selectedItemNos.value.filter((value) => value !== itemNo)
  focusedItemNo.value = target.checked ? itemNo : (selectedItemNos.value.at(-1) ?? null)
}
function selectRow(row: SplitDetail): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteOpen.value || mode.value === 'follow') return
  focusedItemNo.value = row.itemNo; selectedItemNos.value = [row.itemNo]
}
function selectAll(event: Event): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteOpen.value || mode.value === 'follow') return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedItemNos.value = target.checked ? orderedDetails.value.map((row) => row.itemNo) : []
  focusedItemNo.value = selectedItemNos.value[0] ?? null
}
function openDelete(): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteOpen.value || mode.value === 'follow' || !selectedItemNos.value.length) return
  deleteTargets.value = selectedItemNos.value.map((no) => details.value.find((row) => row.itemNo === no)).filter((row): row is SplitDetail => Boolean(row)).map((row) => ({ ...row }))
  if (deleteTargets.value.length) deleteOpen.value = true
}
function removeSelected(): void {
  if (!usesDevelopmentPreview.value || !deleteOpen.value || editOpen.value || mode.value === 'follow') return
  const targets = deleteTargets.value
  const valid = targets.length === selectedItemNos.value.length && targets.every((row) => selectedItemNos.value.includes(row.itemNo) && JSON.stringify(details.value.find((item) => item.itemNo === row.itemNo)) === JSON.stringify(row))
  deleteOpen.value = false; deleteTargets.value = []
  if (!valid || !targets.length) { notice.value = '選取的項目已變更，請重新選取。'; return }
  details.value = details.value.filter((row) => !targets.some((target) => target.itemNo === row.itemNo))
  reindex()
  selectedItemNos.value = []
  focusedItemNo.value = null
}
function moveSelected(delta: number): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteOpen.value || mode.value === 'follow' || !selectedDetail.value) return
  const index = details.value.findIndex((row) => row.itemNo === selectedDetail.value!.itemNo)
  const next = index + delta
  if (index < 0 || next < 0 || next >= details.value.length) return
  const [row] = details.value.splice(index, 1)
  details.value.splice(next, 0, row)
  reindex()
  focusedItemNo.value = next + 1
  selectedItemNos.value = [next + 1]
}
function apply(): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteOpen.value) return
  if (mode.value !== 'follow' && (details.value.length > 99 || details.value.some((row) => !Number.isInteger(row.itemNo) || row.itemNo < 1 || row.itemNo > 99 || !Number.isInteger(row.serialLength) || row.serialLength < 1 || row.serialLength > 99 || !Number.isInteger(row.searchStart) || (row.searchStart !== -1 && (row.searchStart < 1 || row.searchStart > 99))))) { saveError.value = '明細編號、來源長度或取碼起點超出欄位範圍。'; return }
  if (mode.value !== 'follow' && !details.value.some((row) => codeFor(row.sourceType) === 'SN')) { saveError.value = '標準規則與自訂新分批規則都必須包含流水號。'; return }
  if (mode.value === 'follow') {
    details.value = []
    selectedItemNos.value = []; focusedItemNo.value = null
  }
  savedMode.value = mode.value === 'follow' ? 'follow' : mode.value
  savedDetails.value = cloneDetails(details.value)
  saveError.value = ''
  notice.value = mode.value === 'follow' ? 'DEV 假資料已套用：Basis Enable=0，明細清空。' : `DEV 假資料已套用：Basis Enable=${mode.value === 'custom' ? 2 : 1}，明細 ${details.value.length} 筆。舊程式先刪除明細、逐筆新增，再更新 Basis；失敗可能只完成一部分。`
}
function cancelChanges(): void {
  if (!usesDevelopmentPreview.value || editOpen.value || deleteOpen.value) return
  mode.value = savedMode.value
  details.value = cloneDetails(savedDetails.value)
  saveError.value = ''
  editOpen.value = false
  selectedItemNos.value = []; focusedItemNo.value = null
  notice.value = '已還原至上次套用的 DEV 假資料狀態。'
}
function nextSample(): void { if (usesDevelopmentPreview.value && !editOpen.value && !deleteOpen.value && mode.value !== 'follow') serialSample.value += 1 }
</script>

<template>
  <main v-if="usesDevelopmentPreview" class="split-page">
    <header class="page-head" :inert="editOpen || deleteOpen"><div><p class="eyebrow">SYS · SS310 · ENGINEERING SETUP</p><h1>分批序號規則</h1><p>管理拆批後 LotNo 的續編方式與序號組成。</p></div><button class="quiet" @click="emit('close')">關閉</button></header>
    <div class="dev-note">DEV 假資料預覽 · {{ notice }}</div>

    <section class="mode-panel" :inert="editOpen || deleteOpen">
      <div class="panel-title"><div><h2>分批編碼模式</h2><small>對應 SPLITLOTNO Basis.Enable：0、1、2</small></div><span class="audit">{{ currentUser }} · {{ dateFixture }}</span></div>
      <div class="mode-options">
        <label :class="{ active: mode === 'follow' }"><input v-model="mode" type="radio" value="follow" @change="setMode('follow')" /><span><strong>沿用批號編碼規則</strong><small>Apply 後停用 SPLITLOTNO 並清除自訂明細；拆批序號依既有 LotNo 規則續編。</small><b>Enable = 0</b></span></label>
        <label :class="{ active: mode === 'standard' }"><input v-model="mode" type="radio" value="standard" @change="setMode('standard')" /><span><strong>標準分批序號規則</strong><small>使用 SPLITLOTNO 明細，在原批號後附加設定元件及流水號。</small><b>Enable = 1</b></span></label>
        <label :class="{ active: mode === 'custom' }"><input v-model="mode" type="radio" value="custom" @change="setMode('custom')" /><span><strong>自訂新分批編碼規則</strong><small>改走 InitNewSerialRuleSplitLot 新生成路徑；輸出依 SPLITLOTNO 明細與可用 Function 決定。</small><b>Enable = 2</b></span></label>
      </div>
    </section>

    <section class="work-area">
      <div class="panel rule-panel" :inert="editOpen || deleteOpen"><div class="panel-title"><div><h2>SPLITLOTNO 組成項目</h2><small>固定 SerialType = SPLITLOTNO、SerialTypeNo = DEFAULT；依 ItemNo 順序拼接</small></div><button class="quiet" :disabled="mode === 'follow'" @click="nextSample">取下一個樣本</button></div>
        <div class="sample-row"><span>規則預覽</span><strong>{{ sampleRule || '尚未設定明細' }}</strong><small>測試流水數 {{ serialSample }}</small></div>
        <div class="table-wrap"><table><thead><tr><th><input type="checkbox" aria-label="全選目前項目" :disabled="mode === 'follow'" :checked="!!details.length && selectedItemNos.length === details.length" @change="selectAll" /></th><th>ItemNo</th><th>資料來源</th><th>長度</th><th>SearchStart</th><th>GetData</th><th>SerialCodeFlag</th><th>說明</th></tr></thead><tbody><tr v-for="row in orderedDetails" :key="row.itemNo" :class="{ selected: focusedItemNo === row.itemNo }" @click="selectRow(row)"><td><input type="checkbox" :aria-label="`選取項目 ${row.itemNo}`" :disabled="mode === 'follow'" :checked="selectedItemNos.includes(row.itemNo)" @click.stop @change="toggleSelection(row.itemNo, $event)" /></td><td>{{ row.itemNo }}</td><td>{{ labelFor(row.sourceType) }}</td><td>{{ row.serialLength }}</td><td>{{ row.searchStart }}</td><td>{{ row.getData === 1 ? '全部' : row.getData === 2 ? '右側' : '指定區段' }}</td><td>{{ row.serialCodeFlag ? 'Yes' : 'No' }}</td><td>{{ row.description || '—' }}</td></tr><tr v-if="!orderedDetails.length"><td colspan="8" class="empty">目前沒有規則明細</td></tr></tbody></table></div>
        <div class="actions"><button :disabled="mode === 'follow'" @click="openAdd">新增項目</button><button :disabled="mode === 'follow' || !selectedDetail" @click="openEdit()">編輯選取</button><button :disabled="mode === 'follow' || !selectedDetail" @click="moveSelected(-1)">上移</button><button :disabled="mode === 'follow' || !selectedDetail" @click="moveSelected(1)">下移</button><button class="danger" :disabled="mode === 'follow' || !selectedItemNos.length" @click="openDelete">刪除選取</button></div>
        <p class="form-hint">目前 {{ hasUnappliedChanges ? '有尚未套用的 DEV 草稿變更' : '內容與上次套用狀態相同' }} · 上次套用模式：{{ savedMode === 'follow' ? '沿用 LotNo' : savedMode === 'standard' ? '標準規則' : '自訂新分批規則' }} · {{ savedDetails.length }} 個明細</p>
      </div>

      <aside class="panel editor-panel" :inert="deleteOpen"><div class="panel-title"><div><h2>項目編輯</h2><small>{{ mode === 'follow' ? '沿用 LotNo 模式會停用編輯' : editOpen ? (editIndex < 0 ? '新增來源項目' : '修改來源項目') : '選取項目後按「編輯選取」' }}</small></div></div>
        <div v-if="editOpen && mode !== 'follow'" class="editor-form">
          <label>資料來源<select :value="editor.sourceType" @change="changeSource"><option value="">選擇來源</option><option v-for="source in sourceTypes" :key="source" :value="source">{{ source }}</option></select></label>
          <template v-if="editor.sourceType === 'Sequence Number'"><label>流水號長度<input v-model.number="editor.serialLength" type="number" min="1" max="99" /></label><label>補零<select v-model="editor.padLeft"><option :value="true">左側補零</option><option :value="false">不補零</option></select></label><label class="disabled-field">進位方式<select v-model.number="editor.decimalType" disabled><option :value="1">Decimal</option><option :value="2">Hex</option><option :value="3">Base 34</option><option :value="4">Base 36</option></select><small>原生畫面所有進位單選項均停用。</small></label></template>
          <template v-else-if="editor.sourceType === 'Custom'"><label>自訂內容<input v-model="editor.userDefine" maxlength="50" placeholder="允許一般字元、減號與句號" /></label></template>
          <template v-else-if="editorSourceIsVariable"><label>取碼方式<select v-model.number="editor.getData"><option :value="0">指定區段</option><option :value="1">取得全部</option><option :value="2">從右側取碼</option></select></label><label v-if="editor.getData !== 1">SearchStart<input v-model.number="editor.searchStart" type="number" min="1" max="99" /></label><label v-if="editor.getData !== 1">取碼長度<input v-model.number="editor.serialLength" type="number" min="1" max="99" /></label></template>
          <template v-else-if="editor.sourceType === 'Function'"><label>Function 名稱<select v-model="editor.functionName"><option value="">選擇函式</option><option v-for="fn in functionFixtures" :key="fn" :value="fn">{{ fn }}</option></select><small>來源由 LoadSerialNoFunctionName 反射載入；此選項為 DEV 假資料。</small></label><label>取碼方式<select v-model.number="editor.getData"><option :value="0">指定區段</option><option :value="1">取得全部</option></select></label><label v-if="editor.getData !== 1">SearchStart<input v-model.number="editor.searchStart" type="number" min="1" max="99" /></label><label v-if="editor.getData !== 1">取碼長度<input v-model.number="editor.serialLength" type="number" min="1" max="99" /></label></template>
          <template v-else><label>長度（依來源固定）<input :value="fixedLength(editor.sourceType)" readonly /></label></template>
          <label class="check-field"><input v-model="editor.serialCodeFlag" type="checkbox" :disabled="editor.sourceType === 'Sequence Number'" /> 將來源值串入新批號</label>
          <label>項目說明<input v-model="editor.description" maxlength="255" /></label>
          <div class="actions"><button @click="saveDetail">{{ editIndex < 0 ? '加入項目' : '更新項目' }}</button><button class="quiet" @click="editOpen = false">取消編輯</button></div>
          <p v-if="saveError" class="error">{{ saveError }}</p>
        </div>
        <div v-else class="editor-idle"><div class="idle-icon">⌘</div><p>{{ mode === 'follow' ? '此模式使用 LotNo 原序號規則，不編輯 SPLITLOTNO 明細。' : '選擇新增項目或編輯清單中的來源項目。' }}</p><small>序號元件會依 ItemNo 順序組合；只有 SerialCodeFlag=Yes 的元件會串入輸出字串。</small></div>
      </aside>
    </section>
    <p v-if="saveError && !editOpen" class="error" role="alert">{{ saveError }}</p>
    <section class="bottom-bar" :inert="editOpen || deleteOpen"><div><strong>Basis</strong><span>SerialType: SPLITLOTNO</span><span>SerialTypeNo: DEFAULT</span><span>目前 Enable: {{ mode === 'follow' ? 0 : mode === 'standard' ? 1 : 2 }}</span></div><div class="actions"><button class="quiet" @click="cancelChanges">取消</button><button class="primary" @click="apply">套用</button></div></section>
    <div v-if="deleteOpen" class="delete-backdrop"><section class="delete-dialog" role="dialog" aria-modal="true" aria-label="確認刪除項目"><h2>確認刪除項目</h2><p>將刪除以下合成項目：</p><ul><li v-for="row in deleteTargets" :key="row.itemNo">{{ row.itemNo }} · {{ labelFor(row.sourceType) }} · {{ row.description || '—' }}</li></ul><div class="actions"><button @click="deleteOpen = false; deleteTargets = []">取消</button><button class="danger" @click="removeSelected">確認刪除</button></div></section></div>
    <footer class="source-foot">來源：STD SS_SerialSplitLot Form／Designer、wsSYS Serial Rule methods、clsSYSEng.InitSplitLotNo／InitNewSerialRuleSplitLot。未連 API、Oracle 或 PostgreSQL。</footer>
  </main>
  <main v-else class="preview-off">此模組只提供 DEV 假資料預覽。</main>
</template>

<style scoped>
.split-page{height:100%;overflow:auto;padding:22px 26px 24px;background:#f4f7fb;color:#17243a;font:14px/1.45 "Segoe UI",Arial,sans-serif}.page-head,.panel-title,.bottom-bar,.bottom-bar>div,.actions{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-head{margin-bottom:14px}.page-head h1{margin:2px 0;font-size:26px}.page-head p{margin:3px 0;color:#64748b}.eyebrow{margin:0;color:#587399;font-size:11px;font-weight:700;letter-spacing:.11em}.dev-note{padding:10px 12px;border:1px solid #c9d9eb;border-radius:8px;background:#edf5ff;color:#31557b}.panel{border:1px solid #d9e1eb;border-radius:9px;background:#fff;box-shadow:0 2px 8px #21354a0a}.panel-title{padding:13px 14px;border-bottom:1px solid #edf0f4}.panel-title h2{margin:0;font-size:16px}.panel-title small,.audit,.table-wrap small{display:block;color:#718096;font-size:11px}.audit{white-space:nowrap}.mode-panel{margin-top:14px}.mode-options{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:10px;padding:13px}.mode-options label{display:flex;align-items:flex-start;gap:10px;padding:14px;border:1px solid #dfe6ee;border-radius:8px;background:#fff;cursor:pointer}.mode-options label.active{border-color:#4383bd;background:#f0f7ff;box-shadow:inset 0 0 0 1px #4383bd}.mode-options input{margin:3px 0 0;accent-color:#286ba5}.mode-options span{display:grid;gap:6px}.mode-options strong{color:#284d70}.mode-options small{min-height:39px;color:#6a7a8f}.mode-options b{color:#225d9b;font-size:11px}.work-area{display:grid;grid-template-columns:minmax(550px,1.7fr) minmax(285px,.8fr);gap:14px;margin-top:14px}.rule-panel,.editor-panel{min-width:0}.sample-row{display:flex;align-items:center;gap:12px;padding:11px 14px;background:#f6f9fc;color:#687a8d}.sample-row strong{flex:1;color:#1f4e7c;font:600 16px Consolas,monospace;word-break:break-all}.sample-row small{white-space:nowrap}.table-wrap{overflow:auto}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th{text-align:left;background:#f7f9fc;color:#68798e;font-weight:600}td,th{padding:9px 8px;border-bottom:1px solid #edf0f4}tbody tr{cursor:pointer}tbody tr.selected{background:#eaf3ff}tbody tr:hover{background:#f5f9fe}.empty{text-align:center;color:#8996a5;padding:24px}.actions{display:flex;flex-wrap:wrap;padding:12px 14px}.actions button,button{border:1px solid #c7d2df;border-radius:6px;background:#fff;color:#24415e;padding:8px 12px;cursor:pointer;font:inherit}.actions button:hover,button:hover:not(:disabled){border-color:#7e9bb9;background:#f5f9fd}.actions .danger{color:#a32e31}.actions button:disabled,button:disabled{opacity:.45;cursor:not-allowed}.quiet{background:#f9fbfd}.primary{border-color:#225d9b;background:#225d9b;color:#fff}.form-hint{padding:0 14px 12px;color:#8290a1;font-size:11px}.editor-form{display:grid;gap:11px;padding:14px}.editor-form label{display:flex;flex-direction:column;gap:5px;color:#586b82;font-size:12px}.editor-form input,.editor-form select{width:100%;border:1px solid #ccd6e2;border-radius:6px;padding:8px;background:#fff;color:#1d2d43;font:inherit}.editor-form .check-field{flex-direction:row;align-items:center}.editor-form .check-field input{width:auto}.editor-form .disabled-field{opacity:.7}.editor-form small{color:#8290a1;font-size:10px}.editor-idle{display:grid;place-items:center;gap:9px;min-height:260px;padding:25px;text-align:center;color:#738398}.editor-idle p{margin:0}.editor-idle small{max-width:300px;color:#93a0af}.idle-icon{display:grid;place-items:center;width:40px;height:40px;border-radius:50%;background:#edf4fb;color:#3b709f;font-size:20px}.error{margin:0;color:#a32e31;font-size:12px}.bottom-bar{position:sticky;bottom:0;margin-top:14px;padding:11px 13px;border:1px solid #d9e1eb;border-radius:9px;background:#fffffff2;box-shadow:0 -5px 14px #18324a0b}.bottom-bar>div:first-child{justify-content:flex-start;flex-wrap:wrap;color:#607188;font-size:11px}.bottom-bar strong{color:#274d75}.source-foot{padding-top:11px;color:#8290a1;font-size:11px}.preview-off{padding:24px;color:#64748b}@media(max-width:1100px){.work-area{grid-template-columns:1fr}.mode-options{grid-template-columns:1fr}.mode-options small{min-height:0}}@media(max-width:700px){.split-page{padding:14px}.bottom-bar{align-items:flex-start;flex-direction:column}.sample-row{align-items:flex-start;flex-direction:column}.audit{white-space:normal}}
.delete-backdrop{position:fixed;inset:0;z-index:2000;display:grid;place-items:center;padding:20px;background:#10253c80}.delete-dialog{width:min(480px,95vw);max-height:85vh;overflow:auto;padding:20px;border-radius:10px;background:#fff;box-shadow:0 18px 60px #081a2e55}.delete-dialog h2{margin:0 0 10px}.delete-dialog .actions{justify-content:flex-end}
</style>
