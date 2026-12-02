<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type WorkOrderStatus = 0 | 1 | 2 | 3 | 4
type WorkOrder = {
  woNo: string
  woType: 0 | 1
  issueState: number
  description: string
  creator: string
  createDate: string
}
type WorkOrderDetail = {
  woNo: string
  woItemNo: number
  accNo: string
  pmAccSopNo: string
  pmSopNo: string
  pmSerialNo: number | null
  serialNo: string
  pmEstDateTime: string
  woStatus: WorkOrderStatus
  releaseDate: string
  finishedDate: string
  executor: string
  executeDesc: string
}
type MaintenancePlanLog = {
  serialNo: string
  woNo: string
  woItemNo: number
  executeState: number
  woReleaseDate: string
}
type FixtureState = { version: 1; orders: WorkOrder[]; details: WorkOrderDetail[]; planLogs: MaintenancePlanLog[] }
type Filters = { woNos: string[]; creators: string[]; woType: 'all' | '0' | '1'; fromDate: string; toDate: string }
type SopItem = { itemNo: string; itemName: string; quantity: number; tools: string[]; substitutions: string[] }
type SopRecord = { sopNo: string; name: string; estimatedHours: number; filePath: string; items: SopItem[] }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo.trim()))
const storageKey = 'ymes.dev.pm.acc-wo-release.v1'
const statusOptions: Array<{ value: WorkOrderStatus; label: string }> = [
  { value: 0, label: 'Waiting Approve' },
  { value: 1, label: 'Prepare Materials' },
  { value: 2, label: 'Released' },
  { value: 3, label: 'Finished' },
  { value: 4, label: 'Phase Out' },
]

const sopRecords: SopRecord[] = [
  {
    sopNo: 'ACC-SOP-CLEAN-01', name: '配件例行清潔', estimatedHours: 1.5, filePath: 'DEV/SOP/ACC-SOP-CLEAN-01.pdf',
    items: [
      { itemNo: 'ACC-MI-001', itemName: '外觀與接點清潔', quantity: 1, tools: ['無塵布 × 2'], substitutions: ['無塵布替代品 × 1'] },
      { itemNo: 'ACC-MI-014', itemName: '安裝後功能確認', quantity: 1, tools: ['數位電表 × 1'], substitutions: [] },
    ],
  },
  {
    sopNo: 'ACC-SOP-CHECK-02', name: '配件定期檢查', estimatedHours: 0.75, filePath: 'DEV/SOP/ACC-SOP-CHECK-02.pdf',
    items: [{ itemNo: 'ACC-MI-006', itemName: '運轉及耗損檢查', quantity: 1, tools: ['游標卡尺 × 1'], substitutions: [] }],
  },
]

