<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type OrderType = 0 | 1
type WorkOrder = { woNo: string; woType: OrderType; issueState: number; description: string; creator: string; createDate: string }
type WorkOrderDetail = { woNo: string; woItemNo: number; accNo: string; pmAccSopNo: string; pmSopNo: string; pmSerialNo: number | null; serialNo: string; pmEstDateTime: string; releaseDate: string; finishedDate: string; woStatus: number; executor: string; executeDesc: string }
type PlanLog = { serialNo: string; woNo: string; woItemNo: number; executeState: number; woFinishedDate: string }
type FixtureState = { version: 1; orders: WorkOrder[]; details: WorkOrderDetail[]; planLogs: PlanLog[]; historyOrders: WorkOrder[]; historyDetails: WorkOrderDetail[] }
type Query = { woNos: string[]; creators: string[]; from: string; to: string; type: 'all' | '0' | '1' }
type SopInfo = { name: string; steps: string[]; tools: string[] }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo.trim()))
const storageKey = 'ymes.dev.pm.acc-wo-finish.v1'
const sopInfo: Record<string, SopInfo> = {
  'ACC-SOP-CLEAN-01': { name: '配件例行清潔', steps: ['核對配件編號及外觀', '依保養要求清潔接點與表面', '完成後記錄檢查結果'], tools: ['無塵布', '防靜電手環'] },
  'ACC-SOP-CHECK-02': { name: '配件定期檢查', steps: ['確認固定與連接狀況', '量測運轉與耗損項目', '記錄數值並確認復歸'], tools: ['數位電表', '游標卡尺'] },
  'ACC-SOP-REPAIR-03': { name: '配件異常處理', steps: ['確認異常現象', '檢查接點與耗損部位', '試運轉並記錄處理結果'], tools: ['數位電表'] },
}

function seedState(): FixtureState {
  return {
    version: 1,
    orders: [
      { woNo: 'EW26120008', woType: 0, issueState: 2, description: 'CNC 主軸配件保養', creator: 'E1048', createDate: '2026-12-01 08:25:00' },
      { woNo: 'EW26120010', woType: 1, issueState: 2, description: '真空泵異音確認', creator: 'E2205', createDate: '2026-12-02 10:40:00' },
      { woNo: 'EW26120012', woType: 0, issueState: 2, description: '冷卻機配件保養', creator: 'E1048', createDate: '2026-12-02 14:15:00' },
    ],
    details: [
      { woNo: 'EW26120008', woItemNo: 1, accNo: 'ACC-SPINDLE-02', pmAccSopNo: 'ACCSOP-CNC-01', pmSopNo: 'ACC-SOP-CLEAN-01', pmSerialNo: 1, serialNo: 'AP-260208', pmEstDateTime: '2026-12-01 08:00:00', releaseDate: '2026-12-01 08:30:00', finishedDate: '', woStatus: 2, executor: '', executeDesc: '' },
      { woNo: 'EW26120008', woItemNo: 2, accNo: 'ACC-CHILLER-01', pmAccSopNo: 'ACCSOP-CHILL-02', pmSopNo: 'ACC-SOP-CHECK-02', pmSerialNo: 2, serialNo: 'AP-260209', pmEstDateTime: '2026-12-01 10:00:00', releaseDate: '2026-12-01 10:15:00', finishedDate: '', woStatus: 2, executor: '', executeDesc: '' },
      { woNo: 'EW26120010', woItemNo: 1, accNo: 'ACC-VAC-07', pmAccSopNo: '', pmSopNo: 'ACC-SOP-REPAIR-03', pmSerialNo: null, serialNo: '', pmEstDateTime: '2026-12-02 09:00:00', releaseDate: '2026-12-02 10:45:00', finishedDate: '', woStatus: 2, executor: '', executeDesc: '' },
      { woNo: 'EW26120012', woItemNo: 1, accNo: 'ACC-OVEN-05', pmAccSopNo: 'ACCSOP-OVEN-01', pmSopNo: 'ACC-SOP-CLEAN-01', pmSerialNo: 1, serialNo: 'AP-260212', pmEstDateTime: '2026-12-02 12:00:00', releaseDate: '2026-12-02 14:30:00', finishedDate: '', woStatus: 2, executor: '', executeDesc: '' },
      { woNo: 'EW26120012', woItemNo: 2, accNo: 'ACC-CHILLER-01', pmAccSopNo: 'ACCSOP-CHILL-02', pmSopNo: 'ACC-SOP-CHECK-02', pmSerialNo: 2, serialNo: 'AP-260213', pmEstDateTime: '2026-12-03 08:00:00', releaseDate: '', finishedDate: '', woStatus: 1, executor: '', executeDesc: '' },
    ],
    planLogs: [
      { serialNo: 'AP-260208', woNo: 'EW26120008', woItemNo: 1, executeState: 3, woFinishedDate: '' },
      { serialNo: 'AP-260209', woNo: 'EW26120008', woItemNo: 2, executeState: 3, woFinishedDate: '' },
      { serialNo: 'AP-260212', woNo: 'EW26120012', woItemNo: 1, executeState: 3, woFinishedDate: '' },
      { serialNo: 'AP-260213', woNo: 'EW26120012', woItemNo: 2, executeState: 2, woFinishedDate: '' },
    ],
    historyOrders: [],
    historyDetails: [],
  }
}

