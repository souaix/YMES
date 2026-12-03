# SS512 Base64 conversion regression

From any working directory, using Node.js 22 and the dependencies installed for `web`:

```powershell
node tests/isolated/ss512-base64/test.mjs
```

The example path is relative to the repository root; alternatively pass the absolute path to the script. It resolves the Vue source and TypeScript / Vue SFC parser from this checkout, parses the actual `<script setup>` and extracts exactly one declaration of each of the two conversion functions. TypeScript transpiles those functions and Node executes them with browser-equivalent encoding globals. A missing or duplicate declaration, incompatible signature, unresolvable dependency or failing assertion stops the run. The reported SHA-256 identifies the source text used for that run; it does not prove compiled browser assets came from it.

Only synthetic inputs are used. Assertions cover UTF-8 ASCII, Chinese and emoji, initial and embedded BOM, four permitted ASCII whitespace characters, NBSP and other invalid Base64, padding, isolated UTF-16 surrogates, malformed UTF-8 replacement and long input. Node's encoding primitives stand in for browser globals; the suite does not render Vue, test input watchers, identity / DEV gate, browser state, network isolation, authentication or Function ACL. It has no database connection and does not use credentials.

The helper deliberately rejects isolated UTF-16 surrogates to avoid silently changing entered text; .NET's default UTF-8 encoder replaces them. The tested malformed UTF-8 examples use replacement, but these tests do not establish complete malformed-input equivalence with .NET or prove the historical source code. Empty strings are accepted by the helper; the Vue form separately rejects empty input, which is not exercised here. Base64 is reversible encoding, not encryption.
