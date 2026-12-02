<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'

type RuleType = 0 | 1
type RuleMode = 0 | 1 | 2
type RuleSourceMode = 'general' | 'script'
type ScriptProfile = 'lot' | 'component' | 'continuous' | 'accumulator'
type FormMode = 'add' | 'edit' | 'copy' | ''

interface CpCondition {
  defRuleId: string
  itemNo: number
  condValue: string
}

interface CpRule {
  ruleNo: string
  ruleName: string
  ruleScript: string
  description: string
  creator: string
  createDate: string
  holdDispGroup: string
  sendMail: 0 | 1
  ruleType: RuleType
  defineType: 0 | 1
  ruleMode: RuleMode
  ruleModeQty: number
  ruleSource: string
  sourceMode: RuleSourceMode
  scriptProfile: ScriptProfile
  conditions: CpCondition[]
  ruleClass: 1
}

interface CpDefaultBasis {
  defRuleId: string
  refRuleId: string
  category: string
  name: string
  ruleType: RuleType
  ruleMode: RuleMode
  ruleModeQty: number
  ruleReplaceString: string
  defaultValue: string
  scriptTemplate: string
  requiresValue: boolean
}

type CpDraft = Omit<CpRule, 'creator' | 'createDate' | 'ruleClass'>

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), {
  developmentPreview: false,
  currentUserNo: '',
})
const emit = defineEmits<{ close: [] }>()
const enabled = computed(() => import.meta.env.DEV && props.developmentPreview)
const storageKey = 'ymes:dev:cp-operation-control-rule-master:v1'

// This list deliberately uses DEV-only identifiers and examples. The deployed CP default-basis
// rows are not in the repo and must not be inferred from these examples.
const defaultBasis: CpDefaultBasis[] = [
  { defRuleId: 'D1-DEV-LOT', refRuleId: 'D1-DEV-LOT', category: 'Lot', name: 'DEV Lot event', ruleType: 0, ruleMode: 0, ruleModeQty: 0, ruleReplaceString: '', defaultValue: '', scriptTemplate: 'DEV ONLY: LOT_EVENT({WAIT_MINUTES})', requiresValue: false },
  { defRuleId: 'D1-DEV-WAIT', refRuleId: 'D1-DEV-LOT', category: 'Lot', name: 'DEV wait minutes', ruleType: 0, ruleMode: 0, ruleModeQty: 0, ruleReplaceString: '{WAIT_MINUTES}', defaultValue: '30', scriptTemplate: '', requiresValue: true },
  { defRuleId: 'D2-DEV-COMPONENT', refRuleId: 'D2-DEV-COMPONENT', category: 'Component', name: 'DEV Component event', ruleType: 1, ruleMode: 0, ruleModeQty: 0, ruleReplaceString: '', defaultValue: '', scriptTemplate: 'DEV ONLY: COMPONENT_EVENT({BIN_NO})', requiresValue: false },
  { defRuleId: 'D2-DEV-BIN', refRuleId: 'D2-DEV-COMPONENT', category: 'Component', name: 'DEV component Bin No', ruleType: 1, ruleMode: 0, ruleModeQty: 0, ruleReplaceString: '{BIN_NO}', defaultValue: '1', scriptTemplate: '', requiresValue: true },
  { defRuleId: 'D3-DEV-CONTINUOUS', refRuleId: 'D3-DEV-CONTINUOUS', category: 'Continuous', name: 'DEV Continuous event', ruleType: 1, ruleMode: 1, ruleModeQty: 5, ruleReplaceString: '', defaultValue: '', scriptTemplate: 'DEV ONLY: CONTINUOUS_EVENT({RULEMODEQTY})', requiresValue: false },
  { defRuleId: 'D3-DEV-COUNT', refRuleId: 'D3-DEV-CONTINUOUS', category: 'Continuous', name: 'DEV continuous quantity', ruleType: 1, ruleMode: 1, ruleModeQty: 5, ruleReplaceString: 'RULEMODEQTY', defaultValue: '5', scriptTemplate: '', requiresValue: true },
  { defRuleId: 'D4-DEV-ACCUMULATOR', refRuleId: 'D4-DEV-ACCUMULATOR', category: 'Accumulator', name: 'DEV Accumulator event', ruleType: 1, ruleMode: 2, ruleModeQty: 10, ruleReplaceString: '', defaultValue: '', scriptTemplate: 'DEV ONLY: ACCUMULATOR_EVENT({RULEMODEQTY})', requiresValue: false },
  { defRuleId: 'D4-DEV-COUNT', refRuleId: 'D4-DEV-ACCUMULATOR', category: 'Accumulator', name: 'DEV accumulator quantity', ruleType: 1, ruleMode: 2, ruleModeQty: 10, ruleReplaceString: 'RULEMODEQTY', defaultValue: '10', scriptTemplate: '', requiresValue: true },
]

