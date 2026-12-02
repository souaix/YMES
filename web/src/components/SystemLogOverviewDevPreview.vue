<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type Source = 'WEBSERVICE' | 'AUTO' | 'ERPTRANSACTION'
type RecordType = 0 | 1 | 2
type DetailTab = 'classification' | 'webservice' | 'autorun' | 'erp'

interface LogRow {
  id: string
  source: Source
  recordType: RecordType
  recordDate: string
  serviceName: string
  jobNo: string
  functionId: string
  logClass: string
  userId: string
  computerName: string
  keyField: string
  keyValue: string
  description: string
  returnMsg: string
  serverName: string
  status: string
  result: string
  errorCode: string
  transactionId: string
  sendTime: string
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

function pad(value: number): string { return String(value).padStart(2, '0') }
function toLocalInput(value: Date): string {
  return value.getFullYear() + '-' + pad(value.getMonth() + 1) + '-' + pad(value.getDate()) + 'T' + pad(value.getHours()) + ':' + pad(value.getMinutes()) + ':' + pad(value.getSeconds())
}
function localDateKey(value: Date): string { return value.getFullYear() + '-' + pad(value.getMonth() + 1) + '-' + pad(value.getDate()) }
function formatDate(value: string): string { return new Date(value).toLocaleString('zh-TW', { hour12: false }) }
function formatDay(value: string): string { return value.slice(5).replace('-', '/') }
function typeLabel(value: RecordType): string { return value === 0 ? 'Event' : value === 1 ? 'Warning' : 'Error' }
function typeClass(value: RecordType): string { return value === 0 ? 'event' : value === 1 ? 'warning' : 'error' }
function sourceLabel(value: Source): string {
  return value === 'WEBSERVICE' ? 'WebService' : value === 'AUTO' ? 'AutoRun' : 'ERP Transaction'
}
function sourceIdentifier(row: LogRow): string {
  return row.source === 'WEBSERVICE' ? row.serviceName : row.source === 'AUTO' ? row.jobNo : row.functionId
}
function sourceMeta(row: LogRow): string {
  if (row.source === 'WEBSERVICE') return row.userId + ' · ' + row.keyValue
  if (row.source === 'AUTO') return row.logClass + ' · ' + row.serverName
  return row.transactionId + ' · ' + row.userId
}
function detailMessage(row: LogRow): string {
  if (row.source === 'WEBSERVICE') return row.description
  if (row.source === 'AUTO') return row.returnMsg
  return row.result + ' · ' + row.errorCode
}
function dayAgo(days: number, hour: number, minute: number): string {
  const date = new Date()
  date.setDate(date.getDate() - days)
  date.setHours(hour, minute, 0, 0)
  return date.toISOString()
}

const rows: LogRow[] = []
const serviceNames = ['wsSYS', 'wsWIP', 'wsERP', 'wsMOC', 'wsINV']
const jobNames = ['JOB-MATERIAL-SYNC', 'JOB-LOT-CLOSE', 'JOB-ERP-OUT', 'JOB-CLEANUP']
const functionNames = ['MO_RELEASE', 'REPORT_OUTPUT', 'LOT_RESULT', 'MATERIAL_ISSUE']
const users = ['11019', '22008', '33012']
const types: RecordType[] = [0, 1, 2]
let nextId = 1
for (let days = 0; days <= 30; days += 1) {
  for (let sourceIndex = 0; sourceIndex < 3; sourceIndex += 1) {
    for (let typeIndex = 0; typeIndex < types.length; typeIndex += 1) {
      const recordType = types[typeIndex]
      const source = (['WEBSERVICE', 'AUTO', 'ERPTRANSACTION'] as Source[])[sourceIndex]
      const time = dayAgo(days, 7 + ((days + sourceIndex + typeIndex) % 12), (sourceIndex * 13 + typeIndex * 17) % 60)
      const userId = users[(days + sourceIndex) % users.length]
      const isLogin = source === 'WEBSERVICE' && recordType === 0 && days % 2 === 0
      const transactionId = 'ERP-' + String(261202 - days).slice(-6) + '-' + String(sourceIndex * 3 + typeIndex + 1).padStart(2, '0')
      rows.push({
        id: 'dev-log-' + String(nextId++).padStart(4, '0'),
        source,
        recordType,
        recordDate: time,
        serviceName: serviceNames[(days + typeIndex) % serviceNames.length],
        jobNo: jobNames[(days + typeIndex) % jobNames.length],
        functionId: functionNames[(days + typeIndex) % functionNames.length],
        logClass: source === 'ERPTRANSACTION' ? 'ERP' : source === 'AUTO' ? 'SCHEDULE' : 'MES',
        userId,
        computerName: source === 'WEBSERVICE' ? 'MES-APP-' + String((days % 3) + 1).padStart(2, '0') : 'OFFICE-PC',
        keyField: isLogin ? 'ChkUserSecurity Login Suecess!' : 'TransactionID',
        keyValue: isLogin ? '11019' : 'MO261202' + String(days).padStart(2, '0'),
        description: recordType === 2 ? 'Request validation failed' : recordType === 1 ? 'Retry scheduled after timeout' : isLogin ? 'User login succeeded' : 'Request completed',
        returnMsg: recordType === 2 ? 'Job step returned error code 42' : recordType === 1 ? 'Job completed with warning' : 'Job completed successfully',
        serverName: 'MES-BATCH-' + String((days % 2) + 1).padStart(2, '0'),
        status: recordType === 0 ? 'Success' : recordType === 1 ? 'Warning' : 'Error',
        result: recordType === 0 ? 'Success' : recordType === 1 ? 'Warning' : 'Error',
        errorCode: recordType === 2 ? '0000-200001' : recordType === 1 ? '0000-200015' : '0000-999999',
        transactionId,
        sendTime: time,
      })
    }
  }
}

const today = new Date()
const firstOfMonth = new Date(today.getFullYear(), today.getMonth(), 1, 0, 0, 0, 0)
const endOfToday = new Date(today.getFullYear(), today.getMonth(), today.getDate(), 23, 59, 59, 0)
const fromDateInput = ref(toLocalInput(firstOfMonth))
const endDateInput = ref(toLocalInput(endOfToday))
const appliedFrom = ref(fromDateInput.value)
const appliedEnd = ref(endDateInput.value)
const validationError = ref('')
const notice = ref('DEV 合成資料；總覽與明細只在瀏覽器記憶體運作，不呼叫 Service 或資料庫。')
const detailType = ref<RecordType | null>(null)
const detailTab = ref<DetailTab>('classification')
const detailTypeLabel = computed(() => detailType.value === null ? '' : typeLabel(detailType.value))
const hasResult = ref(true)
const queryDirty = computed(() => hasResult.value && (fromDateInput.value !== appliedFrom.value || endDateInput.value !== appliedEnd.value))

function resetPreview(): void {
  const current = new Date()
  fromDateInput.value = toLocalInput(new Date(current.getFullYear(), current.getMonth(), 1, 0, 0, 0, 0))
  endDateInput.value = toLocalInput(new Date(current.getFullYear(), current.getMonth(), current.getDate(), 23, 59, 59, 0))
  appliedFrom.value = fromDateInput.value; appliedEnd.value = endDateInput.value
  hasResult.value = true; detailType.value = null; detailTab.value = 'classification'
  validationError.value = ''
  notice.value = 'DEV 合成資料；總覽與明細只在瀏覽器記憶體運作，不呼叫 Service 或資料庫。'
}
watch([usesDevelopmentPreview, () => props.currentUserNo], resetPreview, { flush: 'sync' })
watch([fromDateInput, endDateInput], () => { detailType.value = null; detailTab.value = 'classification' }, { flush: 'sync' })

const periodRows = computed(() => {
  if (!hasResult.value) return []
  const from = new Date(appliedFrom.value).getTime()
  const end = new Date(appliedEnd.value).getTime()
  return rows.filter((row) => {
    const value = new Date(row.recordDate).getTime()
    return value >= from && value <= end
  })
})
const counts = computed(() => ({
  event: periodRows.value.filter((row) => row.recordType === 0).length,
  warning: periodRows.value.filter((row) => row.recordType === 1).length,
  error: periodRows.value.filter((row) => row.recordType === 2).length,
}))
const totalCount = computed(() => counts.value.event + counts.value.warning + counts.value.error)
const chartDays = computed(() => {
  if (!hasResult.value) return []
  const from = new Date(appliedFrom.value)
  const end = new Date(appliedEnd.value)
  const cursor = new Date(from.getFullYear(), from.getMonth(), from.getDate())
  const last = new Date(end.getFullYear(), end.getMonth(), end.getDate())
  const daily: Array<{ key: string; event: number; warning: number; error: number; percent: number; login: number }> = []
  while (cursor <= last && daily.length < 32) {
    const key = localDateKey(cursor)
    const dayRows = periodRows.value.filter((row) => localDateKey(new Date(row.recordDate)) === key)
    const event = dayRows.filter((row) => row.recordType === 0).length
    const warning = dayRows.filter((row) => row.recordType === 1).length
    const error = dayRows.filter((row) => row.recordType === 2).length
    const total = event + warning + error
    daily.push({
      key,
      event,
      warning,
      error,
      percent: total === 0 ? 0 : Math.round(((warning + error) / total) * 10000) / 100,
      login: dayRows.filter((row) => row.source === 'WEBSERVICE' && row.keyField === 'ChkUserSecurity Login Suecess!').length,
    })
    cursor.setDate(cursor.getDate() + 1)
  }
  return daily
})
const dailyMax = computed(() => Math.max(1, ...chartDays.value.map((day) => day.event + day.warning + day.error)))
const loginMax = computed(() => Math.max(1, ...chartDays.value.map((day) => day.login)))
const categoryStyle = computed(() => {
  const total = totalCount.value || 1
  const eventEnd = Math.round(counts.value.event / total * 10000) / 100
  const warningEnd = Math.round((counts.value.event + counts.value.warning) / total * 10000) / 100
  return 'conic-gradient(#29a875 0 ' + eventEnd + '%, #e9b33d ' + eventEnd + '% ' + warningEnd + '%, #d4554d ' + warningEnd + '% 100%)'
})
const errorTopList = computed(() => {
  const groups = new Map<string, { key: string; source: Source; count: number; first: string; last: string }>()
  for (const row of periodRows.value.filter((item) => item.recordType === 2)) {
    const key = row.source + '|' + sourceIdentifier(row)
    const existing = groups.get(key)
    if (existing) {
      existing.count += 1
      if (row.recordDate < existing.first) existing.first = row.recordDate
      if (row.recordDate > existing.last) existing.last = row.recordDate
    } else {
      groups.set(key, { key: sourceIdentifier(row), source: row.source, count: 1, first: row.recordDate, last: row.recordDate })
    }
  }
  return [...groups.values()].sort((a, b) => b.count - a.count).slice(0, 10)
})
const errorTopMax = computed(() => Math.max(1, ...errorTopList.value.map((item) => item.count)))

const detailRows = computed(() => detailType.value === null
  ? []
  : periodRows.value.filter((row) => row.recordType === detailType.value))
const sourceSummary = computed(() => (['WEBSERVICE', 'AUTO', 'ERPTRANSACTION'] as Source[]).map((source) => {
  const sourceRows = detailRows.value.filter((row) => row.source === source)
  const dates = sourceRows.map((row) => row.recordDate).sort()
  return {
    source,
    count: sourceRows.length,
    first: dates[0] || '',
    last: dates[dates.length - 1] || '',
  }
}))
const activeSource = computed<Source | null>(() => {
  if (detailTab.value === 'webservice') return 'WEBSERVICE'
  if (detailTab.value === 'autorun') return 'AUTO'
  if (detailTab.value === 'erp') return 'ERPTRANSACTION'
  return null
})
const activeSourceLabel = computed(() => activeSource.value ? sourceLabel(activeSource.value) : '')
const activeSourceRows = computed(() => activeSource.value
  ? detailRows.value.filter((row) => row.source === activeSource.value).slice(0, 5000)
  : [])
const detailDays = computed(() => {
  if (!activeSource.value) return []
  const groups = new Map<string, number>()
  for (const row of activeSourceRows.value) {
    const key = localDateKey(new Date(row.recordDate))
    groups.set(key, (groups.get(key) || 0) + 1)
  }
  return [...groups.entries()].sort((a, b) => a[0].localeCompare(b[0])).map(([key, count]) => ({ key, count }))
})
const detailDayMax = computed(() => Math.max(1, ...detailDays.value.map((day) => day.count)))
const detailTopGroups = computed(() => {
  const groups = new Map<string, number>()
  for (const row of activeSourceRows.value) {
    const key = sourceIdentifier(row) || '(未提供)'
    groups.set(key, (groups.get(key) || 0) + 1)
  }
  return [...groups.entries()].sort((a, b) => b[1] - a[1]).slice(0, 10)
})
const detailTopMax = computed(() => Math.max(1, ...detailTopGroups.value.map((item) => item[1])))

function query(): void {
  if (!usesDevelopmentPreview.value || detailType.value !== null) return
  hasResult.value = false
  closeDetail()
  validationError.value = ''
  if (!fromDateInput.value || !endDateInput.value) {
    validationError.value = '請輸入起訖日期。'
    return
  }
  const from = new Date(fromDateInput.value)
  const end = new Date(endDateInput.value)
  if (!Number.isFinite(from.getTime()) || !Number.isFinite(end.getTime())) {
    validationError.value = '請輸入有效的起訖日期。'
    return
  }
  if (from > end) {
    validationError.value = 'From Date 不可晚於 End Date。'
    return
  }
  const monthAgo = new Date(end)
  const originalDay = monthAgo.getDate()
  monthAgo.setDate(1)
  monthAgo.setMonth(monthAgo.getMonth() - 1)
  const lastDayOfTargetMonth = new Date(monthAgo.getFullYear(), monthAgo.getMonth() + 1, 0).getDate()
  monthAgo.setDate(Math.min(originalDay, lastDayOfTargetMonth))
  if (from < monthAgo) {
    validationError.value = '來源僅允許查詢一個月內的資料。'
    return
  }
  appliedFrom.value = fromDateInput.value
  appliedEnd.value = endDateInput.value
  hasResult.value = true
  closeDetail()
  notice.value = '查詢完成：' + totalCount.value + ' 筆 DEV 合成記錄。'
}

function openDetail(recordType: RecordType): void {
  if (!usesDevelopmentPreview.value || !hasResult.value || queryDirty.value || detailType.value !== null) return
  detailType.value = recordType
  detailTab.value = 'classification'
  notice.value = '已開啟 ' + typeLabel(recordType) + ' 分類統計；選來源列或分頁檢視明細。'
}
function closeDetail(): void { detailType.value = null }
function setDetailTab(tab: DetailTab): void {
  if (!usesDevelopmentPreview.value || !hasResult.value || queryDirty.value || detailType.value === null) return
  detailTab.value = tab
  if (tab !== 'classification') notice.value = '已載入 ' + sourceLabel(activeSource.value!) + ' 合成明細，最多顯示來源上限 5,000 筆。'
}
function selectSource(source: Source): void {
  setDetailTab(source === 'WEBSERVICE' ? 'webservice' : source === 'AUTO' ? 'autorun' : 'erp')
}
</script>

<template>
  <main v-if="usesDevelopmentPreview" class="log-overview-page">
    <div :inert="detailType !== null">
    <header class="page-head">
      <div><p class="eyebrow">SYS SS404 · LOG OVERVIEW</p><h1>日誌總覽</h1><p>整合 WebService、AutoRun 與 ERP 交易紀錄。</p></div>
      <button class="close-button" @click="emit('close')">Close</button>
    </header>

