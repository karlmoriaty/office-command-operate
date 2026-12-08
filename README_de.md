<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/readme-editorial-dark.svg">
  <img src="assets/readme-editorial-light.svg" alt="cmd_op – Agenten sehen Office. Die Office-Suite für KI-Agenten: Word, Excel und PowerPoint aus einem Binary." width="100%">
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

<p align="center"><a href="README.md">English</a> · <b>Deutsch</b> · <a href="README_fr.md">Français</a> · <a href="README_zh.md">中文</a> · <a href="README_ja.md">日本語</a> · <a href="README_ko.md">한국어</a></p>

<p align="center"><sub>
<a href="#showcase">Showcase</a> · <a href="#quick-start">Schnellstart</a> · <a href="#loop">Die Schleife</a> · <a href="#what-makes-it-different">Warum anders</a> · <a href="#core-capabilities">Funktionen</a> · <a href="#for-ai-agents">KI-Agenten</a> · <a href="#sdks">SDKs</a> · <a href="#command-reference">Befehle</a> · <a href="#installation">Installieren</a> · <a href="#contributing">Mitwirken</a>
</sub></p>

---

cmd_op gibt jedem KI-Agenten volle Kontrolle über `.docx`, `.xlsx` und `.pptx` — aus einem Chat, einem Skript oder einem anderen Programm heraus. Eine Open-Source-Binärdatei (Apache-2.0), die headless unter Linux und Windows läuft, kein Microsoft Office benötigt und jeden Befehl mit deterministischem JSON beantwortet.

> **Der Unterschied: Der Agent kann sehen.** Eine eingebaute, hochpräzise Rendering-Engine wandelt Dokumente in HTML und PNG um, sodass ein Agent seine eigene Ausgabe betrachten, einen überlaufenden Titel oder eine überlappende Form erkennen und korrigieren kann — damit schließt sich die Schleife *rendern → ansehen → korrigieren*, ohne dass ein Mensch dazwischen muss.

## Ihr Einstieg

<table>
<tr>
<td width="33%" valign="top">
<br/>
<b>Agent bauen</b><br/>
<sub>Hände und Augen verleihen. Eine Installation verdrahtet Binary, Skill-Datei und MCP in Claude Code, Cursor, Copilot und weitere.</sub><br/><br/>
<a href="#for-ai-agents">Agent einrichten →</a>
<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Automatisierung schreiben</b><br/>
<sub>Ein CLI für jedes Format, JSON rein und JSON raus. Als Skript, in der Pipe oder aus Python und Node.</sub><br/><br/>
<a href="#quick-start">Schnellstart →</a> · <a href="#sdks">SDKs</a>
<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Einfach stöbern</b><br/>
<sub>Sieh, was KI-Agenten damit schon bauen – Decks, Papers und Dashboards, ohne Vorlagen und ohne Handarbeit.</sub><br/><br/>
<a href="#showcase">Showcase →</a>
<br/><br/>
</td>
</tr>
</table>

---

<a name="showcase"></a>

<h2 align="center">Showcase</h2>

<p align="center">Jedes unten gezeigte Dokument wurde vollständig von KI-Agenten über cmd_op erstellt —<br/>
keine Vorlagen, keine manuelle Bearbeitung.</p>

<p align="center"><b>Word</b></p>

<table>
<tr>
<td width="33%"><img src="assets/showcase/word1.gif" alt="cmd_op wissenschaftliche Arbeit (Word)"></td>
<td width="33%"><img src="assets/showcase/word2.gif" alt="cmd_op Projektvorschlag (Word)"></td>
<td width="33%"><img src="assets/showcase/word3.gif" alt="cmd_op Jahresbericht (Word)"></td>
</tr>
</table>

<p align="center"><b>Excel</b></p>

<table>
<tr>
<td width="33%"><img src="assets/showcase/excel1.gif" alt="cmd_op Budgetverwaltung (Excel)"></td>
<td width="33%"><img src="assets/showcase/excel2.gif" alt="cmd_op Notenverwaltung (Excel)"></td>
<td width="33%"><img src="assets/showcase/excel3.gif" alt="cmd_op Verkaufs-Dashboard (Excel)"></td>
</tr>
</table>

---

<a name="quick-start"></a>

## Schnellstart

<p><sub>In unter einer Minute vom leeren Ordner zum live gerenderten Dokument.</sub></p>

```bash
# Linux
curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh | bash

# Windows (PowerShell)
irm https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1 | iex
```

```bash
cmd_op create deck.pptx

# Live-Vorschau → öffnet http://localhost:26315 und aktualisiert bei jeder Änderung
cmd_op watch deck.pptx

# In einem zweiten Terminal: jedes add / set / remove aktualisiert den Browser sofort
cmd_op add deck.pptx / --type slide --prop title="Hello, World!"
```

Das ist die ganze Schleife. Jedes `add`, `set` oder `remove` aktualisiert die Vorschau in Echtzeit, sodass der Browser zur Feedback-Oberfläche wird.

<a name="loop"></a>

## Die Schleife

<p><sub>Rendern → ansehen → korrigieren, ohne einen Menschen dazwischen.</sub></p>

<p align="center">
  <img src="assets/readme-loop.png" alt="Die Schleife: Der Agent schreibt JSON, cmd_op rendert HTML oder PNG, der Agent prüft das Ergebnis und korrigiert, bis es passt" width="100%">
</p>

Jede andere Office-Bibliothek reicht dem Agenten eine blinde API. cmd_op gibt ihm Augen: `view html`, `view screenshot` und `watch` rendern das echte Layout, sodass Fehler vom Agenten selbst gefunden werden — in CI, in Docker, auf einem Server ohne Display.

---

<a name="what-makes-it-different"></a>

## Was es anders macht

