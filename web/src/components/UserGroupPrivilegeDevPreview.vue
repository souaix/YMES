<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

interface GroupRow {
  groupNo: string
  groupName: string
  groupLeader: string
  creator: string
  createDate: string
  description: string
}

interface FunctionRow {
  moduleNo: string
  functionNo: string
  functionName: string
  controlPriv: boolean
  controlNames: string[]
}

interface AccessoryPrivilege {
  accessoryCategory: string
  accessoryState: string
  accessoryStateName: string
}

interface PrivilegeBundle {
  system: FunctionRow[]
  operation: string[]
  productionSegment: string[]
  accessory: AccessoryPrivilege[]
}

interface FunctionCatalogRow {
  moduleNo: string
  functionNo: string
  functionName: string
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ (event: 'close'): void }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const groups: GroupRow[] = [
  { groupNo: 'DEV-ADMIN', groupName: '系統管理示例', groupLeader: 'DEV.ADMIN', creator: 'DEV.SEED', createDate: '2026/12/02 08:00', description: 'USR 權限預覽樣本' },
  { groupNo: 'DEV-WIP', groupName: '製造管理示例', groupLeader: 'DEV.LEAD', creator: 'DEV.SEED', createDate: '2026/12/02 08:10', description: 'WIP 權限預覽樣本' },
  { groupNo: 'DEV-QA', groupName: '品質管理示例', groupLeader: 'DEV.QA', creator: 'DEV.SEED', createDate: '2026/12/02 08:20', description: '報表與模治具權限樣本' },
]

const functionCatalog: FunctionCatalogRow[] = [
  { moduleNo: 'USR', functionNo: 'USER BASIS', functionName: '使用者基本資料' },
  { moduleNo: 'USR', functionNo: 'GROUP BASIS', functionName: '群組基本資料' },
  { moduleNo: 'USR', functionNo: 'GROUP PRIVILEGE', functionName: '群組權限設定' },
  { moduleNo: 'WIP', functionNo: 'LOT QUERY', functionName: '批次查詢示例' },
  { moduleNo: 'WIP', functionNo: 'WAIT DISPOSITION', functionName: '等待處置示例' },
  { moduleNo: 'RPT', functionNo: 'WIP SUMMARY', functionName: '在製品彙總示例' },
  { moduleNo: 'EQP', functionNo: 'EQUIPMENT BASIS', functionName: '設備基本資料示例' },
]

const operationCatalog = ['OP-ASSY-01', 'OP-TEST-02', 'OP-PACK-03', 'OP-REWORK-04']
const productionSegmentCatalog = ['PS-ASSY', 'PS-TEST', 'PS-PACK', 'PS-FINAL']
const accessoryCatalog: AccessoryPrivilege[] = [
  { accessoryCategory: 'FIXTURE', accessoryState: 'READY', accessoryStateName: '可用' },
  { accessoryCategory: 'FIXTURE', accessoryState: 'REPAIR', accessoryStateName: '維修中' },
  { accessoryCategory: 'FIXTURE', accessoryState: 'SCRAPPED', accessoryStateName: '報廢' },
  { accessoryCategory: 'GAUGE', accessoryState: 'READY', accessoryStateName: '可用' },
  { accessoryCategory: 'GAUGE', accessoryState: 'CALIBRATION', accessoryStateName: '校正中' },
]

const controlCatalog: Record<string, Array<{ controlName: string; description: string }>> = {
  'USER BASIS': [
    { controlName: 'btnAdd', description: '新增按鈕（合成項目）' },
    { controlName: 'btnDelete', description: '刪除按鈕（合成項目）' },
    { controlName: 'btnApply', description: '套用按鈕（合成項目）' },
  ],
  'GROUP BASIS': [
    { controlName: 'btnApprove', description: '核准按鈕（合成項目）' },
    { controlName: 'btnDelete', description: '刪除按鈕（合成項目）' },
  ],
  'GROUP PRIVILEGE': [
    { controlName: 'btnApply', description: '套用按鈕（合成項目）' },
  ],
  'LOT QUERY': [
    { controlName: 'btnExport', description: '匯出按鈕（合成項目）' },
  ],
  'WAIT DISPOSITION': [
    { controlName: 'btnRelease', description: '解除按鈕（合成項目）' },
    { controlName: 'btnMerge', description: '合併按鈕（合成項目）' },
  ],
  'WIP SUMMARY': [
    { controlName: 'btnSearch', description: '查詢按鈕（合成項目）' },
    { controlName: 'btnExport', description: '匯出按鈕（合成項目）' },
  ],
  'EQUIPMENT BASIS': [
    { controlName: 'btnEdit', description: '修改按鈕（合成項目）' },
  ],
}

