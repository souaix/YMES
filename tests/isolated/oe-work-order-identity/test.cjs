const assert = require('node:assert/strict')
const { readFileSync } = require('node:fs')
const { createHash } = require('node:crypto')
const { createRequire } = require('node:module')
const path = require('node:path')
const vm = require('node:vm')

const root = path.resolve(__dirname, '../../..')
const webRequire = createRequire(path.join(root, 'web/package.json'))
const vue = webRequire('vue'), ts = webRequire('typescript')
const { parse, compileScript } = webRequire('@vue/compiler-sfc')
const sourcePath = path.join(root, 'web/src/components/ManufacturingOrderMaster.vue')
const source = readFileSync(sourcePath, 'utf8')
assert.equal((source.match(/import\.meta\.env\.DEV/g) || []).length, 1)
const parsed = parse(source.replace('import.meta.env.DEV', 'true'), { filename: sourcePath })
assert.deepEqual(parsed.errors, [])
const compiled = compileScript(parsed.descriptor, { id: 'synthetic-work-order' })
function transpile(text) {
  const result = ts.transpileModule(text, { compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 }, reportDiagnostics: true })
  assert.equal((result.diagnostics || []).filter(x => x.category === ts.DiagnosticCategory.Error).length, 0)
  return result.outputText
}
const confirmation = { exports: {}, require: name => { if (name !== 'vue') throw Error(`unexpected module ${name}`); return vue } }
vm.runInNewContext(transpile(readFileSync(path.join(root, 'web/src/composables/useActionConfirmation.ts'), 'utf8')), confirmation)
const memory = new Map()
const storage = { getItem: key => memory.get(key) ?? null, setItem: (key, value) => memory.set(key, String(value)) }
const context = { exports: {}, structuredClone, localStorage: storage, console,
  require(name) {
    if (name === 'vue') return vue
    if (name === '../composables/useActionConfirmation') return confirmation.exports
    if (name.endsWith('.vue')) return { default: {} }
    throw Error(`unexpected module ${name}`)
  },
}
vm.runInNewContext(transpile(compiled.content), context)
const component = context.exports.default
component.render = () => null // Test setup/handlers only; children and template are not rendered.
function node(type, text = '') { return { type, text, children: [], parent: null, props: {} } }
const renderer = vue.createRenderer({
  createElement: type => node(type), createText: text => node('#text', text), createComment: text => node('#comment', text),
  setText: (n, text) => { n.text = text }, setElementText: (n, text) => { n.children = []; n.text = text },
  parentNode: n => n.parent, nextSibling: n => { const a = n.parent?.children || []; return a[a.indexOf(n) + 1] || null },
  insert: (n, parent, anchor) => { if (n.parent) { const a = n.parent.children; a.splice(a.indexOf(n), 1) }; n.parent = parent; const i = anchor ? parent.children.indexOf(anchor) : -1; if (i < 0) parent.children.push(n); else parent.children.splice(i, 0, n) },
  remove: n => { if (n.parent) { const a = n.parent.children; a.splice(a.indexOf(n), 1); n.parent = null } },
  patchProp: (n, key, prev, value) => { n.props[key] = value },
})
let checks = 0
function check(label, fn) { fn(); checks++; console.log(`PASS ${label}`) }
async function flush() { await vue.nextTick(); await Promise.resolve(); await vue.nextTick() }
function mount(mode) {
  memory.clear()
  const props = vue.reactive({ currentUserNo: 'QA-A', developmentPreview: true, pageMode: mode })
  const app = renderer.createApp({ render: () => vue.h(component, props) })
  app.mount(node('root'))
  return { app, props, state: app._instance.subTree.component.setupState }
}
async function main() {
  for (const mode of [undefined, 'chip-test', 'delete', 'close', 'query', 'components', 'materials', 'material-stock']) {
    const { app, props, state: s } = mount(mode)
    s.open('add'); s.editor.moNo = 'QA-OLD-DRAFT'; s.selectedNos = ['SYNTHETIC']; s.search = 'SYNTHETIC'
    const priorEpoch = s.scopeEpoch
    props.currentUserNo = 'QA-B'; await flush()
    check(`${mode ?? 'basis'} account change clears transient state`, () => {
      assert.equal(s.editor, undefined); assert.equal(s.selectedNos.length, 0); assert.equal(s.search, '')
      assert.equal(s.operator(), 'QA-B'); assert.equal(s.scopeEpoch, priorEpoch + 1)
    })
    props.currentUserNo = ''; await flush()
    s.open('add')
    check(`${mode ?? 'basis'} blank actor disables DEV`, () => {
      assert.equal(s.isDev, false); assert.equal(s.editor, undefined); assert.equal(s.rows.length, 0); assert.equal(s.operator(), '')
    })
    props.currentUserNo = 'QA-B'; await flush()
    s.open('add'); assert.ok(s.editor)
    props.developmentPreview = false; await flush()
    check(`${mode ?? 'basis'} DEV off clears editor`, () => { assert.equal(s.isDev, false); assert.equal(s.editor, undefined); assert.equal(s.rows.length, 0) })
    app.unmount()
  }
  for (const mode of [undefined, 'chip-test']) {
    const { app, state: s } = mount(mode)
    s.open('add'); s.editor.moNo = 'QA-NEW'; s.editor.productNo = 'DEV-PRD-1001'
    if (mode === 'chip-test') s.editor.processes.push({ psNo: 'DEV-PS01', processNo: 'DEV-PROC', processVersion: '01', opNo: 'DEV-OP', haveComponent: false })
    s.save(false)
    check(`${mode ?? 'basis'} valid synthetic save keeps actor`, () => {
      assert.equal(s.mode, 'edit'); assert.equal(s.editor.moNo, 'QA-NEW'); assert.equal(s.rows.find(x => x.moNo === 'QA-NEW').creator, 'QA-A')
    })
    app.unmount()
  }
  {
    const { app, props, state: s } = mount('components')
    const guard = s.scopeGuard(s.scopeEpoch)
    const save = s.scopedSaveComponents(s.scopeEpoch)
    assert.equal(guard(), true)
    props.currentUserNo = 'QA-B'; await flush()
    check('old parent scope guard and component callback reject after identity change', () => {
      assert.equal(guard(), false); assert.equal(save('DEV-MO-003', 0, []), false); assert.equal(memory.size, 0)
    })
    app.unmount()
  }
  {
    const { app, props, state: s } = mount(undefined)
    const pending = s.changeState('approve')
    assert.ok(s.confirmationMessage)
    props.currentUserNo = 'QA-B'; await flush()
    s.resolveConfirmation(true); await pending; await flush()
    check('identity change cancels pending approval before save', () => {
      const row = s.rows.find(x => x.moNo === 'DEV-MO-001')
      assert.equal(s.confirmationMessage, null); assert.equal(row.issueState, 0); assert.equal(row.dataStamp, 0); assert.equal(memory.size, 0)
    })
    app.unmount()
  }
  for (const [pageMode, no, action] of [['delete', 'DEV-MO-001', 'deleteSelected'], ['close', 'DEV-MO-009', 'closeSelected']]) {
    const { app, props, state: s } = mount(pageMode)
    if (pageMode === 'delete') s.applyQueryFilters()
    assert.ok(s.visible.some(row => row.moNo === no))
    s.selectedNos = [no]
    const pending = s[action]()
    assert.ok(s.confirmationMessage)
    props.currentUserNo = 'QA-B'; await flush()
    s.resolveConfirmation(true); await pending; await flush()
    check(`${pageMode} identity change cancels pending confirmation`, () => {
      assert.equal(s.confirmationMessage, null)
      assert.equal(s.rows.find(row => row.moNo === no).dataStamp, 0)
      assert.equal(memory.size, 0)
    })
    app.unmount()
  }
  {
    const childPath = path.join(root, 'web/src/components/ManufacturingOrderMaterials.vue')
    const childSource = readFileSync(childPath, 'utf8')
    assert.equal((childSource.match(/import\.meta\.env\.DEV/g) || []).length, 1)
    const childParsed = parse(childSource.replace('import.meta.env.DEV', 'true'), { filename: childPath })
    assert.deepEqual(childParsed.errors, [])
    const childContext = { exports: {}, localStorage: storage, console,
      require(name) {
        if (name === 'vue') return vue
        if (name === '../composables/useActionConfirmation') return confirmation.exports
        if (name.endsWith('.vue')) return { default: {} }
        throw Error(`unexpected module ${name}`)
      },
    }
    vm.runInNewContext(transpile(compileScript(childParsed.descriptor, { id: 'synthetic-materials' }).content), childContext)
    const materialChild = childContext.exports.default
    materialChild.render = () => null
    memory.clear()
    const app = renderer.createApp({ render: () => vue.h(materialChild, {
      orders: [{ moNo: 'DEV-MO-001', moQty: 1, moState: 0 }], developmentPreview: true, isCurrentScope: () => true,
    }) })
    app.mount(node('root'))
    const state = app._instance.subTree.component.setupState
    state.selectedMo = 'DEV-MO-001'
    const pending = state.deleteMaterials()
    assert.ok(state.confirmationMessage)
    state.resolveConfirmation(true)
    app.unmount()
    await pending; await flush()
    check('unmounted materials confirmation cannot write', () => assert.equal(memory.size, 0))
    for (const stillCurrent of [false, true]) {
      memory.clear()
      let currentScope = true
      const app2 = renderer.createApp({ render: () => vue.h(materialChild, {
        orders: [{ moNo: 'DEV-MO-001', moQty: 1, moState: 0 }], developmentPreview: true, isCurrentScope: () => currentScope,
      }) })
      app2.mount(node('root'))
      const state2 = app2._instance.subTree.component.setupState
      state2.selectedMo = 'DEV-MO-001'
      const pending2 = state2.deleteMaterials(); assert.ok(state2.confirmationMessage)
      state2.resolveConfirmation(true); currentScope = stillCurrent
      await pending2; await flush()
      check(`materials confirmation with scope ${stillCurrent}`, () => assert.equal(memory.size, stillCurrent ? 1 : 0))
      app2.unmount()
    }
  }
  {
    const childPath = path.join(root, 'web/src/components/ManufacturingOrderComponents.vue')
    const childSource = readFileSync(childPath, 'utf8')
    assert.equal((childSource.match(/import\.meta\.env\.DEV/g) || []).length, 1)
    const childParsed = parse(childSource.replace('import.meta.env.DEV', 'true'), { filename: childPath })
    assert.deepEqual(childParsed.errors, [])
    const childContext = { exports: {}, console,
      require(name) {
        if (name === 'vue') return vue
        if (name === '../composables/useActionConfirmation') return confirmation.exports
        if (name.endsWith('.vue')) return { default: {} }
        throw Error(`unexpected module ${name}`)
      },
    }
    vm.runInNewContext(transpile(compileScript(childParsed.descriptor, { id: 'synthetic-components' }).content), childContext)
    const componentChild = childContext.exports.default
    componentChild.render = () => null
    {
      let closed = 0
      const app = renderer.createApp({ render: () => vue.h(componentChild, { orders: [], developmentPreview: false,
        isCurrentScope: () => true, saveComponents: () => false, onClose: () => { closed++ } }) })
      app.mount(node('root'))
      await app._instance.subTree.component.setupState.close()
      check('components without DEV and draft can close', () => assert.equal(closed, 1))
      app.unmount()
    }
    for (const scenario of ['invalidated', 'unmounted', 'current']) {
      let currentScope = true, writes = 0
      const order = { moNo: 'QA-MO', productNo: 'QA-P', customerNo: 'QA-C', moQty: 2, moUnitNo: 'PCS', issueState: 2, moState: 2, dataStamp: 0,
        processes: [{ haveComponent: true }], components: [{ componentNo: 'EXISTING', goodQty: 1, unitNo: 'PCS' }] }
      const app = renderer.createApp({ render: () => vue.h(componentChild, { orders: [order], developmentPreview: true,
        isCurrentScope: () => currentScope, saveComponents: () => { writes++; return true } }) })
      app.mount(node('root'))
      const state = app._instance.subTree.component.setupState
      state.loadedNo = order.moNo
      state.draft = [{ component: { componentNo: 'NEW', goodQty: 1, unitNo: 'PCS' }, status: 'new' }]
      const pending = state.confirmChanges(); assert.ok(state.confirmationMessage)
      state.resolveConfirmation(true)
      if (scenario === 'invalidated') currentScope = false
      if (scenario === 'unmounted') app.unmount()
      await pending; await flush()
      check(`components confirmation ${scenario}`, () => assert.equal(writes, scenario === 'current' ? 1 : 0))
      if (scenario !== 'unmounted') app.unmount()
    }
  }
  // Compile the actual parent template; stub children only to observe their
  // mount/unmount and DEV prop. This does not exercise real child handlers.
  {
    const events = []
    const makeChild = name => ({
      props: ['developmentPreview', 'isCurrentScope'],
      setup(props) {
        vue.onMounted(() => events.push([name, 'mount', props.developmentPreview, props.isCurrentScope()]))
        vue.onUnmounted(() => events.push([name, 'unmount']))
        return () => null
      },
    })
    const children = { './ManufacturingOrderMaterials.vue': makeChild('materials'), './ManufacturingOrderComponents.vue': makeChild('components'), './ActionConfirmationDialog.vue': makeChild('confirmation') }
    const actualTemplate = compileScript(parsed.descriptor, { id: 'synthetic-work-order-template', inlineTemplate: true })
    const templateContext = { exports: {}, structuredClone, localStorage: storage, console,
      require(name) {
        if (name === 'vue') return vue
        if (name === '../composables/useActionConfirmation') return confirmation.exports
        if (children[name]) return { default: children[name] }
        throw Error(`unexpected module ${name}`)
      },
    }
    vm.runInNewContext(transpile(actualTemplate.content), templateContext)
    const actualParent = templateContext.exports.default
    for (const [mode, child] of [['materials', 'materials'], ['material-stock', 'materials'], ['components', 'components']]) {
      memory.clear(); events.length = 0
      const props = vue.reactive({ currentUserNo: 'QA-A', developmentPreview: true, pageMode: mode })
      const app = renderer.createApp({ render: () => vue.h(actualParent, props) })
      app.mount(node('root')); await flush()
      check(`${mode} starts the matching DEV child`, () => assert.ok(events.some(e => e[0] === child && e[1] === 'mount' && e[2] === true)))
      props.currentUserNo = 'QA-B'; await flush()
      check(`${mode} identity change remounts child`, () => {
        assert.equal(events.filter(e => e[0] === child && e[1] === 'mount').length, 2)
        assert.equal(events.filter(e => e[0] === child && e[1] === 'unmount').length, 1)
      })
      props.currentUserNo = ''; await flush()
      check(`${mode} blank identity passes DEV false`, () => assert.deepEqual(events.filter(e => e[0] === child && e[1] === 'mount').at(-1), [child, 'mount', false, true]))
      app.unmount(); await flush()
    }
  }
  console.log(`PASS ${checks} synthetic setup checks; Vue SHA-256 ${createHash('sha256').update(source).digest('hex')}`)
}
main().catch(error => { console.error(error); process.exitCode = 1 })
