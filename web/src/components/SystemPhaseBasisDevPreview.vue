<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type Phase = {
  phaseNo: number
  phaseName: string
  description: string
  issueState: IssueState
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
  hasApprovalDetail: boolean
}
type PhaseForm = { phaseNo: string; phaseName: string; description: string }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const fixtureDay = '2026-12-02'
const nowLabel = () => new Date().toLocaleString('zh-TW', { hour12: false })
const currentUser = 'DEV01'
const phases = ref<Phase[]>([
  { phaseNo: 0, phaseName: '合成準備階段', description: '合成基本流程起點', issueState: 2, creator: 'DEV01', createDate: fixtureDay + ' 08:10', reviser: 'DEV02', reviseDate: fixtureDay + ' 08:40', dataStamp: 3, hasApprovalDetail: false },
  { phaseNo: 1, phaseName: '合成製程階段', description: '正式流程階段範例', issueState: 0, creator: 'DEV01', createDate: fixtureDay + ' 08:25', reviser: 'DEV01', reviseDate: fixtureDay + ' 08:25', dataStamp: 1, hasApprovalDetail: false },
  { phaseNo: 2, phaseName: '合成品質確認', description: '簽核路徑示意', issueState: 0, creator: 'DEV02', createDate: fixtureDay + ' 08:30', reviser: 'DEV02', reviseDate: fixtureDay + ' 08:30', dataStamp: 2, hasApprovalDetail: true },
  { phaseNo: 3, phaseName: '合成待簽核階段', description: '合成 Pending 狀態', issueState: 1, creator: 'DEV03', createDate: fixtureDay + ' 08:45', reviser: 'DEV03', reviseDate: fixtureDay + ' 08:50', dataStamp: 2, hasApprovalDetail: true },
  { phaseNo: 4, phaseName: '合成未使用階段', description: '合成 Unused 狀態', issueState: -1, creator: 'DEV02', createDate: fixtureDay + ' 07:55', reviser: 'DEV02', reviseDate: fixtureDay + ' 08:00', dataStamp: 2, hasApprovalDetail: false },
])

const stateOptions: Array<{ value: IssueState; label: string }> = [
  { value: 0, label: 'Unfrozen' }, { value: 1, label: 'Pending' }, { value: 2, label: 'Active' }, { value: -1, label: 'Unused' },
]
const stateNames: Record<IssueState, string> = { 0: 'Unfrozen', 1: 'Pending', 2: 'Active', '-1': 'Unused' }
const searchPhaseNo = ref('')
const stateFilter = ref<IssueState>(0)
const selectedPhaseNos = ref<number[]>([1])
const focusedPhaseNo = ref<number | null>(1)
const notice = ref('合成 DEV 假資料；所有查詢、CRUD 與簽核狀態都只在本頁記憶體模擬。')
const audit = ref<string[]>(['DEV fixture 載入；未呼叫 Service、資料庫或 Issue Management。'])

const visiblePhases = computed(() => phases.value.filter((phase) => phase.issueState === stateFilter.value && String(phase.phaseNo).includes(searchPhaseNo.value.trim())))
const selectedPhases = computed(() => visiblePhases.value.filter((phase) => selectedPhaseNos.value.includes(phase.phaseNo)))
const focusedPhase = computed(() => selectedPhases.value.length === 1 ? selectedPhases.value[0] : undefined)
const stateCounts = computed(() => Object.fromEntries(stateOptions.map((state) => [state.value, phases.value.filter((phase) => phase.issueState === state.value).length])) as Record<IssueState, number>)

const modalOpen = ref(false)
const formMode = ref<'add' | 'edit' | 'copy'>('add')
const editingPhaseNo = ref<number | null>(null)
const sourceSnapshot = ref('')
const confirmAction = ref<'delete' | 'approve' | null>(null)
const confirmTargets = ref<Phase[]>([])
const formError = ref('')
const applySaved = ref(false)
const form = reactive<PhaseForm>({ phaseNo: '', phaseName: '', description: '' })
const seededPhases = phases.value.map((phase) => ({ ...phase }))

watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  phases.value = seededPhases.map((phase) => ({ ...phase }))
  searchPhaseNo.value = ''
  stateFilter.value = 0
  selectedPhaseNos.value = [1]
  focusedPhaseNo.value = 1
  modalOpen.value = false
  formMode.value = 'add'
  editingPhaseNo.value = null
  sourceSnapshot.value = ''
  confirmAction.value = null
  confirmTargets.value = []
  formError.value = ''
  applySaved.value = false
  Object.assign(form, { phaseNo: '', phaseName: '', description: '' })
  notice.value = '合成 DEV 假資料；所有查詢、CRUD 與簽核狀態都只在本頁記憶體模擬。'
  audit.value = ['DEV fixture 載入；未呼叫 Service、資料庫或 Issue Management。']
}, { flush: 'sync' })

watch(visiblePhases, (visible) => {
  const valid = new Set(visible.map((phase) => phase.phaseNo))
  selectedPhaseNos.value = selectedPhaseNos.value.filter((no) => valid.has(no))
  focusedPhaseNo.value = selectedPhaseNos.value.length === 1 ? selectedPhaseNos.value[0]! : null
}, { flush: 'sync' })

function stateLabel(state: IssueState): string { return stateNames[state] }
function selectPhase(row: Phase): void {
  if (modalOpen.value || confirmAction.value) return
  selectedPhaseNos.value = [row.phaseNo]
  focusedPhaseNo.value = row.phaseNo
}

function toggleSelection(phaseNo: number, event: Event): void {
  if (modalOpen.value || confirmAction.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedPhaseNos.value = target.checked ? [...new Set([...selectedPhaseNos.value, phaseNo])] : selectedPhaseNos.value.filter((no) => no !== phaseNo)
  focusedPhaseNo.value = selectedPhaseNos.value.length === 1 ? selectedPhaseNos.value[0]! : null
}

function selectAllVisible(event: Event): void {
  if (modalOpen.value || confirmAction.value) return
  const target = event.target
  if (target instanceof HTMLInputElement) {
    selectedPhaseNos.value = target.checked ? visiblePhases.value.map((phase) => phase.phaseNo) : []
    focusedPhaseNo.value = selectedPhaseNos.value.length === 1 ? selectedPhaseNos.value[0]! : null
  }
}

function openForm(mode: 'add' | 'edit' | 'copy', phase?: Phase): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || confirmAction.value) return
  if (mode !== 'add' && (!phase || selectedPhases.value.length !== 1 || focusedPhase.value?.phaseNo !== phase.phaseNo)) return
  if (mode === 'edit' && (!phase || phase.issueState !== 0)) { notice.value = '只有 Unfrozen 階段可以修改。'; return }
  formMode.value = mode
  editingPhaseNo.value = mode !== 'add' && phase ? phase.phaseNo : null
  sourceSnapshot.value = phase && mode !== 'add' ? JSON.stringify(phase) : ''
  applySaved.value = false
  formError.value = ''
  form.phaseNo = phase && mode !== 'add' ? String(phase.phaseNo) : '0'
  form.phaseName = phase && mode !== 'add' ? phase.phaseName : ''
  form.description = phase && mode !== 'add' ? phase.description : ''
  modalOpen.value = true
}

