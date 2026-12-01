<script setup lang="ts">
import { computed, ref } from 'vue'

const emit = defineEmits<{ close: [] }>()
type Mode = 'mo' | 'lot'
type Kind = -1 | 0 | 1
type Row = { id: string; mo: string; fromLot: string; toLot: string; fromSerial: string; toSerial: string; fromQty: number; toQty: number; kind: 0 | 1; at: string; product: string }
type Lot = { no: string; product: string; qty: number }

const rows: Row[] = [
  { id: 'split-a', mo: 'MO-2026-0410', fromLot: 'LOT-410-A', toLot: 'LOT-410-A1', fromSerial: 'LS-A-01', toSerial: 'LS-A1-01', fromQty: 120, toQty: 70, kind: 0, at: '2026-11-30T08:20:00', product: 'PRD-AX10' },
  { id: 'split-a', mo: 'MO-2026-0410', fromLot: 'LOT-410-A', toLot: 'LOT-410-A2', fromSerial: 'LS-A-01', toSerial: 'LS-A2-01', fromQty: 120, toQty: 50, kind: 0, at: '2026-11-30T08:20:00', product: 'PRD-AX10' },
  { id: 'merge-ab', mo: 'MO-2026-0410', fromLot: 'LOT-410-A1', toLot: 'LOT-410-M', fromSerial: 'LS-A1-01', toSerial: 'LS-M-01', fromQty: 70, toQty: 95, kind: 1, at: '2026-11-30T10:45:00', product: 'PRD-AX10' },
  { id: 'merge-ab', mo: 'MO-2026-0410', fromLot: 'LOT-410-B', toLot: 'LOT-410-M', fromSerial: 'LS-B-01', toSerial: 'LS-M-01', fromQty: 30, toQty: 95, kind: 1, at: '2026-11-30T10:45:00', product: 'PRD-AX10' },
  { id: 'split-final', mo: 'MO-2026-0410', fromLot: 'LOT-410-M', toLot: 'LOT-410-FG', fromSerial: 'LS-M-01', toSerial: 'LS-FG-01', fromQty: 95, toQty: 90, kind: 0, at: '2026-11-30T13:10:00', product: 'PRD-AX10' },
  { id: 'split-final', mo: 'MO-2026-0410', fromLot: 'LOT-410-M', toLot: 'LOT-410-QA', fromSerial: 'LS-M-01', toSerial: 'LS-QA-01', fromQty: 95, toQty: 5, kind: 0, at: '2026-11-30T13:10:00', product: 'PRD-AX10' },
  { id: 'merge-other', mo: 'MO-2026-0410', fromLot: 'LOT-410-QA', toLot: 'LOT-410-REWORK', fromSerial: 'LS-QA-01', toSerial: 'LS-RW-01', fromQty: 5, toQty: 5, kind: 1, at: '2026-11-30T15:00:00', product: 'PRD-AX10' },
]

const moRoots: Record<string, Lot[]> = {
  'MO-2026-0410': [
    { no: 'LOT-410-A', product: 'PRD-AX10', qty: 120 },
    { no: 'LOT-410-B', product: 'PRD-AX10', qty: 30 },
  ],
  'MO-2026-0411': [
    { no: 'LOT-411-A', product: 'PRD-BK22', qty: 48 },
  ],
}

const mode = ref<Mode>('mo')
const moNo = ref('MO-2026-0410')
const lotNo = ref('')
const queried = ref(false)
const queriedMode = ref<Mode>('mo')
const error = ref('')
const resultRows = ref<Row[]>([])
const selectedEventId = ref('')
const selectedLot = ref('')
const queryLabel = ref('')

