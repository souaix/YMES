<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type Rule = {
  checkRequestNo: string
  description: string
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
}
type EquipmentRule = {
  checkRequestNo: string
  equipmentNo: string
  equipmentName: string
  equipmentType: string
  creator: string
  createDate: string
}
type CheckDetail = {
  checkRequestNo: string
  checkApiSerial: number
  checkApiName: string
  checkPhase: 0 | 1
  lotExecuteType: 'Lot' | 'Component' | 'Bin'
  timeOutLimit: number
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
}
type Equipment = { equipmentNo: string; equipmentName: string; equipmentType: string; equipmentClass: string; issueState: 2; chamberFlag: 0 }
type RuleForm = { checkRequestNo: string; description: string }
type DetailForm = { checkApiSerial: string; checkApiName: string; checkPhase: '0' | '1'; lotExecuteType: CheckDetail['lotExecuteType']; timeOutLimit: string }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const today = '2026-12-02'
const currentUser = 'DEV01'
const nowLabel = () => new Date().toLocaleString('zh-TW', { hour12: false })
const rules = ref<Rule[]>([
  { checkRequestNo: 'EAP-DEMO-WAFER', description: '合成晶圓設備進站查核規則', creator: 'DEV01', createDate: today + ' 08:30', reviser: 'DEV02', reviseDate: today + ' 09:10', dataStamp: 3 },
  { checkRequestNo: 'EAP-DEMO-CELL', description: '合成分選設備批次查核', creator: 'DEV02', createDate: today + ' 08:45', reviser: 'DEV02', reviseDate: today + ' 08:45', dataStamp: 1 },
  { checkRequestNo: 'EAP-DEMO-ALL', description: '合成通用設備查核', creator: 'DEV03', createDate: today + ' 09:00', reviser: 'DEV03', reviseDate: today + ' 09:00', dataStamp: 0 },
])
const equipmentRules = ref<EquipmentRule[]>([
  { checkRequestNo: 'EAP-DEMO-WAFER', equipmentNo: '*', equipmentName: '*', equipmentType: 'WAFER', creator: 'DEV01', createDate: today + ' 08:32' },
  { checkRequestNo: 'EAP-DEMO-CELL', equipmentNo: 'EQP-CELL-01', equipmentName: '合成分選機 01', equipmentType: 'DICING', creator: 'DEV02', createDate: today + ' 08:50' },
  { checkRequestNo: 'EAP-DEMO-ALL', equipmentNo: '*', equipmentName: '*', equipmentType: '*', creator: 'DEV03', createDate: today + ' 09:02' },
])
const details = ref<CheckDetail[]>([
  { checkRequestNo: 'EAP-DEMO-WAFER', checkApiSerial: 1, checkApiName: 'CheckLotRecipe', checkPhase: 0, lotExecuteType: 'Lot', timeOutLimit: 30, creator: 'DEV01', createDate: today + ' 08:35', reviser: 'DEV02', reviseDate: today + ' 09:10' },
  { checkRequestNo: 'EAP-DEMO-WAFER', checkApiSerial: 2, checkApiName: 'CheckCarrierBinding', checkPhase: 1, lotExecuteType: 'Component', timeOutLimit: 45, creator: 'DEV01', createDate: today + ' 08:36', reviser: 'DEV01', reviseDate: today + ' 08:36' },
  { checkRequestNo: 'EAP-DEMO-CELL', checkApiSerial: 1, checkApiName: 'CheckDicingMaterial', checkPhase: 0, lotExecuteType: 'Bin', timeOutLimit: 20, creator: 'DEV02', createDate: today + ' 08:52', reviser: 'DEV02', reviseDate: today + ' 08:52' },
])
const equipmentCatalog: Equipment[] = [
  { equipmentNo: 'EQP-WAFER-01', equipmentName: '合成晶圓設備 01', equipmentType: 'WAFER', equipmentClass: 'FAB', issueState: 2, chamberFlag: 0 },
  { equipmentNo: 'EQP-WAFER-02', equipmentName: '合成晶圓設備 02', equipmentType: 'WAFER', equipmentClass: 'FAB', issueState: 2, chamberFlag: 0 },
  { equipmentNo: 'EQP-CELL-01', equipmentName: '合成分選機 01', equipmentType: 'DICING', equipmentClass: 'BACKEND', issueState: 2, chamberFlag: 0 },
  { equipmentNo: 'EQP-CELL-02', equipmentName: '合成分選機 02', equipmentType: 'DICING', equipmentClass: 'BACKEND', issueState: 2, chamberFlag: 0 },
  { equipmentNo: 'EQP-TEST-01', equipmentName: '合成測試機 01', equipmentType: 'TEST', equipmentClass: 'BACKEND', issueState: 2, chamberFlag: 0 },
]

const search = reactive({ checkRequestNo: '', equipmentType: '', equipmentNo: '' })
const focusedRuleNo = ref('EAP-DEMO-WAFER')
const selectedRuleNos = ref<string[]>(['EAP-DEMO-WAFER'])
const selectedEquipmentKeys = ref<string[]>([])
const selectedDetailKeys = ref<string[]>([])
const notice = ref('目前為合成 DEV 資料；所有查詢與異動只在瀏覽器記憶體模擬。')
const audit = ref<string[]>(['DEV fixture 載入；未呼叫 MES Service、Oracle 或 PostgreSQL。'])

