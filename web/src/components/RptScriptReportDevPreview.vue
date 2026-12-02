<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'

type DataType = 0 | 1 | 3
type Operand = '=' | '<>' | '>' | '>=' | '<' | '<=' | 'Like' | 'In'
type ChartType = 'column' | 'bar' | 'line' | 'donut'
type ConditionDefinition = {
  itemNo: number; field: string; description: string; dataType: DataType; operand: Operand
  defaultValue: string; hint: string; necessary: boolean; insertName: string; dataSource?: string
  lookupOptions?: { value: string; label: string }[]
}
type UiCondition = ConditionDefinition & { checked: boolean; value: string }
type ChartDefinition = { id: string; title: string; type: ChartType; category: string; metric: string }
type ReportDefinition = {
  id: string; name: string; description: string; level: number; reportMode: string
  conditions: ConditionDefinition[]; rows: Record<string, string | number>[]; charts: ChartDefinition[]
}
type ChartPoint = { label: string; value: number; width: number; color: string }

type SubscriptionContext = { launchMode: 'add'; reportId: string; reportName: string; exportChart: boolean; conditions: { itemNo: number; condField: string; condDesc: string; condDataType: number; condOperand: Operand; defaultValue: string; checkNecessary: boolean; checked: boolean; insertName: string }[] }
const emit = defineEmits<{ close: []; openSubscription: [context: SubscriptionContext] }>()
const operands: Operand[] = ['=', '<>', '>', '>=', '<', '<=', 'Like', 'In']
const today = new Date()
const dateValue = (dayOffset = 0, hour = 0) => {
  const value = new Date(today.getFullYear(), today.getMonth(), today.getDate() + dayOffset, hour, 0, 0)
  const pad = (part: number) => String(part).padStart(2, '0')
  return `${value.getFullYear()}-${pad(value.getMonth() + 1)}-${pad(value.getDate())}T${pad(value.getHours())}:${pad(value.getMinutes())}`
}

