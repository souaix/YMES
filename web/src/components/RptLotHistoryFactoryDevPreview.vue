<script setup lang="ts">
import { computed, ref } from 'vue'

const emit = defineEmits<{ close: [] }>()

type SearchMode = 'lot' | 'component'
type DetailTab = 'attrib' | 'componentAttrib' | 'equipment' | 'accessory' | 'material' | 'error' | 'splitMerge' | 'lotRecord' | 'carrier'
type HistoryRow = {
  id: string
  factoryNo: string
  logGroupSerial: string
  lotNo: string
  opNo: string
  psNo: string
  inputQty: number | null
  goodQty: number | null
  failQty: number | null
  lossQty: number | null
  startAt: Date
  endAt: Date | null
  baseLotNo: string
  status: number
}
type DetailRow = Record<string, string | number | null>
type PackList = { kind: 'General' | 'Component' | 'Bin'; packingListNo: string; lotNo: string; status: string }

function at(dayOffset: number, hour: number, minute: number) {
  const date = new Date()
  date.setDate(date.getDate() + dayOffset)
  date.setHours(hour, minute, 0, 0)
  return date
}

const sourceRows: HistoryRow[] = [
  { id: 'a-create', factoryNo: 'FC-WEST', logGroupSerial: 'LG-FT-A01', lotNo: 'A100-2602-01', opNo: 'LOTCREATE', psNo: 'PS-WAFER', inputQty: 520, goodQty: 520, failQty: 0, lossQty: 0, startAt: at(-1, 7, 35), endAt: at(-1, 7, 42), baseLotNo: 'A100-2602-01', status: 1 },
  { id: 'a-grind', factoryNo: 'FC-WEST', logGroupSerial: 'LG-FT-A02', lotNo: 'A100-2602-01', opNo: 'OP-120', psNo: 'PS-WAFER', inputQty: 520, goodQty: 512, failQty: 6, lossQty: 2, startAt: at(-1, 8, 10), endAt: at(-1, 9, 50), baseLotNo: 'A100-2602-01', status: 1 },
  { id: 'a-cut', factoryNo: 'FC-EAST', logGroupSerial: 'LG-FT-A03', lotNo: 'A100-2602-01', opNo: 'OP-130', psNo: 'PS-WAFER', inputQty: 512, goodQty: 508, failQty: 3, lossQty: 1, startAt: at(-1, 11, 5), endAt: at(-1, 12, 20), baseLotNo: 'A100-2602-01', status: 1 },
  { id: 'b-create', factoryNo: 'FC-WEST', logGroupSerial: 'LG-FT-B01', lotNo: 'A100-2602-02', opNo: 'LOTCREATE', psNo: 'PS-WAFER', inputQty: 260, goodQty: 260, failQty: 0, lossQty: 0, startAt: at(-1, 8, 20), endAt: at(-1, 8, 28), baseLotNo: 'A100-2602-02', status: 1 },
  { id: 'b-etch', factoryNo: 'FC-EAST', logGroupSerial: 'LG-FT-B02', lotNo: 'A100-2602-02', opNo: 'OP-150', psNo: 'PS-WAFER', inputQty: 260, goodQty: 255, failQty: 4, lossQty: 1, startAt: at(-1, 13, 0), endAt: at(-1, 14, 12), baseLotNo: 'A100-2602-02', status: 1 },
  { id: 'raw-create', factoryNo: 'FC-MATERIAL', logGroupSerial: 'LG-FT-ML01', lotNo: 'ML-RAW-0901', opNo: 'OP-050', psNo: 'PS-MATERIAL', inputQty: 1200, goodQty: 1198, failQty: 2, lossQty: 0, startAt: at(-3, 6, 20), endAt: at(-3, 7, 5), baseLotNo: 'ML-RAW-0901', status: 1 },
  { id: 'raw-inspect', factoryNo: 'FC-MATERIAL', logGroupSerial: 'LG-FT-ML02', lotNo: 'ML-RAW-0901', opNo: 'OP-060', psNo: 'PS-MATERIAL', inputQty: 1198, goodQty: 1195, failQty: 3, lossQty: 0, startAt: at(-3, 8, 10), endAt: at(-3, 9, 0), baseLotNo: 'ML-RAW-0901', status: 1 },
  { id: 'c-create', factoryNo: 'FC-NORTH', logGroupSerial: 'LG-FT-C01', lotNo: 'B220-0803-11', opNo: 'LOTCREATE', psNo: 'PS-ASSY', inputQty: 410, goodQty: 410, failQty: 0, lossQty: 0, startAt: at(-2, 8, 0), endAt: at(-2, 8, 12), baseLotNo: 'B220-0803-11', status: 1 },
  { id: 'c-pack', factoryNo: 'FC-SOUTH', logGroupSerial: 'LG-FT-C02', lotNo: 'B220-0803-11', opNo: 'OP-250', psNo: 'PS-ASSY', inputQty: 410, goodQty: 402, failQty: 6, lossQty: 2, startAt: at(-2, 10, 30), endAt: at(-2, 12, 5), baseLotNo: 'B220-0803-11', status: 1 },
  { id: 'unclosed', factoryNo: 'FC-WEST', logGroupSerial: '', lotNo: 'OPEN-2602-9001', opNo: 'OP-120', psNo: 'PS-WAFER', inputQty: null, goodQty: null, failQty: null, lossQty: null, startAt: at(0, 8, 15), endAt: null, baseLotNo: 'OPEN-2602-9001', status: 1 },
]

