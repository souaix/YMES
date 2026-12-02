<script setup lang="ts">
import { computed, ref } from 'vue'

const emit = defineEmits<{ close: []; openFunction: [functionNo: string] }>()

interface Target {
  code: string
  label: string
  order: number
}

interface MethodRow {
  group: string
  sub: string
  order: number
}

interface FunctionEntry {
  functionNo: string
  label: string
  order: number
}

const targets: Target[] = [
  { code: 'PROCESS', label: '生產製程', order: 1 },
  { code: 'QUALITY', label: '產品品質', order: 2 },
  { code: 'REPORTING', label: '報表作業', order: 3 },
  { code: 'RESOURCE', label: '資源管理', order: 4 },
]

const methods: MethodRow[] = [
  { group: '生產分析', sub: '即時狀況', order: 1 },
  { group: '生產分析', sub: '週期趨勢', order: 2 },
  { group: '品質分析', sub: '產品良率', order: 3 },
  { group: '品質分析', sub: '不良原因', order: 4 },
  { group: '報表管理', sub: '報表查詢', order: 5 },
  { group: '報表管理', sub: '訂閱設定', order: 6 },
  { group: '報表管理', sub: '基本資料', order: 7 },
  { group: '資源分析', sub: '工單作業站資源', order: 8 },
  { group: '資源分析', sub: '產品作業站資源', order: 9 },
]

const functions: Record<string, FunctionEntry[]> = {
  'PROCESS|生產分析|即時狀況': [{ functionNo: 'ONLINE PRODUCTION', label: '產品產能', order: 1 }],
  'PROCESS|生產分析|週期趨勢': [{ functionNo: 'ONLINE CYCLETIME', label: '產品生產週期', order: 1 }],
  'PROCESS|品質分析|產品良率': [{ functionNo: 'ONLINE YIELD', label: '產品良率', order: 1 }],
  'QUALITY|品質分析|產品良率': [{ functionNo: 'ONLINE YIELD', label: '產品良率', order: 1 }],
  'QUALITY|品質分析|不良原因': [{ functionNo: 'ONLINE REASON TOP TEN', label: '十大不良原因', order: 1 }],
  'REPORTING|報表管理|報表查詢': [{ functionNo: 'SCRIPT REPORT', label: '描述語言報表', order: 1 }],
  'REPORTING|報表管理|訂閱設定': [{ functionNo: 'SUBSCRIPTION MANAGEMENT', label: '訂閱管理', order: 1 }],
  'REPORTING|報表管理|基本資料': [
    { functionNo: 'REPORT BASIS', label: '報表基本資料', order: 1 },
    { functionNo: 'REPORT PRINCIPLE', label: '報表原則設定', order: 2 },
    { functionNo: 'USER DEFINED REPORT', label: '使用者定義報表', order: 3 },
    { functionNo: 'RPT REPORT GROUP', label: '報表群組基本資料', order: 4 },
  ],
  'RESOURCE|資源分析|工單作業站資源': [{ functionNo: 'MO OPRESOURCE QUERY', label: '工單作業站資源檢視', order: 1 }],
  'RESOURCE|資源分析|產品作業站資源': [{ functionNo: 'PRODUCT OPRESOURCE QUERY', label: '產品作業站資源檢視', order: 1 }],
}

const searchText = ref('')
const normalizedSearch = computed(() => searchText.value.trim().toLocaleLowerCase())
const visibleMethods = computed(() => {
  if (!normalizedSearch.value) return methods
  return methods.filter((method) => {
    const rowText = `${method.group} ${method.sub}`.toLocaleLowerCase()
    return rowText.includes(normalizedSearch.value)
      || targets.some((target) => target.label.toLocaleLowerCase().includes(normalizedSearch.value)
        || getFunctions(target, method).some((entry) => `${entry.label} ${entry.functionNo}`.toLocaleLowerCase().includes(normalizedSearch.value)))
  })
})
const visibleTargets = computed(() => targets.filter((target) => visibleMethods.value.some((method) => getFunctions(target, method).length > 0)))
const functionCount = computed(() => visibleMethods.value.reduce((count, method) => count + visibleTargets.value.reduce((subtotal, target) => subtotal + getFunctions(target, method).length, 0), 0))

function getFunctions(target: Target, method: MethodRow): FunctionEntry[] {
  return [...(functions[`${target.code}|${method.group}|${method.sub}`] ?? [])].sort((left, right) => left.order - right.order)
}

function isGroupStart(index: number): boolean {
  return index === 0 || visibleMethods.value[index - 1].group !== visibleMethods.value[index].group
}

function groupSpan(index: number): number {
  const group = visibleMethods.value[index].group
  let count = 0
  for (let current = index; current < visibleMethods.value.length && visibleMethods.value[current].group === group; current += 1) count += 1
  return count
}
</script>

