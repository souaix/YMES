<script setup lang="ts">
import { computed, onBeforeUnmount, reactive, ref } from 'vue'

type ServiceClass = 0 | 1
type Result = '未測試' | '成功' | '失敗' | '測試中' | '已取消'
type IntegrationApi = {
  id: string
  integratedName: string
  integratedServiceName: string
  serviceClass: ServiceClass
  standardMethod: boolean
  functionKey: string
  invokeWsType: string
  serviceTranstype: string
  methodClassName: string
  executeSequence: number
  requestXML: string
  responseXML: string
  selfTestDataInitial: string
  selfTestDataRecovery: string
  serviceDescription: string
  executeUndo: boolean
  result: Result
  duration: number | null
  startTime: string
  endTime: string
  testMessage: string
  mockOutcome: 'success' | 'failure'
}

type ExternalSystem = { name: string; eaiType: string; webServiceUrl: string }
type EditorMode = 'add' | 'edit' | 'copy'
type ApiDraft = Omit<IntegrationApi, 'id' | 'result' | 'duration' | 'startTime' | 'endTime' | 'testMessage' | 'mockOutcome'> & { mockOutcome: 'success' | 'failure' }

const emit = defineEmits<{ close: [] }>()
const systems: ExternalSystem[] = [
  { name: 'ERP-DEMO', eaiType: '標準 Web Service', webServiceUrl: 'https://erp-demo.invalid/ERPService.asmx' },
  { name: 'EAP-DEMO', eaiType: '設備 EAI', webServiceUrl: 'https://eap-demo.invalid/EAIService.asmx' },
]

const apis = ref<IntegrationApi[]>([
  makeApi({ id: 'erp-1', integratedName: 'ERP-DEMO', integratedServiceName: 'QueryWorkOrder', serviceClass: 0, standardMethod: true, functionKey: 'ERP_QUERY_WO', invokeWsType: 'InvokeWebService', serviceTranstype: '同步', methodClassName: 'wsiMesERP.wsERP', executeSequence: 10, serviceDescription: 'DEV 合成：查詢工單介面', mockOutcome: 'success' }),
  makeApi({ id: 'erp-2', integratedName: 'ERP-DEMO', integratedServiceName: 'ReportProductionResult', serviceClass: 0, standardMethod: false, functionKey: 'ERP_REPORT_RESULT', invokeWsType: 'InvokeWebService', serviceTranstype: '同步', methodClassName: 'wsiMesERP.wsERP', executeSequence: 20, serviceDescription: 'DEV 合成：回報生產結果', executeUndo: true, mockOutcome: 'failure' }),
  makeApi({ id: 'erp-3', integratedName: 'ERP-DEMO', integratedServiceName: 'PushMaterialReceipt', serviceClass: 1, standardMethod: true, functionKey: 'ERP_PUSH_RECEIPT', invokeWsType: 'InvokeWebService', serviceTranstype: '非同步', methodClassName: 'ERPReference.ReceiptService', executeSequence: 10, serviceDescription: 'DEV 合成：推送收料資料', mockOutcome: 'success' }),
  makeApi({ id: 'eap-1', integratedName: 'EAP-DEMO', integratedServiceName: 'EquipmentStateChanged', serviceClass: 0, standardMethod: true, functionKey: 'EAP_STATE_CHANGE', invokeWsType: 'InvokeWebService', serviceTranstype: '同步', methodClassName: 'wsiMesEAP.wsEAP', executeSequence: 10, serviceDescription: 'DEV 合成：接收設備狀態', mockOutcome: 'success' }),
  makeApi({ id: 'eap-2', integratedName: 'EAP-DEMO', integratedServiceName: 'RequestRecipeDownload', serviceClass: 1, standardMethod: false, functionKey: 'EAP_RECIPE_REQUEST', invokeWsType: 'InvokeWebService', serviceTranstype: '同步', methodClassName: 'EAPReference.RecipeService', executeSequence: 20, serviceDescription: 'DEV 合成：要求下載 Recipe', mockOutcome: 'success' }),
])

function makeApi(values: Partial<IntegrationApi> & Pick<IntegrationApi, 'id' | 'integratedName' | 'integratedServiceName' | 'serviceClass'>): IntegrationApi {
  return {
    id: values.id,
    integratedName: values.integratedName,
    integratedServiceName: values.integratedServiceName,
    serviceClass: values.serviceClass,
    standardMethod: values.standardMethod ?? true,
    functionKey: values.functionKey ?? '',
    invokeWsType: values.invokeWsType ?? 'InvokeWebService',
    serviceTranstype: values.serviceTranstype ?? '同步',
    methodClassName: values.methodClassName ?? '',
    executeSequence: values.executeSequence ?? 10,
    requestXML: values.requestXML ?? '<request><parameter><name>LotNo</name><value>DEV-LOT-001</value></parameter></request>',
    responseXML: '',
    selfTestDataInitial: values.selfTestDataInitial ?? '',
    selfTestDataRecovery: values.selfTestDataRecovery ?? '',
    serviceDescription: values.serviceDescription ?? '',
    executeUndo: values.executeUndo ?? false,
    result: '未測試',
    duration: null,
    startTime: '',
    endTime: '',
    testMessage: '',
    mockOutcome: values.mockOutcome ?? 'success',
  }
}

