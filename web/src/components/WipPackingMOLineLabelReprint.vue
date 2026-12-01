<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type PackingLevel = 1 | 2 | 3 | 4 | 5 | 6
type PackRow = {
  packingNo: string
  moNo: string
  level: PackingLevel
  levelName: string
  parentPackingNo: string
  closeFlag: 0 | 1
  qty: number
  unitNo: string
  productNo: string
  productVersion: string
  lotNos: string[]
  updatedAt: string
}
type LabelRule = { moNo: string; labelType: string; level: PackingLevel; labelName: string; printerName: string; labelPath: string; printCount: number; selected: boolean }
type PrintLog = { id: number; packingNo: string; level: PackingLevel; labelType: string; labelName: string; mode: 'PrintContent' | 'RePrintContent'; printerName: string; createdAt: string; labelQty: number; content: string[]; description: string; result: string }
type PreviewState = { rows: PackRow[]; labels: LabelRule[]; logs: PrintLog[]; nextId: number }

const props = defineProps<{ developmentPreview?: boolean }>()
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview === true)
const storageKey = 'ymes.dev.wp602-packing-label-reprint.v1'

function seedState(): PreviewState {
  const rows: PackRow[] = [
    { packingNo: 'DEV-PK-L1-260120-001', moNo: 'DEV-MO-602-01', level: 1, levelName: '內盒', parentPackingNo: 'DEV-PK-L2-260120-001', closeFlag: 1, qty: 12, unitNo: 'PCS', productNo: 'DEV-PRD-602-01', productVersion: 'A01', lotNos: ['DEV-LOT-602-001', 'DEV-LOT-602-002'], updatedAt: '2026-11-30 09:42:16' },
    { packingNo: 'DEV-PK-L1-260120-002', moNo: 'DEV-MO-602-01', level: 1, levelName: '內盒', parentPackingNo: 'DEV-PK-L2-260120-001', closeFlag: 1, qty: 8, unitNo: 'PCS', productNo: 'DEV-PRD-602-01', productVersion: 'A01', lotNos: ['DEV-LOT-602-003'], updatedAt: '2026-11-30 10:08:03' },
    { packingNo: 'DEV-PK-L2-260120-001', moNo: 'DEV-MO-602-01', level: 2, levelName: '外箱', parentPackingNo: 'DEV-PK-L3-260120-001', closeFlag: 1, qty: 20, unitNo: 'PCS', productNo: 'DEV-PRD-602-01', productVersion: 'A01', lotNos: ['DEV-LOT-602-001', 'DEV-LOT-602-002', 'DEV-LOT-602-003'], updatedAt: '2026-11-30 10:10:45' },
    { packingNo: 'DEV-PK-L3-260120-001', moNo: 'DEV-MO-602-01', level: 3, levelName: '棧板', parentPackingNo: '', closeFlag: 0, qty: 20, unitNo: 'PCS', productNo: 'DEV-PRD-602-01', productVersion: 'A01', lotNos: ['DEV-LOT-602-001', 'DEV-LOT-602-002', 'DEV-LOT-602-003'], updatedAt: '2026-11-30 10:11:02' },
    { packingNo: 'DEV-PK-L1-260221-001', moNo: 'DEV-MO-602-02', level: 1, levelName: 'Tray', parentPackingNo: '', closeFlag: 1, qty: 10, unitNo: 'PCS', productNo: 'DEV-PRD-602-02', productVersion: 'B02', lotNos: ['DEV-LOT-602-101'], updatedAt: '2026-11-30 14:27:50' },
  ]
  const labels: LabelRule[] = [
    { moNo: 'DEV-MO-602-01', labelType: 'L1_T1', level: 1, labelName: '內盒-Type1', printerName: 'DEV-ZEBRA-01', labelPath: 'DEV\u002fPRD602\u002fL1_T1.lbl', printCount: 1, selected: true },
    { moNo: 'DEV-MO-602-01', labelType: 'L1_T2', level: 1, labelName: '內盒-Type2', printerName: 'DEV-LABEL-02', labelPath: 'DEV\u002fPRD602\u002fL1_T2.lbl', printCount: 1, selected: false },
    { moNo: 'DEV-MO-602-01', labelType: 'L2_T1', level: 2, labelName: '外箱-Type1', printerName: 'DEV-ZEBRA-01', labelPath: 'DEV\u002fPRD602\u002fL2_T1.lbl', printCount: 2, selected: true },
    { moNo: 'DEV-MO-602-01', labelType: 'L3_T1', level: 3, labelName: '棧板-Type1', printerName: 'DEV-LABEL-02', labelPath: 'DEV\u002fPRD602\u002fL3_T1.lbl', printCount: 1, selected: true },
    { moNo: 'DEV-MO-602-02', labelType: 'L1_T1', level: 1, labelName: 'Tray-Type1', printerName: 'DEV-ZEBRA-02', labelPath: 'DEV\u002fPRD602B\u002fL1_T1.lbl', printCount: 1, selected: false },
  ]
  const logs: PrintLog[] = [{
    id: 1, packingNo: 'DEV-PK-L1-260120-001', level: 1, labelType: 'L1_T1', labelName: '內盒-Type1',
    mode: 'RePrintContent', printerName: 'DEV-ZEBRA-01', createdAt: '2026-11-30 09:45:02', labelQty: 1,
    content: ['PackingNo=DEV-PK-L1-260120-001', 'MONo=DEV-MO-602-01', 'ProductNo=DEV-PRD-602-01', 'ProductVersion=A01', 'LabelType=L1_T1', 'LOT=DEV-LOT-602-001,DEV-LOT-602-002', 'QTY=12 PCS'],
    description: 'DEV 原始標籤快照', result: '成功',
  }]
  return { rows, labels, logs, nextId: 2 }
}

