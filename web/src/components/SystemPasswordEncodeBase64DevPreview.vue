<script setup lang="ts">
import { onBeforeUnmount, ref, watch } from 'vue'

const emit = defineEmits<{ close: [] }>()
const originalText = ref('')
const encodedText = ref('')
const encodedInput = ref('')
const decodedText = ref('')
const encodeMessage = ref('')
const decodeMessage = ref('')
watch(originalText, () => { encodedText.value = ''; encodeMessage.value = '' }, { flush: 'sync' })
watch(encodedInput, () => { decodedText.value = ''; decodeMessage.value = '' }, { flush: 'sync' })
onBeforeUnmount(clearAll)

function encodeUtf8Base64(value: string): string {
  // TextEncoder silently replaces isolated UTF-16 surrogates; reject to preserve the entered value.
  for (let i = 0; i < value.length; i += 1) {
    const unit = value.charCodeAt(i)
    if (unit >= 0xd800 && unit <= 0xdbff) {
      const next = value.charCodeAt(i + 1)
      if (!(next >= 0xdc00 && next <= 0xdfff)) throw new Error('invalid unicode')
      i += 1
    } else if (unit >= 0xdc00 && unit <= 0xdfff) throw new Error('invalid unicode')
  }
  const bytes = new TextEncoder().encode(value)
  const chunks: string[] = []
  const chunkSize = 0x8000
  for (let offset = 0; offset < bytes.length; offset += chunkSize) {
    chunks.push(String.fromCharCode(...bytes.subarray(offset, offset + chunkSize)))
  }
  return btoa(chunks.join(''))
}

function decodeUtf8Base64(value: string): string {
  const normalized = value.replace(/[ \t\r\n]/g, '')
  if (!/^(?:[A-Za-z0-9+/]{4})*(?:[A-Za-z0-9+/]{2}==|[A-Za-z0-9+/]{3}=)?$/.test(normalized)) {
    throw new Error('invalid base64')
  }
  const binary = atob(normalized)
  const bytes = new Uint8Array(binary.length)
  for (let index = 0; index < binary.length; index += 1) bytes[index] = binary.charCodeAt(index)
  return new TextDecoder('utf-8', { ignoreBOM: true }).decode(bytes)
}

function encode(): void {
  encodeMessage.value = ''
  if (originalText.value === '') {
    encodeMessage.value = '請輸入 Original Text。'
    return
  }
  try {
    encodedText.value = encodeUtf8Base64(originalText.value)
  } catch {
    encodedText.value = ''
    encodeMessage.value = '轉換失敗，請確認文字沒有不完整的 Unicode 字元。'
  }
}

function decode(): void {
  decodeMessage.value = ''
  if (encodedInput.value === '') {
    decodeMessage.value = '請輸入 Encoded Text。'
    return
  }
  try {
    decodedText.value = decodeUtf8Base64(encodedInput.value)
  } catch {
    decodedText.value = ''
    decodeMessage.value = '無法解譯，請確認輸入是有效的標準 Base64。'
  }
}

function selectAll(event: FocusEvent | MouseEvent): void {
  const target = event.currentTarget
  if (target instanceof HTMLInputElement || target instanceof HTMLTextAreaElement) target.select()
}

function advanceFocus(event: KeyboardEvent): void {
  const page = (event.currentTarget as HTMLElement).closest('.password-page')
  const fields = Array.from(page?.querySelectorAll<HTMLElement>('[data-enter-step]') ?? [])
  const index = fields.indexOf(event.currentTarget as HTMLElement)
  fields[(index + 1) % fields.length]?.focus()
}

function clearAll(): void {
  originalText.value = ''
  encodedText.value = ''
  encodedInput.value = ''
  decodedText.value = ''
  encodeMessage.value = ''
  decodeMessage.value = ''
}

function close(): void {
  clearAll()
  emit('close')
}
</script>

