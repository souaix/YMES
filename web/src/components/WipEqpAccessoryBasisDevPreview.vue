<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'

const emit = defineEmits<{ close: [] }>()

type BasisStatus = '0' | '2' | '99'
type DialogMode = 'add' | 'edit' | null
type ConfirmAction = 'close' | 'cancel' | null

interface AccessoryDetail {
  lineId: string
  equipmentNo: string
  accessoryNo: string
  accessoryType: string
  accessoryCategory: string
  accessoryVersion: string
  qty: number
  state: string
}

interface AccessoryLog {
  serialNo: string
  accessoryNo: string
  accessoryVersion: string
  accessoryState: string
  userNo: string
  startTime: string
  endTime: string
  description: string
}

interface AccessoryBasis {
  accApplySerialNo: string
  status: BasisStatus
  eqpSetUpListNo: string
  runCardNo2: string
  lotNo: string
  equipmentNo: string
  mainEquipmentNo: string
  creator: string
  createDate: string
  closeDate: string
  details: AccessoryDetail[]
  logs: AccessoryLog[]
}

interface BasisForm {
  eqpSetUpListNo: string
  runCardNo2: string
  lotNo: string
  equipmentNo: string
  mainEquipmentNo: string
  details: AccessoryDetail[]
}

const storageKey = 'ymes.wip.eqp-accessory-basis.wpi05.v1'
const currentUser = 'DEVUSER'
const rows = ref<AccessoryBasis[]>([])
const selectedSerialNo = ref('')
const filters = ref({ serialNo: '', equipmentNo: '', mainEquipmentNo: '', setupNo: '', lotNo: '', status: '', createFrom: '', createTo: '', closeFrom: '', closeTo: '' })
const activeFilters = ref({ ...filters.value })
const searchMessage = ref('')
const dialogMode = ref<DialogMode>(null)
const confirmAction = ref<ConfirmAction>(null)
const form = ref<BasisForm>(emptyForm())
const editingSerialNo = ref('')
const closeDescription = ref('設備配件設置完成')
const activeTab = ref<'details' | 'logs'>('details')

function emptyForm(): BasisForm {
  return { eqpSetUpListNo: '', runCardNo2: '', lotNo: '', equipmentNo: '', mainEquipmentNo: '', details: [] }
}

function demoRows(): AccessoryBasis[] {
  return [
    {
      accApplySerialNo: 'DEV-ACC-20261201-001', status: '0', eqpSetUpListNo: 'DEV-SETUP-001', runCardNo2: 'DEV-RUNCARD-1001', lotNo: 'DEV-LOT-1001',
      equipmentNo: 'DEV-EQP-01', mainEquipmentNo: 'DEV-MAIN-01', creator: 'U-DEV', createDate: '2026-12-01T09:15', closeDate: '',
      details: [
        { lineId: '1', equipmentNo: 'DEV-EQP-01', accessoryNo: 'DEV-ACC-01', accessoryType: 'CHUCK', accessoryCategory: 'DEV-CATEGORY-01', accessoryVersion: 'A', qty: 1, state: '未結案' },
        { lineId: '2', equipmentNo: 'DEV-EQP-01', accessoryNo: 'DEV-ACC-02', accessoryType: 'FILTER', accessoryCategory: 'DEV-CATEGORY-02', accessoryVersion: 'B', qty: 2, state: '未結案' },
      ], logs: [],
    },
    {
      accApplySerialNo: 'DEV-ACC-20261128-002', status: '2', eqpSetUpListNo: 'DEV-SETUP-002', runCardNo2: 'DEV-RUNCARD-1002', lotNo: 'DEV-LOT-1002',
      equipmentNo: 'DEV-EQP-02', mainEquipmentNo: 'DEV-MAIN-02', creator: 'U-DEV', createDate: '2026-11-28T10:20', closeDate: '2026-11-28T13:40',
      details: [{ lineId: '1', equipmentNo: 'DEV-EQP-02', accessoryNo: 'DEV-ACC-03', accessoryType: 'NOZZLE', accessoryCategory: 'DEV-CATEGORY-03', accessoryVersion: 'A', qty: 1, state: '已設置' }],
      logs: [{ serialNo: 'DEV-LOG-001', accessoryNo: 'DEV-ACC-03', accessoryVersion: 'A', accessoryState: '使用中', userNo: 'U-DEV', startTime: '2026-11-28T13:40', endTime: '', description: 'DEV 假資料：設備配件設置完成' }],
    },
    {
      accApplySerialNo: 'DEV-ACC-20261125-003', status: '99', eqpSetUpListNo: 'DEV-SETUP-003', runCardNo2: 'DEV-RUNCARD-1003', lotNo: 'DEV-LOT-1003',
      equipmentNo: 'DEV-EQP-03', mainEquipmentNo: 'DEV-MAIN-03', creator: 'U-DEV', createDate: '2026-11-25T08:05', closeDate: '',
      details: [{ lineId: '1', equipmentNo: 'DEV-EQP-03', accessoryNo: 'DEV-ACC-04', accessoryType: 'SENSOR', accessoryCategory: 'DEV-CATEGORY-04', accessoryVersion: 'C', qty: 1, state: '未設置' }], logs: [],
    },
  ]
}

