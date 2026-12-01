<script setup lang="ts">
import { computed, reactive, ref } from 'vue'

type LookupKind = 'customer' | 'product' | 'productionSegment' | 'ro'
type LookupOption = { code: string; name: string; detail?: string }
type Operation = { opNo: string; opName: string; order: number }
type LotStateFixture = {
  customerNo: string
  productNo: string
  productName: string
  roNo: string
  moNo: string
  baseLotNo: string
  psNo: string
  opNo: string
  status: number
  hotLot: boolean
  qty: number
}
type SummaryRow = {
  key: string
  customerNo: string
  productNo: string
  productName: string
  status: 'WIP' | 'Hold'
  total: number
  isSubtotal?: boolean
  isGrandTotal?: boolean
  quantities: Record<string, number>
}

const emit = defineEmits<{ close: [] }>()

const customerOptions: LookupOption[] = [
  { code: 'C-1008', name: '宏達電子' },
  { code: 'C-2031', name: '立方科技' },
  { code: 'C-0310', name: '新岳工業' },
]
const productOptions: LookupOption[] = [
  { code: 'AX410', name: '電源控制模組', detail: 'Version 03' },
  { code: 'BX220', name: '光學感測板', detail: 'Version 02' },
  { code: 'CX105', name: '介面基板', detail: 'Version 01' },
  { code: 'DX008', name: '控制繼電器', detail: 'Version 05' },
]
const segmentOptions: LookupOption[] = [
  { code: 'PS-SMT', name: 'SMT 製程段' },
  { code: 'PS-ASSY', name: '組裝製程段' },
  { code: 'PS-TEST', name: '測試製程段' },
]
const roOptions: LookupOption[] = [
  { code: 'RO-2611201', name: 'C-1008 · AX410' },
  { code: 'RO-2611202', name: 'C-1008 · AX410' },
  { code: 'RO-2611210', name: 'C-2031 · BX220' },
  { code: 'RO-2611222', name: 'C-0310 · CX105' },
  { code: 'RO-2611238', name: 'C-2031 · DX008' },
]

const operationsBySegment: Record<string, Operation[]> = {
  'PS-SMT': [
    { opNo: 'OP-100', opName: '備料檢查', order: 5 },
    { opNo: 'OP-110', opName: '錫膏印刷', order: 10 },
    { opNo: 'OP-120', opName: 'SMT 貼片', order: 20 },
    { opNo: 'OP-130', opName: '回焊', order: 30 },
  ],
  'PS-ASSY': [
    { opNo: 'OP-510', opName: '組裝', order: 10 },
    { opNo: 'OP-520', opName: '回焊', order: 20 },
    { opNo: 'OP-530', opName: '功能測試', order: 30 },
  ],
  'PS-TEST': [
    { opNo: 'OP-330', opName: '功能測試', order: 10 },
    { opNo: 'OP-340', opName: '外觀檢查', order: 20 },
  ],
}

const statusOptions = [
  { code: 0, label: 'Queue／待進站' },
  { code: 1, label: 'Run／生產中' },
  { code: 2, label: 'Wait／等待' },
  { code: 3, label: 'Hold／異常' },
  { code: 4, label: 'Complete／企業邏輯完成' },
]

