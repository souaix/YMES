<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'

type RuleType = 0 | 1
type SourceMode = 'general' | 'script'
type FormMode = 'add' | 'edit' | 'copy' | ''

interface FtCondition {
  defRuleId: string
  refRuleId: string
  alertDbType: number
  itemNo: number
  condValue: string
}

interface FtDefaultRuleBasis {
  defRuleId: string
  refRuleId: string
  alertDbType: number
  ruleType: RuleType
  name: string
  dataValue: string
  ruleReplaceString: string
}

interface FtRuleRow {
  ruleNo: string
  ruleName: string
  ruleScript: string
  description: string
  creator: string
  createDate: string
  holdDispGroup: string
  sendMail: 0 | 1
  ruleType: RuleType
  sourceMode: SourceMode
  conditions: FtCondition[]
  dataStamp: number
  reviser: string
  reviseDate: string
}

interface FtRuleDraft extends Omit<FtRuleRow, 'creator' | 'createDate' | 'dataStamp' | 'reviser' | 'reviseDate'> {}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), {
  developmentPreview: false,
  currentUserNo: '',
})
const emit = defineEmits<{ close: [] }>()

const enabled = computed(() => import.meta.env.DEV && props.developmentPreview)
const storageKey = 'ymes:dev:ft-operation-control-rule-master:v1'
const eventBasis: FtDefaultRuleBasis[] = [
  { defRuleId: 'DEV-FT-BIN-VALID', refRuleId: 'DEV-FT-BIN-VALID', alertDbType: 0, ruleType: 0, name: '批次 Bin 資訊有效', dataValue: 'PASS', ruleReplaceString: '#BIN_VALID#' },
  { defRuleId: 'DEV-FT-LOT-QTY', refRuleId: 'DEV-FT-LOT-QTY', alertDbType: 0, ruleType: 0, name: '批次測試數量檢核', dataValue: '1', ruleReplaceString: '#LOT_QTY#' },
  { defRuleId: 'DEV-FT-DEVICE', refRuleId: 'DEV-FT-DEVICE', alertDbType: 1, ruleType: 0, name: '批次 Device 對應', dataValue: 'DEV-DEVICE', ruleReplaceString: '#DEVICE#' },
  { defRuleId: 'DEV-FT-COMPONENT', refRuleId: 'DEV-FT-COMPONENT', alertDbType: 0, ruleType: 1, name: '元件測試程式檢核', dataValue: 'DEV-FT-PROGRAM', ruleReplaceString: '#TEST_PROGRAM#' },
  { defRuleId: 'DEV-FT-PARAMETER', refRuleId: 'DEV-FT-PARAMETER', alertDbType: 1, ruleType: 1, name: '元件參數範圍檢核', dataValue: '0', ruleReplaceString: '#PARAMETER_LIMIT#' },
]
const seedRows: FtRuleRow[] = [
  {
    ruleNo: 'DEV-FT-LOT-001', ruleName: 'DEV 批次測試前檢核',
    ruleScript: 'DEV 合成預覽：DEV-FT-BIN-VALID[1] = PASS',
    description: 'DEV 假資料：示範 General Rule 與事件條件。', creator: 'DEV001', createDate: '2026-11-12T09:10:00',
    holdDispGroup: 'DEV-FT-ENGINEER', sendMail: 1, ruleType: 0, sourceMode: 'general',
    conditions: [{ defRuleId: 'DEV-FT-BIN-VALID', refRuleId: 'DEV-FT-BIN-VALID', alertDbType: 0, itemNo: 1, condValue: 'PASS' }],
    dataStamp: 1, reviser: 'DEV002', reviseDate: '2026-11-13T10:20:00',
  },
  {
    ruleNo: 'DEV-FT-COMP-002', ruleName: 'DEV 元件程式判斷',
    ruleScript: 'RETURN component.program === "DEV-FT-PROGRAM"',
    description: 'DEV 假資料：腳本只保存為文字，不會執行。', creator: 'DEV001', createDate: '2026-11-14T13:00:00',
    holdDispGroup: '', sendMail: 0, ruleType: 1, sourceMode: 'script', conditions: [],
    dataStamp: 0, reviser: '', reviseDate: '',
  },
]