const visibleRules = computed(() => rules.value.filter((rule) => {
  const noMatch = rule.checkRequestNo.toLowerCase().includes(search.checkRequestNo.trim().toLowerCase())
  const matchedEquipment = equipmentRules.value.filter((row) => row.checkRequestNo === rule.checkRequestNo)
  const typeMatch = !search.equipmentType.trim() || matchedEquipment.some((row) => row.equipmentType.toLowerCase().includes(search.equipmentType.trim().toLowerCase()))
  const equipmentMatch = !search.equipmentNo.trim() || matchedEquipment.some((row) => row.equipmentNo.toLowerCase().includes(search.equipmentNo.trim().toLowerCase()))
  return noMatch && typeMatch && equipmentMatch
}))
const focusedRule = computed(() => rules.value.find((row) => row.checkRequestNo === focusedRuleNo.value))
const focusedEquipment = computed(() => equipmentRules.value.filter((row) => row.checkRequestNo === focusedRuleNo.value).sort((a, b) => Number(b.equipmentNo === '*') - Number(a.equipmentNo === '*') || a.equipmentNo.localeCompare(b.equipmentNo)))
const focusedDetails = computed(() => details.value.filter((row) => row.checkRequestNo === focusedRuleNo.value).sort((a, b) => a.checkApiSerial - b.checkApiSerial || a.checkPhase - b.checkPhase))
const selectedRuleRows = computed(() => selectedRuleNos.value.map((no) => rules.value.find((row) => row.checkRequestNo === no)).filter((row): row is Rule => Boolean(row)))
const equipmentTypeOptions = computed(() => [...new Set(equipmentCatalog.filter((row) => row.issueState === 2 && row.chamberFlag === 0).map((row) => row.equipmentType))].sort())

const ruleModalOpen = ref(false)
const ruleFormMode = ref<'add' | 'edit' | 'copy'>('add')
const editingRuleNo = ref('')
const ruleFormError = ref('')
const ruleForm = reactive<RuleForm>({ checkRequestNo: '', description: '' })
const ruleApplyMode = ref(false)

const detailModalOpen = ref(false)
const detailFormMode = ref<'add' | 'edit' | 'copy'>('add')
const editingDetailKey = ref('')
const detailFormError = ref('')
const detailForm = reactive<DetailForm>({ checkApiSerial: '', checkApiName: '', checkPhase: '0', lotExecuteType: 'Lot', timeOutLimit: '' })
const detailApplyMode = ref(false)

const equipmentModalOpen = ref(false)
const equipmentSearch = reactive({ equipmentType: '', equipmentNo: '' })
const selectedCandidateNos = ref<string[]>([])
const equipmentNotice = ref('設備清單僅為合成資料；舊畫面只列 Active 且非 Chamber 的設備。')
const candidateEquipment = computed(() => {
  const type = equipmentSearch.equipmentType.trim().toUpperCase()
  const query = equipmentSearch.equipmentNo.trim().toLowerCase()
  if (type === '*') {
    if (equipmentRules.value.some((row) => row.equipmentType === '*')) return []
    const global = { equipmentNo: '*', equipmentName: '*', equipmentType: '*', equipmentClass: '通用規則', issueState: 2 as const, chamberFlag: 0 as const }
    return query && !global.equipmentNo.toLowerCase().includes(query) ? [] : [global]
  }
  const rows = equipmentCatalog.filter((row) => row.issueState === 2 && row.chamberFlag === 0
    && (!type || row.equipmentType.toLowerCase().includes(type))
    && (!query || row.equipmentNo.toLowerCase().includes(query)))
  const usedEquipmentNos = new Set(equipmentRules.value.filter((row) => row.equipmentNo !== '*').map((row) => row.equipmentNo))
  const available = rows.filter((row) => !usedEquipmentNos.has(row.equipmentNo))
  if (type && !equipmentRules.value.some((row) => row.equipmentType === type && row.equipmentNo === '*')) {
    available.unshift({ equipmentNo: '*', equipmentName: '*', equipmentType: type, equipmentClass: '整類設備規則', issueState: 2, chamberFlag: 0 })
  }
  return available
})

function focusRule(rule: Rule): void {
  focusedRuleNo.value = rule.checkRequestNo
  selectedEquipmentKeys.value = []
  selectedDetailKeys.value = []
}

function toggleRuleSelection(no: string, event: Event): void {
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedRuleNos.value = target.checked ? [...new Set([...selectedRuleNos.value, no])] : selectedRuleNos.value.filter((item) => item !== no)
}

function openRuleForm(mode: 'add' | 'edit' | 'copy', row?: Rule): void {
  if (mode === 'edit' && !row) return
  ruleFormMode.value = mode
  editingRuleNo.value = mode === 'edit' && row ? row.checkRequestNo : ''
  ruleApplyMode.value = false
  ruleFormError.value = ''
  ruleForm.checkRequestNo = row && mode !== 'add' ? row.checkRequestNo : ''
  ruleForm.description = row && mode !== 'add' ? row.description : ''
  ruleModalOpen.value = true
}