const componentLots: Record<string, string[]> = {
  'CMP-A100': ['A100-2602-01', 'A100-2602-02'],
  'CMP-B220': ['B220-0803-11'],
  'CMP-MISSING': [],
}

const materialLotByCreateLog: Record<string, string[]> = {
  'LG-FT-A01': ['ML-RAW-0901'],
  'LG-FT-B01': ['ML-RAW-0901'],
  'LG-FT-C01': [],
}

const packLists: PackList[] = [
  { kind: 'General', packingListNo: 'PL-G-260211-01', lotNo: 'A100-2602-01', status: 'Released' },
  { kind: 'Component', packingListNo: 'PL-C-260211-02', lotNo: 'A100-2602-02', status: 'Draft' },
  { kind: 'Bin', packingListNo: 'PL-B-260210-03', lotNo: 'B220-0803-11', status: 'Released' },
]

const searchMode = ref<SearchMode>('lot')
const lotNo = ref('')
const componentNo = ref('')
const queried = ref(false)
const queryInput = ref('')
const queryMode = ref<SearchMode>('lot')
const fallbackReason = ref<'blank' | 'component-not-found' | ''>('')
const resultRows = ref<HistoryRow[]>([])
const selectedRowId = ref('')
const detailLoaded = ref(false)
const activeTab = ref<DetailTab>('attrib')
const packListOpen = ref(false)
const selectedPackList = ref<PackList | null>(null)

const tabs: { key: DetailTab; label: string; columns: string[] }[] = [
  { key: 'attrib', label: 'Attrib', columns: ['AttribNo', 'AttribValue'] },
  { key: 'componentAttrib', label: 'Component Attrib', columns: ['ComponentNo', 'AttribNo', 'AttribValue'] },
  { key: 'equipment', label: 'Equipment', columns: ['EquipmentNo', 'EquipmentType', 'StartTime', 'EndTime'] },
  { key: 'accessory', label: 'Accessory', columns: ['AccessoryNo', 'AccessoryType', 'StartTime', 'EndTime', 'UseQty'] },
  { key: 'material', label: 'Material', columns: ['MaterialNo', 'MaterialLotNo', 'MaterialLevel', 'UseQty', 'UnitNo'] },
  { key: 'error', label: 'Error', columns: ['ErrorNo', 'ReasonName', 'ErrorQty', 'DefectQty'] },
  { key: 'splitMerge', label: 'Split / Merge', columns: ['FromLotNo', 'ToLotNo', 'Qty', 'Event'] },
  { key: 'lotRecord', label: 'Lot Record', columns: ['EventTime', 'EventName', 'EventRemark'] },
  { key: 'carrier', label: 'Carrier', columns: ['CarrierNo', 'LotNo', 'StartTime', 'EndTime'] },
]

