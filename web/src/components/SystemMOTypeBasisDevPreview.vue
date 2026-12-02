<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type MOTypeRow = {
  moTypeNo: number
  moTypeName: string
  moTypeCode: string
  description: string
  issueState: IssueState
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
  hasApprovalDetail: boolean
}
type MOTypeForm = { moTypeNo: number | ''; moTypeName: string; moTypeCode: string; description: string }
const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUser = computed(() => props.currentUserNo?.trim() || 'DEV01')
const fixtureDay = '2026-12-02'

// All rows below are synthetic and stay in browser memory.
const seedRows: MOTypeRow[] = [
  { moTypeNo: 10, moTypeName: '一般生產工單', moTypeCode: 'M', description: 'DEV 範例：一般量產；Serial Rule 可讀取代碼 M', issueState: 0, creator: 'DEV01', createDate: `${fixtureDay} 08:10:00`, reviser: 'DEV01', reviseDate: `${fixtureDay} 08:10:00`, dataStamp: 0, hasApprovalDetail: false },
  { moTypeNo: 20, moTypeName: '返工工單', moTypeCode: 'RW', description: 'DEV 範例：需走 Issue Job／Detail', issueState: 0, creator: 'DEV02', createDate: `${fixtureDay} 08:20:00`, reviser: 'DEV02', reviseDate: `${fixtureDay} 08:20:00`, dataStamp: 0, hasApprovalDetail: true },
  { moTypeNo: 30, moTypeName: '樣品工單', moTypeCode: 'S', description: 'DEV 範例：簽核待辦', issueState: 1, creator: 'DEV03', createDate: `${fixtureDay} 08:30:00`, reviser: 'DEV03', reviseDate: `${fixtureDay} 08:34:00`, dataStamp: 1, hasApprovalDetail: true },
  { moTypeNo: 40, moTypeName: '維修工單', moTypeCode: 'RP', description: 'DEV 範例：已核准設定', issueState: 2, creator: 'DEV04', createDate: `${fixtureDay} 07:50:00`, reviser: 'DEV04', reviseDate: `${fixtureDay} 08:40:00`, dataStamp: 2, hasApprovalDetail: false },
  { moTypeNo: 50, moTypeName: '舊版工單', moTypeCode: 'OLD', description: 'DEV 範例：Unused 可重新實體刪除', issueState: -1, creator: 'DEV02', createDate: `${fixtureDay} 07:55:00`, reviser: 'DEV02', reviseDate: `${fixtureDay} 08:00:00`, dataStamp: 2, hasApprovalDetail: false },
]
const stateOptions: Array<{ value: IssueState; label: string }> = [
  { value: 0, label: 'Unfrozen' }, { value: 1, label: 'Pending' }, { value: 2, label: 'Active' }, { value: -1, label: 'Unused' },
]
const stateNames: Record<IssueState, string> = { '-1': 'Unused', 0: 'Unfrozen', 1: 'Pending', 2: 'Active' }
const rows = ref<MOTypeRow[]>(cloneRows(seedRows))
const searchText = ref('')
const stateFilter = ref<IssueState>(0)
const selectedNos = ref<number[]>([10])
const focusedNo = ref<number | null>(10)
const notice = ref('合成 DEV 假資料；查詢、CRUD、刪除與簽核只在本頁記憶體模擬。')
const audit = ref<string[]>(['DEV fixture 載入；未呼叫 Service、資料庫或 Issue Management。'])
const visibleRows = computed(() => rows.value.filter((row) => row.issueState === stateFilter.value && String(row.moTypeNo).includes(searchText.value.trim())))
const focusedRow = computed(() => selectedNos.value.length === 1 ? visibleRows.value.find((row) => row.moTypeNo === selectedNos.value[0]) : undefined)
const selectedRows = computed(() => selectedNos.value.map((no) => rows.value.find((row) => row.moTypeNo === no)).filter((row): row is MOTypeRow => Boolean(row)))
const stateCounts = computed(() => Object.fromEntries(stateOptions.map((state) => [state.value, rows.value.filter((row) => row.issueState === state.value).length])) as Record<IssueState, number>)