const reportCatalog: ReportDefinition[] = [
  {
    id: 'RPT-WIP-DAILY', name: '作業站每日在製統計', description: '依生產日期、產品與作業站彙總投入、完工及良率。', level: 0, reportMode: 'MES 測試資料庫',
    conditions: [
      { itemNo: 1, field: 'ProductionDate', description: '生產日期', dataType: 3, operand: '>=', defaultValue: dateValue(-7), hint: '含日期與時間；必要條件', necessary: true, insertName: 'WIP' },
      { itemNo: 2, field: 'ProductNo', description: '產品編號', dataType: 1, operand: '=', defaultValue: '', hint: '可使用產品查詢', necessary: false, insertName: 'WIP', dataSource: 'DEV_PRODUCT_LOOKUP', lookupOptions: [{ value: 'PRD-SIC-04', label: 'PRD-SIC-04｜4 吋碳化矽晶圓' }, { value: 'PRD-PROB-02', label: 'PRD-PROB-02｜探針基板' }, { value: 'PRD-LED-08', label: 'PRD-LED-08｜LED 外延片' }] },
      { itemNo: 3, field: 'OPNo', description: '作業站', dataType: 1, operand: '=', defaultValue: '', hint: '可使用作業站查詢', necessary: false, insertName: 'WIP', dataSource: 'DEV_OPERATION_LOOKUP', lookupOptions: [{ value: 'OP110', label: 'OP110｜晶圓外觀檢查' }, { value: 'OP230', label: 'OP230｜雷射切割' }, { value: 'OP420', label: 'OP420｜晶粒電性測試' }, { value: 'OP610', label: 'OP610｜封裝前檢驗' }] },
      { itemNo: 4, field: 'InputQty', description: '投入數量下限', dataType: 0, operand: '>=', defaultValue: '', hint: '數值條件', necessary: false, insertName: 'WIP' },
    ],
    rows: [
      { ProductionDate: dateValue(-6), ProductNo: 'PRD-SIC-04', OPNo: 'OP110', InputQty: 480, GoodQty: 463, Yield: 96.46 },
      { ProductionDate: dateValue(-5), ProductNo: 'PRD-SIC-04', OPNo: 'OP230', InputQty: 420, GoodQty: 405, Yield: 96.43 },
      { ProductionDate: dateValue(-4), ProductNo: 'PRD-PROB-02', OPNo: 'OP420', InputQty: 290, GoodQty: 271, Yield: 93.45 },
      { ProductionDate: dateValue(-3), ProductNo: 'PRD-LED-08', OPNo: 'OP610', InputQty: 650, GoodQty: 632, Yield: 97.23 },
      { ProductionDate: dateValue(-2), ProductNo: 'PRD-SIC-04', OPNo: 'OP420', InputQty: 515, GoodQty: 492, Yield: 95.53 },
      { ProductionDate: dateValue(-1), ProductNo: 'PRD-PROB-02', OPNo: 'OP110', InputQty: 325, GoodQty: 311, Yield: 95.69 },
      { ProductionDate: dateValue(0), ProductNo: 'PRD-LED-08', OPNo: 'OP230', InputQty: 725, GoodQty: 706, Yield: 97.38 },
    ],
    charts: [
      { id: 'input', title: '各站投入數', type: 'column', category: 'OPNo', metric: 'InputQty' },
      { id: 'yield', title: '各站良率', type: 'line', category: 'OPNo', metric: 'Yield' },
      { id: 'product-mix', title: '產品投入占比', type: 'donut', category: 'ProductNo', metric: 'InputQty' },
    ],
  },
  {
    id: 'RPT-LOT-TRACE', name: '生產批歷程明細', description: '依生產批、產品與站點檢視合成歷程事件。', level: 1, reportMode: 'MES 測試資料庫',
    conditions: [
      { itemNo: 1, field: 'LotNo', description: '生產批號', dataType: 1, operand: 'Like', defaultValue: '', hint: '必要條件；輸入部分批號', necessary: true, insertName: 'LOT' },
      { itemNo: 2, field: 'OPNo', description: '作業站', dataType: 1, operand: 'In', defaultValue: '', hint: '可輸入逗號分隔多個站點', necessary: false, insertName: 'LOT', dataSource: 'DEV_OPERATION_LOOKUP', lookupOptions: [{ value: 'OP110', label: 'OP110｜晶圓外觀檢查' }, { value: 'OP230', label: 'OP230｜雷射切割' }, { value: 'OP420', label: 'OP420｜晶粒電性測試' }, { value: 'OP610', label: 'OP610｜封裝前檢驗' }] },
      { itemNo: 3, field: 'EventTime', description: '事件時間', dataType: 3, operand: '>=', defaultValue: dateValue(-30), hint: '僅支援比較運算子', necessary: false, insertName: 'LOT' },
    ],
    rows: [
      { LotNo: 'L-840101', EventTime: dateValue(-12, 8), OPNo: 'OP110', EventName: '投入', Qty: 320, Operator: 'OP017' },
      { LotNo: 'L-840101', EventTime: dateValue(-12, 10), OPNo: 'OP110', EventName: '完工', Qty: 314, Operator: 'OP023' },
      { LotNo: 'L-840102', EventTime: dateValue(-8, 9), OPNo: 'OP230', EventName: '投入', Qty: 210, Operator: 'OP031' },
      { LotNo: 'L-840102', EventTime: dateValue(-8, 13), OPNo: 'OP230', EventName: '完工', Qty: 205, Operator: 'OP017' },
      { LotNo: 'L-840103', EventTime: dateValue(-4, 14), OPNo: 'OP420', EventName: '投入', Qty: 450, Operator: 'OP023' },
      { LotNo: 'L-840103', EventTime: dateValue(-4, 17), OPNo: 'OP420', EventName: '完工', Qty: 431, Operator: 'OP031' },
    ],
    charts: [{ id: 'events', title: '各站事件數量', type: 'bar', category: 'OPNo', metric: 'Qty' }],
  },
  {
    id: 'RPT-DEFECT-SUMMARY', name: '產品不良分類彙總', description: '以日期、產品及不良分類查詢合成數量與比率。', level: 2, reportMode: '報表資料庫',
    conditions: [
      { itemNo: 1, field: 'DefectDate', description: '不良日期', dataType: 3, operand: '>=', defaultValue: dateValue(-14), hint: '必要條件；日期時間', necessary: true, insertName: '' },
      { itemNo: 2, field: 'ProductNo', description: '產品編號', dataType: 1, operand: '=', defaultValue: '', hint: '可使用產品查詢', necessary: false, insertName: '', dataSource: 'DEV_PRODUCT_LOOKUP', lookupOptions: [{ value: 'PRD-SIC-04', label: 'PRD-SIC-04｜4 吋碳化矽晶圓' }, { value: 'PRD-PROB-02', label: 'PRD-PROB-02｜探針基板' }, { value: 'PRD-LED-08', label: 'PRD-LED-08｜LED 外延片' }] },
      { itemNo: 3, field: 'DefectType', description: '不良分類', dataType: 1, operand: 'In', defaultValue: '', hint: '可多選不良分類', necessary: false, insertName: '', dataSource: 'DEV_DEFECT_LOOKUP', lookupOptions: [{ value: '外觀', label: '外觀' }, { value: '電性', label: '電性' }, { value: '尺寸', label: '尺寸' }] },
      { itemNo: 4, field: 'DefectQty', description: '不良數量下限', dataType: 0, operand: '>=', defaultValue: '', hint: '數值條件', necessary: false, insertName: '' },
    ],
    rows: [
      { DefectDate: dateValue(-10, 9), ProductNo: 'PRD-SIC-04', DefectType: '外觀', DefectName: '崩角', DefectQty: 18, InputQty: 480 },
      { DefectDate: dateValue(-9, 11), ProductNo: 'PRD-SIC-04', DefectType: '尺寸', DefectName: '厚度超差', DefectQty: 9, InputQty: 420 },
      { DefectDate: dateValue(-7, 15), ProductNo: 'PRD-PROB-02', DefectType: '電性', DefectName: '漏電', DefectQty: 23, InputQty: 290 },
      { DefectDate: dateValue(-5, 10), ProductNo: 'PRD-LED-08', DefectType: '外觀', DefectName: '色差', DefectQty: 12, InputQty: 650 },
      { DefectDate: dateValue(-3, 16), ProductNo: 'PRD-PROB-02', DefectType: '電性', DefectName: '短路', DefectQty: 14, InputQty: 325 },
      { DefectDate: dateValue(-1, 13), ProductNo: 'PRD-SIC-04', DefectType: '外觀', DefectName: '刮傷', DefectQty: 7, InputQty: 515 },
    ],
    charts: [
      { id: 'defect-count', title: '不良分類數量', type: 'column', category: 'DefectType', metric: 'DefectQty' },
      { id: 'defect-share', title: '產品不良占比', type: 'donut', category: 'ProductNo', metric: 'DefectQty' },
    ],
  },
  {
    id: 'MO OPRESOURCE QUERY', name: '工單作業站資源檢視', description: 'RT902 DEV 合成報表；此條件與結果結構尚未由原生 ReportBasis／ScriptCondition 設定核實。', level: 0, reportMode: 'DEV 合成資料',
    conditions: [
      { itemNo: 1, field: 'MONo', description: '工單編號', dataType: 1, operand: 'Like', defaultValue: '', hint: '合成條件；正式欄位及必要性待來源設定核實', necessary: false, insertName: '' },
      { itemNo: 2, field: 'ProductNo', description: '產品編號', dataType: 1, operand: '=', defaultValue: '', hint: '合成條件；正式運算子待來源設定核實', necessary: false, insertName: '' },
      { itemNo: 3, field: 'OPNo', description: '作業站', dataType: 1, operand: '=', defaultValue: '', hint: '合成條件；正式欄位及運算子待來源設定核實', necessary: false, insertName: '' },
      { itemNo: 4, field: 'ResourceNo', description: '資源編號', dataType: 1, operand: 'Like', defaultValue: '', hint: '合成條件；正式欄位待來源設定核實', necessary: false, insertName: '' },
    ],
    rows: [
      { MONo: 'MO-DEV-26001', ProductNo: 'PRD-SIC-04', ProductVersion: 'A', OPNo: 'OP110', ResourceNo: 'EQ-110-01', ResourceName: '外觀檢查設備（合成）', ResourceType: '設備' },
      { MONo: 'MO-DEV-26001', ProductNo: 'PRD-SIC-04', ProductVersion: 'A', OPNo: 'OP230', ResourceNo: 'EQ-230-02', ResourceName: '雷射切割設備（合成）', ResourceType: '設備' },
      { MONo: 'MO-DEV-26002', ProductNo: 'PRD-PROB-02', ProductVersion: 'B', OPNo: 'OP420', ResourceNo: 'EQ-420-01', ResourceName: '電性測試設備（合成）', ResourceType: '設備' },
      { MONo: 'MO-DEV-26003', ProductNo: 'PRD-LED-08', ProductVersion: 'C', OPNo: 'OP610', ResourceNo: 'EQ-610-03', ResourceName: '封裝前檢驗設備（合成）', ResourceType: '設備' },
    ],
    charts: [],
  },
  {
    id: 'PRODUCT OPRESOURCE QUERY', name: '產品作業站資源檢視', description: 'RT903 DEV 合成報表；此條件與結果結構尚未由原生 ReportBasis／ScriptCondition 設定核實。', level: 0, reportMode: 'DEV 合成資料',
    conditions: [
      { itemNo: 1, field: 'ProductNo', description: '產品編號', dataType: 1, operand: '=', defaultValue: '', hint: '合成條件；正式欄位及必要性待來源設定核實', necessary: false, insertName: '' },
      { itemNo: 2, field: 'ProductVersion', description: '產品版本', dataType: 1, operand: '=', defaultValue: '', hint: '合成條件；正式欄位及運算子待來源設定核實', necessary: false, insertName: '' },
      { itemNo: 3, field: 'OPNo', description: '作業站', dataType: 1, operand: '=', defaultValue: '', hint: '合成條件；正式欄位及運算子待來源設定核實', necessary: false, insertName: '' },
      { itemNo: 4, field: 'ResourceNo', description: '資源編號', dataType: 1, operand: 'Like', defaultValue: '', hint: '合成條件；正式欄位待來源設定核實', necessary: false, insertName: '' },
    ],
    rows: [
      { ProductNo: 'PRD-SIC-04', ProductVersion: 'A', OPNo: 'OP110', ResourceNo: 'EQ-110-01', ResourceName: '外觀檢查設備（合成）', ResourceType: '設備' },
      { ProductNo: 'PRD-SIC-04', ProductVersion: 'A', OPNo: 'OP230', ResourceNo: 'EQ-230-02', ResourceName: '雷射切割設備（合成）', ResourceType: '設備' },
      { ProductNo: 'PRD-SIC-04', ProductVersion: 'B', OPNo: 'OP420', ResourceNo: 'EQ-420-03', ResourceName: '電性測試設備（合成）', ResourceType: '設備' },
      { ProductNo: 'PRD-PROB-02', ProductVersion: 'A', OPNo: 'OP610', ResourceNo: 'EQ-610-01', ResourceName: '封裝前檢驗設備（合成）', ResourceType: '設備' },
    ],
    charts: [],
  },
]