function saveRule(keepOpen: boolean): void {
  const no = ruleForm.checkRequestNo.trim().toUpperCase()
  if (!no) { ruleFormError.value = 'CheckRequestNo 必填。'; return }
  if (ruleFormMode.value !== 'edit' && rules.value.some((row) => row.checkRequestNo === no)) { ruleFormError.value = 'CheckRequestNo 已存在。'; return }
  const stamp = nowLabel()
  if (ruleFormMode.value === 'edit') {
    const target = rules.value.find((row) => row.checkRequestNo === editingRuleNo.value)
    if (!target) { ruleFormError.value = '規則已不存在，請重新查詢。'; return }
    target.description = ruleForm.description.trim()
    target.reviser = currentUser
    target.reviseDate = stamp
    target.dataStamp += 1
    focusedRuleNo.value = target.checkRequestNo
    audit.value.unshift('編輯主檔 ' + target.checkRequestNo + '；DataStamp=' + target.dataStamp + '。')
  } else {
    rules.value.unshift({ checkRequestNo: no, description: ruleForm.description.trim(), creator: currentUser, createDate: stamp, reviser: currentUser, reviseDate: stamp, dataStamp: 0 })
    focusedRuleNo.value = no
    selectedRuleNos.value = [no]
    audit.value.unshift((ruleFormMode.value === 'copy' ? '複製' : '新增') + '主檔 ' + no + '；新列 DataStamp=0。')
  }
  notice.value = '主檔變更已在本機 DEV fixture 模擬；尚未寫入後端。'
  ruleFormError.value = ''
  ruleApplyMode.value = keepOpen
  if (!keepOpen) ruleModalOpen.value = false
}

function deleteRules(): void {
  const targets = [...selectedRuleRows.value]
  if (!targets.length) { notice.value = '請先勾選要刪除的規則。'; return }
  if (!window.confirm('刪除所選規則及其設備、查核明細？此操作會逐筆模擬。')) return
  for (const target of targets) {
    const live = rules.value.find((row) => row.checkRequestNo === target.checkRequestNo)
    if (!live || live.dataStamp !== target.dataStamp) { notice.value = 'DataStamp 衝突，已停止；之前完成的列保留。'; break }
    rules.value = rules.value.filter((row) => row.checkRequestNo !== live.checkRequestNo)
    equipmentRules.value = equipmentRules.value.filter((row) => row.checkRequestNo !== live.checkRequestNo)
    details.value = details.value.filter((row) => row.checkRequestNo !== live.checkRequestNo)
    audit.value.unshift('刪除主檔與關聯設備、明細 ' + live.checkRequestNo + '。')
  }
  selectedRuleNos.value = []
  if (!rules.value.some((row) => row.checkRequestNo === focusedRuleNo.value)) focusedRuleNo.value = rules.value[0]?.checkRequestNo || ''
  notice.value = '舊 Core 以 DataStamp 刪主檔，再刪關聯設備及明細；DEV 已模擬連動移除。'
}

function openEquipmentPicker(): void {
  if (!focusedRule.value) return
  equipmentSearch.equipmentType = ''
  equipmentSearch.equipmentNo = ''
  selectedCandidateNos.value = []
  equipmentNotice.value = '查詢 Active 且 ChamberFlag=0 的合成設備；輸入設備類別可建立整類 * 規則。'
  equipmentModalOpen.value = true
}

function addSelectedEquipment(): void {
  const picked = candidateEquipment.value.filter((row) => selectedCandidateNos.value.includes(row.equipmentNo))
  if (!picked.length) { equipmentNotice.value = '請先勾選要加入的設備。'; return }
  let inserted = 0
  for (const row of picked) {
    const live = rules.value.find((item) => item.checkRequestNo === focusedRuleNo.value)
    if (!live) { equipmentNotice.value = '主檔已不存在；停止後續處理。'; break }
    if (equipmentRules.value.some((item) => item.checkRequestNo === live.checkRequestNo && item.equipmentNo === row.equipmentNo && item.equipmentType === row.equipmentType)) {
      equipmentNotice.value = '已有相同設備適用規則；停止後續處理。'
      break
    }
    const stamp = nowLabel()
    equipmentRules.value.push({ checkRequestNo: live.checkRequestNo, equipmentNo: row.equipmentNo, equipmentName: row.equipmentName, equipmentType: row.equipmentType, creator: currentUser, createDate: stamp })
    live.reviser = currentUser
    live.reviseDate = stamp
    live.dataStamp += 1
    inserted += 1
    audit.value.unshift('新增適用設備 ' + row.equipmentNo + ' / ' + row.equipmentType + '；主檔 DataStamp=' + live.dataStamp + '。')
  }
  equipmentNotice.value = '成功模擬新增 ' + inserted + ' 筆；多筆動作逐筆執行，遇錯停止。'
  notice.value = equipmentNotice.value
  selectedCandidateNos.value = []
  if (inserted) equipmentModalOpen.value = false
}

function toggleEquipmentSelection(key: string, event: Event): void {
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedEquipmentKeys.value = target.checked ? [...new Set([...selectedEquipmentKeys.value, key])] : selectedEquipmentKeys.value.filter((item) => item !== key)
}

function equipmentKey(row: EquipmentRule): string { return row.checkRequestNo + '|' + row.equipmentType + '|' + row.equipmentNo }

function deleteSelectedEquipment(): void {
  const keys = [...selectedEquipmentKeys.value]
  if (!keys.length) { notice.value = '請先勾選適用設備。'; return }
  if (!window.confirm('刪除所選設備適用規則？舊畫面逐筆更新主檔 DataStamp。')) return
  for (const key of keys) {
    const live = rules.value.find((row) => row.checkRequestNo === focusedRuleNo.value)
    const item = equipmentRules.value.find((row) => equipmentKey(row) === key)
    if (!live || !item) { notice.value = '設備規則已變更；停止後續處理。'; break }
    equipmentRules.value = equipmentRules.value.filter((row) => equipmentKey(row) !== key)
    live.reviser = currentUser
    live.reviseDate = nowLabel()
    live.dataStamp += 1
    audit.value.unshift('刪除適用設備 ' + item.equipmentNo + '；主檔 DataStamp=' + live.dataStamp + '。')
  }
  selectedEquipmentKeys.value = []
  notice.value = '已在 DEV 模擬逐筆刪除；遇到錯誤時舊程式會停止且不回滾之前成功列。'
}