function loadState(): PreviewState {
  if (!import.meta.env.DEV) return seedState()
  try {
    const raw = localStorage.getItem(storageKey)
    if (!raw) return seedState()
    const parsed = JSON.parse(raw) as PreviewState
    if (!Array.isArray(parsed.rows) || !Array.isArray(parsed.labels) || !Array.isArray(parsed.logs) || typeof parsed.nextId !== 'number') return seedState()
    return parsed
  } catch { return seedState() }
}

const state = reactive<PreviewState>(loadState())
watch(state, (value) => {
  if (!dev.value) return
  try { localStorage.setItem(storageKey, JSON.stringify(value)) } catch { /* local DEV persistence is optional */ }
}, { deep: true })

const moInput = ref('')
const packingInput = ref('')
const queryRows = ref<PackRow[]>([])
const currentMoNo = ref('')
const selectedLevel = ref<number | ''>('')
const selectedPackingNo = ref('')
const printMode = ref<'print-content' | 'reprint-content'>('print-content')
const actionMessage = ref('')
const actionError = ref('')

const levelChoices = computed(() => [...new Map(queryRows.value.map(row => [row.level, row.levelName])).entries()].map(([level, name]) => ({ level, name })).sort((a, b) => a.level - b.level))
const levelRows = computed(() => queryRows.value.filter(row => selectedLevel.value === '' || row.level === selectedLevel.value))
const selectedPackage = computed(() => state.rows.find(row => row.packingNo === selectedPackingNo.value) ?? null)
const levelLabels = computed(() => state.labels.filter(label => selectedLevel.value === label.level && (!currentMoNo.value || label.moNo === currentMoNo.value)))
const selectedLabelCount = computed(() => levelLabels.value.filter(label => label.selected).length)
const packageLogs = computed(() => state.logs.filter(log => log.packingNo === selectedPackingNo.value).slice().reverse())
function query(): void {
  actionMessage.value = ''
  actionError.value = ''
  const mo = moInput.value.trim().toUpperCase()
  const packing = packingInput.value.trim().toUpperCase()
  if (!mo && !packing) { actionError.value = '請輸入工單或包裝編號。'; return }
  const match = state.rows.filter(row => (!mo || row.moNo.toUpperCase().includes(mo)) && (!packing || row.packingNo.toUpperCase().includes(packing)))
  if (!match.length) {
    queryRows.value = []
    selectedPackingNo.value = ''
    currentMoNo.value = ''
    selectedLevel.value = ''
    actionError.value = '查無符合的工單或包裝資料。'
    return
  }
  currentMoNo.value = match[0].moNo
  queryRows.value = state.rows.filter(row => row.moNo === currentMoNo.value)
  const matchedPacking = packing ? match.find(row => row.packingNo.toUpperCase().includes(packing)) : undefined
  selectedLevel.value = matchedPacking?.level ?? levelChoices.value[0]?.level ?? ''
  selectedPackingNo.value = matchedPacking?.packingNo ?? ''
  actionMessage.value = `已載入 ${currentMoNo.value} 的 ${queryRows.value.length} 筆包裝資料。`
}