function savePhase(keepOpen: boolean): void {
  if (!usesDevelopmentPreview.value || !modalOpen.value || confirmAction.value) return
  if (formMode.value !== 'add') {
    const source = focusedPhase.value
    if (!source || source.phaseNo !== editingPhaseNo.value || JSON.stringify(source) !== sourceSnapshot.value) {
      modalOpen.value = false; notice.value = '來源階段或選取已變更，請重新選取。'; return
    }
  }
  const rawNo = String(form.phaseNo).trim()
  if (!rawNo) { formError.value = 'PhaseNo 必填。'; return }
  if (!/^\d+$/.test(rawNo)) { formError.value = 'PhaseNo 必須是非負整數。'; return }
  const phaseNo = Number(rawNo)
  if (!Number.isInteger(phaseNo) || phaseNo < 0 || phaseNo > 99) { formError.value = 'PhaseNo 必須介於 0–99。'; return }
  if (phaseNo === 99) { formError.value = 'PhaseNo 99 是保留值，不能新增。'; return }
  if (!form.phaseName.trim()) { formError.value = 'PhaseName 必填。'; return }
  if (formMode.value !== 'edit' && phases.value.some((phase) => phase.phaseNo === phaseNo)) { formError.value = 'PhaseNo 已存在；資料庫會拒絕重複識別碼。'; return }
  const stamp = nowLabel()
  if (formMode.value === 'edit') {
    const target = phases.value.find((phase) => phase.phaseNo === editingPhaseNo.value)
    if (!target || target.issueState !== 0) { formError.value = '階段已不存在或狀態不再是 Unfrozen。'; return }
    target.phaseName = form.phaseName.trim()
    target.description = form.description.trim()
    target.reviser = currentUser
    target.reviseDate = stamp
    target.dataStamp += 1
    sourceSnapshot.value = JSON.stringify(target)
    focusedPhaseNo.value = target.phaseNo
    audit.value.unshift('修改 PhaseNo ' + target.phaseNo + '；DataStamp=' + target.dataStamp + '。')
  } else {
    phases.value.unshift({ phaseNo, phaseName: form.phaseName.trim(), description: form.description.trim(), issueState: 0, creator: currentUser, createDate: stamp, reviser: currentUser, reviseDate: stamp, dataStamp: 0, hasApprovalDetail: false })
    focusedPhaseNo.value = phaseNo
    selectedPhaseNos.value = [phaseNo]
    audit.value.unshift((formMode.value === 'copy' ? '複製' : '新增') + ' PhaseNo ' + phaseNo + '；建立 Unfrozen fixture。')
  }
  notice.value = '主檔變更只在本機 DEV fixture 模擬；沒有寫入 Service 或資料庫。'
  formError.value = ''
  if (!visiblePhases.value.some((row) => row.phaseNo === phaseNo)) {
    selectedPhaseNos.value = []; focusedPhaseNo.value = null; modalOpen.value = false; notice.value = '已儲存；階段不符合目前篩選。'; return
  }
  if (keepOpen && formMode.value !== 'edit') {
    const saved = visiblePhases.value.find((row) => row.phaseNo === phaseNo)
    if (!saved) { selectedPhaseNos.value = []; focusedPhaseNo.value = null; modalOpen.value = false; notice.value = '已儲存；新階段不符合目前篩選。'; return }
    formMode.value = 'edit'; editingPhaseNo.value = phaseNo; sourceSnapshot.value = JSON.stringify(saved)
  }
  if (keepOpen && formMode.value === 'edit' && !visiblePhases.value.some((row) => row.phaseNo === phaseNo)) {
    selectedPhaseNos.value = []; focusedPhaseNo.value = null; modalOpen.value = false; notice.value = '已儲存；階段不符合目前篩選。'; return
  }
  applySaved.value = keepOpen
  if (!keepOpen) modalOpen.value = false
}

function requestConfirmation(action: 'delete' | 'approve'): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || confirmAction.value || !selectedPhases.value.length) return
  confirmTargets.value = selectedPhases.value.map((phase) => ({ ...phase }))
  confirmAction.value = action
}

function runConfirmation(): void {
  if (!usesDevelopmentPreview.value || !confirmAction.value || modalOpen.value) return
  const action = confirmAction.value
  const targets = confirmTargets.value
  const same = targets.length === selectedPhases.value.length && targets.every((snapshot) => selectedPhases.value.some((row) => JSON.stringify(row) === JSON.stringify(snapshot)))
  confirmAction.value = null; confirmTargets.value = []
  if (!same) { notice.value = '選取或階段資料已變更，請重新確認。'; return }
  if (action === 'delete') deleteSelected(targets)
  else approveSelected(targets)
}

