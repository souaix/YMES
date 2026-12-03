<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type StateFilter = IssueState | 'all'
type BulletinRow = {
  id: string
  caption: string
  content: string
  startDate: string | null
  endDate: string | null
  issueState: IssueState
  creator: string
  createDate: string
  reviser: string | null
  reviseDate: string | null
  dataStamp: number
}
type BulletinForm = { caption: string; content: string; startDate: string; endDate: string }

const props = withDefaults(defineProps<{ currentUserNo?: string }>(), { currentUserNo: '' })
defineEmits<{ close: [] }>()

const statusOptions: Array<{ value: StateFilter; label: string }> = [
  { value: 2, label: '已發佈' },
  { value: 0, label: '未凍結' },
  { value: 1, label: '簽核中' },
  { value: -1, label: '已停用' },
  { value: 'all', label: '全部' },
]
const statusLabel: Record<IssueState, string> = { 0: '未凍結', 1: '簽核中', 2: '已發佈', '-1': '已停用' }

function asIso(date: Date): string { return date.toISOString() }
function localInput(date: Date): string {
  const pad = (part: number) => String(part).padStart(2, '0')
  return date.getFullYear() + '-' + pad(date.getMonth() + 1) + '-' + pad(date.getDate()) + 'T' + pad(date.getHours()) + ':' + pad(date.getMinutes()) + ':' + pad(date.getSeconds())
}
function startOfToday(): Date { const d = new Date(); d.setHours(0, 0, 0, 0); return d }
function endOfToday(): Date { const d = new Date(); d.setHours(23, 59, 59, 0); return d }
function daysAgo(days: number, hours = 9): Date { const d = new Date(); d.setDate(d.getDate() - days); d.setHours(hours, 0, 0, 0); return d }
function daysAhead(days: number, hours = 9): Date { const d = new Date(); d.setDate(d.getDate() + days); d.setHours(hours, 0, 0, 0); return d }

const syntheticRows: BulletinRow[] = [
  { id: 'DEV-BUL-001', caption: '系統維護公告（合成）', content: '此公告只用於 SS509 DEV 預覽，沒有連接正式公告資料。', startDate: asIso(startOfToday()), endDate: asIso(endOfToday()), issueState: 2, creator: 'DEVUSER', createDate: asIso(daysAgo(3)), reviser: 'DEVADMIN', reviseDate: asIso(daysAgo(2, 14)), dataStamp: 2 },
  { id: 'DEV-BUL-002', caption: '月底盤點提醒（合成）', content: '請依各單位排程完成月底盤點前置作業。', startDate: asIso(daysAhead(2)), endDate: asIso(daysAhead(5, 18)), issueState: 0, creator: 'MOCK01', createDate: asIso(daysAgo(1, 10)), reviser: null, reviseDate: null, dataStamp: 0 },
  { id: 'DEV-BUL-003', caption: '教育訓練通知（合成）', content: '此列模擬送交簽核流程中的公告。', startDate: asIso(daysAgo(1)), endDate: asIso(daysAhead(7, 18)), issueState: 1, creator: 'MOCK02', createDate: asIso(daysAgo(4, 11)), reviser: 'MOCK03', reviseDate: asIso(daysAgo(3, 16)), dataStamp: 1 },
  { id: 'DEV-BUL-004', caption: '舊版公告（合成）', content: '已停用公告保留於清單，供狀態篩選示範。', startDate: null, endDate: null, issueState: -1, creator: 'MOCK04', createDate: asIso(daysAgo(12, 8)), reviser: 'DEVADMIN', reviseDate: asIso(daysAgo(8, 12)), dataStamp: 3 },
  { id: 'DEV-BUL-005', caption: '產線支援時段（合成）', content: 'DEV 範例：有效期間內顯示的已發佈公告。', startDate: asIso(daysAgo(1)), endDate: asIso(daysAhead(1, 23)), issueState: 2, creator: 'MOCK05', createDate: asIso(daysAgo(6, 15)), reviser: null, reviseDate: null, dataStamp: 0 },
]

