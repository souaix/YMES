<script setup lang="ts">
import { computed, ref, watch } from 'vue'

interface GbomHeaderRow {
  gbom: string
  mbomNo: string
  processNo: string
}

interface GbomDetailRow {
  gbom: string
  bomThPn: string
  materialNo: string
  bomMatrNo: string
  mbomNo: string
  processNo: string
  cNo: string
  ftNo: string
}

const props = defineProps<{ developmentPreview: boolean; currentUserNo?: string }>()
const emit = defineEmits<{ close: [] }>()

const fixtures: GbomHeaderRow[] = [
  { gbom: 'DEV-GBOM-1001', mbomNo: 'DEV-MBOM-1001', processNo: 'DEV-OP-010' },
  { gbom: 'DEV-GBOM-1001', mbomNo: 'DEV-MBOM-1001', processNo: 'DEV-OP-020' },
  { gbom: 'DEV-GBOM-1002', mbomNo: 'DEV-MBOM-1002', processNo: 'DEV-OP-010' },
]

const detailFixtures: GbomDetailRow[] = [
  { gbom: 'DEV-GBOM-1001', bomThPn: 'DEV-PRD-1001', materialNo: 'DEV-MAT-0101', bomMatrNo: 'DEV-BOM-MAT-01', mbomNo: 'DEV-MBOM-1001', processNo: 'DEV-OP-010', cNo: 'DEV-C01', ftNo: 'DEV-FT01' },
  { gbom: 'DEV-GBOM-1001', bomThPn: 'DEV-PRD-1001', materialNo: 'DEV-MAT-0102', bomMatrNo: 'DEV-BOM-MAT-02', mbomNo: 'DEV-MBOM-1001', processNo: 'DEV-OP-020', cNo: 'DEV-C02', ftNo: 'DEV-FT02' },
  { gbom: 'DEV-GBOM-1002', bomThPn: 'DEV-PRD-1002', materialNo: 'DEV-MAT-0201', bomMatrNo: 'DEV-BOM-MAT-01', mbomNo: 'DEV-MBOM-1002', processNo: 'DEV-OP-010', cNo: 'DEV-C01', ftNo: 'DEV-FT01' },
]

const inputText = ref('DEV-GBOM-1001\r\nDEV-GBOM-1002')
const headers = ref<GbomHeaderRow[]>([])
const details = ref<GbomDetailRow[]>([])
const selectedHeaderKey = ref('')
const selectedGbom = ref('')
const devAllowed = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo?.trim()))
const notice = ref('DEV 使用合成 GBOM 資料；查詢與匯出不連 Oracle 或正式 API。')
const error = ref('')
const batchProgress = ref('')
const queryKeys = computed(() => [...new Set(inputText.value.split(/\r?\n/).map((value) => value.trim().toUpperCase()).filter(Boolean))])
function headerKey(row: GbomHeaderRow): string { return JSON.stringify([row.gbom, row.mbomNo, row.processNo]) }
function resetResults(): void { headers.value = []; details.value = []; selectedHeaderKey.value = ''; selectedGbom.value = ''; error.value = ''; batchProgress.value = ''; notice.value = 'DEV 使用合成 GBOM 資料；查詢與匯出不連 Oracle 或正式 API。' }
watch(inputText, resetResults, { flush: 'sync' })
watch(() => [props.developmentPreview, props.currentUserNo] as const, () => {
  resetResults()
  inputText.value = 'DEV-GBOM-1001\r\nDEV-GBOM-1002'
  notice.value = 'DEV 使用合成 GBOM 資料；查詢與匯出不連 Oracle 或正式 API。'
}, { flush: 'sync' })

function loadDetails(header: GbomHeaderRow): void {
  if (!devAllowed.value || !headers.value.includes(header)) return
  selectedGbom.value = header.gbom
  selectedHeaderKey.value = headerKey(header)
  details.value = detailFixtures.filter((row) => row.gbom === header.gbom && row.mbomNo === header.mbomNo && row.processNo === header.processNo)
}

function search(): void {
  error.value = ''
  batchProgress.value = ''
  if (!devAllowed.value) {
    headers.value = []
    details.value = []
    error.value = '正式 GBOM 查詢 API 尚未接入。'
    return
  }
  const keys = queryKeys.value
  if (!keys.length) {
    headers.value = []
    details.value = []
    selectedGbom.value = ''
    error.value = '請輸入一個或多個 GBOM，每行一筆。'
    return
  }
  headers.value = keys.flatMap((key) => fixtures.filter((row) => row.gbom.toUpperCase() === key.toUpperCase()))
  if (!headers.value.length) {
    details.value = []
    selectedGbom.value = ''
    error.value = 'DEV 假資料沒有符合的 GBOM。'
    return
  }
  loadDetails(headers.value[0])
  notice.value = `查詢 ${keys.length} 個 GBOM，取得 ${headers.value.length} 筆主清單。`
}

function csvCell(value: unknown): string {
  const text = String(value ?? '')
  return `"${text.replaceAll('"', '""')}"`
}

