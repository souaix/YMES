<script setup lang="ts">
import { computed, nextTick, ref, watch } from 'vue'

type Scalar = string | number | null
type TargetState = -1 | 0 | 1 | 2
type Step = 'functions' | 'condition' | 'preview'

interface IssueFunction {
  moduleNo: string
  functionNo: string
  functionName: string
  issueTable: string
}

interface MockRecord {
  id: string
  values: Record<string, Scalar>
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const isDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const issueFunctions: IssueFunction[] = [
  { moduleNo: 'DEV', functionNo: 'DEV-MO-ISSUE', functionName: '工單簽核示例（合成資料）', issueTable: 'TBLOEMOBASIS' },
  { moduleNo: 'DEV', functionNo: 'DEV-RO-ISSUE', functionName: '收料單簽核示例（合成資料）', issueTable: 'TBLOEROBASIS' },
]

const tableFields: Record<string, string[]> = {
  TBLOEMOBASIS: ['MONO', 'RONO', 'ITEMNO', 'MOSTATE', 'MOQTY', 'PRODUCTNO', 'ISSUESTATE', 'CREATOR', 'CREATEDATE', 'REVISER', 'REVISEDATE', 'DATASTAMP'],
  TBLOEROBASIS: ['RONO', 'CUSTOMERNO', 'DESCRIPTION', 'ISSUESTATE', 'ROSTATE', 'DUEDATE', 'CREATOR', 'CREATEDATE', 'REVISER', 'REVISEDATE', 'DATASTAMP'],
}

const seedRecords: Record<string, MockRecord[]> = {
  TBLOEMOBASIS: [
    { id: 'mo-001', values: { MONO: 'MO26120101', RONO: 'RO26112903', ITEMNO: 1, MOSTATE: 0, MOQTY: 240, PRODUCTNO: 'P-AX220', ISSUESTATE: 0, CREATOR: '11019', CREATEDATE: '2026-12-01 09:12:00', REVISER: null, REVISEDATE: null, DATASTAMP: 4 } },
    { id: 'mo-002', values: { MONO: 'MO26120102', RONO: 'RO26112904', ITEMNO: 1, MOSTATE: 0, MOQTY: 120, PRODUCTNO: 'P-AX225', ISSUESTATE: 1, CREATOR: '22008', CREATEDATE: '2026-12-01 10:28:00', REVISER: '33012', REVISEDATE: '2026-12-01 11:03:00', DATASTAMP: 2 } },
    { id: 'mo-003', values: { MONO: 'MO26120201', RONO: 'RO26113007', ITEMNO: 2, MOSTATE: 1, MOQTY: 80, PRODUCTNO: 'P-BK410', ISSUESTATE: 2, CREATOR: '11019', CREATEDATE: '2026-12-02 08:47:00', REVISER: '22008', REVISEDATE: '2026-12-02 09:10:00', DATASTAMP: 7 } },
    { id: 'mo-004', values: { MONO: 'MO26120202', RONO: 'RO26113008', ITEMNO: 1, MOSTATE: 0, MOQTY: 60, PRODUCTNO: 'P-AX220', ISSUESTATE: -1, CREATOR: '33012', CREATEDATE: '2026-12-02 13:21:00', REVISER: null, REVISEDATE: null, DATASTAMP: 1 } },
  ],
  TBLOEROBASIS: [
    { id: 'ro-001', values: { RONO: 'RO26112903', CUSTOMERNO: 'CUST-1001', DESCRIPTION: '首批原料收料', ISSUESTATE: 0, ROSTATE: 0, DUEDATE: '2026-12-05 00:00:00', CREATOR: '11019', CREATEDATE: '2026-11-29 08:30:00', REVISER: null, REVISEDATE: null, DATASTAMP: 0 } },
    { id: 'ro-002', values: { RONO: 'RO26112904', CUSTOMERNO: 'CUST-1008', DESCRIPTION: '補料收料', ISSUESTATE: 1, ROSTATE: 0, DUEDATE: '2026-12-06 00:00:00', CREATOR: '22008', CREATEDATE: '2026-11-29 11:52:00', REVISER: '33012', REVISEDATE: '2026-11-30 14:16:00', DATASTAMP: 3 } },
    { id: 'ro-003', values: { RONO: 'RO26113007', CUSTOMERNO: 'CUST-1001', DESCRIPTION: '試產批收料', ISSUESTATE: 2, ROSTATE: 1, DUEDATE: '2026-12-08 00:00:00', CREATOR: '11019', CREATEDATE: '2026-11-30 09:02:00', REVISER: '22008', REVISEDATE: '2026-12-01 10:22:00', DATASTAMP: 6 } },
    { id: 'ro-004', values: { RONO: 'RO26113008', CUSTOMERNO: 'CUST-1014', DESCRIPTION: '退料重收', ISSUESTATE: -1, ROSTATE: 0, DUEDATE: '2026-12-09 00:00:00', CREATOR: '33012', CREATEDATE: '2026-11-30 16:45:00', REVISER: null, REVISEDATE: null, DATASTAMP: 1 } },
  ],
}
function makeRecords(): Record<string, MockRecord[]> {
  return Object.fromEntries(Object.entries(seedRecords).map(([table, rows]) => [table, rows.map((row) => ({ id: row.id, values: { ...row.values } }))]))
}
const mockRecords = ref<Record<string, MockRecord[]>>(makeRecords())

const targetStates: Array<{ value: TargetState; label: string }> = [
  { value: 0, label: 'Unfrozen' },
  { value: 1, label: 'Pending' },
  { value: 2, label: 'Active' },
  { value: -1, label: 'Unused' },
]

const conditionTokens = [
  { label: '(', value: '(' }, { label: ')', value: ')' }, { label: 'NOT', value: 'NOT ' },
  { label: 'AND', value: 'AND ' }, { label: 'OR', value: 'OR ' }, { label: '=', value: '=' },
  { label: '<>', value: '<>' }, { label: '>', value: '>' }, { label: '<', value: '<' },
]
const step = ref<Step>('functions')
const moduleFilter = ref('')
const functionSearch = ref('')
const selectedFunctionNo = ref('')
const selectedField = ref('MONO')
const conditionText = ref('')
const conditionError = ref('')
const notice = ref('DEV 合成資料；預覽及狀態變更只修改瀏覽器記憶體。')
const previewIds = ref<string[]>([])
const selectedIds = ref<string[]>([])
const targetState = ref<TargetState | null>(null)
const confirmOpen = ref(false)
const conditionInput = ref<HTMLTextAreaElement | null>(null)
type ChangeSnapshot = { functionNo: string; table: string; state: TargetState; ids: string[]; fingerprint: string }
const changeSnapshot = ref<ChangeSnapshot | null>(null)

function resetPreview(): void {
  mockRecords.value = makeRecords(); step.value = 'functions'; moduleFilter.value = ''; functionSearch.value = ''
  selectedFunctionNo.value = ''; selectedField.value = 'MONO'; conditionText.value = ''; conditionError.value = ''
  previewIds.value = []; selectedIds.value = []; targetState.value = null; confirmOpen.value = false; changeSnapshot.value = null
  notice.value = 'DEV 合成資料；預覽及狀態變更只修改瀏覽器記憶體。'
}
watch([isDevelopmentPreview, () => props.currentUserNo], resetPreview, { flush: 'sync' })

const visibleFunctions = computed(() => issueFunctions.filter((item) => {
  if (moduleFilter.value && item.moduleNo !== moduleFilter.value) return false
  const search = functionSearch.value.trim().toLowerCase()
  return !search || [item.moduleNo, item.functionNo, item.functionName, item.issueTable].some((value) => value.toLowerCase().includes(search))
}))
const selectedFunction = computed(() => issueFunctions.find((item) => item.functionNo === selectedFunctionNo.value) || null)
const availableFields = computed(() => selectedFunction.value ? tableFields[selectedFunction.value.issueTable] || [] : [])
const currentRecords = computed(() => selectedFunction.value ? mockRecords.value[selectedFunction.value.issueTable] || [] : [])
const previewRecords = computed(() => currentRecords.value.filter((row) => previewIds.value.includes(row.id)))
const selectedCount = computed(() => previewRecords.value.filter((row) => selectedIds.value.includes(row.id)).length)
const targetStateLabel = computed(() => targetStates.find((item) => item.value === targetState.value)?.label || '')
const previewExpression = computed(() => conditionText.value.trim() || 'ISSUESTATE IS NOT NULL')
watch([moduleFilter, functionSearch], () => {
  if (selectedFunctionNo.value && !visibleFunctions.value.some((item) => item.functionNo === selectedFunctionNo.value)) {
    selectedFunctionNo.value = ''; previewIds.value = []; selectedIds.value = []; targetState.value = null
  }
}, { flush: 'sync' })
watch(conditionText, () => { previewIds.value = []; selectedIds.value = []; confirmOpen.value = false; changeSnapshot.value = null }, { flush: 'sync' })

function validExpressionStructure(expression: string): boolean {
  if (expression.length > 512) return false
  let depth = 0
  let quoted = false
  for (let i = 0; i < expression.length; i += 1) {
    if (expression[i] === "'" && quoted && expression[i + 1] === "'") { i += 1; continue }
    if (expression[i] === "'") { quoted = !quoted; continue }
    if (quoted) continue
    if (expression[i] === '(' && ++depth > 32) return false
    if (expression[i] === ')' && --depth < 0) return false
  }
  return !quoted && depth === 0
}

function stateLabel(value: Scalar): string {
  if (value === -1) return 'Unused'
  if (value === 0) return 'Unfrozen'
  if (value === 1) return 'Pending'
  if (value === 2) return 'Active'
  return value === null ? 'NULL' : String(value)
}

function displayValue(field: string, value: Scalar): string {
  if (field === 'ISSUESTATE') return stateLabel(value)
  return value === null ? '' : String(value)
}

function splitTopLevel(expression: string, keyword: 'AND' | 'OR'): string[] {
  const pieces: string[] = []
  let depth = 0
  let inQuote = false
  let start = 0
  for (let i = 0; i < expression.length; i += 1) {
    const char = expression[i]
    if (char === "'" && inQuote && expression[i + 1] === "'") {
      i += 1
      continue
    }
    if (char === "'") {
      inQuote = !inQuote
      continue
    }
    if (inQuote) continue
    if (char === '(') depth += 1
    else if (char === ')') depth -= 1
    if (depth !== 0 || expression.slice(i, i + keyword.length).toUpperCase() !== keyword) continue
    const before = i === 0 ? ' ' : expression[i - 1]
    const after = i + keyword.length >= expression.length ? ' ' : expression[i + keyword.length]
    if (/[A-Z0-9_]/i.test(before) || /[A-Z0-9_]/i.test(after)) continue
    pieces.push(expression.slice(start, i).trim())
    i += keyword.length - 1
    start = i + 1
  }
  if (pieces.length) pieces.push(expression.slice(start).trim())
  return pieces
}

function stripOuterParentheses(expression: string): string {
  let result = expression.trim()
  while (result.startsWith('(') && result.endsWith(')')) {
    let depth = 0
    let inQuote = false
    let enclosesWholeExpression = true
    for (let i = 0; i < result.length; i += 1) {
      const char = result[i]
      if (char === "'" && inQuote && result[i + 1] === "'") {
        i += 1
        continue
      }
      if (char === "'") inQuote = !inQuote
      if (inQuote) continue
      if (char === '(') depth += 1
      if (char === ')') depth -= 1
      if (depth === 0 && i < result.length - 1) {
        enclosesWholeExpression = false
        break
      }
    }
    if (!enclosesWholeExpression) break
    result = result.slice(1, -1).trim()
  }
  return result
}

function parseLiteral(raw: string): Scalar {
  const value = raw.trim()
  if (value.startsWith("'") && value.endsWith("'")) {
    const text = value.slice(1, -1).replace(/''/g, "'")
    return text === '' ? null : text
  }
  if (/^[+-]?\d+(?:\.\d+)?$/.test(value) && Number.isFinite(Number(value))) return Number(value)
  if (value.toUpperCase() === 'NULL') return null
  if (value.toUpperCase() === 'TRUE') return 'TRUE'
  if (value.toUpperCase() === 'FALSE') return 'FALSE'
  throw new Error('DEV 預覽只接受單引號文字、數字或 NULL。')
}

// NULL comparisons produce UNKNOWN, which is preserved through NOT / AND / OR.
type ConditionResult = boolean | null
function compareValues(left: Scalar, right: Scalar, operator: string): ConditionResult {
  if (left === null || right === null) return null
  const leftNumber = typeof left === 'number' ? left : Number(left)
  const rightNumber = typeof right === 'number' ? right : Number(right)
  const numeric = typeof left === 'number' && typeof right === 'number'
  const leftText = String(left)
  const rightText = String(right)
  if (operator === '=') return numeric ? leftNumber === rightNumber : leftText === rightText
  if (operator === '<>') return numeric ? leftNumber !== rightNumber : leftText !== rightText
  if (operator === '>') return numeric ? leftNumber > rightNumber : leftText > rightText
  if (operator === '<') return numeric ? leftNumber < rightNumber : leftText < rightText
  if (operator === '>=') return numeric ? leftNumber >= rightNumber : leftText >= rightText
  if (operator === '<=') return numeric ? leftNumber <= rightNumber : leftText <= rightText
  return false
}

function matchesCondition(rawExpression: string, row: MockRecord): ConditionResult {
  const expression = stripOuterParentheses(rawExpression)
  const ors = splitTopLevel(expression, 'OR')
  if (ors.length) {
    const results = ors.map((part) => matchesCondition(part, row))
    return results.includes(true) ? true : results.includes(null) ? null : false
  }
  const ands = splitTopLevel(expression, 'AND')
  if (ands.length) {
    const results = ands.map((part) => matchesCondition(part, row))
    return results.includes(false) ? false : results.includes(null) ? null : true
  }
  if (/^NOT\b/i.test(expression)) {
    const result = matchesCondition(expression.replace(/^NOT\b/i, '').trim(), row)
    return result === null ? null : !result
  }

  const isNull = expression.match(/^([A-Z_][A-Z0-9_]*)\s+IS\s+(NOT\s+)?NULL$/i)
  if (isNull) {
    const field = isNull[1].toUpperCase()
    if (!Object.prototype.hasOwnProperty.call(row.values, field)) throw new Error('欄位不存在於此 DEV 範例：' + field)
    return isNull[2] ? row.values[field] !== null : row.values[field] === null
  }

  const comparison = expression.match(/^([A-Z_][A-Z0-9_]*)\s*(>=|<=|<>|=|>|<)\s*(.+)$/i)
  if (!comparison) throw new Error('DEV 預覽支援欄位比較、IS NULL、AND／OR、NOT 與括號。')
  const field = comparison[1].toUpperCase()
  if (!Object.prototype.hasOwnProperty.call(row.values, field)) throw new Error('欄位不存在於此 DEV 範例：' + field)
  return compareValues(row.values[field], parseLiteral(comparison[3]), comparison[2])
}

function selectFunction(functionNo: string): void {
  if (!isDevelopmentPreview.value || confirmOpen.value || !visibleFunctions.value.some((item) => item.functionNo === functionNo)) return
  selectedFunctionNo.value = functionNo
  const nextFunction = issueFunctions.find((item) => item.functionNo === functionNo)
  selectedField.value = nextFunction ? (tableFields[nextFunction.issueTable] || [])[0] || '' : ''
  conditionText.value = ''
  conditionError.value = ''
  selectedIds.value = []
  previewIds.value = []
  targetState.value = null
}

function nextToCondition(): void {
  if (!isDevelopmentPreview.value || confirmOpen.value) return
  if (!selectedFunction.value || !visibleFunctions.value.some((item) => item.functionNo === selectedFunctionNo.value)) {
    notice.value = '請先選擇一個含 IssueTable 的功能。'
    return
  }
  step.value = 'condition'
  conditionError.value = ''
  notice.value = selectedFunction.value.issueTable + '；請輸入篩選條件後預覽受影響資料。'
}

function insertCondition(text: string): void {
  if (!isDevelopmentPreview.value || confirmOpen.value || step.value !== 'condition') return
  const input = conditionInput.value
  const start = input?.selectionStart ?? conditionText.value.length
  const end = input?.selectionEnd ?? conditionText.value.length
  conditionText.value = conditionText.value.slice(0, start) + text + conditionText.value.slice(end)
  conditionError.value = ''
  void nextTick(() => {
    if (!conditionInput.value) return
    conditionInput.value.focus()
    const position = start + text.length
    conditionInput.value.setSelectionRange(position, position)
  })
}

function insertQuoteSpace(): void { insertCondition("' '") }

function preview(): void {
  if (!isDevelopmentPreview.value || confirmOpen.value || !selectedFunction.value) return
  previewIds.value = []; selectedIds.value = []
  conditionError.value = ''
  try {
    if (!validExpressionStructure(previewExpression.value)) throw new Error('條件括號、引號或長度無效。')
    previewIds.value = currentRecords.value.filter((row) => matchesCondition(previewExpression.value, row) === true).map((row) => row.id)
    selectedIds.value = []
    step.value = 'preview'
    notice.value = '預覽完成：' + previewIds.value.length + ' 筆合成資料符合條件。請勾選要變更的列。'
  } catch (error) {
    conditionError.value = error instanceof Error ? error.message : '條件格式無法解析。'
  }
}

function toggleRow(id: string): void {
  if (!isDevelopmentPreview.value || confirmOpen.value || !previewRecords.value.some((row) => row.id === id)) return
  selectedIds.value = selectedIds.value.includes(id)
    ? selectedIds.value.filter((item) => item !== id)
    : [...selectedIds.value, id]
}

function selectAll(): void { if (isDevelopmentPreview.value && !confirmOpen.value) selectedIds.value = previewRecords.value.map((row) => row.id) }
function unselectAll(): void { if (isDevelopmentPreview.value && !confirmOpen.value) selectedIds.value = [] }

function changeFingerprint(): string {
  return JSON.stringify([selectedFunctionNo.value, previewExpression.value, previewIds.value, selectedIds.value, targetState.value, currentRecords.value])
}

function requestChange(): void {
  if (!isDevelopmentPreview.value || confirmOpen.value || step.value !== 'preview' || !selectedFunction.value) return
  if (targetState.value === null) {
    notice.value = '請選擇要變更成的 IssueState。'
    return
  }
  if (!selectedCount.value) {
    notice.value = '請至少勾選一筆預覽資料。'
    return
  }
  changeSnapshot.value = { functionNo: selectedFunction.value.functionNo, table: selectedFunction.value.issueTable, state: targetState.value,
    ids: previewRecords.value.filter((row) => selectedIds.value.includes(row.id)).map((row) => row.id), fingerprint: changeFingerprint() }
  confirmOpen.value = true
}

function confirmChange(): void {
  const snapshot = changeSnapshot.value
  if (!isDevelopmentPreview.value || !confirmOpen.value || !snapshot || !selectedFunction.value ||
      snapshot.functionNo !== selectedFunction.value.functionNo || snapshot.table !== selectedFunction.value.issueTable ||
      snapshot.state !== targetState.value || snapshot.fingerprint !== changeFingerprint()) {
    confirmOpen.value = false; changeSnapshot.value = null
    notice.value = '預覽或目標已變更，請重新確認。'; return
  }
  const now = new Date().toLocaleString('sv-SE', { hour12: false })
  const table = snapshot.table
  mockRecords.value[table] = currentRecords.value.map((row) => {
    if (!snapshot.ids.includes(row.id)) return row
    const values: Record<string, Scalar> = { ...row.values, ISSUESTATE: snapshot.state, REVISER: 'DEV-USER', REVISEDATE: now }
    if (typeof values.DATASTAMP === 'number') values.DATASTAMP += 1
    if (table === 'TBLOEMOBASIS') values.MOSTATE = 0
    if (table === 'TBLOEROBASIS') values.ROSTATE = 0
    return { ...row, values }
  })
  const changed = snapshot.ids.length
  confirmOpen.value = false
  changeSnapshot.value = null
  selectedIds.value = []
  preview()
  notice.value = 'DEV 模擬完成：' + changed + ' 筆已改為 ' + targetStateLabel.value + '；附帶欄位只更新合成資料。'
}

function backToFunctions(): void {
  if (!isDevelopmentPreview.value || confirmOpen.value) return
  step.value = 'functions'
  conditionText.value = ''
  conditionError.value = ''
}
</script>

<template>
  <main v-if="isDevelopmentPreview" class="issue-change-page">
    <div :inert="confirmOpen">
    <header class="page-head">
      <div><p class="eyebrow">SYS SS502 · ISSUE CHANGE</p><h1>更改簽核狀態</h1><p>依功能設定的 IssueTable 篩選資料、預覽影響列，再模擬狀態變更。</p></div>
      <button class="close-button" @click="emit('close')">Close</button>
    </header>

