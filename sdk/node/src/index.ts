/*
 * cmd_op — a thin Node.js shell over cmd_op's resident pipe.
 *
 * Node port of sdk/python/cmd_op.py. Same one job: forward a command to the
 * running resident over its named pipe and hand back the response. There is NO
 * second vocabulary: a command is the same object you'd put in an cmd_op
 * `batch` list — e.g. {command:"set", path:"/Sheet1/A1", props:{text:"Hello"}}.
 * `send` forwards one; `batch` forwards many in a single round-trip.
 *
 * Two surfaces, by design:
 *   - bootstrap (infrequent): create() / open() spawn ONE CLI process — a file
 *     that isn't open yet has no resident to talk to.
 *   - everything else (the hot path): send() / batch() are pure pipe
 *     round-trips, no per-command process spawn.
 *
 *     const oc = require('cmd-op-sdk');
 *     const doc = await oc.create('report.xlsx', ['--force']);
 *     try {
 *       await doc.send({ command: 'set', path: '/Sheet1/A1', props: { text: 'Hello' } });
 *       console.log(await doc.send({ command: 'get', path: '/Sheet1/A1' }));
 *     } finally {
 *       await doc.close();
 *     }
 *     // or `await using doc = await oc.open('existing.xlsx')` on Node >= 24.
 *
 * Protocol (matches ResidentServer.cs / ResidentClient.cs):
 *   - pipe name : cmd_op-<SHA256(fullpath)[:16] uppercase>;
 *                 fullpath upper-cased on macOS/Windows, left as-is on Linux.
 *   - unix path : $TMPDIR/CoreFxPipe_<name>  (+ "-ping");  $TMPDIR else /tmp
 *   - win path  : \\.\pipe\<name>            (+ "-ping")
 *   - framing   : one request line + one response line, UTF-8, '\n' terminated;
 *                 one connection == one command. The reply may carry a UTF-8 BOM
 *                 (unix StreamWriter) and a trailing '\r' — both stripped here.
 *   - request   : PascalCase {"Command","Args","Props","Json"}
 *   - response  : {"ExitCode","Stdout","Stderr"}
 */

import * as os from 'node:os';
import * as net from 'node:net';
import * as path from 'node:path';
import * as fs from 'node:fs';
import * as crypto from 'node:crypto';
import { spawnSync, type SpawnSyncOptionsWithStringEncoding, type SpawnSyncReturns } from 'node:child_process';

const IS_WIN = process.platform === 'win32';
const IS_MAC = process.platform === 'darwin';

// Mirror cmd_op's TryResident busy-delivery policy (CommandBuilder.cs): a
// generous connect timeout + a few retries with backoff, applied identically to
// every command. The reply read itself blocks (no timeout) — like cmd_op's
// PipeReadLine — trusting the resident to answer once our turn comes up in its
// serialized queue. Retries only re-attempt the CONNECT (before the command
// executes), so re-sending is safe even for mutations: there is no "read timed
// out, resend" path that could double-apply.
const BUSY_CONNECT_TIMEOUT_MS = 30000; // = ResidentBusyConnectTimeoutMs
const BUSY_MAX_RETRIES = 3;            // = ResidentBusyMaxRetries
// = CommandBuilder's DefaultOpenIdleSeconds. open() upgrades a reused resident
// (which create() may have auto-started with a short 60s timeout) to the 12min
// interactive window, so a long session over an SDK handle isn't cut short.
const OPEN_IDLE_SECONDS = 12 * 60;

// Installer scripts: GitHub raw is the only source. There is no project
// mirror — install.sh and the npm installer both resolve releases from the
// same repository, so there is nothing else to fall back to.
const INSTALL_SH_URL = 'https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh';
const INSTALL_PS1_URL = 'https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1';
const MISSING_CLI =
  "cmd_op CLI not found: {bin} is not on PATH nor in the default install " +
  'location (~/.local/bin, or %LOCALAPPDATA%\\cmd_op on Windows). This SDK only ' +
  'forwards commands to the cmd_op binary, which must be installed separately. Install it:\n' +
  '    node -e "require(\'cmd-op-sdk\').install()"   # runs the official installer\n' +
  '    # or: curl -fsSL ' + INSTALL_SH_URL + ' | bash\n' +
  '    # or install the npm wrapper: npm i -g cmd_op\n' +
  'Already installed elsewhere? pass { binary: "/path/to/cmd_op" }.';

/** A single command in cmd_op's batch-item shape. */
export interface BatchItem {
  command?: string;
  op?: string;
  path?: string;
  parent?: string;
  type?: string;
  index?: number | string;
  after?: string;
  before?: string;
  to?: string;
  selector?: string;
  props?: Record<string, unknown>;
  [key: string]: unknown;
}

/** Parsed result: the JSON envelope (object/array) for --json commands, or raw
 * text for content commands (view/raw/dump). */
export type Result = Record<string, unknown> | unknown[] | string;

export interface OpenOptions {
  /** CLI binary name or absolute path. Default "cmd_op". */
  binary?: string;
  /** Command-delivery timeout in ms (connect + retries); the reply read blocks. Default 30000. */
  timeoutMs?: number;
  /** Actively install/download the CLI if missing (bundled binary, then install.sh). Default true. */
  autoInstall?: boolean;
}

export interface BatchOptions {
  force?: boolean;
  stopOnError?: boolean;
  timeoutMs?: number;
}

export interface DiffChange {
  type: 'added' | 'removed';
  line: string;
}

export interface DiffSection {
  name: string;
  status: 'identical' | 'changed' | 'only_old' | 'only_new';
  added: number;
  removed: number;
  changes: DiffChange[];
  simplified?: boolean;
}

