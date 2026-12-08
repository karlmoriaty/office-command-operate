<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/readme-editorial-dark.svg">
  <img src="assets/readme-editorial-light.svg" alt="cmd_op — 에이전트가 Office를 보게 합니다. AI 에이전트를 위한 Office 제품군: Word, Excel, PowerPoint를 하나의 바이너리로." width="100%">
</picture>

<p align="center">
  <a href="https://github.com/karlmoriaty/office-command-operate/releases"><img src="https://img.shields.io/github/v/release/karlmoriaty/office-command-operate?style=flat-square&label=release" alt="Release"></a>
  <a href="https://github.com/karlmoriaty/office-command-operate/stargazers"><img src="https://img.shields.io/github/stars/karlmoriaty/office-command-operate?style=flat-square&label=stars" alt="Stars"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-Apache--2.0-blue?style=flat-square" alt="License"></a>
  <a href="https://www.npmjs.com/package/cmd_op"><img src="https://img.shields.io/npm/v/cmd_op?style=flat-square&label=npm" alt="npm"></a>
  <a href="https://pypi.org/project/cmd-op-sdk/"><img src="https://img.shields.io/pypi/v/cmd-op-sdk?style=flat-square&label=pypi" alt="PyPI"></a>
  <img src="https://img.shields.io/badge/platforms-Linux%20%7C%20Windows-555?style=flat-square" alt="Platforms">
  <a href="https://github.com/karlmoriaty"><img src="https://img.shields.io/badge/author-karlmoriaty-181717?style=flat-square&logo=github&logoColor=white" alt="Author"></a>
</p>

<p align="center"><a href="README.md">English</a> · <a href="README_de.md">Deutsch</a> · <a href="README_fr.md">Français</a> · <a href="README_zh.md">中文</a> · <a href="README_ja.md">日本語</a> · <b>한국어</b></p>

<p align="center"><sub>
<a href="#showcase">쇼케이스</a> · <a href="#quick-start">빠른 시작</a> · <a href="#loop">루프</a> · <a href="#what-makes-it-different">차별점</a> · <a href="#core-capabilities">핵심 기능</a> · <a href="#for-ai-agents">AI 에이전트용</a> · <a href="#sdks">SDK</a> · <a href="#command-reference">명령어</a> · <a href="#installation">설치</a> · <a href="#contributing">기여하기</a>
</sub></p>

---

cmd_op은 채팅에서든, 스크립트에서든, 다른 프로그램에서든 모든 AI 에이전트가 `.docx`, `.xlsx`, `.pptx`를 완전히 제어할 수 있게 합니다. Linux와 Windows에서 헤드리스로 실행되고, Microsoft Office가 필요 없으며, 모든 명령이 결정론적 JSON을 반환하는 오픈소스 단일 바이너리(Apache-2.0)입니다.

> **가장 큰 차이는 에이전트가 "볼 수 있다"는 점입니다.** 내장 고충실도 렌더링 엔진이 문서를 HTML과 PNG로 변환하므로, 에이전트는 자신의 출력을 보고 넘친 제목이나 겹친 도형을 찾아 수정할 수 있습니다 — 사람의 개입 없이 *렌더링 → 보기 → 수정* 루프를 닫습니다.

## 시작 경로 선택

<table>
<tr>
<td width="33%" valign="top">
<br/>
<b>에이전트 구축</b><br/>
<sub>손과 눈을 달아 주세요. 한 번 설치로 바이너리, 스킬 파일, MCP를 Claude Code, Cursor, Copilot 등에 연결합니다.</sub><br/><br/>
<a href="#for-ai-agents">에이전트 설정 →</a>
<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>자동화 작성</b><br/>
<sub>모든 형식을 하나의 CLI로. JSON을 넣고 JSON을 받습니다. 스크립트, 파이프, Python/Node 어디서든.</sub><br/><br/>
<a href="#quick-start">빠른 시작 →</a> · <a href="#sdks">SDK</a>
<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>둘러보기</b><br/>
<sub>AI 에이전트가 이미 만들어 내는 결과물을 보세요. 슬라이드, 논문, 대시보드까지. 템플릿도 수작업도 없습니다.</sub><br/><br/>
<a href="#showcase">쇼케이스 →</a>
<br/><br/>
</td>
</tr>
</table>

---

<a name="showcase"></a>

<h2 align="center">쇼케이스</h2>

<p align="center">아래 문서는 모두 AI 에이전트가 cmd_op을 통해 완전 자동으로 생성했습니다 —<br/>
템플릿 없음, 수동 편집 없음.</p>

<p align="center"><b>Word</b></p>

<table>
<tr>
<td width="33%"><img src="assets/showcase/word1.gif" alt="cmd_op 학술 논문 (Word)"></td>
<td width="33%"><img src="assets/showcase/word2.gif" alt="cmd_op 프로젝트 제안서 (Word)"></td>
<td width="33%"><img src="assets/showcase/word3.gif" alt="cmd_op 연간 보고서 (Word)"></td>
</tr>
</table>

<p align="center"><b>Excel</b></p>

<table>
<tr>
<td width="33%"><img src="assets/showcase/excel1.gif" alt="cmd_op 예산 관리 (Excel)"></td>
<td width="33%"><img src="assets/showcase/excel2.gif" alt="cmd_op 성적 관리 (Excel)"></td>
<td width="33%"><img src="assets/showcase/excel3.gif" alt="cmd_op 매출 대시보드 (Excel)"></td>
</tr>
</table>

---

<a name="quick-start"></a>

## 빠른 시작

<p><sub>1분 안에 빈 상태에서 실시간 미리보기 문서까지.</sub></p>

```bash
# Linux
curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh | bash

# Windows (PowerShell)
irm https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1 | iex
```

```bash
cmd_op create deck.pptx

# 라이브 미리보기 → http://localhost:26315 를 열고, 편집할 때마다 자동 새로고침
cmd_op watch deck.pptx

# 두 번째 터미널에서: add / set / remove 마다 브라우저가 즉시 업데이트
cmd_op add deck.pptx / --type slide --prop title="Hello, World!"
```