const seedRows: CpRule[] = [
  {
    ruleNo: 'CP-DEMO-001',
    ruleName: 'DEV Lot wait example',
    ruleScript: 'DEV ONLY: LOT_EVENT(30)',
    description: 'Synthetic example. Not a production rule.',
    creator: 'DEVUSER',
    createDate: '2026-12-03T08:30:00.000Z',
    holdDispGroup: 'CP-HOLD-DEV',
    sendMail: 1,
    ruleType: 0,
    defineType: 0,
    ruleMode: 0,
    ruleModeQty: 0,
    ruleSource: 'D1-DEV-LOT',
    sourceMode: 'general',
    scriptProfile: 'lot',
    conditions: [{ defRuleId: 'D1-DEV-WAIT', itemNo: 1, condValue: '30' }],
    ruleClass: 1,
  },
  {
    ruleNo: 'CP-DEMO-002',
    ruleName: 'DEV continuous script example',
    ruleScript: 'DEV ONLY: CONTINUOUS EXAMPLE; DO NOT EXECUTE',
    description: 'Synthetic script text for UI preview only.',
    creator: 'DEVUSER',
    createDate: '2026-12-03T09:00:00.000Z',
    holdDispGroup: '',
    sendMail: 0,
    ruleType: 1,
    defineType: 1,
    ruleMode: 1,
    ruleModeQty: 5,
    ruleSource: '',
    sourceMode: 'script',
    scriptProfile: 'continuous',
    conditions: [],
    ruleClass: 1,
  },
]

const rows = ref<CpRule[]>([])
const queryRuleNo = ref('')
const activeRuleNo = ref('')
const selectedRuleNos = ref<string[]>([])
const loading = ref(false)
const busy = ref(false)
const notice = ref('')
const error = ref('')
const formMode = ref<FormMode>('')
const editing = ref<CpRule | null>(null)
const groupPickerOpen = ref(false)
const deleteTargets = ref<CpRule[]>([])
const draft = ref<CpDraft>(emptyDraft())
const groups = ['CP-HOLD-DEV', 'CP-ENGINEER-DEV', 'CP-QUALITY-DEV']

function emptyDraft(): CpDraft {
  return {
    ruleNo: '',
    ruleName: '',
    ruleScript: '',
    description: '',
    holdDispGroup: '',
    sendMail: 0,
    ruleType: 0,
    defineType: 0,
    ruleMode: 0,
    ruleModeQty: 0,
    ruleSource: 'D1-DEV-LOT',
    sourceMode: 'general',
    scriptProfile: 'lot',
    conditions: [],
  }
}

function clone<T>(value: T): T {
  return JSON.parse(JSON.stringify(value)) as T
}

function displayDate(value: string): string {
  if (!value) return ''
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return value
  return new Intl.DateTimeFormat('zh-TW', { year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit', hourCycle: 'h23' }).format(date).replaceAll('-', '/')
}

function persist(items = rows.value): void {
  if (enabled.value) localStorage.setItem(storageKey, JSON.stringify(items))
}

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
    rows.value = saved ? JSON.parse(saved) as CpRule[] : clone(seedRows)
    if (!saved) persist()
  } catch {
    rows.value = clone(seedRows)
    error.value = '本機 DEV 資料無法讀取，已載入合成假資料。'
  } finally {
    loading.value = false
  }
}

const visibleRows = computed(() => rows.value
  .filter((row) => row.ruleClass === 1)
  .filter((row) => !queryRuleNo.value.trim() || row.ruleNo.toLocaleLowerCase().includes(queryRuleNo.value.trim().toLocaleLowerCase()))
  .sort((a, b) => a.ruleNo.localeCompare(b.ruleNo)))
const selectedRows = computed(() => visibleRows.value.filter((row) => selectedRuleNos.value.includes(row.ruleNo)))
const activeRow = computed(() => selectedRows.value.length === 1 && selectedRows.value[0]?.ruleNo === activeRuleNo.value ? selectedRows.value[0] : null)
const currentRoot = computed(() => defaultBasis.find((basis) => basis.defRuleId === draft.value.ruleSource && basis.refRuleId === basis.defRuleId) ?? null)
const currentConditions = computed(() => currentRoot.value
  ? defaultBasis.filter((basis) => basis.refRuleId === currentRoot.value?.defRuleId && basis.defRuleId !== basis.refRuleId)
  : [])
