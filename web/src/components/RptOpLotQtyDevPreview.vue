<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type FilterKey = 'psNo' | 'opNo' | 'roNo' | 'moNo' | 'productNo' | 'customerNo' | 'baseLotNo' | 'lotNo'
type LotStateRow = {
  roNo: string; itemNo: number; moNo: string; productNo: string; productVersion: string; productName: string
  customerNo: string; baseLotNo: string; lotNo: string; psNo: string; opNo: string; opName: string; opOrder: number
  curQty: number; status: number; wipDate: string
}
type LookupOption = { value: string; description: string; secondary?: string }

const emit = defineEmits<{ close: [] }>()
const filterKeys: FilterKey[] = ['psNo', 'opNo', 'roNo', 'moNo', 'productNo', 'customerNo', 'baseLotNo', 'lotNo']
const sourceRows: LotStateRow[] = [
  { roNo: 'RO-2611062', itemNo: 10, moNo: 'MO-2612031', productNo: 'PRD-AX410', productVersion: 'C02', productName: '電源控制模組', customerNo: 'C-1008', baseLotNo: 'BL-2612031-A', lotNo: 'LOT-2612031-01', psNo: 'PS-SMT-A', opNo: 'OP-110', opName: '錫膏印刷', opOrder: 10, curQty: 480.25, status: 1, wipDate: '2026-11-27T08:10' },
  { roNo: 'RO-2611062', itemNo: 10, moNo: 'MO-2612031', productNo: 'PRD-AX410', productVersion: 'C02', productName: '電源控制模組', customerNo: 'C-1008', baseLotNo: 'BL-2612031-A', lotNo: 'LOT-2612031-01', psNo: 'PS-SMT-A', opNo: 'OP-120', opName: 'SMT 貼片', opOrder: 20, curQty: 472, status: 0, wipDate: '2026-11-27T08:10' },
  { roNo: 'RO-2611062', itemNo: 10, moNo: 'MO-2612031', productNo: 'PRD-AX410', productVersion: 'C02', productName: '電源控制模組', customerNo: 'C-1008', baseLotNo: 'BL-2612031-A', lotNo: 'LOT-2612031-02', psNo: 'PS-SMT-A', opNo: 'OP-110', opName: '錫膏印刷', opOrder: 10, curQty: 240, status: 2, wipDate: '2026-11-27T08:10' },
  { roNo: 'RO-2611114', itemNo: 20, moNo: 'MO-2612088', productNo: 'PRD-BX220', productVersion: 'B01', productName: '光學感測板', customerNo: 'C-2031', baseLotNo: 'BL-2612088-B', lotNo: 'LOT-2612088-01', psNo: 'PS-ASSY-B', opNo: 'OP-510', opName: '組裝', opOrder: 10, curQty: 128.5, status: 3, wipDate: '2026-11-29T09:30' },
  { roNo: 'RO-2611114', itemNo: 20, moNo: 'MO-2612088', productNo: 'PRD-BX220', productVersion: 'B01', productName: '光學感測板', customerNo: 'C-2031', baseLotNo: 'BL-2612088-B', lotNo: 'LOT-2612088-01', psNo: 'PS-ASSY-B', opNo: 'OP-520', opName: '回焊', opOrder: 20, curQty: 126, status: 1, wipDate: '2026-11-29T09:30' },
  { roNo: 'RO-2611149', itemNo: 10, moNo: 'MO-2612150', productNo: 'PRD-CX105', productVersion: 'A03', productName: '介面基板', customerNo: 'C-0310', baseLotNo: 'BL-2612150-C', lotNo: 'LOT-2612150-01', psNo: 'PS-SMT-A', opNo: 'OP-110', opName: '錫膏印刷', opOrder: 10, curQty: 300, status: 31, wipDate: '2026-12-01T14:20' },
  { roNo: 'RO-2611149', itemNo: 10, moNo: 'MO-2612150', productNo: 'PRD-CX105', productVersion: 'A03', productName: '介面基板', customerNo: 'C-0310', baseLotNo: 'BL-2612150-C', lotNo: 'LOT-2612150-01', psNo: 'PS-SMT-A', opNo: 'OP-120', opName: 'SMT 貼片', opOrder: 20, curQty: 286.75, status: 0, wipDate: '2026-12-01T14:20' },
  { roNo: 'RO-2611180', itemNo: 30, moNo: 'MO-2612206', productNo: 'PRD-DX008', productVersion: 'A01', productName: '控制繼電器', customerNo: 'C-2031', baseLotNo: 'BL-2612206-D', lotNo: 'LOT-2612206-01', psNo: 'PS-TEST-D', opNo: 'OP-330', opName: '功能測試', opOrder: 10, curQty: 160, status: 5, wipDate: '2026-12-02T07:50' },
]
const labels: Record<FilterKey, string> = { psNo: 'PS No', opNo: 'OP No', roNo: 'RO No', moNo: 'MO No', productNo: 'Product No', customerNo: 'Customer No', baseLotNo: 'Base Lot No', lotNo: 'Lot No' }
const filters = reactive<Record<FilterKey, string>>({ psNo: 'PS-SMT-A', opNo: '', roNo: '', moNo: '', productNo: '', customerNo: '', baseLotNo: '', lotNo: '' })
const enabled = reactive<Record<FilterKey, boolean>>({ psNo: true, opNo: false, roNo: false, moNo: false, productNo: false, customerNo: false, baseLotNo: false, lotNo: false })
const dates = reactive({ fromOn: true, from: '2026-10-02T00:00', toOn: true, to: '2026-12-02T23:59' })
const resultRows = ref<LotStateRow[]>([])
const hasQueried = ref(false)
const notice = ref('預設工序段為 PS-SMT-A，WIP 日期範圍預設最近兩個月。調整條件後按「查詢」。')
const error = ref('')
const pickerKey = ref<FilterKey | null>(null)
const pickerSearch = ref('')

