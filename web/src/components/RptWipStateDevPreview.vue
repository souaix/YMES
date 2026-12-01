<script setup lang="ts">
import { computed, reactive, ref } from 'vue'

type Lot = { lotNo: string; baseLotNo: string; roNo: string; moNo: string; customerNo: string; productNo: string; productName: string; opNo: string; opName: string; opOrder: number; status: number; opStatus?: number; hotLot: boolean; psNo: string; qty: number; wipDate: string }
type Move = { lotNo: string; baseLotNo: string; roNo: string; moNo: string; customerNo: string; productNo: string; opNo: string; opName: string; opOrder: number; hotLot: boolean; psNo: string; qty: number; endTime: string }
type Metric = 'WIP' | 'CUMWIP' | 'Move' | 'Hold'
type DrillTarget = { productNo: string; opNo: string; opOrder: number | null; metric: Metric } | null
const emit = defineEmits<{ close: [] }>()
const lots: Lot[] = [
  { lotNo:'LOT-3101-01',baseLotNo:'BL-3101-A',roNo:'RO-2611201',moNo:'MO-2612301',customerNo:'C-1008',productNo:'AX410',productName:'電源控制模組',opNo:'OP-110',opName:'錫膏印刷',opOrder:10,status:1,hotLot:true,psNo:'PS-SMT',qty:480.5,wipDate:'2026-12-02T07:45' },
  { lotNo:'LOT-3101-02',baseLotNo:'BL-3101-A',roNo:'RO-2611201',moNo:'MO-2612301',customerNo:'C-1008',productNo:'AX410',productName:'電源控制模組',opNo:'OP-110',opName:'錫膏印刷',opOrder:10,status:3,hotLot:true,psNo:'PS-SMT',qty:12,wipDate:'2026-12-02T07:58' },
  { lotNo:'LOT-3102-01',baseLotNo:'BL-3102-A',roNo:'RO-2611202',moNo:'MO-2612302',customerNo:'C-1008',productNo:'AX410',productName:'電源控制模組',opNo:'OP-120',opName:'SMT 貼片',opOrder:20,status:0,hotLot:false,psNo:'PS-SMT',qty:452.5,wipDate:'2026-12-02T08:05' },
  { lotNo:'LOT-3103-01',baseLotNo:'BL-3103-B',roNo:'RO-2611210',moNo:'MO-2612310',customerNo:'C-2031',productNo:'BX220',productName:'光學感測板',opNo:'OP-510',opName:'組裝',opOrder:10,status:2,hotLot:false,psNo:'PS-ASSY',qty:128,wipDate:'2026-12-02T07:38' },
  { lotNo:'LOT-3103-02',baseLotNo:'BL-3103-B',roNo:'RO-2611210',moNo:'MO-2612310',customerNo:'C-2031',productNo:'BX220',productName:'光學感測板',opNo:'OP-520',opName:'回焊',opOrder:20,status:1,hotLot:false,psNo:'PS-ASSY',qty:126,wipDate:'2026-12-02T08:14' },
  { lotNo:'LOT-3104-01',baseLotNo:'BL-3104-C',roNo:'RO-2611222',moNo:'MO-2612322',customerNo:'C-0310',productNo:'CX105',productName:'介面基板',opNo:'OP-110',opName:'錫膏印刷',opOrder:10,status:31,hotLot:false,psNo:'PS-SMT',qty:300,wipDate:'2026-12-02T08:20' },
  { lotNo:'LOT-3105-01',baseLotNo:'BL-3105-D',roNo:'RO-2611238',moNo:'MO-2612338',customerNo:'C-2031',productNo:'DX008',productName:'控制繼電器',opNo:'OP-330',opName:'功能測試',opOrder:10,status:11,hotLot:true,psNo:'PS-TEST',qty:75,wipDate:'2026-12-02T08:25' },
  { lotNo:'LOT-3106-01',baseLotNo:'BL-3106-D',roNo:'RO-2611238',moNo:'MO-2612338',customerNo:'C-2031',productNo:'DX008',productName:'控制繼電器',opNo:'OP-330',opName:'功能測試',opOrder:10,status:12,hotLot:false,psNo:'PS-TEST',qty:8,wipDate:'2026-12-02T08:25' },
]
const moves: Move[] = [
  { lotNo:'LOT-3101-00',baseLotNo:'BL-3101-A',roNo:'RO-2611201',moNo:'MO-2612301',customerNo:'C-1008',productNo:'AX410',opNo:'OP-100',opName:'備料檢查',opOrder:5,hotLot:true,psNo:'PS-SMT',qty:500,endTime:'2026-12-02T07:42' },
  { lotNo:'LOT-3099-03',baseLotNo:'BL-3099-A',roNo:'RO-2611191',moNo:'MO-2612291',customerNo:'C-1008',productNo:'AX410',opNo:'OP-110',opName:'錫膏印刷',opOrder:10,hotLot:false,psNo:'PS-SMT',qty:220,endTime:'2026-12-02T08:02' },
  { lotNo:'LOT-3098-01',baseLotNo:'BL-3098-B',roNo:'RO-2611188',moNo:'MO-2612288',customerNo:'C-2031',productNo:'BX220',opNo:'OP-510',opName:'組裝',opOrder:10,hotLot:false,psNo:'PS-ASSY',qty:100,endTime:'2026-12-02T08:35' },
  { lotNo:'LOT-3100-04',baseLotNo:'BL-3100-D',roNo:'RO-2611198',moNo:'MO-2612298',customerNo:'C-2031',productNo:'DX008',opNo:'OP-330',opName:'功能測試',opOrder:10,hotLot:true,psNo:'PS-TEST',qty:60,endTime:'2026-12-02T06:50' },
]
const statusOptions = [{code:0,label:'Queue'},{code:1,label:'Run'},{code:2,label:'Wait'},{code:3,label:'Hold'},{code:4,label:'Complete'},{code:11,label:'Inv'},{code:12,label:'ScrapInv'},{code:99,label:'TurnInvClosed'}]
const filter = reactive({ customerNo:'', productNo:'', roNo:'', lotNo:'', moNo:'', psNo:'' })
const filterKeys: (keyof typeof filter)[] = ['customerNo','productNo','roNo','lotNo','moNo','psNo']
const selectedStatus = ref<number[]>([])
const selectedHot = ref<string[]>([])
function toLocalInput(value:Date) { const pad=(n:number)=>String(n).padStart(2,'0'); return `${value.getFullYear()}-${pad(value.getMonth()+1)}-${pad(value.getDate())}T${pad(value.getHours())}:${pad(value.getMinutes())}` }
const now = new Date()
const defaultStart = new Date(now)
defaultStart.setHours(7,30,0,0)
if (now < defaultStart) defaultStart.setDate(defaultStart.getDate()-1)
const queryDates = reactive({ from:toLocalInput(defaultStart), to:toLocalInput(now) })
const rows = ref<Record<string, unknown>[]>([])
const products = ref<string[]>([])
const opMeta = ref<Record<string,{name:string;order:number}>>({})
const hasQueried = ref(false)
const notice = ref('日期範圍必填；WIP 為目前現況，Move 為區間內完工數。')
const error = ref('')
const picker = ref<keyof typeof filter | null>(null)
const pickerSelection = ref<string[]>([])
const drill = ref<DrillTarget>(null)
const available: Record<keyof typeof filter, string[]> = { customerNo:['C-1008','C-2031','C-0310'],productNo:['AX410','BX220','CX105','DX008'],roNo:['RO-2611201','RO-2611202','RO-2611210','RO-2611222','RO-2611238'],lotNo:[],moNo:['MO-2612301','MO-2612302','MO-2612310','MO-2612322','MO-2612338'],psNo:['PS-SMT','PS-ASSY','PS-TEST'] }
const pickerChoices = computed(() => picker.value ? available[picker.value] : [])
function matchesLotFilters(row: Lot) {
  const matches=(value:string, selected:string) => !selected || selected.split(',').includes(value)
  const likePattern=filter.lotNo ? new RegExp(`^${filter.lotNo.replace(/[.*+?^${}()|[\]\\]/g,'\\$&').replace(/%/g,'.*').replace(/_/g,'.')}$`,'i') : null
  return matches(row.customerNo,filter.customerNo)&&matches(row.productNo,filter.productNo)&&matches(row.roNo,filter.roNo)&&matches(row.moNo,filter.moNo)&&(!likePattern||likePattern.test(row.baseLotNo))&&matches(row.psNo,filter.psNo)
}
function matchesMoveFilters(row: Move) {
  const matches=(value:string, selected:string) => !selected || selected.split(',').includes(value)
  const likePattern=filter.lotNo ? new RegExp(`^${filter.lotNo.replace(/[.*+?^${}()|[\]\\]/g,'\\$&').replace(/%/g,'.*').replace(/_/g,'.')}$`,'i') : null
  return matches(row.customerNo,filter.customerNo)&&matches(row.productNo,filter.productNo)&&matches(row.roNo,filter.roNo)&&matches(row.moNo,filter.moNo)&&(!likePattern||likePattern.test(row.baseLotNo))&&matches(row.psNo,filter.psNo)
}
const detailRows = computed(() => {
  if (!drill.value) return []
  const target = drill.value
  if (target.metric === 'Move') return moves.filter((row) => matchesMoveFilters(row) && (target.opNo === 'Total' || row.opNo === target.opNo) && (target.productNo === 'Total' || row.productNo === target.productNo) && new Date(row.endTime) > new Date(queryDates.from) && new Date(row.endTime) < new Date(queryDates.to))
  return lots.filter((row) => matchesLotFilters(row) && (target.metric === 'Hold' ? row.status === 3 : (!selectedStatus.value.length || selectedStatus.value.includes(row.status))) && (!selectedHot.value.length || selectedHot.value.includes(row.hotLot?'1':'0')) && (target.opNo === 'Total' || row.opNo === target.opNo) && (target.productNo === 'Total' || row.productNo === target.productNo) && (target.metric !== 'Hold' || row.status === 3) && ![11,12].includes(row.status) && (row.opStatus ?? 0) === 0)
})
function selectLookup(key:keyof typeof filter, values:string[]) { filter[key]=values.join(','); picker.value=null }
function openLookup(key:keyof typeof filter) { picker.value=key; pickerSelection.value=filter[key].split(',').filter(Boolean) }
function applyQuery() {
  error.value=''
  if (!queryDates.from || !queryDates.to || new Date(queryDates.from) >= new Date(queryDates.to)) { error.value='Start DateTime 與 End DateTime 必填，且起始時間須早於結束時間。'; return }
  const base=lots.filter((row)=>matchesLotFilters(row)&&(!selectedStatus.value.length||selectedStatus.value.includes(row.status))&&(!selectedHot.value.length||selectedHot.value.includes(row.hotLot?'1':'0')))
  const out=moves.filter((row)=>matchesMoveFilters(row)&&(!selectedHot.value.length||selectedHot.value.includes(row.hotLot?'1':'0'))&&new Date(row.endTime)>new Date(queryDates.from)&&new Date(row.endTime)<new Date(queryDates.to))
  const statusWip=base
  const opKeys=[...new Set([...statusWip.map((r)=>r.opNo),...out.map((r)=>r.opNo)])]
  const productKeys=[...new Set([...statusWip.map((r)=>r.productNo),...out.map((r)=>r.productNo)])].sort()
  const meta:Record<string,{name:string;order:number}>={}
  for(const r of [...statusWip,...out]) meta[r.opNo]={name:r.opName,order:r.opOrder}
  const opOrders=[...new Set(opKeys)].sort((a,b)=>meta[a].order-meta[b].order)
  const built=opOrders.map((opNo)=>{
    const row:Record<string,unknown>={opNo,opName:meta[opNo].name,opOrder:meta[opNo].order,Total_WIP:0,Total_CUMWIP:0,Total_Move:0,Total_Hold:0}
    for(const product of productKeys) for(const metric of ['WIP','CUMWIP','Move','Hold']) row[`${product}_${metric}`]=0
    for(const lot of statusWip.filter((r)=>r.opNo===opNo)){ row.Total_WIP=Number(row.Total_WIP)+lot.qty; row[`${lot.productNo}_WIP`]=Number(row[`${lot.productNo}_WIP`])+lot.qty; if(lot.status===3){row.Total_Hold=Number(row.Total_Hold)+lot.qty;row[`${lot.productNo}_Hold`]=Number(row[`${lot.productNo}_Hold`])+lot.qty} }
    for(const move of out.filter((r)=>r.opNo===opNo)){row.Total_Move=Number(row.Total_Move)+move.qty;row[`${move.productNo}_Move`]=Number(row[`${move.productNo}_Move`])+move.qty}
    return row
  })
  const vbInteger=(value:number)=>{const floor=Math.floor(value);const fraction=value-floor;return fraction<.5?floor:fraction>.5?floor+1:(floor%2===0?floor:floor+1)}
  for(let i=built.length-1;i>=0;i--){ built[i].Total_CUMWIP=i===built.length-1?Number(built[i].Total_WIP):vbInteger(Number(built[i+1].Total_CUMWIP))+vbInteger(Number(built[i].Total_WIP)); for(const product of productKeys) built[i][`${product}_CUMWIP`]=i===built.length-1?Number(built[i][`${product}_WIP`]):vbInteger(Number(built[i+1][`${product}_CUMWIP`]))+vbInteger(Number(built[i][`${product}_WIP`])) }
  const total:Record<string,unknown>={opNo:'Total',opName:'Total',opOrder:'Total',Total_WIP:0,Total_CUMWIP:0,Total_Move:0,Total_Hold:0}
  for(const product of productKeys) for(const metric of ['WIP','CUMWIP','Move','Hold']) total[`${product}_${metric}`]=0
  for(const row of built) for(const key of Object.keys(total)) if(key in row&&key!=='opNo'&&key!=='opName'&&key!=='opOrder'&&!key.includes('CUMWIP')) total[key]=Number(total[key])+Number(row[key])
  rows.value=[...built,total]; products.value=productKeys; opMeta.value=meta; hasQueried.value=true
  notice.value=`完成：${base.length} 筆在製批狀態、${out.length} 筆完工歷程假資料。`
}
function metricFor(key:string):Metric|null { const v=key.slice(key.lastIndexOf('_')+1); return ['WIP','CUMWIP','Move','Hold'].includes(v)?v as Metric:null }
function openDrill(row:Record<string,unknown>,key:string) { const metric=metricFor(key); const value=Number(row[key]??0); if(!metric||!value||metric==='CUMWIP') return; const productNo=key.startsWith('Total_')?'Total':key.slice(0,key.length-metric.length-1); drill.value={productNo,opNo:String(row.opNo),opOrder:row.opOrder==='Total'?null:Number(row.opOrder),metric} }
function quantity(value:unknown) { return Number(value??0).toLocaleString('en-US',{maximumFractionDigits:4}) }
</script>

