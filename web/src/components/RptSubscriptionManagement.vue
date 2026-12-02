<script setup lang="ts">
import { computed, defineAsyncComponent } from 'vue'

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: 'DEV-USER' })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const DevelopmentPreview = import.meta.env.DEV ? defineAsyncComponent(() => import('./RptSubscriptionManagementDevPreview.vue')) : null
</script>

<template>
  <component :is="DevelopmentPreview" v-if="usesDevelopmentPreview && DevelopmentPreview" :current-user-no="props.currentUserNo" @close="emit('close')" />
  <section v-else class="rt707-unavailable">
    <p class="eyebrow">RPT / RT707</p>
    <h1>訂閱管理</h1>
    <p>正式訂閱 API 尚未接線。DEV 預覽只使用本頁合成訂閱資料。</p>
    <button type="button" @click="emit('close')">返回</button>
  </section>
</template>

<style scoped>
.rt707-unavailable{max-width:720px;margin:3rem auto;padding:2rem;color:#1f2937;background:#fff;border:1px solid #d7dee8;border-radius:16px}.eyebrow{color:#0f766e;font-size:.75rem;font-weight:800;letter-spacing:.12em}h1{margin:.45rem 0 .8rem;font-size:1.6rem}p{line-height:1.6}button{padding:.6rem 1rem;color:#fff;background:#0f766e;border:0;border-radius:8px;cursor:pointer}
</style>
