<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type NodeLog = {
  serialNo: string
  nodeIp: string
  nodeName: string
  nodeStatus: number
  monitorTime: string
  exceptionInfo: string
  sendMail: number
  noticeGroupNo: string
}

type QueryDraft = {
  useIp: boolean
  nodeIp: string
  useNodeName: boolean
  nodeName: string
  useStatus: boolean
  status: string
  useMonitorTime: boolean
  fromTime: string
  endTime: string
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const isDevPreview = computed(() => import.meta.env.DEV && props.developmentPreview && !!props.currentUserNo.trim())

function localDateTime(date: Date): string {
  const pad = (value: number) => String(value).padStart(2, '0')
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}`
}

function localStamp(daysAgo: number, hour: number): string {
  const date = new Date()
  date.setDate(date.getDate() - daysAgo)
  date.setHours(hour, 20, 0, 0)
  return localDateTime(date).replace('T', ' ')
}

function defaultQuery(): QueryDraft {
  const fromDefault = new Date()
  fromDefault.setDate(fromDefault.getDate() - 14)
  fromDefault.setHours(0, 0, 0, 0)
  const endDefault = new Date()
  endDefault.setHours(23, 59, 59, 0)
  return { useIp: false, nodeIp: '', useNodeName: false, nodeName: '', useStatus: false, status: '',
    useMonitorTime: false, fromTime: localDateTime(fromDefault), endTime: localDateTime(endDefault) }
}

const queryDraft = reactive<QueryDraft>(defaultQuery())

const appliedQuery = ref<QueryDraft | null>(null)
const hasQueried = ref(false)
const queryError = ref('')
watch(queryDraft, () => { appliedQuery.value = null; hasQueried.value = false; queryError.value = '' }, { deep: true, flush: 'sync' })
watch(() => [props.currentUserNo, isDevPreview.value], () => {
  Object.assign(queryDraft, defaultQuery())
  appliedQuery.value = null; hasQueried.value = false; queryError.value = ''
}, { flush: 'sync' })

// Synthetic first-observation/status-transition history; no Agent, database, or API is called.
const fixtureLogs: NodeLog[] = [
  { serialNo: 'DEV-NODE-0001', nodeIp: '192.0.2.10', nodeName: 'DEV 監控節點－北區 A', nodeStatus: 0, monitorTime: localStamp(13, 8), exceptionInfo: '', sendMail: 1, noticeGroupNo: 'DEV-NOC' },
  { serialNo: 'DEV-NODE-0002', nodeIp: '192.0.2.10', nodeName: 'DEV 監控節點－北區 A', nodeStatus: 2, monitorTime: localStamp(12, 10), exceptionInfo: 'DEV 示意：監控節點回應異常', sendMail: 1, noticeGroupNo: 'DEV-NOC;DEV-OPS' },
  { serialNo: 'DEV-NODE-0003', nodeIp: '192.0.2.10', nodeName: 'DEV 監控節點－北區 A', nodeStatus: 0, monitorTime: localStamp(11, 9), exceptionInfo: '', sendMail: 1, noticeGroupNo: 'DEV-NOC' },
  { serialNo: 'DEV-NODE-0004', nodeIp: '192.0.2.11', nodeName: 'DEV 監控節點－北區 B', nodeStatus: 1, monitorTime: localStamp(7, 16), exceptionInfo: 'DEV 示意：目標節點無法連線', sendMail: 0, noticeGroupNo: '' },
  { serialNo: 'DEV-NODE-0005', nodeIp: '198.51.100.20', nodeName: 'DEV 監控節點－中區', nodeStatus: 3, monitorTime: localStamp(5, 11), exceptionInfo: 'DEV 示意：監控目標不存在', sendMail: 1, noticeGroupNo: 'DEV-OPS' },
  { serialNo: 'DEV-NODE-0006', nodeIp: '203.0.113.30', nodeName: 'DEV 監控節點－南區', nodeStatus: 4, monitorTime: localStamp(2, 14), exceptionInfo: '', sendMail: 0, noticeGroupNo: '' },
]

const results = computed(() => {
  const filter = appliedQuery.value
  if (!filter || !hasQueried.value) return []

  return fixtureLogs.filter(row => {
    if (filter.useIp && filter.nodeIp.trim() && row.nodeIp !== filter.nodeIp.trim()) return false
    if (filter.useNodeName && filter.nodeName.trim() && row.nodeName !== filter.nodeName.trim()) return false
    if (filter.useStatus && filter.status !== '' && row.nodeStatus !== Number(filter.status)) return false
    if (filter.useMonitorTime) {
      const fromDay = filter.fromTime.slice(0, 10)
      const endDay = filter.endTime.slice(0, 10)
      const rowDay = row.monitorTime.slice(0, 10)
      if (!fromDay || !endDay || rowDay < fromDay || rowDay > endDay) return false
    }
    return true
  })
})

const activeFilterLabels = computed(() => {
  const filter = appliedQuery.value
  if (!filter) return []
  const labels: string[] = []
  if (filter.useIp && filter.nodeIp.trim()) labels.push(`節點 IP = ${filter.nodeIp.trim()}`)
  if (filter.useNodeName && filter.nodeName.trim()) labels.push(`節點名稱 = ${filter.nodeName.trim()}`)
  if (filter.useStatus && filter.status !== '') labels.push(`節點狀態 = ${statusName(Number(filter.status))}`)
  if (filter.useMonitorTime) labels.push(`監控日期 = ${filter.fromTime.slice(0, 10)} ～ ${filter.endTime.slice(0, 10)}`)
  return labels
})

const abnormalCount = computed(() => results.value.filter(row => row.nodeStatus !== 0).length)
const statusName = (value: number) => ({ 0: 'OPEN（開啟）', 1: 'CLOSE（關閉）', 2: 'HOLD（暫停）', 3: 'NONEXISTENT（不存在）', 4: 'N/A（不適用）' } as Record<number, string>)[value] ?? String(value)
const statusClass = (value: number) => ({ 0: 'status-good', 1: 'status-muted', 2: 'status-bad', 3: 'status-warn', 4: 'status-na' } as Record<number, string>)[value] ?? 'status-na'

function validDay(value: string): boolean {
  const match = /^(\d{4})-(\d{2})-(\d{2})(?:T|$)/.exec(value)
  if (!match) return false
  const year = Number(match[1]), month = Number(match[2]), day = Number(match[3])
  if (year < 1) return false
  const date = new Date(0)
  date.setUTCHours(0, 0, 0, 0)
  date.setUTCFullYear(year, month - 1, day)
  return date.getUTCFullYear() === year && date.getUTCMonth() === month - 1 && date.getUTCDate() === day
}

function query(): void {
  if (!isDevPreview.value) return
  appliedQuery.value = null; hasQueried.value = false; queryError.value = ''
  if (queryDraft.useMonitorTime) {
    if (!validDay(queryDraft.fromTime) || !validDay(queryDraft.endTime)) { queryError.value = '請輸入有效的監控起日與迄日。'; return }
    if (queryDraft.fromTime.slice(0, 10) > queryDraft.endTime.slice(0, 10)) { queryError.value = '監控起日不可晚於迄日。'; return }
  }
  appliedQuery.value = { ...queryDraft }
  hasQueried.value = true
}

function updateTextFilter(field: 'ip' | 'node'): void {
  if (field === 'ip') queryDraft.useIp = queryDraft.nodeIp.length > 0
  else queryDraft.useNodeName = queryDraft.nodeName.length > 0
}

function clearTextFilter(field: 'ip' | 'node'): void {
  if (field === 'ip') queryDraft.nodeIp = ''
  else queryDraft.nodeName = ''
}
</script>

<template>
  <section class="node-log-page" :data-dev-preview="isDevPreview">
    <template v-if="isDevPreview">
    <header class="page-heading">
      <div><div class="eyebrow">SYS · SS604</div><h1>監控節點日誌查詢</h1><p>查閱 Agent 首次觀測與節點狀態變更所留下的歷程。</p></div>
      <div class="heading-actions"><span class="dev-badge">DEV 合成資料</span><button class="btn ghost" @click="emit('close')">返回</button></div>
    </header>

    <div class="notice"><strong>節點狀態歷程</strong><span>Agent 讀取該節點最新狀態；首次觀測或狀態不同時新增日誌，相同狀態不重複寫入。</span></div>

    <section class="panel query-panel">
      <div class="panel-heading"><div><span class="section-kicker">LOG FILTER</span><h2>查詢條件</h2></div><span class="query-default">日期預設最近 14 天；勾選條件才會套用</span></div>
      <div class="criteria-grid">
        <div class="criterion"><label class="check-label"><input v-model="queryDraft.useIp" type="checkbox" @change="!queryDraft.useIp && clearTextFilter('ip')">節點 IP</label><input v-model="queryDraft.nodeIp" placeholder="例如 192.0.2.10" @input="updateTextFilter('ip')" @keyup.enter="query"></div>
        <div class="criterion"><label class="check-label"><input v-model="queryDraft.useNodeName" type="checkbox" @change="!queryDraft.useNodeName && clearTextFilter('node')">節點名稱</label><input v-model="queryDraft.nodeName" placeholder="輸入節點名稱" @input="updateTextFilter('node')" @keyup.enter="query"></div>
        <div class="criterion"><label class="check-label"><input v-model="queryDraft.useStatus" type="checkbox">節點狀態</label><select v-model="queryDraft.status"><option value="">不限</option><option value="0">OPEN（開啟）</option><option value="1">CLOSE（關閉）</option><option value="2">HOLD（暫停）</option><option value="3">NONEXISTENT（不存在）</option><option value="4">N/A（不適用）</option></select></div>
        <div class="criterion time-criterion"><label class="check-label"><input v-model="queryDraft.useMonitorTime" type="checkbox">監控時間</label><div class="date-range"><label><span>起</span><input v-model="queryDraft.fromTime" type="datetime-local" step="1"></label><span class="range-separator">至</span><label><span>迄</span><input v-model="queryDraft.endTime" type="datetime-local" step="1"></label></div></div>
      </div>
      <div class="query-footer"><span class="range-note">WinForms 傳入 yyyy/MM/dd，Core 以起日 00:00:00 至迄日 23:59:59 查詢；控件時分秒不會傳入。</span><button class="btn primary" @click="query">查詢</button></div>
      <p v-if="queryError" role="alert">{{ queryError }}</p>
    </section>

    <section class="panel results-panel">
      <div class="panel-heading results-heading"><div><span class="section-kicker">NODE HISTORY</span><h2>日誌結果</h2></div><div v-if="hasQueried" class="summary-chips"><span>{{ results.length }} 筆</span><span class="abnormal-chip">非 OPEN {{ abnormalCount }}</span></div></div>
      <div v-if="activeFilterLabels.length" class="active-filters"><span>已套用</span><span v-for="label in activeFilterLabels" :key="label" class="filter-chip">{{ label }}</span></div>
      <div class="table-wrap"><table class="log-table"><thead><tr><th>SerialNo</th><th>NodeIPAddress</th><th>NodeName</th><th>NodeStatus</th><th>MonitorTime</th><th>ExceptionInfo</th><th>SendMail</th><th>NoticeGroupNo</th></tr></thead><tbody>
        <tr v-for="row in results" :key="row.serialNo"><td class="mono">{{ row.serialNo }}</td><td class="mono">{{ row.nodeIp }}</td><td>{{ row.nodeName }}</td><td><span :class="['status-pill', statusClass(row.nodeStatus)]">{{ statusName(row.nodeStatus) }}</span></td><td class="mono">{{ row.monitorTime }}</td><td class="exception-cell" :title="row.exceptionInfo">{{ row.exceptionInfo || '—' }}</td><td><span :class="['send-pill', row.sendMail ? 'send-on' : 'send-off']">{{ row.sendMail ? '是' : '否' }}</span></td><td>{{ row.noticeGroupNo || '—' }}</td></tr>
        <tr v-if="hasQueried && !results.length"><td colspan="8" class="empty-state">沒有符合條件的日誌記錄。</td></tr>
        <tr v-if="!hasQueried"><td colspan="8" class="empty-state"><strong>尚未查詢</strong><span>設定篩選條件後，按「查詢」載入本頁合成歷程。</span></td></tr>
      </tbody></table></div>
      <div class="result-footer"><span>DEV 固定合成 {{ fixtureLogs.length }} 筆；資料次序僅供預覽。</span><span>Core 無 ORDER BY 或分頁上限。</span></div>
    </section>

    <aside class="handoff-note"><strong>正式 API handoff</strong><span>舊 Core 使用 Select * 與字串拼接條件，沒有查詢筆數上限；正式 API 應採唯讀授權、參數化條件、節點範圍權限、日期區間限制與穩定分頁。</span></aside>
    <footer class="page-footer"><span>SS604 · MONITOR NODE LOG QUERY</span><span>DEV 資料只存在本頁記憶體，不連 API、Oracle 或資料庫。</span></footer>
    </template>
    <div v-else class="notice"><span>此功能僅提供登入身分的 DEV 合成預覽；正式 API 尚未接入。</span><button class="btn ghost" @click="emit('close')">返回</button></div>
  </section>
</template>

<style scoped>
.node-log-page{height:100%;min-height:0;overflow:auto;padding:22px 24px;background:#f3f6fa;color:#172538;font-family:Inter,"Segoe UI",sans-serif;display:flex;flex-direction:column;gap:15px}.page-heading,.heading-actions,.panel-heading,.query-footer,.results-heading,.result-footer{display:flex;align-items:center;justify-content:space-between;gap:14px}.eyebrow,.section-kicker{font-size:10px;letter-spacing:.16em;font-weight:800;color:#71829a}.page-heading h1{font-size:25px;margin:4px 0 3px;letter-spacing:-.03em}.page-heading p{margin:0;color:#64748b;font-size:12px}.heading-actions{flex-shrink:0}.dev-badge{border:1px solid #b4d5ff;background:#eaf4ff;color:#1764ad;border-radius:999px;padding:6px 10px;font-size:11px;font-weight:750}.notice{display:flex;align-items:center;gap:10px;background:#eef6ff;border:1px solid #d6e8ff;border-radius:9px;padding:10px 12px;color:#4c627d;font-size:11px}.notice strong{color:#185d9d;white-space:nowrap}.panel{background:#fff;border:1px solid #dce4ee;border-radius:10px;box-shadow:0 2px 7px #20375308;padding:15px 16px}.panel-heading{margin-bottom:14px}.panel-heading h2{font-size:15px;margin:3px 0 0}.query-default{font-size:10px;color:#8391a3}.criteria-grid{display:grid;grid-template-columns:repeat(3,minmax(180px,1fr));gap:12px 14px}.criterion{display:flex;flex-direction:column;gap:7px}.check-label{display:flex;align-items:center;gap:6px;color:#48596e;font-size:10px;font-weight:750}.check-label input{accent-color:#1872c3}.criterion>input,.criterion>select,.date-range input{width:100%;min-width:0;border:1px solid #d8e1ec;border-radius:6px;background:white;color:#26384d;padding:8px 9px;font:inherit;font-size:10px;outline:none}.criterion input:focus,.criterion select:focus{border-color:#639fea;box-shadow:0 0 0 2px #2d7fe51c}.time-criterion{grid-column:span 2}.date-range{display:flex;align-items:center;gap:9px}.date-range label{display:flex;align-items:center;gap:7px;flex:1;min-width:0;color:#77869a;font-size:9px}.date-range input{flex:1}.range-separator{font-size:10px;color:#8794a5}.query-footer{margin-top:14px;border-top:1px solid #edf1f5;padding-top:12px}.range-note{color:#8290a2;font-size:9px}.btn{display:inline-flex;align-items:center;justify-content:center;border:1px solid #cbd7e4;background:#fff;color:#43546b;border-radius:6px;padding:8px 14px;font:inherit;font-weight:750;font-size:10px;cursor:pointer}.btn:hover{background:#f5f9fd}.btn.primary{background:#176fc1;border-color:#176fc1;color:#fff}.btn.primary:hover{background:#105fa8}.btn.ghost{background:#f7f9fc}.results-panel{flex:1;min-height:220px;display:flex;flex-direction:column}.results-heading{margin-bottom:10px}.summary-chips{display:flex;gap:7px}.summary-chips span{border-radius:999px;background:#edf3f9;color:#61738a;padding:5px 9px;font-size:9px;font-weight:750}.summary-chips .abnormal-chip{background:#fff0ee;color:#b34e49}.active-filters{display:flex;align-items:center;flex-wrap:wrap;gap:6px;margin-bottom:9px;color:#8391a3;font-size:9px}.filter-chip{background:#f1f7fd;border:1px solid #daeafa;color:#446b8e;border-radius:999px;padding:4px 8px}.table-wrap{overflow:auto;border:1px solid #e2e8f0;border-radius:7px;flex:1}.log-table{width:100%;min-width:900px;border-collapse:collapse;font-size:10px;white-space:nowrap}.log-table th{position:sticky;top:0;background:#f5f8fb;color:#6b7b8f;text-align:left;font-size:9px;letter-spacing:.02em;font-weight:800;padding:9px;border-bottom:1px solid #dfe7ef;z-index:1}.log-table td{padding:9px;border-bottom:1px solid #edf1f5;color:#3b4a5e}.log-table tbody tr:last-child td{border-bottom:0}.mono{font-family:"Cascadia Code",Consolas,monospace;font-size:9px}.status-pill,.send-pill{display:inline-flex;border-radius:999px;padding:4px 8px;font-size:9px;font-weight:800}.status-good{background:#e6f7ec;color:#218151}.status-muted{background:#edf1f5;color:#65758a}.status-bad{background:#ffeded;color:#b23e49}.status-warn{background:#fff3dc;color:#a67413}.status-na{background:#f0f2f5;color:#7d8998}.send-on{background:#eaf4ff;color:#256eae}.send-off{background:#f0f2f5;color:#7d8998}.exception-cell{max-width:260px;overflow:hidden;text-overflow:ellipsis;color:#a64449!important}.empty-state{text-align:center;padding:42px!important;color:#8a98aa!important}.empty-state strong,.empty-state span{display:block}.empty-state span{margin-top:5px;font-size:9px}.result-footer{border-top:1px solid #edf1f5;color:#8a98aa;font-size:9px;margin-top:9px;padding-top:8px}.handoff-note{display:flex;gap:10px;align-items:flex-start;border:1px solid #f0e2c3;background:#fff9ed;color:#78694b;border-radius:8px;padding:9px 11px;font-size:9px;line-height:1.5}.handoff-note strong{color:#946e28;white-space:nowrap}.page-footer{display:flex;justify-content:space-between;color:#93a0b0;font-size:9px;padding:0 2px}@media(max-width:940px){.criteria-grid{grid-template-columns:repeat(2,minmax(140px,1fr))}.time-criterion{grid-column:1/-1}}@media(max-width:650px){.node-log-page{padding:14px}.page-heading{align-items:flex-start}.heading-actions{flex-direction:column-reverse;align-items:flex-end}.page-heading h1{font-size:21px}.panel-heading,.query-footer{align-items:flex-start;flex-direction:column}.criteria-grid{grid-template-columns:1fr}.time-criterion{grid-column:auto}.date-range{align-items:flex-start;flex-direction:column}.date-range label{width:100%}.page-footer,.result-footer{align-items:flex-start;flex-direction:column}}
</style>
