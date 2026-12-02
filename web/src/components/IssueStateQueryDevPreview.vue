<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type TimeUpAction = 0 | 1 | 2
type IssueStateDetail = {
  jobSerialNo: number
  nodeNoType: 0 | 1
  nodeNo: string
  description: string
  checkInDate: string
  limitTime: number
  hurryTime: number
  timeUpAction: TimeUpAction
  allowChange: 0 | 1
}
type IssueStateRecord = {
  issueMasterNo: string
  issueNo: string
  jobNo: string
  issueSubject: string
  securityLevel: number
  priority: number
  limitTime: number
  hurryTime: number
  timeUpAction: TimeUpAction
  creator: string
  createDate: string
  description: string
  details: IssueStateDetail[]
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUser = computed(() => props.currentUserNo.trim() || 'DEV01')
const criteria = reactive({ issueMasterNo: '', issueNo: '', jobNo: '', creator: '', fromCreateDate: '', endCreateDate: '' })
const sourceRows: IssueStateRecord[] = [
  {
    issueMasterNo: 'DEV-IU201-001', issueNo: 'DEV_WO_RELEASE', jobNo: 'QUALITY_RELEASE', issueSubject: '工單 MO26120308 放行簽核', securityLevel: 1, priority: 1, limitTime: 24, hurryTime: 4, timeUpAction: 0,
    creator: 'DEV02', createDate: '2026-12-03 08:30:00', description: '試產首批完成終檢，等待品質與實驗室確認。',
    details: [
      { jobSerialNo: 1, nodeNoType: 0, nodeNo: 'QUALITY_REVIEW', description: '品質審查', checkInDate: '2026-12-03 09:10:00', limitTime: 8, hurryTime: 2, timeUpAction: 0, allowChange: 1 },
      { jobSerialNo: 1, nodeNoType: 0, nodeNo: 'LAB_REVIEW', description: '實驗室報告確認', checkInDate: '2026-12-03 09:10:00', limitTime: 8, hurryTime: 2, timeUpAction: 0, allowChange: 0 },
      { jobSerialNo: 2, nodeNoType: 0, nodeNo: 'PRODUCTION_LEAD', description: '生產主管放行', checkInDate: '', limitTime: 16, hurryTime: 0, timeUpAction: 2, allowChange: 0 },
    ],
  },
  {
    issueMasterNo: 'DEV-IU201-002', issueNo: 'DEV_ECN_CHANGE', jobNo: 'ENGINEERING_CHANGE', issueSubject: 'ECN EC-260118 變更核准', securityLevel: 2, priority: 3, limitTime: 12, hurryTime: 2, timeUpAction: 1,
    creator: 'DEV03', createDate: '2026-12-02 15:42:00', description: '新增替代材料，請確認工程與產線影響。',
    details: [
      { jobSerialNo: 1, nodeNoType: 0, nodeNo: 'ENGINEERING_REVIEW', description: '工程評估', checkInDate: '2026-12-02 15:46:00', limitTime: 4, hurryTime: 1, timeUpAction: 0, allowChange: 0 },
      { jobSerialNo: 2, nodeNoType: 0, nodeNo: 'PRODUCTION_LEAD', description: '產線可行性確認', checkInDate: '', limitTime: 8, hurryTime: 2, timeUpAction: 1, allowChange: 0 },
    ],
  },
  {
    issueMasterNo: 'DEV-IU201-003', issueNo: 'DEV_SCRAP_APPROVAL', jobNo: 'SCRAP_REVIEW', issueSubject: '報廢申請 SCR261202-04', securityLevel: 1, priority: 2, limitTime: 16, hurryTime: 3, timeUpAction: 2,
    creator: 'DEV04', createDate: '2026-12-01 11:06:00', description: '待確認報廢原因、數量與責任歸屬。',
    details: [
      { jobSerialNo: 1, nodeNoType: 1, nodeNo: 'DEV_SCRAP_APPROVAL', description: '功能簽核節點', checkInDate: '2026-12-01 11:10:00', limitTime: 8, hurryTime: 2, timeUpAction: 0, allowChange: 0 },
      { jobSerialNo: 2, nodeNoType: 0, nodeNo: 'FINANCE_REVIEW', description: '成本確認', checkInDate: '', limitTime: 8, hurryTime: 0, timeUpAction: 2, allowChange: 0 },
    ],
  },
]

const queriedRows = ref<IssueStateRecord[]>([])
const selectedIssueMasterNo = ref('')
const selectedIssue = computed(() => queriedRows.value.find((row) => row.issueMasterNo === selectedIssueMasterNo.value) ?? null)
const detailRows = computed(() => [...(selectedIssue.value?.details ?? [])].sort((left, right) => left.jobSerialNo - right.jobSerialNo))
const queryMessage = ref('尚未查詢。輸入條件後按 Query；DEV 只搜尋固定合成資料。')
const queryCount = computed(() => queriedRows.value.length)
const lastCriteria = ref('')
const hasQueried = ref(false)
const criteriaKey = () => JSON.stringify({ ...criteria })
const queryDirty = computed(() => hasQueried.value && criteriaKey() !== lastCriteria.value)
const displayMessage = computed(() => queryDirty.value ? '查詢條件已變更，請重新查詢；下方為上次查詢結果。' : queryMessage.value)

function resetPage(): void {
  Object.assign(criteria, { issueMasterNo: '', issueNo: '', jobNo: '', creator: '', fromCreateDate: '', endCreateDate: '' })
  queriedRows.value = []
  selectedIssueMasterNo.value = ''
  lastCriteria.value = ''
  hasQueried.value = false
  queryMessage.value = '尚未查詢。輸入條件後按 Query；DEV 只搜尋固定合成資料。'
}
watch([dev, () => props.currentUserNo], resetPage, { flush: 'sync' })
watch(criteria, () => { if (queryDirty.value) selectedIssueMasterNo.value = '' }, { flush: 'sync' })

function validDate(value: string): boolean {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(value) || value.startsWith('0000')) return false
  const date = new Date(`${value}T00:00:00Z`)
  return !Number.isNaN(date.getTime()) && date.toISOString().slice(0, 10) === value
}