    <p class="dev-banner">{{ notice }}<span>此畫面只使用 DEV 合成資料，不連線服務或資料庫。</span></p>

    <section v-if="step === 'functions'" class="panel">
      <div class="section-head"><div><h2>1. 選擇功能</h2><p>正式畫面列出 IssueOption=1 且已設定 IssueTable 的功能。</p></div><div class="function-tools"><label>Module No<select v-model="moduleFilter"><option value="">All</option><option value="DEV">DEV Sample</option></select></label><label>Find<input v-model="functionSearch" placeholder="Function／Table"></label></div></div>
      <div class="table-wrap function-table"><table><thead><tr><th>ModuleNo</th><th>FunctionNo</th><th>FunctionName</th><th>IssueTable</th></tr></thead><tbody>
        <tr v-for="item in visibleFunctions" :key="item.functionNo" :class="{ selected: selectedFunctionNo === item.functionNo }" @click="selectFunction(item.functionNo)">
          <td>{{ item.moduleNo }}</td><td>{{ item.functionNo }}</td><td>{{ item.functionName }}</td><td>{{ item.issueTable }}</td>
        </tr>
      </tbody></table></div>
      <div class="actions"><span class="helper">選取功能後載入該表欄位清單。</span><button class="primary" @click="nextToCondition">Next</button><button @click="emit('close')">Close</button></div>
    </section>

