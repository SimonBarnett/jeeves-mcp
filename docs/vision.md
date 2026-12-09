# Vision: jeeves-mcp (Jeeves Agent)

Skill: `visionary`. New-product intake for `SimonBarnett/jeeves-mcp`.

## Objective

Operators start a formal **Jeeves Agent** (`JeevesAgent.exe`) that replaces
`bob-worker --mode monitor` and the ad-hoc `j:` monitor launcher, with skills
and MCP from product homes, while deterministic `ircJeeves` stays the chair.

LOCKED

## Success

| id | metric | target | how measured | fail-when |
|----|--------|--------|--------------|-----------|
| S1 | Replaces monitor start | Documented start path is `JeevesAgent.exe` (vendor or release); `--mode monitor` / `j:` cmd are legacy | `README` + smoke start of `JeevesAgent.exe` exit 0 | Product still depends on `--mode monitor` as the supported path |
| S2 | Vendor + root | Exe resolves `AGENTS.md` + `.grok/skills` via `--root` / junction | Missing tree → clear FATAL in launcher log under `%LOCALAPPDATA%\JeevesAgent` | Silent fail / wrong CWD |
| S3 | Dual MCP | Session registers jeeves MCP and plan MCP (`plan-mcp.ntsa.uk`) | Launcher log / `grok mcp doctor` lists both | Plan skills missing; only one server |
| S4 | Intake split | Agent filings default `-Repo SimonBarnett/jeeves-mcp`; chair FRs `-Repo SimonBarnett/bobiverse` | `AGENTS.md` text + intake smoke | Wrong repo for either class |
| S5 | Read-only ops MCP | `jeeves-mcp.ntsa.uk` exposes catalog + read tools; no unauthenticated mutate | Live tool list + HTTP probe | Public mutate; or no read tools in Phase 0 |
| S6 | Release asset | GitHub Release ships `JeevesAgent.exe` + sha256; Bob can stage `vendor\jeeves\` | Release HEAD + sha256 verify | Missing/wrong asset name |
| S7 | Role preserved | Monitoring overlay: token-free checks first; interventions still produce bobiverse chair FRs | `AGENTS.md` + `monitor-start` skill | Agent becomes chair; stops filing chair FRs |
| S8 | No agent IRC | Product does not connect an agent nick or speak as `Jeeves` on IRC | Code + docs review | Agent IRC client |
| S9 | NEW session | Every start creates a new grok session | Launcher argv includes new `--session-id` | Default resume like old `j:` cmd |

LOCKED

## Shape

Primary: app

Hybrid note: the product is the Windows console launcher + skill/MCP home.
Public `jeeves-mcp.ntsa.uk` MCP/docs and Bob `vendor\jeeves\` staging are delivery.

LOCKED

## Stack

Default: C# console launcher (`JeevesAgent.exe`, PriorityAgent twin), public
GitHub `SimonBarnett/jeeves-mcp`, HTTP MCP on `jeeves-mcp.ntsa.uk` (catalog +
read-only chair/ops), plan skills from `plan-mcp.ntsa.uk`, Bob intake
`POST https://bob.ntsa.uk/bob/v1/intake`, Grok NEW session each start.

Why: Matches Plan/Priority vendor pattern; separates agent honesty-box from
deterministic `ircJeeves` in bobiverse; reuses plan MCP instead of copying
visionary skills.

Why-not: TipForm as primary start UX; keeping `bob-worker --mode monitor` as
the product; agent IRC nick; moving chair code into this repo; inventing a
second plan skill tree.

LOCKED

## Architecture

Who talks to what. Phase 0 only.

```
Operator / Start Menu / shortcut / vendor path
    -> C:\ai\bob\vendor\jeeves\JeevesAgent.exe
         |-- ff-only SimonBarnett/jeeves-mcp (main + clean)
         |-- resolve --root / junction -> AGENTS.md + .grok/skills
         |-- register MCP: jeeves-mcp.ntsa.uk  (catalog + read ops)
         |-- register MCP: plan-mcp.ntsa.uk    (plan / visionary skills)
         |-- window icon: jeeves-butler.ico
         |-- start: grok --cwd <root> --session-id <new> --trust ...
         +-- logs: %LOCALAPPDATA%\JeevesAgent\

REPLACES: bob-worker --mode monitor ; j: Start-Jeeves-Monitor.cmd

JeevesAgent (LLM overlay, no IRC)
    |-- token-free Test-JeevesMonitor* checks
    |-- intake agent issues/harvest -> SimonBarnett/jeeves-mcp
    +-- intake chair FRs -> SimonBarnett/bobiverse

jeeves-mcp.ntsa.uk /mcp -> catalog + get_skill + read ops
plan-mcp.ntsa.uk   /mcp -> plan/visionary skills (consumed)
ircJeeves (bobiverse) --- unchanged deterministic chair
```

Trust: no secrets in MCP responses; no Ergo/BobIrcd edits; no agent IRC;
chair host from config only.

LOCKED

## Screens

Console app wireframes (start states). No generated PNGs.

| id | file | state |
|----|------|-------|
| M1 | docs/mocks/home.html | primary — JeevesAgent started, dual MCP ok, butler branded |
| M2 | docs/mocks/empty.html | empty — missing root / vendor tree |
| M3 | docs/mocks/error.html | error — plan-mcp or jeeves-mcp MCP register failed |

## LOCKED

- Repo name `SimonBarnett/jeeves-mcp`
- Replaces `bob-worker --mode monitor` and `j:` launcher (not TipForm-primary)
- Vendor path `vendor\jeeves\JeevesAgent.exe` + butler icon + junction skill tree
- Both MCPs: `jeeves-mcp.ntsa.uk` and `plan-mcp.ntsa.uk`
- Phase 0 ops on jeeves-mcp.ntsa.uk are read-only
- Intake split: agent → jeeves-mcp; chair FRs → bobiverse
- No agent IRC

## UNKNOWN

- Exact Amplify vs IIS host layout for `jeeves-mcp.ntsa.uk` (match mcp.ntsa.uk pattern unless ops picks otherwise); legacy `jeeves.ntsa.uk` / `plan.ntsa.uk` may redirect to the `-mcp` names
- Whether Bob Pack stages the exe in the same release train as Plan/Priority (bobiverse FR-T1)
