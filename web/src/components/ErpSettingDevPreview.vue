<script setup lang="ts">
import { computed, onBeforeUnmount, reactive, ref, watch } from 'vue'

type EaiType = 0 | 1
type EapMode = 0 | 1 | 2
type ErpOption = { key: string; label: string; passwordRequired: boolean; eaiRegistration: boolean; queueEnabled: boolean }
type ErpDraft = {
  erpName: string; eaiType: EaiType; url: string; organization: string; user: string; version: string
  language: string; entId: string; mesProductName: string; mesProductVersion: string; mesIp: string; mesId: string
  calledProductName: string; calledProductVersion: string; calledIp: string; calledId: string; calledServerVersion: string
  eapMode: EapMode; queueServer: string; requestQueue: string; responseQueue: string; requestQueueMes: string
  responseQueueEap: string; queueUser: string; activeMqType: string; erpPasswordConfigured: boolean
  queuePasswordConfigured: boolean; dataStamp: number; creator: string; createDate: string; reviser: string; reviseDate: string
}
type ErpRecord = ErpDraft
type QueueRecord = {
  id: number; erpName: string; description: string; externalSystem: string; serverName: string; queueServer: string
  requestQueue: string; responseQueue: string; requestQueueMes: string; responseQueueEap: string
}
type QueueDraft = Omit<QueueRecord, 'id'>

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const nowLabel = () => new Date().toLocaleString('zh-TW', { hour12: false })
const erpOptions: ErpOption[] = [
  { key: 'TIPTOP', label: 'TIPTOP', passwordRequired: true, eaiRegistration: false, queueEnabled: false },
  { key: 'WORKFLOW', label: 'Workflow', passwordRequired: false, eaiRegistration: false, queueEnabled: false },
  { key: 'T100', label: 'T100', passwordRequired: true, eaiRegistration: true, queueEnabled: false },
  { key: 'TIPTOP_QC', label: 'TIPTOP_QC', passwordRequired: true, eaiRegistration: true, queueEnabled: false },
  { key: 'TIPTOPICD', label: 'TIPTOPICD', passwordRequired: true, eaiRegistration: false, queueEnabled: false },
  { key: 'E10ICD', label: 'E10ICD', passwordRequired: true, eaiRegistration: true, queueEnabled: false },
  { key: 'EQP', label: 'EQP', passwordRequired: false, eaiRegistration: true, queueEnabled: true },
  { key: 'EDA', label: 'EDA', passwordRequired: false, eaiRegistration: true, queueEnabled: true },
  { key: 'OTHER', label: '其他系統', passwordRequired: false, eaiRegistration: true, queueEnabled: false },
]
const activeOptions = [
  { key: 'TIPTOP', label: 'TIPTOP' }, { key: 'WORKFLOW', label: 'Workflow' }, { key: 'T100', label: 'T100' },
  { key: 'TIPTOPICD', label: 'TIPTOPICD' }, { key: 'E10ICD', label: 'E10ICD' }, { key: 'NONE', label: '其他／不啟用' },
]
const fixtureStamp = '2026-12-02'

function blankDraft(erpName = ''): ErpDraft {
  return {
    erpName, eaiType: 0, url: '', organization: '', user: '', version: '', language: '', entId: '',
    mesProductName: '', mesProductVersion: '', mesIp: '', mesId: '', calledProductName: '', calledProductVersion: '',
    calledIp: '', calledId: '', calledServerVersion: '', eapMode: 0, queueServer: '', requestQueue: '', responseQueue: '',
    requestQueueMes: '', responseQueueEap: '', queueUser: '', activeMqType: '0', erpPasswordConfigured: false,
    queuePasswordConfigured: false, dataStamp: 0, creator: 'DEV01', createDate: '', reviser: 'DEV01', reviseDate: '',
  }
}