function allEvents(inputRows: Row[]) {
  const groups = new Map<string, Row[]>()
  for (const row of inputRows) groups.set(row.id, [...(groups.get(row.id) ?? []), row])
  return [...groups.entries()].map(([id, eventRows]) => ({
    id,
    rows: eventRows,
    kind: eventRows[0].kind,
    at: eventRows[0].at,
    inputs: [...new Map(eventRows.map((row) => [row.fromLot, { no: row.fromLot, qty: row.fromQty, product: row.product }])).values()],
    outputs: [...new Map(eventRows.map((row) => [row.toLot, { no: row.toLot, qty: row.toQty, product: row.product }])).values()],
  })).sort((a, b) => a.at.localeCompare(b.at))
}

const eventGroups = computed(() => allEvents(resultRows.value))
const selectedEvent = computed(() => eventGroups.value.find((event) => event.id === selectedEventId.value) ?? null)
const roots = computed(() => queriedMode.value === 'mo' ? (moRoots[queryLabel.value] ?? []) : [])
const displayedRows = computed(() => [...resultRows.value].sort((a, b) => a.at.localeCompare(b.at) || a.fromLot.localeCompare(b.fromLot)))

function queryByMo(value: string) {
  const roots = moRoots[value]
  if (!roots) return [] as Row[]
  return rows.filter((row) => row.mo === value)
}

function queryByLot(value: string) {
  const normalized = value.trim().toUpperCase()
  const seed = rows.filter((row) => row.fromLot === normalized || row.toLot === normalized)
  if (!seed.length) return [] as Row[]

  const selected = new Set<string>()
  const lots = new Set<string>([normalized])
  let pending = [...seed]
  while (pending.length) {
    const event = pending[0]
    pending = pending.slice(1)
    if (selected.has(event.id)) continue
    selected.add(event.id)
    for (const sibling of rows.filter((row) => row.id === event.id)) {
      lots.add(sibling.fromLot)
      lots.add(sibling.toLot)
    }
    const end = Date.parse(event.at)
    for (const next of rows) {
      if (!selected.has(next.id) && lots.has(next.fromLot) && Date.parse(next.at) > end) pending.push(next)
    }
  }
  return rows.filter((row) => selected.has(row.id))
}

function runQuery() {
  const value = (mode.value === 'mo' ? moNo.value : lotNo.value).trim().toUpperCase()
  resultRows.value = []
  selectedEventId.value = ''
  selectedLot.value = ''
  error.value = ''
  queried.value = true
  queriedMode.value = mode.value
  if (!value) {
    error.value = mode.value === 'mo' ? '請輸入工單編號。' : '請輸入生產批號。'
    return
  }
  queryLabel.value = value
  resultRows.value = mode.value === 'mo' ? queryByMo(value) : queryByLot(value)
}

function chooseExample() {
  moNo.value = 'MO-2026-0410'
  mode.value = 'mo'
}

function selectLot(lot: string, eventId = '') {
  selectedLot.value = lot
  selectedEventId.value = eventId
}

function selectTableRow(row: Row) {
  selectedEventId.value = row.id
  selectedLot.value = row.toLot
}

function formatTime(value: string) { return new Date(value).toLocaleString('zh-TW', { hour12: false }) }
function formatQty(value: number) { return new Intl.NumberFormat('zh-TW', { maximumFractionDigits: 4 }).format(value) }
function kindName(kind: Kind) { return kind === -1 ? '母批' : kind === 0 ? '分批' : '併批' }

