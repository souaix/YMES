<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = 0 | 1 | 2 | -1
type OrderType = 0 | 1
type WorkOrder = { woNo: string; woType: OrderType; issueState: IssueState; description: string; creator: string; createDate: string }
type WorkOrderDetail = { woNo: string; woItemNo: number; accNo: string; pmAccSopNo: string; pmSopNo: string; pmSerialNo: number | null; serialNo: string; pmEstDateTime: string; woStatus: number; releaseDate: string; finishedDate: string; executor: string; executeDesc: string }
type MaintenancePlan = { serialNo: string; pmSerialNo: number; accNo: string; pmAccSopNo: string; frequencyNo: string; pmSopNo: string; pmEstDateTime: string; creator: string; createDate: string }
type StagedPlan = MaintenancePlan & { woItemNo: number }
type MaintenancePlanLog = MaintenancePlan & { woNo: string; woItemNo: number; executeState: 2; woCreateDate: string; logCreator: string; logCreateDate: string }
type FixtureState = { version: 2; orders: WorkOrder[]; details: WorkOrderDetail[]; plans: MaintenancePlan[]; planLogs: MaintenancePlanLog[] }
type StagedRequest = { key: string; woItemNo: number; accNo: string; pmSopNo: string; pmEstDateTime: string }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo?.trim()))
const currentUser = computed(() => props.currentUserNo?.trim() ?? '')
const storageKey = computed(() => 'ymes.dev.pm.acc-wo-basis.v2:' + encodeURIComponent(currentUser.value))
let storageSnapshot: string | null = null
let storageReady = false
const statusLabels: Record<IssueState, string> = { 0: 'Unfrozen', 1: 'Pending', 2: 'Active', '-1': 'Unused' }
const statusOptions: Array<{ value: IssueState; label: string }> = [
  { value: 0, label: 'Unfrozen' }, { value: 1, label: 'Pending' }, { value: 2, label: 'Active' }, { value: -1, label: 'Unused' },
]
const accessoryOptions = [
  { accNo: 'ACC-SPINDLE-02', name: 'CNC 主軸配件', state: 2 },
  { accNo: 'ACC-CHILLER-01', name: '冷卻機配件', state: 2 },
  { accNo: 'ACC-VAC-07', name: '真空泵配件', state: -1 },
  { accNo: 'ACC-OVEN-05', name: '烘箱配件', state: 2 },
]
const sopOptions = [
  { pmSopNo: 'ACC-SOP-CLEAN-01', name: '配件例行清潔' },
  { pmSopNo: 'ACC-SOP-CHECK-02', name: '配件定期檢查' },
  { pmSopNo: 'ACC-SOP-REPAIR-03', name: '配件異常處理' },
]

function seedState(): FixtureState {
  return {
    version: 2,
    orders: [
      { woNo: 'EW26110003', woType: 0, issueState: 2, description: 'CNC 主軸例行保養', creator: 'E1048', createDate: '2026-11-24 09:12:00' },
      { woNo: 'EW26110007', woType: 1, issueState: 0, description: '真空泵異音確認', creator: 'E2205', createDate: '2026-11-28 15:40:00' },
      { woNo: 'EW26100011', woType: 0, issueState: 0, description: '待簽核的配件計畫工單', creator: 'E1081', createDate: '2026-10-10 11:30:00' },
      { woNo: 'EW26090004', woType: 1, issueState: -1, description: '已停用特殊需求', creator: 'E1081', createDate: '2026-09-05 08:20:00' },
      { woNo: 'EW26110002', woType: 0, issueState: 1, description: '簽核流程中的配件保養', creator: 'E1048', createDate: '2026-11-22 13:00:00' },
    ],
    details: [
      { woNo: 'EW26110003', woItemNo: 1, accNo: 'ACC-SPINDLE-02', pmAccSopNo: 'ACCSOP-CNC-01', pmSopNo: 'ACC-SOP-CLEAN-01', pmSerialNo: 1, serialNo: 'AP-260120', pmEstDateTime: '2026-12-05 08:00:00', woStatus: 1, releaseDate: '', finishedDate: '', executor: '', executeDesc: '' },
      { woNo: 'EW26110003', woItemNo: 2, accNo: 'ACC-CHILLER-01', pmAccSopNo: 'ACCSOP-CHILL-02', pmSopNo: 'ACC-SOP-CHECK-02', pmSerialNo: 2, serialNo: 'AP-260121', pmEstDateTime: '2026-12-06 13:00:00', woStatus: 1, releaseDate: '', finishedDate: '', executor: '', executeDesc: '' },
      { woNo: 'EW26110007', woItemNo: 1, accNo: 'ACC-VAC-07', pmAccSopNo: '', pmSopNo: 'ACC-SOP-REPAIR-03', pmSerialNo: null, serialNo: '', pmEstDateTime: '2026-12-02 16:00:00', woStatus: 0, releaseDate: '', finishedDate: '', executor: '', executeDesc: '' },
      { woNo: 'EW26100011', woItemNo: 1, accNo: 'ACC-OVEN-05', pmAccSopNo: 'ACCSOP-OVEN-01', pmSopNo: 'ACC-SOP-CLEAN-01', pmSerialNo: 1, serialNo: 'AP-260045', pmEstDateTime: '2026-10-12 09:00:00', woStatus: 0, releaseDate: '', finishedDate: '', executor: '', executeDesc: '' },
      { woNo: 'EW26090004', woItemNo: 1, accNo: 'ACC-VAC-07', pmAccSopNo: '', pmSopNo: 'ACC-SOP-CHECK-02', pmSerialNo: null, serialNo: '', pmEstDateTime: '2026-09-06 09:00:00', woStatus: 0, releaseDate: '', finishedDate: '', executor: '', executeDesc: '' },
      { woNo: 'EW26110002', woItemNo: 1, accNo: 'ACC-CHILLER-01', pmAccSopNo: 'ACCSOP-CHILL-02', pmSopNo: 'ACC-SOP-CHECK-02', pmSerialNo: 2, serialNo: 'AP-260119', pmEstDateTime: '2026-12-01 10:00:00', woStatus: 0, releaseDate: '', finishedDate: '', executor: '', executeDesc: '' },
    ],
    plans: [
      { serialNo: 'AP-260130', pmSerialNo: 1, accNo: 'ACC-SPINDLE-02', pmAccSopNo: 'ACCSOP-CNC-01', frequencyNo: 'M01', pmSopNo: 'ACC-SOP-CLEAN-01', pmEstDateTime: '2026-12-12 08:00:00', creator: 'E1048', createDate: '2026-11-01 09:00:00' },
      { serialNo: 'AP-260131', pmSerialNo: 2, accNo: 'ACC-CHILLER-01', pmAccSopNo: 'ACCSOP-CHILL-02', frequencyNo: 'M03', pmSopNo: 'ACC-SOP-CHECK-02', pmEstDateTime: '2026-12-15 13:30:00', creator: 'E1048', createDate: '2026-11-01 09:01:00' },
      { serialNo: 'AP-260132', pmSerialNo: 1, accNo: 'ACC-OVEN-05', pmAccSopNo: 'ACCSOP-OVEN-01', frequencyNo: 'M06', pmSopNo: 'ACC-SOP-REPAIR-03', pmEstDateTime: '2026-12-20 10:00:00', creator: 'E1081', createDate: '2026-11-02 12:15:00' },
    ],
    planLogs: [],
  }
}

