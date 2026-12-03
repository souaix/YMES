<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type BinCounts = Record<string, number>
type WaferRow = {
  id: string
  customerNo: string
  productNo: string
  programNo: string
  programVersion: string
  moNo: string
  opNo: string
  customerLotNo: string
  mesLotNo: string
  lotNo: string
  componentNo: string
  waferSerialNo: string
  waferSlotNo: number
  curVersion: number
  totalTestQty: number
  totalPassQty: number
  totalFailQty: number
  sizeX: number
  sizeY: number
  startTestTime: string
  endTestTime: string
  uploadDate: string
  seed: number
  bins: BinCounts
}
type MapCell = { x: number; y: number; binNo: string }

const emit = defineEmits<{ close: [] }>()
const pad = (value: number) => String(value).padStart(2, '0')
function dayAtOffset(offset: number, hour: number, minute: number): string {
  const date = new Date()
  date.setDate(date.getDate() + offset)
  date.setHours(hour, minute, 0, 0)
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`
}
function monthStart(): string {
  const date = new Date()
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-01T00:00`
}

const sourceRows: WaferRow[] = [
  { id: 'RTP02-001', customerNo: 'ACME', productNo: 'IC-88A', programNo: 'CP88A-V3', programVersion: '3.2', moNo: 'MO-CP-26001', opNo: 'CP-PROBE-01', customerLotNo: 'AC-LOT-811', mesLotNo: 'LOT-CP-00811', lotNo: 'LOT-CP-00811', componentNo: 'CMP-00811-01', waferSerialNo: 'WF-AC-0811-01', waferSlotNo: 1, curVersion: 1, totalTestQty: 1000, totalPassQty: 972, totalFailQty: 28, sizeX: 150, sizeY: 150, startTestTime: dayAtOffset(-1, 13, 5), endTestTime: dayAtOffset(-1, 14, 26), uploadDate: dayAtOffset(-1, 14, 31), seed: 11, bins: { BIN1: 16, BIN2: 8, BIN3: 4, BIN4: 0 } },
  { id: 'RTP02-002', customerNo: 'ACME', productNo: 'IC-88A', programNo: 'CP88A-V3', programVersion: '3.2', moNo: 'MO-CP-26001', opNo: 'CP-PROBE-01', customerLotNo: 'AC-LOT-811', mesLotNo: 'LOT-CP-00811', lotNo: 'LOT-CP-00811', componentNo: 'CMP-00811-02', waferSerialNo: 'WF-AC-0811-02', waferSlotNo: 2, curVersion: 1, totalTestQty: 1000, totalPassQty: 981, totalFailQty: 19, sizeX: 150, sizeY: 150, startTestTime: dayAtOffset(-1, 14, 40), endTestTime: dayAtOffset(-1, 15, 5), uploadDate: dayAtOffset(-1, 15, 10), seed: 22, bins: { BIN1: 7, BIN2: 9, BIN3: 2, BIN4: 1 } },
  { id: 'RTP02-003', customerNo: 'ACME', productNo: 'IC-88A', programNo: 'CP88A-V2', programVersion: '2.9', moNo: 'MO-CP-26001', opNo: 'CP-PROBE-02', customerLotNo: 'AC-LOT-811', mesLotNo: 'LOT-CP-00811', lotNo: 'LOT-CP-00811', componentNo: 'CMP-00811-01', waferSerialNo: 'WF-AC-0811-01', waferSlotNo: 1, curVersion: 0, totalTestQty: 1000, totalPassQty: 966, totalFailQty: 34, sizeX: 150, sizeY: 150, startTestTime: dayAtOffset(-5, 8, 12), endTestTime: dayAtOffset(-5, 9, 43), uploadDate: dayAtOffset(-5, 9, 48), seed: 33, bins: { BIN1: 18, BIN2: 11, BIN3: 5, BIN4: 0 } },
  { id: 'RTP02-004', customerNo: 'NOVA', productNo: 'IC-42Q', programNo: 'CP42Q-V1', programVersion: '1.4', moNo: 'MO-CP-26017', opNo: 'CP-PROBE-02', customerLotNo: 'NV-LOT-142', mesLotNo: 'LOT-CP-01420', lotNo: 'LOT-CP-01420', componentNo: 'CMP-01420-01', waferSerialNo: 'WF-NV-1420-01', waferSlotNo: 1, curVersion: 1, totalTestQty: 900, totalPassQty: 886, totalFailQty: 14, sizeX: 150, sizeY: 150, startTestTime: dayAtOffset(-2, 10, 15), endTestTime: dayAtOffset(-2, 11, 8), uploadDate: dayAtOffset(-2, 11, 13), seed: 44, bins: { BIN1: 4, BIN2: 3, BIN3: 6, BIN4: 1 } },
  { id: 'RTP02-005', customerNo: 'ORBIT', productNo: 'IC-17M', programNo: 'CP17M-V5', programVersion: '5.0', moNo: 'MO-CP-25992', opNo: 'CP-PROBE-01', customerLotNo: 'OB-LOT-309', mesLotNo: 'LOT-CP-00309', lotNo: 'LOT-CP-00309', componentNo: 'CMP-00309-04', waferSerialNo: 'WF-OB-0309-04', waferSlotNo: 4, curVersion: 1, totalTestQty: 850, totalPassQty: 842, totalFailQty: 8, sizeX: 200, sizeY: 200, startTestTime: dayAtOffset(-12, 17, 25), endTestTime: dayAtOffset(-12, 18, 51), uploadDate: dayAtOffset(-12, 18, 56), seed: 55, bins: { BIN1: 2, BIN2: 1, BIN3: 0, BIN4: 5 } },
]