const selectedReportId = ref('')
const conditions = ref<UiCondition[]>([])
const resultRows = ref<Record<string, string | number>[]>([])
const queried = ref(false)
const lastQueryConditions = ref<UiCondition[]>([])
const queryError = ref('')
const queryCount = ref(0)
const lastQueryAt = ref('')
const activeChartId = ref('')
const reportPickerOpen = ref(false)
const reportSearch = ref('')
const lookupItemNo = ref<number | null>(null)
const lookupSearch = ref('')
const lookupSelection = ref<string[]>([])
const scriptOpen = ref(false)
const subscriptionOpen = ref(false)
const targetReportId = new URLSearchParams(window.location.search).get('TargetID') ?? new URLSearchParams(window.location.search).get('reportId') ?? ''
const functionReportId = new URLSearchParams(window.location.search).get('functionReportId') ?? ''
const targetChartId = new URLSearchParams(window.location.search).get('TargetChartID') ?? ''
const launchReportId = functionReportId || targetReportId
const functionReportPageContext: Record<string, { title: string; eyebrow: string }> = {
  'MO OPRESOURCE QUERY': { title: '工單作業站資源檢視', eyebrow: 'REPORT ENGINE / RT902' },
  'PRODUCT OPRESOURCE QUERY': { title: '產品作業站資源檢視', eyebrow: 'REPORT ENGINE / RT903' },
}

const selectedReport = computed(() => reportCatalog.find((report) => report.id === selectedReportId.value) ?? null)
const pageContext = computed(() => functionReportPageContext[functionReportId.toUpperCase()] ?? { title: '描述語言報表查詢', eyebrow: 'REPORT ENGINE / RT706' })
const pageTitle = computed(() => pageContext.value.title)
const pageEyebrow = computed(() => pageContext.value.eyebrow)
const lockedByTarget = computed(() => Boolean(launchReportId && selectedReportId.value.toUpperCase() === launchReportId.toUpperCase()))
const levelLabel = computed(() => selectedReport.value ? ['Public', 'Private', 'Constricted'][selectedReport.value.level] : '')
const reportOptions = computed(() => reportCatalog.filter((report) => `${report.id} ${report.name} ${report.description}`.toLowerCase().includes(reportSearch.value.trim().toLowerCase())))
const activeCondition = computed(() => conditions.value.find((condition) => condition.itemNo === lookupItemNo.value) ?? null)
const lookupOptions = computed(() => (activeCondition.value?.lookupOptions ?? []).filter((option) => `${option.value} ${option.label}`.toLowerCase().includes(lookupSearch.value.trim().toLowerCase())))
const activeChart = computed(() => selectedReport.value?.charts.find((chart) => chart.id === activeChartId.value) ?? null)
const resultColumns = computed(() => {
  const firstRow = resultRows.value[0] ?? selectedReport.value?.rows[0]
  return firstRow ? Object.keys(firstRow) : []
})
const chartPoints = computed<ChartPoint[]>(() => {
  if (!activeChart.value) return []
  const totals = new Map<string, number>()
  const yieldParts = new Map<string, { good: number; input: number }>()
  for (const row of resultRows.value) {
    const label = String(row[activeChart.value.category] ?? '(空白)')
    if (activeChart.value.id === 'yield') {
      const parts = yieldParts.get(label) ?? { good: 0, input: 0 }
      parts.good += Number(row.GoodQty ?? 0)
      parts.input += Number(row.InputQty ?? 0)
      yieldParts.set(label, parts)
      continue
    }
    const value = Number(row[activeChart.value.metric] ?? 0)
    totals.set(label, (totals.get(label) ?? 0) + value)
  }
  for (const [label, parts] of yieldParts) totals.set(label, parts.input > 0 ? parts.good / parts.input * 100 : 0)
  const sorted = [...totals.entries()].sort((left, right) => right[1] - left[1])
  const max = Math.max(1, ...sorted.map(([, value]) => value))
  const colors = ['#0f766e', '#d18431', '#5576a4', '#8e6ca8', '#5b9369', '#c15f5f']
  return sorted.map(([label, value], index) => ({ label, value, width: Math.max(4, value / max * 100), color: colors[index % colors.length] }))
})
const chartTotal = computed(() => chartPoints.value.reduce((sum, point) => sum + Math.max(0, point.value), 0))
const donutStyle = computed(() => {
  const total = chartTotal.value
  if (!total) return { background: '#e8edf1' }
  let offset = 0
  const slices = chartPoints.value.map((point) => {
    const start = offset
    offset += Math.max(0, point.value) / total * 100
    return `${point.color} ${start}% ${offset}%`
  })
  return { background: `conic-gradient(${slices.join(', ')})` }
})
const linePoints = computed(() => {
  const points = chartPoints.value
  const max = Math.max(1, ...points.map((point) => point.value))
  return points.map((point, index) => ({
    ...point,
    x: points.length < 2 ? 180 : 28 + index * 324 / (points.length - 1),
    y: 126 - Math.max(0, point.value) / max * 98,
  }))
})
const linePath = computed(() => linePoints.value.map((point, index) => `${index ? 'L' : 'M'} ${point.x} ${point.y}`).join(' '))
const mockScriptSummary = computed(() => {
  const active = lastQueryConditions.value
  const lines = [
    `ReportId: ${selectedReport.value?.id ?? '(none)'}`,
    `資料來源: ${selectedReport.value?.reportMode ?? '(none)'}`,
    ...active.map((condition) => `${condition.field} ${condition.operand} ${condition.value || '(empty)'} [InsertName=${condition.insertName || '(outer)'}]`),
    '執行內容: DEV fixture filter only; no SQL is generated or executed.',
  ]
  return lines.join('\n')
})