function loadState(): FixtureState {
  storageSnapshot = null; storageReady = false
  if (!dev.value) return seedState()
  try {
    const raw = window.localStorage.getItem(storageKey.value)
    storageSnapshot = raw
    if (raw === null) { storageReady = true; return seedState() }
    const saved = JSON.parse(raw) as FixtureState | null
    if (saved?.version === 2 && Array.isArray(saved.orders) && Array.isArray(saved.details) && Array.isArray(saved.plans) && Array.isArray(saved.planLogs)) { storageReady = true; return saved }
  } catch { /* Leave broken or inaccessible storage untouched. */ }
  return seedState()
}
function clone<T>(value: T): T { return JSON.parse(JSON.stringify(value)) as T }
function nowText() { return new Date().toLocaleString('sv-SE') }
function dateOnly(value: string) { return (value ?? '').slice(0, 10) }

const state = ref<FixtureState>(loadState())
const issueFilter = ref<IssueState>(0)
const searchWoNo = ref('')
const selectedWoNos = ref<string[]>([])
const selectedDetailKeys = ref<string[]>([])
const selectedOrderNo = ref('')
const statusMessage = ref('')
const messageKind = ref<'success' | 'error'>('success')
const createOpen = ref(false)
const createType = ref<OrderType>(0)
const description = ref('')
const planFilters = reactive({ accNo: '', pmSopNo: '', from: '', to: '' })
const appliedPlanFilters = ref({ accNo: '', pmSopNo: '', from: '', to: '' })
const candidateSelection = ref<string[]>([])
const stagedPlans = ref<StagedPlan[]>([])
const requestAccNo = ref('')
const requestSopNo = ref('')
const requestDate = ref('')
const stagedRequests = ref<StagedRequest[]>([])
const sopOpen = ref(false)
const sopNoForView = ref('')
const editDetail = ref<WorkOrderDetail | null>(null)
const editSopNo = ref('')
const editDate = ref('')
const confirmMode = ref<'approve' | 'delete' | 'details' | null>(null)
const confirmSnapshot = ref('')
const editSnapshot = ref('')

const visibleOrders = computed(() => state.value.orders.filter((row) => row.issueState === issueFilter.value
  && (!searchWoNo.value.trim() || row.woNo.toLowerCase().includes(searchWoNo.value.trim().toLowerCase())))
  .sort((a, b) => a.woNo.localeCompare(b.woNo)))
const activeOrder = computed(() => selectedWoNos.value.length === 1 ? visibleOrders.value.find((row) => row.woNo === selectedOrderNo.value && row.woNo === selectedWoNos.value[0]) ?? null : null)
const detailRows = computed(() => state.value.details.filter((row) => row.woNo === activeOrder.value?.woNo).sort((a, b) => a.woItemNo - b.woItemNo))
const selectedDetails = computed(() => detailRows.value.filter((row) => selectedDetailKeys.value.includes(`${row.woNo}:${row.woItemNo}`)))
const candidates = computed(() => state.value.plans.filter((row) => (!appliedPlanFilters.value.accNo || row.accNo.includes(appliedPlanFilters.value.accNo.trim()))
  && (!appliedPlanFilters.value.pmSopNo || row.pmSopNo.includes(appliedPlanFilters.value.pmSopNo.trim()))
  && (!appliedPlanFilters.value.from || dateOnly(row.pmEstDateTime) >= appliedPlanFilters.value.from)
  && (!appliedPlanFilters.value.to || dateOnly(row.pmEstDateTime) <= appliedPlanFilters.value.to)
  && !stagedPlans.value.some((item) => item.serialNo === row.serialNo)))
const sopName = computed(() => sopOptions.find((row) => row.pmSopNo === sopNoForView.value)?.name ?? '')

