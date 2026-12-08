# 发布文案 — 中文

事实口径见 `copy-en.md` 的 Fact sheet，中文文案不要新增未经证实的性能数字。

## V2EX（分享创造）

**标题：** [分享创造] cmd_op：给 AI Agent 装上操作 Office 的手和眼（Word/Excel/PPT 的 CLI + MCP）

**正文：**

> 大家好，分享一个自己做了很久的开源项目 cmd_op。
>
> **起因**：让大模型写 PPT/Excel 时最难受的一点是"盲写"——代码没报错，文件生成了，但标题溢出、图表压字只有人打开文件才发现。现有 Office 库给模型的是一套看不见结果的 API。
>
> **cmd_op 是什么**：一个自包含二进制（C#，Apache-2.0），让人或 Agent 用命令行的方式创建、读取、修改 .docx/.xlsx/.pptx：
>
> - 每条命令返回统一的确定性 JSON，Agent 解析结构化结果，不用正则抓日志；
> - 元素有稳定路径（如 `/slide[1]/shape[2]`），像操作 DOM 一样操作文档；
> - 内置 HTML/PNG 渲染：`view html`、`view screenshot` 让 Agent 看自己写出来的版面，发现溢出/重叠后自己改掉——这就是"渲染 → 看 → 修"闭环；
> - Excel 侧写入时求值 350+ 函数，Agent 直接读结果值，不用回 Office 重算；
> - 无 Office、无 COM，Linux 和 Windows 都能 headless 跑，也能作为 MCP server 给 Claude/Cursor 用。
>
> **安装**：
> ```
> npm install -g cmd_op
> # 或 Windows
> scoop bucket add cmd_op https://github.com/karlmoriaty/scoop-bucket
> scoop install cmd_op
> ```
> MCP：`npx -y cmd_op mcp`
>
> **试用**：
> ```
> cmd_op create deck.pptx
> cmd_op add deck.pptx / --type slide --prop title="Hello, World!"
> cmd_op view deck.pptx screenshot -o slide1.png
> ```
>
> README 里的展示图（论文、年报、仪表盘、游戏页 PPT）全部是 Agent 通过 cmd_op 从零生成，没有模板。
>
> 仓库：https://github.com/karlmoriaty/office-command-operate
>
> 想听听大家意见：JSON schema 对 Agent 是否顺手？你们更常用 HTML 还是 PNG 作为检查目标？

## 少数派（投稿选题）

**标题：** 让 AI 真正"会做" PPT：cmd_op 的渲染—检查—修复闭环

**摘要：** 大多数 AI 生成文档的工具是"写完就发"，版面错误只能靠人兜底。本文介绍一个开源命令行工具，如何让 Agent 看见自己做的幻灯片并自行修正，以及它在 Excel 公式、文档合并上的能力。

**正文结构：**

1. 场景切入：让 AI 做年终汇报 PPT，为什么总要返工（盲写问题）。
2. 一个反直觉的思路：给 Agent 一双"眼睛"——把文档渲染成图，让模型自己看。
3. cmd_op 上手：安装、三条命令做一个页面。
4. 深一点：稳定路径、确定性 JSON、350+ Excel 函数写入即算、模板合并。
5. 接入 Claude/Cursor：MCP 配置。
6. 局限与适用人群（谁不需要它）。
7. 结尾：仓库链接、Apache-2.0、欢迎反馈。

## 掘金（技术文章）

**标题：** 用自研 HTML 渲染器给 AI Agent 一双看 Office 的眼睛：cmd_op 设计复盘

**提纲：**

1. 问题：OOXML 的"盲 API"为何让 Agent 频繁返工。
2. 为什么不用 Office Interop / LibreOffice 无头转换（部署成本、确定性、速度）。
3. 架构：单一 .NET 二进制；命令层 → OOXML 操作层 → 内置渲染层。
4. JSON 信封与稳定路径：让工具调用可预测（错误码设计）。
5. 渲染细节：图表、OMML 公式、morph 过渡；PNG 截图管线。
6. 公式引擎：写入时求值的 350+ 函数。
7. MCP 封装：stdio server 与 SDK（Python/Node）。
8. 踩坑清单：z-order、字体度量、分页差异。
9. 结语与仓库链接。

**标签：** AI、MCP、.NET、开源、办公自动化

## 知乎（回答）

**问：** 有没有能让 AI 自动生成 PPT/Excel，而且排版基本不用返工的工具？

**答（骨架）：** 先说结论——多数工具的问题不是"生成不了"，而是"生成后没人检查"。可以介绍 cmd_op 的思路：确定性 JSON + 渲染回看，Agent 自己发现溢出再修；给出安装命令和一个最小示例；对比 python-docx / openpyxl 的盲写模式；附仓库链接。保持"经验分享"口吻，避免硬广。

## B 站（90 秒视频脚本）

| 时间 | 画面 | 解说词 |
|---|---|---|
| 0-8s | 终端 `npm install -g cmd_op` | "给 AI 装一双看 Office 的眼睛，一行命令。" |
| 8-25s | `cmd_op create deck.pptx` + `cmd_op watch`，浏览器预览自动刷新 | "建一个 PPT，浏览器实时预览，每改一条命令就刷新。" |
| 25-45s | `add --type slide` 写入一个超长标题，`view screenshot` 出图，标题明显溢出 | "问题来了：标题太长了，溢出了。人通常到这一步才发现。" |
| 45-65s | `set` 缩短字号/文本，再截图，正常 | "让 Agent 自己截图看结果，发现溢出，改字号——不需要人。" |
| 65-80s | 打开 Excel 仪表盘 GIF（assets/showcase/excel3.gif） | "Excel 这边，350 多个函数写入即算，直接读结果。" |
| 80-90s | 仓库页面 + 标题"cmd_op · Apache-2.0" | "开源，Linux/Windows 都能跑，链接在简介。" |

## 即刻 / 微博（短文）

> 让 AI 做 PPT 最容易翻车的不是内容，是排版：标题溢出、图表压字，写完没人看。cmd_op 的做法是给 Agent 一双眼睛——命令返回确定性 JSON，还能把文档渲染成图让它自己看、自己改。单文件安装，无 Office，支持 Word/Excel/PPT + MCP。开源：https://github.com/karlmoriaty/office-command-operate

## 微信公众号（导语）

> 当 AI 开始"做"而不是"写"文档，盲写就成了最大瓶颈。本文介绍一个开源工具 cmd_op：一个二进制、确定性 JSON、自带渲染器，让 Agent 在交付前先看一眼自己的作品。附安装与上手示例。
