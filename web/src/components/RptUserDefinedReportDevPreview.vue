<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'

type BlockKind = 'title' | 'field' | 'text' | 'rule'
interface LayoutBlock { id: string; kind: BlockKind; caption: string; fieldName: string; width: number }
interface ReportLayout { paper: 'A4' | 'Letter'; orientation: 'portrait' | 'landscape'; title: string; blocks: LayoutBlock[] }
interface ReportItem { reportName: string; builtIn: boolean; creator: string; updatedAt: string; layout: ReportLayout }

const storageKey = 'ymes.rpt.user-defined-report.rt104.v1'
const emit = defineEmits<{ close: [] }>()
const currentUser = 'DEVUSER'
const fields = ['LotNo', 'ProductNo', 'LotQty', 'OPNo', 'OPName', 'EquipmentNo', 'StartTime', 'EndTime', 'InputQty', 'OutputQty', 'Remark', 'CustomerNo', 'PrintDate']
function baseRuncard(): ReportLayout {
  return {
    paper: 'A4', orientation: 'portrait', title: '流程卡 / Run Card',
    blocks: [
      { id: 'title', kind: 'title', caption: '流程卡 / Run Card', fieldName: '', width: 100 },
      { id: 'lot', kind: 'field', caption: '生產批號', fieldName: 'LotNo', width: 50 },
      { id: 'product', kind: 'field', caption: '產品編號', fieldName: 'ProductNo', width: 50 },
      { id: 'qty', kind: 'field', caption: '批量', fieldName: 'LotQty', width: 50 },
      { id: 'op', kind: 'field', caption: '作業站', fieldName: 'OPNo', width: 50 },
      { id: 'instruction', kind: 'text', caption: '製程說明', fieldName: '', width: 100 },
      { id: 'remark', kind: 'text', caption: '備註', fieldName: '', width: 100 },
    ],
  }
}
// DEV report layouts contain JSON-compatible fields, including nested blocks.
// Serialization unwraps Vue proxies recursively, as localStorage persistence does.
function clone<T>(value: T): T { return JSON.parse(JSON.stringify(value)) as T }
function seedReports(): ReportItem[] {
  return [
    { reportName: 'Runcard', builtIn: true, creator: 'MES', updatedAt: '內嵌預設版型', layout: baseRuncard() },
    { reportName: 'LOT_TRACE_DEMO', builtIn: false, creator: 'U1001', updatedAt: '2026-10-12 10:20', layout: { paper: 'A4', orientation: 'landscape', title: '生產批追蹤明細', blocks: [{ id: 'title', kind: 'title', caption: '生產批追蹤明細', fieldName: '', width: 100 }, { id: 'lot', kind: 'field', caption: '生產批號', fieldName: 'LotNo', width: 50 }, { id: 'op', kind: 'field', caption: '作業站', fieldName: 'OPNo', width: 50 }, { id: 'start', kind: 'field', caption: '開始時間', fieldName: 'StartTime', width: 50 }, { id: 'end', kind: 'field', caption: '結束時間', fieldName: 'EndTime', width: 50 }, { id: 'remark', kind: 'text', caption: 'DEV 範例欄位；不連線查詢', fieldName: '', width: 100 }] } },
    { reportName: 'OP_OUTPUT_DEMO', builtIn: false, creator: 'U1022', updatedAt: '2026-09-28 15:05', layout: { paper: 'A4', orientation: 'landscape', title: '作業站產出明細', blocks: [{ id: 'title', kind: 'title', caption: '作業站產出明細', fieldName: '', width: 100 }, { id: 'op', kind: 'field', caption: '作業站', fieldName: 'OPNo', width: 50 }, { id: 'name', kind: 'field', caption: '作業站名稱', fieldName: 'OPName', width: 50 }, { id: 'input', kind: 'field', caption: '投入數量', fieldName: 'InputQty', width: 50 }, { id: 'output', kind: 'field', caption: '產出數量', fieldName: 'OutputQty', width: 50 }, { id: 'date', kind: 'field', caption: '列印日期', fieldName: 'PrintDate', width: 50 }] } },
  ]
}
function readReports(): ReportItem[] {
  try { const saved = window.localStorage.getItem(storageKey); return saved ? JSON.parse(saved) as ReportItem[] : seedReports() }
  catch { return seedReports() }
}
function stamp(): string { return new Date().toLocaleString('zh-TW', { hour12: false }) }

