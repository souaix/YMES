import assert from 'node:assert/strict'
import { homeDevelopmentApiBase } from '../../../web/src/homeApiConfig.ts'

const cases = [
  ['local default', 'http://localhost:5080', true, true, '127.0.0.1', '/YMES/API'],
  ['local numeric', 'http://127.0.0.1:5080/', true, true, 'localhost', '/YMES/API'],
  ['explicit opt-out', 'http://localhost:5080', false, true, '127.0.0.1', 'http://localhost:5080'],
  ['built app', 'http://localhost:5080', true, false, '127.0.0.1', 'http://localhost:5080'],
  ['nonlocal page', 'http://localhost:5080', true, true, 'example.com', 'http://localhost:5080'],
  ['remote configured API', 'https://example.com/api', true, true, '127.0.0.1', 'https://example.com/api'],
  ['custom local API', 'http://localhost:5081', true, true, '127.0.0.1', 'http://localhost:5081'],
  ['explicit local path', 'http://localhost:5080/custom', true, true, '127.0.0.1', 'http://localhost:5080/custom'],
  ['blank API', '', true, true, '127.0.0.1', ''],
  ['relative API', '/YMES/API', true, true, '127.0.0.1', '/YMES/API'],
  ['URL with credentials', 'http://user:pass@localhost:5080', true, true, '127.0.0.1', 'http://user:pass@localhost:5080'],
  ['URL with query', 'http://localhost:5080/?v=1', true, true, '127.0.0.1', 'http://localhost:5080/?v=1'],
]
for (const [name, configured, enabled, development, hostname, expected] of cases) {
  assert.equal(homeDevelopmentApiBase(configured, enabled, development, hostname), expected, name)
}
console.log(`${cases.length} home API configuration checks passed`)