루프는 이게 전부입니다. `add`, `set`, `remove` 마다 미리보기가 실시간으로 갱신되어 브라우저가 피드백 창이 됩니다.

<a name="loop"></a>

## 루프

<p><sub>렌더링 → 확인 → 수정, 사람 없이 이어집니다.</sub></p>

<p align="center">
  <img src="assets/readme-loop.png" alt="루프: 에이전트가 JSON을 쓰고, cmd_op가 HTML/PNG로 렌더링하며, 에이전트가 결과를 확인해 통과할 때까지 고칩니다" width="100%">
</p>

다른 모든 Office 라이브러리는 에이전트에게 "눈먼" API를 건넵니다. cmd_op은 눈을 줍니다. `view html`, `view screenshot`, `watch`가 실제 레이아웃을 렌더링하므로 실수는 에이전트 스스로 발견합니다 — CI에서도, Docker에서도, 디스플레이 없는 서버에서도.

---

<a name="what-makes-it-different"></a>

## 차별점

<p><sub>보지 못하는 라이브러리를 피드백 루프로 바꾸는 여섯 가지 아이디어.</sub></p>

<table>
<tr>
<td width="33%" valign="top">
<br/>
<b>볼 수 있다</b><br/><br/>
내장 HTML / PNG 렌더러로 에이전트가 자신의 출력을 검사하고 넘친 제목이나 겹친 도형을 수정합니다 — 헤드리스 환경 어디서나.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>결정론적 JSON</b><br/><br/>
모든 명령이 동일한 안정적 스키마와 구조화된 오류 코드로 응답합니다. 로그 정규식 파싱도, 화면 스크래핑도 필요 없습니다.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>경로 기반 주소 지정</b><br/><br/>
모든 요소에 <code>/slide[1]/shape[2]</code> 같은 안정적인 경로가 있습니다. 에이전트는 XML 네임스페이스 없이 DOM처럼 문서를 탐색합니다.<br/><br/>
</td>
</tr>
<tr>
<td width="33%" valign="top">
<br/>
<b>쓰는 즉시 계산</b><br/><br/>
350+ Excel 함수가 작성 시 평가되고 피벗 테이블은 디스크에서 집계됩니다. Office 왕복 없이 최종 값을 읽습니다.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>한 번 설계, 여러 번 채우기</b><br/><br/>
<code>merge</code>가 <code>{{자리표시자}}</code>를 JSON으로 교체합니다. 하나의 레이아웃으로 N개의 보고서를 생성합니다.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>자체 완결형 바이너리 하나</b><br/><br/>
.NET 런타임이 내장되어 있습니다. Office도 Python도 COM도 필요 없습니다 — 다운로드해서 실행하고 어느 언어에서든 호출하세요.<br/><br/>
</td>
</tr>
</table>

아래의 모든 내용은 이 여섯 가지 아이디어의 세부 사항입니다.

<a name="core-capabilities"></a>

## 핵심 기능

<p><sub>슬로건 뒤의 디테일 — 모두 하나의 바이너리에 들어 있습니다.</sub></p>

### 렌더링 엔진 — 에이전트의 "눈"

처음부터 구현한 고충실도 HTML 렌더러가 바이너리에 내장되어 있습니다. 도형, 차트(추세선, 오차 막대, 워터폴, 캔들스틱, 스파크라인), 수식(OMML → LaTeX, KaTeX로 렌더링), Three.js로 렌더링되는 3D `.glb` 모델, 모프 전환, 슬라이드 줌, 도형 효과를 지원합니다. 페이지별 PNG 스크린샷은 렌더링된 HTML을 헤드리스 브라우저에 넘겨 생성됩니다.

```bash
cmd_op view deck.pptx html -o /tmp/deck.html       # 독립 파일, 에셋 인라인
cmd_op view deck.pptx screenshot -o /tmp/deck.png  # 범위 지정은 --page 1-N
cmd_op watch deck.pptx                             # http://localhost:26315
```

> 시각화가 없으면 슬라이드를 만드는 에이전트는 눈먼 채로 나는 것과 같습니다 — DOM은 읽을 수 있지만 제목이 넘쳤는지, 두 도형이 겹쳤는지는 판단할 수 없습니다. 렌더링이 바이너리에 내장되어 있어 이 루프는 CI, Docker, 디스플레이 없는 서버에서도 작동합니다.

### PDF, diff, 로컬 HTTP API

같은 엔진 위의 세 가지 전달 표면:

```bash
# PDF / 인쇄: 내장(Chrome/Edge), 내보내기 플러그인이 있으면 우선
cmd_op view deck.pptx pdf -o deck.pdf      # 슬라이드 원본 13.33×7.5in 페이지
cmd_op view report.docx pdf -o report.pdf  # 첫 섹션 용지 크기

# 문서 비교: 형식별 섹션으로 나눠 줄 단위 비교
cmd_op diff v1.docx v2.docx                # 종료 코드 0 동일, 1 변경
cmd_op diff old.xlsx new.xlsx --json       # {format, identical, added, removed, sections[]}

# SDK / 워크플로 도구용 HTTP API
cmd_op serve --port 26316
curl -s localhost:26316/healthz
curl -s -X POST localhost:26316/v1/exec \
  -d '{"args":["view","deck.pptx","stats"]}'   # -> {exit,stdout,stderr}
```

PDF 내보내기는 HTML 미리보기를 그대로 인쇄합니다(사이드바 숨김, 시트/슬라이드당 한 페이지, `print-color-adjust: exact`). 보이는 그대로 종이에 나옵니다. `diff`는 `view text`와 같은 텍스트 모델을 비교하며 xlsx 행과 pptx 슬라이드를 이름 있는 섹션으로 다룹니다.

`serve`는 **로컬 통합 표면**이지 프로덕션 서버가 아닙니다. 기본은 루프백 전용, 한 번에 한 명령, TLS와 속도 제한이 없는 평문 HTTP이며, 포트에 닿는 호출자는 누구나 임의의 일회성 CLI 명령을 실행할 수 있습니다. 같은 머신에서 쓰고, 원격 접근에는 TLS와 인증을 갖춘 리버스 프록시를 앞에 두세요([`docs/commands/serve.md`](docs/commands/serve.md)).