const rows = ref<BulletinRow[]>(syntheticRows.map(row => ({ ...row })))
const currentFilter = ref<StateFilter>(2)
const queryInput = ref('')
const appliedQuery = ref('')
const activeId = ref('DEV-BUL-001')
const selectedIds = ref<string[]>([])
const currentUser = computed(() => props.currentUserNo.trim())
const approvalWorkflowEnabled = ref(false)
const notice = ref('DEV 合成資料已載入；新增、編輯、刪除與簽核只在本頁記憶體內模擬。')

const visibleRows = computed(() => rows.value
  .filter(row => currentFilter.value === 'all' || row.issueState === currentFilter.value)
  .filter(row => !appliedQuery.value || row.caption.toLocaleLowerCase().includes(appliedQuery.value.toLocaleLowerCase()))
  .sort((a, b) => Date.parse(b.createDate) - Date.parse(a.createDate)))
const queryDirty = computed(() => queryInput.value.trim() !== appliedQuery.value)
const activeRow = computed(() => queryDirty.value ? null : visibleRows.value.find(row => row.id === activeId.value) ?? null)
const selectedRows = computed(() => queryDirty.value ? [] : visibleRows.value.filter(row => selectedIds.value.includes(row.id)))
const deleteTargets = computed(() => selectedRows.value.length ? selectedRows.value : activeRow.value ? [activeRow.value] : [])
const allVisibleSelected = computed(() => visibleRows.value.length > 0 && visibleRows.value.every(row => selectedIds.value.includes(row.id)))
const dialogTitle = computed(() => editorMode.value === 'add' ? '新增公告' : '編輯公告')
const isDirty = computed(() => JSON.stringify(form.value) !== formBaseline.value)

const editorOpen = ref(false)
const editorMode = ref<'add' | 'edit'>('add')
const editingId = ref('')
const currentCreateDate = ref('')
const form = ref<BulletinForm>({ caption: '', content: '', startDate: '', endDate: '' })
const formBaseline = ref('')
const deleteDialogOpen = ref(false)
const editorSnapshot = ref<BulletinRow | null>(null)
const deleteSnapshot = ref<BulletinRow[]>([])
const formError = ref('')
let nextId = 6

watch(visibleRows, visible => {
  const ids = new Set(visible.map(row => row.id))
  selectedIds.value = selectedIds.value.filter(id => ids.has(id))
  if (!ids.has(activeId.value)) activeId.value = ''
}, { flush: 'sync' })
watch(queryInput, () => {
  if (queryDirty.value) { selectedIds.value = []; activeId.value = '' }
}, { flush: 'sync' })

function setBaseline(): void { formBaseline.value = JSON.stringify(form.value) }
function formatDate(value: string | null): string {
  if (!value) return '—'
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return '—'
  const pad = (part: number) => String(part).padStart(2, '0')
  return date.getFullYear() + '/' + pad(date.getMonth() + 1) + '/' + pad(date.getDate()) + ' ' + pad(date.getHours()) + ':' + pad(date.getMinutes()) + ':' + pad(date.getSeconds())
}
function toInput(value: string | null): string { return value ? localInput(new Date(value)) : '' }
function toStoredDate(value: string): string | null { return value ? new Date(value).toISOString() : null }
function countFor(value: StateFilter): number { return rows.value.filter(row => value === 'all' || row.issueState === value).length }

