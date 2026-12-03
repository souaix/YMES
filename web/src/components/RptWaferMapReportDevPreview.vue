<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type BinCounts = Record<string, number>
type SummaryRow = {
  id: string
  customerNo: string
  opNo: string
  moNo: string
  lotNo: string
  componentNo: string
  customerLotNo: string
  mesLotNo: string
  waferSerialNo: string
  slotNo: number
  productNo: string
  programNo: string
  programVersion: string
  deviceNo: string
  curVersion: number
  totalTestQty: number
  totalPassQty: number
  totalFailQty: number
  yield: number
  startTestTime: string
  endTestTime: string
  uploadDate: string
  bins: BinCounts
  mapText: string
}

const emit = defineEmits<{ close: [] }>()
const pad = (value: number) => String(value).padStart(2, '0')
function atOffset(days: number, hour: number, minute: number): string {
  const date = new Date()
  date.setDate(date.getDate() + days)
  date.setHours(hour, minute, 0, 0)
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`
}
function firstDayOfMonth(): string {
  const date = new Date()
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-01T00:00`
}
function mapText(label: string, seed: number): string {
  const rows = ['    01 02 03 04 05 06 07 08 09 10 11 12']
  const bins = ['  ', '  ', '  ', 'B1', '  ', 'B2', '  ', '  ', 'B3', '  ', '  ', '  ']
  for (let y = 0; y < 12; y += 1) {
    const cells = bins.map((bin, x) => {
      const inside = (x - 5.5) ** 2 + (y - 5.5) ** 2 < 32
      if (!inside) return '  '
      if (bin.trim() && (x * 7 + y * 11 + seed) % 4 === 0) return bin
      return (x + y + seed) % 23 === 0 ? 'B4' : ' .'
    })
    rows.push(`${String(y + 1).padStart(2, '0')} ${cells.join(' ')}`)
  }
  return `WAFER MAP TEXT / ${label}\nSynthetic preview generated from fixed DEV data\n${rows.join('\n')}\n\nLegend: . Pass   B1-B4 Bin result`
}