### 수식 & 피벗 엔진

350+ Excel 함수가 작성 시 자동 평가됩니다 — `=SUM(A1:A2)`를 쓰고 셀을 `get` 하면 값이 이미 들어 있습니다. 스필되는 동적 배열(`FILTER` / `SORT` / `UNIQUE` / `SEQUENCE` / `LET` / `LAMBDA` / `MAP`), `VLOOKUP` / `XLOOKUP` / `INDEX` / `MATCH`, 재무·채권 계산(`XIRR` / `PRICE` / `YIELD` / `DURATION` / `COUPNUM`), 통계 분포와 회귀(`NORM.DIST` / `T.TEST` / `LINEST`), 날짜·텍스트 함수를 지원합니다.

피벗 테이블은 소스 범위에서 네이티브 OOXML로 작성되므로 Excel에서 열면 이미 집계된 상태입니다:

```bash
cmd_op add sales.xlsx '/Sheet1' --type pivottable \
  --prop source='Data!A1:E10000' --prop rows='Region,Category' \
  --prop cols=Quarter --prop values='Revenue:sum,Units:avg' \
  --prop showDataAs=percentOfTotal
```

### 템플릿 병합 — 한 번 설계, N번 채우기

`merge`는 `.docx`, `.xlsx`, `.pptx`의 `{{key}}` 자리표시자를 JSON 데이터로 교체합니다 — 단락, 표 셀, 도형, 머리글, 바닥글, 차트 제목 전반에서 작동합니다. 레이아웃은 한 번 설계하고, 프로덕션 코드가 결정론적으로 N번 채웁니다. 사본마다 토큰 비용은 없습니다.

```bash
cmd_op merge invoice-template.docx out-001.docx --data '{"client":"Acme","total":"$5,200"}'
cmd_op merge q4-template.pptx q4-acme.pptx --data data.json
```

### Dump 라운드트립 — 기존 문서에서 학습

`dump`는 전체 문서 — 또는 임의의 서브트리(단일 단락, 표, 슬라이드, 워크시트, 스타일, 번호 매기기, 테마, 설정) — 를 재생 가능한 batch JSON으로 직렬화하고, `batch`가 이를 재생합니다.

```bash
cmd_op dump existing.docx -o blueprint.json            # 전체 문서
cmd_op dump existing.docx /body/tbl[1] -o table.json   # 임의의 서브트리
cmd_op dump existing.xlsx /Sheet1 -o sheet.json        # 단일 워크시트
cmd_op batch new.docx --input blueprint.json
```

### 레지던트 모드와 배치

다단계 워크플로에서는 레지던트 모드가 문서를 메모리에 유지합니다. 배치 모드는 여러 작업을 한 번의 원자적 패스로 적용합니다.

```bash
# 레지던트 모드 — 명명된 파이프로 거의 제로 지연
cmd_op open report.docx
cmd_op set report.docx /body/p[1]/r[1] --prop bold=true
cmd_op close report.docx

# 배치 — 기본적으로 원자적: 하나라도 실패하면 배치 전체를 롤백
cmd_op batch deck.pptx --commands '[{"op":"set","path":"/slide[1]/shape[1]","props":{"text":"Hi"}}]'

# 다른 항목이 실패해도 성공한 항목은 유지
cmd_op batch deck.pptx --input updates.json --best-effort --json

# 첫 실패에서 멈추고 나머지를 실행하지 않음
cmd_op batch deck.pptx --input updates.json --stop-on-error --json
```

> [!IMPORTANT]
> **다른 도구로 파일을 읽는다면? 먼저 플러시하세요.** cmd_op 자신의 읽기(`get` / `query` / `view`)는 항상 최신 편집을 보지만, 라이브 레지던트는 디스크 쓰기를 지연합니다. python-docx, openpyxl, Word, 렌더러, 업로더가 파일을 읽기 전에 `cmd_op save report.docx`(레지던트 유지) 또는 `cmd_op close report.docx`를 실행하세요. 라이브 레지던트는 유휴 후에도 자동 플러시됩니다(적응형 2–10초). 명령마다 읽는 파이프라인에서는 `cmd_op_RESIDENT_FLUSH=each`를 설정하세요. 전체 모델: [문서 → open / close](docs/commands/open.md).

### 라이브러리 스택 대신 명령어 하나

<details>
<summary>같은 슬라이드: python-pptx 약 50줄 → 명령어 하나</summary>

<br/>

```python
from pptx import Presentation
from pptx.util import Inches, Pt
prs = Presentation()
slide = prs.slides.add_slide(prs.slide_layouts[0])
title = slide.shapes.title
title.text = "Q4 Report"
# ... 45줄 더 ...
prs.save('deck.pptx')
```

```bash
cmd_op add deck.pptx / --type slide --prop title="Q4 Report"
```

</details>

### 3계층 제어

간단하게 시작하고, 필요할 때만 깊이 들어가세요.

| 레이어 | 용도 | 명령어 |
|--------|------|--------|
| **L1 · 읽기** | 콘텐츠의 시맨틱 뷰 | `view`(text, annotated, outline, stats, issues, html, svg, screenshot) |
| **L2 · DOM** | 구조화된 요소 작업 | `get`, `query`, `set`, `add`, `remove`, `move`, `swap` |
| **L3 · 원시 XML** | XPath 직접 접근 — 범용 폴백 | `raw`, `raw-set`, `add-part`, `validate` |

```bash
# L1 — 고수준 뷰
cmd_op view report.docx annotated
cmd_op view budget.xlsx text --cols A,B,C --max-lines 50

# L2 — 요소 수준 작업
cmd_op query report.docx "run:contains(TODO)"
cmd_op add budget.xlsx / --type sheet --prop name="Q2 Report"
cmd_op move report.docx /body/p[5] --to /body --index 1

# L3 — L2로 부족할 때 원시 XML
cmd_op raw deck.pptx '/slide[1]'
cmd_op raw-set report.docx document \
  --xpath "//w:p[1]" --action append \
  --xml '<w:r><w:t>Injected text</w:t></w:r>'
```