const detail = computed(() => {
  if (!selectedEvent.value) return null
  if (selectedEvent.value.kind === 0) {
    return {
      componentFrom: [{ lot: selectedEvent.value.inputs[0]?.no ?? '', component: 'CMP-AX10-DIE', good: 12, scrap: 0 }],
      componentTo: selectedEvent.value.outputs.map((lot, index) => ({ lot: lot.no, component: index ? 'CMP-AX10-GUARD' : 'CMP-AX10-DIE', good: index ? 5 : 7, scrap: 0 })),
      bins: [{ lot: selectedEvent.value.inputs[0]?.no ?? '', bin1: 68, bin2: 52 }, ...selectedEvent.value.outputs.map((lot, index) => ({ lot: lot.no, bin1: index ? 20 : 48, bin2: index ? 30 : 22 }))],
    }
  }
  if (selectedEvent.value.id === 'merge-ab') {
    return {
      componentFrom: selectedEvent.value.inputs.map((lot, index) => ({ lot: lot.no, component: index ? 'CMP-AX10-BASE' : 'CMP-AX10-DIE', good: index ? 4 : 8, scrap: 0 })),
      componentTo: [{ lot: selectedEvent.value.outputs[0]?.no ?? '', component: 'CMP-AX10-ASSEMBLY', good: 12, scrap: 0 }],
      bins: [],
    }
  }
  return { componentFrom: [], componentTo: [], bins: [{ lot: 'LOT-410-QA', bin1: 5, bin2: 0 }, { lot: 'LOT-410-REWORK', bin1: 5, bin2: 0 }] }
})
const showComponents = computed(() => Boolean(detail.value?.componentFrom.length && detail.value.componentTo.length))

function setMode(next: Mode) {
  mode.value = next
  if (next === 'mo') lotNo.value = ''
  else moNo.value = ''
}

function resetSelection() {
  selectedEventId.value = ''
  selectedLot.value = ''
}
</script>