const selectedRow = computed(() => rows.value.find(row => row.accApplySerialNo === selectedSerialNo.value) ?? null)
const visibleRows = computed(() => rows.value.filter(row => {
  const f = activeFilters.value
  const includes = (actual: string, expected: string) => !expected.trim() || actual.toLowerCase().includes(expected.trim().toLowerCase())
  const inRange = (actual: string, from: string, to: string) => (!from || actual.slice(0, 10) >= from) && (!to || actual.slice(0, 10) <= to)
  return includes(row.accApplySerialNo, f.serialNo) && includes(row.equipmentNo, f.equipmentNo) && includes(row.mainEquipmentNo, f.mainEquipmentNo) && includes(row.eqpSetUpListNo, f.setupNo)
    && (!f.lotNo || includes(row.lotNo, f.lotNo) || includes(row.runCardNo2, f.lotNo)) && (!f.status || row.status === f.status)
    && inRange(row.createDate, f.createFrom, f.createTo) && inRange(row.closeDate, f.closeFrom, f.closeTo)
}))
const canEdit = computed(() => selectedRow.value?.status === '0')
const canClose = computed(() => selectedRow.value?.status === '0' && (selectedRow.value?.details.length ?? 0) > 0)
const canCancel = computed(() => selectedRow.value?.status === '0')

onMounted(() => {
  try {
    const stored = localStorage.getItem(storageKey)
    const parsed = stored ? JSON.parse(stored) as AccessoryBasis[] : demoRows()
    rows.value = Array.isArray(parsed) ? parsed : demoRows()
  } catch {
    rows.value = demoRows()
  }
  selectedSerialNo.value = rows.value[0]?.accApplySerialNo ?? ''
})

watch(rows, value => {
  try { localStorage.setItem(storageKey, JSON.stringify(value)) } catch { /* DEV preview can continue without storage. */ }
}, { deep: true })

function runQuery() {
  if (filters.value.createFrom && filters.value.createTo && filters.value.createFrom > filters.value.createTo) {
    searchMessage.value = '建立日期起日不可晚於迄日。'
    return
  }
  if (filters.value.closeFrom && filters.value.closeTo && filters.value.closeFrom > filters.value.closeTo) {
    searchMessage.value = '結案日期起日不可晚於迄日。'
    return
  }
  activeFilters.value = { ...filters.value }
  searchMessage.value = `查詢完成，共 ${visibleRows.value.length} 筆 DEV 假資料。`
  if (!visibleRows.value.some(row => row.accApplySerialNo === selectedSerialNo.value)) selectedSerialNo.value = visibleRows.value[0]?.accApplySerialNo ?? ''
}