const lookups: Record<FilterKey, LookupOption[]> = {
  psNo: [{ value: 'PS-SMT-A', description: 'SMT 製程段' }, { value: 'PS-ASSY-B', description: '組裝製程段' }, { value: 'PS-TEST-D', description: '測試製程段' }],
  opNo: [...new Map(sourceRows.map((row) => [row.opNo, { value: row.opNo, description: row.opName, secondary: row.psNo }])).values()],
  roNo: [...new Map(sourceRows.map((row) => [row.roNo, { value: row.roNo, description: `Item ${row.itemNo}`, secondary: row.moNo }])).values()],
  moNo: [...new Map(sourceRows.map((row) => [row.moNo, { value: row.moNo, description: row.productNo, secondary: row.productName }])).values()],
  productNo: [...new Map(sourceRows.map((row) => [row.productNo, { value: row.productNo, description: row.productName, secondary: `版本 ${row.productVersion}` }])).values()],
  customerNo: [...new Map(sourceRows.map((row) => [row.customerNo, { value: row.customerNo, description: '客戶' }])).values()],
  baseLotNo: [...new Map(sourceRows.map((row) => [row.baseLotNo, { value: row.baseLotNo, description: row.productNo, secondary: row.moNo }])).values()],
  lotNo: [...new Map(sourceRows.map((row) => [row.lotNo, { value: row.lotNo, description: row.productNo, secondary: row.opNo }])).values()],
}
const pickerOptions = computed(() => {
  const key = pickerKey.value
  if (!key) return []
  const needle = pickerSearch.value.trim().toLocaleLowerCase()
  return lookups[key].filter((option) => `${option.value} ${option.description} ${option.secondary ?? ''}`.toLocaleLowerCase().includes(needle))
})
const operationColumns = computed(() => [...new Map(resultRows.value.map((row) => [row.opNo, { opNo: row.opNo, opName: row.opName, order: row.opOrder }])).values()].sort((a, b) => a.order - b.order || a.opNo.localeCompare(b.opNo)))
const statusLabels: Record<number, string> = { 0: 'Queue', 1: 'Run', 2: 'Wait', 3: 'Hold', 4: 'Complete', 5: 'OS', 31: 'HoldBank' }
const totalQuantity = computed(() => resultRows.value.reduce((sum, row) => sum + row.curQty, 0))