const effectiveScript = computed(() => {
  if (draft.value.sourceMode === 'script') return draft.value.ruleScript
  let script = currentRoot.value?.scriptTemplate ?? ''
  for (const condition of draft.value.conditions) {
    const basis = defaultBasis.find((candidate) => candidate.defRuleId === condition.defRuleId)
    if (basis?.ruleReplaceString) script = script.replaceAll(basis.ruleReplaceString, condition.condValue || '〈未填值〉')
  }
  return script
})
const effectiveModeQty = computed(() => {
  if (draft.value.sourceMode !== 'general') return draft.value.ruleModeQty
  const quantity = draft.value.conditions.find((condition) =>
    defaultBasis.find((basis) => basis.defRuleId === condition.defRuleId)?.ruleReplaceString.toUpperCase() === 'RULEMODEQTY')
  const parsed = Number(quantity?.condValue)
  return Number.isFinite(parsed) && parsed > 0 ? parsed : currentRoot.value?.ruleModeQty ?? 0
})

function selectRow(row: CpRule, event?: MouseEvent): void {
  if (!enabled.value || formMode.value || deleteTargets.value.length || busy.value) return
  const multi = Boolean(event?.ctrlKey || event?.metaKey)
  selectedRuleNos.value = multi
    ? selectedRuleNos.value.includes(row.ruleNo)
      ? selectedRuleNos.value.filter((key) => key !== row.ruleNo)
      : [...selectedRuleNos.value, row.ruleNo]
    : [row.ruleNo]
  activeRuleNo.value = selectedRuleNos.value.length === 1 ? selectedRuleNos.value[0]! : ''
}

function openForm(mode: Exclude<FormMode, ''>, row: CpRule | null = null): void {
  if (!enabled.value || busy.value || formMode.value || deleteTargets.value.length) return
  if (mode !== 'add' && (!row || activeRow.value?.ruleNo !== row.ruleNo)) return
  error.value = ''
  notice.value = ''
  formMode.value = mode
  editing.value = row ? clone(row) : null
  if (row) {
    const copied = clone(row)
    draft.value = {
      ruleNo: mode === 'copy' ? '' : copied.ruleNo,
      ruleName: mode === 'copy' ? copied.ruleName + ' - Copy' : copied.ruleName,
      ruleScript: copied.ruleScript,
      description: copied.description,
      holdDispGroup: copied.holdDispGroup,
      sendMail: copied.sendMail,
      ruleType: copied.ruleType,
      defineType: copied.defineType,
      ruleMode: copied.ruleMode,
      ruleModeQty: copied.ruleModeQty,
      ruleSource: copied.ruleSource,
      sourceMode: copied.sourceMode,
      scriptProfile: copied.scriptProfile,
      conditions: clone(copied.conditions),
    }
  } else {
    draft.value = emptyDraft()
  }
}

function closeForm(): void {
  formMode.value = ''
  editing.value = null
  groupPickerOpen.value = false
  error.value = ''
}

function chooseRoot(basis: CpDefaultBasis): void {
  draft.value.ruleSource = basis.defRuleId
  draft.value.ruleType = basis.ruleType
  draft.value.ruleMode = basis.ruleMode
  draft.value.ruleModeQty = basis.ruleModeQty
  draft.value.scriptProfile = profileFor(basis.category)
  draft.value.conditions = []
}

function profileFor(category: string): ScriptProfile {
  if (category === 'Component') return 'component'
  if (category === 'Continuous') return 'continuous'
  if (category === 'Accumulator') return 'accumulator'
  return 'lot'
}

function setScriptProfile(profile: ScriptProfile): void {
  draft.value.scriptProfile = profile
  draft.value.ruleType = profile === 'lot' ? 0 : 1
  draft.value.ruleMode = profile === 'continuous' ? 1 : profile === 'accumulator' ? 2 : 0
  if (profile === 'continuous' || profile === 'accumulator') {
    if (draft.value.ruleModeQty <= 0) draft.value.ruleModeQty = profile === 'continuous' ? 5 : 10
  } else {
    draft.value.ruleModeQty = 0
  }
}

function toggleCondition(basis: CpDefaultBasis, checked: boolean): void {
  if (checked) {
    if (draft.value.conditions.some((item) => item.defRuleId === basis.defRuleId)) return
    draft.value.conditions.push({ defRuleId: basis.defRuleId, itemNo: 0, condValue: basis.defaultValue })
  } else {
    draft.value.conditions = draft.value.conditions.filter((item) => item.defRuleId !== basis.defRuleId)
  }
  draft.value.conditions.sort((a, b) => a.defRuleId.localeCompare(b.defRuleId))
  draft.value.conditions.forEach((item, index) => { item.itemNo = index + 1 })
}