function resetQuery() {
  filters.value = { serialNo: '', equipmentNo: '', mainEquipmentNo: '', setupNo: '', lotNo: '', status: '', createFrom: '', createTo: '', closeFrom: '', closeTo: '' }
  activeFilters.value = { ...filters.value }
  searchMessage.value = ''
  selectedSerialNo.value = rows.value[0]?.accApplySerialNo ?? ''
}

function startAdd() {
  dialogMode.value = 'add'
  editingSerialNo.value = ''
  form.value = emptyForm()
}

function startEdit() {
  if (!selectedRow.value || !canEdit.value) return
  const row = selectedRow.value
  dialogMode.value = 'edit'
  editingSerialNo.value = row.accApplySerialNo
  form.value = {
    eqpSetUpListNo: row.eqpSetUpListNo, runCardNo2: row.runCardNo2, lotNo: row.lotNo,
    equipmentNo: row.equipmentNo, mainEquipmentNo: row.mainEquipmentNo, details: row.details.map(detail => ({ ...detail })),
  }
}

function addDetail() {
  const nextId = String(Math.max(0, ...form.value.details.map(detail => Number(detail.lineId) || 0)) + 1)
  form.value.details.push({ lineId: nextId, equipmentNo: form.value.equipmentNo, accessoryNo: '', accessoryType: '', accessoryCategory: '', accessoryVersion: '', qty: 1, state: '未結案' })
}

function removeDetail(lineId: string) {
  form.value.details = form.value.details.filter(detail => detail.lineId !== lineId)
}

function saveForm() {
  if (!form.value.equipmentNo.trim() || !form.value.eqpSetUpListNo.trim() || !form.value.details.length) return
  if (form.value.details.some(detail => !detail.accessoryNo.trim() || !detail.accessoryType.trim() || detail.qty < 1)) return
  if (dialogMode.value === 'add') {
    const today = new Date().toISOString().slice(0, 10).replaceAll('-', '')
    const serialNo = `DEV-ACC-${today}-${String(rows.value.length + 1).padStart(3, '0')}`
    const newRow: AccessoryBasis = {
      ...form.value, accApplySerialNo: serialNo, status: '0', creator: currentUser,
      createDate: new Date().toISOString().slice(0, 16), closeDate: '', logs: [],
      details: form.value.details.map(detail => ({ ...detail, equipmentNo: detail.equipmentNo || form.value.equipmentNo, state: '未結案' })),
    }
    rows.value = [newRow, ...rows.value]
    selectedSerialNo.value = serialNo
  } else if (dialogMode.value === 'edit') {
    rows.value = rows.value.map(row => row.accApplySerialNo === editingSerialNo.value
      ? { ...row, ...form.value, details: form.value.details.map(detail => ({ ...detail, equipmentNo: detail.equipmentNo || form.value.equipmentNo })) }
      : row)
  }
  dialogMode.value = null
  searchMessage.value = '已在 DEV 假資料中儲存。正式 API 尚未串接。'
}

function runConfirmedAction() {
  if (!selectedRow.value) return
  const now = new Date().toISOString().slice(0, 16)
  if (confirmAction.value === 'cancel' && canCancel.value) {
    selectedRow.value.status = '99'
    searchMessage.value = '已模擬 CancelAcc：領用單狀態設為 99，設備設置單回復為可處理狀態。'
  } else if (confirmAction.value === 'close' && canClose.value) {
    selectedRow.value.status = '2'
    selectedRow.value.closeDate = now
    selectedRow.value.details = selectedRow.value.details.map(detail => ({ ...detail, state: '已依控制設定更新' }))
    selectedRow.value.logs = [
      ...selectedRow.value.details.map((detail, index) => ({
        serialNo: `DEV-LOG-${Date.now()}-${index + 1}`, accessoryNo: detail.accessoryNo, accessoryVersion: detail.accessoryVersion,
        accessoryState: '已依控制設定更新', userNo: currentUser, startTime: now, endTime: '', description: closeDescription.value || '設備配件設置完成',
      })),
      ...selectedRow.value.logs,
    ]
    searchMessage.value = '已模擬 UpdEQPACCState：配件依狀態控制設定更新、寫入假歷程，領用單狀態設為 2。'
  }
  confirmAction.value = null
}

