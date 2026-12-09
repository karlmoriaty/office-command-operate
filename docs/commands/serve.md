# cmd_op serve

> Generated from `cmd_op help serve` (v1.5.0). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Run a local HTTP API for automation/SDKs. GET /healthz returns status; POST /v1/exec with {"args":["view","file","stats"]} runs one CLI command and returns {exit,stdout,stderr}. Binds loopback by default.

Usage:
  cmd_op serve [options]

Options:
  --host <host>    Bind address (default 127.0.0.1). Non-loopback hosts require --token. [default: 127.0.0.1]
  --port <port>    Bind port (default 26316) [default: 26316]
  --token <token>  Bearer token required on every request. Also read from CMD_OP_SERVE_TOKEN. Required for non-loopback binds.
  --json           Output as JSON (AI-friendly)
  -?, -h, --help   Show help and usage information
```

## Endpoints

| Method | Path | Body | Response |
|---|---|---|---|
| `GET` | `/healthz` (or `/v1/health`) | — | `{"ok":true,"name":"cmd_op","version":"x.y.z"}` |
| `POST` | `/v1/exec` | `{"args":["view","deck.pptx","stats"]}` | `{"exit":0,"stdout":"…","stderr":""}` |

`args` is the argv vector **without** the `cmd_op` binary name. Commands run in-process through the same parser as the CLI, so behavior matches a terminal call exactly. Body size is capped at 1 MiB.

Long-running commands (`serve`, `watch`, `mcp`, `mcp-serve`, `__resident-serve__`, `install`) are rejected with HTTP 400 — the endpoint is for one-shot operations. Requests are serialized because CLI stdout/stderr capture is process-global.

## Scope and limits — what this is not

`serve` is a **local integration surface** for SDKs, scripts, and workflow
tools on the same machine. It is **not a production server**, and it is not
hardened for hostile networks:

- **One process, one command at a time.** Requests are serialized (CLI
  stdout/stderr capture is process-global), so it is unsuitable as a
  high-concurrency service.
- **Plain HTTP, no TLS, no rate limiting, no per-user accounts.** The bearer
  token only proves "knows the secret"; it does not encrypt traffic.
- **No sandbox.** Anyone who can reach the endpoint can run any one-shot CLI
  command — including reading, editing, and deleting files the process can
  access.
- **Do not expose it directly to the internet.** If remote access is
  unavoidable, put it behind a reverse proxy that terminates TLS and enforces
  authentication/authorization, restrict it to a trusted network, and prefer
  running the CLI (or MCP server) on the remote host instead.
- **Bounded payloads.** Request bodies are capped at 1 MiB; responses are
  buffered in memory, so avoid commands that emit very large text.

For agent integrations, prefer the MCP server (`cmd_op mcp`) or the SDKs; for
one-off work, the CLI itself.

## Auth and binding

- Default bind is `127.0.0.1` and auth is off (local-only).
- A non-loopback bind (`--host 0.0.0.0`) **requires** `--token`; the server refuses to start without one because requests can create, edit, and delete files.
- Send the token as `Authorization: Bearer <token>` or `X-Cmd-Op-Token: <token>`.
- The token can also come from `CMD_OP_SERVE_TOKEN`, keeping it out of shell history.

## Examples

```bash
cmd_op serve --port 26316
curl -s http://127.0.0.1:26316/healthz
curl -s -X POST http://127.0.0.1:26316/v1/exec \
  -H 'Content-Type: application/json' \
  -d '{"args":["view","examples/ppt/diagram.pptx","stats"]}'

# Non-loopback: trusted networks only — requires a token, and still no TLS.
# See "Scope and limits"; do not publish this directly to the internet.
cmd_op serve --host 0.0.0.0 --port 26316 --token "$CMD_OP_SERVE_TOKEN"
```

```python
import requests
r = requests.post("http://127.0.0.1:26316/v1/exec",
                  json={"args": ["view", "report.docx", "stats"]},
                  timeout=120).json()
print(r["exit"], r["stdout"])
```

## Review and render workflows

Every one-shot command is reachable through `/v1/exec`. Three that need a note:

```bash
# Pixel regression between two renders. exit 1 means "differences found" —
# that's a result, not an HTTP or transport failure.
curl -s -X POST http://127.0.0.1:26316/v1/exec \
  -H 'Content-Type: application/json' \
  -d '{"args":["diff","v1.docx","v2.docx","--visual","--json","--max-diff-ratio","0.002","--out",".diff"]}'

# One atomic review round: edit comment threads, reply, resolve.
curl -s -X POST http://127.0.0.1:26316/v1/exec \
  -H 'Content-Type: application/json' \
  -d '{"args":["comments","apply","review.docx","--input","edits.json","--reply","Applied","--resolve","--json"]}'

# Accept every pending tracked change (or --id N for one stable w:id).
curl -s -X POST http://127.0.0.1:26316/v1/exec \
  -H 'Content-Type: application/json' \
  -d '{"args":["revisions","accept","contract.docx","--all","--json"]}'

# Force the OS-native renderer for screenshots (Word/PowerPoint on Windows);
# `html` is the headless-Chrome/Edge path, `auto` picks per platform.
curl -s -X POST http://127.0.0.1:26316/v1/exec \
  -H 'Content-Type: application/json' \
  -d '{"args":["view","deck.pptx","screenshot","--render","native","--page","1-3","-o","slide.png"]}'
```

These are still one-shot calls: `serve` rejects long-running verbs (`serve`,
`watch`, `mcp`, `install`) with HTTP 400. `diff` exit 1 and CLI error exits are
returned in the `exit` field rather than mapped to HTTP status codes; check
`exit` and parse `stdout` (the `--json` envelope) yourself.

> On Windows, a non-loopback `HttpListener` prefix may need a one-time URL reservation:
> `netsh http add urlacl url=http://0.0.0.0:26316/ user=%USERNAME%`