function removeCondition(defRuleId: string): void {
  draft.value.conditions = draft.value.conditions.filter((item) => item.defRuleId !== defRuleId)
}

function validate(): boolean {
  draft.value.ruleNo = draft.value.ruleNo.trim()
  if (!draft.value.ruleNo) { error.value = 'Rule No 為必填欄位。'; return false }
  if (draft.value.ruleNo.length > 20) { error.value = 'Rule No 最多 20 個字元。'; return false }
  if (!draft.value.ruleName.trim()) { error.value = 'Rule Name 為必填欄位。'; return false }
  if (draft.value.ruleName.length > 50) { error.value = 'Rule Name 最多 50 個字元。'; return false }
  if (draft.value.description.length > 255) { error.value = 'Description 最多 255 個字元。'; return false }
  if (draft.value.holdDispGroup.length > 50) { error.value = 'Hold Disp Group 最多 50 個字元。'; return false }
  if (draft.value.sendMail === 1 && !draft.value.holdDispGroup.trim()) { error.value = 'Send Mail 啟用時 Hold Disp Group 為必填。'; return false }
  if (draft.value.sourceMode === 'general') {
    if (!currentRoot.value) { error.value = 'General Rule 至少需選一個 DEV 事件根節點。'; return false }
    if (effectiveScript.value.length > 3000) { error.value = 'Rule Script 最多 3000 個字元。'; return false }
    const quantity = draft.value.conditions.find((condition) =>
      defaultBasis.find((basis) => basis.defRuleId === condition.defRuleId)?.ruleReplaceString.toUpperCase() === 'RULEMODEQTY')
    if (quantity && (!quantity.condValue.trim() || !Number.isInteger(Number(quantity.condValue)) || Number(quantity.condValue) < 1 || Number(quantity.condValue) > 99)) {
      error.value = 'DEV Mode Qty 必須為 1 到 99 的整數。'; return false
    }
    if (effectiveModeQty.value > 99) { error.value = 'Mode Qty 不可超過共用主表數值欄位的兩位數上限。'; return false }
    const missing = draft.value.conditions.find((condition) => {
      const basis = defaultBasis.find((item) => item.defRuleId === condition.defRuleId)
      return basis?.requiresValue && !condition.condValue.trim()
    })
    if (missing) { error.value = '已勾選的 DEV 條件需要輸入條件值。'; return false }
  } else {
    if (!draft.value.ruleScript.trim()) { error.value = 'Rule Script 為必填欄位。'; return false }
    if (draft.value.ruleScript.length > 3000) { error.value = 'Rule Script 最多 3000 個字元。'; return false }
    if (draft.value.scriptProfile === 'continuous' || draft.value.scriptProfile === 'accumulator') {
      if (!Number.isInteger(Number(draft.value.ruleModeQty)) || Number(draft.value.ruleModeQty) < 1 || Number(draft.value.ruleModeQty) > 99) { error.value = 'DEV Mode Qty 必須為 1 到 99 的整數。'; return false }
    }
  }
  return true
}

function saveForm(): void {
  if (!enabled.value || busy.value || !formMode.value || groupPickerOpen.value || !validate()) return
  busy.value = true
  error.value = ''
  const now = new Date().toISOString()
  const old = formMode.value === 'edit' && editing.value
    ? rows.value.find((row) => row.ruleNo === editing.value?.ruleNo) ?? null
    : null
  try {
    ensureCurrentStorage()
    if (!old && rows.value.some((row) => row.ruleNo.toLocaleUpperCase() === draft.value.ruleNo.toLocaleUpperCase())) {
      throw new Error('Rule No 已存在，請使用其他編號。')
    }
    if (formMode.value === 'edit' && !old) throw new Error('資料已不存在，請重新查詢。')
    if (old && JSON.stringify(old) !== JSON.stringify(editing.value)) throw new Error('資料已變更，請重新查詢。')
    const updated: CpRule = {
      ...clone(draft.value),
      ruleName: draft.value.ruleName.trim(),
      ruleScript: effectiveScript.value,
      creator: old?.creator ?? (props.currentUserNo || 'DEVUSER'),
      createDate: old?.createDate ?? now,
      defineType: draft.value.sourceMode === 'general' ? 0 : 1,
      ruleModeQty: effectiveModeQty.value,
      ruleClass: 1,
      conditions: clone(draft.value.conditions).sort((a, b) => a.itemNo - b.itemNo),
    }
    const next = old ? rows.value.map((row) => row.ruleNo === old.ruleNo ? updated : row) : [updated, ...rows.value]
    persist(next)
    rows.value = next
    const visible = visibleRows.value.some((row) => row.ruleNo === updated.ruleNo)
    activeRuleNo.value = visible ? updated.ruleNo : ''
    selectedRuleNos.value = visible ? [updated.ruleNo] : []
    notice.value = '已儲存 OPP01 DEV 法則；內容只存在目前瀏覽器。'
    closeForm()
  } catch (cause) {
    error.value = cause instanceof Error ? cause.message : '儲存 DEV 法則失敗。'
  } finally {
    busy.value = false
  }
}