function initialBundle(groupNo: string): PrivilegeBundle {
  if (groupNo === 'DEV-WIP') {
    return {
      system: [
        { moduleNo: 'WIP', functionNo: 'LOT QUERY', functionName: '批次查詢示例', controlPriv: false, controlNames: [] },
        { moduleNo: 'WIP', functionNo: 'WAIT DISPOSITION', functionName: '等待處置示例', controlPriv: true, controlNames: ['btnRelease'] },
      ],
      operation: ['OP-ASSY-01', 'OP-TEST-02'],
      productionSegment: ['PS-ASSY', 'PS-TEST'],
      accessory: [{ ...accessoryCatalog[0] }],
    }
  }
  if (groupNo === 'DEV-QA') {
    return {
      system: [{ moduleNo: 'RPT', functionNo: 'WIP SUMMARY', functionName: '在製品彙總示例', controlPriv: false, controlNames: [] }],
      operation: ['OP-TEST-02'],
      productionSegment: ['PS-TEST', 'PS-FINAL'],
      accessory: [{ ...accessoryCatalog[3] }, { ...accessoryCatalog[4] }],
    }
  }
  return {
    system: [
      { moduleNo: 'USR', functionNo: 'USER BASIS', functionName: '使用者基本資料', controlPriv: true, controlNames: ['btnDelete'] },
      { moduleNo: 'USR', functionNo: 'GROUP BASIS', functionName: '群組基本資料', controlPriv: false, controlNames: [] },
      { moduleNo: 'WIP', functionNo: 'LOT QUERY', functionName: '批次查詢示例', controlPriv: false, controlNames: [] },
    ],
    operation: ['OP-ASSY-01', 'OP-TEST-02', 'OP-PACK-03'],
    productionSegment: ['PS-ASSY', 'PS-TEST', 'PS-PACK'],
    accessory: [{ ...accessoryCatalog[0] }, { ...accessoryCatalog[3] }],
  }
}

function cloneBundle(bundle: PrivilegeBundle): PrivilegeBundle {
  return {
    system: bundle.system.map((item) => ({ ...item, controlNames: [...item.controlNames] })),
    operation: [...bundle.operation],
    productionSegment: [...bundle.productionSegment],
    accessory: bundle.accessory.map((item) => ({ ...item })),
  }
}

const savedBundles = reactive<Record<string, PrivilegeBundle>>({
  'DEV-ADMIN': initialBundle('DEV-ADMIN'),
  'DEV-WIP': initialBundle('DEV-WIP'),
  'DEV-QA': initialBundle('DEV-QA'),
})
const selectedGroupNo = ref('DEV-WIP')
const draft = ref<PrivilegeBundle>(cloneBundle(savedBundles[selectedGroupNo.value]))
const selectedGroup = computed(() => groups.find((item) => item.groupNo === selectedGroupNo.value) ?? groups[0])
const dirty = ref(false)
const activeTab = ref<'system' | 'operation' | 'segment' | 'accessory'>('system')
const moduleNo = ref('WIP')
const accessoryCategory = ref('FIXTURE')
const availableSearch = ref('')
const grantedSearch = ref('')
const selectedAvailable = ref<string[]>([])
const selectedGranted = ref<string[]>([])
const message = ref('畫面資料為本機合成範例；本頁不呼叫 API 或資料庫。')
const controlDialogOpen = ref(false)
const controlTarget = ref<FunctionRow | null>(null)
const controlGroupNo = ref('')
const controlDraft = ref<string[]>([])
const controlDialogDirty = ref(false)
watch(usesDevelopmentPreview, (enabled) => {
  if (!enabled) {
    for (const group of groups) savedBundles[group.groupNo] = initialBundle(group.groupNo)
    selectedGroupNo.value = 'DEV-WIP'; draft.value = cloneBundle(savedBundles[selectedGroupNo.value]); dirty.value = false
    activeTab.value = 'system'; moduleNo.value = 'WIP'; accessoryCategory.value = 'FIXTURE'
    availableSearch.value = ''; grantedSearch.value = ''; selectedAvailable.value = []; selectedGranted.value = []
    controlDialogOpen.value = false; controlTarget.value = null; controlGroupNo.value = ''; controlDraft.value = []; controlDialogDirty.value = false
    message.value = '畫面資料為本機合成範例；本頁不呼叫 API 或資料庫。'
  }
}, { flush: 'sync' })

const modules = computed(() => [...new Set(functionCatalog.map((item) => item.moduleNo))])
const moduleFunctions = computed(() => functionCatalog.filter((item) => item.moduleNo === moduleNo.value))
const availableFunctions = computed(() => moduleFunctions.value
  .filter((item) => !draft.value.system.some((grant) => grant.functionNo === item.functionNo))
  .filter((item) => `${item.functionNo} ${item.functionName}`.toLowerCase().includes(availableSearch.value.toLowerCase())))