function seedState(): FixtureState {
  const orders: WorkOrder[] = [
    { woNo: 'ACCWO-260012', woType: 0, issueState: 2, description: 'CNC 主軸配件定期保養', creator: 'E1048', createDate: '2026-11-24 09:12:00' },
    { woNo: 'ACCWO-260019', woType: 1, issueState: 2, description: '真空泵異音處理需求', creator: 'E2205', createDate: '2026-11-28 15:40:00' },
    { woNo: 'ACCWO-260008', woType: 0, issueState: 1, description: '尚未核准的配件保養', creator: 'E1048', createDate: '2026-11-18 10:05:00' },
    { woNo: 'ACCWO-260004', woType: 0, issueState: 2, description: '已完成的配件保養', creator: 'E1081', createDate: '2026-11-10 11:30:00' },
  ]
  const details: WorkOrderDetail[] = [
    { woNo: 'ACCWO-260012', woItemNo: 10, accNo: 'ACC-SPINDLE-02', pmAccSopNo: 'ACCSOP-CNC-01', pmSopNo: 'ACC-SOP-CLEAN-01', pmSerialNo: 1, serialNo: 'APLOG-260120', pmEstDateTime: '2026-12-05 08:00:00', woStatus: 1, releaseDate: '', finishedDate: '', executor: '', executeDesc: '' },
    { woNo: 'ACCWO-260012', woItemNo: 20, accNo: 'ACC-CHILLER-01', pmAccSopNo: 'ACCSOP-CHILL-02', pmSopNo: 'ACC-SOP-CHECK-02', pmSerialNo: 2, serialNo: 'APLOG-260121', pmEstDateTime: '2026-12-06 13:00:00', woStatus: 0, releaseDate: '', finishedDate: '', executor: '', executeDesc: '' },
    { woNo: 'ACCWO-260019', woItemNo: 10, accNo: 'ACC-VAC-07', pmAccSopNo: '', pmSopNo: 'ACC-SOP-CHECK-02', pmSerialNo: null, serialNo: '', pmEstDateTime: '2026-11-29 16:00:00', woStatus: 1, releaseDate: '', finishedDate: '', executor: '', executeDesc: '' },
    { woNo: 'ACCWO-260004', woItemNo: 10, accNo: 'ACC-OVEN-05', pmAccSopNo: 'ACCSOP-OVEN-01', pmSopNo: 'ACC-SOP-CLEAN-01', pmSerialNo: 1, serialNo: 'APLOG-260040', pmEstDateTime: '2026-11-10 12:00:00', woStatus: 3, releaseDate: '2026-11-10 12:02:00', finishedDate: '2026-11-11 15:20:00', executor: 'E0902', executeDesc: 'DEV 範例已完成' },
  ]
  const planLogs: MaintenancePlanLog[] = [
    { serialNo: 'APLOG-260120', woNo: 'ACCWO-260012', woItemNo: 10, executeState: 2, woReleaseDate: '' },
    { serialNo: 'APLOG-260121', woNo: 'ACCWO-260012', woItemNo: 20, executeState: 2, woReleaseDate: '' },
    { serialNo: 'APLOG-260040', woNo: 'ACCWO-260004', woItemNo: 10, executeState: 3, woReleaseDate: '2026-11-10 12:02:00' },
  ]
  return { version: 1, orders, details, planLogs }
}

let storageSnapshot: string | null = null
let storageReadable = true
function loadState(): FixtureState {
  try {
    const raw = window.localStorage.getItem(storageKey)
    storageSnapshot = raw; storageReadable = true
    const saved = JSON.parse(raw ?? 'null') as FixtureState | null
    if (saved?.version === 1 && Array.isArray(saved.orders) && Array.isArray(saved.details) && Array.isArray(saved.planLogs)) return saved
    if (raw !== null) storageReadable = false
  } catch { storageReadable = false }
  return seedState()
}

function dateOnly(value: string) { return (value ?? '').slice(0, 10) }
function nowText() { return new Date().toLocaleString('sv-SE') }
function clone<T>(value: T): T { return JSON.parse(JSON.stringify(value)) as T }

const state = ref<FixtureState>(dev.value ? loadState() : seedState())
const filters = reactive<Filters>({ woNos: [], creators: [], woType: 'all', fromDate: '', toDate: '' })
const applied = ref<Filters>(clone(filters))
const queryValid = ref(true)
const queryDirty = computed(() => JSON.stringify(filters) !== JSON.stringify(applied.value))
const statusFilter = reactive<Record<WorkOrderStatus, boolean>>({ 0: true, 1: true, 2: true, 3: true, 4: true })
const selectedWoNo = ref('')
const focusedItemNo = ref<number | null>(null)
const selectedItemNos = ref<number[]>([])
const statusMessage = ref('')
const messageKind = ref<'success' | 'error'>('success')
const sopOpen = ref(false)
const sopForView = ref('')

