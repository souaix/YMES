<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1
type IssueLogStep = {
  jobSerialNo: number
  userNo: string
  description: string
  checkInDate: string
  issueGroupNo: string
  issueState: IssueState
}
type IssueLogRecord = {
  issueMasterNo: string
  issueNo: string
  jobNo: string
  description: string
  issueSubject: string
  issueState: IssueState
  finishDate: string
  creator: string
  createDate: string
  details: IssueLogStep[]
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview)
const criteria = reactive({
  issueMasterNo: '', issueNo: '', jobNo: '', creator: '',
  fromCreateDate: '', endCreateDate: '', fromFinishDate: '', endFinishDate: '',
})

// Synthetic rows only; these are not MES records.
const fixtures: IssueLogRecord[] = [
  {
    issueMasterNo: 'DEV-IU202-001', issueNo: 'DEV_WO_RELEASE', jobNo: 'QUALITY_RELEASE',
    description: '試產首批完成終檢，請依流程確認放行。', issueSubject: '工單 MO26120308 放行簽核',
    issueState: -1, finishDate: '', creator: 'DEV01', createDate: '2026-12-03 08:30:00',
    details: [
      { jobSerialNo: 1, userNo: 'DEV01', description: '送出簽核申請。', checkInDate: '2026-12-03 08:30:00', issueGroupNo: 'REQUESTER', issueState: 0 },
      { jobSerialNo: 2, userNo: 'DEV07', description: '檢驗紀錄確認完成。', checkInDate: '2026-12-03 09:22:00', issueGroupNo: 'QUALITY_REVIEW', issueState: -1 },
      { jobSerialNo: 2, userNo: 'DEV11', description: '同階合成節點。', checkInDate: '', issueGroupNo: 'LAB_REVIEW', issueState: -1 },
    ],
  },
  {
    issueMasterNo: 'DEV-IU202-002', issueNo: 'DEV_ECN_CHANGE', jobNo: 'ENGINEERING_CHANGE',
    description: '新增替代材料，核准後通知相關單位。', issueSubject: 'ECN EC-260118 變更核准',
    issueState: 0, finishDate: '2026-12-02 13:40:00', creator: 'DEV08', createDate: '2026-12-01 10:15:00',
    details: [
      { jobSerialNo: 1, userNo: 'DEV08', description: '提出替代材料變更。', checkInDate: '2026-12-01 10:15:00', issueGroupNo: 'REQUESTER', issueState: 0 },
      { jobSerialNo: 2, userNo: 'DEV09', description: '影響評估完成，核准。', checkInDate: '2026-12-02 13:12:00', issueGroupNo: 'ENGINEERING_REVIEW', issueState: 0 },
      { jobSerialNo: 3, userNo: 'DEV10', description: '產線確認可行。', checkInDate: '2026-12-02 13:39:00', issueGroupNo: 'PRODUCTION_LEAD', issueState: 0 },
    ],
  },
  {
    issueMasterNo: 'DEV-IU202-003', issueNo: 'DEV_SCRAP_APPROVAL', jobNo: 'SCRAP_REVIEW',
    description: '待核對報廢原因與數量。', issueSubject: '報廢申請 SCR261130-04',
    issueState: 1, finishDate: '2026-12-01 09:02:00', creator: 'DEV01', createDate: '2026-11-30 16:04:00',
    details: [
      { jobSerialNo: 1, userNo: 'DEV01', description: '提交報廢申請。', checkInDate: '2026-11-30 16:04:00', issueGroupNo: 'REQUESTER', issueState: 0 },
      { jobSerialNo: 2, userNo: 'DEV10', description: '資料不完整，退回補件。', checkInDate: '2026-12-01 09:01:00', issueGroupNo: 'QUALITY_REVIEW', issueState: 1 },
    ],
  },
]