<template>
  <main class="rt304-page">
    <header class="page-head"><div><p class="eyebrow">RPT / RT304 · DEV 假資料</p><h1>產品作業站現況查詢</h1><p>按作業站彙總各產品現況、累計在製、區間完工與異常數</p></div><button class="quiet" type="button" @click="emit('close')">返回 MES</button></header>
    <aside class="fixture"><strong>DEV fixture</strong><span>僅合成資料。WIP 為目前狀態；日期範圍用於 Move 完工數及明細。</span></aside>
    <section class="criteria"><div class="filters"><label v-for="key in filterKeys" :key="key">{{({customerNo:'Customer No',productNo:'Product No',roNo:'RO No',lotNo:'Base Lot No',moNo:'MO No',psNo:'PS No'})[key]}}<span><input v-model="filter[key]" :placeholder="key==='lotNo'?'SQL LIKE pattern':'多選代碼，以逗號分隔'"><button v-if="key!=='lotNo'" class="lookup" type="button" @click="openLookup(key)">選取</button></span></label></div>
      <div class="checks"><fieldset><legend>Status（不勾選表示不限）</legend><label v-for="s in statusOptions" :key="s.code"><input v-model="selectedStatus" type="checkbox" :value="s.code">{{s.label}}</label></fieldset><fieldset><legend>Hot Lot</legend><label><input v-model="selectedHot" type="checkbox" value="1">Hot</label><label><input v-model="selectedHot" type="checkbox" value="0">Normal</label></fieldset></div>
      <div class="date-row"><label>Start DateTime<input v-model="queryDates.from" type="datetime-local"></label><label>End DateTime<input v-model="queryDates.to" type="datetime-local"></label><button class="primary" type="button" @click="applyQuery">Query</button><span :class="{error}">{{error||notice}}</span></div></section>
    <section class="report"><header><div><h2>WIP</h2><p>按 OP Order 遞增；點選非零 WIP／Move／Hold 儲存格查看明細。</p></div><strong>{{rows.length?rows.length-1:0}} 個作業站</strong></header>
      <div v-if="!hasQueried" class="empty">設定條件與日期後查詢。</div><div v-else-if="!rows.length" class="empty">沒有符合條件的資料。</div><div v-else class="table-scroll"><table><thead><tr><th>OP Order</th><th>OP No</th><th>OP Name</th><th>Total<br>WIP</th><th>Total<br>CUMWIP</th><th>Total<br>Move</th><th>Total<br>Hold</th><template v-for="p in products" :key="p"><th>{{p}}<small>WIP</small></th><th>{{p}}<small>CUMWIP</small></th><th>{{p}}<small>Move</small></th><th>{{p}}<small>Hold</small></th></template></tr></thead><tbody><tr v-for="(row,index) in rows" :key="String(row.opNo)" :class="{total:row.opNo==='Total',stripe:index%2===1}"><td>{{row.opOrder==='Total'?'':row.opOrder}}</td><td>{{row.opNo}}</td><td>{{row.opName}}</td><td class="total-col" @click="openDrill(row,'Total_WIP')">{{quantity(row.Total_WIP)}}</td><td class="total-col">{{quantity(row.Total_CUMWIP)}}</td><td class="total-col" @click="openDrill(row,'Total_Move')">{{quantity(row.Total_Move)}}</td><td class="total-col" @click="openDrill(row,'Total_Hold')">{{quantity(row.Total_Hold)}}</td><template v-for="p in products" :key="p"><td @click="openDrill(row,`${p}_WIP`)">{{quantity(row[`${p}_WIP`])}}</td><td>{{quantity(row[`${p}_CUMWIP`])}}</td><td @click="openDrill(row,`${p}_Move`)">{{quantity(row[`${p}_Move`])}}</td><td @click="openDrill(row,`${p}_Hold`)">{{quantity(row[`${p}_Hold`])}}</td></template></tr></tbody></table></div>
    </section>
    <div v-if="picker" class="overlay" @click.self="picker=null"><section class="dialog"><header><h2>選取 {{picker}}</h2><button class="quiet" type="button" @click="picker=null">關閉</button></header><label v-for="value in pickerChoices" :key="value" class="option"><input v-model="pickerSelection" type="checkbox" :value="value">{{value}}</label><footer><button class="primary" type="button" @click="selectLookup(picker!,pickerSelection)">套用選取</button></footer></section></div>
    <div v-if="drill" class="overlay" @click.self="drill=null"><section class="dialog wide"><header><div><p class="eyebrow">{{drill.metric}} DETAIL</p><h2>{{drill.productNo}} · {{drill.opNo}}</h2></div><button class="quiet" type="button" @click="drill=null">關閉</button></header><div class="table-scroll"><table><thead><tr><th>Lot No</th><th>MO No</th><th>RO No</th><th>Product</th><th>Customer</th><th>Qty</th><th>{{drill.metric==='Move'?'End Time':'Status'}}</th></tr></thead><tbody><tr v-for="row in detailRows" :key="`${row.lotNo}-${'endTime' in row?row.endTime:row.status}`"><td>{{row.lotNo}}</td><td>{{row.moNo}}</td><td>{{row.roNo}}</td><td>{{row.productNo}}</td><td>{{row.customerNo}}</td><td>{{quantity(row.qty)}}</td><td>{{'endTime' in row?row.endTime:(statusOptions.find(s=>s.code===row.status)?.label??row.status)}}</td></tr></tbody></table></div><p v-if="!detailRows.length" class="empty">沒有可展開的假資料明細。</p></section></div>
  </main>
