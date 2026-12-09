# cmd_op plugins

> Generated from `cmd_op help plugins` (v1.5.0). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Manage and inspect installed plugins

Usage:
  cmd_op plugins [command] [options]

Options:
  -?, -h, --help  Show help and usage information

Commands:
  list         List plugins discoverable in the standard search paths
  info <name>  Show the full manifest for a single plugin
  lint <name>  Lint a plugin against its declared contract. dump-reader: runs `plugin dump <fixture>`, parses the BatchItem stream, and verifies every --prop key on add/set commands is declared in the target-format schemas/help/<target>/*.json. exporter: runs `plugin export <fixture> --out <tmp>` and verifies the artifact (EPUB OCF container rules; PDF header/EOF). Exits 1 on any violation.
```

## Linting an exporter

`plugins lint` treats the produced artifact as the contract:

- `dump-reader` — `plugin dump <fixture>` must emit valid JSONL; every `add`/`set` prop key is checked against `schemas/help/<target>/*.json`.
- `exporter` — `plugin export <fixture> --out <tmp>` must succeed and write a structurally valid artifact. `.epub`: OCF container rules (stored `mimetype` as the first entry, `META-INF/container.xml`, parseable OPF, non-empty manifest with resolvable hrefs, spine idrefs resolve, a nav document, at least one XHTML content document, declared package version). `.pdf`: `%PDF-` header and `%%EOF` trailer.

`--fixture` is required (or set `CMD_OP_LINT_FIXTURE`); there is no bundled default. Exit code is 1 on any violation, 0 only when every check passes.

A worked example — a .NET EPUB exporter with a manifest, an end-to-end export, and a lint run — lives in [plugins/examples/exporter-epub](../../plugins/examples/exporter-epub). The authoring guide (kind selection, discovery paths, manifest fields, error codes, debugging) is [docs/plugins/authoring.md](../plugins/authoring.md); the normative spec is [plugins/plugin-protocol.md](../../plugins/plugin-protocol.md).
