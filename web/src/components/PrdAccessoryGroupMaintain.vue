<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'

type GroupRelation = {
  accGroupNo: string
  accessoryCategory: string
  accessoryType: string
  accessoryNo: string
  qty: number
  issueState: number
  creator: string
  createDate: string
}
type Substitution = {
  accGroupNo: string
  accessoryType: string
  subAccessoryType: string
  creator: string
  createDate: string
}
type AccessoryOption = { accessoryNo: string; description: string }

const props = defineProps<{ developmentPreview: boolean; currentUserNo: string }>()
const emit = defineEmits<{ close: [] }>()
const win = globalThis.window
const storageKey = 'ymes:dev:prd-accessory-group-maintain:v1'

const typeOptions = [
  { accessoryType: 'DEV-PROBE-CARD', accessoryCategory: '測試治具' },
  { accessoryType: 'DEV-LOAD-BOARD', accessoryCategory: '測試治具' },
  { accessoryType: 'DEV-CONTACTOR', accessoryCategory: '測試耗材' },
]
const accessoryOptions: Record<string, AccessoryOption[]> = {
  'DEV-PROBE-CARD': [
    { accessoryNo: 'DEV-PC-001', description: 'DEV Probe Card 001' },
    { accessoryNo: 'DEV-PC-002', description: 'DEV Probe Card 002' },
    { accessoryNo: 'DEV-PC-003', description: 'DEV Probe Card 003' },
  ],
  'DEV-LOAD-BOARD': [
    { accessoryNo: 'DEV-LB-101', description: 'DEV Load Board 101' },
    { accessoryNo: 'DEV-LB-102', description: 'DEV Load Board 102' },
  ],
  'DEV-CONTACTOR': [
    { accessoryNo: 'DEV-CT-201', description: 'DEV Contactor 201' },
    { accessoryNo: 'DEV-CT-202', description: 'DEV Contactor 202' },
  ],
}
const substituteOptions = ['DEV-PROBE-CARD-ALT', 'DEV-LOAD-BOARD-ALT', 'DEV-CONTACTOR-ALT']
const releaseUsage = [
  { accGroupNo: 'DEV-AG-FT-001', deviceNo: 'DEV-TESTER-01', customerNo: 'DEV-CUSTOMER-A' },
]

function seedGroups(): GroupRelation[] {
  const stamp = new Date().toISOString().slice(0, 19).replace('T', ' ')
  return [
    { accGroupNo: 'DEV-AG-FT-001', accessoryCategory: '測試治具', accessoryType: 'DEV-PROBE-CARD', accessoryNo: '*', qty: 1, issueState: 1, creator: 'DEV', createDate: stamp },
    { accGroupNo: 'DEV-AG-FT-002', accessoryCategory: '測試治具', accessoryType: 'DEV-LOAD-BOARD', accessoryNo: 'DEV-LB-101', qty: 1, issueState: 0, creator: 'DEV', createDate: stamp },
    { accGroupNo: 'DEV-AG-FT-002', accessoryCategory: '測試治具', accessoryType: 'DEV-LOAD-BOARD', accessoryNo: 'DEV-LB-102', qty: 1, issueState: 0, creator: 'DEV', createDate: stamp },
    { accGroupNo: 'DEV-AG-FT-003', accessoryCategory: '測試耗材', accessoryType: 'DEV-CONTACTOR', accessoryNo: '*', qty: 2, issueState: 0, creator: 'DEV', createDate: stamp },
  ]
}
function seedSubstitutions(): Substitution[] {
  return [{ accGroupNo: 'DEV-AG-FT-001', accessoryType: 'DEV-PROBE-CARD', subAccessoryType: 'DEV-PROBE-CARD-ALT', creator: 'DEV', createDate: new Date().toISOString().slice(0, 19).replace('T', ' ') }]
}