const configurations = ref<ErpRecord[]>([
  {
    ...blankDraft('TIPTOP'), eaiType: 0, url: 'https://erp.example.invalid/tiptop', organization: 'DEMO01', user: 'ERP_DEMO',
    version: 'GP 5.0', language: 'zh_TW', entId: 'D01', erpPasswordConfigured: true, dataStamp: 4,
    creator: 'DEV01', createDate: `${fixtureStamp} 08:30`, reviser: 'DEV02', reviseDate: `${fixtureStamp} 09:10`,
  },
  {
    ...blankDraft('EQP'), eaiType: 1, url: 'https://eap.example.invalid/service', organization: 'DEMO02', user: 'EAP_DEMO',
    version: 'N/A', mesProductName: 'YMES-DEMO', mesProductVersion: '1.0', mesIp: '192.0.2.20', mesId: 'MES01',
    calledProductName: 'EAP-DEMO', calledProductVersion: '2.0', calledIp: '192.0.2.30', calledId: 'EAP01',
    calledServerVersion: 'DEV', eapMode: 2, queueServer: 'DEV-MQ-01', requestQueue: 'MES.REQUEST', responseQueue: 'EAP.RESPONSE',
    requestQueueMes: 'MES.REQUEST.IN', responseQueueEap: 'EAP.RESPONSE.OUT', queueUser: 'queue_demo',
    erpPasswordConfigured: false, queuePasswordConfigured: true, dataStamp: 2,
    creator: 'DEV02', createDate: `${fixtureStamp} 08:45`, reviser: 'DEV02', reviseDate: `${fixtureStamp} 08:45`,
  },
  {
    ...blankDraft('WORKFLOW'), eaiType: 1, url: 'https://workflow.example.invalid/api', organization: 'DEMO01', user: 'FLOW_DEMO',
    version: 'N/A', dataStamp: 1, creator: 'DEV01', createDate: `${fixtureStamp} 08:55`, reviser: 'DEV01', reviseDate: `${fixtureStamp} 08:55`,
  },
])
const selectedErp = ref('TIPTOP')
const activeErp = ref('TIPTOP')
const draft = reactive<ErpDraft>(blankDraft('TIPTOP'))
const erpPasswordDraft = ref('')
const queuePasswordDraft = ref('')
const notice = ref('只使用合成 DEV 設定；不讀取資料庫、不連線 ERP／EAP。')
const formError = ref('')
const audit = ref<string[]>([`DEV fixture 載入（${fixtureStamp}）；無真實帳號或密碼。`])
const queueModalOpen = ref(false)
const queueRows = ref<QueueRecord[]>([
  { id: 1, erpName: 'EQP', description: '合成設備訊息佇列', externalSystem: 'EQP', serverName: 'DEV-MQ-01', queueServer: 'DEV-MQ-01', requestQueue: 'MES.REQUEST', responseQueue: 'EAP.RESPONSE', requestQueueMes: 'MES.REQUEST.IN', responseQueueEap: 'EAP.RESPONSE.OUT' },
])
const queueEditorOpen = ref(false)
const queueEditorMode = ref<'add' | 'edit' | 'copy'>('add')
const queueEditingId = ref<number | null>(null)
const queueError = ref('')
const queueDraft = reactive<QueueDraft>({ erpName: 'EQP', description: '', externalSystem: 'EQP', serverName: '', queueServer: '', requestQueue: '', responseQueue: '', requestQueueMes: '', responseQueueEap: '' })
let nextQueueId = 2

const selectedOption = computed(() => erpOptions.find((option) => option.key === draft.erpName) ?? erpOptions[0])
const isQueueEnabled = computed(() => selectedOption.value?.queueEnabled ?? false)
const isEaiRegistrationEnabled = computed(() => selectedOption.value?.eaiRegistration ?? false)
const isNewConfiguration = computed(() => !configurations.value.some((record) => record.erpName === draft.erpName))
const visibleQueueRows = computed(() => queueRows.value.filter((row) => row.erpName === draft.erpName))
const eapModeLabel = computed(() => ['WebService', 'MSMQ', 'ActiveMQ'][draft.eapMode] ?? 'WebService')

function recordFor(erpName: string): ErpRecord | undefined {
  return configurations.value.find((record) => record.erpName === erpName)
}

function loadSelected(): void {
  const record = recordFor(selectedErp.value)
  Object.assign(draft, record ? { ...record } : blankDraft(selectedErp.value))
  erpPasswordDraft.value = ''
  queuePasswordDraft.value = ''
  formError.value = ''
  notice.value = record
    ? `已載入合成設定 ${record.erpName}；密碼只顯示「已設定」狀態，欄位留白表示沿用。`
    : `新增合成 ${selectedErp.value} 設定；尚未儲存。`
}

function startNew(): void {
  selectedErp.value = ''
  Object.assign(draft, blankDraft(''))
  erpPasswordDraft.value = ''
  queuePasswordDraft.value = ''
  formError.value = ''
  notice.value = '選擇外部系統後可建立一筆合成設定。'
}

function setActiveErp(key: string): void {
  activeErp.value = key
}