const rows = ref<IssueLogRecord[]>([])
const selectedIssueMasterNo = ref('')
const hasQueried = ref(false)
const queryMessage = ref('尚未查詢。請設定條件後按 Query。')
const selectedIssue = computed(() => rows.value.find((row) => row.issueMasterNo === selectedIssueMasterNo.value) ?? null)
const selectedDetails = computed(() => selectedIssue.value?.details.slice().sort((a, b) => a.jobSerialNo - b.jobSerialNo) ?? [])

const lastCriteria = ref('')
const criteriaKey = () => JSON.stringify({ ...criteria })
const queryDirty = computed(() => hasQueried.value && criteriaKey() !== lastCriteria.value)
const displayMessage = computed(() => queryDirty.value ? '查詢條件已變更，請重新查詢；下方為上次查詢結果。' : queryMessage.value)
function resetPage(): void {
  Object.assign(criteria, { issueMasterNo: '', issueNo: '', jobNo: '', creator: '', fromCreateDate: '', endCreateDate: '', fromFinishDate: '', endFinishDate: '' })
  rows.value = []
  selectedIssueMasterNo.value = ''
  hasQueried.value = false
  lastCriteria.value = ''
  queryMessage.value = '尚未查詢。請設定條件後按 Query。'
}
watch([dev, () => props.currentUserNo], resetPage, { flush: 'sync' })
watch(criteria, () => { if (queryDirty.value) selectedIssueMasterNo.value = '' }, { flush: 'sync' })
function validDate(value: string): boolean {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(value) || value.startsWith('0000')) return false
  const date = new Date(`${value}T00:00:00Z`)
  return !Number.isNaN(date.getTime()) && date.toISOString().slice(0, 10) === value
}


function withinDateRange(value: string, from: string, through: string): boolean {
  if (!from && !through) return true
  if (!value) return false
  const day = value.slice(0, 10)
  return day >= (from || '2000-01-01') && day <= (through || '3000-01-01')
}

function runQuery(): void {
  if (!dev.value) return
  const dates = [criteria.fromCreateDate, criteria.endCreateDate, criteria.fromFinishDate, criteria.endFinishDate]
  if (dates.some((date) => date && !validDate(date)) ||
      (criteria.fromCreateDate && criteria.endCreateDate && criteria.fromCreateDate > criteria.endCreateDate) ||
      (criteria.fromFinishDate && criteria.endFinishDate && criteria.fromFinishDate > criteria.endFinishDate)) {
    rows.value = []
    selectedIssueMasterNo.value = ''
    lastCriteria.value = ''
    hasQueried.value = false
    queryMessage.value = '日期無效，或起日不可晚於迄日；請修正後重新查詢。'
    return
  }
  rows.value = fixtures
    .filter((row) => {
      if (criteria.issueMasterNo !== '' && row.issueMasterNo !== criteria.issueMasterNo) return false
      if (criteria.issueNo !== '' && row.issueNo !== criteria.issueNo) return false
      if (criteria.jobNo !== '' && row.jobNo !== criteria.jobNo) return false
      if (criteria.creator !== '' && row.creator !== criteria.creator) return false
      if (!withinDateRange(row.createDate, criteria.fromCreateDate, criteria.endCreateDate)) return false
      if (!withinDateRange(row.finishDate, criteria.fromFinishDate, criteria.endFinishDate)) return false
      return true
    })
    .sort((a, b) => a.issueMasterNo.localeCompare(b.issueMasterNo))
  lastCriteria.value = criteriaKey()
  hasQueried.value = true
  selectedIssueMasterNo.value = ''
  queryMessage.value = rows.value.length ? `查詢完成，共 ${rows.value.length} 筆簽核記錄。` : '查無符合條件的簽核記錄。'
}

function selectIssue(row: IssueLogRecord): void {
  if (!dev.value || queryDirty.value || !rows.value.includes(row)) return
  selectedIssueMasterNo.value = row.issueMasterNo
}

