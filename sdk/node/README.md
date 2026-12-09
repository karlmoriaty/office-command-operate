# cmd-op-sdk

A thin **async** Node.js client over [cmd_op](https://github.com/karlmoriaty/office-command-operate)'s
resident pipe. It does one thing: forward a command to the running resident and
hand back the response. There is no second vocabulary to learn — a command is the
same object you'd put in a cmd_op `batch` list.

```bash
npm install cmd-op-sdk
```

The CLI is installed separately — the one-line installer, or the npm wrapper
(`npm i -g cmd_op`) — and the SDK provisions it on first use if it is missing
(downloads the signed release binary, or falls back to the official installer).

## Usage

```js
const oc = require('cmd-op-sdk');

const doc = await oc.create('report.xlsx', ['--force']);
try {
  await doc.send({ command: 'set', path: '/Sheet1/A1', props: { text: 'Hello' } });
  const a1 = await doc.send({ command: 'get', path: '/Sheet1/A1' }); // → envelope object
  console.log(a1);

  // Many writes in one round-trip:
  await doc.batch([
    { command: 'set', path: '/Sheet1/B1', props: { text: '42' } },
    { command: 'set', path: '/Sheet1/C1', props: { text: 'world' } },
  ]);
} finally {
  await doc.close(); // flushes to disk
}
```

On Node ≥ 24 you can use `await using` and skip the explicit close:

```js
await using doc = await oc.open('existing.xlsx');
await doc.send({ command: 'get', path: '/body/p[1]' });
```

## Two surfaces

- **bootstrap** (infrequent): `create()` / `open()` spawn one CLI process.
- **hot path**: `send()` / `batch()` are pure pipe round-trips, no per-command
  process spawn.

## API

- `await create(path, args?, options?)` → `Document` — make a new file. Extra CLI
  flags pass through verbatim (`['--force']`, `['--type', 'docx']`).
- `await open(path, options?)` → `Document` — open an existing file.
- `Document.send(item, asJson = true, timeoutMs?)` — forward one command.
  `asJson = false` requests plain-text output (view/raw/dump).
- `Document.batch(items, { force = true, stopOnError = false, timeoutMs? })`.
- `Document.alive(timeoutMs?)` — is a resident serving this file?
- `Document.close()` — stop the resident (flushes to disk).
- `await diff(oldPath, newPath, options?)` → `DiffResult` — structured line diff
  (`cmd_op diff --json`). Differences resolve normally with `identical: false`;
  only real errors throw.
- `await exportPdf(filePath, outputPath?, options?)` → output path — PDF via an
  exporter plugin when installed, otherwise the built-in HTML → headless
  Chrome/Edge print path.
- `await renderDiff(oldPath, newPath, { outDir?, page?, pixelTolerance?, maxDiffRatio?, ... })`
  → `VisualDiffResult` — pixel-level regression (`cmd_op diff --visual --json`).
  `outDir` keeps the per-page `-old`/`-new`/`-diff` PNGs; a difference resolves
  with `identical: false`.
- `await commentsApply(filePath, edits, { reply?, resolve?, author?, out?, ... })`
  → `CommentsApplyResult` — one atomic review round on a .docx. `edits` is a
  `CommentEdit[]` list or a path to an existing edits JSON file.
- `await revisionsAccept(filePath, { id? , all?, out?, ... })` → `RevisionsResult`
  — accept pending tracked changes; pass `id` for one stable `w:id` or
  `all: true` for every pending revision.
- `new ServeClient({ url?, token?, timeoutMs? })` — client for a local
  `cmd_op serve` HTTP API: `health()` and `exec(argv, { timeoutMs? })` →
  `{ exit, stdout, stderr }`.
- `cliPath(binary?)` — resolve the CLI binary this SDK uses (e.g. to spawn
  `serve` yourself).
- `install()` — run the official installer (unix only).

`options`: `{ binary?, timeoutMs?, autoInstall? }`. Pass `binary` to point at a
specific cmd_op; `autoInstall: false` to disable provisioning a missing CLI.

## Diff, PDF, and the local HTTP API

```js
const oc = require('cmd-op-sdk');

const result = await oc.diff('old.xlsx', 'new.xlsx'); // { identical, added, removed, sections }
const pdf = await oc.exportPdf('report.docx', 'report.pdf');

const { spawn } = require('node:child_process');
const server = spawn(oc.cliPath(), ['serve', '--port', '26316']);
const api = new oc.ServeClient(); // http://127.0.0.1:26316
await api.health();                              // { ok, name, version }
const r = await api.exec(['diff', 'old.xlsx', 'new.xlsx']); // { exit: 1, stdout, stderr }
server.kill();
```

`serve` is a local integration surface: loopback by default, one command at a time, plain HTTP with no TLS or rate limiting. Keep it on the same machine — see [`docs/commands/serve.md`](../commands/serve.md) for the limits.

## Review loop, render regression

```js
// Review round: edit threads, reply, resolve — all-or-nothing.
const round = await oc.commentsApply('review.docx', [
  { commentId: 1, action: 'replace', text: 'End of Q4.' },
  { commentId: 2, action: 'insertAfter', text: 'Approved.' },
], { reply: 'Applied — thanks.', resolve: true, out: 'review-fixed.docx' });
// → { applied, replied, resolved, changes: [...] }

// Tracked changes: accept everything (or one stable id).
await oc.revisionsAccept('contract.docx', { all: true, out: 'contract-final.docx' });

// Pixel regression: same doc twice is identical; a real edit is not.
const vis = await oc.renderDiff('v1.docx', 'v2.docx', { outDir: '.diff', maxDiffRatio: 0.002 });
// → { identical, pageCount: { old, new }, pages: [{ page, changedRatio, regions }] }
```

## Errors vs business outcomes

Transport/process failures throw `CmdOpError`. Business outcomes are **not**
exceptions — they live in the returned envelope's `success` field, exactly like
the CLI's exit code. Check `result.success` yourself.

## Lifecycle

```js
// Owner — close on exit:
const d = await oc.open(f);
try { /* ... */ } finally { await d.close(); }

// Borrow — leave a resident another program owns running:
const d = await oc.open(f);
await d.send(/* ... */); // no close()
```

A dead resident is transparently restarted and the command retried once. An
alive-but-busy pipe raises `CmdOpError` (retry, or `close()` and reopen) —
the SDK never bypasses a live resident, which would race its save.

## Use it as an MCP server

The cmd_op CLI is also an MCP stdio server, so the same install also gives
Claude Code, Cursor, VS Code, LM Studio, or opencode direct document tools:

```bash
npx cmd_op mcp claude    # also: cursor, vscode, lmstudio, opencode
npx cmd_op mcp list
```

Any other client can point at the stdio server:

```json
{
  "mcpServers": {
    "cmd_op": {
      "command": "npx",
      "args": ["-y", "cmd_op", "mcp"]
    }
  }
}
```

## Development

Sources are TypeScript under `src/`; `npm run build` emits `dist/` (JS plus
`.d.ts`), and `dist/` is what gets published. `npm run smoke` does an end-to-end
round-trip (provisioning the CLI on first use), `npm run demo` walks through a
small create/write/read session.

Licensed under Apache-2.0.
