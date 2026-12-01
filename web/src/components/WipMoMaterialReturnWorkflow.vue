<script setup lang="ts">
import { computed, ref } from 'vue'

type Scenario = 'success' | 'mes-fail' | 'erp-fail' | 'erp-timeout' | 'cancel-fail' | 'confirm-fail'
type RetryOutcome = 'success' | 'failure' | 'timeout' | 'confirm-fail'
type MaterialLine = {
  id: string
  moNo: string
  materialNo: string
  materialLotNo: string
  substituteMaterialNo: string
  opNo: string
  opOrder: number
  qty: number
  returnQty: number
  unitNo: string
  erpNo: string
  erpUnitNo: string
  materialType: string
  materialLevel: number
  inputDate: string
}
type ReturnLog = MaterialLine & {
  transactionId: string
  status: 0 | 1 | 2 | 3
  erpNo: string
  message: string
}
type RetryTicket = {
  transactionId: string
  sheetType: string
  creator: string
  createdAt: string
  requestXmlLabel: string
}
type HistoryRow = {
  time: string
  transactionId: string
  step: string
  state: string
  message: string
}

const props = defineProps<{ developmentPreview?: boolean }>()
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview === true)
const sheetTypes = ['DEV-WF-MR:工單退料', 'DEV-WF-RT:退料補拋']
const moChoices = [
  { moNo: 'DEV-MO-615-01', factoryNo: 'DEV-FAB-A', moTypeNo: '3' },
  { moNo: 'DEV-MO-615-02', factoryNo: 'DEV-FAB-B', moTypeNo: '6' },
]
const inventories = ['DEV-RAW-615-A', 'DEV-RAW-615-B']
const locators = ['DEV-LOC-615-01', 'DEV-LOC-615-02']
const fixtures = (): MaterialLine[] => [
  { id: '615-01', moNo: moChoices[0].moNo, materialNo: 'DEV-MTL-615-01', materialLotNo: 'DEV-LOT-615-A', substituteMaterialNo: 'DEV-MTL-615-01', opNo: 'DEV-OP-10', opOrder: 10, qty: 12, returnQty: 12, unitNo: 'PCS', erpNo: 'DEV-ERP-615-A', erpUnitNo: 'EA', materialType: 'RAW', materialLevel: 0, inputDate: '2026-11-28 09:15:00' },
  { id: '615-02', moNo: moChoices[0].moNo, materialNo: 'DEV-MTL-615-02', materialLotNo: 'DEV-LOT-615-B', substituteMaterialNo: 'DEV-MTL-615-02-SUB', opNo: 'DEV-OP-20', opOrder: 20, qty: 8.5, returnQty: 3, unitNo: 'M', erpNo: '', erpUnitNo: '', materialType: 'RAW', materialLevel: 0, inputDate: '2026-11-28 11:30:00' },
  { id: '615-03', moNo: moChoices[0].moNo, materialNo: 'DEV-PRD-615-03', materialLotNo: 'DEV-LOT-615-C', substituteMaterialNo: 'DEV-PRD-615-03', opNo: 'LOTCREATE', opOrder: 30, qty: 2, returnQty: 2, unitNo: 'PCS', erpNo: 'DEV-ERP-615-C', erpUnitNo: 'EA', materialType: 'PRODUCT', materialLevel: 1, inputDate: '2026-11-27 15:45:00' },
  { id: '615-04', moNo: moChoices[1].moNo, materialNo: 'DEV-MTL-615-04', materialLotNo: 'DEV-LOT-615-D', substituteMaterialNo: 'DEV-MTL-615-04', opNo: 'DEV-OP-10', opOrder: 10, qty: 5, returnQty: 5, unitNo: 'KG', erpNo: 'DEV-ERP-615-D', erpUnitNo: 'KG', materialType: 'RAW', materialLevel: 0, inputDate: '2026-11-29 08:40:00' },
]