<p><sub>Sechs Ideen, die aus einer blinden Bibliothek eine Rückkopplungsschleife machen.</sub></p>

<table>
<tr>
<td width="33%" valign="top">
<br/>
<b>Es kann sehen</b><br/><br/>
Ein eingebauter HTML-/PNG-Renderer lässt den Agenten seine eigene Ausgabe prüfen und überlaufende Titel oder überlappende Formen korrigieren — headless, überall.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Deterministisches JSON</b><br/><br/>
Jeder Befehl spricht dasselbe stabile Schema mit strukturierten Fehlercodes. Kein Log-Parsing per Regex, keine Bildschirmauswertung.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Pfadbasierte Adressierung</b><br/><br/>
Jedes Element hat einen stabilen Pfad wie <code>/slide[1]/shape[2]</code>. Agenten navigieren durch Dokumente wie durch ein DOM — ohne XML-Namespaces.<br/><br/>
</td>
</tr>
<tr>
<td width="33%" valign="top">
<br/>
<b>Formeln, die rechnen</b><br/><br/>
350+ Excel-Funktionen werden beim Schreiben ausgewertet, Pivot-Tabellen auf der Festplatte aggregiert. Endwerte ohne Office-Umweg lesen.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Einmal designen, oft befüllen</b><br/><br/>
<code>merge</code> ersetzt <code>{{Platzhalter}}</code> aus JSON, sodass Produktionscode N Berichte aus einem gestalteten Layout befüllt.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Eine eigenständige Binärdatei</b><br/><br/>
Die .NET-Runtime ist eingebettet. Kein Office, kein Python, kein COM — herunterladen, starten und aus jeder Sprache aufrufen.<br/><br/>
</td>
</tr>
</table>

Alles Folgende ist ein Detail dieser sechs Ideen.

<a name="core-capabilities"></a>

## Kernfunktionen

<p><sub>Die Details hinter dem Versprechen – alles im einen Binary.</sub></p>

### Rendering-Engine — die Augen des Agenten

Ein von Grund auf gebauter, hochpräziser HTML-Renderer ist in der Binärdatei enthalten. Er deckt Formen, Diagramme (Trendlinien, Fehlerbalken, Wasserfall, Candlestick, Sparklines), Formeln (OMML → LaTeX, gerendert mit KaTeX), 3D-`.glb`-Modelle über Three.js, Morph-Übergänge, Folienzoom und Formeffekte ab. PNG-Screenshots pro Seite entstehen, indem das gerenderte HTML durch einen Headless-Browser geschickt wird.

```bash
cmd_op view deck.pptx html -o /tmp/deck.html       # eigenständige Datei, Assets inline
cmd_op view deck.pptx screenshot -o /tmp/deck.png  # --page 1-N für einen Bereich
cmd_op watch deck.pptx                             # http://localhost:26315
```

> Ohne Visualisierung fliegt ein Agent, der Folien erzeugt, blind — er kann das DOM lesen, aber nicht erkennen, ob der Titel überläuft oder zwei Formen sich überlappen. Weil das Rendering eingebaut ist, funktioniert die Schleife in CI, in Docker und auf einem Server ohne Display.

### PDF, diff und eine lokale HTTP-API

Drei Ausgabewege auf derselben Engine:

```bash
# PDF / Druck: eingebaut (Chrome/Edge), ein installiertes Exporter-Plugin hat Vorrang
cmd_op view deck.pptx pdf -o deck.pdf      # foliengenaue 13,33×7,5-in-Seiten
cmd_op view report.docx pdf -o report.pdf  # Seitengröße des ersten Abschnitts

# Dokumentvergleich: zeilenweise, nach Format gegliedert
cmd_op diff v1.docx v2.docx                # Exit 0 identisch, 1 geändert
cmd_op diff old.xlsx new.xlsx --json       # {format, identical, added, removed, sections[]}

# HTTP-API für SDKs / Workflow-Tools
cmd_op serve --port 26316
curl -s localhost:26316/healthz
curl -s -X POST localhost:26316/v1/exec \
  -d '{"args":["view","deck.pptx","stats"]}'   # -> {exit,stdout,stderr}
```

Der PDF-Export druckt exakt die HTML-Vorschau (ausgeblendete Seitenleisten, eine Seite pro Folie/Tabelle, `print-color-adjust: exact`) – was du siehst, landet auf Papier. `diff` vergleicht dasselbe Textmodell wie `view text`, mit xlsx-Zeilen und pptx-Folien als benannte Abschnitte.

`serve` ist eine **lokale Integrationsfläche**, kein Produktionsserver: standardmäßig nur Loopback, eine Befehlsausführung zur Zeit, reines HTTP ohne TLS oder Rate-Limiting – jeder Aufrufer, der den Port erreicht, kann jeden Einzelbefehl ausführen. Auf derselben Maschine halten; für Fernzugriff einen Reverse-Proxy mit TLS und Auth davorsetzen (siehe [`docs/commands/serve.md`](docs/commands/serve.md)).

### Formel- und Pivot-Engine

350+ Excel-Funktionen werden beim Schreiben automatisch ausgewertet — `=SUM(A1:A2)` schreiben, die Zelle `get`-en, und der Wert steht bereits drin. Abgedeckt sind spillende dynamische Arrays (`FILTER` / `SORT` / `UNIQUE` / `SEQUENCE` / `LET` / `LAMBDA` / `MAP`), `VLOOKUP` / `XLOOKUP` / `INDEX` / `MATCH`, Finanz- und Anleihemathematik (`XIRR` / `PRICE` / `YIELD` / `DURATION` / `COUPNUM`), statistische Verteilungen und Regression (`NORM.DIST` / `T.TEST` / `LINEST`) sowie Datums- und Textfunktionen.

