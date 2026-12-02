<script setup lang="ts">
import { computed, onMounted, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1
type LogDetail = { userNo: string; issueGroupNo: string; description: string; issueDate: string }
type WaitingStep = { issueMasterNo: string; jobSerialNo: number }
type CreatorIssueFixture = {
  issueMasterNo: string
  issueNo: string
  jobNo: string
  description: string
  issueSubject: string
  issueState: IssueState
  createDate: string
  finishDate: string
  done: LogDetail[]
  waiting: WaitingStep[]
}
type CreatorIssueRow = CreatorIssueFixture & { creator: string }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUser = computed(() => props.currentUserNo.trim() || 'DEV01')
const criteria = reactive({ issueMasterNo: '', issueNo: '', jobNo: '', fromCreateDate: '', endCreateDate: '', fromFinishDate: '', endFinishDate: '' })
const fixtures: CreatorIssueFixture[] = [
  {
    issueMasterNo: 'DEV-IU203-001', issueNo: 'DEV_WO_RELEASE', jobNo: 'QUALITY_RELEASE', description: '試產首批完成終檢，請依流程確認放行。', issueSubject: '工單 MO26120308 放行簽核', issueState: -1, createDate: '2026-12-03 08:30:00', finishDate: '',
    done: [{ userNo: 'DEV01', issueGroupNo: 'REQUESTER', description: '已送出簽核申請。', issueDate: '2026-12-03 08:30:00' }, { userNo: 'DEV07', issueGroupNo: 'QUALITY_REVIEW', description: '檢驗紀錄確認完成。', issueDate: '2026-12-03 09:22:00' }],
    waiting: [{ issueMasterNo: 'DEV-IU203-001', jobSerialNo: 2 }],
  },
  {
    issueMasterNo: 'DEV-IU203-002', issueNo: 'DEV_ECN_CHANGE', jobNo: 'ENGINEERING_CHANGE', description: '新增替代材料，核准後通知相關單位。', issueSubject: 'ECN EC-260118 變更核准', issueState: 0, createDate: '2026-12-01 10:15:00', finishDate: '2026-12-02 13:40:00',
    done: [{ userNo: 'DEV01', issueGroupNo: 'REQUESTER', description: '申請變更替代材料。', issueDate: '2026-12-01 10:15:00' }, { userNo: 'DEV08', issueGroupNo: 'ENGINEERING_REVIEW', description: '影響評估完成，核准。', issueDate: '2026-12-02 13:12:00' }, { userNo: 'DEV09', issueGroupNo: 'PRODUCTION_LEAD', description: '產線確認可行。', issueDate: '2026-12-02 13:39:00' }],
    waiting: [],
  },
  {
    issueMasterNo: 'DEV-IU203-003', issueNo: 'DEV_SCRAP_APPROVAL', jobNo: 'SCRAP_REVIEW', description: '待核對報廢原因與數量。', issueSubject: '報廢申請 SCR261130-04', issueState: 1, createDate: '2026-11-30 16:04:00', finishDate: '2026-12-01 09:02:00',
    done: [{ userNo: 'DEV01', issueGroupNo: 'REQUESTER', description: '提交報廢申請。', issueDate: '2026-11-30 16:04:00' }, { userNo: 'DEV10', issueGroupNo: 'QUALITY_REVIEW', description: '資料不完整，退回補件。', issueDate: '2026-12-01 09:01:00' }],
    waiting: [],
  },
]

const rows = ref<CreatorIssueRow[]>([])
const hasQueried = ref(false)
const appliedCriteria = ref('')
const queryDirty = computed(() => hasQueried.value && JSON.stringify(criteria) !== appliedCriteria.value)
const activeIssueMasterNo = ref('')
const selectedIssue = computed(() => !queryDirty.value ? rows.value.find((row) => row.issueMasterNo === activeIssueMasterNo.value) ?? null : null)
const detailOpen = ref(false)
const detailSnapshot = ref<CreatorIssueRow | null>(null)
const queryMessage = ref('載入中…')

function statusLabel(state: IssueState): string {
  return state === -1 ? 'Issueing／簽核中' : state === 0 ? 'Approve／已核准' : 'Reject／已退回'
}
function withinDateRange(value: string, from: string, through: string): boolean {
  if (!from && !through) return true
  if (!value) return false
  const day = value.slice(0, 10)
  return day >= (from || '2000-01-01') && day <= (through || '3000-01-01')
}
function validDate(value: string): boolean {
  if (!value) return true
  if (!/^\d{4}-\d{2}-\d{2}$/.test(value)) return false
  const parsed = new Date(`${value}T00:00:00.000Z`)
  return Number.isFinite(parsed.getTime()) && parsed.toISOString().slice(0, 10) === value
}
function runQuery(): void {
  if (!dev.value || detailOpen.value) return
  if (![criteria.fromCreateDate, criteria.endCreateDate, criteria.fromFinishDate, criteria.endFinishDate].every(validDate)) { rows.value = []; activeIssueMasterNo.value = ''; hasQueried.value = true; appliedCriteria.value = JSON.stringify(criteria); queryMessage.value = '請輸入有效的日期。'; return }
  if ((criteria.fromCreateDate && criteria.endCreateDate && criteria.fromCreateDate > criteria.endCreateDate) || (criteria.fromFinishDate && criteria.endFinishDate && criteria.fromFinishDate > criteria.endFinishDate)) { rows.value = []; activeIssueMasterNo.value = ''; hasQueried.value = true; appliedCriteria.value = JSON.stringify(criteria); queryMessage.value = '起始日期不可晚於結束日期。'; return }
  appliedCriteria.value = JSON.stringify(criteria)
  rows.value = fixtures
    .filter((row) => {
      if (criteria.issueMasterNo !== '' && row.issueMasterNo !== criteria.issueMasterNo) return false
      if (criteria.issueNo !== '' && row.issueNo !== criteria.issueNo) return false
      if (criteria.jobNo !== '' && row.jobNo !== criteria.jobNo) return false
      if (!withinDateRange(row.createDate, criteria.fromCreateDate, criteria.endCreateDate)) return false
      if (!withinDateRange(row.finishDate, criteria.fromFinishDate, criteria.endFinishDate)) return false
      return true
    })
    .map((row) => ({ ...row, creator: currentUser.value }))
  hasQueried.value = true
  activeIssueMasterNo.value = rows.value[0]?.issueMasterNo ?? ''
  queryMessage.value = rows.value.length ? `已載入 ${rows.value.length} 筆由目前使用者送出的合成簽核記錄。` : '查無符合條件的送簽記錄。'
}
function selectIssue(row: CreatorIssueRow): void {
  if (!dev.value || detailOpen.value || queryDirty.value || !rows.value.includes(row)) return
  activeIssueMasterNo.value = row.issueMasterNo
}
function openDetail(): void {
  const row = selectedIssue.value
  if (dev.value && !detailOpen.value && row && row.creator === currentUser.value) { detailSnapshot.value = { ...row, done: row.done.map(entry => ({ ...entry })), waiting: row.waiting.map(step => ({ ...step })) }; detailOpen.value = true }
}

const sortedDone = computed(() => [...(detailSnapshot.value?.done ?? [])].sort((a, b) => a.issueDate.localeCompare(b.issueDate)))
const sortedWaiting = computed(() => [...(detailSnapshot.value?.waiting ?? [])].sort((a, b) => a.jobSerialNo - b.jobSerialNo))
watch(queryDirty, dirty => { if (dirty) activeIssueMasterNo.value = '' }, { flush: 'sync' })
watch([dev, () => props.currentUserNo], () => {
  detailOpen.value = false; detailSnapshot.value = null; rows.value = []; activeIssueMasterNo.value = ''; hasQueried.value = false; appliedCriteria.value = ''
  Object.assign(criteria, { issueMasterNo: '', issueNo: '', jobNo: '', fromCreateDate: '', endCreateDate: '', fromFinishDate: '', endFinishDate: '' })
  queryMessage.value = '載入中…'
  if (dev.value) runQuery()
}, { flush: 'sync' })
onMounted(runQuery)
</script>

<template>
  <main v-if="dev" class="creator-issue-page">
    <div :inert="detailOpen">
    <header class="page-heading"><div><p class="eyebrow">ISU · IU203</p><h1>送簽者資料查詢</h1><p class="subtitle">查詢目前登入者送出的簽核案件與流程摘要。</p></div><div class="header-actions"><span class="dev-badge">DEV 合成資料</span><span class="user-pill">{{ currentUser }}</span><button @click="emit('close')">關閉功能</button></div></header>
    <section class="notice" role="status">{{ queryMessage }} DEV 假設清單中的案件均由目前登入者送出；正式 API 必須以登入 session 限定 Creator。<span v-if="queryDirty"> 查詢條件已修改，請重新查詢。</span></section>
    <section class="panel search-panel">
      <div class="panel-heading"><div><h2>查詢條件</h2><p>IssueMasterNo／IssueNo／JobNo 為完全相等比對；建立與結案日期可分別設定區間。</p></div><span>Creator 固定為 {{ currentUser }}</span></div>
      <form class="search-grid" @submit.prevent="runQuery">
        <label>IssueMasterNo<input v-model="criteria.issueMasterNo" autocomplete="off" placeholder="完整編號" /></label>
        <label>IssueNo<input v-model="criteria.issueNo" autocomplete="off" placeholder="Function No" /></label>
        <label>JobNo<input v-model="criteria.jobNo" autocomplete="off" placeholder="簽核工作編號" /></label>
        <label>From CreateDate<input v-model="criteria.fromCreateDate" type="date" /></label>
        <label>End CreateDate<input v-model="criteria.endCreateDate" type="date" /></label>
        <label>From FinishDate<input v-model="criteria.fromFinishDate" type="date" /></label>
        <label>End FinishDate<input v-model="criteria.endFinishDate" type="date" /></label>
        <div class="search-actions"><button class="primary" type="submit">Query</button><span>頁面載入時會先自動查詢</span></div>
      </form>
    </section>
    <section class="panel result-panel">
      <div class="panel-heading"><div><h2>送簽記錄</h2><p>包含進行中、已核准與已退回的 IssueJobLog。</p></div><div class="result-actions"><span>{{ rows.length }} 筆</span><button class="primary" :disabled="!selectedIssue" @click="openDetail">Detail／查看簽核過程</button></div></div>
      <div class="table-wrap"><table><thead><tr><th>IssueMasterNo</th><th>IssueNo</th><th>JobNo</th><th>Description</th><th>IssueSubject</th><th>IssueState</th><th>CreateDate</th><th>FinishDate</th></tr></thead><tbody>
        <tr v-for="row in rows" :key="row.issueMasterNo" :class="{ active: activeIssueMasterNo === row.issueMasterNo }" @click="selectIssue(row)" @dblclick="selectIssue(row); openDetail()"><td class="mono">{{ row.issueMasterNo }}</td><td class="mono">{{ row.issueNo }}</td><td class="mono">{{ row.jobNo }}</td><td>{{ row.description }}</td><td>{{ row.issueSubject }}</td><td :class="`state-${row.issueState}`">{{ statusLabel(row.issueState) }}</td><td>{{ row.createDate }}</td><td>{{ row.finishDate || '—' }}</td></tr>
        <tr v-if="!rows.length"><td colspan="8" class="empty">{{ hasQueried ? '沒有符合條件的送簽記錄。' : '查詢中…' }}</td></tr>
      </tbody></table></div>
    </section>
    </div>
    <div v-if="detailOpen && detailSnapshot" class="modal-backdrop" @click.self="detailOpen = false"><section class="modal" role="dialog" aria-modal="true" aria-label="送簽詳細資料">
      <header class="modal-heading"><div><p class="eyebrow">IU203 · 唯讀</p><h2>{{ detailSnapshot.issueSubject }}</h2></div><button class="icon-button" aria-label="關閉" @click="detailOpen = false">×</button></header>
      <section class="issue-data"><div><small>Issue Subject</small><strong>{{ detailSnapshot.issueSubject }}</strong></div><div><small>Issue Master No</small><strong>{{ detailSnapshot.issueMasterNo }}</strong></div><div><small>Job No</small><strong>{{ detailSnapshot.jobNo }}</strong></div><div class="wide"><small>Create Date</small><strong>{{ detailSnapshot.createDate }}</strong></div></section>
      <section class="memo-section"><h3>Done Issue</h3><template v-if="sortedDone.length"><article v-for="(entry, index) in sortedDone" :key="`${entry.issueDate}-${index}`"><strong>Issue User No:</strong> {{ entry.userNo }}<br /><strong>Issue Group No:</strong> {{ entry.issueGroupNo }}<br /><strong>Description:</strong> {{ entry.description }}<br /><strong>IssueDate:</strong> {{ entry.issueDate }}</article></template><p v-else class="empty-inline">尚無完成簽核節點。</p></section>
      <section v-if="sortedWaiting.length" class="memo-section"><h3>Waiting Issue</h3><article v-for="(step, index) in sortedWaiting" :key="JSON.stringify([step.issueMasterNo, step.jobSerialNo, index])"><strong>Issue Master No:</strong> {{ step.issueMasterNo }}<br /><strong>Job Serial No:</strong> {{ step.jobSerialNo }}</article></section>
      <footer class="modal-actions"><button @click="detailOpen = false">Close</button></footer>
    </section></div>
  </main>
  <main v-else class="creator-issue-page">此模組只提供 DEV 合成資料預覽。</main>
</template>

<style scoped>
.creator-issue-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f3f6fa;color:#182230;font:14px/1.45 "Segoe UI","Microsoft JhengHei",sans-serif}.page-heading,.header-actions,.panel-heading,.search-actions,.result-actions,.modal-heading,.modal-actions{display:flex;align-items:center;gap:10px}.page-heading{justify-content:space-between;max-width:1700px;margin:0 auto 16px}.page-heading h1{margin:2px 0;font-size:25px}.eyebrow{margin:0;color:#53708f;font-size:11px;font-weight:700;letter-spacing:.08em;text-transform:uppercase}.subtitle,.panel-heading p{margin:4px 0 0;color:#64748b}.dev-badge,.user-pill{border-radius:999px;background:#e8f3ff;color:#135b9c;padding:5px 10px;font-size:12px;font-weight:700}.user-pill{background:#eef2f7;color:#536274}.notice,.panel{max-width:1700px;margin:0 auto 14px;border:1px solid #dbe3ed;border-radius:10px;background:#fff}.notice{padding:10px 14px;background:#f0f8ff;color:#24557c}.panel{padding:16px}.panel-heading{justify-content:space-between;margin-bottom:12px}.panel-heading h2{margin:0;font-size:17px}.panel-heading>span{color:#64748b}.result-actions{flex-wrap:wrap}.creator-issue-page label{display:grid;gap:5px;color:#526174;font-size:12px;font-weight:600}.search-grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:12px}.creator-issue-page input{width:100%;min-width:0;border:1px solid #cbd5e1;border-radius:6px;padding:8px 9px;background:#fff;color:#172033;font:inherit}.creator-issue-page button{border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#243244;padding:8px 11px;font:inherit;cursor:pointer}.creator-issue-page button:hover:not(:disabled){border-color:#6c8db2;background:#f8fbff}.creator-issue-page button:disabled{cursor:not-allowed;opacity:.5}.creator-issue-page button.primary{border-color:#2268a8;background:#2268a8;color:#fff}.search-actions{align-self:end;min-height:36px}.search-actions span{color:#718096;font-size:12px}.table-wrap{overflow:auto;border:1px solid #e2e8f0;border-radius:8px}table{width:100%;border-collapse:collapse;white-space:nowrap}th,td{padding:9px 10px;border-bottom:1px solid #edf1f5;text-align:left}th{position:sticky;top:0;background:#f7f9fc;color:#536274;font-size:12px}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.active{background:#eaf3fb}.mono{font-family:Consolas,"Courier New",monospace}.empty{text-align:center;color:#78879a;padding:26px}.state--1{color:#946200}.state-0{color:#28733d}.state-1{color:#a0392d}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:#14213280}.modal{width:min(760px,96vw);max-height:92vh;overflow:auto;border-radius:12px;background:#fff;padding:22px;box-shadow:0 24px 80px #0e1b2d40}.modal-heading{justify-content:space-between;margin-bottom:14px}.modal-heading h2{margin:3px 0}.creator-issue-page button.icon-button{font-size:22px;line-height:1;padding:5px 10px}.issue-data{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:10px;padding:13px;border:1px solid #e2e8f0;border-radius:8px;background:#f8fafc}.issue-data>div{display:grid;gap:3px}.issue-data small{color:#718096}.issue-data strong{overflow-wrap:anywhere}.wide{grid-column:1/-1}.memo-section{margin-top:12px;padding:13px;border:1px solid #e2e8f0;border-radius:8px}.memo-section h3{margin:0 0 9px;font-size:15px}.memo-section article{padding:10px;border-bottom:1px dashed #dbe3ed;line-height:1.8}.memo-section article:last-child{border-bottom:0}.empty-inline{color:#718096}.modal-actions{justify-content:flex-end;margin-top:16px}@media(max-width:1000px){.creator-issue-page{padding:16px}.page-heading{align-items:flex-start}.header-actions{flex-direction:column}.panel-heading{align-items:flex-start;flex-direction:column}.search-grid{grid-template-columns:repeat(2,minmax(0,1fr))}}@media(max-width:560px){.search-grid,.issue-data{grid-template-columns:1fr}.wide{grid-column:auto}.modal{padding:14px}}
</style>