const rows = ref<FtRuleRow[]>([])
const keyword = ref('')
const activeRuleNo = ref('')
const selectedRuleNos = ref<string[]>([])
const loading = ref(false)
const busy = ref(false)
const error = ref('')
const notice = ref('')
const formMode = ref<FormMode>('')
const editing = ref<FtRuleRow | null>(null)
const draft = ref<FtRuleDraft>(emptyDraft())
const groupPickerOpen = ref(false)
const deleteTargets = ref<FtRuleRow[]>([])
const groups = ['DEV-FT-ENGINEER', 'DEV-FT-QA', 'DEV-FT-LEADER']

const visibleRows = computed(() => rows.value.filter((row) => {
  const q = keyword.value.trim().toLocaleUpperCase()
  return !q || row.ruleNo.toLocaleUpperCase().includes(q)
}))
const selectedRows = computed(() => visibleRows.value.filter((row) => selectedRuleNos.value.includes(row.ruleNo)))
const activeRow = computed(() => selectedRows.value.length === 1 && selectedRows.value[0]?.ruleNo === activeRuleNo.value ? selectedRows.value[0] : null)
const availableBasis = computed(() => eventBasis.filter((item) => item.ruleType === draft.value.ruleType))
const dialogOpen = computed(() => formMode.value !== '')
const effectiveScript = computed(() => draft.value.sourceMode === 'script'
  ? draft.value.ruleScript
  : 'DEV 合成預覽：' + draft.value.conditions.map((item) => `${item.defRuleId}[${item.itemNo}] = ${item.condValue || '…'}`).join(' AND '))

function emptyDraft(): FtRuleDraft {
  return { ruleNo: '', ruleName: '', ruleScript: '', description: '', holdDispGroup: '', sendMail: 0, ruleType: 0, sourceMode: 'general', conditions: [] }
}

function clone<T>(value: T): T { return JSON.parse(JSON.stringify(value)) as T }