const sourceRows: SummaryRow[] = [
  { id: 'RTP01-001', customerNo: 'ACME', opNo: 'CP-PROBE-01', moNo: 'MO-CP-26001', lotNo: 'LOT-CP-00811', componentNo: 'CMP-00811-01', customerLotNo: 'AC-LOT-811', mesLotNo: 'LOT-CP-00811', waferSerialNo: 'WF-AC-0811-01', slotNo: 1, productNo: 'IC-88A', programNo: 'CP88A-V3', programVersion: '3.2', deviceNo: 'IC88A-A', curVersion: 1, totalTestQty: 1000, totalPassQty: 972, totalFailQty: 28, yield: 97.2, startTestTime: atOffset(-1, 13, 5), endTestTime: atOffset(-1, 14, 26), uploadDate: atOffset(-1, 14, 31), bins: { BIN00: 972, BIN01: 16, BIN02: 8, BIN03: 4, BIN101: 2 }, mapText: mapText('WF-AC-0811-01 / Slot 1', 1) },
  { id: 'RTP01-002', customerNo: 'ACME', opNo: 'CP-PROBE-01', moNo: 'MO-CP-26001', lotNo: 'LOT-CP-00811', componentNo: 'CMP-00811-02', customerLotNo: 'AC-LOT-811', mesLotNo: 'LOT-CP-00811', waferSerialNo: 'WF-AC-0811-02', slotNo: 2, productNo: 'IC-88A', programNo: 'CP88A-V3', programVersion: '3.2', deviceNo: 'IC88A-A', curVersion: 1, totalTestQty: 1000, totalPassQty: 981, totalFailQty: 19, yield: 98.1, startTestTime: atOffset(-1, 14, 40), endTestTime: atOffset(-1, 15, 5), uploadDate: atOffset(-1, 15, 10), bins: { BIN00: 981, BIN01: 7, BIN02: 9, BIN03: 2, BIN04: 1, BIN101: 1 }, mapText: mapText('WF-AC-0811-02 / Slot 2', 2) },
  { id: 'RTP01-003', customerNo: 'ACME', opNo: 'CP-PROBE-01', moNo: 'MO-CP-26001', lotNo: 'LOT-CP-00811', componentNo: 'CMP-00811-01', customerLotNo: 'AC-LOT-811', mesLotNo: 'LOT-CP-00811', waferSerialNo: 'WF-AC-0811-01', slotNo: 1, productNo: 'IC-88A', programNo: 'CP88A-V2', programVersion: '2.9', deviceNo: 'IC88A-A', curVersion: 0, totalTestQty: 1000, totalPassQty: 966, totalFailQty: 34, yield: 96.6, startTestTime: atOffset(-5, 8, 12), endTestTime: atOffset(-5, 9, 43), uploadDate: atOffset(-5, 9, 48), bins: { BIN00: 966, BIN01: 18, BIN02: 11, BIN03: 5 }, mapText: mapText('WF-AC-0811-01 / History', 3) },
  { id: 'RTP01-004', customerNo: 'NOVA', opNo: 'CP-PROBE-02', moNo: 'MO-CP-26017', lotNo: 'LOT-CP-01420', componentNo: 'CMP-01420-01', customerLotNo: 'NV-LOT-142', mesLotNo: 'LOT-CP-01420', waferSerialNo: 'WF-NV-1420-01', slotNo: 1, productNo: 'IC-42Q', programNo: 'CP42Q-V1', programVersion: '1.4', deviceNo: 'IC42Q-B', curVersion: 1, totalTestQty: 900, totalPassQty: 886, totalFailQty: 14, yield: 98.44, startTestTime: atOffset(-2, 10, 15), endTestTime: atOffset(-2, 11, 8), uploadDate: atOffset(-2, 11, 13), bins: { BIN00: 886, BIN01: 4, BIN02: 3, BIN03: 6, BIN04: 1 }, mapText: mapText('WF-NV-1420-01 / Slot 1', 4) },
]

const criteria = reactive({ customerNo: 'ACME', opNo: 'CP-PROBE-01', moNo: 'MO-CP-26001', lotNo: '', componentNo: '', fromEndTime: firstDayOfMonth(), toEndTime: atOffset(0, 23, 59) })
const enabled = reactive({ customerNo: false, opNo: false, moNo: false, lotNo: false, componentNo: false, fromEndTime: false, toEndTime: false })
const versionMode = ref<'final' | 'history'>('final')
const useExtendedBin = ref(true)
const outputFormat = ref<'xlsx' | 'xls'>('xlsx')
const rows = ref<SummaryRow[]>([])
const selectedIds = ref<string[]>([])
const activeId = ref('')
const viewerId = ref('')
const viewerFontSize = ref(8)
const queried = ref(false)
const message = ref('至少啟用客戶、工單或生產批其中一項，再查詢。')

function clearResults(): void {
  rows.value = []
  selectedIds.value = []
  activeId.value = ''
  viewerId.value = ''
  queried.value = false
}
watch([criteria, enabled, versionMode], () => {
  clearResults()
  message.value = '查詢條件已變更，請重新查詢。'
}, { deep: true, flush: 'sync' })
watch(activeId, (id, previous) => {
  if (id !== previous) viewerId.value = ''
}, { flush: 'sync' })
const customers = ['ACME', 'NOVA']
const operations = ['CP-PROBE-01', 'CP-PROBE-02']
const selectedRows = computed(() => rows.value.filter(row => selectedIds.value.includes(row.id)))
const activeRow = computed(() => rows.value.find(row => row.id === activeId.value) ?? null)
const viewerRow = computed(() => rows.value.find(row => row.id === viewerId.value) ?? null)
const availableBinColumns = computed(() => {
  const bins = new Set<string>()
  for (const row of selectedRows.value) for (const name of Object.keys(row.bins)) bins.add(name)
  return [...bins].filter(name => useExtendedBin.value || Number(name.replace('BIN', '')) <= 100).sort((a, b) => Number(a.replace('BIN', '')) - Number(b.replace('BIN', '')))
})