const groups = ref<GroupRelation[]>([])
const substitutions = ref<Substitution[]>([])
const queryDraft = ref({ accGroupNo: '', accessoryType: '', subAccessoryType: '', accessoryCategory: '' })
const appliedQuery = ref({ ...queryDraft.value })
const queryDirty = computed(() => JSON.stringify(queryDraft.value) !== JSON.stringify(appliedQuery.value))
const selectedGroupNo = ref('')
const selectedRelationKeys = ref<string[]>([])
const lastSelectedKey = ref('')
const modal = ref<'add' | 'edit' | 'copy' | null>(null)
const substitutionOpen = ref(false)
const draftGroupNo = ref('')
const draftType = ref('')
const draftCategory = ref('')
const draftAccessoryNos = ref<string[]>([])
const draftAllAccessories = ref(false)
const draftSubTypes = ref<string[]>([])
const selectedSubTypes = ref<string[]>([])
const error = ref('')
const notice = ref('')
watch(queryDraft, () => { selectedGroupNo.value = ''; selectedRelationKeys.value = []; lastSelectedKey.value = '' }, { deep: true, flush: 'sync' })
let storageSnapshot: string | null = null
let sourceSnapshot = ''
let contextEpoch = 0

const readOnly = computed(() => !import.meta.env.DEV || !props.developmentPreview || !props.currentUserNo?.trim())
function loadData(): void {
  if (readOnly.value) { groups.value = []; substitutions.value = []; storageSnapshot = null; return }
  if (!win) { groups.value = seedGroups(); substitutions.value = seedSubstitutions(); return }
  try {
    const stored = win.localStorage.getItem(storageKey)
    storageSnapshot = stored
    if (stored) {
      const parsed = JSON.parse(stored) as { groups?: GroupRelation[]; substitutions?: Substitution[] }
      groups.value = Array.isArray(parsed.groups) ? parsed.groups : seedGroups()
      substitutions.value = Array.isArray(parsed.substitutions) ? parsed.substitutions : seedSubstitutions()
      return
    }
  } catch { groups.value = []; substitutions.value = []; error.value = '無法讀取 DEV 假資料，請重新整理。'; return }
  groups.value = seedGroups()
  substitutions.value = seedSubstitutions()
}
function persist(nextGroups: GroupRelation[], nextSubstitutions: Substitution[], message: string): boolean {
  if (readOnly.value) return false
  try {
    if (win.localStorage.getItem(storageKey) !== storageSnapshot) { error.value = 'DEV 假資料已變更，請重新整理後再操作。'; return false }
    const next = JSON.stringify({ groups: nextGroups, substitutions: nextSubstitutions })
    win.localStorage.setItem(storageKey, next)
    storageSnapshot = next
  } catch { error.value = '無法儲存 DEV 假資料，請檢查瀏覽器儲存空間。'; return false }
  groups.value = nextGroups
  substitutions.value = nextSubstitutions
  notice.value = message
  error.value = ''
  return true
}
onMounted(loadData)
watch(() => [props.developmentPreview, props.currentUserNo] as const, () => {
  contextEpoch++
  modal.value = null; substitutionOpen.value = false; sourceSnapshot = ''
  selectedGroupNo.value = ''; selectedRelationKeys.value = []; lastSelectedKey.value = ''
  queryDraft.value = { accGroupNo: '', accessoryType: '', subAccessoryType: '', accessoryCategory: '' }
  appliedQuery.value = { ...queryDraft.value }; error.value = ''; notice.value = ''
  loadData()
}, { flush: 'sync' })