const lotStates: LotStateFixture[] = [
  { customerNo: 'C-1008', productNo: 'AX410', productName: '電源控制模組', roNo: 'RO-2611201', moNo: 'MO-2612301', baseLotNo: 'BL-3101-A', psNo: 'PS-SMT', opNo: 'OP-110', status: 0, hotLot: true, qty: 480.5 },
  { customerNo: 'C-1008', productNo: 'AX410', productName: '電源控制模組', roNo: 'RO-2611201', moNo: 'MO-2612301', baseLotNo: 'BL-3101-A', psNo: 'PS-SMT', opNo: 'OP-110', status: 3, hotLot: true, qty: 12 },
  { customerNo: 'C-1008', productNo: 'AX410', productName: '電源控制模組', roNo: 'RO-2611202', moNo: 'MO-2612302', baseLotNo: 'BL-3102-A', psNo: 'PS-SMT', opNo: 'OP-120', status: 1, hotLot: false, qty: 452.5 },
  { customerNo: 'C-1008', productNo: 'AX410', productName: '電源控制模組', roNo: 'RO-2611202', moNo: 'MO-2612302', baseLotNo: 'BL-3102-A', psNo: 'PS-SMT', opNo: 'OP-120', status: 2, hotLot: false, qty: 18 },
  { customerNo: 'C-0310', productNo: 'CX105', productName: '介面基板', roNo: 'RO-2611222', moNo: 'MO-2612322', baseLotNo: 'BL-3104-C', psNo: 'PS-SMT', opNo: 'OP-110', status: 2, hotLot: false, qty: 300 },
  { customerNo: 'C-0310', productNo: 'CX105', productName: '介面基板', roNo: 'RO-2611222', moNo: 'MO-2612322', baseLotNo: 'BL-3104-C', psNo: 'PS-SMT', opNo: 'OP-130', status: 4, hotLot: false, qty: 24 },
  { customerNo: 'C-2031', productNo: 'BX220', productName: '光學感測板', roNo: 'RO-2611210', moNo: 'MO-2612310', baseLotNo: 'BL-3103-B', psNo: 'PS-ASSY', opNo: 'OP-510', status: 2, hotLot: false, qty: 128 },
  { customerNo: 'C-2031', productNo: 'BX220', productName: '光學感測板', roNo: 'RO-2611210', moNo: 'MO-2612310', baseLotNo: 'BL-3103-B', psNo: 'PS-ASSY', opNo: 'OP-520', status: 3, hotLot: true, qty: 6 },
  { customerNo: 'C-2031', productNo: 'DX008', productName: '控制繼電器', roNo: 'RO-2611238', moNo: 'MO-2612338', baseLotNo: 'BL-3105-D', psNo: 'PS-TEST', opNo: 'OP-330', status: 1, hotLot: true, qty: 75 },
  { customerNo: 'C-2031', productNo: 'DX008', productName: '控制繼電器', roNo: 'RO-2611238', moNo: 'MO-2612338', baseLotNo: 'BL-3106-D', psNo: 'PS-TEST', opNo: 'OP-330', status: 4, hotLot: false, qty: 8 },
]

const filters = reactive({
  psNo: '',
  customerNo: '',
  productNo: '',
  roNo: '',
  baseLotNo: '',
  moNo: '',
  includeCustomer: false,
  includeProduct: false,
  includeRo: false,
  includeLot: false,
  includeMo: false,
})
const selectedStatuses = ref<number[]>([0])
const selectedHotLots = ref<string[]>([])
const reportRows = ref<SummaryRow[]>([])
const reportOperations = ref<Operation[]>([])
const hasQueried = ref(false)
const error = ref('')
const notice = ref('先選製程段，並指定客戶或產品，再查詢作業站數量。')
const lookupKind = ref<LookupKind | null>(null)
const lookupSelection = ref<string[]>([])
const lookupSearch = ref('')

const productInfo = computed(() => productOptions.find((item) => item.code === filters.productNo))
const lookupTitle = computed(() => ({ customer: '客戶', product: '產品', productionSegment: '製程段', ro: '訂單' }[lookupKind.value ?? 'customer']))
const currentLookupOptions = computed(() => {
  if (!lookupKind.value) return []
  const options = {
    customer: customerOptions,
    product: productOptions,
    productionSegment: segmentOptions,
    ro: roOptions,
  }[lookupKind.value]
  const search = lookupSearch.value.trim().toLowerCase()
  return options.filter((option) => !search || `${option.code} ${option.name} ${option.detail ?? ''}`.toLowerCase().includes(search))
})

function lookupValues(kind: LookupKind): string[] {
  const value = kind === 'customer' ? filters.customerNo
    : kind === 'product' ? filters.productNo
      : kind === 'productionSegment' ? filters.psNo : filters.roNo
  return value.split(',').map((item) => item.trim()).filter(Boolean)
}