    <p class="dev-note">{{ notice }}</p>
    <section class="filter-panel">
      <label><span>From Date</span><input v-model="fromDateInput" type="datetime-local" step="1"></label>
      <label><span>End Date</span><input v-model="endDateInput" type="datetime-local" step="1"></label>
      <button class="primary" @click="query">Query</button>
      <p class="range-note">預設為本月 1 日至今日；來源最多查詢一個月。</p>
      <p v-if="queryDirty" class="validation-error">條件已變更，請重新查詢後再開啟明細。</p>
      <p v-if="validationError" class="validation-error">{{ validationError }}</p>
    </section>

    <section v-if="hasResult" class="summary-row">
      <button class="summary-card event" :disabled="queryDirty" @click="openDetail(0)"><span>EVENT</span><strong>{{ counts.event }}</strong><small>Success and user events · 點選查看分類明細</small></button>
      <button class="summary-card warning" :disabled="queryDirty" @click="openDetail(1)"><span>WARNING</span><strong>{{ counts.warning }}</strong><small>點選查看分類明細</small></button>
      <button class="summary-card error" :disabled="queryDirty" @click="openDetail(2)"><span>ERROR</span><strong>{{ counts.error }}</strong><small>點選查看分類明細</small></button>
    </section>

    <section v-if="hasResult" class="chart-grid">
      <article class="chart-card summary-chart">
        <header><div><h2>System Log Overview</h2><small>點選分類圖例開啟明細</small></div><span class="total-badge">{{ totalCount }} 筆</span></header>
        <div class="pie-layout">
          <div class="donut" :style="{ background: categoryStyle }"><span>{{ totalCount }}<small>Total</small></span></div>
          <div class="legend-list">
            <button :disabled="queryDirty" @click="openDetail(0)"><i class="dot event-dot"></i><span>Event</span><strong>{{ counts.event }}</strong></button>
            <button :disabled="queryDirty" @click="openDetail(1)"><i class="dot warning-dot"></i><span>Warning</span><strong>{{ counts.warning }}</strong></button>
            <button :disabled="queryDirty" @click="openDetail(2)"><i class="dot error-dot"></i><span>Error</span><strong>{{ counts.error }}</strong></button>
          </div>
        </div>
      </article>

