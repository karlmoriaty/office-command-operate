# cmd_op plugins

> Generated from `cmd_op help plugins` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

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
  lint <name>  Lint a dump-reader plugin against the main schema. Runs `plugin dump <fixture>`, parses the BatchItem stream, and verifies every --prop key on add commands is declared in the plugin's target-format schemas/help/<target>/*.json. Exits 1 if any unknown prop is found.

```
