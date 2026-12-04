import { ref } from 'vue'

// Same-tab warning only; this is not a server-side receipt or idempotency key.
export const materialImportGuardKey = 'ymes:material-import:pending:v1'
export const materialImportGuardRevision = ref(0)
export const materialImportInFlight = ref(0)
export type MaterialImportGuardRow = { materialNo: string; status: 'pending' | 'reported-success' }
export type MaterialImportMarker = { version: 1; id: string; user: string; base: string; environment: string; rows: MaterialImportGuardRow[] }
export type MaterialImportGuardRead = { kind: 'none' } | { kind: 'unavailable' } | { kind: 'invalid' } | { kind: 'marker'; marker: MaterialImportMarker }

export function readMaterialImportMarker(): MaterialImportGuardRead {
  try {
    const raw = window.sessionStorage.getItem(materialImportGuardKey)
    if (raw === null) return { kind: 'none' }
    const value: unknown = JSON.parse(raw)
    if (!value || typeof value !== 'object' || Array.isArray(value)) return { kind: 'invalid' }
    const m = value as Partial<MaterialImportMarker>
    if (m.version !== 1 || typeof m.id !== 'string' || !m.id || typeof m.user !== 'string' || !m.user.trim() || typeof m.base !== 'string' || !m.base || typeof m.environment !== 'string' || !m.environment || !Array.isArray(m.rows) || m.rows.length < 1 || m.rows.length > 1000 || m.rows.some(row => !row || typeof row.materialNo !== 'string' || !row.materialNo.trim() || row.materialNo.length > 256 || !['pending', 'reported-success'].includes(row.status))) return { kind: 'invalid' }
    return { kind: 'marker', marker: m as MaterialImportMarker }
  } catch { return { kind: 'unavailable' } }
}

export function persistMaterialImportMarker(marker: MaterialImportMarker): boolean {
  try {
    const encoded = JSON.stringify(marker)
    window.sessionStorage.setItem(materialImportGuardKey, encoded)
    if (window.sessionStorage.getItem(materialImportGuardKey) !== encoded) return false
    materialImportGuardRevision.value++
    return true
  } catch { return false }
}

export function clearMaterialImportMarker(id: string): boolean {
  try {
    const current = readMaterialImportMarker()
    if (current.kind !== 'marker' || current.marker.id !== id || materialImportInFlight.value > 0) return false
    window.sessionStorage.removeItem(materialImportGuardKey)
    if (window.sessionStorage.getItem(materialImportGuardKey) !== null) return false
    materialImportGuardRevision.value++
    return true
  } catch { return false }
}