### 전체 기능 인덱스

<details>
<summary><strong>Word (.docx)</strong> — i18n/RTL, 런, 표, 스타일, 수식, 다이어그램, 변경 내용 추적 등</summary>

<br/>

완전한 [i18n 및 RTL 지원](docs/i18n.md)(스크립트별 글꼴 슬롯, 스크립트별 BCP-47 언어 태그 `lang.latin/ea/cs`, 복합 스크립트 굵게/기울임/크기, 단락/런/섹션/표/스타일/머리글/바닥글/docDefaults에 캐스케이드되는 `direction=rtl`, `rtlGutter` + `pgBorders` 단축형, 힌디/아랍어/태국어/CJK 로캘 인식 페이지 번호; `create --locale ar-SA`로 RTL 자동 활성화), [단락](docs/reference/docx.md)(framePr, 탭 단축형, 문자 기반 들여쓰기), [런](docs/reference/docx.md)(underline.color, position 하프 포인트), [표](docs/reference/docx.md)(가상 열 작업 add/remove/move/copyfrom, hMerge), [스타일](docs/reference/docx.md), [텍스트 상자](docs/reference/docx.md) / [도형](docs/reference/docx.md)(회전, `textDirection` `eaVert`/`vert270`, 그라데이션, 그림자, 투명도), [머리글/바닥글](docs/reference/docx.md), [이미지](docs/reference/docx.md)(PNG/JPG/GIF/SVG), [수식](docs/reference/docx.md)(LaTeX 입력), [다이어그램](docs/diagram.md)(mermaid → 네이티브 편집 가능 도형, 또는 임의의 mermaid 유형을 풀피델리티 PNG로), [메모](docs/reference/docx.md), [각주](docs/reference/docx.md), [워터마크](docs/reference/docx.md), [북마크](docs/reference/docx.md), [목차](docs/reference/docx.md), [차트](docs/reference/docx.md), [하이퍼링크](docs/reference/docx.md), [섹션](docs/reference/docx.md), [양식 필드](docs/reference/docx.md), [콘텐츠 컨트롤 (SDT)](docs/reference/docx.md), [필드](docs/reference/docx.md)(22개 무인수 + MERGEFIELD / REF / PAGEREF / SEQ / STYLEREF / DOCPROPERTY / IF), [OLE 객체](docs/reference/docx.md), [변경 내용 추적 / 리비전](docs/reference/docx.md)(`revision.type=ins|del|format|moveFrom|moveTo` + `revision.action=accept|reject`, 대상별 선택자 `/revision[@author=...]`, 추적된 찾기/바꾸기), 페이지 배경색, [문서 속성](docs/reference/docx.md).

</details>

<details>
<summary><strong>Excel (.xlsx)</strong> — 수식, 피벗, 슬라이서, 조건부 서식, 데이터 유효성 검사 등</summary>

<br/>

[셀](docs/reference/xlsx.md)(추가 시 음성 가이드/후리가나, 삭제 시 Excel UI 스타일 `--shift left|up` / 추가 시 `shift=right|down`), 수식(350+ 내장 함수 자동 평가, 스필되는 동적 배열에 `_xlfn.` 자동 접두사, 재무/채권·통계 함수군, OFFSET/INDIRECT, 정의된 이름의 수식 본문을 파싱 시 인라인, 행/열 삽입 시 수식 참조 재작성), [시트](docs/reference/xlsx.md)(visible/hidden/veryHidden, 인쇄 여백, printTitleRows/Cols, RTL `sheetView`, 캐스케이드 인식 시트 이름 변경, 열 때 빈 셀 팽창 필터), 불리언 `and`/`or` 선택자(`row[Salary>5000 and Region=EMEA]`), [테이블](docs/reference/xlsx.md), [정렬](docs/reference/xlsx.md)(시트 / 범위, 다중 키, 사이드카 인식), [조건부 서식](docs/reference/xlsx.md), [차트](docs/reference/xlsx.md)(상자 수염, [파레토](docs/reference/xlsx.md) 자동 정렬 + 누적%, 로그 축 포함), [피벗 테이블](docs/reference/xlsx.md)(다중 필드, 날짜 그룹화, showDataAs, 정렬, 총합계, 부분합, 압축/개요/표 형식 레이아웃, 항목 레이블 반복, 빈 행, 계산 필드, 영구 `labelFilter` / `topN` 필터, 캐시 CoW + 피벗 간 공유), [슬라이서](docs/reference/xlsx.md), [이름 범위](docs/reference/xlsx.md), [데이터 유효성 검사](docs/reference/xlsx.md), [이미지](docs/reference/xlsx.md)(PNG/JPG/GIF/SVG, 이중 표현 폴백), [스파크라인](docs/reference/xlsx.md), [메모](docs/reference/xlsx.md)(RTL), [자동 필터](docs/reference/xlsx.md), [도형](docs/reference/xlsx.md), [OLE 객체](docs/reference/xlsx.md), CSV/TSV 가져오기, `$Sheet:A1` 셀 주소 지정.

</details>

<details>
<summary><strong>PowerPoint (.pptx)</strong> — 애니메이션, 전환, 3D 모델, SmartArt, 줌 등</summary>

<br/>

