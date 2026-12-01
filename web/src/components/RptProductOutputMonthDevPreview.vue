<script setup lang="ts">
import { computed, ref } from 'vue'

const emit = defineEmits<{ close: [] }>()
type OutputEvent = {
  psNo: string
  customerNo: string
  productNo: string
  productName: string
  currentProductVersion: boolean
  orgLotNo: string
  lotNo: string
  inputQty: number
  qty: number
  stockInStatus: 0 | 1
  monthDay: number
  hour: number
  minute: number
  cycleHours: number
  priority: number
  moNo: string
  inventoryNo: string | null
}
type MonthEntry = OutputEvent & { inputAt: Date; wipAt: Date; signedQty: number }
type MonthRow = {
  key: string
  psNo: string
  customerNo: string
  productNo: string
  productName: string
  quantities: Record<string, number>
  total: number
}
type DetailRow = {
  key: string
  psNo: string
  customerNo: string
  productNo: string
  orgLotNo: string
  lotNo: string
  inputQty: number
  qty: number
  wipAt: Date
  inputAt: Date
  cycleHours: number
  priority: number
  moNo: string
}

const seed: OutputEvent[] = [
  { psNo: 'PS-100', customerNo: 'C-100', productNo: 'PD-A100', productName: '控制晶片 A100', currentProductVersion: true, orgLotNo: 'ORG-A100-1201', lotNo: 'A100-1201', inputQty: 520, qty: 260, stockInStatus: 0, monthDay: 1, hour: 9, minute: 20, cycleHours: 31.5, priority: 2, moNo: 'MO-47101', inventoryNo: 'IV-A100-01' },
  { psNo: 'PS-100', customerNo: 'C-100', productNo: 'PD-A100', productName: '控制晶片 A100', currentProductVersion: true, orgLotNo: 'ORG-A100-1201', lotNo: 'A100-1201', inputQty: 520, qty: 4, stockInStatus: 1, monthDay: 2, hour: 10, minute: 5, cycleHours: 56.75, priority: 2, moNo: 'MO-47101', inventoryNo: 'IV-A100-02' },
  { psNo: 'PS-100', customerNo: 'C-100', productNo: 'PD-A100', productName: '控制晶片 A100', currentProductVersion: true, orgLotNo: 'ORG-A100-1202', lotNo: 'A100-1202', inputQty: 480, qty: 480, stockInStatus: 0, monthDay: 2, hour: 15, minute: 40, cycleHours: 22.25, priority: 1, moNo: 'MO-47103', inventoryNo: 'IV-A100-03' },
  { psNo: 'PS-100', customerNo: 'C-100', productNo: 'PD-A100', productName: '控制晶片 A100', currentProductVersion: true, orgLotNo: 'ORG-A100-1203', lotNo: 'A100-1203', inputQty: 360, qty: 360, stockInStatus: 0, monthDay: 2, hour: 17, minute: 0, cycleHours: 40.4, priority: 3, moNo: 'MO-47106', inventoryNo: 'IV-A100-04' },
  { psNo: 'PS-200', customerNo: 'C-220', productNo: 'PD-B220', productName: '感測器 B220', currentProductVersion: true, orgLotNo: 'ORG-B220-2201', lotNo: 'B220-2201', inputQty: 410, qty: 410, stockInStatus: 0, monthDay: 1, hour: 11, minute: 10, cycleHours: 18.8, priority: 1, moNo: 'MO-47220', inventoryNo: 'IV-B220-01' },
  { psNo: 'PS-200', customerNo: 'C-220', productNo: 'PD-B220', productName: '感測器 B220', currentProductVersion: true, orgLotNo: 'ORG-B220-2202', lotNo: 'B220-2202', inputQty: 410, qty: 205, stockInStatus: 0, monthDay: 2, hour: 13, minute: 25, cycleHours: 26.2, priority: 2, moNo: 'MO-47220', inventoryNo: 'IV-B220-02' },
  { psNo: 'PS-200', customerNo: 'C-220', productNo: 'PD-B220', productName: '感測器 B220', currentProductVersion: true, orgLotNo: 'ORG-B220-2202', lotNo: 'B220-2202', inputQty: 410, qty: 2, stockInStatus: 1, monthDay: 2, hour: 18, minute: 10, cycleHours: 30.1, priority: 2, moNo: 'MO-47220', inventoryNo: 'IV-B220-03' },
  { psNo: '', customerNo: '', productNo: 'PD-C350', productName: '電源模組 C350', currentProductVersion: true, orgLotNo: 'ORG-C350-3501', lotNo: 'C350-3501', inputQty: 300, qty: 300, stockInStatus: 0, monthDay: 1, hour: 8, minute: 55, cycleHours: 12.6, priority: 3, moNo: 'MO-47350', inventoryNo: 'IV-C350-01' },
  { psNo: 'PS-100', customerNo: 'C-350', productNo: 'PD-C350', productName: '電源模組 C350', currentProductVersion: true, orgLotNo: 'ORG-C350-3502', lotNo: 'C350-3502', inputQty: 300, qty: 275, stockInStatus: 0, monthDay: 2, hour: 16, minute: 15, cycleHours: 35.25, priority: 2, moNo: 'MO-47352', inventoryNo: null },
  { psNo: 'PS-100', customerNo: 'C-999', productNo: 'PD-C350', productName: '電源模組 C350', currentProductVersion: true, orgLotNo: 'ORG-C350-3503', lotNo: 'C350-3503', inputQty: 310, qty: 12, stockInStatus: 0, monthDay: 2, hour: 19, minute: 0, cycleHours: 9.1, priority: 1, moNo: 'MO-47353', inventoryNo: 'IV-C350-03' },
  { psNo: 'PS-100', customerNo: 'C-100', productNo: 'PD-X999', productName: '舊版產品 X999', currentProductVersion: false, orgLotNo: 'ORG-X999-01', lotNo: 'X999-01', inputQty: 100, qty: 100, stockInStatus: 0, monthDay: 2, hour: 12, minute: 0, cycleHours: 4, priority: 1, moNo: 'MO-X999', inventoryNo: 'IV-X999-01' },
]