onMounted(() => {
  const report = reportCatalog.find((item) => item.id.toUpperCase() === launchReportId.toUpperCase())
  if (!report) return
  chooseReport(report)
  const targetChart = report.charts.find((chart) => chart.id.toUpperCase() === targetChartId.toUpperCase())
  if (targetChart) activeChartId.value = targetChart.id
})

function chooseReport(report: ReportDefinition) {
  selectedReportId.value = report.id
  conditions.value = report.conditions.map((condition) => ({ ...condition, checked: condition.necessary, value: condition.defaultValue }))
  resultRows.value = []
  queried.value = false
  lastQueryConditions.value = []
  queryError.value = ''
  activeChartId.value = report.charts[0]?.id ?? ''
  reportPickerOpen.value = false
}

function changeConditionValue(condition: UiCondition) {
  if (condition.value.trim()) condition.checked = true
  else if (!condition.necessary) condition.checked = false
}

function setConditionValue(condition: UiCondition, event: Event) {
  condition.value = (event.target as HTMLInputElement).value
  changeConditionValue(condition)
}

function changeChecked(condition: UiCondition, event: Event) {
  const checked = (event.target as HTMLInputElement).checked
  condition.checked = condition.necessary || checked
}

function openLookup(condition: UiCondition) {
  if (!condition.dataSource) return
  lookupItemNo.value = condition.itemNo
  lookupSearch.value = ''
  lookupSelection.value = condition.value.split(',').map((value) => value.trim()).filter(Boolean)
}

function toggleLookupOption(value: string, event: Event) {
  const checked = (event.target as HTMLInputElement).checked
  if (activeCondition.value?.operand !== 'In') {
    lookupSelection.value = checked ? [value] : []
    return
  }
  lookupSelection.value = checked ? [...new Set([...lookupSelection.value, value])] : lookupSelection.value.filter((item) => item !== value)
}

function applyLookup() {
  if (!activeCondition.value) return
  activeCondition.value.value = lookupSelection.value.join(',')
  activeCondition.value.checked = true
  lookupItemNo.value = null
}

function supportsOperand(condition: UiCondition, operand: Operand) {
  return condition.dataType !== 3 || !['Like', 'In'].includes(operand)
}

function compareValue(actual: string | number, condition: UiCondition) {
  const expected = condition.value.trim()
  const operand = condition.operand.toLowerCase()
  if (condition.dataType === 3) {
    const left = new Date(String(actual)).getTime()
    const right = new Date(expected).getTime()
    if (operand === '=') return left === right
    if (operand === '<>') return left !== right
    if (operand === '>') return left > right
    if (operand === '>=') return left >= right
    if (operand === '<') return left < right
    return left <= right
  }
  if (condition.operand === 'In') {
    const values = expected.split(',').map((value) => value.trim())
    return condition.dataType === 0
      ? values.some((value) => Number(value) === Number(actual))
      : values.some((value) => value.toLowerCase() === String(actual).toLowerCase())
  }
  if (condition.operand === 'Like') return String(actual).toLowerCase().includes(expected.toLowerCase())
  if (condition.dataType === 0) {
    const left = Number(actual)
    const right = Number(expected)
    if (operand === '=') return left === right
    if (operand === '<>') return left !== right
    if (operand === '>') return left > right
    if (operand === '>=') return left >= right
    if (operand === '<') return left < right
    return left <= right
  }
  const left = String(actual).toLowerCase()
  const right = expected.toLowerCase()
  if (operand === '=') return left === right
  if (operand === '<>') return left !== right
  if (operand === '>') return left > right
  if (operand === '>=') return left >= right
  if (operand === '<') return left < right
  return left <= right
}

function validateQuery() {
  if (!selectedReport.value) return '請先選擇報表。'
  for (const condition of conditions.value) {
    if (condition.necessary && !condition.checked) return `必要條件「${condition.description}」不可取消。`
    if (!condition.checked) continue
    if (!condition.value.trim()) return `條件「${condition.description}」不可空白。`
    if (!supportsOperand(condition, condition.operand)) return `日期條件「${condition.description}」不支援 Like 或 In。`
    if (condition.dataType === 0) {
      const values = condition.operand === 'In' ? condition.value.split(',').map((value) => value.trim()) : [condition.value.trim()]
      if (values.some((value) => value === '' || !Number.isFinite(Number(value)))) return `條件「${condition.description}」必須為有效數值。`
    }
    if (condition.dataType === 3 && Number.isNaN(new Date(condition.value).getTime())) return `條件「${condition.description}」必須為有效日期時間。`
  }
  return ''
}