const selectedSystem = ref(systems[0].name)
const selectedClass = ref<ServiceClass>(0)
const selectedApiId = ref('erp-1')
const running = ref(false)
const cancelRequested = ref(false)
const progress = ref(0)
const progressLabel = ref('尚未執行')
const runStartedAt = ref('')
const runEndedAt = ref('')
const runDuration = ref<number | null>(null)
const lastRunResults = ref<IntegrationApi[]>([])
const editorOpen = ref(false)
const editorMode = ref<EditorMode>('add')
const formError = ref('')
const deleteTarget = ref<IntegrationApi | null>(null)
const editorTarget = ref<IntegrationApi | null>(null)
const editorBaseline = ref('')
let disposed = false
let nextId = 1
let delayTimer: ReturnType<typeof setTimeout> | undefined
let finishDelay: (() => void) | undefined

const visibleApis = computed(() => apis.value
  .filter(api => api.integratedName === selectedSystem.value && api.serviceClass === selectedClass.value)
  .sort((left, right) => left.executeSequence - right.executeSequence || left.integratedServiceName.localeCompare(right.integratedServiceName)))
const selectedApi = computed(() => visibleApis.value.find(api => api.id === selectedApiId.value) ?? null)
const totalCount = computed(() => apis.value.length)
const passedCount = computed(() => apis.value.filter(api => api.result === '成功').length)
const failedCount = computed(() => apis.value.filter(api => api.result === '失敗').length)
const completionRate = computed(() => totalCount.value ? Math.round((passedCount.value / totalCount.value) * 100) : 0)
const errorRate = computed(() => totalCount.value ? Math.round((failedCount.value / totalCount.value) * 100) : 0)
const averageDuration = computed(() => {
  const durations = lastRunResults.value.map(api => api.duration).filter((value): value is number => value !== null)
  return durations.length ? Number((durations.reduce((sum, value) => sum + value, 0) / durations.length).toFixed(3)) : null
})
const p90Duration = computed(() => {
  const durations = lastRunResults.value.map(api => api.duration).filter((value): value is number => value !== null).sort((a, b) => a - b)
  const fastestNinetyPercent = durations.slice(0, Math.max(1, Math.ceil(durations.length * 0.9)))
  return fastestNinetyPercent.length ? Number((fastestNinetyPercent.reduce((sum, value) => sum + value, 0) / fastestNinetyPercent.length).toFixed(3)) : null
})
const systemStats = computed(() => systems.map(system => {
  const rows = apis.value.filter(api => api.integratedName === system.name)
  return {
    ...system,
    receiverCount: rows.filter(api => api.serviceClass === 0).length,
    initiatorCount: rows.filter(api => api.serviceClass === 1).length,
    failed: rows.some(api => api.result === '失敗'),
  }
}))
const resultChart = computed(() => {
  const results = lastRunResults.value.filter(api => api.duration !== null)
  const max = Math.max(0.5, ...results.map(api => api.duration ?? 0))
  return results.map(api => ({ ...api, barWidth: `${Math.max(8, ((api.duration ?? 0) / max) * 100)}%` }))
})

const draft = reactive<ApiDraft>(blankDraft(systems[0].name, 0))

function blankDraft(name: string, serviceClass: ServiceClass): ApiDraft {
  return {
    integratedName: name,
    integratedServiceName: '',
    serviceClass,
    standardMethod: false,
    functionKey: '',
    invokeWsType: 'InvokeWebService',
    serviceTranstype: '同步',
    methodClassName: serviceClass === 0 ? 'wsiMesERP.wsERP' : ' ',
    executeSequence: 10,
    requestXML: '<request></request>',
    responseXML: '',
    selfTestDataInitial: '',
    selfTestDataRecovery: '',
    serviceDescription: '',
    executeUndo: false,
    mockOutcome: 'success',
  }
}

function selectSystem(name: string, serviceClass: ServiceClass): void {
  if (running.value || editorOpen.value) return
  selectedSystem.value = name
  selectedClass.value = serviceClass
  selectedApiId.value = apis.value.find(api => api.integratedName === name && api.serviceClass === serviceClass)?.id ?? ''
  deleteTarget.value = null
}

function formatDate(value: string): string {
  return value ? new Date(value).toLocaleString('zh-TW', { hour12: false }) : '—'
}

function selectApi(api: IntegrationApi): void {
  if (running.value || editorOpen.value || !visibleApis.value.some(row => row.id === api.id)) return
  selectedApiId.value = api.id
  deleteTarget.value = null
}

function openEditor(mode: EditorMode, api: IntegrationApi | null = null): void {
  if (running.value || editorOpen.value || (mode !== 'add' && (!api || selectedApi.value?.id !== api.id))) return
  editorMode.value = mode
  formError.value = ''
  deleteTarget.value = null
  editorTarget.value = api ? { ...api } : null
  const base = blankDraft(selectedSystem.value, selectedClass.value)
  if (api) {
    // Copy only draft fields: an API row also contains id and test results.
    for (const key of Object.keys(base) as (keyof ApiDraft)[]) {
      ;(base as unknown as Record<string, unknown>)[key] = api[key]
    }
  }
  Object.assign(draft, base)
  if (mode === 'copy') {
    draft.integratedServiceName = `${draft.integratedServiceName}_COPY`
    draft.executeSequence += 1
  }
  editorBaseline.value = JSON.stringify(draft)
  editorOpen.value = true
}
function closeEditor(): void {
  if (JSON.stringify(draft) !== editorBaseline.value && !window.confirm('表單尚有未保存的內容，是否放棄？')) return
  editorOpen.value = false
  editorTarget.value = null
}