<template>
  <main class="password-page">
    <header class="page-heading">
      <div>
        <p class="eyebrow">SYS / SS512 · LOCAL DEV UTILITY</p>
        <h1>BASE64 密碼編解譯</h1>
        <p class="subhead">使用 UTF-8 在瀏覽器本機轉換文字與 Base64。</p>
      </div>
      <div class="header-actions">
        <button class="button" type="button" @click="clearAll">清除全部</button>
        <button class="button" type="button" @click="close">返回</button>
      </div>
    </header>

    <aside class="security-note" role="note">
      <strong>安全說明</strong>
      <span>Base64 是可逆編碼，不是加密。任何拿到編碼結果的人都能解譯；此 DEV 頁不送出、不記錄或保存輸入內容。</span>
    </aside>

    <div class="tool-grid">
      <section class="tool-card" aria-labelledby="encode-title">
        <header class="card-heading"><div><p class="eyebrow">ENCODE</p><h2 id="encode-title">Encode</h2></div><span class="mode-badge">UTF-8 → Base64</span></header>
        <label class="field"><span>Original Text</span><input v-model="originalText" type="text" autocomplete="off" data-enter-step @keydown.enter.prevent="advanceFocus" @focus="selectAll" @click="selectAll"></label>
        <label class="field"><span>Encoded Text</span><input v-model="encodedText" type="text" data-enter-step @keydown.enter.prevent="advanceFocus" @focus="selectAll" @click="selectAll"></label>
        <p v-if="encodeMessage" class="message error" role="alert">{{ encodeMessage }}</p>
        <div class="card-actions"><button class="button button-primary" type="button" @click="encode">Encode</button></div>
      </section>

      <section class="tool-card" aria-labelledby="decode-title">
        <header class="card-heading"><div><p class="eyebrow">DECODE</p><h2 id="decode-title">Decode</h2></div><span class="mode-badge">Base64 → UTF-8</span></header>
        <label class="field"><span>Encoded Text</span><input v-model="encodedInput" type="text" autocomplete="off" data-enter-step @keydown.enter.prevent="advanceFocus" @focus="selectAll" @click="selectAll"></label>
        <label class="field"><span>Decoded Text</span><input v-model="decodedText" type="text" data-enter-step @keydown.enter.prevent="advanceFocus" @focus="selectAll" @click="selectAll"></label>
        <p v-if="decodeMessage" class="message error" role="alert">{{ decodeMessage }}</p>
        <div class="card-actions"><button class="button button-primary" type="button" @click="decode">Decode</button></div>
      </section>
    </div>

    <footer class="page-footer">所有轉換都在此瀏覽器分頁完成。關閉頁面或按「清除全部」會清空四個欄位。</footer>
  </main>
</template>

<style scoped>
.password-page{display:grid;gap:16px;padding:20px;color:#203246}.page-heading,.header-actions,.card-heading,.card-actions{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-heading{align-items:flex-start}.page-heading h1{margin:3px 0;font-size:26px}.eyebrow{margin:0;color:#337c85;font-size:11px;font-weight:800;letter-spacing:.14em}.subhead{margin:5px 0 0;color:#718196;font-size:13px}.header-actions{flex-wrap:wrap}.button{border:1px solid #cad6df;border-radius:8px;padding:9px 14px;background:#fff;color:#294459;font:inherit;font-size:12px;font-weight:700;cursor:pointer}.button:hover{border-color:#82aeb5;background:#f5fbfb}.button-primary{border-color:#126b78;background:#126b78;color:#fff}.button-primary:hover{border-color:#0b5864;background:#0b5864}.security-note{display:flex;align-items:flex-start;gap:10px;border:1px solid #ead3a8;border-radius:10px;padding:12px 15px;background:#fff8e8;color:#785b27;font-size:12px;line-height:1.55}.security-note strong{white-space:nowrap}.tool-grid{display:grid;grid-template-columns:1fr 1fr;gap:16px}.tool-card{display:grid;gap:15px;align-content:start;border:1px solid #dce4eb;border-radius:12px;background:#fff;padding:18px;box-shadow:0 4px 15px #1c34400a}.card-heading{padding-bottom:12px;border-bottom:1px solid #edf1f4}.card-heading h2{margin:3px 0 0;font-size:19px}.mode-badge{border-radius:999px;padding:6px 9px;background:#edf4f7;color:#4c687b;font-size:10px;font-weight:750}.field{display:flex;min-width:0;flex-direction:column;gap:6px;color:#536878;font-size:12px;font-weight:700}.field input{width:100%;min-width:0;height:40px;border:1px solid #d2dde5;border-radius:7px;padding:0 11px;background:#fff;color:#1d3446;font:inherit;font-weight:450}.field input:focus{outline:2px solid #b6dce0;border-color:#72aeb5}.message{margin:-7px 0 0;font-size:11px}.message.error{color:#a33333;font-weight:700}.card-actions{justify-content:flex-start}.page-footer{color:#7d8b99;font-size:11px}@media(max-width:780px){.password-page{padding:13px}.page-heading{align-items:flex-start;flex-direction:column}.header-actions{width:100%;justify-content:flex-start}.tool-grid{grid-template-columns:1fr}.security-note{flex-direction:column;gap:4px}}
</style>
