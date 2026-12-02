<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type ExecutionState = 'SUCCESS' | 'FAIL'
type AlertEventStatus = 0 | 1 | 2 | 3
type ExecutionLog = {
  fixtureId: string
  informationId: string
  logId: string
  alertEventId: string
  alertEventName: string
  executeState: ExecutionState
  alertEventStatus: AlertEventStatus
  startTime: string
  endTime: string
  runTime: number | null
  returnMsg: string
  closeOperator: string
  alertCreator: string
  hasActiveState: boolean
}
type QuerySnapshot = {
  alertEventName: string
  alertEventId: string
  logId: string
  executeState: string
  alertEventStatus: string
  closeOperator: string
  useTimeRange: boolean
  fromTime: string
  toTime: string
}
type PendingAction = 'close' | 'pause' | 'resume'
type PendingConfirmation = { action: PendingAction; fixtureId: string; informationId: string; alertEventId: string; logId: string; status: AlertEventStatus }

const props = withDefaults(defineProps<{ developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const currentUserNo = 'DEV-1001'
const pad = (value: number) => String(value).padStart(2, '0')
function formatLocalInput(value: Date) {
  return `${value.getFullYear()}-${pad(value.getMonth() + 1)}-${pad(value.getDate())}T${pad(value.getHours())}:${pad(value.getMinutes())}:${pad(value.getSeconds())}`
}
function formatLocalText(value: Date) {
  return formatLocalInput(value).replace('T', ' ')
}
const now = new Date()
const oneMonthAgo = new Date(now)
const originalDay = oneMonthAgo.getDate()
oneMonthAgo.setDate(1)
oneMonthAgo.setMonth(oneMonthAgo.getMonth() - 1)
const lastDayOfPreviousMonth = new Date(oneMonthAgo.getFullYear(), oneMonthAgo.getMonth() + 1, 0).getDate()
oneMonthAgo.setDate(Math.min(originalDay, lastDayOfPreviousMonth))
oneMonthAgo.setHours(0, 0, 0, 0)
const fromTime = ref(formatLocalInput(oneMonthAgo))
const toTime = ref(formatLocalInput(new Date(now.getFullYear(), now.getMonth(), now.getDate(), 23, 59, 59)))
const useTimeRange = ref(false)
const alertEventName = ref('')
const alertEventId = ref('')
const logId = ref('')
const executeState = ref('')
const alertEventStatus = ref('')
const closeOperator = ref('')
const querySnapshot = ref<QuerySnapshot | null>(null)
const selectedFixtureId = ref('')
const feedback = ref('')
const validationError = ref('')
const pendingAction = ref<PendingConfirmation | null>(null)

const eventNames = ['設備停機時間超過', '未結案 ERF 提醒', '配件狀態異常', '工單進度警示']
const executeStateOptions: { value: ExecutionState; label: string }[] = [
  { value: 'SUCCESS', label: '成功' },
  { value: 'FAIL', label: '失敗' },
]
const statusOptions: { value: AlertEventStatus; label: string }[] = [
  { value: 0, label: '執行中' },
  { value: 1, label: '暫停中' },
  { value: 2, label: '手動關閉' },
  { value: 3, label: '自動關閉' },
]
const fixtureDay = formatLocalText(now).slice(0, 10)
const fixtures = ref<ExecutionLog[]>([
  { fixtureId: 'fixture-duplicate', informationId: 'INFO-0008', logId: 'RUN-DUPLICATE-0008', alertEventId: 'EVT-DUPLICATE', alertEventName: '設備停機時間超過', executeState: 'FAIL', alertEventStatus: 1, startTime: `${fixtureDay} 17:12:00`, endTime: '', runTime: null, returnMsg: 'DEV 合成：相同 InformationID 的另一筆記錄，用於辨識選取目標。', closeOperator: '', alertCreator: 'DEV-1001', hasActiveState: true },
  { fixtureId: 'fixture-0008', informationId: 'INFO-0008', logId: 'RUN-20261202-0008', alertEventId: 'EVT-0001', alertEventName: '設備停機時間超過', executeState: 'SUCCESS', alertEventStatus: 0, startTime: `${fixtureDay} 16:12:00`, endTime: '', runTime: null, returnMsg: '警示通知執行中；已通知 EQP-ENG。', closeOperator: '', alertCreator: 'DEV-1001', hasActiveState: true },
  { fixtureId: 'fixture-0007', informationId: 'INFO-0007', logId: 'RUN-20261202-0007', alertEventId: 'EVT-0002', alertEventName: '未結案 ERF 提醒', executeState: 'FAIL', alertEventStatus: 1, startTime: `${fixtureDay} 15:25:00`, endTime: '', runTime: null, returnMsg: 'DEV 合成錯誤：通知通道逾時，等待管理者恢復。', closeOperator: '', alertCreator: 'DEV-2044', hasActiveState: true },
  { fixtureId: 'fixture-0006', informationId: 'INFO-0006', logId: 'RUN-20261202-0006', alertEventId: 'EVT-0003', alertEventName: '配件狀態異常', executeState: 'SUCCESS', alertEventStatus: 2, startTime: `${fixtureDay} 13:10:00`, endTime: `${fixtureDay} 13:45:20`, runTime: 2120, returnMsg: '警示已手動關閉。', closeOperator: 'DEV-1001', alertCreator: 'DEV-1001', hasActiveState: false },
  { fixtureId: 'fixture-0005', informationId: 'INFO-0005', logId: 'RUN-20261202-0005', alertEventId: 'EVT-0001', alertEventName: '設備停機時間超過', executeState: 'SUCCESS', alertEventStatus: 3, startTime: `${fixtureDay} 11:20:00`, endTime: `${fixtureDay} 11:45:00`, runTime: 25, returnMsg: '條件不再符合，循環分級警示自動關閉。', closeOperator: 'IMES', alertCreator: 'DEV-2044', hasActiveState: false },
  { fixtureId: 'fixture-0004', informationId: 'INFO-0004', logId: 'RUN-20261202-0004', alertEventId: 'EVT-0004', alertEventName: '工單進度警示', executeState: 'FAIL', alertEventStatus: 2, startTime: `${fixtureDay} 09:05:00`, endTime: `${fixtureDay} 09:22:16`, runTime: 1036, returnMsg: 'DEV 合成錯誤：查詢來源暫時無法使用。', closeOperator: 'DEV-1001', alertCreator: 'DEV-1001', hasActiveState: false },
])

const resultRows = computed(() => {
  const query = querySnapshot.value
  if (!usesDevelopmentPreview.value || !query) return []
  const start = query.useTimeRange ? new Date(query.fromTime).getTime() : Number.NEGATIVE_INFINITY
  const end = query.useTimeRange ? new Date(query.toTime).getTime() : Number.POSITIVE_INFINITY
  return fixtures.value.filter((row) => {
    const rowTime = new Date(row.startTime.replace(' ', 'T')).getTime()
    if (rowTime < start || rowTime > end) return false
    if (query.alertEventName && row.alertEventName !== query.alertEventName) return false
    if (query.alertEventId && !row.alertEventId.toLowerCase().includes(query.alertEventId.toLowerCase())) return false
    if (query.logId && !row.logId.toLowerCase().includes(query.logId.toLowerCase())) return false
    if (query.executeState && row.executeState !== query.executeState) return false
    if (query.alertEventStatus && row.alertEventStatus !== Number(query.alertEventStatus)) return false
    if (query.closeOperator && row.closeOperator !== query.closeOperator) return false
    return true
  }).sort((a, b) => b.startTime.localeCompare(a.startTime) || b.logId.localeCompare(a.logId))
})
const selectedRow = computed(() => resultRows.value.find((row) => row.fixtureId === selectedFixtureId.value) ?? null)
const actionStatusLabel = computed(() => pendingAction.value?.action === 'close' ? '手動關閉' : pendingAction.value?.action === 'pause' ? '暫停' : '繼續')
const canClose = computed(() => Boolean(selectedRow.value && [0, 1].includes(selectedRow.value.alertEventStatus)))
const canPause = computed(() => selectedRow.value?.alertEventStatus === 0)
const canResume = computed(() => selectedRow.value?.alertEventStatus === 1)

function statusLabel(value: number) {
  return statusOptions.find((item) => item.value === value)?.label ?? `未知狀態 (${value})`
}
function currentQuery(): QuerySnapshot {
  return {
    alertEventName: alertEventName.value,
    alertEventId: alertEventId.value.trim(),
    logId: logId.value.trim(),
    executeState: executeState.value,
    alertEventStatus: alertEventStatus.value,
    closeOperator: closeOperator.value.trim(),
    useTimeRange: useTimeRange.value,
    fromTime: useTimeRange.value ? fromTime.value : '',
    toTime: useTimeRange.value ? toTime.value : '',
  }
}
const queryChanged = computed(() => querySnapshot.value !== null && JSON.stringify(currentQuery()) !== JSON.stringify(querySnapshot.value))

watch(usesDevelopmentPreview, (enabled) => {
  if (!enabled) {
    pendingAction.value = null
    resetQuery()
    feedback.value = ''
  }
}, { flush: 'sync' })

function queryLogs() {
  if (!usesDevelopmentPreview.value || pendingAction.value) return
  validationError.value = ''
  feedback.value = ''
  if (useTimeRange.value) {
    const from = new Date(fromTime.value).getTime()
    const to = new Date(toTime.value).getTime()
    if (!fromTime.value || !toTime.value || !Number.isFinite(from) || !Number.isFinite(to) || from > to) {
      querySnapshot.value = null
      selectedFixtureId.value = ''
      validationError.value = '請輸入有效的起始與結束時間，且起始時間不可晚於結束時間。'
      return
    }
  }
  querySnapshot.value = currentQuery()
  selectedFixtureId.value = ''
  feedback.value = `已查詢 ${resultRows.value.length} 筆 DEV 合成執行記錄。舊 Service/Core 未套用 Form 附加的建立者範圍條件。`
}
function resetQuery() {
  if (pendingAction.value) return
  alertEventName.value = ''
  alertEventId.value = ''
  logId.value = ''
  executeState.value = ''
  alertEventStatus.value = ''
  closeOperator.value = ''
  useTimeRange.value = false
  fromTime.value = formatLocalInput(oneMonthAgo)
  toTime.value = formatLocalInput(new Date(now.getFullYear(), now.getMonth(), now.getDate(), 23, 59, 59))
  querySnapshot.value = null
  selectedFixtureId.value = ''
  pendingAction.value = null
  feedback.value = '查詢條件已清除。'
  validationError.value = ''
}
function requestAction(action: PendingAction) {
  if (!usesDevelopmentPreview.value || pendingAction.value || queryChanged.value) return
  validationError.value = ''
  if (action === 'close' && !canClose.value) validationError.value = '只有執行中或暫停中的記錄可以手動關閉。'
  else if (action === 'pause' && !canPause.value) validationError.value = '只有執行中的記錄可以暫停。'
  else if (action === 'resume' && !canResume.value) validationError.value = '只有暫停中的記錄可以繼續。'
  else if (selectedRow.value) pendingAction.value = { action, fixtureId: selectedRow.value.fixtureId, informationId: selectedRow.value.informationId, alertEventId: selectedRow.value.alertEventId, logId: selectedRow.value.logId, status: selectedRow.value.alertEventStatus }
}
function confirmAction() {
  const confirmation = pendingAction.value
  const row = selectedRow.value
  if (!confirmation || !usesDevelopmentPreview.value) return
  if (!row || queryChanged.value || row.fixtureId !== confirmation.fixtureId || row.informationId !== confirmation.informationId || row.alertEventId !== confirmation.alertEventId || row.logId !== confirmation.logId || row.alertEventStatus !== confirmation.status) {
    pendingAction.value = null
    validationError.value = '查詢條件或操作目標已變更，請重新查詢後操作。'
    return
  }
  const action = confirmation.action
  const actionLabel = action === 'close' ? '手動關閉' : action === 'pause' ? '暫停' : '繼續'
  const nowText = formatLocalText(new Date())
  const source = fixtures.value.find((item) => item.fixtureId === confirmation.fixtureId)
  if (!source) return
  if (action === 'pause' && source.alertEventStatus === 0) {
    source.alertEventStatus = 1
    source.returnMsg = 'DEV 模擬：警示已暫停。'
  } else if (action === 'resume' && source.alertEventStatus === 1) {
    source.alertEventStatus = 0
    source.returnMsg = 'DEV 模擬：警示已繼續。'
  } else if (action === 'close' && [0, 1].includes(source.alertEventStatus)) {
    source.alertEventStatus = 2
    source.endTime = nowText
    source.runTime = Math.max(0, Math.floor((new Date(nowText).getTime() - new Date(source.startTime.replace(' ', 'T')).getTime()) / 1000))
    source.closeOperator = currentUserNo
    source.hasActiveState = false
    source.returnMsg = 'DEV 模擬：警示已手動關閉，並移除現況記錄。'
  } else {
    validationError.value = '狀態已變更，請重新查詢後操作。'
    pendingAction.value = null
    return
  }
  const fixtureId = source.fixtureId
  pendingAction.value = null
  selectedFixtureId.value = resultRows.value.some((item) => item.fixtureId === fixtureId) ? fixtureId : ''
  feedback.value = `已在本頁 DEV 假資料執行「${actionLabel}」；沒有呼叫 Service 或資料庫。`
}
function cancelAction() {
  pendingAction.value = null
}
function exportCsv() {
  if (!usesDevelopmentPreview.value || pendingAction.value || queryChanged.value || resultRows.value.length === 0) return
  const columns: { key: keyof ExecutionLog; label: string }[] = [
    { key: 'alertEventName', label: 'AlertEventName' }, { key: 'executeState', label: 'ExecuteState' },
    { key: 'alertEventStatus', label: 'AlertEventStatus' }, { key: 'startTime', label: 'StartTime' },
    { key: 'endTime', label: 'EndTime' }, { key: 'runTime', label: 'RUNTIME_SEC' }, { key: 'closeOperator', label: 'CloseOperator' },
    { key: 'returnMsg', label: 'ReturnMsg' }, { key: 'alertEventId', label: 'EventID' }, { key: 'logId', label: 'ShortLogID' }, { key: 'informationId', label: 'InformationID' },
  ]
  const cell = (value: unknown) => `"${String(value ?? '').replaceAll('"', '""')}"`
  const csv = [columns.map((column) => cell(column.label)).join(','), ...resultRows.value.map((row) => columns.map((column) => cell(row[column.key])).join(','))].join('\r\n')
  const blob = new Blob(['\uFEFF', csv], { type: 'text/csv;charset=utf-8' })
  const url = URL.createObjectURL(blob)
  const anchor = document.createElement('a')
  anchor.href = url
  anchor.download = 'IW104-alert-execution-log-DEV.csv'
  anchor.click()
  URL.revokeObjectURL(url)
  feedback.value = `已匯出 ${resultRows.value.length} 筆本機 DEV 合成資料 CSV。`
}
</script>

<template>
  <main class="execution-page">
    <div :inert="Boolean(pendingAction)">
    <header class="page-head">
      <div><p class="eyebrow">IEW · IW104 · DEVELOPMENT PREVIEW</p><h1>查詢警示執行記錄</h1><p class="subtitle">查詢執行結果，並在 DEV 假資料中模擬警示暫停、繼續與手動關閉</p></div>
      <div class="head-actions"><span class="dev-pill">DEV 假資料</span><button class="button quiet" type="button" @click="emit('close')">返回選單</button></div>
    </header>

    <section class="source-note"><strong>本頁只會修改記憶體中的合成資料。</strong> 舊 Form 的非管理者條件會附加 AlertCreator，但 Load Service/Core 沒有讀取該參數；舊查詢實際不會限制本人資料。正式 API 必須由伺服器強制資料範圍及狀態轉換權限。暫停／繼續／關閉不會啟動或停止實際通知 Worker。</section>

    <section v-if="usesDevelopmentPreview" class="query-card">
      <div class="section-heading"><div><h2>查詢條件</h2><p>執行結果與警示狀態使用固定值清單。</p></div><span class="scope-note">目前 DEV 使用者：{{ currentUserNo }} · 舊端本人範圍未生效</span></div>
      <div class="query-grid">
        <label>警示事件名稱<select v-model="alertEventName"><option value="">全部事件</option><option v-for="name in eventNames" :key="name" :value="name">{{ name }}</option></select></label>
        <label>事件編號（AlertEventID）<input v-model="alertEventId" type="text" placeholder="包含文字即可"></label>
        <label>記錄編號（LogID）<input v-model="logId" type="text" placeholder="包含文字即可"></label>
        <label>執行結果<select v-model="executeState"><option value="">全部結果</option><option v-for="item in executeStateOptions" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
        <label>警示狀態<select v-model="alertEventStatus"><option value="">全部狀態</option><option v-for="item in statusOptions" :key="item.value" :value="String(item.value)">{{ item.label }}（{{ item.value }}）</option></select></label>
        <label>關閉人員<input v-model="closeOperator" type="text" placeholder="完全符合"></label>
        <label class="range-check"><input v-model="useTimeRange" type="checkbox">依起始時間範圍查詢</label>
        <label>起始時間<input v-model="fromTime" type="datetime-local" step="1"></label>
        <label>結束時間<input v-model="toTime" type="datetime-local" step="1"></label>
      </div>
      <p class="help-note">時間範圍預設未勾選；勾選後起訖條件都比對 StartTime。事件／記錄編號模擬 contains；事件名稱、執行結果、警示狀態與關閉人員模擬完全相等。舊 Core 的 Runtime 篩選沒有對應畫面欄位。</p>
      <p v-if="validationError" class="validation">{{ validationError }}</p>
      <div class="query-actions"><span v-if="feedback" class="feedback">{{ feedback }}</span><div><button class="button quiet" type="button" @click="resetQuery">清除</button><button class="button primary" type="button" @click="queryLogs">查詢</button></div></div>
    </section>
    <section v-else class="empty-state">此畫面只提供開發預覽環境使用。</section>

    <section v-if="usesDevelopmentPreview" class="results-card">
      <div class="results-head"><div><h2>執行記錄</h2><p>{{ querySnapshot ? `查詢結果 ${resultRows.length} 筆` : '設定條件後按「查詢」載入 DEV 合成記錄' }}</p><p v-if="queryChanged" class="validation">查詢條件已變更，以下為上次查詢結果；請重新查詢。</p></div><div class="toolbar-actions"><span class="readonly-tag">DEV 模擬操作</span><button class="button" :disabled="queryChanged || !selectedRow || !canClose" type="button" @click="requestAction('close')">手動關閉</button><button class="button" :disabled="queryChanged || !selectedRow || !canPause" type="button" @click="requestAction('pause')">暫停</button><button class="button" :disabled="queryChanged || !selectedRow || !canResume" type="button" @click="requestAction('resume')">繼續</button><button class="button quiet" :disabled="queryChanged || resultRows.length === 0" type="button" @click="exportCsv">匯出 CSV</button></div></div>
      <p v-if="validationError" class="validation">{{ validationError }}</p>
      <div class="table-scroll">
        <table>
          <thead><tr><th>警示事件名稱</th><th>執行結果</th><th>警示狀態</th><th>起始時間</th><th>結束時間</th><th>RUNTIME_SEC</th><th>關閉人員</th><th>執行訊息</th><th>EventID</th><th>ShortLogID</th><th>InformationID</th></tr></thead>
          <tbody>
            <tr v-for="row in resultRows" :key="row.fixtureId" :class="{ selected: selectedFixtureId === row.fixtureId }" @click="!pendingAction && (selectedFixtureId = row.fixtureId)">
              <td>{{ row.alertEventName }}</td><td><span class="state-pill" :class="row.executeState.toLowerCase()">{{ row.executeState === 'SUCCESS' ? '成功' : '失敗' }}</span></td><td><span class="event-state" :class="`status-${row.alertEventStatus}`">{{ statusLabel(row.alertEventStatus) }}</span></td><td class="nowrap">{{ row.startTime }}</td><td class="nowrap">{{ row.endTime }}</td><td class="numeric">{{ row.runTime ?? '' }}</td><td>{{ row.closeOperator }}</td><td class="message-cell">{{ row.returnMsg }}</td><td>{{ row.alertEventId }}</td><td>{{ row.logId }}</td><td>{{ row.informationId }}</td>
            </tr>
            <tr v-if="querySnapshot && resultRows.length === 0"><td colspan="11" class="empty-row">沒有符合條件的 DEV 合成記錄。</td></tr>
            <tr v-if="!querySnapshot"><td colspan="11" class="empty-row">尚未查詢。請設定條件後按「查詢」。</td></tr>
          </tbody>
        </table>
      </div>
      <footer class="grid-footer"><span>共 {{ resultRows.length }} 筆</span><span>Grid 的 RUNTIME_SEC 直接顯示 RunTime；舊 Worker 自動關閉記分鐘，Form 手動關閉則記秒。</span></footer>
    </section>

    </div>
    <div v-if="usesDevelopmentPreview && pendingAction" class="modal-backdrop" @click.self="cancelAction">
      <section class="confirm-dialog" role="dialog" aria-modal="true" aria-labelledby="confirm-title">
        <p class="eyebrow">DEV 假資料確認</p><h2 id="confirm-title">確認{{ actionStatusLabel }}警示？</h2>
        <p v-if="selectedRow">{{ selectedRow.alertEventName }} · {{ pendingAction.informationId }} · {{ pendingAction.alertEventId }} · {{ pendingAction.logId }} · 目前狀態：{{ statusLabel(pendingAction.status) }}</p>
        <p class="help-note">此操作只變更本頁合成資料，不呼叫舊 Worker、Service 或資料庫。</p>
        <footer><button class="button quiet" type="button" @click="cancelAction">取消</button><button class="button primary" type="button" @click="confirmAction">確認{{ actionStatusLabel }}</button></footer>
      </section>
    </div>
  </main>
</template>

<style scoped>
.execution-page{min-height:100%;padding:26px 30px 36px;background:#f4f7fa;color:#27394d;font-family:inherit}.page-head{display:flex;justify-content:space-between;align-items:flex-start;gap:18px;margin:0 auto 18px;max-width:1600px}.eyebrow{margin:0 0 7px;color:#72849a;font-size:10px;font-weight:800;letter-spacing:.13em}.page-head h1{margin:0;color:#1d334b;font-size:25px}.subtitle{margin:7px 0 0;color:#718095;font-size:13px}.head-actions{display:flex;align-items:center;gap:10px}.dev-pill,.readonly-tag{padding:6px 10px;border-radius:999px;background:#e4f1f8;color:#286388;font-size:11px;font-weight:800;white-space:nowrap}.button{min-height:34px;padding:0 12px;border:1px solid #cdd8e2;border-radius:7px;background:#fff;color:#39516a;font:inherit;font-size:11px;font-weight:700;cursor:pointer}.button:hover:not(:disabled){border-color:#8daac1}.button:disabled{opacity:.45;cursor:not-allowed}.button.primary{border-color:#2c6c94;background:#2c6c94;color:#fff}.button.quiet{background:#fff}.source-note,.query-card,.results-card,.empty-state{max-width:1600px;margin:0 auto 16px;border:1px solid #dfe6ed;border-radius:11px;background:#fff;box-shadow:0 2px 8px #22384d08}.source-note{padding:12px 15px;border-left:3px solid #5b91b4;background:#f2f8fc;color:#496278;font-size:12px;line-height:1.65}.source-note strong{color:#1e5b82}.query-card,.results-card{padding:18px 20px}.section-heading,.results-head{display:flex;justify-content:space-between;align-items:center;gap:14px;margin-bottom:14px}.section-heading h2,.results-head h2{margin:0;color:#233b53;font-size:16px}.section-heading p,.results-head p{margin:5px 0 0;color:#7b8998;font-size:12px}.scope-note{color:#8a5360;font-size:11px;font-weight:700}.query-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:13px 16px}.query-grid label{display:flex;min-width:0;flex-direction:column;gap:6px;color:#54697d;font-size:11px;font-weight:700}.query-grid input,.query-grid select{box-sizing:border-box;width:100%;min-height:35px;padding:7px 9px;border:1px solid #ced8e2;border-radius:7px;background:#fff;color:#2a3e53;font:inherit;font-size:12px}.query-grid input:disabled{background:#f1f4f7;color:#8994a1}.query-grid .range-check{align-self:end;min-height:35px;flex-direction:row;align-items:center;gap:8px}.query-grid .range-check input{width:16px;min-height:16px;accent-color:#427ba0}.help-note{margin:13px 0 0;padding:9px 11px;border-radius:7px;background:#f4f7fa;color:#708195;font-size:11px;line-height:1.65}.validation{margin:9px 0 0;color:#a43942;font-size:12px}.query-actions{display:flex;justify-content:space-between;align-items:center;gap:14px;margin-top:13px}.query-actions>div,.toolbar-actions{display:flex;align-items:center;gap:7px}.feedback{color:#47708d;font-size:11px}.results-head{align-items:flex-start;flex-wrap:wrap}.results-head>div:first-child{flex:none}.toolbar-actions{flex-wrap:wrap;justify-content:flex-end}.table-scroll{overflow:auto;border:1px solid #e0e6ec;border-radius:8px}table{width:100%;min-width:1550px;border-collapse:collapse;font-size:11px}th{position:sticky;top:0;padding:10px 8px;background:#f0f4f7;color:#52677c;text-align:left;font-weight:800;white-space:nowrap}td{max-width:260px;padding:9px 8px;border-top:1px solid #edf0f3;color:#33485e;overflow-wrap:anywhere}tbody tr{cursor:pointer}tbody tr:hover{background:#f5f9fc}tbody tr.selected{background:#eaf3f9}.nowrap{white-space:nowrap}.numeric{text-align:right;font-variant-numeric:tabular-nums}.message-cell{min-width:240px;white-space:pre-wrap}.state-pill,.event-state{display:inline-block;padding:4px 8px;border-radius:999px;background:#edf1f5;color:#52677c;font-size:10px;font-weight:800;white-space:nowrap}.state-pill.success{background:#e7f5ed;color:#2d7851}.state-pill.fail{background:#fff0ed;color:#a84940}.event-state.status-0{background:#e6f3fb;color:#2f6f94}.event-state.status-1{background:#fff5dc;color:#8c6a16}.event-state.status-2{background:#edf0f3;color:#566678}.event-state.status-3{background:#f0eafa;color:#725198}.empty-row{height:76px;color:#8996a4;text-align:center}.grid-footer{display:flex;justify-content:space-between;gap:12px;margin-top:10px;color:#667a8e;font-size:11px}.grid-footer span:last-child{color:#8592a1}.empty-state{padding:36px;text-align:center;color:#8794a4}.modal-backdrop{position:fixed;z-index:80;inset:0;display:flex;align-items:center;justify-content:center;padding:18px;background:#13243b66}.confirm-dialog{width:min(440px,100%);padding:22px;border-radius:12px;background:#fff;box-shadow:0 20px 70px #071a2c55}.confirm-dialog h2{margin:0;color:#213a52;font-size:19px}.confirm-dialog>p:not(.eyebrow){color:#6c7d90;font-size:13px;line-height:1.6}.confirm-dialog footer{display:flex;justify-content:flex-end;gap:9px;margin-top:20px}
@media(max-width:1000px){.execution-page{padding:18px}.page-head,.section-heading,.grid-footer{align-items:flex-start;flex-direction:column}.query-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.toolbar-actions{justify-content:flex-start}.results-head{flex-direction:column}.head-actions{width:100%;justify-content:space-between}}
@media(max-width:580px){.query-grid{grid-template-columns:1fr}.query-card,.results-card{padding:15px}.page-head h1{font-size:21px}.query-actions{align-items:flex-start;flex-direction:column}.query-actions>div{align-self:flex-end}}
</style>