function setFilter(key: FilterKey, value: string) {
  if (key === 'productNo' && value.trim() !== filters.productNo.trim()) productVersion.value = ''
  filters[key] = value
  enabled[key] = key === 'psNo' || value.trim() !== '' || (key === 'roNo' && roItemNo.value.trim() !== '')
}
function toggleFilter(key: FilterKey, checked: boolean) {
  enabled[key] = key === 'psNo' || checked
  if (!checked && key !== 'psNo') {
    filters[key] = ''
    if (key === 'roNo') roItemNo.value = ''
    if (key === 'productNo') productVersion.value = ''
  }
}
function setItemNo(value: string) {
  roItemNo.value = value
  enabled.roNo = filters.roNo.trim() !== '' || value.trim() !== ''
}
function openPicker(key: FilterKey) {
  pickerKey.value = key
  pickerSearch.value = ''
}
function chooseOption(option: LookupOption) {
  const key = pickerKey.value
  if (!key) return
  setFilter(key, option.value)
  if (key === 'productNo') {
    const row = sourceRows.find((candidate) => candidate.productNo === option.value)
    productVersion.value = row?.productVersion ?? ''
  }
  if (key === 'roNo') {
    const row = sourceRows.find((candidate) => candidate.roNo === option.value)
    filters.roNo = option.value
    roItemNo.value = row?.itemNo.toString() ?? ''
    enabled.roNo = true
  }
  pickerKey.value = null
}
const roItemNo = ref('')
const productVersion = ref('')
watch([filters, enabled, dates, roItemNo, productVersion], () => {
  if (hasQueried.value) notice.value = '條件已變更；目前顯示上次查詢結果，請重新查詢。'
}, { deep: true, flush: 'sync' })
function clearCriteria() {
  for (const key of Object.keys(filters) as FilterKey[]) filters[key] = key === 'psNo' ? 'PS-SMT-A' : ''
  Object.assign(enabled, { psNo: true, opNo: false, roNo: false, moNo: false, productNo: false, customerNo: false, baseLotNo: false, lotNo: false })
  roItemNo.value = ''
  productVersion.value = ''
  dates.fromOn = true
  dates.from = '2026-10-02T00:00'
  dates.toOn = true
  dates.to = '2026-12-02T23:59'
  error.value = ''
  resultRows.value = []
  hasQueried.value = false
  notice.value = '預設工序段為 PS-SMT-A，WIP 日期範圍預設最近兩個月。調整條件後按「查詢」。'
}
function query() {
  error.value = ''
  notice.value = ''
  resultRows.value = []
  hasQueried.value = false
  if (!filters.psNo.trim()) {
    error.value = 'PS No 不可空白。'
    return
  }
  if ((filters.roNo.trim() || roItemNo.value.trim()) && (!filters.roNo.trim() || !roItemNo.value.trim() || !/^\d+$/.test(roItemNo.value.trim()))) {
    error.value = 'RO No 與數字格式的 Item No 必須一起輸入。'
    return
  }
  const from = dates.fromOn && dates.from ? new Date(dates.from).getTime() : Number.NEGATIVE_INFINITY
  const to = dates.toOn && dates.to ? new Date(dates.to).getTime() : Number.POSITIVE_INFINITY
  if (from > to) {
    error.value = 'WIP Date 起始時間不可晚於結束時間。'
    return
  }
  const prefixMatch = (source: string, value: string) => source.toLocaleLowerCase().startsWith(value.trim().toLocaleLowerCase())
  resultRows.value = sourceRows.filter((row) => {
    if (!prefixMatch(row.psNo, filters.psNo)) return false
    if (enabled.opNo && filters.opNo && !prefixMatch(row.opNo, filters.opNo)) return false
    if (enabled.roNo && filters.roNo.trim() && (row.roNo !== filters.roNo.trim() || row.itemNo !== Number(roItemNo.value.trim()))) return false
    if (enabled.moNo && filters.moNo && !prefixMatch(row.moNo, filters.moNo)) return false
    if (enabled.productNo && filters.productNo && (!prefixMatch(row.productNo, filters.productNo) || (productVersion.value && row.productVersion !== productVersion.value))) return false
    if (enabled.customerNo && filters.customerNo && !prefixMatch(row.customerNo, filters.customerNo)) return false
    if (enabled.baseLotNo && filters.baseLotNo && !prefixMatch(row.baseLotNo, filters.baseLotNo)) return false
    if (enabled.lotNo && filters.lotNo && !prefixMatch(row.lotNo, filters.lotNo)) return false
    const date = new Date(row.wipDate).getTime()
    return date >= from && date <= to
  }).sort((a, b) => a.productNo.localeCompare(b.productNo) || a.lotNo.localeCompare(b.lotNo) || a.opOrder - b.opOrder)
  hasQueried.value = true
  notice.value = resultRows.value.length ? `查詢完成：${resultRows.value.length} 筆批次工序狀態。` : '查無符合條件的在製批次。'
}
function quantityFor(row: LotStateRow, opNo: string) { return row.opNo === opNo ? row.curQty.toLocaleString('en-US', { maximumFractionDigits: 4 }) : '—' }
</script>