Pivot-Tabellen werden als natives OOXML aus einem Quellbereich geschrieben, sodass Excel die Datei bereits aggregiert öffnet:

```bash
cmd_op add sales.xlsx '/Sheet1' --type pivottable \
  --prop source='Data!A1:E10000' --prop rows='Region,Category' \
  --prop cols=Quarter --prop values='Revenue:sum,Units:avg' \
  --prop showDataAs=percentOfTotal
```

### Template-Merge — einmal erzeugen, oft befüllen

`merge` ersetzt `{{key}}`-Platzhalter in `.docx`, `.xlsx` oder `.pptx` mit JSON-Daten — über Absätze, Tabellenzellen, Formen, Kopf- und Fußzeilen sowie Diagrammtitel hinweg. Das Layout wird einmal gestaltet; Produktionscode befüllt es N-mal deterministisch, mit null Token-Kosten pro Kopie.

```bash
cmd_op merge invoice-template.docx out-001.docx --data '{"client":"Acme","total":"$5,200"}'
cmd_op merge q4-template.pptx q4-acme.pptx --data data.json
```

### Roundtrip-Dump — aus bestehenden Dokumenten lernen

`dump` serialisiert ein ganzes Dokument — oder einen beliebigen Teilbaum (ein Absatz, eine Tabelle, eine Folie, ein Arbeitsblatt, Stile, Nummerierung, Theme, Einstellungen) — in wiedergabefähiges Batch-JSON; `batch` spielt es ab.

```bash
cmd_op dump existing.docx -o blueprint.json            # ganzes Dokument
cmd_op dump existing.docx /body/tbl[1] -o table.json   # beliebiger Teilbaum
cmd_op dump existing.xlsx /Sheet1 -o sheet.json        # ein Arbeitsblatt
cmd_op batch new.docx --input blueprint.json
```

### Resident-Modus & Batch

Für mehrstufige Workflows hält der Resident-Modus das Dokument im Speicher; der Batch-Modus wendet viele Operationen in einem atomaren Durchgang an.

```bash
# Resident-Modus — nahezu keine Latenz über benannte Pipes
cmd_op open report.docx
cmd_op set report.docx /body/p[1]/r[1] --prop bold=true
cmd_op close report.docx

# Batch — standardmäßig atomar: ein fehlgeschlagenes Element rollt den ganzen Batch zurück
cmd_op batch deck.pptx --commands '[{"op":"set","path":"/slide[1]/shape[1]","props":{"text":"Hi"}}]'

# Erfolgreiche Elemente behalten, auch wenn andere fehlschlagen
cmd_op batch deck.pptx --input updates.json --best-effort --json

# Beim ersten Fehler stoppen statt den Rest auszuführen
cmd_op batch deck.pptx --input updates.json --stop-on-error --json
```

> [!IMPORTANT]
> **Die Datei mit einem anderen Tool lesen? Vorher flushen.** Die eigenen Lesezugriffe von cmd_op (`get` / `query` / `view`) sehen immer die neuesten Änderungen, ein laufender Resident schreibt die Datei jedoch verzögert auf die Festplatte. Bevor python-docx, openpyxl, Word, ein Renderer oder ein Uploader die Datei liest, `cmd_op save report.docx` ausführen (hält den Resident warm) oder `cmd_op close report.docx`. Ein laufender Resident flusht außerdem kurz nach Leerlauf automatisch (adaptiv 2–10 s). Für Pipelines, die nach jedem Befehl lesen, `cmd_op_RESIDENT_FLUSH=each` setzen. Vollständiges Modell: [docs → open / close](docs/commands/open.md).

### Ein Befehl statt eines Bibliotheks-Stacks

<details>
<summary>Dieselbe Folie: ~50 Zeilen python-pptx → ein Befehl</summary>

<br/>

```python
from pptx import Presentation
from pptx.util import Inches, Pt
prs = Presentation()
slide = prs.slides.add_slide(prs.slide_layouts[0])
title = slide.shapes.title
title.text = "Q4 Report"
# ... 45 more lines ...
prs.save('deck.pptx')
```

```bash
cmd_op add deck.pptx / --type slide --prop title="Q4 Report"
```

</details>

### Drei Steuerungsebenen

Einfach starten, nur bei Bedarf tief gehen.

| Ebene | Zweck | Befehle |
|-------|-------|---------|
| **L1 · Lesen** | Semantische Ansichten des Inhalts | `view` (text, annotated, outline, stats, issues, html, svg, screenshot) |
| **L2 · DOM** | Strukturierte Elementoperationen | `get`, `query`, `set`, `add`, `remove`, `move`, `swap` |
| **L3 · Rohes XML** | Direkter XPath-Zugriff — der universelle Fallback | `raw`, `raw-set`, `add-part`, `validate` |

```bash
# L1 — Ansichten auf hoher Ebene
cmd_op view report.docx annotated
cmd_op view budget.xlsx text --cols A,B,C --max-lines 50

# L2 — Operationen auf Elementebene
cmd_op query report.docx "run:contains(TODO)"
cmd_op add budget.xlsx / --type sheet --prop name="Q2 Report"
cmd_op move report.docx /body/p[5] --to /body --index 1

# L3 — rohes XML, wenn L2 nicht reicht
cmd_op raw deck.pptx '/slide[1]'
cmd_op raw-set report.docx document \
  --xpath "//w:p[1]" --action append \
  --xml '<w:r><w:t>Injected text</w:t></w:r>'
```

### Vollständiger Funktionsindex

<details>
<summary><strong>Word (.docx)</strong> — i18n/RTL, Runs, Tabellen, Stile, Formeln, Diagramme, Revisionen und mehr</summary>

<br/>