const lines = ref<MaterialLine[]>(dev.value ? fixtures() : [])
const selectedIds = ref<string[]>([])
const form = ref({ sheetType: dev.value ? sheetTypes[0] : '', moNo: '', moQuery: '', factoryNo: '', moTypeNo: '', inventoryNo: dev.value ? inventories[0] : '', locatorNo: '' })
const scenario = ref<Scenario>('success')
const retryOutcome = ref<RetryOutcome>('success')
const retryFilter = ref('')
const retryTicketId = ref('')
const tickets = ref<RetryTicket[]>([])
const logs = ref<ReturnLog[]>([])
const history = ref<HistoryRow[]>([])
const view = ref<'return' | 'retry'>('return')
const message = ref('')
const messageKind = ref<'info' | 'error'>('info')
const transactionSequence = ref(1)
const queried = ref(false)

const moMatches = computed(() => {
  const query = form.value.moQuery.trim().toUpperCase()
  return moChoices.filter(item => !query || item.moNo.toUpperCase().startsWith(query))
})
const moLines = computed(() => queried.value ? lines.value.filter(line => line.moNo === form.value.moNo).sort((a, b) => a.opOrder - b.opOrder || a.opNo.localeCompare(b.opNo) || a.materialNo.localeCompare(b.materialNo) || a.materialLotNo.localeCompare(b.materialLotNo)) : [])
const selectedRows = computed(() => moLines.value.filter(line => selectedIds.value.includes(line.id)))
const selectedQty = computed(() => selectedRows.value.reduce((sum, line) => sum + (Number(line.returnQty) || 0), 0))
const filteredTickets = computed(() => tickets.value.filter(ticket => !retryFilter.value || ticket.transactionId.includes(retryFilter.value) || ticket.sheetType.includes(retryFilter.value)))
const activeTicket = computed(() => tickets.value.find(ticket => ticket.transactionId === retryTicketId.value) ?? null)
const activeLogs = computed(() => activeTicket.value ? logs.value.filter(log => log.transactionId === activeTicket.value?.transactionId) : [])
const scenarios: Record<Scenario, string> = {
  success: 'ERP 建單成功、MES 確認成功',
  'mes-fail': 'MES 預先退料失敗',
  'erp-fail': 'ERP 明確失敗、MES 還原成功',
  'erp-timeout': 'ERP 逾時、建立重拋票',
  'cancel-fail': 'ERP 失敗、MES 還原失敗',
  'confirm-fail': 'ERP 成功、MES 確認失敗',
}
const retryOutcomes: Record<RetryOutcome, string> = {
  success: '重拋成功、MES 確認成功',
  failure: '重拋明確失敗、MES 還原',
  timeout: '重拋逾時、保留票券',
  'confirm-fail': 'ERP 成功、MES 確認未完成',
}

