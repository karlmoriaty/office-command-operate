<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/readme-editorial-dark.svg">
  <img src="assets/readme-editorial-light.svg" alt="cmd_op — des yeux sur Office pour les agents. La suite Office pensée pour les agents IA : Word, Excel et PowerPoint depuis un seul binaire." width="100%">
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

<p align="center"><a href="README.md">English</a> · <a href="README_de.md">Deutsch</a> · <b>Français</b> · <a href="README_zh.md">中文</a> · <a href="README_ja.md">日本語</a> · <a href="README_ko.md">한국어</a></p>

<p align="center"><sub>
<a href="#showcase">Galerie</a> · <a href="#quick-start">Démarrage rapide</a> · <a href="#loop">La boucle</a> · <a href="#what-makes-it-different">Ce qui le distingue</a> · <a href="#core-capabilities">Fonctionnalités</a> · <a href="#for-ai-agents">Agents IA</a> · <a href="#sdks">SDK</a> · <a href="#command-reference">Commandes</a> · <a href="#installation">Installer</a> · <a href="#contributing">Contribuer</a>
</sub></p>

---

cmd_op donne à tout agent IA le contrôle complet des fichiers `.docx`, `.xlsx` et `.pptx` — depuis un chat, un script ou un autre programme. Un binaire open source (Apache-2.0) qui tourne sans interface sous Linux et Windows, ne nécessite pas Microsoft Office et répond à chaque commande par du JSON déterministe.

> **Ce qui le distingue : l'agent peut voir.** Un moteur de rendu haute fidélité intégré transforme les documents en HTML et PNG, si bien qu'un agent peut examiner sa propre sortie, repérer un titre qui déborde ou une forme qui chevauche, et corriger — bouclant la boucle *rendre → regarder → corriger* sans intervention humaine.

## Choisissez votre parcours

<table>
<tr>
<td width="33%" valign="top">
<br/>
<b>Construire un agent</b><br/>
<sub>Donnez-lui des mains et des yeux. Une installation relie le binaire, le fichier skill et MCP à Claude Code, Cursor, Copilot et les autres.</sub><br/><br/>
<a href="#for-ai-agents">Configurer un agent →</a>
<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Écrire une automatisation</b><br/>
<sub>Une CLI pour tous les formats, du JSON en entrée et en sortie. En script, en pipeline, ou depuis Python et Node.</sub><br/><br/>
<a href="#quick-start">Démarrage rapide →</a> · <a href="#sdks">SDK</a>
<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Juste curieux</b><br/>
<sub>Voyez ce que les agents IA construisent déjà : présentations, articles et tableaux de bord, sans modèle ni retouche manuelle.</sub><br/><br/>
<a href="#showcase">Galerie →</a>
<br/><br/>
</td>
</tr>
</table>

---

<a name="showcase"></a>

<h2 align="center">Galerie</h2>

<p align="center">Chaque document ci-dessous a été entièrement créé par des agents IA via cmd_op —<br/>
sans modèles, sans édition manuelle.</p>

<p align="center"><b>Word</b></p>

<table>
<tr>
<td width="33%"><img src="assets/showcase/word1.gif" alt="cmd_op article académique (Word)"></td>
<td width="33%"><img src="assets/showcase/word2.gif" alt="cmd_op proposition de projet (Word)"></td>
<td width="33%"><img src="assets/showcase/word3.gif" alt="cmd_op rapport annuel (Word)"></td>
</tr>
</table>

<p align="center"><b>Excel</b></p>

<table>
<tr>
<td width="33%"><img src="assets/showcase/excel1.gif" alt="cmd_op suivi budgétaire (Excel)"></td>
<td width="33%"><img src="assets/showcase/excel2.gif" alt="cmd_op relevé de notes (Excel)"></td>
<td width="33%"><img src="assets/showcase/excel3.gif" alt="cmd_op tableau de bord des ventes (Excel)"></td>
</tr>
</table>

---

<a name="quick-start"></a>

## Démarrage rapide

<p><sub>De zéro à un document rendu en direct en moins d'une minute.</sub></p>

```bash
# Linux
curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh | bash

# Windows (PowerShell)
irm https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1 | iex
```

```bash
cmd_op create deck.pptx

# Aperçu en direct → ouvre http://localhost:26315 et se rafraîchit à chaque modification
cmd_op watch deck.pptx

# Dans un second terminal : chaque add / set / remove met le navigateur à jour instantanément
cmd_op add deck.pptx / --type slide --prop title="Hello, World!"
```

Voilà toute la boucle. Chaque `add`, `set` ou `remove` rafraîchit l'aperçu en temps réel, et le navigateur devient votre surface de retour.

<a name="loop"></a>

## La boucle

<p><sub>Rendre → regarder → corriger, sans humain entre les deux.</sub></p>

<p align="center">
  <img src="assets/readme-loop.png" alt="La boucle : l'agent écrit du JSON, cmd_op rend en HTML ou PNG, l'agent inspecte et corrige jusqu'à validation" width="100%">
</p>

Toute autre bibliothèque Office tend à l'agent une API aveugle. cmd_op lui donne des yeux : `view html`, `view screenshot` et `watch` rendent la mise en page réelle, si bien que les erreurs sont détectées par l'agent lui-même — en CI, dans Docker, sur un serveur sans écran.