function downloadCsv(fileName: string, blocks: string[][]): void {
  const content = `\uFEFF${blocks.map((block) => block.map((line) => line).join('\r\n')).join('\r\n\r\n')}`
  const url = URL.createObjectURL(new Blob([content], { type: 'text/csv;charset=utf-8' }))
  const anchor = document.createElement('a')
  anchor.href = url
  anchor.download = fileName
  anchor.click()
  window.setTimeout(() => URL.revokeObjectURL(url), 1000)
}

function currentCsvBlock(headerRows: GbomHeaderRow[], detailRows: GbomDetailRow[], title: string): string[] {
  return [
    csvCell(`GBOM HEADER · ${title}`),
    [csvCell('GBOM'), csvCell('MBOMNO'), csvCell('PROCESSNO')].join(','),
    ...headerRows.map((row) => [row.gbom, row.mbomNo, row.processNo].map(csvCell).join(',')),
    '',
    csvCell(`GBOM DETAIL · ${title}`),
    ['GBOM', 'BOM_TH_PN', 'MATERIALNO', 'BOM_MATRNO', 'MBOMNO', 'PROCESSNO', 'C_NO', 'FT_NO'].map(csvCell).join(','),
    ...detailRows.map((row) => [row.gbom, row.bomThPn, row.materialNo, row.bomMatrNo, row.mbomNo, row.processNo, row.cNo, row.ftNo].map(csvCell).join(',')),
  ]
}

function exportCurrent(): void {
  error.value = ''
  if (!devAllowed.value || !selectedHeaderKey.value || !selectedGbom.value || !headers.value.length) {
    error.value = '請先查詢並選取 GBOM。'
    return
  }
  downloadCsv(`${selectedGbom.value}_GBOM_DEV.csv`, [currentCsvBlock(headers.value.filter((row) => headerKey(row) === selectedHeaderKey.value), details.value, selectedGbom.value)])
  notice.value = `已下載 ${selectedGbom.value} 所選列 DEV CSV；正式程式輸出 Excel 活頁簿。`
}

function exportBatch(): void {
  error.value = ''
  const keys = queryKeys.value
  if (!devAllowed.value || !keys.length) {
    error.value = devAllowed.value ? '請輸入一個或多個 GBOM，每行一筆。' : '正式 GBOM 匯出 API 尚未接入。'
    return
  }
  const blocks: string[][] = []
  let completed = 0
  keys.forEach((key, index) => {
    const rows = fixtures.filter((row) => row.gbom.toUpperCase() === key.toUpperCase())
    if (rows.length) {
      const gbom = rows[0].gbom
      blocks.push(currentCsvBlock(rows, detailFixtures.filter((row) => row.gbom === gbom), gbom))
      completed += 1
    }
    batchProgress.value = `${index + 1} / ${keys.length}`
  })
  if (!blocks.length) {
    error.value = 'DEV 假資料沒有符合的 GBOM。'
    return
  }
  downloadCsv(`GBOM_Batch_DEV_${completed}.csv`, blocks)
  notice.value = `批次處理 ${keys.length} 個 GBOM，輸出 ${completed} 個有資料的 GBOM。DEV 以單一 CSV 分段下載。`
}
</script>

