<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type IssueState = -1 | 0 | 1 | 2
type TemplateRow = {
  templateNo: string
  startTime: string
  endTime: string
  exceptTime: number
  actualTime: number
  templateColor: number
  description: string
  creator: string
  createDate: string
  issueState: IssueState
  dataStamp: number
  reviser: string
  reviseDate: string
}
type EditMode = 'add' | 'edit' | 'copy'

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUser = computed(() => props.currentUserNo?.trim() || 'DEMO')

function colorArgb(hex: string) {
  return 0xff000000 | Number.parseInt(hex.slice(1), 16)
}
function colorHex(argb: number) {
  return '#' + (argb & 0xffffff).toString(16).padStart(6, '0').toUpperCase()
}
function timeMinutes(value: string) {
  if (!/^\d{2}:\d{2}$/.test(value)) return null
  const [hour, minute] = value.split(':').map(Number)
  if (hour > 23 || minute > 59) return null
  return hour * 60 + minute
}
function actualMinutes(start: string, end: string, except: number) {
  const startValue = timeMinutes(start)
  const endValue = timeMinutes(end)
  if (startValue === null || endValue === null || !Number.isFinite(except)) return null
  const span = endValue >= startValue ? endValue - startValue : 1440 - startValue + endValue
  return span - except
}
function vbInteger(value: number) {
  const lower = Math.floor(value)
  const fraction = value - lower
  if (fraction < 0.5) return lower
  if (fraction > 0.5) return lower + 1
  return lower % 2 === 0 ? lower : lower + 1
}
function nowText() {
  return new Date().toLocaleString('sv-SE')
}

const rows = ref<TemplateRow[]>([
  { templateNo: 'DAY-STD', startTime: '08:00', endTime: '17:00', exceptTime: 60, actualTime: 480, templateColor: colorArgb('#4688D7'), description: '一般日班', creator: 'U01001', createDate: '2026/11/18 09:20:00', issueState: 2, dataStamp: 4, reviser: 'U01002', reviseDate: '2026/11/25 16:45:00' },
  { templateNo: 'NIGHT-12H', startTime: '20:00', endTime: '08:00', exceptTime: 30, actualTime: 690, templateColor: colorArgb('#7759A8'), description: '跨午夜夜班', creator: 'U01002', createDate: '2026/11/19 11:10:00', issueState: 0, dataStamp: 1, reviser: '', reviseDate: '' },
  { templateNo: 'FLEX-01', startTime: '09:00', endTime: '18:00', exceptTime: 45, actualTime: 495, templateColor: colorArgb('#239A83'), description: '彈性工時', creator: 'U01003', createDate: '2026/11/17 08:30:00', issueState: 1, dataStamp: 2, reviser: 'U01004', reviseDate: '2026/11/27 13:12:00' },
  { templateNo: 'HALF-DAY', startTime: '08:00', endTime: '12:00', exceptTime: 15, actualTime: 225, templateColor: colorArgb('#D28C39'), description: '半日樣板', creator: 'U01004', createDate: '2026/10/03 14:00:00', issueState: -1, dataStamp: 5, reviser: 'U01004', reviseDate: '2026/11/21 17:30:00' },
])
const seedRows = rows.value.map((row) => ({ ...row }))
const stateTabs: { value: IssueState; label: string }[] = [
  { value: 0, label: '未凍結' }, { value: 1, label: '簽核中' }, { value: 2, label: '啟用' }, { value: -1, label: '停用' },
]
const selectedState = ref<IssueState>(0)
const searchTemplate = ref('')
const selectedKeys = ref<string[]>([])
const visibleRows = computed(() => rows.value
  .filter(row => row.issueState === selectedState.value)
  .filter(row => !searchTemplate.value.trim() || row.templateNo.toLowerCase().includes(searchTemplate.value.trim().toLowerCase()))
  .sort((a, b) => a.templateNo.localeCompare(b.templateNo)))