export interface DiffResult {
  format: 'docx' | 'xlsx' | 'pptx' | 'text';
  identical: boolean;
  added: number;
  removed: number;
  sections: DiffSection[];
}

export interface VisualDiffRegion {
  x: number;
  y: number;
  w: number;
  h: number;
}

export interface VisualDiffPage {
  page: number;
  status: 'identical' | 'changed' | 'only_old' | 'only_new';
  diffRatio: number;
  changedPixels: number;
  viewport: { width: number; height: number };
  regions: VisualDiffRegion[];
}

export interface VisualDiffResult {
  format: 'docx' | 'xlsx' | 'pptx';
  mode: 'visual';
  identical: boolean;
  tolerance: number;
  maxDiffRatio: number;
  pageCount: { old: number; new: number };
  pages: VisualDiffPage[];
}

export interface RenderDiffOptions extends CliCallOptions {
  /** Directory to write <page>-old.png / -new.png / -diff.png into. */
  outDir?: string;
  /** Limit to pages/slides: N, M-N, or a comma list. */
  page?: string;
  /** Per-channel difference (0-255) treated as identical. Default 8. */
  pixelTolerance?: number;
  /** Changed-pixel ratio a page may have and still count as identical. */
  maxDiffRatio?: number;
}

export interface CommentEdit {
  commentId: number | string;
  action: 'replace' | 'insertAfter' | 'delete';
  path?: string;
  text?: string;
}

export interface CommentsApplyOptions extends CliCallOptions {
  /** Reply text added to every edited comment. */
  reply?: string;
  /** Mark every edited comment as resolved. */
  resolve?: boolean;
  /** Author name for the reply. */
  author?: string;
  /** Write to this path instead of editing the file in place. */
  out?: string;
}

export interface CommentsApplyResult {
  file: string;
  out?: string;
  applied: number;
  replied: number;
  resolved: number;
  changes: { commentId: number | string; action: string; path: string }[];
}

export interface RevisionsAcceptOptions extends CliCallOptions {
  /** Stable w:id to resolve. Mutually exclusive with `all`. */
  id?: number;
  /** Resolve every pending revision. */
  all?: boolean;
  /** Write to this path instead of editing the file in place. */
  out?: string;
}

export interface RevisionsResult {
  file: string;
  out?: string;
  action: 'accept' | 'reject';
  applied: number;
  remaining: number;
}

export interface CliCallOptions {
  /** CLI binary name or absolute path. Default "cmd_op". */
  binary?: string;
  /** Kill the CLI process after this many ms. Default 120000 for diff/pdf. */
  timeoutMs?: number;
  /** Actively install/download the CLI if missing. Default true. */
  autoInstall?: boolean;
}

export interface ServeHealth {
  ok: boolean;
  name: string;
  version: string;
}

export interface ServeExecResult {
  exit: number;
  stdout: string;
  stderr: string;
}

export interface ServeClientOptions {
  /** Base URL of `cmd_op serve`. Default http://127.0.0.1:26316. */
  url?: string;
  /** Bearer token; defaults to CMD_OP_SERVE_TOKEN. Only needed for non-loopback binds. */
  token?: string;
  /** Per-request timeout in ms. Default 30000. */
  timeoutMs?: number;
}

interface PipeRequest {
  Command: string;
  Args?: Record<string, string>;
  Props?: Record<string, string>;
  Json?: boolean;
}

interface PipeResponse {
  ExitCode?: number | null;
  Stdout?: string;
  Stderr?: string;
}

interface InstallerPackage {
  binaryPath(): string;
  ensureBinary(): Promise<string>;
}

/**
 * Raised on transport/process failure (could not reach the resident). Business
 * outcomes are NOT exceptions — they live in the returned envelope's `success`
 * field, same as the CLI's exit code.
 */
export class CmdOpError extends Error {
  code: number;

  constructor(code: number, msg: string) {
    super(`[exit ${code}] ${msg}`);
    this.name = 'CmdOpError';
    this.code = code;
  }
}

function errMessage(e: unknown): string {
  return e instanceof Error ? e.message : String(e);
}

// ---------------------------------------------------------------- pipe address
function dotnetTempDir(): string {
  // Mirror .NET Path.GetTempPath() on Unix exactly: $TMPDIR else /tmp.
  return process.env.TMPDIR || '/tmp';
}

// Match the path cmd_op's resident hashes into the pipe name. On Windows it
// derives the name from GetFullPath, which expands 8.3 short components (e.g.
// RUNNER~1, or any user name > 8 chars under %TEMP%) to their long form.
// path.resolve does NOT expand 8.3, so a short path would hash to a different
// pipe and every connect fails with ENOENT — hence realpath, which does expand
// it. realpath needs the file to exist; fall back to the resolved path when it
// doesn't (e.g. pre-create). realpath ALSO resolves symlinks/junctions, which
// GetFullPath does not; harmless here because we hand this resolved path to the
// resident, so the server's GetFullPath sees the already-resolved string and
// both sides hash the same thing. Windows only — on Linux/macOS cmd_op uses
// GetFullPath (no symlink resolution), so realpath would diverge there
// (e.g. /tmp → /private/tmp on macOS).
function canonicalPath(filePath: string): string {
  const resolved = path.resolve(filePath);
  if (IS_WIN) {
    try { return fs.realpathSync.native(resolved); } catch { /* not there yet */ }
  }
  return resolved;
}