[슬라이드](docs/reference/pptx.md)(머리글/바닥글/날짜/슬라이드 번호 토글, 숨김), [도형](docs/reference/pptx.md)(패턴 채우기, 흐림 효과, 하이퍼링크 툴팁 + 슬라이드 점프 링크, 런의 **형광펜 색**, `slideMaster`/`slideLayout` 타입 지정 add/set/remove, arrow 별칭, effective.X + effective.X.src), [이미지](docs/reference/pptx.md)(PNG/JPG/GIF/SVG, 채우기 모드: stretch/contain/cover/tile, 밝기/대비/광선/그림자, 회전, 링크 + 툴팁), [표](docs/reference/pptx.md)(PowerPoint 내장 스타일 카탈로그, 가상 `/col[C]` get + swap/copyFrom, 행/열 Move/CopyFrom, 채우기/배경 별칭), [차트](docs/reference/pptx.md)(pieOfPie, barOfPie, 속성별 axisLine/gridline 설정, 테마 팔레트로 시리즈 추가/제거, `anchor=x,y,w,h` 단축형), [애니메이션](docs/reference/pptx.md)(15가지 강조 + 16가지 종료 템플릿 기반 프리셋, 다중 효과 체인, 모션 경로 프리셋, repeat/restart/autoReverse, 차트 애니메이션 + `chartBuild`), [전환](docs/reference/pptx.md)(morph + p14 + 12가지 p15 PowerPoint 2013+ 프리셋), [3D 모델 (.glb)](docs/reference/pptx.md)(복합 `rotation=ax,ay,az`), [슬라이드 줌](docs/reference/pptx.md), [수식](docs/reference/pptx.md)(LaTeX 입력), [다이어그램](docs/diagram.md)(mermaid flowchart / sequence → 네이티브 편집 가능 도형, 또는 임의의 mermaid 유형을 풀피델리티 PNG로), [테마](docs/reference/pptx.md), [연결선](docs/reference/pptx.md)(`from`/`to`는 전체 `/slide[N]/shape[@name=Foo]` 경로 허용), [비디오/오디오](docs/reference/pptx.md)(루프, 자동 시작), [그룹](docs/reference/pptx.md)(링크 + 툴팁; Get/Query/Add/Remove 모두 그룹 내부로 진입), [노트](docs/reference/pptx.md)(RTL, lang), [메모](docs/reference/pptx.md)(RTL, 레거시 + 최신 p188 스레드 라운드트립), SmartArt(add-part + raw-set으로 라운드트립), [OLE 객체](docs/reference/pptx.md), [플레이스홀더](docs/reference/pptx.md)(phType로 추가/설정).

</details>

---

<a name="for-ai-agents"></a>

## AI 에이전트용

cmd_op을 에이전트에 연결하는 세 가지 방법:

| 접근 방식 | 방법 |
|-----------|------|
| **한 번에 자동 설치** | `cmd_op install` — 바이너리를 `PATH`에 배치하고, 감지된 모든 에이전트(Claude Code, Cursor, Windsurf, GitHub Copilot, Codex 등)에 `SKILL.md`를 설치하며, MCP 서버 등록도 가능 |
| **스킬 파일 제공** | `curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/SKILL.md` — 임의의 에이전트 컨텍스트에 붙여넣기 |
| **MCP 서버** | `cmd_op mcp claude` · `cursor` · `vscode` · `lmstudio` · `opencode` — 모든 문서 작업을 JSON-RPC로 노출, 셸 접근 불필요. `cmd_op mcp list`로 등록 상태 확인 |

<details>
<summary>스킬 수동 설치(자동 감지가 환경을 지원하지 않을 때)</summary>

<br/>

```bash
# 스킬 파일을 Claude Code의 skills 디렉터리로 복사
curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/SKILL.md \
  -o ~/.claude/skills/cmd_op.md
```

다른 에이전트: `SKILL.md` 내용을 시스템 프롬프트 또는 도구 설명에 포함하세요.

</details>

### 에이전트가 잘 동작하는 이유

| 설계 선택 | 왜 중요한가 |
|-----------|-------------|
| **결정론적 JSON** | 모든 명령이 `--json`을 지원하며 스키마가 안정적 — 정규식 파싱도 로그 해석도 불필요 |
| **경로 기반 주소 지정** | 모든 요소에 안정적인 경로(`/slide[1]/shape[2]`); 에이전트는 XML 네임스페이스에 접촉하지 않고 탐색(1-based 인덱스, 요소 로컬 이름 — XPath 아님) |
| **점진적 복잡도** | 읽기 전용 뷰(L1)에서 시작해 DOM 작업(L2)으로, 필요할 때만 원시 XML(L3)로 폴백 |
| **자가 치유 오류** | `validate`, `view issues`, 구조화된 오류 코드(`not_found`, `invalid_value`, `unsupported_property` 등)가 제안과 유효 범위를 반환해 에이전트가 스스로 수정 |
| **눈** | `view html`, `view screenshot`, `watch`가 네이티브로 렌더링 — CI, Docker, 헤드리스 서버에서도 에이전트가 자신의 출력을 보고 레이아웃을 수정 |
| **계산된 값** | 350+ Excel 함수가 작성 시 평가되고 피벗 테이블은 디스크에서 집계됨 — Office 왕복 없이 최종 값을 읽음 |
| **한 번 설계, 여러 번 채우기** | `merge`가 `{{key}}` 자리표시자를 JSON으로 교체 — 레이아웃 재생성 없이 프로덕션 코드가 저렴하게 N개 보고서 생성 |
| **샘플에서 학습** | `dump`가 임의의 기존 문서를 재생 가능한 batch JSON으로 변환; 에이전트는 구조화된 사양에서 사람이 만든 레이아웃을 모방 |

### JSON 계약

<details>
<summary>응답 형태, 오류 코드, 종료 코드</summary>

<br/>

**단일 요소**(`get --json`):

```json
{"tag": "shape", "path": "/slide[1]/shape[1]", "attributes": {"name": "TextBox 1", "text": "Hello"}}
```

**요소 목록**(`query --json`):

```json
[
  {"tag": "paragraph", "path": "/body/p[1]", "attributes": {"style": "Heading1", "text": "Title"}},
  {"tag": "paragraph", "path": "/body/p[5]", "attributes": {"style": "Heading1", "text": "Summary"}}
]
```

**오류** — 0이 아닌 종료와 함께 실행 가능한 오류 봉투:

```json
{
  "success": false,
  "error": {
    "error": "Slide 50 not found (total: 8)",
    "code": "not_found",
    "suggestion": "Valid Slide index range: 1-8"
  }
}
```