function keyOf(row: GroupRelation): string { return `${row.accGroupNo}\u0000${row.accessoryType}\u0000${row.accessoryNo}` }
const filteredRows = computed(() => groups.value.filter(row => {
  const q = appliedQuery.value
  if (q.accGroupNo && !row.accGroupNo.toLowerCase().includes(q.accGroupNo.toLowerCase())) return false
  if (q.accessoryType && row.accessoryType !== q.accessoryType) return false
  if (q.accessoryCategory && row.accessoryCategory !== q.accessoryCategory) return false
  if (q.subAccessoryType && !substitutions.value.some(item => item.accGroupNo === row.accGroupNo && item.accessoryType === row.accessoryType && item.subAccessoryType === q.subAccessoryType)) return false
  return true
}).sort((a, b) => a.accGroupNo.localeCompare(b.accGroupNo) || a.accessoryType.localeCompare(b.accessoryType) || a.accessoryNo.localeCompare(b.accessoryNo)))
const groupNos = computed(() => [...new Set(filteredRows.value.map(row => row.accGroupNo))])
watch(groupNos, rows => {
  if (!rows.includes(selectedGroupNo.value)) { selectedGroupNo.value = ''; selectedRelationKeys.value = []; lastSelectedKey.value = '' }
}, { immediate: true })
const detailRows = computed(() => filteredRows.value.filter(row => row.accGroupNo === selectedGroupNo.value))
const activeRelation = computed(() => !queryDirty.value && selectedRelationKeys.value.length === 1 ? detailRows.value.find(row => selectedRelationKeys.value[0] === keyOf(row)) ?? null : null)
const relatedSubstitutions = computed(() => substitutions.value.filter(row => row.accGroupNo === selectedGroupNo.value && (!activeRelation.value || row.accessoryType === activeRelation.value.accessoryType)))
const selectedGroupNos = computed(() => {
  if (queryDirty.value || !groupNos.value.includes(selectedGroupNo.value)) return []
  const chosen = detailRows.value.filter(row => selectedRelationKeys.value.includes(keyOf(row))).map(row => row.accGroupNo)
  return [...new Set(chosen.length ? chosen : selectedGroupNo.value ? [selectedGroupNo.value] : [])]
})
const selectableAccessories = computed(() => accessoryOptions[draftType.value] ?? [])
const categoryOptions = computed(() => [...new Set(typeOptions.map(item => item.accessoryCategory))])
const availableSubTypes = computed(() => [...new Set([...substituteOptions, ...relatedSubstitutions.value.map(row => row.subAccessoryType)])].filter(item => item !== activeRelation.value?.accessoryType))
const groupHasExplicitAccessories = computed(() => groups.value.some(row => row.accGroupNo === selectedGroupNo.value && row.accessoryNo !== '*'))
function snapshotGroup(groupNo: string): string { return JSON.stringify({ groups: groups.value.filter(row => row.accGroupNo === groupNo), substitutions: substitutions.value.filter(row => row.accGroupNo === groupNo) }) }