function runQuery(): void {
  appliedQuery.value = queryInput.value.trim()
  selectedIds.value = []; activeId.value = ''
}
function clearQuery(): void { queryInput.value = ''; appliedQuery.value = ''; selectedIds.value = []; activeId.value = '' }
function changeFilter(value: StateFilter): void { currentFilter.value = value; selectedIds.value = []; activeId.value = '' }
function setActive(row: BulletinRow): void { if (queryDirty.value || !visibleRows.value.some(item => item.id === row.id)) return; selectedIds.value = []; activeId.value = row.id }
function setSelected(row: BulletinRow, checked: boolean): void {
  if (queryDirty.value || !visibleRows.value.some(item => item.id === row.id)) return
  selectedIds.value = checked ? [...new Set([...selectedIds.value, row.id])] : selectedIds.value.filter(id => id !== row.id)
  activeId.value = selectedIds.value.length === 1 ? selectedIds.value[0] : ''
}
function selectVisible(checked: boolean): void {
  if (queryDirty.value) return
  const visible = visibleRows.value.map(row => row.id)
  selectedIds.value = checked ? [...new Set([...selectedIds.value.filter(id => !visible.includes(id)), ...visible])] : selectedIds.value.filter(id => !visible.includes(id))
  activeId.value = selectedIds.value.length === 1 ? selectedIds.value[0] : ''
}

function openAdd(): void {
  if (editorOpen.value || deleteDialogOpen.value || !currentUser.value || queryDirty.value) return
  editorMode.value = 'add'
  editingId.value = ''
  editorSnapshot.value = null; formError.value = ''
  currentCreateDate.value = asIso(new Date())
  form.value = { caption: '', content: '', startDate: localInput(startOfToday()), endDate: localInput(endOfToday()) }
  setBaseline()
  editorOpen.value = true
}
function openEdit(): void {
  if (editorOpen.value || deleteDialogOpen.value || !currentUser.value || selectedRows.value.length > 1 || !activeRow.value || activeRow.value.issueState !== 0) return
  editorMode.value = 'edit'
  editingId.value = activeRow.value.id
  editorSnapshot.value = { ...activeRow.value }; formError.value = ''
  currentCreateDate.value = activeRow.value.createDate
  form.value = {
    caption: activeRow.value.caption,
    content: activeRow.value.content,
    startDate: toInput(activeRow.value.startDate),
    endDate: toInput(activeRow.value.endDate),
  }
  setBaseline()
  editorOpen.value = true
}
function validateForm(): boolean {
  formError.value = ''
  if (!form.value.caption.trim()) { formError.value = '公告標題不可空白。'; return false }
  if (form.value.caption.includes("'") || form.value.content.includes("'")) { formError.value = '原 WinForms 不接受標題或內容含單引號。'; return false }
  if ((form.value.startDate && !Number.isFinite(Date.parse(form.value.startDate))) || (form.value.endDate && !Number.isFinite(Date.parse(form.value.endDate)))) { formError.value = '請輸入有效的日期與時間。'; return false }
  if (form.value.startDate && form.value.endDate && Date.parse(form.value.startDate) > Date.parse(form.value.endDate)) { formError.value = '結束時間不可早於開始時間。'; return false }
  return true
}
function closeEditor(): void {
  if (isDirty.value && !window.confirm('公告內容尚未儲存，確定放棄變更？')) return
  editorOpen.value = false
  editorSnapshot.value = null
}
function saveEditor(keepOpen: boolean): void {
  if (!editorOpen.value || !currentUser.value) return
  if (!isDirty.value) { if (!keepOpen) editorOpen.value = false; return }
  if (!validateForm()) return
  const now = asIso(new Date())
  const payload = {
    caption: form.value.caption.trim(),
    content: form.value.content.trim(),
    startDate: toStoredDate(form.value.startDate),
    endDate: toStoredDate(form.value.endDate),
  }
  if (editorMode.value === 'add') {
    const id = 'DEV-BUL-' + String(nextId).padStart(3, '0')
    if (rows.value.some(item => item.id === id)) { formError.value = '合成公告識別碼重複，請重新載入。'; return }
    nextId++
    const row: BulletinRow = { id, ...payload, issueState: 0, creator: currentUser.value, createDate: currentCreateDate.value, reviser: currentUser.value, reviseDate: now, dataStamp: 0 }
    rows.value.push(row)
    selectedIds.value = []
    activeId.value = visibleRows.value.some(item => item.id === row.id) ? row.id : ''
    editingId.value = row.id
    editorMode.value = 'edit'
    editorSnapshot.value = { ...row }
    notice.value = '已在 DEV 合成清單新增未凍結公告；沒有呼叫 wsSYS.AddBulletin。'
  } else {
    const matches = rows.value.filter(row => row.id === editingId.value)
    const target = matches[0]
    if (matches.length !== 1 || !target || target.issueState !== 0 || !editorSnapshot.value || JSON.stringify(target) !== JSON.stringify(editorSnapshot.value)) { formError.value = '公告目標或狀態已改變，請關窗重新載入。'; return }
    Object.assign(target, payload, { reviser: currentUser.value, reviseDate: now, dataStamp: target.dataStamp + 1 })
    editorSnapshot.value = { ...target }
    notice.value = '已在 DEV 合成清單更新公告；沒有呼叫 wsSYS.EditBulletin。'
  }
  setBaseline()
  if (!keepOpen) editorOpen.value = false
}