const visibleGrantedFunctions = computed(() => draft.value.system
  .filter((item) => `${item.functionNo} ${item.functionName}`.toLowerCase().includes(grantedSearch.value.toLowerCase())))
const availableOperations = computed(() => operationCatalog.filter((item) => !draft.value.operation.includes(item))
  .filter((item) => item.toLowerCase().includes(availableSearch.value.toLowerCase())))
const visibleOperations = computed(() => draft.value.operation.filter((item) => item.toLowerCase().includes(grantedSearch.value.toLowerCase())))
const availableSegments = computed(() => productionSegmentCatalog.filter((item) => !draft.value.productionSegment.includes(item)
  && item.toLowerCase().includes(availableSearch.value.toLowerCase())))
const visibleSegments = computed(() => draft.value.productionSegment.filter((item) => item.toLowerCase().includes(grantedSearch.value.toLowerCase())))
const availableAccessories = computed(() => accessoryCatalog.filter((item) => item.accessoryCategory === accessoryCategory.value)
  .filter((item) => !draft.value.accessory.some((grant) => grant.accessoryCategory === item.accessoryCategory && grant.accessoryState === item.accessoryState))
  .filter((item) => `${item.accessoryState} ${item.accessoryStateName}`.toLowerCase().includes(availableSearch.value.toLowerCase())))
const visibleAccessories = computed(() => draft.value.accessory.filter((item) => item.accessoryCategory === accessoryCategory.value)
  .filter((item) => `${item.accessoryState} ${item.accessoryStateName}`.toLowerCase().includes(grantedSearch.value.toLowerCase())))
const controlOptions = computed(() => controlTarget.value ? (controlCatalog[controlTarget.value.functionNo] ?? []) : [])
const visibleAvailableIds = computed(() => activeTab.value === 'system' ? availableFunctions.value.map((item) => item.functionNo)
  : activeTab.value === 'operation' ? availableOperations.value
    : activeTab.value === 'segment' ? availableSegments.value : availableAccessories.value.map((item) => item.accessoryState))
const visibleGrantedIds = computed(() => activeTab.value === 'system' ? visibleGrantedFunctions.value.map((item) => item.functionNo)
  : activeTab.value === 'operation' ? visibleOperations.value
    : activeTab.value === 'segment' ? visibleSegments.value : visibleAccessories.value.map((item) => `${item.accessoryCategory}:${item.accessoryState}`))
watch([visibleAvailableIds, visibleGrantedIds], () => {
  const available = new Set(visibleAvailableIds.value)
  const granted = new Set(visibleGrantedIds.value)
  selectedAvailable.value = selectedAvailable.value.filter((id) => available.has(id))
  selectedGranted.value = selectedGranted.value.filter((id) => granted.has(id))
}, { flush: 'sync' })
const canInteract = () => usesDevelopmentPreview.value && !controlDialogOpen.value

function selectGroup(group: GroupRow) {
  if (!canInteract()) return
  if (group.groupNo === selectedGroupNo.value) return
  if (dirty.value) {
    message.value = '目前有尚未套用的修改；請先套用或還原，再切換群組。'
    return
  }
  selectedGroupNo.value = group.groupNo
  draft.value = cloneBundle(savedBundles[group.groupNo])
  selectedAvailable.value = []
  selectedGranted.value = []
  message.value = `已切換至 ${group.groupNo}；目前內容為 DEV 合成權限。`
}

function markChanged(description: string) {
  dirty.value = true
  message.value = `${description}；按「套用」才會寫入本頁的 DEV 暫存。`
}

function toggleSelection(target: 'available' | 'granted', value: string) {
  if (!canInteract() || !(target === 'available' ? visibleAvailableIds.value : visibleGrantedIds.value).includes(value)) return
  const selection = target === 'available' ? selectedAvailable : selectedGranted
  selection.value = selection.value.includes(value)
    ? selection.value.filter((item) => item !== value)
    : [...selection.value, value]
}

function grantSelectedFunctions() {
  if (!canInteract() || activeTab.value !== 'system') return
  const values = selectedAvailable.value.filter((id) => visibleAvailableIds.value.includes(id))
  for (const functionNo of values) {
    const item = functionCatalog.find((row) => row.functionNo === functionNo)
    if (item && !draft.value.system.some((row) => row.functionNo === functionNo)) {
      draft.value.system.push({ ...item, controlPriv: false, controlNames: [] })
    }
  }
  if (values.length) markChanged(`已將 ${values.length} 個系統功能移至已授權清單`)
  selectedAvailable.value = []
}

function revokeSelectedFunctions() {
  if (!canInteract() || activeTab.value !== 'system') return
  const deleting = new Set(selectedGranted.value.filter((id) => visibleGrantedIds.value.includes(id)))
  draft.value.system = draft.value.system.filter((item) => !deleting.has(item.functionNo))
  if (deleting.size) markChanged(`已移除 ${deleting.size} 個系統功能權限`)
  selectedGranted.value = []
}

