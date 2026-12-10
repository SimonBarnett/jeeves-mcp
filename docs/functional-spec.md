# Functional spec: jeeves-mcp (Jeeves Agent)

Pulled from LOCKED vision `docs/vision.md` (2026-11-24).

## Product

Windows console app **`JeevesAgent.exe`** — monitoring agent launcher for the
Bobiverse Jeeves chair. Public skill/MCP home: **`SimonBarnett/jeeves-mcp`**.
Public MCP host: **`https://jeeves-mcp.ntsa.uk`**. Plan skills loaded from
**`https://plan-mcp.ntsa.uk`**.

## Replaces

- `bob-worker --mode monitor`
- Ad-hoc `j:` / `Start-Jeeves-Monitor.cmd` launcher

**Supported start:** `JeevesAgent.exe` only (vendor or release). Legacy paths:
`docs/legacy-monitor-start.md`.

TipForm is not the product start definition.

## Does

1. Fast-forward `SimonBarnett/jeeves-mcp` when on `main` and clean.
2. Resolve skill root (`--root` / junction beside vendor exe).
3. Register MCP servers: `jeeves-mcp.ntsa.uk`, `plan-mcp.ntsa.uk`, and `bob-mcp.ntsa.uk` (all required; log and continue if a doctor handshake is not ready).
4. Set console/window butler icon (`jeeves-butler.ico`).
5. Start Grok with a **new** session id every launch.
6. **FR-H:** `AgentLifecycle` 1s tail of inbound-transcript pushes
   READY/DONE/!bored to session stdin (hermetic `--self-test-lifecycle`).
   Live `LaunchWithLifecycle` (PR #181) starts grok in the same console and
   waits for exit without composing `AgentLifecycle` yet. One mutex per process;
   hang recycle when lifecycle runs (no AgentIrc).
7. Prefer token-free monitor checks; file agent issues to `jeeves-mcp`;
   file deterministic chair FRs to `bobiverse`.

## Does not

- Speak or listen on IRC as nick `Jeeves` (or any agent nick).
- Replace deterministic `ircJeeves`.
- Mutate chair state via public MCP in Phase 0 (read-only ops only).
- Print or commit secrets.
- Default-resume a previous grok session.

## Phase 0 MCP (jeeves-mcp.ntsa.uk)

- `list_catalog` / `get_skill` (skill DAG)
- Read ops: health, queue snapshot, digest, idle seats
- No unauthenticated mutate tools

## Intake

| Kind | Repo |
|------|------|
| Agent bugs, agent harvest, agent skills | `SimonBarnett/jeeves-mcp` |
| Deterministic ircJeeves product FRs | `SimonBarnett/bobiverse` |

## Vendor layout (fleet Bob box)

```
C:\ai\bob\vendor\jeeves\JeevesAgent.exe
C:\ai\bob\vendor\jeeves\JeevesAgent.exe.sha256
C:\ai\bob\vendor\jeeves\jeeves-butler.ico
C:\ai\bob\vendor\jeeves\jeeves-agent\   (junction → clone)
```
