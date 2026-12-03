<script setup lang="ts">
import { computed, defineAsyncComponent, ref } from 'vue'

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), {
  developmentPreview: false,
  currentUserNo: '',
})
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview && !!props.currentUserNo.trim())
const DevelopmentPreview = import.meta.env.DEV ? defineAsyncComponent(() => import('./SystemDataArchiveDevPreview.vue')) : null
const preview = ref<{ confirmLeave: () => boolean } | null>(null)
function confirmLeave(): boolean { return !usesDevelopmentPreview.value || !preview.value || preview.value.confirmLeave() }
defineExpose({ confirmLeave })
</script>

<template>
  <component :is="DevelopmentPreview" v-if="usesDevelopmentPreview && DevelopmentPreview" ref="preview" :key="props.currentUserNo.trim()" :current-user-no="props.currentUserNo" @close="emit('close')" />
  <section v-else class="archive-unavailable">
    <p class="eyebrow">SYS / SS511</p>
    <h1>數據封存</h1>
    <p>正式封存 API 尚未接入。DEV 預覽只操作合成的表格、關聯與封存目標；封存、刪除和目的端修正按鈕都不會連線或修改資料。</p>
    <button type="button" @click="emit('close')">返回</button>
  </section>
</template>

<style scoped>
.archive-unavailable { max-width: 720px; margin: 3rem auto; padding: 2rem; color: #1f2937; background: #fff; border: 1px solid #d7dee8; border-radius: 12px; }
.eyebrow { color: #337c85; font-size: 11px; font-weight: 800; letter-spacing: .14em; }
.archive-unavailable button { margin-top: 14px; border: 1px solid #cad6df; border-radius: 8px; padding: 9px 16px; background: #fff; cursor: pointer; }
</style>