function runQuery() {
  queryError.value = validateQuery()
  if (queryError.value || !selectedReport.value) return
  const active = conditions.value.filter((condition) => condition.checked)
  lastQueryConditions.value = active.map((condition) => ({ ...condition }))
  resultRows.value = selectedReport.value.rows.filter((row) => active.every((condition) => {
    const value = row[condition.field]
    return value !== undefined && compareValue(value, condition)
  }))
  queried.value = true
  queryCount.value += 1
  lastQueryAt.value = new Date().toLocaleString('zh-TW', { hour12: false })
}

function resetConditions() {
  if (!selectedReport.value) return
  conditions.value = selectedReport.value.conditions.map((condition) => ({ ...condition, checked: condition.necessary, value: condition.defaultValue }))
  resultRows.value = []
  queried.value = false
  lastQueryConditions.value = []
  queryError.value = ''
  lastQueryAt.value = ''
}

function escapeCsv(value: unknown) {
  return `"${String(value ?? '').replaceAll('"', '""')}"`
}

function exportCsv() {
  if (!resultRows.value.length) return
  const lines = [resultColumns.value.map(escapeCsv).join(','), ...resultRows.value.map((row) => resultColumns.value.map((column) => escapeCsv(row[column])).join(','))]
  const blob = new Blob([`\uFEFF${lines.join('\r\n')}`], { type: 'text/csv;charset=utf-8' })
  const url = URL.createObjectURL(blob)
  const anchor = document.createElement('a')
  anchor.href = url
  anchor.download = `${selectedReport.value?.id ?? 'RT706'}-DEV.csv`
  anchor.click()
  URL.revokeObjectURL(url)
}

function formatCell(column: string, value: string | number) {
  if (['Yield', 'Rate'].includes(column) && typeof value === 'number') return `${value.toFixed(2)}%`
  if (column.toLowerCase().includes('date') || column.toLowerCase().includes('time')) {
    const parsed = new Date(String(value))
    if (!Number.isNaN(parsed.getTime())) return parsed.toLocaleString('zh-TW', { hour12: false })
  }
  return typeof value === 'number' ? new Intl.NumberFormat('zh-TW', { maximumFractionDigits: 2 }).format(value) : value
}

function closeLookup() { lookupItemNo.value = null }
function openSubscriptionFromReport() {
  if (!selectedReport.value) return
  const context: SubscriptionContext = {
    launchMode: 'add',
    reportId: selectedReport.value.id,
    reportName: selectedReport.value.name,
    exportChart: selectedReport.value.charts.length > 0,
    conditions: conditions.value.map((condition) => ({
      itemNo: condition.itemNo, condField: condition.field, condDesc: condition.description, condDataType: condition.dataType,
      condOperand: condition.operand, defaultValue: condition.value, checkNecessary: condition.necessary,
      checked: condition.checked, insertName: condition.insertName,
    })),
  }
  subscriptionOpen.value = false
  emit('openSubscription', context)
}
</script>