function toggleFilter(key: keyof typeof enabled): void {
  if (enabled[key]) return
  if (key === 'customerNo' || key === 'opNo' || key === 'moNo' || key === 'lotNo' || key === 'componentNo') criteria[key] = ''
}
function queryRows(): void {
  clearResults()
  const primary = (enabled.customerNo && criteria.customerNo.trim()) || (enabled.moNo && criteria.moNo.trim()) || (enabled.lotNo && criteria.lotNo.trim())
  if (!primary) {
    rows.value = []
    selectedIds.value = []
    viewerId.value = ''
    queried.value = true
    message.value = '至少啟用並填入客戶、工單或生產批其中一項，避免送出空條件。'
    return
  }
  if ((enabled.fromEndTime && !criteria.fromEndTime) || (enabled.toEndTime && !criteria.toEndTime)) {
    message.value = '啟用的 EndTestTime 條件必須有日期。'
    return
  }
  const from = enabled.fromEndTime ? new Date(criteria.fromEndTime).getTime() : Number.NEGATIVE_INFINITY
  const to = enabled.toEndTime ? new Date(criteria.toEndTime).getTime() : Number.POSITIVE_INFINITY
  if ((enabled.fromEndTime && !Number.isFinite(from)) || (enabled.toEndTime && !Number.isFinite(to))) {
    message.value = '啟用的 EndTestTime 條件必須為有效日期。'
    return
  }
  if (from > to) {
    message.value = 'EndTestTime 起點不可晚於迄點。'
    return
  }
  const firstLotStateMatch = enabled.lotNo && criteria.lotNo.trim()
    ? sourceRows.find(row => row.lotNo.toLowerCase().includes(criteria.lotNo.toLowerCase()))
    : undefined
  const injectedLotMo = !enabled.moNo ? firstLotStateMatch?.moNo : undefined
  rows.value = sourceRows.filter(row => {
    if (versionMode.value === 'final' && row.curVersion !== 1) return false
    if (enabled.customerNo && row.customerNo !== criteria.customerNo) return false
    if (enabled.opNo && row.opNo !== criteria.opNo) return false
    if (enabled.moNo && !row.moNo.toLowerCase().includes(criteria.moNo.toLowerCase())) return false
    if (injectedLotMo && row.moNo !== injectedLotMo) return false
    if (enabled.lotNo && !row.lotNo.toLowerCase().includes(criteria.lotNo.toLowerCase())) return false
    if (enabled.componentNo && !row.componentNo.toLowerCase().includes(criteria.componentNo.toLowerCase())) return false
    const endTime = new Date(row.endTestTime).getTime()
    return endTime >= from && endTime <= to
  }).sort((a, b) => a.moNo.localeCompare(b.moNo) || a.opNo.localeCompare(b.opNo) || a.customerLotNo.localeCompare(b.customerLotNo) || a.slotNo - b.slotNo || a.endTestTime.localeCompare(b.endTestTime) || b.uploadDate.localeCompare(a.uploadDate))
  selectedIds.value = []
  activeId.value = rows.value[0]?.id ?? ''
  viewerId.value = ''
  queried.value = true
  message.value = `查詢完成：${rows.value.length} 筆合成 Wafer Bin Summary。`
}
function setSelected(row: SummaryRow, checked: boolean): void {
  selectedIds.value = checked ? [...new Set([...selectedIds.value, row.id])] : selectedIds.value.filter(id => id !== row.id)
  activeId.value = row.id
}
function selectAll(checked: boolean): void {
  selectedIds.value = checked ? rows.value.map(row => row.id) : []
}
function viewMap(): void {
  if (!activeRow.value) {
    message.value = '請先點選一筆結果再檢視 MAP。'
    return
  }
  viewerId.value = activeRow.value.id
  message.value = `已載入 ${activeRow.value.waferSerialNo} 的合成 MAP 文字。`
}
function zoomMap(direction: number): void {
  viewerFontSize.value = Math.max(4, Math.min(18, viewerFontSize.value + direction))
}
function downloadCsv(): void {
  if (!selectedRows.value.length) {
    message.value = '請先勾選要匯出的晶圓。'
    return
  }
  const first = selectedRows.value[0]
  if (selectedRows.value.some(row => row.moNo !== first.moNo)) {
    message.value = '匯出資料必須屬於同一工單。'
    return
  }
  if (selectedRows.value.some(row => row.opNo !== first.opNo)) {
    message.value = '匯出資料必須屬於同一作業站。'
    return
  }
  if (selectedRows.value.some(row => row.customerLotNo !== first.customerLotNo)) {
    message.value = '匯出資料必須屬於同一 CustomerLotNo。'
    return
  }
  if (new Set(selectedRows.value.map(row => row.slotNo)).size !== selectedRows.value.length) {
    message.value = '同一份匯出中不能重複選取 WaferSlotNo。'
    return
  }
  const columns = ['MESComponentNo', 'ProductNo', 'ProgramNo', 'ProgramVersion', 'DeviceNo', 'MONo', 'CustomerLotNo', 'WaferSlotNo', 'MESLotNo', 'OPNo', 'TotalTestQty', 'TotalPassQty', 'TotalFailQty', 'Yield', 'StartTestTime', 'EndTestTime', 'UploadDate', ...availableBinColumns.value]
  const body = selectedRows.value.map(row => [row.componentNo, row.productNo, row.programNo, row.programVersion, row.deviceNo, row.moNo, row.customerLotNo, row.slotNo, row.mesLotNo, row.opNo, row.totalTestQty, row.totalPassQty, row.totalFailQty, row.yield, row.startTestTime, row.endTestTime, row.uploadDate, ...availableBinColumns.value.map(bin => row.bins[bin] ?? 0)].map(value => `"${String(value).replaceAll('"', '""')}"`).join(','))
  const csv = [columns.join(','), ...body].join('\r\n')
  const blob = new Blob([`\ufeff${csv}`], { type: 'text/csv;charset=utf-8' })
  const url = URL.createObjectURL(blob)
  const anchor = document.createElement('a')
  anchor.href = url
  anchor.download = `RTP01_${first.customerLotNo}_${first.opNo}_DEV.csv`
  anchor.click()
  window.setTimeout(() => URL.revokeObjectURL(url), 1000)
  message.value = `DEV 已模擬 ${selectedRows.value.length} 片 ${outputFormat.value.toUpperCase()} 匯出欄位，下載內容為 CSV。`
}
</script>