function resetResult(api: IntegrationApi): void {
  api.result = '未測試'
  api.duration = null
  api.startTime = ''
  api.endTime = ''
  api.responseXML = ''
  api.testMessage = ''
}

function saveDraft(): void {
  const serviceName = draft.integratedServiceName.trim()
  if (!serviceName) {
    formError.value = '請輸入 Service Name。'
    return
  }
  if (String(draft.executeSequence).trim() === '' || !Number.isSafeInteger(Number(draft.executeSequence)) || Number(draft.executeSequence) < 0) {
    formError.value = '執行順序必須是 0 或正整數。'
    return
  }
  if (!editorOpen.value || running.value) return
  const source = editorTarget.value
  if (editorMode.value !== 'add' && (!source || selectedApi.value?.id !== source.id || JSON.stringify(selectedApi.value) !== JSON.stringify(source))) {
    formError.value = '來源已變更，請重新開啟表單。'
    return
  }
  const editingId = editorMode.value === 'edit' ? source!.id : ''
  const duplicate = apis.value.some(api => api.id !== editingId && api.integratedName === draft.integratedName && api.integratedServiceName.toLowerCase() === serviceName.toLowerCase() && api.serviceClass === draft.serviceClass)
  if (duplicate) {
    formError.value = '同一系統與方向已有相同 Service Name。'
    return
  }

  const apiBeingEdited = editorMode.value === 'edit' ? selectedApi.value : null
  if (editorMode.value === 'edit' && apiBeingEdited) {
    Object.assign(apiBeingEdited, draft, { integratedServiceName: serviceName, executeSequence: Number(draft.executeSequence) })
    resetResult(apiBeingEdited)
  } else {
    const api = makeApi({ ...draft, id: `dev-${nextId++}`, integratedServiceName: serviceName, executeSequence: Number(draft.executeSequence) })
    apis.value.push(api)
    selectedApiId.value = api.id
  }
  selectedSystem.value = draft.integratedName
  selectedClass.value = draft.serviceClass
  editorOpen.value = false
  editorTarget.value = null
}

function requestDelete(): void {
  if (running.value || editorOpen.value || !selectedApi.value) return
  deleteTarget.value = { ...selectedApi.value }
}
function confirmDelete(): void {
  const target = deleteTarget.value
  if (running.value || editorOpen.value || !target) return
  if (!selectedApi.value || selectedApi.value.id !== target.id || JSON.stringify(selectedApi.value) !== JSON.stringify(target)) {
    deleteTarget.value = null
    progressLabel.value = '刪除目標已變更，請重新選取。'
    return
  }
  apis.value = apis.value.filter(api => api.id !== target.id)
  selectedApiId.value = visibleApis.value[0]?.id ?? ''
  deleteTarget.value = null
}
function commitSimulation(before: IntegrationApi, after: IntegrationApi): boolean {
  const current = apis.value.find(row => row.id === before.id)
  if (!current || JSON.stringify(current) !== JSON.stringify(before)) return false
  current.result = after.result; current.duration = after.duration
  current.startTime = after.startTime; current.endTime = after.endTime
  current.responseXML = after.responseXML; current.testMessage = after.testMessage
  return true
}

function delay(ms: number): Promise<void> {
  return new Promise(resolve => {
    finishDelay = resolve
    delayTimer = setTimeout(resolve, ms)
  })
}

function mockResponse(api: IntegrationApi, success: boolean): string {
  const status = success ? 'success' : 'failed'
  const note = api.serviceClass === 0
    ? success ? '回應 XML 狀態符合成功條件' : '回應 XML 狀態不符合成功條件'
    : success ? '模擬呼叫完成' : '模擬呼叫逾時'
  return `<response><result>${status}</result><message>${note}；DEV 假資料，未呼叫外部服務</message></response>`
}

async function simulateApi(api: IntegrationApi, batch: boolean): Promise<void> {
  resetResult(api)
  if (batch && api.selfTestDataInitial.trim()) {
    api.testMessage = 'DEV 模擬：準備測試資料（未執行 SelfTestDataInitial SQL）'
    progressLabel.value = `${api.integratedName} / ${api.integratedServiceName}：準備測試資料（僅模擬）`
    await delay(180)
    if (disposed) return
  }
  if (cancelRequested.value) {
    api.result = '已取消'
    api.endTime = new Date().toISOString()
    api.testMessage = 'DEV 模擬：在準備測試資料步驟取消；沒有執行 SQL'
    return
  }

  api.result = '測試中'
  api.startTime = new Date().toISOString()
  api.testMessage = 'DEV 模擬：呼叫介面；沒有網路請求'
  progressLabel.value = `${api.integratedName} / ${api.integratedServiceName}：呼叫介面（僅模擬）`
  await delay(batch ? 260 : 320)
  if (disposed) return
  if (cancelRequested.value) {
    api.result = '已取消'
    api.endTime = new Date().toISOString()
    api.testMessage = 'DEV 模擬：在呼叫步驟取消；無外部操作需要復原'
    return
  }

  const success = api.mockOutcome === 'success'
  api.duration = success ? 0.08 + ((api.executeSequence % 7) * 0.037) : 1.204
  api.endTime = new Date().toISOString()
  api.result = success ? '成功' : '失敗'
  api.responseXML = mockResponse(api, success)
  api.testMessage = success
    ? api.serviceClass === 0 ? '假回應 XML 判定成功' : '假呼叫成功'
    : api.serviceClass === 0 ? '假回應 XML 判定失敗' : '假呼叫失敗'

  if (batch && api.executeUndo && success) {
    api.testMessage += '；DEV 模擬 Lot Reverse（未呼叫 wsWIP）'
    progressLabel.value = `${api.integratedName} / ${api.integratedServiceName}：Lot Reverse（僅模擬）`
    await delay(120)
    if (disposed) return
  }
  if (batch && api.selfTestDataRecovery.trim()) {
    progressLabel.value = `${api.integratedName} / ${api.integratedServiceName}：清除測試資料（僅模擬，未執行 SelfTestDataRecovery SQL）`
    await delay(120)
    if (disposed) return
  }
}