function statusLabel(state: IssueState): string {
  return state === -1 ? 'Issueing／簽核中' : state === 0 ? 'Approve／已核准' : 'Reject／已退回'
}

function detailStatusLabel(state: IssueState): string {
  // The source grid renders only 0=Approve and 1=Reject for log detail.
  return state === 0 ? 'Approve' : state === 1 ? 'Reject' : '—'
}
</script>

<template>
  <main v-if="dev" class="issue-log-page">
    <header class="page-heading">
      <div><p class="eyebrow">ISU · IU202</p><h1>簽核記錄查詢</h1><p class="subtitle">依簽核案件與日期條件查詢記錄，選取案件後檢視逐節點歷程。</p></div>
      <div class="header-actions"><span class="dev-badge">DEV 合成資料</span><button @click="emit('close')">關閉功能</button></div>
    </header>
    <section class="notice" role="status">{{ displayMessage }} 目前頁面只使用合成資料；正式權限範圍尚未接通。</section>

    <section class="panel">
      <div class="panel-heading"><div><h2>查詢條件</h2><p>文字條件完全相等；建立日與結案日可各自設定區間，日期端點包含當日。</p></div></div>
      <form class="search-grid" @submit.prevent="runQuery">
        <label>Issue Master No<input v-model="criteria.issueMasterNo" autocomplete="off" /></label>
        <label>Issue No<input v-model="criteria.issueNo" autocomplete="off" /></label>
        <label>Job No<input v-model="criteria.jobNo" autocomplete="off" /></label>
        <label>Creator<input v-model="criteria.creator" autocomplete="off" /></label>
        <label>From Create Date<input v-model="criteria.fromCreateDate" type="date" /></label>
        <label>End Create Date<input v-model="criteria.endCreateDate" type="date" /></label>
        <label>From Finish Date<input v-model="criteria.fromFinishDate" type="date" /></label>
        <label>End Finish Date<input v-model="criteria.endFinishDate" type="date" /></label>
        <div class="search-actions"><button class="primary" type="submit">Query</button><span>載入時不自動查詢</span></div>
      </form>
    </section>

    <section class="panel">
      <div class="panel-heading"><div><h2>簽核記錄</h2><p>依 IssueMasterNo 遞增排列；選取一筆記錄載入簽核節點。</p></div><span>{{ rows.length }} 筆</span></div>
      <div class="table-wrap"><table><thead><tr><th>IssueMasterNo</th><th>IssueNo</th><th>JobNo</th><th>Description</th><th>IssueSubject</th><th>IssueState</th><th>FinishDate</th><th>Creator</th><th>CreateDate</th></tr></thead><tbody>
        <tr v-for="row in rows" :key="row.issueMasterNo" :class="{ active: selectedIssueMasterNo === row.issueMasterNo }" :aria-selected="selectedIssueMasterNo === row.issueMasterNo" tabindex="0" @click="selectIssue(row)" @keydown.enter="selectIssue(row)">
          <td class="mono">{{ row.issueMasterNo }}</td><td class="mono">{{ row.issueNo }}</td><td class="mono">{{ row.jobNo }}</td><td>{{ row.description }}</td><td>{{ row.issueSubject }}</td><td :class="`state-${row.issueState}`">{{ statusLabel(row.issueState) }}</td><td>{{ row.finishDate || '—' }}</td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td>
        </tr>
        <tr v-if="!rows.length"><td colspan="9" class="empty">{{ hasQueried ? '沒有符合條件的簽核記錄。' : '請先執行查詢。' }}</td></tr>
      </tbody></table></div>
    </section>

    <section class="panel detail-panel">
      <div class="panel-heading"><div><h2>簽核節點明細</h2><p>{{ selectedIssue ? `${selectedIssue.issueMasterNo} · ${selectedIssue.issueSubject}` : '選取上方簽核記錄以檢視節點。' }}</p></div><span>{{ selectedDetails.length }} 筆</span></div>
      <div class="table-wrap"><table><thead><tr><th>JobSerialNo</th><th>UserNo</th><th>Description</th><th>CheckInDate</th><th>IssueGroupNo</th><th>IssueState</th></tr></thead><tbody>
        <tr v-for="(step, index) in selectedDetails" :key="`${selectedIssueMasterNo}-${step.jobSerialNo}-${index}`"><td>{{ step.jobSerialNo }}</td><td>{{ step.userNo }}</td><td>{{ step.description }}</td><td>{{ step.checkInDate || '—' }}</td><td class="mono">{{ step.issueGroupNo }}</td><td>{{ detailStatusLabel(step.issueState) }}</td></tr>
        <tr v-if="!selectedDetails.length"><td colspan="6" class="empty">{{ selectedIssue ? '此案件沒有節點明細。' : '尚未選取案件。' }}</td></tr>
      </tbody></table></div>
    </section>
  </main>
  <main v-else class="issue-log-page">此模組只提供 DEV 合成資料預覽。</main>
