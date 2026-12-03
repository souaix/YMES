<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type ServiceLog = {
  serialNo: string; nodeIp: string; nodeName: string; serviceName: string
  serviceType: 0 | 1; status: number; monitorTime: string; exceptionInfo: string
  monitorType: 0 | 1; sendMail: 0 | 1; noticeGroupNo: string
}
type QueryDraft = {
  useIp: boolean; nodeIp: string; useNodeName: boolean; nodeName: string
  useServiceName: boolean; serviceName: string; useMonitorType: boolean; monitorType: string
  useMonitorTime: boolean; fromTime: string; endTime: string
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const isDevPreview = computed(() => import.meta.env.DEV && props.developmentPreview && !!props.currentUserNo.trim())

function localDateTime(date: Date): string {
  const pad = (value: number) => String(value).padStart(2, '0')
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}`
}
function localStamp(hoursAgo: number): string {
  const date = new Date(Date.now() - hoursAgo * 60 * 60 * 1000)
  return localDateTime(date).replace('T', ' ').slice(0, 19)
}
function defaultQuery(): QueryDraft {
  const start = new Date()
  start.setDate(start.getDate() - 14)
  start.setHours(0, 0, 0, 0)
  const end = new Date()
  end.setHours(23, 59, 59, 0)
  return {
    useIp: false, nodeIp: '', useNodeName: false, nodeName: '', useServiceName: false, serviceName: '',
    useMonitorType: false, monitorType: '', useMonitorTime: false,
    fromTime: localDateTime(start), endTime: localDateTime(end),
  }
}
const queryForm = reactive<QueryDraft>(defaultQuery())
const appliedQuery = ref<QueryDraft | null>(null)
const hasQueried = ref(false)
const queryError = ref('')
watch(queryForm, () => {
  appliedQuery.value = null
  hasQueried.value = false
  queryError.value = ''
}, { deep: true, flush: 'sync' })
watch(() => [props.developmentPreview, props.currentUserNo.trim()] as const, () => {
  Object.assign(queryForm, defaultQuery())
  appliedQuery.value = null
  hasQueried.value = false
  queryError.value = ''
}, { flush: 'sync' })

// Synthetic state-transition history. It is not loaded from the Agent, Oracle, or an API.
const fixtureLogs: ServiceLog[] = [
  { serialNo: '000000000101', nodeIp: '192.0.2.10', nodeName: '監控代理－北區 A', serviceName: 'YMES Web Site', serviceType: 0, status: 0, monitorTime: localStamp(9), exceptionInfo: '', monitorType: 1, sendMail: 1, noticeGroupNo: 'DEV-NOC;DEV-OPS' },
  { serialNo: '000000000102', nodeIp: '192.0.2.10', nodeName: '監控代理－北區 A', serviceName: 'YMES Job Service', serviceType: 1, status: 2, monitorTime: localStamp(8), exceptionInfo: 'DEV 示意：程序回應逾時', monitorType: 0, sendMail: 1, noticeGroupNo: 'DEV-NOC' },
  { serialNo: '000000000103', nodeIp: '198.51.100.20', nodeName: '監控代理－中區', serviceName: 'Factory Portal', serviceType: 0, status: 3, monitorTime: localStamp(6), exceptionInfo: 'DEV 示意：監控節點未回應', monitorType: 1, sendMail: 0, noticeGroupNo: '' },
  { serialNo: '000000000104', nodeIp: '192.0.2.11', nodeName: '監控代理－北區 B', serviceName: 'MES Batch Processor', serviceType: 1, status: 1, monitorTime: localStamp(3), exceptionInfo: 'DEV 示意：服務已停止', monitorType: 0, sendMail: 1, noticeGroupNo: 'DEV-OPS' },
  { serialNo: '000000000105', nodeIp: '192.0.2.10', nodeName: '監控代理－北區 A', serviceName: 'YMES Job Service', serviceType: 1, status: 0, monitorTime: localStamp(1), exceptionInfo: '', monitorType: 0, sendMail: 1, noticeGroupNo: 'DEV-NOC' },
]

const results = computed(() => {
  const filter = appliedQuery.value
  if (!filter || !hasQueried.value) return []
  return fixtureLogs.filter(row => {
    if (filter.useIp && filter.nodeIp.trim() && row.nodeIp !== filter.nodeIp.trim()) return false
    if (filter.useNodeName && filter.nodeName.trim() && row.nodeName !== filter.nodeName.trim()) return false
    if (filter.useServiceName && filter.serviceName.trim() && row.serviceName !== filter.serviceName.trim()) return false
    if (filter.useMonitorType && filter.monitorType !== '' && String(row.monitorType) !== filter.monitorType) return false
    if (filter.useMonitorTime) {
      const fromDay = filter.fromTime.slice(0, 10)
      const endDay = filter.endTime.slice(0, 10)
      const rowDay = row.monitorTime.slice(0, 10)
      if (!fromDay || !endDay || rowDay < fromDay || rowDay > endDay) return false
    }
    return true
  }).sort((left, right) => left.serialNo.localeCompare(right.serialNo))
})
const activeFilterLabels = computed(() => {
  const filter = appliedQuery.value
  if (!filter) return []
  const labels: string[] = []
  if (filter.useIp && filter.nodeIp.trim()) labels.push(`節點 IP = ${filter.nodeIp.trim()}`)
  if (filter.useNodeName && filter.nodeName.trim()) labels.push(`節點名稱 = ${filter.nodeName.trim()}`)
  if (filter.useServiceName && filter.serviceName.trim()) labels.push(`程序名稱 = ${filter.serviceName.trim()}`)
  if (filter.useMonitorType && filter.monitorType !== '') labels.push(`監控方式 = ${filter.monitorType === '0' ? '檔案／文件' : '介面'}`)
  if (filter.useMonitorTime) labels.push(`監控日期 = ${filter.fromTime.slice(0, 10)} ～ ${filter.endTime.slice(0, 10)}`)
  return labels
})
const abnormalCount = computed(() => results.value.filter(row => row.status !== 0).length)
const serviceTypeName = (value: number) => value === 0 ? 'IIS 網站' : 'Windows Service'
const monitorTypeName = (value: number) => value === 0 ? '檔案／文件' : '介面'
const statusName = (value: number) => ({ 0: '運作中', 1: '已停止', 2: '異常', 3: '不存在', 4: '其他' } as Record<number, string>)[value] ?? '其他'
const statusClass = (value: number) => ({ 0: 'status-good', 1: 'status-muted', 2: 'status-bad', 3: 'status-warn', 4: 'status-muted' } as Record<number, string>)[value] ?? 'status-muted'

function validLocalDateTime(value: string): boolean {
  const match = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2})(?::(\d{2}))?$/.exec(value)
  if (!match) return false
  const [, yearText, monthText, dayText, hourText, minuteText, secondText = '0'] = match
  const year = Number(yearText), month = Number(monthText), day = Number(dayText)
  if (year < 1 || Number(hourText) > 23 || Number(minuteText) > 59 || Number(secondText) > 59) return false
  const date = new Date(0)
  date.setUTCFullYear(year, month - 1, day)
  return date.getUTCFullYear() === year && date.getUTCMonth() === month - 1 && date.getUTCDate() === day
}
function query(): void {
  if (!isDevPreview.value) return
  queryError.value = ''
  if (queryForm.useMonitorTime && (!validLocalDateTime(queryForm.fromTime) || !validLocalDateTime(queryForm.endTime))) {
    appliedQuery.value = null
    hasQueried.value = false
    queryError.value = '請輸入有效的監控起訖日期與時間。'
    return
  }
  if (queryForm.useMonitorTime && queryForm.fromTime.slice(0, 10) > queryForm.endTime.slice(0, 10)) {
    appliedQuery.value = null
    hasQueried.value = false
    queryError.value = '監控起日不可晚於迄日。'
    return
  }
  appliedQuery.value = { ...queryForm }
  hasQueried.value = true
}
function updateTextFilter(field: 'ip' | 'node' | 'service'): void {
  if (field === 'ip') queryForm.useIp = queryForm.nodeIp.length > 0
  else if (field === 'node') queryForm.useNodeName = queryForm.nodeName.length > 0
  else queryForm.useServiceName = queryForm.serviceName.length > 0
}
function clearTextFilter(field: 'ip' | 'node' | 'service'): void {
  if (field === 'ip') queryForm.nodeIp = ''
  else if (field === 'node') queryForm.nodeName = ''
  else queryForm.serviceName = ''
}
function updateTimeFilter(): void {
  queryForm.useMonitorTime = true
}
</script>

<template>
  <section class="log-page" :data-dev-preview="isDevPreview">
    <header class="page-heading">
      <div><div class="eyebrow">SYS · SS603</div><h1>監控程序日誌查詢</h1><p>依節點、程序監控方式及日期，查閱 Agent 寫入的狀態變化歷程。</p></div>
      <div class="heading-actions"><span v-if="isDevPreview" class="dev-badge">DEV 合成資料</span><button class="btn ghost" @click="emit('close')">返回</button></div>
    </header>
    <template v-if="isDevPreview">
    <div class="notice"><strong>狀態變化歷程</strong><span>Agent 每次執行後都更新目前狀態；只有狀態與前次不同時，才新增這張歷程表的記錄。</span></div>

    <section class="panel query-panel">
      <div class="panel-heading"><div><span class="section-kicker">LOG FILTER</span><h2>查詢條件</h2></div><span class="query-default">日期欄位預設最近 14 天，需勾選才套用</span></div>
      <div class="criteria-grid">
        <div class="criterion"><label class="check-label"><input v-model="queryForm.useIp" type="checkbox" @change="!queryForm.useIp && clearTextFilter('ip')">節點 IP</label><input v-model="queryForm.nodeIp" placeholder="例如 192.0.2.10" @input="updateTextFilter('ip')" @keyup.enter="query"></div>
        <div class="criterion"><label class="check-label"><input v-model="queryForm.useNodeName" type="checkbox" @change="!queryForm.useNodeName && clearTextFilter('node')">節點名稱</label><input v-model="queryForm.nodeName" placeholder="輸入節點名稱" @input="updateTextFilter('node')" @keyup.enter="query"></div>
        <div class="criterion"><label class="check-label"><input v-model="queryForm.useServiceName" type="checkbox" @change="!queryForm.useServiceName && clearTextFilter('service')">監控程序名稱</label><input v-model="queryForm.serviceName" placeholder="輸入程序名稱" @input="updateTextFilter('service')" @keyup.enter="query"></div>
        <div class="criterion"><label class="check-label"><input v-model="queryForm.useMonitorType" type="checkbox">監控方式</label><select v-model="queryForm.monitorType" @change="queryForm.useMonitorType = true"><option value="">不限</option><option value="0">檔案／文件</option><option value="1">介面</option></select></div>
        <div class="criterion time-criterion"><label class="check-label"><input v-model="queryForm.useMonitorTime" type="checkbox">監控時間</label><div class="date-range"><label><span>起</span><input v-model="queryForm.fromTime" type="datetime-local" step="1" :disabled="!queryForm.useMonitorTime" @change="updateTimeFilter"></label><span class="range-separator">至</span><label><span>迄</span><input v-model="queryForm.endTime" type="datetime-local" step="1" :disabled="!queryForm.useMonitorTime" @change="updateTimeFilter"></label></div></div>
      </div>
      <div class="query-footer"><span class="range-note">WinForms 會把起訖值格式化成日期傳入 Core，因此查詢包含起日 00:00:00 至迄日 23:59:59。</span><button class="btn primary" @click="query">查詢</button></div>
      <p v-if="queryError" role="alert">{{ queryError }}</p>
    </section>

    <section class="panel results-panel">
      <div class="panel-heading results-heading"><div><span class="section-kicker">MONITOR HISTORY</span><h2>日誌結果</h2></div><div v-if="hasQueried" class="summary-chips"><span>{{ results.length }} 筆</span><span class="abnormal-chip">非運作中 {{ abnormalCount }}</span></div></div>
      <div v-if="activeFilterLabels.length" class="active-filters"><span>已套用</span><span v-for="label in activeFilterLabels" :key="label" class="filter-chip">{{ label }}</span></div>
      <div class="table-wrap"><table class="log-table"><thead><tr><th>SerialNo</th><th>節點 IP</th><th>節點名稱</th><th>監控程序</th><th>程序類型</th><th>ServiceStatus</th><th>MonitorTime</th><th>ExceptionInfo</th><th>監控方式</th><th>SendMail</th><th>NoticeGroupNo</th></tr></thead><tbody>
        <tr v-for="row in results" :key="row.serialNo"><td class="mono">{{ row.serialNo }}</td><td class="mono">{{ row.nodeIp }}</td><td>{{ row.nodeName }}</td><td class="strong">{{ row.serviceName }}</td><td>{{ serviceTypeName(row.serviceType) }}</td><td><span :class="['status-pill', statusClass(row.status)]">{{ statusName(row.status) }}</span></td><td class="mono">{{ row.monitorTime }}</td><td class="exception-cell" :title="row.exceptionInfo">{{ row.exceptionInfo || '—' }}</td><td>{{ monitorTypeName(row.monitorType) }}</td><td><span :class="['send-pill', row.sendMail ? 'send-on' : 'send-off']">{{ row.sendMail ? '是' : '否' }}</span></td><td>{{ row.noticeGroupNo || '—' }}</td></tr>
        <tr v-if="hasQueried && !results.length"><td colspan="11" class="empty-state">沒有符合條件的日誌記錄。</td></tr>
        <tr v-if="!hasQueried"><td colspan="11" class="empty-state"><strong>尚未查詢</strong><span>勾選需要的條件後，按「查詢」載入本頁合成歷程。</span></td></tr>
      </tbody></table></div>
      <div class="result-footer"><span>排序：SerialNo 遞增</span><span>DEV 固定合成 {{ fixtureLogs.length }} 筆；不呼叫 API 或讀取資料庫。</span></div>
    </section>

    <aside class="handoff-note"><strong>正式 API handoff</strong><span>舊 Core 使用 Select *、字串拼接篩選條件，且不設分頁或筆數上限；正式 API 應要求受控日期範圍、參數化條件、授權範圍與分頁上限。</span></aside>
    <footer class="page-footer"><span>SS603 · MONITOR SERVICE LOG QUERY</span><span>Agent 的 NLog 文字檔是另一種診斷輸出，不是本頁查詢來源。</span></footer>
    </template>
    <p v-else role="status">監控程序日誌查詢尚未接入正式服務。</p>
  </section>
</template>

<style scoped>
.log-page{height:100%;min-height:0;overflow:auto;padding:22px 24px;background:#f3f6fa;color:#172538;font-family:Inter,"Segoe UI",sans-serif;display:flex;flex-direction:column;gap:15px}.page-heading,.heading-actions,.panel-heading,.query-footer,.results-heading,.result-footer{display:flex;align-items:center;justify-content:space-between;gap:14px}.eyebrow,.section-kicker{font-size:10px;letter-spacing:.16em;font-weight:800;color:#71829a}.page-heading h1{font-size:25px;margin:4px 0 3px;letter-spacing:-.03em}.page-heading p{margin:0;color:#64748b;font-size:12px}.heading-actions{flex-shrink:0}.dev-badge{border:1px solid #b4d5ff;background:#eaf4ff;color:#1764ad;border-radius:999px;padding:6px 10px;font-size:11px;font-weight:750}.notice{display:flex;align-items:center;gap:10px;background:#eef6ff;border:1px solid #d6e8ff;border-radius:9px;padding:10px 12px;color:#4c627d;font-size:11px}.notice strong{color:#185d9d;white-space:nowrap}.panel{background:#fff;border:1px solid #dce4ee;border-radius:10px;box-shadow:0 2px 7px #20375308;padding:15px 16px}.panel-heading{margin-bottom:14px}.panel-heading h2{font-size:15px;margin:3px 0 0}.query-default{font-size:10px;color:#8391a3}.criteria-grid{display:grid;grid-template-columns:repeat(4,minmax(160px,1fr));gap:12px 14px}.criterion{display:flex;flex-direction:column;gap:7px}.check-label{display:flex;align-items:center;gap:6px;color:#48596e;font-size:10px;font-weight:750}.check-label input,.log-table input{accent-color:#1872c3}.criterion>input,.criterion>select,.date-range input{width:100%;min-width:0;border:1px solid #d8e1ec;border-radius:6px;background:white;color:#26384d;padding:8px 9px;font:inherit;font-size:10px;outline:none}.criterion input:focus,.criterion select:focus{border-color:#639fea;box-shadow:0 0 0 2px #2d7fe51c}.criterion input:disabled,.criterion select:disabled{background:#f4f6f8;color:#97a3b2}.time-criterion{grid-column:span 3}.date-range{display:flex;align-items:center;gap:9px}.date-range label{display:flex;align-items:center;gap:7px;flex:1;min-width:0;color:#77869a;font-size:9px}.date-range input{flex:1}.range-separator{font-size:10px;color:#8794a5}.query-footer{margin-top:14px;border-top:1px solid #edf1f5;padding-top:12px}.range-note{color:#8290a2;font-size:9px}.btn{display:inline-flex;align-items:center;justify-content:center;border:1px solid #cbd7e4;background:#fff;color:#43546b;border-radius:6px;padding:8px 14px;font:inherit;font-weight:750;font-size:10px;cursor:pointer}.btn:hover{background:#f5f9fd}.btn.primary{background:#176fc1;border-color:#176fc1;color:#fff}.btn.primary:hover{background:#105fa8}.btn.ghost{background:#f7f9fc}.results-panel{flex:1;min-height:220px;display:flex;flex-direction:column}.results-heading{margin-bottom:10px}.summary-chips{display:flex;gap:7px}.summary-chips span{border-radius:999px;background:#edf3f9;color:#61738a;padding:5px 9px;font-size:9px;font-weight:750}.summary-chips .abnormal-chip{background:#fff0ee;color:#b34e49}.active-filters{display:flex;align-items:center;flex-wrap:wrap;gap:6px;margin-bottom:9px;color:#8391a3;font-size:9px}.filter-chip{background:#f1f7fd;border:1px solid #daeafa;color:#446b8e;border-radius:999px;padding:4px 8px}.table-wrap{overflow:auto;border:1px solid #e2e8f0;border-radius:7px;flex:1}.log-table{width:100%;min-width:1150px;border-collapse:collapse;font-size:10px;white-space:nowrap}.log-table th{position:sticky;top:0;background:#f5f8fb;color:#6b7b8f;text-align:left;font-size:9px;letter-spacing:.02em;font-weight:800;padding:9px;border-bottom:1px solid #dfe7ef;z-index:1}.log-table td{padding:9px;border-bottom:1px solid #edf1f5;color:#3b4a5e}.log-table tbody tr:last-child td{border-bottom:0}.mono{font-family:"Cascadia Code",Consolas,monospace;font-size:9px}.strong{font-weight:750;color:#26384e!important}.status-pill,.send-pill{display:inline-flex;border-radius:999px;padding:4px 8px;font-size:9px;font-weight:800}.status-good{background:#e6f7ec;color:#218151}.status-muted{background:#edf1f5;color:#65758a}.status-bad{background:#ffeded;color:#b23e49}.status-warn{background:#fff3dc;color:#a67413}.send-on{background:#eaf4ff;color:#256eae}.send-off{background:#f0f2f5;color:#7d8998}.exception-cell{max-width:260px;overflow:hidden;text-overflow:ellipsis;color:#a64449!important}.empty-state{text-align:center;padding:42px!important;color:#8a98aa!important}.empty-state strong,.empty-state span{display:block}.empty-state span{margin-top:5px;font-size:9px}.result-footer{border-top:1px solid #edf1f5;color:#8a98aa;font-size:9px;margin-top:9px;padding-top:8px}.handoff-note{display:flex;gap:10px;align-items:flex-start;border:1px solid #f0e2c3;background:#fff9ed;color:#78694b;border-radius:8px;padding:9px 11px;font-size:9px;line-height:1.5}.handoff-note strong{color:#946e28;white-space:nowrap}.page-footer{display:flex;justify-content:space-between;color:#93a0b0;font-size:9px;padding:0 2px}@media(max-width:940px){.criteria-grid{grid-template-columns:repeat(2,minmax(130px,1fr))}.time-criterion{grid-column:1/-1}}@media(max-width:650px){.log-page{padding:14px}.page-heading{align-items:flex-start}.heading-actions{flex-direction:column-reverse;align-items:flex-end}.page-heading h1{font-size:21px}.panel-heading,.query-footer{align-items:flex-start;flex-direction:column}.criteria-grid{grid-template-columns:1fr}.time-criterion{grid-column:auto}.date-range{align-items:flex-start;flex-direction:column}.date-range label{width:100%}.page-footer,.result-footer{align-items:flex-start;flex-direction:column}}
</style>