const modalOpen = ref(false)
const formMode = ref<'add' | 'edit' | 'copy'>('add')
const editingNo = ref<number | null>(null)
const sourceSnapshot = ref<MOTypeRow | null>(null)
const formError = ref('')
const formSaved = ref(false)
const form = reactive<MOTypeForm>(emptyForm())
const confirmAction = ref<'delete' | 'approve' | null>(null)
const confirmTargets = ref<MOTypeRow[]>([])
watch([usesDevelopmentPreview, () => props.currentUserNo], resetFixture, { flush: 'sync' })
watch(visibleRows, (visible) => {
  const keys = new Set(visible.map((row) => row.moTypeNo))
  selectedNos.value = selectedNos.value.filter((no) => keys.has(no))
  if (focusedNo.value !== null && !keys.has(focusedNo.value)) focusedNo.value = null
}, { flush: 'sync' })

function cloneRows(source: MOTypeRow[]): MOTypeRow[] { return source.map((row) => ({ ...row })) }
function emptyForm(): MOTypeForm { return { moTypeNo: '', moTypeName: '', moTypeCode: '', description: '' } }
function resetFixture(): void {
  rows.value = cloneRows(seedRows)
  searchText.value = ''
  stateFilter.value = 0
  selectedNos.value = [10]
  focusedNo.value = 10
  modalOpen.value = false
  formMode.value = 'add'
  editingNo.value = null
  sourceSnapshot.value = null
  formError.value = ''
  formSaved.value = false
  confirmAction.value = null
  confirmTargets.value = []
  Object.assign(form, emptyForm())
  notice.value = '合成 DEV 假資料；查詢、CRUD、刪除與簽核只在本頁記憶體模擬。'
  audit.value = ['DEV fixture 載入；未呼叫 Service、資料庫或 Issue Management。']
}
function stateLabel(state: IssueState): string { return stateNames[state] }
function selectRow(row: MOTypeRow): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || confirmAction.value) return
  focusedNo.value = row.moTypeNo
  selectedNos.value = [row.moTypeNo]
}
function toggleSelection(moTypeNo: number, event: Event): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || confirmAction.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedNos.value = target.checked ? [...new Set([...selectedNos.value, moTypeNo])] : selectedNos.value.filter((no) => no !== moTypeNo)
  focusedNo.value = target.checked ? moTypeNo : (selectedNos.value.at(-1) ?? null)
}
function selectAllVisible(event: Event): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || confirmAction.value) return
  const target = event.target
  if (target instanceof HTMLInputElement) {
    selectedNos.value = target.checked ? visibleRows.value.map((row) => row.moTypeNo) : []
    focusedNo.value = selectedNos.value[0] ?? null
  }
}
function actionTargets(): MOTypeRow[] {
  return selectedNos.value.map((key) => visibleRows.value.find((row) => row.moTypeNo === key)).filter((row): row is MOTypeRow => Boolean(row))
}
function openForm(mode: 'add' | 'edit' | 'copy', row?: MOTypeRow): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || confirmAction.value) return
  if (mode !== 'add' && !row) return
  if (mode === 'edit' && row?.issueState !== 0) { notice.value = '只有 Unfrozen 工單類別可以修改。'; return }
  formMode.value = mode
  editingNo.value = mode === 'edit' ? row?.moTypeNo ?? null : null
  sourceSnapshot.value = row ? { ...row } : null
  formError.value = ''
  formSaved.value = false
  Object.assign(form, emptyForm())
  if (row) Object.assign(form, { moTypeNo: mode === 'copy' ? '' : row.moTypeNo, moTypeName: row.moTypeName, moTypeCode: row.moTypeCode, description: row.description })
  modalOpen.value = true
}
function validateForm(): string {
  const moTypeNo = Number(form.moTypeNo)
  if (form.moTypeNo === '' || !Number.isInteger(moTypeNo)) return 'MOTypeNo 必須是整數。'
  if (moTypeNo < 0 || moTypeNo > 99) return 'MOTypeNo 必須介於 0–99。'
  if (!form.moTypeName.trim()) return 'MOTypeName 必填。'
  if (form.moTypeName.trim().length > 20) return 'MOTypeName 最多 20 個字元（來源欄位限制）。'
  if (form.moTypeCode.trim().length > 10) return 'MOTypeCode 最多 10 個字元（來源欄位限制）。'
  if (form.description.trim().length > 255) return 'Description 最多 255 個字元（來源欄位限制）。'
  if (rows.value.some((row) => row.moTypeNo === moTypeNo && row.moTypeNo !== editingNo.value)) return 'MOTypeNo 已存在。'
  return ''
}
function saveForm(keepOpen: boolean): void {
  if (!usesDevelopmentPreview.value || !modalOpen.value || confirmAction.value) return
  if (sourceSnapshot.value) {
    const source = rows.value.find((row) => row.moTypeNo === sourceSnapshot.value!.moTypeNo)
    if (!source || JSON.stringify(source) !== JSON.stringify(sourceSnapshot.value)) {
      formError.value = '來源資料已變更，請關閉並重新選取。'
      return
    }
  }
  formError.value = validateForm()
  if (formError.value) return
  const moTypeNo = Number(form.moTypeNo)
  const values = { moTypeNo, moTypeName: form.moTypeName.trim(), moTypeCode: form.moTypeCode.trim().toUpperCase(), description: form.description.trim() }
  const now = `${fixtureDay} 09:00:00`
  if (formMode.value === 'edit' && editingNo.value !== null) {
    const row = rows.value.find((item) => item.moTypeNo === editingNo.value)
    if (!row || row.issueState !== 0) { formError.value = '資料狀態已變更，請重新載入後再編輯。'; return }
    Object.assign(row, { ...values, moTypeNo: editingNo.value, reviser: currentUser.value, reviseDate: now, dataStamp: row.dataStamp + 1 })
    audit.value.unshift(`MOTypeNo ${row.moTypeNo} 模擬 Edit；DataStamp → ${row.dataStamp}。`)
  } else {
    const row: MOTypeRow = { ...values, issueState: 0, creator: currentUser.value, createDate: now, reviser: currentUser.value, reviseDate: now, dataStamp: 0, hasApprovalDetail: false }
    rows.value.unshift(row)
    selectedNos.value = [moTypeNo]
    focusedNo.value = moTypeNo
    stateFilter.value = 0
    audit.value.unshift(`MOTypeNo ${moTypeNo} 模擬 ${formMode.value === 'copy' ? 'Copy' : 'Add'}；新資料 IssueState=Unfrozen。`)
  }
  notice.value = `MOTypeNo ${moTypeNo} 已在瀏覽器記憶體中${formMode.value === 'edit' ? '更新' : '新增'}。`
  formSaved.value = true
  if (!visibleRows.value.some((row) => row.moTypeNo === moTypeNo)) {
    selectedNos.value = []; focusedNo.value = null; modalOpen.value = false
    notice.value = `MOTypeNo ${moTypeNo} 已儲存，但不符合目前篩選。`
    return
  }
  if (!keepOpen) { modalOpen.value = false; return }
  formMode.value = 'edit'
  editingNo.value = moTypeNo
  sourceSnapshot.value = { ...rows.value.find((row) => row.moTypeNo === moTypeNo)! }
}
function openConfirmation(action: 'delete' | 'approve'): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || confirmAction.value) return
  const targets = actionTargets()
  if (!targets.length) { notice.value = '請先選取要刪除的資料。'; return }
  confirmTargets.value = targets.map((row) => ({ ...row }))
  confirmAction.value = action
}
function runConfirmation(): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || !confirmAction.value) return
  const action = confirmAction.value
  const snapshots = confirmTargets.value
  const current = actionTargets()
  const same = snapshots.length === current.length && snapshots.every((snapshot) => current.some((row) => row.moTypeNo === snapshot.moTypeNo && row.issueState === snapshot.issueState && row.dataStamp === snapshot.dataStamp))
  confirmAction.value = null
  confirmTargets.value = []
  if (!same || !snapshots.length) { notice.value = '選取資料或版本已變更，請重新選取。'; return }
  const targets = snapshots.map((snapshot) => rows.value.find((row) => row.moTypeNo === snapshot.moTypeNo)!)
  if (action === 'approve') { approveTargets(targets); return }
  deleteTargets(targets)
}
function deleteTargets(targets: MOTypeRow[]): void {
  let changed = false
  let stopped = false
  for (const row of targets) {
    if (row.issueState === 0 || row.issueState === -1) {
      rows.value = rows.value.filter((item) => item.moTypeNo !== row.moTypeNo)
      audit.value.unshift(`MOTypeNo ${row.moTypeNo} 模擬實體刪除。`)
      changed = true
    } else if (row.issueState === 2) {
      row.issueState = -1
      row.dataStamp += 1
      row.reviser = currentUser.value
      row.reviseDate = `${fixtureDay} 09:05:00`
      audit.value.unshift(`MOTypeNo ${row.moTypeNo} 模擬退役為 Unused；DataStamp → ${row.dataStamp}。`)
      changed = true
    } else {
      notice.value = `MOTypeNo ${row.moTypeNo} 為 Pending，來源流程不允許刪除；逐筆處理已停止。`
      stopped = true
      break
    }
  }
  selectedNos.value = []
  focusedNo.value = null
  if (changed && !stopped) notice.value = `完成 ${targets.length} 筆合成刪除操作。`
}
function approveTargets(targets: MOTypeRow[]): void {
  let changed = false
  let stopped = false
  for (const row of targets) {
    if (row.issueState !== 0) { notice.value = `MOTypeNo ${row.moTypeNo} 不是 Unfrozen；來源流程逐筆停止。`; stopped = true; break }
    row.issueState = row.hasApprovalDetail ? 1 : 2
    row.dataStamp += 1
    row.reviser = currentUser.value
    row.reviseDate = `${fixtureDay} 09:10:00`
    audit.value.unshift(row.hasApprovalDetail ? `MOTypeNo ${row.moTypeNo} 有合成 Issue Job/Detail；模擬改為 Pending。` : `MOTypeNo ${row.moTypeNo} 無合成 Issue Job/Detail；模擬直接啟用。`)
    changed = true
  }
  selectedNos.value = []
  focusedNo.value = null
  if (changed && !stopped) notice.value = '簽核預期狀態已在合成 DEV 資料中更新。'
}
</script>

