<script setup lang="ts">
import { computed, nextTick, onBeforeUnmount, onMounted, ref, watch } from 'vue'

interface ProductAreaRow { opNo: string; areaNo: string; productNo: string; productVersion: string }
type ModifySnapshot = { opNo: string; areaNo: string; rows: string }
const props = defineProps<{ developmentPreview: boolean; currentUserNo?: string }>()
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo?.trim()))
const makeRecords = (): ProductAreaRow[] => [
  { opNo: 'DEV-OP-010', areaNo: 'DEV-AREA-A', productNo: 'DEV-PRD-1001', productVersion: '01' },
  { opNo: 'DEV-OP-010', areaNo: 'DEV-AREA-A', productNo: 'DEV-PRD-1001', productVersion: '02' },
  { opNo: 'DEV-OP-010', areaNo: 'DEV-AREA-B', productNo: 'DEV-PRD-1002', productVersion: '01' },
  { opNo: 'DEV-OP-020', areaNo: 'DEV-AREA-C', productNo: 'DEV-PRD-1003', productVersion: '01' },
]
const areaNos = ref<string[]>([])
const records = ref<ProductAreaRow[]>([])
const opNo = ref('')
const areaNo = ref('')
const areaSuggestionsOpen = ref(false)
const areaInput = ref<HTMLInputElement | null>(null)
const resultRows = ref<ProductAreaRow[]>([])
const selectedRowKeys = ref<string[]>([])
const busy = ref(false)
const notice = ref('DEV 使用合成資料；查詢及區域修改不呼叫正式 API。')
const error = ref('')
const queriedOpNo = ref('')
const confirmation = ref<ModifySnapshot | null>(null)
let epoch = 0
const filteredAreaNos = computed(() => {
  const needle = areaNo.value.trim().toUpperCase()
  return needle ? areaNos.value.filter((item) => item.toUpperCase().includes(needle)) : areaNos.value
})
function rowKey(row: ProductAreaRow): string { return JSON.stringify([row.opNo, row.productNo, row.productVersion]) }
function clearResults(): void { resultRows.value = []; selectedRowKeys.value = []; queriedOpNo.value = '' }
function resetContext(): void {
  epoch++; busy.value = false; confirmation.value = null; areaSuggestionsOpen.value = false
  areaNos.value = dev.value ? ['DEV-AREA-A', 'DEV-AREA-B', 'DEV-AREA-C', 'DEV-AREA-TEST'] : []
  records.value = dev.value ? makeRecords() : []
  opNo.value = ''; areaNo.value = ''; clearResults(); error.value = ''
  notice.value = 'DEV 使用合成資料；查詢及區域修改不呼叫正式 API。'
}
watch(() => [props.developmentPreview, props.currentUserNo] as const, resetContext, { flush: 'sync' })
watch(opNo, () => { epoch++; busy.value = false; confirmation.value = null; clearResults(); error.value = ''; notice.value = 'DEV 使用合成資料；查詢及區域修改不呼叫正式 API。' }, { flush: 'sync' })
onMounted(resetContext)
onBeforeUnmount(() => { epoch++ })
function onOpNoInput(): void { opNo.value = opNo.value.toUpperCase() }
async function search(showEmptyOpNoMessage = true): Promise<boolean> {
  if (!dev.value || busy.value || confirmation.value) return false
  error.value = ''
  const wanted = opNo.value.trim().toUpperCase()
  if (!wanted) { clearResults(); if (showEmptyOpNoMessage) error.value = '請輸入 OPNO。'; return false }
  const token = ++epoch
  busy.value = true; clearResults()
  try {
    await Promise.resolve()
    if (!dev.value || token !== epoch || wanted !== opNo.value.trim().toUpperCase()) return false
    resultRows.value = records.value.filter((row) => row.opNo === wanted).map((row) => ({ ...row }))
    queriedOpNo.value = wanted
    selectedRowKeys.value = resultRows.value.length ? [rowKey(resultRows.value[0])] : []
    notice.value = resultRows.value.length ? `查到 ${resultRows.value.length} 筆產品／版本資料。` : `OPNO ${wanted} 沒有 DEV 產品／版本資料。`
    if (resultRows.value.length) { await nextTick(); if (dev.value && token === epoch) areaInput.value?.focus() }
    return true
  } finally { if (token === epoch) busy.value = false }
}
function openModify(): void {
  if (!dev.value || busy.value || confirmation.value) return
  error.value = ''
  const wanted = opNo.value.trim().toUpperCase()
  const area = areaNo.value.trim().toUpperCase()
  if (!resultRows.value.length || !queriedOpNo.value || queriedOpNo.value !== wanted) { error.value = '請先查詢 OPNO 資料。'; return }
  if (!area) { error.value = '請輸入 AREANO。'; return }
  const rows = records.value.filter(row => row.opNo === wanted)
  if (!rows.length || JSON.stringify(rows) !== JSON.stringify(resultRows.value)) { error.value = '查詢資料已變更，請重新查詢。'; clearResults(); return }
  confirmation.value = { opNo: wanted, areaNo: area, rows: JSON.stringify(rows) }
  areaSuggestionsOpen.value = false
}
async function confirmModify(): Promise<void> {
  const snapshot = confirmation.value
  if (!dev.value || !snapshot || busy.value) return
  const matches = () => confirmation.value === snapshot && queriedOpNo.value === snapshot.opNo && opNo.value.trim().toUpperCase() === snapshot.opNo && areaNo.value.trim().toUpperCase() === snapshot.areaNo && JSON.stringify(records.value.filter(row => row.opNo === snapshot.opNo)) === snapshot.rows
  if (!matches()) { confirmation.value = null; clearResults(); error.value = '條件或資料已變更，請重新查詢。'; return }
  const token = ++epoch; busy.value = true
  try {
    await Promise.resolve()
    if (!dev.value || token !== epoch || !matches()) return
    let count = 0
    records.value = records.value.map((row) => row.opNo !== snapshot.opNo ? row : (count++, { ...row, areaNo: snapshot.areaNo }))
    resultRows.value = records.value.filter(row => row.opNo === snapshot.opNo).map(row => ({ ...row }))
    selectedRowKeys.value = resultRows.value.length ? [rowKey(resultRows.value[0])] : []
    notice.value = `DEV 已將 OPNO ${snapshot.opNo} 的 ${count} 筆合成資料改為 ${snapshot.areaNo}，並重新查詢。`
    confirmation.value = null
  } finally { if (token === epoch) busy.value = false }
}
function chooseArea(area: string): void { if (!dev.value || busy.value || confirmation.value) return; areaNo.value = area; areaSuggestionsOpen.value = false }
function closeAreaSuggestionsLater(): void { window.setTimeout(() => { areaSuggestionsOpen.value = false }, 120) }
function selectRow(row: ProductAreaRow, event: MouseEvent): void {
  if (!dev.value || busy.value || confirmation.value || !resultRows.value.includes(row)) return
  const key = rowKey(row)
  selectedRowKeys.value = event.ctrlKey || event.metaKey ? (selectedRowKeys.value.includes(key) ? selectedRowKeys.value.filter(item => item !== key) : [...selectedRowKeys.value, key]) : [key]
}
</script>

