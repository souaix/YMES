<script setup lang="ts">
import { computed, defineAsyncComponent, ref } from 'vue'

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), {
  developmentPreview: false,
  currentUserNo: '',
})
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview && !!props.currentUserNo.trim())
const DevelopmentPreview = import.meta.env.DEV ? defineAsyncComponent(() => import('./SystemFunctionControlDevPreview.vue')) : null
const preview = ref<{ confirmLeave: () => boolean } | null>(null)
function confirmLeave(): boolean {
  if (!usesDevelopmentPreview.value || !preview.value) return true
  return preview.value.confirmLeave()
}
defineExpose({ confirmLeave })
</script>

<template>
  <component :is="DevelopmentPreview" v-if="usesDevelopmentPreview && DevelopmentPreview" ref="preview" :key="props.currentUserNo.trim()" :current-user-no="props.currentUserNo" @close="emit('close')" />
  <section v-else class="function-control-unavailable">
    <p class="eyebrow">SYS / SS510</p>
    <h1>表單控制項設定</h1>
    <p>正式控制項目錄 API 尚未接入。DEV 預覽只操作合成的 Function／Control 清單，不會載入 MES DLL 或更新群組權限。</p>
    <button type="button" @click="emit('close')">返回</button>
  </section>
</template>

<style scoped>
.function-control-unavailable { max-width: 720px; margin: 3rem auto; padding: 2rem; color: #1f2937; background: #fff; border: 1px solid #d7dee8; border-radius: 16px; }
.eyebrow { color: #0f766e; font-size: .75rem; font-weight: 800; letter-spacing: .12em; }
h1 { margin: .45rem 0 .8rem; font-size: 1.6rem; }
p { line-height: 1.6; }
button { padding: .6rem 1rem; color: #fff; background: #0f766e; border: 0; border-radius: 8px; cursor: pointer; }
</style>