      <article class="chart-card trend-chart">
        <header><div><h2>每日事件數與警示比例</h2><small>柱狀：Error／Warning／Event；比例為 (Error + Warning) ÷ Total</small></div></header>
        <div class="daily-bars">
          <div v-for="day in chartDays" :key="day.key" class="day-column">
            <span class="percent-label">{{ day.percent }}%</span>
            <div class="stack" :title="day.key + ' · ' + day.percent + '%'">
              <i class="error-segment" :style="{ height: Math.max(day.error ? 3 : 0, day.error / dailyMax * 92) + 'px' }"></i>
              <i class="warning-segment" :style="{ height: Math.max(day.warning ? 3 : 0, day.warning / dailyMax * 92) + 'px' }"></i>
              <i class="event-segment" :style="{ height: Math.max(day.event ? 3 : 0, day.event / dailyMax * 92) + 'px' }"></i>
            </div>
            <small>{{ formatDay(day.key) }}</small>
          </div>
          <p v-if="!chartDays.length" class="empty">此日期範圍沒有資料。</p>
        </div>
      </article>

      <article class="chart-card login-chart">
        <header><div><h2>Login Overview</h2><small>依 WebService EventLog 的登入 KeyField 計數</small></div></header>
        <div class="daily-bars login-bars">
          <div v-for="day in chartDays" :key="day.key" class="day-column">
            <span class="percent-label">{{ day.login }}</span>
            <div class="stack"><i class="login-segment" :style="{ height: Math.max(day.login ? 3 : 0, day.login / loginMax * 92) + 'px' }"></i></div>
            <small>{{ formatDay(day.key) }}</small>
          </div>
        </div>
      </article>