function openLookup(kind: LookupKind) {
  lookupKind.value = kind
  lookupSelection.value = lookupValues(kind)
  lookupSearch.value = ''
}

function setLookupSelection(code: string, checked: boolean) {
  if (!lookupKind.value) return
  if (lookupKind.value === 'customer' || lookupKind.value === 'ro') {
    const values = new Set(lookupSelection.value)
    if (checked) values.add(code)
    else values.delete(code)
    lookupSelection.value = [...values]
  } else {
    lookupSelection.value = checked ? [code] : []
  }
}

function applyLookup() {
  if (!lookupKind.value) return
  const value = lookupSelection.value.join(',')
  if (lookupKind.value === 'customer') {
    filters.customerNo = value
    filters.includeCustomer = Boolean(value)
  } else if (lookupKind.value === 'product') {
    filters.productNo = lookupSelection.value[0] ?? ''
    filters.includeProduct = Boolean(filters.productNo)
  } else if (lookupKind.value === 'productionSegment') {
    filters.psNo = lookupSelection.value[0] ?? ''
  } else {
    filters.roNo = value
    filters.includeRo = Boolean(value)
  }
  lookupKind.value = null
}

function clearIfDisabled(key: 'Customer' | 'Product' | 'Ro' | 'Lot' | 'Mo') {
  if (key === 'Customer' && !filters.includeCustomer) filters.customerNo = ''
  if (key === 'Product' && !filters.includeProduct) filters.productNo = ''
  if (key === 'Ro' && !filters.includeRo) filters.roNo = ''
  if (key === 'Lot' && !filters.includeLot) filters.baseLotNo = ''
  if (key === 'Mo' && !filters.includeMo) filters.moNo = ''
}

function updateTextFilter(key: 'lot' | 'mo', value: string) {
  if (key === 'lot') {
    filters.baseLotNo = value
    filters.includeLot = Boolean(value)
  } else {
    filters.moNo = value
    filters.includeMo = Boolean(value)
  }
}

function likePatternMatches(value: string, pattern: string) {
  if (!pattern) return true
  const regex = pattern.replace(/[.*+?^${}()|[\]\\]/g, '\\$&').replace(/%/g, '.*').replace(/_/g, '.')
  return new RegExp(`^${regex}$`, 'i').test(value)
}

function quantity(value: number) {
  return value.toLocaleString('en-US', { maximumFractionDigits: 4 })
}

function makeSummaryRow(
  key: string,
  customerNo: string,
  productNo: string,
  productName: string,
  status: 'WIP' | 'Hold',
  quantities: Record<string, number>,
  operations: Operation[],
  flags: { isSubtotal?: boolean; isGrandTotal?: boolean } = {},
): SummaryRow {
  const total = operations.reduce((sum, operation) => sum + (quantities[operation.opNo] ?? 0), 0)
  return { key, customerNo, productNo, productName, status, total, quantities, ...flags }
}