Volle [i18n- & RTL-Unterstützung](docs/i18n.md) (Font-Slots pro Schrift, BCP-47-Sprachtags pro Schrift `lang.latin/ea/cs`, Fett/Kursiv/Größe für komplexe Schriften, `direction=rtl` kaskadierend durch Absatz/Run/Abschnitt/Tabelle/Stil/Kopf-/Fußzeile/docDefaults, `rtlGutter` + `pgBorders`-Kurzform, locale-bewusste Seitennummerierung für Hindi/Arabisch/Thai/CJK; `create --locale ar-SA` aktiviert RTL automatisch), [Absätze](docs/reference/docx.md) (framePr, Tab-Kurzform, zeichenbasierte Einzüge), [Runs](docs/reference/docx.md) (underline.color, position in halben Punkten), [Tabellen](docs/reference/docx.md) (virtuelle Spaltenoperationen add/remove/move/copyfrom, hMerge), [Stile](docs/reference/docx.md), [Textfeld](docs/reference/docx.md) / [Form](docs/reference/docx.md) (Rotation, `textDirection` `eaVert`/`vert270`, Verlauf, Schatten, Deckkraft), [Kopf-/Fußzeilen](docs/reference/docx.md), [Bilder](docs/reference/docx.md) (PNG/JPG/GIF/SVG), [Formeln](docs/reference/docx.md) (LaTeX-Eingabe), [Diagramme](docs/diagram.md) (mermaid → native editierbare Formen oder jeder mermaid-Typ als PNG in voller Wiedergabetreue), [Kommentare](docs/reference/docx.md), [Fußnoten](docs/reference/docx.md), [Wasserzeichen](docs/reference/docx.md), [Lesezeichen](docs/reference/docx.md), [Inhaltsverzeichnis](docs/reference/docx.md), [Charts](docs/reference/docx.md), [Hyperlinks](docs/reference/docx.md), [Abschnitte](docs/reference/docx.md), [Formularfelder](docs/reference/docx.md), [Inhaltssteuerelemente (SDT)](docs/reference/docx.md), [Felder](docs/reference/docx.md) (22 parameterlose Typen + MERGEFIELD / REF / PAGEREF / SEQ / STYLEREF / DOCPROPERTY / IF), [OLE-Objekte](docs/reference/docx.md), [Revisionen / Änderungsverfolgung](docs/reference/docx.md) (`revision.type=ins|del|format|moveFrom|moveTo` + `revision.action=accept|reject`, Selektor pro Ziel `/revision[@author=...]`, verfolgtes Suchen&Ersetzen), Seitenhintergrundfarbe, [Dokumenteigenschaften](docs/reference/docx.md).

</details>

<details>
<summary><strong>Excel (.xlsx)</strong> — Formeln, Pivots, Slicer, bedingte Formatierung, Validierung und mehr</summary>

<br/>

[Zellen](docs/reference/xlsx.md) (phonetische Anleitung / Furigana beim Hinzufügen, Excel-UI `--shift left|up` beim Entfernen / `shift=right|down` beim Hinzufügen), Formeln (350+ integrierte Funktionen mit Auto-Auswertung, spillende dynamische Arrays mit automatischem `_xlfn.`-Präfix, Finanz-/Anleihe- und Statistikfamilien, OFFSET/INDIRECT, beim Parsen inline gestellte Formelkörper definierter Namen, Neuberechnung von Formelverweisen beim Einfügen von Zeilen/Spalten), [Arbeitsblätter](docs/reference/xlsx.md) (visible/hidden/veryHidden, Druckränder, printTitleRows/Cols, RTL-`sheetView`, kaskadenbewusstes Blatt-Umbenennen, Filter gegen Aufblähung durch leere Zellen beim Öffnen), boolesche `and`/`or`-Selektoren (`row[Salary>5000 and Region=EMEA]`), [Tabellen](docs/reference/xlsx.md), [Sortieren](docs/reference/xlsx.md) (Blatt / Bereich, mehrere Schlüssel, Sidecar-bewusst), [bedingte Formatierung](docs/reference/xlsx.md), [Charts](docs/reference/xlsx.md) (u. a. Box-Whisker, [Pareto](docs/reference/xlsx.md) mit Auto-Sortierung + kumuliertem %, logarithmische Achse), [Pivot-Tabellen](docs/reference/xlsx.md) (Mehrfachfelder, Datumsgruppierung, showDataAs, Sortierung, grandTotals, Zwischensummen, kompaktes/gegliedertes/Tabellenlayout, Wiederholung von Elementbeschriftungen, leere Zeilen, berechnete Felder, persistente `labelFilter` / `topN`-Filter, Cache-CoW + Sharing zwischen Pivots), [Slicer](docs/reference/xlsx.md), [benannte Bereiche](docs/reference/xlsx.md), [Datenvalidierung](docs/reference/xlsx.md), [Bilder](docs/reference/xlsx.md) (PNG/JPG/GIF/SVG mit Dual-Representation-Fallback), [Sparklines](docs/reference/xlsx.md), [Kommentare](docs/reference/xlsx.md) (RTL), [Autofilter](docs/reference/xlsx.md), [Formen](docs/reference/xlsx.md), [OLE-Objekte](docs/reference/xlsx.md), CSV/TSV-Import, `$Sheet:A1`-Zelladressierung.

</details>

<details>
<summary><strong>PowerPoint (.pptx)</strong> — Animationen, Übergänge, 3D-Modelle, SmartArt, Zoom und mehr</summary>

<br/>