function timeUpActionLabel(action: TimeUpAction): string {
  return action === 0 ? 'Approve' : action === 1 ? 'Reject' : 'No Action'
}
function allowChangeLabel(value: 0 | 1): string {
  return value === 0 ? 'Not Allow' : 'Allow'
}
function runQuery(): void {
  if (!dev.value) return
  const fromInput = criteria.fromCreateDate
  const throughInput = criteria.endCreateDate
  if ((fromInput && !validDate(fromInput)) || (throughInput && !validDate(throughInput)) || (fromInput && throughInput && fromInput > throughInput)) {
    queriedRows.value = []
    selectedIssueMasterNo.value = ''
    lastCriteria.value = ''
    hasQueried.value = false
    queryMessage.value = '日期無效，或起日不可晚於迄日；請修正後重新查詢。'
    return
  }
  // Source supplies 2000/3000 only when the opposite date is present.
  const from = fromInput || (throughInput ? '2000-01-01' : '0001-01-01')
  const through = throughInput || (fromInput ? '3000-01-01' : '9999-12-31')
  queriedRows.value = sourceRows
    .filter((row) => {
      if (criteria.issueMasterNo !== '' && row.issueMasterNo !== criteria.issueMasterNo) return false
      if (criteria.issueNo !== '' && row.issueNo !== criteria.issueNo) return false
      if (criteria.jobNo !== '' && row.jobNo !== criteria.jobNo) return false
      if (criteria.creator !== '' && row.creator !== criteria.creator) return false
      const createDate = row.createDate.slice(0, 10)
      return createDate >= from && createDate <= through
    })
    .sort((left, right) => left.priority - right.priority)
  lastCriteria.value = criteriaKey()
  hasQueried.value = true
  selectedIssueMasterNo.value = queriedRows.value[0]?.issueMasterNo ?? ''
  queryMessage.value = queriedRows.value.length
    ? `查詢完成：${queriedRows.value.length} 筆進行中簽核；依 Priority 由小到大排序。`
    : '查無符合條件的進行中簽核。'
}
function selectIssue(row: IssueStateRecord): void {
  if (!dev.value || queryDirty.value || !queriedRows.value.includes(row)) return
  selectedIssueMasterNo.value = row.issueMasterNo
}
</script>