function openDetailForm(mode: 'add' | 'edit' | 'copy', row?: CheckDetail): void {
  if (!focusedRule.value || (mode === 'edit' && !row)) return
  detailFormMode.value = mode
  editingDetailKey.value = row ? row.checkRequestNo + '|' + row.checkApiSerial + '|' + row.checkPhase : ''
  detailApplyMode.value = false
  detailFormError.value = ''
  detailForm.checkApiSerial = row && mode !== 'add' ? String(row.checkApiSerial) : ''
  detailForm.checkApiName = row && mode !== 'add' ? row.checkApiName : ''
  detailForm.checkPhase = row && mode !== 'add' ? String(row.checkPhase) as '0' | '1' : '0'
  detailForm.lotExecuteType = row && mode !== 'add' ? row.lotExecuteType : 'Lot'
  detailForm.timeOutLimit = row && mode !== 'add' ? String(row.timeOutLimit) : ''
  detailModalOpen.value = true
}

function saveDetail(keepOpen: boolean): void {
  const serial = Number(detailForm.checkApiSerial)
  const timeout = Number(detailForm.timeOutLimit)
  if (!detailForm.checkApiSerial.trim() || !Number.isInteger(serial) || serial < 1 || serial > 99) { detailFormError.value = 'CheckAPISerial 必須是 1–99 的整數。'; return }
  if (!detailForm.checkApiName.trim()) { detailFormError.value = 'CheckAPIName 必填。'; return }
  if (!detailForm.timeOutLimit.trim() || !Number.isInteger(timeout) || timeout < 1 || timeout > 99) { detailFormError.value = 'TimeOutLimit 必須是 1–99 的整數分鐘。'; return }
  const phase = Number(detailForm.checkPhase) as 0 | 1
  const duplicate = details.value.some((row) => row.checkRequestNo === focusedRuleNo.value && row.checkApiSerial === serial && row.checkPhase === phase
    && (detailFormMode.value !== 'edit' || row.checkRequestNo + '|' + row.checkApiSerial + '|' + row.checkPhase !== editingDetailKey.value))
  if (duplicate) { detailFormError.value = '相同的 API 序號與查核階段已存在。'; return }
  const parent = rules.value.find((row) => row.checkRequestNo === focusedRuleNo.value)
  if (!parent) { detailFormError.value = '查核規則主檔已不存在。'; return }
  const stamp = nowLabel()
  if (detailFormMode.value === 'edit') {
    const target = details.value.find((row) => detailKey(row) === editingDetailKey.value)
    if (!target) { detailFormError.value = '明細已不存在，請重新查詢。'; return }
    target.checkApiName = detailForm.checkApiName.trim()
    target.lotExecuteType = detailForm.lotExecuteType
    target.timeOutLimit = timeout
    target.reviser = currentUser
    target.reviseDate = stamp
  } else {
    details.value.push({ checkRequestNo: parent.checkRequestNo, checkApiSerial: serial, checkApiName: detailForm.checkApiName.trim(), checkPhase: phase, lotExecuteType: detailForm.lotExecuteType, timeOutLimit: timeout, creator: currentUser, createDate: stamp, reviser: currentUser, reviseDate: stamp })
  }
  parent.reviser = currentUser
  parent.reviseDate = stamp
  parent.dataStamp += 1
  audit.value.unshift((detailFormMode.value === 'edit' ? '編輯' : detailFormMode.value === 'copy' ? '複製' : '新增') + '查核明細 ' + serial + ' / phase ' + phase + '；主檔 DataStamp=' + parent.dataStamp + '。')
  notice.value = '明細異動與主檔 DataStamp 更新已在本機模擬。'
  detailFormError.value = ''
  detailApplyMode.value = keepOpen
  if (!keepOpen) detailModalOpen.value = false
}

function detailKey(row: CheckDetail): string { return row.checkRequestNo + '|' + row.checkApiSerial + '|' + row.checkPhase }

function toggleDetailSelection(key: string, event: Event): void {
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedDetailKeys.value = target.checked ? [...new Set([...selectedDetailKeys.value, key])] : selectedDetailKeys.value.filter((item) => item !== key)
}