function moveStringPrivileges(kind: 'operation' | 'segment', direction: 'grant' | 'revoke') {
  if (!canInteract() || activeTab.value !== kind) return
  const values = selectedAvailable.value.filter((id) => visibleAvailableIds.value.includes(id))
  const selectedToRemove = selectedGranted.value.filter((id) => visibleGrantedIds.value.includes(id))
  const granted = kind === 'operation' ? draft.value.operation : draft.value.productionSegment
  if (direction === 'grant') {
    for (const value of values) if (!granted.includes(value)) granted.push(value)
  } else {
    const deleting = new Set(selectedToRemove)
    if (kind === 'operation') draft.value.operation = draft.value.operation.filter((item) => !deleting.has(item))
    else draft.value.productionSegment = draft.value.productionSegment.filter((item) => !deleting.has(item))
  }
  const changedCount = direction === 'grant' ? values.length : selectedToRemove.length
  if (changedCount) markChanged(`${kind === 'operation' ? '作業站' : '製程段'}權限清單已修改`)
  selectedAvailable.value = []
  selectedGranted.value = []
}

function moveAccessory(direction: 'grant' | 'revoke') {
  if (!canInteract() || activeTab.value !== 'accessory') return
  const available = selectedAvailable.value.filter((id) => visibleAvailableIds.value.includes(id))
  const granted = selectedGranted.value.filter((id) => visibleGrantedIds.value.includes(id))
  if (direction === 'grant') {
    for (const state of available) {
      const item = availableAccessories.value.find((row) => row.accessoryState === state)
      if (item) draft.value.accessory.push({ ...item })
    }
  } else {
    const deleting = new Set(granted)
    draft.value.accessory = draft.value.accessory.filter((item) => !deleting.has(`${item.accessoryCategory}:${item.accessoryState}`))
  }
  const changedCount = direction === 'grant' ? available.length : granted.length
  if (changedCount) markChanged('模治具狀態權限清單已修改')
  selectedAvailable.value = []
  selectedGranted.value = []
}

function openControlEditor(grant: FunctionRow) {
  if (!canInteract() || activeTab.value !== 'system' || !visibleGrantedFunctions.value.includes(grant)) return
  controlTarget.value = { ...grant, controlNames: [...grant.controlNames] }
  controlGroupNo.value = selectedGroupNo.value
  controlDraft.value = [...grant.controlNames]
  controlDialogDirty.value = false
  controlDialogOpen.value = true
}

function toggleControl(controlName: string) {
  if (!usesDevelopmentPreview.value || !controlDialogOpen.value || !controlOptions.value.some((item) => item.controlName === controlName)) return
  controlDraft.value = controlDraft.value.includes(controlName)
    ? controlDraft.value.filter((item) => item !== controlName)
    : [...controlDraft.value, controlName]
  controlDialogDirty.value = true
}

function saveControlEditor() {
  const target = controlTarget.value
  if (!usesDevelopmentPreview.value || !controlDialogOpen.value || !target) return
  const matches = visibleGrantedFunctions.value.filter((item) => item.functionNo === target.functionNo && item.moduleNo === target.moduleNo)
  const current = matches.length === 1 ? matches[0] : null
  if (selectedGroupNo.value !== controlGroupNo.value || activeTab.value !== 'system' || !current || current.controlPriv !== target.controlPriv || JSON.stringify(current.controlNames) !== JSON.stringify(target.controlNames)) {
    controlDialogOpen.value = false; controlTarget.value = null; controlGroupNo.value = ''; controlDraft.value = []; message.value = '群組或功能目標已變更，請重新選取。'; return
  }
  current.controlNames = [...controlDraft.value]
  if (controlDialogDirty.value) markChanged(`已設定 ${target.functionNo} 的控制項授權清單`)
  controlDialogOpen.value = false
  controlTarget.value = null; controlGroupNo.value = ''; controlDraft.value = []
}

function applyChanges() {
  if (!canInteract()) return
  savedBundles[selectedGroupNo.value] = cloneBundle(draft.value)
  dirty.value = false
  message.value = `已將 ${selectedGroupNo.value} 的變更套用至目前頁面的 DEV 暫存。重新整理後不保留。`
}

function resetChanges() {
  if (!canInteract()) return
  draft.value = cloneBundle(savedBundles[selectedGroupNo.value])
  dirty.value = false
  selectedAvailable.value = []
  selectedGranted.value = []
  message.value = '已還原尚未套用的修改。'
}

function confirmAndClose() {
  if (!canInteract()) return
  if (dirty.value) applyChanges()
  emit('close')
}
</script>

