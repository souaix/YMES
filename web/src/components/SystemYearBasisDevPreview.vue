<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type YearRecord = {
  yearNo: number
  startDate: string
  endDate: string
  description: string
  issueState: IssueState
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
  fixtureApprovalRoute: boolean
}
type YearForm = { yearNo: string; startDate: string; endDate: string; description: string }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const statusOptions: Array<{ value: IssueState; label: string }> = [
  { value: 0, label: 'Unfrozen' }, { value: 1, label: 'Pending' }, { value: 2, label: 'Active' }, { value: -1, label: 'Unused' },
]
const statusNames: Record<IssueState, string> = { 0: 'Unfrozen', 1: 'Pending', 2: 'Active', '-1': 'Unused' }
const today = new Date()
const currentYear = today.getFullYear()
const todayLabel = () => new Date().toLocaleString('zh-TW', { hour12: false })
const yearRange = (year: number) => ({ startDate: `${year}-01-01`, endDate: `${year}-12-31` })
const fixtureDate = '2026-12-02'
const years = ref<YearRecord[]>([
  { yearNo: currentYear - 2, ...yearRange(currentYear - 2), description: '合成已結束年度', issueState: 2, creator: 'DEV01', createDate: `${fixtureDate} 08:30`, reviser: 'DEV02', reviseDate: `${fixtureDate} 09:05`, dataStamp: 4, fixtureApprovalRoute: false },
  { yearNo: currentYear - 1, ...yearRange(currentYear - 1), description: '合成前一年度', issueState: 2, creator: 'DEV01', createDate: `${fixtureDate} 08:40`, reviser: 'DEV01', reviseDate: `${fixtureDate} 08:40`, dataStamp: 3, fixtureApprovalRoute: false },
  { yearNo: currentYear, ...yearRange(currentYear), description: '合成目前年度', issueState: 0, creator: 'DEV02', createDate: `${fixtureDate} 09:10`, reviser: 'DEV02', reviseDate: `${fixtureDate} 09:10`, dataStamp: 1, fixtureApprovalRoute: false },
  { yearNo: currentYear + 2, ...yearRange(currentYear + 2), description: '合成需走簽核的年度', issueState: 0, creator: 'DEV04', createDate: `${fixtureDate} 09:15`, reviser: 'DEV04', reviseDate: `${fixtureDate} 09:15`, dataStamp: 1, fixtureApprovalRoute: true },
  { yearNo: currentYear + 1, ...yearRange(currentYear + 1), description: '合成簽核路徑示意', issueState: 1, creator: 'DEV03', createDate: `${fixtureDate} 09:20`, reviser: 'DEV03', reviseDate: `${fixtureDate} 09:25`, dataStamp: 2, fixtureApprovalRoute: true },
  { yearNo: currentYear - 3, ...yearRange(currentYear - 3), description: '合成未使用年度', issueState: -1, creator: 'DEV01', createDate: `${fixtureDate} 07:50`, reviser: 'DEV02', reviseDate: `${fixtureDate} 08:00`, dataStamp: 2, fixtureApprovalRoute: false },
])

const stateFilter = ref<IssueState>(0)
const searchYearNo = ref('')
const selectedNos = ref<number[]>([])
const selectedNo = ref<number | null>(currentYear)
const notice = ref('僅載入合成 DEV 資料；查詢、資料異動與簽核均在本頁模擬。')
const audit = ref<string[]>(['DEV fixture 載入；未連 Service 或資料庫。'])
const formOpen = ref(false)
const formMode = ref<'add' | 'edit' | 'copy'>('add')
const editingNo = ref<number | null>(null)
const formError = ref('')
const form = reactive<YearForm>({ yearNo: '', ...yearRange(currentYear), description: '' })

const visibleYears = computed(() => years.value.filter((row) => row.issueState === stateFilter.value && String(row.yearNo).includes(searchYearNo.value.trim())))
const selectedRows = computed(() => selectedNos.value.map((yearNo) => years.value.find((row) => row.yearNo === yearNo)).filter((row): row is YearRecord => Boolean(row)))
const selectedYear = computed(() => years.value.find((row) => row.yearNo === selectedNo.value))
const canEdit = computed(() => selectedRows.value.length === 1 && selectedRows.value[0].issueState === 0)
const canCopy = computed(() => selectedRows.value.length === 1)
const canApprove = computed(() => selectedRows.value.length > 0 && selectedRows.value.every((row) => row.issueState === 0))
const stateCounts = computed(() => Object.fromEntries(statusOptions.map((state) => [state.value, years.value.filter((row) => row.issueState === state.value).length])) as Record<IssueState, number>)