/** [main, ping] pipe addresses for a document path. Exposed for debugging. */
export function pipePaths(filePath: string): [string, string] {
  let full = canonicalPath(filePath);
  if (IS_MAC || IS_WIN) full = full.toUpperCase(); // Linux: case-sensitive, no upper
  const h = crypto.createHash('sha256').update(full, 'utf8').digest('hex').toUpperCase().slice(0, 16);
  const name = `cmd_op-${h}`;
  if (IS_WIN) return [`\\\\.\\pipe\\${name}`, `\\\\.\\pipe\\${name}-ping`];
  const base = path.join(dotnetTempDir(), `CoreFxPipe_${name}`);
  return [base, base + '-ping'];
}

// ---------------------------------------------------------------- transport
function sleep(ms: number): Promise<void> {
  return new Promise((r) => setTimeout(r, ms));
}

// One attempt: bound the CONNECT, then block on the reply (no read timeout) —
// exactly like cmd_op's TrySend (Connect(timeout) + blocking PipeReadLine).
function sendOnce(sockPath: string, line: Buffer, connectTimeoutMs: number): Promise<Buffer> {
  return new Promise((resolve, reject) => {
    let settled = false;
    const chunks: Buffer[] = [];
    const socket = net.createConnection(sockPath);
    const connTimer = setTimeout(() => {
      if (settled) return;
      settled = true;
      socket.destroy();
      reject(new Error(`connect timed out after ${connectTimeoutMs}ms`));
    }, connectTimeoutMs);
    const fail = (err: Error) => {
      if (settled) return;
      settled = true;
      clearTimeout(connTimer);
      socket.destroy();
      reject(err);
    };
    socket.once('connect', () => {
      clearTimeout(connTimer); // connected: stop bounding; reply read blocks
      socket.write(line);
    });
    socket.on('data', (d: Buffer) => {
      chunks.push(d);
      // Line protocol: the reply is one '\n'-terminated line.
      if (d.length && d[d.length - 1] === 0x0a) {
        if (settled) return;
        settled = true;
        clearTimeout(connTimer);
        socket.end();
        resolve(Buffer.concat(chunks));
      }
    });
    socket.once('end', () => {
      if (settled) return;
      settled = true;
      clearTimeout(connTimer);
      resolve(Buffer.concat(chunks));
    });
    socket.once('error', fail);
  });
}

function decodeLine(raw: Buffer): string {
  let text = raw.toString('utf8');
  if (text.charCodeAt(0) === 0xfeff) text = text.slice(1); // strip UTF-8 BOM (unix StreamWriter)
  if (text.charCodeAt(text.length - 1) === 0x0a) text = text.slice(0, -1); // drop the '\n' terminator
  if (text.charCodeAt(text.length - 1) === 0x0d) text = text.slice(0, -1); // and a trailing '\r'
  return text;
}

/**
 * Forward one request, mirroring cmd_op's TrySend: bounded connect + a few
 * retries with backoff, then a blocking read. A retry only re-attempts the
 * connect (before the command runs), so it never double-applies a mutation. If
 * the command still can't be delivered, raise a busy/unresponsive error — never
 * fall back to touching the file directly (that would race the resident).
 *
 * `maxRetries` overrides the busy-retry count. Liveness probes (serves) pass 0
 * so a missing/stale pipe fails FAST instead of sleeping through the backoff.
 */
async function rpc(
  sockPath: string,
  req: PipeRequest,
  connectTimeoutMs = BUSY_CONNECT_TIMEOUT_MS,
  maxRetries = BUSY_MAX_RETRIES
): Promise<PipeResponse> {
  const line = Buffer.from(JSON.stringify(req) + '\n', 'utf8');
  let raw: Buffer | null = null;
  for (let attempt = 0; ; attempt++) {
    try {
      raw = await sendOnce(sockPath, line, connectTimeoutMs);
      break;
    } catch (e) {
      // Connect/socket error only — the command never ran, so a retry is safe.
      if (attempt >= maxRetries) {
        throw new CmdOpError(
          -1,
          'resident is running but the command could not be delivered ' +
            `(pipe busy or unresponsive); retry, or close and reopen [${errMessage(e)}]`
        );
      }
      await sleep(50 * (attempt + 1)); // = TrySend's 50*(n+1)ms backoff
    }
  }
  const text = decodeLine(raw);
  if (!text.trim()) {
    // Empty/closed reply: the resident accepted the connection but closed
    // without a complete response (e.g. crashed mid-serve). We refuse to
    // re-send — the command may already have been APPLIED before the resident
    // died, so re-sending would double-apply a non-idempotent op — and raise
    // instead. _cmd's recovery then restarts a dead resident and retries once.
    throw new CmdOpError(
      -1,
      'resident closed the connection without a response ' +
        '(it may have crashed mid-command); retry, or close and reopen'
    );
  }
  return JSON.parse(text) as PipeResponse;
}

function parseEnvelope(resp: PipeResponse): Result {
  // Return the useful payload: the parsed JSON envelope (object/array) if Stdout
  // is JSON, otherwise the raw Stdout text ("" when empty). Accept ONLY
  // object/array — a bare JSON scalar ("42", "true", "null", a quoted string)
  // stays text, or the caller can't tell literal text "42" from the number 42.
  const out = resp.Stdout || '';
  let v: unknown;
  try {
    v = JSON.parse(out);
  } catch {
    return out;
  }
  return typeof v === 'object' && v !== null ? (v as Record<string, unknown> | unknown[]) : out;
}

function strMap(o: Record<string, unknown>): Record<string, string> {
  // Drop null/undefined values (omit), and stringify the rest — the resident's
  // Args/Props are Dictionary<string,string>. A value set to null means "don't
  // send it", not "send empty string"; pass "" for an explicit empty value.
  const r: Record<string, string> = {};
  for (const k of Object.keys(o)) {
    const v = o[k];
    if (v !== null && v !== undefined) r[k] = String(v);
  }
  return r;
}