async function runSingle(): Promise<void> {
  const current = selectedApi.value
  if (!current || running.value || editorOpen.value) return
  const before = { ...current }
  const api = { ...current }
  lastRunResults.value = []
  running.value = true
  cancelRequested.value = false
  progress.value = 0
  runStartedAt.value = new Date().toISOString()
  const start = performance.now()
  await simulateApi(api, false)
  if (disposed) return
  if (!commitSimulation(before, api)) { progressLabel.value = '目標已變更，模擬結果未套用。'; running.value = false; return }
  lastRunResults.value = [{ ...api }]
  progress.value = api.result === '已取消' ? 0 : 100
  finishRun(start)
}

async function runAll(): Promise<void> {
  if (running.value || editorOpen.value || apis.value.length === 0) return
  running.value = true
  cancelRequested.value = false
  progress.value = 0
  progressLabel.value = '開始依系統、方向及 ExecuteSequence 排序模擬'
  runStartedAt.value = new Date().toISOString()
  const start = performance.now()
  const ordered = apis.value.map(row => ({ ...row })).sort((a, b) => a.integratedName.localeCompare(b.integratedName) || a.serviceClass - b.serviceClass || a.executeSequence - b.executeSequence)
  lastRunResults.value = []

  for (let index = 0; index < ordered.length; index += 1) {
    if (disposed) return
    const before = ordered[index]
    const api = { ...before }
    if (cancelRequested.value) {
      resetResult(api)
      api.result = '已取消'
      api.testMessage = 'DEV 模擬：尚未執行此項'
      if (!commitSimulation(before, api)) { progressLabel.value = '目標已變更，後續模擬已停止。'; running.value = false; return }
      continue
    }
    await simulateApi(api, true)
    if (disposed) return
    if (!commitSimulation(before, api)) { progressLabel.value = '目標已變更，後續模擬已停止。'; running.value = false; return }
    lastRunResults.value.push({ ...api })
    progress.value = Math.round(((index + 1) / ordered.length) * 100)
  }
  progressLabel.value = cancelRequested.value ? '已取消；本次沒有對外部系統執行操作' : '批次模擬完成；本次沒有對外部系統執行操作'
  finishRun(start)
}

function finishRun(start: number): void {
  runEndedAt.value = new Date().toISOString()
  runDuration.value = Number(((performance.now() - start) / 1000).toFixed(3))
  running.value = false
  delayTimer = undefined
  finishDelay = undefined
}

function cancelRun(): void {
  if (!running.value) return
  cancelRequested.value = true
  if (delayTimer) clearTimeout(delayTimer)
  finishDelay?.()
  progressLabel.value = '正在停止；目前步驟結束後取消'
}

function resetResults(): void {
  if (running.value) return
  apis.value.forEach(resetResult)
  lastRunResults.value = []
  progress.value = 0
  progressLabel.value = '尚未執行'
  runStartedAt.value = ''
  runEndedAt.value = ''
  runDuration.value = null
}

onBeforeUnmount(() => {
  disposed = true
  cancelRequested.value = true
  if (delayTimer) clearTimeout(delayTimer)
  finishDelay?.()
})
</script>