</template>

<style scoped>
.rt304-page{box-sizing:border-box;min-height:100%;overflow:auto;padding:16px clamp(12px,2vw,28px);background:#f2f4f6;color:#25313a;font:12px/1.4 "Segoe UI",Arial,sans-serif}.page-head,.report>header,.date-row,.dialog header{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-head{max-width:1600px;margin:0 auto 12px}.page-head h1{margin:2px 0;font-size:21px}.page-head p,.report header p{margin:0;color:#697783}.eyebrow{margin:0;color:#11796f;font-size:10px;font-weight:800;letter-spacing:.12em}.fixture,.criteria,.report{max-width:1600px;margin:0 auto 11px;border:1px solid #d8e0e5;border-radius:6px;background:#fff}.fixture{display:flex;gap:8px;padding:8px 11px;color:#586873;background:#eef8f5}.fixture strong{color:#14796f}.criteria{padding:12px}.filters{display:grid;grid-template-columns:repeat(3,minmax(210px,1fr));gap:8px 14px}.filters label,.date-row label{display:grid;gap:4px;color:#44535e}.filters label span{display:flex;gap:5px}.filters input:not([type=checkbox]),.date-row input{box-sizing:border-box;min-width:0;height:30px;padding:4px 7px;border:1px solid #cbd4da;border-radius:4px;font:inherit}.lookup,.quiet,.primary{min-height:30px;padding:4px 10px;border:1px solid #cbd4da;border-radius:4px;background:#fff;color:#3b4a54;cursor:pointer;font:inherit}.primary{border-color:#11796f;background:#11796f;color:#fff;font-weight:700}.checks{display:flex;gap:12px;margin-top:8px}.checks fieldset{display:flex;flex-wrap:wrap;gap:4px 10px;margin:0;padding:5px 9px;border:1px solid #e0e6ea;border-radius:4px}.checks legend{padding:0 4px;color:#64727b}.checks label{white-space:nowrap}input[type=checkbox]{accent-color:#13796f}.date-row{justify-content:flex-start;flex-wrap:wrap;margin-top:9px}.date-row label{grid-template-columns:auto auto;align-items:center;gap:7px}.date-row span{flex:1;color:#687780}.error{color:#b42318!important}.report{padding:12px}.report>header{margin-bottom:9px}.report h2,.dialog h2{margin:0;font-size:15px}.report>header>strong{color:#64727b}.empty{padding:25px;text-align:center;color:#7b8790}.table-scroll{overflow:auto;max-height:55vh;border:1px solid #e2e7ea}table{width:100%;border-collapse:separate;border-spacing:0;white-space:nowrap}th,td{padding:7px 9px;border-right:1px solid #e7ebee;border-bottom:1px solid #e7ebee;text-align:right}th{position:sticky;top:0;z-index:1;background:#e8eef1;color:#33434d;text-align:center}th:nth-child(-n+3),td:nth-child(-n+3){text-align:left}th small{display:block;color:#687780;font-weight:400}td{font-variant-numeric:tabular-nums;cursor:pointer}td:nth-child(-n+3){cursor:default}.total-col{background:#f9d8d8}.stripe{background:#f4f6f7}.total{font-weight:700;background:#eef2f4}.overlay{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:18px;background:#17232f66}.dialog{width:min(520px,96vw);max-height:85vh;overflow:auto;padding:15px;border-radius:7px;background:white;box-shadow:0 18px 55px #16232f38}.dialog.wide{width:min(1050px,96vw)}.dialog header{margin-bottom:11px}.option{display:flex;gap:7px;padding:5px;border-bottom:1px solid #eef0f2}.dialog footer{display:flex;justify-content:flex-end;margin-top:10px}.dialog .table-scroll{max-height:60vh}@media(max-width:850px){.filters{grid-template-columns:1fr}.page-head,.report>header{align-items:flex-start;flex-direction:column}.date-row{align-items:flex-start}}
</style>