function applyQuery() {
  error.value = ''
  if (!filters.psNo) {
    error.value = 'PSNo 為必填欄位，請先選製程段。'
    return
  }
  if ((!filters.includeCustomer || !filters.customerNo) && (!filters.includeProduct || !filters.productNo)) {
    error.value = '客戶與產品至少要選一項。'
    return
  }
  if (selectedStatuses.value.length === 0) {
    error.value = '請至少選擇一個 Status。'
    return
  }

  const operations = operationsBySegment[filters.psNo] ?? []
  const selectedCustomers = filters.customerNo.split(',').filter(Boolean)
  const selectedRos = filters.roNo.split(',').filter(Boolean)
  const matching = lotStates.filter((lot) => {
    if (lot.psNo !== filters.psNo) return false
    if (filters.includeCustomer && selectedCustomers.length && !selectedCustomers.includes(lot.customerNo)) return false
    if (filters.includeProduct && filters.productNo && lot.productNo !== filters.productNo) return false
    if (filters.includeRo && selectedRos.length && !selectedRos.includes(lot.roNo)) return false
    if (filters.includeLot && filters.baseLotNo && !likePatternMatches(lot.baseLotNo, filters.baseLotNo)) return false
    if (filters.includeMo && filters.moNo && !likePatternMatches(lot.moNo, filters.moNo)) return false
    if (!selectedStatuses.value.includes(lot.status)) return false
    if (selectedHotLots.value.length && !selectedHotLots.value.includes(lot.hotLot ? '1' : '0')) return false
    return true
  })

  if (!matching.length) {
    reportRows.value = []
    reportOperations.value = operations
    hasQueried.value = true
    notice.value = '查詢完成，沒有符合條件的假資料。'
    return
  }

  const groups = new Map<string, { customerNo: string; productNo: string; productName: string; wip: Record<string, number>; hold: Record<string, number> }>()
  for (const lot of matching) {
    const key = `${lot.customerNo}\u0000${lot.productNo}`
    let group = groups.get(key)
    if (!group) {
      group = { customerNo: lot.customerNo, productNo: lot.productNo, productName: lot.productName, wip: {}, hold: {} }
      groups.set(key, group)
    }
    group.wip[lot.opNo] = (group.wip[lot.opNo] ?? 0) + lot.qty
    if (lot.status === 3) group.hold[lot.opNo] = (group.hold[lot.opNo] ?? 0) + lot.qty
  }

  const sortedGroups = [...groups.values()].sort((a, b) => a.customerNo.localeCompare(b.customerNo) || a.productNo.localeCompare(b.productNo))
  const customers = [...new Set(sortedGroups.map((group) => group.customerNo))]
  const rows: SummaryRow[] = []
  const grandWip: Record<string, number> = {}
  const grandHold: Record<string, number> = {}

  for (const customerNo of customers) {
    const customerGroups = sortedGroups.filter((group) => group.customerNo === customerNo)
    const subtotalWip: Record<string, number> = {}
    const subtotalHold: Record<string, number> = {}
    for (const group of customerGroups) {
      rows.push(makeSummaryRow(`${customerNo}-${group.productNo}-WIP`, customerNo, group.productNo, group.productName, 'WIP', group.wip, operations))
      rows.push(makeSummaryRow(`${customerNo}-${group.productNo}-Hold`, customerNo, group.productNo, group.productName, 'Hold', group.hold, operations))
      for (const operation of operations) {
        subtotalWip[operation.opNo] = (subtotalWip[operation.opNo] ?? 0) + (group.wip[operation.opNo] ?? 0)
        subtotalHold[operation.opNo] = (subtotalHold[operation.opNo] ?? 0) + (group.hold[operation.opNo] ?? 0)
        grandWip[operation.opNo] = (grandWip[operation.opNo] ?? 0) + (group.wip[operation.opNo] ?? 0)
        grandHold[operation.opNo] = (grandHold[operation.opNo] ?? 0) + (group.hold[operation.opNo] ?? 0)
      }
    }
    rows.push(makeSummaryRow(`${customerNo}-subtotal-WIP`, `${customerNo}SubTotal`, '', '', 'WIP', subtotalWip, operations, { isSubtotal: true }))
    rows.push(makeSummaryRow(`${customerNo}-subtotal-Hold`, `${customerNo}SubTotal`, '', '', 'Hold', subtotalHold, operations, { isSubtotal: true }))
  }

  if (rows.length) {
    rows.push(makeSummaryRow('grand-total-WIP', 'Total', '', '', 'WIP', grandWip, operations, { isGrandTotal: true }))
    rows.push(makeSummaryRow('grand-total-Hold', 'Total', '', '', 'Hold', grandHold, operations, { isGrandTotal: true }))
  }

  reportRows.value = rows
  reportOperations.value = operations
  hasQueried.value = true
  notice.value = `完成：${matching.length} 筆合成 LotState，依 ${operations.length} 個已核准作業站彙總。`
}
</script>