const reports = ref<ReportItem[]>(seedReports())
const selectedName = ref('')
const notice = ref('')
const error = ref('')
const addDialogOpen = ref(false)
const newReportName = ref('')
const designerOpen = ref(false)
const designerDraft = ref<ReportLayout | null>(null)
const selectedBlockId = ref('')
const designerDirty = ref(false)
const activeReport = computed(() => reports.value.find((item) => item.reportName === selectedName.value) ?? null)
const activeBlock = computed(() => designerDraft.value?.blocks.find((item) => item.id === selectedBlockId.value) ?? null)
const pageClass = computed(() => activeReport.value?.layout.orientation === 'landscape' ? 'landscape' : 'portrait')
function setNotice(message: string): void { error.value = ''; notice.value = message }
function persist(): void { window.localStorage.setItem(storageKey, JSON.stringify(reports.value)) }
function selectReport(item: ReportItem): void {
  selectedName.value = item.reportName
  error.value = ''
  setNotice(`${item.reportName} 已載入 DEV 樣板預覽；未執行報表或資料來源。`)
}
function addReport(): void {
  const name = newReportName.value.trim().toUpperCase()
  if (!name) { error.value = '請輸入報表名稱。'; return }
  if (reports.value.some((item) => item.reportName.toUpperCase() === name)) { error.value = '報表名稱已存在。'; return }
  const source = activeReport.value
  reports.value.unshift({ reportName: name, builtIn: false, creator: currentUser, updatedAt: stamp(), layout: source ? clone(source.layout) : { paper: 'A4', orientation: 'portrait', title: name, blocks: [{ id: 'title', kind: 'title', caption: name, fieldName: '', width: 100 }] } })
  selectedName.value = name
  persist()
  addDialogOpen.value = false
  newReportName.value = ''
  setNotice(`${name} 已新增為本機 DEV 假資料，初始版型複製目前選取的報表。`)
}
function deleteReport(): void {
  const row = activeReport.value
  if (!row) { error.value = '請先選擇報表。'; return }
  if (row.builtIn || row.reportName === 'Runcard') { error.value = '內嵌預設報表 Runcard 不可刪除。'; return }
  if (!window.confirm(`刪除 DEV 報表「${row.reportName}」？`)) return
  reports.value = reports.value.filter((item) => item.reportName !== row.reportName)
  selectedName.value = reports.value[0]?.reportName ?? ''
  persist()
  setNotice(`${row.reportName} 已從本機 DEV 假資料刪除。`)
}
function resetReport(): void {
  const row = activeReport.value
  if (!row) { error.value = '請先選擇報表。'; return }
  if (row.builtIn || row.reportName === 'Runcard') { error.value = '內嵌預設報表 Runcard 不可重設。'; return }
  if (!window.confirm(`重設「${row.reportName}」？原生程式會寫入固定的 Runcard 版型。`)) return
  row.layout = baseRuncard()
  row.updatedAt = stamp()
  persist()
  setNotice(`${row.reportName} 已在 DEV 中模擬重設為原生程式內嵌的固定流程卡版型。`)
}
function openDesigner(): void {
  if (!activeReport.value) { error.value = '請先選擇報表。'; return }
  designerDraft.value = clone(activeReport.value.layout)
  selectedBlockId.value = designerDraft.value.blocks[0]?.id ?? ''
  designerDirty.value = false
  designerOpen.value = true
}
function updateBlock(patch: Partial<LayoutBlock>): void {
  if (!activeBlock.value || !designerDraft.value) return
  Object.assign(activeBlock.value, patch)
  designerDirty.value = true
}
function addBlock(kind: BlockKind): void {
  if (!designerDraft.value) return
  const id = `block-${Date.now()}`
  const caption = kind === 'title' ? activeReport.value?.reportName ?? '報表標題' : kind === 'field' ? '欄位' : kind === 'rule' ? '分隔線' : '文字標籤'
  const fieldName = kind === 'field' ? fields[0] : ''
  const block: LayoutBlock = { id, kind, caption, fieldName, width: 50 }
  designerDraft.value.blocks.push(block)
  selectedBlockId.value = id
  designerDirty.value = true
}
function moveBlock(offset: number): void {
  if (!designerDraft.value) return
  const index = designerDraft.value.blocks.findIndex((item) => item.id === selectedBlockId.value)
  const target = index + offset
  if (index < 0 || target < 0 || target >= designerDraft.value.blocks.length) return
  const [item] = designerDraft.value.blocks.splice(index, 1)
  designerDraft.value.blocks.splice(target, 0, item)
  designerDirty.value = true
}
function removeBlock(): void {
  if (!designerDraft.value) return
  designerDraft.value.blocks = designerDraft.value.blocks.filter((item) => item.id !== selectedBlockId.value)
  selectedBlockId.value = designerDraft.value.blocks[0]?.id ?? ''
  designerDirty.value = true
}
function saveDesign(closeAfter = false): void {
  const row = activeReport.value
  if (!row || !designerDraft.value) return
  if (!designerDraft.value.blocks.length) { error.value = '版型至少需保留一個版面元件。'; return }
  row.layout = clone(designerDraft.value)
  row.updatedAt = stamp()
  persist()
  designerDirty.value = false
  setNotice(`${row.reportName} 設計已儲存至本機 DEV 假資料。`)
  if (closeAfter) designerOpen.value = false
}
function closeDesigner(): void {
  if (designerDirty.value && window.confirm('儲存報表設計變更？選「取消」可放棄變更。')) saveDesign(true)
  else designerOpen.value = false
}
function exportNotice(): void { setNotice('DEV 預覽不執行 ActiveReports，不產生 RDF／PDF 檔案。') }
function resetAll(): void {
  if (!window.confirm('重設 RT104 本機 DEV 假資料？')) return
  reports.value = seedReports()
  selectedName.value = reports.value[0]?.reportName ?? ''
  persist()
  setNotice('RT104 DEV 假資料已重設。')
}
onMounted(() => {
  reports.value = readReports()
  selectedName.value = reports.value[0]?.reportName ?? ''
})
</script>