function deleteSelected(targets: Phase[]): void {
  let stoppedReason = ''
  for (const snapshot of targets) {
    const phase = phases.value.find((row) => row.phaseNo === snapshot.phaseNo)
    if (!phase) { stoppedReason = '階段已不存在；已停止後續處理。'; break }
    if (phase.issueState === 0 || phase.issueState === -1) {
      phases.value = phases.value.filter((row) => row.phaseNo !== phase.phaseNo)
      audit.value.unshift('實體刪除 PhaseNo ' + phase.phaseNo + '；舊 Core 未將 DataStamp 帶入硬刪條件。')
    } else if (phase.issueState === 2) {
      phase.issueState = -1
      phase.reviser = currentUser
      phase.reviseDate = nowLabel()
      phase.dataStamp += 1
      audit.value.unshift('Active 階段 ' + phase.phaseNo + ' 退役為 Unused；DataStamp=' + phase.dataStamp + '。')
    } else {
      stoppedReason = 'Pending 階段不可刪除；舊畫面遇到此狀態會停止後續逐筆處理。'
      break
    }
  }
  selectedPhaseNos.value = []
  focusedPhaseNo.value = null
  notice.value = stoppedReason || '批次刪除已在本機逐筆模擬；先前成功列不會回滾。'
}

function approveSelected(targets: Phase[]): void {
  let stoppedReason = ''
  for (const snapshot of targets) {
    const phase = phases.value.find((row) => row.phaseNo === snapshot.phaseNo)
    if (!phase) { stoppedReason = '階段已不存在；已停止後續處理。'; break }
    if (phase.issueState !== 0) { stoppedReason = '只有 Unfrozen 階段可以核准；已停止後續逐筆處理。'; break }
    phase.reviser = currentUser
    phase.reviseDate = nowLabel()
    phase.dataStamp += 1
    if (phase.hasApprovalDetail) {
      phase.issueState = 1
      audit.value.unshift('PhaseNo ' + phase.phaseNo + ' 送交 PHASE BASIS 簽核；DEV 模擬 Pending。')
    } else {
      phase.issueState = 2
      audit.value.unshift('PhaseNo ' + phase.phaseNo + ' 沒有簽核工作明細；DEV 模擬直接 Active。')
    }
  }
  selectedPhaseNos.value = []
  focusedPhaseNo.value = null
  notice.value = stoppedReason || '舊 Service 依 PHASE BASIS Job／Detail 決定直接 Active 或進入 Pending；DEV 僅模擬狀態，不建立簽核單或寄信。'
}
</script>