const activeOrder = computed(() => resultOrders.value.find((row) => row.woNo === selectedWoNo.value) ?? null)
const creators = computed(() => Array.from(new Set(state.value.orders.map((row) => row.creator))).sort())
const resultOrders = computed(() => {
  if (!dev.value || queryDirty.value || !queryValid.value) return []
  const query = applied.value
  const orderNosWithPending = new Set(state.value.details.filter((row) => row.woStatus === 1).map((row) => row.woNo))
  return state.value.orders.filter((row) => row.issueState === 2 && orderNosWithPending.has(row.woNo)
    && (query.woType === 'all' || row.woType === Number(query.woType))
    && (!query.woNos.length || query.woNos.includes(row.woNo))
    && (!query.creators.length || query.creators.includes(row.creator))
    && (!query.fromDate || dateOnly(row.createDate) >= query.fromDate)
    && (!query.toDate || dateOnly(row.createDate) <= query.toDate))
    .sort((a, b) => a.woNo.localeCompare(b.woNo))
})
const detailRows = computed(() => {
  const allowed = statusOptions.filter((row) => statusFilter[row.value]).map((row) => row.value)
  return state.value.details.filter((row) => row.woNo === activeOrder.value?.woNo && allowed.includes(row.woStatus))
    .sort((a, b) => a.woItemNo - b.woItemNo)
})
const selectedDetails = computed(() => detailRows.value.filter((row) => selectedItemNos.value.includes(row.woItemNo)))
const pendingDetails = computed(() => activeOrder.value
  ? state.value.details.filter((row) => row.woNo === activeOrder.value?.woNo && row.woStatus === 1)
  : [])
const sopRecord = computed(() => sopRecords.find((row) => row.sopNo === sopForView.value) ?? null)
const planLogRows = computed(() => state.value.planLogs.filter((row) => row.woNo === activeOrder.value?.woNo))

function toast(text: string, kind: 'success' | 'error' = 'success') {
  statusMessage.value = text
  messageKind.value = kind
}
function typeName(value: number) { return value === 0 ? 'PM Order' : 'REQ Order' }
function statusName(value: number) { return statusOptions.find((row) => row.value === value)?.label ?? `Status ${value}` }

function runQuery() {
  if (!dev.value || sopOpen.value) return
  if (filters.fromDate && filters.toDate && filters.fromDate > filters.toDate) {
    queryValid.value = false; selectedWoNo.value = ''; focusedItemNo.value = null; selectedItemNos.value = []
    return toast('Create Date 起日不可晚於迄日。', 'error')
  }
  queryValid.value = true
  applied.value = clone(filters)
  if (!resultOrders.value.some((row) => row.woNo === selectedWoNo.value)) selectedWoNo.value = resultOrders.value[0]?.woNo ?? ''
  const first = detailRows.value[0]
  focusedItemNo.value = first?.woItemNo ?? null
  selectedItemNos.value = []
  toast(resultOrders.value.length ? `查到 ${resultOrders.value.length} 張符合條件的工單。` : '沒有符合條件且含待料明細的已生效工單。')
}

function selectOrder(woNo: string) {
  if (!dev.value || sopOpen.value || queryDirty.value || !resultOrders.value.some(row => row.woNo === woNo)) return
  selectedWoNo.value = woNo
  focusedItemNo.value = detailRows.value[0]?.woItemNo ?? null
  selectedItemNos.value = []
}

function focusDetail(row: WorkOrderDetail) {
  if (!dev.value || sopOpen.value || !detailRows.value.includes(row)) return
  focusedItemNo.value = row.woItemNo
}

function toggleDetail(row: WorkOrderDetail, checked: boolean) {
  if (!dev.value || sopOpen.value || !detailRows.value.includes(row)) return
  focusedItemNo.value = row.woItemNo
  selectedItemNos.value = checked
    ? Array.from(new Set([...selectedItemNos.value, row.woItemNo]))
    : selectedItemNos.value.filter((itemNo) => itemNo !== row.woItemNo)
}

function updateStatusFilter(value: WorkOrderStatus, event: Event) {
  if (!dev.value || sopOpen.value) return
  statusFilter[value] = (event.target as HTMLInputElement).checked
  const visible = detailRows.value
  if (!visible.some((row) => row.woItemNo === focusedItemNo.value)) focusedItemNo.value = visible[0]?.woItemNo ?? null
  selectedItemNos.value = selectedItemNos.value.filter((itemNo) => visible.some((row) => row.woItemNo === itemNo))
}