<template>
  <section class="batch-area-page">
    <div :inert="Boolean(confirmation)">
    <header class="batch-area-header">
      <div><p class="eyebrow">PRD · PD_BATCHMODIFYAREA</p><h1>產品作業區域批次修改</h1><p>依 OPNO 查詢產品／版本，再將 AREANO 套用至該 OPNO。</p></div>
      <button type="button" @click="emit('close')">返回</button>
    </header>

    <p class="batch-area-notice">{{ notice }}</p>
    <p v-if="!dev" class="batch-area-warning">正式 API 尚未接入；目前只提供 DEV 假資料預覽。</p>
    <p v-if="error" class="batch-area-error" role="alert">{{ error }}</p>

    <section class="batch-area-panel">
      <h2>Query / Modify</h2>
      <div class="batch-area-fields">
        <label>OPNO
          <input v-model="opNo" type="text" autocomplete="off" :disabled="!dev || busy" @input="onOpNoInput" @keydown.enter.prevent="search(false)">
        </label>
        <button class="batch-area-search" type="button" :disabled="!dev || busy" @click="search(true)">Search</button>
        <label class="area-field">AREANO
          <input ref="areaInput" v-model="areaNo" type="text" autocomplete="off" :disabled="!dev || busy" @input="areaNo = areaNo.toUpperCase(); areaSuggestionsOpen = true" @focus="areaSuggestionsOpen = true" @blur="closeAreaSuggestionsLater" @keydown.enter.prevent="openModify">
          <span v-if="areaSuggestionsOpen && filteredAreaNos.length" class="area-suggestions">
            <button v-for="item in filteredAreaNos" :key="item" type="button" @mousedown.prevent="chooseArea(item)">{{ item }}</button>
          </span>
        </label>
        <button class="batch-area-modify" type="button" :disabled="!dev || busy" @click="openModify">Modify</button>
      </div>
      <small>AREANO 清單支援包含文字的輸入建議，也允許手動輸入。修改 payload 只含 OPNO／AREANO；結果列的多選不限制修改範圍。</small>
    </section>

    <section class="batch-area-panel batch-area-result">
      <header><div><h2>OPNO AREANO Information</h2><small>結果 Grid 唯讀，可用 Ctrl／⌘ 多選；來源 API 不接收產品或版本清單。</small></div><span>{{ resultRows.length }} 筆</span></header>
      <div class="batch-area-table"><table><thead><tr><th>PRODUCTNO</th><th>PRODUCTVERSION</th></tr></thead><tbody>
        <tr v-for="row in resultRows" :key="rowKey(row)" :class="{ selected: selectedRowKeys.includes(rowKey(row)) }" @click="selectRow(row, $event)"><td>{{ row.productNo }}</td><td>{{ row.productVersion }}</td></tr>
        <tr v-if="!resultRows.length"><td colspan="2" class="empty">輸入 OPNO 後按 Search 查詢。</td></tr>
      </tbody></table></div>
    </section>

    <aside class="batch-area-handoff"><strong>DEV 限制：</strong>頁面以合成資料模擬 OPNO 查詢、AREANO 建議與 OPNO 範圍修改；沒有呼叫 `THEIL_PRD_BATCH_MODIFY_AREA_*` API、Oracle 或 YMES PostgreSQL。正式修改範圍需由家用端核對 API handler。</aside>
    </div>
    <div v-if="dev && confirmation" class="batch-area-overlay"><section class="batch-area-dialog" role="dialog" aria-modal="true" aria-label="確認批次修改"><h2>確認 DEV 批次修改</h2><p>OPNO {{ confirmation.opNo }} → AREANO {{ confirmation.areaNo }}</p><p>作用於查詢的 {{ resultRows.length }} 筆合成資料；Grid 選取不限制範圍。正式 API 的更新範圍仍待核實。</p><div><button type="button" :disabled="busy" @click="confirmation = null">取消</button><button type="button" :disabled="busy" @click="confirmModify">確認修改</button></div></section></div>
  </section>