function validate(): string {
  const option = erpOptions.find((item) => item.key === draft.erpName)
  if (!option) return '請選擇外部系統。'
  if (!draft.url.trim()) return 'ERP Web 服務網址必填。'
  if (!draft.url.trim().startsWith('http://') && !draft.url.trim().startsWith('https://')) return 'ERP Web 服務網址需以 http:// 或 https:// 開頭。'
  if (!draft.user.trim()) return 'ERP 使用者必填。'
  if (!draft.organization.trim()) return '營運中心代碼必填。'
  if (!draft.version.trim()) return 'ERP 版本必選。'
  if (option.passwordRequired && !draft.erpPasswordConfigured && !erpPasswordDraft.value) return '此 ERP 類型需要密碼。'
  if (draft.erpName === 'TIPTOP' && !draft.language) return 'TIPTOP 必須選擇語系。'
  if (isEaiRegistrationEnabled.value) {
    if (!draft.mesProductName.trim()) return 'MES Product Name 必填。'
    if (!draft.mesProductVersion.trim()) return 'MES Product Version 必填。'
    if (!draft.mesIp.trim()) return 'MES IP 必填。'
    if (!draft.calledProductName.trim()) return 'Called Product Name 必填。'
    if (!draft.calledProductVersion.trim()) return 'Called Product Version 必填。'
    if (!draft.calledIp.trim()) return 'Called IP 必填。'
  }
  if (isQueueEnabled.value && draft.eapMode === 2) {
    if (!draft.queueUser.trim()) return 'ActiveMQ Queue User ID 必填。'
    if (!draft.queuePasswordConfigured && !queuePasswordDraft.value) return 'ActiveMQ Queue Password 必填。'
  }
  if (activeErp.value !== 'NONE' && activeErp.value !== draft.erpName && !recordFor(activeErp.value)) {
    return `目前沒有 ${activeErp.value} 的設定；請先建立該系統設定，或選擇「其他／不啟用」。`
  }
  return ''
}

function saveConfiguration(): void {
  formError.value = validate()
  if (formError.value) return

  const existing = recordFor(draft.erpName)
  const timestamp = nowLabel()
  const saved: ErpRecord = {
    ...draft,
    erpPasswordConfigured: Boolean(erpPasswordDraft.value) || draft.erpPasswordConfigured,
    queuePasswordConfigured: Boolean(queuePasswordDraft.value) || draft.queuePasswordConfigured,
    dataStamp: existing ? existing.dataStamp + 1 : 1,
    creator: existing?.creator ?? 'DEV01', createDate: existing?.createDate ?? timestamp,
    reviser: 'DEV01', reviseDate: timestamp,
  }
  const index = configurations.value.findIndex((record) => record.erpName === saved.erpName)
  if (index >= 0) configurations.value.splice(index, 1, saved)
  else configurations.value.push(saved)
  selectedErp.value = saved.erpName
  Object.assign(draft, { ...saved })
  erpPasswordDraft.value = ''
  queuePasswordDraft.value = ''
  audit.value.unshift(`${timestamp} · ${existing ? '修改' : '新增'} ${saved.erpName} 設定 · DataStamp ${saved.dataStamp} · 已清除本機密碼輸入`)
  notice.value = `已在本頁模擬${existing ? '修改' : '新增'} ${saved.erpName}；未呼叫 Service，密碼值未保留。`
  formError.value = ''
}

function openQueueManager(): void {
  queueModalOpen.value = true
}

function resetQueueDraft(row?: QueueRecord, mode: 'add' | 'edit' | 'copy' = 'add'): void {
  queueEditorMode.value = mode
  queueEditingId.value = mode === 'edit' && row ? row.id : null
  Object.assign(queueDraft, row
    ? { erpName: draft.erpName, description: row.description, externalSystem: draft.erpName, serverName: row.serverName, queueServer: row.queueServer, requestQueue: row.requestQueue, responseQueue: row.responseQueue, requestQueueMes: row.requestQueueMes, responseQueueEap: row.responseQueueEap }
    : { erpName: draft.erpName, description: '', externalSystem: draft.erpName, serverName: '', queueServer: '', requestQueue: '', responseQueue: '', requestQueueMes: '', responseQueueEap: '' })
  queueError.value = ''
  queueEditorOpen.value = true
}

function saveQueue(): void {
  const required: Array<[keyof QueueDraft, string]> = [
    ['description', '說明'], ['queueServer', 'Queue Server'], ['requestQueue', 'Request Message Queue'],
    ['responseQueue', 'Response Message Queue'], ['serverName', 'Listening Server Name'],
    ['requestQueueMes', 'Request Message Queue MES'], ['responseQueueEap', 'Response Message Queue EAP'],
  ]
  const missing = required.find(([key]) => !String(queueDraft[key] ?? '').trim())
  if (missing) {
    queueError.value = `${missing[1]} 必填。`
    return
  }
  if (queueEditorMode.value === 'edit' && queueEditingId.value !== null) {
    const index = queueRows.value.findIndex((row) => row.id === queueEditingId.value)
    if (index >= 0) queueRows.value.splice(index, 1, { ...queueDraft, id: queueEditingId.value })
  } else {
    queueRows.value.push({ ...queueDraft, id: nextQueueId++ })
  }
  audit.value.unshift(`${nowLabel()} · 佇列設定${queueEditorMode.value === 'edit' ? '修改' : queueEditorMode.value === 'copy' ? '複製' : '新增'} · ${draft.erpName} · 本機模擬`)
  queueEditorOpen.value = false
  queueError.value = ''
}

function deleteQueue(id: number): void {
  queueRows.value = queueRows.value.filter((row) => row.id !== id)
  audit.value.unshift(`${nowLabel()} · 刪除合成佇列設定 · ${draft.erpName} · 本機模擬`)
}