function openDelete(): void {
  if (editorOpen.value || deleteDialogOpen.value || !currentUser.value || queryDirty.value || !deleteTargets.value.length) { notice.value = '請先選取可見公告。'; return }
  deleteSnapshot.value = deleteTargets.value.map(row => ({ ...row }))
  deleteDialogOpen.value = true
}
function closeDelete(): void { deleteDialogOpen.value = false; deleteSnapshot.value = [] }
function confirmDelete(): void {
  if (!deleteDialogOpen.value || !currentUser.value || !deleteSnapshot.value.length) return
  const stale = deleteSnapshot.value.some(snapshot => {
    const matches = rows.value.filter(row => row.id === snapshot.id)
    return matches.length !== 1 || JSON.stringify(matches[0]) !== JSON.stringify(snapshot)
  })
  if (stale) { closeDelete(); selectedIds.value = []; activeId.value = ''; notice.value = '確認目標已變更，請重新選取。'; return }
  const outcomes: string[] = []
  const targets = deleteSnapshot.value
  for (const target of targets) {
    const row = rows.value.find(item => item.id === target.id)
    if (!row) continue
    if (row.issueState === 0 || row.issueState === -1) {
      rows.value = rows.value.filter(item => item.id !== row.id)
      outcomes.push(row.caption + '：已從 DEV 刪除')
    } else if (row.issueState === 2) {
      row.issueState = -1
      row.reviser = currentUser.value
      row.reviseDate = asIso(new Date())
      row.dataStamp += 1
      outcomes.push(row.caption + '：已模擬改為已停用')
    } else {
      outcomes.push(row.caption + '：簽核中，來源 Core 不變更資料但 Service 仍回 success')
    }
  }
  activeId.value = ''; selectedIds.value = []
  closeDelete()
  notice.value = outcomes.join('；') + '。所有變更僅限本頁合成資料。'
}

function approveActive(): void {
  const row = activeRow.value
  if (editorOpen.value || deleteDialogOpen.value || !currentUser.value || selectedRows.value.length > 1 || !row || row.issueState !== 0) return
  if (!row.startDate || !row.endDate) { notice.value = '簽核前必須設定開始與結束時間。'; return }
  row.issueState = approvalWorkflowEnabled.value ? 1 : 2
  row.reviser = currentUser.value
  row.reviseDate = asIso(new Date())
  row.dataStamp += 1
  notice.value = approvalWorkflowEnabled.value
    ? '已模擬 wsSYS.ApproveBulletin：假設已設定 IssueJobMap，公告進入簽核中；沒有啟動真正簽核或寄信。'
    : '已模擬 wsSYS.ApproveBulletin：假設沒有簽核工作，公告直接發佈；沒有呼叫 Service。'
}
</script>