function stateLabel(state: IssueState): string { return statusNames[state] }

function onRowSelection(yearNo: number, event: Event): void {
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedNos.value = target.checked
    ? [...new Set([...selectedNos.value, yearNo])]
    : selectedNos.value.filter((value) => value !== yearNo)
  selectedNo.value = yearNo
}

function onSelectAll(event: Event): void {
  const target = event.target
  if (target instanceof HTMLInputElement) selectedNos.value = target.checked ? visibleYears.value.map((row) => row.yearNo) : []
}

function openForm(mode: 'add' | 'edit' | 'copy', row?: YearRecord): void {
  if (mode === 'edit' && (!row || row.issueState !== 0)) {
    notice.value = '僅 Unfrozen 年度可修改。'
    return
  }
  formMode.value = mode
  editingNo.value = mode === 'edit' && row ? row.yearNo : null
  formError.value = ''
  if (row && mode !== 'add') {
    Object.assign(form, { yearNo: String(row.yearNo), startDate: row.startDate, endDate: row.endDate, description: row.description })
  } else {
    Object.assign(form, { yearNo: '', ...yearRange(currentYear), description: '' })
  }
  formOpen.value = true
}

function validateForm(): string {
  const rawYearNo = form.yearNo.trim()
  if (!rawYearNo) return 'Year No 必填。'
  if (!/^[+-]?\d+$/.test(rawYearNo)) return 'Year No 必須是整數。'
  const yearNo = Number(rawYearNo)
  if (!Number.isInteger(yearNo) || yearNo < -2147483648 || yearNo > 2147483647) return 'Year No 超出舊 Service 的整數範圍。'
  if (formMode.value !== 'edit' && years.value.some((row) => row.yearNo === yearNo)) return 'Year No 已存在。'
  if (!form.startDate || Number.isNaN(Date.parse(form.startDate))) return 'Start Date 必填且必須是有效日期。'
  if (!form.endDate || Number.isNaN(Date.parse(form.endDate))) return 'End Date 必填且必須是有效日期。'
  if (new Date(`${form.startDate}T00:00:00`).getTime() >= new Date(`${form.endDate}T00:00:00`).getTime()) return 'Start Date 必須早於 End Date。'
  return ''
}

function persistForm(closeAfterSave: boolean): void {
  formError.value = validateForm()
  if (formError.value) return
  const yearNo = Number(form.yearNo.trim())
  const timestamp = todayLabel()
  const existing = years.value.find((row) => row.yearNo === editingNo.value)
  const saved: YearRecord = {
    yearNo, startDate: form.startDate, endDate: form.endDate, description: form.description.trim(),
    issueState: existing?.issueState ?? 0, creator: existing?.creator ?? 'DEV01', createDate: existing?.createDate ?? timestamp,
    reviser: 'DEV01', reviseDate: timestamp, dataStamp: (existing?.dataStamp ?? 0) + 1,
    fixtureApprovalRoute: existing?.fixtureApprovalRoute ?? false,
  }
  if (existing) {
    const index = years.value.findIndex((row) => row.yearNo === existing.yearNo)
    years.value.splice(index, 1, saved)
  } else {
    years.value.push(saved)
  }
  selectedNo.value = yearNo
  selectedNos.value = [yearNo]
  audit.value.unshift(`${timestamp} · ${existing ? '修改' : '新增'}年度 ${yearNo} · DataStamp ${saved.dataStamp} · DEV 模擬`)
  notice.value = `已在本頁模擬儲存年度 ${yearNo}；沒有呼叫 wsSYS。`
  formError.value = ''
  if (closeAfterSave) formOpen.value = false
}

function deleteSelected(): void {
  if (!selectedRows.value.length) return
  let changed = 0
  let blocked = ''
  for (const row of [...selectedRows.value]) {
    if (row.issueState === 0 || row.issueState === -1) {
      years.value = years.value.filter((item) => item.yearNo !== row.yearNo)
      audit.value.unshift(`${todayLabel()} · 實體刪除合成年度 ${row.yearNo}`)
      changed += 1
    } else if (row.issueState === 2) {
      row.issueState = -1
      row.dataStamp += 1
      row.reviser = 'DEV01'
      row.reviseDate = todayLabel()
      audit.value.unshift(`${todayLabel()} · Active 年度退役 ${row.yearNo} → Unused`)
      changed += 1
    } else {
      blocked = `${row.yearNo} 為 Pending；舊表單不允許刪除。`
      break
    }
  }
  selectedNos.value = []
  notice.value = blocked ? `已處理 ${changed} 筆後停止：${blocked}` : `已在本頁模擬處理 ${changed} 筆刪除。`
}