<template>
  <main class="group-privilege-page">
    <template v-if="usesDevelopmentPreview">
    <div :inert="controlDialogOpen">
    <header class="page-header">
      <div>
        <p class="eyebrow">USR / UR104</p>
        <h1>群組權限設定 <span>GROUP PRIVILEGE</span></h1>
        <p class="subtitle">設定系統功能、作業站、製程段及模治具狀態的群組授權</p>
      </div>
      <button class="close-button" type="button" @click="emit('close')">關閉</button>
    </header>

    <div class="dev-banner"><strong>DEV 假資料</strong><span>所有群組、功能、作業站、製程段和狀態均為合成資料；變更只存於目前頁面記憶體。</span></div>
    <p class="page-message" role="status">{{ message }}</p>

    <section class="group-strip">
      <div class="section-heading"><div><h2>群組清單</h2><span>選擇群組後編輯其授權</span></div><span class="muted">{{ groups.length }} 個 DEV 群組</span></div>
      <div class="group-list">
        <button v-for="group in groups" :key="group.groupNo" type="button" class="group-card" :class="{ active: group.groupNo === selectedGroupNo }" @click="selectGroup(group)">
          <strong>{{ group.groupName }}</strong><span>{{ group.groupNo }}</span><small>群組負責人：{{ group.groupLeader }} · 建立：{{ group.creator }}</small><small>{{ group.createDate }} · {{ group.description }}</small>
        </button>
      </div>
    </section>

    <section class="privilege-panel">
      <div class="section-heading panel-heading">
        <div><p class="eyebrow">{{ selectedGroup.groupNo }}</p><h2>{{ selectedGroup.groupName }} <span>權限內容</span></h2></div>
        <div class="panel-actions"><span v-if="dirty" class="dirty-state">有未套用修改</span><button type="button" :disabled="!dirty" @click="resetChanges">還原</button><button class="primary" type="button" :disabled="!dirty" @click="applyChanges">套用</button></div>
      </div>

      <div class="tabs" role="tablist" aria-label="群組權限類別">
        <button type="button" role="tab" :aria-selected="activeTab === 'system'" :class="{ active: activeTab === 'system' }" @click="activeTab = 'system'; selectedAvailable = []; selectedGranted = []">系統功能 <b>{{ draft.system.length }}</b></button>
        <button type="button" role="tab" :aria-selected="activeTab === 'operation'" :class="{ active: activeTab === 'operation' }" @click="activeTab = 'operation'; selectedAvailable = []; selectedGranted = []">作業站 <b>{{ draft.operation.length }}</b></button>
        <button type="button" role="tab" :aria-selected="activeTab === 'segment'" :class="{ active: activeTab === 'segment' }" @click="activeTab = 'segment'; selectedAvailable = []; selectedGranted = []">製程段 <b>{{ draft.productionSegment.length }}</b></button>
        <button type="button" role="tab" :aria-selected="activeTab === 'accessory'" :class="{ active: activeTab === 'accessory' }" @click="activeTab = 'accessory'; selectedAvailable = []; selectedGranted = []">模治具狀態 <b>{{ draft.accessory.length }}</b></button>
      </div>

      <div v-if="activeTab === 'system'" class="privilege-content">
        <div class="filters"><label>功能模組<select v-model="moduleNo" @change="selectedAvailable = []; selectedGranted = []"><option v-for="item in modules" :key="item" :value="item">{{ item }}</option></select></label><span class="source-note">來源篩選：受管制的系統功能</span></div>
        <div class="dual-list">
          <div class="list-box"><div class="list-title"><strong>可授權功能</strong><span>{{ availableFunctions.length }} 項</span></div><input v-model="availableSearch" class="search" type="search" placeholder="搜尋功能代碼或名稱"><div class="list-rows">
            <label v-for="item in availableFunctions" :key="item.functionNo" class="permission-row"><input type="checkbox" :checked="selectedAvailable.includes(item.functionNo)" @change="toggleSelection('available', item.functionNo)"><span><b>{{ item.functionNo }}</b><small>{{ item.functionName }} · {{ item.moduleNo }}</small></span></label>
            <p v-if="availableFunctions.length === 0" class="empty-state">此模組沒有其他可授權功能</p>
          </div></div>
          <div class="transfer-actions"><button type="button" :disabled="!selectedAvailable.length" @click="grantSelectedFunctions">加入 →</button><button type="button" :disabled="!selectedGranted.length" @click="revokeSelectedFunctions">← 移除</button></div>
          <div class="list-box"><div class="list-title"><strong>已授權功能</strong><span>{{ visibleGrantedFunctions.length }} 項</span></div><input v-model="grantedSearch" class="search" type="search" placeholder="搜尋已授權功能"><div class="list-rows">
            <div v-for="item in visibleGrantedFunctions" :key="item.functionNo" class="permission-row granted-row"><input type="checkbox" :checked="selectedGranted.includes(item.functionNo)" @change="toggleSelection('granted', item.functionNo)"><span><b>{{ item.functionNo }}</b><small>{{ item.functionName }} · {{ item.moduleNo }}</small></span><label class="inline-check"><input v-model="item.controlPriv" type="checkbox" @change="markChanged(`已修改 ${item.functionNo} 的 ControlPriv`)"><span>控制</span></label><button class="small-button" type="button" @click="openControlEditor(item)">控制項 {{ item.controlNames.length }}</button></div>
            <p v-if="visibleGrantedFunctions.length === 0" class="empty-state">目前模組沒有已授權功能</p>
          </div></div>
        </div>
        <p class="hint">「控制」對應一般功能權限的 ControlPriv；「控制項」維護有 UpdateDBFlag 的表單控制項清單，兩者用途不同。</p>
      </div>

      <div v-else-if="activeTab === 'operation' || activeTab === 'segment'" class="privilege-content">
        <div class="dual-list compact-list">
          <div class="list-box"><div class="list-title"><strong>{{ activeTab === 'operation' ? '可授權作業站' : '可授權製程段' }}</strong><span>{{ activeTab === 'operation' ? availableOperations.length : availableSegments.length }} 項</span></div><input v-model="availableSearch" class="search" type="search" placeholder="搜尋代碼"><div class="list-rows">
            <label v-for="item in (activeTab === 'operation' ? availableOperations : availableSegments)" :key="item" class="permission-row"><input type="checkbox" :checked="selectedAvailable.includes(item)" @change="toggleSelection('available', item)"><span><b>{{ item }}</b><small>{{ activeTab === 'operation' ? 'OP BASIS' : 'PRODUCTION SEGMENT' }}</small></span></label>
            <p v-if="(activeTab === 'operation' ? availableOperations : availableSegments).length === 0" class="empty-state">沒有符合的項目</p>
          </div></div>
          <div class="transfer-actions"><button type="button" :disabled="!selectedAvailable.length" @click="moveStringPrivileges(activeTab === 'operation' ? 'operation' : 'segment', 'grant')">加入 →</button><button type="button" :disabled="!selectedGranted.length" @click="moveStringPrivileges(activeTab === 'operation' ? 'operation' : 'segment', 'revoke')">← 移除</button></div>
          <div class="list-box"><div class="list-title"><strong>已授權</strong><span>{{ activeTab === 'operation' ? visibleOperations.length : visibleSegments.length }} 項</span></div><input v-model="grantedSearch" class="search" type="search" placeholder="搜尋已授權代碼"><div class="list-rows">
            <label v-for="item in (activeTab === 'operation' ? visibleOperations : visibleSegments)" :key="item" class="permission-row"><input type="checkbox" :checked="selectedGranted.includes(item)" @change="toggleSelection('granted', item)"><span><b>{{ item }}</b><small>{{ activeTab === 'operation' ? '作業站權限' : '製程段權限' }}</small></span></label>
            <p v-if="(activeTab === 'operation' ? visibleOperations : visibleSegments).length === 0" class="empty-state">尚未授權項目</p>
          </div></div>
        </div>
        <p class="hint">來源 Form 以雙清單及雙擊／移動按鈕維護；DEV 以勾選後移動模擬。</p>
      </div>

      <div v-else class="privilege-content">
        <div class="filters"><label>模治具類別<select v-model="accessoryCategory" @change="selectedAvailable = []; selectedGranted = []"><option value="FIXTURE">FIXTURE</option><option value="GAUGE">GAUGE</option></select></label><span class="source-note">狀態權限類別：PrivType 11</span></div>
        <div class="dual-list compact-list">
          <div class="list-box"><div class="list-title"><strong>可授權狀態</strong><span>{{ availableAccessories.length }} 項</span></div><input v-model="availableSearch" class="search" type="search" placeholder="搜尋狀態代碼或名稱"><div class="list-rows">
            <label v-for="item in availableAccessories" :key="item.accessoryState" class="permission-row"><input type="checkbox" :checked="selectedAvailable.includes(item.accessoryState)" @change="toggleSelection('available', item.accessoryState)"><span><b>{{ item.accessoryState }}</b><small>{{ item.accessoryStateName }}</small></span></label>
            <p v-if="availableAccessories.length === 0" class="empty-state">此類別沒有其他可授權狀態</p>
          </div></div>
          <div class="transfer-actions"><button type="button" :disabled="!selectedAvailable.length" @click="moveAccessory('grant')">加入 →</button><button type="button" :disabled="!selectedGranted.length" @click="moveAccessory('revoke')">← 移除</button></div>
          <div class="list-box"><div class="list-title"><strong>已授權狀態</strong><span>{{ visibleAccessories.length }} 項</span></div><input v-model="grantedSearch" class="search" type="search" placeholder="搜尋已授權狀態"><div class="list-rows">
            <label v-for="item in visibleAccessories" :key="`${item.accessoryCategory}:${item.accessoryState}`" class="permission-row"><input type="checkbox" :checked="selectedGranted.includes(`${item.accessoryCategory}:${item.accessoryState}`)" @change="toggleSelection('granted', `${item.accessoryCategory}:${item.accessoryState}`)"><span><b>{{ item.accessoryState }}</b><small>{{ item.accessoryCategory }} · {{ item.accessoryStateName }}</small></span></label>
            <p v-if="visibleAccessories.length === 0" class="empty-state">尚未授權狀態</p>
          </div></div>
        </div>
        <p class="hint">狀態清單依合成模治具類別與狀態資料建立。實際資料仍需由家用端核對部署版本的表結構與 API。</p>
      </div>

      <footer class="panel-footer"><span>目前群組：{{ selectedGroup.groupNo }} · 僅限 DEV 管理者示例</span><div><button type="button" @click="emit('close')">關閉</button><button class="primary" type="button" @click="confirmAndClose">確認</button></div></footer>
    </section>

    </div>
    <div v-if="controlDialogOpen" class="modal-backdrop" @click.self="controlDialogOpen = false">
      <section class="control-dialog" role="dialog" aria-modal="true" aria-labelledby="control-title">
        <header><div><p class="eyebrow">{{ controlGroupNo }} · {{ controlTarget?.functionNo }}</p><h2 id="control-title">功能控制項授權</h2></div><button type="button" @click="controlDialogOpen = false">×</button></header>
        <p class="modal-copy">勾選此群組可操作的表單控制項。下列名稱為本機 DEV 合成資料，實際清單由系統功能控制項定義提供。</p>
        <div class="control-list"><label v-for="item in controlOptions" :key="item.controlName"><input type="checkbox" :checked="controlDraft.includes(item.controlName)" @change="toggleControl(item.controlName)"><span><b>{{ item.controlName }}</b><small>{{ item.description }}</small></span></label><p v-if="!controlOptions.length" class="empty-state">此合成功能沒有控制項示例</p></div>
        <footer><button type="button" @click="controlDialogOpen = false">取消</button><button class="primary" type="button" @click="saveControlEditor">確定</button></footer>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </main>