function allowDev(): boolean {
  if (dev.value) return true
  messageKind.value = 'error'
  message.value = '此頁僅提供 DEV 假資料，未連接 WorkFlow ERP、MES API 或資料庫。'
  return false
}
function setMessage(text: string, kind: 'info' | 'error' = 'info'): void { message.value = text; messageKind.value = kind }
function selectMo(item: typeof moChoices[number]): void {
  form.value.moNo = item.moNo
  form.value.factoryNo = item.factoryNo
  form.value.moTypeNo = item.moTypeNo
  queried.value = false
  selectedIds.value = []
}
function selectMoByNo(moNo: string): void {
  const item = moChoices.find(candidate => candidate.moNo === moNo)
  if (item) selectMo(item)
}
function statusText(status: number): string {
  return ({ 0: '已確認退料', 1: '退料取消', 2: '待 ERP／待確認', 3: '待重拋' } as Record<number, string>)[status] ?? '未知'
}
function queryMaterial(): void {
  if (!allowDev()) return
  if (!form.value.moNo) { setMessage('請輸入工單條件並選取工單。', 'error'); return }
  queried.value = true
  selectedIds.value = []
  setMessage('已依工單載入 DEV Material State。退料數量可逐列修改。')
}
function nextTransactionId(): string {
  const now = new Date()
  const yearStart = new Date(now.getFullYear(), 0, 1)
  const week = Math.ceil((Math.floor((now.getTime() - yearStart.getTime()) / 86400000) + yearStart.getDay() + 1) / 7)
  const value = transactionSequence.value++
  return 'WF_MR_' + String(now.getFullYear()).slice(-2) + String(week).padStart(2, '0') + String(value).padStart(5, '0')
}
function logHistory(transactionId: string, step: string, state: string, text: string): void {
  history.value.unshift({ time: new Date().toLocaleString('sv-SE'), transactionId, step, state, message: text })
}
function groupKey(line: MaterialLine): string { return `${line.moNo}|${line.materialNo}|${line.materialLotNo}|${line.substituteMaterialNo}` }
function restoreTicket(transactionId: string): void {
  const restoreRows = logs.value.filter(log => log.transactionId === transactionId)
  for (const log of restoreRows) {
    const state = lines.value.find(line => groupKey(line) === groupKey(log))
    if (state) state.qty += log.qty
    else lines.value.push({ ...log, id: `restored-${transactionId}-${log.id}`, qty: log.qty, returnQty: log.qty })
  }
}
function applyReturn(): void {
  if (!allowDev()) return
  if (!form.value.sheetType) { setMessage('請選擇 WorkFlow 退料單別。', 'error'); return }
  if (!form.value.moNo) { setMessage('請選擇工單。', 'error'); return }
  if (!form.value.inventoryNo) { setMessage('請選擇 RAW 庫房。', 'error'); return }
  if (!form.value.locatorNo) { setMessage('請選擇儲位。', 'error'); return }
  if (!selectedRows.value.length) { setMessage('請至少勾選一筆工單用料。', 'error'); return }
  const invalid = selectedRows.value.find(line => !Number.isFinite(Number(line.returnQty)) || Number(line.returnQty) <= 0 || Number(line.returnQty) > line.qty)
  if (invalid) { setMessage(`DEV 檢查：${invalid.materialNo} 退料量必須大於 0 且不超過現況 ${invalid.qty}。原 Form 只檢查超過 Qty，未檢查 0／負數。`, 'error'); return }
  if (scenario.value === 'mes-fail') { setMessage('DEV 模擬 MES 預先退料失敗；尚未呼叫 ERP，Material State 不變。', 'error'); logHistory('—', 'MES UnConform', 'Fail', '未建立退料 log，ERP 未呼叫。'); return }

  const transactionId = nextTransactionId()
  const batch = selectedRows.value.map(line => ({ ...line, returnQty: Number(line.returnQty) }))
  const grouped = new Map<string, MaterialLine>()
  for (const line of batch) {
    const key = groupKey(line)
    const existing = grouped.get(key)
    if (existing) existing.returnQty += line.returnQty
    else grouped.set(key, { ...line })
  }
  const newLogs = [...grouped.values()].map(line => ({ ...line, qty: line.returnQty, transactionId, status: 2 as const, erpNo: '', message: 'MES 已先扣料；待 WorkFlow ERP 結果' }))
  logs.value.unshift(...newLogs)
  for (const line of grouped.values()) {
    const state = lines.value.find(item => groupKey(item) === groupKey(line))
    if (state) state.qty -= line.returnQty
  }
  lines.value = lines.value.filter(line => line.qty > 0)
  logHistory(transactionId, 'MES UnConform', 'Status 2', '先寫退料 log 並從 Material State 扣除退料量。')

  if (scenario.value === 'erp-timeout') {
    tickets.value.unshift({ transactionId, sheetType: form.value.sheetType.split(':')[0], creator: 'DEV_USER', createdAt: new Date().toLocaleString('sv-SE'), requestXmlLabel: 'DEV 原始 WorkFlow RequestXML（頁面不顯示／不記錄真實內容）' })
    logs.value.filter(log => log.transactionId === transactionId).forEach(log => { log.status = 3; log.message = 'ERP 結果逾時；等待重拋' })
    logHistory(transactionId, 'WorkFlow XMLAdapter', 'Unknown / Status 3', '保留扣料與原始 XML 重拋票，等待查明 ERP 是否已受理。')
    setMessage('ERP 呼叫逾時：DEV 保留 MES 扣料、Status=3 與待重拋票。避免直接重建新單。', 'error')
  } else if (scenario.value === 'erp-fail' || scenario.value === 'cancel-fail') {
    logHistory(transactionId, 'WorkFlow XMLAdapter', 'Fail', 'ERP 明確回覆失敗。')
    if (scenario.value === 'erp-fail') {
      restoreTicket(transactionId)
      logs.value.filter(log => log.transactionId === transactionId).forEach(log => { log.status = 1; log.message = 'ERP 失敗；MES Material State 已還原' })
      logHistory(transactionId, 'MES Cancel', 'Status 1', '退料量加回 Material State；無重拋票。')
      setMessage('ERP 明確失敗，DEV 模擬 MES 還原成功；原生 helper 的交易原子性未證實。', 'info')
    } else {
      logHistory(transactionId, 'MES Cancel', 'Unknown', '還原呼叫失敗；原生 Form 會顯示錯誤，但仍清理並刷新畫面。')
      setMessage('ERP 失敗且 MES 還原失敗；狀態需要人工對帳。', 'error')
    }
  } else if (scenario.value === 'confirm-fail') {
    logs.value.filter(log => log.transactionId === transactionId).forEach(log => { log.message = 'ERP 已成功；MES ConfirmState 未確認' })
    logHistory(transactionId, 'WorkFlow XMLAdapter', 'Success', 'DEV ERP 回傳 ERPNo，TC028 由 MES TransactionID 關聯。')
    logHistory(transactionId, 'MES ConfirmState', 'Pending / Status 2', '確認呼叫失敗；原生呼叫端未把結果回傳為明確失敗。')
    setMessage('ERP 已建單，但 MES 確認狀態未完成；請以交易編號對帳。', 'error')
  } else {
    logs.value.filter(log => log.transactionId === transactionId).forEach(log => { log.status = 0; log.erpNo = 'DEV-WF-ERP-' + transactionSequence.value.toString().padStart(5, '0'); log.message = 'ERP 已建單；MES 確認完成' })
    logHistory(transactionId, 'WorkFlow XMLAdapter', 'Success', 'ERP 已回傳單號；送 MES ConfirmState 更新 Status=0 並刪除重拋票。')
    logHistory(transactionId, 'MES ConfirmState', 'Status 0', 'DEV 模擬成功，ERP 單號寫回 MaterialReturnNo。')
    setMessage('DEV 模擬退料完成；MES 先扣料，再由 WorkFlow ERP 確認。')
  }
  selectedIds.value = []
  queried.value = false
}
function retryTicket(ticket: RetryTicket): void {
  if (!allowDev()) return
  const logsForTicket = logs.value.filter(log => log.transactionId === ticket.transactionId)
  if (!logsForTicket.length) { setMessage('找不到此交易的 DEV 退料明細；請先對帳。', 'error'); return }
  if (retryOutcome.value === 'timeout') {
    logHistory(ticket.transactionId, 'WorkFlow 重拋', 'Unknown / Status 3', '仍逾時；票券保留供稍後再查。')
    setMessage('ERP 重拋仍逾時，保留原票券與 MES 狀態。', 'error')
    return
  }
  if (retryOutcome.value === 'failure') {
    restoreTicket(ticket.transactionId)
    logsForTicket.forEach(log => { log.status = 1; log.message = '重拋明確失敗；MES Material State 已還原' })
    tickets.value = tickets.value.filter(item => item.transactionId !== ticket.transactionId)
    retryTicketId.value = ''
    logHistory(ticket.transactionId, 'WorkFlow 重拋', 'Fail', '明確失敗，依 MES cancel 還原用料並刪除票券。')
    setMessage('重拋明確失敗；DEV 模擬取消退料並從待辦移除。')
    return
  }
  logsForTicket.forEach(log => { log.message = 'ERP 已回覆成功；MES ConfirmState 待核對' })
  logHistory(ticket.transactionId, 'WorkFlow 重拋', 'Success', 'ERP 回傳新單號。')
  if (retryOutcome.value === 'confirm-fail') {
    logHistory(ticket.transactionId, 'MES ConfirmState', 'Unknown', 'ERP 已成功；MES 狀態確認失敗，需核對票券是否已刪除。')
    setMessage('ERP 已成功，但 MES 確認更新失敗；原 helper 的兩句 SQL 原子性未證實。', 'error')
    return
  }
  const erpNo = 'DEV-WF-ERP-' + transactionSequence.value.toString().padStart(5, '0')
  logsForTicket.forEach(log => { log.status = 0; log.erpNo = erpNo; log.message = 'ERP 已確認；Status=0' })
  tickets.value = tickets.value.filter(item => item.transactionId !== ticket.transactionId)
  retryTicketId.value = ''
  logHistory(ticket.transactionId, 'MES ConfirmState', 'Status 0', `ERPNo ${erpNo} 寫回 log，票券移除。`)
  setMessage('待重拋交易已完成。')
}
function resetPreview(): void {
  lines.value = dev.value ? fixtures() : []
  selectedIds.value = []
  tickets.value = []
  logs.value = []
  history.value = []
  transactionSequence.value = 1
  queried.value = false
  retryTicketId.value = ''
  retryFilter.value = ''
  scenario.value = 'success'
  retryOutcome.value = 'success'
  form.value = { sheetType: dev.value ? sheetTypes[0] : '', moNo: '', moQuery: '', factoryNo: '', moTypeNo: '', inventoryNo: dev.value ? inventories[0] : '', locatorNo: '' }
  setMessage('已還原 WP615 DEV 假資料。')
}
</script>