<template>
  <main class="rtp01-page">
    <header class="page-head"><div><p class="eyebrow">RPT / RTP01</p><h1>WaferMap 報表查詢</h1><p class="subhead">查詢 Bin Summary、檢視 MAP 文字與匯出報表</p></div><button class="quiet" type="button" @click="emit('close')">返回</button></header>
    <section class="panel">
      <div class="panel-heading"><div><h2>查詢條件</h2><p>Customer、MO、Lot 至少啟用一項；日期條件套用 EndTestTime。</p></div><span class="dev-badge">DEV 合成資料</span></div>
      <div class="filters">
        <label class="filter"><span><input v-model="enabled.customerNo" type="checkbox" @change="toggleFilter('customerNo')"> CustomerNo</span><select v-model="criteria.customerNo" :disabled="!enabled.customerNo"><option value="">選擇客戶</option><option v-for="customer in customers" :key="customer">{{ customer }}</option></select></label>
        <label class="filter"><span><input v-model="enabled.opNo" type="checkbox" @change="toggleFilter('opNo')"> OPNo</span><select v-model="criteria.opNo" :disabled="!enabled.opNo"><option value="">選擇作業站</option><option v-for="op in operations" :key="op">{{ op }}</option></select></label>
        <label class="filter"><span><input v-model="enabled.moNo" type="checkbox" @change="toggleFilter('moNo')"> MONo</span><input v-model.trim="criteria.moNo" :disabled="!enabled.moNo" placeholder="工單包含文字"></label>
        <label class="filter"><span><input v-model="enabled.lotNo" type="checkbox" @change="toggleFilter('lotNo')"> LotNoCP</span><input v-model.trim="criteria.lotNo" :disabled="!enabled.lotNo" placeholder="生產批號"></label>
        <label class="filter"><span><input v-model="enabled.componentNo" type="checkbox" @change="toggleFilter('componentNo')"> ComponentNo</span><input v-model.trim="criteria.componentNo" :disabled="!enabled.componentNo" placeholder="元件包含文字"></label>
        <label class="filter"><span><input v-model="enabled.fromEndTime" type="checkbox"> EndTestTime 起</span><input v-model="criteria.fromEndTime" type="datetime-local" :disabled="!enabled.fromEndTime"></label>
        <label class="filter"><span><input v-model="enabled.toEndTime" type="checkbox"> EndTestTime 迄</span><input v-model="criteria.toEndTime" type="datetime-local" :disabled="!enabled.toEndTime"></label>
      </div>
      <div class="search-actions"><fieldset><legend>版本</legend><label><input v-model="versionMode" type="radio" value="final"> Final Result</label><label><input v-model="versionMode" type="radio" value="history"> History</label></fieldset><label class="extension"><input v-model="useExtendedBin" type="checkbox"> DEV 模擬擴充 Bin 參數</label><button class="primary" type="button" @click="queryRows">查詢</button></div>
    </section>

    <section class="panel results-panel">
      <div class="panel-heading results-heading"><div><h2>Wafer Bin Summary</h2><p>{{ rows.length }} 筆結果；已選 {{ selectedIds.length }} 片</p></div><div class="toolbar"><button type="button" :disabled="!rows.length" @click="selectAll(true)">全選</button><button type="button" :disabled="!selectedIds.length" @click="selectAll(false)">全不選</button><button type="button" :disabled="!activeRow" @click="viewMap">View MAP</button><button class="primary" type="button" :disabled="!selectedIds.length" @click="downloadCsv">Export</button></div></div>
      <div class="table-scroll"><table><thead><tr><th><input type="checkbox" :checked="rows.length > 0 && selectedIds.length === rows.length" aria-label="全選結果" @change="selectAll(($event.target as HTMLInputElement).checked)"></th><th>MESComponentNo</th><th>ProductNo</th><th>ProgramNo</th><th>ProgramVersion</th><th>DeviceNo</th><th>MONo</th><th>CustomerLotNo</th><th>WaferSlotNo</th><th>MESLotNo</th><th>OPNo</th><th>Test／Pass／Fail</th><th>Yield</th><th>EndTestTime</th><th>UploadDate</th></tr></thead><tbody>
        <tr v-for="row in rows" :key="row.id" :class="{ active: activeId === row.id }" @click="activeId = row.id"><td><input type="checkbox" :checked="selectedIds.includes(row.id)" :aria-label="`選取 ${row.waferSerialNo}`" @click.stop @change="setSelected(row, ($event.target as HTMLInputElement).checked)"></td><td>{{ row.componentNo }}</td><td>{{ row.productNo }}</td><td>{{ row.programNo }}</td><td>{{ row.programVersion }}</td><td>{{ row.deviceNo }}</td><td>{{ row.moNo }}</td><td>{{ row.customerLotNo }}</td><td>{{ row.slotNo }}</td><td>{{ row.mesLotNo }}</td><td>{{ row.opNo }}</td><td>{{ row.totalTestQty }} / {{ row.totalPassQty }} / {{ row.totalFailQty }}</td><td>{{ row.yield.toFixed(2) }}%</td><td>{{ row.endTestTime.replace('T', ' ') }}</td><td>{{ row.uploadDate.replace('T', ' ') }}</td></tr>
        <tr v-if="queried && !rows.length"><td class="empty" colspan="15">沒有符合條件的合成資料</td></tr><tr v-else-if="!queried"><td class="empty" colspan="15">設定條件後按「查詢」載入 DEV 假資料</td></tr>
      </tbody></table></div><p class="message" role="status">{{ message }}</p>
    </section>

    <section class="lower-grid">
      <section class="panel viewer-panel"><div class="panel-heading"><div><h2>MAPViewer</h2><p v-if="viewerRow">{{ viewerRow.waferSerialNo }} · Slot {{ viewerRow.slotNo }} · {{ viewerRow.customerLotNo }}</p><p v-else>選取一列，再按 View MAP</p></div><div class="zoom"><button type="button" :disabled="!viewerRow" aria-label="縮小 MAP 文字" @click="zoomMap(-1)">A−</button><button type="button" :disabled="!viewerRow" aria-label="放大 MAP 文字" @click="zoomMap(1)">A+</button></div></div><pre v-if="viewerRow" class="map-text" :style="{ fontSize: `${viewerFontSize}px` }" @wheel.prevent="zoomMap($event.deltaY < 0 ? 1 : -1)">{{ viewerRow.mapText }}</pre><div v-else class="viewer-placeholder">MAPTextContent 解壓後會在此以等寬文字顯示。</div></section>
      <section class="panel export-panel"><div class="panel-heading"><div><h2>Excel 匯出</h2><p>來源先由 `wsSYS` 取得範本副檔名與檔案，再填入 Bin Summary／Wafer MAP。</p></div></div><label class="format-field">範本格式<select v-model="outputFormat"><option value="xlsx">XLSX</option><option value="xls">XLS</option></select></label><div class="export-rule"><strong>選列檢查</strong><ul><li>同一 MONo</li><li>同一 OPNo</li><li>同一 CustomerLotNo</li><li>WaferSlotNo 不可重複</li></ul><p>舊程式依 FunctionNo `P_BinSummary And WaferMAP` 取得 DB 範本；DEV 用 CSV 模擬資料列，沒有生成 Excel 範本。</p></div><div class="source-note"><strong>DEV 簡化</strong><p>MAP 預覽使用合成 ASCII 文字；來源 `frmMAPViewer` 顯示解壓後的 MAPTextContent，滑鼠滾輪調整 Consolas 字級。</p><p>擴充 Bin toggle 僅示意系統參數，正式版本須先核對 selected Wafer 的擴充資料。</p></div></section>
    </section>
  </main>
