# cmd_op batch

> Generated from `cmd_op help batch` (v1.3.4). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  Execute multiple commands from a JSON array in a single pass. Standalone, this is one open/save cycle; through a live resident the items apply in memory and the disk write is deferred to save/close/idle-autosave — adaptive 2-10s after going idle, or before the batch returns under CMD_OP_RESIDENT_FLUSH=each (cmd_op's own reads still see the changes immediately).
  
  Each array item is an OBJECT whose "command" is the bare verb (add/set/remove/move/swap/get/query/...); the verb's arguments are SIBLING fields, not a CLI string inside "command". Common fields: "parent" (add target), "path" (set/remove/get target), "selector" (query filter; "path" is accepted as an alias), "type" (element type for add), "props" (a key->value map of --prop values), "to"/"after"/"before" (move), "path2" (swap's second path).
  
  A query item also takes its own output options as fields: "compact" (true = one line per element, the same format as `query --compact`) and "fields" (extra k=v columns, only with compact). A read item does not read "props" — putting an option there warns and the option is ignored.
  
  Pass the array via --commands, or as the same JSON on stdin / --input <file>. Example:
  [
    {"command":"add","parent":"/slide[1]","type":"shape","props":{"text":"Hi","x":"1cm","y":"2cm"}},
    {"command":"set","path":"/slide[1]/shape[1]","props":{"bold":"true"}},
    {"command":"remove","path":"/slide[2]/shape[3]"}
  ]
  
  Text values follow the same rules as --prop on a single command: \n starts a new paragraph, \v is a line break within one. A .docx dump taken before that split encoded line breaks as \n; replay one by putting {"command":"meta","dumpVersion":1} first and its \n are read as line breaks again.
  
  Clean-slate replay (dump->batch into a fresh target): `create` refuses to overwrite an existing file (exit 1, code file_exists) and refuses one a live resident still holds (exit 1, code file_locked). A script that ignores create's exit code then replays onto the PREVIOUS run's document, so add style / add bookmark items fail with 'already exists'. Reliable idiom: close -> rm -> create -> batch -> close. rm BEFORE create matters: with the on-disk file gone, create auto-closes a resident still pinning that path; the leading close just covers the handle-release window. (`create --force` overwrites an existing file but does NOT release a resident lock — close first when a resident is up.)

Usage:
  cmd_op batch <file> [options]

Arguments:
  <file>  Office document path

Options:
  --input <input>        JSON file containing batch commands. If omitted, reads from stdin
  --commands <commands>  Inline JSON array of batch commands (alternative to --input or stdin)
  --force                Deprecated alias for the default continue-on-error mode (kept for compatibility)
  --stop-on-error        Abort the batch as soon as any command fails (with --best-effort: earlier items stay applied; default atomic mode: nothing is applied either way)
  --best-effort          Apply the items that succeed even when others fail (pre-atomic legacy semantics). Default: any failure rolls back the whole batch
  --json                 Output as JSON (AI-friendly)
  -?, -h, --help         Show help and usage information

```