const selectedRows = computed(() => selectedKeys.value.map(key => rows.value.find(row => row.templateNo === key)).filter((row): row is TemplateRow => Boolean(row)))
const selectedSingle = computed(() => selectedRows.value.length === 1 ? selectedRows.value[0] : undefined)
const allVisibleSelected = computed(() => visibleRows.value.length > 0 && visibleRows.value.every(row => selectedKeys.value.includes(row.templateNo)))
const stateCounts = computed(() => Object.fromEntries(stateTabs.map(tab => [tab.value, rows.value.filter(row => row.issueState === tab.value).length])) as Record<IssueState, number>)

const formOpen = ref(false)
const editMode = ref<EditMode>('add')
const formTitle = computed(() => ({ add: '新增工作日曆樣板', edit: '編輯工作日曆樣板', copy: '複製工作日曆樣板' })[editMode.value])
const form = reactive({ templateNo: '', startTime: '00:00', endTime: '23:59', exceptTime: '0', templateColor: '#4688D7', description: '' })
const formError = ref('')
const calculatedActualTime = computed(() => {
  const value = Number(form.exceptTime)
  return form.exceptTime.trim() && Number.isFinite(value) ? actualMinutes(form.startTime, form.endTime, vbInteger(value)) : null
})
const approvalOpen = ref(false)
const approvalRows = ref<TemplateRow[]>([])
const deleteOpen = ref(false)
const message = ref('本頁只使用記憶體內的合成資料；不呼叫 API 或資料庫。')
const messageTone = ref<'info' | 'success' | 'error'>('info')