---

<a name="what-makes-it-different"></a>

## Ce qui le distingue

<p><sub>Six idées qui transforment une bibliothèque aveugle en boucle de rétroaction.</sub></p>

<table>
<tr>
<td width="33%" valign="top">
<br/>
<b>Il peut voir</b><br/><br/>
Un moteur de rendu HTML / PNG intégré permet à l'agent d'inspecter sa propre sortie et de corriger les titres qui débordent ou les formes qui se chevauchent — sans interface, partout.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>JSON déterministe</b><br/><br/>
Chaque commande parle le même schéma stable, avec des codes d'erreur structurés. Pas de logs à parser par regex, pas d'analyse d'écran.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Adressage par chemin</b><br/><br/>
Chaque élément possède un chemin stable comme <code>/slide[1]/shape[2]</code>. Les agents parcourent le document comme un DOM — sans espaces de noms XML.<br/><br/>
</td>
</tr>
<tr>
<td width="33%" valign="top">
<br/>
<b>Des formules qui calculent</b><br/><br/>
350+ fonctions Excel sont évaluées à l'écriture et les tableaux croisés dynamiques agrégés sur disque. Lisez les valeurs finales sans aller-retour avec Office.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Conçu une fois, rempli N fois</b><br/><br/>
<code>merge</code> remplace les <code>{{placeholders}}</code> depuis du JSON ; le code de production remplit N rapports à partir d'une seule mise en page.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Un seul binaire autonome</b><br/><br/>
Le runtime .NET est intégré. Pas d'Office, pas de Python, pas de COM — téléchargez, exécutez, appelez-le depuis n'importe quel langage.<br/><br/>
</td>
</tr>
</table>

Tout ce qui suit n'est qu'un détail de ces six idées.

<a name="core-capabilities"></a>

## Fonctionnalités clés

<p><sub>Le détail derrière la promesse — tout tient dans un seul binaire.</sub></p>

### Moteur de rendu — les yeux de l'agent