const selectedRow = computed(() => resultRows.value.find((row) => row.id === selectedRowId.value) ?? null)
const resultSummary = computed(() => {
  const factories = new Set(resultRows.value.map((row) => row.factoryNo))
  const lots = new Set(resultRows.value.map((row) => row.lotNo))
  return `${resultRows.value.length} 筆歷程 · ${lots.size} 個批號 · ${factories.size} 個廠區`
})
const activeTabDefinition = computed(() => tabs.find((tab) => tab.key === activeTab.value) ?? tabs[0])
const detailRows = computed<DetailRow[]>(() => {
  const row = selectedRow.value
  if (!detailLoaded.value || !row?.logGroupSerial) return []
  const start = formatDate(row.startAt)
  const end = formatDate(row.endAt)
  switch (activeTab.value) {
    case 'attrib': return [{ AttribNo: 'RECIPE', AttribValue: 'DEV-RECIPE-04' }, { AttribNo: 'TEMP-CODE', AttribValue: 'DEV-25C' }]
    case 'componentAttrib': return [{ ComponentNo: 'CMP-A100', AttribNo: 'BATCH', AttribValue: 'CMP-LOT-26A' }]
    case 'equipment': return [{ EquipmentNo: row.factoryNo === 'FC-EAST' ? 'EQ-1302' : 'EQ-1201', EquipmentType: row.psNo, StartTime: start, EndTime: end }]
    case 'accessory': return [{ AccessoryNo: 'ACC-07', AccessoryType: 'FIXTURE', StartTime: start, EndTime: end, UseQty: 1 }]
    case 'material': return [{ MaterialNo: 'MAT-RESIN-01', MaterialLotNo: 'ML-RAW-0901', MaterialLevel: 0, UseQty: 2.5, UnitNo: 'KG' }]
    case 'error': return [{ ErrorNo: 'E-041', ReasonName: '表面刮傷', ErrorQty: Math.max(1, row.failQty ?? 0), DefectQty: 1 }]
    case 'splitMerge': return [] // The Form has loader methods, but its active Detail path never calls them.
    case 'lotRecord': return [{ EventTime: start, EventName: 'Cross factory transfer', EventRemark: `${row.factoryNo} · ${row.lotNo}` }]
    case 'carrier': return [{ CarrierNo: 'CAR-0201', LotNo: row.lotNo, StartTime: start, EndTime: end }]
  }
})
const sourceFallbackUsed = computed(() => queried.value && fallbackReason.value !== '')

function toggleSearchMode(mode: SearchMode) {
  searchMode.value = mode
  if (mode === 'lot') componentNo.value = ''
  else lotNo.value = ''
}

function searchHistory(mode: SearchMode, input: string) {
  const value = input.trim().toUpperCase()
  const starts = mode === 'lot' ? (value ? [value] : []) : (componentLots[value] ?? [])
  if (!value) return { rows: sourceRows.filter((row) => row.status === 1 && !row.logGroupSerial), fallbackReason: 'blank' as const }
  if (mode === 'component' && starts.length === 0) return { rows: sourceRows.filter((row) => row.status === 1 && !row.logGroupSerial), fallbackReason: 'component-not-found' as const }

  const directRows = sourceRows.filter((row) => row.status === 1 && starts.includes(row.lotNo))
  const materialLots = [...new Set(directRows
    .filter((row) => row.opNo === 'LOTCREATE')
    .flatMap((row) => materialLotByCreateLog[row.logGroupSerial] ?? []))]
  const upstreamRows = sourceRows.filter((row) => row.status === 1 && materialLots.includes(row.lotNo))
  const uniqueRows = new Map<string, HistoryRow>()
  for (const row of [...directRows, ...upstreamRows]) {
    const projection = [row.factoryNo, row.logGroupSerial, row.lotNo, row.opNo, row.psNo, row.inputQty, row.goodQty, row.failQty, row.lossQty, row.startAt.toISOString(), row.endAt?.toISOString() ?? null, row.baseLotNo]
    uniqueRows.set(JSON.stringify(projection), row)
  }
  return { rows: [...uniqueRows.values()].sort((left, right) => left.startAt.getTime() - right.startAt.getTime()), fallbackReason: '' as const }
}

function runQuery() {
  const input = searchMode.value === 'lot' ? lotNo.value.trim().toUpperCase() : componentNo.value.trim().toUpperCase()
  queryInput.value = input
  queryMode.value = searchMode.value
  const result = searchHistory(queryMode.value, input)
  resultRows.value = result.rows
  fallbackReason.value = result.fallbackReason
  queried.value = true
  selectedRowId.value = ''
  detailLoaded.value = false
  packListOpen.value = false
  selectedPackList.value = null
}

function selectRow(row: HistoryRow) {
  selectedRowId.value = row.id
  detailLoaded.value = false
}

function loadDetail() {
  if (!selectedRow.value) return
  activeTab.value = 'attrib'
  detailLoaded.value = true
}