<template>
  <main class="bulletin-page">
    <div :inert="editorOpen || deleteDialogOpen">
    <header class="page-head">
      <div><p class="eyebrow">SYS / SS509 · DEV MOCK DATA</p><h1>網頁佈告欄</h1><p class="subhead">管理公告內容、有效時間與發佈狀態；所有列均為合成資料。</p></div>
      <span class="dev-badge">正式 API 未接</span>
    </header>

    <section class="panel controls-panel">
      <div class="status-tabs" role="tablist" aria-label="公告狀態篩選">
        <button v-for="option in statusOptions" :key="String(option.value)" type="button" :class="{ active: currentFilter === option.value }" :aria-pressed="currentFilter === option.value" @click="changeFilter(option.value)">
          {{ option.label }} <span>{{ countFor(option.value) }}</span>
        </button>
      </div>
      <form class="query-form" @submit.prevent="runQuery">
        <label for="bulletin-search">公告標題</label><input id="bulletin-search" v-model="queryInput" type="search" placeholder="輸入標題關鍵字" />
        <button type="submit" class="primary">查詢</button><button type="button" @click="clearQuery">清除</button>
      </form>
    </section>

    <section class="panel">
      <div class="toolbar-heading">
        <div><h2>公告清單</h2><p>依建立時間由新到舊排列；原 Form 的 IssueState／DataStamp 為隱藏欄位，此 DEV 預覽以狀態標籤顯示。</p></div>
        <div class="toolbar">
          <label class="workflow-toggle"><input v-model="approvalWorkflowEnabled" type="checkbox" /> DEV 模擬已設定公告簽核流程</label>
          <button type="button" class="primary" :disabled="queryDirty || !currentUser" @click="openAdd">新增</button>
          <button type="button" :disabled="selectedRows.length > 1 || !activeRow || activeRow.issueState !== 0" @click="openEdit">編輯</button>
          <button type="button" :disabled="selectedRows.length > 1 || !activeRow || activeRow.issueState !== 0" @click="approveActive">簽核／發佈</button>
          <button type="button" class="danger-outline" :disabled="!deleteTargets.length" @click="openDelete">刪除／停用</button>
        </div>
      </div>

      <div class="table-scroll">
        <table>
          <thead><tr><th><input type="checkbox" :checked="allVisibleSelected" :disabled="queryDirty" aria-label="全選目前清單" @change="selectVisible(($event.target as HTMLInputElement).checked)" /></th><th>狀態</th><th>標題</th><th>公告內容</th><th>開始時間</th><th>結束時間</th><th>建立者</th><th>建立時間</th><th>修改者</th><th>修改時間</th></tr></thead>
          <tbody>
            <tr v-for="row in visibleRows" :key="row.id" :class="{ active: activeId === row.id }" @click="setActive(row)">
              <td><input type="checkbox" :checked="selectedIds.includes(row.id)" :disabled="queryDirty" :aria-label="'選取 ' + row.caption" @click.stop @change="setSelected(row, ($event.target as HTMLInputElement).checked)" /></td>
              <td><span class="state-pill" :class="'state-' + String(row.issueState).replace('-', 'unused')">{{ statusLabel[row.issueState] }}</span></td>
              <td class="caption">{{ row.caption }}</td><td class="content-cell">{{ row.content || '—' }}</td><td>{{ formatDate(row.startDate) }}</td><td>{{ formatDate(row.endDate) }}</td><td>{{ row.creator }}</td><td>{{ formatDate(row.createDate) }}</td><td>{{ row.reviser || '—' }}</td><td>{{ formatDate(row.reviseDate) }}</td>
            </tr>
            <tr v-if="!visibleRows.length"><td colspan="10" class="empty">目前條件沒有公告</td></tr>
          </tbody>
        </table>
      </div>
      <p class="message" role="status">{{ queryDirty ? '搜尋條件已變更，請重新查詢。' : notice }}</p>
    </section>
    </div>

    <section v-if="editorOpen" class="dialog-backdrop" role="presentation" @click.self="closeEditor">
      <form class="dialog editor-dialog" role="dialog" aria-modal="true" aria-labelledby="editor-title" @submit.prevent="saveEditor(false)">
        <p class="eyebrow">DEV 合成資料維護</p><h2 id="editor-title">{{ dialogTitle }}</h2>
        <label>公告標題<input v-model="form.caption" :disabled="editorMode === 'edit'" maxlength="200" required /></label>
        <label>公告內容<textarea v-model="form.content" rows="6" /></label>
        <div class="date-grid"><label>開始時間<input v-model="form.startDate" type="datetime-local" step="1" /></label><label>結束時間<input v-model="form.endDate" type="datetime-local" step="1" /></label></div>
        <p class="form-hint">時間可留空；若兩者都有值，結束時間不得早於開始時間。原 WinForms 不接受標題或內容含單引號。</p>
        <p v-if="formError" class="message" role="alert">{{ formError }}</p>
        <div class="dialog-actions"><button type="button" @click="closeEditor">取消</button><button type="button" :disabled="!isDirty" @click="saveEditor(true)">套用並繼續</button><button class="primary" type="submit">確定</button></div>
      </form>
    </section>

    <section v-if="deleteDialogOpen" class="dialog-backdrop" role="presentation" @click.self="closeDelete">
      <section class="dialog" role="dialog" aria-modal="true" aria-labelledby="delete-title">
        <p class="eyebrow">DEV 模擬操作</p><h2 id="delete-title">刪除或停用選取公告？</h2>
        <p class="dialog-copy">狀態 0／-1 模擬硬刪除；狀態 2 模擬改為 -1；狀態 1 依來源 Core 保留原資料（舊 Service 仍回 success）。</p>
        <ul><li v-for="row in deleteSnapshot" :key="row.id">{{ row.caption }} · {{ statusLabel[row.issueState] }}</li></ul>
        <div class="dialog-actions"><button type="button" @click="closeDelete">取消</button><button type="button" class="danger" @click="confirmDelete">確認 DEV 操作</button></div>
      </section>
    </section>
  </main>