function deleteSelectedDetails(): void {
  const keys = [...selectedDetailKeys.value]
  if (!keys.length) { notice.value = '請先勾選要刪除的查核明細。'; return }
  if (!window.confirm('刪除所選查核明細？舊畫面逐筆更新主檔 DataStamp。')) return
  for (const key of keys) {
    const parent = rules.value.find((row) => row.checkRequestNo === focusedRuleNo.value)
    const target = details.value.find((row) => detailKey(row) === key)
    if (!parent || !target) { notice.value = '明細已變更；停止後續處理。'; break }
    details.value = details.value.filter((row) => detailKey(row) !== key)
    parent.reviser = currentUser
    parent.reviseDate = nowLabel()
    parent.dataStamp += 1
    audit.value.unshift('刪除查核明細 ' + target.checkApiSerial + ' / phase ' + target.checkPhase + '；主檔 DataStamp=' + parent.dataStamp + '。')
  }
  selectedDetailKeys.value = []
  notice.value = '已在 DEV 模擬逐筆刪除；多筆遇錯停止，先成功列不回滾。'
}
const seedRules = rules.value.map((row) => ({ ...row }))
const seedEquipmentRules = equipmentRules.value.map((row) => ({ ...row }))
const seedDetails = details.value.map((row) => ({ ...row }))
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  ruleModalOpen.value = false; detailModalOpen.value = false; equipmentModalOpen.value = false
  rules.value = seedRules.map((row) => ({ ...row })); equipmentRules.value = seedEquipmentRules.map((row) => ({ ...row })); details.value = seedDetails.map((row) => ({ ...row }))
  Object.assign(search, { checkRequestNo: '', equipmentType: '', equipmentNo: '' }); focusedRuleNo.value = ''; selectedRuleNos.value = []; selectedEquipmentKeys.value = []; selectedDetailKeys.value = []
  ruleFormMode.value = 'add'; editingRuleNo.value = ''; ruleFormError.value = ''; ruleApplyMode.value = false; Object.assign(ruleForm, { checkRequestNo: '', description: '' })
  detailFormMode.value = 'add'; editingDetailKey.value = ''; detailFormError.value = ''; detailApplyMode.value = false; Object.assign(detailForm, { checkApiSerial: '', checkApiName: '', checkPhase: '0', lotExecuteType: 'Lot', timeOutLimit: '' })
  Object.assign(equipmentSearch, { equipmentType: '', equipmentNo: '' }); selectedCandidateNos.value = []; equipmentNotice.value = '設備清單僅為合成資料；舊畫面只列 Active 且非 Chamber 的設備。'
  notice.value = '目前為合成 DEV 資料；所有查詢與異動只在瀏覽器記憶體模擬。'; audit.value = ['DEV fixture 載入；未呼叫 MES Service、Oracle 或 PostgreSQL。']
}, { flush: 'sync' })
</script>