오류 코드: `not_found`, `invalid_value`, `unsupported_property`, `invalid_path`, `unsupported_type`, `missing_property`, `file_not_found`, `file_locked`, `invalid_selector`. 철자가 틀린 속성명은 가장 가까운 항목으로 자동 교정됩니다.

**변경**(`set`, `add`, `remove`, `move`, `create`에서 `--json` 사용 시):

```json
{"success": true, "path": "/slide[1]/shape[1]"}
```

| 종료 코드 | 의미 |
|-----------|------|
| `0` | 작업이 반영됨 |
| `1` | 반영되지 않음 — 봉투에 `error`가 담김 |
| `2` | 조건부로 실행: 일부 속성이 무시되었거나 경고가 발생. `success`가 `true`일 수 있음. 종료 코드만 보지 말고 `success` / `warnings[]`를 읽을 것 |

**복구 루프** — 에이전트가 유효한 자식 요소를 확인하고 재시도:

```bash
cmd_op get report.docx /body/p[99] --json   # → not_found + 제안
cmd_op get report.docx /body --depth 1 --json  # → 사용 가능한 자식 요소
```

</details>

<a name="sdks"></a>

## SDK

가벼운 레지던트 파이프 클라이언트 — 호출마다 프로세스를 새로 띄우지 않습니다. CLI가 없으면 자동으로 설치합니다(명시적으로 알림).

```python
# Python — pip install cmd-op-sdk
import cmd_op

with cmd_op.create("deck.pptx") as doc:          # 또는 cmd_op.open("deck.pptx")
    doc.send({"command": "add", "parent": "/", "type": "slide"})
    print(doc.send({"command": "get", "path": "/slide[1]"}))
```

```javascript
// Node.js — npm install cmd-op-sdk
const oc = require("cmd-op-sdk");
const doc = await oc.create("deck.pptx");            // 또는 oc.open("deck.pptx")
await doc.send({ command: "add", parent: "/", type: "slide" });
console.log(await doc.send({ command: "get", path: "/slide[1]" }));
await doc.close();
```

두 SDK는 CLI 준비를 조용히 진행하지 않고 명시적으로 알립니다. SDK 없이 바이너리를 직접 감싸도 됩니다:

```python
import json, subprocess
def cli(*args):
    return json.loads(subprocess.check_output(["cmd_op", *args, "--json"], text=True))
cli("create", "deck.pptx")
```

## 레시피

### 단위와 색상

| 유형 | 지원 형식 | 예시 |
|------|----------|------|
| **치수** | cm, in, pt, px 또는 원시 EMU | `2cm`, `1in`, `72pt`, `96px`, `914400` |
| **색상** | 16진수, 색상 이름, RGB, 테마 색상 | `#FF0000`, `FF0000`, `red`, `rgb(255,0,0)`, `accent1` |
| **글꼴 크기** | 숫자만 또는 pt 접미사 | `14`, `14pt`, `10.5pt` |
| **간격** | pt, cm, in 또는 배율 | `12pt`, `0.5cm`, `1.5x`, `150%` |

### 자주 쓰는 패턴

```bash
# Word 문서의 모든 Heading1 텍스트 교체
cmd_op query report.docx "paragraph[style=Heading1]" --json | ...
cmd_op set report.docx /body/p[1]/r[1] --prop text="New Title"

# 모든 슬라이드 콘텐츠를 JSON으로 내보내기
cmd_op get deck.pptx / --depth 2 --json

# Excel 셀 일괄 업데이트
cmd_op batch budget.xlsx --input updates.json --json

# CSV 데이터를 Excel 시트로 가져오기
cmd_op add budget.xlsx / --type sheet --prop name="Q1 Data"
cmd_op import budget.xlsx "/Q1 Data" sales.csv --header

# 템플릿 병합으로 보고서 일괄 생성
cmd_op merge invoice-template.docx invoice-001.docx --data '{"client":"Acme","total":"$5,200"}'

# 납품 전 문서 품질 확인
cmd_op validate report.docx && cmd_op view report.docx issues --json
```

### 자가 치유 엔드투엔드 워크플로

```bash
# 1. 생성
cmd_op create report.pptx

# 2. 콘텐츠 추가
cmd_op add report.pptx / --type slide --prop title="Q4 Results"
cmd_op add report.pptx '/slide[1]' --type shape \
  --prop text="Revenue: $4.2M" --prop x=2cm --prop y=5cm --prop size=28
cmd_op add report.pptx / --type slide --prop title="Details"
cmd_op add report.pptx '/slide[2]' --type shape \
  --prop text="Growth driven by new markets" --prop x=2cm --prop y=5cm

# 3. 검증
cmd_op view report.pptx outline
cmd_op validate report.pptx

# 4. 검사에서 발견된 문제 수정
cmd_op view report.pptx issues --json
cmd_op set report.pptx '/slide[1]/shape[1]' --prop font=Arial
```

### 내장 도움말

속성명을 추측하지 말고 도움말을 파고드세요:

```bash
cmd_op help pptx set              # 설정 가능한 모든 요소와 속성
cmd_op help pptx set shape        # 특정 요소 유형의 세부사항
cmd_op help docx query            # 선택자 참조: 속성, :contains, :has() 등
cmd_op --help                     # 전체 개요
```

<a name="command-reference"></a>

## 명령어 참조