function releaseRows(rows: WorkOrderDetail[]) {
  if (!dev.value || sopOpen.value || queryDirty.value) return
  const order = activeOrder.value
  if (!order) return toast('請先選取工單主檔。', 'error')
  if (!rows.length) return toast('沒有可下線的明細。', 'error')
  if (rows.some((row) => row.woStatus !== 1)) return toast('下線明細必須全部為 Prepare Materials（WOStatus=1）。', 'error')
  if (state.value.orders.filter(row => row.woNo === order.woNo).length !== 1 || rows.some(row => row.woNo !== order.woNo || !state.value.details.includes(row) || state.value.details.filter(item => item.woNo === row.woNo && item.woItemNo === row.woItemNo).length !== 1) || new Set(rows.map(row => row.woItemNo)).size !== rows.length) return toast('DEV 工單或明細識別不唯一，請重新整理資料。', 'error')
  if (order.woType === 0 && rows.some((row) => {
    const matches = state.value.planLogs.filter(log => log.serialNo === row.serialNo)
    return !row.serialNo || matches.length !== 1 || matches[0].woNo !== order.woNo || matches[0].woItemNo !== row.woItemNo
  })) {
    return toast('PM Order 的 Plan Log 缺失或不唯一，模擬下線失敗。', 'error')
  }

  const releasedAt = nowText()
  const itemNos = new Set(rows.map((row) => row.woItemNo))
  const next = clone(state.value)
  next.details = next.details.map((row) => row.woNo === order.woNo && itemNos.has(row.woItemNo)
    ? { ...row, woStatus: 2, releaseDate: releasedAt }
    : row)
  if (order.woType === 0) {
    const releasedSerials = new Set(rows.map((row) => row.serialNo).filter(Boolean))
    next.planLogs = next.planLogs.map((row) => releasedSerials.has(row.serialNo)
      ? { ...row, executeState: 3, woReleaseDate: releasedAt }
      : row)
  }

  try {
    if (!storageReadable || window.localStorage.getItem(storageKey) !== storageSnapshot) return toast('DEV 資料已變更或無法讀取，請重新整理。', 'error')
    const nextRaw = JSON.stringify(next)
    window.localStorage.setItem(storageKey, nextRaw)
    storageSnapshot = nextRaw
  } catch {
    return toast('DEV 資料無法保存，工單沒有完成下線。', 'error')
  }

  state.value = next
  selectedItemNos.value = []
  if (!resultOrders.value.some(row => row.woNo === selectedWoNo.value)) { selectedWoNo.value = ''; focusedItemNo.value = null }
  else if (!detailRows.value.some(row => row.woItemNo === focusedItemNo.value)) focusedItemNo.value = detailRows.value[0]?.woItemNo ?? null
  toast(`已下線 ${rows.length} 筆明細（DEV）${order.woType === 0 ? '；PM 計畫記錄模擬設為 ExecuteState=3' : '；REQ Order 不更新 PM 計畫記錄'}`)
}

function releaseSelected() {
  if (!dev.value || sopOpen.value || queryDirty.value) return
  const order = activeOrder.value
  if (!order) return toast('請先選取工單主檔。', 'error')
  const focused = detailRows.value.find((row) => row.woItemNo === focusedItemNo.value)
  if (!focused) return toast('請先選取工單明細。', 'error')
  if (focused.woStatus >= 2) return toast('此工單明細已下線。', 'error')
  const rows = selectedDetails.value.some(row => row.woItemNo === focused.woItemNo) ? selectedDetails.value : [...selectedDetails.value, focused]
  releaseRows(rows)
}

function releaseAll() {
  if (!dev.value || sopOpen.value || queryDirty.value) return
  if (!activeOrder.value) return toast('請先選取工單主檔。', 'error')
  releaseRows(pendingDetails.value)
}

function openSop() {
  if (!dev.value || sopOpen.value || queryDirty.value) return
  const row = detailRows.value.find((item) => item.woItemNo === focusedItemNo.value)
  if (!row) return toast('請先選取工單明細。', 'error')
  sopForView.value = row.pmSopNo
  sopOpen.value = true
}

watch(filters, () => {
  selectedWoNo.value = ''; focusedItemNo.value = null; selectedItemNos.value = []
  if (queryDirty.value) toast('查詢條件已變更，請重新查詢。')
}, { deep: true, flush: 'sync' })