<template>
  <main class="rt407">
    <header class="topbar">
      <div><p class="eyebrow">RPT / RT407</p><h1>分併批歷程圖</h1><p class="subhead">追蹤生產批的拆批與併批關係，點選節點查看批號及事件明細。</p></div>
      <button class="close" type="button" @click="emit('close')">返回</button>
    </header>

    <section class="query panel">
      <div class="mode-picker" role="radiogroup" aria-label="查詢方式">
        <label :class="{ active: mode === 'mo' }"><input type="radio" name="mode" :checked="mode === 'mo'" @change="setMode('mo')">工單編號</label>
        <label :class="{ active: mode === 'lot' }"><input type="radio" name="mode" :checked="mode === 'lot'" @change="setMode('lot')">生產批號</label>
      </div>
      <form class="search-form" @submit.prevent="runQuery">
        <label class="input-wrap"><span>{{ mode === 'mo' ? '工單編號' : '生產批號' }}</span><input v-if="mode === 'mo'" v-model="moNo" list="rt407-mos" placeholder="輸入工單編號" @input="resetSelection"><input v-else v-model="lotNo" placeholder="輸入生產批號" @input="resetSelection"><datalist id="rt407-mos"><option value="MO-2026-0410"/><option value="MO-2026-0411"/></datalist></label>
        <button v-if="mode === 'mo'" class="secondary" type="button" title="載入範例工單" @click="chooseExample">選擇工單</button>
        <button class="primary" type="submit">查詢</button>
      </form>
      <p class="query-note">{{ mode === 'mo' ? '依工單查詢下線母批，向下展開分併批歷程。' : '依批號向上回溯來源，並接續展開後續分併批歷程。' }} DEV 資料為合成範例。</p>
      <p v-if="error" class="notice error">{{ error }}</p>
      <p v-else-if="queried && resultRows.length === 0" class="notice">查無分併批歷程，請確認輸入值。</p>
      <p v-else-if="queried" class="notice success">{{ queryLabel }}　·　{{ eventGroups.length }} 個事件　·　{{ resultRows.length }} 筆批號關聯</p>
    </section>

    <section v-if="queried && resultRows.length" class="panel graph-panel">
      <div class="section-heading"><div><p class="eyebrow">LINEAGE</p><h2>分併批關係</h2></div><div class="legend"><span><i class="dot root"/>工單／母批</span><span><i class="dot split"/>分批</span><span><i class="dot merge"/>併批</span></div></div>
      <div class="graph-scroll">
        <div class="graph">
          <div v-if="queriedMode === 'mo'" class="root-column"><span class="column-title">工單</span><div class="root-node">{{ queryLabel }}</div><span class="column-title">下線母批</span><button v-for="root in roots" :key="root.no" type="button" class="lot-node root-lot" :class="{ selected: selectedLot === root.no }" @click="selectLot(root.no)"><strong>{{ root.no }}</strong><span>{{ root.product }} · {{ formatQty(root.qty) }}</span></button></div>
          <template v-for="event in eventGroups" :key="event.id">
            <div class="arrow-col" aria-hidden="true">→</div>
            <article class="event-card" :class="[{ selected: selectedEventId === event.id }, event.kind === 0 ? 'split-card' : 'merge-card']">
              <button type="button" class="event-title" @click="selectLot(event.outputs[0]?.no ?? event.inputs[0]?.no ?? '', event.id)"><span>{{ kindName(event.kind) }}</span><time>{{ formatTime(event.at) }}</time></button>
              <div class="event-body">
                <div class="lot-list"><span class="column-title">來源批號</span><button v-for="lot in event.inputs" :key="lot.no" type="button" class="lot-node" :class="{ selected: selectedLot === lot.no }" @click="selectLot(lot.no, event.id)"><strong>{{ lot.no }}</strong><span>{{ lot.product }} · {{ formatQty(lot.qty) }}</span></button></div>
                <div class="flow-arrow" aria-hidden="true">{{ event.kind === 0 ? '⇣' : '⇒' }}</div>
                <div class="lot-list"><span class="column-title">{{ event.kind === 0 ? '子批號' : '合併批號' }}</span><button v-for="lot in event.outputs" :key="lot.no" type="button" class="lot-node output" :class="{ selected: selectedLot === lot.no }" @click="selectLot(lot.no, event.id)"><strong>{{ lot.no }}</strong><span>{{ lot.product }} · {{ formatQty(lot.qty) }}</span></button></div>
              </div>
              <footer>事件時間排序　·　{{ event.rows.length }} 筆關聯</footer>
            </article>
          </template>
        </div>
      </div>
      <p class="graph-hint">點選批號可定位事件；工單查詢的母批節點只顯示母批資訊。此圖及數量皆為 DEV 合成資料。</p>
    </section>

    <section v-if="queried && resultRows.length" class="lower-grid">
      <section class="panel table-panel"><div class="section-heading compact"><div><p class="eyebrow">EVENTS</p><h2>分併批明細</h2></div><span class="count">{{ displayedRows.length }} 筆</span></div><div class="table-wrap"><table><thead><tr><th>類型</th><th>來源批號</th><th>目標批號</th><th class="number">來源數量</th><th class="number">目標數量</th><th>事件時間</th></tr></thead><tbody><tr v-for="row in displayedRows" :key="`${row.id}-${row.fromLot}-${row.toLot}`" :class="{ chosen: selectedEventId === row.id }" @click="selectTableRow(row)"><td><span class="type-pill" :class="row.kind === 0 ? 'type-split' : 'type-merge'">{{ kindName(row.kind) }}</span></td><td>{{ row.fromLot }}</td><td>{{ row.toLot }}</td><td class="number">{{ formatQty(row.fromQty) }}</td><td class="number">{{ formatQty(row.toQty) }}</td><td>{{ formatTime(row.at) }}</td></tr></tbody></table></div></section>

      <section class="panel detail-panel"><div class="section-heading compact"><div><p class="eyebrow">SELECTED EVENT</p><h2>批號內容明細</h2></div><span v-if="selectedEvent" class="count">{{ kindName(selectedEvent.kind) }}</span></div><template v-if="selectedEvent && detail"><p class="selected-summary">{{ selectedLot || selectedEvent.outputs[0]?.no }} · {{ formatTime(selectedEvent.at) }}</p><template v-if="showComponents"><div class="detail-columns"><div><h3>來源 Component</h3><div class="table-wrap"><table><thead><tr><th>LotNo</th><th>Component</th><th class="number">Good</th><th class="number">Scrap</th></tr></thead><tbody><tr v-for="(item, index) in detail.componentFrom" :key="index"><td>{{ item.lot }}</td><td>{{ item.component }}</td><td class="number">{{ item.good }}</td><td class="number">{{ item.scrap }}</td></tr></tbody></table></div></div><div><h3>目標 Component</h3><div class="table-wrap"><table><thead><tr><th>LotNo</th><th>Component</th><th class="number">Good</th><th class="number">Scrap</th></tr></thead><tbody><tr v-for="(item, index) in detail.componentTo" :key="index"><td>{{ item.lot }}</td><td>{{ item.component }}</td><td class="number">{{ item.good }}</td><td class="number">{{ item.scrap }}</td></tr></tbody></table></div></div></div></template><template v-else-if="detail.bins.length"><h3>Bin 數量</h3><div class="table-wrap"><table><thead><tr><th>LotNo</th><th class="number">Bin1</th><th class="number">Bin2</th></tr></thead><tbody><tr v-for="(item, index) in detail.bins" :key="index"><td>{{ item.lot }}</td><td class="number">{{ item.bin1 }}</td><td class="number">{{ item.bin2 }}</td></tr></tbody></table></div><p class="detail-note">Bin 欄位在原系統依 SYS Bin 定義動態產生；此處僅為合成展示。</p></template><p v-else class="empty-detail">此事件沒有 Component 或 Bin 明細。</p></template><p v-else class="empty-detail">點選歷程圖節點或明細列，以載入該事件的 Component／Bin 資訊。</p></section>
    </section>
    <footer class="dev-footer">唯讀 DEV 預覽 · 無資料寫入 · 尚未連接正式 API</footer>
  </main>