function selectPackage(row: PackRow): void {
  selectedPackingNo.value = row.packingNo
  selectedLevel.value = row.level
  actionMessage.value = ''
  actionError.value = ''
}

function changeLevel(): void {
  if (selectedPackage.value && selectedPackage.value.level !== selectedLevel.value) selectedPackingNo.value = ''
}

function printSelected(): void {
  actionMessage.value = ''
  actionError.value = ''
  if (!dev.value) { actionError.value = 'WP602 僅提供 DEV 假資料預覽；未連接實際標籤列印服務。'; return }
  const pack = selectedPackage.value
  if (!pack) { actionError.value = '請先選取包裝編號。'; return }
  if (pack.closeFlag !== 1) { actionError.value = `${pack.packingNo} 尚未封箱，依 WinForms 規則不可列印。`; return }
  const selectedLabels = levelLabels.value.filter(label => label.selected)
  if (!selectedLabels.length) { actionError.value = '請至少選取一種標籤類型。'; return }

  const priorSnapshots = new Map<string, PrintLog>()
  if (printMode.value === 'print-content') {
    for (const label of selectedLabels) {
      const original = [...state.logs].reverse().find(log => log.packingNo === pack.packingNo && log.labelType === label.labelType && log.mode === 'RePrintContent')
      if (!original) {
        actionError.value = `${label.labelType} 找不到既有 LabelPrintID／LabelContent；請改選「RePrintContent」產生標籤內容。`
        return
      }
      priorSnapshots.set(label.labelType, original)
    }
  }

  const newLogs: PrintLog[] = []
  for (const label of selectedLabels) {
    const original = priorSnapshots.get(label.labelType)
    const content = printMode.value === 'print-content' && original
      ? [...original.content]
      : [`PackingNo=${pack.packingNo}`, `MONo=${pack.moNo}`, `ProductNo=${pack.productNo}`, `ProductVersion=${pack.productVersion}`, `LabelType=${label.labelType}`, `LOT=${pack.lotNos.join(',')}`, `QTY=${pack.qty} ${pack.unitNo}`]
    newLogs.push({
      id: state.nextId++, packingNo: pack.packingNo, level: pack.level, labelType: label.labelType,
      labelName: label.labelName, mode: printMode.value === 'print-content' ? 'PrintContent' : 'RePrintContent', printerName: label.printerName,
      createdAt: new Date().toLocaleString('sv-SE'), labelQty: original?.labelQty ?? label.printCount, content,
      description: printMode.value === 'print-content' ? 'DEV 模擬補印；沿用既有 LabelContent 並新增補印歷程' : 'DEV 模擬重算目前包裝內容並新增列印快照', result: '模擬完成',
    })
  }
  state.logs.push(...newLogs)
  actionMessage.value = `${printMode.value === 'print-content' ? 'PrintContent 補印' : 'RePrintContent 重算列印'}完成：${newLogs.length} 種標籤（DEV 模擬）。未呼叫印表機或資料庫。`
}