function statusLabel(status: BasisStatus) {
  return status === '0' ? '未結案' : status === '2' ? '已結案' : '已取消'
}

function formatDate(value: string) {
  return value ? value.replace('T', ' ') : '—'
}
</script>

<template>
  <main class="wpi05-page">
    <header class="page-header">
      <div><p class="eyebrow">WIP / WPI05 · DEV MOCK</p><h1>配件領用單維護作業</h1><p class="subtitle">依本機 WinForms／Service／Core DLL 中繼資料還原操作；所有資料僅存在瀏覽器 localStorage。</p></div>
      <button class="secondary-button" type="button" @click="emit('close')">返回</button>
    </header>

    <section class="notice"><strong>DEV 假資料</strong><span>查詢、編輯、設置結案與取消均為前端模擬，不會呼叫 MES 或正式 API。表單／Service／Core 原始碼尚缺；反編譯證據與簡化項目見模組規格。</span></section>

    <section class="panel filter-panel">
      <div class="panel-title"><h2>查詢條件</h2><span>依 WinForms 查詢欄位整理</span></div>
      <div class="filter-grid">
        <label>領用單號<input v-model.trim="filters.serialNo" placeholder="AccApplySerialNo"></label>
        <label>設備編號<input v-model.trim="filters.equipmentNo" placeholder="EquipmentNo"></label>
        <label>主設備編號<input v-model.trim="filters.mainEquipmentNo" placeholder="MainEQPNo"></label>
        <label>設備設置單號<input v-model.trim="filters.setupNo" placeholder="EQPSetUpNo"></label>
        <label>生產批／RunCard<input v-model.trim="filters.lotNo" placeholder="LotNo / RunCardNo2"></label>
        <label>狀態<select v-model="filters.status"><option value="">全部</option><option value="0">0 未結案</option><option value="2">2 已結案</option><option value="99">99 已取消</option></select></label>
        <label>建立日期起<input v-model="filters.createFrom" type="date"></label>
        <label>建立日期迄<input v-model="filters.createTo" type="date"></label>
        <label>結案日期起<input v-model="filters.closeFrom" type="date"></label>
        <label>結案日期迄<input v-model="filters.closeTo" type="date"></label>
      </div>
      <div class="actions"><span class="feedback" aria-live="polite">{{ searchMessage }}</span><div><button class="secondary-button" type="button" @click="resetQuery">清除</button><button class="primary-button" type="button" @click="runQuery">查詢</button></div></div>
    </section>

    <section class="panel basis-panel">
      <div class="panel-title"><div><h2>配件領用單</h2><span>{{ visibleRows.length }} 筆 DEV 假資料</span></div><div class="actions compact"><button class="secondary-button" type="button" @click="startAdd">新增</button><button class="secondary-button" type="button" :disabled="!canEdit" @click="startEdit">修改</button><button class="secondary-button" type="button" :disabled="!canClose" @click="confirmAction = 'close'">設置結案</button><button class="danger-button" type="button" :disabled="!canCancel" @click="confirmAction = 'cancel'">取消</button></div></div>
      <div class="table-scroll"><table><thead><tr><th>領用單號</th><th>狀態</th><th>設置單號</th><th>生產批</th><th>設備編號</th><th>主設備</th><th>建立人員</th><th>建立時間</th><th>結案時間</th></tr></thead><tbody>
        <tr v-for="row in visibleRows" :key="row.accApplySerialNo" :class="{ selected: row.accApplySerialNo === selectedSerialNo }" @click="selectedSerialNo = row.accApplySerialNo"><td class="mono">{{ row.accApplySerialNo }}</td><td><span class="status" :class="`status-${row.status}`">{{ statusLabel(row.status) }}</span></td><td>{{ row.eqpSetUpListNo }}</td><td>{{ row.lotNo || row.runCardNo2 }}</td><td>{{ row.equipmentNo }}</td><td>{{ row.mainEquipmentNo || '—' }}</td><td>{{ row.creator }}</td><td>{{ formatDate(row.createDate) }}</td><td>{{ formatDate(row.closeDate) }}</td></tr>
        <tr v-if="!visibleRows.length"><td class="empty" colspan="9">沒有符合條件的 DEV 假資料。</td></tr>
      </tbody></table></div>
    </section>

    <section v-if="selectedRow" class="panel detail-panel">
      <div class="panel-title"><div><h2>領用單明細</h2><span>{{ selectedRow.accApplySerialNo }} · {{ selectedRow.details.length }} 項</span></div><div class="tabs"><button type="button" :class="{ active: activeTab === 'details' }" @click="activeTab = 'details'">配件明細</button><button type="button" :class="{ active: activeTab === 'logs' }" @click="activeTab = 'logs'">配件狀態歷程</button></div></div>
      <div v-if="activeTab === 'details'" class="table-scroll"><table><thead><tr><th>設備編號</th><th>配件類別</th><th>配件分類</th><th>配件編號</th><th>版本</th><th>數量</th><th>狀態</th></tr></thead><tbody><tr v-for="detail in selectedRow.details" :key="detail.lineId"><td>{{ detail.equipmentNo }}</td><td>{{ detail.accessoryType }}</td><td>{{ detail.accessoryCategory }}</td><td class="mono">{{ detail.accessoryNo }}</td><td>{{ detail.accessoryVersion || '—' }}</td><td>{{ detail.qty }}</td><td>{{ detail.state }}</td></tr><tr v-if="!selectedRow.details.length"><td class="empty" colspan="7">尚無配件明細。</td></tr></tbody></table></div>
      <div v-else class="table-scroll"><table><thead><tr><th>歷程序號</th><th>配件編號</th><th>版本</th><th>狀態</th><th>人員</th><th>開始時間</th><th>結束時間</th><th>說明</th></tr></thead><tbody><tr v-for="log in selectedRow.logs" :key="log.serialNo"><td class="mono">{{ log.serialNo }}</td><td>{{ log.accessoryNo }}</td><td>{{ log.accessoryVersion }}</td><td>{{ log.accessoryState }}</td><td>{{ log.userNo }}</td><td>{{ formatDate(log.startTime) }}</td><td>{{ formatDate(log.endTime) }}</td><td>{{ log.description }}</td></tr><tr v-if="!selectedRow.logs.length"><td class="empty" colspan="8">尚無配件狀態歷程。</td></tr></tbody></table></div>
    </section>

    <div v-if="dialogMode" class="modal-backdrop" @click.self="dialogMode = null"><section class="modal"><div class="modal-heading"><div><p class="eyebrow">{{ dialogMode === 'add' ? 'ADD' : 'EDIT' }} · DEV MOCK</p><h2>{{ dialogMode === 'add' ? '新增配件領用單' : '修改配件領用單' }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="dialogMode = null">×</button></div>
      <div class="form-grid"><label>設備設置單號<input v-model.trim="form.eqpSetUpListNo" placeholder="例如 DEV-SETUP-004"></label><label>設備編號<input v-model.trim="form.equipmentNo" placeholder="EquipmentNo"></label><label>主設備編號<input v-model.trim="form.mainEquipmentNo" placeholder="選填"></label><label>生產批號<input v-model.trim="form.lotNo" placeholder="LotNo"></label><label>RunCardNo2<input v-model.trim="form.runCardNo2" placeholder="RunCardNo2"></label></div>
      <div class="detail-editor-head"><h3>配件明細</h3><button class="secondary-button" type="button" @click="addDetail">新增配件</button></div>
      <div class="detail-editor"><div v-for="detail in form.details" :key="detail.lineId" class="detail-edit-row"><label>配件類別<input v-model.trim="detail.accessoryType" placeholder="AccessoryType"></label><label>配件分類<input v-model.trim="detail.accessoryCategory" placeholder="AccessoryCategory"></label><label>配件編號<input v-model.trim="detail.accessoryNo" placeholder="AccessoryNo"></label><label>版本<input v-model.trim="detail.accessoryVersion" placeholder="Version"></label><label>數量<input v-model.number="detail.qty" type="number" min="1"></label><button class="icon-button remove" type="button" aria-label="刪除配件" @click="removeDetail(detail.lineId)">×</button></div><p v-if="!form.details.length" class="hint">至少新增一筆配件明細。</p></div>
      <p class="hint">確認時以前端假資料模擬 `AddAccessoryDetail`；不會保存至 MES。</p><footer class="modal-footer"><button class="secondary-button" type="button" @click="dialogMode = null">取消</button><button class="primary-button" type="button" :disabled="!form.eqpSetUpListNo.trim() || !form.equipmentNo.trim() || !form.details.length" @click="saveForm">確認</button></footer>
    </section></div>

    <div v-if="confirmAction" class="modal-backdrop" @click.self="confirmAction = null"><section class="confirm-modal"><p class="eyebrow">{{ confirmAction === 'close' ? 'CLOSE SETUP' : 'CANCEL' }} · DEV MOCK</p><h2>{{ confirmAction === 'close' ? '確認設置結案？' : '確認取消領用單？' }}</h2><p v-if="confirmAction === 'close'">此模擬會依狀態控制設定更新配件、加入假歷程並將領用單狀態設為 2。</p><p v-else>此模擬會呼叫舊流程的 CancelAcc 概念：狀態設為 99，設備設置單回復可處理。</p><label v-if="confirmAction === 'close'">歷程說明<input v-model.trim="closeDescription"></label><footer class="modal-footer"><button class="secondary-button" type="button" @click="confirmAction = null">返回</button><button class="danger-button" type="button" @click="runConfirmedAction">確認{{ confirmAction === 'close' ? '結案' : '取消' }}</button></footer></section></div>
  </main>
</template>

<style scoped>
.wpi05-page { min-height: 100%; padding: 24px; color: #1e293b; background: #f4f7fb; }
.page-header, .panel-title, .actions, .modal-heading, .detail-editor-head, .modal-footer { display: flex; align-items: center; justify-content: space-between; gap: 14px; }
.page-header { margin: 0 auto 18px; max-width: 1440px; }
.page-header h1 { margin: 2px 0 6px; font-size: 26px; }
.subtitle, .panel-title span, .hint { color: #64748b; font-size: 13px; }
.eyebrow { margin: 0; color: #0f766e; font-size: 11px; font-weight: 800; letter-spacing: .12em; }
.notice { display: flex; gap: 12px; max-width: 1440px; margin: 0 auto 16px; padding: 12px 14px; color: #7c2d12; background: #fff7ed; border: 1px solid #fed7aa; border-radius: 10px; font-size: 13px; line-height: 1.5; }
.notice strong { white-space: nowrap; }
.panel { max-width: 1440px; margin: 0 auto 16px; padding: 16px; background: #fff; border: 1px solid #dbe3ee; border-radius: 12px; box-shadow: 0 2px 8px #0f172a0a; }
.panel-title { margin-bottom: 14px; }
.panel-title h2, .modal h2, .confirm-modal h2 { margin: 0 0 4px; font-size: 17px; }
.filter-grid { display: grid; grid-template-columns: repeat(5, minmax(130px, 1fr)); gap: 12px; }
label { display: grid; gap: 5px; color: #475569; font-size: 12px; font-weight: 650; }
input, select { width: 100%; min-height: 36px; padding: 7px 9px; color: #1e293b; background: #fff; border: 1px solid #cbd5e1; border-radius: 7px; font: inherit; font-weight: 400; }
button { min-height: 34px; padding: 7px 12px; border-radius: 7px; font: inherit; font-size: 13px; font-weight: 700; cursor: pointer; }
button:disabled { cursor: not-allowed; opacity: .42; }
.primary-button { color: #fff; background: #0f766e; border: 1px solid #0f766e; }
.secondary-button { color: #334155; background: #fff; border: 1px solid #cbd5e1; }
.danger-button { color: #b91c1c; background: #fff; border: 1px solid #fecaca; }
.actions { margin-top: 14px; }
.actions > div { display: flex; gap: 8px; }
.actions.compact { margin: 0; }
.feedback { min-height: 18px; color: #0f766e; font-size: 12px; }
.table-scroll { overflow: auto; max-height: 380px; border: 1px solid #e2e8f0; border-radius: 8px; }
table { width: 100%; border-collapse: collapse; white-space: nowrap; font-size: 12px; }
th { position: sticky; top: 0; z-index: 1; color: #475569; background: #f8fafc; text-align: left; }
th, td { padding: 9px 10px; border-bottom: 1px solid #e2e8f0; }
tbody tr { cursor: pointer; }
tbody tr:hover, tbody tr.selected { background: #ecfdf5; }
.mono { font-family: ui-monospace, SFMono-Regular, Menlo, monospace; }
.status { display: inline-block; padding: 3px 8px; border-radius: 999px; font-weight: 700; }
.status-0 { color: #92400e; background: #fef3c7; }
.status-2 { color: #166534; background: #dcfce7; }
.status-99 { color: #64748b; background: #e2e8f0; }
.empty { padding: 25px; color: #64748b; text-align: center; }
.tabs { display: flex; gap: 6px; }
.tabs button { color: #64748b; background: #fff; border: 1px solid #cbd5e1; }
.tabs button.active { color: #0f766e; background: #f0fdfa; border-color: #5eead4; }
.modal-backdrop { position: fixed; inset: 0; z-index: 1000; display: grid; place-items: center; padding: 20px; background: #0f172a80; }
.modal, .confirm-modal { width: min(900px, 100%); max-height: 92vh; overflow: auto; padding: 20px; background: #fff; border-radius: 14px; box-shadow: 0 20px 60px #0f172a40; }
.confirm-modal { width: min(500px, 100%); }
.modal-heading { margin-bottom: 16px; }
.icon-button { width: 34px; min-width: 34px; padding: 0; color: #64748b; background: #fff; border: 1px solid #cbd5e1; font-size: 20px; }
.form-grid { display: grid; grid-template-columns: repeat(3, minmax(160px, 1fr)); gap: 12px; }
.detail-editor-head { margin: 20px 0 10px; }
.detail-editor-head h3 { margin: 0; font-size: 14px; }
.detail-editor { display: grid; gap: 8px; }
.detail-edit-row { display: grid; grid-template-columns: 1fr 1fr 1.4fr .7fr .5fr 36px; align-items: end; gap: 8px; padding: 10px; background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 8px; }
.icon-button.remove { color: #b91c1c; border-color: #fecaca; }
.hint { line-height: 1.5; }
.modal-footer { justify-content: flex-end; margin-top: 18px; }
.confirm-modal > p:not(.eyebrow) { color: #475569; font-size: 13px; line-height: 1.6; }
@media (max-width: 900px) { .filter-grid { grid-template-columns: repeat(3, minmax(120px, 1fr)); } .actions.compact { flex-wrap: wrap; justify-content: flex-start; } }
@media (max-width: 620px) { .wpi05-page { padding: 14px; } .page-header { align-items: flex-start; } .filter-grid, .form-grid { grid-template-columns: repeat(2, minmax(110px, 1fr)); } .detail-edit-row { grid-template-columns: 1fr 1fr; } .detail-edit-row button { grid-column: 2; justify-self: end; } .notice { display: block; } }
</style>