      <article class="chart-card top-error-chart">
        <header><div><h2>Top 10 Error Service</h2><small>WebService ServiceName、ERP FunctionID、AutoRun JobNo</small></div></header>
        <div v-if="errorTopList.length" class="rank-list">
          <div v-for="(item, index) in errorTopList" :key="item.source + item.key" class="rank-row">
            <span class="rank-index">{{ index + 1 }}</span><span class="rank-name" :title="item.key">{{ item.key }}</span>
            <div class="rank-track"><i :style="{ width: (item.count / errorTopMax * 100) + '%' }"></i></div>
            <strong>{{ item.count }}</strong><small>{{ sourceLabel(item.source) }}</small>
          </div>
        </div>
        <div v-else class="empty">此日期範圍沒有錯誤記錄。</div>
      </article>
    </section>

    <footer class="source-foot">DEV 假資料。來源 Form 初始載入總覽；只有 Event／Warning／Error 圓餅分類開啟明細對話框。此頁不呼叫 Service、Oracle 或 PostgreSQL。</footer>
    </div>

    <div v-if="detailType !== null" class="overlay" @click.self="closeDetail">
      <section class="detail-dialog">
        <header class="dialog-head">
          <div><p class="eyebrow">SYSTEM LOG DETAIL</p><h2>{{ detailTypeLabel }} · {{ appliedFrom.replace('T', ' ') }} — {{ appliedEnd.replace('T', ' ') }}</h2><small>共 {{ detailRows.length }} 筆合成記錄；來源明細最多 5,000 筆。</small></div>
          <button class="close-button" @click="closeDetail">Close</button>
        </header>
        <nav class="detail-tabs">
          <button :class="{ active: detailTab === 'classification' }" @click="setDetailTab('classification')">分類統計</button>
          <button :class="{ active: detailTab === 'webservice' }" @click="setDetailTab('webservice')">WebService</button>
          <button :class="{ active: detailTab === 'autorun' }" @click="setDetailTab('autorun')">AutoRun</button>
          <button :class="{ active: detailTab === 'erp' }" @click="setDetailTab('erp')">ERP Transaction</button>
        </nav>