<template>
  <main class="rt104-page">
    <header class="page-heading"><div><p class="eyebrow">RPT · RT104 · DEVELOPMENT DATA</p><h1>使用者定義報表</h1><p>選取報表、設計版面並預覽本機合成資料。</p></div><button type="button" class="quiet-button" @click="emit('close')">返回</button></header>
    <div class="dev-banner"><strong>DEV 安全預覽</strong><span>只保存 localStorage 版面假資料；不載入 ReportContext XML、不執行 SQL／ActiveReports、不連資料來源、不匯出檔案。</span></div>
    <p v-if="notice" class="notice" role="status">{{ notice }}</p><p v-if="error && !designerOpen && !addDialogOpen" class="error" role="alert">{{ error }}</p>

    <section class="workspace">
      <aside class="report-panel"><div class="panel-heading"><div><p class="section-kicker">REPORT NAME</p><h2>報表清單</h2></div><button type="button" class="icon-button" title="重設 DEV 資料" @click="resetAll">↺</button></div>
        <ul class="report-list"><li v-for="report in reports" :key="report.reportName" :class="{ active: selectedName === report.reportName }"><button type="button" class="report-select" @click="selectReport(report)"><strong>{{ report.reportName }}</strong><span>{{ report.builtIn ? '內嵌預設' : '使用者版型' }}</span></button><button type="button" class="design-shortcut" :aria-label="`設計 ${report.reportName}`" @click="selectReport(report); openDesigner()">設計</button></li></ul>
        <div class="side-actions"><button class="primary-button" type="button" @click="addDialogOpen = true; newReportName = ''; error = ''">新增</button><button type="button" :disabled="!activeReport || activeReport.builtIn" @click="resetReport">Reset</button><button class="danger-button" type="button" :disabled="!activeReport || activeReport.builtIn" @click="deleteReport">刪除</button></div>
        <div class="list-note"><strong>來源行為</strong><p>ReportName Grid 列按鈕開啟 ActiveReports 設計器；單選列會在右側報表檢視器載入報表。</p><p>內嵌預設 Runcard 不可刪除或重設。</p></div>
      </aside>

      <section class="viewer-panel"><div class="viewer-toolbar"><div><p class="section-kicker">REPORT VIEWER</p><h2>{{ activeReport?.reportName ?? '未選擇報表' }}</h2></div><div><button type="button" @click="openDesigner" :disabled="!activeReport">開啟設計器</button><button type="button" @click="exportNotice" :disabled="!activeReport">匯出 RDF</button></div></div>
        <div v-if="activeReport" class="preview-stage"><article class="paper" :class="pageClass"><header><div class="paper-brand">YMES · DEV PREVIEW</div><h3>{{ activeReport.layout.title || activeReport.reportName }}</h3><span class="paper-date">列印日期：2026/12/02 09:00</span></header>
          <div class="paper-grid"><div v-for="block in activeReport.layout.blocks" :key="block.id" class="paper-block" :class="[`kind-${block.kind}`, `width-${block.width <= 50 ? 'half' : 'full'}`]">
              <template v-if="block.kind === 'field'"><span>{{ block.caption }}</span><strong>{{ block.fieldName === 'LotNo' ? 'LOT-DEV-001' : block.fieldName === 'ProductNo' ? 'PRD-DEV-01' : block.fieldName === 'LotQty' ? '1,200' : block.fieldName === 'OPNo' ? 'OP-DEV-10' : block.fieldName === 'StartTime' ? '2026/12/02 08:00' : block.fieldName === 'EndTime' ? '2026/12/02 09:00' : block.fieldName === 'OutputQty' ? '1,180' : 'DEMO' }}</strong></template>
              <template v-else-if="block.kind === 'title'"><strong>{{ block.caption }}</strong></template><template v-else-if="block.kind === 'rule'"><hr /></template><template v-else><span>{{ block.caption }}</span></template>
            </div></div><footer><span>此頁內容為本機假資料</span><span>第 1 頁／共 1 頁</span></footer>
        </article></div>
        <div v-else class="empty-viewer">請從左側選擇報表</div>
        <div v-if="activeReport" class="viewer-meta"><span>建立者：{{ activeReport.creator }}</span><span>版型更新：{{ activeReport.updatedAt }}</span><span>{{ activeReport.layout.paper }} · {{ activeReport.layout.orientation === 'landscape' ? '橫向' : '直向' }}</span></div>
      </section>
    </section>

    <div v-if="addDialogOpen" class="modal-backdrop" @click.self="addDialogOpen = false"><section class="small-dialog" role="dialog" aria-modal="true" aria-label="新增使用者定義報表"><header><div><p class="section-kicker">NEW USER REPORT</p><h2>新增報表名稱</h2></div><button class="icon-button" type="button" @click="addDialogOpen = false">×</button></header><p>新報表會先複製目前選取報表的 DEV 版面作為起始樣板。</p><label>ReportName<input v-model="newReportName" autofocus maxlength="80" placeholder="輸入報表名稱" @keyup.enter="addReport" /></label><p v-if="error" class="error" role="alert">{{ error }}</p><footer><button type="button" @click="addDialogOpen = false">取消</button><button type="button" class="primary-button" @click="addReport">確認新增</button></footer></section></div>

    <div v-if="designerOpen && designerDraft" class="modal-backdrop designer-backdrop"><section class="designer" role="dialog" aria-modal="true" aria-label="報表設計器"><header class="designer-heading"><div><p class="section-kicker">ACTIVE REPORTS LAYOUT · DEV EDITOR</p><h2>{{ activeReport?.reportName }}<span v-if="designerDirty" class="dirty-mark">未儲存</span></h2><p>拖放式 Designer 的簡化版面編輯；不解析或執行原生 ReportContext。</p></div><button class="icon-button" type="button" aria-label="關閉設計器" @click="closeDesigner">×</button></header>
        <p v-if="error" class="error" role="alert">{{ error }}</p>
        <div class="designer-toolbar"><div><button type="button" @click="addBlock('title')">＋標題</button><button type="button" @click="addBlock('field')">＋資料欄位</button><button type="button" @click="addBlock('text')">＋文字</button><button type="button" @click="addBlock('rule')">＋分隔線</button></div><div><button type="button" @click="exportNotice">匯出 RDF</button><button type="button" class="primary-button" @click="saveDesign()">儲存版面</button></div></div>
        <div class="designer-body"><aside class="property-panel"><label>紙張<select v-model="designerDraft.paper" @change="designerDirty = true"><option>A4</option><option>Letter</option></select></label><label>方向<select v-model="designerDraft.orientation" @change="designerDirty = true"><option value="portrait">直向</option><option value="landscape">橫向</option></select></label><h3>版面元件</h3><ul class="block-list"><li v-for="(block, index) in designerDraft.blocks" :key="block.id" :class="{ picked: selectedBlockId === block.id }"><button type="button" @click="selectedBlockId = block.id">{{ index + 1 }}. {{ block.caption || block.kind }}</button></li></ul><div class="block-actions"><button type="button" @click="moveBlock(-1)" :disabled="!activeBlock || designerDraft.blocks[0]?.id === activeBlock.id">上移</button><button type="button" @click="moveBlock(1)" :disabled="!activeBlock || designerDraft.blocks[designerDraft.blocks.length - 1]?.id === activeBlock.id">下移</button><button type="button" class="danger-button" @click="removeBlock" :disabled="!activeBlock">移除</button></div>
            <template v-if="activeBlock"><h3>元件屬性</h3><label>標題／文字<input :value="activeBlock.caption" @input="updateBlock({ caption: ($event.target as HTMLInputElement).value })" /></label><label v-if="activeBlock.kind === 'field'">資料欄位<select :value="activeBlock.fieldName" @change="updateBlock({ fieldName: ($event.target as HTMLSelectElement).value })"><option v-for="field in fields" :key="field">{{ field }}</option></select></label><label>寬度<select :value="activeBlock.width" @change="updateBlock({ width: Number(($event.target as HTMLSelectElement).value) })"><option :value="50">半欄</option><option :value="100">整欄</option></select></label></template>
          </aside><div class="design-canvas"><article class="paper design-paper" :class="designerDraft.orientation"><header><span class="paper-brand">YMES · LAYOUT CANVAS</span><h3>{{ designerDraft.title || activeReport?.reportName }}</h3><div>資料列預覽：LOT-DEV-001 · PRD-DEV-01</div></header><div class="paper-grid"><button v-for="block in designerDraft.blocks" :key="block.id" type="button" class="paper-block design-block" :class="[{ picked: selectedBlockId === block.id }, `kind-${block.kind}`, `width-${block.width <= 50 ? 'half' : 'full'}`]" @click="selectedBlockId = block.id"><template v-if="block.kind === 'field'"><span>{{ block.caption }}</span><strong>{{ block.fieldName }} · DEV</strong></template><strong v-else-if="block.kind === 'title'">{{ block.caption }}</strong><hr v-else-if="block.kind === 'rule'" /><span v-else>{{ block.caption }}</span></button></div><footer><span>DEV Layout Canvas</span><span>A4 {{ designerDraft.orientation === 'landscape' ? 'Landscape' : 'Portrait' }}</span></footer></article></div></div>
        <footer class="designer-footer"><span>Data Provider toolbox、ActiveReports Script、SQL/DataSource 與 RDF 匯出在 DEV 中停用。</span><div><button type="button" @click="closeDesigner">關閉</button><button type="button" class="primary-button" @click="saveDesign(true)">儲存並關閉</button></div></footer>
      </section></div>
    <footer class="dev-footer">原生列選取會呼叫 ActiveReports.Run()；DEV 改以固定合成資料預覽。公司端未執行報表、未連線或寫入資料庫。</footer>
  </main>