<template>
  <main class="eap-page">
    <template v-if="usesDevelopmentPreview">
    <header class="eap-header">
      <div>
        <div class="eap-eyebrow">SYS SS206 · EAP_CHECKREQUEST</div>
        <h1>EAP 查核規則設定</h1>
        <p>維護查核規則、設備適用範圍，以及 EAP API 執行階段與逾時設定。</p>
      </div>
      <div class="eap-header-actions">
        <span class="eap-dev-badge">DEV 假資料</span>
        <button class="eap-button secondary" type="button" @click="emit('close')">返回</button>
      </div>
    </header>

    <section class="eap-notice" aria-live="polite"><strong>DEV 模擬</strong><span>{{ notice }}</span></section>

    <section class="eap-card eap-search">
      <label>CheckRequestNo<input v-model="search.checkRequestNo" placeholder="輸入規則編號" /></label>
      <label>EquipmentType<input v-model="search.equipmentType" placeholder="輸入設備類別" /></label>
      <label>EquipmentNo<input v-model="search.equipmentNo" placeholder="輸入設備編號" /></label>
      <button class="eap-button secondary" type="button" @click="search.checkRequestNo = ''; search.equipmentType = ''; search.equipmentNo = ''">清除查詢</button>
      <span class="eap-result-count">{{ visibleRules.length }} 筆規則</span>
    </section>

    <section class="eap-card">
      <div class="eap-section-heading">
        <div><h2>查核規則主檔</h2><p>選取主檔後，下方同步顯示設備與 API 明細。</p></div>
        <div class="eap-toolbar">
          <button class="eap-button primary" type="button" @click="openRuleForm('add')">新增</button>
          <button class="eap-button secondary" type="button" :disabled="!focusedRule" @click="openRuleForm('edit', focusedRule)">修改</button>
          <button class="eap-button secondary" type="button" :disabled="!focusedRule" @click="openRuleForm('copy', focusedRule)">複製</button>
          <button class="eap-button danger" type="button" :disabled="!selectedRuleRows.length" @click="deleteRules">刪除所選</button>
        </div>
      </div>
      <div class="eap-table-wrap">
        <table>
          <thead><tr><th class="eap-check-col"></th><th>CheckRequestNo</th><th>Description</th><th>Creator / CreateDate</th><th>Reviser / ReviseDate</th><th>DataStamp</th></tr></thead>
          <tbody>
            <tr v-for="row in visibleRules" :key="row.checkRequestNo" :class="{ selected: focusedRuleNo === row.checkRequestNo }" @click="focusRule(row)">
              <td><input type="checkbox" :checked="selectedRuleNos.includes(row.checkRequestNo)" :aria-label="'選取 ' + row.checkRequestNo" @click.stop @change="toggleRuleSelection(row.checkRequestNo, $event)" /></td>
              <td class="eap-key">{{ row.checkRequestNo }}</td><td>{{ row.description || '—' }}</td>
              <td>{{ row.creator }}<small>{{ row.createDate }}</small></td><td>{{ row.reviser }}<small>{{ row.reviseDate }}</small></td><td>{{ row.dataStamp }}</td>
            </tr>
            <tr v-if="!visibleRules.length"><td colspan="6" class="eap-empty">沒有符合條件的合成資料。</td></tr>
          </tbody>
        </table>
      </div>
    </section>

    <div class="eap-detail-grid">
      <section class="eap-card">
        <div class="eap-section-heading compact">
          <div><h2>設備適用範圍</h2><p>{{ focusedRule?.checkRequestNo || '請先選擇規則' }}</p></div>
          <div class="eap-toolbar"><button class="eap-button primary" type="button" :disabled="!focusedRule" @click="openEquipmentPicker">加入設備</button><button class="eap-button danger" type="button" :disabled="!selectedEquipmentKeys.length" @click="deleteSelectedEquipment">刪除所選</button></div>
        </div>
        <div class="eap-table-wrap">
          <table>
            <thead><tr><th class="eap-check-col"></th><th>EquipmentNo</th><th>EquipmentName</th><th>EquipmentType</th><th>Creator / CreateDate</th></tr></thead>
            <tbody>
              <tr v-for="row in focusedEquipment" :key="equipmentKey(row)">
                <td><input type="checkbox" :checked="selectedEquipmentKeys.includes(equipmentKey(row))" :aria-label="'選取 ' + row.equipmentNo" @change="toggleEquipmentSelection(equipmentKey(row), $event)" /></td>
                <td class="eap-key">{{ row.equipmentNo }}</td><td>{{ row.equipmentName }}</td><td>{{ row.equipmentType }}</td><td>{{ row.creator }}<small>{{ row.createDate }}</small></td>
              </tr>
              <tr v-if="!focusedEquipment.length"><td colspan="5" class="eap-empty">此規則尚未指定設備。</td></tr>
            </tbody>
          </table>
        </div>
        <p class="eap-help">EquipmentNo = * 表示適用整個 EquipmentType；EquipmentType = * 表示全設備。星號列會排在清單前方。</p>
      </section>

      <section class="eap-card">
        <div class="eap-section-heading compact">
          <div><h2>查核 API 明細</h2><p>{{ focusedRule?.checkRequestNo || '請先選擇規則' }}</p></div>
          <div class="eap-toolbar"><button class="eap-button primary" type="button" :disabled="!focusedRule" @click="openDetailForm('add')">新增</button><button class="eap-button secondary" type="button" :disabled="selectedDetailKeys.length !== 1" @click="openDetailForm('edit', focusedDetails.find((row) => detailKey(row) === selectedDetailKeys[0]))">修改</button><button class="eap-button secondary" type="button" :disabled="selectedDetailKeys.length !== 1" @click="openDetailForm('copy', focusedDetails.find((row) => detailKey(row) === selectedDetailKeys[0]))">複製</button><button class="eap-button danger" type="button" :disabled="!selectedDetailKeys.length" @click="deleteSelectedDetails">刪除所選</button></div>
        </div>
        <div class="eap-table-wrap">
          <table>
            <thead><tr><th class="eap-check-col"></th><th>Serial</th><th>CheckAPIName</th><th>CheckPhase</th><th>ExecuteType</th><th>Timeout</th></tr></thead>
            <tbody>
              <tr v-for="row in focusedDetails" :key="detailKey(row)" :class="{ selected: selectedDetailKeys.includes(detailKey(row)) }">
                <td><input type="checkbox" :checked="selectedDetailKeys.includes(detailKey(row))" :aria-label="'選取 API ' + row.checkApiSerial" @change="toggleDetailSelection(detailKey(row), $event)" /></td>
                <td>{{ row.checkApiSerial }}</td><td class="eap-key">{{ row.checkApiName }}</td><td>{{ row.checkPhase === 0 ? '進站前' : '進站後／出站前' }}</td><td>{{ row.lotExecuteType }}</td><td>{{ row.timeOutLimit }} 分</td>
              </tr>
              <tr v-if="!focusedDetails.length"><td colspan="6" class="eap-empty">此規則尚未設定 API 明細。</td></tr>
            </tbody>
          </table>
        </div>
        <p class="eap-help">API 序號升冪；每筆以 CheckRequestNo + CheckAPISerial + CheckPhase 識別。</p>
      </section>
    </div>

    <section class="eap-card eap-audit">
      <div class="eap-section-heading compact"><div><h2>本機操作紀錄</h2><p>僅為 DEV 假資料，不是 MES 稽核紀錄。</p></div></div>
      <ol><li v-for="(entry, index) in audit.slice(0, 8)" :key="index">{{ entry }}</li></ol>
    </section>

    <div v-if="ruleModalOpen" class="eap-modal-backdrop" @click.self="ruleModalOpen = false">
      <section class="eap-modal" role="dialog" aria-modal="true" :aria-label="ruleFormMode === 'edit' ? '修改查核規則' : '新增查核規則'">
        <div class="eap-modal-heading"><div><h2>{{ ruleFormMode === 'edit' ? '修改查核規則' : ruleFormMode === 'copy' ? '複製查核規則' : '新增查核規則' }}</h2><p>主檔僅包含規則編號與說明。</p></div><button class="eap-icon-button" type="button" aria-label="關閉" @click="ruleModalOpen = false">×</button></div>
        <label>CheckRequestNo<input v-model="ruleForm.checkRequestNo" maxlength="50" :disabled="ruleFormMode === 'edit'" @blur="ruleForm.checkRequestNo = ruleForm.checkRequestNo.toUpperCase()" /></label>
        <label>Description<textarea v-model="ruleForm.description" rows="3" /></label>
        <p v-if="ruleFormMode === 'edit'" class="eap-help">修改時規則編號唯讀；變更採主檔 DataStamp 比對。</p>
        <p v-if="ruleFormError" class="eap-error">{{ ruleFormError }}</p>
        <div class="eap-modal-actions"><button class="eap-button secondary" type="button" @click="ruleModalOpen = false">取消</button><button class="eap-button secondary" type="button" @click="saveRule(true)">Apply{{ ruleApplyMode ? '（可繼續）' : '' }}</button><button class="eap-button primary" type="button" @click="saveRule(false)">Confirm</button></div>
      </section>
    </div>

    <div v-if="detailModalOpen" class="eap-modal-backdrop" @click.self="detailModalOpen = false">
      <section class="eap-modal" role="dialog" aria-modal="true" aria-label="查核 API 明細">
        <div class="eap-modal-heading"><div><h2>{{ detailFormMode === 'edit' ? '修改查核明細' : detailFormMode === 'copy' ? '複製查核明細' : '新增查核明細' }}</h2><p>規則：{{ focusedRuleNo }}</p></div><button class="eap-icon-button" type="button" aria-label="關閉" @click="detailModalOpen = false">×</button></div>
        <div class="eap-form-grid">
          <label>CheckAPISerial<input v-model="detailForm.checkApiSerial" inputmode="numeric" maxlength="2" :disabled="detailFormMode === 'edit'" /></label>
          <label>CheckAPIName<input v-model="detailForm.checkApiName" /></label>
          <label>CheckPhase<select v-model="detailForm.checkPhase" :disabled="detailFormMode === 'edit'"><option value="0">0 · 進站前</option><option value="1">1 · 進站後、出站前</option></select></label>
          <label>LotExecuteType<select v-model="detailForm.lotExecuteType"><option value="Lot">Lot</option><option value="Component">Component</option><option value="Bin">Bin</option></select></label>
          <label>TimeOutLimit（分鐘）<input v-model="detailForm.timeOutLimit" inputmode="numeric" maxlength="2" /></label>
        </div>
        <p v-if="detailFormMode === 'edit'" class="eap-help">修改時 API 序號與階段唯讀；組合鍵為規則編號、序號、階段。</p>
        <p v-if="detailFormError" class="eap-error">{{ detailFormError }}</p>
        <div class="eap-modal-actions"><button class="eap-button secondary" type="button" @click="detailModalOpen = false">取消</button><button class="eap-button secondary" type="button" @click="saveDetail(true)">Apply{{ detailApplyMode ? '（可繼續）' : '' }}</button><button class="eap-button primary" type="button" @click="saveDetail(false)">Confirm</button></div>
      </section>
    </div>

    <div v-if="equipmentModalOpen" class="eap-modal-backdrop" @click.self="equipmentModalOpen = false">
      <section class="eap-modal eap-equipment-modal" role="dialog" aria-modal="true" aria-label="加入適用設備">
        <div class="eap-modal-heading"><div><h2>加入適用設備</h2><p>規則：{{ focusedRuleNo }}</p></div><button class="eap-icon-button" type="button" aria-label="關閉" @click="equipmentModalOpen = false">×</button></div>
        <div class="eap-equipment-search">
          <label>EquipmentType<input v-model="equipmentSearch.equipmentType" list="eap-equipment-types" placeholder="輸入類別，或用 * 表示全部" /><datalist id="eap-equipment-types"><option v-for="item in equipmentTypeOptions" :key="item" :value="item" /></datalist></label>
          <label>EquipmentNo<input v-model="equipmentSearch.equipmentNo" placeholder="設備編號包含文字" /></label>
          <span class="eap-result-count">{{ candidateEquipment.length }} 筆候選</span>
        </div>
        <p class="eap-help">輸入設備類別並查詢會附上該類的 * 規則；輸入 * 可選全設備規則。已被任一規則指定的具體設備不再列為候選，沿用舊畫面的本機排除方式。</p>
        <div class="eap-table-wrap eap-candidate-table">
          <table><thead><tr><th class="eap-check-col"></th><th>EquipmentNo</th><th>EquipmentName</th><th>EquipmentType</th><th>EquipmentClass</th></tr></thead>
            <tbody><tr v-for="row in candidateEquipment" :key="row.equipmentType + '|' + row.equipmentNo"><td><input v-model="selectedCandidateNos" type="checkbox" :value="row.equipmentNo" :aria-label="'選取 ' + row.equipmentNo" /></td><td class="eap-key">{{ row.equipmentNo }}</td><td>{{ row.equipmentName }}</td><td>{{ row.equipmentType }}</td><td>{{ row.equipmentClass }}</td></tr><tr v-if="!candidateEquipment.length"><td colspan="5" class="eap-empty">沒有符合的合成設備或星號規則。</td></tr></tbody>
          </table>
        </div>
        <p class="eap-inline-notice">{{ equipmentNotice }}</p>
        <div class="eap-modal-actions"><button class="eap-button secondary" type="button" @click="equipmentModalOpen = false">取消</button><button class="eap-button primary" type="button" :disabled="!selectedCandidateNos.length" @click="addSelectedEquipment">加入所選</button></div>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </main>