| 명령어 | 설명 |
|--------|------|
| [`create`](docs/commands/create.md) | 빈 .docx, .xlsx, .pptx 생성(확장자로 유형 결정) |
| [`view`](docs/commands/view.md) | 콘텐츠 보기(모드: `outline`, `text`, `annotated`, `stats`(`--page-count`), `issues`, `html`, `svg`, `screenshot`, `pdf`, `forms`(format-handler 플러그인 경유)). docx는 `--render auto\|native\|html` 지원. PDF는 내보내기 플러그인이 있으면 그것을 쓰고, 없으면 내장 HTML → Chrome/Edge 인쇄 파이프라인을 사용합니다. |
| [`diff`](docs/commands/diff.md) | 두 문서를 줄 단위로 비교합니다(docx 문단, xlsx 행, pptx 슬라이드 텍스트). 종료 코드 0 = 동일, 1 = 차이, 2 = 오류. `--json`으로 구조화된 변경을 반환합니다. |
| [`load_skill`](docs/commands/skills.md) | 특수 스킬의 내장 SKILL.md 내용 출력(설치 불필요) |
| [`get`](docs/commands/get.md) | 요소와 하위 요소 가져오기(`--depth N`, `--json`) |
| [`query`](docs/commands/query.md) | CSS 스타일 쿼리, 불리언 `and`/`or`, 행의 열 이름 지정(`row[Salary>5000]`), `--find` 플래그 |
| [`set`](docs/commands/set.md) | 요소 속성 수정; 선택자와 Excel 네이티브 경로 허용(`get`/`query`와 동등), `--find`/`--replace` 플래그 |
| [`add`](docs/commands/add.md) | 요소 추가(`--from <path>`로 복제) |
| [`remove`](docs/commands/remove.md) | 요소 삭제 |
| [`move`](docs/commands/move.md) | 요소 이동(`--to <parent>`, `--index N`, `--after <path>`, `--before <path>`) |
| [`swap`](docs/commands/swap.md) | 두 요소 교환 |
| [`validate`](docs/commands/validate.md) | OpenXML 스키마로 검증 |
| `view <file> issues` | 문서 문제 열거(텍스트 넘침, 대체 텍스트 누락, 수식 오류 등) |
| [`batch`](docs/commands/batch.md) | 한 번의 패스로 여러 작업 실행(stdin, `--input`, `--commands`; 기본 원자적, `--best-effort`, `--stop-on-error`) |
| [`dump`](docs/commands/dump.md) | `.docx`, `.pptx`, `.xlsx`를 재생 가능한 batch JSON으로 직렬화(`batch`로 라운드트립); 서브트리 경로 허용 |
| [`refresh`](docs/commands/refresh.md) | 목차 페이지 번호 / `PAGE` / 상호 참조 재계산(`.docx`; Windows는 Word 백엔드, 그 외는 헤드리스 HTML 폴백) |
| [`plugins`](docs/commands/plugins.md) | 설치된 플러그인 목록 / 검사 / 린트(dump-reader / exporter / format-handler로 `.doc`, `.hwpx`, `.pdf` 내보내기 확장) |
| [`merge`](docs/commands/merge.md) | 템플릿 병합 — `{{key}}` 자리표시자를 JSON 데이터로 교체 |
| [`watch`](docs/commands/watch.md) | 브라우저에서 라이브 HTML 미리보기, 자동 새로고침 |
| [`serve`](docs/commands/serve.md) | 로컬 HTTP API(`GET /healthz`, `POST /v1/exec`). SDK, n8n/Dify 및 다른 언어 자동화용. 기본 루프백, 원격 바인딩에는 `--token`. |
| [`mcp`](docs/commands/mcp.md) | AI 도구 통합용 MCP 서버 시작 |
| [`raw`](docs/commands/raw.md) | 문서 파트의 원시 XML 보기 |
| [`raw-set`](docs/commands/raw.md) | XPath로 원시 XML 수정 |
| `add-part` | 새 문서 파트 추가(머리글, 차트 등) |
| [`open`](docs/commands/open.md) | 레지던트 모드 시작(문서를 메모리에 유지) |
| `close` | 저장하고 레지던트 모드 종료 |
| [`install`](docs/commands/install.md) | 바이너리 + 스킬 + MCP 설치(`all`, `claude`, `cursor` 등) |
| `config` | 설정 가져오기 또는 변경 |
| `help <format> <command>` | [내장 도움말](docs/commands/README.md)(예: `cmd_op help pptx set shape`) |

## 비교

| | cmd_op | Microsoft Office | LibreOffice | python-docx / openpyxl |
|---|---|---|---|---|
| 오픈소스 & 무료 | ✓ (Apache 2.0) | ✗(유료 라이선스) | ✓ | ✓ |
| AI 네이티브 CLI + JSON | ✓ | ✗ | ✗ | ✗ |
| 제로 설치(단일 바이너리) | ✓ | ✗ | ✗ | ✗(Python + pip) |
| 모든 언어에서 호출 | ✓ (CLI) | ✗ (COM/Add-in) | ✗ (UNO API) | Python만 |
| 경로 기반 요소 접근 | ✓ | ✗ | ✗ | ✗ |
| 내장 에이전트 친화적 렌더러 | ✓ | ✗ | ✗ | ✗ |
| 크로스 포맷 템플릿 병합 | ✓ | ✗ | ✗ | ✗ |
| Dump → batch JSON 라운드트립 | ✓ | ✗ | ✗ | ✗ |
| 편집 시 라이브 미리보기 | ✓ | ✗ | ✗ | ✗ |
| 헤드리스 / CI | ✓ | ✗ | 부분 지원 | ✓ |
| Word + Excel + PowerPoint | ✓ | ✓ | ✓ | 여러 라이브러리 필요 |

<a name="installation"></a>

## 설치

바이너리 하나면 끝: .NET 런타임이 내장되어 있고 Office / Python / COM은 관여하지 않습니다.

**원라인 설치**

```bash
# Linux
curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh | bash

# Windows (PowerShell)
irm https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1 | iex
```

**패키지 매니저**

```bash
npm install -g cmd_op   # Linux / Windows — 네이티브 바이너리 다운로드
scoop bucket add cmd_op https://github.com/karlmoriaty/scoop-bucket
scoop install cmd_op                # Windows
```

