# Launch copy — English

Canonical facts live in the "Fact sheet" below; every platform draft reuses it.
Do not add performance claims that are not in the fact sheet.

## Fact sheet

- **Name:** cmd_op (repo: `office-command-operate`)
- **One-liner:** The Office suite built for AI agents — create, read, and edit Word, Excel, and PowerPoint from one self-contained binary.
- **Repo:** https://github.com/karlmoriaty/office-command-operate
- **License:** Apache-2.0
- **Platforms:** Linux x64/arm64 (glibc and Alpine), Windows x64/arm64
- **Install:** `npm install -g cmd_op` · `scoop bucket add cmd_op https://github.com/karlmoriaty/scoop-bucket && scoop install cmd_op` · one-line installers in the README · `winget install karlmoriaty.cmd-op` (pending review)
- **MCP:** `npx -y cmd_op mcp` (official registry: `io.github.karlmoriaty/cmd_op`)
- **SDKs:** `pip install cmd-op-sdk` · `npm install cmd-op-sdk`
- **Differentiators:** deterministic JSON envelopes, stable DOM-style paths (`/slide[1]/shape[2]`), built-in HTML/PNG renderer so the agent can look at its own output, 350+ Excel functions evaluated on write, no Microsoft Office and no COM.
- **Showcase assets (real output, no templates):** `assets/showcase/word1.gif`, `word2.gif`, `word3.gif`, `excel1.gif`, `excel2.gif`, `excel3.gif`, `assets/first-ppt-gaming.gif`, `assets/move.gif`, `assets/readme-loop.png`.

## Show HN

**Title:** Show HN: cmd_op – An Office suite for AI agents that lets them see their output

**Body:**

