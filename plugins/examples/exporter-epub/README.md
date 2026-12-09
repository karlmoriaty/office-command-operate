# exporter-epub — reference exporter plugin

A minimal, dependency-free .NET console app that converts a `.docx` to an
**EPUB 3** book. It exists to be copied: it implements the whole `exporter`
contract from [plugins/plugin-protocol.md](../../plugin-protocol.md) (§2.2,
§5.2) in ~300 lines, with no third-party packages.

What it does:

- `plugin --info` prints the manifest (protocol v1, kind `exporter`,
  extension `.epub`).
- `plugin export <source.docx> --out <target.epub>` reads `word/document.xml`,
  maps `Title`/`Heading1..6` styles to `h1..h6`, splits chapters at `h1`,
  flattens tables to one paragraph per row, and writes an OCF-compliant EPUB:
  stored `mimetype` first, `META-INF/container.xml`, `OEBPS/content.opf`,
  `OEBPS/nav.xhtml`, one XHTML file per chapter, a small stylesheet.

Not covered (deliberately): images, footnotes, lists as `<ol>/<ul>`, page
breaks, real `<table>` markup. Extend from here.

## Build

```sh
dotnet build plugins/examples/exporter-epub/plugin.csproj -c Release
```

The output is `bin/Release/net10.0/plugin.exe`. The assembly is named
`plugin` on purpose: plugin discovery looks for exactly `plugin.exe` (or
`plugin`) inside the per-kind/per-extension directory.

## Try the closed loop

1. Lint the artifact against the exporter contract:

   ```sh
   cmd_op plugins lint plugins/examples/exporter-epub/bin/Release/net10.0/plugin.exe \
     --fixture examples/word/document-formatting.docx --json
   ```

   `plugins lint` runs your `export` on the fixture, then validates the EPUB
   container: mimetype first + stored, container.xml/OPF parse, metadata,
   manifest hrefs resolve, spine idrefs resolve, nav document, XHTML content.
   Exit code 1 if any check fails.

2. Export through the CLI:

   ```sh
   CMD_OP_PLUGIN_EXPORTER_EPUB=$PWD/plugins/examples/exporter-epub/bin/Release/net10.0/plugin.exe \
     cmd_op view examples/word/document-formatting.docx epub --out book.epub
   ```

   The `view <file> epub` mode routes through the same `ExporterInvoker` as
   `view <file> pdf`, so no CLI changes are needed to add a target format.

3. Install it permanently (Windows):

   ```sh
   mkdir -p "$USERPROFILE/.cmd_op/plugins/exporter/epub"
   cp -r plugins/examples/exporter-epub/bin/Release/net10.0/* "$USERPROFILE/.cmd_op/plugins/exporter/epub/"
   cmd_op plugins list
   ```

## Layout

- `plugin.csproj` — `AssemblyName=plugin`, `net10.0`, no package references.
- `Program.cs` — `--info` manifest, argument parsing, docx reader, EPUB writer.

See [docs/plugins/authoring.md](../../../docs/plugins/authoring.md) for the
full authoring guide (discovery paths, manifest fields, error codes, debugging).