[Folien](docs/reference/pptx.md) (Kopf-/Fußzeile/Datum/Foliennummer-Schalter, ausgeblendet), [Formen](docs/reference/pptx.md) (Musterfüllung, Weichzeichner, Hyperlink-Tooltip + Sprunglinks, **Textmarkerfarbe** für Runs, typisiertes add/set/remove für `slideMaster`/`slideLayout`, Arrow-Alias, effective.X + effective.X.src), [Bilder](docs/reference/pptx.md) (PNG/JPG/GIF/SVG, Füllmodi: stretch/contain/cover/tile, Helligkeit/Kontrast/Glühen/Schatten, Rotation, Link + Tooltip), [Tabellen](docs/reference/pptx.md) (integrierter PowerPoint-Stilkatalog, virtuelles `/col[C]` get + swap/copyFrom, Zeilen-/Spalten-Move/CopyFrom, fill/background-Alias), [Charts](docs/reference/pptx.md) (pieOfPie, barOfPie, AxisLine/Gridline-Setter pro Attribut, Serien hinzufügen/entfernen mit Theme-Palette, `anchor=x,y,w,h`-Kurzform), [Animationen](docs/reference/pptx.md) (15 Emphasis- + 16 Exit-Template-Presets, Effektketten, Bewegungspfad-Presets, repeat/restart/autoReverse, Chart-Animationen + `chartBuild`), [Übergänge](docs/reference/pptx.md) (morph + p14 + 12 p15-Presets ab PowerPoint 2013), [3D-Modelle (.glb)](docs/reference/pptx.md) (kombinierte `rotation=ax,ay,az`), [Folienzoom](docs/reference/pptx.md), [Formeln](docs/reference/pptx.md) (LaTeX-Eingabe), [Diagramme](docs/diagram.md) (mermaid-Flowchart / -Sequenz → native editierbare Formen oder jeder mermaid-Typ als PNG in voller Wiedergabetreue), [Themes](docs/reference/pptx.md), [Verbinder](docs/reference/pptx.md) (`from`/`to` akzeptieren einen vollständigen `/slide[N]/shape[@name=Foo]`-Pfad), [Video/Audio](docs/reference/pptx.md) (Loop, autoStart), [Gruppen](docs/reference/pptx.md) (Link + Tooltip; Get/Query/Add/Remove dringen alle in Gruppen ein), [Notizen](docs/reference/pptx.md) (RTL, lang), [Kommentare](docs/reference/pptx.md) (RTL, Legacy + moderner p188-Thread-Roundtrip), SmartArt (Roundtrip via add-part + raw-set), [OLE-Objekte](docs/reference/pptx.md), [Platzhalter](docs/reference/pptx.md) (add/set nach phType).

</details>

---

<a name="for-ai-agents"></a>

## Für KI-Agenten

Drei Wege, cmd_op in einen Agenten einzubinden:

| Ansatz | Vorgehen |
|--------|----------|
| **Alles automatisch installieren** | `cmd_op install` — legt die Binärdatei auf den `PATH`, installiert `SKILL.md` in jeden erkannten Agenten (Claude Code, Cursor, Windsurf, GitHub Copilot, Codex u. a.) und kann den MCP-Server registrieren |
| **Die Skill-Datei einspielen** | `curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/SKILL.md` — in den Kontext eines beliebigen Agenten einfügen |
| **MCP-Server** | `cmd_op mcp claude` · `cursor` · `vscode` · `lmstudio` · `opencode` — alle Dokumentoperationen über JSON-RPC, ohne Shell-Zugriff. `cmd_op mcp list` zeigt Registrierungen |

<details>
<summary>Manuelle Skill-Installation (falls die Auto-Erkennung das Setup nicht abdeckt)</summary>

<br/>

```bash
# Skill-Datei ins Skills-Verzeichnis von Claude Code legen
curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/SKILL.md \
  -o ~/.claude/skills/cmd_op.md
```

Für andere Agenten den Inhalt von `SKILL.md` in den System-Prompt oder die Tool-Beschreibung übernehmen.

</details>

### Warum Agenten damit besser arbeiten

| Design-Entscheidung | Warum sie zählt |
|---------------------|-----------------|
| **Deterministisches JSON** | Jeder Befehl unterstützt `--json` mit stabilen Schemas — kein Regex-Scraping, kein Log-Parsing |
| **Pfadbasierte Adressierung** | Jedes Element hat einen stabilen Pfad (`/slide[1]/shape[2]`); Agenten navigieren ohne XML-Namespaces (1-basierte Indizes, lokale Elementnamen — kein XPath) |
| **Progressive Komplexität** | Mit schreibgeschützten Ansichten (L1) starten, zu DOM-Operationen (L2) eskalieren, nur bei Bedarf auf rohes XML (L3) zurückfallen |
| **Selbstheilende Fehler** | `validate`, `view issues` und strukturierte Fehlercodes (`not_found`, `invalid_value`, `unsupported_property`, …) liefern Vorschläge und gültige Bereiche, sodass der Agent sich selbst korrigiert |
| **Augen** | `view html`, `view screenshot` und `watch` rendern nativ — der Agent sieht seine Ausgabe und korrigiert das Layout, auch in CI, Docker oder auf einem Headless-Server |
| **Berechnete Werte** | 350+ Excel-Funktionen werden beim Schreiben ausgewertet; Pivot-Tabellen auf der Festplatte aggregiert — Agenten lesen Endwerte ohne Office-Umweg |
| **Einmal designen, oft befüllen** | `merge` ersetzt `{{key}}`-Platzhalter aus JSON, sodass Produktionscode N Berichte günstig befüllt, statt Layouts neu zu erzeugen |
| **Aus Beispielen lernen** | `dump` verwandelt jedes bestehende Dokument in wiedergabefähiges Batch-JSON; Agenten imitieren menschengemachte Layouts anhand einer strukturierten Spezifikation |

### JSON-Vertrag

<details>
<summary>Antwortformen, Fehlercodes und Exit-Codes</summary>

<br/>

**Einzelnes Element** (`get --json`):