function updateEapMode(value: string): void {
  draft.eapMode = Number(value) as EapMode
  if (draft.eapMode === 2 && draft.erpName === 'EDA') draft.activeMqType = '1'
  else if (draft.eapMode === 2) draft.activeMqType = '0'
}

function onEapModeChange(event: Event): void {
  const target = event.target
  if (target instanceof HTMLSelectElement) updateEapMode(target.value)
}

loadSelected()
const seedConfigurations = configurations.value.map((row) => ({ ...row }))
const seedQueueRows = queueRows.value.map((row) => ({ ...row }))
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  queueModalOpen.value = false; queueEditorOpen.value = false; erpPasswordDraft.value = ''; queuePasswordDraft.value = ''
  configurations.value = seedConfigurations.map((row) => ({ ...row })); queueRows.value = seedQueueRows.map((row) => ({ ...row })); nextQueueId = 2
  selectedErp.value = 'TIPTOP'; activeErp.value = 'TIPTOP'; loadSelected(); formError.value = ''
  queueEditorMode.value = 'add'; queueEditingId.value = null; queueError.value = ''
  Object.assign(queueDraft, { erpName: 'EQP', description: '', externalSystem: 'EQP', serverName: '', queueServer: '', requestQueue: '', responseQueue: '', requestQueueMes: '', responseQueueEap: '' })
  notice.value = '只使用合成 DEV 設定；不讀取資料庫、不連線 ERP／EAP。'; audit.value = [`DEV fixture 載入（${fixtureStamp}）；無真實帳號或密碼。`]
}, { flush: 'sync' })
onBeforeUnmount(() => { erpPasswordDraft.value = ''; queuePasswordDraft.value = '' })
</script>