function openPackingList() {
  if (!selectedRow.value) return
  selectedPackList.value = packLists.find((item) => item.kind === 'General' && item.lotNo === selectedRow.value?.lotNo)
    ?? packLists.find((item) => item.kind === 'Component' && item.lotNo === selectedRow.value?.lotNo)
    ?? packLists.find((item) => item.kind === 'Bin' && item.lotNo === selectedRow.value?.lotNo)
    ?? null
  packListOpen.value = true
}

function formatDate(value: Date | null) {
  return value ? value.toLocaleString('zh-TW', { hour12: false }) : '—'
}

function formatQty(value: number | null) {
  return value === null ? '—' : new Intl.NumberFormat('zh-TW', { maximumFractionDigits: 4 }).format(value)
}
</script>

<template>
  <main class="rt406-page">
    <header class="page-header">
      <div><p class="eyebrow">REPORT / RT406</p><h1>生產批跨廠區歷程明細查詢</h1><p class="subtitle">依 Lot No 或 Component No 跨廠區追溯報工與起始投料物料批</p></div>
      <div class="header-actions"><span class="dev-badge">DEV 合成資料</span><button class="quiet" type="button" @click="emit('close')">關閉</button></div>
    </header>

    <section class="card query-card">
      <div class="section-heading"><div><h2>Query</h2><p>Lot No 與 Component No 擇一。Component 搜尋會先展開元件所屬 Lot，再向上追 LOTCREATE 的 Material Lot。</p></div><button class="primary" type="button" @click="runQuery">查詢</button></div>
      <div class="search-row">
        <label class="search-mode"><input :checked="searchMode === 'lot'" type="radio" name="searchMode" @change="toggleSearchMode('lot')"><span>Lot No</span><input v-model="lotNo" :disabled="searchMode !== 'lot'" placeholder="A100-2602-01" aria-label="Lot No" @blur="lotNo = lotNo.trim().toUpperCase()"></label>
        <label class="search-mode"><input :checked="searchMode === 'component'" type="radio" name="searchMode" @change="toggleSearchMode('component')"><span>Component No</span><input v-model="componentNo" :disabled="searchMode !== 'component'" placeholder="CMP-A100" aria-label="Component No" @blur="componentNo = componentNo.trim().toUpperCase()"></label>
      </div>
    </section>

    <section class="card result-card">
      <div class="section-heading"><div><h2>Lot Log Report Factory</h2><p>{{ queried ? `${resultSummary} · ${queryMode === 'lot' ? 'Lot No' : 'Component No'} ${queryInput || '(空白)'}` : '查詢結果依 Start Time 排序' }}</p></div><div class="actions"><button class="quiet" type="button" :disabled="!selectedRow" @click="loadDetail">Detail</button><button class="quiet" type="button" :disabled="!selectedRow" @click="openPackingList">PackList</button></div></div>
      <p v-if="sourceFallbackUsed" class="legacy-note">{{ fallbackReason === 'blank' ? '舊 Core 在 LotNo／ComponentNo 空白時，會退回讀取 LogGroupSerial 為 NULL 且 Status=1 的列。' : '舊 Core 在 Component No 無對應 Lot 時，也會退回讀取 LogGroupSerial 為 NULL 且 Status=1 的列。' }}本頁只用一筆合成資料示範；正式 API 應拒絕空條件並設列數上限。</p>
      <div v-if="!queried" class="empty-state">選擇 Lot No 或 Component No 後按「查詢」。</div>
      <div v-else-if="!resultRows.length" class="empty-state">沒有符合條件的合成歷程。</div>
      <div v-else class="table-wrap">
        <table class="result-table">
          <thead><tr><th>Factory No</th><th>Lot No</th><th>OP No</th><th>PS No</th><th>Input Qty</th><th>Good Qty</th><th>Fail Qty</th><th>Loss Qty</th><th>Start Time</th><th>End Time</th><th>Base Lot No</th></tr></thead>
          <tbody><tr v-for="row in resultRows" :key="row.id" :class="{ selected: selectedRowId === row.id, unclosed: !row.logGroupSerial }" @click="selectRow(row)">
            <td class="factory-cell">{{ row.factoryNo }}</td><td>{{ row.lotNo }}</td><td>{{ row.opNo }}</td><td>{{ row.psNo }}</td><td class="numeric">{{ formatQty(row.inputQty) }}</td><td class="numeric">{{ formatQty(row.goodQty) }}</td><td class="numeric">{{ formatQty(row.failQty) }}</td><td class="numeric">{{ formatQty(row.lossQty) }}</td><td>{{ formatDate(row.startAt) }}</td><td>{{ formatDate(row.endAt) }}</td><td>{{ row.baseLotNo }}</td>
          </tr></tbody>
        </table>
      </div>
      <div v-if="selectedRow" class="selection-bar"><div><strong>{{ selectedRow.lotNo }}</strong><span>{{ selectedRow.factoryNo }} · {{ selectedRow.opNo }} · {{ formatDate(selectedRow.startAt) }} · {{ selectedRow.logGroupSerial || '無 LogGroupSerial' }}</span></div><span class="selection-hint">選列後可載入報工明細或查 Packing List</span></div>
    </section>

    <section v-if="detailLoaded && selectedRow" class="card detail-card">
      <div class="section-heading"><div><h2>報工明細</h2><p>LogGroupSerial {{ selectedRow.logGroupSerial || '(空白)' }} · {{ selectedRow.factoryNo }} · {{ selectedRow.lotNo }}</p></div><span class="dev-detail-note">DEV 合成明細</span></div>
      <div v-if="!selectedRow.logGroupSerial" class="empty-state">此列沒有 LogGroupSerial，LoadCont_Data 無法取得批次明細。</div>
      <template v-else>
        <nav class="detail-tabs" aria-label="報工明細分類"><button v-for="tab in tabs" :key="tab.key" type="button" :class="{ active: activeTab === tab.key }" @click="activeTab = tab.key">{{ tab.label }}</button></nav>
        <div class="table-wrap detail-wrap"><table class="detail-table"><thead><tr><th v-for="column in activeTabDefinition.columns" :key="column">{{ column }}</th></tr></thead><tbody><tr v-for="(row, index) in detailRows" :key="`${activeTab}-${index}`"><td v-for="column in activeTabDefinition.columns" :key="column">{{ row[column] ?? '—' }}</td></tr><tr v-if="!detailRows.length"><td :colspan="activeTabDefinition.columns.length" class="empty-cell">此分類沒有合成資料。</td></tr></tbody></table></div>
        <p v-if="activeTab === 'splitMerge'" class="detail-note">Form 有 Split／Merge loader methods，但目前 Detail 路徑沒有呼叫；Core 主查詢也未輸出 DType／DataKey，因此此 tab 在來源流程中不會載入資料。</p>
      </template>
    </section>

    <p class="source-note">Main query 只回傳 Status=1；LotCreate 的 MaterialLotNo 會被當成前段批號，跨廠區資料來自同一個 ReportMode 資料來源。</p>

    <div v-if="packListOpen" class="modal-backdrop" @click.self="packListOpen = false"><section class="info-modal" role="dialog" aria-modal="true" aria-labelledby="pack-list-title">
      <header><div><p class="eyebrow">RT406 / DEV PACKLIST</p><h2 id="pack-list-title">Packing List（Report Mode）</h2></div><button class="quiet" type="button" @click="packListOpen = false">關閉</button></header>
      <dl v-if="selectedPackList"><dt>Lot No</dt><dd>{{ selectedPackList.lotNo }}</dd><dt>Type</dt><dd>{{ selectedPackList.kind }}</dd><dt>Packing List No</dt><dd>{{ selectedPackList.packingListNo }}</dd><dt>Status</dt><dd>{{ selectedPackList.status }}</dd></dl>
      <p v-else class="empty-state">General、Component、Bin 三種 Packing List 都沒有此批號的合成資料。</p>
    </section></div>
  </main>