```json
{"tag": "shape", "path": "/slide[1]/shape[1]", "attributes": {"name": "TextBox 1", "text": "Hello"}}
```

**Liste von Elementen** (`query --json`):

```json
[
  {"tag": "paragraph", "path": "/body/p[1]", "attributes": {"style": "Heading1", "text": "Title"}},
  {"tag": "paragraph", "path": "/body/p[5]", "attributes": {"style": "Heading1", "text": "Summary"}}
]
```

**Fehler** — Nicht-Null-Exit mit einem handlungsfähigen Envelope:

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

Fehlercodes: `not_found`, `invalid_value`, `unsupported_property`, `invalid_path`, `unsupported_type`, `missing_property`, `file_not_found`, `file_locked`, `invalid_selector`. Vertippte Eigenschaften werden automatisch auf die nächste Übereinstimmung korrigiert.

**Mutationen** (`set`, `add`, `remove`, `move`, `create` mit `--json`):

```json
{"success": true, "path": "/slide[1]/shape[1]"}
```

| Exit-Code | Bedeutung |
|-----------|-----------|
| `0` | Die Operation wurde übernommen |
| `1` | Sie wurde nicht übernommen — das Envelope enthält `error` |
| `2` | Sie lief mit Einschränkungen: eine Eigenschaft wurde verworfen oder eine Warnung ausgelöst. `success` kann `true` sein; `success` / `warnings[]` lesen, nicht nur den Exit-Code |

**Recovery-Schleife** — der Agent prüft gültige Kinder und versucht erneut:

```bash
cmd_op get report.docx /body/p[99] --json   # → not_found + Vorschlag
cmd_op get report.docx /body --depth 1 --json  # → verfügbare Kinder
```

</details>

<a name="sdks"></a>

## SDKs

Schlanke Resident-Pipe-Clients — kein Prozessstart pro Aufruf; die CLI wird bei Bedarf automatisch bereitgestellt (mit ausdrücklichem Hinweis).

```python
# Python — pip install cmd-op-sdk
import cmd_op

with cmd_op.create("deck.pptx") as doc:          # oder cmd_op.open("deck.pptx")
    doc.send({"command": "add", "parent": "/", "type": "slide"})
    print(doc.send({"command": "get", "path": "/slide[1]"}))
```

```javascript
// Node.js — npm install cmd-op-sdk
const oc = require("cmd-op-sdk");
const doc = await oc.create("deck.pptx");            // oder oc.open("deck.pptx")
await doc.send({ command: "add", parent: "/", type: "slide" });
console.log(await doc.send({ command: "get", path: "/slide[1]" }));
await doc.close();
```

Beide SDKs kündigen die CLI-Installation an, statt sie still durchzuführen. Kein SDK? Die Binärdatei direkt wrappen:

```python
import json, subprocess
def cli(*args):
    return json.loads(subprocess.check_output(["cmd_op", *args, "--json"], text=True))
cli("create", "deck.pptx")
```

## Rezepte

### Einheiten & Farben

| Typ | Akzeptierte Formate | Beispiele |
|-----|---------------------|-----------|
| **Maße** | cm, in, pt, px oder rohe EMU | `2cm`, `1in`, `72pt`, `96px`, `914400` |
| **Farben** | Hex, benannt, RGB, Theme | `#FF0000`, `FF0000`, `red`, `rgb(255,0,0)`, `accent1` |
| **Schriftgrößen** | Nackte Zahl oder mit pt-Suffix | `14`, `14pt`, `10.5pt` |
| **Abstände** | pt, cm, in oder Multiplikator | `12pt`, `0.5cm`, `1.5x`, `150%` |

### Häufige Muster

```bash
# Allen Heading1-Text in einem Word-Dokument ersetzen
cmd_op query report.docx "paragraph[style=Heading1]" --json | ...
cmd_op set report.docx /body/p[1]/r[1] --prop text="New Title"

# Alle Folieninhalte als JSON exportieren
cmd_op get deck.pptx / --depth 2 --json

# Excel-Zellen im Stapel aktualisieren
cmd_op batch budget.xlsx --input updates.json --json

# CSV-Daten in ein Excel-Blatt importieren
cmd_op add budget.xlsx / --type sheet --prop name="Q1 Data"
cmd_op import budget.xlsx "/Q1 Data" sales.csv --header

# Template-Merge für Stapelberichte
cmd_op merge invoice-template.docx invoice-001.docx --data '{"client":"Acme","total":"$5,200"}'

# Dokumentqualität vor der Auslieferung prüfen
cmd_op validate report.docx && cmd_op view report.docx issues --json
```

### Selbstheilender End-to-End-Workflow

```bash
# 1. Erstellen
cmd_op create report.pptx

# 2. Inhalt hinzufügen
cmd_op add report.pptx / --type slide --prop title="Q4 Results"
cmd_op add report.pptx '/slide[1]' --type shape \
  --prop text="Revenue: $4.2M" --prop x=2cm --prop y=5cm --prop size=28
cmd_op add report.pptx / --type slide --prop title="Details"
cmd_op add report.pptx '/slide[2]' --type shape \
  --prop text="Growth driven by new markets" --prop x=2cm --prop y=5cm

# 3. Prüfen
cmd_op view report.pptx outline
cmd_op validate report.pptx

# 4. Beheben, was die Prüfungen gefunden haben
cmd_op view report.pptx issues --json
cmd_op set report.pptx '/slide[1]/shape[1]' --prop font=Arial
```

### Eingebaute Hilfe

Eigenschaftsnamen nicht raten — in die Hilfe eintauchen:

```bash
cmd_op help pptx set              # alle setzbaren Elemente und Eigenschaften
cmd_op help pptx set shape        # Details für einen Elementtyp
cmd_op help docx query            # Selektor-Referenz: Attribute, :contains, :has() usw.
cmd_op --help                     # vollständige Übersicht
```