<template>
  <section class="wp615-page">
    <header class="page-head">
      <div><p class="eyebrow">WIP · WORKFLOW ERP · WP615</p><h1>工單退料至 WorkFlow ERP</h1><p class="subtitle">MES 先預扣退料，再送 WorkFlow；ERP 逾時保留重拋資料</p></div>
      <div class="head-actions"><span class="dev-pill">{{ dev ? 'DEV 假資料' : 'Production 未接線' }}</span><button type="button" @click="emit('close')">Close (&amp;X)</button></div>
    </header>

    <section class="source-strip"><span><b>Form</b> frmMOMaterialReturnERP_WF</span><span><b>ERP</b> WFMESService.XMLAdapter</span><span><b>MES EAI</b> MOIssueReturn_WF_UnConform</span><span><b>Core</b> clsOE.MOIssueReturn_WF_UnConform</span><span><b>Retry</b> MESTicketType=2</span></section>

    <nav class="tabs"><button type="button" :class="{ active: view === 'return' }" @click="view = 'return'">工單退料</button><button type="button" :class="{ active: view === 'retry' }" @click="view = 'retry'">ERP 待重拋 <b>{{ tickets.length }}</b></button><button type="button" class="reset" :disabled="!dev" @click="resetPreview">還原 DEV</button></nav>

    <template v-if="view === 'return'">
      <fieldset class="panel form-grid"><legend>退料條件</legend>
        <label><span>WorkFlow Sheet Type *</span><select v-model="form.sheetType" :disabled="!dev"><option value="">請選擇</option><option v-for="sheet in sheetTypes" :key="sheet">{{ sheet }}</option></select></label>
        <label><span>MES Transaction ID</span><input value="Confirm 時依 WF_MR_ 周別流水號產生" readonly></label>
        <label><span>MO No *</span><div class="query-row"><input v-model="form.moQuery" placeholder="完整工單或前綴" :disabled="!dev"><button type="button" :disabled="!dev" @click="setMessage(moMatches.length ? '選取下方候選工單。' : '查無 DEV 工單。')">查詢</button></div>
          <select v-model="form.moNo" :disabled="!dev" @change="selectMoByNo(form.moNo)"><option value="">選擇候選工單</option><option v-for="mo in moMatches" :key="mo.moNo" :value="mo.moNo">{{ mo.moNo }}</option></select>
        </label>
        <label><span>Factory No</span><input v-model="form.factoryNo" readonly></label><label><span>MO Type</span><input v-model="form.moTypeNo" readonly></label>
        <label><span>RAW Inventory *</span><select v-model="form.inventoryNo" :disabled="!dev"><option value="">請選擇</option><option v-for="item in inventories" :key="item">{{ item }}</option></select></label>
        <label><span>Locator No *</span><select v-model="form.locatorNo" :disabled="!dev"><option value="">請選擇</option><option v-for="item in locators" :key="item">{{ item }}</option></select></label>
        <button type="button" class="primary load-button" :disabled="!dev" @click="queryMaterial">載入工單用料</button>
      </fieldset>

      <section class="panel grid-panel"><div class="section-title"><div><h2>Material Selected</h2><p>工單 {{ form.moNo || '—' }} · ReturnQty 可編輯；Selected {{ selectedRows.length }} 筆／{{ selectedQty }}</p></div><button type="button" :disabled="!dev || !moLines.length" @click="selectedIds = selectedIds.length === moLines.length ? [] : moLines.map(line => line.id)">{{ selectedIds.length === moLines.length && moLines.length ? '取消全選' : '全選' }}</button></div>
        <div class="table-wrap"><table><thead><tr><th>Select</th><th>Material No</th><th>Lot No</th><th>OP No</th><th>Qty</th><th>ReturnQty</th><th>ERP Unit</th><th>Type</th><th>Input Date</th></tr></thead><tbody>
          <tr v-for="line in moLines" :key="line.id" :class="{ chosen: selectedIds.includes(line.id) }"><td><input v-model="selectedIds" type="checkbox" :value="line.id" :disabled="!dev"></td><td>{{ line.materialNo }}<small>替代料 {{ line.substituteMaterialNo }}</small></td><td>{{ line.materialLotNo }}</td><td>{{ line.opNo }}</td><td class="num">{{ line.qty }}</td><td><input v-model.number="line.returnQty" class="qty-input" type="number" min="0" :max="line.qty" step="0.0001" :disabled="!dev"></td><td>{{ line.erpUnitNo || line.unitNo }}</td><td>{{ line.materialType }}</td><td>{{ line.inputDate }}</td></tr>
          <tr v-if="!moLines.length"><td colspan="9" class="empty">{{ queried ? '此 MO 沒有可退用料' : '輸入工單條件，選取工單後載入' }}</td></tr>
        </tbody></table></div>
      </section>

      <section class="panel workflow-panel"><div class="section-title"><div><h2>退料提交</h2><p>MES Status 2 → WorkFlow ERP XMLAdapter → Status 0；逾時轉 Status 3</p></div><div class="actions"><label><span>DEV 結果</span><select v-model="scenario" :disabled="!dev"><option v-for="(label, key) in scenarios" :key="key" :value="key">{{ label }}</option></select></label><button type="button" class="primary" :disabled="!dev" @click="applyReturn">Confirm Return</button></div></div><div class="summary"><span>Sheet {{ form.sheetType.split(':')[0] || '—' }}</span><span>MO {{ form.moNo || '—' }}</span><span>Inventory {{ form.inventoryNo || '—' }}</span><span>Locator {{ form.locatorNo || '—' }}</span><span>ReturnQty {{ selectedQty }}</span></div>
      </section>
    </template>

    <template v-else>
      <section class="panel retry-panel"><div class="section-title"><div><h2>待重拋退料單</h2><p>原生依 MESTicketType=2 讀 ERPReThrowTicket，按原 RequestXML 再送 WorkFlow。</p></div><div class="actions"><input v-model="retryFilter" placeholder="單別或 MES Transaction ID" :disabled="!dev"><label><span>DEV 重拋結果</span><select v-model="retryOutcome" :disabled="!dev"><option v-for="(label, key) in retryOutcomes" :key="key" :value="key">{{ label }}</option></select></label></div></div>
        <div class="split-grid"><div class="table-wrap"><table><thead><tr><th>ERP Sheet Type</th><th>MES Ticket No</th><th>Creator</th><th>Create Date</th><th>重拋</th></tr></thead><tbody><tr v-for="ticket in filteredTickets" :key="ticket.transactionId" :class="{ chosen: retryTicketId === ticket.transactionId }" @click="retryTicketId = ticket.transactionId"><td>{{ ticket.sheetType }}</td><td>{{ ticket.transactionId }}</td><td>{{ ticket.creator }}</td><td>{{ ticket.createdAt }}</td><td><button type="button" :disabled="!dev" @click.stop="retryTicket(ticket)">用原 XML 重拋</button></td></tr><tr v-if="!filteredTickets.length"><td colspan="5" class="empty">目前沒有 DEV 重拋票券；可先模擬 ERP 逾時。</td></tr></tbody></table></div>
          <div class="table-wrap details"><h3>MO Material To ERP Log · {{ activeTicket?.transactionId || '選取票券' }}</h3><p v-if="activeTicket" class="xml-note">{{ activeTicket.requestXmlLabel }}</p><table><thead><tr><th>MO</th><th>Material</th><th>Lot</th><th>Qty</th><th>Status</th></tr></thead><tbody><tr v-for="log in activeLogs" :key="log.id"><td>{{ log.moNo }}</td><td>{{ log.materialNo }}</td><td>{{ log.materialLotNo }}</td><td class="num">{{ log.qty }}</td><td>{{ log.status }} · {{ statusText(log.status) }}</td></tr><tr v-if="!activeLogs.length"><td colspan="5" class="empty">選取票券檢視退料明細</td></tr></tbody></table></div>
        </div>
      </section>
    </template>

    <section class="panel history-panel"><div class="section-title"><div><h2>DEV 模擬歷程</h2><p>不包含原始 WorkFlow XML；此頁不接真實 ERP 或 MES。</p></div></div><div class="table-wrap"><table><thead><tr><th>時間</th><th>MES Transaction ID</th><th>階段</th><th>狀態</th><th>結果</th></tr></thead><tbody><tr v-for="(row, index) in history" :key="row.transactionId + row.step + index"><td>{{ row.time }}</td><td>{{ row.transactionId }}</td><td>{{ row.step }}</td><td>{{ row.state }}</td><td>{{ row.message }}</td></tr><tr v-if="!history.length"><td colspan="5" class="empty">尚無 DEV 退料歷程</td></tr></tbody></table></div></section>
    <p v-if="message" class="feedback" :class="messageKind" role="status">{{ message }}</p>
    <footer class="boundary">DEV only：模擬 `TBLOEMOMATERIALTOERPLOG` Status 2／3／0／1 及 `TBLERPReThrowTicket` MESTicketType=2；完全使用記憶體假資料。Production 不連 WorkFlow XMLAdapter、MES EAI 或資料庫。</footer>
  </section>