</template>

<style scoped>
.batch-area-page{min-height:100%;padding:22px;background:#f4f6f9;color:#26384c;font:14px/1.45 "Segoe UI",sans-serif}.batch-area-header,.batch-area-result>header{display:flex;align-items:center;justify-content:space-between;gap:14px}.batch-area-header h1{margin:0;font-size:23px}.batch-area-header p{margin:5px 0;color:#65758a}.eyebrow{font-size:11px;letter-spacing:.08em;text-transform:uppercase}.batch-area-page button,.batch-area-page input{font:inherit}.batch-area-page button{border:1px solid #aeb9c7;border-radius:4px;background:#fff;color:#26394e;padding:7px 12px;cursor:pointer}.batch-area-page button:disabled{opacity:.5;cursor:not-allowed}.batch-area-notice,.batch-area-warning,.batch-area-error,.batch-area-handoff{margin:12px 0;padding:10px 12px;border-radius:5px;background:#e9f2fc;color:#234e77}.batch-area-warning{background:#fff6e5;color:#735311}.batch-area-error{background:#fff0ee;color:#982c22}.batch-area-panel{margin-top:13px;padding:14px;background:#fff;border:1px solid #d5dce5;border-radius:6px}.batch-area-panel h2{margin:0;font-size:16px}.batch-area-fields{display:flex;align-items:end;gap:12px;flex-wrap:wrap;margin:12px 0}.batch-area-fields label{position:relative;display:grid;gap:5px;min-width:190px;font-size:12px;color:#526277}.batch-area-fields input{height:34px;padding:6px 8px;border:1px solid #bac5d2;border-radius:4px}.batch-area-search,.batch-area-modify{height:34px}.batch-area-search{margin-right:8px}.batch-area-modify{min-width:88px}.batch-area-panel small{color:#6b7b8e}.area-suggestions{position:absolute;top:calc(100% + 2px);left:0;right:0;z-index:5;display:grid;max-height:180px;overflow:auto;padding:4px;background:#fff;border:1px solid #bac5d2;border-radius:4px;box-shadow:0 5px 12px #1b2b3b22}.area-suggestions button{border:0;text-align:left;border-radius:2px}.area-suggestions button:hover{background:#eaf3ff}.batch-area-result>header h2{margin-bottom:4px}.batch-area-result>header>span{color:#6b7b8e}.batch-area-table{max-height:58vh;overflow:auto;margin-top:10px;border:1px solid #d9e0e8;border-radius:4px}.batch-area-table table{width:100%;border-collapse:collapse;white-space:nowrap}.batch-area-table th,.batch-area-table td{padding:8px 10px;text-align:left;border-bottom:1px solid #e6eaf0}.batch-area-table th{position:sticky;top:0;background:#f1f4f8;color:#4c5c6f}.batch-area-table tbody tr{cursor:pointer}.batch-area-table tbody tr:hover,.batch-area-table tbody tr.selected{background:#eaf3ff}.batch-area-table .empty{text-align:center;color:#7b8998;padding:18px}.batch-area-handoff{margin-top:13px;background:#f0f2f5;color:#566579}@media(max-width:650px){.batch-area-page{padding:12px}.batch-area-header{align-items:flex-start}.batch-area-fields{align-items:stretch}.batch-area-fields label{width:100%}.batch-area-search,.batch-area-modify{align-self:start}}
.batch-area-overlay{position:fixed;inset:0;z-index:50;display:grid;place-items:center;padding:20px;background:#18263780}.batch-area-dialog{max-width:560px;padding:22px;border-radius:8px;background:white;box-shadow:0 12px 45px #10203050}.batch-area-dialog h2{margin-top:0}.batch-area-dialog div{display:flex;justify-content:flex-end;gap:8px}
</style>