function resetPreview(): void {
  const fresh = seedState()
  state.rows.splice(0, state.rows.length, ...fresh.rows)
  state.labels.splice(0, state.labels.length, ...fresh.labels)
  state.logs.splice(0, state.logs.length)
  state.nextId = fresh.nextId
  moInput.value = ''
  packingInput.value = ''
  queryRows.value = []
  currentMoNo.value = ''
  selectedLevel.value = ''
  selectedPackingNo.value = ''
  actionMessage.value = '已還原 WP602 DEV 假資料。'
  actionError.value = ''
}

function formatDate(value: string): string { return value.replace('T', ' ').slice(0, 19) }
</script>

<template>
  <section class="wp602-page">
    <header class="page-head">
      <div><span class="eyebrow">WIP · WP602 · PACKING_MOLINE LABEL PRINT</span><h1>包裝標籤補列印</h1><p>依工單／包裝階層查詢，模擬選擇標籤與印表機後列印或沿用既有標籤內容補印。</p></div>
      <div class="head-actions"><span class="dev-pill">{{ dev ? 'DEV 假資料' : 'Production 未接線' }}</span><button type="button" @click="emit('close')">Close (&amp;X)</button></div>
    </header>

    <section class="source-strip"><span><b>Form</b> frmPacking_MOLine_LabelPrint</span><span><b>Service</b> wsWIP</span><span><b>Core</b> clsLot</span><span><b>Printer</b> DEV 僅模擬</span></section>
    <fieldset class="panel query-panel"><legend>Query</legend>
      <label><span>MONo</span><input v-model="moInput" :disabled="!dev" placeholder="例：DEV-MO-602-01" @keydown.enter.prevent="query"></label>
      <label><span>PackingNo</span><input v-model="packingInput" :disabled="!dev" placeholder="例：DEV-PK-L1-260120-001" @keydown.enter.prevent="query"></label>
      <button class="primary" type="button" :disabled="!dev" @click="query">Query</button>
      <label class="level-select"><span>PackingLevel</span><select v-model="selectedLevel" :disabled="!dev || !levelChoices.length" @change="changeLevel"><option value="">請選擇</option><option v-for="choice in levelChoices" :key="choice.level" :value="choice.level">L{{ choice.level }} · {{ choice.name }}</option></select></label>
      <div class="mode-select"><span>Label Content</span><label><input v-model="printMode" value="print-content" type="radio" :disabled="!dev"> PrintContent <small>(沿用既有快照補印)</small></label><label><input v-model="printMode" value="reprint-content" type="radio" :disabled="!dev"> RePrintContent <small>(重算目前資料並建新快照)</small></label></div>
    </fieldset>

    <div class="work-area">
      <section class="panel package-panel"><div class="panel-title"><h2>Packing Data</h2><span>{{ currentMoNo || '請先查詢工單或包裝編號' }}</span></div>
        <div class="table-scroll"><table><thead><tr><th>PackingNo</th><th>層級</th><th>ParentPackingNo</th><th>QTY</th><th>CloseFlag</th><th>更新時間</th></tr></thead><tbody>
          <tr v-for="row in levelRows" :key="row.packingNo" :class="{ selected: row.packingNo === selectedPackingNo }" @click="selectPackage(row)"><td>{{ row.packingNo }}</td><td>L{{ row.level }} · {{ row.levelName }}</td><td>{{ row.parentPackingNo || '—' }}</td><td class="numeric">{{ row.qty }} {{ row.unitNo }}</td><td><span :class="row.closeFlag ? 'closed' : 'open'">{{ row.closeFlag ? '已封箱' : '未封箱' }}</span></td><td>{{ row.updatedAt }}</td></tr>
          <tr v-if="!levelRows.length"><td colspan="6" class="empty">尚無包裝資料</td></tr>
        </tbody></table></div>
        <div v-if="selectedPackage" class="package-summary"><span><b>Product</b> {{ selectedPackage.productNo }} · {{ selectedPackage.productVersion }}</span><span><b>MONo</b> {{ selectedPackage.moNo }}</span><span><b>LOT</b> {{ selectedPackage.lotNos.join('、') }}</span></div>
      </section>

      <section class="panel label-panel"><div class="panel-title"><h2>Print Label</h2><span>{{ selectedPackage?.packingNo || '尚未選取包裝' }}</span></div>
        <div class="table-scroll"><table><thead><tr><th>選取</th><th>LabelType</th><th>PrinterName</th><th>LabelPath</th><th>PrintCount</th></tr></thead><tbody>
          <tr v-for="label in levelLabels" :key="label.labelType + label.labelName"><td><input v-model="label.selected" type="checkbox" :disabled="!dev"></td><td>{{ label.labelName }}<small>{{ label.labelType }}</small></td><td><select v-model="label.printerName" :disabled="!dev"><option>DEV-ZEBRA-01</option><option>DEV-ZEBRA-02</option><option>DEV-LABEL-02</option></select></td><td>{{ label.labelPath }}</td><td class="numeric">{{ label.printCount }}</td></tr>
          <tr v-if="!levelLabels.length"><td colspan="5" class="empty">選取包裝階層後載入產品標籤規則</td></tr>
        </tbody></table></div>
        <div class="print-actions"><span>{{ selectedLabelCount }} 種標籤已選取</span><button class="primary" type="button" :disabled="!dev || !selectedPackage" @click="printSelected">{{ printMode === 'print-content' ? 'PrintContent / 補印' : 'RePrintContent / 重新產生' }}</button><button type="button" :disabled="!dev" @click="resetPreview">還原 DEV 資料</button></div>
      </section>
    </div>

    <section class="panel history-panel"><div class="panel-title"><h2>Label Print History</h2><span>{{ packageLogs.length }} 筆模擬紀錄</span></div>
      <div class="table-scroll"><table><thead><tr><th>時間</th><th>動作</th><th>PackingNo</th><th>LabelType</th><th>印表機</th><th>份數</th><th>結果／補印描述</th><th>原標籤內容</th></tr></thead><tbody>
        <tr v-for="log in packageLogs" :key="log.id"><td>{{ formatDate(log.createdAt) }}</td><td>{{ log.mode }}</td><td>{{ log.packingNo }}</td><td>{{ log.labelType }}</td><td>{{ log.printerName }}</td><td class="numeric">{{ log.labelQty }}</td><td>{{ log.result }} · {{ log.description }}</td><td>{{ log.content.join(' · ') }}</td></tr>
        <tr v-if="!packageLogs.length"><td colspan="8" class="empty">選取包裝後顯示此包裝的列印／補印記錄</td></tr>
      </tbody></table></div>
    </section>
    <p v-if="actionError" class="feedback error" role="alert">{{ actionError }}</p><p v-else-if="actionMessage" class="feedback success" role="status">{{ actionMessage }}</p>
    <p class="boundary">DEV only：資料存於本機瀏覽器假資料；不呼叫 wsWIP、Oracle、PostgreSQL、標籤列印元件或實際印表機。Production 功能尚待家用端確認 schema/API 與列印架構。</p>
  </section>