    <section v-else-if="step === 'condition'" class="panel">
      <div class="section-head"><div><h2>2. 輸入篩選條件</h2><p>{{ selectedFunction?.functionName }} · {{ selectedFunction?.issueTable }}</p></div><button @click="backToFunctions">Back</button></div>
      <div class="condition-layout">
        <label class="field-picker">Field Name<select v-model="selectedField"><option v-for="field in availableFields" :key="field" :value="field">{{ field }}</option></select></label>
        <button @click="insertCondition(selectedField + ' ')">Add Field</button>
      </div>
      <div class="condition-tools">
        <button v-for="token in conditionTokens" :key="token.label" @click="insertCondition(token.value)">{{ token.label }}</button>
        <button @click="insertQuoteSpace">' '</button>
      </div>
      <label class="condition-editor">Condition<textarea ref="conditionInput" v-model="conditionText" rows="5" spellcheck="false" placeholder="例如：ISSUESTATE = 0 AND MONO = 'MO26120101'"></textarea></label>
      <p class="helper">留白時依來源預設 ISSUESTATE IS NOT NULL。DEV parser 支援欄位比較、IS NULL、AND／OR、NOT 與括號；不執行 SQL。</p>
      <p v-if="conditionError" class="error">{{ conditionError }}</p>
      <div class="actions"><button @click="backToFunctions">Back</button><span class="spacer"></span><button class="primary" @click="preview">Next · Preview</button><button @click="emit('close')">Close</button></div>
    </section>