function toast(message: string, kind: 'success' | 'error' = 'success') { statusMessage.value = message; messageKind.value = kind }
function persist(next: FixtureState): boolean {
  if (!dev.value) return false
  try {
    if (!storageReady || window.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error('stale or invalid storage')
    const json = JSON.stringify(next); window.localStorage.setItem(storageKey.value, json); storageSnapshot = json
  }
  catch { toast('DEV 假資料無法保存或已在其他頁面變更；請重新整理。', 'error'); return false }
  state.value = next
  return true
}
function selectOrder(order: WorkOrder) {
  if (!dev.value || createOpen.value || editDetail.value || sopOpen.value || confirmMode.value || !visibleOrders.value.some(row => row.woNo === order.woNo)) return
  selectedOrderNo.value = order.woNo
  selectedWoNos.value = [order.woNo]
  selectedDetailKeys.value = []
}
function toggleOrder(order: WorkOrder, event: Event) {
  if (!dev.value || !visibleOrders.value.includes(order)) return
  const checked = (event.target as HTMLInputElement).checked
  selectedWoNos.value = checked ? Array.from(new Set([...selectedWoNos.value, order.woNo])) : selectedWoNos.value.filter((woNo) => woNo !== order.woNo)
  selectedOrderNo.value = selectedWoNos.value.length === 1 ? selectedWoNos.value[0] : ''
  selectedDetailKeys.value = []
}
function toggleDetail(row: WorkOrderDetail, event: Event) {
  const key = `${row.woNo}:${row.woItemNo}`
  const checked = (event.target as HTMLInputElement).checked
  selectedDetailKeys.value = checked ? Array.from(new Set([...selectedDetailKeys.value, key])) : selectedDetailKeys.value.filter((item) => item !== key)
}
function changeIssueFilter(value: IssueState) {
  issueFilter.value = value
  selectedWoNos.value = []
  selectedDetailKeys.value = []
  const first = visibleOrders.value[0]
  selectedOrderNo.value = first?.woNo ?? ''
  if (first) selectedWoNos.value = [first.woNo]
  toast(`已切換至 ${statusLabels[value]} 工單。`)
}
watch(searchWoNo, () => { selectedWoNos.value = []; selectedOrderNo.value = ''; selectedDetailKeys.value = [] }, { flush: 'sync' })
watch(() => [props.developmentPreview, props.currentUserNo] as const, () => {
  state.value = loadState(); issueFilter.value = 0; searchWoNo.value = ''; selectedWoNos.value = []; selectedOrderNo.value = ''; selectedDetailKeys.value = []
  createOpen.value = false; editDetail.value = null; sopOpen.value = false; confirmMode.value = null; confirmSnapshot.value = ''; editSnapshot.value = ''
  stagedPlans.value = []; stagedRequests.value = []; candidateSelection.value = []; description.value = ''; requestDate.value = ''; statusMessage.value = ''
}, { flush: 'sync' })
function runQuery() {
  selectedWoNos.value = []
  selectedDetailKeys.value = []
  const first = visibleOrders.value[0]
  selectedOrderNo.value = first?.woNo ?? ''
  if (first) selectedWoNos.value = [first.woNo]
  toast(visibleOrders.value.length ? `查到 ${visibleOrders.value.length} 張工單。` : '沒有符合條件的工單。')
}
function openCreate() {
  if (!dev.value || createOpen.value || editDetail.value || sopOpen.value || confirmMode.value) return
  createType.value = 0
  description.value = ''
  planFilters.accNo = ''; planFilters.pmSopNo = ''; planFilters.from = ''; planFilters.to = ''
  appliedPlanFilters.value = { accNo: '', pmSopNo: '', from: '', to: '' }
  candidateSelection.value = []; stagedPlans.value = []; stagedRequests.value = []
  requestAccNo.value = accessoryOptions[0]?.accNo ?? ''; requestSopNo.value = sopOptions[0]?.pmSopNo ?? ''; requestDate.value = ''
  createOpen.value = true
}
function runPlanQuery() {
  if (planFilters.from && planFilters.to && planFilters.from > planFilters.to) return toast('預計日期起不可晚於迄。', 'error')
  appliedPlanFilters.value = { ...planFilters }
  candidateSelection.value = []
  toast(`查到 ${candidates.value.length} 筆保養計畫候選。`)
}
function addSelectedPlans() {
  const rows = candidates.value.filter((row) => candidateSelection.value.includes(row.serialNo))
  if (new Set(rows.map(row => row.serialNo)).size !== rows.length || rows.some(row => stagedPlans.value.some(item => item.serialNo === row.serialNo))) return toast('保養計畫重複，請重新查詢。', 'error')
  const nextItemNo = Math.max(0, ...stagedPlans.value.map((row) => row.woItemNo)) + 1
  stagedPlans.value.push(...rows.map((row, index) => ({ ...row, woItemNo: nextItemNo + index })))
  candidateSelection.value = []
  toast(`已暫存 ${rows.length} 筆保養計畫（尚未寫入）。`)
}
function removeStagedPlan(serialNo: string) { stagedPlans.value = stagedPlans.value.filter((row) => row.serialNo !== serialNo) }
function addRequestDetail() {
  if (!requestAccNo.value || !requestSopNo.value || !requestDate.value) return toast('REQ 明細需選配件、SOP 並設定預計日期。', 'error')
  if (stagedRequests.value.some((row) => row.accNo === requestAccNo.value && row.pmSopNo === requestSopNo.value)) return toast('同一配件與 PM SOP 不可重複加入 REQ 明細。', 'error')
  stagedRequests.value.push({ key: `${Date.now()}-${Math.random()}`, woItemNo: stagedRequests.value.length + 1, accNo: requestAccNo.value, pmSopNo: requestSopNo.value, pmEstDateTime: `${requestDate.value} 00:00:00` })
}
function removeRequestDetail(key: string) { stagedRequests.value = stagedRequests.value.filter((row) => row.key !== key).map((row, index) => ({ ...row, woItemNo: index + 1 })) }
function nextWoNo() {
  const now = new Date()
  const yymm = `${String(now.getFullYear()).slice(-2)}${String(now.getMonth() + 1).padStart(2, '0')}`
  const maxInMonth = state.value.orders.map((row) => row.woNo).filter((woNo) => woNo.startsWith(`EW${yymm}`)).map((woNo) => Number(woNo.slice(6, 10)) || 0)
  const currentMax = maxInMonth.length ? Math.max(...maxInMonth) : 0
  const serial = currentMax >= 9999 ? 1 : currentMax + 1
  return `EW${yymm}${String(serial).padStart(4, '0')}`
}
function createOrder() {
  if (!dev.value || !createOpen.value) return
  const rows = createType.value === 0 ? stagedPlans.value : stagedRequests.value
  if (createType.value === 0 && stagedPlans.value.some(item => state.value.plans.filter(plan => plan.serialNo === item.serialNo).length !== 1 || !state.value.plans.some(plan => plan.serialNo === item.serialNo && JSON.stringify(plan) === JSON.stringify(Object.fromEntries(Object.entries(item).filter(([key]) => key !== 'woItemNo')))))) return toast('暫存計畫已變更或編號重複，請重新查詢。', 'error')
  if (!rows.length) return toast('至少加入一筆工單明細才能建立。', 'error')
  if (createType.value === 0 && new Set(stagedPlans.value.map(row => row.serialNo)).size !== stagedPlans.value.length) return toast('暫存保養計畫重複，請重新選取。', 'error')
  if (new Set(rows.map(row => row.woItemNo)).size !== rows.length) return toast('暫存工單項次重複，請重新選取。', 'error')
  const next = clone(state.value)
  const woNo = nextWoNo()
  if (next.orders.some(row => row.woNo === woNo)) return toast('DEV 工單號重複，請重新查詢。', 'error')
  const createDate = nowText()
  const order: WorkOrder = { woNo, woType: createType.value, issueState: createType.value === 0 ? 2 : 0, description: description.value.trim(), creator: currentUser.value, createDate }
  const newDetails: WorkOrderDetail[] = createType.value === 0
    ? stagedPlans.value.map((row) => ({ woNo, woItemNo: row.woItemNo, accNo: row.accNo, pmAccSopNo: row.pmAccSopNo, pmSopNo: row.pmSopNo, pmSerialNo: row.pmSerialNo, serialNo: row.serialNo, pmEstDateTime: row.pmEstDateTime, woStatus: 1, releaseDate: '', finishedDate: '', executor: '', executeDesc: '' }))
    : stagedRequests.value.map((row) => ({ woNo, woItemNo: row.woItemNo, accNo: row.accNo, pmAccSopNo: '', pmSopNo: row.pmSopNo, pmSerialNo: null, serialNo: '', pmEstDateTime: row.pmEstDateTime, woStatus: 0, releaseDate: '', finishedDate: '', executor: '', executeDesc: '' }))
  next.orders.unshift(order)
  next.details.push(...newDetails)
  if (createType.value === 0) {
    next.planLogs.push(...stagedPlans.value.map((row) => ({ ...row, woNo, woItemNo: row.woItemNo, executeState: 2 as const, woCreateDate: createDate, logCreator: currentUser.value, logCreateDate: createDate })))
    next.plans = next.plans.filter((row) => !stagedPlans.value.some((item) => item.serialNo === row.serialNo))
  }
  if (!persist(next)) return
  createOpen.value = false
  searchWoNo.value = ''
  changeIssueFilter(order.issueState)
  selectOrder(order)
  toast(`已建立 ${createType.value === 0 ? 'PM Order（狀態 Active、明細 Prepare Materials、Plan Log ExecuteState=2）' : 'REQ Order（狀態 Unfrozen、明細 Waiting Approve、不建立 Plan Log）'} ${woNo}，僅寫入 DEV 假資料。`)
}
function approveSelected() {
  const selected = visibleOrders.value.filter((row) => selectedWoNos.value.includes(row.woNo))
  if (!dev.value || !selected.length) return toast('請選取可見待簽核工單。', 'error')
  if (selected.some(item => state.value.orders.filter(row => row.woNo === item.woNo).length !== 1)) return toast('工單號存在重複，請重新查詢。', 'error')
  if (selected.length !== selectedWoNos.value.length) return toast('請重新選取可見待簽核工單。', 'error')
  const next = clone(state.value)
  for (const selectedOrder of selected)
  {
    const order = next.orders.find(row => row.woNo === selectedOrder.woNo)
    if (!order) return toast('工單已變更。', 'error')
    if (order.issueState !== 0) return toast(`${order.woNo} 不是 Unfrozen，停止後續逐筆核准。`, 'error')
    order.issueState = 2
    next.details = next.details.map((row) => row.woNo === order.woNo && row.woStatus === 0 ? { ...row, woStatus: 1 } : row)
  }
  if (!persist(next)) return
  changeIssueFilter(2)
  toast(`DEV 模擬已核准 ${selected.length} 張工單並將 Waiting Approve 明細改為 Prepare Materials。`)
}
function deleteSelected() {
  const selected = visibleOrders.value.filter((row) => selectedWoNos.value.includes(row.woNo))
  if (!dev.value || !selected.length) return toast('請選取可見工單。', 'error')
  if (selected.some(item => state.value.orders.filter(row => row.woNo === item.woNo).length !== 1)) return toast('工單號存在重複，請重新查詢。', 'error')
  if (selected.length !== selectedWoNos.value.length) return toast('請重新選取可見工單。', 'error')
  const next = clone(state.value)
  let changed = 0
  let stoppedReason = ''
  for (const order of selected) {
    if (![0, -1, 2].includes(order.issueState)) { stoppedReason = `${order.woNo} 狀態不可刪除，依來源逐筆處理規則停止。`; break }
    const rows = next.details.filter((row) => row.woNo === order.woNo)
    if (order.issueState === 2 && rows.some((row) => row.woStatus !== 1)) { stoppedReason = `${order.woNo} 有已下線或其他狀態的明細，不可刪除。`; break }
    if (order.issueState === 2) {
      const target = next.orders.find((row) => row.woNo === order.woNo)
      if (target) target.issueState = -1
      changed += 1
      continue
    }
    next.orders = next.orders.filter((row) => row.woNo !== order.woNo)
    next.details = next.details.filter((row) => row.woNo !== order.woNo)
    next.planLogs = next.planLogs.filter((row) => row.woNo !== order.woNo)
    changed += 1
  }
  if (!changed) return
  if (!persist(next)) return
  runQuery()
  toast(`DEV 假資料已處理 ${changed} 張工單；Active 轉 Unused，Unfrozen／Unused 移除。${stoppedReason ? `後續停止：${stoppedReason}` : ''}資料庫端 Service／Core 對應仍需另核實。`, stoppedReason ? 'error' : 'success')
}
function deleteSelectedDetails() {
  if (!dev.value || !activeOrder.value || issueFilter.value !== 0) return toast('明細只允許在 Unfrozen 篩選狀態刪除。', 'error')
  if (!selectedDetails.value.length) return toast('請選取工單明細。', 'error')
  if (state.value.orders.filter(row => row.woNo === activeOrder.value?.woNo).length !== 1 || selectedDetails.value.some(item => state.value.details.filter(row => row.woNo === item.woNo && row.woItemNo === item.woItemNo).length !== 1)) return toast('工單或明細鍵重複，請重新查詢。', 'error')
  const woNo = activeOrder.value.woNo
  const keys = new Set(selectedDetails.value.map((row) => `${row.woNo}:${row.woItemNo}`))
  const next = clone(state.value)
  const left = next.details.filter((row) => row.woNo === woNo && !keys.has(`${row.woNo}:${row.woItemNo}`)).sort((a, b) => a.woItemNo - b.woItemNo)
  next.details = next.details.filter((row) => row.woNo !== woNo).concat(left.map((row, index) => ({ ...row, woItemNo: index + 1 })))
  if (!persist(next)) return
  selectedDetailKeys.value = []
  toast(`DEV 假資料已刪除 ${keys.size} 筆明細；來源會呼叫 ReArrangeWoItemOrder。`)
}
function openEdit(row: WorkOrderDetail) {
  if (!dev.value || !activeOrder.value || issueFilter.value !== 0 || selectedDetails.value.length !== 1 || selectedDetails.value[0] !== row) return toast('請選取一筆可見 Unfrozen 明細。', 'error')
  editDetail.value = clone(row); editSnapshot.value = JSON.stringify([activeOrder.value, row])
  editSopNo.value = row.pmSopNo
  editDate.value = dateOnly(row.pmEstDateTime)
}
function saveEdit() {
  if (!dev.value || !editDetail.value || !editSopNo.value || !editDate.value) return toast('請選 SOP 並設定預計日期。', 'error')
  const original = detailRows.value.find(row => row.woNo === editDetail.value?.woNo && row.woItemNo === editDetail.value?.woItemNo)
  if (!activeOrder.value || issueFilter.value !== 0 || state.value.orders.filter(row => row.woNo === activeOrder.value?.woNo).length !== 1 || state.value.details.filter(row => row.woNo === editDetail.value?.woNo && row.woItemNo === editDetail.value?.woItemNo).length !== 1 || JSON.stringify([activeOrder.value, original]) !== editSnapshot.value) return toast('原工單或明細已變更，請重新選取。', 'error')
  const next = clone(state.value)
  next.details = next.details.map((row) => row.woNo === editDetail.value?.woNo && row.woItemNo === editDetail.value?.woItemNo ? { ...row, pmSopNo: editSopNo.value, pmEstDateTime: `${editDate.value} 00:00:00` } : row)
  if (persist(next)) { editDetail.value = null; toast('DEV 明細已更新。') }
}
function showSop(pmSopNo: string) { if (!dev.value || createOpen.value || editDetail.value || confirmMode.value) return; sopNoForView.value = pmSopNo; sopOpen.value = true }
function selectedMutationSnapshot(mode: 'approve' | 'delete' | 'details'): string {
  return mode === 'details' ? JSON.stringify([activeOrder.value, selectedDetails.value]) : JSON.stringify(visibleOrders.value.filter(row => selectedWoNos.value.includes(row.woNo)).map(row => [row, state.value.details.filter(detail => detail.woNo === row.woNo)]))
}
function requestConfirm(mode: 'approve' | 'delete' | 'details'): void {
  if (!dev.value || createOpen.value || editDetail.value || sopOpen.value || confirmMode.value) return
  if (mode === 'details' ? (!activeOrder.value || !selectedDetails.value.length) : !selectedWoNos.value.length) return
  confirmSnapshot.value = selectedMutationSnapshot(mode); confirmMode.value = mode
}
function executeConfirm(): void {
  const mode = confirmMode.value
  if (!dev.value || !mode || selectedMutationSnapshot(mode) !== confirmSnapshot.value) { confirmMode.value = null; return toast('選取資料已變更，請重新確認。', 'error') }
  confirmMode.value = null
  if (mode === 'approve') approveSelected(); else if (mode === 'delete') deleteSelected(); else deleteSelectedDetails()
}
function typeName(value: OrderType) { return value === 0 ? 'PM Order' : 'REQ Order' }
function statusName(value: number) { return value === 0 ? 'Waiting Approve' : value === 1 ? 'Prepare Materials' : value === 2 ? 'Released' : value === 3 ? 'Finished' : value === 4 ? 'Phase Out' : `Status ${value}` }
</script>

<template>
  <section v-if="dev" class="accwo-page">
    <div :inert="createOpen || Boolean(editDetail) || sopOpen || Boolean(confirmMode)">
    <header class="page-head">
      <div><p class="eyebrow">PM099 · XX_PMACC_WOBASIS</p><h1>PM_ACC 配件保養工單開立</h1><p>PM 計畫轉工單或建立特殊需求工單；目前所有資料均為本機 DEV 假資料。</p></div>
      <div class="head-actions"><span class="dev-tag">{{ dev ? 'DEV PREVIEW' : '預覽停用' }}</span><button class="quiet" @click="emit('close')">返回</button></div>
    </header>

    <div class="source-note"><b>DEV 假資料</b><span>新增、核准、刪除與明細編輯只改瀏覽器 localStorage。WinForms 這幾個操作仍呼叫通用 PM Service/Core，資料表對應差異見模組規格。</span></div>

    <section class="panel filter-panel">
      <div class="status-tabs" role="tablist" aria-label="工單狀態">
        <button v-for="option in statusOptions" :key="option.value" :class="{ active: issueFilter === option.value }" @click="changeIssueFilter(option.value)">{{ option.label }} <small>{{ state.orders.filter(row => row.issueState === option.value).length }}</small></button>
      </div>
      <div class="query-line"><label>Work Order No<input v-model="searchWoNo" placeholder="輸入工單號" @keyup.enter="runQuery"></label><button class="primary" @click="runQuery">Query</button><button @click="openCreate">ADD</button><button :disabled="!selectedWoNos.length" @click="requestConfirm('approve')">Approve</button><button class="danger" :disabled="!selectedWoNos.length" @click="requestConfirm('delete')">Delete</button></div>
      <div v-if="statusMessage" class="message" :class="messageKind" role="status">{{ statusMessage }}</div>
    </section>

    <section class="panel grid-panel">
      <div class="panel-title"><h2>工單主檔</h2><span>{{ visibleOrders.length }} 筆</span></div>
      <div class="table-wrap"><table><thead><tr><th>選取</th><th>WONo</th><th>類型</th><th>IssueState</th><th>Description</th><th>Creator</th><th>CreateDate</th></tr></thead><tbody>
        <tr v-for="order in visibleOrders" :key="order.woNo" :class="{ chosen: selectedOrderNo === order.woNo }" @click="selectOrder(order)"><td><input type="checkbox" :checked="selectedWoNos.includes(order.woNo)" @click.stop @change="toggleOrder(order, $event)"></td><td class="mono">{{ order.woNo }}</td><td>{{ typeName(order.woType) }}</td><td><span class="state-pill" :class="`state-${String(order.issueState).replace('-', 'minus')}`">{{ statusLabels[order.issueState] }}</span></td><td>{{ order.description || '—' }}</td><td>{{ order.creator }}</td><td>{{ order.createDate }}</td></tr>
        <tr v-if="!visibleOrders.length"><td colspan="7" class="empty">沒有符合條件的工單。</td></tr>
      </tbody></table></div>
    </section>

    <section class="panel grid-panel detail-panel">
      <div class="panel-title"><div><h2>工單明細</h2><span v-if="activeOrder">{{ activeOrder.woNo }} · {{ typeName(activeOrder.woType) }}</span></div><div class="detail-actions"><button :disabled="issueFilter !== 0 || selectedDetails.length !== 1" @click="selectedDetails[0] && openEdit(selectedDetails[0])">Edit</button><button class="danger" :disabled="issueFilter !== 0 || !selectedDetails.length" @click="requestConfirm('details')">Delete Detail</button><button :disabled="!detailRows.length" @click="detailRows[0] && showSop(detailRows[0].pmSopNo)">Show SOP</button></div></div>
      <div class="table-wrap"><table><thead><tr><th>選取</th><th>WOItemNo</th><th>ACCNO</th><th>PMSOPNo</th><th>PMEstDateTime</th><th>WOStatus</th><th>ReleaseDate</th><th>FinishedDate</th><th>Executor</th><th>ExecuteDesc</th></tr></thead><tbody>
        <tr v-for="row in detailRows" :key="`${row.woNo}:${row.woItemNo}`"><td><input type="checkbox" :checked="selectedDetailKeys.includes(`${row.woNo}:${row.woItemNo}`)" @change="toggleDetail(row, $event)"></td><td>{{ row.woItemNo }}</td><td>{{ row.accNo }}</td><td><button class="link" @click="showSop(row.pmSopNo)">{{ row.pmSopNo }}</button><small v-if="row.pmAccSopNo" class="sub-id">{{ row.pmAccSopNo }} · PM {{ row.pmSerialNo }}</small></td><td>{{ row.pmEstDateTime }}</td><td>{{ statusName(row.woStatus) }}</td><td>{{ row.releaseDate || '—' }}</td><td>{{ row.finishedDate || '—' }}</td><td>{{ row.executor || '—' }}</td><td>{{ row.executeDesc || '—' }}</td></tr>
        <tr v-if="!detailRows.length"><td colspan="10" class="empty">選取工單後顯示明細。</td></tr>
      </tbody></table></div>
      <p class="grid-foot">PM 明細起始狀態為 Prepare Materials（1）；REQ 明細起始狀態為 Waiting Approve（0）。Edit／Delete Detail 僅在 Unfrozen 分頁啟用。</p>
    </section>

    </div>
    <div v-if="confirmMode" class="overlay"><section class="dialog small-dialog" role="dialog" aria-modal="true"><header><h2>{{ confirmMode === 'approve' ? '確認核准工單' : confirmMode === 'delete' ? '確認刪除工單' : '確認刪除明細' }}</h2></header><p>{{ confirmMode === 'details' ? selectedDetails.map(row => `${row.woNo} / ${row.woItemNo}`).join('、') : selectedWoNos.join('、') }}</p><footer><button @click="confirmMode = null">取消</button><button class="primary" @click="executeConfirm">確認</button></footer></section></div>
    <div v-if="createOpen" class="overlay" @click.self="createOpen = false"><section class="dialog create-dialog" role="dialog" aria-modal="true" aria-labelledby="create-title">
      <header class="dialog-head"><div><p class="eyebrow">ADD · PM_ACC</p><h2 id="create-title">建立配件保養工單</h2></div><button class="quiet" @click="createOpen = false">✕</button></header>
      <div class="dialog-meta"><label>Creator<input :value="currentUser" readonly></label><label>CreateDate<input :value="nowText()" readonly></label><label class="description-field">Description<input v-model="description" placeholder="工單說明（選填）"></label></div>
      <div class="type-tabs"><button :class="{ active: createType === 0 }" @click="createType = 0">PM Order · 保養計畫</button><button :class="{ active: createType === 1 }" @click="createType = 1">REQ Order · 特殊需求</button></div>

      <div v-if="createType === 0" class="create-body">
        <div class="subhead"><div><h3>可開立的保養計畫</h3><p>先查詢候選項目，勾選後加入暫存明細。</p></div><button class="primary" :disabled="!candidateSelection.length" @click="addSelectedPlans">加入所選計畫</button></div>
        <div class="plan-filters"><label>ACC No<input v-model="planFilters.accNo" placeholder="配件編號"></label><label>PM SOP No<input v-model="planFilters.pmSopNo" placeholder="SOP 編號"></label><label>預計日期起<input v-model="planFilters.from" type="date"></label><label>預計日期迄<input v-model="planFilters.to" type="date"></label><button class="primary plan-query" @click="runPlanQuery">Query Plans</button></div>
        <div class="table-wrap inner-table"><table><thead><tr><th>選取</th><th>SerialNo</th><th>配件</th><th>Accessory SOP</th><th>Frequency</th><th>PM SOP</th><th>PMEstDateTime</th></tr></thead><tbody><tr v-for="row in candidates" :key="row.serialNo"><td><input v-model="candidateSelection" type="checkbox" :value="row.serialNo"></td><td class="mono">{{ row.serialNo }}</td><td>{{ row.accNo }}</td><td>{{ row.pmAccSopNo }}</td><td>{{ row.frequencyNo }}</td><td>{{ row.pmSopNo }}</td><td>{{ row.pmEstDateTime }}</td></tr><tr v-if="!candidates.length"><td colspan="7" class="empty">沒有候選計畫。</td></tr></tbody></table></div>
        <h3 class="staged-title">暫存工單明細 <small>{{ stagedPlans.length }} 筆</small></h3>
        <div class="table-wrap inner-table"><table><thead><tr><th>WOItemNo</th><th>ACCNO</th><th>PMACCSOPNo</th><th>PMSerialNo</th><th>PMSOPNo</th><th>PMEstDateTime</th><th></th></tr></thead><tbody><tr v-for="row in stagedPlans" :key="row.serialNo"><td>{{ row.woItemNo }}</td><td>{{ row.accNo }}</td><td>{{ row.pmAccSopNo }}</td><td>{{ row.pmSerialNo }}</td><td>{{ row.pmSopNo }}</td><td>{{ row.pmEstDateTime }}</td><td><button class="link danger-text" @click="removeStagedPlan(row.serialNo)">Remove</button></td></tr><tr v-if="!stagedPlans.length"><td colspan="7" class="empty">尚未加入計畫；選取保養計畫並加入。</td></tr></tbody></table></div>
      </div>

      <div v-else class="create-body req-body">
        <div class="subhead"><div><h3>特殊需求明細</h3><p>配件限狀態 Active（2）或 Unused（-1）；SOP 由配件 SOP 清單選擇。</p></div></div>
        <div class="req-form"><label>配件<select v-model="requestAccNo"><option v-for="item in accessoryOptions" :key="item.accNo" :value="item.accNo">{{ item.accNo }} · {{ item.name }}（{{ item.state }}）</option></select></label><label>PM SOP<select v-model="requestSopNo"><option v-for="item in sopOptions" :key="item.pmSopNo" :value="item.pmSopNo">{{ item.pmSopNo }} · {{ item.name }}</option></select></label><label>預計日期<input v-model="requestDate" type="date"></label><button @click="addRequestDetail">加入明細</button></div>
        <div class="table-wrap inner-table"><table><thead><tr><th>WOItemNo</th><th>ACCNO</th><th>PMSOPNo</th><th>PMEstDateTime</th><th></th></tr></thead><tbody><tr v-for="row in stagedRequests" :key="row.key"><td>{{ row.woItemNo }}</td><td>{{ row.accNo }}</td><td>{{ row.pmSopNo }}</td><td>{{ row.pmEstDateTime }}</td><td><button class="link danger-text" @click="removeRequestDetail(row.key)">Remove</button></td></tr><tr v-if="!stagedRequests.length"><td colspan="5" class="empty">尚未加入 REQ 明細。</td></tr></tbody></table></div>
      </div>
      <p v-if="statusMessage && messageKind === 'error'" class="message error" role="alert">{{ statusMessage }}</p>
      <footer class="dialog-foot"><span>至少一筆明細才能建立；建立後會依 PM／REQ 分流狀態。</span><div><button class="quiet" @click="createOpen = false">Cancel</button><button class="primary" @click="createOrder">Confirm</button></div></footer>
    </section></div>

    <div v-if="editDetail" class="overlay" @click.self="editDetail = null"><section class="dialog small-dialog" role="dialog" aria-modal="true"><header class="dialog-head"><h2>編輯保養工單明細</h2><button class="quiet" @click="editDetail = null">✕</button></header><label>PM SOP<select v-model="editSopNo"><option v-for="item in sopOptions" :key="item.pmSopNo" :value="item.pmSopNo">{{ item.pmSopNo }} · {{ item.name }}</option></select></label><label>預計日期<input v-model="editDate" type="date"></label><p v-if="statusMessage && messageKind === 'error'" class="message error" role="alert">{{ statusMessage }}</p><footer class="dialog-foot"><span></span><div><button class="quiet" @click="editDetail = null">Cancel</button><button class="primary" @click="saveEdit">Apply</button></div></footer></section></div>
    <div v-if="sopOpen" class="overlay" @click.self="sopOpen = false"><section class="dialog small-dialog" role="dialog" aria-modal="true"><header class="dialog-head"><div><p class="eyebrow">唯讀 SOP</p><h2>{{ sopNoForView }}</h2></div><button class="quiet" @click="sopOpen = false">✕</button></header><div class="sop-card"><b>{{ sopName || 'DEV 範例作業程序' }}</b><p>標準作業：確認配件外觀與識別標籤；依保養要求完成清潔／檢查；記錄處理結果。</p><p>工具：無塵布、數位電表（DEV 範例）</p><p class="muted">SOP 明細是假資料；不連原 MES SOP 服務或檔案伺服器。</p></div><footer class="dialog-foot"><span></span><button class="quiet" @click="sopOpen = false">Close</button></footer></section></div>
  </section>
  <section v-else class="disabled-preview">PM_ACC 配件保養工單開立僅提供 Vite DEV 假資料預覽。</section>
</template>

<style scoped>
.accwo-page{height:100%;min-height:0;overflow:auto;padding:24px;background:#f4f7fb;color:#1f2937;font:13px/1.45 "Segoe UI",Arial,sans-serif}.page-head,.panel-title,.dialog-head,.subhead,.dialog-foot{display:flex;align-items:center;justify-content:space-between;gap:16px}.page-head{margin:0 0 16px}.page-head h1,.dialog-head h2,.panel-title h2,.subhead h3{margin:0;color:#152338}.page-head h1{font-size:24px}.page-head p{margin:5px 0 0;color:#69778a}.eyebrow{margin:0 0 3px;color:#3978b7;font-size:11px;font-weight:700;letter-spacing:.09em}.head-actions,.detail-actions{display:flex;align-items:center;gap:8px}.dev-tag{padding:5px 9px;border-radius:999px;background:#e0f2fe;color:#075985;font-size:10px;font-weight:800;letter-spacing:.08em}.source-note{display:flex;gap:10px;align-items:center;margin-bottom:14px;padding:10px 13px;border:1px solid #bfdbfe;border-radius:9px;background:#eff6ff;color:#31506d}.panel{margin-bottom:14px;padding:14px 16px;border:1px solid #dfe6ef;border-radius:12px;background:#fff;box-shadow:0 2px 8px #162b4608}.filter-panel{padding:0 14px 12px}.status-tabs,.type-tabs{display:flex;gap:4px;border-bottom:1px solid #e7edf4}.status-tabs button,.type-tabs button{border:0;border-radius:0;background:transparent;color:#6b7788}.status-tabs button{padding:12px 15px}.status-tabs button.active,.type-tabs button.active{border-bottom:2px solid #2875b8;color:#1d5f9a;font-weight:700}.status-tabs small{margin-left:4px;color:#8b97a6}.query-line{display:flex;align-items:flex-end;gap:8px;padding-top:12px}.query-line label{width:min(360px,40%)}label{display:flex;flex-direction:column;gap:5px;color:#526176;font-size:11px;font-weight:700}input,select{min-width:0;height:34px;padding:6px 9px;border:1px solid #cdd7e3;border-radius:6px;background:#fff;color:#253247;font:inherit}input[readonly]{background:#f4f6f8}button{height:34px;padding:0 12px;border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#34445a;font:600 12px inherit;cursor:pointer}button:hover:not(:disabled){border-color:#78a8d4;background:#f7fbff}button:disabled{opacity:.45;cursor:not-allowed}.primary{border-color:#2377b8;background:#277fbd;color:#fff}.primary:hover:not(:disabled){background:#196ca8;color:#fff}.danger{color:#b42318}.quiet{border-color:transparent;background:transparent}.message{margin-top:10px;padding:8px 10px;border-radius:6px;background:#eff6ff;color:#345b80}.message.error{background:#fff1f0;color:#ae2a21}.panel-title{margin-bottom:10px}.panel-title h2{font-size:15px}.panel-title>span,.panel-title div>span{color:#7b8797;font-size:11px}.table-wrap{width:100%;overflow:auto;border:1px solid #e4eaf1;border-radius:8px}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{padding:8px 9px;border-bottom:1px solid #edf1f5;text-align:left}th{position:sticky;top:0;background:#f6f8fb;color:#607087;font-size:10px;font-weight:700}tbody tr{cursor:pointer}tbody tr:hover{background:#f7fbff}tbody tr.chosen{background:#eaf4fc}.empty{text-align:center;color:#8a95a3;padding:18px}.mono{font-family:Consolas,monospace}.state-pill{display:inline-block;padding:2px 7px;border-radius:999px;background:#eef2f7;color:#516174;font-size:10px}.state-0{background:#fff4d6;color:#8a5b00}.state-1{background:#e7f1ff;color:#245d91}.state-2{background:#e5f6ed;color:#247247}.state-minus1{background:#f2eafb;color:#7042a0}.detail-panel .panel-title{align-items:flex-start}.detail-actions button{height:30px;padding:0 9px}.link{height:auto;padding:0;border:0;background:none;color:#246eaa;font:inherit;text-align:left}.link:hover:not(:disabled){background:none;text-decoration:underline}.danger-text{color:#b42318}.sub-id{display:block;color:#8b95a3;font-size:10px}.grid-foot{margin:8px 0 0;color:#7b8797;font-size:10px}.overlay{position:fixed;z-index:1000;inset:0;display:grid;place-items:center;padding:24px;background:#17283b66}.dialog{display:flex;max-height:92vh;flex-direction:column;overflow:hidden;border:1px solid #d7e0ea;border-radius:14px;background:#fff;box-shadow:0 24px 70px #10233d44}.create-dialog{width:min(1200px,96vw)}.small-dialog{width:min(540px,94vw);padding:18px;gap:12px}.dialog-head{flex:0 0 auto;padding:18px 20px;border-bottom:1px solid #e7edf4}.dialog-head h2{font-size:18px}.dialog-meta{display:grid;grid-template-columns:160px 210px 1fr;gap:12px;padding:14px 20px}.type-tabs{padding:0 20px}.type-tabs button{padding:10px 14px}.create-body{min-height:0;overflow:auto;padding:16px 20px}.subhead{margin-bottom:12px}.subhead h3,.staged-title{margin:0;color:#324258;font-size:13px}.subhead p{margin:3px 0 0;color:#8792a0;font-size:11px}.plan-filters{display:grid;grid-template-columns:repeat(4,minmax(120px,1fr));gap:10px;margin-bottom:12px}.plan-query{align-self:end}.inner-table{max-height:220px;margin-bottom:15px}.inner-table table{font-size:11px}.inner-table th,.inner-table td{padding:7px 8px}.staged-title{margin:12px 0 8px}.staged-title small{margin-left:5px;color:#8390a0}.req-body{min-height:320px}.req-form{display:grid;grid-template-columns:1fr 1fr 180px auto;align-items:end;gap:10px;margin:15px 0}.dialog-foot{flex:0 0 auto;padding:12px 20px;border-top:1px solid #e7edf4;color:#8390a0;font-size:10px}.dialog-foot>div{display:flex;gap:8px}.small-dialog .dialog-foot{padding:12px 0 0}.sop-card{padding:14px;border-radius:8px;background:#f7f9fc;color:#415168}.sop-card p{margin:9px 0 0}.muted{color:#8994a3;font-size:11px}@media(max-width:900px){.accwo-page{padding:14px}.page-head{align-items:flex-start}.query-line{flex-wrap:wrap}.query-line label{width:100%}.dialog-meta{grid-template-columns:1fr 1fr}.description-field{grid-column:1/-1}.plan-filters{grid-template-columns:1fr 1fr}.req-form{grid-template-columns:1fr 1fr}.detail-panel .panel-title{align-items:flex-start;flex-direction:column}}
.accwo-page button{font-family:inherit;font-size:12px;font-weight:600}
</style>