let storageSnapshot: string | null = null
let storageReadable = true
function loadState(): FixtureState {
  try {
    const raw = window.localStorage.getItem(storageKey)
    storageSnapshot = raw; storageReadable = true
    const saved = JSON.parse(raw ?? 'null') as FixtureState | null
    if (saved?.version === 1 && Array.isArray(saved.orders) && Array.isArray(saved.details) && Array.isArray(saved.planLogs) && Array.isArray(saved.historyOrders) && Array.isArray(saved.historyDetails)) return saved
    if (raw !== null) storageReadable = false
  } catch { storageReadable = false }
  return seedState()
}
function clone<T>(value: T): T { return JSON.parse(JSON.stringify(value)) as T }
function nowText() { return new Date().toLocaleString('sv-SE') }
function dateOnly(value: string) { return (value ?? '').slice(0, 10) }
function timeNow() { return new Date().toLocaleTimeString('en-GB', { hour12: false }) }

const state = ref<FixtureState>(dev.value ? loadState() : seedState())
const query = reactive<Query>({ woNos: [], creators: [], from: '', to: '', type: 'all' })
const applied = ref<Query>(clone(query))
const queryValid = ref(true)
const queryDirty = computed(() => JSON.stringify(query) !== JSON.stringify(applied.value))
const selectedWoNo = ref(state.value.orders[0]?.woNo ?? '')
const focusedDetail = ref<number | null>(null)
const statusMessage = ref('')
const messageKind = ref<'success' | 'error'>('success')
const finishOpen = ref(false)
const finishMode = ref<'item' | 'order'>('item')
const finishRows = ref<WorkOrderDetail[]>([])
const finishOrderSnapshot = ref<WorkOrder | null>(null)
const finishDate = ref(dateOnly(nowText()))
const finishTime = ref(timeNow())
const executeDesc = ref('')
const pendingFinish = ref<{ rows: WorkOrderDetail[]; at: string; desc: string } | null>(null)
const earlyFinishWarning = ref(false)
const sopOpen = ref(false)
const selectedSopNo = ref('')

