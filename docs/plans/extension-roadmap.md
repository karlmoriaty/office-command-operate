# cmd_op 扩展路线图（2026-12）

- 状态：M1–M4 已交付（v1.5.0）；待办为复盘项
- 基线：v1.3.4（计划起点）；当前 v1.5.0
- 范围：三个功能闭环 + 四个分发面。原则是加深 agent 闭环，不铺格式广度。

## 0. 结论先行

三个闭环（渲染回归 / 批注修订 / 官方示例插件）+ 分发面（插件生态 / MCP / HTTP API / SDK 与 Skills）分三批交付：

| 批次 | 内容 | 估时 | 依赖 |
| --- | --- | --- | --- |
| A | M1 渲染回归 + M3 EPUB 示例插件（目录不冲突，可并行） | 10 个工作日 | 无 |
| B | M2 批注修订闭环 | 6 个工作日 | 复用 batch 引擎 |
| C | M4 分发面跟进 | 4 个工作日 | M1/M2 命令定稿 |

单人约 3 周；双人并行约 2 周。

## 1. 现状核对（证据）

| 能力 | 现状 |
| --- | --- |
| 结构化 diff | `diff` 支持 docx 段落 / xlsx 行 / pptx 文本行，`--json`，退出码 0/1/2；无像素级比对 |
| 渲染 | `view <mode>` 支持 html / svg / screenshot / pdf（`HtmlScreenshot`，依赖本机 Chrome/Edge），`--page` / `--grid` |
| 批注与修订 | Word `CommentsExt`、PPT `Comments` 存在；tracked change 仅 `remove`/`move` 的 `--prop trackChange.author` 记录；**无 accept/reject 命令** |
| 插件 | 协议 v1 final draft，3 种 kind（dump-reader / exporter / format-handler）+ 2 种 reserved；发现顺序 env → `~/.cmd_op/plugins` → 内置 → PATH；有 `plugins list/info/lint`；**零已发布插件** |
| MCP | `McpServer` 直接代理 CLI（`command` 参数），screenshot 有专门内容类型；新命令天然可用 |
| serve | `POST /v1/exec` 通用执行，拒绝长运行命令；Bearer 令牌保护非回环绑定 |
| SDK | `sdk/node`、`sdk/python`，命名管道通信 |
| skills | 10 个包，内嵌资源经 `load_skill` 输出 |

## 2. 需求池与优先级

评分：ICE = I × C × E / 10（1-10 分）。

| 需求 | I | C | E | ICE | MoSCoW |
| --- | --- | --- | --- | --- | --- |
| 渲染回归（pixel diff） | 9 | 8 | 6 | 43.2 | Must |
| EPUB 示例插件（生态冷启动） | 7 | 8 | 7 | 39.2 | Must |
| 批注修订闭环 | 8 | 7 | 5 | 28.0 | Must（本期） |
| serve + 文档补齐 | 5 | 9 | 9 | 40.5 | Should |
| SDK 新命令封装 | 6 | 8 | 8 | 38.4 | Should |
| MCP 工具面 | 5 | 8 | 8 | 32.0 | Should |
| skills 更新与新增 | 6 | 9 | 9 | 48.6 | Should（顺带完成） |

## 3. 里程碑

### M1 渲染回归（render diff）

**目标**：agent 改完文档能自检"版式是否被改坏"，形成 `screenshot → 修改 → diff --render` 闭环。

**范围（做）**

- 扩展 `diff`：`cmd_op diff <a> <b> --render`
  - 复用 `view screenshot` 渲染，同视口（默认 1600×1200，可 `--page`）
  - `--json` 输出：`{format, identical, pages:[{page, diffRatio, changedRegions:[{x,y,w,h}]}], viewport}`
  - `--out <dir>` 写 `a.png` / `b.png` / `diff.png`（差异热区叠色）
  - 阈值：`--pixel-tolerance`（每通道默认 8）、`--max-diff-ratio`（默认 0；CI 建议 0.002）
  - 退出码沿用：0 一致 / 1 有差异 / 2 错误