const criteria = reactive({ customerNo: 'ACME', opNo: 'CP-PROBE-01', moNo: 'MO-CP-26001', lotNo: '', componentNo: '', fromTime: monthStart(), toTime: dayAtOffset(0, 23, 59) })
const enabled = reactive({ customerNo: false, opNo: false, moNo: false, lotNo: false, componentNo: false, fromTime: false, toTime: false })
const resultMode = ref<'final' | 'history'>('final')
const rows = ref<WaferRow[]>([])
const selectedIds = ref<string[]>([])
const activeId = ref('')
const mapRowId = ref('')
const message = ref('請啟用客戶、工單或批號條件，再查詢合成資料。')
const binNames = ['BIN1', 'BIN2', 'BIN3', 'BIN4']
const defaultColors: Record<string, string> = { PASS: '#16a34a', BIN1: '#dc3545', BIN2: '#f59e0b', BIN3: '#7c3aed', BIN4: '#0ea5e9' }
const binColors = reactive<Record<string, string>>({})
const colorBin = ref('BIN1')
const draftColor = ref(defaultColors.BIN1)
const pageLayout = ref<'single' | 'multi'>('single')
const hasQueried = ref(false)

function clearResults(): void {
  rows.value = []
  selectedIds.value = []
  activeId.value = ''
  mapRowId.value = ''
  hasQueried.value = false
}

watch([criteria, enabled, resultMode], () => {
  clearResults()
  message.value = '查詢條件已變更，請重新查詢。'
}, { deep: true, flush: 'sync' })
watch(activeId, (id, previous) => {
  if (id !== previous) mapRowId.value = ''
}, { flush: 'sync' })

const customers = ['ACME', 'NOVA', 'ORBIT']
const operations = ['CP-PROBE-01', 'CP-PROBE-02']
const selectedRows = computed(() => rows.value.filter(row => selectedIds.value.includes(row.id)))
const activeRow = computed(() => rows.value.find(row => row.id === activeId.value) ?? null)
const mapRow = computed(() => rows.value.find(row => row.id === mapRowId.value) ?? null)
const binLegend = computed(() => binNames.filter(bin => rows.value.some(row => row.bins[bin] > 0)))
const selectedProgramColorKey = computed(() => selectedRows.value.length ? `${selectedRows.value[0].programNo}|${selectedRows.value[0].programVersion}` : '')
watch([colorBin, selectedProgramColorKey], () => {
  draftColor.value = selectedProgramColorKey.value
    ? binColors[`${selectedProgramColorKey.value}|${colorBin.value}`] || defaultColors[colorBin.value]
    : defaultColors[colorBin.value]
}, { immediate: true })