const woOptions = computed(() => state.value.orders.filter((row) => row.issueState === 2).map((row) => row.woNo).sort())
const creatorOptions = computed(() => Array.from(new Set(state.value.orders.filter((row) => row.issueState === 2).map((row) => row.creator))).sort())
const resultOrders = computed(() => {
  if (!dev.value || queryDirty.value || !queryValid.value) return []
  const filter = applied.value
  return state.value.orders.filter((row) => row.issueState === 2 && state.value.details.some(detail => detail.woNo === row.woNo)
    && (!filter.woNos.length || filter.woNos.includes(row.woNo))
    && (!filter.creators.length || filter.creators.includes(row.creator))
    && (!filter.from || dateOnly(row.createDate) >= filter.from)
    && (!filter.to || dateOnly(row.createDate) <= filter.to)
    && (filter.type === 'all' || row.woType === Number(filter.type)))
    .sort((a, b) => a.woNo.localeCompare(b.woNo))
})
const activeOrder = computed(() => resultOrders.value.find((row) => row.woNo === selectedWoNo.value) ?? null)
const detailRows = computed(() => state.value.details.filter((row) => row.woNo === activeOrder.value?.woNo && row.woStatus === 2).sort((a, b) => a.woItemNo - b.woItemNo))
const focusedRow = computed(() => detailRows.value.find((row) => row.woItemNo === focusedDetail.value) ?? null)
const sop = computed(() => sopInfo[selectedSopNo.value] ?? { name: 'DEV 範例 SOP', steps: ['確認配件', '完成保養或處理', '填寫執行結果'], tools: ['DEV 工具'] })