Un moteur de rendu HTML haute fidélité écrit de zéro est embarqué dans le binaire. Il couvre les formes, les graphiques (courbes de tendance, barres d'erreur, cascade, chandeliers, sparklines), les équations (OMML → LaTeX, rendu par KaTeX), les modèles 3D `.glb` via Three.js, les transitions morph, le zoom de diapositive et les effets de forme. Les captures PNG par page sont produites en passant le HTML rendu à un navigateur headless.

```bash
cmd_op view deck.pptx html -o /tmp/deck.html       # fichier autonome, ressources intégrées
cmd_op view deck.pptx screenshot -o /tmp/deck.png  # --page 1-N pour une plage
cmd_op watch deck.pptx                             # http://localhost:26315
```

> Sans visualisation, un agent qui génère des diapositives vole à l'aveugle — il peut lire le DOM mais ne sait pas si le titre déborde ou si deux formes se chevauchent. Le rendu étant intégré, la boucle fonctionne en CI, dans Docker et sur un serveur sans écran.

### PDF, diff et une API HTTP locale

Trois surfaces de livraison sur le même moteur :

```bash
# PDF / impression : intégré (Chrome/Edge), un plugin exporteur installé a priorité
cmd_op view deck.pptx pdf -o deck.pdf      # pages 13,33×7,5 po au format des diapos
cmd_op view report.docx pdf -o report.pdf  # taille de page de la première section

# Comparaison de documents : ligne à ligne, par format
cmd_op diff v1.docx v2.docx                # code 0 identique, 1 modifié
cmd_op diff old.xlsx new.xlsx --json       # {format, identical, added, removed, sections[]}

# API HTTP pour SDKs / outils de workflow
cmd_op serve --port 26316
curl -s localhost:26316/healthz
curl -s -X POST localhost:26316/v1/exec \
  -d '{"args":["view","deck.pptx","stats"]}'   # -> {exit,stdout,stderr}
```

L'export PDF imprime exactement l'aperçu HTML (barres latérales masquées, une page par diapositive/feuille, `print-color-adjust: exact`) : ce que vous voyez arrive sur le papier. `diff` compare le même modèle de texte que `view text`, avec les lignes xlsx et les diapos pptx comme sections nommées.

`serve` est une **surface d'intégration locale**, pas un serveur de production : loopback par défaut, une commande à la fois, HTTP simple sans TLS ni limitation de débit — tout appelant qui atteint le port peut exécuter n'importe quelle commande one-shot. Gardez-le sur la même machine ; pour un accès distant, placez un reverse proxy avec TLS et authentification devant (voir [`docs/commands/serve.md`](docs/commands/serve.md)).

### Moteur de formules et de tableaux croisés

350+ fonctions Excel sont évaluées automatiquement à l'écriture — écrivez `=SUM(A1:A2)`, faites un `get` sur la cellule, la valeur est déjà là. Couvre les tableaux dynamiques à débordement (`FILTER` / `SORT` / `UNIQUE` / `SEQUENCE` / `LET` / `LAMBDA` / `MAP`), `VLOOKUP` / `XLOOKUP` / `INDEX` / `MATCH`, le calcul financier et obligataire (`XIRR` / `PRICE` / `YIELD` / `DURATION` / `COUPNUM`), les distributions statistiques et la régression (`NORM.DIST` / `T.TEST` / `LINEST`), ainsi que les fonctions de date et de texte.

Les tableaux croisés dynamiques sont écrits en OOXML natif depuis une plage source, si bien qu'Excel ouvre le fichier déjà agrégé :

```bash
cmd_op add sales.xlsx '/Sheet1' --type pivottable \
  --prop source='Data!A1:E10000' --prop rows='Region,Category' \
  --prop cols=Quarter --prop values='Revenue:sum,Units:avg' \
  --prop showDataAs=percentOfTotal
```

### Fusion de modèles — générer une fois, remplir N fois

`merge` remplace les placeholders `{{key}}` dans `.docx`, `.xlsx` ou `.pptx` par des données JSON — dans les paragraphes, cellules de tableau, formes, en-têtes, pieds de page et titres de graphiques. La mise en page est conçue une fois ; le code de production la remplit N fois de façon déterministe, sans coût de tokens par copie.

```bash
cmd_op merge invoice-template.docx out-001.docx --data '{"client":"Acme","total":"$5,200"}'
cmd_op merge q4-template.pptx q4-acme.pptx --data data.json
```

### Dump aller-retour — apprendre des documents existants

`dump` sérialise un document entier — ou n'importe quel sous-arbre (un paragraphe, un tableau, une diapositive, une feuille, les styles, la numérotation, le thème, les réglages) — en JSON batch rejouable ; `batch` le rejoue.

```bash
cmd_op dump existing.docx -o blueprint.json            # document entier
cmd_op dump existing.docx /body/tbl[1] -o table.json   # n'importe quel sous-arbre
cmd_op dump existing.xlsx /Sheet1 -o sheet.json        # une feuille de calcul
cmd_op batch new.docx --input blueprint.json
```

### Mode résident & batch

Pour les workflows multi-étapes, le mode résident garde le document en mémoire ; le mode batch applique de nombreuses opérations en une seule passe atomique.

```bash
# Mode résident — latence quasi nulle via des pipes nommés
cmd_op open report.docx
cmd_op set report.docx /body/p[1]/r[1] --prop bold=true
cmd_op close report.docx

# Batch — atomique par défaut : tout élément en échec annule le lot entier
cmd_op batch deck.pptx --commands '[{"op":"set","path":"/slide[1]/shape[1]","props":{"text":"Hi"}}]'

# Conserver les éléments réussis même si d'autres échouent
cmd_op batch deck.pptx --input updates.json --best-effort --json

# S'arrêter au premier échec au lieu d'exécuter le reste
cmd_op batch deck.pptx --input updates.json --stop-on-error --json
```

> [!IMPORTANT]
> **Lire le fichier avec un autre outil ? Flushez d'abord.** Les lectures propres à cmd_op (`get` / `query` / `view`) voient toujours les dernières modifications, mais un résident actif diffère l'écriture sur disque. Avant que python-docx, openpyxl, Word, un moteur de rendu ou un uploader ne lise le fichier, lancez `cmd_op save report.docx` (garde le résident chaud) ou `cmd_op close report.docx`. Un résident actif flushe aussi automatiquement peu après l'inactivité (2–10 s adaptatif). Pour les pipelines qui lisent après chaque commande, définissez `cmd_op_RESIDENT_FLUSH=each`. Modèle complet : [docs → open / close](docs/commands/open.md).

### Une commande au lieu d'une pile de bibliothèques

<details>
<summary>La même diapositive : ~50 lignes de python-pptx → une commande</summary>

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

### Trois niveaux de contrôle

Commencez simple, n'allez en profondeur qu'en cas de besoin.

| Niveau | Rôle | Commandes |
|--------|------|-----------|
| **L1 · Lecture** | Vues sémantiques du contenu | `view` (text, annotated, outline, stats, issues, html, svg, screenshot) |
| **L2 · DOM** | Opérations structurées sur les éléments | `get`, `query`, `set`, `add`, `remove`, `move`, `swap` |
| **L3 · XML brut** | Accès XPath direct — le filet de sécurité universel | `raw`, `raw-set`, `add-part`, `validate` |

```bash
# L1 — vues de haut niveau
cmd_op view report.docx annotated
cmd_op view budget.xlsx text --cols A,B,C --max-lines 50

# L2 — opérations au niveau des éléments
cmd_op query report.docx "run:contains(TODO)"
cmd_op add budget.xlsx / --type sheet --prop name="Q2 Report"
cmd_op move report.docx /body/p[5] --to /body --index 1

# L3 — XML brut quand L2 ne suffit pas
cmd_op raw deck.pptx '/slide[1]'
cmd_op raw-set report.docx document \
  --xpath "//w:p[1]" --action append \
  --xml '<w:r><w:t>Injected text</w:t></w:r>'
```

### Index complet des fonctionnalités

<details>
<summary><strong>Word (.docx)</strong> — i18n/RTL, runs, tableaux, styles, équations, diagrammes, révisions, et plus</summary>

<br/>

Prise en charge complète [i18n & RTL](docs/i18n.md) (emplacements de police par écriture, balises de langue BCP-47 par écriture `lang.latin/ea/cs`, gras/italique/taille pour écritures complexes, `direction=rtl` en cascade sur paragraphe/run/section/tableau/style/en-tête/pied de page/docDefaults, raccourci `rtlGutter` + `pgBorders`, numérotation de pages adaptée à la locale pour hindi/arabe/thai/CJK ; `create --locale ar-SA` active RTL automatiquement), [paragraphes](docs/reference/docx.md) (framePr, raccourci tabulations, retraits en caractères), [runs](docs/reference/docx.md) (underline.color, position en demi-points), [tableaux](docs/reference/docx.md) (opérations virtuelles sur colonnes add/remove/move/copyfrom, hMerge), [styles](docs/reference/docx.md), [zone de texte](docs/reference/docx.md) / [forme](docs/reference/docx.md) (rotation, `textDirection` `eaVert`/`vert270`, dégradé, ombre, opacité), [en-têtes/pieds de page](docs/reference/docx.md), [images](docs/reference/docx.md) (PNG/JPG/GIF/SVG), [équations](docs/reference/docx.md) (saisie LaTeX), [diagrammes](docs/diagram.md) (mermaid → formes natives éditables, ou n'importe quel type mermaid en PNG haute fidélité), [commentaires](docs/reference/docx.md), [notes de bas de page](docs/reference/docx.md), [filigranes](docs/reference/docx.md), [signets](docs/reference/docx.md), [table des matières](docs/reference/docx.md), [graphiques](docs/reference/docx.md), [liens hypertexte](docs/reference/docx.md), [sections](docs/reference/docx.md), [champs de formulaire](docs/reference/docx.md), [contrôles de contenu (SDT)](docs/reference/docx.md), [champs](docs/reference/docx.md) (22 types sans paramètre + MERGEFIELD / REF / PAGEREF / SEQ / STYLEREF / DOCPROPERTY / IF), [objets OLE](docs/reference/docx.md), [révisions / suivi des modifications](docs/reference/docx.md) (`revision.type=ins|del|format|moveFrom|moveTo` + `revision.action=accept|reject`, sélecteur par cible `/revision[@author=...]`, Rechercher&Remplacer suivi), couleur d'arrière-plan de page, [propriétés du document](docs/reference/docx.md).

</details>

<details>
<summary><strong>Excel (.xlsx)</strong> — formules, TCD, segments, mise en forme conditionnelle, validation, et plus</summary>

<br/>

[Cellules](docs/reference/xlsx.md) (guide phonétique / furigana à l'ajout, `--shift left|up` façon Excel UI à la suppression / `shift=right|down` à l'ajout), formules (350+ fonctions natives évaluées automatiquement, tableaux dynamiques à débordement avec préfixe `_xlfn.` automatique, familles financières / obligataires et statistiques, OFFSET/INDIRECT, corps de formules des noms définis intégrés à l'analyse, réécriture des références de formules à l'insertion de lignes/colonnes), [feuilles](docs/reference/xlsx.md) (visible/hidden/veryHidden, marges d'impression, printTitleRows/Cols, `sheetView` RTL, renommage de feuille conscient des cascades, filtre anti-gonflement des cellules vides à l'ouverture), sélecteurs booléens `and`/`or` (`row[Salary>5000 and Region=EMEA]`), [tableaux](docs/reference/xlsx.md), [tri](docs/reference/xlsx.md) (feuille / plage, multi-clé, conscient du sidecar), [mise en forme conditionnelle](docs/reference/xlsx.md), [graphiques](docs/reference/xlsx.md) (dont boîtes à moustaches, [pareto](docs/reference/xlsx.md) avec tri auto + % cumulé, axe logarithmique), [tableaux croisés dynamiques](docs/reference/xlsx.md) (multi-champs, regroupement par date, showDataAs, tri, grandTotals, sous-totaux, dispositions compacte/plan/tableau, répétition des libellés, lignes vides, champs calculés, filtres persistants `labelFilter` / `topN`, cache CoW + partage entre TCD), [segments (slicers)](docs/reference/xlsx.md), [plages nommées](docs/reference/xlsx.md), [validation des données](docs/reference/xlsx.md), [images](docs/reference/xlsx.md) (PNG/JPG/GIF/SVG avec repli en double représentation), [sparklines](docs/reference/xlsx.md), [commentaires](docs/reference/xlsx.md) (RTL), [filtre automatique](docs/reference/xlsx.md), [formes](docs/reference/xlsx.md), [objets OLE](docs/reference/xlsx.md), import CSV/TSV, adressage de cellule `$Sheet:A1`.

</details>

<details>
<summary><strong>PowerPoint (.pptx)</strong> — animations, transitions, modèles 3D, SmartArt, zoom, et plus</summary>

<br/>

[Diapositives](docs/reference/pptx.md) (bascules en-tête/pied/date/numéro, masquée), [formes](docs/reference/pptx.md) (remplissage à motif, effet de flou, infobulle de lien + liens de saut de diapositive, **couleur de surlignage** sur les runs, add/set/remove typés `slideMaster`/`slideLayout`, alias arrow, effective.X + effective.X.src), [images](docs/reference/pptx.md) (PNG/JPG/GIF/SVG, modes de remplissage : stretch/contain/cover/tile, luminosité/contraste/lueur/ombre, rotation, lien + infobulle), [tableaux](docs/reference/pptx.md) (catalogue de styles PowerPoint intégré, get virtuel `/col[C]` + swap/copyFrom, Move/CopyFrom de lignes/colonnes, alias fill/background), [graphiques](docs/reference/pptx.md) (pieOfPie, barOfPie, setters axisLine/gridline par attribut, ajout/suppression de séries avec palette du thème, raccourci `anchor=x,y,w,h`), [animations](docs/reference/pptx.md) (15 presets d'emphase + 16 de sortie basés sur des modèles, chaînes multi-effets, presets de trajectoire, repeat/restart/autoReverse, animations de graphiques + `chartBuild`), [transitions](docs/reference/pptx.md) (morph + p14 + 12 presets p15 PowerPoint 2013+), [modèles 3D (.glb)](docs/reference/pptx.md) (`rotation=ax,ay,az` combinée), [zoom de diapositive](docs/reference/pptx.md), [équations](docs/reference/pptx.md) (saisie LaTeX), [diagrammes](docs/diagram.md) (mermaid flowchart / sequence → formes natives éditables, ou n'importe quel type mermaid en PNG haute fidélité), [thèmes](docs/reference/pptx.md), [connecteurs](docs/reference/pptx.md) (`from`/`to` acceptent un chemin complet `/slide[N]/shape[@name=Foo]`), [vidéo/audio](docs/reference/pptx.md) (boucle, autoStart), [groupes](docs/reference/pptx.md) (lien + infobulle ; Get/Query/Add/Remove descendent tous dans les groupes), [notes](docs/reference/pptx.md) (RTL, lang), [commentaires](docs/reference/pptx.md) (RTL, aller-retour legacy + fil p188 moderne), SmartArt (aller-retour via add-part + raw-set), [objets OLE](docs/reference/pptx.md), [placeholders](docs/reference/pptx.md) (add/set par phType).

</details>

---

<a name="for-ai-agents"></a>

## Pour les agents IA

Trois façons de brancher cmd_op à un agent :

| Approche | Comment |
|----------|---------|
| **Tout installer automatiquement** | `cmd_op install` — place le binaire sur le `PATH`, installe `SKILL.md` dans chaque agent détecté (Claude Code, Cursor, Windsurf, GitHub Copilot, Codex, etc.) et peut enregistrer le serveur MCP |
| **Fournir le fichier de skill** | `curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/SKILL.md` — à coller dans le contexte de n'importe quel agent |
| **Serveur MCP** | `cmd_op mcp claude` · `cursor` · `vscode` · `lmstudio` · `opencode` — toutes les opérations documentaires exposées via JSON-RPC, sans accès shell. `cmd_op mcp list` affiche les enregistrements |

<details>
<summary>Installation manuelle du skill (si la détection automatique rate votre configuration)</summary>

<br/>

```bash
# Dépose le fichier de skill dans le répertoire skills de Claude Code
curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/SKILL.md \
  -o ~/.claude/skills/cmd_op.md
```

Pour les autres agents, incluez le contenu de `SKILL.md` dans le prompt système ou la description de l'outil.

</details>

### Pourquoi les agents y sont à l'aise

| Choix de conception | Pourquoi c'est important |
|---------------------|--------------------------|
| **JSON déterministe** | Chaque commande prend en charge `--json` avec des schémas stables — pas de scraping regex, pas de parsing de logs |
| **Adressage par chemin** | Chaque élément a un chemin stable (`/slide[1]/shape[2]`) ; les agents naviguent sans toucher aux espaces de noms XML (index à partir de 1, noms locaux d'éléments — pas XPath) |
| **Complexité progressive** | Commencez par les vues en lecture seule (L1), montez vers les opérations DOM (L2), ne retombez sur le XML brut (L3) qu'en cas de besoin |
| **Erreurs auto-réparatrices** | `validate`, `view issues` et les codes d'erreur structurés (`not_found`, `invalid_value`, `unsupported_property`, …) renvoient des suggestions et des plages valides, si bien que l'agent se corrige seul |
| **Des yeux** | `view html`, `view screenshot` et `watch` rendent nativement — l'agent voit sa sortie et corrige la mise en page, même en CI, dans Docker ou sur un serveur headless |
| **Valeurs calculées** | 350+ fonctions Excel sont évaluées à l'écriture ; les TCD sont agrégés sur disque — les agents lisent les valeurs finales sans aller-retour Office |
| **Conçu une fois, rempli N fois** | `merge` remplace les placeholders `{{key}}` depuis JSON ; le code de production remplit N rapports à moindre coût au lieu de régénérer les mises en page |
| **Apprendre des exemples** | `dump` transforme tout document existant en JSON batch rejouable ; les agents imitent des mises en page humaines à partir d'une spécification structurée |

### Contrat JSON

<details>
<summary>Formes de réponse, codes d'erreur et codes de sortie</summary>

<br/>

**Élément unique** (`get --json`) :

```json
{"tag": "shape", "path": "/slide[1]/shape[1]", "attributes": {"name": "TextBox 1", "text": "Hello"}}
```

**Liste d'éléments** (`query --json`) :

```json
[
  {"tag": "paragraph", "path": "/body/p[1]", "attributes": {"style": "Heading1", "text": "Title"}},
  {"tag": "paragraph", "path": "/body/p[5]", "attributes": {"style": "Heading1", "text": "Summary"}}
]
```

**Erreurs** — sortie non nulle avec une enveloppe exploitable :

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

Codes d'erreur : `not_found`, `invalid_value`, `unsupported_property`, `invalid_path`, `unsupported_type`, `missing_property`, `file_not_found`, `file_locked`, `invalid_selector`. Les propriétés mal orthographiées sont corrigées automatiquement vers la correspondance la plus proche.

**Mutations** (`set`, `add`, `remove`, `move`, `create` avec `--json`) :

```json
{"success": true, "path": "/slide[1]/shape[1]"}
```

| Code de sortie | Signification |
|----------------|---------------|
| `0` | L'opération a été appliquée |
| `1` | Elle ne l'a pas été — l'enveloppe contient `error` |
| `2` | Elle a tourné avec réserves : une propriété a été ignorée ou un avertissement a été émis. `success` peut valoir `true` ; lisez `success` / `warnings[]`, pas seulement le code de sortie |

**Boucle de récupération** — l'agent inspecte les enfants valides et réessaie :

```bash
cmd_op get report.docx /body/p[99] --json      # → not_found + suggestion
cmd_op get report.docx /body --depth 1 --json  # → enfants disponibles
```

</details>

<a name="sdks"></a>

## SDK

Clients légers du pipe résident — aucun processus lancé par appel ; la CLI est provisionnée automatiquement si elle manque (avec notification explicite).

```python
# Python — pip install cmd-op-sdk
import cmd_op

with cmd_op.create("deck.pptx") as doc:          # ou cmd_op.open("deck.pptx")
    doc.send({"command": "add", "parent": "/", "type": "slide"})
    print(doc.send({"command": "get", "path": "/slide[1]"}))
```

```javascript
// Node.js — npm install cmd-op-sdk
const oc = require("cmd-op-sdk");
const doc = await oc.create("deck.pptx");            // ou oc.open("deck.pptx")
await doc.send({ command: "add", parent: "/", type: "slide" });
console.log(await doc.send({ command: "get", path: "/slide[1]" }));
await doc.close();
```

Les deux SDK annoncent l'installation de la CLI plutôt que de la faire en silence. Pas de SDK ? Enveloppez directement le binaire :

```python
import json, subprocess
def cli(*args):
    return json.loads(subprocess.check_output(["cmd_op", *args, "--json"], text=True))
cli("create", "deck.pptx")
```

## Recettes

### Unités & couleurs

| Type | Formats acceptés | Exemples |
|------|------------------|----------|
| **Dimensions** | cm, in, pt, px ou EMU bruts | `2cm`, `1in`, `72pt`, `96px`, `914400` |
| **Couleurs** | Hex, nommées, RGB, thème | `#FF0000`, `FF0000`, `red`, `rgb(255,0,0)`, `accent1` |
| **Tailles de police** | Nombre nu ou suffixé pt | `14`, `14pt`, `10.5pt` |
| **Espacements** | pt, cm, in ou multiplicateur | `12pt`, `0.5cm`, `1.5x`, `150%` |

### Schémas courants

```bash
# Remplacer tout le texte Heading1 d'un document Word
cmd_op query report.docx "paragraph[style=Heading1]" --json | ...
cmd_op set report.docx /body/p[1]/r[1] --prop text="New Title"

# Exporter tout le contenu des diapositives en JSON
cmd_op get deck.pptx / --depth 2 --json

# Mettre à jour des cellules Excel en masse
cmd_op batch budget.xlsx --input updates.json --json

# Importer des données CSV dans une feuille Excel
cmd_op add budget.xlsx / --type sheet --prop name="Q1 Data"
cmd_op import budget.xlsx "/Q1 Data" sales.csv --header

# Fusion de modèles pour des rapports en série
cmd_op merge invoice-template.docx invoice-001.docx --data '{"client":"Acme","total":"$5,200"}'

# Vérifier la qualité du document avant livraison
cmd_op validate report.docx && cmd_op view report.docx issues --json
```

### Workflow auto-réparateur de bout en bout

```bash
# 1. Créer
cmd_op create report.pptx

# 2. Ajouter du contenu
cmd_op add report.pptx / --type slide --prop title="Q4 Results"
cmd_op add report.pptx '/slide[1]' --type shape \
  --prop text="Revenue: $4.2M" --prop x=2cm --prop y=5cm --prop size=28
cmd_op add report.pptx / --type slide --prop title="Details"
cmd_op add report.pptx '/slide[2]' --type shape \
  --prop text="Growth driven by new markets" --prop x=2cm --prop y=5cm

# 3. Vérifier
cmd_op view report.pptx outline
cmd_op validate report.pptx

# 4. Corriger ce que les contrôles ont trouvé
cmd_op view report.pptx issues --json
cmd_op set report.pptx '/slide[1]/shape[1]' --prop font=Arial
```

### Aide intégrée

Ne devinez pas les noms de propriétés — creusez l'aide :

```bash
cmd_op help pptx set              # tous les éléments et propriétés configurables
cmd_op help pptx set shape        # détail pour un type d'élément
cmd_op help docx query            # référence des sélecteurs : attributs, :contains, :has(), etc.
cmd_op --help                     # vue d'ensemble complète
```

<a name="command-reference"></a>

## Référence des commandes

| Commande | Description |
|----------|-------------|
| [`create`](docs/commands/create.md) | Créer un .docx, .xlsx ou .pptx vierge (type d'après l'extension) |
| [`view`](docs/commands/view.md) | Afficher le contenu (modes : `outline`, `text`, `annotated`, `stats` (`--page-count`), `issues`, `html`, `svg`, `screenshot`, `pdf`, `forms` (via plugin format-handler)). docx prend en charge `--render auto\|native\|html`. PDF utilise un plugin exporteur s'il est installé, sinon le pipeline interne HTML → impression Chrome/Edge. |
| [`diff`](docs/commands/diff.md) | Compare deux documents ligne à ligne (paragraphes docx, lignes xlsx, texte des diapos pptx). Code 0 = identique, 1 = différences, 2 = erreur ; `--json` pour les changements structurés. |
| [`load_skill`](docs/commands/skills.md) | Affiche le contenu SKILL.md intégré d'un skill spécialisé (sans installation) |
| [`get`](docs/commands/get.md) | Obtenir un élément et ses enfants (`--depth N`, `--json`) |
| [`query`](docs/commands/query.md) | Requête façon CSS avec `and`/`or` booléens, ligne-par-nom-de-colonne (`row[Salary>5000]`), option `--find` |
| [`set`](docs/commands/set.md) | Modifier les propriétés d'un élément ; accepte les sélecteurs et les chemins natifs Excel (parité avec `get`/`query`), options `--find`/`--replace` |
| [`add`](docs/commands/add.md) | Ajouter un élément (ou cloner avec `--from <path>`) |
| [`remove`](docs/commands/remove.md) | Supprimer un élément |
| [`move`](docs/commands/move.md) | Déplacer un élément (`--to <parent>`, `--index N`, `--after <path>`, `--before <path>`) |
| [`swap`](docs/commands/swap.md) | Échanger deux éléments |
| [`validate`](docs/commands/validate.md) | Valider contre le schéma OpenXML |
| `view <file> issues` | Énumérer les problèmes du document (débordement de texte, texte alternatif manquant, erreurs de formule, ...) |
| [`batch`](docs/commands/batch.md) | Plusieurs opérations en une seule passe (stdin, `--input` ou `--commands` ; atomique par défaut, `--best-effort`, `--stop-on-error`) |
| [`dump`](docs/commands/dump.md) | Sérialiser un `.docx`, `.pptx` ou `.xlsx` en JSON batch rejouable (aller-retour via `batch`) ; accepte un chemin de sous-arbre |
| [`refresh`](docs/commands/refresh.md) | Recalculer les numéros de page de la table des matières / `PAGE` / renvois (`.docx` ; backend Word sous Windows, repli HTML headless) |
| [`plugins`](docs/commands/plugins.md) | Lister / inspecter / linter les plugins installés (extension vers l'export `.doc`, `.hwpx`, `.pdf` via les types dump-reader / exporter / format-handler) |
| [`merge`](docs/commands/merge.md) | Fusion de modèles — remplacer les placeholders `{{key}}` par des données JSON |
| [`watch`](docs/commands/watch.md) | Aperçu HTML en direct dans le navigateur avec rafraîchissement automatique |
| [`serve`](docs/commands/serve.md) | API HTTP locale (`GET /healthz`, `POST /v1/exec`) pour les SDK, n8n/Dify et l'automatisation dans d'autres langages. Loopback par défaut ; `--token` pour les bindings distants. |
| [`mcp`](docs/commands/mcp.md) | Démarrer le serveur MCP pour l'intégration aux outils IA |
| [`raw`](docs/commands/raw.md) | Afficher le XML brut d'une partie du document |
| [`raw-set`](docs/commands/raw.md) | Modifier le XML brut via XPath |
| `add-part` | Ajouter une nouvelle partie au document (en-tête, graphique, etc.) |
| [`open`](docs/commands/open.md) | Démarrer le mode résident (garder le document en mémoire) |
| `close` | Enregistrer et fermer le mode résident |
| [`install`](docs/commands/install.md) | Installer binaire + skills + MCP (`all`, `claude`, `cursor`, etc.) |
| `config` | Lire ou définir la configuration |
| `help <format> <command>` | [Aide intégrée](docs/commands/README.md) (ex. `cmd_op help pptx set shape`) |

## Comparaison

| | cmd_op | Microsoft Office | LibreOffice | python-docx / openpyxl |
|---|---|---|---|---|
| Open source et gratuit | ✓ (Apache 2.0) | ✗ (licence payante) | ✓ | ✓ |
| CLI + JSON pensés pour l'IA | ✓ | ✗ | ✗ | ✗ |
| Zéro installation (binaire unique) | ✓ | ✗ | ✗ | ✗ (Python + pip) |
| Appel depuis n'importe quel langage | ✓ (CLI) | ✗ (COM/Add-in) | ✗ (API UNO) | Python uniquement |
| Accès aux éléments par chemin | ✓ | ✗ | ✗ | ✗ |
| Moteur de rendu intégré adapté aux agents | ✓ | ✗ | ✗ | ✗ |
| Fusion de modèles multi-formats | ✓ | ✗ | ✗ | ✗ |
| Dump aller-retour → JSON batch | ✓ | ✗ | ✗ | ✗ |
| Aperçu en direct à la modification | ✓ | ✗ | ✗ | ✗ |
| Headless / CI | ✓ | ✗ | Partiel | ✓ |
| Word + Excel + PowerPoint | ✓ | ✓ | ✓ | Bibliothèques séparées |

<a name="installation"></a>

## Installation

Un seul binaire, rien d'autre : le runtime .NET est intégré, Office/Python/COM n'entrent pas en jeu.

**Installateurs en une ligne**

```bash
# Linux
curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh | bash

# Windows (PowerShell)
irm https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1 | iex
```

**Gestionnaires de paquets**

```bash
npm install -g cmd_op   # Linux / Windows — récupère le binaire natif
scoop bucket add cmd_op https://github.com/karlmoriaty/scoop-bucket
scoop install cmd_op                # Windows
```

**Téléchargement manuel** depuis [GitHub Releases](https://github.com/karlmoriaty/office-command-operate/releases):

| Plateforme | Binaire |
|------------|---------|
| Linux x64 | `cmd_op-linux-x64` |
| Linux ARM64 | `cmd_op-linux-arm64` |
| Windows x64 | `cmd_op-win-x64.exe` |
| Windows ARM64 | `cmd_op-win-arm64.exe` |

Vérifiez avec `cmd_op --version`.

**Auto-installation depuis un binaire téléchargé** (une invocation nue la déclenche aussi) :

```bash
cmd_op install
cmd_op
```

**Les mises à jour** sont vérifiées automatiquement en arrière-plan. Désactivez avec `cmd_op config autoUpdate false`, ou ignorez une exécution avec `cmd_op_SKIP_UPDATE=1`. La configuration se trouve dans `~/.cmd_op/config.json`.

## Documentation

- **Par format :** [Word](docs/reference/docx.md) · [Excel](docs/reference/xlsx.md) · [PowerPoint](docs/reference/pptx.md)
- **Toutes les commandes :** [docs/README.md](docs/README.md)
- **Wiki :** [GitHub Wiki](https://github.com/karlmoriaty/office-command-operate/wiki) — démarrage rapide, FAQ et notes d'architecture
- **Workflows :** [examples/](examples/) — scripts à copier-coller pour Word, Excel et PowerPoint, fichiers de sortie inclus
- **Dépannage :** [erreurs courantes et solutions](docs/troubleshooting.md)
- **Guide des agents :** [SKILL.md](SKILL.md) — arbre de décision pour naviguer dans la doc

## Compiler depuis les sources

Seul le [.NET 10 SDK](https://dotnet.microsoft.com/download) est requis, pour la compilation uniquement ; la sortie est un binaire natif autonome.

```bash
./build.sh
```

## Outillage

- **Espace Rust** ([rust/README.md](rust/README.md)) — contrôles de release sans dépendance (SHA256SUMS, garde `--version`, corpus de conformité des formules) et `cmd_op-ooxml`, un inspecteur qui répond à `inspect`, `text`, `verify` et `diff` directement depuis le zip OOXML, sans moteur de rendu.
- **[tools/envelope-check](tools/envelope-check/README.md)** — exécuteur boîte noire piloté par scénarios pour le contrat d'enveloppe `--json` ; la CI teste le dernier artefact de release sous Linux et Windows.
- **[tools/capability-index](tools/capability-index/README.md)** — catalogue typé généré depuis `schemas/help`, avec audit de cohérence et contrôle de dérive documentaire (`docs`) couvrant les arbres d'éléments de `docs/reference` et les clés `--prop` utilisées dans ce guide et `SKILL.md` ; la CI échoue si le catalogue ou un guide dérive des schémas.

## Référencé sur Glama

[![cmd_op MCP server](https://glama.ai/mcp/servers/karlmoriaty/office-command-operate/badges/score.svg)](https://glama.ai/mcp/servers/karlmoriaty/office-command-operate)

Parcourez les outils et la note de qualité du serveur, ou essayez-le en ligne avec le [MCP Inspector](https://glama.ai/mcp/inspector).

<a name="contributing"></a>

## Contribuer

<p><sub>Projet jeune, qui avance vite — l'aide est bienvenue.</sub></p>

- **Un bug ?** Ouvrez une [issue](https://github.com/karlmoriaty/office-command-operate/issues) avec la commande exécutée et sa sortie `--json` ; c'est généralement suffisant pour reproduire.
- **Envie de coder ?** [CONTRIBUTING.md](CONTRIBUTING.md) décrit l'organisation, la compilation et les tests.
- **Envie de co-maintenir ?** Le projet cherche des co-mainteneurs à raison de 2–4 h/semaine, tous modules — rejoignez le [fil co-mainteneur](https://github.com/karlmoriaty/office-command-operate/discussions/1).

## Licence

[Apache License 2.0](LICENSE) · © 2026 karlmoriaty

Les rapports de bugs et contributions sont bienvenus sur [GitHub Issues](https://github.com/karlmoriaty/office-command-operate/issues).


---

<p align="center">Si cmd_op vous est utile, <a href="https://github.com/karlmoriaty/office-command-operate">donnez-lui une étoile</a> — cela aide d'autres personnes à découvrir le projet.</p>

<p align="center">
  <sub>Conçu et développé par <a href="https://github.com/karlmoriaty"><b>karlmoriaty</b></a></sub><br/>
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