function approveSelected(): void {
  if (!canApprove.value) return
  for (const row of selectedRows.value) {
    row.issueState = row.fixtureApprovalRoute ? 1 : 2
    row.dataStamp += 1
    row.reviser = 'DEV01'
    row.reviseDate = todayLabel()
    audit.value.unshift(`${todayLabel()} · ${row.fixtureApprovalRoute ? '送簽 Pending' : '直接核准 Active'} 年度 ${row.yearNo}`)
  }
  notice.value = '已依合成簽核路徑模擬核准；不建立簽核工作、不寄送通知。'
  selectedNos.value = []
}

function showPrintNotice(): void {
  notice.value = '舊 Form 的列印程式碼目前為註解，沒有產生列印輸出。'
}
const seedYears = years.value.map((row) => ({ ...row }))
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  formOpen.value = false; years.value = seedYears.map((row) => ({ ...row })); stateFilter.value = 0; searchYearNo.value = ''; selectedNos.value = []; selectedNo.value = null
  notice.value = '僅載入合成 DEV 資料；查詢、資料異動與簽核均在本頁模擬。'; audit.value = ['DEV fixture 載入；未連 Service 或資料庫。']
  formMode.value = 'add'; editingNo.value = null; formError.value = ''; Object.assign(form, { yearNo: '', ...yearRange(currentYear), description: '' })
}, { flush: 'sync' })
</script>