- 差异区域聚类：膨胀 2px 后连通域，输出最多 N 个热区
- 渲染一致性 smoke：同一文档两次截图必须逐像素一致（字体、DPR、Chrome 版本因素先固化）

**范围（不做）**：语义级"哪个元素移动了"、跨平台字体渲染归一化。

**技术要点**：像素比对首选 SkiaSharp（MIT，跨平台，包体约 +10MB）；备选"在既有 headless 页面用 canvas 比对"（零新依赖、大文档慢）。M1 第 1 天做 spike 决策。

**验收（Given / When / Then）**

- Given 同一文档复制两份，When `diff --render`，Then exit 0 且 diffRatio = 0
- Given 某 shape 左移 20px，When `diff --render --json`，Then exit 1，changedRegions 命中该 shape bbox（IoU > 0.5）
- Given 50 页 docx，When `diff --render`，Then 总耗时 < 60s
- Given 非法参数或插件缺失，Then `{success:false, error:{code}}`，不产生半成品输出

**测试**：examples 固定 fixture；envelope-check 新增场景；capability-index 文档不漂移。

**文档**：`docs/commands/diff.md`、README 能力表、SKILL.md 自愈 recipe。

### M2 批注修订闭环

**目标**：审阅意见（评论）能驱动修改，修订可接受/拒绝。

**命令**

- `cmd_op comments list <doc> [--json]`（docx / pptx）：id、作者、时间、锚定文本或路径、resolved、回复
- `cmd_op comments apply <doc> --input edits.json [--reply <text>] [--resolve] [--author <name>] [--out <path>]`
  - `edits.json`：`[{commentId, path|selector, action: replace|insertAfter|delete, text?}]`
  - 原子写入：全部成功才落盘（沿用 `AtomicPackageWriter` / batch 引擎）
- `cmd_op revisions list <doc> [--json]`（docx）
- `cmd_op revisions accept|reject <doc> [--id N|--all] [--out <path>]`

**范围（不做）**：xlsx/pptx 修订 accept/reject、评论线程嵌套编辑（v1 只 docx 修订）。

**验收**

- Given 含 3 条评论的 docx，When `comments apply` 提供 3 条映射并 `--resolve`，Then 正文更新、评论 resolved、每条有回复，exit 0
- Given 2 条修订，When `revisions accept --all`，Then 无 `w:ins`/`w:del` 残留、文本为终态
- Given 非法 selector，Then 不产生任何写入，返回 `{success:false, error:{code:"bad_selector"}}`

**测试**：`examples/review/` fixtures、round-trip dump、PPT 评论回归。

**文档**：`docs/commands/comments.md`、`docs/commands/revisions.md`；`skills/cmd_op-docx` 增加评论工作流。

### M3 官方示例插件（EPUB exporter）

**目标**：把插件协议从文档变成可抄的样板，跑通 lint + 端到端。

**产物**

- `plugins/examples/exporter-epub/`：manifest（响应 `--info`）、入口脚本（Node，Python 作为第二模板）、README、fixture、测试
- 调用路径：`cmd_op view book.docx epub --out book.epub`（exporter kind，与 pdf 同路径）
- CI：`cmd_op plugins lint` + EPUB 结构校验（zip 内 `mimetype` 为第一个且未压缩、`META-INF/container.xml`、`OEBPS/*.xhtml`）
- `docs/plugins/authoring.md`：kind 选择树、发现路径、manifest 字段、错误码、调试方法；协议状态从 final draft → v1

**范围（不做）**：`.doc` dump-reader 示例（依赖外部转换器，列为 stretch）、插件市场/目录服务。

**验收**

- Given 已安装示例插件，When `view book.docx epub`，Then 生成合法 EPUB，`plugins list` 可见
- Given 未安装，When 同上，Then 明确 `plugin_not_found`，不崩溃
- 新作者照 `authoring.md` 30 分钟内跑通模板

### M4 分发面跟进