<a name="command-reference"></a>

## Befehlsreferenz

| Befehl | Beschreibung |
|--------|--------------|
| [`create`](docs/commands/create.md) | Erstellt ein leeres .docx, .xlsx oder .pptx (Typ aus der Endung) |
| [`view`](docs/commands/view.md) | Inhalt anzeigen (Modi: `outline`, `text`, `annotated`, `stats` (`--page-count`), `issues`, `html`, `svg`, `screenshot`, `pdf`, `forms` (über Format-Handler-Plugin)). docx unterstützt `--render auto\|native\|html`. PDF nutzt ein Exporter-Plugin, wenn installiert, sonst die eingebaute HTML → Chrome/Edge-Druckpipeline. |
| [`diff`](docs/commands/diff.md) | Vergleicht zwei Dokumente zeilenweise (docx-Absätze, xlsx-Zeilen, pptx-Folientext). Exit 0 = identisch, 1 = Unterschiede, 2 = Fehler; `--json` liefert strukturierte Änderungen. |
| [`load_skill`](docs/commands/skills.md) | Gibt eingebetteten SKILL.md-Inhalt für einen spezialisierten Skill aus (ohne Installation) |
| [`get`](docs/commands/get.md) | Element und Kinder abrufen (`--depth N`, `--json`) |
| [`query`](docs/commands/query.md) | CSS-ähnliche Abfrage mit booleschen `and`/`or`, zeilenweise nach Spaltenname (`row[Salary>5000]`), `--find`-Flag |
| [`set`](docs/commands/set.md) | Elementeigenschaften ändern; akzeptiert Selektoren und Excel-native Pfade (Parität mit `get`/`query`), `--find`/`--replace`-Flags |
| [`add`](docs/commands/add.md) | Element hinzufügen (oder mit `--from <path>` klonen) |
| [`remove`](docs/commands/remove.md) | Ein Element entfernen |
| [`move`](docs/commands/move.md) | Element verschieben (`--to <parent>`, `--index N`, `--after <path>`, `--before <path>`) |
| [`swap`](docs/commands/swap.md) | Zwei Elemente tauschen |
| [`validate`](docs/commands/validate.md) | Gegen das OpenXML-Schema validieren |
| `view <file> issues` | Dokumentprobleme auflisten (Textüberlauf, fehlender Alternativtext, Formelfehler, ...) |
| [`batch`](docs/commands/batch.md) | Mehrere Operationen in einem Durchgang (stdin, `--input` oder `--commands`; standardmäßig atomar, `--best-effort`, `--stop-on-error`) |
| [`dump`](docs/commands/dump.md) | Ein `.docx`, `.pptx` oder `.xlsx` in wiedergabefähiges Batch-JSON serialisieren (Roundtrip via `batch`); akzeptiert einen Teilbaumpfad |
| [`refresh`](docs/commands/refresh.md) | Seitenzahlen im Inhaltsverzeichnis / `PAGE` / Querverweise neu berechnen (`.docx`; Word-Backend unter Windows, Headless-HTML-Fallback) |
| [`plugins`](docs/commands/plugins.md) | Installierte Plugins auflisten / inspizieren / linten (Erweiterung auf `.doc`, `.hwpx`, `.pdf`-Export über dump-reader / exporter / format-handler) |
| [`merge`](docs/commands/merge.md) | Template-Merge — `{{key}}`-Platzhalter durch JSON-Daten ersetzen |
| [`watch`](docs/commands/watch.md) | Live-HTML-Vorschau im Browser mit Auto-Refresh |
| [`serve`](docs/commands/serve.md) | Lokale HTTP-API (`GET /healthz`, `POST /v1/exec`) für SDKs, n8n/Dify und Automatisierung in anderen Sprachen. Standardmäßig Loopback; `--token` für Remote-Bindings. |
| [`mcp`](docs/commands/mcp.md) | MCP-Server für die Integration in KI-Tools starten |
| [`raw`](docs/commands/raw.md) | Rohes XML eines Dokumentteils anzeigen |
| [`raw-set`](docs/commands/raw.md) | Rohes XML per XPath ändern |
| `add-part` | Neuen Dokumentteil hinzufügen (Kopfzeile, Chart usw.) |
| [`open`](docs/commands/open.md) | Resident-Modus starten (Dokument im Speicher halten) |
| `close` | Speichern und Resident-Modus beenden |
| [`install`](docs/commands/install.md) | Binärdatei + Skills + MCP installieren (`all`, `claude`, `cursor` usw.) |
| `config` | Konfiguration lesen oder setzen |
| `help <format> <command>` | [Eingebaute Hilfe](docs/commands/README.md) (z. B. `cmd_op help pptx set shape`) |

## Vergleich

| | cmd_op | Microsoft Office | LibreOffice | python-docx / openpyxl |
|---|---|---|---|---|
| Open Source & kostenlos | ✓ (Apache 2.0) | ✗ (kostenpflichtige Lizenz) | ✓ | ✓ |
| KI-native CLI + JSON | ✓ | ✗ | ✗ | ✗ |
| Ohne Installation (eine Binärdatei) | ✓ | ✗ | ✗ | ✗ (Python + pip) |
| Aus jeder Sprache aufrufbar | ✓ (CLI) | ✗ (COM/Add-in) | ✗ (UNO-API) | nur Python |
| Pfadbasierter Elementzugriff | ✓ | ✗ | ✗ | ✗ |
| Eingebauter agentenfreundlicher Renderer | ✓ | ✗ | ✗ | ✗ |
| Template-Merge über Formate hinweg | ✓ | ✗ | ✗ | ✗ |
| Roundtrip-Dump → Batch-JSON | ✓ | ✗ | ✗ | ✗ |
| Live-Vorschau beim Bearbeiten | ✓ | ✗ | ✗ | ✗ |
| Headless / CI | ✓ | ✗ | teilweise | ✓ |
| Word + Excel + PowerPoint | ✓ | ✓ | ✓ | separate Bibliotheken |