async function serves(pingPath: string, fullPath: string, timeoutMs = 1000): Promise<boolean> {
  // Is a resident alive on `pingPath` AND serving `fullPath`? Probes the
  // always-responsive `-ping` pipe (cmd_op's TryConnect): it answers even
  // while the MAIN pipe is busy. Single-shot (maxRetries=0): a probe should fail
  // fast, not sit through the busy-retry backoff.
  let resp: PipeResponse;
  try {
    resp = await rpc(pingPath, { Command: '__ping__' }, timeoutMs, 0);
  } catch (e) {
    if (e instanceof CmdOpError) return false;
    throw e;
  }
  const served = (resp.Stdout || '').trim(); // ping echoes the served path
  if (!served) return false;
  const a = path.resolve(served);
  return a === fullPath || ((IS_MAC || IS_WIN) && a.toLowerCase() === fullPath.toLowerCase());
}

// ---------------------------------------------------------------- binary resolution
function installDirCandidate(name: string): string | null {
  // Where install.sh / install.ps1 drop the binary: ~/.local/bin on macOS/Linux,
  // %LOCALAPPDATA%\cmd_op on Windows. PATH-miss fallback only.
  if (IS_WIN) {
    const base = process.env.LOCALAPPDATA;
    if (!base) return null;
    const exe = name.toLowerCase().endsWith('.exe') ? name : name + '.exe';
    return path.join(base, 'cmd_op', exe);
  }
  return path.join(os.homedir(), '.local', 'bin', name);
}

function whichOnPath(name: string): string | null {
  const dirs = (process.env.PATH || '').split(path.delimiter);
  const cands = IS_WIN ? [name, name + '.exe', name + '.cmd'] : [name];
  for (const dir of dirs) {
    if (!dir) continue;
    for (const c of cands) {
      const p = path.join(dir, c);
      try {
        fs.accessSync(p, fs.constants.X_OK);
        return p;
      } catch {
        /* keep looking */
      }
    }
  }
  return null;
}

function loadInstaller(): InstallerPackage | null {
  try {
    return require('cmd_op') as InstallerPackage;
  } catch {
    return null;
  }
}

function bundledBinary(): string | null {
  // If the cmd_op installer package is installed (it is a
  // dependency), prefer its vendored, auto-updating binary. Returns the path if
  // it is present on disk, else null. require is wrapped so the SDK still works
  // as a pure thin client when the dependency was omitted.
  try {
    const cli = loadInstaller();
    if (!cli) return null;
    const p = cli.binaryPath();
    return fs.existsSync(p) ? p : null;
  } catch {
    return null;
  }
}

function resolveBinary(binary: string): string {
  // Order: explicit path (has a separator) is trusted as-is; then the bundled
  // installer-package binary; then PATH; then the official installer's known
  // location. Idempotent — an already-resolved absolute path passes through.
  if (binary.includes(path.sep) || binary.includes('/')) return binary;
  if (binary === 'cmd_op') {
    const bundled = bundledBinary();
    if (bundled) return bundled;
  }
  const found = whichOnPath(binary);
  if (found) return found;
  const cand = installDirCandidate(binary);
  if (cand) {
    try {
      fs.accessSync(cand, fs.constants.X_OK);
      return cand;
    } catch {
      /* fall through */
    }
  }
  return binary; // give up; runCli raises the helpful error
}

async function ensureCliBinary(binary: string, autoInstall: boolean): Promise<string> {
  // Async binary resolution for the entry points (open/create), able to ACTIVELY
  // provision a missing CLI. Order: explicit path is trusted as-is; then the
  // bundled installer package (download its binary if not yet present — this is
  // the package's own signed download, not a surprise); then PATH; then the
  // installer's known location; finally, if autoInstall, run the official
  // install.sh. Returns the resolved path (or the bare name, so runCli raises
  // the helpful MISSING_CLI error if everything failed).
  if (binary.includes(path.sep) || binary.includes('/')) return binary; // explicit: trust caller

  // Accept the first candidate that actually RUNS (`--version` exit 0), in
  // priority order: the bundled (auto-updating) binary, then PATH, then the
  // installer's known location. Probing — not mere file existence — means a
  // present-but-broken binary is skipped, and a working cmd_op is never
  // shadowed by a needless install.
  const candidates: string[] = [];
  if (binary === 'cmd_op') {
    try {
      const cli = loadInstaller();
      if (cli) {
        const p = cli.binaryPath();
        if (fs.existsSync(p)) candidates.push(p);
      }
    } catch { /* dependency absent */ }
  }
  const onPath = whichOnPath(binary);
  if (onPath) candidates.push(onPath);
  const cand = installDirCandidate(binary);
  if (cand) candidates.push(cand);

  for (const c of candidates) {
    if (probeVersion(c)) return c;
  }

  // Nothing usable found anywhere — provision it (only for the default name).
  if (autoInstall && binary === 'cmd_op') {
    process.stderr.write('[cmd_op] CLI not found — installing from GitHub …\n');
    try {
      const cli = loadInstaller();
      if (cli) {
        await cli.ensureBinary(); // bundled package's own signed download
        const p = cli.binaryPath();
        if (probeVersion(p)) return p;
      }
    } catch { /* fall through to the official installer */ }
    install(); // install.sh (unix) / install.ps1 (Windows)
    const after = installDirCandidate('cmd_op');
    if (after && probeVersion(after)) return after;
  }
  return binary; // give up → runCli raises the helpful MISSING_CLI
}