<template>
  <section class="rt708-page">
    <header class="page-head">
      <div>
        <p class="eyebrow">REPORT ENGINE / RT708</p>
        <h1>報表索引</h1>
        <p class="subtitle">依分析方法與對象快速開啟報表功能</p>
      </div>
      <button class="close-button" type="button" @click="emit('close')">返回</button>
    </header>

    <section class="map-card" aria-labelledby="report-map-title">
      <div class="map-toolbar">
        <div>
          <h2 id="report-map-title">分析功能索引</h2>
          <p>點選功能名稱可開啟對應的 YMES DEV 頁面。</p>
        </div>
        <label class="search-box">
          <span>搜尋索引</span>
          <input v-model="searchText" type="search" placeholder="方法、對象或功能名稱" autocomplete="off">
        </label>
      </div>

      <div class="matrix-scroll">
        <table class="map-matrix">
          <thead>
            <tr>
              <th class="method-heading" colspan="2">分析方法</th>
              <th v-for="target in visibleTargets" :key="target.code" class="target-heading">{{ target.label }}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(method, index) in visibleMethods" :key="`${method.group}-${method.sub}`">
              <th v-if="isGroupStart(index)" class="method-group" :rowspan="groupSpan(index)">{{ method.group }}</th>
              <th class="method-sub">{{ method.sub }}</th>
              <td v-for="target in visibleTargets" :key="target.code" class="function-cell">
                <ul v-if="getFunctions(target, method).length" class="function-list">
                  <li v-for="entry in getFunctions(target, method)" :key="entry.functionNo">
                    <button class="function-link" type="button" :title="`開啟 ${entry.functionNo}`" @click="emit('openFunction', entry.functionNo)">
                      {{ entry.label }}
                    </button>
                  </li>
                </ul>
                <span v-else class="empty-cell">—</span>
              </td>
            </tr>
            <tr v-if="!visibleMethods.length">
              <td class="empty-state" :colspan="Math.max(2, visibleTargets.length + 2)">沒有符合搜尋條件的索引。</td>
            </tr>
          </tbody>
        </table>
      </div>

      <footer class="map-footer">
        <span>顯示 {{ visibleMethods.length }} 個分析項目、{{ functionCount }} 個功能連結</span>
        <span>目前資料為 Vue DEV 合成範例，非 MESTEST 實際索引設定。</span>
      </footer>
    </section>
  </section>
</template>

<style scoped>
.rt708-page{min-height:100%;padding:24px 28px 32px;background:#f3f6fa;color:#182536}.page-head{display:flex;align-items:flex-start;justify-content:space-between;gap:20px;margin:0 auto 20px;max-width:1500px}.eyebrow{margin:0 0 6px;color:#0f766e;font-size:.72rem;font-weight:800;letter-spacing:.14em}.page-head h1{margin:0;font-size:1.65rem}.subtitle{margin:7px 0 0;color:#64748b}.close-button{padding:9px 16px;border:1px solid #cbd5e1;border-radius:9px;background:#fff;color:#334155;cursor:pointer}.map-card{max-width:1500px;margin:0 auto;padding:20px;background:#fff;border:1px solid #dbe3ed;border-radius:14px;box-shadow:0 8px 24px #0f172a0a}.map-toolbar{display:flex;justify-content:space-between;align-items:flex-end;gap:20px;margin-bottom:18px}.map-toolbar h2{margin:0;font-size:1.05rem}.map-toolbar p{margin:6px 0 0;color:#64748b;font-size:.88rem}.search-box{display:grid;gap:5px;min-width:min(330px,100%);color:#64748b;font-size:.78rem;font-weight:700}.search-box input{height:38px;padding:0 11px;border:1px solid #cbd5e1;border-radius:8px;font:inherit;font-weight:400;color:#1e293b}.matrix-scroll{overflow:auto;border:1px solid #dbe3ed;border-radius:10px}.map-matrix{width:100%;min-width:760px;border-collapse:separate;border-spacing:0}.map-matrix th,.map-matrix td{padding:13px 14px;border-right:1px solid #e2e8f0;border-bottom:1px solid #e2e8f0;text-align:left;vertical-align:top}.map-matrix tr>*:last-child{border-right:0}.map-matrix tbody tr:last-child>*{border-bottom:0}.map-matrix thead th{position:sticky;top:0;z-index:1;background:#f1f5f9;color:#334155;font-size:.82rem}.map-matrix .method-heading{width:250px}.map-matrix .method-group{width:120px;background:#f8fafc;color:#475569;font-size:.84rem}.map-matrix .method-sub{width:130px;color:#334155;font-size:.84rem;font-weight:600}.function-cell{min-width:170px}.function-list{display:grid;gap:6px;margin:0;padding:0;list-style:none}.function-link{padding:0;border:0;background:transparent;color:#0f766e;font:inherit;text-align:left;text-decoration:underline;text-underline-offset:3px;cursor:pointer}.function-link:hover{color:#115e59}.function-link:focus-visible,.close-button:focus-visible,.search-box input:focus-visible{outline:3px solid #5eead4;outline-offset:2px}.empty-cell{color:#c0c8d3}.empty-state{padding:30px!important;text-align:center!important;color:#64748b}.map-footer{display:flex;justify-content:space-between;gap:14px;margin-top:13px;color:#64748b;font-size:.77rem}.map-footer span:last-child{text-align:right}@media(max-width:760px){.rt708-page{padding:16px}.map-toolbar,.map-footer{align-items:stretch;flex-direction:column}.map-footer span:last-child{text-align:left}.search-box{min-width:0}}
</style>