    <section v-else class="panel preview-panel">
      <div class="section-head"><div><h2>3. 受影響資料預覽</h2><p>{{ selectedFunction?.issueTable }} · 條件：<code>{{ previewExpression }}</code></p></div><button @click="step = 'condition'">Back</button></div>
      <div class="target-row">
        <fieldset><legend>Change To</legend><label v-for="item in targetStates" :key="item.value"><input v-model="targetState" type="radio" name="issue-state-target" :value="item.value"><span>{{ item.label }}</span><small>{{ item.value }}</small></label></fieldset>
        <div class="selection-tools"><strong>{{ selectedCount }} / {{ previewRecords.length }}</strong><span>已選取列</span><button @click="selectAll">Select All</button><button @click="unselectAll">Unselect All</button></div>
      </div>
      <div class="table-wrap preview-table"><table><thead><tr><th class="choice-col">Choice</th><th v-for="field in availableFields.filter((item) => item !== 'DATASTAMP')" :key="field">{{ field }}</th></tr></thead><tbody>
        <tr v-for="row in previewRecords" :key="row.id" :class="{ checked: selectedIds.includes(row.id) }">
          <td><input type="checkbox" :checked="selectedIds.includes(row.id)" :aria-label="'選取 ' + row.id" @change="toggleRow(row.id)"></td>
          <td v-for="field in availableFields.filter((item) => item !== 'DATASTAMP')" :key="field" :class="{ state: field === 'ISSUESTATE' }">{{ displayValue(field, row.values[field]) }}</td>
        </tr>
        <tr v-if="!previewRecords.length"><td :colspan="availableFields.length" class="empty">沒有符合條件的合成資料。</td></tr>
      </tbody></table></div>
      <div class="actions"><button @click="step = 'condition'">Back</button><span class="helper">DataStamp 隱藏於預覽欄位。</span><span class="spacer"></span><button class="primary" :disabled="!selectedCount" @click="requestChange">Confirm Change</button><button @click="emit('close')">Close</button></div>
    </section>