<template>
  <main class="rt305-page">
    <header class="page-head">
      <div>
        <p class="eyebrow">RPT / RT305 · DEV 假資料</p>
        <h1>客戶產品作業站現況查詢</h1>
        <p>依製程段查看客戶／產品在各作業站的 WIP 與 Hold 數量</p>
      </div>
      <button class="quiet" type="button" @click="emit('close')">返回 MES</button>
    </header>

    <aside class="fixture"><strong>DEV fixture</strong><span>只使用合成資料。Hold 是 WIP 中 Status=3 的數量；此查詢沒有日期條件或明細操作。</span></aside>

    <section class="criteria">
      <div class="filters">
        <div class="filter-field required">
          <span class="field-title">製程段 <b>必填</b></span>
          <span class="field-control"><input :value="filters.psNo" readonly placeholder="請選製程段"><button class="lookup" type="button" @click="openLookup('productionSegment')">選取</button></span>
        </div>
        <div class="filter-field">
          <span class="field-title"><input v-model="filters.includeCustomer" type="checkbox" @change="clearIfDisabled('Customer')"> Customer No</span>
          <span class="field-control"><input :value="filters.customerNo" readonly placeholder="多選客戶"><button class="lookup" type="button" @click="openLookup('customer')">選取</button></span>
        </div>
        <div class="filter-field">
          <span class="field-title"><input v-model="filters.includeProduct" type="checkbox" @change="clearIfDisabled('Product')"> Product No</span>
          <span class="field-control"><input :value="filters.productNo" readonly placeholder="單選產品"><button class="lookup" type="button" @click="openLookup('product')">選取</button></span>
          <small v-if="productInfo">{{ productInfo.name }} · {{ productInfo.detail }}</small>
        </div>
        <div class="filter-field">
          <span class="field-title"><input v-model="filters.includeRo" type="checkbox" @change="clearIfDisabled('Ro')"> RO No</span>
          <span class="field-control"><input :value="filters.roNo" readonly placeholder="多選訂單"><button class="lookup" type="button" @click="openLookup('ro')">選取</button></span>
        </div>
        <div class="filter-field">
          <span class="field-title"><input v-model="filters.includeLot" type="checkbox" @change="clearIfDisabled('Lot')"> Base Lot No</span>
          <input :value="filters.baseLotNo" placeholder="可輸入 %、_ 樣式" @input="updateTextFilter('lot', ($event.target as HTMLInputElement).value)" @blur="updateTextFilter('lot', filters.baseLotNo.toUpperCase())">
          <small>Core 條件為 BaseLotNo LIKE；欄位只有輸入萬用字元時才做模糊查詢。</small>
        </div>
        <div class="filter-field">
          <span class="field-title"><input v-model="filters.includeMo" type="checkbox" @change="clearIfDisabled('Mo')"> MO No</span>
          <input :value="filters.moNo" placeholder="輸入工單編號或 LIKE 樣式" @input="updateTextFilter('mo', ($event.target as HTMLInputElement).value)" @blur="updateTextFilter('mo', filters.moNo.toUpperCase())">
        </div>
      </div>

      <div class="check-groups">
        <fieldset>
          <legend>Status（至少一項；預設 Queue）</legend>
          <label v-for="status in statusOptions" :key="status.code"><input v-model="selectedStatuses" type="checkbox" :value="status.code">{{ status.label }}</label>
        </fieldset>
        <fieldset>
          <legend>HotLot（不選代表不限）</legend>
          <label><input v-model="selectedHotLots" type="checkbox" value="0"> NormalLot</label>
          <label><input v-model="selectedHotLots" type="checkbox" value="1"> HotLot</label>
        </fieldset>
      </div>

      <div class="query-row">
        <button class="primary" type="button" @click="applyQuery">查詢</button>
        <span :class="{ error }" role="status">{{ error || notice }}</span>
      </div>
    </section>

    <section class="report">
      <header class="report-head"><div><h2>作業站彙總</h2><p>WIP 包含所選狀態；Hold 僅加總 Status=3。欄位依 OPOrder 遞增。</p></div><strong>{{ reportRows.length ? reportOperations.length : 0 }} 個作業站</strong></header>
      <div v-if="!hasQueried" class="empty">設定查詢條件後按「查詢」。</div>
      <div v-else-if="!reportRows.length" class="empty">沒有符合條件的資料。</div>
      <div v-else class="table-scroll">
        <table>
          <thead>
            <tr><th>Customer No</th><th>Product No</th><th>Product Name</th><th>Total</th><th>Status</th><th v-for="operation in reportOperations" :key="operation.opNo">{{ operation.opNo }}<small>{{ operation.opName }}</small></th></tr>
          </thead>
          <tbody>
            <tr v-for="row in reportRows" :key="row.key" :class="{ subtotal: row.isSubtotal, grand: row.isGrandTotal }">
              <td>{{ row.customerNo === 'Total' ? 'Total' : row.isSubtotal ? `${row.customerNo.replace('SubTotal', '')} SubTotal` : row.customerNo }}</td>
              <td>{{ row.productNo }}</td><td>{{ row.productName }}</td><td class="number">{{ quantity(row.total) }}</td><td>{{ row.status }}</td>
              <td v-for="operation in reportOperations" :key="operation.opNo" class="number">{{ quantity(row.quantities[operation.opNo] ?? 0) }}</td>
            </tr>
          </tbody>
        </table>
      </div>
    </section>

    <div v-if="lookupKind" class="overlay" @click.self="lookupKind = null">
      <section class="dialog" role="dialog" aria-modal="true" :aria-label="`選取${lookupTitle}`">
        <header><div><p class="eyebrow">LOOKUP</p><h2>選取{{ lookupTitle }}</h2></div><button class="quiet" type="button" @click="lookupKind = null">關閉</button></header>
        <input v-model="lookupSearch" class="search" :placeholder="`搜尋${lookupTitle}代碼或名稱`">
        <div class="options">
          <label v-for="option in currentLookupOptions" :key="option.code" class="option">
            <input
              :type="lookupKind === 'customer' || lookupKind === 'ro' ? 'checkbox' : 'radio'"
              :name="`lookup-${lookupKind}`"
              :checked="lookupSelection.includes(option.code)"
              @change="setLookupSelection(option.code, ($event.target as HTMLInputElement).checked)"
            >
            <span><strong>{{ option.code }}</strong><small>{{ option.name }}<template v-if="option.detail"> · {{ option.detail }}</template></small></span>
          </label>
          <p v-if="!currentLookupOptions.length" class="empty">查無符合的選項。</p>
        </div>
        <footer><span>已選 {{ lookupSelection.length }} 項</span><button class="primary" type="button" @click="applyLookup">套用選取</button></footer>
      </section>
    </div>
  </main>