function toast(message: string, kind: 'success' | 'error' = 'success') { statusMessage.value = message; messageKind.value = kind }
function persist(next: FixtureState): boolean {
  try {
    if (!storageReadable || window.localStorage.getItem(storageKey) !== storageSnapshot) { toast('DEV 資料已變更或無法讀取，請重新整理。', 'error'); return false }
    const nextRaw = JSON.stringify(next)
    window.localStorage.setItem(storageKey, nextRaw)
    storageSnapshot = nextRaw
  }
  catch { toast('DEV 假資料無法保存，沒有套用完工。', 'error'); return false }
  state.value = next
  return true
}
function runQuery() {
  if (!dev.value || finishOpen.value || sopOpen.value) return
  if (query.from && query.to && query.from > query.to) { queryValid.value = false; selectedWoNo.value = ''; focusedDetail.value = null; return toast('Create Date 起日不可晚於迄日。', 'error') }
  queryValid.value = true
  applied.value = clone(query)
  const first = resultOrders.value.find((row) => row.woNo === selectedWoNo.value) ?? resultOrders.value[0]
  selectedWoNo.value = first?.woNo ?? ''
  focusedDetail.value = null
  toast(resultOrders.value.length ? `查到 ${resultOrders.value.length} 張已生效的配件工單。` : '沒有符合查詢條件的已生效工單。')
}
function selectOrder(order: WorkOrder) {
  if (!dev.value || finishOpen.value || sopOpen.value || queryDirty.value || !resultOrders.value.includes(order)) return
  selectedWoNo.value = order.woNo
  focusedDetail.value = null
}
function selectDetail(row: WorkOrderDetail) { if (dev.value && !finishOpen.value && !sopOpen.value && detailRows.value.includes(row)) focusedDetail.value = row.woItemNo }
function typeName(value: OrderType) { return value === 0 ? 'PM Order' : 'REQ Order' }
function openFinish(mode: 'item' | 'order') {
  if (!dev.value || finishOpen.value || sopOpen.value || queryDirty.value) return
  if (!activeOrder.value) return toast('請先選取工單主檔。', 'error')
  const rows = mode === 'item'
    ? (focusedRow.value ? [focusedRow.value] : [])
    : state.value.details.filter((row) => row.woNo === activeOrder.value?.woNo && row.woStatus === 2).sort((a, b) => a.woItemNo - b.woItemNo)
  if (!rows.length) return toast(mode === 'item' ? '請先點選一筆已下線明細。' : '此工單沒有可回報的已下線明細。', 'error')
  statusMessage.value = ''
  finishMode.value = mode
  finishRows.value = clone(rows)
  finishOrderSnapshot.value = clone(activeOrder.value)
  finishDate.value = dateOnly(nowText())
  finishTime.value = timeNow()
  executeDesc.value = ''
  pendingFinish.value = null
  earlyFinishWarning.value = false
  finishOpen.value = true
}
function prepareFinish() {
  if (!dev.value || !finishOpen.value || sopOpen.value || earlyFinishWarning.value || !finishOrderSnapshot.value) return
  const dateMatch = /^(\d{4})-(\d{2})-(\d{2})$/.exec(finishDate.value)
  const timeMatch = /^(\d{2}):(\d{2})(?::(\d{2}))?$/.exec(finishTime.value)
  if (!dateMatch || !timeMatch) return toast('請輸入有效的完工日期及時間。', 'error')
  const year = Number(dateMatch[1]), month = Number(dateMatch[2]), day = Number(dateMatch[3])
  const hour = Number(timeMatch[1]), minute = Number(timeMatch[2]), second = Number(timeMatch[3] ?? '0')
  const parsed = new Date(year, month - 1, day, hour, minute, second)
  if (parsed.getFullYear() !== year || parsed.getMonth() !== month - 1 || parsed.getDate() !== day || parsed.getHours() !== hour || parsed.getMinutes() !== minute || parsed.getSeconds() !== second) return toast('請輸入有效的完工日期及時間。', 'error')
  const at = `${finishDate.value} ${timeMatch[1]}:${timeMatch[2]}:${timeMatch[3] ?? '00'}`
  pendingFinish.value = { rows: clone(finishRows.value), at, desc: executeDesc.value.trim() }
  const early = finishRows.value.filter((row) => row.releaseDate && at < row.releaseDate)
  if (early.length) {
    earlyFinishWarning.value = true
    toast('完成時間早於下線時間。原 WinForms 會提示後仍繼續送出，請確認後再提交。', 'error')
    return
  }
  applyFinish()
}
function applyFinish() {
  if (!dev.value || !finishOpen.value || sopOpen.value || queryDirty.value) return
  const payload = pendingFinish.value
  const order = activeOrder.value
  if (!payload || !order || !finishOrderSnapshot.value || JSON.stringify(order) !== JSON.stringify(finishOrderSnapshot.value) || state.value.orders.filter(row => row.woNo === order.woNo).length !== 1 || new Set(payload.rows.map(row => row.woItemNo)).size !== payload.rows.length) return toast('工單或回報明細已變更或識別不唯一，請重新查詢。', 'error')
  const next = clone(state.value)
  for (const item of payload.rows) {
    const matches = next.details.filter((row) => row.woNo === order.woNo && row.woItemNo === item.woItemNo)
    const current = matches[0]
    if (matches.length !== 1 || !current || current.woStatus !== 2 || JSON.stringify(current) !== JSON.stringify(item)) return toast(`明細 ${item.woItemNo} 已變更或識別不唯一，本次假資料未提交。`, 'error')
    if (order.woType === 0) {
      const matches = next.planLogs.filter((row) => row.serialNo === item.serialNo)
      if (!item.serialNo || matches.length !== 1 || matches[0].woNo !== order.woNo || matches[0].woItemNo !== item.woItemNo) return toast(`PM 明細 ${item.woItemNo} 的 Plan Log 缺失、不唯一或對應不符，本次假資料未提交。`, 'error')
      matches[0].executeState = 4
      matches[0].woFinishedDate = payload.at
    }
    current.woStatus = 3
    current.finishedDate = payload.at
    current.executor = props.currentUserNo.trim()
    if (payload.desc) current.executeDesc = payload.desc
  }

  const allOrderDetails = next.details.filter((row) => row.woNo === order.woNo)
  const archived = allOrderDetails.length > 0 && allOrderDetails.every((row) => row.woStatus === 3)
  if (archived) {
    if (next.historyOrders.some(row => row.woNo === order.woNo) || next.historyDetails.some(row => row.woNo === order.woNo) || new Set(allOrderDetails.map(row => row.woItemNo)).size !== allOrderDetails.length) return toast('歷史工單或明細識別重複，本次假資料未提交。', 'error')
    const historyOrder = next.orders.find((row) => row.woNo === order.woNo)
    if (historyOrder) next.historyOrders.unshift(historyOrder)
    next.historyDetails.push(...allOrderDetails)
    next.orders = next.orders.filter((row) => row.woNo !== order.woNo)
    next.details = next.details.filter((row) => row.woNo !== order.woNo)
  }
  if (!persist(next)) return
  finishOpen.value = false
  earlyFinishWarning.value = false
  pendingFinish.value = null
  focusedDetail.value = null
  if (!resultOrders.value.some((row) => row.woNo === selectedWoNo.value)) selectedWoNo.value = resultOrders.value[0]?.woNo ?? ''
  toast(`已完成 ${payload.rows.length} 筆明細（DEV）；${order.woType === 0 ? 'PM Plan Log ExecuteState 模擬設為 4' : 'REQ Order 不更新 PM Plan Log'}。${archived ? '全部明細完成，主檔與明細已移入 DEV 歷史。' : ''}`)
}
function showSop(pmSopNo: string) { if (!dev.value || finishOpen.value || sopOpen.value || queryDirty.value || !detailRows.value.some(row => row.pmSopNo === pmSopNo)) return; selectedSopNo.value = pmSopNo; sopOpen.value = true }
watch(query, () => {
  selectedWoNo.value = ''; focusedDetail.value = null
  if (queryDirty.value) toast('查詢條件已變更，請重新查詢。')
}, { deep: true, flush: 'sync' })
watch(() => [props.developmentPreview, props.currentUserNo] as const, () => {
  finishOpen.value = false; sopOpen.value = false; earlyFinishWarning.value = false; pendingFinish.value = null
  finishRows.value = []; finishOrderSnapshot.value = null; executeDesc.value = ''; selectedSopNo.value = ''
  selectedWoNo.value = ''; focusedDetail.value = null
  Object.assign(query, { woNos: [], creators: [], from: '', to: '', type: 'all' }); applied.value = clone(query); queryValid.value = true
  statusMessage.value = ''; messageKind.value = 'success'; state.value = dev.value ? loadState() : seedState()
  if (dev.value) runQuery()
}, { flush: 'sync' })
</script>

