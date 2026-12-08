# cmd_op 宣发执行手册

本文件是唯一入口：现状、已代做事项、需要你亲自操作的清单、发布节奏与素材索引。

## 一、已完成（本次会话代做）

| 项 | 结果 |
|---|---|
| Scoop 安装修复 | 新建 <https://github.com/karlmoriaty/scoop-bucket>（含 `bucket/cmd_op.json`，x64/arm64，`checkver`+`autoupdate` 自动跟进新版本）；6 个 README 的安装命令补上 `scoop bucket add` |
| winget 提交 | manifest 已过本地 `winget validate`；PR <https://github.com/microsoft/winget-pkgs/pull/500198> |
| Docker 资产 | `docs/launch/docker/` 下 Dockerfile + `server.yaml` 草稿 + 构建/提交流程（本机 Docker 引擎未启动，镜像未构建） |
| 发布文案 | `docs/launch/copy-en.md`、`docs/launch/copy-zh.md`（HN/PH/Reddit/X/LinkedIn/Dev.to/YouTube/Discord + V2EX/少数派/掘金/知乎/B站/即刻/公众号） |
| 仓库元数据 | GitHub topics 已满 20 项且覆盖完好（office/word/excel/pptx/mcp/ai-agents/claude/cursor…），无需调整 |

此前已完成：npm `cmd_op@1.3.4`、PyPI `cmd-op-sdk`、Official MCP Registry（`io.github.karlmoriaty/cmd_op`）、Glama 收录、awesome-mcp-servers PR [#21716](https://github.com/punkpeye/awesome-mcp-servers/pull/21716)（open，未合并）。

## 二、需要你亲自操作（账号绑定 / 需真人）

按优先级排序：

1. **winget PR**：bot 已提示需要签署 Microsoft CLA——在 PR 里回复一行 `@microsoft-github-policy-service agree`（个人贡献者标准做法）即可，无需打开网页。之后等 Validation Pipeline 通过、由审核合并。
2. **awesome-mcp-servers #21716**：已 open 4 天。若 bot 无新评论，可在 PR 下礼貌 ping 一句（文案：`Hi! Just checking whether anything else is needed from my side for this entry.`）。合并后把 `docs/launch/mcp-directories.md` 的状态改成 Live。
3. **Product Hunt**：用 copy-en.md 的 Product Hunt 段落，图库顺序已给出（`readme-loop.png` → `first-ppt-gaming.gif` → `excel3.gif` → `word1.gif` → `move.gif`）。建议周二/周三 00:01 PT 上线，全天回复评论。
4. **Show HN**：同日或次日，美东上午 8-10 点（北京时间 20-22 点）提交，标题与正文直接用 copy-en.md。上线后 4 小时内回复每条评论。
5. **Reddit**：先 r/mcp，24 小时后再 r/LocalLLaMA 与 r/ClaudeAI（避免被判刷屏）；r/dotnet、r/commandline 视反馈再发。每个 subreddit 只发一次。
6. **X / LinkedIn**：X 用 6 条 thread 原文；LinkedIn 用长帖原文。都附仓库链接与 `first-ppt-gaming.gif`。
7. **V2EX**：发布到「分享创造」节点，用 copy-zh.md 正文；附 1 张 excel3.gif。发帖后当天回帖。
8. **少数派**：按选题和大纲写成成稿投稿（需要真人作者署名与编辑沟通）。
9. **掘金 / 知乎**：掘金发技术文（提纲在 copy-zh.md）；知乎回答相关问题并附仓库链接。
10. **B 站**：按 90 秒分镜录制，简介放仓库链接与安装命令。
11. **Docker MCP Catalog**：启动 Docker Desktop（Linux 引擎）→ 按 `docs/launch/docker/README.md` 构建并推送 ghcr.io（需要 PAT 带 `write:packages`）→ 将 package 设为 public → 向 docker/mcp-registry 提 PR。
12. **mcp.so**：$39 付费收录，是否购买由你决定；不买就维持跳过。
13. **PulseMCP / Smithery**：PulseMCP 开放后会自动抓取官方 registry；Smithery 目前支持 stdio 本地 server，值得重看一次是否可收录。

## 三、建议发布节奏

- **D-1**：确认 winget PR 校验状态；准备 PH 素材（图库顺序）；GitHub 仓库打 v1.3.4 Release 说明补一句 "Also on winget/Scoop"（可选）。
- **D0**：Product Hunt + Show HN 同日上线（PH 00:01 PT，HN 早 8-10 点 PT）；X thread + LinkedIn 紧随；V2EX 当晚。
- **D+1**：r/mcp；回复所有渠道评论。
- **D+2**：r/LocalLLaMA、r/ClaudeAI；少数派/掘金成稿提交。
- **D+3**：B 站视频；知乎回答。
- **D+7**：跟进 awesome PR、winget PR；看数据决定是否补 r/dotnet、r/commandline。

发布守则：每个平台只发一次、不重复标题；HN 不要拉票；Reddit 遵守各版自promo规则，被要求撤帖就撤；所有渠道 24 小时内回评。

## 四、素材索引

- 视觉：`assets/readme-loop.png`（闭环示意）、`assets/showcase/{word1..3,excel1..3}.gif`（真实生成物轮播）、`assets/first-ppt-gaming.gif`（PPT 演示）、`assets/move.gif`（元素移动）、`assets/social-preview.png`（仓库社交预览）。
- 文案：`docs/launch/copy-en.md`、`docs/launch/copy-zh.md`。
- 安装/接入事实：见 copy-en.md 的 Fact sheet（一行安装、MCP、SDK、平台矩阵）。

## 五、度量

- GitHub：stars、traffic（clone/views）、issue/PR 数。
- 分发：npm 周下载量（`npm view cmd_op`）、PyPI 下载、winget/Scoop 安装（winget 有 `winget install` 统计入口；Scoop 无公开计数）。
- 渠道：PH 排名与评论数、HN 分数与评论、V2EX 收藏、Reddit upvote 与评论。
- 转化：README 到 `npx -y cmd_op mcp` 的点击（用 UTM 或 GitHub traffic 间接判断）。