> Most Office automation for AI agents is blind. You hand the model `python-docx` or a slide library, it writes a title, and nobody knows the text overflows the shape until a human opens the file.
>
> cmd_op is a single self-contained binary (C#, Apache-2.0) that gives an agent both hands and eyes on `.docx`, `.xlsx`, and `.pptx`:
>
> - every command returns the same deterministic JSON envelope, so the agent parses structure instead of scraping logs;
> - elements have stable paths like `/slide[1]/shape[2]`, so edits are addressed the way a DOM is;
> - `view html`, `view screenshot`, and `watch` render the actual layout with a built-in renderer — the agent can look at its own slide, spot an overlapping chart, and fix it before a human ever opens the deck;
> - 350+ Excel functions are evaluated on write, so the agent reads final values without an Office round-trip;
> - it runs headless on Linux and Windows (no Office, no COM), and ships as an MCP server: `npx -y cmd_op mcp`.
>
> The showcase images in the README are decks and workbooks produced end-to-end by agents through the CLI — no templates, no manual editing.
>
> What I would like feedback on: the JSON schema ergonomics for agents, and which render targets (HTML vs PNG) actually help your agent loop.
>
> Repo: https://github.com/karlmoriaty/office-command-operate

## Product Hunt

- **Name:** cmd_op
- **Tagline (≤60):** The Office suite built for AI agents
- **Description (≤260):** Give any AI agent hands and eyes on Word, Excel, and PowerPoint. One self-contained binary with deterministic JSON, stable document paths, a built-in HTML/PNG renderer so agents can check and fix their own output, 350+ Excel functions, and an MCP server for Claude and Cursor.
- **Topics:** Developer Tools · Artificial Intelligence · Productivity
- **Gallery order:** `readme-loop.png` → `first-ppt-gaming.gif` → `excel3.gif` → `word1.gif` → `move.gif`
- **First comment (maker):**

> I kept running into the same failure mode: an agent writes a 20-slide deck, a title overflows, and nobody notices until a human opens it. cmd_op closes that loop — every command answers with deterministic JSON, and the binary renders the real layout so the agent can look at its own work and fix it. It runs headless on Linux and Windows without Office, and doubles as an MCP server (`npx -y cmd_op mcp`). Happy to answer anything about the renderer or the schema.

## Reddit

Post **at most once per subreddit**, reply to every comment within 24h, and remove the post if a mod asks. Do not cross-post the same title.

### r/mcp

**Title:** An MCP server for Word/Excel/PowerPoint that renders its own output so the agent can self-correct

**Body:**

> I built cmd_op because agents editing Office files are usually blind — the write succeeds, the layout is broken, and only a human notices.
>
> It exposes Office documents over MCP, but the part that matters is the feedback loop: `view html` / `view screenshot` render the actual layout, so Claude (or any client) can look at the slide it just wrote and fix an overflowing title before finishing.
>
> - deterministic JSON for every command
> - stable paths like `/slide[1]/shape[2]`
> - 350+ Excel functions evaluated on write
> - headless, no Microsoft Office, Linux + Windows
>
> Install: `npx -y cmd_op mcp`. Registry entry: `io.github.karlmoriaty/cmd_op`.
>
> Repo and examples: https://github.com/karlmoriaty/office-command-operate

### r/ClaudeAI

**Title:** I gave Claude hands and eyes in Word/Excel/PowerPoint — the MCP server renders its own output so it can fix its mistakes

**Body:** Short version of the above, plus a concrete anecdote: ask Claude to build a 6-slide summary deck, let it screenshot slide 3, watch it shrink a title that overflowed. End with the install line and ask what workflows people want covered next.

### r/LocalLLaMA

**Title:** cmd_op – a headless Office CLI/MCP for local agents (no Office, no COM, deterministic JSON)

**Body:** Lead with headless/self-contained/offline angle: runs on a server or in Docker with no Office installed; JSON in/JSON out; MCP over stdio; binaries for Linux and Windows. Mention 350+ Excel functions and the renderer for self-checking. Ask about model/tool-call compatibility experiences.

### r/commandline

**Title:** cmd_op – one CLI for .docx/.xlsx/.pptx that returns JSON and can render what it wrote

**Body:** CLI-first framing: `create`, `add`, `set`, `query`, `batch`, `merge`, `diff`, `view html`, `view screenshot`. Show a 4-line example. Mention `--json` and the stable paths. Keep it technical, no marketing adjectives.

### r/dotnet

**Title:** A self-contained .NET 10 CLI that edits docx/xlsx/pptx and renders them to HTML/PNG

**Body:** Implementation angle: no COM/Office interop, OOXML handled directly; single-file publish; built-in HTML renderer with charts, OMML equations, and morph transitions; JSON envelopes designed for tool calling. Ask for feedback on trimming/AOT and the rendering pipeline.

## X / Twitter thread

1. Most AI Office tools are blind: the model writes a slide, the layout breaks, a human finds out. I built cmd_op to close that loop — a single binary that gives agents hands *and* eyes on docx/xlsx/pptx. 🧵
2. Every command returns deterministic JSON. Elements have stable paths like `/slide[1]/shape[2]`, so agents navigate documents like a DOM instead of guessing XML.
3. The binary renders the actual layout: `cmd_op view deck.pptx html` or `view screenshot`. The agent looks at its own slide, sees the overflow, fixes it. No human in between.
4. Excel: 350+ functions evaluated on write. The agent reads final values, not formulas it has to re-derive.
5. Works headless on Linux + Windows. No Office, no COM. MCP server included: `npx -y cmd_op mcp`. Apache-2.0.
6. Showcase decks/workbooks in the README were made end-to-end by agents — no templates. Repo: https://github.com/karlmoriaty/office-command-operate

## LinkedIn

> Agents can write text, but until recently they could not *see* the documents they produce. cmd_op is an open-source CLI and MCP server that gives AI agents hands and eyes on Word, Excel, and PowerPoint: deterministic JSON for every operation, stable document paths, and a built-in renderer so the agent can inspect its own slide and fix layout problems before a human opens the file. Runs headless on Linux and Windows without Microsoft Office, evaluates 350+ Excel functions on write, and installs with `npm install -g cmd_op`. Apache-2.0 · https://github.com/karlmoriaty/office-command-operate

## Dev.to / Medium article

**Title:** Closing the render → look → fix loop: giving AI agents eyes on Office documents

**Outline:**

1. The failure mode: blind document APIs, silent layout breakage.
2. Design constraint: one self-contained binary, no Office/COM, deterministic JSON for tool calls.
3. Addressability: stable DOM-style paths and schema-driven commands.
4. The loop: `view html` / `view screenshot` inside the agent's own retry cycle (code snippets).
5. Excel: evaluating 350+ functions on write.
6. Packaging: MCP over stdio, npm/PyPI SDKs, headless CI usage.
7. Lessons: what agents get wrong first (overflow, contrast, z-order) and how the renderer catches it.
8. Call to action: repo, registry entry, feedback wanted.

**Tags:** ai, agents, mcp, dotnet, opensource

## YouTube

- **Title:** cmd_op — the Office suite for AI agents (Word/Excel/PowerPoint, MCP)
- **Description:** first paragraph of the Show HN body + install lines + repo link + chapter list (0:00 what it is, 0:20 the blind-agent problem, 0:45 render→look→fix demo, 1:30 Excel formulas, 2:00 MCP setup, 2:30 install).
- **Tags:** ai agents, mcp, office automation, docx, xlsx, pptx, claude, cursor, cli, dotnet

## Discord (MCP community / Claude Developers)

> Built an MCP server for Office documents — Word, Excel, PowerPoint. The unusual part is that it renders its own output (HTML/PNG), so the agent can look at the slide it just wrote and fix an overflowing title instead of handing a broken file to a human. Deterministic JSON, stable paths like `/slide[1]/shape[2]`, 350+ Excel functions evaluated on write, headless Linux/Windows, no Office needed. `npx -y cmd_op mcp` · https://github.com/karlmoriaty/office-command-operate — feedback on the tool schema very welcome.