// Quote one token for a cmd.exe command line: ALWAYS wrap in double quotes,
// doubling any embedded quote. Unconditional quoting (rather than "only when it
// looks dangerous") is deliberate — it removes any reliance on enumerating every
// cmd metacharacter. A double-quoted token cannot be re-tokenized by cmd.exe, so
// & | < > ^ ( ) " are inert, and a %VAR% expansion stays *inside* the quotes and
// thus can never inject a command separator (at worst the argument is mangled —
// there is no command-line escape for %, a documented cmd.exe limitation). This
// matters because the binary path / args may be untrusted when the SDK is driven
// by a server. cmd /s strips the outer wrapper, leaving these per-token quotes.
function quoteForCmd(s: string): string {
  return `"${String(s).replace(/"/g, '""')}"`;
}

function spawnCli(
  binary: string,
  argv: string[],
  extraOpts: Omit<SpawnSyncOptionsWithStringEncoding, 'encoding'> = {}
): SpawnSyncReturns<string> {
  let cmd = binary;
  let args = argv;
  const opts: SpawnSyncOptionsWithStringEncoding = { encoding: 'utf8', ...extraOpts };
  if (IS_WIN && /\.(cmd|bat)$/i.test(binary)) {
    // Node refuses to spawn a .cmd/.bat directly without a shell since
    // CVE-2024-27980 (raises EINVAL). Run it through cmd.exe ourselves,
    // quoting each token so paths with spaces survive — shell:true would
    // join the args unquoted and break on the first space. Mirrors Node's
    // own shell idiom (cmd /d /s /c "<line>" + windowsVerbatimArguments)
    // but with the per-token quoting shell:true omits.
    const line = [binary, ...argv].map(quoteForCmd).join(' ');
    cmd = process.env.ComSpec || 'cmd.exe';
    args = ['/d', '/s', '/c', `"${line}"`];
    opts.windowsVerbatimArguments = true;
  }
  return spawnSync(cmd, args, opts);
}

function runCli(binary: string, argv: string[]): SpawnSyncReturns<string> {
  const r = spawnCli(binary, argv);
  if (r.error && (r.error as NodeJS.ErrnoException).code === 'ENOENT') {
    throw new CmdOpError(127, MISSING_CLI.replace('{bin}', JSON.stringify(binary)));
  }
  if (r.error) throw new CmdOpError(-1, r.error.message);
  return r;
}

// Probe a resolved binary by running `<binary> --version`: true iff it actually
// runs and exits 0. We accept only a WORKING cmd_op — a present-but-broken
// file (wrong arch, stale/again-renamed shim, corrupt download) must not be
// used, and conversely a working cmd_op on PATH must not be shadowed by a
// needless auto-install. Output is discarded.
function probeVersion(binPath: string): boolean {
  const r = spawnCli(binPath, ['--version'], { stdio: ['ignore', 'ignore', 'ignore'] });
  return !r.error && r.status === 0;
}

// ---------------------------------------------------------------- the shell
/** A live handle to a resident serving one document. */
export class Document {
  readonly path: string;
  private bin: string;
  private timeout: number;
  private _main: string;
  private _ping: string;
  private _restarting: Promise<void> | null;

  constructor(filePath: string, binary = 'cmd_op', timeoutMs = 30000) {
    // Canonical (Windows 8.3-expanded) so the pipe name AND the serves() path
    // comparison both match what the resident reports.
    this.path = canonicalPath(filePath);
    this.bin = resolveBinary(binary);
    this.timeout = timeoutMs; // connect timeout (ms); the reply read blocks
    const [main, ping] = pipePaths(this.path);
    this._main = main;
    this._ping = ping;
    this._restarting = null; // in-flight dead-resident restart (serializes callers)
  }

  /** @internal */
  async _start(): Promise<void> {
    // Reuse a resident already serving this file (no spawn). serves() is a real
    // liveness probe (ping + path match), so a stale/dead socket falls through
    // to `cmd_op open`, which replaces it via TryConnect.
    if (await serves(this._ping, this.path)) return;
    const r = runCli(this.bin, ['open', this.path]);
    if (r.status !== 0) throw new CmdOpError(r.status == null ? -1 : r.status, r.stderr || r.stdout);
  }

  private async _cmd(
    command: string,
    args: Record<string, unknown> | undefined,
    props: Record<string, unknown> | undefined,
    asJson = true,
    timeoutMs?: number
  ): Promise<PipeResponse> {
    const req: PipeRequest = { Command: command, Json: asJson };
    if (args) req.Args = strMap(args);
    if (props !== null && props !== undefined) req.Props = strMap(props);
    const t = timeoutMs == null ? this.timeout : timeoutMs;
    try {
      return await rpc(this._main, req, t, BUSY_MAX_RETRIES);
    } catch (e) {
      if (!(e instanceof CmdOpError)) throw e;
      // Delivery failed. Use the -ping pipe to tell DEAD from BUSY:
      //   • ALIVE but main pipe unresponsive → do NOT bypass it (a second writer
      //     racing the live resident loses data on its save). Re-raise.
      //   • DEAD (crashed / stale socket) → restart with one `cmd_op open`
      //     and retry ONCE. Safe across reads and mutations.
      if (await this.alive()) throw e;
      // Serialize the restart across concurrent callers sharing this Document so
      // only one spawns `cmd_op open` (else N-1 orphaned residents race saves).
      if (!this._restarting) {
        this._restarting = (async () => {
          if (!(await this.alive())) await this._start();
        })().finally(() => {
          this._restarting = null;
        });
      }
      await this._restarting;
      return await rpc(this._main, req, t, BUSY_MAX_RETRIES);
    }
  }