<template>
  <div class="motype-basis-page">
    <div v-if="!usesDevelopmentPreview" class="preview-off">此模組只提供 DEV 假資料預覽。</div>
    <template v-else>
      <div :inert="modalOpen || confirmAction !== null">
      <header class="page-head">
        <div><div class="eyebrow">SYS · SS307 · MO TYPE BASIS</div><h1>工單類別設定</h1><p>維護工單類別名稱與代碼；MOTypeCode 可被 Serial Rule 的 MTC 欄位引用。</p></div>
        <div class="head-actions"><span class="dev-badge">DEV 假資料</span><button class="btn ghost" @click="emit('close')">返回</button></div>
      </header>
      <div class="notice"><span class="notice-dot"></span>{{ notice }}</div>
      <section class="state-strip" aria-label="IssueState 篩選">
        <button v-for="state in stateOptions" :key="state.value" class="state-chip" :class="{ active: stateFilter === state.value }" @click="stateFilter = state.value; selectedNos = []; focusedNo = null">
          <span>{{ state.label }}</span><b>{{ stateCounts[state.value] }}</b>
        </button>
      </section>
      <section class="toolbar">
        <label class="search-box"><span>⌕</span><input v-model="searchText" type="search" placeholder="搜尋 MOTypeNo" @input="selectedNos = []; focusedNo = null" /></label>
        <div class="toolbar-actions">
          <button class="btn primary" @click="openForm('add')">＋ 新增</button>
          <button class="btn" :disabled="!focusedRow || focusedRow.issueState !== 0" @click="openForm('edit', focusedRow)">編輯</button>
          <button class="btn" :disabled="!focusedRow" @click="openForm('copy', focusedRow)">複製</button>
          <button class="btn" :disabled="!actionTargets().length" @click="openConfirmation('delete')">刪除<span v-if="selectedRows.length" class="action-count">{{ selectedRows.length }}</span></button>
          <button class="btn approve" :disabled="!actionTargets().length" @click="openConfirmation('approve')">核准<span v-if="selectedRows.length" class="action-count">{{ selectedRows.length }}</span></button>
        </div>
      </section>
      <div class="table-wrap">
        <table>
          <thead><tr><th class="check-col"><input type="checkbox" aria-label="全選目前清單" :checked="visibleRows.length > 0 && visibleRows.every((row) => selectedNos.includes(row.moTypeNo))" @change="selectAllVisible" /></th><th>MOType No</th><th>MOType Name</th><th>MOType Code</th><th>Description</th><th>Creator / Create Date</th><th>Reviser / Revise Date</th></tr></thead>
          <tbody>
            <tr v-for="row in visibleRows" :key="row.moTypeNo" :class="{ focused: focusedNo === row.moTypeNo }" @click="selectRow(row)">
              <td class="check-col" @click.stop><input type="checkbox" :aria-label="`選取 ${row.moTypeNo}`" :checked="selectedNos.includes(row.moTypeNo)" @change="toggleSelection(row.moTypeNo, $event)" /></td>
              <td class="mono strong">{{ row.moTypeNo }}</td><td>{{ row.moTypeName }}</td><td><span class="code-tag">{{ row.moTypeCode || '—' }}</span></td><td class="description">{{ row.description || '—' }}</td><td>{{ row.creator }}<small>{{ row.createDate }}</small></td><td>{{ row.reviser }}<small>{{ row.reviseDate }}</small></td>
            </tr>
            <tr v-if="!visibleRows.length"><td colspan="7" class="empty">此狀態沒有符合 MOTypeNo 的資料。</td></tr>
          </tbody>
        </table>
      </div>
      <footer class="table-foot"><span>顯示 {{ visibleRows.length }} 筆合成資料</span><span>選取 {{ selectedNos.length }} 筆</span><span>IssueState / DataStamp 僅供 DEV 模擬</span></footer>
      <section class="lower-grid">
        <article class="info-card"><div class="card-title"><div><span class="eyebrow">RUNTIME BEHAVIOR</span><h2>工單類別代碼用途</h2></div><span class="mini-icon">↳</span></div><div class="behavior-row"><span class="step-no">01</span><p><b>工單編號規則</b><br />來源 `clsSYSEng` 在 Serial Rule `SourceType=MTC` 時，以 MONo 回查 MOTypeNo，再讀取此表的 MOTypeCode。</p></div><div class="behavior-row"><span class="step-no">02</span><p><b>片段取碼</b><br />序號規則可取 MOTypeCode 全碼或按 SearchStart／SerialLength 擷取片段。</p></div><div class="inline-caution">此頁只模擬主檔 CRUD／狀態。正式 Issue callback 的 SQL table 名稱與主表不一致，需在 API handoff 依規格修正。</div></article>
        <article class="info-card audit-card"><div class="card-title"><div><span class="eyebrow">DEV ACTIVITY</span><h2>本頁操作記錄</h2></div><span class="mini-icon">◷</span></div><div v-for="(item, index) in audit.slice(0, 6)" :key="`${item}-${index}`" class="audit-row"><span class="audit-dot"></span><span>{{ item }}</span></div></article>
      </section>
      </div>
      <div v-if="modalOpen" class="modal-backdrop" @click.self="modalOpen = false">
        <section class="form-modal" role="dialog" aria-modal="true" aria-labelledby="motype-form-title">
          <header class="modal-head"><div><span class="eyebrow">{{ formMode === 'edit' ? 'EDIT MO TYPE' : formMode === 'copy' ? 'COPY MO TYPE' : 'NEW MO TYPE' }}</span><h2 id="motype-form-title">{{ formMode === 'edit' ? '編輯工單類別' : formMode === 'copy' ? '複製工單類別' : '新增工單類別' }}</h2></div><button class="close-btn" aria-label="關閉" @click="modalOpen = false">×</button></header>
          <div class="form-body">
            <div v-if="formSaved" class="saved-note">已保存到 DEV 記憶體；可繼續修改同一筆資料。</div>
            <div class="form-grid">
              <label>MOTypeNo <i>*</i><input v-model.number="form.moTypeNo" type="number" step="1" :readonly="formMode === 'edit'" placeholder="0–99" /></label>
              <label>MOTypeName <i>*</i><input v-model="form.moTypeName" placeholder="工單類別名稱" /></label>
              <label>MOTypeCode<input v-model="form.moTypeCode" @blur="form.moTypeCode = form.moTypeCode.trim().toUpperCase()" placeholder="可供 MTC Serial Rule 使用" /></label>
              <label class="description-field">Description<textarea v-model="form.description" rows="3" placeholder="描述此工單類別" /></label>
            </div>
            <p v-if="formError" class="form-error">{{ formError }}</p>
            <p class="source-note">MOTypeNo 依 Form 驗證為 0–99 整數；名稱與代碼長度以來源 DDL 為限。全部操作只修改瀏覽器假資料。</p>
          </div>
          <footer class="modal-actions"><button class="btn ghost" @click="modalOpen = false">取消</button><button class="btn" @click="saveForm(true)">Apply</button><button class="btn primary" @click="saveForm(false)">Confirm</button></footer>
        </section>
      </div>
      <div v-if="confirmAction" class="modal-backdrop">
        <section class="form-modal" role="dialog" aria-modal="true" :aria-label="confirmAction === 'delete' ? '確認刪除或退役' : '確認核准'">
          <header class="modal-head"><h2>{{ confirmAction === 'delete' ? '確認刪除／退役' : '確認核准' }}</h2></header>
          <div class="form-body"><p>將依序處理下列合成資料，遇不允許的狀態即停止。</p><ul><li v-for="row in confirmTargets" :key="row.moTypeNo">{{ row.moTypeNo }} · {{ row.moTypeName }} · {{ stateLabel(row.issueState) }}</li></ul></div>
          <footer class="modal-actions"><button class="btn ghost" @click="confirmAction = null; confirmTargets = []">取消</button><button class="btn primary" @click="runConfirmation">確認</button></footer>
        </section>
      </div>
    </template>
  </div>
