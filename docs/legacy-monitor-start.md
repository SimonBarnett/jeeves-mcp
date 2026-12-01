# Legacy monitor start paths (redirect to JeevesAgent)

Phase 0 product start is **`JeevesAgent.exe`**, not the old Bob worker monitor seat
or the ad-hoc `j:` launcher.

## Supported start

| Path | Role |
|------|------|
| `C:\ai\bob\vendor\jeeves\JeevesAgent.exe` | Fleet vendor drop (Bob pack / Sync) |
| GitHub Release `JeevesAgent.exe` | Standalone install beside a `jeeves-agent` junction |
| `JeevesAgent.exe --smoke` / `--dry-run` | Validate root + MCP without starting Grok |

See `README.md`, `docs/functional-spec.md`, and `docs/vision.md` (success S1).

## Legacy (do not use for new installs)

These paths remain on some boxes for transition only. They are **not** the product
definition and must not appear in new runbooks as the primary start.

| Legacy path | What it was |
|-------------|-------------|
| `bob-worker --mode monitor` | Grok monitor seat with `work-root=jeeves`, no JeevesAgent lifecycle (deprecated; see SimonBarnett/bobiverse#9691) |
| `bob-worker --mode jeeves` | Alias toward monitor/jeeves seat (still not `JeevesAgent.exe`) |
| `j:` / `Start-Jeeves-Monitor.cmd` / `Start-JeevesMonitor.ps1` | Ad-hoc launcher under `<ai root>\jeeves` |
| TipForm **Agents → Jeeves** | Convenience; underlying exe must be `JeevesAgent.exe` once FR packaging is on tip |

If an operator still starts monitor via legacy paths, redirect them to
`JeevesAgent.exe` and file a **jeeves-mcp** intake only when the launcher itself
is broken (not chair queue bugs — those stay on `SimonBarnett/bobiverse`).

## Monitor playbooks in this repo

Skills under `.grok/skills/` (`monitor-start`, `bobiverse-jeeves-monitor`) assume
**JeevesAgent** is the process that started the agent. Token-free chair checks
still run from `<ai root>\jeeves\scripts\Test-JeevesMonitor*.ps1` on the walrus
install; the agent home and skills live in **`SimonBarnett/jeeves-mcp`**.