<template>
  <section v-if="dev" class="accfinish-page">
    <div :inert="finishOpen || sopOpen">
    <header class="page-head"><div><p class="eyebrow">PM099 · XX_PMACC_WOFINISH</p><h1>PM_ACC 配件保養工單結案</h1><p>僅列已生效工單的 Released 明細（WOStatus=2）；全部互動使用 localStorage DEV 假資料。</p></div><div class="head-actions"><span class="dev-tag">DEV PREVIEW</span><button class="quiet" @click="emit('close')">返回</button></div></header>
    <div class="source-note"><b>DEV 假資料</b><span>完工回報只更新瀏覽器資料；不呼叫 THEIL Service、設備狀態服務或資料庫。完成整張工單時，DEV 會模擬移入歷史檔。</span></div>

    <section class="panel filters"><div class="filter-grid"><label>Work Order No（多選）<select v-model="query.woNos" multiple><option v-for="woNo in woOptions" :key="woNo" :value="woNo">{{ woNo }}</option></select></label><label>Creator（多選）<select v-model="query.creators" multiple><option v-for="creator in creatorOptions" :key="creator" :value="creator">{{ creator }}</option></select></label><label>Create Date From<input v-model="query.from" type="date"></label><label>Create Date To<input v-model="query.to" type="date"></label><fieldset><legend>WO Type</legend><label><input v-model="query.type" type="radio" value="all"> All</label><label><input v-model="query.type" type="radio" value="0"> PM Order</label><label><input v-model="query.type" type="radio" value="1"> REQ Order</label></fieldset><button class="primary query-button" @click="runQuery">Query</button></div><p class="filter-hint">清除多選表示不限；主檔固定 IssueState=2。日期迄日含當日。</p><div v-if="statusMessage" class="message" :class="messageKind" role="status">{{ statusMessage }}</div></section>

    <section class="panel grid-panel"><div class="panel-title"><h2>工單主檔</h2><span>{{ resultOrders.length }} 筆</span></div><div class="table-wrap"><table><thead><tr><th>WONo</th><th>WOType</th><th>Description</th><th>Creator</th><th>CreateDate</th></tr></thead><tbody><tr v-for="order in resultOrders" :key="order.woNo" :class="{ chosen: selectedWoNo === order.woNo }" @click="selectOrder(order)"><td class="mono">{{ order.woNo }}</td><td>{{ typeName(order.woType) }}</td><td>{{ order.description || '—' }}</td><td>{{ order.creator }}</td><td>{{ order.createDate }}</td></tr><tr v-if="!resultOrders.length"><td colspan="5" class="empty">沒有符合查詢條件的工單。</td></tr></tbody></table></div></section>

    <section class="panel grid-panel"><div class="panel-title detail-title"><div><h2>已下線明細</h2><span v-if="activeOrder">{{ activeOrder.woNo }} · {{ typeName(activeOrder.woType) }}</span></div><div class="actions"><button :disabled="!focusedRow" @click="openFinish('item')">Repay By Item</button><button class="primary" :disabled="!detailRows.length" @click="openFinish('order')">Repay By WONo</button></div></div><div class="table-wrap"><table><thead><tr><th>WOItemNo</th><th>ACCNO</th><th>PMSOPNo</th><th>PMEstDateTime</th><th>WOStatus</th><th>PMACCSOPNo</th><th>PMSerialNo</th><th>ReleaseDate</th><th>FinishedDate</th><th>Executor</th><th>ExecuteDesc</th></tr></thead><tbody><tr v-for="row in detailRows" :key="row.woItemNo" :class="{ chosen: focusedDetail === row.woItemNo }" @click="selectDetail(row)"><td>{{ row.woItemNo }}</td><td>{{ row.accNo }}</td><td><button class="link" @click.stop="showSop(row.pmSopNo)">{{ row.pmSopNo }}</button></td><td>{{ row.pmEstDateTime }}</td><td><span class="released">Released · 2</span></td><td>{{ row.pmAccSopNo || '—' }}</td><td>{{ row.pmSerialNo ?? '—' }}</td><td>{{ row.releaseDate || '—' }}</td><td>{{ row.finishedDate || '—' }}</td><td>{{ row.executor || '—' }}</td><td>{{ row.executeDesc || '—' }}</td></tr><tr v-if="!detailRows.length"><td colspan="11" class="empty">選取工單後顯示可回報的 Released 明細。</td></tr></tbody></table></div><p class="grid-foot">主檔查詢使用 THEIL PM_ACC Basis；明細只載入 WOStatus=2。點 SOP 編號可看唯讀 DEV 範例。</p></section>

    </div>
    <div v-if="finishOpen" class="overlay" @click.self="finishOpen = false"><section class="dialog" role="dialog" aria-modal="true" aria-labelledby="finish-title"><header class="dialog-head"><div><p class="eyebrow">{{ finishMode === 'item' ? 'Repay By Item' : 'Repay By WONo' }}</p><h2 id="finish-title">配件保養工單完工回報</h2></div><button class="quiet" @click="finishOpen = false">✕</button></header><div class="dialog-body"><div :inert="earlyFinishWarning"><div class="finish-meta"><label>WONo<input :value="activeOrder?.woNo" readonly></label><label>WOType<input :value="activeOrder ? typeName(activeOrder.woType) : ''" readonly></label><label>Repay By<input :value="props.currentUserNo.trim()" readonly></label><label v-if="finishMode === 'item'">WOItemNo<input :value="finishRows[0]?.woItemNo" readonly></label><label>Finished Date<input v-model="finishDate" type="date"></label><label>Finished Time<input v-model="finishTime" type="time" step="1"></label></div><label class="desc-label">Execute Description（選填；套用至本次明細）<textarea v-model="executeDesc" rows="3" placeholder="輸入完工說明"></textarea></label><div class="finish-list"><b>本次回報明細（{{ finishRows.length }} 筆）</b><ul><li v-for="row in finishRows" :key="row.woItemNo">{{ row.woItemNo }} · {{ row.accNo }} · {{ row.pmSopNo }} · Release {{ row.releaseDate || '—' }}</li></ul></div></div><p v-if="statusMessage && messageKind === 'error'" class="message error" role="alert">{{ statusMessage }}</p><div v-if="earlyFinishWarning" class="warning-box"><b>完成時間早於一筆以上明細的 ReleaseDate</b><p>WinForms 只顯示提醒後仍送出；按「仍提交」可模擬該路徑，也可返回修改時間。</p><div><button class="quiet" @click="earlyFinishWarning = false; pendingFinish = null">返回修改</button><button class="primary" @click="applyFinish">仍提交</button></div></div></div><footer v-if="!earlyFinishWarning" class="dialog-foot"><span>PM Order 另更新 Plan Log；REQ Order 不更新。全部明細完成時自動歸檔。</span><div><button class="quiet" @click="finishOpen = false">Cancel</button><button class="primary" @click="prepareFinish">Confirm</button></div></footer></section></div>

    <div v-if="sopOpen" class="overlay" @click.self="sopOpen = false"><section class="dialog small-dialog" role="dialog" aria-modal="true"><header class="dialog-head"><div><p class="eyebrow">唯讀 SOP</p><h2>{{ selectedSopNo }}</h2></div><button class="quiet" @click="sopOpen = false">✕</button></header><div class="sop-body"><b>{{ sop.name }}</b><h3>作業步驟</h3><ol><li v-for="step in sop.steps" :key="step">{{ step }}</li></ol><h3>工具</h3><p>{{ sop.tools.join('、') }}</p><small>DEV 假資料，不連 MES SOP 或檔案服務。</small></div><footer class="dialog-foot"><span></span><button class="quiet" @click="sopOpen = false">Close</button></footer></section></div>
  </section>
  <section v-else class="disabled-preview">PM_ACC 配件保養工單結案僅提供 Vite DEV 假資料預覽。</section>