</template>

<style scoped>
.wp602-page{height:100%;min-height:520px;display:flex;flex-direction:column;gap:8px;overflow:auto;padding:10px 12px;background:#f5f6f8;color:#253142;font:13px/1.4 "Segoe UI",Arial,sans-serif;box-sizing:border-box}.page-head{display:flex;justify-content:space-between;align-items:flex-start;gap:16px}.eyebrow{color:#738092;font-size:11px;letter-spacing:.08em}.page-head h1{margin:2px 0;font-size:20px;font-weight:600}.page-head p{margin:3px 0;color:#687486}.head-actions{display:flex;align-items:center;gap:8px}.head-actions button,.query-panel button,.print-actions button{height:30px;padding:0 12px;border:1px solid #aeb6c2;border-radius:3px;background:linear-gradient(#fff,#f3f5f6);color:#263548;font:inherit;cursor:pointer;white-space:nowrap}.head-actions button:hover,.query-panel button:hover,.print-actions button:hover{background:#edf2f8}.dev-pill{padding:5px 9px;border:1px solid #e5d09a;border-radius:12px;background:#fff7df;color:#795c18;font-size:11px}.source-strip{display:flex;gap:8px;flex-wrap:wrap;color:#667386;font-size:11px}.source-strip span,.panel{border:1px solid #c8ced7;border-radius:3px;background:white;box-shadow:0 1px 2px #1520310d}.source-strip span{padding:4px 8px}.source-strip b{color:#34445c;margin-right:4px}.panel{min-width:0;padding:8px 10px}.query-panel{display:flex;align-items:end;gap:10px;margin:0}.query-panel legend{padding:0 5px;color:#435066;font-weight:600}.query-panel>label{display:flex;flex-direction:column;gap:3px;min-width:190px}.query-panel>label span,.mode-select>span{color:#5c6674;font-size:11px}.query-panel input:not([type=radio]),.query-panel select,.label-panel select{height:29px;padding:3px 7px;border:1px solid #aeb6c2;border-radius:2px;background:#fff;color:#243246;font:inherit}.level-select{min-width:160px!important}.query-panel button:disabled,.print-actions button:disabled{opacity:.55;cursor:not-allowed}.query-panel .primary,.print-actions .primary{border-color:#426a9c;background:#4c76aa;color:white}.mode-select{display:flex;align-items:center;gap:8px;margin-left:auto;padding-bottom:3px;white-space:nowrap}.mode-select>span{margin-right:3px}.mode-select label{display:flex;align-items:center;gap:4px}.work-area{flex:1;min-height:250px;display:grid;grid-template-columns:minmax(0,1.2fr) minmax(420px,1fr);gap:8px}.package-panel,.label-panel,.history-panel{display:flex;flex-direction:column;min-height:0}.panel-title{display:flex;justify-content:space-between;align-items:center;gap:8px;margin-bottom:7px}.panel-title h2{margin:0;color:#334156;font-size:14px}.panel-title>span{color:#687486;font-size:11px}.table-scroll{flex:1;min-height:90px;overflow:auto;border:1px solid #d5dae1}.table-scroll table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:11px}.table-scroll th,.table-scroll td{padding:5px 7px;border:1px solid #d2d8e0;text-align:left}.table-scroll th{position:sticky;top:0;background:#eef1f5;color:#48566a;z-index:1}.table-scroll tbody tr:hover td{background:#f3f7fb}.table-scroll tbody tr.selected td{background:#fff0ad}.numeric{text-align:right!important}.empty{text-align:center!important;color:#828d9b!important;padding:18px!important}.closed{color:#28633e}.open{color:#9b5e1e}.table-scroll small{display:block;color:#788496;font-size:10px}.label-panel select{height:25px;max-width:160px;font-size:11px}.print-actions{display:flex;align-items:center;gap:7px;padding-top:7px}.print-actions span{margin-right:auto;color:#687486;font-size:11px}.package-summary{display:flex;gap:14px;flex-wrap:wrap;padding:6px 2px 0;color:#667386;font-size:11px}.package-summary b{color:#46556b}.history-panel{max-height:220px}.feedback{margin:0;padding:7px 9px;border-radius:3px;font-size:12px}.feedback.error{color:#922d26;background:#fff0ef;border:1px solid #e7c1bd}.feedback.success{color:#25623d;background:#edf8f0;border:1px solid #bbddc4}.boundary{margin:0;color:#876b2d;font-size:11px}@media(max-width:980px){.query-panel{flex-wrap:wrap}.mode-select{margin-left:0}.work-area{grid-template-columns:1fr;min-height:600px}.history-panel{max-height:260px}.head-actions{align-items:flex-end;flex-direction:column}}
</style>