const today = new Date()
const selectedMonth = ref(`${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, '0')}`)
const queriedMonth = ref('')
const queried = ref(false)
const error = ref('')
const detail = ref<{ row: MonthRow; dayKey: string; entries: DetailRow[]; nullCustomerUnfiltered: boolean } | null>(null)
const notice = ref('選擇年月並查詢。日欄以入庫日分組；重新上線紀錄以負數扣回。')

const days = computed(() => {
  if (!queriedMonth.value) return []
  const [year, month] = queriedMonth.value.split('-').map(Number)
  return Array.from({ length: new Date(year, month, 0).getDate() }, (_, index) => {
    const day = index + 1
    return `${String(month).padStart(2, '0')}/${String(day).padStart(2, '0')}`
  })
})
const entries = computed<MonthEntry[]>(() => {
  if (!queriedMonth.value) return []
  const [year, month] = queriedMonth.value.split('-').map(Number)
  const maxDay = new Date(year, month, 0).getDate()
  const current = new Date()
  const isCurrentMonth = year === current.getFullYear() && month === current.getMonth() + 1
  return seed.filter((item) => item.currentProductVersion).map((item) => {
    const day = Math.min(item.monthDay, maxDay, isCurrentMonth ? current.getDate() : maxDay)
    const inputAt = new Date(year, month - 1, day, item.hour, item.minute, 0, 0)
    const wipAt = new Date(inputAt.getTime() - item.cycleHours * 60 * 60 * 1000)
    return { ...item, inputAt, wipAt, signedQty: item.stockInStatus === 1 ? -item.qty : item.qty }
  })
})
const monthRows = computed<MonthRow[]>(() => {
  if (!queried.value) return []
  const grouped = new Map<string, MonthRow>()
  for (const item of entries.value) {
    const key = JSON.stringify([item.psNo, item.customerNo, item.productNo, item.productName])
    let row = grouped.get(key)
    if (!row) {
      row = { key, psNo: item.psNo, customerNo: item.customerNo, productNo: item.productNo, productName: item.productName, quantities: {}, total: 0 }
      for (const day of days.value) row.quantities[`${day}_Out`] = 0
      grouped.set(key, row)
    }
    const dayKey = `${String(item.inputAt.getMonth() + 1).padStart(2, '0')}/${String(item.inputAt.getDate()).padStart(2, '0')}_Out`
    row.quantities[dayKey] = (row.quantities[dayKey] ?? 0) + item.signedQty
    row.total += item.signedQty
  }
  return [...grouped.values()].sort((a, b) => a.psNo.localeCompare(b.psNo) || a.customerNo.localeCompare(b.customerNo) || a.productNo.localeCompare(b.productNo))
})
const footerByDay = computed(() => Object.fromEntries(days.value.map((day) => [`${day}_Out`, monthRows.value.reduce((sum, row) => sum + (row.quantities[`${day}_Out`] ?? 0), 0)])))
const monthTotal = computed(() => monthRows.value.reduce((sum, row) => sum + row.total, 0))
const detailRows = computed(() => detail.value?.entries ?? [])
const detailColumns = [
  { key: 'psNo', label: '製程段', numeric: false }, { key: 'customerNo', label: '客戶', numeric: false }, { key: 'productNo', label: '產品', numeric: false },
  { key: 'orgLotNo', label: '原始批號', numeric: false }, { key: 'lotNo', label: '批號', numeric: false }, { key: 'inputQty', label: '投入量', numeric: true },
  { key: 'qty', label: '入庫數量', numeric: true }, { key: 'wipAt', label: 'WIP 日期', numeric: false }, { key: 'inputAt', label: '入庫日期', numeric: false },
  { key: 'cycleHours', label: 'Cycle Time', numeric: true }, { key: 'priority', label: '優先序', numeric: true }, { key: 'moNo', label: '工單', numeric: false },
] as const