function displayDate(value: string): string {
  if (!value) return ''
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return value
  return new Intl.DateTimeFormat('zh-TW', { year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit', hourCycle: 'h23' }).format(date).replaceAll('-', '/')
}

function persist(items = rows.value): void { localStorage.setItem(storageKey, JSON.stringify(items)) }

function ensureCurrentStorage(): void {
  const stored = localStorage.getItem(storageKey)
  if (!stored || JSON.stringify(JSON.parse(stored)) !== JSON.stringify(rows.value)) throw new Error('DEV 資料已變更，請重新查詢。')
}

function loadRows(): void {
  loading.value = true
  error.value = ''
  notice.value = ''
  activeRuleNo.value = ''
  selectedRuleNos.value = []
  try {
    if (!enabled.value) {
      rows.value = []
      return
    }
    const saved = localStorage.getItem(storageKey)
    rows.value = saved ? JSON.parse(saved) as FtRuleRow[] : clone(seedRows)
    if (!saved) persist()
  } catch {
    rows.value = clone(seedRows)
    error.value = '本機 DEV 資料無法讀取，已載入初始假資料。'
  } finally {
    loading.value = false
  }
}

function selectRow(row: FtRuleRow, event?: MouseEvent): void {
  if (!enabled.value || dialogOpen.value || deleteTargets.value.length || busy.value) return
  const multi = Boolean(event?.ctrlKey || event?.metaKey)
  selectedRuleNos.value = multi
    ? selectedRuleNos.value.includes(row.ruleNo)
      ? selectedRuleNos.value.filter((key) => key !== row.ruleNo)
      : [...selectedRuleNos.value, row.ruleNo]
    : [row.ruleNo]
  activeRuleNo.value = selectedRuleNos.value.length === 1 ? selectedRuleNos.value[0]! : ''
}

function openForm(mode: Exclude<FormMode, ''>, row: FtRuleRow | null = null): void {
  if (!enabled.value || busy.value || dialogOpen.value || deleteTargets.value.length) return
  if (mode !== 'add' && (!row || activeRow.value?.ruleNo !== row.ruleNo)) return
  error.value = ''
  notice.value = ''
  formMode.value = mode
  editing.value = row ? clone(row) : null
  draft.value = row
    ? { ruleNo: mode === 'copy' ? '' : row.ruleNo, ruleName: row.ruleName, ruleScript: row.ruleScript, description: row.description, holdDispGroup: row.holdDispGroup, sendMail: row.sendMail, ruleType: row.ruleType, sourceMode: row.sourceMode, conditions: clone(row.conditions) }
    : emptyDraft()
}

function closeForm(): void {
  formMode.value = ''
  editing.value = null
  groupPickerOpen.value = false
  error.value = ''
}

function toggleBasis(basis: FtDefaultRuleBasis, checked: boolean): void {
  if (checked) {
    if (draft.value.conditions.some((item) => item.defRuleId === basis.defRuleId)) return
    const itemNo = Math.max(0, ...draft.value.conditions.map((item) => item.itemNo)) + 1
    draft.value.conditions.push({ defRuleId: basis.defRuleId, refRuleId: basis.refRuleId, alertDbType: basis.alertDbType, itemNo, condValue: basis.dataValue })
  } else {
    draft.value.conditions = draft.value.conditions.filter((item) => item.defRuleId !== basis.defRuleId)
  }
}

function removeCondition(itemNo: number): void {
  draft.value.conditions = draft.value.conditions.filter((item) => item.itemNo !== itemNo)
}

function validate(): boolean {
  draft.value.ruleNo = draft.value.ruleNo.trim().toUpperCase()
  if (!draft.value.ruleNo) { error.value = 'Rule No 為必填欄位。'; return false }
  if (draft.value.ruleNo.length > 20) { error.value = 'Rule No 最多 20 個字元。'; return false }
  if (!draft.value.ruleName.trim()) { error.value = 'Rule Name 為必填欄位。'; return false }
  if (draft.value.ruleName.length > 50) { error.value = 'Rule Name 最多 50 個字元。'; return false }
  if (draft.value.description.length > 255) { error.value = 'Description 最多 255 個字元。'; return false }
  if (draft.value.holdDispGroup.length > 50) { error.value = 'Hold Disp Group 最多 50 個字元。'; return false }
  if (draft.value.sendMail === 1 && !draft.value.holdDispGroup.trim()) { error.value = 'Send Mail 選 Yes 時，Hold Disp Group 為必填。'; return false }
  if (draft.value.sourceMode === 'script' && !draft.value.ruleScript.trim()) { error.value = 'Rule Script 為必填欄位。'; return false }
  if (draft.value.sourceMode === 'script' && draft.value.ruleScript.length > 3000) { error.value = 'Rule Script 最多 3000 個字元。'; return false }
  if (draft.value.sourceMode === 'general' && !draft.value.conditions.length) { error.value = 'General Rule 至少需選取一個 DEV 事件項目。'; return false }
  if (draft.value.conditions.some((item) => !item.defRuleId || !item.itemNo || !item.condValue.trim())) { error.value = '每筆 DEV 條件都必須有 DefRuleID、ItemNo 與 Condition Value。'; return false }
  return true
}

function saveForm(): void {
  if (!enabled.value || busy.value || !dialogOpen.value || groupPickerOpen.value || !validate()) return
  busy.value = true
  error.value = ''
  const now = new Date().toISOString()
  const isEdit = formMode.value === 'edit' && editing.value
  try {
    ensureCurrentStorage()
    const key = isEdit ? editing.value!.ruleNo : draft.value.ruleNo
    if (!isEdit && rows.value.some((row) => row.ruleNo.toLocaleUpperCase() === draft.value.ruleNo)) throw new Error('Rule No 已存在，請輸入其他編號。')
    const old = isEdit ? rows.value.find((row) => row.ruleNo === key) : null
    if (isEdit && !old) throw new Error('資料已不存在，請重新查詢。')
    if (isEdit && JSON.stringify(old) !== JSON.stringify(editing.value)) throw new Error('資料已變更，請重新查詢。')
    const updated: FtRuleRow = {
      ruleNo: key,
      ruleName: draft.value.ruleName.trim(),
      ruleScript: draft.value.sourceMode === 'script' ? draft.value.ruleScript : effectiveScript.value,
      description: draft.value.description,
      creator: old?.creator ?? (props.currentUserNo || 'DEVUSER'),
      createDate: old?.createDate ?? now,
      holdDispGroup: draft.value.holdDispGroup,
      sendMail: draft.value.sendMail,
      ruleType: draft.value.ruleType,
      sourceMode: draft.value.sourceMode,
      conditions: clone(draft.value.conditions),
      dataStamp: (old?.dataStamp ?? 0) + (old ? 1 : 0),
      reviser: old ? props.currentUserNo || 'DEVUSER' : '',
      reviseDate: old ? now : '',
    }
    const next = old ? rows.value.map((row) => row.ruleNo === key ? updated : row) : [updated, ...rows.value]
    persist(next)
    rows.value = next
    const visible = visibleRows.value.some((row) => row.ruleNo === key)
    activeRuleNo.value = visible ? key : ''
    selectedRuleNos.value = visible ? [key] : []
    notice.value = '已儲存 DEV FT 法則；內容僅保存在目前瀏覽器。'
    closeForm()
  } catch (cause) {
    error.value = cause instanceof Error ? cause.message : '儲存 DEV FT 法則失敗。'
  } finally {
    busy.value = false
  }
}

function deleteSelected(): void {
  if (!enabled.value || busy.value || dialogOpen.value || deleteTargets.value.length) return
  if (!selectedRows.value.length) { notice.value = '請先選取 FT 法則。'; return }
  deleteTargets.value = clone(selectedRows.value)
}

function confirmDelete(): void {
  if (!enabled.value || busy.value || !deleteTargets.value.length || dialogOpen.value) return
  busy.value = true
  try {
    ensureCurrentStorage()
    const targets = deleteTargets.value
    if (targets.some((target) => !selectedRows.value.some((row) => JSON.stringify(row) === JSON.stringify(target)))) throw new Error('選取資料已變更，請重新查詢。')
    const deleted = new Set(targets.map((row) => row.ruleNo))
    const next = rows.value.filter((row) => !deleted.has(row.ruleNo))
    persist(next)
    rows.value = next
    activeRuleNo.value = ''
    selectedRuleNos.value = []
    deleteTargets.value = []
    notice.value = `已刪除 ${targets.length} 筆 DEV FT 法則。`
  } catch (cause) { error.value = cause instanceof Error ? cause.message : '刪除 DEV FT 法則失敗。'; deleteTargets.value = [] }
  finally { busy.value = false }
}

function typeName(type: RuleType): string { return type === 0 ? 'Lot' : 'Component' }
function sourceModeName(mode: SourceMode): string { return mode === 'general' ? 'General Rule' : 'Rule Script' }

onMounted(loadRows)
watch(visibleRows, (visible) => {
  const keys = new Set(visible.map((row) => row.ruleNo))
  selectedRuleNos.value = selectedRuleNos.value.filter((key) => keys.has(key))
  activeRuleNo.value = selectedRuleNos.value.length === 1 ? selectedRuleNos.value[0]! : ''
}, { flush: 'sync' })
watch(() => [enabled.value, props.currentUserNo] as const, () => {
  closeForm()
  draft.value = emptyDraft()
  deleteTargets.value = []
  rows.value = []
  keyword.value = ''
  activeRuleNo.value = ''
  selectedRuleNos.value = []
  notice.value = ''
  error.value = ''
  if (enabled.value) loadRows()
}, { flush: 'sync' })
</script>

<template>
  <div class="ft-rule-page">
    <header class="page-title"><h1>集成電路測試法則設定</h1><span>OPI01 · I_OP RULE BASIS_FT</span></header>
    <template v-if="enabled">
      <form class="query-panel" :inert="dialogOpen || Boolean(deleteTargets.length)" @submit.prevent="loadRows">
        <label><span>Rule No</span><input v-model="keyword" maxlength="20" /></label>
        <button class="button" type="submit" :disabled="loading || busy">查詢</button>
      </form>
      <p class="dev-note">DEV 本機合成資料：不呼叫 MES Service/API、不連資料庫；Rule Script 僅以文字保存，不會執行。</p>
      <p v-if="error" class="message error" role="alert">{{ error }}</p>
      <p v-if="notice" class="message" role="status">{{ notice }}</p>
      <section class="master-screen" :inert="dialogOpen || Boolean(deleteTargets.length)">
        <div class="grid-panel">
          <div class="table-scroll"><table class="data-grid">
            <thead><tr><th>Rule No</th><th>Rule Name</th><th>Definition</th><th>Rule Script</th><th>Description</th><th>Send Mail</th><th>Hold Disp Group</th><th>Rule Type</th><th>Creator</th><th>Create Date</th></tr></thead>
            <tbody>
              <tr v-for="row in visibleRows" :key="row.ruleNo" :class="{ selected: selectedRuleNos.includes(row.ruleNo), active: activeRuleNo === row.ruleNo }" tabindex="0" @click="selectRow(row, $event)" @keydown.enter.prevent="selectRow(row)">
                <td>{{ row.ruleNo }}</td><td>{{ row.ruleName }}</td><td>{{ sourceModeName(row.sourceMode) }}</td><td class="script-cell" :title="row.ruleScript">{{ row.ruleScript }}</td><td>{{ row.description }}</td><td>{{ row.sendMail ? 'Yes' : 'No' }}</td><td>{{ row.holdDispGroup }}</td><td>{{ typeName(row.ruleType) }}</td><td>{{ row.creator }}</td><td>{{ displayDate(row.createDate) }}</td>
              </tr>
              <tr v-if="!loading && !visibleRows.length"><td colspan="10" class="empty-cell">沒有符合條件的 FT 法則</td></tr>
              <tr v-if="loading && !visibleRows.length"><td colspan="10" class="empty-cell">載入 DEV 假資料…</td></tr>
            </tbody>
          </table></div>
          <footer class="grid-footer">資料總筆數 {{ visibleRows.length }}</footer>
        </div>
        <aside class="action-panel">
          <button class="button primary" :disabled="busy" @click="openForm('add')">ADD (A)</button>
          <button class="button" :disabled="busy || !activeRow" @click="openForm('edit', activeRow)">EDIT (E)</button>
          <button class="button" :disabled="busy || !selectedRows.length" @click="deleteSelected">DEL (D)</button>
          <button class="button" :disabled="busy || !activeRow" @click="openForm('copy', activeRow)">Copy (C)</button>
          <button class="button close-grid" @click="emit('close')">Close (X)</button>
        </aside>
      </section>

      <div v-if="dialogOpen" class="dialog-backdrop" @click.self="closeForm">
        <section class="definition-dialog" :inert="groupPickerOpen" role="dialog" aria-modal="true" aria-labelledby="ft-rule-dialog-title">
          <h2 id="ft-rule-dialog-title">OP Control Rule FT · {{ formMode === 'add' ? 'ADD' : formMode === 'edit' ? 'EDIT' : 'Copy' }}</h2>
          <fieldset class="data-group"><legend>FT Rule Data</legend>
            <label class="form-row"><span>Rule No</span><input v-model="draft.ruleNo" maxlength="20" :readonly="formMode === 'edit'" @blur="draft.ruleNo = draft.ruleNo.trim().toUpperCase()" /></label>
            <label class="form-row"><span>Rule Name</span><input v-model="draft.ruleName" maxlength="50" /></label>
            <label class="form-row description-row"><span>Description</span><textarea v-model="draft.description" maxlength="255" /></label>
            <div class="form-row"><span>Rule Type</span><fieldset class="radio-group"><label><input v-model.number="draft.ruleType" type="radio" :value="0" />Lot</label><label><input v-model.number="draft.ruleType" type="radio" :value="1" />Component</label></fieldset></div>
            <div class="form-row"><span>Definition</span><fieldset class="radio-group"><label><input v-model="draft.sourceMode" type="radio" value="general" />General Rule</label><label><input v-model="draft.sourceMode" type="radio" value="script" />Rule Script</label></fieldset></div>
            <label v-if="draft.sourceMode === 'script'" class="form-row script-row"><span>Rule Script</span><textarea v-model="draft.ruleScript" maxlength="3000" spellcheck="false" /></label>
            <div v-else class="form-row script-row"><span>Rule Script</span><textarea :value="effectiveScript" readonly aria-label="DEV Rule Script 合成預覽" /><small>DEV 預覽只示意事件條件的串接；不代表舊系統產生的正式腳本。</small></div>
            <div class="form-row"><span>Send Mail</span><fieldset class="radio-group"><label><input v-model.number="draft.sendMail" type="radio" :value="1" />Yes</label><label><input v-model.number="draft.sendMail" type="radio" :value="0" />No</label></fieldset></div>
            <div class="form-row"><span>Hold Disp Group</span><div class="lookup-fields"><input v-model="draft.holdDispGroup" maxlength="50" /><button class="button" type="button" @click="groupPickerOpen = true">...</button></div></div>
          </fieldset>

          <fieldset v-if="draft.sourceMode === 'general'" class="data-group"><legend>Edit Rule Detail</legend>
            <p class="helper-text">事件基礎資料使用 DEV 合成清單，欄位對應 service 的 DefRuleID、RefRuleID、AlertDBType、RuleType。</p>
            <div class="basis-list"><label v-for="basis in availableBasis" :key="basis.defRuleId"><input type="checkbox" :checked="draft.conditions.some((item) => item.defRuleId === basis.defRuleId)" @change="toggleBasis(basis, ($event.target as HTMLInputElement).checked)" /><span>{{ basis.name }}</span><code>{{ basis.defRuleId }}</code><small>Ref {{ basis.refRuleId }} · AlertDB {{ basis.alertDbType }} · {{ basis.ruleReplaceString }} = {{ basis.dataValue }}</small></label></div>
            <div class="table-scroll condition-scroll"><table class="condition-grid"><thead><tr><th>Item No</th><th>Def Rule ID</th><th>Condition Value</th><th></th></tr></thead><tbody>
              <tr v-for="item in draft.conditions" :key="item.itemNo"><td>{{ item.itemNo }}</td><td>{{ item.defRuleId }}</td><td><input v-model="item.condValue" /></td><td><button class="text-button" type="button" @click="removeCondition(item.itemNo)">移除</button></td></tr>
              <tr v-if="!draft.conditions.length"><td colspan="4" class="empty-cell">尚未選取 DEV 事件項目</td></tr>
            </tbody></table></div>
          </fieldset>

          <fieldset class="audit-group"><legend>建立／修改資訊</legend>
            <label><span>建立人</span><input :value="editing?.creator || currentUserNo || 'DEVUSER'" disabled /></label>
            <label><span>建立日期</span><input :value="editing ? displayDate(editing.createDate) : '儲存時建立 DEV 時間'" disabled /></label>
            <label v-if="editing"><span>修改人</span><input :value="currentUserNo || 'DEVUSER'" disabled /></label>
            <label v-if="editing"><span>修改日期</span><input :value="displayDate(new Date().toISOString())" disabled /></label>
          </fieldset>
          <p v-if="error" class="message error" role="alert">{{ error }}</p>
          <footer class="dialog-actions"><button class="button primary" :disabled="busy" @click="saveForm">確定</button><button class="button" :disabled="busy" @click="closeForm">關閉</button></footer>
        </section>
      </div>

      <div v-if="groupPickerOpen" class="dialog-backdrop nested-backdrop" @click.self="groupPickerOpen = false">
        <section class="lookup-dialog" role="dialog" aria-modal="true" aria-labelledby="ft-hold-group-title">
          <h2 id="ft-hold-group-title">Hold Disp Group · DEV</h2>
          <div class="lookup-list"><button v-for="group in groups" :key="group" class="lookup-item" @click="draft.holdDispGroup = group; groupPickerOpen = false">{{ group }}</button></div>
          <footer class="dialog-actions"><button class="button" @click="groupPickerOpen = false">關閉</button></footer>
        </section>
      </div>
      <div v-if="deleteTargets.length" class="dialog-backdrop" @click.self="deleteTargets = []">
        <section class="lookup-dialog" role="dialog" aria-modal="true" aria-labelledby="ft-delete-title">
          <h2 id="ft-delete-title">確認刪除 DEV FT 法則</h2>
          <p>將刪除以下 {{ deleteTargets.length }} 筆合成資料：</p>
          <ul><li v-for="target in deleteTargets" :key="target.ruleNo">{{ target.ruleNo }} · {{ target.ruleName }}</li></ul>
          <footer class="dialog-actions"><button class="button" type="button" :disabled="busy" @click="deleteTargets = []">取消</button><button class="button primary" type="button" :disabled="busy" @click="confirmDelete">確定刪除</button></footer>
        </section>
      </div>
    </template>
    <p v-else class="dev-note">此功能目前只提供 Vue DEV 假資料互動；請在 DEV 預覽模式開啟。</p>
  </div>
</template>

<style scoped>
.ft-rule-page{height:100%;min-height:0;display:flex;flex-direction:column;gap:12px;color:#263445}.page-title{display:flex;align-items:baseline;gap:14px}.page-title h1{margin:0;font-size:21px}.page-title span,.helper-text{color:#68788b;font-size:12px}.query-panel{display:flex;align-items:end;gap:10px;padding:12px;background:#f5f8fb;border:1px solid #dce3eb;border-radius:6px}.query-panel label{display:grid;gap:4px;font-size:12px}.query-panel input,.form-row>input,.form-row textarea,.lookup-fields input{min-width:190px;padding:7px 9px;border:1px solid #bcc8d5;border-radius:4px;font:inherit}.query-panel input{width:260px}.button{padding:7px 12px;border:1px solid #aebdcb;border-radius:4px;background:#fff;color:#263445;cursor:pointer}.button:disabled{opacity:.5;cursor:not-allowed}.button.primary{background:#145c8c;border-color:#145c8c;color:#fff}.dev-note{margin:0;padding:9px 12px;background:#fff7dc;border:1px solid #ecd58e;border-radius:4px;color:#725800;font-size:12px}.message{margin:0;padding:8px 10px;background:#eaf5ed;border-radius:4px;color:#255b36}.message.error{background:#fff0ef;color:#9b2720}.master-screen{display:grid;grid-template-columns:minmax(0,1fr) 132px;gap:12px;flex:1;min-height:0}.grid-panel{display:flex;flex-direction:column;min-height:0;border:1px solid #d5dee7;border-radius:6px;background:#fff}.table-scroll{overflow:auto;min-height:0}.data-grid,.condition-grid{width:100%;border-collapse:collapse;font-size:12px}.data-grid th,.data-grid td,.condition-grid th,.condition-grid td{padding:8px;border-bottom:1px solid #e5eaf0;text-align:left;vertical-align:top}.data-grid th,.condition-grid th{position:sticky;top:0;background:#f0f4f8;white-space:nowrap;z-index:1}.data-grid tbody tr{cursor:pointer}.data-grid tbody tr.selected{background:#e9f3fb}.data-grid tbody tr.active{outline:1px solid #3985b5;outline-offset:-1px}.script-cell{max-width:280px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}.grid-footer{padding:7px 10px;border-top:1px solid #e5eaf0;color:#68788b;font-size:12px}.empty-cell{text-align:center!important;color:#7a8796}.action-panel{display:flex;flex-direction:column;gap:8px}.close-grid{margin-top:auto}.dialog-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:#13233480}.definition-dialog,.lookup-dialog{width:min(860px,96vw);max-height:92vh;overflow:auto;padding:18px;background:#fff;border-radius:8px;box-shadow:0 18px 48px #0004}.definition-dialog h2,.lookup-dialog h2{margin:0 0 14px;font-size:18px}.data-group,.audit-group{margin:0 0 12px;padding:12px;border:1px solid #d5dee7;border-radius:5px}.data-group legend,.audit-group legend{padding:0 5px;font-size:13px;font-weight:700}.form-row{display:grid;grid-template-columns:130px minmax(0,1fr);align-items:center;gap:10px;margin:8px 0;font-size:12px}.form-row>input,.form-row textarea{width:100%;box-sizing:border-box}.description-row textarea{min-height:62px;resize:vertical}.script-row textarea{min-height:90px;resize:vertical}.script-row small{grid-column:2;color:#8a6410}.radio-group{display:flex;gap:16px;border:0;padding:0;margin:0}.radio-group label{display:flex;align-items:center;gap:5px}.lookup-fields{display:flex;gap:6px}.lookup-fields input{flex:1}.basis-list{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:6px;margin:10px 0}.basis-list label{display:grid;grid-template-columns:18px 1fr;gap:4px;padding:8px;border:1px solid #e0e6ed;border-radius:4px;font-size:12px}.basis-list input{grid-row:span 3;align-self:start}.basis-list code,.basis-list small{color:#68788b;font-size:10px}.condition-scroll{max-height:210px;border:1px solid #e5eaf0}.condition-grid input{width:100%;box-sizing:border-box;padding:6px;border:1px solid #bcc8d5;border-radius:4px}.text-button{border:0;background:none;color:#9b2720;cursor:pointer}.audit-group{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:8px}.audit-group label{display:grid;gap:4px;font-size:11px;color:#68788b}.audit-group input{padding:6px;border:1px solid #d6dde5;border-radius:4px;background:#f7f9fb;color:#526171}.dialog-actions{display:flex;justify-content:flex-end;gap:8px;margin-top:14px}.nested-backdrop{z-index:1010}.lookup-dialog{width:min(420px,94vw)}.lookup-list{display:grid;gap:6px}.lookup-item{padding:9px;text-align:left;border:1px solid #d5dee7;border-radius:4px;background:#fff;cursor:pointer}.lookup-item:hover{background:#eff6fb}@media(max-width:900px){.master-screen{grid-template-columns:1fr}.action-panel{flex-direction:row;flex-wrap:wrap}.close-grid{margin-top:0}.basis-list,.audit-group{grid-template-columns:1fr}.page-title{align-items:flex-start;flex-direction:column;gap:4px}}
</style>