</template>

<style scoped>
.motype-basis-page{--ink:#172b46;--muted:#72839a;--line:#e3eaf2;color:var(--ink);height:100%;min-height:0;overflow:auto;background:#f8fafd;padding:24px 28px 30px;font-family:Inter,"Segoe UI",sans-serif}.preview-off{margin:28px auto;max-width:520px;padding:24px;border:1px solid var(--line);border-radius:12px;background:#fff;text-align:center;color:var(--muted)}.page-head{display:flex;align-items:flex-start;justify-content:space-between;gap:20px;margin:0 auto 18px;max-width:1500px}.eyebrow{font-size:10px;letter-spacing:.13em;font-weight:800;color:#7390b2}.page-head h1{font-size:26px;line-height:1.2;margin:5px 0 6px;letter-spacing:-.03em}.page-head p{margin:0;color:var(--muted);font-size:13px}.head-actions,.toolbar-actions{display:flex;align-items:center;gap:8px}.dev-badge{font-size:11px;padding:7px 10px;background:#eaf5ff;color:#1e68bd;border:1px solid #cee4fa;border-radius:20px;font-weight:700}.btn{border:1px solid #d7e0eb;border-radius:7px;background:#fff;color:#334963;font-size:12px;font-weight:650;padding:8px 12px;cursor:pointer;white-space:nowrap}.btn:hover:not(:disabled){border-color:#85aad4;background:#f7fbff}.btn:disabled{opacity:.45;cursor:not-allowed}.btn.primary{color:#fff;background:#2874c8;border-color:#2874c8}.btn.approve{color:#237b62;border-color:#c8e6dc;background:#f4fbf8}.btn.ghost{background:transparent}.action-count{margin-left:6px;border-radius:9px;background:#edf2f8;padding:1px 6px;font-size:10px}.notice{max-width:1500px;margin:0 auto 14px;padding:10px 13px;border:1px solid #dae7f4;background:#f1f7fd;border-radius:8px;font-size:12px;color:#496884}.notice-dot{display:inline-block;width:7px;height:7px;border-radius:50%;margin-right:8px;background:#5c9bde}.state-strip{max-width:1500px;margin:0 auto 12px;display:flex;gap:8px}.state-chip{display:flex;align-items:center;gap:10px;border:1px solid var(--line);border-radius:8px;background:#fff;padding:8px 12px;color:#64758b;font-size:12px;cursor:pointer}.state-chip b{font-size:11px;color:#8092a7;background:#f1f4f8;border-radius:12px;padding:2px 7px}.state-chip.active{color:#1f65b0;border-color:#a8c9ed;background:#f3f8fe}.state-chip.active b{color:#1d66b5;background:#deedfc}.toolbar{max-width:1500px;margin:0 auto 12px;display:flex;align-items:center;justify-content:space-between;gap:14px}.search-box{display:flex;align-items:center;gap:9px;height:34px;width:270px;padding:0 10px;border:1px solid #dce5ee;border-radius:7px;background:#fff;color:#8294a9}.search-box span{font-size:21px;line-height:1}.search-box input{width:100%;border:0;outline:0;color:var(--ink);font-size:12px}.toolbar-actions{flex-wrap:wrap}.table-wrap{max-width:1500px;margin:0 auto;overflow:auto;border:1px solid var(--line);border-radius:10px;background:#fff;box-shadow:0 3px 14px #1c41630a}table{border-collapse:collapse;width:100%;min-width:980px;font-size:11px}th{padding:11px 10px;border-bottom:1px solid var(--line);background:#f6f9fc;color:#708198;text-align:left;font-size:10px;font-weight:750;white-space:nowrap}td{padding:11px 10px;border-bottom:1px solid #edf1f5;vertical-align:top;color:#344a63}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.focused{background:#f0f7ff}.check-col{width:34px;text-align:center}.mono{font-family:ui-monospace,Consolas,monospace}.strong{font-weight:750;color:#205d9f}.code-tag{color:#325e8d;background:#edf5fc;border-radius:4px;padding:3px 7px;white-space:nowrap}.description{max-width:300px;color:#75869a;line-height:1.45}td small{display:block;margin-top:4px;color:#8998aa;font-size:10px;white-space:nowrap}.empty{text-align:center;padding:36px;color:#8a99aa}.table-foot{max-width:1500px;margin:8px auto 18px;display:flex;gap:20px;color:#8a99aa;font-size:10px}.lower-grid{max-width:1500px;margin:auto;display:grid;grid-template-columns:1fr 1fr;gap:14px}.info-card{padding:17px 19px;border:1px solid var(--line);border-radius:10px;background:#fff}.card-title{display:flex;justify-content:space-between;align-items:center;margin-bottom:13px}.card-title h2{font-size:15px;margin:4px 0 0}.mini-icon{display:grid;place-items:center;width:30px;height:30px;border-radius:8px;color:#5588bd;background:#eef5fc}.behavior-row{display:flex;gap:12px;align-items:flex-start;margin:10px 0}.step-no{display:grid;place-items:center;width:24px;height:24px;flex:none;border-radius:50%;background:#edf5fc;color:#3473b4;font-size:10px;font-weight:800}.behavior-row p{margin:1px 0 0;color:#74869b;font-size:11px;line-height:1.55}.behavior-row b{color:#354d68}.inline-caution{margin-top:12px;padding:9px 10px;border-left:3px solid #e7b65c;background:#fffaf0;color:#8a7243;font-size:10px;line-height:1.5}.audit-row{display:flex;align-items:flex-start;gap:9px;padding:8px 0;border-bottom:1px solid #f0f3f6;color:#72839a;font-size:10px;line-height:1.45}.audit-row:last-child{border-bottom:0}.audit-dot{width:6px;height:6px;flex:none;margin-top:4px;border-radius:50%;background:#72a5d9}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:#10253c73}.form-modal{width:min(620px,96vw);max-height:92vh;display:flex;flex-direction:column;overflow:hidden;border-radius:12px;background:#fff;box-shadow:0 20px 70px #081a2e45}.modal-head{display:flex;justify-content:space-between;align-items:center;padding:20px 24px 15px;border-bottom:1px solid var(--line)}.modal-head h2{font-size:19px;margin:4px 0 0}.close-btn{width:30px;height:30px;border:0;border-radius:7px;background:#f1f4f7;color:#68798e;font-size:22px;cursor:pointer}.form-body{padding:18px 24px;overflow:auto}.form-grid{display:grid;grid-template-columns:1fr 1fr;gap:14px 16px}.form-body label{display:flex;flex-direction:column;gap:6px;color:#50657d;font-size:11px;font-weight:700}.form-body label i{display:inline;color:#cf5a50;font-style:normal}.form-body input,.form-body textarea{box-sizing:border-box;width:100%;min-height:36px;border:1px solid #dce5ee;border-radius:6px;padding:8px 9px;background:#fff;color:#263e59;font:12px Inter,"Segoe UI",sans-serif;outline:none}.form-body input:focus,.form-body textarea:focus{border-color:#7eafe1;box-shadow:0 0 0 2px #dcecff}.form-body input[readonly]{background:#f3f6f9;color:#8291a2}.form-body textarea{resize:vertical}.description-field{grid-column:1 / -1}.source-note{margin:12px 0 0;color:#8b9aaa;font-size:10px;line-height:1.5}.form-error{margin:12px 0 0;padding:9px 11px;border-radius:6px;background:#fff1ef;color:#b44940;font-size:11px}.saved-note{margin:0 0 14px;padding:9px 11px;border-radius:6px;background:#eef9f4;color:#357a5a;font-size:11px}.modal-actions{display:flex;justify-content:flex-end;gap:8px;padding:13px 24px;border-top:1px solid var(--line);background:#fbfcfd}@media(max-width:900px){.motype-basis-page{padding:18px 14px}.page-head{flex-direction:column}.toolbar{align-items:flex-start;flex-direction:column}.toolbar-actions{width:100%}.lower-grid{grid-template-columns:1fr}.table-foot{flex-wrap:wrap}.search-box{width:min(270px,100%)}.form-modal{max-height:96vh}.form-grid{grid-template-columns:1fr}.description-field{grid-column:auto}}
</style>