<template>
  <main class="rt706-page">
    <header class="page-head">
      <div><p class="eyebrow">{{ pageEyebrow }}</p><h1>{{ pageTitle }}</h1><p class="subtitle">依報表設定帶入動態條件、資料欄位與圖表</p></div>
      <button class="close-button" type="button" @click="emit('close')">返回</button>
    </header>

    <section class="dev-banner"><strong>DEV 假資料</strong><span>報表內容、條件查詢、圖表和匯出都在瀏覽器合成；沒有呼叫正式 API，也沒有執行 ReportScript。</span></section>

    <section class="report-panel">
      <div class="panel-title"><div><span class="step">01</span><h2>報表</h2></div><span v-if="selectedReport" class="level-tag">{{ levelLabel }}</span></div>
      <div class="report-fields">
        <label>Report ID<input :value="selectedReport?.id ?? ''" readonly placeholder="請選擇報表"></label>
        <label class="report-name">報表名稱<input :value="selectedReport?.name ?? ''" readonly placeholder="請選擇報表"></label>
        <button v-if="!lockedByTarget" class="secondary-button browse-button" type="button" @click="reportPickerOpen = true">選擇報表…</button>
        <label class="report-mode">報表資料來源<input :value="selectedReport?.reportMode ?? ''" readonly placeholder="依報表設定"></label>
      </div>
      <p v-if="selectedReport" class="report-description">{{ selectedReport.description }}</p>
    </section>

    <section class="condition-panel">
      <div class="panel-title"><div><span class="step">02</span><h2>查詢條件</h2></div><span class="condition-hint">勾選的條件才會套用；必要條件會固定勾選。</span></div>
      <div class="condition-table-wrap">
        <table class="condition-table">
          <thead><tr><th>套用</th><th>項次</th><th>欄位</th><th>說明</th><th>運算子</th><th>條件值</th><th>提示</th><th>必要</th></tr></thead>
          <tbody>
            <tr v-for="condition in conditions" :key="condition.itemNo" :class="{ required: condition.necessary }">
              <td><input type="checkbox" :checked="condition.checked" :disabled="condition.necessary" :aria-label="`套用 ${condition.description}`" @change="changeChecked(condition, $event)"></td>
              <td>{{ condition.itemNo }}</td><td><code>{{ condition.field }}</code></td><td>{{ condition.description }}</td>
              <td><select v-model="condition.operand"><option v-for="operand in operands" :key="operand" :value="operand" :disabled="!supportsOperand(condition, operand)">{{ operand }}</option></select></td>
              <td><div class="condition-input"><input v-if="condition.dataType === 3" v-model="condition.value" type="datetime-local" step="1" @input="changeConditionValue(condition)"><input v-else :value="condition.value" :type="condition.dataType === 0 && condition.operand !== 'In' ? 'number' : 'text'" :placeholder="condition.operand === 'In' ? '逗號分隔多值' : '輸入條件值'" @input="setConditionValue(condition, $event)"><button v-if="condition.dataSource" class="lookup-button" type="button" :title="`查詢 ${condition.description}`" @click="openLookup(condition)">…</button></div></td>
              <td class="hint-cell">{{ condition.hint }}</td><td><span v-if="condition.necessary" class="required-chip">必要</span><span v-else class="optional-chip">選填</span></td>
            </tr>
            <tr v-if="!conditions.length"><td colspan="8" class="empty-row">選擇報表後，系統會載入該報表的條件設定。</td></tr>
          </tbody>
        </table>
      </div>
      <div class="condition-actions"><span v-if="queryError" class="error-message">{{ queryError }}</span><span v-else class="inline-note">日期條件不支援 Like、In；In 可使用多選查詢。</span><div><button class="secondary-button" type="button" :disabled="!selectedReport" @click="resetConditions">重設條件</button><button class="primary-button" type="button" :disabled="!selectedReport" @click="runQuery">開始查詢</button></div></div>
    </section>

    <section class="result-panel">
      <div class="panel-title result-title"><div><span class="step">03</span><h2>查詢結果</h2></div><div class="result-actions"><span v-if="queried" class="result-meta">{{ resultRows.length }} 筆 · 查詢 {{ queryCount }} 次 · {{ lastQueryAt }}</span><button class="secondary-button" type="button" :disabled="!queried || !resultRows.length" @click="exportCsv">匯出 CSV</button><button class="secondary-button" type="button" :disabled="!queried" @click="scriptOpen = true">查詢資訊</button><button v-if="selectedReport && !targetReportId" class="secondary-button" type="button" @click="subscriptionOpen = true">訂閱…</button></div></div>
      <div v-if="!queried" class="empty-state"><span class="empty-icon">▤</span><strong>尚未查詢</strong><span>選擇報表並設定條件後開始查詢。</span></div>
      <template v-else>
        <div class="result-tabs" v-if="selectedReport?.charts.length"><button v-for="chart in selectedReport.charts" :key="chart.id" type="button" :class="{ active: activeChartId === chart.id }" @click="activeChartId = chart.id">{{ chart.title }}</button><span class="tab-divider"></span><button type="button" :class="{ active: activeChartId === '' }" @click="activeChartId = ''">資料表</button></div>
        <div v-if="activeChart" class="chart-card">
          <div class="chart-heading"><div><strong>{{ activeChart.title }}</strong><span>{{ activeChart.category }} / {{ activeChart.metric }}</span></div><span class="chart-type">{{ activeChart.type }}</span></div>
          <div v-if="!chartPoints.length" class="chart-empty">目前沒有可繪製的資料。</div>
          <div v-else-if="activeChart.type === 'donut'" class="donut-layout"><div class="donut-graphic" :style="donutStyle"><div><strong>{{ formatCell(activeChart.metric, chartTotal) }}</strong><small>合計</small></div></div><div class="donut-legend"><div v-for="point in chartPoints" :key="point.label"><i :style="{ background: point.color }"></i><span>{{ point.label }}</span><strong>{{ formatCell(activeChart.metric, point.value) }}</strong></div></div></div>
          <div v-else-if="activeChart.type === 'line'" class="line-layout"><svg viewBox="0 0 380 150" role="img" :aria-label="activeChart.title"><path d="M 28 126 H 352 M 28 77 H 352 M 28 28 H 352" class="line-grid"/><path :d="linePath" class="line-path"/><g v-for="point in linePoints" :key="point.label"><circle :cx="point.x" :cy="point.y" r="4" :fill="point.color"/><text :x="point.x" y="145" text-anchor="middle">{{ point.label }}</text></g></svg><div class="line-values"><span v-for="point in linePoints" :key="point.label">{{ point.label }} {{ formatCell(activeChart.metric, point.value) }}</span></div></div>
          <div v-else class="chart-bars"><div v-for="point in chartPoints" :key="point.label" class="chart-row"><span class="chart-label" :title="point.label">{{ point.label }}</span><div class="chart-track"><div class="chart-fill" :style="{ width: `${point.width}%`, background: point.color }"></div></div><strong class="chart-value">{{ formatCell(activeChart.metric, point.value) }}</strong></div></div>
          <p class="chart-caption">依目前結果資料合成圖表；設定來源對應舊系統 TBLRPTMESCHARTSETTING。</p>
        </div>
        <div class="result-table-wrap"><table class="result-table"><thead><tr><th v-for="column in resultColumns" :key="column">{{ column }}</th></tr></thead><tbody><tr v-for="(row, index) in resultRows" :key="index"><td v-for="column in resultColumns" :key="column">{{ formatCell(column, row[column]) }}</td></tr><tr v-if="!resultRows.length"><td :colspan="Math.max(1, resultColumns.length)" class="empty-row">沒有符合條件的資料。</td></tr></tbody></table></div>
      </template>
    </section>

    <div v-if="reportPickerOpen" class="modal-backdrop" @click.self="reportPickerOpen = false"><section class="modal report-modal" role="dialog" aria-modal="true" aria-labelledby="report-modal-title"><header class="modal-header"><div><p class="eyebrow">REPORT CATALOG</p><h2 id="report-modal-title">選擇描述語言報表</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="reportPickerOpen = false">×</button></header><input v-model="reportSearch" class="modal-search" type="search" placeholder="搜尋 Report ID 或名稱"><div class="report-list"><button v-for="report in reportOptions" :key="report.id" type="button" class="report-option" @click="chooseReport(report)"><span class="report-id">{{ report.id }} · {{ ['Public', 'Private', 'Constricted'][report.level] }}</span><strong>{{ report.name }}</strong><span>{{ report.description }}</span></button><div v-if="!reportOptions.length" class="empty-row">找不到相符的合成報表。</div></div></section></div>

    <div v-if="lookupItemNo !== null" class="modal-backdrop" @click.self="closeLookup"><section class="modal lookup-modal" role="dialog" aria-modal="true" aria-labelledby="lookup-modal-title"><header class="modal-header"><div><p class="eyebrow">CONDITION DATA SOURCE · DEV</p><h2 id="lookup-modal-title">{{ activeCondition?.description }}查詢</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeLookup">×</button></header><p class="modal-note">模擬舊系統 DataSource 查詢；正式端必須由 ReportId／ItemNo 白名單解析，不接受瀏覽器傳入 SQL。</p><input v-model="lookupSearch" class="modal-search" type="search" placeholder="搜尋選項"><div class="lookup-options"><label v-for="option in lookupOptions" :key="option.value" class="lookup-option"><input type="checkbox" :checked="lookupSelection.includes(option.value)" :disabled="activeCondition?.operand !== 'In' && lookupSelection.length > 0 && !lookupSelection.includes(option.value)" @change="toggleLookupOption(option.value, $event)"><span><strong>{{ option.value }}</strong><small>{{ option.label }}</small></span></label><div v-if="!lookupOptions.length" class="empty-row">沒有符合的合成選項。</div></div><footer class="modal-footer"><span>{{ lookupSelection.length }} 個選取值</span><button class="secondary-button" type="button" @click="closeLookup">取消</button><button class="primary-button" type="button" :disabled="!lookupSelection.length" @click="applyLookup">帶入條件</button></footer></section></div>

    <div v-if="scriptOpen" class="modal-backdrop" @click.self="scriptOpen = false"><section class="modal info-modal" role="dialog" aria-modal="true" aria-labelledby="script-modal-title"><header class="modal-header"><div><p class="eyebrow">DEV QUERY PLAN</p><h2 id="script-modal-title">合成查詢資訊</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="scriptOpen = false">×</button></header><p class="modal-note warning-note">此內容是 DEV 篩選摘要，不是 ReportScript，也不可執行。</p><pre>{{ mockScriptSummary }}</pre><footer class="modal-footer"><button class="primary-button" type="button" @click="scriptOpen = false">關閉</button></footer></section></div>

    <div v-if="subscriptionOpen" class="modal-backdrop" @click.self="subscriptionOpen = false"><section class="modal info-modal" role="dialog" aria-modal="true" aria-labelledby="subscription-title"><header class="modal-header"><div><p class="eyebrow">RT707 · SUBSCRIPTION ENTRY</p><h2 id="subscription-title">報表訂閱</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="subscriptionOpen = false">×</button></header><p class="modal-note">舊 Form 會把目前的 Script 報表與條件交給 RT707 訂閱表單。DEV 會開啟合成排程編輯器。</p><div class="subscription-summary"><span>Report ID</span><strong>{{ selectedReport?.id }}</strong><span>報表</span><strong>{{ selectedReport?.name }}</strong><span>已勾選條件</span><strong>{{ conditions.filter((condition) => condition.checked).length }} 個</strong></div><footer class="modal-footer"><button class="secondary-button" type="button" @click="subscriptionOpen = false">取消</button><button class="primary-button" type="button" :disabled="!selectedReport" @click="openSubscriptionFromReport">新增訂閱</button></footer></section></div>
  </main>