<template>
  <div class="year-basis-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-header">
      <div><div class="breadcrumb">SYSTEM / SETTINGS / SS205</div><div class="title-row"><div class="title-mark">▦</div><div><h1>年度定義</h1><p>Year Definition Basis · 定義年度編號與起訖日期</p></div></div></div>
      <button class="icon-close" type="button" aria-label="關閉" @click="emit('close')">×</button>
    </header>
    <div class="dev-banner"><b>DEV 假資料</b><span>清單、使用者、日期與簽核路徑均為合成資料；本頁不連資料庫、不呼叫 Service，也不建立簽核工作。</span></div>

    <section class="summary-grid">
      <button v-for="status in statusOptions" :key="status.value" type="button" class="summary-card" :class="{ active: stateFilter === status.value }" @click="stateFilter = status.value; selectedNos = []">
        <span>{{ status.label }}</span><b>{{ stateCounts[status.value] ?? 0 }}</b><small>{{ status.value === 0 ? '可修改／可送簽' : status.value === 1 ? '簽核中' : status.value === 2 ? '使用中' : '已退役' }}</small>
      </button>
    </section>

    <section class="card toolbar-card">
      <div class="toolbar"><div class="search-wrap"><span>⌕</span><input v-model="searchYearNo" inputmode="numeric" placeholder="搜尋 Year No" aria-label="搜尋 Year No"></div><div class="toolbar-actions">
        <button class="primary-button" type="button" @click="openForm('add')">＋ 新增</button>
        <button class="secondary-button" type="button" :disabled="!canEdit" @click="openForm('edit', selectedRows[0])">修改</button>
        <button class="secondary-button" type="button" :disabled="!canCopy" @click="openForm('copy', selectedRows[0])">複製</button>
        <button class="secondary-button" type="button" :disabled="selectedRows.length === 0" @click="deleteSelected">刪除／退役</button>
        <button class="secondary-button approve-button" type="button" :disabled="!canApprove" @click="approveSelected">核准</button>
        <button class="secondary-button" type="button" @click="showPrintNotice">列印</button>
      </div></div>
      <div class="selection-note">{{ stateFilter === 0 ? 'Unfrozen：可修改、複製、刪除或送簽' : stateFilter === 2 ? 'Active：不可修改；刪除會轉為 Unused' : stateFilter === 1 ? 'Pending：不可修改、刪除或核准' : 'Unused：可複製或實體刪除' }}<span>{{ visibleYears.length }} 筆 · 已選 {{ selectedNos.length }} 筆</span></div>
    </section>

    <section class="card table-card">
      <div class="table-scroll"><table><thead><tr><th class="check-col"><input type="checkbox" :checked="visibleYears.length > 0 && visibleYears.every((row) => selectedNos.includes(row.yearNo))" aria-label="全選目前清單" @change="onSelectAll"></th><th>Year No</th><th>Start Date</th><th>End Date</th><th>Description</th><th>狀態</th><th>建立者</th><th>建立時間</th><th>修改者</th><th>修改時間</th></tr></thead><tbody>
        <tr v-for="row in visibleYears" :key="row.yearNo" :class="{ selected: selectedNo === row.yearNo }" @click="selectedNo = row.yearNo">
          <td class="check-col"><input type="checkbox" :checked="selectedNos.includes(row.yearNo)" :aria-label="'選取年度 ' + row.yearNo" @click.stop @change="onRowSelection(row.yearNo, $event)"></td>
          <td class="year-code">{{ row.yearNo }}</td><td>{{ row.startDate }}</td><td>{{ row.endDate }}</td><td class="description-cell">{{ row.description || '—' }}</td><td><span class="state-pill" :class="'state-' + row.issueState">{{ stateLabel(row.issueState) }}</span></td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td><td>{{ row.reviser }}</td><td>{{ row.reviseDate }}</td>
        </tr>
        <tr v-if="visibleYears.length === 0"><td colspan="10" class="empty-row">沒有符合狀態與 Year No 搜尋條件的資料。</td></tr>
      </tbody></table></div>
      <footer class="table-footer"><span>DataStamp 隱藏於舊清單欄位，供修改／狀態更新使用。</span><span>年度編號為數值；範圍重疊檢查未見於舊 Service／Core。</span></footer>
    </section>

    <section class="bottom-grid">
      <article class="card detail-card"><div class="section-heading"><div><span class="eyebrow">YEAR DETAIL</span><h2>選取年度摘要</h2></div><span v-if="selectedYear" class="state-pill" :class="'state-' + selectedYear.issueState">{{ stateLabel(selectedYear.issueState) }}</span></div>
        <div v-if="selectedYear" class="detail-grid"><div><small>Year No</small><b>{{ selectedYear.yearNo }}</b></div><div><small>期間</small><b>{{ selectedYear.startDate }} ～ {{ selectedYear.endDate }}</b></div><div class="wide-detail"><small>Description</small><b>{{ selectedYear.description || '—' }}</b></div><div class="wide-detail"><small>建立／修改</small><b>{{ selectedYear.creator }} · {{ selectedYear.createDate }}　→　{{ selectedYear.reviser }} · {{ selectedYear.reviseDate }}</b></div></div>
        <p v-else class="muted">從清單選取年度以檢視詳細資料。</p>
      </article>
      <article class="card audit-card"><div class="section-heading"><div><span class="eyebrow">LOCAL SIMULATION</span><h2>DEV 操作紀錄</h2></div><span class="tag">NO SERVICE</span></div><p>{{ notice }}</p><ul><li v-for="(entry, index) in audit.slice(0, 5)" :key="entry + index">{{ entry }}</li></ul></article>
    </section>

    <div v-if="formOpen" class="modal-backdrop" @click.self="formOpen = false">
      <section class="dialog form-dialog" role="dialog" aria-modal="true" aria-label="年度定義">
        <header class="dialog-header"><div><span class="eyebrow">YEAR DEFINITION</span><h2>{{ formMode === 'add' ? '新增' : formMode === 'edit' ? '修改' : '複製' }}年度</h2><p>新資料以 Unfrozen 建立；Edit 僅開放 Unfrozen。</p></div><button class="icon-close" type="button" aria-label="關閉" @click="formOpen = false">×</button></header>
        <div class="form-grid">
          <label class="field"><span>Year No <em>*</em></span><input v-model="form.yearNo" :readonly="formMode === 'edit'" maxlength="20" inputmode="numeric" placeholder="輸入整數年度編號"><small>WinForms 欄位 MaxLength=20；舊 Service 以 Int32 解析。</small></label>
          <label class="field"><span>Description</span><textarea v-model="form.description" rows="2" placeholder="選填說明"></textarea></label>
          <label class="field"><span>Start Date <em>*</em></span><input v-model="form.startDate" type="date"></label>
          <label class="field"><span>End Date <em>*</em></span><input v-model="form.endDate" type="date"></label>
        </div>
        <p class="form-rule">起始日期必須早於結束日期。舊程式沒有檢查 Year No 是否等於日期年份，也沒有檢查年度期間是否重疊。</p>
        <p v-if="formError" class="error-banner" role="alert">{{ formError }}</p>
        <footer class="dialog-footer"><span class="muted">DataStamp：{{ years.find((row) => row.yearNo === editingNo)?.dataStamp ?? 0 }}</span><div class="actions"><button class="secondary-button" type="button" @click="formOpen = false">取消</button><button class="secondary-button" type="button" @click="persistForm(true)">確認</button><button class="primary-button" type="button" @click="persistForm(false)">套用</button></div></footer>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </div>