<template>
  <section class="gbom-export-page">
    <header class="gbom-export-header">
      <div><p class="eyebrow">PRD · GBOM</p><h1>產品 GBOM 資料匯出</h1><p>依 GBOM 查詢主清單與明細，支援單筆及多筆匯出。</p></div>
      <button type="button" @click="emit('close')">返回</button>
    </header>

    <p v-if="devAllowed" class="gbom-export-notice">{{ notice }}</p>
    <p v-if="!devAllowed" class="gbom-export-warning">正式 API 尚未接入；目前只提供 DEV 假資料預覽。</p>
    <p v-if="error" class="gbom-export-error" role="alert">{{ error }}</p>

    <template v-if="devAllowed">
    <section class="gbom-export-query">
      <label for="gbom-export-input">GBOM（每行一筆）</label>
      <textarea id="gbom-export-input" v-model="inputText" rows="4" placeholder="輸入 GBOM，每行一筆" :disabled="!devAllowed" />
      <div class="gbom-export-actions">
        <button class="primary" type="button" :disabled="!devAllowed" @click="search">查詢</button>
        <button type="button" :disabled="!devAllowed || !selectedGbom" @click="exportCurrent">匯出選取列</button>
        <button type="button" :disabled="!devAllowed || !queryKeys.length" @click="exportBatch">批次匯出</button>
        <span v-if="batchProgress" class="gbom-export-progress">批次進度 {{ batchProgress }}</span>
      </div>
    </section>

    <section class="gbom-export-grid">
      <header><div><h2>GBOM 主清單</h2><small>Core SQL 片段可確認 MBOMNO、PROCESSNO；DEV 其餘資料均為合成值。</small></div><span>{{ headers.length }} 筆</span></header>
      <div class="gbom-export-table"><table><thead><tr><th>GBOM</th><th>MBOMNO</th><th>PROCESSNO</th></tr></thead><tbody>
        <tr v-for="(row, index) in headers" :key="`${row.gbom}-${row.processNo}-${index}`" :class="{ selected: selectedHeaderKey === headerKey(row) }" @click="loadDetails(row)"><td>{{ row.gbom }}</td><td>{{ row.mbomNo }}</td><td>{{ row.processNo }}</td></tr>
        <tr v-if="!headers.length"><td colspan="3" class="empty">查詢後顯示 GBOM 主清單。</td></tr>
      </tbody></table></div>
    </section>

    <section class="gbom-export-grid">
      <header><div><h2>GBOM 明細</h2><small>{{ selectedGbom || '請先選取主清單列' }} · 欄位依 deployed executable 的 SQL literals 反射整理，尚待同版原始碼核實。</small></div><span>{{ details.length }} 筆</span></header>
      <div class="gbom-export-table"><table><thead><tr><th>GBOM</th><th>BOM_TH_PN</th><th>MATERIALNO</th><th>BOM_MATRNO</th><th>MBOMNO</th><th>PROCESSNO</th><th>C_NO</th><th>FT_NO</th></tr></thead><tbody>
        <tr v-for="(row, index) in details" :key="`${row.gbom}-${row.materialNo}-${row.processNo}-${index}`"><td>{{ row.gbom }}</td><td>{{ row.bomThPn }}</td><td>{{ row.materialNo }}</td><td>{{ row.bomMatrNo }}</td><td>{{ row.mbomNo }}</td><td>{{ row.processNo }}</td><td>{{ row.cNo }}</td><td>{{ row.ftNo }}</td></tr>
        <tr v-if="!details.length"><td colspan="8" class="empty">選取 GBOM 主清單後顯示明細。</td></tr>
      </tbody></table></div>
    </section>

    <aside class="gbom-export-handoff"><strong>DEV 界線：</strong>假資料及匯出皆在瀏覽器完成。來源程式由 WIPGBOMExport.exe 直接呼叫 Oracle ODP.NET；公司端沒有受保護的 Oracle profile，本頁不連 Oracle，亦不建立正式 API、schema 或 CREATE SQL。</aside>
    </template>
  </section>
</template>

<style scoped>
.gbom-export-page{min-height:100%;padding:22px;background:#f4f6f9;color:#26384c;font:14px/1.45 "Segoe UI",sans-serif}.gbom-export-header,.gbom-export-grid>header{display:flex;justify-content:space-between;align-items:center;gap:14px}.gbom-export-header h1{margin:0;font-size:23px}.gbom-export-header p{margin:5px 0;color:#65758a}.eyebrow{font-size:11px;letter-spacing:.08em;text-transform:uppercase}.gbom-export-page button,.gbom-export-page textarea{font:inherit}.gbom-export-page button{border:1px solid #aeb9c7;border-radius:4px;background:#fff;color:#26394e;padding:7px 12px;cursor:pointer}.gbom-export-page button:disabled{opacity:.5;cursor:not-allowed}.gbom-export-page .primary{background:#1769aa;border-color:#1769aa;color:#fff}.gbom-export-notice,.gbom-export-warning,.gbom-export-error,.gbom-export-handoff{margin:12px 0;padding:10px 12px;border-radius:5px;background:#e9f2fc;color:#234e77}.gbom-export-warning{background:#fff6e5;color:#735311}.gbom-export-error{background:#fff0ee;color:#982c22}.gbom-export-query,.gbom-export-grid{margin-top:13px;padding:13px;background:#fff;border:1px solid #d5dce5;border-radius:6px}.gbom-export-query label{display:block;margin-bottom:6px;font-weight:600}.gbom-export-query textarea{display:block;width:min(600px,100%);padding:8px;border:1px solid #bac5d2;border-radius:4px;resize:vertical}.gbom-export-actions{display:flex;align-items:center;gap:8px;flex-wrap:wrap;margin-top:10px}.gbom-export-progress,.gbom-export-grid small{color:#6b7b8e}.gbom-export-grid h2{margin:0;font-size:16px}.gbom-export-grid small{display:block;margin-top:4px}.gbom-export-table{overflow:auto;margin-top:10px;max-height:36vh;border:1px solid #d9e0e8;border-radius:4px}.gbom-export-table table{width:100%;border-collapse:collapse;white-space:nowrap}.gbom-export-table th,.gbom-export-table td{padding:8px 10px;text-align:left;border-bottom:1px solid #e6eaf0}.gbom-export-table th{position:sticky;top:0;background:#f1f4f8;color:#4c5c6f}.gbom-export-table tbody tr{cursor:pointer}.gbom-export-table tbody tr:hover,.gbom-export-table tbody tr.selected{background:#eaf3ff}.gbom-export-table .empty{text-align:center;color:#7b8998;padding:18px}.gbom-export-handoff{margin-top:13px;background:#f0f2f5;color:#566579}@media(max-width:650px){.gbom-export-page{padding:12px}.gbom-export-header{align-items:flex-start}}
</style>