</template>

<style scoped>
.rt104-page { --ink:#182738; --muted:#66788b; --line:#dce4ec; --teal:#087f78; color:var(--ink); max-width:1500px; margin:0 auto; padding:24px clamp(14px,2.6vw,34px) 32px; }
.page-heading,.panel-heading,.viewer-toolbar,.designer-heading,.designer-toolbar,.designer-footer,.small-dialog>header,.small-dialog>footer { display:flex; align-items:center; justify-content:space-between; gap:16px; }.page-heading h1 { margin:.22rem 0 .35rem; font-size:clamp(1.6rem,3vw,2.15rem); }.page-heading p:last-child,.small-dialog>p { color:var(--muted); }.eyebrow,.section-kicker { margin:0; color:var(--teal); font-size:.71rem; font-weight:800; letter-spacing:.12em; }.rt104-page button { border:1px solid var(--line); border-radius:8px; padding:.55rem .8rem; background:#fff; color:#26384b; font:inherit; font-weight:650; cursor:pointer; }.rt104-page button:hover { border-color:#86aaa6; }.rt104-page button:disabled { opacity:.45; cursor:not-allowed; }.rt104-page .primary-button { color:#fff; background:var(--teal); border-color:var(--teal); }.rt104-page .danger-button { color:#a23d38; }.quiet-button { padding:.6rem .9rem!important; }.dev-banner { display:flex; flex-wrap:wrap; gap:10px; margin:18px 0 14px; padding:12px 14px; color:#245f55; background:#eaf8f4; border:1px solid #c9e9de; border-radius:10px; }.dev-banner span { color:#426f67; }.notice,.error { padding:10px 13px; border-radius:9px; }.notice { color:#24518a; background:#eff6ff; }.error { color:#a33d37; background:#fff0ef; }.workspace { display:grid; grid-template-columns:minmax(230px,300px) minmax(0,1fr); gap:14px; min-height:600px; }.report-panel,.viewer-panel { background:#fff; border:1px solid var(--line); border-radius:14px; box-shadow:0 10px 26px #142c4210; }.report-panel { display:flex; flex-direction:column; padding:16px; }.panel-heading h2,.viewer-toolbar h2 { margin:.18rem 0 0; font-size:1.05rem; }.icon-button { padding:.34rem .65rem!important; font-size:1.25rem!important; }.report-list,.block-list { margin:14px 0; padding:0; list-style:none; }.report-list li { display:grid; grid-template-columns:minmax(0,1fr) auto; align-items:center; gap:4px; margin:5px 0; border:1px solid transparent; border-radius:9px; }.report-list li.active,.report-list li:hover { background:#eff9f7; border-color:#cce4e0; }.report-select { display:grid; gap:4px; text-align:left; border:0!important; background:transparent!important; }.report-select strong { overflow-wrap:anywhere; }.report-select span { color:var(--muted); font-size:.74rem; }.design-shortcut { margin-right:5px; padding:.34rem .5rem!important; font-size:.78rem!important; }.side-actions { display:flex; flex-wrap:wrap; gap:6px; margin:8px 0 14px; }.list-note { margin-top:auto; padding:11px; color:#536579; background:#f5f8fa; border-radius:9px; font-size:.79rem; line-height:1.55; }.list-note p { margin:.4rem 0 0; }.viewer-panel { display:flex; flex-direction:column; min-width:0; padding:16px; }.viewer-toolbar { padding-bottom:13px; border-bottom:1px solid var(--line); }.viewer-toolbar>div:last-child { display:flex; gap:7px; }.preview-stage { display:grid; place-items:start center; min-height:455px; padding:22px; overflow:auto; background:#e8edf1; }.paper { width:min(760px,100%); min-height:400px; box-sizing:border-box; padding:30px 34px; color:#263547; background:white; border:1px solid #d7dee6; box-shadow:0 6px 20px #182b3d22; }.paper.landscape { width:min(960px,100%); }.paper header { padding-bottom:18px; border-bottom:2px solid #506779; }.paper header h3 { margin:10px 0 6px; text-align:center; font-size:1.25rem; }.paper-brand,.paper-date { color:#718197; font-size:.72rem; }.paper-date { display:block; text-align:right; }.paper-grid { display:grid; grid-template-columns:repeat(2,minmax(0,1fr)); gap:0; padding:12px 0; }.paper-block { box-sizing:border-box; min-height:45px; padding:10px; border:1px solid #dfe5eb; }.paper-block.width-full { grid-column:1/-1; }.paper-block.width-half { grid-column:span 1; }.paper-block.kind-title { grid-column:1/-1; color:#173d56; font-size:1.15rem; }.paper-block.kind-field { display:flex; justify-content:space-between; gap:10px; }.paper-block.kind-field span { color:#64758a; }.paper-block.kind-field strong { font-weight:700; }.paper-block.kind-rule { min-height:10px; border:0; }.paper-block.kind-rule hr { border:0; border-top:1px solid #62788c; }.paper footer { display:flex; justify-content:space-between; margin-top:18px; padding-top:9px; color:#8793a0; border-top:1px solid #e4e9ee; font-size:.72rem; }.viewer-meta { display:flex; flex-wrap:wrap; gap:18px; padding-top:11px; color:var(--muted); font-size:.76rem; }.empty-viewer { display:grid; flex:1; min-height:430px; place-items:center; color:var(--muted); background:#f3f6f8; }.modal-backdrop { position:fixed; inset:0; z-index:1100; display:grid; place-items:center; padding:20px; overflow:auto; background:#0a1729a6; }.small-dialog { width:min(480px,100%); padding:21px; background:#fff; border-radius:15px; box-shadow:0 24px 90px #07132655; }.small-dialog h2 { margin:.2rem 0; }.small-dialog label,.property-panel label { display:grid; gap:6px; margin:12px 0; color:#46596b; font-size:.83rem; font-weight:700; }.small-dialog input,.property-panel input,.property-panel select { box-sizing:border-box; width:100%; padding:.62rem .7rem; border:1px solid var(--line); border-radius:8px; font:inherit; }.small-dialog>footer { justify-content:flex-end; margin-top:14px; }.designer-backdrop { z-index:1110; }.designer { display:flex; flex-direction:column; width:min(1450px,100%); max-height:calc(100vh - 32px); padding:19px; overflow:auto; background:#f5f8fa; border-radius:16px; box-shadow:0 24px 90px #07132666; }.designer-heading { align-items:flex-start; }.designer-heading h2 { display:flex; align-items:center; gap:10px; margin:.2rem 0; }.designer-heading p:last-child { margin:.2rem 0; color:var(--muted); }.dirty-mark { padding:3px 8px; color:#8a5d11; background:#fff3d3; border-radius:999px; font-size:.68rem; }.designer-toolbar { flex-wrap:wrap; margin:14px 0; padding:10px; background:#fff; border:1px solid var(--line); border-radius:10px; }.designer-toolbar>div { display:flex; flex-wrap:wrap; gap:6px; }.designer-body { display:grid; grid-template-columns:280px minmax(0,1fr); gap:12px; min-height:400px; }.property-panel { padding:13px; background:#fff; border:1px solid var(--line); border-radius:10px; overflow:auto; }.property-panel h3 { margin:16px 0 8px; font-size:.88rem; }.block-list li { margin:4px 0; }.block-list li button { width:100%; overflow:hidden; text-align:left; text-overflow:ellipsis; white-space:nowrap; }.block-list li.picked button { color:#075f5b; background:#eaf8f4; border-color:#a8d4ca; }.block-actions { display:flex; flex-wrap:wrap; gap:5px; }.design-canvas { display:grid; place-items:start center; padding:20px; overflow:auto; background:#e6ebef; border-radius:10px; }.design-paper { width:min(850px,100%); }.design-paper.landscape { width:min(1050px,100%); }.design-block { width:100%; color:#263547!important; text-align:left; font-weight:400!important; cursor:pointer; }.design-block.picked { outline:2px solid #0b8b80; outline-offset:-2px; background:#edf9f6; }.designer-footer { margin-top:13px; padding-top:12px; border-top:1px solid var(--line); color:var(--muted); font-size:.77rem; }.designer-footer>div { display:flex; gap:6px; }.dev-footer { margin-top:14px; color:var(--muted); font-size:.79rem; line-height:1.55; }
@media (max-width:850px) { .workspace { grid-template-columns:1fr; }.report-panel { min-height:240px; }.designer-body { grid-template-columns:1fr; }.property-panel { max-height:320px; }.designer-footer { align-items:flex-start; flex-direction:column; }.page-heading { align-items:flex-start; }.viewer-toolbar { align-items:flex-start; flex-direction:column; } }
</style>
