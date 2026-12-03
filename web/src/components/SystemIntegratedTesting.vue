<script setup lang="ts">
import { computed, defineAsyncComponent } from 'vue'

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview && !!props.currentUserNo.trim())
const DevelopmentPreview = import.meta.env.DEV ? defineAsyncComponent(() => import('./SystemIntegratedTestingDevPreview.vue')) : null
</script>

<template>
  <component :is="DevelopmentPreview" v-if="usesDevelopmentPreview && DevelopmentPreview" :key="props.currentUserNo.trim()" @close="emit('close')" />
  <section v-else class="integrated-testing-unavailable">
    <p class="eyebrow">SYS / SS513</p>
    <h1>外部集成測試</h1>
    <p>正式頁面尚未接入受控的整合測試服務。此功能可能呼叫外部 Web Service、執行測試資料 SQL 或反轉 Lot；不會在正式頁直接執行。</p>
    <button type="button" @click="emit('close')">返回</button>
  </section>
</template>

<style scoped>
.integrated-testing-unavailable{max-width:760px;margin:3rem auto;padding:2rem;color:#1f2937;background:#fff;border:1px solid #d7dee8;border-radius:12px}.eyebrow{color:#337c85;font-size:11px;font-weight:800;letter-spacing:.14em}.integrated-testing-unavailable button{margin-top:14px;border:1px solid #cad6df;border-radius:8px;padding:9px 16px;background:#fff;cursor:pointer}
</style>