function setMessage(text: string, tone: 'info' | 'success' | 'error' = 'info') {
  message.value = text
  messageTone.value = tone
}
function setState(value: IssueState) {
  selectedState.value = value
  selectedKeys.value = []
}
function toggleOne(row: TemplateRow) {
  selectedKeys.value = selectedKeys.value.includes(row.templateNo)
    ? selectedKeys.value.filter(key => key !== row.templateNo)
    : [...selectedKeys.value, row.templateNo]
}
function toggleAll() {
  const keys = visibleRows.value.map(row => row.templateNo)
  selectedKeys.value = allVisibleSelected.value
    ? selectedKeys.value.filter(key => !keys.includes(key))
    : [...new Set([...selectedKeys.value, ...keys])]
}
function resetForm() {
  Object.assign(form, { templateNo: '', startTime: '00:00', endTime: '23:59', exceptTime: '0', templateColor: '#4688D7', description: '' })
  formError.value = ''
}
function openAdd() {
  resetForm()
  editMode.value = 'add'
  formOpen.value = true
}
function openEdit() {
  const row = selectedSingle.value
  if (!row || row.issueState !== 0) return
  resetForm()
  Object.assign(form, { templateNo: row.templateNo, startTime: row.startTime, endTime: row.endTime, exceptTime: String(row.exceptTime), templateColor: colorHex(row.templateColor), description: row.description })
  editMode.value = 'edit'
  formOpen.value = true
}
function openCopy() {
  const row = selectedSingle.value
  if (!row) return
  resetForm()
  Object.assign(form, { templateNo: row.templateNo, startTime: row.startTime, endTime: row.endTime, exceptTime: String(row.exceptTime), templateColor: colorHex(row.templateColor), description: row.description })
  editMode.value = 'copy'
  formOpen.value = true
}
function validateForm() {
  form.templateNo = form.templateNo.trim().toUpperCase()
  if (!form.templateNo) return 'TemplateNo 為必填。'
  if (form.templateNo.length > 20) return 'TemplateNo 不可超過 20 個字元。'
  if (form.description.length > 255) return 'Description 不可超過 255 個字元。'
  if (!form.exceptTime.trim() || !Number.isFinite(Number(form.exceptTime))) return 'ExceptTime 必須是數值（分鐘）。'
  if (timeMinutes(form.startTime) === null || timeMinutes(form.endTime) === null) return '請輸入有效的開始與結束時間。'
  const editedKey = editMode.value === 'edit' ? selectedSingle.value?.templateNo : undefined
  if (rows.value.some(row => row.templateNo === form.templateNo && row.templateNo !== editedKey)) return '已有相同 TemplateNo。'
  return ''
}
function saveForm(confirm: boolean) {
  const error = validateForm()
  if (error) {
    formError.value = error
    return
  }
  const mode = editMode.value
  const stamp = nowText()
  const actualTime = calculatedActualTime.value ?? 0
  const exceptTime = vbInteger(Number(form.exceptTime))
  const color = colorArgb(form.templateColor)
  const existing = mode === 'edit' ? rows.value.find(row => row.templateNo === selectedSingle.value?.templateNo) : undefined
  if (existing) {
    existing.startTime = form.startTime
    existing.endTime = form.endTime
    existing.exceptTime = exceptTime
    existing.actualTime = actualTime
    existing.templateColor = color
    existing.description = form.description
    existing.reviser = currentUser.value
    existing.reviseDate = stamp
    existing.dataStamp += 1
    setMessage('已在 DEV 記憶體更新 ' + existing.templateNo + '。', 'success')
  } else {
    const created: TemplateRow = {
      templateNo: form.templateNo, startTime: form.startTime, endTime: form.endTime, exceptTime, actualTime, templateColor: color,
      description: form.description, creator: currentUser.value, createDate: stamp, issueState: 0, dataStamp: 0, reviser: '', reviseDate: '',
    }
    rows.value.push(created)
    setState(0)
    selectedKeys.value = [created.templateNo]
    setMessage((mode === 'copy' ? '已複製為合成樣板 ' : '已新增合成樣板 ') + created.templateNo + '。', 'success')
  }
  formError.value = ''
  if (actualTime < 0) setMessage('ActualTime 為負數；舊 Form 的正數提示與送出值不一致，正式 API 應拒絕或依核定規則處理。', 'error')
  if (confirm) formOpen.value = false
}
function findTemplate() {
  const key = searchTemplate.value.trim().toUpperCase()
  if (!key) return
  searchTemplate.value = key
  const row = rows.value.find(item => item.templateNo === key && item.issueState === selectedState.value)
  if (!row) {
    selectedKeys.value = []
    setMessage('目前狀態找不到 TemplateNo：' + key, 'error')
    return
  }
  selectedKeys.value = [row.templateNo]
  setMessage('已定位合成樣板 ' + row.templateNo + '。', 'success')
}
function requestDelete() {
  if (selectedRows.value.length) deleteOpen.value = true
}
function deleteSelected() {
  let removed = 0
  let deactivated = 0
  const blocked: string[] = []
  for (const row of [...selectedRows.value]) {
    if (row.issueState === 1) {
      blocked.push(row.templateNo + ' 簽核中不可刪除')
    } else if (row.issueState === 2) {
      row.issueState = -1
      row.reviser = currentUser.value
      row.reviseDate = nowText()
      row.dataStamp += 1
      deactivated += 1
    } else {
      rows.value = rows.value.filter(item => item.templateNo !== row.templateNo)
      removed += 1
    }
  }
  deleteOpen.value = false
  selectedKeys.value = []
  setMessage([removed + ' 筆合成樣板已刪除', deactivated + ' 筆啟用樣板已停用', ...blocked].filter(Boolean).join('；'), blocked.length ? 'error' : 'success')
}
function openApproval() {
  const pending = selectedRows.value
  if (!pending.length || pending.some(row => row.issueState !== 0)) return
  approvalRows.value = pending
  approvalOpen.value = true
}
function submitApproval(route: 'direct' | 'workflow') {
  if (!approvalRows.value.length) return
  const stamp = nowText()
  for (const row of approvalRows.value) {
    row.issueState = route === 'direct' ? 2 : 1
    row.reviser = currentUser.value
    row.reviseDate = stamp
    row.dataStamp += 1
  }
  const names = approvalRows.value.map(row => row.templateNo).join('、')
  approvalRows.value = []
  approvalOpen.value = false
  selectedKeys.value = []
  setMessage(route === 'direct' ? names + ' 已模擬直接啟用。' : names + ' 已模擬送簽；後續由外部 Issue Management 完成。', 'success')
}
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  formOpen.value = false; approvalOpen.value = false; deleteOpen.value = false; approvalRows.value = []
  selectedKeys.value = []; selectedState.value = 0; searchTemplate.value = ''; rows.value = seedRows.map((row) => ({ ...row }))
  editMode.value = 'add'; resetForm(); message.value = '本頁只使用記憶體內的合成資料；不呼叫 API 或資料庫。'; messageTone.value = 'info'
}, { flush: 'sync' })
</script>