<template>
  <main v-if="dev" class="issue-state-query-page">
    <header class="page-heading">
      <div><p class="eyebrow">ISU · IU201</p><h1>簽核狀態查詢</h1><p class="subtitle">查詢目前仍在執行的簽核主檔與流程節點。</p></div>
      <div class="header-actions"><span class="dev-badge">DEV 合成資料</span><span class="user-pill">{{ currentUser }}</span><button @click="emit('close')">關閉功能</button></div>
    </header>
    <section class="notice" role="status">{{ displayMessage }} 所有操作皆為唯讀；Function／節點／資料均為 DEV 合成內容。</section>
    <section class="panel search-panel">
      <div class="panel-heading"><div><h2>查詢條件</h2><p>文字欄位依來源以完全相等條件比對；日期為建立日期區間，起訖日可分別留空。</p></div><span>目前使用者：{{ currentUser }}</span></div>
      <form class="search-grid" @submit.prevent="runQuery">
        <label>IssueMasterNo<input v-model="criteria.issueMasterNo" autocomplete="off" placeholder="完整編號" /></label>
        <label>IssueNo<input v-model="criteria.issueNo" autocomplete="off" placeholder="Function No" /></label>
        <label>JobNo<input v-model="criteria.jobNo" autocomplete="off" placeholder="簽核工作編號" /></label>
        <label>Creator<input v-model="criteria.creator" autocomplete="off" placeholder="建立者帳號" /></label>
        <label>From CreateDate<input v-model="criteria.fromCreateDate" type="date" /></label>
        <label>End CreateDate<input v-model="criteria.endCreateDate" type="date" /></label>
        <div class="search-actions"><button class="primary" type="submit">Query</button><span>依建立日期篩選仍在執行的工作</span></div>
      </form>
    </section>
    <section class="panel result-panel">
      <div class="panel-heading"><div><h2>進行中簽核</h2><p>資料來自 IssueJobState；完成或駁回後結案流程會移除現況主檔。</p></div><span>{{ queryCount }} 筆</span></div>
      <div class="table-wrap"><table><thead><tr><th>IssueMasterNo</th><th>IssueNo</th><th>JobNo</th><th>IssueSubject</th><th>SecurityLevel</th><th>Priority</th><th>LimitTime</th><th>HurryTime</th><th>TimeUpAction</th><th>Creator</th><th>CreateDate</th><th>Description</th></tr></thead><tbody>
        <tr v-for="row in queriedRows" :key="row.issueMasterNo" :class="{ active: selectedIssueMasterNo === row.issueMasterNo }" @click="selectIssue(row)"><td class="mono">{{ row.issueMasterNo }}</td><td class="mono">{{ row.issueNo }}</td><td class="mono">{{ row.jobNo }}</td><td>{{ row.issueSubject }}</td><td>{{ row.securityLevel }}</td><td>{{ row.priority }}</td><td>{{ row.limitTime }}</td><td>{{ row.hurryTime }}</td><td>{{ timeUpActionLabel(row.timeUpAction) }}</td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td><td>{{ row.description }}</td></tr>
        <tr v-if="!queriedRows.length"><td colspan="12" class="empty">{{ !hasQueried ? '請輸入條件並執行 Query。' : '沒有符合條件的簽核主檔。' }}</td></tr>
      </tbody></table></div>
    </section>
    <section class="panel detail-panel">
      <div class="panel-heading"><div><h2>簽核節點明細</h2><p>{{ selectedIssue ? `${selectedIssue.issueMasterNo} · 共 ${detailRows.length} 個節點` : '選取上方簽核主檔後載入全部節點。' }}</p></div><span>唯讀</span></div>
      <p class="hint">來源明細表另含 NodeNo／NodeNoType 等資料，但 WinForms 此 Grid 僅顯示以下欄位；DEV 依原畫面呈現。</p>
      <div class="table-wrap"><table><thead><tr><th>JobSerialNo</th><th>Description</th><th>CheckInDate</th><th>LimitTime</th><th>HurryTime</th><th>TimeUpAction</th><th>AllowChange</th></tr></thead><tbody>
        <tr v-for="(detail, index) in detailRows" :key="`${detail.jobSerialNo}-${detail.nodeNoType}-${detail.nodeNo}-${index}`"><td>{{ detail.jobSerialNo }}</td><td>{{ detail.description }}</td><td>{{ detail.checkInDate || '—' }}</td><td>{{ detail.limitTime }}</td><td>{{ detail.hurryTime }}</td><td>{{ timeUpActionLabel(detail.timeUpAction) }}</td><td>{{ allowChangeLabel(detail.allowChange) }}</td></tr>
        <tr v-if="selectedIssue && !detailRows.length"><td colspan="7" class="empty">此簽核主檔沒有節點明細。</td></tr>
        <tr v-if="!selectedIssue"><td colspan="7" class="empty">尚未選取簽核主檔。</td></tr>
      </tbody></table></div>
    </section>
  </main>
  <main v-else class="issue-state-query-page">此模組只提供 DEV 合成資料預覽。</main>