</template>

<style scoped>
.rt406-page{min-height:100%;padding:24px 28px 18px;color:#17212f;background:#f3f6fa;font:14px/1.45 "Segoe UI",sans-serif}.page-header,.header-actions,.section-heading,.actions,.search-row,.search-mode,.selection-bar,.detail-card header{display:flex;align-items:center;justify-content:space-between;gap:14px}.page-header{margin-bottom:18px}.eyebrow{margin:0 0 4px;color:#0f766e;font-size:11px;font-weight:800;letter-spacing:.12em}.page-header h1{margin:0;font-size:24px}.subtitle,.section-heading p{margin:4px 0 0;color:#697789;font-size:12px}.dev-badge,.dev-detail-note{padding:5px 9px;border:1px solid #a7d7d1;border-radius:99px;color:#0d6c64;background:#ecf9f7;font-size:12px;font-weight:700}.card{margin-bottom:16px;padding:16px 18px;border:1px solid #dce3ec;border-radius:12px;background:#fff;box-shadow:0 2px 8px #23334d0a}.section-heading{align-items:flex-start;margin-bottom:14px}.section-heading h2,.info-modal h2{margin:0;font-size:16px}.actions{justify-content:flex-end}.primary,.quiet{min-height:34px;padding:7px 13px;border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#334155;font:inherit;font-weight:700;cursor:pointer}.primary{border-color:#0f766e;background:#0f766e;color:#fff}.primary:hover{background:#0b625b}.quiet:hover{background:#f2f6fa}.quiet:disabled{opacity:.45;cursor:not-allowed}.search-row{justify-content:flex-start;flex-wrap:wrap;gap:14px 28px}.search-mode{justify-content:flex-start;min-width:min(480px,100%);gap:10px;color:#425166;font-size:13px;font-weight:700}.search-mode span{width:110px}.search-mode input[type="text"],.search-mode input:not([type]){height:36px;min-width:0;flex:1;padding:6px 9px;border:1px solid #cbd5e1;border-radius:6px;font:inherit;font-weight:400}.search-mode input:disabled{background:#f4f6f8;color:#99a3ae}.empty-state{padding:38px 12px;text-align:center;color:#7b8795}.result-pill{color:#64748b;font-size:12px}.legacy-note{margin:0 0 12px;padding:9px 11px;border:1px solid #f2d39a;border-radius:7px;color:#78550b;background:#fff8e9;font-size:12px}.table-wrap{overflow:auto;max-height:calc(100vh - 420px);border:1px solid #e4e9f0;border-radius:7px}.result-table,.detail-table{width:max-content;min-width:100%;border-collapse:separate;border-spacing:0;font-variant-numeric:tabular-nums}.result-table th,.result-table td,.detail-table th,.detail-table td{padding:8px 9px;border-right:1px solid #edf0f4;border-bottom:1px solid #edf0f4;white-space:nowrap}.result-table thead th,.detail-table th{position:sticky;top:0;z-index:1;background:#f4f7fa;color:#475569;text-align:left;font-size:11px}.result-table tbody tr{cursor:pointer}.result-table tbody tr:hover{background:#f4faf9}.result-table tbody tr.selected{background:#e7f5f2}.result-table tbody tr.unclosed{color:#7b8795;background:#fafbfd}.factory-cell{font-weight:800;color:#365a9c}.numeric{text-align:right;font-variant-numeric:tabular-nums}.selection-bar{flex-wrap:wrap;margin-top:12px;padding:11px 12px;border:1px solid #cfe5e0;border-radius:7px;background:#f2faf8}.selection-bar>div:first-child{display:grid;gap:3px}.selection-bar span,.selection-hint{color:#637184;font-size:12px}.detail-card{margin-top:16px}.detail-tabs{display:flex;gap:5px;overflow:auto;margin-bottom:10px;padding-bottom:5px}.detail-tabs button{padding:7px 10px;border:1px solid #d6dee8;border-radius:6px;background:#fff;color:#526175;white-space:nowrap;cursor:pointer}.detail-tabs button.active{border-color:#0f766e;background:#eaf7f5;color:#0b6d63;font-weight:800}.detail-wrap{max-height:260px}.detail-table td{font-size:12px}.empty-cell{text-align:center;color:#8793a1}.detail-note,.source-note{color:#788596;font-size:12px}.detail-note{margin:9px 2px 0}.source-note{padding:0 3px 14px}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:16px;background:#10182870}.info-modal{width:min(520px,95vw);padding:18px;border-radius:12px;background:#fff;box-shadow:0 16px 60px #17212f40}.info-modal header{display:flex;align-items:flex-start;justify-content:space-between;gap:12px;margin-bottom:16px}.info-modal header .eyebrow{color:#0f766e}.info-modal dl{display:grid;grid-template-columns:115px 1fr;gap:8px;margin:0}.info-modal dt{color:#788596}.info-modal dd{margin:0;color:#253247;font-weight:700}.info-modal .empty-state{padding:20px 4px}@media(max-width:900px){.table-wrap{max-height:58vh}}@media(max-width:700px){.rt406-page{padding:16px}.page-header,.section-heading{align-items:flex-start;flex-direction:column}.search-row,.search-mode{align-items:flex-start;flex-direction:column}.search-mode{width:100%;min-width:0}.search-mode span{width:auto}.actions{width:100%;justify-content:flex-start}}
</style>