    </div>
    <div v-if="confirmOpen" class="overlay" role="presentation">
      <section class="confirm-dialog" role="dialog" aria-modal="true" aria-labelledby="confirm-title">
        <p class="eyebrow">DEV MOCK ONLY</p><h2 id="confirm-title">確認模擬簽核狀態變更</h2>
        <p>將 {{ selectedCount }} 筆 {{ selectedFunction?.issueTable }} 合成資料改為 <strong>{{ targetStateLabel }}</strong>。</p>
        <p>確認目標（DEV 識別）：{{ changeSnapshot?.ids.join('、') }}</p>
        <p class="helper">來源程式會逐筆呼叫變更服務；本 DEV 預覽只在瀏覽器記憶體修改合成列。</p>
        <div class="actions"><button @click="confirmOpen = false; changeSnapshot = null">Cancel</button><button class="primary" @click="confirmChange">Confirm</button></div>
      </section>
    </div>
  </main>
  <main v-else class="preview-off">此模組只提供 DEV 假資料預覽。</main>
</template>

<style scoped>
.issue-change-page{height:100%;overflow:auto;padding:22px 25px;background:#f2f5f8;color:#26394b;font:13px/1.45 "Segoe UI",Arial,sans-serif}
.page-head,.section-head,.actions,.target-row{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-head{margin-bottom:12px}.page-head h1{margin:2px 0;font-size:25px}.page-head p{margin:3px 0;color:#728395}.eyebrow{margin:0;color:#71889b;font-size:10px;font-weight:800;letter-spacing:.13em}
button,select,textarea{font:inherit}button{border:1px solid #c8d3dc;border-radius:5px;background:white;color:#344d62;padding:7px 12px;cursor:pointer}button:hover:not(:disabled){background:#f5f9fb}button:disabled{opacity:.48;cursor:not-allowed}.primary{border-color:#2875a9;background:#2875a9;color:white}.primary:hover:not(:disabled){background:#21668f}.close-button{align-self:flex-start}
.dev-banner{display:flex;flex-direction:column;gap:3px;margin:8px 0 13px;padding:9px 12px;border:1px solid #c7d9e5;border-radius:6px;background:#eaf3f8;color:#3f6179;font-size:11px}.dev-banner span{color:#6d8597;font-size:10px}
.panel{padding:16px;border:1px solid #d6dfe6;border-radius:7px;background:white;box-shadow:0 2px 8px #29445b0a}.section-head{align-items:flex-start;margin-bottom:13px}.section-head h2{margin:0;font-size:15px}.section-head p{margin:3px 0 0;color:#7d8d99;font-size:10px}.section-head label,.field-picker{display:flex;flex-direction:column;gap:4px;color:#6d7f8e;font-size:10px}.section-head select,.field-picker select{min-width:180px;border:1px solid #cbd5dd;border-radius:4px;padding:7px;background:#fff;color:#344d62}
.function-tools{display:flex;align-items:end;gap:10px}.function-tools input{min-width:180px;border:1px solid #cbd5dd;border-radius:4px;padding:7px;color:#344d62}
.table-wrap{width:100%;overflow:auto;border:1px solid #dce3e8;border-radius:5px}.table-wrap table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:10px}.table-wrap th{position:sticky;top:0;z-index:1;background:#edf2f5;color:#5e7487;text-align:left;font-size:9px}.table-wrap th,.table-wrap td{padding:8px 10px;border-bottom:1px solid #edf0f2}.function-table tbody tr{cursor:pointer}.function-table tbody tr:hover,.function-table tbody tr.selected,.preview-table tbody tr.checked{background:#eef7fb}.function-table tbody tr.selected{box-shadow:inset 3px 0 #3887b1}
.actions{margin-top:13px}.helper{color:#7c8c98;font-size:10px}.spacer{flex:1}.condition-layout{display:flex;align-items:end;gap:8px;margin-bottom:10px}.field-picker select{min-width:250px}.condition-tools{display:flex;flex-wrap:wrap;gap:5px;margin-bottom:8px}.condition-tools button{min-width:38px;padding:5px 9px;font-family:Consolas,monospace;font-size:10px}.condition-editor{display:grid;gap:5px;color:#687b8b;font-size:10px}.condition-editor textarea{resize:vertical;border:1px solid #c9d5de;border-radius:5px;padding:10px;color:#2d4356;font:12px/1.5 Consolas,monospace}.error{color:#b44343;font-size:11px}code{overflow-wrap:anywhere;color:#455f73;font-size:10px}
.target-row{align-items:stretch;margin-bottom:11px}.target-row fieldset{display:flex;flex-wrap:wrap;gap:8px 16px;flex:1;margin:0;padding:8px 10px;border:1px solid #d8e0e6;border-radius:5px}.target-row legend{padding:0 4px;color:#728596;font-size:10px}.target-row fieldset label{display:grid;grid-template-columns:15px auto auto;align-items:center;gap:5px;color:#445c6e;font-size:10px}.target-row input{margin:0}.target-row small{color:#91a0ab;font-size:9px}.selection-tools{display:flex;align-items:center;gap:8px;color:#7b8994;font-size:10px}.selection-tools strong{color:#2c4860;font-size:16px}.selection-tools button{padding:5px 8px;font-size:9px}
.preview-table{max-height:52vh}.preview-table td.state{font-weight:650;color:#3f718d}.preview-table input{accent-color:#2875a9}.choice-col{width:64px}.empty{text-align:center;color:#8795a1;padding:24px!important}
.overlay{position:fixed;inset:0;z-index:1200;display:grid;place-items:center;padding:18px;background:#17293b99}.confirm-dialog{width:min(510px,94vw);padding:20px;border:1px solid #bbc8d1;border-radius:8px;background:#fff;box-shadow:0 18px 55px #10243755}.confirm-dialog h2{margin:5px 0 12px;font-size:17px}.confirm-dialog p{color:#52687a;font-size:12px}.confirm-dialog .actions{justify-content:flex-end}
.preview-off{height:100%;display:grid;place-items:center;color:#83919c}
@media(max-width:720px){.issue-change-page{padding:12px}.section-head,.target-row,.function-tools{flex-direction:column;align-items:stretch}.function-tools input{min-width:0}.selection-tools{flex-wrap:wrap}.actions{flex-wrap:wrap}.actions .spacer{display:none}}
</style>