<template>
  <div class="erp-setting-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-header">
      <div>
        <div class="breadcrumb">SYSTEM / SETTINGS / SS203</div>
        <div class="title-row"><div class="title-mark">↔</div><div><h1>外部系統整合設定</h1><p>ERP API 與中台連線參數、EAI 註冊資訊、訊息佇列設定</p></div></div>
      </div>
      <button class="icon-close" type="button" aria-label="關閉" @click="emit('close')">×</button>
    </header>

    <div class="dev-banner"><b>DEV 假資料</b><span>頁面僅使用合成資料，不連線 ERP、EAP、舊 Service 或資料庫。密碼欄採唯寫方式；只顯示是否已設定，不載入或保存密碼。</span></div>

    <section class="top-grid">
      <article class="card selector-card">
        <div class="section-heading"><div><span class="eyebrow">ERP CONFIGURATION</span><h2>外部系統</h2></div><button class="secondary-button" type="button" @click="startNew">＋ 新增設定</button></div>
        <label class="field"><span>選擇外部系統</span><select v-model="selectedErp" @change="loadSelected"><option value="">請選擇</option><option v-for="option in erpOptions" :key="option.key" :value="option.key">{{ option.label }}</option></select></label>
        <div class="config-state"><span class="state-dot" :class="isNewConfiguration ? 'state-new' : ''"></span><b>{{ isNewConfiguration ? '新增模式' : '已載入合成設定' }}</b><span v-if="!isNewConfiguration" class="mono">DataStamp {{ draft.dataStamp }}</span></div>
      </article>
      <article class="card active-card">
        <div class="section-heading"><div><span class="eyebrow">ACTIVE INTEGRATION</span><h2>目前啟用的 ERP</h2></div><span class="active-badge">{{ activeOptions.find((item) => item.key === activeErp)?.label }}</span></div>
        <div class="radio-grid">
          <label v-for="option in activeOptions" :key="option.key" class="radio-option" :class="{ selected: activeErp === option.key }"><input type="radio" name="active-erp" :checked="activeErp === option.key" @change="setActiveErp(option.key)"><span>{{ option.label }}</span></label>
        </div>
        <p class="hint">儲存時會模擬將既有 ActiveERP 清除，再設定所選系統；此處不會修改資料庫。</p>
      </article>
    </section>

    <section class="card editor-card">
      <div class="tab-row">
        <div class="tabs"><button type="button" :class="{ active: draft.eaiType === 0 }" @click="draft.eaiType = 0">API</button><button type="button" :class="{ active: draft.eaiType === 1 }" @click="draft.eaiType = 1">MiddleWare</button></div>
        <span class="tab-caption">EAI_TYPE = {{ draft.eaiType }} · {{ draft.eaiType === 0 ? 'ERP API 連線' : '中台連線' }}</span>
      </div>

      <div class="section-heading form-heading"><div><span class="eyebrow">CONNECTION DETAILS</span><h2>{{ selectedOption.label }} · {{ draft.eaiType === 0 ? 'API' : 'MiddleWare' }} 設定</h2></div><span class="tag">{{ isNewConfiguration ? 'NEW' : 'EDIT' }}</span></div>
      <div class="form-grid">
        <label class="field"><span>ERP Web 服務網址 <em>*</em></span><input v-model="draft.url" type="url" placeholder="https://erp.example.invalid/service"></label>
        <label class="field"><span>營運中心代碼 <em>*</em></span><input v-model="draft.organization" maxlength="20" placeholder="Organization"></label>
        <label class="field"><span>ERP 使用者 <em>*</em></span><input v-model="draft.user" maxlength="20" placeholder="ERP user"></label>
        <label class="field"><span>ERP 版本 <em>*</em></span><select v-model="draft.version"><option value="">請選擇</option><option v-if="draft.erpName === 'TIPTOP' || draft.erpName === 'TIPTOPICD'">GP 5.0</option><option v-if="draft.erpName === 'TIPTOP' || draft.erpName === 'TIPTOPICD'">GP 3.X</option><option v-if="draft.erpName === 'TIPTOP' || draft.erpName === 'TIPTOPICD'">BDL</option><option>N/A</option></select></label>
        <label class="field"><span>ERP 密碼 <em v-if="selectedOption.passwordRequired">*</em></span><input v-model="erpPasswordDraft" type="password" autocomplete="new-password" :placeholder="draft.erpPasswordConfigured ? '留白沿用已設定密碼' : '輸入密碼（唯寫）'"><small><i class="secure-dot"></i>{{ draft.erpPasswordConfigured ? '合成資料：已設定；不回傳密碼值' : '尚未設定' }} · 輸入值儲存後立即清除</small></label>
        <label class="field"><span>語系 <em v-if="draft.erpName === 'TIPTOP'">*</em></span><select v-model="draft.language"><option value="">請選擇</option><option value="zh_TW">Traditional Chinese</option><option value="zh_CN">Simplify Chinese</option><option value="en_US">English</option></select></label>
        <label class="field"><span>ERP EntID</span><input v-model="draft.entId" maxlength="5" placeholder="選填"></label>
      </div>

      <section v-if="isEaiRegistrationEnabled" class="subsection">
        <div class="section-heading"><div><span class="eyebrow">EAI REGISTRATION</span><h3>系統註冊資訊</h3></div><span class="required-note">標示 * 為舊表單必填</span></div>
        <div class="form-grid compact-grid">
          <label class="field"><span>MES Product Name <em>*</em></span><input v-model="draft.mesProductName" maxlength="50"></label>
          <label class="field"><span>MES Product Version <em>*</em></span><input v-model="draft.mesProductVersion" maxlength="10"></label>
          <label class="field"><span>MES IP <em>*</em></span><input v-model="draft.mesIp" maxlength="20"></label>
          <label class="field"><span>MES ID</span><input v-model="draft.mesId" maxlength="10"></label>
          <label class="field"><span>Called Product Name <em>*</em></span><input v-model="draft.calledProductName" maxlength="50"></label>
          <label class="field"><span>Called Product Version <em>*</em></span><input v-model="draft.calledProductVersion" maxlength="10"></label>
          <label class="field"><span>Called IP <em>*</em></span><input v-model="draft.calledIp" maxlength="20"></label>
          <label class="field"><span>Called ID</span><input v-model="draft.calledId" maxlength="10"></label>
          <label class="field"><span>Called Service Version</span><input v-model="draft.calledServerVersion" maxlength="5"></label>
        </div>
      </section>

      <section v-if="isQueueEnabled" class="subsection queue-section">
        <div class="section-heading"><div><span class="eyebrow">EAP / MESSAGE QUEUE</span><h3>設備訊息交換設定</h3></div><button class="secondary-button" type="button" @click="openQueueManager">佇列設定（{{ visibleQueueRows.length }}）</button></div>
        <div class="form-grid compact-grid">
          <label class="field"><span>EAP Mode <em>*</em></span><select :value="draft.eapMode" @change="onEapModeChange"><option :value="0">WebService（0）</option><option :value="1">MSMQ（1）</option><option :value="2">ActiveMQ（2）</option></select></label>
          <label class="field"><span>Queue Server</span><input v-model="draft.queueServer" :disabled="draft.eapMode === 0" maxlength="50"></label>
          <label class="field"><span>Request Message Queue</span><input v-model="draft.requestQueue" :disabled="draft.eapMode === 0" maxlength="100"></label>
          <label class="field"><span>Response Message Queue</span><input v-model="draft.responseQueue" :disabled="draft.eapMode === 0" maxlength="100"></label>
          <label class="field"><span>Request Message Queue MES</span><input v-model="draft.requestQueueMes" :disabled="draft.eapMode === 0" maxlength="100"></label>
          <label class="field"><span>Response Message Queue EAP</span><input v-model="draft.responseQueueEap" :disabled="draft.eapMode === 0" maxlength="100"></label>
          <template v-if="draft.eapMode === 2">
            <label class="field"><span>ActiveMQ Type</span><select v-model="draft.activeMqType"><option value="0">ActiveMQ</option><option value="1">其他類型（EDA fixture）</option></select></label>
            <label class="field"><span>Queue User ID <em>*</em></span><input v-model="draft.queueUser" maxlength="50"></label>
            <label class="field"><span>Queue Password <em>*</em></span><input v-model="queuePasswordDraft" type="password" autocomplete="new-password" :placeholder="draft.queuePasswordConfigured ? '留白沿用已設定密碼' : '輸入密碼（唯寫）'"><small><i class="secure-dot"></i>{{ draft.queuePasswordConfigured ? '合成資料：已設定；不回傳密碼值' : '尚未設定' }} · 不保留密碼值</small></label>
          </template>
        </div>
        <p class="hint">EAP_FILTERMODE=0／空值時使用新版佇列維護表單；1 時使用舊版。DEV 以新版欄位合成預覽。</p>
      </section>

      <div v-if="formError" class="error-banner" role="alert">{{ formError }}</div>
      <div class="form-footer"><div class="audit-meta"><span>建立者 {{ draft.creator || '—' }} · {{ draft.createDate || '尚未建立' }}</span><span>修改者 {{ draft.reviser || '—' }} · {{ draft.reviseDate || '—' }}</span></div><div class="actions"><button class="secondary-button" type="button" @click="emit('close')">關閉</button><button class="primary-button" type="button" @click="saveConfiguration">確認儲存</button></div></div>
    </section>

    <section class="bottom-grid">
      <article class="card state-card"><div class="section-heading"><div><span class="eyebrow">LOCAL SIMULATION</span><h2>本機操作回饋</h2></div><span class="tag">DEV ONLY</span></div><p>{{ notice }}</p><div class="mini-stats"><span><b>{{ configurations.length }}</b> 筆設定 fixture</span><span><b>{{ queueRows.length }}</b> 筆佇列 fixture</span><span><b>{{ activeOptions.find((item) => item.key === activeErp)?.label }}</b> 啟用狀態</span></div></article>
      <article class="card audit-card"><div class="section-heading"><div><span class="eyebrow">AUDIT PREVIEW</span><h2>操作紀錄</h2></div></div><ul><li v-for="(entry, index) in audit.slice(0, 5)" :key="`${entry}-${index}`">{{ entry }}</li></ul></article>
    </section>

    <div v-if="queueModalOpen" class="modal-backdrop" @click.self="queueModalOpen = false">
      <section class="dialog queue-dialog" role="dialog" aria-modal="true" aria-label="佇列設定">
        <header class="dialog-header"><div><span class="eyebrow">MESSAGE QUEUE BASIS</span><h2>{{ selectedOption.label }} · 佇列設定</h2><p>來源子表單支援新增、修改、複製、刪除；本頁僅處理合成資料。</p></div><button class="icon-close" type="button" aria-label="關閉" @click="queueModalOpen = false">×</button></header>
        <div class="queue-toolbar"><span>{{ visibleQueueRows.length }} 筆佇列設定</span><button class="primary-button" type="button" @click="resetQueueDraft()">＋ 新增佇列</button></div>
        <div class="table-wrap"><table><thead><tr><th>說明</th><th>系統</th><th>佇列伺服器</th><th>Request Queue</th><th>Response Queue</th><th>操作</th></tr></thead><tbody><tr v-for="row in visibleQueueRows" :key="row.id"><td>{{ row.description }}</td><td>{{ row.externalSystem }}</td><td>{{ row.queueServer }}</td><td>{{ row.requestQueue }}</td><td>{{ row.responseQueue }}</td><td class="row-actions"><button type="button" @click="resetQueueDraft(row, 'edit')">修改</button><button type="button" @click="resetQueueDraft(row, 'copy')">複製</button><button class="danger" type="button" @click="deleteQueue(row.id)">刪除</button></td></tr><tr v-if="visibleQueueRows.length === 0"><td colspan="6" class="empty-row">目前沒有佇列 fixture。使用「新增佇列」建立本機資料。</td></tr></tbody></table></div>
        <div class="dialog-footer"><span class="hint">沒有呼叫 wsSYS Add／Edit／DelMessageQueueBasis。</span><button class="secondary-button" type="button" @click="queueModalOpen = false">完成</button></div>
      </section>
    </div>

    <div v-if="queueEditorOpen" class="modal-backdrop nested" @click.self="queueEditorOpen = false">
      <section class="dialog queue-form-dialog" role="dialog" aria-modal="true" aria-label="佇列定義">
        <header class="dialog-header"><div><span class="eyebrow">QUEUE DEFINITION</span><h2>{{ queueEditorMode === 'edit' ? '修改' : queueEditorMode === 'copy' ? '複製' : '新增' }}佇列</h2></div><button class="icon-close" type="button" aria-label="關閉" @click="queueEditorOpen = false">×</button></header>
        <div class="form-grid compact-grid">
          <label class="field"><span>說明 <em>*</em></span><input v-model="queueDraft.description" maxlength="100"></label>
          <label class="field"><span>外部系統</span><input v-model="queueDraft.externalSystem" readonly></label>
          <label class="field"><span>佇列伺服器 <em>*</em></span><input v-model="queueDraft.queueServer" maxlength="50"></label>
          <label class="field"><span>Request Message Queue <em>*</em></span><input v-model="queueDraft.requestQueue" maxlength="100"></label>
          <label class="field"><span>Response Message Queue <em>*</em></span><input v-model="queueDraft.responseQueue" maxlength="100"></label>
          <label class="field"><span>Listening Server Name <em>*</em></span><input v-model="queueDraft.serverName" maxlength="50"></label>
          <label class="field"><span>Request Message Queue MES <em>*</em></span><input v-model="queueDraft.requestQueueMes" maxlength="100"></label>
          <label class="field"><span>Response Message Queue EAP <em>*</em></span><input v-model="queueDraft.responseQueueEap" maxlength="100"></label>
        </div>
        <p v-if="queueError" class="error-banner" role="alert">{{ queueError }}</p>
        <div class="dialog-footer"><span class="hint">確認後只更新此頁的合成 fixture。</span><div class="actions"><button class="secondary-button" type="button" @click="queueEditorOpen = false">取消</button><button class="primary-button" type="button" @click="saveQueue">確認</button></div></div>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </div>