<a name="installation"></a>

## Installation

Eine Binärdatei, sonst nichts: Die .NET-Runtime ist eingebettet, Office/Python/COM kommen nicht vor.

**Ein-Zeilen-Installer**

```bash
# Linux
curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh | bash

# Windows (PowerShell)
irm https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1 | iex
```

**Paketmanager**

```bash
npm install -g cmd_op   # Linux / Windows — lädt die native Binärdatei
scoop bucket add cmd_op https://github.com/karlmoriaty/scoop-bucket
scoop install cmd_op                # Windows
```

**Manueller Download** von [GitHub Releases](https://github.com/karlmoriaty/office-command-operate/releases):

| Plattform | Binärdatei |
|-----------|------------|
| Linux x64 | `cmd_op-linux-x64` |
| Linux ARM64 | `cmd_op-linux-arm64` |
| Windows x64 | `cmd_op-win-x64.exe` |
| Windows ARM64 | `cmd_op-win-arm64.exe` |

Mit `cmd_op --version` prüfen.

**Selbstinstallation aus einer heruntergeladenen Binärdatei** (auch der bloße Aufruf löst sie aus):

```bash
cmd_op install
cmd_op
```

**Updates** werden automatisch im Hintergrund geprüft. Deaktivieren mit `cmd_op config autoUpdate false` oder einen einzelnen Lauf mit `cmd_op_SKIP_UPDATE=1` überspringen. Die Konfiguration liegt unter `~/.cmd_op/config.json`.

## Dokumentation

- **Nach Format:** [Word](docs/reference/docx.md) · [Excel](docs/reference/xlsx.md) · [PowerPoint](docs/reference/pptx.md)
- **Alle Befehle:** [docs/README.md](docs/README.md)
- **Wiki:** [GitHub Wiki](https://github.com/karlmoriaty/office-command-operate/wiki) – Schnellstart, FAQ und Architekturhinweise
- **Workflows:** [examples/](examples/) — Copy-Paste-Skripte für Word, Excel und PowerPoint, inklusive Ausgabedateien
- **Fehlerbehebung:** [häufige Fehler und Lösungen](docs/troubleshooting.md)
- **Agenten-Leitfaden:** [SKILL.md](SKILL.md) — Entscheidungsbaum zum Navigieren durch die Doku

## Aus dem Quellcode bauen

Zur Kompilierung wird nur das [.NET 10 SDK](https://dotnet.microsoft.com/download) benötigt; die Ausgabe ist eine eigenständige native Binärdatei.

```bash
./build.sh
```

## Tooling

- **Rust-Workspace** ([rust/README.md](rust/README.md)) – Release-Prüfungen ohne Abhängigkeiten (SHA256SUMS, CLI-`--version`-Gate, Konformitätskorpus für Formeln) plus `cmd_op-ooxml`, ein Paketinspektor, der `inspect`, `text`, `verify` und `diff` direkt aus dem OOXML-Zip beantwortet, ohne Rendering-Engine.
- **[tools/envelope-check](tools/envelope-check/README.md)** – szenariogesteuerter Black-Box-Runner für den `--json`-Envelope-Vertrag; CI prüft damit das neueste Release-Artefakt unter Linux und Windows.
- **[tools/capability-index](tools/capability-index/README.md)** – typisierter Katalog aus `schemas/help` mit Konsistenzaudit und Dokumentations-Driftprüfung (`docs`) für die Elementbäume in `docs/reference` und die in dieser Anleitung und `SKILL.md` verwendeten `--prop`-Schlüssel; CI schlägt fehl, sobald Katalog oder Anleitung von den Schemas abweichen.

## Gelistet auf Glama

[![cmd_op MCP server](https://glama.ai/mcp/servers/karlmoriaty/office-command-operate/badges/score.svg)](https://glama.ai/mcp/servers/karlmoriaty/office-command-operate)

Werkzeuge und Qualitätsbewertung des Servers ansehen oder im [MCP Inspector](https://glama.ai/mcp/inspector) direkt testen.

<a name="contributing"></a>

## Mitwirken

<p><sub>Frühes Projekt, schnelle Entwicklung – Hilfe ist willkommen.</sub></p>

- **Bug gefunden?** Öffne ein [Issue](https://github.com/karlmoriaty/office-command-operate/issues) mit dem ausgeführten Befehl und seiner `--json`-Ausgabe; das reicht meist zum Reproduzieren.
- **Lust zu bauen?** [CONTRIBUTING.md](CONTRIBUTING.md) beschreibt Aufbau, Build und Tests.
- **Lust auf Co-Maintainer?** Das Projekt sucht Co-Maintainer mit 2–4 h/Woche, Modul egal – im [Co-Maintainer-Thread](https://github.com/karlmoriaty/office-command-operate/discussions/1) melden.

## Lizenz

[Apache License 2.0](LICENSE) · © 2026 karlmoriaty

Fehlerberichte und Beiträge sind willkommen unter [GitHub Issues](https://github.com/karlmoriaty/office-command-operate/issues).


---

<p align="center">Wenn cmd_op für dich nützlich ist, <a href="https://github.com/karlmoriaty/office-command-operate">gib ihm einen Stern</a> — das hilft anderen, das Projekt zu finden.</p>

<p align="center">
  <sub>Entworfen &amp; gebaut von <a href="https://github.com/karlmoriaty"><b>karlmoriaty</b></a></sub><br/>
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