</template>

<style scoped>
.rt305-page{box-sizing:border-box;min-height:100%;overflow:auto;padding:16px clamp(12px,2vw,28px);background:#f2f4f6;color:#25313a;font:12px/1.45 "Segoe UI",Arial,sans-serif}.page-head,.report-head,.dialog header,.dialog footer,.query-row{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-head,.fixture,.criteria,.report{max-width:1600px;margin-left:auto;margin-right:auto}.page-head{margin-bottom:12px}.page-head h1{margin:2px 0;font-size:21px}.page-head p,.report-head p{margin:0;color:#697783}.eyebrow{margin:0;color:#11796f;font-size:10px;font-weight:800;letter-spacing:.12em}.fixture{display:flex;gap:12px;align-items:center;margin-bottom:12px;padding:10px 13px;border:1px solid #b9ddd4;border-radius:7px;background:#e9f5f1;color:#47615a}.fixture strong{color:#11796f}.criteria,.report{padding:14px;border:1px solid #d7dee8;border-radius:8px;background:#fff}.criteria{margin-bottom:14px}.filters{display:grid;grid-template-columns:repeat(3,minmax(210px,1fr));gap:12px 16px}.filter-field{display:flex;min-width:0;flex-direction:column;gap:5px;color:#475569;font-weight:650}.field-title{display:flex;align-items:center;gap:7px;min-height:18px}.field-title input,.check-groups input{accent-color:#0f766e}.field-title b{padding:1px 5px;border-radius:4px;background:#fff1db;color:#9a5b00;font-size:10px}.field-control{display:flex;gap:6px}.filter-field>input,.field-control input,.search{box-sizing:border-box;width:100%;min-width:0;height:32px;padding:5px 8px;border:1px solid #cbd5df;border-radius:5px;background:#fff;color:#25313a;font:inherit}.filter-field input[readonly]{background:#f7f9fb}.filter-field small{min-height:14px;color:#75818c;font-size:10px;font-weight:400}.lookup,.quiet,.primary{min-height:31px;padding:5px 11px;border:1px solid #cbd5df;border-radius:5px;background:#f8fafc;color:#344252;font:inherit;font-weight:700;white-space:nowrap;cursor:pointer}.lookup:hover,.quiet:hover{background:#eef3f6}.primary{border-color:#11796f;background:#11796f;color:#fff}.primary:hover{background:#0e675f}.check-groups{display:flex;flex-wrap:wrap;gap:12px;margin-top:14px}.check-groups fieldset{display:flex;flex-wrap:wrap;align-items:center;gap:8px 14px;min-width:280px;margin:0;padding:7px 10px 9px;border:1px solid #d9e1e8;border-radius:6px}.check-groups legend{padding:0 5px;color:#596773;font-weight:700}.check-groups label{display:flex;align-items:center;gap:4px;white-space:nowrap}.query-row{justify-content:flex-start;margin-top:13px}.query-row span{color:#62717d}.query-row .error{color:#b42318;font-weight:700}.report-head{margin-bottom:10px}.report-head h2{margin:0 0 3px;font-size:15px}.report-head strong{color:#52616d}.empty{padding:24px;text-align:center;color:#77838e}.table-scroll{max-width:100%;overflow:auto;border:1px solid #e0e6eb;border-radius:6px}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:11px}th,td{padding:7px 9px;border-bottom:1px solid #e7ebef;text-align:left}th{position:sticky;top:0;z-index:1;background:#eaf0f3;color:#394955;font-weight:750}th small{display:block;margin-top:2px;color:#687681;font-size:10px;font-weight:500}td.number{text-align:right;font-variant-numeric:tabular-nums}tbody tr:nth-child(even){background:#fafbfc}tbody tr.subtotal{background:#fff6cd;font-weight:700}tbody tr.grand{background:#d8f1dc;font-weight:800}.overlay{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:16px;background:#13202b73}.dialog{box-sizing:border-box;display:flex;width:min(560px,100%);max-height:min(700px,90vh);flex-direction:column;gap:12px;padding:16px;border:1px solid #d7dee8;border-radius:9px;background:#fff;box-shadow:0 18px 55px #11182733}.dialog header{flex-shrink:0}.dialog header h2{margin:2px 0 0;font-size:17px}.options{min-height:0;overflow:auto;border:1px solid #e4e9ee;border-radius:5px}.option{display:flex;align-items:center;gap:9px;padding:9px 10px;border-bottom:1px solid #edf0f3;cursor:pointer}.option:last-child{border-bottom:0}.option input{accent-color:#0f766e}.option span{display:flex;flex-direction:column;gap:2px}.option small{color:#72808b}.dialog footer{flex-shrink:0;padding-top:4px;color:#64717c}.dialog footer .primary{margin-left:auto}@media(max-width:850px){.filters{grid-template-columns:repeat(2,minmax(180px,1fr))}}@media(max-width:560px){.page-head{align-items:flex-start}.filters{grid-template-columns:1fr}.query-row{align-items:flex-start;flex-direction:column}.check-groups fieldset{min-width:0;width:100%}}
</style>