function query() {
  error.value = ''
  if (!/^\d{4}-\d{2}$/.test(selectedMonth.value)) {
    error.value = '請選擇查詢年月。'
    return
  }
  queriedMonth.value = selectedMonth.value
  queried.value = true
  detail.value = null
  notice.value = `${queriedMonth.value.replace('-', '/')}：已依 Oracle 分支的產品目前版本與日誌庫存狀態彙總 ${entries.value.length} 筆合成日誌。`
}
function openDetail(row: MonthRow, dayKey: string) {
  if ((row.quantities[dayKey] ?? 0) === 0) return
  const day = Number(dayKey.split('/')[1].split('_')[0])
  const nullCustomerUnfiltered = !row.customerNo
  const candidates = entries.value.filter((item) => item.productNo === row.productNo && item.psNo === row.psNo
    && item.inputAt.getDate() === day && (nullCustomerUnfiltered || item.customerNo === row.customerNo))
  const grouped = new Map<string, DetailRow>()
  for (const item of candidates) {
    const key = JSON.stringify([item.psNo, item.customerNo, item.productNo, item.orgLotNo, item.lotNo, item.inputQty, item.wipAt.toISOString(), item.inputAt.toISOString(), item.priority, item.moNo])
    const current = grouped.get(key)
    if (current) current.qty += item.signedQty
    else grouped.set(key, { key, psNo: item.psNo, customerNo: item.customerNo, productNo: item.productNo, orgLotNo: item.orgLotNo, lotNo: item.lotNo, inputQty: item.inputQty, qty: item.signedQty, wipAt: item.wipAt, inputAt: item.inputAt, cycleHours: item.cycleHours, priority: item.priority, moNo: item.moNo })
  }
  const sorted = [...grouped.values()].sort((a, b) => a.orgLotNo.localeCompare(b.orgLotNo) || a.lotNo.localeCompare(b.lotNo))
  detail.value = { row, dayKey, entries: sorted, nullCustomerUnfiltered }
  notice.value = `明細條件：${row.psNo || 'PSNo 為空'}／${row.customerNo || (nullCustomerUnfiltered ? '未帶 CustomerNo（依來源 Core 不限客戶）' : row.customerNo)}／${row.productNo}／${queriedMonth.value}/${String(day).padStart(2, '0')}`
}
function clearDetail() { detail.value = null }
function formatQty(value: number) { return new Intl.NumberFormat('zh-TW', { maximumFractionDigits: 4 }).format(value) }
function formatDate(value: Date) { return value.toLocaleString('zh-TW', { hour12: false }) }
function detailValue(row: DetailRow, key: typeof detailColumns[number]['key']) {
  switch (key) {
    case 'wipAt': return formatDate(row.wipAt)
    case 'inputAt': return formatDate(row.inputAt)
    case 'inputQty': return formatQty(row.inputQty)
    case 'qty': return formatQty(row.qty)
    case 'cycleHours': return `${row.cycleHours.toFixed(2)} hours`
    case 'priority': return String(row.priority)
    case 'psNo': return row.psNo || '—'
    case 'customerNo': return row.customerNo || '—'
    case 'productNo': return row.productNo
    case 'orgLotNo': return row.orgLotNo
    case 'lotNo': return row.lotNo
    case 'moNo': return row.moNo
  }
}
</script>