</template>

<style scoped>
.wp615-page{height:100%;min-height:620px;display:flex;flex-direction:column;gap:8px;overflow:auto;padding:10px 12px;background:#f5f6f8;color:#253142;font:12px/1.4 "Segoe UI",Arial,sans-serif;box-sizing:border-box}.page-head{display:flex;justify-content:space-between;align-items:flex-start;gap:12px}.eyebrow{margin:0;color:#748195;font-size:10px;letter-spacing:.08em}.page-head h1{margin:2px 0;font-size:20px;font-weight:600}.subtitle{margin:2px 0;color:#687486}.head-actions,.tabs,.actions,.section-title{display:flex;align-items:center;justify-content:space-between;gap:8px}.dev-pill{padding:5px 9px;border:1px solid #e5d09a;border-radius:12px;background:#fff7df;color:#795c18;font-size:11px}.head-actions button,.panel button,.tabs button{height:29px;padding:0 10px;border:1px solid #aeb6c2;border-radius:3px;background:linear-gradient(#fff,#f3f5f6);color:#263548;font:inherit;cursor:pointer;white-space:nowrap}.panel button:disabled,.tabs button:disabled{opacity:.5;cursor:not-allowed}.source-strip{display:flex;gap:6px;flex-wrap:wrap}.source-strip span,.panel{border:1px solid #c8ced7;border-radius:3px;background:#fff;box-shadow:0 1px 2px #1520310d}.source-strip span{padding:4px 7px;color:#667386;font-size:10px}.source-strip b{margin-right:4px;color:#34445c}.tabs{justify-content:flex-start}.tabs .active{background:#e7eef8;color:#294a74;border-color:#9daec5}.tabs .reset{margin-left:auto}.tabs b{padding-left:5px;color:#735a22}.panel{min-width:0;padding:8px 9px}.form-grid{display:grid;grid-template-columns:repeat(4,minmax(150px,1fr));gap:7px;margin:0}.form-grid legend{padding:0 5px;color:#435066;font-weight:600}.form-grid label,.actions label{display:flex;flex-direction:column;gap:3px;min-width:0}.form-grid label span,.actions label span{color:#5c6674;font-size:10px}.form-grid input,.form-grid select,.actions input,.actions select{height:27px;min-width:0;padding:3px 6px;border:1px solid #aeb6c2;border-radius:2px;background:#fff;color:#243246;font:inherit}.query-row{display:flex;gap:4px}.query-row input{flex:1;min-width:0}.query-row button{height:27px!important}.load-button{align-self:end}.primary{border-color:#426a9c!important;background:#4c76aa!important;color:#fff!important}.grid-panel,.retry-panel,.history-panel,.workflow-panel{display:flex;flex-direction:column;gap:7px}.section-title h2{margin:0;font-size:13px;color:#334156}.section-title p{margin:1px 0 0;color:#718095;font-size:10px}.table-wrap{min-height:60px;max-height:270px;overflow:auto;border:1px solid #d5dae1}.table-wrap table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:10px}.table-wrap th,.table-wrap td{padding:4px 6px;border:1px solid #d2d8e0;text-align:left}.table-wrap th{position:sticky;top:0;z-index:1;background:#eef1f5;color:#48566a}.table-wrap tbody tr:hover td{background:#f3f7fb}.table-wrap tbody tr.chosen td{background:#fff0ad}.table-wrap small{display:block;color:#7b8795;font-size:9px}.num{text-align:right!important}.qty-input{width:86px;padding:3px 5px;border:1px solid #d7ad55;border-radius:2px;background:#fffbea;font:inherit;text-align:right}.empty{text-align:center!important;color:#828d9b!important;padding:12px!important}.workflow-panel{gap:7px}.actions{justify-content:flex-end;flex-wrap:wrap}.actions label{min-width:190px}.summary{display:flex;gap:6px;flex-wrap:wrap}.summary span{padding:3px 7px;border:1px solid #d8dde4;border-radius:10px;background:#f7f8fa;color:#5c6879;font-size:10px}.split-grid{display:grid;grid-template-columns:minmax(0,1.15fr) minmax(0,1fr);gap:8px}.details h3{margin:0;padding:5px 7px;background:#eef1f5;font-size:11px}.xml-note{margin:0;padding:5px 7px;color:#6b5833;background:#fff7e4;font-size:10px}.history-panel .table-wrap{max-height:140px}.feedback{margin:0;padding:6px 8px;border-radius:3px;font-size:11px}.feedback.info{color:#25623d;background:#edf8f0;border:1px solid #bbddc4}.feedback.error{color:#922d26;background:#fff0ef;border:1px solid #e7c1bd}.boundary{margin:0;color:#876b2d;font-size:10px}@media(max-width:1050px){.form-grid{grid-template-columns:repeat(2,minmax(140px,1fr))}.split-grid{grid-template-columns:1fr}}
</style>