  /**
   * Forward ONE command in cmd_op's batch-item shape and return its parsed
   * result (the JSON envelope, or raw text for content commands). `item` is
   * exactly an object you'd put in a `batch` list:
   *   { command: 'set', path: '/Sheet1/A1', props: { text: 'hi' } }
   * `command` (or `op`) picks the command, `props` becomes the property map, and
   * every other key is forwarded verbatim as a command argument. asJson=false
   * requests plain-text output (view/raw/dump), mirroring the CLI's --json.
   */
  async send(item: BatchItem, asJson = true, timeoutMs?: number): Promise<Result> {
    const command = item.command || item.op;
    if (!command) throw new CmdOpError(-1, "send(item): item needs a 'command' (or 'op') key");
    const args: Record<string, unknown> = {};
    for (const k of Object.keys(item)) {
      if (k !== 'command' && k !== 'op' && k !== 'props') args[k] = item[k];
    }
    return parseEnvelope(await this._cmd(command, args, item.props, asJson, timeoutMs));
  }

  /**
   * Forward cmd_op's `batch`: apply a LIST of the same item objects as send()
   * in ONE round-trip — the fast path for many writes.
   */
  async batch(items: BatchItem[], { force = true, stopOnError = false, timeoutMs }: BatchOptions = {}): Promise<Result> {
    const args: Record<string, unknown> = { batchJson: JSON.stringify(items), force, stopOnError };
    return parseEnvelope(await this._cmd('batch', args, undefined, true, timeoutMs));
  }

  // Best-effort idle-timeout upgrade over the always-responsive ping pipe.
  // Mirrors ResidentClient.SendSetIdleTimeout: a failure is non-fatal — the
  // resident keeps its original idle schedule. Single-shot (maxRetries=0).
  /** @internal */
  async _setIdleTimeout(seconds: number): Promise<void> {
    try {
      await rpc(this._ping, { Command: '__set-idle-timeout__', Args: { seconds: String(seconds) } }, this.timeout, 0);
    } catch (e) {
      if (!(e instanceof CmdOpError)) throw e;
    }
  }

  /** True iff a resident is alive AND serving this file (probes the -ping pipe). */
  async alive(timeoutMs = 1000): Promise<boolean> {
    return serves(this._ping, this.path, timeoutMs);
  }

  /**
   * = `cmd_op close`: stop the resident. It flushes the in-memory doc to disk
   * as it shuts down, so no separate save is needed. The resident acks AFTER
   * shutting down, so a missing/empty ack still means "closed"; a real shutdown
   * error is a non-empty response and surfaces through the return value.
   */
  async close(): Promise<Result> {
    try {
      return parseEnvelope(await rpc(this._ping, { Command: '__close__' }, this.timeout));
    } catch (e) {
      if (!(e instanceof CmdOpError)) throw e;
      // Only swallow if the resident is actually gone. If it's still alive (ping
      // momentarily unreachable), the close did NOT take effect — re-raise, or
      // the caller wrongly believes the file is released.
      if (await this.alive()) throw e;
      return ''; // resident gone / ack lost — end state is "closed"
    }
  }

  async [Symbol.asyncDispose](): Promise<void> {
    await this.close();
  }
}

/**
 * Create a blank Office document and return a live Document handle. Extra CLI
 * flags pass through verbatim:
 *   await create('report.xlsx', ['--force']);
 *   await create('doc', ['--type', 'docx']);
 * One CLI spawn (`cmd_op create`), which auto-starts a resident; the handle
 * binds to THAT resident (no second spawn). Inherits cmd_op's semantics —
 * file_locked (close it first) / file_exists (pass '--force').
 */
export async function create(
  filePath: string,
  args: string[] = [],
  { binary = 'cmd_op', timeoutMs = 30000, autoInstall = true }: OpenOptions = {}
): Promise<Document> {
  const full = path.resolve(filePath);
  const bin = await ensureCliBinary(binary, autoInstall);
  const r = runCli(bin, ['create', full, ...args]);
  if (r.status !== 0) throw new CmdOpError(r.status == null ? -1 : r.status, r.stderr || r.stdout);
  const doc = new Document(full, bin, timeoutMs);
  await doc._start(); // create auto-started a resident; this finds it alive (no extra spawn)
  return doc;
}

/**
 * Open an EXISTING document and return a live Document handle. `cmd_op open`
 * is idempotent: reuse a resident already serving this file or start one.
 *
 *   Owner  — `const d = await open(f); try { ... } finally { await d.close(); }`
 *   Borrow — `const d = await open(f); await d.send(...)`  // leave it running
 *
 * Failure model (per send/batch): a DEAD resident is transparently restarted and
 * the command retried once; an ALIVE-but-busy pipe raises CmdOpError (retry,
 * or close() and reopen).
 */
export async function open(
  filePath: string,
  { binary = 'cmd_op', timeoutMs = 30000, autoInstall = true }: OpenOptions = {}
): Promise<Document> {
  const bin = await ensureCliBinary(binary, autoInstall);
  const doc = new Document(filePath, bin, timeoutMs);
  await doc._start();
  // Mirror CLI `open`: when reusing a resident create() auto-started with a
  // short 60s timeout, upgrade it to the 12min interactive window. (If _start
  // spawned `cmd_op open` instead, that path already set 12min; re-sending
  // is idempotent.)
  await doc._setIdleTimeout(OPEN_IDLE_SECONDS);
  return doc;
}

/**
 * Install the cmd_op CLI binary via its OFFICIAL installer — explicit by
 * design (this SDK never auto-downloads behind your back). Runs install.ps1 via
 * PowerShell on Windows and install.sh via bash elsewhere. Note: when installed
 * via npm, cmd_op already bundles an auto-updating binary, so this
 * is only needed for a standalone (~/.local/bin or %LOCALAPPDATA%\cmd_op)
 * install.
 */