<template>
  <main class="rt403-page">
    <header class="page-header"><div><p class="eyebrow">REPORT / RT403</p><h1>產品入庫月報明細查詢</h1><p class="subtitle">依製程段、客戶、產品彙總每日半成品入庫量</p></div><div class="header-actions"><span class="dev-badge">DEV 合成資料</span><button class="quiet" type="button" @click="emit('close')">關閉</button></div></header>

    <section class="filter-card"><label>查詢年月<input v-model="selectedMonth" type="month"></label><button class="primary" type="button" @click="query">查詢</button><span class="query-note">重新上線（StockInStatus=1）會以負數扣回</span></section>
    <p v-if="error" class="error-message" role="alert">{{ error }}</p>

    <section class="card summary-card"><div class="section-heading"><div><h2>月入庫彙總</h2><p>{{ queriedMonth ? queriedMonth.replace('-', '/') : '尚未查詢' }}<span v-if="notice"> · {{ notice }}</span></p></div></div>
      <div v-if="!queried" class="empty-state">選擇年月後按「查詢」。</div><div v-else-if="!monthRows.length" class="empty-state">此月份沒有符合目前產品版本條件的合成資料。</div>
      <div v-else class="table-wrap"><table class="summary-table"><thead><tr><th rowspan="2">製程段</th><th rowspan="2">客戶</th><th rowspan="2">產品編號</th><th rowspan="2">產品名稱</th><th v-for="day in days" :key="day" colspan="1">{{ day }}</th><th rowspan="2">Total</th></tr><tr><th v-for="day in days" :key="`${day}-out`">入庫數</th></tr></thead>
        <tbody><tr v-for="row in monthRows" :key="row.key"><td>{{ row.psNo || '—' }}</td><td>{{ row.customerNo || '—' }}</td><td class="fixed-code">{{ row.productNo }}</td><td>{{ row.productName }}</td>
          <td v-for="day in days" :key="`${row.key}-${day}`" class="numeric"><button v-if="row.quantities[`${day}_Out`] !== 0" class="detail-cell" type="button" :aria-label="`查看 ${row.productNo} ${day} 明細`" @click="openDetail(row, `${day}_Out`)">{{ formatQty(row.quantities[`${day}_Out`] ?? 0) }}</button><span v-else>0</span></td>
          <td class="numeric total-cell">{{ formatQty(row.total) }}</td></tr></tbody>
        <tfoot><tr><th colspan="4">每日合計</th><td v-for="day in days" :key="`sum-${day}`" class="numeric">{{ formatQty(footerByDay[`${day}_Out`] ?? 0) }}</td><td class="numeric total-cell">{{ formatQty(monthTotal) }}</td></tr></tfoot></table></div>
      <div v-if="queried && monthRows.length" class="month-total"><span>月總入庫數</span><strong>{{ formatQty(monthTotal) }}</strong><small>舊 Form 使用 Integer 暫存，此 DEV 預覽保留數量小數精度。</small></div>
      <p class="table-footnote">按非零日期數量開啟該產品／製程段／客戶的批號明細。明細列按原始批號、批號排序。</p>
    </section>

    <div v-if="detail" class="modal-backdrop" @click.self="clearDetail"><section class="detail-modal" role="dialog" aria-modal="true" aria-labelledby="detail-title"><header><div><p class="eyebrow">RT403 / DETAIL</p><h2 id="detail-title">{{ detail.row.productNo }} · {{ detail.dayKey.replace('_Out', '') }} 入庫明細</h2><p>{{ detail.row.psNo || 'PSNo 未關聯' }}／{{ detail.row.customerNo || 'CustomerNo 未帶入' }}／{{ queriedMonth }}</p></div><button class="quiet" type="button" @click="clearDetail">關閉</button></header>
      <p v-if="detail.nullCustomerUnfiltered" class="legacy-notice">舊 Form 未把空 CustomerNo 傳給 Core；因此此情境會依來源行為顯示同產品／製程段／日期的所有客戶。正式 API 應改為明確傳遞 null 篩選。</p>
      <div v-if="!detailRows.length" class="empty-state">沒有符合的批號明細。</div><div v-else class="table-wrap detail-wrap"><table class="detail-table"><thead><tr><th v-for="column in detailColumns" :key="column.key">{{ column.label }}</th></tr></thead><tbody><tr v-for="row in detailRows" :key="row.key"><td v-for="column in detailColumns" :key="column.key" :class="{ numeric: column.numeric }">{{ detailValue(row, column.key) }}</td></tr></tbody></table></div>
    </section></div>
    <footer class="source-note">本畫面僅呈現 DEV 合成資料與已核對的 Oracle 分支計算邏輯；正式唯讀 API 尚未接線。</footer>
  </main>