<template>
  <main class="worktime-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-header">
      <div><p class="eyebrow">USER / WORK TIME TEMPLATE</p><h1>工作日曆樣板 <span>UR203</span></h1><p class="subtitle">設定每日起訖時間、休息分鐘與日曆顯示色彩</p></div>
      <button class="button quiet" type="button" @click="emit('close')">關閉</button>
    </header>
    <div class="dev-banner"><strong>DEV 假資料</strong><span>資料只在目前頁面記憶體內模擬；本頁不呼叫 API 或資料庫。</span></div>
    <nav class="state-tabs" aria-label="簽核狀態">
      <button v-for="tab in stateTabs" :key="tab.value" type="button" :class="{ active: selectedState === tab.value }" @click="setState(tab.value)">{{ tab.label }} <span>{{ stateCounts[tab.value] ?? 0 }}</span></button>
    </nav>
    <section class="filter-card">
      <label for="ur203-search">TemplateNo</label><input id="ur203-search" v-model="searchTemplate" maxlength="20" placeholder="輸入樣板代號" @input="selectedKeys = []">
      <button class="button primary" type="button" @click="selectedKeys = []">查詢</button><button class="button" type="button" @click="findTemplate">Find</button>
      <button class="button quiet" type="button" @click="searchTemplate = ''; selectedKeys = []">清除</button><span class="result-count">{{ visibleRows.length }} 筆資料</span>
    </section>
    <section class="toolbar">
      <button class="button primary" type="button" @click="openAdd">＋ 新增</button><button class="button" type="button" :disabled="!selectedSingle || selectedSingle.issueState !== 0" @click="openEdit">編輯</button>
      <button class="button" type="button" :disabled="selectedRows.length !== 1" @click="openCopy">複製</button><button class="button danger-outline" type="button" :disabled="!selectedRows.length" @click="requestDelete">刪除／停用</button>
      <button class="button" type="button" :disabled="!selectedRows.length || selectedRows.some(row => row.issueState !== 0)" @click="openApproval">核准</button><span class="toolbar-hint">已選 {{ selectedRows.length }} 筆</span>
    </section>
    <section class="grid-card">
      <div class="grid-scroll"><table><thead><tr><th class="check-col"><input type="checkbox" :checked="allVisibleSelected" aria-label="全選目前清單" @change="toggleAll"></th><th>TemplateNo</th><th>StartTime</th><th>EndTime</th><th>ExceptTime（分）</th><th>ActualTime（分）</th><th>Description</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th></tr></thead>
        <tbody><tr v-for="row in visibleRows" :key="row.templateNo" :class="{ chosen: selectedKeys.includes(row.templateNo) }" @click="toggleOne(row)">
          <td class="check-col" @click.stop><input type="checkbox" :checked="selectedKeys.includes(row.templateNo)" :aria-label="'選取 ' + row.templateNo" @change="toggleOne(row)"></td>
          <td class="code-cell"><span class="color-chip" :style="{ backgroundColor: colorHex(row.templateColor) }"></span>{{ row.templateNo }}</td><td>{{ row.startTime }}:00</td><td>{{ row.endTime }}:00</td><td class="number-cell">{{ row.exceptTime }}</td><td class="number-cell">{{ row.actualTime }}</td><td class="description-cell">{{ row.description }}</td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td><td>{{ row.reviser || '—' }}</td><td>{{ row.reviseDate || '—' }}</td>
        </tr><tr v-if="!visibleRows.length"><td colspan="11" class="empty-state">目前狀態沒有符合條件的合成樣板</td></tr></tbody>
      </table></div>
      <p class="grid-note">IssueState、DataStamp、TemplateColor 依原 Form 隱藏；色塊僅為 DEV 輔助辨識。Start／End 顯示 HH:mm:ss，ExceptTime／ActualTime 單位為分鐘。</p>
    </section>
    <p class="page-message" :class="messageTone" role="status">{{ message }}</p>

    <div v-if="formOpen" class="modal-backdrop" @click.self="formOpen = false"><section class="dialog" role="dialog" aria-modal="true" :aria-label="formTitle">
      <header class="dialog-header"><div><p class="eyebrow">WORK TIME TEMPLATE</p><h2>{{ formTitle }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="formOpen = false">×</button></header>
      <div class="form-grid">
        <label>TemplateNo <em>*</em><input v-model="form.templateNo" maxlength="20" :readonly="editMode === 'edit'" autocomplete="off" @blur="form.templateNo = form.templateNo.trim().toUpperCase()"></label>
        <label>StartTime<input v-model="form.startTime" type="time" step="60"></label><label>EndTime<input v-model="form.endTime" type="time" step="60"></label>
        <label>ExceptTime（分鐘）<em>*</em><input v-model="form.exceptTime" type="text" inputmode="decimal"></label>
        <label>ActualTime（分鐘）<input :value="calculatedActualTime ?? ''" readonly><small>由起訖時間與休息分鐘自動計算</small></label>
        <label>TemplateColor<input v-model="form.templateColor" type="color"><small>來源以 ARGB 數值儲存；DEV 僅以色碼預覽</small></label>
        <label class="wide-field">Description<textarea v-model="form.description" maxlength="255" rows="3"></textarea><small>{{ form.description.length }}/255</small></label>
        <p v-if="calculatedActualTime !== null && calculatedActualTime < 0" class="form-warning wide-field" role="status">計算結果為負數。舊 Form 會送出負 ActualTime，但畫面預覽只在非負時更新；此 DEV 顯示計算結果並提醒。</p>
        <p v-if="formError" class="form-error wide-field" role="alert">{{ formError }}</p>
      </div>
      <footer class="dialog-actions"><button class="button quiet" type="button" @click="formOpen = false">取消</button><button class="button" type="button" @click="saveForm(false)">Apply</button><button class="button primary" type="button" @click="saveForm(true)">Confirm</button></footer>
    </section></div>

    <div v-if="deleteOpen" class="modal-backdrop" @click.self="deleteOpen = false"><section class="dialog compact-dialog" role="dialog" aria-modal="true" aria-label="確認刪除或停用">
      <header class="dialog-header"><div><p class="eyebrow">DELETE / DEACTIVATE</p><h2>處理 {{ selectedRows.length }} 筆樣板</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="deleteOpen = false">×</button></header>
      <p class="dialog-copy">未凍結／停用樣板會模擬刪除；啟用樣板會模擬停用；簽核中的樣板會拒絕。資料只改變此頁記憶體。</p>
      <footer class="dialog-actions"><button class="button quiet" type="button" @click="deleteOpen = false">取消</button><button class="button danger" type="button" @click="deleteSelected">確認</button></footer>
    </section></div>
    <div v-if="approvalOpen && approvalRows.length" class="modal-backdrop" @click.self="approvalOpen = false"><section class="dialog compact-dialog" role="dialog" aria-modal="true" aria-label="核准工作日曆樣板">
      <header class="dialog-header"><div><p class="eyebrow">APPROVAL ROUTE</p><h2>核准 {{ approvalRows.map(row => row.templateNo).join('、') }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="approvalOpen = false">×</button></header>
      <p class="dialog-copy">舊 Service 依 Issue Job Map「WORKTIME TEMPLATE」決定直接啟用或送外部簽核；以下只模擬兩種狀態變化。</p>
      <footer class="dialog-actions"><button class="button quiet" type="button" @click="approvalOpen = false">取消</button><button class="button" type="button" @click="submitApproval('workflow')">模擬送簽</button><button class="button primary" type="button" @click="submitApproval('direct')">模擬直接啟用</button></footer>
    </section></div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </main>
</template>

<style scoped>
.worktime-page{height:100%;min-height:0;overflow:auto;padding:28px 32px 36px;background:#f4f7fb;color:#172b4d;font-family:Inter,"Segoe UI",sans-serif}
.page-header{display:flex;align-items:flex-start;justify-content:space-between;gap:20px;margin-bottom:20px}
.page-header h1{margin:4px 0 6px;font-size:27px;letter-spacing:-.03em}.page-header h1 span{margin-left:8px;color:#71819a;font-size:13px;letter-spacing:.08em}
.eyebrow{margin:0;color:#6a7c95;font-size:10px;font-weight:700;letter-spacing:.13em}.subtitle{margin:0;color:#687994;font-size:13px}
.button,.icon-button{border:1px solid #d5deea;border-radius:8px;background:#fff;color:#344760;padding:8px 12px;font:inherit;font-size:12px;font-weight:650;cursor:pointer;transition:.15s}
.button:hover:not(:disabled){border-color:#9eb3cc;background:#f7faff}.button:disabled{cursor:not-allowed;opacity:.45}.button.primary{border-color:#2868c7;background:#2868c7;color:white}.button.primary:hover:not(:disabled){background:#1f55a5}.button.quiet{background:transparent}.button.danger-outline{border-color:#edc6c4;color:#a73d39}.button.danger{border-color:#bd4541;background:#bd4541;color:white}
.dev-banner{display:flex;align-items:center;gap:10px;padding:11px 14px;border:1px solid #cfe1fa;border-radius:10px;background:#edf5ff;color:#496588;font-size:12px}.dev-banner strong{color:#205aa8}
.state-tabs{display:flex;gap:8px;margin:18px 0 12px;overflow-x:auto}.state-tabs button{border:1px solid #dbe3ed;border-radius:999px;background:#fff;color:#566983;padding:8px 13px;font:inherit;font-size:12px;white-space:nowrap;cursor:pointer}.state-tabs button.active{border-color:#2868c7;background:#2868c7;color:white}.state-tabs span{margin-left:5px;opacity:.75}
.filter-card,.toolbar,.grid-card{border:1px solid #e0e7ef;border-radius:12px;background:white;box-shadow:0 5px 18px #263b5310}.filter-card{display:flex;align-items:center;gap:10px;padding:12px 14px}.filter-card label{color:#53657d;font-size:12px;font-weight:650}.filter-card input{width:min(260px,35vw);border:1px solid #d5deea;border-radius:7px;padding:8px 10px;color:#253954;font:inherit;font-size:12px;outline:none}.filter-card input:focus,.form-grid input:focus,.form-grid textarea:focus{border-color:#4d86d4;box-shadow:0 0 0 3px #4d86d41c}.result-count{margin-left:auto;color:#7b8aa0;font-size:11px;white-space:nowrap}
.toolbar{display:flex;align-items:center;flex-wrap:wrap;gap:8px;margin-top:12px;padding:12px 14px}.toolbar-hint{margin-left:auto;color:#7b8aa0;font-size:11px}
.grid-card{margin-top:12px;overflow:hidden}.grid-scroll{width:100%;overflow:auto}table{width:100%;min-width:1050px;border-collapse:collapse;font-size:12px}th{position:sticky;top:0;z-index:1;background:#f6f8fb;color:#64758d;font-size:10px;font-weight:700;letter-spacing:.04em;text-align:left;white-space:nowrap}th,td{padding:11px 12px;border-bottom:1px solid #edf1f5}tbody tr{cursor:pointer;transition:background .12s}tbody tr:hover{background:#f8fbff}tbody tr.chosen{background:#edf5ff}.check-col{width:36px;text-align:center}.check-col input{accent-color:#2868c7}.code-cell{font-family:ui-monospace,SFMono-Regular,Consolas,monospace;font-weight:650;color:#214d84}.color-chip{display:inline-block;width:9px;height:9px;margin-right:7px;border-radius:50%;vertical-align:1px;box-shadow:0 0 0 2px #fff,0 0 0 3px #dce3ea}.number-cell{text-align:right;font-variant-numeric:tabular-nums}.description-cell{max-width:200px;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.empty-state{padding:34px;text-align:center;color:#8492a6;cursor:default}.grid-note{margin:0;padding:10px 14px;background:#fbfcfe;color:#78879b;font-size:10px}
.page-message{margin:12px 0 0;padding:10px 12px;border-radius:8px;background:#eef3f8;color:#596c84;font-size:11px}.page-message.success{background:#ebf7ef;color:#2d7046}.page-message.error{background:#fff0ef;color:#a83c38}
.modal-backdrop{position:fixed;inset:0;z-index:80;display:grid;place-items:center;padding:24px;background:#10233d73;backdrop-filter:blur(3px)}.dialog{width:min(600px,100%);max-height:90vh;overflow:auto;border:1px solid #dbe3ed;border-radius:15px;background:white;padding:20px;box-shadow:0 24px 70px #0f203855}.compact-dialog{width:min(470px,100%)}.dialog-header{display:flex;justify-content:space-between;align-items:flex-start;gap:20px;margin-bottom:20px}.dialog-header h2{margin:4px 0 0;font-size:20px}.icon-button{width:32px;height:32px;padding:0;font-size:22px;line-height:1}.form-grid{display:grid;grid-template-columns:1fr 1fr;gap:15px}.form-grid label{display:flex;flex-direction:column;gap:6px;color:#51647d;font-size:11px;font-weight:650}.form-grid em{color:#cc514c;font-style:normal}.form-grid input,.form-grid textarea{width:100%;min-height:36px;box-sizing:border-box;border:1px solid #d5deea;border-radius:7px;padding:8px 10px;background:white;color:#223954;font:inherit;font-size:12px;outline:none}.form-grid input[readonly]{background:#f5f7fa;color:#7d8ba0}.form-grid input[type=color]{padding:4px;height:38px}.form-grid textarea{resize:vertical}.form-grid small{color:#8390a3;font-size:10px;font-weight:400}.wide-field{grid-column:1/-1}.form-warning,.form-error{margin:0;padding:9px 10px;border-radius:7px;font-size:11px}.form-warning{background:#fff7e7;color:#9a6915}.form-error{background:#fff0ef;color:#a83c38}.dialog-copy{color:#60728a;font-size:12px;line-height:1.7}.dialog-actions{display:flex;justify-content:flex-end;flex-wrap:wrap;gap:8px;margin-top:20px;padding-top:14px;border-top:1px solid #edf1f5}
@media(max-width:760px){.worktime-page{padding:18px 14px 28px}.page-header h1{font-size:22px}.filter-card{flex-wrap:wrap}.filter-card input{flex:1;min-width:150px}.result-count{margin-left:0}.toolbar-hint{margin-left:4px}.form-grid{grid-template-columns:1fr}.wide-field{grid-column:auto}.dialog{padding:16px}}
</style>