</template>

<style scoped>
.group-privilege-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 30px;color:#182b3a;background:#f4f7f9;font:14px/1.45 "Segoe UI","Noto Sans TC",sans-serif}.page-header{display:flex;justify-content:space-between;align-items:flex-start;gap:20px;margin-bottom:16px}.eyebrow{margin:0 0 4px;color:#548097;font-size:11px;font-weight:800;letter-spacing:.12em}.page-header h1{margin:0;color:#17354a;font-size:25px}.page-header h1 span{margin-left:8px;color:#718692;font-size:13px;font-weight:600}.subtitle{margin:5px 0 0;color:#687e8c}.close-button,button{border:1px solid #c9d6dd;border-radius:7px;padding:8px 12px;color:#355166;background:white;font:inherit;font-weight:650;cursor:pointer}.close-button{min-width:72px}.dev-banner{display:flex;align-items:center;gap:10px;margin-bottom:12px;padding:10px 13px;border:1px solid #f0d393;border-radius:8px;background:#fff9e9;color:#765618}.dev-banner strong{padding:2px 7px;border-radius:4px;color:#714c05;background:#f7e5b6;font-size:11px}.page-message{min-height:20px;margin:0 0 13px;color:#567082;font-size:12px}.group-strip,.privilege-panel{border:1px solid #dce5ea;border-radius:10px;background:white;box-shadow:0 2px 8px #1c344208}.group-strip{padding:15px 17px;margin-bottom:14px}.section-heading{display:flex;align-items:center;justify-content:space-between;gap:14px}.section-heading h2{margin:0;color:#1b394d;font-size:16px}.section-heading>div>span,.muted{color:#82939d;font-size:12px}.group-list{display:grid;grid-template-columns:repeat(4,minmax(150px,1fr));gap:9px;margin-top:12px}.group-card{position:relative;display:flex;min-height:90px;flex-direction:column;align-items:flex-start;gap:3px;text-align:left;padding:12px 12px 10px;border-color:#e1e8ec;border-radius:8px;background:#fbfcfd}.group-card.active{border-color:#4b8eaa;background:#f0f8fb;box-shadow:inset 0 0 0 1px #4b8eaa}.group-card strong{max-width:100%;padding-right:44px;color:#29495e}.group-card>span:not(.group-state){color:#718792;font-size:12px}.group-card small{color:#82939d;font-size:11px}.group-state{position:absolute;top:10px;right:10px;color:#43826a;font-size:10px}.group-state.inactive{color:#a37a43}.privilege-panel{overflow:hidden}.panel-heading{padding:15px 18px 13px}.panel-heading h2 span{margin-left:5px;color:#728691;font-size:13px;font-weight:500}.panel-actions{display:flex;align-items:center;gap:8px}.panel-actions button:disabled,button:disabled{opacity:.45;cursor:not-allowed}.dirty-state{color:#a6662b;font-size:12px;font-weight:700}.primary{border-color:#2e718f;color:white;background:#347f9c}.primary:hover{background:#286b86}.tabs{display:flex;gap:4px;padding:0 18px;border-bottom:1px solid #dce5ea;background:#fbfcfd}.tabs button{margin-bottom:-1px;padding:10px 14px;border:0;border-bottom:2px solid transparent;border-radius:0;color:#667e8b;background:transparent}.tabs button.active{border-bottom-color:#3885a0;color:#1b627e}.tabs b{margin-left:5px;color:#7c909c;font-size:11px}.privilege-content{padding:16px 18px}.filters{display:flex;align-items:center;gap:16px;margin-bottom:12px}.filters label{display:flex;align-items:center;gap:8px;color:#557080;font-size:12px;font-weight:700}.filters select{min-width:145px;padding:7px 9px;border:1px solid #ccd8de;border-radius:6px;color:#284558;background:white;font:inherit}.source-note,.hint{color:#81929b;font-size:11px}.dual-list{display:grid;grid-template-columns:minmax(0,1fr) 94px minmax(0,1fr);gap:12px;align-items:center}.list-box{min-width:0;overflow:hidden;border:1px solid #dce5ea;border-radius:8px;background:#fff}.list-title{display:flex;justify-content:space-between;align-items:center;padding:10px 12px;border-bottom:1px solid #e7edf0;background:#f8fafb;color:#36576a}.list-title span{color:#8a9ba3;font-size:11px}.search{display:block;width:calc(100% - 18px);margin:9px;padding:7px 9px;border:1px solid #dce5ea;border-radius:6px;font:inherit;font-size:12px;outline-color:#70a9bf}.list-rows{height:260px;overflow:auto;padding:0 8px 8px}.permission-row{display:flex;min-height:47px;align-items:center;gap:9px;padding:6px 7px;border-bottom:1px solid #edf1f3;cursor:pointer}.permission-row:hover{background:#f7fafb}.permission-row>span,.control-list label span{display:flex;min-width:0;flex:1;flex-direction:column;gap:2px}.permission-row b,.control-list b{color:#34576b;font-size:12px}.permission-row small,.control-list small{color:#8798a1;font-size:11px}.granted-row{gap:7px}.inline-check{display:flex;align-items:center;gap:3px;color:#687f8b;font-size:10px;white-space:nowrap}.small-button{padding:5px 7px;font-size:10px;white-space:nowrap}.transfer-actions{display:flex;flex-direction:column;gap:9px}.transfer-actions button{padding:8px 5px;font-size:11px}.empty-state{margin:16px 7px;color:#94a2a9;text-align:center;font-size:12px}.hint{margin:10px 1px 0}.compact-list .list-rows{height:300px}.panel-footer{display:flex;align-items:center;justify-content:space-between;gap:15px;padding:12px 18px;border-top:1px solid #e4eaed;color:#84949d;background:#fbfcfd;font-size:11px}.panel-footer>div{display:flex;gap:8px}.modal-backdrop{position:fixed;inset:0;z-index:50;display:grid;place-items:center;padding:20px;background:#14263380}.control-dialog{width:min(520px,100%);padding:18px;border:1px solid #d8e2e7;border-radius:12px;background:white;box-shadow:0 18px 50px #0c202b35}.control-dialog header{display:flex;justify-content:space-between;align-items:flex-start}.control-dialog header h2{margin:0;color:#203f53;font-size:19px}.control-dialog header button{padding:2px 9px;font-size:20px}.modal-copy{color:#6e828d;font-size:12px}.control-list{max-height:280px;overflow:auto;border:1px solid #e0e8ec;border-radius:8px}.control-list label{display:flex;align-items:center;gap:10px;padding:11px;border-bottom:1px solid #edf1f3;cursor:pointer}.control-dialog footer{display:flex;justify-content:flex-end;gap:8px;margin-top:14px}@media(max-width:900px){.group-privilege-page{padding:16px}.group-list{grid-template-columns:repeat(2,minmax(130px,1fr))}.dual-list{grid-template-columns:1fr;gap:8px}.transfer-actions{flex-direction:row;justify-content:center}.transfer-actions button{min-width:120px}.list-rows,.compact-list .list-rows{height:190px}.panel-heading{align-items:flex-start;flex-direction:column}}
</style>