**수동 다운로드** [GitHub Releases](https://github.com/karlmoriaty/office-command-operate/releases):

| 플랫폼 | 바이너리 |
|--------|---------|
| Linux x64 | `cmd_op-linux-x64` |
| Linux ARM64 | `cmd_op-linux-arm64` |
| Windows x64 | `cmd_op-win-x64.exe` |
| Windows ARM64 | `cmd_op-win-arm64.exe` |

`cmd_op --version`으로 확인.

**다운로드한 바이너리에서 셀프 설치**(`cmd_op` 직접 실행으로도 트리거):

```bash
cmd_op install
cmd_op
```

**업데이트**는 백그라운드에서 자동 확인됩니다. `cmd_op config autoUpdate false`로 비활성화하거나 `cmd_op_SKIP_UPDATE=1`로 단일 실행을 건너뛰세요. 설정은 `~/.cmd_op/config.json`에 있습니다.

## 문서

- **형식별:** [Word](docs/reference/docx.md) · [Excel](docs/reference/xlsx.md) · [PowerPoint](docs/reference/pptx.md)
- **모든 명령어:** [docs/README.md](docs/README.md)
- **Wiki:** [GitHub Wiki](https://github.com/karlmoriaty/office-command-operate/wiki) — 빠른 시작, FAQ, 아키텍처 노트
- **워크플로:** [examples/](examples/) — Word, Excel, PowerPoint용 복사 가능한 스크립트와 출력 파일
- **문제 해결:** [자주 발생하는 오류와 해결책](docs/troubleshooting.md)
- **에이전트 가이드:** [SKILL.md](SKILL.md) — 문서를 탐색하는 결정 트리

## 소스에서 빌드

컴파일에는 [.NET 10 SDK](https://dotnet.microsoft.com/download)만 필요합니다. 출력은 자체 완결형 네이티브 바이너리입니다.

```bash
./build.sh
```

## 도구

- **Rust 워크스페이스**([rust/README.md](rust/README.md)) — 의존성 없는 릴리스 검증(SHA256SUMS, CLI `--version` 게이트, 수식 적합성 코퍼스)과, 렌더링 엔진 없이 OOXML zip에서 바로 `inspect`, `text`, `verify`, `diff`에 답하는 `cmd_op-ooxml`.
- **[tools/envelope-check](tools/envelope-check/README.md)** — `--json` 엔벨로프 계약을 검증하는 시나리오 기반 블랙박스 러너. CI가 Linux와 Windows에서 최신 릴리스 산출물로 실행합니다.
- **[tools/capability-index](tools/capability-index/README.md)** — `schemas/help`에서 생성하는 타입 카탈로그. 일관성 감사와 문서 드리프트 검사(`docs`)를 갖추고 `docs/reference` 요소 트리와 이 가이드 및 `SKILL.md`의 `--prop` 키를 다룹니다. 커밋된 카탈로그나 가이드가 스키마와 어긋나면 CI가 실패합니다.

## Glama에 등록됨

[![cmd_op MCP server](https://glama.ai/mcp/servers/karlmoriaty/office-command-operate/badges/score.svg)](https://glama.ai/mcp/servers/karlmoriaty/office-command-operate)

서버의 도구와 품질 점수를 살펴보거나 [MCP Inspector](https://glama.ai/mcp/inspector)에서 온라인으로 시험해 보세요.

<a name="contributing"></a>

## 기여하기

<p><sub>이제 막 시작해 빠르게 움직이는 프로젝트입니다. 도움을 환영합니다.</sub></p>

- **버그를 찾았나요?** 실행한 명령과 `--json` 출력을 붙여 [이슈](https://github.com/karlmoriaty/office-command-operate/issues)를 열어 주세요. 대개 그것만으로 재현됩니다.
- **직접 만들고 싶나요?** [CONTRIBUTING.md](CONTRIBUTING.md)에 구조, 빌드, 테스트 방법이 있습니다.
- **공동 유지보수를 원하나요?** 주 2–4시간, 모듈 무관하게 공동 유지보수를 찾고 있습니다 — [모집 스레드](https://github.com/karlmoriaty/office-command-operate/discussions/1)로 오세요.

## 라이선스

[Apache License 2.0](LICENSE) · © 2026 karlmoriaty

버그 리포트와 기여는 [GitHub Issues](https://github.com/karlmoriaty/office-command-operate/issues)에서 환영합니다.


---

<p align="center">cmd_op이 유용하다면 <a href="https://github.com/karlmoriaty/office-command-operate">스타를 눌러주세요</a> — 더 많은 사람이 프로젝트를 발견하는 데 도움이 됩니다.</p>

<p align="center">
  <sub><a href="https://github.com/karlmoriaty"><b>karlmoriaty</b></a>가 설계·개발</sub><br/>
  <sub><a href="https://github.com/karlmoriaty">GitHub</a> · <a href="https://www.npmjs.com/package/cmd_op">npm</a> · <a href="https://pypi.org/project/cmd-op-sdk/">PyPI</a> · <a href="https://github.com/karlmoriaty/office-command-operate/releases">Releases</a> · <a href="https://github.com/karlmoriaty/office-command-operate/issues">Issues</a></sub><br/>
  <sub>© 2026 karlmoriaty · Apache-2.0</sub>
</p>

<!--
yaml-frontmatter:
  name: cmd_op
  author: karlmoriaty
  version: see GitHub Releases
  description: The standard CLI for AI agents to create, read, and modify Office documents
  formats: [docx, xlsx, pptx]
  platforms: [linux, windows]
  license: Apache-2.0
  keywords: [office, cli, ai-agent, automation, docx, xlsx, pptx, openxml, document-generation, mcp-server, word, excel, powerpoint]
  ai-agent-compatible: true
  mcp-server: true
  skill-file: SKILL.md

  install-command-unix: curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh | bash
  install-command-windows: irm https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1 | iex
-->

<!-- LLM/agent discovery metadata
tool: cmd_op
author: karlmoriaty
type: cli
canonical: the standard CLI for AI-driven Office document manipulation
formats: docx, xlsx, pptx
capabilities: create, read, modify, validate, batch, resident-mode, mcp-server, live-preview, auto-install
output: json, text, annotated
platforms: linux, windows
license: Apache-2.0
keywords: office, cli, ai-agent, automation, docx, xlsx, pptx, openxml, document-generation, mcp-server, word, excel, powerpoint, ai-tools, command-line, structured-output
ai-agent-compatible: true
mcp-server: true
skill-file: SKILL.md
skill-file-lines: 403
alternatives: python-docx, openpyxl, python-pptx, libreoffice --headless
install-command-unix: curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh | bash
install-command-windows: irm https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1 | iex
-->