</template>

<style scoped>
.bulletin-page { --ink:#172033; --muted:#65738a; --line:#dce3ec; --teal:#0f766e; max-width:1600px; margin:0 auto; padding:22px 26px 36px; color:var(--ink); }
.page-head,.toolbar-heading,.query-form,.toolbar,.dialog-actions { display:flex; align-items:center; }.page-head,.toolbar-heading { justify-content:space-between; gap:18px; }.page-head { margin-bottom:18px; }.page-head h1 { margin:2px 0 4px; font-size:1.65rem; }.eyebrow { margin:0; color:var(--teal); font-size:.72rem; font-weight:800; letter-spacing:.14em; }.subhead,.toolbar-heading p { margin:4px 0 0; color:var(--muted); font-size:.84rem; }.dev-badge { padding:6px 10px; border-radius:999px; color:#0f766e; background:#e6f5f2; font-size:.72rem; font-weight:750; white-space:nowrap; }
.panel { min-width:0; margin-bottom:16px; padding:18px; background:#fff; border:1px solid var(--line); border-radius:14px; box-shadow:0 5px 16px #1e293b0a; }.controls-panel { display:grid; gap:16px; }.status-tabs { display:flex; flex-wrap:wrap; gap:7px; }.status-tabs button { color:#44536a; background:#f7f9fb; }.status-tabs button.active { color:#fff; background:#0f766e; border-color:#0f766e; }.status-tabs span { margin-left:5px; opacity:.78; font-size:.72rem; }
.query-form { flex-wrap:wrap; gap:8px; }.query-form label,.editor-dialog label { color:#47566d; font-size:.8rem; font-weight:700; }.query-form input { width:min(360px,50vw); height:36px; padding:0 10px; border:1px solid #ccd5e1; border-radius:7px; font:inherit; }
.toolbar-heading { align-items:flex-start; margin-bottom:14px; }.toolbar-heading h2 { margin:0; font-size:1.05rem; }.toolbar { flex-wrap:wrap; justify-content:flex-end; gap:7px; }.workflow-toggle { display:flex; align-items:center; gap:6px; margin-right:4px; color:#526178; font-size:.73rem; }
button { min-height:34px; padding:7px 11px; color:#243047; background:#fff; border:1px solid #ccd5e1; border-radius:7px; font:inherit; font-size:.78rem; font-weight:650; cursor:pointer; white-space:nowrap; }button:hover:not(:disabled) { border-color:#7aa9a2; color:var(--teal); }button:disabled { cursor:not-allowed; opacity:.45; }.primary { color:#fff; background:#0f766e; border-color:#0f766e; }.primary:hover:not(:disabled) { color:#fff; background:#0b615b; }.danger-outline { color:#a3261d; border-color:#e5b8b4; }.danger { color:#fff; background:#b42318; border-color:#b42318; }
.table-scroll { overflow:auto; border:1px solid var(--line); border-radius:9px; }table { width:100%; min-width:1320px; border-collapse:collapse; font-size:.73rem; }th,td { padding:9px 8px; text-align:left; border-bottom:1px solid #edf1f5; white-space:nowrap; }th { position:sticky; top:0; color:#516078; background:#f4f7fa; font-size:.67rem; z-index:1; }tbody tr { cursor:pointer; }tbody tr:hover { background:#f5faf9; }tbody tr.active { background:#eaf5f3; }.caption { min-width:180px; font-weight:700; }.content-cell { max-width:320px; overflow:hidden; text-overflow:ellipsis; }.state-pill { display:inline-block; padding:3px 7px; border-radius:999px; font-size:.66rem; font-weight:750; }.state-0 { color:#854d0e; background:#fef3c7; }.state-1 { color:#1d4ed8; background:#dbeafe; }.state-2 { color:#166534; background:#dcfce7; }.state-unused1 { color:#64748b; background:#e2e8f0; }.empty { padding:30px; color:var(--muted); text-align:center; }.message { min-height:20px; margin:11px 0 0; color:var(--teal); font-size:.78rem; line-height:1.5; }
.dialog-backdrop { position:fixed; inset:0; z-index:50; display:grid; place-items:center; padding:20px; background:#0f172a80; }.dialog { width:min(620px,100%); max-height:90vh; overflow:auto; padding:22px; color:var(--ink); background:#fff; border:1px solid var(--line); border-radius:14px; box-shadow:0 20px 70px #0f172a40; }.dialog h2 { margin:6px 0 18px; font-size:1.2rem; }.editor-dialog { display:grid; gap:13px; }.editor-dialog label { display:grid; gap:6px; }.editor-dialog input,.editor-dialog textarea { width:100%; min-width:0; padding:9px 10px; color:#263349; background:#fff; border:1px solid #ccd5e1; border-radius:7px; font:inherit; font-weight:500; }.editor-dialog input:disabled { color:#64748b; background:#f4f6f8; }.editor-dialog textarea { resize:vertical; line-height:1.5; }.date-grid { display:grid; grid-template-columns:1fr 1fr; gap:12px; }.form-hint,.dialog-copy { margin:0; color:var(--muted); font-size:.76rem; line-height:1.5; }.dialog ul { max-height:190px; overflow:auto; margin:12px 0; padding-left:20px; color:#344156; font-size:.78rem; line-height:1.8; }.dialog-actions { justify-content:flex-end; gap:8px; margin-top:7px; }
@media(max-width:1000px) { .toolbar-heading { align-items:flex-start; flex-direction:column; }.toolbar { justify-content:flex-start; } }
@media(max-width:640px) { .bulletin-page { padding:14px; }.page-head { align-items:flex-start; flex-direction:column; }.query-form input { width:100%; flex:1 1 100%; }.date-grid { grid-template-columns:1fr; } }
</style>