</template>

<style scoped>
.year-basis-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f4f6fa;color:#22324a;font-family:Inter,"Segoe UI","Noto Sans TC",sans-serif;font-size:12px}.page-header,.title-row,.toolbar,.toolbar-actions,.section-heading,.dialog-header,.dialog-footer,.actions{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-header{max-width:1380px;margin:0 auto 18px;align-items:flex-start}.breadcrumb,.eyebrow{color:#8592a5;font-size:9px;font-weight:800;letter-spacing:.13em}.title-row{justify-content:flex-start;margin-top:8px}.title-mark{display:grid;place-items:center;width:42px;height:42px;border-radius:12px;background:#eaf0fb;color:#3567ad;font-size:22px}.page-header h1{margin:0;font-size:22px;letter-spacing:-.03em}.page-header p{margin:4px 0 0;color:#7d8999;font-size:11px}.icon-close{display:grid;place-items:center;width:34px;height:34px;border:1px solid #e0e6ee;border-radius:9px;background:white;color:#66758a;font-size:23px;cursor:pointer}.dev-banner{display:flex;gap:10px;align-items:flex-start;max-width:1380px;margin:0 auto 14px;padding:11px 14px;border:1px solid #d3e3fa;border-radius:9px;background:#edf5ff;color:#526a87;font-size:10px;line-height:1.5}.dev-banner b{flex:none;color:#2f68b5}.summary-grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:10px;max-width:1380px;margin:0 auto 13px}.summary-card{display:grid;grid-template-columns:1fr auto;gap:3px 8px;padding:12px 14px;border:1px solid #e1e7ef;border-radius:9px;background:white;color:#68788d;text-align:left;cursor:pointer}.summary-card.active{border-color:#9ebbe4;background:#f5f9ff;box-shadow:0 0 0 2px #e5effc}.summary-card span{font-size:10px;font-weight:800}.summary-card b{grid-row:span 2;color:#2e5f9f;font-size:20px}.summary-card small{color:#929eac;font-size:9px}.card{min-width:0;border:1px solid #e2e7ef;border-radius:10px;background:white;box-shadow:0 3px 12px #26395508}.toolbar-card{max-width:1380px;margin:0 auto 12px;padding:13px 15px}.toolbar{flex-wrap:wrap}.search-wrap{display:flex;align-items:center;gap:7px;width:min(240px,100%);height:34px;padding:0 9px;border:1px solid #dce3ec;border-radius:7px;color:#8290a2}.search-wrap input{width:100%;border:0;outline:0;color:#2d405a;font-size:11px}.toolbar-actions{justify-content:flex-end;flex-wrap:wrap}.secondary-button,.primary-button{border:1px solid #d9e1ec;border-radius:7px;padding:8px 12px;background:white;color:#43546b;font-size:10px;font-weight:700;cursor:pointer}.primary-button{border-color:#316dc7;background:#316dc7;color:#fff}.secondary-button:disabled,.primary-button:disabled{opacity:.45;cursor:not-allowed}.approve-button{border-color:#c9dfd3;color:#3e8060}.selection-note{display:flex;justify-content:space-between;gap:12px;margin-top:11px;padding-top:10px;border-top:1px solid #edf0f4;color:#8190a2;font-size:9px}.table-card{max-width:1380px;margin:0 auto 14px;overflow:hidden}.table-scroll{overflow:auto}.table-scroll table{width:100%;border-collapse:collapse;white-space:nowrap}.table-scroll th{padding:11px 9px;background:#f7f9fb;color:#748297;text-align:left;font-size:9px;font-weight:800}.table-scroll td{padding:10px 9px;border-top:1px solid #edf0f4;color:#57697f;font-size:10px}.table-scroll tbody tr{cursor:pointer}.table-scroll tbody tr:hover,.table-scroll tbody tr.selected{background:#f4f8fe}.check-col{width:32px;text-align:center!important}.check-col input{accent-color:#3671c3}.year-code{color:#2e5f9f!important;font-family:Consolas,monospace;font-weight:700}.description-cell{max-width:230px;overflow:hidden;text-overflow:ellipsis}.state-pill{display:inline-block;padding:4px 7px;border-radius:5px;font-size:9px;font-weight:800}.state-0{background:#fff4dd;color:#a97820}.state-1{background:#eee9fb;color:#7658a7}.state-2{background:#e7f4ec;color:#43805e}.state--1{background:#f0f2f5;color:#7d8999}.empty-row{text-align:center;color:#8794a4!important;padding:28px!important}.table-footer{display:flex;justify-content:space-between;gap:10px;padding:9px 13px;border-top:1px solid #edf0f4;color:#8a96a5;font-size:9px}.bottom-grid{display:grid;grid-template-columns:1fr 1fr;gap:13px;max-width:1380px;margin:0 auto}.detail-card,.audit-card{padding:15px 17px}.section-heading{align-items:flex-start;margin-bottom:12px}.section-heading h2{margin:3px 0 0;font-size:14px}.detail-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:13px}.detail-grid div{display:grid;gap:5px;min-width:0}.detail-grid small,.muted{color:#8a97a6;font-size:9px}.detail-grid b{overflow-wrap:anywhere;color:#43556d;font-size:10px}.wide-detail{grid-column:1/-1}.audit-card p{margin:0 0 10px;color:#738196;font-size:10px;line-height:1.5}.audit-card ul{display:grid;gap:7px;margin:0;padding:0;list-style:none}.audit-card li{padding-bottom:7px;border-bottom:1px solid #edf0f4;color:#738196;font-size:9px;line-height:1.5}.tag{padding:5px 8px;border-radius:5px;background:#f0f3f7;color:#768599;font-size:9px;font-weight:800;letter-spacing:.08em}.modal-backdrop{position:fixed;inset:0;z-index:7100;display:grid;place-items:center;padding:20px;background:#17233880;backdrop-filter:blur(2px)}.dialog{width:min(680px,100%);max-height:calc(100vh - 40px);overflow:auto;border:1px solid #dce3ec;border-radius:12px;background:white;box-shadow:0 20px 70px #101e3555}.dialog-header{align-items:flex-start;padding:17px 20px;border-bottom:1px solid #e9edf3}.dialog-header h2{margin:4px 0;font-size:16px}.dialog-header p{margin:0;color:#8490a1;font-size:10px}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:13px 15px;padding:17px 20px}.field{display:grid;gap:6px;color:#586a80;font-size:10px;font-weight:700}.field em{color:#ba5551;font-style:normal}.field input,.field textarea{width:100%;box-sizing:border-box;border:1px solid #dce3ec;border-radius:6px;padding:8px 9px;background:white;color:#2d405a;font:inherit;font-size:11px;outline:none}.field input{height:34px}.field input:focus,.field textarea:focus{border-color:#7da5dd;box-shadow:0 0 0 2px #dfeafb}.field input[readonly]{background:#f5f7fa}.field small{color:#8995a5;font-size:9px;font-weight:500}.form-rule{margin:0 20px 12px;padding:10px 12px;border-radius:7px;background:#f4f7fb;color:#687a91;font-size:9px;line-height:1.5}.error-banner{margin:0 20px 12px;padding:9px 11px;border:1px solid #f0d1ce;border-radius:7px;background:#fff4f2;color:#a5443e;font-size:10px}.dialog-footer{margin:0 20px 17px;padding-top:12px;border-top:1px solid #edf0f4}.actions{justify-content:flex-end}
@media(max-width:980px){.year-basis-page{padding:18px 14px}.summary-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.bottom-grid{grid-template-columns:1fr}.toolbar{align-items:stretch}.toolbar-actions{justify-content:flex-start}}
@media(max-width:600px){.summary-grid{gap:7px}.summary-card{padding:10px}.form-grid,.detail-grid{grid-template-columns:1fr}.wide-detail{grid-column:1}.dialog-footer{align-items:flex-start;flex-direction:column}.table-footer{align-items:flex-start;flex-direction:column}.selection-note{align-items:flex-start;flex-direction:column}}
</style>