</template>

<style scoped>
.rt706-page{height:100%;min-height:0;overflow:auto;padding:22px 26px 34px;background:#f4f7fa;color:#233044;font-family:"Segoe UI",Arial,sans-serif;box-sizing:border-box}.page-head,.panel-title,.panel-title>div,.condition-actions,.result-actions,.modal-header,.modal-footer{display:flex;align-items:center;justify-content:space-between;gap:14px}.page-head{margin-bottom:16px}.eyebrow{margin:0 0 5px;color:#17817b;font-size:11px;font-weight:800;letter-spacing:.13em}.page-head h1{margin:0;font-size:25px;letter-spacing:.01em}.subtitle{margin:5px 0 0;color:#778396;font-size:13px}.close-button,.secondary-button,.primary-button,.lookup-button,.icon-button{border:1px solid #d4dce5;border-radius:7px;background:#fff;color:#304055;font-weight:650;cursor:pointer}.close-button,.secondary-button,.primary-button{min-height:35px;padding:0 13px}.close-button:hover,.secondary-button:hover{border-color:#93aaa8;background:#f7fbfb}.primary-button{border-color:#087f78;background:#087f78;color:#fff}.primary-button:hover{background:#066861}.primary-button:disabled,.secondary-button:disabled{opacity:.48;cursor:not-allowed}.dev-banner{display:flex;align-items:center;gap:12px;margin-bottom:14px;padding:11px 14px;border:1px solid #c4e1dc;border-radius:9px;background:#e8f6f3;color:#496c68;font-size:12px}.dev-banner strong{color:#0d746d;white-space:nowrap}.report-panel,.condition-panel,.result-panel{margin-bottom:14px;padding:17px 18px;border:1px solid #dce3ea;border-radius:10px;background:#fff;box-shadow:0 2px 6px #20304008}.panel-title{margin-bottom:13px}.panel-title>div{justify-content:flex-start;gap:9px}.panel-title h2{margin:0;font-size:16px}.step{display:grid;width:24px;height:24px;place-items:center;border-radius:50%;background:#e5f2ef;color:#0c766f;font-size:11px;font-weight:800}.level-tag,.chart-type{padding:4px 9px;border-radius:20px;background:#edf2f7;color:#5b697b;font-size:11px;font-weight:700}.report-fields{display:grid;grid-template-columns:190px minmax(220px,1fr) auto minmax(180px,240px);align-items:end;gap:11px}.report-fields label{display:grid;gap:5px;color:#687589;font-size:11px;font-weight:650}.report-fields input,.condition-table input[type=text],.condition-table input[type=number],.condition-table input[type=datetime-local],.condition-table select,.modal-search{min-width:0;height:34px;padding:0 9px;border:1px solid #d7e0e8;border-radius:6px;background:#fbfcfd;color:#283649;font:inherit;font-size:12px;box-sizing:border-box}.report-fields input[readonly]{color:#344357;background:#f5f7f9}.browse-button{height:34px}.report-description{margin:10px 0 0;color:#8490a0;font-size:12px}.condition-hint,.inline-note{color:#8994a2;font-size:11px}.condition-table-wrap,.result-table-wrap{overflow:auto;border:1px solid #e1e6ec;border-radius:7px}.condition-table,.result-table{width:100%;border-collapse:collapse;font-size:12px}.condition-table th,.result-table th{position:sticky;top:0;z-index:1;padding:9px 8px;background:#f2f5f8;color:#677589;text-align:left;font-size:10px;letter-spacing:.03em;white-space:nowrap}.condition-table td,.result-table td{padding:8px;border-top:1px solid #edf0f3;white-space:nowrap}.condition-table tr.required{background:#f8fcfb}.condition-table input[type=checkbox],.lookup-option input{accent-color:#087f78}.condition-table code{color:#276e69;font-size:11px}.condition-table select{width:72px;padding-right:3px}.condition-input{display:flex;gap:4px;min-width:220px}.condition-input input{flex:1}.lookup-button{width:34px;min-width:34px;font-size:17px}.lookup-button:hover{color:#087f78}.hint-cell{max-width:240px;color:#8490a0;overflow:hidden;text-overflow:ellipsis}.required-chip,.optional-chip{display:inline-block;padding:3px 7px;border-radius:12px;font-size:10px}.required-chip{background:#e4f4ef;color:#16756a}.optional-chip{background:#f0f2f5;color:#788596}.condition-actions{margin-top:12px}.condition-actions>div{display:flex;gap:8px}.error-message{color:#b23b45;font-size:12px}.empty-row{text-align:center;color:#8a95a4;padding:22px!important}.result-title{align-items:flex-start}.result-actions{justify-content:flex-end;flex-wrap:wrap}.result-meta{color:#7b8797;font-size:11px}.empty-state{display:flex;min-height:160px;flex-direction:column;align-items:center;justify-content:center;gap:7px;color:#8995a5;font-size:12px}.empty-state strong{color:#5e6b7b;font-size:14px}.empty-icon{display:grid;width:39px;height:39px;place-items:center;border-radius:50%;background:#edf3f5;color:#4c8580;font-size:20px}.result-tabs{display:flex;align-items:center;gap:4px;margin-bottom:12px;border-bottom:1px solid #e5e9ee}.result-tabs button{padding:9px 12px;border:0;border-bottom:2px solid transparent;background:none;color:#748195;font:inherit;font-size:12px;cursor:pointer}.result-tabs button.active{border-bottom-color:#0c8179;color:#08756f;font-weight:700}.tab-divider{width:1px;height:18px;margin:0 5px;background:#e0e5ea}.chart-card{margin-bottom:13px;padding:14px 16px;border:1px solid #e4e9ef;border-radius:8px;background:#fbfcfd}.chart-heading{display:flex;align-items:center;justify-content:space-between;margin-bottom:14px}.chart-heading div{display:grid;gap:4px}.chart-heading strong{font-size:13px}.chart-heading span:not(.chart-type),.chart-caption{color:#8a95a3;font-size:10px}.chart-bars{display:grid;gap:10px;max-width:850px}.chart-row{display:grid;grid-template-columns:150px minmax(80px,1fr) 85px;align-items:center;gap:10px}.chart-label{overflow:hidden;color:#5d6a7a;font-size:11px;text-overflow:ellipsis;white-space:nowrap}.chart-track{height:13px;overflow:hidden;border-radius:10px;background:#edf1f4}.chart-fill{height:100%;border-radius:10px;transition:width .25s ease}.chart-value{color:#586779;text-align:right;font-size:11px}.chart-line .chart-fill{height:5px;margin-top:4px}.chart-donut .chart-row:nth-child(1) .chart-fill{background:#0f766e!important}.chart-donut .chart-row:nth-child(2) .chart-fill{background:#d18431!important}.chart-empty{padding:20px;color:#8c96a4;text-align:center;font-size:12px}.chart-caption{margin:12px 0 0}.result-table th{position:static}.result-table td{color:#445266}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:#17243575}.modal{width:min(650px,100%);max-height:min(82vh,760px);overflow:auto;padding:21px;border:1px solid #d8e0e8;border-radius:12px;background:#fff;box-shadow:0 18px 60px #14223833;box-sizing:border-box}.modal-header{margin-bottom:13px}.modal-header h2{margin:0;font-size:18px}.icon-button{width:32px;height:32px;padding:0;font-size:21px}.modal-search{width:100%;margin-bottom:11px}.report-list,.lookup-options{display:grid;gap:7px;max-height:430px;overflow:auto}.report-option{display:grid;gap:5px;padding:12px;border:1px solid #e2e8ee;border-radius:8px;background:#fff;color:#344154;text-align:left;cursor:pointer}.report-option:hover{border-color:#81b6ad;background:#f6fbfa}.report-option strong{font-size:13px}.report-option>span:last-child,.modal-note{color:#7c8999;font-size:11px;line-height:1.6}.report-id{color:#118078;font-size:10px;font-weight:750}.lookup-option{display:flex;align-items:flex-start;gap:10px;padding:10px;border:1px solid #e8edf1;border-radius:7px;cursor:pointer}.lookup-option span{display:grid;gap:3px}.lookup-option strong{font-size:12px}.lookup-option small{color:#8591a0;font-size:10px}.modal-note{margin:0 0 12px}.warning-note{padding:9px 11px;border-radius:6px;background:#fff4e4;color:#986321}.info-modal pre{overflow:auto;padding:13px;border:1px solid #e2e8ed;border-radius:7px;background:#f7f9fb;color:#324155;font-size:11px;line-height:1.7;white-space:pre-wrap}.modal-footer{justify-content:flex-end;margin-top:15px}.modal-footer>span{margin-right:auto;color:#8490a0;font-size:11px}.subscription-summary{display:grid;grid-template-columns:120px 1fr;gap:10px;padding:12px;border:1px solid #e5e9ee;border-radius:8px;font-size:12px}.subscription-summary span{color:#8994a2}.subscription-summary strong{color:#435165}.chart-caption{font-style:italic}
.donut-layout{display:flex;align-items:center;gap:30px}.donut-graphic{display:grid;width:150px;height:150px;place-items:center;border-radius:50%}.donut-graphic>div{display:grid;width:86px;height:86px;place-content:center;gap:3px;border-radius:50%;background:#fff;text-align:center}.donut-graphic strong{font-size:15px}.donut-graphic small{color:#8b96a4;font-size:10px}.donut-legend{display:grid;gap:9px}.donut-legend>div{display:grid;grid-template-columns:10px minmax(100px,1fr) auto;align-items:center;gap:8px;font-size:11px}.donut-legend i{width:9px;height:9px;border-radius:50%}.donut-legend span{color:#687587}.donut-legend strong{color:#48566a}.line-layout{max-width:620px}.line-layout svg{width:100%;height:155px;overflow:visible}.line-grid{stroke:#e5eaf0;stroke-width:1}.line-path{fill:none;stroke:#0f766e;stroke-width:2}.line-layout circle{stroke:#fff;stroke-width:2}.line-layout text{fill:#718095;font-size:9px}.line-values{display:flex;flex-wrap:wrap;gap:6px 12px;color:#7f8b9a;font-size:10px}
@media(max-width:1000px){.report-fields{grid-template-columns:1fr 1fr}.browse-button{width:max-content}.report-mode{grid-column:1/-1}.condition-hint{display:none}.condition-table{min-width:940px}.result-actions{justify-content:flex-start}.result-title{flex-direction:column;align-items:flex-start}}
@media(max-width:640px){.rt706-page{padding:15px 12px 26px}.page-head h1{font-size:21px}.report-fields{grid-template-columns:1fr}.report-mode{grid-column:auto}.dev-banner{align-items:flex-start;flex-direction:column;gap:4px}.condition-actions{align-items:flex-start;flex-direction:column}.chart-row{grid-template-columns:85px minmax(60px,1fr) 65px;gap:6px}.chart-label,.chart-value{font-size:10px}.result-actions{gap:6px}.result-actions button{padding:0 8px;font-size:11px}}
</style>