watch(() => [props.developmentPreview, props.currentUserNo] as const, () => {
  sopOpen.value = false; sopForView.value = ''
  selectedWoNo.value = ''; focusedItemNo.value = null; selectedItemNos.value = []
  Object.assign(filters, { woNos: [], creators: [], woType: 'all', fromDate: '', toDate: '' })
  applied.value = clone(filters); queryValid.value = true
  Object.assign(statusFilter, { 0: true, 1: true, 2: true, 3: true, 4: true })
  statusMessage.value = ''; messageKind.value = 'success'
  state.value = dev.value ? loadState() : seedState()
  if (dev.value) runQuery()
}, { flush: 'sync' })

if (resultOrders.value.length) {
  selectedWoNo.value = resultOrders.value[0].woNo
  focusedItemNo.value = detailRows.value[0]?.woItemNo ?? null
}
</script>

<template>
  <main v-if="dev" class="pm-acc-release-page" aria-label="PM_ACC 保養工單下線 DEV 預覽">
    <div :inert="sopOpen">
    <header class="page-heading">
      <div><p class="eyebrow">PM ACC WO RELEASE / PM099</p><h1>配件保養工單下線</h1><p class="subtitle">THEIL 專屬 DEV 預覽；使用本機假資料模擬下線流程。</p></div>
      <button type="button" class="button secondary" @click="emit('close')">Close (X)</button>
    </header>

    <section class="query-panel">
      <div class="query-title"><div><p class="eyebrow">QUERY</p><h2>工單條件</h2></div><span>只查 IssueState=2 且至少有一筆 WOStatus=1 的工單</span></div>
      <div class="query-grid">
        <label>PMWONo<select v-model="filters.woNos" multiple size="3"><option v-for="row in state.orders" :key="row.woNo" :value="row.woNo">{{ row.woNo }}</option></select></label>
        <label>Creator<select v-model="filters.creators" multiple size="3"><option v-for="creator in creators" :key="creator" :value="creator">{{ creator }}</option></select></label>
        <fieldset class="type-filter"><legend>工單型態</legend><label><input v-model="filters.woType" type="radio" value="all">全部</label><label><input v-model="filters.woType" type="radio" value="0">PM Order</label><label><input v-model="filters.woType" type="radio" value="1">REQ Order</label></fieldset>
        <label>Create Date From<input v-model="filters.fromDate" type="date"></label>
        <label>Create Date To<input v-model="filters.toDate" type="date"></label>
        <button type="button" class="button primary" @click="runQuery">Query</button>
      </div>
    </section>

    <section class="data-panel">
      <header class="panel-heading"><div><p class="eyebrow">WORK ORDER</p><h2>工單主檔 <small>{{ resultOrders.length }} 張</small></h2></div><span class="readonly-badge">THEIL.wsPM.LoadPMACCWoBasis</span></header>
      <div class="table-scroll basis-scroll"><table><thead><tr><th></th><th>WONo</th><th>WOType</th><th>Description</th><th>Creator</th><th>CreateDate</th><th>IssueState</th></tr></thead><tbody>
        <tr v-for="row in resultOrders" :key="row.woNo" :class="{ active: selectedWoNo === row.woNo }" @click="selectOrder(row.woNo)"><td><input type="radio" name="acc-release-order" :checked="selectedWoNo === row.woNo" :aria-label="`選取工單 ${row.woNo}`" @click.stop="selectOrder(row.woNo)"></td><td><strong>{{ row.woNo }}</strong></td><td>{{ typeName(row.woType) }}</td><td>{{ row.description || '—' }}</td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td><td>{{ row.issueState }}</td></tr>
        <tr v-if="!resultOrders.length"><td colspan="7" class="empty">沒有符合條件且含待料明細的已生效工單。</td></tr>
      </tbody></table></div>
    </section>

    <section class="data-panel detail-panel">
      <header class="panel-heading detail-heading"><div><p class="eyebrow">WORK ORDER ITEMS</p><h2>{{ activeOrder?.woNo ?? '請先選取工單' }} <small>配件下線明細</small></h2></div><div class="status-filters"><label v-for="option in statusOptions" :key="option.value"><input type="checkbox" :checked="statusFilter[option.value]" @change="updateStatusFilter(option.value, $event)">{{ option.label }}</label></div></header>
      <div class="detail-actions"><span>Release 下線選取及目前焦點明細；Release All 下線此工單全部 WOStatus=1 明細。</span><div><button type="button" class="button secondary" :disabled="!focusedItemNo" @click="openSop">Show Detail</button><button type="button" class="button primary" :disabled="!focusedItemNo" @click="releaseSelected">Release</button><button type="button" class="button primary" :disabled="!activeOrder || !pendingDetails.length" @click="releaseAll">Release All</button></div></div>
      <div class="table-scroll detail-scroll"><table class="details-table"><thead><tr><th>選取</th><th>WOItemNo</th><th>AccNo</th><th>PMSOPNo</th><th>PMEstDateTime</th><th>WOStatus</th><th>PMACCSOPNo</th><th>PMSerialNo</th><th>ReleaseDate</th><th>FinishedDate</th><th>Executor</th><th>ExecuteDesc</th></tr></thead><tbody>
        <tr v-for="row in detailRows" :key="row.woItemNo" :class="{ selected: selectedItemNos.includes(row.woItemNo), focused: focusedItemNo === row.woItemNo }" @click="focusDetail(row)"><td @click.stop><input type="checkbox" :checked="selectedItemNos.includes(row.woItemNo)" :aria-label="`選取明細 ${row.woItemNo}`" @change="toggleDetail(row, ($event.target as HTMLInputElement).checked)"></td><td>{{ row.woItemNo }}</td><td><strong>{{ row.accNo }}</strong></td><td>{{ row.pmSopNo || '—' }}</td><td>{{ row.pmEstDateTime }}</td><td><span class="status-pill" :class="`status-${row.woStatus}`">{{ statusName(row.woStatus) }}</span></td><td>{{ row.pmAccSopNo || '—' }}</td><td>{{ row.pmSerialNo ?? '—' }}</td><td>{{ row.releaseDate || '—' }}</td><td>{{ row.finishedDate || '—' }}</td><td>{{ row.executor || '—' }}</td><td>{{ row.executeDesc || '—' }}</td></tr>
        <tr v-if="!detailRows.length"><td colspan="12" class="empty">沒有符合狀態篩選的明細。</td></tr>
      </tbody></table></div>
      <p class="source-note">Remove 按鈕在原 Designer 中為隱藏；下線僅處理 WOStatus=1。配件版 Core 不更新設備狀態、SincePMQty、SincePMTimes 或 LastPMDate。</p>
      <div class="plan-log"><strong>PM Plan Log（DEV）</strong><span v-for="row in planLogRows" :key="row.serialNo">{{ row.serialNo }}｜ExecuteState={{ row.executeState }}｜WOReleaseDate={{ row.woReleaseDate || '—' }}</span><span v-if="!planLogRows.length">此工單沒有 PM Plan Log</span></div>
    </section>

    <p v-if="statusMessage" class="toast" :class="messageKind" role="status">{{ statusMessage }}</p>
    <footer class="page-footer"><span>DEV localStorage：{{ storageKey }}</span><span>不連正式 API；實際只更新假資料。</span></footer>
    </div>

    <div v-if="sopOpen" class="modal-backdrop" @click.self="sopOpen = false"><section class="dialog" role="dialog" aria-modal="true" aria-labelledby="sop-title">
      <header><div><p class="eyebrow">SOP DETAIL / READ ONLY</p><h2 id="sop-title">{{ sopRecord?.sopNo ?? sopForView }}｜{{ sopRecord?.name ?? 'SOP 資料' }}</h2></div><button type="button" class="button secondary" @click="sopOpen = false">Close</button></header>
      <dl class="sop-basis"><div><dt>PM SOP No</dt><dd>{{ sopRecord?.sopNo ?? sopForView }}</dd></div><div><dt>PM SOP Name</dt><dd>{{ sopRecord?.name ?? 'DEV 範例沒有此 SOP 名稱' }}</dd></div><div><dt>Est Done Time</dt><dd>{{ sopRecord ? `${sopRecord.estimatedHours} 小時` : '—' }}</dd></div><div><dt>SOP File Path</dt><dd>{{ sopRecord?.filePath ?? '—' }}</dd></div></dl>
      <div class="sop-sections"><section><h3>Maintenance Items</h3><table><thead><tr><th>PM Item</th><th>名稱</th><th>數量</th></tr></thead><tbody><tr v-for="item in sopRecord?.items ?? []" :key="item.itemNo"><td>{{ item.itemNo }}</td><td>{{ item.itemName }}</td><td>{{ item.quantity }}</td></tr><tr v-if="!sopRecord?.items.length"><td colspan="3" class="empty">沒有 DEV SOP 項目。</td></tr></tbody></table></section>
        <section><h3>Tools / Substitutions</h3><article v-for="item in sopRecord?.items ?? []" :key="item.itemNo"><strong>{{ item.itemNo }}｜{{ item.itemName }}</strong><span>Tools：{{ item.tools.length ? item.tools.join('、') : '無' }}</span><span>Substitutions：{{ item.substitutions.length ? item.substitutions.join('、') : '無' }}</span></article><p class="source-note">僅顯示 DEV 範例；SOP 檔案路徑不會連到公司檔案伺服器。</p></section></div>
    </section></div>
  </main>
  <section v-else class="office-pending-page" aria-label="PM_ACC 保養工單下線"><p role="status">正式環境尚未開放此功能。</p><button type="button" class="button" @click="emit('close')">Close (X)</button></section>