/**
 * Resolve the cmd_op binary this SDK would invoke (bundled installer binary →
 * PATH → the official installer's location). Useful when you need to spawn the
 * CLI yourself, e.g. `spawn(cliPath(), ['serve', '--port', '26316'])`.
 */
export function cliPath(binary = 'cmd_op'): string {
  return resolveBinary(binary);
}

/**
 * Compare two Office documents of the same type and return the structured
 * result (`cmd_op diff --json`). Differences are a normal outcome: the promise
 * resolves with `identical: false`; only a real error (unreadable file,
 * mismatched formats) raises CmdOpError.
 */
export async function diff(
  oldPath: string,
  newPath: string,
  { binary = 'cmd_op', timeoutMs = 120000, autoInstall = true }: CliCallOptions = {}
): Promise<DiffResult> {
  const bin = await ensureCliBinary(binary, autoInstall);
  const r = spawnCli(bin, ['diff', path.resolve(oldPath), path.resolve(newPath), '--json'], {
    timeout: timeoutMs,
  });
  if (r.error) throw new CmdOpError(-1, r.error.message);
  const status = r.status == null ? -1 : r.status;
  if (status > 1) throw new CmdOpError(status, (r.stderr || r.stdout || 'diff failed').trim());
  const env = parseEnvelope({ Stdout: r.stdout, Stderr: r.stderr, ExitCode: status });
  if (env && typeof env === 'object' && !Array.isArray(env) && 'data' in env) {
    return (env as { data: DiffResult }).data;
  }
  return env as unknown as DiffResult;
}

/**
 * Export a document to PDF via `cmd_op view <file> pdf`. Uses an exporter
 * plugin when installed, otherwise the built-in HTML → headless Chrome/Edge
 * print path (no plugin required). Returns the absolute output path.
 */
export async function exportPdf(
  filePath: string,
  outputPath?: string,
  { binary = 'cmd_op', timeoutMs = 120000, autoInstall = true }: CliCallOptions = {}
): Promise<string> {
  const full = path.resolve(filePath);
  const out = outputPath
    ? path.resolve(outputPath)
    : full.replace(/\.[^./\\]+$/, '') + '.pdf';
  fs.mkdirSync(path.dirname(out), { recursive: true });
  const bin = await ensureCliBinary(binary, autoInstall);
  const r = spawnCli(bin, ['view', full, 'pdf', '-o', out], { timeout: timeoutMs });
  if (r.error) throw new CmdOpError(-1, r.error.message);
  if (r.status !== 0) {
    throw new CmdOpError(r.status == null ? -1 : r.status, (r.stderr || r.stdout || 'pdf export failed').trim());
  }
  let size = 0;
  try {
    size = fs.statSync(out).size;
  } catch {
    /* missing */
  }
  if (size === 0) throw new CmdOpError(-1, 'pdf export reported success but no file was written');
  return out;
}

/** Pixel-level comparison of two documents (`cmd_op diff --visual --json`). */
export async function renderDiff(
  oldPath: string,
  newPath: string,
  {
    binary = 'cmd_op',
    timeoutMs = 120000,
    autoInstall = true,
    outDir,
    page,
    pixelTolerance,
    maxDiffRatio,
  }: RenderDiffOptions = {}
): Promise<VisualDiffResult> {
  const argv = ['diff', path.resolve(oldPath), path.resolve(newPath), '--visual', '--json'];
  if (outDir) argv.push('--out', path.resolve(outDir));
  if (page) argv.push('--page', page);
  if (pixelTolerance != null) argv.push('--pixel-tolerance', String(pixelTolerance));
  if (maxDiffRatio != null) argv.push('--max-diff-ratio', String(maxDiffRatio));
  return runJsonCli<VisualDiffResult>(argv, binary, autoInstall, timeoutMs, 'render diff');
}

/**
 * Apply a JSON edit list to a commented document, optionally replying and
 * resolving (`cmd_op comments apply`). `edits` is a commentId/action list or
 * the path to an existing edits JSON file. All-or-nothing: an invalid selector
 * aborts without writing.
 */
export async function commentsApply(
  filePath: string,
  edits: CommentEdit[] | string,
  { binary = 'cmd_op', timeoutMs = 120000, autoInstall = true, reply, resolve, author, out }: CommentsApplyOptions = {}
): Promise<CommentsApplyResult> {
  const full = path.resolve(filePath);
  let inputPath: string;
  let temp: string | null = null;
  if (typeof edits === 'string') {
    inputPath = path.resolve(edits);
  } else {
    temp = path.join(os.tmpdir(), `cmd_op-edits-${crypto.randomUUID()}.json`);
    fs.writeFileSync(temp, JSON.stringify(edits), 'utf8');
    inputPath = temp;
  }
  try {
    const argv = ['comments', 'apply', full, '--input', inputPath, '--json'];
    if (reply != null) argv.push('--reply', reply);
    if (resolve) argv.push('--resolve');
    if (author != null) argv.push('--author', author);
    if (out != null) argv.push('--out', path.resolve(out));
    return await runJsonCli<CommentsApplyResult>(argv, binary, autoInstall, timeoutMs, 'comments apply');
  } finally {
    if (temp) {
      try {
        fs.unlinkSync(temp);
      } catch {
        /* temp file */
      }
    }
  }
}

/**
 * Accept pending tracked changes in a .docx (`cmd_op revisions accept`). Pass
 * `id` for one stable w:id or `all: true` for every pending revision.
 */