</template>

<style scoped>
.rt407{--ink:#162235;--muted:#67758a;--line:#dce4ed;--teal:#087e82;min-height:100%;padding:26px;background:#f4f7fb;color:var(--ink);font:14px/1.45 Inter,"Noto Sans TC",sans-serif}.topbar{display:flex;justify-content:space-between;align-items:flex-start;gap:20px;margin:0 auto 20px;max-width:1600px}.eyebrow{margin:0;color:#0a8586;font-size:11px;font-weight:800;letter-spacing:.13em}.topbar h1{margin:3px 0 5px;font-size:26px}.subhead,.query-note{margin:0;color:var(--muted)}.panel{max-width:1600px;margin:0 auto 16px;padding:18px;background:#fff;border:1px solid var(--line);border-radius:14px;box-shadow:0 4px 16px #23375308}.close,.secondary,.primary{border-radius:8px;padding:9px 14px;cursor:pointer;font-weight:700}.close,.secondary{color:#34445b;background:white;border:1px solid var(--line)}.primary{color:#fff;background:#087e82;border:1px solid #087e82}.mode-picker{display:flex;gap:8px;margin-bottom:14px}.mode-picker label{display:flex;align-items:center;gap:6px;padding:7px 12px;border:1px solid var(--line);border-radius:8px;cursor:pointer}.mode-picker label.active{border-color:#22a0a0;background:#eefafa;color:#087e82;font-weight:700}.mode-picker input{accent-color:#087e82}.search-form{display:flex;align-items:flex-end;gap:10px}.input-wrap{display:grid;gap:5px;min-width:min(420px,60vw);color:#546176;font-size:12px;font-weight:700}.input-wrap input{padding:10px 12px;border:1px solid #cfd8e3;border-radius:8px;color:var(--ink);font:inherit;font-size:14px}.query-note{margin-top:10px;font-size:12px}.notice{margin:12px 0 0;padding:9px 11px;border-radius:8px;background:#f1f5f9;color:#526176}.notice.error{background:#fff2ed;color:#b34725}.notice.success{background:#ebf8f4;color:#176e55}.section-heading{display:flex;justify-content:space-between;align-items:center;gap:16px;margin-bottom:14px}.section-heading h2{margin:2px 0 0;font-size:18px}.legend{display:flex;gap:16px;color:#67758a;font-size:12px}.legend span{display:flex;align-items:center;gap:6px}.dot{width:9px;height:9px;border-radius:50%;background:#80c996}.dot.split{background:#55a8d2}.dot.merge{background:#b887df}.graph-scroll{overflow:auto;padding-bottom:6px}.graph{display:flex;align-items:stretch;gap:12px;min-width:max-content;padding:8px 2px 10px}.root-column{display:flex;flex-direction:column;gap:9px;width:205px;padding:12px;border:1px dashed #a9c9b6;border-radius:12px;background:#f7fcf8}.root-node{padding:10px 12px;border-radius:8px;background:#d8f1df;color:#21653b;font-weight:800}.column-title{display:block;color:#778499;font-size:11px;font-weight:800;letter-spacing:.04em}.lot-node{display:grid;gap:4px;width:100%;padding:10px;text-align:left;background:#fff;border:1px solid #d7e0ea;border-left:3px solid #69ae82;border-radius:8px;color:#243248;cursor:pointer}.lot-node strong{font-size:12px}.lot-node span{color:#6c7b8d;font-size:11px}.lot-node.output{border-left-color:#3d91b1}.lot-node.selected{outline:2px solid #149b9c;background:#f0fbfb}.root-lot{background:#fbfffc}.arrow-col{align-self:center;color:#9eacbd;font-size:28px}.event-card{width:298px;padding:12px;border:1px solid var(--line);border-top:3px solid #55a8d2;border-radius:12px;background:#fff}.event-card.merge-card{border-top-color:#ac7ed0}.event-card.selected{box-shadow:0 0 0 2px #58b6b3}.event-title{display:flex;justify-content:space-between;align-items:center;gap:8px;width:100%;padding:0 0 10px;border:0;background:none;color:#213148;text-align:left;cursor:pointer}.event-title span{font-weight:800}.event-title time{color:#738195;font-size:10px}.event-body{display:grid;grid-template-columns:1fr 25px 1fr;align-items:center;gap:8px}.lot-list{display:grid;align-content:start;gap:7px}.flow-arrow{text-align:center;color:#7291a0;font-size:20px}.event-card footer{margin-top:10px;padding-top:8px;border-top:1px solid #edf1f5;color:#8a96a7;font-size:10px}.graph-hint{margin:3px 0 0;color:#8390a1;font-size:11px}.lower-grid{display:grid;grid-template-columns:minmax(0,1.2fr) minmax(350px,.8fr);gap:16px;max-width:1600px;margin:0 auto}.lower-grid .panel{width:100%;min-width:0}.compact{margin-bottom:12px}.count{color:#64748b;font-size:12px}.table-wrap{overflow:auto}table{width:100%;border-collapse:collapse;font-size:12px;white-space:nowrap}th,td{padding:9px 10px;border-bottom:1px solid #edf1f5;text-align:left}th{color:#6a788b;background:#f8fafc;font-size:11px}tbody tr{cursor:pointer}tbody tr:hover,tbody tr.chosen{background:#effafa}.number{text-align:right;font-variant-numeric:tabular-nums}.type-pill{display:inline-block;padding:3px 7px;border-radius:99px;background:#e9f5fb;color:#2d7496;font-size:10px;font-weight:800}.type-pill.type-merge{background:#f4edfa;color:#8052a6}.detail-panel h3{margin:10px 0 7px;font-size:12px}.selected-summary{margin:0 0 10px;color:#64748b;font-size:12px}.detail-columns{display:grid;gap:14px}.detail-note,.empty-detail{color:#8190a1;font-size:11px}.empty-detail{padding:20px 10px;text-align:center}.dev-footer{max-width:1600px;margin:5px auto 0;color:#8a97a8;font-size:11px}@media(max-width:1000px){.lower-grid{grid-template-columns:1fr}.rt407{padding:18px}}@media(max-width:600px){.topbar{align-items:center}.topbar h1{font-size:22px}.search-form{align-items:stretch;flex-wrap:wrap}.input-wrap{min-width:100%}.legend{gap:8px;font-size:10px}.panel{padding:14px}}
</style>