function runQuery(): void {
  if (modal.value || substitutionOpen.value || readOnly.value) return
  appliedQuery.value = { ...queryDraft.value }
  selectedRelationKeys.value = []
  lastSelectedKey.value = ''
  notice.value = ''
}
function selectGroup(groupNo: string): void {
  if (queryDirty.value || modal.value || substitutionOpen.value) return
  selectedGroupNo.value = groupNo
  selectedRelationKeys.value = []
  lastSelectedKey.value = ''
}
function selectRelation(row: GroupRelation, event: MouseEvent): void {
  if (queryDirty.value || modal.value || substitutionOpen.value) return
  const key = keyOf(row)
  if (event.ctrlKey || event.metaKey) {
    selectedRelationKeys.value = selectedRelationKeys.value.includes(key)
      ? selectedRelationKeys.value.filter(item => item !== key) : [...selectedRelationKeys.value, key]
  } else if (event.shiftKey && lastSelectedKey.value) {
    const keys = detailRows.value.map(keyOf)
    const start = keys.indexOf(lastSelectedKey.value)
    const end = keys.indexOf(key)
    if (start >= 0 && end >= 0) selectedRelationKeys.value = keys.slice(Math.min(start, end), Math.max(start, end) + 1)
    else selectedRelationKeys.value = [key]
  } else selectedRelationKeys.value = [key]
  lastSelectedKey.value = key
}
function openAdd(): void {
  if (readOnly.value || modal.value || substitutionOpen.value) return
  error.value = ''; notice.value = ''; modal.value = 'add'
  draftGroupNo.value = `DEV-AG-FT-${String(groups.value.length + 1).padStart(3, '0')}`
  draftType.value = ''; draftCategory.value = ''; draftAccessoryNos.value = []; draftAllAccessories.value = false
}
function openEdit(): void {
  const row = activeRelation.value
  if (!row || readOnly.value || modal.value || substitutionOpen.value) return
  sourceSnapshot = snapshotGroup(row.accGroupNo)
  error.value = ''; notice.value = ''; modal.value = 'edit'
  draftGroupNo.value = row.accGroupNo; draftType.value = row.accessoryType; draftCategory.value = row.accessoryCategory
  draftAllAccessories.value = groups.value.filter(item => item.accGroupNo === row.accGroupNo && item.accessoryType === row.accessoryType).some(item => item.accessoryNo === '*')
  draftAccessoryNos.value = draftAllAccessories.value ? [] : groups.value.filter(item => item.accGroupNo === row.accGroupNo && item.accessoryType === row.accessoryType && item.accessoryNo !== '*').map(item => item.accessoryNo)
}
function openCopy(): void {
  const source = selectedGroupNo.value
  if (!source || queryDirty.value || !groupNos.value.includes(source) || readOnly.value || modal.value || substitutionOpen.value) return
  sourceSnapshot = snapshotGroup(source)
  error.value = ''; notice.value = ''; modal.value = 'copy'
  const sourceRow = groups.value.find(row => row.accGroupNo === source)
  const sourceRows = groups.value.filter(row => row.accGroupNo === source)
  draftGroupNo.value = `${source}-COPY`; draftType.value = sourceRow?.accessoryType ?? ''; draftCategory.value = sourceRow?.accessoryCategory ?? ''
  draftAllAccessories.value = sourceRows.some(row => row.accessoryNo === '*')
  draftAccessoryNos.value = sourceRows.filter(row => row.accessoryNo !== '*').map(row => row.accessoryNo)
}
function changeType(): void {
  const option = typeOptions.find(item => item.accessoryType === draftType.value)
  draftCategory.value = option?.accessoryCategory ?? ''
  draftAccessoryNos.value = []
  draftAllAccessories.value = false
}
function changeCategory(): void {
  draftType.value = ''
  draftAccessoryNos.value = []
  draftAllAccessories.value = false
}
function toggleAccessory(no: string): void {
  draftAccessoryNos.value = draftAccessoryNos.value.includes(no)
    ? draftAccessoryNos.value.filter(item => item !== no) : [...draftAccessoryNos.value, no]
}
function saveDefinition(): void {
  if (readOnly.value || !modal.value) return
  if (modal.value !== 'add' && (!selectedGroupNo.value || snapshotGroup(selectedGroupNo.value) !== sourceSnapshot)) { error.value = '來源群組已變更，請重新選取後再操作。'; return }
  if (!draftGroupNo.value.trim()) { error.value = '請輸入配件群組編號。'; return }
  if (modal.value !== 'copy' && (!draftType.value || !draftCategory.value)) { error.value = '請選擇配件類別與配件類型。'; return }
  if (modal.value !== 'copy' && !draftAllAccessories.value && !draftAccessoryNos.value.length) { error.value = '請指定至少一個配件，或選擇全部配件 (*)。'; return }
  if (modal.value !== 'edit' && groups.value.some(row => row.accGroupNo === draftGroupNo.value.trim())) { error.value = '此配件群組編號已存在。'; return }
  const mode = modal.value
  let base = groups.value
  if (mode === 'edit') base = base.filter(row => !(row.accGroupNo === draftGroupNo.value && row.accessoryType === draftType.value))
  const sourceRows = mode === 'copy' ? groups.value.filter(row => row.accGroupNo === selectedGroupNo.value) : []
  const numbers = draftAllAccessories.value ? ['*'] : [...new Set(draftAccessoryNos.value)]
  const stamp = new Date().toISOString().slice(0, 19).replace('T', ' ')
  const newRows: GroupRelation[] = (mode === 'copy' && sourceRows.length
    ? sourceRows.map(row => ({ ...row, accGroupNo: draftGroupNo.value.trim(), issueState: 0, creator: 'DEV', createDate: stamp }))
    : numbers.map(accessoryNo => {
      const existing = mode === 'edit' ? groups.value.find(row => row.accGroupNo === draftGroupNo.value.trim() && row.accessoryType === draftType.value && row.accessoryNo === accessoryNo) : undefined
      return existing ? { ...existing } : { accGroupNo: draftGroupNo.value.trim(), accessoryCategory: draftCategory.value, accessoryType: draftType.value, accessoryNo, qty: 1, issueState: 0, creator: 'DEV', createDate: stamp }
    }))
  if (mode === 'edit' && [...base, ...newRows].some(row => row.accGroupNo === draftGroupNo.value.trim() && row.accessoryNo !== '*') && substitutions.value.some(row => row.accGroupNo === draftGroupNo.value.trim())) {
    error.value = '此群組仍有替代配件，請先移除替代配件後再指定配件編號。'
    return
  }
  if (!persist([...base, ...newRows], substitutions.value, mode === 'copy' ? 'DEV 配件群組副本已建立。' : 'DEV 配件群組假資料已儲存。')) return
  selectedGroupNo.value = groupNos.value.includes(draftGroupNo.value.trim()) ? draftGroupNo.value.trim() : ''
  selectedRelationKeys.value = []
  modal.value = null
}
function deleteSelected(): void {
  if (readOnly.value || modal.value || substitutionOpen.value || !selectedGroupNos.value.length) return
  const epoch = contextEpoch, names = [...selectedGroupNos.value]
  if (substitutions.value.some(row => names.includes(row.accGroupNo))) { error.value = '此群組仍有替代配件，請先移除替代配件後再刪除群組。'; return }
  const snapshot = names.map(snapshotGroup)
  const uses = releaseUsage.filter(item => names.includes(item.accGroupNo))
  const usageText = uses.length ? `\n此群組仍被配件 Release 使用：${uses.map(item => `${item.deviceNo} / ${item.customerNo}`).join('、')}。` : ''
  if (!win?.confirm(`確定刪除 ${names.join('、')} 的群組配件關聯？${usageText}`)) return
  if (readOnly.value || epoch !== contextEpoch || names.some((name, index) => snapshotGroup(name) !== snapshot[index])) { error.value = '群組資料已變更，請重新確認。'; return }
  if (!persist(groups.value.filter(row => !names.includes(row.accGroupNo)), substitutions.value, 'DEV 群組配件關聯已刪除。')) return
  selectedRelationKeys.value = []
}
function approveSelected(): void {
  if (readOnly.value || modal.value || substitutionOpen.value || !selectedGroupNos.value.length) return
  const epoch = contextEpoch, names = [...selectedGroupNos.value], snapshot = names.map(snapshotGroup)
  if (!win?.confirm(`以 DEV 假資料模擬核准 ${names.join('、')}？`)) return
  if (readOnly.value || epoch !== contextEpoch || names.some((name, index) => snapshotGroup(name) !== snapshot[index])) { error.value = '群組資料已變更，請重新確認。'; return }
  const selected = new Set(names)
  persist(groups.value.map(row => selected.has(row.accGroupNo) ? { ...row, issueState: 1 } : row), substitutions.value, 'DEV 核准狀態已模擬更新；未送出正式簽核。')
}
function openSubstitution(): void {
  if (readOnly.value || modal.value || substitutionOpen.value || !activeRelation.value) return
  if (groupHasExplicitAccessories.value) { error.value = '此群組已明確指定配件編號，來源不允許設定替代配件。'; return }
  error.value = ''; notice.value = ''; substitutionOpen.value = true
  sourceSnapshot = snapshotGroup(selectedGroupNo.value)
  draftSubTypes.value = relatedSubstitutions.value.map(row => row.subAccessoryType)
  selectedSubTypes.value = []
}
function saveSubstitution(): void {
  if (readOnly.value || !substitutionOpen.value || !activeRelation.value) return
  if (snapshotGroup(selectedGroupNo.value) !== sourceSnapshot || groupHasExplicitAccessories.value) { error.value = '來源群組已變更，請重新選取。'; return }
  const selected = new Set(draftSubTypes.value)
  const next = substitutions.value.filter(row => !(row.accGroupNo === selectedGroupNo.value && row.accessoryType === activeRelation.value?.accessoryType))
  const stamp = new Date().toISOString().slice(0, 19).replace('T', ' ')
  next.push(...[...selected].map(subAccessoryType => ({ accGroupNo: selectedGroupNo.value, accessoryType: activeRelation.value!.accessoryType, subAccessoryType, creator: 'DEV', createDate: stamp })))
  if (!persist(groups.value, next, 'DEV 替代配件假資料已儲存。')) return
  substitutionOpen.value = false
}
function deleteSubstitution(): void {
  if (readOnly.value || !substitutionOpen.value || !selectedSubTypes.value.length || !activeRelation.value) return
  if (!win?.confirm(`確定移除替代類型：${selectedSubTypes.value.join('、')}？`)) return
  const remove = new Set(selectedSubTypes.value)
  if (!persist(groups.value, substitutions.value.filter(row => !(row.accGroupNo === selectedGroupNo.value && row.accessoryType === activeRelation.value?.accessoryType && remove.has(row.subAccessoryType))), 'DEV 替代配件關聯已移除。')) return
  selectedSubTypes.value = []
}
function statusLabel(value: number): string { return value === 1 ? '已核准（DEV）' : '待核准（DEV）' }
function closeModal(): void { modal.value = null; error.value = '' }
</script>