</template>

<style scoped>
.rt403-page{min-height:100%;padding:24px 28px 18px;color:#17212f;background:#f3f6fa;font:14px/1.45 "Segoe UI",sans-serif}.page-header,.section-heading,.header-actions,.filter-card,.detail-modal header{display:flex;align-items:center;justify-content:space-between;gap:16px}.page-header{margin-bottom:18px}.eyebrow{margin:0 0 4px;color:#0f766e;font-size:11px;font-weight:800;letter-spacing:.12em}.page-header h1{margin:0;font-size:24px}.subtitle,.section-heading p,.detail-modal header p{margin:4px 0 0;color:#697789}.header-actions{justify-content:flex-end}.dev-badge{padding:5px 9px;border:1px solid #a7d7d1;border-radius:99px;color:#0d6c64;background:#ecf9f7;font-size:12px;font-weight:700}.filter-card,.card{margin-bottom:16px;padding:16px 18px;border:1px solid #dce3ec;border-radius:12px;background:#fff;box-shadow:0 2px 8px #23334d0a}.filter-card{justify-content:flex-start;flex-wrap:wrap}.filter-card label{display:flex;align-items:center;gap:10px;color:#334155;font-size:12px;font-weight:700}.filter-card input{min-height:36px;padding:6px 9px;border:1px solid #cbd5e1;border-radius:6px;font:inherit}.query-note,.table-footnote,.source-note{color:#788596;font-size:12px}.primary,.quiet{min-height:34px;padding:7px 13px;border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#334155;font:inherit;font-weight:700;cursor:pointer}.primary{border-color:#0f766e;background:#0f766e;color:#fff}.primary:hover{background:#0b625b}.quiet:hover{background:#f2f6fa}.error-message{margin:-6px 0 12px;color:#b42318;font-weight:700}.section-heading{margin-bottom:14px}.section-heading h2,.detail-modal h2{margin:0;font-size:16px}.section-heading p{font-size:12px}.empty-state{padding:34px 12px;text-align:center;color:#7b8795}.table-wrap{overflow:auto;max-height:calc(100vh - 360px);border:1px solid #e4e9f0;border-radius:7px}.summary-table,.detail-table{width:max-content;min-width:100%;border-collapse:separate;border-spacing:0;font-variant-numeric:tabular-nums}.summary-table th,.summary-table td,.detail-table th,.detail-table td{padding:8px 10px;border-right:1px solid #edf0f4;border-bottom:1px solid #edf0f4;white-space:nowrap}.summary-table th,.detail-table th{position:sticky;top:0;z-index:1;background:#f4f7fa;color:#475569;text-align:center;font-size:12px}.summary-table thead tr:nth-child(2) th{top:33px}.summary-table th:nth-child(-n+4){z-index:2}.numeric{text-align:right;font-variant-numeric:tabular-nums}.fixed-code{font-weight:700;color:#334155}.detail-cell{padding:0;border:0;background:transparent;color:#0c746b;font:inherit;font-variant-numeric:tabular-nums;text-decoration:underline;text-underline-offset:2px;cursor:pointer}.detail-cell:hover{color:#0a544d}.total-cell{background:#f5f8fb;font-weight:800}.summary-table tfoot th,.summary-table tfoot td{position:sticky;bottom:0;background:#eaf5f3;font-weight:800}.month-total{display:flex;align-items:baseline;gap:12px;margin-top:12px;padding:10px 12px;border-radius:7px;background:#f4f7fa;color:#566478}.month-total strong{color:#0c746b;font-size:18px}.month-total small{color:#8793a1}.table-footnote{margin:10px 0 0}.source-note{padding:0 3px 14px}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:16px;background:#10182870}.detail-modal{display:flex;flex-direction:column;width:min(1100px,97vw);max-height:86vh;padding:18px;border-radius:12px;background:#fff;box-shadow:0 16px 60px #17212f40}.detail-modal header{align-items:flex-start;margin-bottom:14px}.detail-modal header p{font-size:12px}.detail-wrap{max-height:calc(86vh - 190px)}.legacy-notice{margin:0 0 12px;padding:10px 12px;border:1px solid #f3d28e;border-radius:7px;background:#fff9e9;color:#77560b;font-size:12px}.detail-table td{font-size:12px}@media(max-width:800px){.rt403-page{padding:16px}.filter-card{align-items:flex-start;flex-direction:column}.table-wrap{max-height:55vh}.month-total{align-items:flex-start;flex-direction:column;gap:3px}}
</style>