</template>

<style scoped>
.issue-state-query-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f3f6fa;color:#182230;font:14px/1.45 "Segoe UI","Microsoft JhengHei",sans-serif}.page-heading,.header-actions,.panel-heading,.search-actions{display:flex;align-items:center;gap:10px}.page-heading{justify-content:space-between;max-width:1800px;margin:0 auto 16px}.page-heading h1{margin:2px 0;font-size:25px}.eyebrow{margin:0;color:#53708f;font-size:11px;font-weight:700;letter-spacing:.08em;text-transform:uppercase}.subtitle,.panel-heading p{margin:4px 0 0;color:#64748b}.dev-badge,.user-pill{border-radius:999px;background:#e8f3ff;color:#135b9c;padding:5px 10px;font-size:12px;font-weight:700}.user-pill{background:#eef2f7;color:#536274}.notice,.panel{max-width:1800px;margin:0 auto 14px;border:1px solid #dbe3ed;border-radius:10px;background:#fff}.notice{padding:10px 14px;background:#f0f8ff;color:#24557c}.panel{padding:16px}.panel-heading{justify-content:space-between;margin-bottom:12px}.panel-heading h2{margin:0;font-size:17px}.panel-heading>span{color:#64748b}.search-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:12px}.issue-state-query-page label{display:grid;gap:5px;color:#526174;font-size:12px;font-weight:600}.issue-state-query-page input{width:100%;min-width:0;border:1px solid #cbd5e1;border-radius:6px;padding:8px 9px;background:#fff;color:#172033;font:inherit}.issue-state-query-page button{border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#243244;padding:8px 11px;font:inherit;cursor:pointer}.issue-state-query-page button:hover{border-color:#6c8db2;background:#f8fbff}.issue-state-query-page button.primary{border-color:#2268a8;background:#2268a8;color:#fff}.search-actions{align-self:end;min-height:36px}.search-actions span{color:#718096;font-size:12px}.table-wrap{overflow:auto;border:1px solid #e2e8f0;border-radius:8px}table{width:100%;border-collapse:collapse;white-space:nowrap}th,td{padding:9px 10px;border-bottom:1px solid #edf1f5;text-align:left}th{position:sticky;top:0;background:#f7f9fc;color:#536274;font-size:12px}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.active{background:#eaf3fb}.mono{font-family:Consolas,"Courier New",monospace}.empty{text-align:center;color:#78879a;padding:26px}.hint{margin:0 0 10px;padding:9px;border-radius:6px;background:#f5f8fb;color:#64748b;font-size:12px}@media(max-width:950px){.issue-state-query-page{padding:16px}.page-heading{align-items:flex-start}.header-actions{flex-direction:column}.panel-heading{align-items:flex-start;flex-direction:column}.search-grid{grid-template-columns:repeat(2,minmax(0,1fr))}}@media(max-width:560px){.search-grid{grid-template-columns:1fr}}
</style>