<template>
  <section class="pdi03-page">
    <header class="pdi03-header"><div><h1>配件群組維護作業</h1><small>I_ACCGROUPMAINTAIN · PDI03</small></div><button type="button" @click="emit('close')">關閉</button></header>
    <p class="pdi03-banner">{{ readOnly ? '正式 API 尚未接線。' : 'DEV 假資料模式：所有變更只保存在此瀏覽器。' }}</p>
    <p v-if="notice" class="pdi03-notice">{{ notice }}</p><p v-if="error && !modal && !substitutionOpen" class="pdi03-error">{{ error }}</p>
    <div v-if="!readOnly" :inert="Boolean(modal || substitutionOpen)">
    <section class="pdi03-query">
      <label>配件群組<input v-model.trim="queryDraft.accGroupNo" placeholder="群組編號包含"></label>
      <label>配件類型<select v-model="queryDraft.accessoryType"><option value="">全部</option><option v-for="item in typeOptions" :key="item.accessoryType" :value="item.accessoryType">{{ item.accessoryType }}</option></select></label>
      <label>替代配件類型<select v-model="queryDraft.subAccessoryType"><option value="">全部</option><option v-for="item in substituteOptions" :key="item" :value="item">{{ item }}</option></select></label>
      <label>配件分類<select v-model="queryDraft.accessoryCategory"><option value="">全部</option><option v-for="item in categoryOptions" :key="item" :value="item">{{ item }}</option></select></label>
      <button class="pdi03-primary" type="button" @click="runQuery">查詢</button>
    </section>
    <div class="pdi03-layout">
      <aside class="pdi03-tree"><h2>配件群組</h2><button v-for="groupNo in groupNos" :key="groupNo" type="button" :disabled="queryDirty" :class="{ active: selectedGroupNo === groupNo }" @click="selectGroup(groupNo)">{{ groupNo }}<small>{{ filteredRows.filter(row => row.accGroupNo === groupNo).length }} 筆關聯</small></button><p v-if="!groupNos.length" class="pdi03-empty">沒有符合的群組</p></aside>
      <section class="pdi03-main">
        <div class="pdi03-grid-title"><h2>配件關聯明細 <span v-if="selectedGroupNo">／ {{ selectedGroupNo }}</span></h2><small>Ctrl／Shift 可多選</small></div>
        <div class="pdi03-table-wrap"><table><thead><tr><th>配件分類</th><th>配件類型</th><th>配件編號</th><th>數量</th><th>簽核狀態</th><th>建立者</th><th>建立時間</th></tr></thead><tbody>
          <tr v-for="row in detailRows" :key="keyOf(row)" :class="{ selected: selectedRelationKeys.includes(keyOf(row)) }" @click="selectRelation(row, $event)" @dblclick="!readOnly && openEdit()"><td>{{ row.accessoryCategory }}</td><td>{{ row.accessoryType }}</td><td>{{ row.accessoryNo === '*' ? '全部配件 (*)' : row.accessoryNo }}</td><td>{{ row.qty }}</td><td>{{ statusLabel(row.issueState) }}</td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td></tr>
          <tr v-if="!detailRows.length"><td colspan="7" class="pdi03-empty">請先查詢或選擇配件群組。</td></tr>
        </tbody></table></div>
        <section class="pdi03-sub-summary"><div><h3>替代配件類型</h3><small>{{ activeRelation ? `${activeRelation.accGroupNo} / ${activeRelation.accessoryType}` : '選取群組後查看' }}</small></div><div class="pdi03-sub-list"><span v-for="row in relatedSubstitutions" :key="row.subAccessoryType">{{ row.subAccessoryType }}</span><span v-if="!relatedSubstitutions.length" class="pdi03-muted">尚無替代配件</span></div></section>
      </section>
      <aside class="pdi03-actions">
        <button class="pdi03-primary" type="button" :disabled="readOnly" @click="openAdd">新增 (&amp;A)</button>
        <button type="button" :disabled="readOnly || !activeRelation" @click="openEdit">修改 (&amp;E)</button>
        <button type="button" :disabled="readOnly || !selectedGroupNos.length" @click="openCopy">複製 (&amp;C)</button>
        <button type="button" :disabled="readOnly || !selectedGroupNos.length" @click="approveSelected">核准</button>
        <button type="button" :disabled="readOnly || !activeRelation" @click="openSubstitution">替代配件</button>
        <button class="pdi03-danger" type="button" :disabled="readOnly || !selectedGroupNos.length" @click="deleteSelected">刪除 (&amp;D)</button>
      </aside>
    </div>

    </div>
    <div v-if="modal" class="pdi03-backdrop" @click.self="closeModal">
      <section class="pdi03-dialog" role="dialog" aria-modal="true" aria-label="配件群組編輯">
        <header><h2>{{ modal === 'add' ? '新增配件群組' : modal === 'edit' ? '修改配件群組' : '複製配件群組' }}</h2><button type="button" @click="closeModal">×</button></header>
        <p v-if="modal === 'copy'" class="pdi03-banner">將複製來源群組所有配件關聯，共 {{ groups.filter(row => row.accGroupNo === selectedGroupNo).length }} 筆；替代配件關聯不在此 DEV 複製範圍。下方只顯示第一個類型。</p>
        <div class="pdi03-fields"><label>配件群組編號<input v-model.trim="draftGroupNo" :readonly="modal === 'edit'"></label><label>配件分類<select v-model="draftCategory" :disabled="modal !== 'add'" @change="changeCategory"><option value="">請選擇</option><option v-for="item in categoryOptions" :key="item" :value="item">{{ item }}</option></select></label><label>配件類型<select v-model="draftType" :disabled="modal !== 'add'" @change="changeType"><option value="">請選擇</option><option v-for="item in typeOptions.filter(row => !draftCategory || row.accessoryCategory === draftCategory)" :key="item.accessoryType" :value="item.accessoryType">{{ item.accessoryType }}</option></select></label></div>
        <div class="pdi03-choice"><label><input v-model="draftAllAccessories" type="checkbox" :disabled="modal === 'copy'" @change="draftAccessoryNos = []"> 使用全部配件 (*)</label><small>取消勾選後可逐項指定配件編號。</small></div>
        <div class="pdi03-options"><label v-for="item in selectableAccessories" :key="item.accessoryNo"><input type="checkbox" :checked="draftAccessoryNos.includes(item.accessoryNo)" :disabled="draftAllAccessories || modal === 'copy'" @change="toggleAccessory(item.accessoryNo)"><span>{{ item.accessoryNo }}</span><small>{{ item.description }}</small></label><p v-if="draftType && !selectableAccessories.length" class="pdi03-empty">沒有 DEV 配件選項</p><p v-if="!draftType" class="pdi03-empty">請先選擇配件類型。</p></div>
        <p v-if="error" class="pdi03-error">{{ error }}</p><footer><button type="button" @click="closeModal">取消</button><button class="pdi03-primary" type="button" @click="saveDefinition">確認</button></footer>
      </section>
    </div>

    <div v-if="substitutionOpen" class="pdi03-backdrop" @click.self="substitutionOpen = false">
      <section class="pdi03-dialog" role="dialog" aria-modal="true" aria-label="替代配件設定">
        <header><h2>替代配件類型 — {{ selectedGroupNo }}</h2><button type="button" @click="substitutionOpen = false">×</button></header>
        <p class="pdi03-banner">來源限制：群組已明確指定配件編號時不可設定替代配件。</p>
        <div class="pdi03-options"><label v-for="item in availableSubTypes" :key="item"><input v-model="draftSubTypes" type="checkbox" :value="item"><span>{{ item }}</span></label></div>
        <p v-if="error" class="pdi03-error">{{ error }}</p>
        <footer><button type="button" @click="substitutionOpen = false">取消</button><button class="pdi03-primary" type="button" @click="saveSubstitution">確認</button></footer>
      </section>
    </div>
  </section>
