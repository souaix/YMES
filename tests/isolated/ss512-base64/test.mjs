import assert from 'node:assert/strict'
import { createHash } from 'node:crypto'
import { readFile } from 'node:fs/promises'
import { createRequire } from 'node:module'
import { fileURLToPath } from 'node:url'
import vm from 'node:vm'

// Resolve dependencies and source from this checkout, regardless of the caller's cwd.
const root = new URL('../../../', import.meta.url)
const webRequire = createRequire(new URL('web/package.json', root))
const ts = webRequire('typescript')
const { parse } = webRequire('@vue/compiler-sfc')
const sourcePath = fileURLToPath(new URL('web/src/components/SystemPasswordEncodeBase64DevPreview.vue', root))
const source = await readFile(sourcePath, 'utf8')
const parsed = parse(source, { filename: sourcePath })
assert.equal(parsed.errors.length, 0, 'Vue SFC must parse without errors')
assert.ok(parsed.descriptor.scriptSetup, 'Vue SFC must have script setup')
const script = parsed.descriptor.scriptSetup.content
const ast = ts.createSourceFile('ss512.ts', script, ts.ScriptTarget.Latest, true, ts.ScriptKind.TS)
assert.equal(ast.parseDiagnostics.length, 0, 'script setup must parse without errors')

// Execute the real top-level functions, not a second implementation. A rename,
// duplicate declaration, missing dependency or incompatible signature fails loudly.
const names = ['encodeUtf8Base64', 'decodeUtf8Base64']
const declarations = names.map(name => {
  const matches = ast.statements.filter(node => ts.isFunctionDeclaration(node) && node.name?.text === name)
  assert.equal(matches.length, 1, `expected exactly one ${name} declaration`)
  assert.equal(matches[0].parameters.length, 1, `${name} must have one argument`)
  return matches[0].getText(ast)
})
const transpiled = ts.transpileModule(declarations.join('\n'), {
  compilerOptions: { target: ts.ScriptTarget.ES2022, module: ts.ModuleKind.None },
  reportDiagnostics: true,
})
assert.equal((transpiled.diagnostics ?? []).filter(d => d.category === ts.DiagnosticCategory.Error).length, 0, 'functions must transpile')
const context = vm.createContext({ TextEncoder, TextDecoder, Uint8Array, atob, btoa })
const { encodeUtf8Base64: encode, decodeUtf8Base64: decode } =
  vm.runInContext(`${transpiled.outputText}\n;({ encodeUtf8Base64, decodeUtf8Base64 })`, context, { timeout: 5000 })

let checks = 0
function check(label, action) { action(); checks++; console.log(`PASS ${label}`) }
function rejects(fn) { assert.throws(fn, error => error?.name === 'Error' || error?.name === 'InvalidCharacterError') }

check('ASCII encoding', () => assert.equal(encode('hello'), 'aGVsbG8='))
check('ASCII decoding', () => assert.equal(decode('aGVsbG8='), 'hello'))
check('Chinese and non-BMP encoding', () => assert.equal(encode('中文😀'), '5Lit5paH8J+YgA=='))
check('Chinese and non-BMP round trip', () => assert.equal(decode(encode('中文😀')), '中文😀'))
check('leading BOM is preserved when decoding', () => assert.equal(decode('77u/QQ=='), '\ufeffA'))
check('leading BOM survives round trip', () => assert.equal(decode(encode('\ufeffA')), '\ufeffA'))
check('embedded BOM survives round trip', () => assert.equal(decode(encode('A\ufeffB')), 'A\ufeffB'))
check('four ASCII whitespace characters accepted', () => assert.equal(decode(' Z\tg\r=\n= '), 'f'))
check('nonbreaking space rejected', () => rejects(() => decode('Zg\u00a0==')))
check('vertical tab rejected', () => rejects(() => decode('Zg\v==')))
check('form feed rejected', () => rejects(() => decode('Zg\f==')))
check('missing padding rejected', () => rejects(() => decode('Zg')))
check('excess padding rejected', () => rejects(() => decode('Zg===')))
check('non-base64 characters rejected', () => rejects(() => decode('Zg$=')))
check('URL-safe alphabet rejected', () => rejects(() => decode('_w==')))
check('isolated high surrogate rejected', () => rejects(() => encode('\ud800')))
check('isolated low surrogate rejected', () => rejects(() => encode('\udc00')))
check('high surrogate followed by ordinary character rejected', () => rejects(() => encode('\ud800A')))
check('valid surrogate pair accepted', () => assert.equal(decode(encode('😀')), '😀'))
check('malformed UTF-8 uses replacement', () => assert.equal(decode('/w=='), '\ufffd'))
check('incomplete UTF-8 uses replacement', () => assert.equal(decode('4oI='), '\ufffd'))
check('40,000 character input round trips', () => { const value = '界'.repeat(40000); assert.equal(decode(encode(value)), value) })
check('empty conversion helpers', () => { assert.equal(encode(''), ''); assert.equal(decode(''), '') })

console.log(`PASS ${checks} SS512 conversion assertions; Vue SHA-256 ${createHash('sha256').update(source, 'utf8').digest('hex')}`)