        <section v-if="detailTab === 'classification'" class="detail-content">
          <div class="source-summary-grid">
            <button v-for="item in sourceSummary" :key="item.source" class="source-summary" @dblclick="selectSource(item.source)" @click="selectSource(item.source)">
              <span>{{ sourceLabel(item.source) }}</span><strong>{{ item.count }}</strong>
              <small>{{ item.first ? formatDate(item.first) + ' — ' + formatDate(item.last) : '此分類沒有資料' }}</small>
              <em>點選進入來源明細</em>
            </button>
          </div>
          <article class="inner-card">
            <h3>分類統計 · 依日期與來源</h3>
            <div class="classification-table-wrap"><table><thead><tr><th>日期</th><th>WebService</th><th>AutoRun</th><th>ERP Transaction</th><th>合計</th></tr></thead>
              <tbody>
                <tr v-for="day in chartDays" :key="day.key">
                  <td>{{ day.key }}</td>
                  <td>{{ detailRows.filter((row) => row.source === 'WEBSERVICE' && localDateKey(new Date(row.recordDate)) === day.key).length }}</td>
                  <td>{{ detailRows.filter((row) => row.source === 'AUTO' && localDateKey(new Date(row.recordDate)) === day.key).length }}</td>
                  <td>{{ detailRows.filter((row) => row.source === 'ERPTRANSACTION' && localDateKey(new Date(row.recordDate)) === day.key).length }}</td>
                  <td>{{ detailRows.filter((row) => localDateKey(new Date(row.recordDate)) === day.key).length }}</td>
                </tr>
              </tbody>
            </table></div>
          </article>
          <p class="source-note">分類統計的列可雙擊或點選切換來源分頁；來源明細由分頁切換時才載入。</p>
        </section>