- **MCP**：`tools/list` 增加带 schema 的 `run` / `diff_render` / `view_screenshot`，保留通用 `command`；说明补新命令示例
- **serve**：文档补 `--render` 等传参示例；SDK 封装上移；`GET /v1/capabilities` 列为低优先
- **SDK**：node / python 各加 `render_diff` / `comments_apply` / `revisions_accept`，含类型与错误码，版本按 n.n.n 递增
- **skills**：更新 `cmd_op-docx`、`cmd_op-pptx`；新增 `cmd_op-qa-render`（渲染回归最小工作流）；重新生成内嵌 `load_skill` 资源
- **文档**：README / SKILL.md / `docs/commands/README.md` 能力表；capability-index 通过

## 4. 排期

| 周 | 工作 |
| --- | --- |
| W1 | M1 spike + 实现 + 测试；并行搭 M3 脚手架 |
| W2 | M1 文档收尾；M3 完成 + CI；M2 开工 |
| W3 | M2 完成；M4 并行；发布 + 复盘检查点 |

依赖关系：M3 独立；M2 依赖现有 batch 引擎；M4 依赖 M1/M2 命令定稿。

## 5. 质量闸门（每个里程碑 DoD）

1. `dotnet build` 与现有 conformance 全绿
2. envelope-check 新增场景通过
3. capability-index 无漂移
4. 新命令有 `docs/commands` 页面（由 help 生成）
5. screenshot 路径 bench 不回退 > 10%
6. README / SKILL / 中英 README 能力表同步
7. 版本号按 n.n.n 规则递增，走既有 GitHub Release → npm 流程

## 6. 成功指标（上线后 30 天）

- 渲染回归：6 个人为改动 fixture 捕获率 100%；同一文档 3 次渲染误报率 < 2%
- 批注修订：单命令完成"读评论 → 改 → 回评 → 解决"；示例文档 100% 通过
- 示例插件：从零到跑通 ≤ 30 分钟；`plugins lint` 0 error
- 分发面：MCP / SDK 文档覆盖新命令 100%

## 7. 复盘检查点

- M1 完成：记录渲染一致性问题（字体、DPR、Chrome 版本）→ 写入 troubleshooting
- M3 完成：1-2 名插件作者上手访谈 → 调整 authoring.md
- 全部完成 4 周后：retro（哪些闭环真被使用、哪些是自嗨）

## 8. 待决问题

1. 像素比对依赖：SkiaSharp（快，包体 +10MB）vs headless canvas（零依赖，慢）→ M1 第 1 天 spike 决定
2. EPUB 示例语言：Node（与 sdk/node 一致）优先，Python 作为第二模板
3. `revisions accept/reject` 是否覆盖 pptx/xlsx → 建议 v1 仅 docx
4. 是否拆独立插件仓库（cmd_op-plugins）→ 先放本仓 `plugins/examples`，跑通后再评估

## 9. 进度记录

### M1 渲染回归 — 完成（v1.3.5）

- `diff --visual`：逐页像素比对、变化区域聚类、`diff.png` 产物；`--max-diff-ratio` 阈值闸门
- `view screenshot` 渲染管线复用现有 headless Chrome/Edge 打印路径
- `tools/envelope-check/scenarios/visual-diff.json`（`minVersion 1.3.5`）
- `docs/commands/diff.md` 更新；版本号 1.3.5

### M2 批注修订 — 完成（v1.4.0）

- `comments list`（docx/pptx，含 legacy + p188 modern comment）、`comments apply`（JSON 编辑单、`--reply`/`--resolve`/`--author`/`--out`，原子 all-or-nothing）
- `revisions list` / `revisions accept|reject --id N|--all`（docx，temp copy + `MoriatyReplaceFile` 原子提升；未知 id 返回 `not_found`）
- 新增 handler 原语 `WordHandler.ReplaceTextAtPath`（整段改写，补齐 `set paragraph` 无 `text` 的缺口）
- 夹具：`examples/review/comments.{sh,md,docx}`、`apply-edits.json`、`bad-edits.json`（复用 `examples/word/revisions.docx`）
- 场景：`review-comments.json`、`review-revisions.json`（`minVersion 1.4.0`），13 步全绿
- 文档：`docs/commands/comments.md`、`revisions.md`；README / SKILL.md / docs/commands/README 能力表同步；版本号 1.4.0

