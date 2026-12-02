<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type NoticeLog = {
  informationId: string
  alertEventId: string
  logId: string
  alertEventName: string
  itemNo: number
  noticeLevel: number
  recipient: string
  recipientType: string
  noticeInformation: string
  noticeTime: string
}
type QuerySnapshot = {
  alertEventName: string
  alertEventId: string
  noticeLevel: string
  recipientType: string
  useStartTime: boolean
  startTime: string
  useEndTime: boolean
  endTime: string
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const pad = (value: number) => String(value).padStart(2, '0')
function formatLocalInput(value: Date) {
  return `${value.getFullYear()}-${pad(value.getMonth() + 1)}-${pad(value.getDate())}T${pad(value.getHours())}:${pad(value.getMinutes())}:${pad(value.getSeconds())}`
}
function formatLocalText(value: Date) {
  return formatLocalInput(value).replace('T', ' ')
}
const now = new Date()
const todayText = formatLocalText(now).slice(0, 10)
const startTime = ref(`${todayText}T00:00:00`)
const endTime = ref(`${todayText}T23:59:59`)
const useStartTime = ref(false)
const useEndTime = ref(false)
const alertEventName = ref('')
const alertEventId = ref('')
const noticeLevel = ref('')
const recipientType = ref('')
const querySnapshot = ref<QuerySnapshot | null>(null)
const feedback = ref('')
const validationError = ref('')

const eventNames = ['設備停機時間超過', '未結案 ERF 提醒', '配件狀態異常', '工單進度警示']
const noticeLevels = [1, 2, 3, 4]
const recipientTypeOptions = [
  { value: '99', label: '99 · 使用者（程式定義）' },
  { value: '1', label: '1 · DEV 合成群組類型' },
  { value: '2', label: '2 · DEV 合成群組類型' },
]
const fixtures = ref<NoticeLog[]>([
  { informationId: 'INFO-0008', alertEventId: 'EVT-0001', logId: 'RUN-20261202-0008', alertEventName: '設備停機時間超過', itemNo: 1, noticeLevel: 1, recipient: 'DEV-EQP-ENG', recipientType: '1', noticeInformation: '設備 EQP-ETCH-03 停機時間超過設定條件，請確認。', noticeTime: `${todayText} 16:12:04` },
  { informationId: 'INFO-0008', alertEventId: 'EVT-0001', logId: 'RUN-20261202-0008', alertEventName: '設備停機時間超過', itemNo: 2, noticeLevel: 1, recipient: 'DEV-1001', recipientType: '99', noticeInformation: '設備 EQP-ETCH-03 停機時間超過設定條件，請確認。', noticeTime: `${todayText} 16:12:05` },
  { informationId: 'INFO-0007', alertEventId: 'EVT-0002', logId: 'RUN-20261202-0007', alertEventName: '未結案 ERF 提醒', itemNo: 1, noticeLevel: 1, recipient: 'DEV-QUALITY', recipientType: '2', noticeInformation: 'ERF-202612-0041 尚未結案。事件：未結案 ERF 提醒。', noticeTime: `${todayText} 15:25:20` },
  { informationId: 'INFO-0007', alertEventId: 'EVT-0002', logId: 'RUN-20261202-0007', alertEventName: '未結案 ERF 提醒', itemNo: 2, noticeLevel: 2, recipient: 'DEV-1107', recipientType: '99', noticeInformation: 'ERF-202612-0041 尚未結案。事件：未結案 ERF 提醒。', noticeTime: `${todayText} 15:55:20` },
  { informationId: 'INFO-0006', alertEventId: 'EVT-0003', logId: 'RUN-20261202-0006', alertEventName: '配件狀態異常', itemNo: 1, noticeLevel: 1, recipient: 'DEV-EQP-ENG', recipientType: '1', noticeInformation: '配件 ACC-VALVE-012 狀態異常，版本 V3。', noticeTime: `${todayText} 13:10:11` },
  { informationId: 'INFO-0004', alertEventId: 'EVT-0004', logId: 'RUN-20261202-0004', alertEventName: '工單進度警示', itemNo: 1, noticeLevel: 1, recipient: 'DEV-1107', recipientType: '99', noticeInformation: '工單 MO-261202-001 進度低於預期。', noticeTime: `${todayText} 09:05:33` },
])

const resultRows = computed(() => {
  const query = querySnapshot.value
  if (!usesDevelopmentPreview.value || !query) return []
  const start = query.useStartTime ? new Date(query.startTime).getTime() : Number.NEGATIVE_INFINITY
  const end = query.useEndTime ? new Date(query.endTime).getTime() : Number.POSITIVE_INFINITY
  return fixtures.value.filter((row) => {
    const created = new Date(row.noticeTime.replace(' ', 'T')).getTime()
    if (created < start || created > end) return false
    if (query.alertEventName && row.alertEventName !== query.alertEventName) return false
    if (query.alertEventId && !row.alertEventId.toLowerCase().includes(query.alertEventId.toLowerCase())) return false
    if (query.noticeLevel && row.noticeLevel !== Number(query.noticeLevel)) return false
    if (query.recipientType && row.recipientType !== query.recipientType) return false
    return true
  })
})
const recipientTypeLabel = (value: string) => recipientTypeOptions.find((item) => item.value === value)?.label ?? `DEV 類型 ${value}`
const rowKey = (row: NoticeLog) => `${row.informationId}|${row.itemNo}|${row.noticeLevel}|${row.recipient}|${row.noticeTime}`

function currentQuery(): QuerySnapshot {
  return {
    alertEventName: alertEventName.value,
    alertEventId: alertEventId.value.trim(),
    noticeLevel: noticeLevel.value,
    recipientType: recipientType.value,
    useStartTime: useStartTime.value,
    startTime: useStartTime.value ? startTime.value : '',
    useEndTime: useEndTime.value,
    endTime: useEndTime.value ? endTime.value : '',
  }
}
const queryChanged = computed(() => querySnapshot.value !== null && JSON.stringify(currentQuery()) !== JSON.stringify(querySnapshot.value))

watch(usesDevelopmentPreview, (enabled) => {
  if (!enabled) {
    resetQuery()
    feedback.value = ''
  }
}, { flush: 'sync' })

function queryLogs() {
  validationError.value = ''
  feedback.value = ''
  if (!usesDevelopmentPreview.value) return
  const start = new Date(startTime.value).getTime()
  const end = new Date(endTime.value).getTime()
  if ((useStartTime.value && (!startTime.value || !Number.isFinite(start))) ||
      (useEndTime.value && (!endTime.value || !Number.isFinite(end)))) {
    querySnapshot.value = null
    validationError.value = '請輸入已勾選的有效時間。'
    return
  }
  if (useStartTime.value && useEndTime.value && start > end) {
    querySnapshot.value = null
    validationError.value = '起始時間不可晚於結束時間。'
    return
  }
  querySnapshot.value = currentQuery()
  feedback.value = `已查詢 ${resultRows.value.length} 筆 DEV 合成通知明細。舊查詢未套用 Form 附加的建立者範圍條件。`
}
function resetQuery() {
  alertEventName.value = ''
  alertEventId.value = ''
  noticeLevel.value = ''
  recipientType.value = ''
  useStartTime.value = false
  useEndTime.value = false
  startTime.value = `${todayText}T00:00:00`
  endTime.value = `${todayText}T23:59:59`
  querySnapshot.value = null
  feedback.value = '查詢條件已清除。'
  validationError.value = ''
}
function exportCsv() {
  if (!usesDevelopmentPreview.value || queryChanged.value || resultRows.value.length === 0) return
  const columns: { key: keyof NoticeLog; label: string }[] = [
    { key: 'alertEventName', label: 'AlertEventName' }, { key: 'itemNo', label: 'ItemNo' },
    { key: 'noticeLevel', label: 'NoticeLevel' }, { key: 'recipient', label: 'Recipient' },
    { key: 'recipientType', label: 'RecipientType' }, { key: 'noticeInformation', label: 'NoticeInformation' },
    { key: 'noticeTime', label: 'NoticeTime' }, { key: 'alertEventId', label: 'EventID' },
    { key: 'logId', label: 'ShortLogID' }, { key: 'informationId', label: 'InformationID' },
  ]
  const cell = (value: unknown) => `"${String(value ?? '').replaceAll('"', '""')}"`
  const csv = [columns.map((column) => cell(column.label)).join(','), ...resultRows.value.map((row) => columns.map((column) => cell(row[column.key])).join(','))].join('\r\n')
  const blob = new Blob(['\uFEFF', csv], { type: 'text/csv;charset=utf-8' })
  const url = URL.createObjectURL(blob)
  const anchor = document.createElement('a')
  anchor.href = url
  anchor.download = 'IW105-alert-notice-log-DEV.csv'
  anchor.click()
  URL.revokeObjectURL(url)
  feedback.value = `已匯出 ${resultRows.value.length} 筆本機 DEV 合成資料 CSV。`
}
</script>

<template>
  <main class="notice-page">
    <header class="page-head">
      <div><p class="eyebrow">IEW · IW105 · DEVELOPMENT PREVIEW</p><h1>查詢警示通知記錄</h1><p class="subtitle">查詢警示執行期間建立的分層通知對象與訊息明細</p></div>
      <div class="head-actions"><span class="dev-pill">DEV 假資料</span><button class="button quiet" type="button" @click="emit('close')">返回選單</button></div>
    </header>

    <section class="source-note"><strong>僅限 DEV 合成資料。</strong> 本頁只在瀏覽器端篩選固定假資料；收件者與通知訊息不是實際通知送達回執。舊 Form 會附加 AlertCreator，但 Load Service/Core 沒有接收，舊查詢實際未限制本人資料；正式 API 應由服務端授權並限制查詢範圍。</section>

    <section v-if="usesDevelopmentPreview" class="query-card">
      <div class="section-heading"><div><h2>查詢條件</h2><p>時間條件可分別勾選；預設不限制日期。</p></div><span class="scope-note">ValueList 部分代碼仍待可信來源</span></div>
      <div class="query-grid">
        <label>警示事件名稱<select v-model="alertEventName"><option value="">全部事件</option><option v-for="name in eventNames" :key="name" :value="name">{{ name }}</option></select></label>
        <label>事件編號（AlertEventID）<input v-model="alertEventId" type="text" placeholder="包含文字即可"></label>
        <label>通知等級<select v-model="noticeLevel"><option value="">全部等級</option><option v-for="value in noticeLevels" :key="value" :value="String(value)">Level {{ value }}</option></select></label>
        <label>收件者類型<select v-model="recipientType"><option value="">全部類型</option><option v-for="item in recipientTypeOptions" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
        <label class="time-check"><input v-model="useStartTime" type="checkbox">起始時間</label>
        <label>通知時間起<input v-model="startTime" type="datetime-local" step="1"></label>
        <label class="time-check"><input v-model="useEndTime" type="checkbox">結束時間</label>
        <label>通知時間迄<input v-model="endTime" type="datetime-local" step="1"></label>
      </div>
      <p class="help-note">事件編號模擬 contains；事件名稱、通知等級與收件者類型模擬完全相等。NoticeTime 顯示來源 CreateDate；Core 的起訖條件也都比對 CreateDate。</p>
      <p v-if="validationError" class="validation">{{ validationError }}</p>
      <div class="query-actions"><span v-if="feedback" class="feedback">{{ feedback }}</span><div><button class="button quiet" type="button" @click="resetQuery">清除</button><button class="button primary" type="button" @click="queryLogs">查詢</button></div></div>
    </section>
    <section v-else class="empty-state">此畫面只提供開發預覽環境使用。</section>

    <section v-if="usesDevelopmentPreview" class="results-card">
      <div class="results-head"><div><h2>通知記錄明細</h2><p>{{ querySnapshot ? `查詢結果 ${resultRows.length} 筆` : '設定條件後按「查詢」載入 DEV 合成記錄' }}</p><p v-if="queryChanged" class="validation">查詢條件已變更，以下為上次查詢結果；請重新查詢。</p></div><div class="toolbar-actions"><span class="readonly-tag">唯讀明細</span><button class="button quiet" :disabled="queryChanged || resultRows.length === 0" type="button" @click="exportCsv">匯出 CSV</button></div></div>
      <div class="table-scroll">
        <table>
          <thead><tr><th>警示事件名稱</th><th>ItemNo</th><th>通知等級</th><th>收件者</th><th>收件者類型</th><th>通知內容</th><th>通知時間</th><th>EventID</th><th>ShortLogID</th><th>InformationID</th></tr></thead>
          <tbody>
            <tr v-for="row in resultRows" :key="rowKey(row)">
              <td>{{ row.alertEventName }}</td><td class="numeric">{{ row.itemNo }}</td><td class="numeric">{{ row.noticeLevel }}</td><td>{{ row.recipient }}</td><td>{{ recipientTypeLabel(row.recipientType) }}</td><td class="message-cell">{{ row.noticeInformation }}</td><td class="nowrap">{{ row.noticeTime }}</td><td>{{ row.alertEventId }}</td><td>{{ row.logId }}</td><td>{{ row.informationId }}</td>
            </tr>
            <tr v-if="querySnapshot && resultRows.length === 0"><td colspan="10" class="empty-row">沒有符合條件的 DEV 合成通知明細。</td></tr>
            <tr v-if="!querySnapshot"><td colspan="10" class="empty-row">尚未查詢。請設定條件後按「查詢」。</td></tr>
          </tbody>
        </table>
      </div>
      <footer class="grid-footer"><span>共 {{ resultRows.length }} 筆</span><span>來源沒有送達狀態欄；此明細不能證明收件者成功收到通知。</span></footer>
    </section>
  </main>
</template>

<style scoped>
.notice-page{min-height:100%;padding:26px 30px 36px;background:#f4f7fa;color:#27394d;font-family:inherit}.page-head{display:flex;justify-content:space-between;align-items:flex-start;gap:18px;margin:0 auto 18px;max-width:1600px}.eyebrow{margin:0 0 7px;color:#72849a;font-size:10px;font-weight:800;letter-spacing:.13em}.page-head h1{margin:0;color:#1d334b;font-size:25px}.subtitle{margin:7px 0 0;color:#718095;font-size:13px}.head-actions{display:flex;align-items:center;gap:10px}.dev-pill,.readonly-tag{padding:6px 10px;border-radius:999px;background:#e4f1f8;color:#286388;font-size:11px;font-weight:800;white-space:nowrap}.button{min-height:35px;padding:0 13px;border:1px solid #cdd8e2;border-radius:7px;background:#fff;color:#39516a;font:inherit;font-size:12px;font-weight:700;cursor:pointer}.button:hover:not(:disabled){border-color:#8daac1}.button:disabled{opacity:.45;cursor:not-allowed}.button.primary{border-color:#2c6c94;background:#2c6c94;color:#fff}.source-note,.query-card,.results-card,.empty-state{max-width:1600px;margin:0 auto 16px;border:1px solid #dfe6ed;border-radius:11px;background:#fff;box-shadow:0 2px 8px #22384d08}.source-note{padding:12px 15px;border-left:3px solid #5b91b4;background:#f2f8fc;color:#496278;font-size:12px;line-height:1.65}.source-note strong{color:#1e5b82}.query-card,.results-card{padding:18px 20px}.section-heading,.results-head{display:flex;justify-content:space-between;align-items:center;gap:14px;margin-bottom:15px}.section-heading h2,.results-head h2{margin:0;color:#233b53;font-size:16px}.section-heading p,.results-head p{margin:5px 0 0;color:#7b8998;font-size:12px}.scope-note{color:#8b6a27;font-size:11px;font-weight:700}.query-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:13px 16px}.query-grid label{display:flex;min-width:0;flex-direction:column;gap:6px;color:#54697d;font-size:11px;font-weight:700}.query-grid input,.query-grid select{box-sizing:border-box;width:100%;min-height:36px;padding:7px 9px;border:1px solid #ced8e2;border-radius:7px;background:#fff;color:#2a3e53;font:inherit;font-size:12px}.query-grid .time-check{align-self:end;min-height:36px;flex-direction:row;align-items:center;gap:8px}.query-grid .time-check input{width:16px;min-height:16px;accent-color:#427ba0}.help-note{margin:13px 0 0;padding:9px 11px;border-radius:7px;background:#f4f7fa;color:#708195;font-size:11px;line-height:1.65}.validation{margin:9px 0 0;color:#a43942;font-size:12px}.query-actions{display:flex;justify-content:space-between;align-items:center;gap:14px;margin-top:14px}.query-actions>div,.toolbar-actions{display:flex;align-items:center;gap:8px}.feedback{color:#47708d;font-size:11px}.results-head{align-items:flex-start}.table-scroll{overflow:auto;border:1px solid #e0e6ec;border-radius:8px}table{width:100%;min-width:1320px;border-collapse:collapse;font-size:11px}th{position:sticky;top:0;padding:10px 9px;background:#f0f4f7;color:#52677c;text-align:left;font-weight:800;white-space:nowrap}td{max-width:270px;padding:9px;border-top:1px solid #edf0f3;color:#33485e;overflow-wrap:anywhere}tbody tr:hover{background:#f7fafc}.numeric{text-align:right;font-variant-numeric:tabular-nums}.nowrap{white-space:nowrap}.message-cell{min-width:250px;white-space:pre-wrap}.empty-row{height:78px;color:#8996a4;text-align:center}.grid-footer{display:flex;justify-content:space-between;gap:12px;margin-top:10px;color:#667a8e;font-size:11px}.grid-footer span:last-child{color:#8592a1}.empty-state{padding:36px;text-align:center;color:#8794a4}
@media(max-width:900px){.notice-page{padding:18px}.page-head,.section-heading,.results-head,.grid-footer{align-items:flex-start;flex-direction:column}.query-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.head-actions{width:100%;justify-content:space-between}.query-actions{align-items:flex-start;flex-direction:column}.query-actions>div{align-self:flex-end}}
@media(max-width:560px){.query-grid{grid-template-columns:1fr}.query-card,.results-card{padding:15px}.page-head h1{font-size:21px}}
</style>