<template>
  <main class="integration-page">
    <div :inert="editorOpen" style="display: contents">
    <header class="page-heading">
      <div>
        <p class="eyebrow">SYS / SS513 · DEV SIMULATION</p>
        <h1>外部集成測試</h1>
        <p class="subhead">依外部系統、MES 接收／發起方向及執行順序管理介面測試。</p>
      </div>
      <div class="heading-actions">
        <button v-if="!running" class="button button-primary" type="button" :disabled="!apis.length" @click="runAll">開始批次模擬</button>
        <button v-else class="button button-danger" type="button" @click="cancelRun">取消模擬</button>
        <button class="button" type="button" :disabled="running" @click="resetResults">重設結果</button>
        <button class="button" type="button" @click="emit('close')">返回</button>
      </div>
    </header>

    <aside class="safety-banner" role="note">
      <strong>僅 DEV 假資料</strong>
      <span>此頁不連外部 Web Service、不執行 SelfTestDataInitial／Recovery SQL、不呼叫 Lot Reverse；新增、編輯、刪除也只改本頁記憶體。請勿貼入真實密碼、SQL 或生產 request。</span>
    </aside>

    <section class="system-grid" aria-label="外部系統">
      <article v-for="system in systemStats" :key="system.name" class="system-card" :class="{ 'has-failure': system.failed }">
        <div class="system-card-heading"><div><p class="eyebrow">EXTERNAL SYSTEM</p><h2>{{ system.name }}</h2></div><span class="system-state" :class="{ failed: system.failed }">{{ system.failed ? '含失敗項目' : 'DEV' }}</span></div>
        <p class="system-type">{{ system.eaiType }}</p>
        <p class="system-url">{{ system.webServiceUrl }}</p>
        <div class="system-actions">
          <button class="direction-button" type="button" :disabled="running" :class="{ active: selectedSystem === system.name && selectedClass === 0 }" @click="selectSystem(system.name, 0)">
            <span>MES 接收端</span><strong>{{ apis.filter(api => api.integratedName === system.name && api.serviceClass === 0 && api.result === '成功').length }}/{{ system.receiverCount }}</strong>
          </button>
          <button class="direction-button" type="button" :disabled="running" :class="{ active: selectedSystem === system.name && selectedClass === 1 }" @click="selectSystem(system.name, 1)">
            <span>MES 發起端</span><strong>{{ apis.filter(api => api.integratedName === system.name && api.serviceClass === 1 && api.result === '成功').length }}/{{ system.initiatorCount }}</strong>
          </button>
        </div>
      </article>
    </section>

    <section class="overview-grid" aria-label="測試摘要">
      <article class="overview-card completion-card"><span>整體成功率</span><strong>{{ completionRate }}%</strong><div class="gauge-track"><i :style="{ width: `${completionRate}%` }"></i></div><small>{{ passedCount }} 成功 / {{ totalCount }} 介面</small></article>
      <article class="overview-card"><span>開始時間</span><strong class="small-value">{{ formatDate(runStartedAt) }}</strong><small>本次批次模擬</small></article>
      <article class="overview-card"><span>結束時間</span><strong class="small-value">{{ formatDate(runEndedAt) }}</strong><small>{{ failedCount }} 項失敗</small></article>
      <article class="overview-card"><span>總耗時</span><strong>{{ runDuration === null ? '—' : `${runDuration}s` }}</strong><small>DEV 模擬時間</small></article>
      <article class="overview-card"><span>錯誤率</span><strong>{{ errorRate }}%</strong><small>{{ failedCount }} 項失敗</small></article>
      <article class="overview-card"><span>平均回應</span><strong>{{ averageDuration === null ? '—' : `${averageDuration}s` }}</strong><small>本次已完成項目</small></article>
      <article class="overview-card"><span>前 90% 平均回應</span><strong>{{ p90Duration === null ? '—' : `${p90Duration}s` }}</strong><small>依 WinForms 算法</small></article>
    </section>

    <section class="workbench">
      <div class="api-panel">
        <div class="panel-heading">
          <div><p class="eyebrow">{{ selectedClass === 0 ? 'MES RECEIVER' : 'MES INITIATOR' }}</p><h2>{{ selectedSystem }} · API 清單</h2></div>
          <div class="crud-actions">
            <button class="button button-primary small" type="button" :disabled="running" @click="openEditor('add')">新增</button>
            <button class="button small" type="button" :disabled="!selectedApi || running" @click="openEditor('edit', selectedApi)">編輯</button>
            <button class="button small" type="button" :disabled="!selectedApi || running" @click="openEditor('copy', selectedApi)">複製</button>
            <button v-if="!deleteTarget" class="button button-danger-outline small" type="button" :disabled="!selectedApi || running" @click="requestDelete">刪除</button>
            <template v-else><span>刪除 {{ deleteTarget.integratedName }} / {{ deleteTarget.integratedServiceName }}（{{ deleteTarget.serviceClass }}）？</span><button class="button button-danger small" type="button" @click="confirmDelete">確認刪除</button><button class="button small" type="button" @click="deleteTarget = null">取消</button></template>
          </div>
        </div>

        <div class="direction-tabs" role="tablist" aria-label="介面方向">
          <button type="button" role="tab" :disabled="running" :aria-selected="selectedClass === 0" :class="{ active: selectedClass === 0 }" @click="selectSystem(selectedSystem, 0)">MES 接收端 <span>{{ apis.filter(api => api.integratedName === selectedSystem && api.serviceClass === 0).length }}</span></button>
          <button type="button" role="tab" :disabled="running" :aria-selected="selectedClass === 1" :class="{ active: selectedClass === 1 }" @click="selectSystem(selectedSystem, 1)">MES 發起端 <span>{{ apis.filter(api => api.integratedName === selectedSystem && api.serviceClass === 1).length }}</span></button>
        </div>

        <div class="table-wrap">
          <table>
            <thead><tr><th>順序</th><th>Service Name</th><th>介面類型</th><th>測試結果</th><th>耗時</th></tr></thead>
            <tbody>
              <tr v-for="api in visibleApis" :key="api.id" :class="{ selected: selectedApiId === api.id }" @click="selectApi(api)">
                <td>{{ api.executeSequence }}</td><td><strong>{{ api.integratedServiceName }}</strong><small>{{ api.functionKey || '未設定 Function Key' }}</small></td>
                <td>{{ api.standardMethod ? '標準介面' : '二開介面' }}</td>
                <td><span class="result-pill" :class="api.result === '成功' ? 'pass' : api.result === '失敗' ? 'fail' : api.result === '測試中' ? 'running' : ''">{{ api.result }}</span></td>
                <td>{{ api.duration === null ? '—' : `${api.duration.toFixed(3)}s` }}</td>
              </tr>
              <tr v-if="visibleApis.length === 0"><td colspan="5" class="empty-row">目前方向沒有介面，按「新增」建立 DEV 假資料。</td></tr>
            </tbody>
          </table>
        </div>
      </div>

      <aside class="detail-panel">
        <div class="panel-heading"><div><p class="eyebrow">SELECTED API</p><h2>{{ selectedApi?.integratedServiceName || '未選取介面' }}</h2></div><button class="button button-primary small" type="button" :disabled="!selectedApi || running" @click="runSingle">單筆模擬</button></div>
        <dl v-if="selectedApi" class="api-meta">
          <div><dt>方向</dt><dd>ServiceClass {{ selectedApi.serviceClass }} · {{ selectedApi.serviceClass === 0 ? 'MES 接收端' : 'MES 發起端' }}</dd></div>
          <div><dt>Method</dt><dd>{{ selectedApi.methodClassName || '—' }} / {{ selectedApi.invokeWsType }}</dd></div>
          <div><dt>Service Type</dt><dd>{{ selectedApi.serviceTranstype }} · {{ selectedApi.standardMethod ? '標準' : '二開' }}</dd></div>
          <div><dt>ExecuteUndo</dt><dd>{{ selectedApi.executeUndo ? '啟用（DEV 只顯示，不反轉 Lot）' : '未啟用' }}</dd></div>
          <div><dt>描述</dt><dd>{{ selectedApi.serviceDescription || '—' }}</dd></div>
        </dl>
        <label v-if="selectedApi" class="request-editor"><span>Request XML · 僅頁面記憶體</span><textarea v-model="selectedApi.requestXML" :disabled="running" @input="resetResult(selectedApi)" rows="5" spellcheck="false"></textarea></label>
        <div v-if="selectedApi" class="xml-preview"><div class="code-heading"><span>Response XML</span><span>{{ selectedApi.result }}</span></div><pre>{{ selectedApi.responseXML || '尚未有模擬回應' }}</pre></div>
        <p v-if="selectedApi?.testMessage" class="last-message">{{ selectedApi.testMessage }}</p>
        <p v-if="!selectedApi" class="empty-detail">選取介面後檢視 Request／Response 與來源欄位。</p>
      </aside>
    </section>

    <section class="run-panel">
      <div class="run-heading"><div><p class="eyebrow">BATCH RUN</p><h2>測試進度</h2></div><strong>{{ progress }}%</strong></div>
      <div class="progress-track"><i :style="{ width: `${progress}%` }"></i></div>
      <p class="progress-label">{{ progressLabel }}</p>
      <div class="run-times"><span>開始：{{ formatDate(runStartedAt) }}</span><span>結束：{{ formatDate(runEndedAt) }}</span></div>
      <div v-if="resultChart.length" class="response-chart" aria-label="上次模擬的介面回應時間"><p>上次模擬快照；修改設定後不代表已重新測試。</p>
        <div v-for="api in resultChart" :key="api.id" class="chart-row"><span>{{ api.integratedName }} · {{ api.integratedServiceName }}</span><div class="bar-track"><i :class="api.result === '失敗' ? 'bar-fail' : 'bar-pass'" :style="{ width: api.barWidth }"></i></div><strong>{{ api.duration?.toFixed(3) }}s</strong></div>
      </div>
    </section>

    <footer class="page-footer">資料只存在目前分頁記憶體；關閉或重整即還原 DEV 樣本。本頁沒有呼叫 wsSYS、wsWIP、COM_ERP、外部 URL 或資料庫。</footer>

    </div>
    <div v-if="editorOpen" class="modal-backdrop" @click.self="closeEditor">
      <section class="editor-modal" role="dialog" aria-modal="true" aria-labelledby="editor-title">
        <header class="modal-heading"><div><p class="eyebrow">DEV MEMORY ONLY</p><h2 id="editor-title">{{ editorMode === 'add' ? '新增介面' : editorMode === 'edit' ? '編輯介面' : '複製介面' }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeEditor">×</button></header>
        <div class="editor-grid">
          <label><span>External System</span><input :value="draft.integratedName" disabled></label>
          <label><span>Service Class</span><select v-model.number="draft.serviceClass" :disabled="editorMode === 'edit'"><option :value="0">0 · MES 接收端</option><option :value="1">1 · MES 發起端</option></select></label>
          <label><span>Service Name *</span><input v-model="draft.integratedServiceName" maxlength="120" :disabled="editorMode === 'edit'"></label>
          <label><span>ExecuteSequence</span><input v-model.number="draft.executeSequence" type="number" min="0"></label>
          <label><span>FunctionKey</span><input v-model="draft.functionKey" :disabled="draft.standardMethod"></label>
          <label><span>InvokeWSType</span><input v-model="draft.invokeWsType" :disabled="draft.standardMethod"></label>
          <label><span>Service Transtype</span><select v-model="draft.serviceTranstype" :disabled="draft.standardMethod"><option>同步</option><option>非同步</option></select></label>
          <label><span>介面類型</span><input :value="draft.standardMethod ? '標準介面（鎖定）' : '二開介面（新增預設）'" disabled></label>
          <label><span>DEV 結果樣本</span><select v-model="draft.mockOutcome"><option value="success">成功</option><option value="failure">失敗</option></select></label>
          <label class="wide"><span>Service Description</span><textarea v-model="draft.serviceDescription" rows="2"></textarea></label>
          <label class="wide"><span>SelfTestDataInitial（不執行）</span><textarea v-model="draft.selfTestDataInitial" rows="2" spellcheck="false" placeholder="僅文字欄位；DEV 絕不執行"></textarea></label>
          <label class="wide"><span>SelfTestDataRecovery（不執行）</span><textarea v-model="draft.selfTestDataRecovery" rows="2" spellcheck="false" placeholder="僅文字欄位；DEV 絕不執行"></textarea></label>
        </div>
        <p v-if="formError" class="form-error" role="alert">{{ formError }}</p>
        <div class="modal-actions"><button class="button" type="button" @click="closeEditor">取消</button><button class="button button-primary" type="button" @click="saveDraft">儲存到本頁記憶體</button></div>
      </section>
    </div>
  </main>
</template>

<style scoped>
.integration-page{display:grid;gap:15px;padding:19px 22px 24px;color:#203246;background:#f5f8fa;min-height:100%}.page-heading,.heading-actions,.system-card-heading,.system-actions,.panel-heading,.crud-actions,.run-heading,.run-times,.code-heading,.modal-heading,.modal-actions{display:flex;align-items:center;justify-content:space-between;gap:10px}.page-heading{align-items:flex-start}.page-heading h1{margin:3px 0;font-size:25px}.eyebrow{margin:0;color:#337c85;font-size:10px;font-weight:850;letter-spacing:.14em}.subhead{margin:5px 0 0;color:#718196;font-size:12px}.heading-actions,.crud-actions{flex-wrap:wrap}.button{border:1px solid #cad6df;border-radius:7px;padding:8px 12px;background:#fff;color:#294459;font:inherit;font-size:11px;font-weight:750;cursor:pointer;white-space:nowrap}.button:hover:not(:disabled){border-color:#82aeb5;background:#f5fbfb}.button:disabled{opacity:.45;cursor:not-allowed}.button-primary{border-color:#126b78;background:#126b78;color:#fff}.button-primary:hover:not(:disabled){border-color:#0b5864;background:#0b5864;color:#fff}.button-danger,.button-danger-outline{border-color:#b94343;background:#b94343;color:white}.button-danger-outline{background:white;color:#a33c3c}.button.small{padding:6px 9px;font-size:10px}.safety-banner{display:flex;gap:10px;align-items:flex-start;padding:11px 14px;border:1px solid #e5c387;border-radius:9px;background:#fff7e8;color:#765629;font-size:11px;line-height:1.55}.safety-banner strong{white-space:nowrap}.system-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}.system-card,.overview-card,.api-panel,.detail-panel,.run-panel{border:1px solid #dce5eb;border-radius:10px;background:#fff;box-shadow:0 3px 12px #1b34400a}.system-card{padding:14px}.system-card.has-failure{border-color:#e0baba}.system-card-heading h2{margin:3px 0 0;font-size:17px}.system-state{border-radius:99px;padding:4px 8px;background:#e9f5f1;color:#28745c;font-size:9px;font-weight:800}.system-state.failed{background:#ffeded;color:#ae3434}.system-type{margin:9px 0 2px;color:#4d687b;font-size:11px;font-weight:700}.system-url{margin:0;color:#8292a0;font:10px ui-monospace,monospace;overflow-wrap:anywhere}.system-actions{margin-top:12px}.direction-button{display:flex;flex:1;align-items:center;justify-content:space-between;gap:7px;border:1px solid #dce5eb;border-radius:7px;padding:8px 10px;background:#f8fafb;color:#465f72;font:inherit;font-size:10px;cursor:pointer}.direction-button strong{color:#203d52}.direction-button.active{border-color:#4e9aa2;background:#eef9f9;color:#126b78}.overview-grid{display:grid;grid-template-columns:repeat(7,minmax(0,1fr));gap:9px}.overview-card{display:grid;gap:5px;padding:11px 12px;min-width:0}.overview-card>span{color:#748697;font-size:10px;font-weight:700}.overview-card>strong{color:#203d52;font-size:19px;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.overview-card .small-value{font-size:12px}.overview-card small{color:#92a0ad;font-size:9px}.completion-card strong{color:#137986}.gauge-track,.progress-track,.bar-track{overflow:hidden;border-radius:99px;background:#edf1f4}.gauge-track{height:6px}.gauge-track i,.progress-track i,.bar-track i{display:block;height:100%;border-radius:99px;background:#27a38b;transition:width .25s ease}.workbench{display:grid;grid-template-columns:minmax(0,1.35fr) minmax(310px,.85fr);gap:12px;align-items:start}.api-panel,.detail-panel{padding:14px;min-width:0}.panel-heading{align-items:flex-start}.panel-heading h2,.run-heading h2,.modal-heading h2{margin:3px 0 0;font-size:16px}.direction-tabs{display:flex;gap:4px;margin:12px 0 8px;border-bottom:1px solid #e4ebef}.direction-tabs button{padding:9px 12px;border:0;border-bottom:2px solid transparent;background:transparent;color:#6c8090;font:inherit;font-size:10px;font-weight:750;cursor:pointer}.direction-tabs button.active{border-color:#177a86;color:#126b78}.direction-tabs button span{margin-left:5px;color:#9aa7b3}.table-wrap{overflow:auto;max-height:315px}table{width:100%;border-collapse:collapse;text-align:left;font-size:10px}th{position:sticky;top:0;background:#f7f9fa;color:#768897;font-size:9px;font-weight:800;z-index:1}th,td{padding:8px 9px;border-bottom:1px solid #edf1f3;white-space:nowrap}tbody tr{cursor:pointer}tbody tr:hover,tbody tr.selected{background:#eff8f8}td strong{display:block;color:#29465a;font-size:10px}td small{display:block;margin-top:3px;color:#8b99a5;font-size:9px}.result-pill{display:inline-block;border-radius:99px;padding:3px 7px;background:#f0f3f5;color:#6b7c89;font-size:9px;font-weight:750}.result-pill.pass{background:#e7f5ef;color:#24765a}.result-pill.fail{background:#ffeded;color:#a33434}.result-pill.running{background:#e9f3fb;color:#356f9e}.empty-row{text-align:center;padding:24px;color:#8a99a6;white-space:normal}.api-meta{display:grid;gap:7px;margin:12px 0}.api-meta div{display:grid;grid-template-columns:82px minmax(0,1fr);gap:8px;font-size:10px}.api-meta dt{color:#8393a0}.api-meta dd{margin:0;color:#3d5668;overflow-wrap:anywhere}.xml-preview{margin-top:10px;border:1px solid #e1e8ed;border-radius:7px;overflow:hidden}.code-heading{padding:7px 9px;background:#f6f9fa;color:#536b7d;font-size:9px;font-weight:800}.code-heading span:last-child{color:#96a2ac;font-weight:500}pre{max-height:106px;overflow:auto;margin:0;padding:9px;background:#fbfcfd;color:#516778;font:9px/1.5 ui-monospace,monospace;white-space:pre-wrap;overflow-wrap:anywhere}.last-message{margin:9px 0 0;border-left:3px solid #7aadb1;padding:7px 9px;background:#f3f9f9;color:#456773;font-size:10px;line-height:1.5}.empty-detail{padding:28px 12px;color:#8b9aa5;text-align:center;font-size:11px}.run-panel{padding:14px}.run-heading>strong{color:#167987;font-size:20px}.progress-track{height:8px;margin-top:11px}.progress-track i{background:#167987}.progress-label{margin:8px 0;color:#61798b;font-size:10px}.run-times{justify-content:flex-start;flex-wrap:wrap;color:#8b9aa5;font-size:9px}.response-chart{display:grid;gap:6px;margin-top:13px;padding-top:11px;border-top:1px solid #edf1f3}.chart-row{display:grid;grid-template-columns:minmax(140px,220px) minmax(40px,1fr) 48px;align-items:center;gap:8px;color:#687e8e;font-size:9px}.chart-row>span{overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.bar-track{height:6px}.bar-track .bar-pass{background:#3eaa91}.bar-track .bar-fail{background:#d76b6b}.chart-row>strong{text-align:right;color:#536b7c;font:9px ui-monospace,monospace}.page-footer{color:#8594a1;font-size:9px}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:22px;background:#172b3c88}.editor-modal{display:grid;gap:13px;width:min(820px,100%);max-height:92vh;overflow:auto;border:1px solid #d4dfe6;border-radius:12px;padding:18px;background:#fff;box-shadow:0 20px 70px #13263655}.modal-heading{align-items:flex-start}.icon-button{width:30px;height:30px;border:1px solid #d5dfe6;border-radius:7px;background:#fff;color:#536b7d;font-size:20px;cursor:pointer}.editor-grid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:10px}.editor-grid label{display:grid;gap:5px;color:#5b7284;font-size:10px;font-weight:750}.editor-grid label.wide{grid-column:1/-1}.editor-grid input,.editor-grid select,.editor-grid textarea{width:100%;min-width:0;border:1px solid #d2dde5;border-radius:6px;padding:8px;background:#fff;color:#29465a;font:inherit;font-size:10px;font-weight:450}.editor-grid textarea{resize:vertical;font-family:ui-monospace,monospace}.editor-grid .check-field{display:flex;align-items:center}.check-field input{width:auto}.form-error{margin:0;color:#a33434;font-size:10px;font-weight:750}.modal-actions{justify-content:flex-end;padding-top:7px;border-top:1px solid #edf1f3}@media(max-width:1050px){.overview-grid{grid-template-columns:repeat(3,minmax(0,1fr))}.workbench{grid-template-columns:1fr}.detail-panel{order:2}}@media(max-width:760px){.integration-page{padding:13px}.page-heading{flex-direction:column}.heading-actions{justify-content:flex-start}.system-grid{grid-template-columns:1fr}.overview-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.panel-heading{flex-direction:column}.crud-actions{justify-content:flex-start}.editor-grid{grid-template-columns:1fr}.editor-grid label.wide{grid-column:auto}.chart-row{grid-template-columns:minmax(90px,140px) minmax(30px,1fr) 44px}.safety-banner{flex-direction:column;gap:4px}}
.request-editor{display:grid;gap:5px;margin-top:10px;color:#536b7d;font-size:9px;font-weight:800}.request-editor textarea{width:100%;resize:vertical;border:1px solid #d2dde5;border-radius:6px;padding:8px;background:#fbfcfd;color:#516778;font:9px/1.5 ui-monospace,monospace}.request-editor textarea:focus{outline:2px solid #b6dce0;border-color:#72aeb5}
</style>