function deleteSelected(): void {
  if (!enabled.value || busy.value || formMode.value || deleteTargets.value.length) return
  if (!selectedRows.value.length) { notice.value = '請先選取法則。'; return }
  deleteTargets.value = clone(selectedRows.value)
}

function confirmDelete(): void {
  if (!enabled.value || busy.value || !deleteTargets.value.length || formMode.value) return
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
    notice.value = '已刪除 ' + targets.length + ' 筆 DEV 法則。'
  } catch (cause) { error.value = cause instanceof Error ? cause.message : '刪除 DEV 法則失敗。'; deleteTargets.value = [] }
  finally { busy.value = false }
}

function typeName(type: RuleType): string {
  return type === 0 ? 'Lot' : 'Component'
}

function modeName(mode: RuleMode): string {
  return mode === 1 ? 'Continuous' : mode === 2 ? 'Accumulator' : 'Mode 0'
}

function defineTypeName(type: 0 | 1): string {
  return type === 0 ? 'General Rule' : 'Rule Script'
}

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
  queryRuleNo.value = ''
  activeRuleNo.value = ''
  selectedRuleNos.value = []
  notice.value = ''
  error.value = ''
  if (enabled.value) loadRows()
}, { flush: 'sync' })
</script>

<template>
  <div class="cp-rule-page">
    <header class="page-title">
      <h1>晶圓測試法則設定</h1>
      <span>OPP01 · P_OP RULE BASIS_CP</span>
    </header>
    <template v-if="enabled">
      <p class="dev-note">DEV 假資料預覽：事件基礎、法則與 Hold Disp Group 均為合成資料；腳本只保存／預覽文字，不會執行或呼叫 API。</p>
      <p v-if="notice" class="message" role="status">{{ notice }}</p>
      <p v-if="error && !formMode" class="message error" role="alert">{{ error }}</p>
      <form class="query-panel" :inert="Boolean(formMode) || Boolean(deleteTargets.length)" @submit.prevent="loadRows">
        <label>
          <span>Rule No</span>
          <input v-model="queryRuleNo" maxlength="20" placeholder="輸入 Rule No 篩選" />
        </label>
        <button class="button primary" type="submit">查詢</button>
        <button class="button" type="button" @click="queryRuleNo = ''; loadRows()">清除</button>
      </form>

      <div class="master-screen" :inert="Boolean(formMode) || Boolean(deleteTargets.length)">
        <section class="grid-panel" aria-label="晶圓測試法則清單">
          <div class="table-scroll">
            <table class="data-grid">
              <thead>
                <tr>
                  <th>Rule No</th><th>Rule Name</th><th>Rule Type</th><th>Define Type</th><th>Rule Script</th>
                  <th>Rule Mode</th><th>Mode Qty</th><th>Description</th><th>Creator</th><th>Create Date</th>
                  <th>Send Mail</th><th>Hold Disp Group</th>
                </tr>
              </thead>
              <tbody>
                <tr
                  v-for="row in visibleRows"
                  :key="row.ruleNo"
                  :class="{ selected: selectedRuleNos.includes(row.ruleNo), active: activeRuleNo === row.ruleNo }"
                  @click="selectRow(row, $event)"
                  @dblclick="openForm('edit', row)"
                >
                  <td>{{ row.ruleNo }}</td>
                  <td>{{ row.ruleName }}</td>
                  <td>{{ typeName(row.ruleType) }}</td>
                  <td>{{ defineTypeName(row.defineType) }}</td>
                  <td class="script-cell" :title="row.ruleScript">{{ row.ruleScript }}</td>
                  <td>{{ modeName(row.ruleMode) }}</td>
                  <td>{{ row.ruleModeQty || '' }}</td>
                  <td>{{ row.description }}</td>
                  <td>{{ row.creator }}</td>
                  <td>{{ displayDate(row.createDate) }}</td>
                  <td>{{ row.sendMail ? 'Yes' : 'No' }}</td>
                  <td>{{ row.holdDispGroup }}</td>
                </tr>
                <tr v-if="!visibleRows.length"><td colspan="12" class="empty-cell">{{ loading ? '載入中…' : '查無 DEV 合成資料' }}</td></tr>
              </tbody>
            </table>
          </div>
          <footer class="grid-footer">顯示 {{ visibleRows.length }} 筆 · Ctrl／⌘ 點選可多選刪除 · 雙擊資料列編輯</footer>
        </section>
        <aside class="action-panel">
          <button class="button primary" @click="openForm('add')">新增</button>
          <button class="button" :disabled="!activeRow" @click="activeRow && openForm('edit', activeRow)">修改</button>
          <button class="button" :disabled="!activeRow" @click="activeRow && openForm('copy', activeRow)">複製</button>
          <button class="button danger" :disabled="!selectedRows.length" @click="deleteSelected">刪除</button>
          <button class="button close-grid" @click="emit('close')">關閉</button>
        </aside>
      </div>

      <div v-if="formMode" class="dialog-backdrop" @click.self="closeForm">
        <section class="definition-dialog" :inert="groupPickerOpen" role="dialog" aria-modal="true" aria-labelledby="cp-rule-title">
          <h2 id="cp-rule-title">{{ formMode === 'add' ? '新增' : formMode === 'edit' ? '修改' : '複製' }}晶圓測試法則 · DEV</h2>
          <p class="helper-text">本機互動對照 DefMode 0／1／2；實際服務只由 MES 呼叫，這裡不提交資料。</p>
          <fieldset class="data-group">
            <legend>法則資料</legend>
            <label class="form-row"><span>Rule No *</span><input v-model="draft.ruleNo" maxlength="20" :readonly="formMode === 'edit'" /></label>
            <label class="form-row"><span>Rule Name *</span><input v-model="draft.ruleName" maxlength="50" /></label>
            <label class="form-row"><span>Description</span><textarea v-model="draft.description" maxlength="255" rows="2" /></label>
            <label class="form-row"><span>Define Type</span><select v-model="draft.sourceMode" @change="draft.defineType = draft.sourceMode === 'general' ? 0 : 1"><option value="general">General Rule</option><option value="script">Rule Script</option></select></label>
            <label class="form-row"><span>Send Mail</span><select v-model.number="draft.sendMail"><option :value="0">No</option><option :value="1">Yes</option></select></label>
            <div class="form-row">
              <span>Hold Disp Group</span>
              <div class="lookup-fields"><input v-model="draft.holdDispGroup" maxlength="50" /><button class="button" type="button" @click="groupPickerOpen = true">選擇</button></div>
            </div>
          </fieldset>

          <fieldset v-if="draft.sourceMode === 'general'" class="data-group">
            <legend>General Rule · Edit Rule Detail</legend>
            <p class="helper-text">選一個事件根節點，再勾選條件並輸入值。下面皆為 OPP01 DEV 合成基礎，並非從 CPDefaultRuleBasis 讀取。</p>
            <div class="basis-list">
              <label v-for="basis in defaultBasis.filter((item) => item.defRuleId === item.refRuleId)" :key="basis.defRuleId" class="basis-root">
                <input type="radio" name="cp-rule-root" :checked="draft.ruleSource === basis.defRuleId" @change="chooseRoot(basis)" />
                <span>{{ basis.category }} · {{ basis.name }}</span>
                <code>{{ basis.defRuleId }}</code>
              </label>
            </div>
            <div v-if="currentRoot" class="condition-area">
              <strong>{{ currentRoot.category }} 條件</strong>
              <label v-for="basis in currentConditions" :key="basis.defRuleId" class="condition-option">
                <input
                  type="checkbox"
                  :checked="draft.conditions.some((item) => item.defRuleId === basis.defRuleId)"
                  @change="toggleCondition(basis, ($event.target as HTMLInputElement).checked)"
                />
                <span>{{ basis.name }}</span>
                <code>{{ basis.defRuleId }}</code>
              </label>
              <div class="table-scroll condition-scroll">
                <table class="condition-grid">
                  <thead><tr><th>Item No</th><th>Def Rule ID</th><th>Condition Value</th><th></th></tr></thead>
                  <tbody>
                    <tr v-for="item in draft.conditions" :key="item.defRuleId">
                      <td>{{ item.itemNo }}</td><td>{{ item.defRuleId }}</td>
                      <td><input v-model="item.condValue" :aria-label="'Condition value ' + item.defRuleId" /></td>
                      <td><button class="text-button" type="button" @click="removeCondition(item.defRuleId)">移除</button></td>
                    </tr>
                    <tr v-if="!draft.conditions.length"><td colspan="4" class="empty-cell">尚未勾選條件；事件根節點仍會用於 DEV 預覽。</td></tr>
                  </tbody>
                </table>
              </div>
            </div>
            <label class="form-row"><span>Rule Type</span><input :value="typeName(draft.ruleType)" disabled /></label>
            <label class="form-row"><span>Rule Mode</span><input :value="modeName(draft.ruleMode)" disabled /></label>
            <label v-if="draft.ruleMode !== 0" class="form-row"><span>Mode Qty</span><input :value="effectiveModeQty" type="number" min="1" max="99" disabled /></label>
            <div class="script-preview"><strong>合成 RuleScript 預覽</strong><code>{{ effectiveScript }}</code></div>
          </fieldset>

          <fieldset v-else class="data-group">
            <legend>Rule Script</legend>
            <p class="helper-text">與來源一致提供 Lot、Component、Continuous、Accumulator；腳本文字只在頁面保存，不會執行。</p>
            <div class="profile-list">
              <label><input type="radio" name="cp-script-profile" :checked="draft.scriptProfile === 'lot'" @change="setScriptProfile('lot')" /> Lot</label>
              <label><input type="radio" name="cp-script-profile" :checked="draft.scriptProfile === 'component'" @change="setScriptProfile('component')" /> Component</label>
              <label><input type="radio" name="cp-script-profile" :checked="draft.scriptProfile === 'continuous'" @change="setScriptProfile('continuous')" /> Continuous</label>
              <label><input type="radio" name="cp-script-profile" :checked="draft.scriptProfile === 'accumulator'" @change="setScriptProfile('accumulator')" /> Accumulator</label>
            </div>
            <label v-if="draft.scriptProfile === 'continuous' || draft.scriptProfile === 'accumulator'" class="form-row">
              <span>{{ draft.scriptProfile === 'continuous' ? 'Continuous' : 'Accumulator' }} Qty *</span>
              <input v-model.number="draft.ruleModeQty" type="number" min="1" max="99" />
            </label>
            <label class="form-row script-row"><span>Rule Script *</span><textarea v-model="draft.ruleScript" maxlength="3000" rows="7" /></label>
            <label class="form-row"><span>Rule Type</span><input :value="typeName(draft.ruleType)" disabled /></label>
            <label class="form-row"><span>Rule Mode</span><input :value="modeName(draft.ruleMode)" disabled /></label>
          </fieldset>

          <fieldset class="audit-group">
            <legend>建立資訊</legend>
            <label><span>Creator</span><input :value="editing?.creator || currentUserNo || 'DEVUSER'" disabled /></label>
            <label><span>Create Date</span><input :value="editing ? displayDate(editing.createDate) : '儲存時建立 DEV 時間'" disabled /></label>
          </fieldset>
          <p v-if="error" class="message error" role="alert">{{ error }}</p>
          <footer class="dialog-actions">
            <button class="button primary" :disabled="busy" @click="saveForm">確定</button>
            <button class="button" :disabled="busy" @click="closeForm">關閉</button>
          </footer>
        </section>
      </div>

      <div v-if="groupPickerOpen" class="dialog-backdrop nested-backdrop" @click.self="groupPickerOpen = false">
        <section class="lookup-dialog" role="dialog" aria-modal="true" aria-labelledby="cp-group-title">
          <h2 id="cp-group-title">Hold Disp Group · DEV</h2>
          <div class="lookup-list"><button v-for="group in groups" :key="group" class="lookup-item" @click="draft.holdDispGroup = group; groupPickerOpen = false">{{ group }}</button></div>
          <footer class="dialog-actions"><button class="button" @click="groupPickerOpen = false">關閉</button></footer>
        </section>
      </div>
      <div v-if="deleteTargets.length" class="dialog-backdrop" @click.self="deleteTargets = []">
        <section class="lookup-dialog" role="dialog" aria-modal="true" aria-labelledby="cp-delete-title">
          <h2 id="cp-delete-title">確認刪除 DEV 法則</h2>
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
.cp-rule-page{height:100%;min-height:0;display:flex;flex-direction:column;gap:12px;color:#263445}.page-title{display:flex;align-items:baseline;gap:14px}.page-title h1{margin:0;font-size:21px}.page-title span,.helper-text{color:#68788b;font-size:12px}.query-panel{display:flex;align-items:end;gap:10px;padding:12px;background:#f5f8fb;border:1px solid #dce3eb;border-radius:6px}.query-panel label{display:grid;gap:4px;font-size:12px}.query-panel input,.form-row>input,.form-row textarea,.form-row select,.lookup-fields input{min-width:190px;padding:7px 9px;border:1px solid #bcc8d5;border-radius:4px;font:inherit}.query-panel input{width:260px}.button{padding:7px 12px;border:1px solid #aebdcb;border-radius:4px;background:#fff;color:#263445;cursor:pointer}.button:disabled{opacity:.5;cursor:not-allowed}.button.primary{background:#145c8c;border-color:#145c8c;color:#fff}.button.danger{color:#a12b25}.dev-note{margin:0;padding:9px 12px;background:#fff7dc;border:1px solid #ecd58e;border-radius:4px;color:#725800;font-size:12px}.message{margin:0;padding:8px 10px;background:#eaf5ed;border-radius:4px;color:#255b36}.message.error{background:#fff0ef;color:#9b2720}.master-screen{display:grid;grid-template-columns:minmax(0,1fr) 132px;gap:12px;flex:1;min-height:0}.grid-panel{display:flex;flex-direction:column;min-height:0;border:1px solid #d5dee7;border-radius:6px;background:#fff}.table-scroll{overflow:auto;min-height:0}.data-grid,.condition-grid{width:100%;border-collapse:collapse;font-size:12px}.data-grid th,.data-grid td,.condition-grid th,.condition-grid td{padding:8px;border-bottom:1px solid #e5eaf0;text-align:left;vertical-align:top}.data-grid th,.condition-grid th{position:sticky;top:0;background:#f0f4f8;white-space:nowrap;z-index:1}.data-grid tbody tr{cursor:pointer}.data-grid tbody tr.selected{background:#e9f3fb}.data-grid tbody tr.active{outline:1px solid #3985b5;outline-offset:-1px}.script-cell{max-width:240px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}.grid-footer{padding:7px 10px;border-top:1px solid #e5eaf0;color:#68788b;font-size:12px}.empty-cell{text-align:center!important;color:#7a8796}.action-panel{display:flex;flex-direction:column;gap:8px}.close-grid{margin-top:auto}.dialog-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:#13233480}.definition-dialog,.lookup-dialog{width:min(900px,96vw);max-height:92vh;overflow:auto;padding:18px;background:#fff;border-radius:8px;box-shadow:0 18px 48px #0004}.definition-dialog h2,.lookup-dialog h2{margin:0 0 8px;font-size:18px}.data-group,.audit-group{margin:0 0 12px;padding:12px;border:1px solid #d5dee7;border-radius:5px}.data-group legend,.audit-group legend{padding:0 5px;font-size:13px;font-weight:700}.form-row{display:grid;grid-template-columns:140px minmax(0,1fr);align-items:center;gap:10px;margin:8px 0;font-size:12px}.form-row>input,.form-row textarea,.form-row select{width:100%;box-sizing:border-box}.form-row textarea{resize:vertical}.script-row textarea{min-height:110px}.lookup-fields{display:flex;gap:6px}.lookup-fields input{flex:1}.basis-list{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:7px;margin:10px 0}.basis-root,.condition-option{display:grid;grid-template-columns:18px 1fr;gap:4px;padding:8px;border:1px solid #e0e6ed;border-radius:4px;font-size:12px}.basis-root input,.condition-option input{grid-row:span 2;align-self:start}.basis-root code,.condition-option code{color:#68788b;font-size:10px}.condition-area{margin:10px 0}.condition-option{margin-top:6px}.condition-scroll{max-height:190px;margin-top:8px;border:1px solid #e5eaf0}.condition-grid input{width:100%;box-sizing:border-box;padding:6px;border:1px solid #bcc8d5;border-radius:4px}.script-preview{display:grid;gap:6px;margin-top:12px;padding:10px;background:#f5f8fb;border:1px solid #dce3eb;border-radius:4px;font-size:12px}.script-preview code{white-space:pre-wrap;overflow-wrap:anywhere}.profile-list{display:flex;flex-wrap:wrap;gap:12px;margin:8px 0}.profile-list label{display:flex;align-items:center;gap:5px;font-size:12px}.audit-group{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:8px}.audit-group label{display:grid;gap:4px;font-size:11px;color:#68788b}.audit-group input{padding:6px;border:1px solid #d6dde5;border-radius:4px;background:#f7f9fb;color:#526171}.text-button{border:0;background:none;color:#9b2720;cursor:pointer}.dialog-actions{display:flex;justify-content:flex-end;gap:8px;margin-top:14px}.nested-backdrop{z-index:1010}.lookup-dialog{width:min(420px,94vw)}.lookup-list{display:grid;gap:6px}.lookup-item{padding:9px;text-align:left;border:1px solid #d5dee7;border-radius:4px;background:#fff;cursor:pointer}.lookup-item:hover{background:#eff6fb}@media(max-width:960px){.master-screen{grid-template-columns:1fr}.action-panel{flex-direction:row;flex-wrap:wrap}.close-grid{margin-top:0}.basis-list,.audit-group{grid-template-columns:1fr}.page-title{align-items:flex-start;flex-direction:column;gap:4px}}
</style>