<template>
  <main class="phase-page">
    <template v-if="usesDevelopmentPreview">
    <div :inert="modalOpen || confirmAction !== null">
    <header class="phase-header">
      <div><div class="phase-eyebrow">SYS SS301 · PHASE BASIS</div><h1>階段設定</h1><p>維護製程階段代碼、名稱與說明；階段碼 99 保留。</p></div>
      <div class="phase-header-actions"><span class="phase-dev-badge">DEV 假資料</span><button class="phase-button secondary" type="button" @click="emit('close')">返回</button></div>
    </header>

    <section class="phase-notice" aria-live="polite"><strong>DEV 模擬</strong><span>{{ notice }}</span></section>

    <section class="phase-summary">
      <button v-for="state in stateOptions" :key="state.value" type="button" class="phase-state-card" :class="{ active: stateFilter === state.value }" @click="stateFilter = state.value; selectedPhaseNos = []">
        <span>{{ state.label }}</span><strong>{{ stateCounts[state.value] }}</strong>
      </button>
    </section>

    <section class="phase-card">
      <div class="phase-toolbar-row">
        <label class="phase-search">PhaseNo<input v-model="searchPhaseNo" placeholder="輸入階段碼" /></label>
        <span class="phase-count">{{ visiblePhases.length }} 筆階段</span>
        <div class="phase-toolbar">
          <button class="phase-button primary" type="button" @click="openForm('add')">新增</button>
          <button class="phase-button secondary" type="button" :disabled="!focusedPhase || focusedPhase.issueState !== 0" @click="openForm('edit', focusedPhase)">修改</button>
          <button class="phase-button secondary" type="button" :disabled="!focusedPhase" @click="openForm('copy', focusedPhase)">複製</button>
          <button class="phase-button secondary" type="button" :disabled="!selectedPhases.length" @click="requestConfirmation('approve')">核准</button>
          <button class="phase-button danger" type="button" :disabled="!selectedPhases.length" @click="requestConfirmation('delete')">刪除／退役</button>
        </div>
      </div>
      <div class="phase-table-wrap">
        <table>
          <thead><tr><th class="phase-check-col"><input type="checkbox" :checked="visiblePhases.length > 0 && visiblePhases.every((row) => selectedPhaseNos.includes(row.phaseNo))" aria-label="選取目前清單" @change="selectAllVisible" /></th><th>PhaseNo</th><th>PhaseName</th><th>Description</th><th>Creator / CreateDate</th><th>Reviser / ReviseDate</th><th>狀態</th></tr></thead>
          <tbody>
            <tr v-for="row in visiblePhases" :key="row.phaseNo" :class="{ focused: focusedPhaseNo === row.phaseNo }" @click="selectPhase(row)">
              <td><input type="checkbox" :checked="selectedPhaseNos.includes(row.phaseNo)" :aria-label="'選取階段 ' + row.phaseNo" @click.stop @change="toggleSelection(row.phaseNo, $event)" /></td>
              <td class="phase-number">{{ row.phaseNo }}</td><td class="phase-name">{{ row.phaseName }}</td><td>{{ row.description || '—' }}</td>
              <td>{{ row.creator }}<small>{{ row.createDate }}</small></td><td>{{ row.reviser }}<small>{{ row.reviseDate }}</small></td>
              <td><span class="phase-status" :class="'state-' + row.issueState">{{ stateLabel(row.issueState) }}</span></td>
            </tr>
            <tr v-if="!visiblePhases.length"><td colspan="7" class="phase-empty">沒有符合條件的合成資料。</td></tr>
          </tbody>
        </table>
      </div>
      <p class="phase-help">DataStamp 在 DEV 列中顯示為 {{ focusedPhase?.dataStamp ?? '—' }}；舊畫面將 DataStamp 與狀態欄隱藏。</p>
    </section>

    <section class="phase-card phase-audit"><div><h2>本機操作紀錄</h2><p>僅為 DEV fixture，不是 MES 稽核紀錄。</p></div><ol><li v-for="(entry, index) in audit.slice(0, 8)" :key="index">{{ entry }}</li></ol></section>
    </div>

    <div v-if="modalOpen" class="phase-modal-backdrop" @click.self="modalOpen = false">
      <section class="phase-modal" role="dialog" aria-modal="true" aria-label="階段資料">
        <div class="phase-modal-heading"><div><h2>{{ formMode === 'edit' ? '修改階段' : formMode === 'copy' ? '複製階段' : '新增階段' }}</h2><p>{{ formMode === 'edit' ? '僅 Unfrozen 可修改；階段碼唯讀。' : 'PhaseNo 99 為保留代碼。' }}</p></div><button class="phase-icon-button" type="button" aria-label="關閉" @click="modalOpen = false">×</button></div>
        <label>PhaseNo<input v-model="form.phaseNo" type="number" min="0" max="99" step="1" :disabled="formMode === 'edit'" /></label>
        <label>PhaseName<input v-model="form.phaseName" /></label>
        <label>Description<textarea v-model="form.description" rows="3" /></label>
        <p v-if="formError" class="phase-error">{{ formError }}</p>
        <p class="phase-help">Core 新增未明確寫入 DataStamp；此 fixture 用 0 顯示假設，家用端需由同版 metadata 確認 default。</p>
        <div class="phase-modal-actions"><button class="phase-button secondary" type="button" @click="modalOpen = false">取消</button><button class="phase-button secondary" type="button" @click="savePhase(true)">Apply{{ applySaved ? '（可繼續）' : '' }}</button><button class="phase-button primary" type="button" @click="savePhase(false)">Confirm</button></div>
      </section>
    </div>
    <div v-if="confirmAction" class="phase-modal-backdrop">
      <section class="phase-modal" role="dialog" aria-modal="true" :aria-label="confirmAction === 'delete' ? '確認刪除或退役' : '確認核准'">
        <h2>{{ confirmAction === 'delete' ? '確認刪除／退役' : '確認核准' }}</h2>
        <p>僅作用於以下可見的已選階段，逐筆處理並於錯誤時停止：</p>
        <ul><li v-for="target in confirmTargets" :key="target.phaseNo">{{ target.phaseNo }} · {{ target.phaseName }} · {{ stateLabel(target.issueState) }}</li></ul>
        <div class="phase-modal-actions"><button class="phase-button secondary" type="button" @click="confirmAction = null; confirmTargets = []">取消</button><button class="phase-button primary" type="button" @click="runConfirmation">確認</button></div>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </main>