</template>

<style scoped>
.erp-setting-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f4f6fa;color:#22324a;font-family:Inter,"Segoe UI","Noto Sans TC",sans-serif;font-size:12px}.page-header,.title-row,.section-heading,.tab-row,.form-footer,.actions,.queue-toolbar,.dialog-footer,.dialog-header{display:flex;align-items:center;justify-content:space-between;gap:14px}.page-header{margin:0 auto 18px;max-width:1320px;align-items:flex-start}.breadcrumb,.eyebrow{color:#8592a5;font-size:9px;font-weight:800;letter-spacing:.13em}.title-row{justify-content:flex-start;margin-top:8px}.title-mark{display:grid;place-items:center;width:42px;height:42px;border-radius:12px;background:#eaf0fb;color:#3567ad;font-size:23px}.page-header h1{margin:0;font-size:22px;letter-spacing:-.03em}.page-header p{margin:4px 0 0;color:#7d8999;font-size:11px}.icon-close{display:grid;place-items:center;width:34px;height:34px;border:1px solid #e0e6ee;border-radius:9px;background:white;color:#66758a;font-size:23px;cursor:pointer}.dev-banner{display:flex;gap:10px;align-items:flex-start;max-width:1320px;margin:0 auto 14px;padding:11px 14px;border:1px solid #d3e3fa;border-radius:9px;background:#edf5ff;color:#526a87;font-size:10px;line-height:1.5}.dev-banner b{flex:none;color:#2f68b5}.top-grid,.bottom-grid{display:grid;grid-template-columns:1fr 1.5fr;gap:13px;max-width:1320px;margin:0 auto 14px}.bottom-grid{grid-template-columns:1.1fr .9fr}.card{min-width:0;border:1px solid #e2e7ef;border-radius:11px;background:#fff;box-shadow:0 3px 12px #26395508}.selector-card,.active-card,.state-card,.audit-card{padding:15px 17px}.section-heading{align-items:flex-start;margin-bottom:12px}.section-heading h2{margin:3px 0 0;font-size:14px}.section-heading h3{margin:3px 0 0;font-size:13px}.secondary-button,.primary-button{border:1px solid #d9e1ec;border-radius:7px;padding:8px 12px;background:#fff;color:#43546b;font-size:10px;font-weight:700;cursor:pointer}.primary-button{border-color:#316dc7;background:#316dc7;color:#fff}.secondary-button:hover{background:#f5f8fc}.primary-button:hover{background:#275da9}.field{display:grid;gap:6px;color:#586a80;font-size:10px;font-weight:700}.field em,.required-note{color:#ba5551;font-style:normal}.field input,.field select{width:100%;height:34px;box-sizing:border-box;border:1px solid #dce3ec;border-radius:6px;padding:0 9px;background:#fff;color:#2d405a;font:11px inherit;outline:none}.field input:focus,.field select:focus{border-color:#7da5dd;box-shadow:0 0 0 2px #dfeafb}.field input:disabled{background:#f4f6f9;color:#a0aab7}.field input[readonly]{background:#f5f7fa}.field small{color:#8995a5;font-size:9px;font-weight:500}.field small .secure-dot{display:inline-block;width:6px;height:6px;margin-right:5px;border-radius:50%;background:#5f9e79}.config-state{display:flex;align-items:center;gap:7px;margin-top:12px;color:#738196;font-size:10px}.state-dot{width:7px;height:7px;border-radius:50%;background:#4f9a73}.state-dot.state-new{background:#df9a42}.mono{margin-left:auto;color:#8390a0;font:10px Consolas,monospace}.active-badge,.tag{padding:5px 8px;border-radius:5px;background:#eaf5ef;color:#478464;font-size:9px;font-weight:800}.tag{background:#f0f3f7;color:#768599;letter-spacing:.08em}.radio-grid{display:flex;flex-wrap:wrap;gap:7px}.radio-option{display:flex;align-items:center;gap:6px;padding:7px 9px;border:1px solid #e2e7ee;border-radius:6px;color:#68778b;font-size:10px;cursor:pointer}.radio-option.selected{border-color:#a8c4ec;background:#f0f6ff;color:#2d63aa}.radio-option input{accent-color:#3974c8}.hint{margin:10px 0 0;color:#8390a0;font-size:9px;line-height:1.5}.editor-card{max-width:1320px;margin:0 auto 14px;padding:0 18px 16px}.tab-row{margin:0 -18px 16px;padding:0 18px;border-bottom:1px solid #e8ecf2}.tabs{display:flex;gap:18px}.tabs button{position:relative;border:0;padding:14px 2px 12px;background:transparent;color:#8290a2;font-size:11px;font-weight:700;cursor:pointer}.tabs button.active{color:#2e65af}.tabs button.active:after{position:absolute;right:0;bottom:-1px;left:0;height:2px;background:#3778cc;content:""}.tab-caption{color:#8492a2;font-size:9px}.form-heading{margin-top:4px}.form-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:13px 15px}.compact-grid{grid-template-columns:repeat(3,minmax(0,1fr))}.subsection{margin-top:19px;padding-top:16px;border-top:1px solid #edf0f4}.required-note{font-size:9px}.queue-section{padding-bottom:2px}.form-footer{margin-top:18px;padding-top:13px;border-top:1px solid #edf0f4}.audit-meta{display:grid;gap:4px;color:#8390a0;font-size:9px}.actions{justify-content:flex-end}.error-banner{margin-top:13px;padding:9px 11px;border:1px solid #f0d1ce;border-radius:7px;background:#fff4f2;color:#a5443e;font-size:10px}.state-card p{color:#728096;font-size:10px;line-height:1.5}.mini-stats{display:flex;flex-wrap:wrap;gap:8px;margin-top:13px}.mini-stats span{padding:7px 9px;border-radius:6px;background:#f5f7fa;color:#7b889a;font-size:9px}.mini-stats b{color:#3e5878}.audit-card ul{display:grid;gap:7px;margin:0;padding:0;list-style:none}.audit-card li{padding-bottom:7px;border-bottom:1px solid #edf0f4;color:#738196;font-size:9px;line-height:1.5}.modal-backdrop{position:fixed;inset:0;z-index:7100;display:grid;place-items:center;padding:22px;background:#17233880;backdrop-filter:blur(2px)}.modal-backdrop.nested{z-index:7110}.dialog{width:min(1040px,100%);max-height:calc(100vh - 44px);overflow:auto;border:1px solid #dce3ec;border-radius:12px;background:#fff;box-shadow:0 20px 70px #101e3555}.queue-form-dialog{width:min(780px,100%);padding:19px 21px}.dialog-header{align-items:flex-start;padding:17px 19px;border-bottom:1px solid #e9edf3}.dialog-header h2{margin:4px 0;font-size:16px}.dialog-header p{margin:0;color:#8490a1;font-size:10px}.queue-form-dialog .dialog-header{margin:-19px -21px 16px;padding:17px 21px}.queue-toolbar{padding:12px 17px;color:#78869a;font-size:10px}.table-wrap{overflow:auto;padding:0 17px}.table-wrap table{width:100%;border-collapse:collapse;white-space:nowrap}.table-wrap th{padding:9px 8px;background:#f6f8fb;color:#738196;text-align:left;font-size:9px}.table-wrap td{padding:10px 8px;border-bottom:1px solid #edf0f4;color:#54667d;font-size:10px}.row-actions{display:flex;gap:5px}.row-actions button{border:0;background:transparent;color:#356db9;font-size:9px;cursor:pointer}.row-actions button.danger{color:#ae514a}.empty-row{text-align:center;color:#8a97a7!important}.dialog-footer{margin:14px 17px 16px;padding-top:12px;border-top:1px solid #edf0f4}.queue-form-dialog .dialog-footer{margin:13px 0 0}.queue-form-dialog .form-grid{padding-bottom:4px}
@media(max-width:900px){.erp-setting-page{padding:18px 14px}.top-grid,.bottom-grid{grid-template-columns:1fr}.form-grid,.compact-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.form-footer{align-items:flex-start;flex-direction:column}.dev-banner{line-height:1.4}}
@media(max-width:580px){.page-header{align-items:flex-start}.form-grid,.compact-grid{grid-template-columns:1fr}.tab-caption{display:none}.dialog{max-height:calc(100vh - 20px)}.modal-backdrop{padding:10px}.queue-form-dialog{padding:15px}.queue-form-dialog .dialog-header{margin:-15px -15px 13px;padding:14px 15px}.dialog-footer{align-items:flex-start;flex-direction:column}}
.field input,.field select{font:inherit;font-size:11px}
</style>