</template>

<style scoped>
.pm-acc-release-page { height: 100%; min-height: 0; overflow: auto; box-sizing: border-box; padding: 16px; display: flex; flex-direction: column; gap: 10px; color: #28271f; background: #f5f3ec; font: 13px/1.4 Arial, "Microsoft JhengHei", sans-serif; }
.page-heading, .panel-heading, .detail-actions, .query-title { display: flex; align-items: center; justify-content: space-between; gap: 12px; }.page-heading h1 { margin: 2px 0; font-size: 22px; }.subtitle { margin: 0; color: #706e64; }.eyebrow { margin: 0; color: #8a877b; font-size: 10px; font-weight: 700; letter-spacing: .13em; }
.button { min-height: 29px; padding: 5px 11px; border: 1px solid #b7b3a7; border-radius: 4px; background: #fff; color: #37362f; font: inherit; cursor: pointer; }.button:disabled { opacity: .45; cursor: not-allowed; }.button.primary { border-color: #3b5f51; background: #3b5f51; color: #fff; }.button.secondary { background: #efeee8; }
.query-panel, .data-panel { border: 1px solid #dfddd4; border-radius: 6px; background: #fff; }.query-panel { padding: 12px; }.query-title h2, .panel-heading h2 { margin: 2px 0 0; font-size: 15px; }.query-title > span { color: #777469; font-size: 10px; }.query-grid { display: grid; grid-template-columns: minmax(150px, 1.2fr) minmax(120px, .8fr) minmax(250px, 1.4fr) minmax(125px, .8fr) minmax(125px, .8fr) auto; gap: 8px; align-items: end; margin-top: 10px; }.query-grid > label { display: grid; gap: 4px; color: #68665d; font-size: 10px; }.query-grid input:not([type=radio]), .query-grid select { box-sizing: border-box; width: 100%; min-height: 29px; padding: 4px 6px; border: 1px solid #d8d5ca; border-radius: 3px; font: inherit; }.query-grid select[multiple] { height: auto; min-height: 70px; padding: 3px; }.type-filter { display: flex; flex-wrap: wrap; gap: 8px; min-height: 29px; align-items: center; margin: 0; padding: 2px 7px; border: 1px solid #e0ddd3; border-radius: 3px; color: #68665d; }.type-filter legend, .type-filter label { font-size: 10px; white-space: nowrap; }
.data-panel { overflow: hidden; }.panel-heading { min-height: 40px; padding: 8px 11px; border-bottom: 1px solid #ebe9e2; }.panel-heading h2 small { margin-left: 6px; color: #858277; font-size: 10px; font-weight: 400; }.readonly-badge { padding: 3px 8px; border-radius: 12px; background: #eef3ef; color: #496451; font-size: 10px; }.table-scroll { overflow: auto; } .basis-scroll { max-height: 170px; }.detail-scroll { max-height: 280px; }table { width: 100%; border-collapse: collapse; white-space: nowrap; font-size: 10px; }th { position: sticky; top: 0; z-index: 1; background: #f1f0eb; color: #69675e; text-align: left; font-weight: 600; }th, td { padding: 6px 7px; border-bottom: 1px solid #efeee9; }tbody tr { cursor: pointer; }tbody tr:hover { background: #f7f8f3; }tr.active { background: #edf3ed; }td strong { font-weight: 600; }.empty { padding: 16px; color: #89867a; text-align: center; cursor: default; }
.detail-panel { flex: 1; min-height: 180px; }.detail-heading { align-items: flex-start; }.status-filters { display: flex; flex-wrap: wrap; gap: 6px; justify-content: flex-end; }.status-filters label { display: inline-flex; align-items: center; gap: 3px; color: #6c6a61; font-size: 9px; white-space: nowrap; }.detail-actions { padding: 7px 10px; border-bottom: 1px solid #ebe9e2; }.detail-actions > span { color: #777469; font-size: 10px; }.detail-actions > div { display: flex; flex-wrap: wrap; gap: 5px; }.details-table .focused { outline: 1px solid #a5bba9; outline-offset: -1px; }.details-table .selected { background: #eef3ed; }.status-pill { display: inline-block; min-width: 48px; padding: 2px 6px; border-radius: 10px; text-align: center; }.status-0 { background: #faf0da; color: #8a651e; }.status-1 { background: #e9f1e9; color: #496451; }.status-2 { background: #e7eef6; color: #42637f; }.status-3 { background: #ece9f4; color: #69577f; }.status-4 { background: #f4e8e7; color: #8a5550; }.source-note { margin: 0; padding: 6px 10px; color: #7b786e; font-size: 9px; background: #faf9f6; }.plan-log { display: flex; flex-wrap: wrap; gap: 6px 14px; padding: 7px 10px; color: #6d6a60; font-size: 9px; }.plan-log strong { color: #39382f; }
.toast { position: sticky; bottom: 4px; align-self: flex-end; max-width: min(560px, 100%); margin: 0; padding: 7px 11px; border: 1px solid #d6dfd5; border-radius: 5px; background: #f0f5ef; color: #47614a; box-shadow: 0 3px 10px #00000010; }.toast.error { border-color: #ead0cc; background: #fff2ef; color: #904d42; }.page-footer { display: flex; justify-content: space-between; gap: 10px; color: #89867a; font-size: 9px; }
.modal-backdrop { position: fixed; inset: 0; z-index: 50; display: grid; place-items: center; padding: 16px; background: #24231f88; }.dialog { width: min(850px, 100%); max-height: 88vh; overflow: auto; padding: 15px; border-radius: 7px; background: #fff; box-shadow: 0 16px 55px #0004; }.dialog > header { display: flex; align-items: flex-start; justify-content: space-between; gap: 12px; }.dialog h2 { margin: 4px 0 10px; font-size: 17px; }.sop-basis { display: grid; grid-template-columns: 1fr 1fr; gap: 8px; margin: 0 0 12px; }.sop-basis div { padding: 8px; border: 1px solid #e7e4db; border-radius: 4px; }.sop-basis dt { color: #777469; font-size: 9px; }.sop-basis dd { margin: 3px 0 0; }.sop-sections { display: grid; grid-template-columns: 1fr 1fr; gap: 12px; }.sop-sections h3 { margin: 5px 0; font-size: 13px; }.sop-sections article { display: grid; gap: 3px; padding: 8px; border-bottom: 1px solid #efeee9; font-size: 10px; }.sop-sections article span { color: #777469; }.office-pending-page { padding: 12px; min-height: 0; box-sizing: border-box; background: #f7f5ee; color: #26251f; font: inherit; }.office-pending-page p { margin: 0 0 10px; color: #777366; }
@media (max-width: 1050px) { .query-grid { grid-template-columns: repeat(3, minmax(120px, 1fr)); }.detail-heading { flex-direction: column; }.status-filters { justify-content: flex-start; } }
@media (max-width: 650px) { .pm-acc-release-page { padding: 9px; }.query-grid { grid-template-columns: 1fr 1fr; }.query-title, .detail-actions { align-items: flex-start; flex-direction: column; }.page-footer { flex-direction: column; }.sop-basis, .sop-sections { grid-template-columns: 1fr; } }
</style>