</template>

<style scoped>
.phase-page{height:100%;min-height:0;overflow:auto;padding:24px clamp(16px,2.2vw,34px) 36px;background:#f3f6fa;color:#172b43;font-family:Inter,"Segoe UI",sans-serif}.phase-header,.phase-header-actions,.phase-toolbar-row,.phase-toolbar,.phase-modal-heading,.phase-modal-actions{display:flex;align-items:center;justify-content:space-between;gap:12px}.phase-header{max-width:1420px;margin:0 auto 18px}.phase-eyebrow{font-size:11px;font-weight:800;letter-spacing:.13em;color:#5b6e84}.phase-header h1{margin:6px 0;font-size:25px}.phase-header p,.phase-audit p,.phase-modal-heading p{margin:0;color:#61738a;font-size:13px}.phase-header-actions{flex-shrink:0}.phase-dev-badge{padding:7px 10px;border:1px solid #c8d8ef;border-radius:999px;background:#edf5ff;color:#245b9a;font-size:12px;font-weight:800;white-space:nowrap}.phase-notice{max-width:1420px;margin:0 auto 14px;display:flex;gap:10px;align-items:flex-start;padding:11px 14px;border:1px solid #d9e5f4;border-radius:9px;background:#eef5fd;color:#3d5878;font-size:13px}.phase-notice strong{color:#245b9a;white-space:nowrap}.phase-summary{max-width:1420px;margin:0 auto 14px;display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:10px}.phase-state-card{display:flex;align-items:center;justify-content:space-between;min-height:58px;padding:10px 14px;border:1px solid #dce4ed;border-radius:9px;background:#fff;color:#52677e;cursor:pointer}.phase-state-card.active{border-color:#8bb3e2;background:#edf5ff;color:#225b9c}.phase-state-card span{font-size:12px;font-weight:700}.phase-state-card strong{font-size:21px}.phase-card{max-width:1420px;margin:0 auto 16px;padding:17px 18px;border:1px solid #dce4ed;border-radius:12px;background:#fff;box-shadow:0 2px 8px #17375e0a}.phase-toolbar-row{align-items:flex-end;margin-bottom:13px;flex-wrap:wrap}.phase-search{display:flex;flex-direction:column;gap:6px;min-width:180px;color:#52667d;font-size:12px;font-weight:700}.phase-search input,.phase-modal input,.phase-modal textarea{min-height:36px;padding:7px 9px;border:1px solid #ccd7e3;border-radius:6px;background:#fff;color:#20374f;font:inherit}.phase-search input:focus,.phase-modal input:focus,.phase-modal textarea:focus{outline:2px solid #96bce9;outline-offset:1px}.phase-count{margin:0 auto 9px 3px;color:#667b92;font-size:12px}.phase-toolbar{justify-content:flex-end;flex-wrap:wrap}.phase-button{min-height:34px;padding:7px 12px;border:1px solid transparent;border-radius:6px;font-size:12px;font-weight:750;cursor:pointer;white-space:nowrap}.phase-button:disabled{opacity:.45;cursor:not-allowed}.phase-button.primary{background:#215da5;color:#fff}.phase-button.secondary{border-color:#cdd8e4;background:#fff;color:#334c66}.phase-button.danger{border-color:#e1c2c0;background:#fff8f7;color:#a53c35}.phase-table-wrap{width:100%;overflow:auto;border:1px solid #e1e7ee;border-radius:8px}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{padding:10px 11px;border-bottom:1px solid #e8edf2;text-align:left}th{background:#f5f8fb;color:#52677e;font-size:11px;font-weight:800}tbody tr{cursor:pointer}tbody tr:hover{background:#f6faff}tbody tr.focused{background:#edf5ff}.phase-check-col{width:36px}input[type=checkbox]{width:15px;height:15px;accent-color:#2767ae;vertical-align:middle}.phase-number{font-weight:800;color:#284f7c;text-align:right}.phase-name{font-weight:700;color:#223d5a}td small{display:block;margin-top:3px;color:#718198;font-size:10px}.phase-status{display:inline-block;padding:4px 8px;border-radius:999px;background:#edf1f5;color:#506174;font-size:10px;font-weight:800}.phase-status.state-0{background:#eaf3ff;color:#255e9d}.phase-status.state-1{background:#fff5df;color:#926310}.phase-status.state-2{background:#e7f5ed;color:#287445}.phase-status.state--1{background:#f0eef3;color:#6f637b}.phase-empty{text-align:center;color:#77879a;padding:28px}.phase-help{margin:10px 0 0;color:#74849a;font-size:11px;line-height:1.6}.phase-audit h2{margin:0 0 4px;font-size:16px}.phase-audit ol{display:grid;gap:6px;margin:13px 0 0;padding-left:20px;color:#5d7187;font-size:11px}.phase-modal-backdrop{position:fixed;z-index:1000;inset:0;display:grid;place-items:center;padding:20px;background:#15283f88}.phase-modal{width:min(530px,100%);max-height:90vh;overflow:auto;padding:22px;border:1px solid #d4dfea;border-radius:12px;background:#fff;box-shadow:0 22px 70px #10243b44}.phase-modal-heading{margin-bottom:18px}.phase-modal h2{margin:0 0 4px;font-size:17px}.phase-icon-button{width:32px;height:32px;border:0;border-radius:50%;background:#eff3f7;color:#52667e;font-size:22px;cursor:pointer}.phase-modal>label{display:flex;flex-direction:column;gap:6px;margin:0 0 14px;color:#52667d;font-size:12px;font-weight:700}.phase-modal-actions{justify-content:flex-end;margin-top:20px;padding-top:14px;border-top:1px solid #e7edf3}.phase-error{margin:10px 0;color:#ac352f;font-size:12px}@media(max-width:760px){.phase-page{padding:16px 11px 28px}.phase-header{align-items:flex-start}.phase-header h1{font-size:21px}.phase-header-actions{align-items:flex-end;flex-direction:column}.phase-summary{grid-template-columns:repeat(2,minmax(0,1fr))}.phase-toolbar-row{align-items:flex-start;flex-direction:column}.phase-count{margin:0}.phase-toolbar{justify-content:flex-start}.phase-card{padding:13px}.phase-modal{padding:17px}}
</style>
