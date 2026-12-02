<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type AlertType = 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8
type EventField = 'field01' | 'field02' | 'field03' | 'field04' | 'field05'
type EventLog = {
  logId: string
  alertEventId: string
  alertType: AlertType
  alertEventName: string
  alertTime: string
  alertDesc: string
  alertCreator: string
  field01: string
  field02: string
  field03: string
  field04: string
  field05: string
}
type QuerySnapshot = {
  alertType: string
  alertEventName: string
  alertEventId: string
  logId: string
  creator: string
  fieldName: EventField | ''
  fieldValue: string
  fromTime: string
  toTime: string
  creatorScope: string
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const currentUserNo = 'DEV-1001'
const demoAdmin = ref(false)
const today = new Date()
const todayText = `${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, '0')}-${String(today.getDate()).padStart(2, '0')}`
const fromTime = ref(`${todayText}T00:00`)
const toTime = ref(`${todayText}T23:59:59`)
const alertType = ref('')
const alertEventName = ref('')
const alertEventId = ref('')
const logId = ref('')
const creator = ref('')
const fieldName = ref('')
const fieldValue = ref('')
const querySnapshot = ref<QuerySnapshot | null>(null)
const selectedKey = ref('')
const feedback = ref('')
const validationError = ref('')

const alertTypeOptions: { value: AlertType; label: string }[] = [
  { value: 1, label: 'ERF' },
  { value: 2, label: '生產批（LOT）' },
  { value: 3, label: '設備（EQP）' },
  { value: 4, label: '配件（ACCESSORY）' },
  { value: 5, label: '工單（MO）' },
  { value: 6, label: '產品（PRODUCT）' },
  { value: 7, label: '作業站（OP）' },
  { value: 8, label: '物料（MATERIAL）' },
]
const eventNames = [
  '設備停機時間超過',
  '未結案 ERF 提醒',
  '生產批待處理',
  '配件狀態異常',
  '工單進度警示',
  '產品版本變更',
  '作業站產出提醒',
  '物料低水位通知',
]
const fieldOptions: { value: EventField; label: string }[] = [
  { value: 'field01', label: 'Field01' },
  { value: 'field02', label: 'Field02' },
  { value: 'field03', label: 'Field03' },
  { value: 'field04', label: 'Field04' },
  { value: 'field05', label: 'Field05' },
]
const fixtures = ref<EventLog[]>([
  { logId: 'LOG-20261202-0008', alertEventId: 'EVT-0008', alertType: 3, alertEventName: '設備停機時間超過', alertTime: `${todayText} 16:22:18`, alertDesc: '設備停機超過設定時間', alertCreator: 'DEV-1001', field01: 'EQP-ETCH-03', field02: '', field03: '', field04: '', field05: '' },
  { logId: 'LOG-20261202-0007', alertEventId: 'EVT-0007', alertType: 2, alertEventName: '生產批待處理', alertTime: `${todayText} 15:49:03`, alertDesc: '生產批等待超過 30 分鐘', alertCreator: 'DEV-2044', field01: 'LOT-26A1202-07', field02: '', field03: '', field04: '', field05: '' },
  { logId: 'LOG-20261202-0006', alertEventId: 'EVT-0006', alertType: 4, alertEventName: '配件狀態異常', alertTime: `${todayText} 14:12:55`, alertDesc: '配件狀態符合警示條件', alertCreator: 'DEV-1001', field01: 'ACC-VALVE-012', field02: 'V3', field03: '', field04: '', field05: '' },
  { logId: 'LOG-20261202-0005', alertEventId: 'EVT-0005', alertType: 1, alertEventName: '未結案 ERF 提醒', alertTime: `${todayText} 11:05:40`, alertDesc: 'ERF 尚未結案', alertCreator: 'DEV-1001', field01: 'ERF-202612-0041', field02: '', field03: '', field04: '', field05: '' },
  { logId: 'LOG-20261202-0004', alertEventId: 'EVT-0004', alertType: 5, alertEventName: '工單進度警示', alertTime: `${todayText} 10:41:12`, alertDesc: '工單進度低於預期', alertCreator: 'DEV-2044', field01: 'MO-261202-001', field02: '', field03: '', field04: '', field05: '' },
  { logId: 'LOG-20261202-0003', alertEventId: 'EVT-0003', alertType: 6, alertEventName: '產品版本變更', alertTime: `${todayText} 09:30:00`, alertDesc: '產品版本符合通知條件', alertCreator: 'DEV-1001', field01: 'PRD-ALPHA', field02: 'B', field03: '', field04: '', field05: '' },
  { logId: 'LOG-20261202-0002', alertEventId: 'EVT-0002', alertType: 7, alertEventName: '作業站產出提醒', alertTime: `${todayText} 08:22:06`, alertDesc: '作業站產出達到設定門檻', alertCreator: 'DEV-1001', field01: 'OP-ETCH', field02: '', field03: '', field04: '', field05: '' },
  { logId: 'LOG-20261202-0001', alertEventId: 'EVT-0001', alertType: 8, alertEventName: '物料低水位通知', alertTime: `${todayText} 07:58:31`, alertDesc: '物料庫存符合警示條件', alertCreator: 'DEV-2044', field01: 'MAT-RESIN-019', field02: '', field03: '', field04: '', field05: '' },
])

const resultRows = computed(() => {
  const query = querySnapshot.value
  if (!usesDevelopmentPreview.value || !query) return []
  const start = query.fromTime ? new Date(query.fromTime).getTime() : Number.NEGATIVE_INFINITY
  const end = query.toTime ? new Date(query.toTime).getTime() : Number.POSITIVE_INFINITY
  const searched = fixtures.value.filter((row) => {
    const at = new Date(row.alertTime.replace(' ', 'T')).getTime()
    if (at < start || at > end) return false
    if (query.alertType && query.alertType !== '8' && row.alertType !== Number(query.alertType)) return false
    if (query.alertEventName && row.alertEventName !== query.alertEventName) return false
    if (query.alertEventId && !row.alertEventId.toLowerCase().includes(query.alertEventId.toLowerCase())) return false
    if (query.logId && !row.logId.toLowerCase().includes(query.logId.toLowerCase())) return false
    if (query.creator && row.alertCreator !== query.creator) return false
    if (query.creatorScope && row.alertCreator !== query.creatorScope) return false
    if (query.fieldName && query.fieldValue && !row[query.fieldName].toLowerCase().includes(query.fieldValue.toLowerCase())) return false
    return true
  })
  return searched.sort((a, b) => b.alertTime.localeCompare(a.alertTime) || b.logId.localeCompare(a.logId))
})

const typeLabel = (value: number) => alertTypeOptions.find((item) => item.value === value)?.label ?? `未知類型 (${value})`
const rowKey = (row: EventLog) => `${row.logId}|${row.alertEventId}|${row.alertTime}`

function currentQuery(): QuerySnapshot {
  return {
    alertType: alertType.value,
    alertEventName: alertEventName.value,
    alertEventId: alertEventId.value.trim(),
    logId: logId.value.trim(),
    creator: demoAdmin.value ? creator.value.trim() : '',
    fieldName: fieldName.value as EventField | '',
    fieldValue: fieldValue.value.trim(),
    fromTime: fromTime.value,
    toTime: toTime.value,
    creatorScope: demoAdmin.value ? '' : currentUserNo,
  }
}

const queryChanged = computed(() => querySnapshot.value !== null && JSON.stringify(currentQuery()) !== JSON.stringify(querySnapshot.value))

function clearResults() {
  querySnapshot.value = null
  selectedKey.value = ''
}

watch(demoAdmin, (isAdmin) => {
  if (!isAdmin) creator.value = ''
  clearResults()
  feedback.value = ''
  validationError.value = ''
}, { flush: 'sync' })

watch(usesDevelopmentPreview, (enabled) => {
  if (!enabled) {
    demoAdmin.value = false
    resetQuery()
    feedback.value = ''
  }
}, { flush: 'sync' })

function queryLogs() {
  validationError.value = ''
  feedback.value = ''
  if (!usesDevelopmentPreview.value) return
  if (Boolean(fieldName.value) !== Boolean(fieldValue.value.trim())) {
    clearResults()
    validationError.value = fieldName.value ? '選擇 Field 欄位後，請輸入欄位值。' : '輸入欄位值前，請先選擇 Field01–Field05。'
    return
  }
  if (fromTime.value && toTime.value && new Date(fromTime.value).getTime() > new Date(toTime.value).getTime()) {
    clearResults()
    validationError.value = '起始時間不可晚於結束時間。'
    return
  }
  querySnapshot.value = currentQuery()
  selectedKey.value = ''
  feedback.value = alertType.value === '8'
    ? '已套用 DEV 假資料篩選；來源 Form 未將 MATERIAL（8）轉成 Service 篩選參數，因此此條件依舊版行為忽略。'
    : `已查詢 ${resultRows.value.length} 筆 DEV 合成警示記錄。`
}

function resetQuery() {
  alertType.value = ''
  alertEventName.value = ''
  alertEventId.value = ''
  logId.value = ''
  creator.value = ''
  fieldName.value = ''
  fieldValue.value = ''
  fromTime.value = `${todayText}T00:00`
  toTime.value = `${todayText}T23:59:59`
  clearResults()
  feedback.value = '查詢條件已清除。'
  validationError.value = ''
}
</script>

<template>
  <main class="event-log-page">
    <header class="page-head">
      <div><p class="eyebrow">IEW · IW103 · DEVELOPMENT PREVIEW</p><h1>查詢警示觸發記錄</h1><p class="subtitle">依事件、記錄時間、建立者或五個警示欄位查詢唯讀記錄</p></div>
      <div class="head-actions"><span class="dev-pill">DEV 假資料</span><button class="button quiet" type="button" @click="emit('close')">返回選單</button></div>
    </header>

    <section class="source-note"><strong>僅限 DEV 合成資料。</strong> 查詢只在瀏覽器端篩選固定假資料，沒有呼叫 API、Oracle 或 PostgreSQL。舊 Service 以字串串接查詢條件；正式 API 必須使用參數化查詢及服務端權限範圍。</section>

    <section v-if="usesDevelopmentPreview" class="query-card">
      <div class="section-heading"><div><h2>查詢條件</h2><p>時間範圍預設為今天；日期起訖皆包含。</p></div><label class="admin-toggle"><input v-model="demoAdmin" type="checkbox"> DEV 管理者視角</label></div>
      <div class="query-grid">
        <label>警示類型<select v-model="alertType"><option value="">全部類型</option><option v-for="item in alertTypeOptions" :key="item.value" :value="String(item.value)">{{ item.label }}（{{ item.value }}）<template v-if="item.value === 8"> · 舊版未傳篩選值</template></option></select></label>
        <label>警示事件名稱<select v-model="alertEventName"><option value="">全部事件</option><option v-for="name in eventNames" :key="name" :value="name">{{ name }}</option></select></label>
        <label>事件編號（AlertEventID）<input v-model="alertEventId" type="text" placeholder="包含文字即可"></label>
        <label>記錄編號（LogID）<input v-model="logId" type="text" placeholder="包含文字即可"></label>
        <label>建立者<input v-model="creator" :disabled="!demoAdmin" type="text" :placeholder="demoAdmin ? '輸入建立者' : `固定為 ${currentUserNo}`"></label>
        <label>警示欄位<select v-model="fieldName"><option value="">選擇欄位</option><option v-for="item in fieldOptions" :key="item.value" :value="item.value">{{ item.label }}</option></select></label>
        <label>欄位值<input v-model="fieldValue" type="text" placeholder="包含文字即可"></label>
        <label>起始時間<input v-model="fromTime" type="datetime-local" step="1"></label>
        <label>結束時間<input v-model="toTime" type="datetime-local" step="1"></label>
      </div>
      <p class="help-note">非管理者查詢會固定限定目前使用者 {{ currentUserNo }}。欄位值以 contains 模擬舊版 LIKE；事件名稱與建立者依舊版使用完全相等比對。</p>
      <p v-if="validationError" class="validation">{{ validationError }}</p>
      <div class="query-actions"><span v-if="feedback" class="feedback">{{ feedback }}</span><div><button class="button quiet" type="button" @click="resetQuery">清除</button><button class="button primary" type="button" @click="queryLogs">查詢</button></div></div>
    </section>
    <section v-else class="empty-state">此畫面只提供開發預覽環境使用。</section>

    <section v-if="usesDevelopmentPreview" class="results-card">
      <div class="results-head"><div><h2>警示記錄</h2><p>{{ querySnapshot ? `查詢結果 ${resultRows.length} 筆` : '設定條件後按「查詢」載入 DEV 合成記錄' }}</p><p v-if="queryChanged" class="validation">查詢條件已變更，以下為上次查詢結果；請重新查詢。</p></div><span class="readonly-tag">唯讀清單</span></div>
      <div class="table-scroll">
        <table>
          <thead><tr><th>警示類型</th><th>警示事件名稱</th><th>警示時間</th><th>警示內容</th><th>建立者</th><th>Field01</th><th>Field02</th><th>Field03</th><th>Field04</th><th>Field05</th><th>EventID</th><th>ShortLogID</th></tr></thead>
          <tbody>
            <tr v-for="row in resultRows" :key="rowKey(row)" :class="{ selected: selectedKey === rowKey(row) }" @click="selectedKey = rowKey(row)">
              <td>{{ typeLabel(row.alertType) }}</td><td>{{ row.alertEventName }}</td><td class="nowrap">{{ row.alertTime }}</td><td>{{ row.alertDesc }}</td><td>{{ row.alertCreator }}</td>
              <td>{{ row.field01 }}</td><td>{{ row.field02 }}</td><td>{{ row.field03 }}</td><td>{{ row.field04 }}</td><td>{{ row.field05 }}</td><td>{{ row.alertEventId }}</td><td>{{ row.logId }}</td>
            </tr>
            <tr v-if="querySnapshot && resultRows.length === 0"><td colspan="12" class="empty-row">沒有符合條件的 DEV 合成記錄。</td></tr>
            <tr v-if="!querySnapshot"><td colspan="12" class="empty-row">尚未查詢。請設定條件後按「查詢」。</td></tr>
          </tbody>
        </table>
      </div>
      <footer class="grid-footer">共 {{ resultRows.length }} 筆<span>EventID 為完整 AlertEventID；ShortLogID 顯示完整 LogID，舊版已取消截尾。</span></footer>
    </section>
  </main>
</template>

<style scoped>
.event-log-page{min-height:100%;padding:26px 30px 36px;background:#f4f7fa;color:#27394d;font-family:inherit}.page-head{display:flex;justify-content:space-between;align-items:flex-start;gap:18px;margin:0 auto 18px;max-width:1600px}.eyebrow{margin:0 0 7px;color:#72849a;font-size:10px;font-weight:800;letter-spacing:.13em}.page-head h1{margin:0;color:#1d334b;font-size:25px}.subtitle{margin:7px 0 0;color:#718095;font-size:13px}.head-actions{display:flex;align-items:center;gap:10px}.dev-pill,.readonly-tag{padding:6px 10px;border-radius:999px;background:#e4f1f8;color:#286388;font-size:11px;font-weight:800;white-space:nowrap}.button{min-height:35px;padding:0 13px;border:1px solid #cdd8e2;border-radius:7px;background:#fff;color:#39516a;font:inherit;font-size:12px;font-weight:700;cursor:pointer}.button:hover{border-color:#8daac1}.button.primary{border-color:#2c6c94;background:#2c6c94;color:#fff}.button.quiet{background:#fff}.source-note,.query-card,.results-card,.empty-state{max-width:1600px;margin:0 auto 16px;border:1px solid #dfe6ed;border-radius:11px;background:#fff;box-shadow:0 2px 8px #22384d08}.source-note{padding:12px 15px;border-left:3px solid #5b91b4;background:#f2f8fc;color:#496278;font-size:12px;line-height:1.65}.source-note strong{color:#1e5b82}.query-card,.results-card{padding:18px 20px}.section-heading,.results-head{display:flex;justify-content:space-between;align-items:center;gap:14px;margin-bottom:15px}.section-heading h2,.results-head h2{margin:0;color:#233b53;font-size:16px}.section-heading p,.results-head p{margin:5px 0 0;color:#7b8998;font-size:12px}.admin-toggle{display:flex;align-items:center;gap:7px;color:#65778a;font-size:12px;font-weight:700}.admin-toggle input{accent-color:#427ba0}.query-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:13px 16px}.query-grid label{display:flex;min-width:0;flex-direction:column;gap:6px;color:#54697d;font-size:11px;font-weight:700}.query-grid input,.query-grid select{box-sizing:border-box;width:100%;min-height:36px;padding:7px 9px;border:1px solid #ced8e2;border-radius:7px;background:#fff;color:#2a3e53;font:inherit;font-size:12px}.query-grid input:disabled{background:#f1f4f7;color:#778597}.help-note{margin:13px 0 0;padding:9px 11px;border-radius:7px;background:#f4f7fa;color:#708195;font-size:11px;line-height:1.6}.validation{margin:10px 0 0;color:#a43942;font-size:12px}.query-actions{display:flex;justify-content:space-between;align-items:center;gap:14px;margin-top:14px}.query-actions>div{display:flex;gap:8px}.feedback{color:#47708d;font-size:11px}.results-head{margin-bottom:12px}.results-head p{margin-bottom:0}.table-scroll{overflow:auto;border:1px solid #e0e6ec;border-radius:8px}table{width:100%;min-width:1370px;border-collapse:collapse;font-size:11px}th{position:sticky;top:0;padding:10px 9px;background:#f0f4f7;color:#52677c;text-align:left;font-weight:800;white-space:nowrap}td{max-width:220px;padding:9px;border-top:1px solid #edf0f3;color:#33485e;overflow-wrap:anywhere}tbody tr{cursor:pointer}tbody tr:hover{background:#f5f9fc}tbody tr.selected{background:#eaf3f9}.nowrap{white-space:nowrap}.empty-row{height:80px;color:#8996a4;text-align:center}.grid-footer{display:flex;justify-content:space-between;gap:12px;margin-top:10px;color:#667a8e;font-size:11px}.grid-footer span{color:#8592a1}.empty-state{padding:36px;text-align:center;color:#8794a4}
@media(max-width:900px){.event-log-page{padding:18px}.page-head,.section-heading,.results-head,.grid-footer{align-items:flex-start;flex-direction:column}.query-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.head-actions{width:100%;justify-content:space-between}.query-actions{align-items:flex-start;flex-direction:column}.query-actions>div{align-self:flex-end}}
@media(max-width:560px){.query-grid{grid-template-columns:1fr}.query-card,.results-card{padding:15px}.page-head h1{font-size:21px}}
</style>
