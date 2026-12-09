# plugins

Plugin surface for cmd_op. Two documents and one executable sample:

- [plugin-protocol.md](plugin-protocol.md) — normative protocol spec (kinds, discovery, manifest, wire contracts, error codes).
- [../docs/plugins/authoring.md](../docs/plugins/authoring.md) — practical authoring guide: choosing a kind, manifest fields, lint, debugging.
- [examples/exporter-epub](examples/exporter-epub) — a copyable .NET exporter plugin (`.docx` → EPUB 3) that passes `cmd_op plugins lint`.

Quick loop:

```sh
dotnet build plugins/examples/exporter-epub/plugin.csproj -c Release
cmd_op plugins lint plugins/examples/exporter-epub/bin/Release/net10.0/plugin.exe \
  --fixture examples/word/document-formatting.docx --json
```

See [../docs/commands/plugins.md](../docs/commands/plugins.md) for the CLI surface.