<template>
  <main class="rt303-page">
    <header class="page-head">
      <div><p class="eyebrow">RPT / RT303 · DEV 假資料</p><h1>作業站生產現況查詢</h1><p class="subhead">依製程段與日期查看在製批次在各工序的目前數量</p></div>
      <button class="quiet-button" type="button" @click="emit('close')">返回 MES</button>
    </header>
    <aside class="fixture-banner"><strong>DEV fixture</strong><span>資料為合成內容；查詢、Lookup、清除條件皆在瀏覽器記憶體中執行，不呼叫 Service 或正式 API。</span></aside>

    <section class="query-card" aria-labelledby="criteria-title">
      <div class="section-head"><div><h2 id="criteria-title">Query</h2><p>PS No 為必填並固定套用；RO No 和 Item No 需成對輸入。</p></div></div>
      <div class="filter-grid">
        <div v-for="key in filterKeys" :key="key" class="filter-row">
          <label class="check-label"><input :checked="enabled[key]" :disabled="key === 'psNo'" type="checkbox" @change="toggleFilter(key, ($event.target as HTMLInputElement).checked)"><span>{{ labels[key] }}</span></label>
          <input :value="filters[key]" :aria-label="labels[key]" :placeholder="key === 'psNo' ? '必填' : '前綴查詢'" @input="setFilter(key, ($event.target as HTMLInputElement).value)">
          <button class="lookup-button" type="button" @click="openPicker(key)">選取</button>
          <input v-if="key === 'roNo'" :value="roItemNo" class="item-input" inputmode="numeric" aria-label="Item No" placeholder="Item No" @input="setItemNo(($event.target as HTMLInputElement).value)">
          <input v-if="key === 'productNo'" v-model="productVersion" class="version-input" aria-label="Product Version" placeholder="Version">
        </div>
      </div>
      <div class="date-grid">
        <label class="date-toggle"><input v-model="dates.fromOn" type="checkbox"><span>WIP Date From</span></label><input v-model="dates.from" type="datetime-local" aria-label="WIP Date From">
        <label class="date-toggle"><input v-model="dates.toOn" type="checkbox"><span>To</span></label><input v-model="dates.to" type="datetime-local" aria-label="WIP Date To">
      </div>
      <div class="query-actions"><p :class="{ 'has-error': error }" role="status" aria-live="polite">{{ error || notice }}</p><div><button class="quiet-button" type="button" @click="clearCriteria">清除條件</button><button class="primary-button" type="button" @click="query">查詢</button></div></div>
    </section>

    <section class="result-card" aria-labelledby="result-title">
      <header class="result-head"><div><h2 id="result-title">OP State by Lot</h2><p>依 Product No 分組；工序欄依查詢結果動態產生。</p></div><div class="summary"><strong>{{ resultRows.length }}</strong><span>列</span><strong>{{ totalQuantity.toLocaleString('en-US', { maximumFractionDigits: 4 }) }}</strong><span>列合計</span></div></header>
      <div v-if="!hasQueried" class="empty-state">設定條件後按「查詢」。</div>
      <div v-else-if="!resultRows.length" class="empty-state">沒有符合條件的資料。</div>
      <div v-else class="table-scroll"><table><thead><tr><th>Product No</th><th>Product Name</th><th>MO No</th><th>Lot No</th><th v-for="operation in operationColumns" :key="operation.opNo"><span>{{ operation.opNo }}</span><small>{{ operation.opName }}</small></th><th>Status</th><th>WIP Date</th></tr></thead><tbody><tr v-for="(row, index) in resultRows" :key="`${row.lotNo}-${row.opNo}-${row.status}`" :class="{ stripe: index % 5 === 1 }"><td class="code-cell">{{ row.productNo }}</td><td>{{ row.productName }}</td><td class="code-cell">{{ row.moNo }}</td><td class="code-cell">{{ row.lotNo }}</td><td v-for="operation in operationColumns" :key="operation.opNo" class="quantity">{{ quantityFor(row, operation.opNo) }}</td><td><span class="status-pill">{{ statusLabels[row.status] ?? row.status }}</span></td><td>{{ row.wipDate.replace('T', ' ') }}</td></tr></tbody></table></div>
      <footer>資料列按 Product No、Lot No、OP Order 排序；數量最多顯示 4 位小數。</footer>
    </section>

    <div v-if="pickerKey" class="modal-backdrop" @click.self="pickerKey = null" @keydown.esc="pickerKey = null">
      <section class="lookup-dialog" role="dialog" aria-modal="true" :aria-label="`選擇${labels[pickerKey]}`">
        <header><div><p class="eyebrow">LOOKUP</p><h2>選擇{{ labels[pickerKey] }}</h2></div><button class="quiet-button" type="button" @click="pickerKey = null">關閉</button></header>
        <input v-model="pickerSearch" autofocus placeholder="搜尋代碼或說明">
        <div class="lookup-list"><button v-for="option in pickerOptions" :key="option.value" type="button" @click="chooseOption(option)"><strong>{{ option.value }}</strong><span>{{ option.description }}</span><small v-if="option.secondary">{{ option.secondary }}</small></button><p v-if="!pickerOptions.length" class="empty-state">沒有符合的項目。</p></div>
      </section>
    </div>
  </main>