</template>

<style scoped>
.accfinish-page{height:100%;min-height:0;overflow:auto;padding:24px;background:#f4f7fb;color:#1f2937;font:13px/1.45 "Segoe UI",Arial,sans-serif}.page-head,.panel-title,.dialog-head,.dialog-foot{display:flex;align-items:center;justify-content:space-between;gap:16px}.page-head{margin:0 0 16px}.page-head h1,.dialog-head h2,.panel-title h2{margin:0;color:#152338}.page-head h1{font-size:24px}.page-head p{margin:5px 0 0;color:#69778a}.eyebrow{margin:0 0 3px;color:#3978b7;font-size:11px;font-weight:700;letter-spacing:.09em}.head-actions,.actions{display:flex;align-items:center;gap:8px}.dev-tag{padding:5px 9px;border-radius:999px;background:#e0f2fe;color:#075985;font-size:10px;font-weight:800;letter-spacing:.08em}.source-note{display:flex;gap:10px;align-items:center;margin-bottom:14px;padding:10px 13px;border:1px solid #bfdbfe;border-radius:9px;background:#eff6ff;color:#31506d}.panel{margin-bottom:14px;padding:14px 16px;border:1px solid #dfe6ef;border-radius:12px;background:#fff;box-shadow:0 2px 8px #162b4608}.filter-grid{display:grid;grid-template-columns:1.2fr 1fr 160px 160px 1.4fr auto;align-items:end;gap:12px}.filter-grid>label,.finish-meta label,.desc-label{display:flex;flex-direction:column;gap:5px;color:#526176;font-size:11px;font-weight:700}input,select,textarea{min-width:0;padding:7px 9px;border:1px solid #cdd7e3;border-radius:6px;background:#fff;color:#253247;font:inherit}input,select{height:34px}select[multiple]{height:96px;padding:3px}textarea{resize:vertical}fieldset{display:flex;align-items:center;gap:10px;min-width:0;height:50px;margin:0;padding:4px 8px;border:1px solid #dce4ed;border-radius:7px}legend{padding:0 4px;color:#65748a;font-size:10px}fieldset label{display:flex;align-items:center;gap:4px;color:#536176;font-size:10px;white-space:nowrap}fieldset input{width:13px;height:13px;margin:0}.filter-hint,.grid-foot{margin:8px 0 0;color:#8591a0;font-size:10px}button{height:34px;padding:0 12px;border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#34445a;font:inherit;font-size:12px;font-weight:600;cursor:pointer}button:hover:not(:disabled){border-color:#78a8d4;background:#f7fbff}button:disabled{opacity:.45;cursor:not-allowed}.primary{border-color:#2377b8;background:#277fbd;color:#fff}.primary:hover:not(:disabled){background:#196ca8;color:#fff}.quiet{border-color:transparent;background:transparent}.query-button{align-self:end}.message{margin-top:10px;padding:8px 10px;border-radius:6px;background:#eff6ff;color:#345b80}.message.error{background:#fff1f0;color:#ae2a21}.panel-title{margin-bottom:10px}.panel-title h2{font-size:15px}.panel-title>span,.panel-title div>span{color:#7b8797;font-size:11px}.table-wrap{width:100%;overflow:auto;border:1px solid #e4eaf1;border-radius:8px}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{padding:8px 9px;border-bottom:1px solid #edf1f5;text-align:left}th{position:sticky;top:0;background:#f6f8fb;color:#607087;font-size:10px;font-weight:700}tbody tr{cursor:pointer}tbody tr:hover{background:#f7fbff}tbody tr.chosen{background:#eaf4fc}.empty{text-align:center;color:#8a95a3;padding:18px}.mono{font-family:Consolas,monospace}.released{padding:2px 7px;border-radius:999px;background:#e5f6ed;color:#247247;font-size:10px}.detail-title{align-items:flex-start}.actions button{height:30px;padding:0 9px}.link{height:auto;padding:0;border:0;background:none;color:#246eaa;font:inherit}.link:hover:not(:disabled){background:none;text-decoration:underline}.overlay{position:fixed;z-index:1000;inset:0;display:grid;place-items:center;padding:24px;background:#17283b66}.dialog{display:flex;width:min(760px,94vw);max-height:92vh;flex-direction:column;overflow:hidden;border:1px solid #d7e0ea;border-radius:14px;background:#fff;box-shadow:0 24px 70px #10233d44}.dialog-head{flex:0 0 auto;padding:18px 20px;border-bottom:1px solid #e7edf4}.dialog-head h2{font-size:18px}.dialog-body{overflow:auto;padding:16px 20px}.finish-meta{display:grid;grid-template-columns:repeat(3,1fr);gap:12px}.desc-label{margin-top:14px}.finish-list{margin-top:14px;padding:12px;border:1px solid #e2e9f0;border-radius:8px;background:#f8fafc}.finish-list ul{margin:8px 0 0;padding-left:20px;color:#526176}.warning-box{margin-top:14px;padding:12px;border:1px solid #f2c66d;border-radius:8px;background:#fff8e8;color:#7c5200}.warning-box p{margin:5px 0 10px}.warning-box>div{display:flex;justify-content:flex-end;gap:8px}.dialog-foot{flex:0 0 auto;padding:12px 20px;border-top:1px solid #e7edf4;color:#8390a0;font-size:10px}.dialog-foot>div{display:flex;gap:8px}.small-dialog{width:min(540px,94vw)}.sop-body{padding:16px 20px;color:#45546a}.sop-body h3{margin:14px 0 5px;font-size:12px}.sop-body ol{margin:0;padding-left:20px}.sop-body small{display:block;margin-top:14px;color:#8994a3}.disabled-preview{padding:24px;color:#5e6b7b}@media(max-width:1050px){.filter-grid{grid-template-columns:1fr 1fr}.filter-grid fieldset{min-width:100%}.filter-grid .query-button{justify-self:start}.accfinish-page{padding:14px}.finish-meta{grid-template-columns:1fr 1fr}.detail-title{align-items:flex-start;flex-direction:column}}
</style>