        <section v-else class="detail-content source-detail">
          <div class="mini-chart-row">
            <article class="inner-card mini-chart"><h3>每日數量</h3>
              <div class="mini-bars"><div v-for="day in detailDays" :key="day.key" class="mini-bar"><span>{{ day.count }}</span><i :style="{ height: (day.count / detailDayMax * 78) + 'px' }"></i><small>{{ formatDay(day.key) }}</small></div></div>
            </article>
            <article class="inner-card mini-chart"><h3>{{ detailTab === 'webservice' ? 'ServiceName' : detailTab === 'autorun' ? 'JobNo' : 'FunctionID' }} 數量</h3>
              <div class="mini-ranks"><div v-for="item in detailTopGroups" :key="item[0]" class="mini-rank"><span :title="item[0]">{{ item[0] }}</span><i :style="{ width: (item[1] / detailTopMax * 100) + '%' }"></i><strong>{{ item[1] }}</strong></div></div>
            </article>
          </div>
          <article class="inner-card record-card">
            <h3>{{ activeSourceLabel }} 記錄 <small>顯示 {{ activeSourceRows.length }} 筆</small></h3>
            <div class="record-table-wrap"><table><thead><tr><th>發生時間</th><th>類別</th><th>來源識別</th><th>LogClass／關聯</th><th>訊息</th></tr></thead>
              <tbody>
                <tr v-for="row in activeSourceRows" :key="row.id">
                  <td>{{ formatDate(row.recordDate) }}</td><td><span class="type-pill" :class="typeClass(row.recordType)">{{ typeLabel(row.recordType) }}</span></td>
                  <td>{{ sourceIdentifier(row) }}</td><td>{{ sourceMeta(row) }}</td><td class="message-cell">{{ detailMessage(row) }}</td>
                </tr>
                <tr v-if="!activeSourceRows.length"><td colspan="5" class="empty">此來源沒有符合條件的合成記錄。</td></tr>
              </tbody>
            </table></div>
          </article>
        </section>
      </section>
    </div>
  </main>
  <main v-else class="preview-off">此模組只提供 DEV 假資料預覽。</main>
</template>

<style scoped>
.log-overview-page{height:100%;overflow:auto;padding:20px 24px 24px;background:#f2f5f8;color:#23384b;font:13px/1.45 "Segoe UI",Arial,sans-serif}
.page-head,.chart-card header,.dialog-head{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-head{margin-bottom:12px}.page-head h1{margin:2px 0;font-size:25px}.page-head p{margin:3px 0;color:#728395}.eyebrow{margin:0;color:#6e879a;font-size:10px;font-weight:800;letter-spacing:.13em}.close-button,.filter-panel button,.detail-tabs button{border:1px solid #c5d0da;border-radius:5px;background:#fff;color:#334e64;padding:7px 12px;cursor:pointer;font:inherit}.close-button:hover,.filter-panel button:hover,.detail-tabs button:hover{background:#f6f9fb}.dev-note{margin:8px 0;padding:8px 11px;border:1px solid #c9d8e4;border-radius:6px;background:#eaf3f8;color:#44657e;font-size:11px}
.filter-panel{display:flex;align-items:end;gap:12px;flex-wrap:wrap;margin-bottom:12px;padding:12px;border:1px solid #d6dfe7;border-radius:7px;background:white}.filter-panel label{display:flex;flex-direction:column;gap:4px;color:#718395;font-size:10px}.filter-panel input{width:205px;border:1px solid #cbd5dd;border-radius:4px;padding:6px;color:#344d62;font:inherit}.filter-panel .primary{border-color:#2874a9;background:#2874a9;color:white}.range-note{margin:0 0 7px;color:#718395;font-size:10px}.validation-error{flex-basis:100%;margin:0;color:#b53e3e;font-size:11px}
.summary-row{display:grid;grid-template-columns:repeat(3,minmax(150px,1fr));gap:10px;margin-bottom:12px}.summary-card{display:grid;grid-template-columns:1fr auto;align-items:center;gap:1px 10px;padding:11px 14px;border:1px solid #d5dfe6;border-left:4px solid;border-radius:6px;background:white;text-align:left;cursor:pointer}.summary-card:hover{transform:translateY(-1px);box-shadow:0 4px 10px #1c3c5512}.summary-card span{color:#758696;font-size:9px;font-weight:800;letter-spacing:.12em}.summary-card strong{grid-row:span 2;font-size:27px;font-variant-numeric:tabular-nums}.summary-card small{color:#82909c;font-size:9px}.summary-card.event{border-left-color:#29a875}.summary-card.warning{border-left-color:#e0ab36}.summary-card.error{border-left-color:#d4554d}
.chart-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:11px}.chart-card,.inner-card{min-width:0;border:1px solid #d8e0e6;border-radius:7px;background:#fff;box-shadow:0 2px 6px #29445b08}.chart-card{min-height:220px;padding:13px}.chart-card header{align-items:flex-start;margin-bottom:10px}.chart-card h2{margin:0;font-size:14px}.chart-card header small{display:block;margin-top:3px;color:#84919d;font-size:9px}.total-badge{padding:4px 8px;border-radius:12px;background:#eef3f6;color:#5c7183;font-size:10px}
.pie-layout{display:flex;align-items:center;justify-content:center;gap:32px;min-height:160px}.donut{position:relative;display:grid;width:142px;height:142px;place-items:center;border-radius:50%}.donut::before{position:absolute;width:91px;height:91px;border-radius:50%;background:#fff;content:""}.donut span{z-index:1;display:flex;flex-direction:column;text-align:center;font-size:20px;font-weight:750}.donut span small{color:#8997a3;font-size:9px;font-weight:500}.legend-list{display:grid;gap:11px}.legend-list button{display:grid;grid-template-columns:12px 86px 36px;align-items:center;gap:8px;border:0;background:transparent;color:#52687b;text-align:left;cursor:pointer}.legend-list button:hover span{text-decoration:underline}.legend-list strong{text-align:right;color:#293f53}.dot{width:9px;height:9px;border-radius:50%}.event-dot{background:#29a875}.warning-dot{background:#e9b33d}.error-dot{background:#d4554d}
.daily-bars{display:flex;align-items:flex-end;gap:5px;min-height:156px;overflow-x:auto;padding:4px 2px 0}.day-column{display:flex;min-width:24px;flex:1;flex-direction:column;align-items:center;justify-content:flex-end;gap:3px}.percent-label{height:13px;color:#788995;font-size:8px;white-space:nowrap}.stack{display:flex;height:98px;flex-direction:column;justify-content:flex-end;width:14px;overflow:hidden;border-radius:3px 3px 0 0;background:#f3f6f8}.stack i{display:block;min-height:0;width:100%}.error-segment{background:#d4554d}.warning-segment{background:#e9b33d}.event-segment{background:#29a875}.login-segment{display:block;width:100%;background:#bb54ba}.day-column small{color:#87939e;font-size:8px;white-space:nowrap}.login-bars .stack{width:17px}.rank-list{display:grid;gap:7px}.rank-row{display:grid;grid-template-columns:18px minmax(85px,1fr) minmax(60px,1.4fr) 24px 82px;align-items:center;gap:7px;font-size:9px}.rank-index{color:#8b9aa6}.rank-name{overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.rank-track{height:7px;border-radius:5px;background:#edf1f4;overflow:hidden}.rank-track i{display:block;height:100%;border-radius:5px;background:#d45a50}.rank-row strong{text-align:right;font-variant-numeric:tabular-nums}.rank-row small{color:#81909c;font-size:8px}.empty{padding:18px;text-align:center;color:#8795a1}.source-foot{padding-top:10px;color:#8694a0;font-size:9px}
.overlay{position:fixed;inset:0;z-index:1100;display:grid;place-items:center;padding:18px;background:#17293b99}.detail-dialog{display:flex;width:min(1180px,97vw);max-height:94vh;flex-direction:column;overflow:hidden;border:1px solid #bbc8d1;border-radius:8px;background:#f5f7f9;box-shadow:0 18px 55px #10243755}.dialog-head{flex:none;padding:13px 16px;border-bottom:1px solid #d8e0e6;background:#fff}.dialog-head h2{margin:3px 0;font-size:16px}.dialog-head small{color:#81909d;font-size:9px}.detail-tabs{display:flex;flex:none;gap:5px;padding:10px 13px 0;border-bottom:1px solid #d6dfe6;background:#fff}.detail-tabs button{border-bottom-left-radius:0;border-bottom-right-radius:0}.detail-tabs button.active{border-color:#8db1cb;background:#edf6fb;color:#1c618c}.detail-content{overflow:auto;padding:12px}.source-summary-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:9px;margin-bottom:11px}.source-summary{display:flex;flex-direction:column;align-items:flex-start;gap:3px;padding:10px;border:1px solid #d6dfe6;border-radius:6px;background:#fff;text-align:left;cursor:pointer}.source-summary:hover{border-color:#9bb9ce;background:#f5fafc}.source-summary span{color:#708396;font-size:9px}.source-summary strong{font-size:22px}.source-summary small{color:#83919d;font-size:8px}.source-summary em{color:#2875a6;font-size:8px;font-style:normal}.inner-card{padding:10px;margin-bottom:10px}.inner-card h3{margin:0 0 9px;font-size:11px}.classification-table-wrap,.record-table-wrap{max-height:280px;overflow:auto}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:9px}th{position:sticky;top:0;z-index:1;background:#eef3f6;color:#63798b;text-align:left;font-size:8px}th,td{padding:6px 8px;border-bottom:1px solid #edf0f2}tbody tr:hover{background:#f2f8fb}.source-note{margin:0;color:#82909c;font-size:9px}
.mini-chart-row{display:grid;grid-template-columns:1fr 1fr;gap:10px}.mini-chart{min-height:145px}.mini-bars{display:flex;align-items:flex-end;gap:6px;min-height:105px;overflow:auto}.mini-bar{display:flex;min-width:28px;flex:1;flex-direction:column;align-items:center;gap:3px}.mini-bar span,.mini-bar small{color:#81909c;font-size:8px}.mini-bar i{width:16px;max-height:78px;border-radius:3px 3px 0 0;background:#5e9dbf}.mini-ranks{display:grid;gap:7px}.mini-rank{display:grid;grid-template-columns:minmax(70px,1fr) minmax(45px,1.4fr) 20px;align-items:center;gap:8px;font-size:8px}.mini-rank span{overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.mini-rank i{height:7px;border-radius:4px;background:#77a9c1}.mini-rank strong{text-align:right}.record-card h3 small{margin-left:6px;color:#83909b;font-size:8px;font-weight:400}.message-cell{max-width:330px;overflow:hidden;text-overflow:ellipsis}.type-pill{padding:2px 5px;border-radius:8px;background:#e4f3ec;color:#33815c}.type-pill.warning{background:#fff4d9;color:#8e6b20}.type-pill.error{background:#fdebe9;color:#a94740}.preview-off{height:100%;display:grid;place-items:center;color:#83919c}
@media(max-width:900px){.chart-grid{grid-template-columns:1fr}.summary-row{grid-template-columns:1fr}.rank-row{grid-template-columns:18px minmax(70px,1fr) minmax(45px,1fr) 22px 70px}.mini-chart-row{grid-template-columns:1fr}}
@media(max-width:560px){.log-overview-page{padding:12px}.filter-panel{align-items:stretch;flex-direction:column}.filter-panel input{width:100%;box-sizing:border-box}.source-summary-grid{grid-template-columns:1fr}.detail-dialog{max-height:98vh}.dialog-head{align-items:flex-start}.detail-tabs{overflow:auto}.detail-tabs button{white-space:nowrap}.rank-row{grid-template-columns:16px minmax(65px,1fr) 55px 20px}.rank-row small{display:none}}
</style>