### M3 官方示例插件 — 完成（v1.5.0）

- `plugins/examples/exporter-epub/`：.NET 无依赖控制台程序（`AssemblyName=plugin`，发现路径只认 `plugin.exe`/`plugin`，故不走 Node 模板）；`--info` manifest + `export <docx> --out <epub>`，Heading→章节、EPUB3 OCF（mimetype 首条且 stored、container.xml、OPF、nav、每章 XHTML）
- `plugins lint`：exporter 分支跑 `export <fixture> --out <tmp>`，用 `ExportOutputCheck` 校验产物（EPUB OCF 20 项 / PDF header+EOF），JSON 带 `kind`、逐项 `checks`；dump-reader 行为不变（新增 `kind`/`warnings` 字段）
- `view <file> epub`：exporter 插件路径复用 `ExporterInvoker`；无插件时 `exporter_not_found`（无内置回退）
- `docs/plugins/authoring.md`（kind 选择树、发现顺序、manifest、错误码、调试、清单）；`docs/commands/{view,plugins}.md` 按 1.5.0 help 重新生成
- 夹具：`examples/word/document-formatting.docx`；验证：lint 20/20 通过，`view … epub` 端到端生成合法 EPUB，无插件时错误码符合预期
- README / SKILL.md / `skills/cmd_op/SKILL.md` / `docs/commands/README.md` 能力表同步；版本号 1.5.0

### M4 分发面跟进 — 完成（v1.5.0）

- MCP server 从单一 `cmd_op` 代理扩到 4 个工具：`cmd_op` / `run`（别名，`command` 支持字符串或 argv 数组，`anyOf` schema 兼容 Gemini）、`diff_render`（`a`/`b` + `out_dir`/`page`/`pixel_tolerance`/`max_diff_ratio`，差异是正常结果 `isError:false`）、`view_screenshot`（返回 text + image 内容块，`page`/`grid`/`range`/`render`/`width`/`height`/`out`）；未知工具 → `-32602` 并列出可用工具
- serve：`docs/commands/serve.md` 按 1.5.0 重新生成，新增 "Review and render workflows"（`diff --visual`、`comments apply`、`revisions accept`、`view … screenshot --render native` 的 `/v1/exec` 调用；说明 diff 退出 1 是结果、错误以 `exit` 字段返回而非 HTTP 状态）
- Node SDK 1.5.0：`renderDiff` / `commentsApply`（列表或 JSON 文件路径，临时文件 `finally` 清理） / `revisionsAccept`（`{id}` 或 `{all:true}`），共用 `runJsonCli`（仅 `diff` 允许退出 1，解包 envelope `data`）
- Python SDK 1.5.0：`render_diff` / `comments_apply` / `revisions_accept`，同语义；`__all__` 与 README 同步
- 文档：`docs/commands/mcp.md` 重写（4 工具表 + 协议行为 + 注册）；README / SDK README 增加 review loop 与 render regression 示例
- skills：`cmd_op-docx`（`comments list/apply`、`revisions list/accept|reject` 闭环 + 改完必看渲染）、`cmd_op-pptx`（`--render auto|native|html`、`diff --visual`、pdf/epub 出口）、`cmd_op-xlsx`（`view screenshot --range`、`diff --visual` 回归）
- 验证：CLI 全量构建 0 警告 0 错误；envelope-check 11 场景 37 步 0 失败；capability-index 0 error / 129 warning；Node `tsc` 通过；Python 三个新助手对真实二进制冒烟（identical 渲染、33 条修订全接受、无效 commentId 走 `comment_not_found` 且临时文件已清理）

### 待办

- 全量 conformance 套件回归（已并入 M4 验证节；后续 CLI 变更继续全跑）
- 插件作者上手访谈 → 调整 `docs/plugins/authoring.md`（M3 复盘检查点）