</template>

<style scoped>
.eap-page{height:100%;min-height:0;overflow:auto;padding:24px clamp(16px,2.2vw,34px) 36px;background:#f3f6fa;color:#172b43;font-family:Inter,"Segoe UI",sans-serif}.eap-header,.eap-section-heading,.eap-header-actions,.eap-toolbar,.eap-modal-heading,.eap-modal-actions{display:flex;align-items:center;justify-content:space-between;gap:12px}.eap-header{margin:0 auto 18px;max-width:1540px}.eap-eyebrow{font-size:11px;font-weight:800;letter-spacing:.13em;color:#5b6e84}.eap-header h1{margin:6px 0;font-size:25px}.eap-header p,.eap-section-heading p,.eap-modal-heading p{margin:0;color:#61738a;font-size:13px}.eap-dev-badge{padding:7px 10px;border:1px solid #c8d8ef;border-radius:999px;background:#edf5ff;color:#245b9a;font-size:12px;font-weight:800;white-space:nowrap}.eap-card{max-width:1540px;margin:0 auto 16px;padding:17px 18px;border:1px solid #dce4ed;border-radius:12px;background:#fff;box-shadow:0 2px 8px #17375e0a}.eap-notice{max-width:1540px;margin:0 auto 14px;display:flex;gap:10px;align-items:flex-start;padding:11px 14px;border:1px solid #d9e5f4;border-radius:9px;background:#eef5fd;color:#3d5878;font-size:13px}.eap-notice strong{color:#245b9a;white-space:nowrap}.eap-search{display:flex;align-items:end;gap:12px;flex-wrap:wrap}.eap-search label,.eap-modal label,.eap-equipment-search label{display:flex;flex-direction:column;gap:6px;color:#52667d;font-size:12px;font-weight:700}.eap-search label{min-width:175px;flex:1}.eap-search input,.eap-modal input,.eap-modal textarea,.eap-modal select,.eap-equipment-search input{min-height:36px;padding:7px 9px;border:1px solid #ccd7e3;border-radius:6px;background:#fff;color:#20374f;font:inherit}.eap-search input:focus,.eap-modal input:focus,.eap-modal textarea:focus,.eap-modal select:focus,.eap-equipment-search input:focus{outline:2px solid #96bce9;outline-offset:1px}.eap-result-count{margin:0 3px 9px;color:#667b92;font-size:12px;white-space:nowrap}.eap-button{min-height:34px;padding:7px 12px;border:1px solid transparent;border-radius:6px;font-size:12px;font-weight:750;cursor:pointer;white-space:nowrap}.eap-button:disabled{opacity:.45;cursor:not-allowed}.eap-button.primary{background:#215da5;color:#fff}.eap-button.secondary{border-color:#cdd8e4;background:#fff;color:#334c66}.eap-button.danger{border-color:#e1c2c0;background:#fff8f7;color:#a53c35}.eap-section-heading{margin-bottom:13px}.eap-section-heading h2,.eap-modal h2{margin:0 0 4px;font-size:16px}.eap-section-heading.compact{align-items:flex-start}.eap-toolbar{justify-content:flex-end;flex-wrap:wrap}.eap-table-wrap{width:100%;overflow:auto;border:1px solid #e1e7ee;border-radius:8px}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{padding:9px 10px;border-bottom:1px solid #e8edf2;text-align:left}th{background:#f5f8fb;color:#52677e;font-size:11px;font-weight:800}tbody tr{cursor:pointer}tbody tr:hover{background:#f6faff}tbody tr.selected{background:#edf5ff}.eap-check-col{width:34px}input[type=checkbox]{width:15px;height:15px;accent-color:#2767ae;vertical-align:middle}.eap-key{font-weight:700;color:#244c78}td small{display:block;margin-top:3px;color:#718198;font-size:10px}.eap-empty{text-align:center;color:#77879a;padding:24px}.eap-detail-grid{max-width:1540px;margin:0 auto;display:grid;grid-template-columns:minmax(0,1fr) minmax(0,1.15fr);gap:16px}.eap-detail-grid .eap-card{width:100%;min-width:0}.eap-help{margin:10px 0 0;color:#74849a;font-size:11px;line-height:1.6}.eap-audit ol{display:grid;gap:6px;margin:0;padding-left:20px;color:#5d7187;font-size:11px}.eap-modal-backdrop{position:fixed;z-index:1000;inset:0;display:grid;place-items:center;padding:20px;background:#15283f88}.eap-modal{width:min(560px,100%);max-height:min(90vh,760px);overflow:auto;padding:22px;border:1px solid #d4dfea;border-radius:12px;background:#fff;box-shadow:0 22px 70px #10243b44}.eap-modal-heading{margin-bottom:18px}.eap-icon-button{width:32px;height:32px;border:0;border-radius:50%;background:#eff3f7;color:#52667e;font-size:22px;cursor:pointer}.eap-modal>label{margin:0 0 14px}.eap-form-grid{display:grid;grid-template-columns:1fr 1fr;gap:13px}.eap-modal-actions{justify-content:flex-end;margin-top:20px;padding-top:14px;border-top:1px solid #e7edf3}.eap-error{margin:12px 0 0;color:#ac352f;font-size:12px}.eap-equipment-modal{width:min(800px,100%)}.eap-equipment-search{display:flex;align-items:end;gap:12px;flex-wrap:wrap}.eap-equipment-search label{min-width:210px;flex:1}.eap-equipment-search .eap-result-count{margin-bottom:10px}.eap-candidate-table{max-height:38vh;margin-top:12px}.eap-inline-notice{min-height:18px;margin:10px 0 0;color:#3f638c;font-size:12px}@media(max-width:1050px){.eap-detail-grid{grid-template-columns:1fr}.eap-section-heading.compact{flex-direction:column}.eap-toolbar{justify-content:flex-start}}@media(max-width:620px){.eap-page{padding:16px 11px 28px}.eap-header{align-items:flex-start}.eap-header h1{font-size:21px}.eap-header-actions{align-items:flex-end;flex-direction:column}.eap-card{padding:13px}.eap-section-heading{align-items:flex-start;flex-direction:column}.eap-toolbar{justify-content:flex-start}.eap-form-grid{grid-template-columns:1fr}.eap-modal{padding:17px}.eap-search label{min-width:100%}}
</style>