</template>

<style scoped>
.rtp01-page { --ink:#172033; --muted:#65738a; --line:#dce3ec; --teal:#0f766e; max-width:1600px; margin:0 auto; padding:22px 26px 36px; color:var(--ink); }.page-head,.panel-heading,.results-heading,.search-actions,.toolbar,.zoom { display:flex; align-items:center; }.page-head,.panel-heading,.search-actions,.results-heading { justify-content:space-between; gap:16px; }.page-head { margin-bottom:18px; }.page-head h1 { margin:2px 0 4px; font-size:1.65rem; }.eyebrow { margin:0; color:var(--teal); font-size:.72rem; font-weight:800; letter-spacing:.14em; }.subhead,.panel-heading p { margin:4px 0 0; color:var(--muted); font-size:.86rem; }.panel { min-width:0; margin-bottom:16px; padding:18px; background:#fff; border:1px solid var(--line); border-radius:14px; box-shadow:0 5px 16px #1e293b0a; }.panel h2 { margin:0; font-size:1.05rem; }.panel-heading { margin-bottom:15px; }.dev-badge { padding:5px 9px; border-radius:999px; background:#e6f5f2; color:#0f766e; font-size:.72rem; font-weight:700; white-space:nowrap; }.filters { display:grid; grid-template-columns:repeat(4,minmax(180px,1fr)); gap:12px; }.filter { display:grid; gap:7px; min-width:0; font-size:.8rem; font-weight:650; }.filter span { display:flex; align-items:center; gap:7px; }.filter input:not([type=checkbox]),.filter select,.format-field select { width:100%; min-width:0; height:36px; padding:0 9px; border:1px solid #cbd5e1; border-radius:7px; background:white; color:var(--ink); }.filter :disabled { color:#94a3b8; background:#f3f6f9; }.search-actions { margin-top:15px; }.search-actions fieldset { display:flex; align-items:center; gap:15px; margin:0; padding:6px 10px 8px; border:1px solid var(--line); border-radius:8px; }.search-actions legend { padding:0 5px; color:var(--muted); font-size:.72rem; }.search-actions label { display:flex; align-items:center; gap:5px; font-size:.8rem; }.extension { margin-right:auto; color:#526178; font-size:.78rem; }button { min-height:34px; padding:7px 11px; color:#243047; background:#fff; border:1px solid #ccd5e1; border-radius:7px; font:inherit; font-size:.8rem; font-weight:650; cursor:pointer; white-space:nowrap; }button:hover:not(:disabled) { border-color:#7aa9a2; color:var(--teal); }button:disabled { cursor:not-allowed; opacity:.45; }.primary { color:#fff; background:var(--teal); border-color:var(--teal); }.primary:hover:not(:disabled) { color:#fff; background:#0b625b; }.quiet { padding-inline:16px; }.toolbar { flex-wrap:wrap; justify-content:flex-end; gap:7px; }.table-scroll { overflow:auto; border:1px solid var(--line); border-radius:9px; }table { width:100%; min-width:1500px; border-collapse:collapse; font-size:.72rem; }th,td { padding:9px 8px; text-align:left; border-bottom:1px solid #edf1f5; white-space:nowrap; }th { position:sticky; top:0; color:#516078; background:#f4f7fa; font-size:.67rem; z-index:1; }tbody tr { cursor:pointer; }tbody tr:hover { background:#f5faf9; }tbody tr.active { background:#eaf5f3; }.empty { padding:26px; color:var(--muted); text-align:center; }.message { min-height:18px; margin:10px 0 0; color:var(--teal); font-size:.78rem; }.lower-grid { display:grid; grid-template-columns:minmax(0,1.1fr) minmax(330px,.9fr); gap:16px; }.viewer-panel,.export-panel { margin:0; }.zoom { gap:6px; }.map-text { overflow:auto; min-height:300px; max-height:540px; margin:0; padding:17px; border:1px solid #263449; border-radius:9px; color:#d9f4ef; background:#101a29; font-family:Consolas,monospace; line-height:1.35; white-space:pre; }.viewer-placeholder { display:grid; place-items:center; min-height:300px; padding:20px; border:1px dashed #cbd5e1; border-radius:9px; color:#8a97a9; text-align:center; }.format-field { display:flex; align-items:center; gap:12px; max-width:350px; color:var(--muted); font-size:.82rem; }.export-rule,.source-note { margin-top:15px; padding:13px 15px; border-radius:9px; background:#f5f8fa; font-size:.77rem; }.export-rule ul { margin:8px 0; padding-left:19px; line-height:1.7; }.export-rule p,.source-note p { margin:7px 0 0; color:var(--muted); line-height:1.5; }
@media(max-width:1080px) { .filters { grid-template-columns:repeat(2,minmax(160px,1fr)); }.lower-grid { grid-template-columns:1fr; } }
@media(max-width:640px) { .rtp01-page { padding:14px; }.page-head,.results-heading,.search-actions { align-items:flex-start; flex-direction:column; }.filters { grid-template-columns:1fr; }.toolbar { justify-content:flex-start; }.extension { margin-right:0; } }
</style>