const mapCells = computed<MapCell[]>(() => {
  const row = mapRow.value
  if (!row) return []
  const cells: MapCell[] = []
  for (let y = 0; y < 13; y += 1) {
    for (let x = 0; x < 13; x += 1) {
      const px = 24 + x * 11
      const py = 24 + y * 11
      if ((px - 90) ** 2 + (py - 90) ** 2 > 72 ** 2) continue
      const value = (x * 17 + y * 31 + row.seed * 13) % 100
      const binNo = value < 7 ? 'BIN1' : value < 12 ? 'BIN2' : value < 15 ? 'BIN3' : value < 17 ? 'BIN4' : 'PASS'
      cells.push({ x: px, y: py, binNo })
    }
  }
  return cells
})

function colorFor(binNo: string, row: WaferRow | null = mapRow.value): string {
  if (binNo === 'PASS') return defaultColors.PASS
  const key = row ? `${row.programNo}|${row.programVersion}|${binNo}` : ''
  return binColors[key] || defaultColors[binNo] || '#64748b'
}
function onToggle(key: keyof typeof enabled): void {
  if (enabled[key]) return
  if (key === 'customerNo' || key === 'opNo' || key === 'moNo' || key === 'lotNo' || key === 'componentNo') criteria[key] = ''
}
function queryRows(): void {
  clearResults()
  for (const key of Object.keys(binColors)) delete binColors[key]
  const primaryEnabled = (enabled.customerNo && criteria.customerNo.trim()) || (enabled.moNo && criteria.moNo.trim()) || (enabled.lotNo && criteria.lotNo.trim())
  if (!primaryEnabled) {
    message.value = '至少啟用並填入客戶、工單或批號其中一項，避免送出無條件查詢。'
    rows.value = []
    selectedIds.value = []
    mapRowId.value = ''
    hasQueried.value = true
    return
  }
  const from = enabled.fromTime ? new Date(criteria.fromTime).getTime() : Number.NEGATIVE_INFINITY
  const to = enabled.toTime ? new Date(criteria.toTime).getTime() : Number.POSITIVE_INFINITY
  if ((enabled.fromTime && (!criteria.fromTime || !Number.isFinite(from))) || (enabled.toTime && (!criteria.toTime || !Number.isFinite(to)))) {
    message.value = '已啟用的時間條件必須為有效日期與時間。'
    return
  }
  if (from > to) {
    message.value = '測試開始時間起不可晚於測試結束時間迄。'
    return
  }
  rows.value = sourceRows.filter(row => {
    if (resultMode.value === 'final' && row.curVersion !== 1) return false
    if (enabled.customerNo && row.customerNo !== criteria.customerNo) return false
    if (enabled.opNo && row.opNo !== criteria.opNo) return false
    if (enabled.moNo && !row.moNo.toLowerCase().includes(criteria.moNo.toLowerCase())) return false
    if (enabled.lotNo && !row.lotNo.toLowerCase().includes(criteria.lotNo.toLowerCase())) return false
    if (enabled.componentNo && !row.componentNo.toLowerCase().includes(criteria.componentNo.toLowerCase())) return false
    const start = new Date(row.startTestTime).getTime()
    const end = new Date(row.endTestTime).getTime()
    return start >= from && end <= to
  }).sort((a, b) => a.moNo.localeCompare(b.moNo) || a.opNo.localeCompare(b.opNo) || a.customerLotNo.localeCompare(b.customerLotNo) || a.mesLotNo.localeCompare(b.mesLotNo) || a.waferSlotNo - b.waferSlotNo || a.endTestTime.localeCompare(b.endTestTime) || a.uploadDate.localeCompare(b.uploadDate))
  selectedIds.value = []
  activeId.value = rows.value[0]?.id ?? ''
  mapRowId.value = ''
  hasQueried.value = true
  message.value = `查詢完成：${rows.value.length} 筆合成晶圓摘要。`
}
function setSelected(row: WaferRow, checked: boolean): void {
  selectedIds.value = checked ? [...new Set([...selectedIds.value, row.id])] : selectedIds.value.filter(id => id !== row.id)
  activeId.value = row.id
}
function selectAll(checked: boolean): void {
  selectedIds.value = checked ? rows.value.map(row => row.id) : []
}
function viewWafer(): void {
  if (!activeRow.value) {
    message.value = '請先在結果表選取一列再檢視晶圓圖。'
    return
  }
  mapRowId.value = activeRow.value.id
  message.value = `已載入 ${activeRow.value.waferSerialNo} 的合成晶圓圖與 Bin 摘要。`
}
function downloadFile(fileName: string, content: string, type: string): void {
  const blob = new Blob([content], { type })
  const url = URL.createObjectURL(blob)
  const anchor = document.createElement('a')
  anchor.href = url
  anchor.download = fileName
  anchor.click()
  URL.revokeObjectURL(url)
}
function exportReport(): void {
  if (!selectedRows.value.length) {
    message.value = '請勾選要匯出的晶圓。'
    return
  }
  if (selectedRows.value.length > 25) {
    message.value = '原程式限制單次最多 25 片晶圓。'
    return
  }
  const first = selectedRows.value[0]
  if (selectedRows.value.some(row => row.programNo !== first.programNo || row.programVersion !== first.programVersion)) {
    message.value = '選取晶圓的 ProgramNo／ProgramVersion 不一致，無法合併匯出或套用 Bin 顏色。'
    return
  }
  if (selectedRows.value.some(row => row.moNo !== first.moNo || row.customerLotNo !== first.customerLotNo)) {
    message.value = '選取晶圓必須屬於相同工單及客戶批號。'
    return
  }
  if (selectedRows.value.some(row => row.sizeX !== first.sizeX || row.sizeY !== first.sizeY)) {
    message.value = '選取晶圓的 SizeX／SizeY 必須一致。'
    return
  }
  const headers = ['Layout', 'CustomerNo', 'MONo', 'CustomerLotNo', 'OPNo', 'MESLotNo', 'ComponentNo', 'WaferSerialNo', 'SlotNo', 'ProductNo', 'ProgramNo', 'ProgramVersion', 'CurVersion', 'TotalTestQty', 'TotalPassQty', 'TotalFailQty', ...binNames]
  const csv = [headers.join(','), ...selectedRows.value.map(row => [pageLayout.value, row.customerNo, row.moNo, row.customerLotNo, row.opNo, row.mesLotNo, row.componentNo, row.waferSerialNo, row.waferSlotNo, row.productNo, row.programNo, row.programVersion, row.curVersion, row.totalTestQty, row.totalPassQty, row.totalFailQty, ...binNames.map(bin => row.bins[bin] ?? 0)].map(value => `"${String(value).replaceAll('"', '""')}"`).join(','))].join('\r\n')
  downloadFile(`RTP02_${first.customerLotNo}_${pageLayout.value}.csv`, `\ufeff${csv}`, 'text/csv;charset=utf-8')
  message.value = `已下載 ${selectedRows.value.length} 片的 DEV ${pageLayout.value === 'single' ? '單頁' : '多頁'}報表資料。`
}
function exportMapSvg(): void {
  if (!mapRow.value) {
    message.value = '請先檢視單片晶圓圖。'
    return
  }
  const dots = mapCells.value.map(cell => `<circle cx="${cell.x}" cy="${cell.y}" r="4.6" fill="${colorFor(cell.binNo)}"/>`).join('')
  const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="420" height="460" viewBox="0 0 220 240"><rect width="220" height="240" rx="14" fill="#fff"/><text x="110" y="18" text-anchor="middle" font-family="sans-serif" font-size="8">${mapRow.value.waferSerialNo} / Slot ${mapRow.value.waferSlotNo}</text><circle cx="90" cy="90" r="74" fill="#f8fafc" stroke="#94a3b8" stroke-width="1.2"/>${dots}<text x="90" y="184" text-anchor="middle" font-family="sans-serif" font-size="7">合成 Wafer Map 預覽</text></svg>`
  downloadFile(`${mapRow.value.waferSerialNo}_map.svg`, svg, 'image/svg+xml;charset=utf-8')
  message.value = '已下載目前晶圓圖的 DEV SVG。'
}
function applyBinColor(): void {
  if (!selectedProgramColorKey.value) {
    message.value = '先勾選同一 Program／Version 的晶圓，再設定 Bin 色彩。'
    return
  }
  if (selectedRows.value.some(row => `${row.programNo}|${row.programVersion}` !== selectedProgramColorKey.value)) {
    message.value = '同一批選取資料必須使用相同 ProgramNo／ProgramVersion。'
    return
  }
  binColors[`${selectedProgramColorKey.value}|${colorBin.value}`] = draftColor.value
  message.value = `${selectedProgramColorKey.value} 的 ${colorBin.value} 色彩已套用於本次 DEV 預覽。`
}
function onColorChange(event: Event): void {
  const input = event.target as HTMLInputElement
  draftColor.value = input.value
}
</script>

<template>
  <main class="rtp02-page">
    <header class="page-head">
      <div><p class="eyebrow">RPT / RTP02</p><h1>晶圓視覺化報表</h1><p class="subhead">晶圓 Bin Map 查詢、單片檢視與多片報表匯出</p></div>
      <button class="quiet" type="button" @click="emit('close')">返回</button>
    </header>

    <section class="panel search-panel" aria-labelledby="search-title">
      <div class="panel-heading"><div><h2 id="search-title">查詢條件</h2><p>啟用 checkbox 才會套用條件；客戶、工單、批號至少一項必填。</p></div><span class="dev-badge">DEV 合成資料</span></div>
      <div class="filters">
        <label class="filter"><span><input v-model="enabled.customerNo" type="checkbox" @change="onToggle('customerNo')"> 客戶</span><select v-model="criteria.customerNo" :disabled="!enabled.customerNo"><option value="">選擇客戶</option><option v-for="customer in customers" :key="customer">{{ customer }}</option></select></label>
        <label class="filter"><span><input v-model="enabled.opNo" type="checkbox" @change="onToggle('opNo')"> 作業站</span><select v-model="criteria.opNo" :disabled="!enabled.opNo"><option value="">選擇 OP</option><option v-for="op in operations" :key="op">{{ op }}</option></select></label>
        <label class="filter"><span><input v-model="enabled.moNo" type="checkbox" @change="onToggle('moNo')"> 工單</span><input v-model.trim="criteria.moNo" :disabled="!enabled.moNo" placeholder="輸入工單片段"></label>
        <label class="filter"><span><input v-model="enabled.lotNo" type="checkbox" @change="onToggle('lotNo')"> 生產批號</span><input v-model.trim="criteria.lotNo" :disabled="!enabled.lotNo" placeholder="輸入 LotNo 片段"></label>
        <label class="filter"><span><input v-model="enabled.componentNo" type="checkbox" @change="onToggle('componentNo')"> 元件</span><input v-model.trim="criteria.componentNo" :disabled="!enabled.componentNo" placeholder="輸入 ComponentNo 片段"></label>
        <label class="filter"><span><input v-model="enabled.fromTime" type="checkbox"> 測試開始時間起</span><input v-model="criteria.fromTime" type="datetime-local" :disabled="!enabled.fromTime"></label>
        <label class="filter"><span><input v-model="enabled.toTime" type="checkbox"> 測試結束時間迄</span><input v-model="criteria.toTime" type="datetime-local" :disabled="!enabled.toTime"></label>
      </div>
      <div class="search-actions"><fieldset><legend>結果版本</legend><label><input v-model="resultMode" type="radio" value="final"> Final Result</label><label><input v-model="resultMode" type="radio" value="history"> History</label></fieldset><button class="primary" type="button" @click="queryRows">查詢</button></div>
    </section>

    <section class="panel result-panel">
      <div class="panel-heading results-heading"><div><h2>晶圓摘要</h2><p>{{ rows.length }} 筆結果，已勾選 {{ selectedIds.length }} 片</p></div><div class="toolbar"><button type="button" :disabled="!rows.length" @click="selectAll(true)">全選</button><button type="button" :disabled="!selectedIds.length" @click="selectAll(false)">取消全選</button><button type="button" :disabled="!activeRow" @click="viewWafer">單片檢視</button><button class="primary" type="button" :disabled="!selectedIds.length" @click="exportReport">匯出報表</button></div></div>
      <div class="table-scroll"><table><thead><tr><th><input type="checkbox" :checked="rows.length > 0 && selectedIds.length === rows.length" aria-label="全選晶圓" @change="selectAll(($event.target as HTMLInputElement).checked)"></th><th>MES Component</th><th>ProductNo</th><th>ProgramNo</th><th>ProgramVersion</th><th>MONo</th><th>OPNo</th><th>CustomerLotNo</th><th>WaferSlotNo</th><th>EndTestTime</th><th>UploadDate</th></tr></thead>
        <tbody><tr v-for="row in rows" :key="row.id" :class="{ active: activeId === row.id }" @click="activeId = row.id"><td><input type="checkbox" :checked="selectedIds.includes(row.id)" :aria-label="`選取 ${row.waferSerialNo}`" @click.stop @change="setSelected(row, ($event.target as HTMLInputElement).checked)"></td><td>{{ row.componentNo }}</td><td>{{ row.productNo }}</td><td>{{ row.programNo }}</td><td>{{ row.programVersion }}</td><td>{{ row.moNo }}</td><td>{{ row.opNo }}</td><td>{{ row.customerLotNo }}</td><td>{{ row.waferSlotNo }}</td><td>{{ row.endTestTime.replace('T', ' ') }}</td><td>{{ row.uploadDate.replace('T', ' ') }}</td></tr>
          <tr v-if="hasQueried && !rows.length"><td class="empty" colspan="11">沒有符合條件的合成資料</td></tr><tr v-else-if="!hasQueried"><td class="empty" colspan="11">設定條件後按「查詢」載入 DEV 假資料</td></tr>
        </tbody></table></div>
      <p class="message" role="status">{{ message }}</p>
    </section>

    <section class="lower-grid">
      <section class="panel map-panel"><div class="panel-heading"><div><h2>Wafer Map 單片檢視</h2><p v-if="mapRow">{{ mapRow.customerLotNo }} · {{ mapRow.waferSerialNo }} · Slot {{ mapRow.waferSlotNo }}</p><p v-else>選取結果列並按「單片檢視」載入地圖</p></div><button type="button" :disabled="!mapRow" @click="exportMapSvg">下載 SVG</button></div>
        <div v-if="mapRow" class="map-content"><svg class="wafer-map" viewBox="0 0 180 180" role="img" :aria-label="`${mapRow.waferSerialNo} 合成晶圓圖`"><circle cx="90" cy="90" r="75" class="wafer-outline"/><path d="M76 163 Q90 169 104 163" class="wafer-notch"/><circle v-for="(cell, index) in mapCells" :key="`${cell.x}-${cell.y}-${index}`" :cx="cell.x" :cy="cell.y" r="4.8" :fill="colorFor(cell.binNo)" /></svg><div class="map-details"><p><span>產品</span><strong>{{ mapRow.productNo }}</strong></p><p><span>工單／OP</span><strong>{{ mapRow.moNo }} / {{ mapRow.opNo }}</strong></p><p><span>尺寸</span><strong>{{ mapRow.sizeX }} × {{ mapRow.sizeY }}</strong></p><p><span>測試／良品／不良</span><strong>{{ mapRow.totalTestQty }} / {{ mapRow.totalPassQty }} / {{ mapRow.totalFailQty }}</strong></p><div class="legend"><span><i :style="{ background: defaultColors.PASS }"></i>Pass</span><span v-for="bin in binLegend" :key="bin"><i :style="{ background: colorFor(bin, mapRow) }"></i>{{ bin }} · {{ mapRow.bins[bin] ?? 0 }}</span></div><small>地圖點位為合成預覽示意；摘要數量使用固定假資料。</small></div></div>
        <div v-else class="map-placeholder"><span>◎</span><p>尚未載入晶圓圖</p></div>
      </section>
      <section class="panel export-panel"><div class="panel-heading"><div><h2>報表與 Bin 色彩</h2><p>匯出前檢查同 Program／Version、同工單及客戶批號、尺寸一致。</p></div></div>
        <fieldset class="layout-choice"><legend>多片報表版面</legend><label><input v-model="pageLayout" type="radio" value="single"> Single Page（同頁彙整）</label><label><input v-model="pageLayout" type="radio" value="multi"> Multi Page（每片分頁）</label></fieldset>
        <div class="color-editor"><h3>設定 Bin 顏色</h3><label>Bin<select v-model="colorBin"><option v-for="bin in binNames" :key="bin">{{ bin }}</option></select></label><label>色彩<input type="color" :value="draftColor" :disabled="!selectedRows.length" @input="onColorChange"></label><button type="button" :disabled="!selectedRows.length" @click="applyBinColor">套用至所選 Program</button><small>來源由 `PD_P_CPProgramDefine` 與 `PD_P_CPProgramDefineBin` 的本機設定流程管理；此 DEV 僅在畫面暫存。</small></div>
        <div class="source-note"><strong>來源行為</strong><p>單片檢視對應舊程式單片 Excel；多片匯出最多 25 片，Single Page／Multi Page 分別合併或分頁。</p><p>DEV 匯出 CSV／SVG，未呼叫 Service、API、資料庫或寫入 bin 色彩設定。</p></div>
      </section>
    </section>
  </main>
</template>

<style scoped>
.rtp02-page { --ink:#172033; --muted:#65738a; --line:#dce3ec; --teal:#0f766e; max-width:1600px; margin:0 auto; padding:22px 26px 36px; color:var(--ink); }
.page-head,.panel-heading,.search-actions,.results-heading,.toolbar,.map-content,.legend,.layout-choice,.color-editor label { display:flex; align-items:center; }
.page-head,.panel-heading,.results-heading,.search-actions { justify-content:space-between; gap:16px; }
.page-head { margin-bottom:18px; }.page-head h1 { margin:2px 0 4px; font-size:1.65rem; }.eyebrow { margin:0; color:var(--teal); font-size:.72rem; font-weight:800; letter-spacing:.14em; }.subhead,.panel-heading p { margin:4px 0 0; color:var(--muted); font-size:.86rem; }
.panel { min-width:0; margin-bottom:16px; padding:18px; background:#fff; border:1px solid var(--line); border-radius:14px; box-shadow:0 5px 16px #1e293b0a; }.panel h2 { margin:0; font-size:1.05rem; }.panel-heading { margin-bottom:15px; }.dev-badge { padding:5px 9px; border-radius:999px; background:#e6f5f2; color:#0f766e; font-size:.72rem; font-weight:700; white-space:nowrap; }
.filters { display:grid; grid-template-columns:repeat(4,minmax(180px,1fr)); gap:12px; }.filter { display:grid; gap:7px; min-width:0; font-size:.82rem; font-weight:650; }.filter span { display:flex; align-items:center; gap:7px; }.filter input:not([type=checkbox]),.filter select,.color-editor select { width:100%; min-width:0; height:36px; padding:0 9px; border:1px solid #cbd5e1; border-radius:7px; background:white; color:var(--ink); }.filter :disabled { color:#94a3b8; background:#f3f6f9; }.search-actions { margin-top:15px; }.search-actions fieldset,.layout-choice { display:flex; align-items:center; gap:15px; margin:0; padding:6px 10px 8px; border:1px solid var(--line); border-radius:8px; }.search-actions legend,.layout-choice legend { padding:0 5px; color:var(--muted); font-size:.72rem; }.search-actions label,.layout-choice label { display:flex; align-items:center; gap:5px; font-size:.82rem; }
button { min-height:34px; padding:7px 11px; color:#243047; background:#fff; border:1px solid #ccd5e1; border-radius:7px; font:inherit; font-size:.8rem; font-weight:650; cursor:pointer; white-space:nowrap; }button:hover:not(:disabled) { border-color:#7aa9a2; color:var(--teal); }button:disabled { cursor:not-allowed; opacity:.45; }.primary { color:white; background:var(--teal); border-color:var(--teal); }.primary:hover:not(:disabled) { color:white; background:#0b625b; }.quiet { padding-inline:16px; }
.toolbar { flex-wrap:wrap; justify-content:flex-end; gap:7px; }.table-scroll { overflow:auto; border:1px solid var(--line); border-radius:9px; }table { width:100%; min-width:1250px; border-collapse:collapse; font-size:.76rem; }th,td { padding:9px 8px; text-align:left; border-bottom:1px solid #edf1f5; white-space:nowrap; }th { position:sticky; top:0; color:#516078; background:#f4f7fa; font-size:.7rem; z-index:1; }tbody tr { cursor:pointer; }tbody tr:hover { background:#f5faf9; }tbody tr.active { background:#eaf5f3; }td small { display:block; margin-top:3px; color:var(--muted); font-size:.68rem; }.version-tag { padding:3px 7px; border-radius:999px; font-size:.68rem; }.current { color:#08766c; background:#daf2ed; }.old { color:#8a5d12; background:#fff0c7; }.empty { padding:26px; color:var(--muted); text-align:center; }.message { min-height:18px; margin:10px 0 0; color:var(--teal); font-size:.78rem; }
.lower-grid { display:grid; grid-template-columns:minmax(0,1.15fr) minmax(340px,.85fr); gap:16px; }.map-panel,.export-panel { margin:0; }.map-content { align-items:flex-start; justify-content:center; gap:28px; }.wafer-map { width:min(100%,320px); flex:none; }.wafer-outline { fill:#f8fafc; stroke:#94a3b8; stroke-width:1.4; }.wafer-notch { fill:none; stroke:#64748b; stroke-width:2; }.map-details { width:min(100%,360px); padding-top:8px; }.map-details p { display:flex; justify-content:space-between; gap:10px; margin:0; padding:9px 0; border-bottom:1px solid #edf1f5; font-size:.78rem; }.map-details p span { color:var(--muted); }.map-details p strong { text-align:right; }.legend { flex-wrap:wrap; gap:10px; margin:15px 0; }.legend span { display:flex; align-items:center; gap:5px; color:#475569; font-size:.73rem; }.legend i { width:10px; height:10px; border-radius:50%; }.map-details small,.color-editor small { color:var(--muted); line-height:1.5; }.map-placeholder { display:grid; place-content:center; min-height:280px; color:#94a3b8; text-align:center; }.map-placeholder span { font-size:4rem; }.map-placeholder p { margin:0; }
.layout-choice { flex-wrap:wrap; margin-bottom:18px; }.color-editor { display:grid; grid-template-columns:1fr 1fr; gap:12px; padding:14px; border:1px solid var(--line); border-radius:10px; }.color-editor h3 { grid-column:1/-1; margin:0; font-size:.9rem; }.color-editor label { flex-direction:column; align-items:flex-start; gap:6px; color:var(--muted); font-size:.75rem; }.color-editor label input[type=color] { width:100%; height:36px; padding:3px; border:1px solid #cbd5e1; border-radius:7px; background:white; }.color-editor button,.color-editor small { grid-column:1/-1; }.source-note { margin-top:15px; padding:12px 14px; background:#f6f8fb; border-radius:9px; font-size:.77rem; }.source-note p { margin:7px 0 0; color:var(--muted); line-height:1.5; }
@media(max-width:1080px) { .filters { grid-template-columns:repeat(2,minmax(160px,1fr)); }.lower-grid { grid-template-columns:1fr; } }
@media(max-width:640px) { .rtp02-page { padding:14px; }.page-head,.results-heading,.search-actions { align-items:flex-start; flex-direction:column; }.filters { grid-template-columns:1fr; }.search-actions fieldset { flex-wrap:wrap; }.toolbar { justify-content:flex-start; }.map-content { flex-direction:column; align-items:center; gap:8px; }.map-details { width:100%; }.color-editor { grid-template-columns:1fr; }.color-editor h3,.color-editor button,.color-editor small { grid-column:1; } }
</style>