export async function revisionsAccept(
  filePath: string,
  { id, all, out, binary = 'cmd_op', timeoutMs = 120000, autoInstall = true }: RevisionsAcceptOptions = {}
): Promise<RevisionsResult> {
  if (all !== true && id == null) {
    throw new CmdOpError(-1, 'revisionsAccept: pass { all: true } or { id: <number> }');
  }
  const argv = ['revisions', 'accept', path.resolve(filePath), '--json'];
  if (all) argv.push('--all');
  else argv.push('--id', String(id));
  if (out != null) argv.push('--out', path.resolve(out));
  return runJsonCli<RevisionsResult>(argv, binary, autoInstall, timeoutMs, 'revisions accept');
}

/** Run a --json CLI command and unwrap the envelope; exit 1 is a result for diff. */
async function runJsonCli<T>(
  argv: string[],
  binary: string,
  autoInstall: boolean,
  timeoutMs: number,
  what: string
): Promise<T> {
  const bin = await ensureCliBinary(binary, autoInstall);
  const r = spawnCli(bin, argv, { timeout: timeoutMs });
  if (r.error) throw new CmdOpError(-1, r.error.message);
  const status = r.status == null ? -1 : r.status;
  const allowExit1 = argv[0] === 'diff';
  if (status !== 0 && !(allowExit1 && status === 1)) {
    throw new CmdOpError(status, (r.stderr || r.stdout || `${what} failed`).trim());
  }
  const env = parseEnvelope({ Stdout: r.stdout, Stderr: r.stderr, ExitCode: status });
  if (env && typeof env === 'object' && !Array.isArray(env) && 'data' in env) {
    return (env as { data: T }).data;
  }
  return env as unknown as T;
}

/**
 * Client for a local `cmd_op serve` endpoint (`GET /healthz`,
 * `POST /v1/exec`). Talks HTTP only — start the server yourself:
 *   spawn(cliPath(), ['serve', '--port', '26316'])
 * Loopback binds need no token; a non-loopback bind requires one.
 */
export class ServeClient {
  readonly url: string;
  private readonly token?: string;
  private readonly timeoutMs: number;

  constructor({ url = 'http://127.0.0.1:26316', token, timeoutMs = 30000 }: ServeClientOptions = {}) {
    this.url = url.replace(/\/+$/, '');
    this.token = token ?? process.env.CMD_OP_SERVE_TOKEN;
    this.timeoutMs = timeoutMs;
  }

  private async request<T>(method: string, p: string, body?: unknown, timeoutMs?: number): Promise<T> {
    const ctrl = new AbortController();
    const timer = setTimeout(() => ctrl.abort(), timeoutMs == null ? this.timeoutMs : timeoutMs);
    const headers: Record<string, string> = {};
    if (body !== undefined) headers['Content-Type'] = 'application/json';
    if (this.token) headers.Authorization = `Bearer ${this.token}`;
    try {
      const res = await fetch(this.url + p, {
        method,
        headers,
        body: body === undefined ? undefined : JSON.stringify(body),
        signal: ctrl.signal,
      });
      const text = await res.text();
      let parsed: unknown = text;
      try {
        parsed = JSON.parse(text);
      } catch {
        /* plain text */
      }
      if (!res.ok) {
        throw new CmdOpError(res.status, typeof parsed === 'string' ? parsed : JSON.stringify(parsed));
      }
      return parsed as T;
    } catch (e) {
      if (e instanceof CmdOpError) throw e;
      if (e instanceof Error && e.name === 'AbortError') {
        throw new CmdOpError(-1, `serve request timed out: ${method} ${p}`);
      }
      throw new CmdOpError(-1, `could not reach cmd_op serve at ${this.url} (${errMessage(e)})`);
    } finally {
      clearTimeout(timer);
    }
  }

  /** `GET /healthz` — liveness plus the CLI version the server runs. */
  async health(): Promise<ServeHealth> {
    return this.request<ServeHealth>('GET', '/healthz');
  }

  /** `POST /v1/exec` — run one CLI command line as an argv array. */
  async exec(args: string[], { timeoutMs }: { timeoutMs?: number } = {}): Promise<ServeExecResult> {
    if (!Array.isArray(args) || args.length === 0) {
      throw new CmdOpError(-1, 'exec(args): pass at least one CLI argument');
    }
    return this.request<ServeExecResult>('POST', '/v1/exec', { args }, timeoutMs);
  }
}

/**
 * Install the cmd_op CLI binary via its OFFICIAL installer — explicit by
 * design (this SDK never auto-downloads behind your back). Runs install.ps1 via
 * PowerShell on Windows and install.sh via bash elsewhere. Note: when installed
 * via npm, cmd_op already bundles an auto-updating binary, so this
 * is only needed for a standalone (~/.local/bin or %LOCALAPPDATA%\cmd_op)
 * install.
 */
export function install(): void {
  if (IS_WIN) {
    process.stderr.write(`Installing cmd_op via ${INSTALL_PS1_URL} ...\n`);
    // Fetch the script, then run it.
    const ps = `$s = irm '${INSTALL_PS1_URL}'; $s | iex`;
    const r = spawnSync('powershell', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-Command', ps], {
      stdio: 'inherit',
    });
    if (r.status !== 0) {
      throw new CmdOpError(
        r.status == null ? -1 : r.status,
        `cmd_op install failed. Run manually:\n    irm ${INSTALL_PS1_URL} | iex`
      );
    }
    return;
  }
  process.stderr.write(`Installing cmd_op via ${INSTALL_SH_URL} ...\n`);
  // curl | bash — the script is the only source, no retry layer.
  const sh = `curl -fsSL ${INSTALL_SH_URL} | bash`;
  const r = spawnSync('bash', ['-c', sh], { stdio: 'inherit' });
  if (r.status !== 0) {
    throw new CmdOpError(
      r.status == null ? -1 : r.status,
      `cmd_op install failed. Run manually:\n    curl -fsSL ${INSTALL_SH_URL} | bash`
    );
  }
}