</template>

<style scoped>
.issue-log-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f3f6fa;color:#182230;font:14px/1.45 "Segoe UI","Microsoft JhengHei",sans-serif}.page-heading,.header-actions,.panel-heading,.search-actions{display:flex;align-items:center;gap:10px}.page-heading{justify-content:space-between;max-width:1800px;margin:0 auto 16px}.page-heading h1{margin:2px 0;font-size:25px}.eyebrow{margin:0;color:#53708f;font-size:11px;font-weight:700;letter-spacing:.08em}.subtitle,.panel-heading p{margin:4px 0 0;color:#64748b}.dev-badge{border-radius:999px;background:#e8f3ff;color:#135b9c;padding:5px 10px;font-size:12px;font-weight:700}.notice,.panel{max-width:1800px;margin:0 auto 14px;border:1px solid #dbe3ed;border-radius:10px;background:#fff}.notice{padding:10px 14px;background:#f0f8ff;color:#24557c}.panel{padding:16px}.panel-heading{justify-content:space-between;margin-bottom:12px}.panel-heading h2{margin:0;font-size:17px}.panel-heading>span{color:#64748b}.search-grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:12px}.issue-log-page label{display:grid;gap:5px;color:#526174;font-size:12px;font-weight:600}.issue-log-page input{width:100%;min-width:0;border:1px solid #cbd5e1;border-radius:6px;padding:8px 9px;background:#fff;color:#172033;font:inherit}.issue-log-page button{border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#243244;padding:8px 11px;font:inherit;cursor:pointer}.issue-log-page button:hover{border-color:#6c8db2;background:#f8fbff}.issue-log-page button.primary{border-color:#2268a8;background:#2268a8;color:#fff}.search-actions{align-self:end;min-height:36px}.search-actions span{color:#718096;font-size:12px}.table-wrap{overflow:auto;border:1px solid #e2e8f0;border-radius:8px}table{width:100%;border-collapse:collapse;white-space:nowrap}th,td{padding:9px 10px;border-bottom:1px solid #edf1f5;text-align:left}th{position:sticky;top:0;background:#f7f9fc;color:#536274;font-size:12px}tbody tr[tabindex]{cursor:pointer}tbody tr[tabindex]:hover{background:#f8fbff}tbody tr.active{background:#eaf3fb}.mono{font-family:Consolas,"Courier New",monospace}.empty{text-align:center;color:#78879a;padding:26px}.state--1{color:#946200}.state-0{color:#28733d}.state-1{color:#a0392d}.detail-panel{margin-bottom:32px}@media(max-width:1000px){.issue-log-page{padding:16px}.page-heading{align-items:flex-start}.header-actions{flex-direction:column}.panel-heading{align-items:flex-start}.search-grid{grid-template-columns:repeat(2,minmax(0,1fr))}}@media(max-width:560px){.search-grid{grid-template-columns:1fr}}
</style>
