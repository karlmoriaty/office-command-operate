# MCP directory submissions

See `promotion-playbook.md` in this folder for the full launch plan (winget,
Scoop, Docker MCP Catalog, community posts).

Status of cmd_op in the MCP ecosystem, with the exact copy and reproducible
steps for each platform. Repo-side prerequisites are committed:
`server.json` (official registry), `mcpName` in `npm/package.json`, and the
generic client config in the root README.

> **Status (2026-12-05):** the rename is complete, npm `cmd_op@1.3.4` and
> PyPI `cmd-op-sdk@1.3.4` are live, and the official registry entry
> `io.github.karlmoriaty/cmd_op@1.3.4` is active. The Glama listing is live,
> and the awesome-list PR
> ([#21716](https://github.com/punkpeye/awesome-mcp-servers/pull/21716)) is
> open and mergeable, waiting on review.

## Canonical copy

- **Name:** cmd_op (short name of `office-command-operate`)
- **Registry name:** `io.github.karlmoriaty/cmd_op`
- **One-liner:** The Office suite built for AI agents — create, read, and edit
  Word, Excel, and PowerPoint from one self-contained binary.
- **Description:** Create, read, and edit Word, Excel, and PowerPoint documents
  from one self-contained binary. Deterministic JSON, stable DOM paths, built-in
  HTML/PNG rendering, and 350+ Excel functions evaluated on write.
- **Repository:** https://github.com/karlmoriaty/office-command-operate
- **Install (stdio):** `npx -y cmd_op mcp`

## Status

| Platform | Mechanism | State |
|---|---|---|
| Official MCP Registry | `server.json` + `publish-mcp-registry.yml` | **Live:** `io.github.karlmoriaty/cmd_op@1.3.4` (verified 2026-12-04) |
| Glama | submit + claim from a GitHub repository | **Live** — submitted and claimed by `karlmoriaty`; <https://glama.ai/mcp/servers/karlmoriaty/office-command-operate> |
| mcp.so | submit form | Skipped — the submit page only offers a $39 paid listing |
| PulseMCP | submit form | Paused by PulseMCP since 2026-09-03; they pick up the official registry automatically when they reopen |
| awesome-mcp-servers | PR to `punkpeye/awesome-mcp-servers` | **PR opened** — [#21716](https://github.com/punkpeye/awesome-mcp-servers/pull/21716) (2026-12-04); backlink in README under "Listed on Glama" |
| Smithery | publish URL or `.mcpb` | Not applicable yet — stdio-only, no hosted endpoint |

## Official MCP Registry

`server.json` at the repository root carries the npm package and the `mcp`
positional argument, and `npm/package.json` has the matching `mcpName`, which
is how the registry verifies package ownership. The entry is live at
`1.3.4`.

Future releases publish automatically: `.github/workflows/publish-mcp-registry.yml`
runs when a draft release is published, logs in with GitHub OIDC, and retries
while the npm version propagates. Verify with:

```bash
curl -s "https://registry.modelcontextprotocol.io/v0/servers?search=cmd_op&version=latest"
```

If the workflow fails, republish manually (prebuilt binaries at
<https://github.com/modelcontextprotocol/registry/releases>):

```bash
mcp-publisher login github
mcp-publisher publish
```

## Glama

Glama ingests the official MCP registry, but the listing did not appear on its
own: on 2026-12-04 the public page returned 404 until it was submitted and
claimed manually. It is now live, and both the listing page and the score
badge return 200.

The submission and claim below are kept as a reference for future repo
renames; the admin page is
<https://glama.ai/mcp/servers/karlmoriaty/office-command-operate/admin>.

1. Submit: open <https://glama.ai/mcp/servers/submit> and fill in the
   GitHub repository URL, display name `cmd_op`, and the canonical
   one-liner. Indexing runs license detection, a security scan, and a health
   test; most submissions pass within minutes.
2. Claim: sign in at <https://glama.ai/sign-in> with the `karlmoriaty` GitHub
   account, then open
   <https://glama.ai/mcp/servers/karlmoriaty/office-command-operate/admin>. Repo ownership
   grants access immediately; the admin page can edit the display name,
   description, categories, and listing README.
3. `glama.json` is only for organization-owned repositories, so this personal
   repo does not need one. Use **Sync Server** on the admin page after future
   releases.

## mcp.so

Skipped by decision: the submit page at <https://mcp.so/submit> only offers a
$39 one-time paid listing.

## PulseMCP

Submissions have been paused since 2026-09-03. <https://www.pulsemcp.com/submit>
currently reads "submissions and changes are temporarily paused" and tells
publishers to use the Official MCP Registry, which they pick up automatically
once the directory reopens. No action: just re-check later.

## awesome-mcp-servers

From `CONTRIBUTING.md` in `punkpeye/awesome-mcp-servers`:

- the server needs a public GitHub repository (satisfied);
- the PR must include a backlink to the Glama listing — either from the project
  website or a badge in the project `README.md` — noted in the PR description;
  backlinks are checked before merging;
- one server per line, alphabetical within the category, matching the existing
  format.

The Glama listing is live and the root `README.md` carries the backlink, so
the PR is open at
<https://github.com/punkpeye/awesome-mcp-servers/pull/21716>. The steps below
are the reproducible path for any future submission:

1. Add a Glama section to the root `README.md` (the backlink the reviewers
   check):

   ```markdown
   ## Listed on Glama

   [![cmd_op MCP server](https://glama.ai/mcp/servers/karlmoriaty/office-command-operate/badges/score.svg)](https://glama.ai/mcp/servers/karlmoriaty/office-command-operate)

   Browse the server's tools and quality score, or test it online with the
   [MCP Inspector](https://glama.ai/mcp/inspector).
   ```

2. Fork and branch:

   ```bash
   gh repo fork punkpeye/awesome-mcp-servers --clone --remote
   cd awesome-mcp-servers
   git checkout -b add-cmd_op
   ```

3. In `README.md`, under `### 🏢 Workplace & Productivity` (after the
   `kadalcc/deck` line), insert:

   ```markdown
   - [karlmoriaty/office-command-operate](https://github.com/karlmoriaty/office-command-operate) [![karlmoriaty/office-command-operate MCP server](https://glama.ai/mcp/servers/karlmoriaty/office-command-operate/badges/score.svg)](https://glama.ai/mcp/servers/karlmoriaty/office-command-operate) #️⃣ 🏠 🪟 🐧 - Create, read, and edit Word, Excel, and PowerPoint from one self-contained binary with deterministic JSON, stable document DOM paths, built-in HTML/PNG rendering and formula evaluation.
   ```

   Legend, as of this writing: `#️⃣` C# codebase, `🏠` local service, `🪟`
   Windows, `🐧` Linux. Change the emoji set if the legend changes.

4. Commit and push:

   ```bash
   git add README.md
   git commit -m "Add cmd_op (Office documents for AI agents)"
   git push -u origin add-cmd_op
   ```

5. Open the PR:
   <https://github.com/punkpeye/awesome-mcp-servers/compare/main...karlmoriaty:add-cmd_op?expand=1>

   - Title: `Add cmd_op (Office documents for AI agents)`
   - Body: one paragraph on what the server does, the install line
     `npx -y cmd_op mcp`, and the Glama backlink URL with a note
     that it lives in the project README.