</template>

<style scoped>
.pdi03-page{min-height:100%;padding:18px 22px;background:#f4f6f9;color:#253448;font:14px/1.45 "Segoe UI",sans-serif}.pdi03-header,.pdi03-grid-title,.pdi03-sub-summary,.pdi03-dialog header,.pdi03-dialog footer{display:flex;align-items:center;justify-content:space-between;gap:12px}.pdi03-header h1{margin:0;font-size:22px}.pdi03-header small,.pdi03-grid-title small,.pdi03-sub-summary small{color:#68788b}.pdi03-page button,.pdi03-page input,.pdi03-page select{font:inherit}.pdi03-page button{border:1px solid #aeb9c7;border-radius:4px;background:#fff;color:#24374d;padding:7px 12px;cursor:pointer}.pdi03-page button:disabled{opacity:.5;cursor:not-allowed}.pdi03-banner,.pdi03-notice,.pdi03-error{margin:12px 0;padding:9px 12px;border-radius:4px;background:#e9f2fc;color:#234e77}.pdi03-notice{background:#e8f5ed;color:#225b37}.pdi03-error{background:#fff0ee;color:#982c22}.pdi03-query{display:grid;grid-template-columns:1.2fr 1fr 1fr 1fr auto;gap:12px;align-items:end;padding:14px;background:white;border:1px solid #d5dce5;border-radius:6px}.pdi03-query label,.pdi03-fields label{display:grid;gap:5px;color:#526277;font-size:12px}.pdi03-query input,.pdi03-query select,.pdi03-fields input,.pdi03-fields select{min-width:0;height:34px;padding:5px 8px;border:1px solid #b9c5d2;border-radius:4px;background:white;color:#223449}.pdi03-layout{display:grid;grid-template-columns:200px minmax(0,1fr) 145px;gap:14px;margin-top:14px;align-items:start}.pdi03-tree,.pdi03-main,.pdi03-actions{background:#fff;border:1px solid #d5dce5;border-radius:6px;padding:12px}.pdi03-tree h2,.pdi03-grid-title h2,.pdi03-sub-summary h3{font-size:15px;margin:0}.pdi03-tree button{display:flex;width:100%;flex-direction:column;align-items:flex-start;margin-top:7px;text-align:left}.pdi03-tree button.active{border-color:#2b70b8;background:#edf5ff;color:#174f84}.pdi03-tree button small{color:#78879a}.pdi03-actions{display:grid;gap:8px}.pdi03-primary{background:#1769aa!important;border-color:#1769aa!important;color:white!important}.pdi03-danger{color:#a02b25!important}.pdi03-table-wrap{overflow:auto;margin-top:10px;border:1px solid #d7dee7;border-radius:4px;max-height:52vh}.pdi03-table-wrap table{width:100%;border-collapse:collapse;white-space:nowrap}.pdi03-table-wrap th,.pdi03-table-wrap td{padding:8px 10px;border-bottom:1px solid #e6eaf0;text-align:left}.pdi03-table-wrap th{position:sticky;top:0;background:#f1f4f8;color:#4d5c6e}.pdi03-table-wrap tbody tr{cursor:pointer}.pdi03-table-wrap tbody tr:hover,.pdi03-table-wrap tbody tr.selected{background:#eaf3ff}.pdi03-empty,.pdi03-muted{color:#7c8998;text-align:center}.pdi03-sub-summary{margin-top:12px;padding:12px;border:1px solid #d7dee7;border-radius:5px}.pdi03-sub-list{display:flex;flex-wrap:wrap;gap:7px}.pdi03-sub-list span:not(.pdi03-muted){padding:4px 8px;border-radius:12px;background:#edf2f8}.pdi03-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:20px;background:#1d2a3c77}.pdi03-dialog{width:min(680px,96vw);max-height:90vh;overflow:auto;padding:18px;background:white;border-radius:8px;box-shadow:0 15px 55px #16263a55}.pdi03-dialog header{margin-bottom:14px}.pdi03-dialog header h2{margin:0;font-size:18px}.pdi03-dialog header button{font-size:20px;padding:2px 9px}.pdi03-fields{display:grid;grid-template-columns:1fr 1fr;gap:12px}.pdi03-fields label:first-child{grid-column:1/-1}.pdi03-choice{display:flex;align-items:center;gap:12px;margin:16px 0 8px}.pdi03-choice small,.pdi03-options small{color:#758399}.pdi03-options{display:grid;grid-template-columns:1fr 1fr;gap:7px;max-height:260px;overflow:auto;padding:10px;border:1px solid #dce2e9;border-radius:5px}.pdi03-options label{display:flex;align-items:center;gap:8px;padding:5px}.pdi03-options label small{margin-left:auto}.pdi03-dialog footer{justify-content:flex-end;margin-top:14px}.pdi03-dialog .pdi03-banner{font-size:13px}@media(max-width:900px){.pdi03-query{grid-template-columns:1fr 1fr}.pdi03-layout{grid-template-columns:160px minmax(0,1fr)}.pdi03-actions{grid-column:1/-1;grid-template-columns:repeat(3,1fr)}.pdi03-sub-summary{align-items:flex-start;flex-direction:column}}@media(max-width:600px){.pdi03-page{padding:12px}.pdi03-layout{grid-template-columns:1fr}.pdi03-tree{display:grid;grid-template-columns:1fr 1fr;gap:4px}.pdi03-tree h2{grid-column:1/-1}.pdi03-actions{grid-template-columns:1fr 1fr}.pdi03-query{grid-template-columns:1fr}.pdi03-fields,.pdi03-options{grid-template-columns:1fr}}
</style>
