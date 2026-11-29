<script setup lang="ts">
import { ref, watch } from 'vue'

type PackingHistoryRow = {
  fixtureKey: string
  moNo: string
  fromPackLevel: number
  fromPackNo: string
  fromPackName: string
  fromPackOpNo: string
  fromPackType: number
  fromPackQty: number
  toPackLevel: number
  toPackNo: string
  toPackName: string
  toPackOpNo: string
  toPackType: number
  toPackQty: number
  eventAction: number
  executor: string
  processDate1: string
}

const emit = defineEmits<{ close: [] }>()
function localDateTime(date: Date) {
  const pad = (n: number) => String(n).padStart(2, '0')
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}`
}
function dayAt(offset: number, hour: number, minute: number) {
  const value = new Date()
  value.setDate(value.getDate() + offset)
  value.setHours(hour, minute, 0, 0)
  return localDateTime(value)
}
function defaultDate(offset: number, hour: number, minute: number, second: number) {
  const value = new Date()
  value.setDate(value.getDate() + offset)
  value.setHours(hour, minute, second, 0)
  return localDateTime(value)
}

const fixtures: PackingHistoryRow[] = [
  { fixtureKey: 'DEV-RT310-001', moNo: 'MO-CP-26041', fromPackLevel: 2, fromPackNo: 'BOX-26041-02', fromPackName: 'Inner Box', fromPackOpNo: 'OP-220', fromPackType: 1, fromPackQty: 48, toPackLevel: 1, toPackNo: 'BOX-26041-02', toPackName: 'Tray', toPackOpNo: 'OP-220', toPackType: 2, toPackQty: 24, eventAction: 0, executor: 'DEMO', processDate1: dayAt(-8, 9, 22) },
  { fixtureKey: 'DEV-RT310-002', moNo: 'MO-CP-26041', fromPackLevel: 1, fromPackNo: 'BOX-26041-04', fromPackName: 'Tray', fromPackOpNo: 'OP-220', fromPackType: 2, fromPackQty: 24, toPackLevel: 2, toPackNo: 'BOX-26041-01', toPackName: 'Inner Box', toPackOpNo: 'OP-220', toPackType: 1, toPackQty: 96, eventAction: 1, executor: 'DEMO', processDate1: dayAt(-6, 10, 5) },
  { fixtureKey: 'DEV-RT310-003', moNo: 'MO-CP-26042', fromPackLevel: 2, fromPackNo: 'BOX-26042-01', fromPackName: 'Inner Box', fromPackOpNo: 'OP-310', fromPackType: 1, fromPackQty: 36, toPackLevel: 0, toPackNo: 'LOT-26042-003', toPackName: 'Lot', toPackOpNo: 'OP-310', toPackType: -1, toPackQty: 12, eventAction: 0, executor: 'DEMO', processDate1: dayAt(-4, 14, 16) },
  { fixtureKey: 'DEV-RT310-004', moNo: 'MO-CP-26043', fromPackLevel: 1, fromPackNo: 'BOX-26043-07', fromPackName: 'Tray', fromPackOpNo: 'OP-410', fromPackType: 2, fromPackQty: 20, toPackLevel: 2, toPackNo: 'BOX-26043-01', toPackName: 'Inner Box', toPackOpNo: 'OP-410', toPackType: 1, toPackQty: 80, eventAction: 1, executor: 'DEMO', processDate1: dayAt(-2, 8, 44) },
  { fixtureKey: 'DEV-RT310-005', moNo: 'MO-CP-26044', fromPackLevel: 2, fromPackNo: 'BOX-26044-03', fromPackName: 'Inner Box', fromPackOpNo: 'OP-510', fromPackType: 1, fromPackQty: 30, toPackLevel: 1, toPackNo: 'LOT-26044-001', toPackName: 'Lot', toPackOpNo: 'OP-510', toPackType: -1, toPackQty: 30, eventAction: 0, executor: 'DEMO', processDate1: dayAt(-1, 16, 28) },
  { fixtureKey: 'DEV-RT310-006', moNo: 'MO-CP-26045', fromPackLevel: 1, fromPackNo: 'BOX-26045-02', fromPackName: 'Tray', fromPackOpNo: 'OP-620', fromPackType: 2, fromPackQty: 16, toPackLevel: 2, toPackNo: 'BOX-26045-01', toPackName: 'Inner Box', toPackOpNo: 'OP-620', toPackType: 1, toPackQty: 64, eventAction: 1, executor: 'DEMO', processDate1: dayAt(0, 11, 12) },
]

const fromPackNo = ref('')
const toPackNo = ref('')
const moNo = ref('')
const fromChecked = ref(false)
const toChecked = ref(false)
const moChecked = ref(false)
const eventActionChecked = ref(false)
const eventAction = ref('')
const processDateChecked = ref(false)
const defaultStartDate = defaultDate(-7, 0, 0, 0)
const defaultEndDate = defaultDate(0, 23, 59, 59)
const startDate = ref(defaultStartDate)
const endDate = ref(defaultEndDate)
const rows = ref<PackingHistoryRow[]>([])
const searched = ref(false)
const message = ref('輸入篩選條件後按 Query。來源允許空條件查詢整張歷程表；DEV 只篩有限 fixture。')
const eventActionOptions = [
  { value: '0', label: '拆箱 (Action 0)' },
  { value: '1', label: '並箱 (Action 1)' },
]
watch(fromPackNo, value => { fromChecked.value = value.length > 0 })
watch(toPackNo, value => { toChecked.value = value.length > 0 })
watch(moNo, value => { moChecked.value = value.length > 0 })
watch(fromChecked, checked => { if (!checked) fromPackNo.value = '' })
watch(toChecked, checked => { if (!checked) toPackNo.value = '' })
watch(moChecked, checked => { if (!checked) moNo.value = '' })
watch(eventAction, value => { eventActionChecked.value = value !== '' })

function formatDate(value: string) {
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return value
  const pad = (n: number) => String(n).padStart(2, '0')
  return `${date.getFullYear()}/${pad(date.getMonth() + 1)}/${pad(date.getDate())} ${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}`
}
function formatQty(value: number) {
  return value.toFixed(4).replace(/0+$/, '').replace(/\.$/, '')
}
function formatLevel(value: number) {
  return value === 0 ? 'Lot (0)' : `Level ${value}`
}
function formatPackType(value: number) {
  return value === -1 ? 'Lot (-1)' : `Type ${value}`
}
function formatAction(value: number) {
  return value === 0 ? '拆箱' : value === 1 ? '並箱' : `Action ${value}`
}

function query() {
  const from = fromChecked.value && fromPackNo.value.length > 0 ? fromPackNo.value : ''
  const to = toChecked.value && toPackNo.value.length > 0 ? toPackNo.value : ''
  const order = moChecked.value && moNo.value.length > 0 ? moNo.value : ''
  const action = eventActionChecked.value && eventAction.value !== '' ? Number(eventAction.value) : null
  const start = processDateChecked.value ? new Date(startDate.value).getTime() : null
  const end = processDateChecked.value ? new Date(endDate.value).getTime() : null
  if (processDateChecked.value && (!Number.isFinite(start) || !Number.isFinite(end))) {
    rows.value = []
    searched.value = true
    message.value = '勾選 Process Date 後，Start 與 End 都必須是有效日期時間。'
    return
  }
  rows.value = fixtures.filter(row => {
    if (from && !row.fromPackNo.startsWith(from)) return false
    if (to && !row.toPackNo.startsWith(to)) return false
    if (order && row.moNo !== order) return false
    if (action !== null && row.eventAction !== action) return false
    const created = new Date(row.processDate1).getTime()
    if (processDateChecked.value && created < start!) return false
    if (processDateChecked.value && created > end!) return false
    return true
  }).sort((a, b) => a.processDate1.localeCompare(b.processDate1))
  searched.value = true
  message.value = `查詢完成：${rows.value.length} 筆 DEV 包裝歷程；時間條件含起訖端點，結果依 ProcessDate1 遞增排序。`
}
</script>

<template>
  <section class="packing-report" aria-label="包裝拆並箱歷程查詢 DEV 預覽">
    <header class="head">
      <div><h1>包裝拆並箱歷程查詢 <small>RT310</small></h1><p>DEV 假資料；只在本頁記憶體查詢，未連資料庫</p></div>
      <button type="button" @click="emit('close')">Close (X)</button>
    </header>

    <form class="filters" @submit.prevent="query">
      <div class="filter-row">
        <label class="check"><input v-model="fromChecked" type="checkbox" /> FromPackNo</label>
        <input v-model="fromPackNo" class="pack" autocomplete="off" placeholder="前綴查詢" />
        <label class="check"><input v-model="moChecked" type="checkbox" /> MONo</label>
        <input v-model="moNo" class="mo" autocomplete="off" placeholder="完整工單號" />
      </div>
      <div class="filter-row">
        <label class="check"><input v-model="toChecked" type="checkbox" /> ToPackNo</label>
        <input v-model="toPackNo" class="pack" autocomplete="off" placeholder="前綴查詢" />
        <label class="check"><input v-model="eventActionChecked" type="checkbox" /> EventAction</label>
        <select v-model="eventAction" class="action"><option value="">選擇事件</option><option v-for="item in eventActionOptions" :key="item.value" :value="item.value">{{ item.label }}</option></select>
      </div>
      <div class="filter-row date-row">
        <label class="check"><input v-model="processDateChecked" type="checkbox" /> Process Date</label>
        <label>From <input v-model="startDate" type="datetime-local" step="1" /></label>
        <label>To <input v-model="endDate" type="datetime-local" step="1" /></label>
        <button class="query-button" type="submit">Query</button>
      </div>
    </form>

    <p class="notice" role="status">{{ message }}</p>
    <section class="results" aria-label="拆並箱歷程結果">
      <div class="table-wrap">
        <table>
          <thead><tr><th>MONo</th><th>FromPackLevel</th><th>FromPackNo1</th><th>FromPackName</th><th>FromPackOPNo</th><th>FromPackType</th><th class="num">FromPackQty</th><th>ToPackLevel</th><th>ToPackNo1</th><th>ToPackName</th><th>ToPackOPNo</th><th>ToPackType</th><th class="num">ToPackQty</th><th>EventAction</th><th>Executor</th><th>ProcessDate1</th></tr></thead>
          <tbody>
            <tr v-for="row in rows" :key="row.fixtureKey">
              <td>{{ row.moNo }}</td><td>{{ formatLevel(row.fromPackLevel) }}</td><td>{{ row.fromPackNo }}</td><td>{{ row.fromPackName }}</td><td>{{ row.fromPackOpNo }}</td><td>{{ formatPackType(row.fromPackType) }}</td><td class="num">{{ formatQty(row.fromPackQty) }}</td><td>{{ formatLevel(row.toPackLevel) }}</td><td>{{ row.toPackNo }}</td><td>{{ row.toPackName }}</td><td>{{ row.toPackOpNo }}</td><td>{{ formatPackType(row.toPackType) }}</td><td class="num">{{ formatQty(row.toPackQty) }}</td><td>{{ formatAction(row.eventAction) }}</td><td>{{ row.executor }}</td><td>{{ formatDate(row.processDate1) }}</td>
            </tr>
            <tr v-if="!rows.length"><td colspan="16" class="empty">{{ searched ? '沒有符合的 DEV 歷程' : '查詢結果會顯示在此處' }}</td></tr>
          </tbody>
        </table>
      </div>
      <footer><span>{{ rows.length }} rows</span><span>ValueList 的其他 PackType label 未在此頁臆造；僅 -1 依 Form 標為 Lot。</span></footer>
    </section>
  </section>
</template>

<style scoped>
.packing-report{height:100%;min-height:400px;display:flex;flex-direction:column;gap:9px;padding:12px;box-sizing:border-box;background:#f7f5ee;color:#292820;font:13px/1.4 "Segoe UI",Arial,sans-serif}.head{display:flex;align-items:center;justify-content:space-between;gap:12px;border-bottom:1px solid #cbc5b4;padding-bottom:7px}.head h1{margin:0;font-size:18px}.head h1 small{color:#777;font-size:12px}.head p{margin:2px 0 0;color:#777}.head button,.filters button{min-height:28px;padding:4px 10px;border:1px solid #777365;border-radius:3px;background:#fff;color:#302f29;font:inherit;cursor:pointer}.filters{display:flex;flex-direction:column;gap:7px;padding:8px;background:#eeeadd;border:1px solid #d4cebd}.filter-row{display:flex;align-items:center;gap:8px;flex-wrap:wrap}.check{display:flex;align-items:center;gap:4px;min-width:124px;white-space:nowrap}.filters input:not([type=checkbox]),.filters select{padding:5px 6px;border:1px solid #aaa594;background:#fff;color:#292820;font:inherit}.filters .pack{width:200px}.filters .mo{width:190px}.filters .action{width:180px}.filters input:disabled,.filters select:disabled{background:#ece9df;color:#888}.date-row>label:not(.check){display:flex;align-items:center;gap:5px}.date-row input[type=datetime-local]{width:198px}.date-row .query-button{margin-left:auto;background:#39485e;border-color:#39485e;color:#fff}.notice{margin:0;padding:5px 8px;background:#e7e3d6;color:#59574b}.results{display:flex;flex-direction:column;flex:1;min-height:0}.table-wrap{flex:1;min-height:160px;overflow:auto;border:1px solid #aaa594;background:#fff}table{width:100%;border-collapse:collapse;white-space:nowrap}th,td{padding:5px 7px;border:1px solid #d2cebf;text-align:left}th{position:sticky;top:0;z-index:1;background:#e9e5d7;font-weight:600}td.num,th.num{text-align:right}.empty{text-align:center;color:#888;padding:20px}footer{display:flex;justify-content:space-between;gap:8px;padding-top:5px;color:#777;font-size:11px}@media(max-width:850px){.packing-report{overflow:auto}.filter-row{align-items:flex-start}.date-row>label:not(.check){width:100%;justify-content:space-between}.date-row input[type=datetime-local]{flex:1}.date-row .query-button{margin-left:0}footer{flex-direction:column}}
</style>