</template>

<style scoped>
.rt303-page { box-sizing: border-box; min-height: 100%; overflow: auto; padding: 18px clamp(14px, 2.5vw, 32px) 28px; background: #f3f5f7; color: #202a34; font: 13px/1.45 "Segoe UI", Arial, sans-serif; }
.page-head,.section-head,.result-head,.query-actions,.lookup-dialog header { display: flex; align-items: center; justify-content: space-between; gap: 14px; }
.page-head { max-width: 1500px; margin: 0 auto 13px; } .page-head h1 { margin: 2px 0 3px; font-size: 22px; } .subhead,.section-head p,.result-head p { margin: 0; color: #697783; }
.eyebrow { margin: 0; color: #147d76; font-size: 10px; font-weight: 800; letter-spacing: .12em; } .fixture-banner,.query-card,.result-card { max-width: 1500px; margin: 0 auto 12px; border: 1px solid #d9e0e5; border-radius: 7px; background: #fff; }
.fixture-banner { display: flex; gap: 9px; padding: 9px 12px; color: #52616c; background: #eef8f6; font-size: 12px; } .fixture-banner strong { color: #13766e; }
.query-card,.result-card { padding: 14px; } .section-head { margin-bottom: 12px; } h2 { margin: 0; font-size: 15px; } .filter-grid { display: grid; grid-template-columns: repeat(2, minmax(320px, 1fr)); gap: 8px 22px; }
.filter-row { display: grid; grid-template-columns: 112px minmax(100px, 1fr) 56px auto; align-items: center; gap: 7px; } .check-label,.date-toggle { display: flex; align-items: center; gap: 6px; white-space: nowrap; } input[type="checkbox"] { accent-color: #13766e; } input:not([type="checkbox"]) { box-sizing: border-box; min-width: 0; height: 31px; padding: 5px 8px; border: 1px solid #cbd5dc; border-radius: 4px; background: #fff; color: #202a34; font: inherit; }
.lookup-button,.quiet-button,.primary-button { min-height: 31px; padding: 5px 10px; border: 1px solid #cbd5dc; border-radius: 4px; background: #fff; color: #35434e; font: inherit; cursor: pointer; } .lookup-button { padding-inline: 8px; } .primary-button { border-color: #13766e; background: #13766e; color: white; font-weight: 700; } .item-input { width: 95px; } .version-input { width: 90px; }
.date-grid { display: grid; grid-template-columns: 150px minmax(150px, 230px) 45px minmax(150px, 230px); align-items: center; gap: 8px; margin-top: 12px; } .query-actions { margin-top: 13px; padding-top: 11px; border-top: 1px solid #edf0f2; } .query-actions p { margin: 0; color: #5b6b76; } .query-actions p.has-error { color: #b42318; } .query-actions>div { display: flex; gap: 8px; }
.result-head { margin-bottom: 10px; } .summary { display: flex; align-items: baseline; gap: 6px; color: #6a7882; font-size: 11px; } .summary strong { margin-left: 8px; color: #202a34; font-size: 17px; } .empty-state { padding: 25px; color: #74818a; text-align: center; } .table-scroll { overflow: auto; max-height: 54vh; border: 1px solid #e0e6ea; }
table { width: 100%; border-collapse: separate; border-spacing: 0; white-space: nowrap; } th,td { padding: 8px 10px; border-right: 1px solid #e8ecef; border-bottom: 1px solid #e8ecef; text-align: left; } th { position: sticky; top: 0; z-index: 1; background: #e9eef1; color: #33424c; font-weight: 700; } th small { display: block; color: #6c7981; font-size: 10px; font-weight: 400; } tbody tr.stripe { background: #f3f5f6; } .code-cell { font-family: Consolas, monospace; } .quantity { text-align: right; font-variant-numeric: tabular-nums; } .status-pill { padding: 2px 6px; border-radius: 10px; background: #ecf4f2; color: #176e65; font-size: 11px; } .result-card footer { margin-top: 9px; color: #7b8790; font-size: 11px; }
.modal-backdrop { position: fixed; inset: 0; z-index: 1000; display: grid; place-items: center; padding: 20px; background: #17232f66; } .lookup-dialog { width: min(620px, 96vw); max-height: 82vh; display: flex; flex-direction: column; gap: 12px; padding: 16px; border-radius: 8px; background: #fff; box-shadow: 0 18px 55px #16232f38; } .lookup-dialog header { flex: 0 0 auto; } .lookup-list { overflow: auto; border: 1px solid #e2e7ea; border-radius: 5px; } .lookup-list button { display: grid; grid-template-columns: 1fr 1fr auto; width: 100%; padding: 9px 11px; border: 0; border-bottom: 1px solid #edf0f2; background: #fff; text-align: left; cursor: pointer; } .lookup-list button:hover { background: #f0f8f6; } .lookup-list small { color: #71808a; }
@media (max-width: 850px) { .filter-grid { grid-template-columns: 1fr; } .date-grid { grid-template-columns: 145px 1fr; } .page-head { align-items: flex-start; } .query-actions,.result-head { align-items: flex-start; flex-direction: column; } }
</style>
