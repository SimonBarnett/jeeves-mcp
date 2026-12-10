# jeeves-mcp (Jeeves Agent)

Monitoring agent home for the Bobiverse Jeeves chair.

**Supported start path:** `JeevesAgent.exe` (vendored on fleet boxes as
`C:\ai\bob\vendor\jeeves\JeevesAgent.exe`).

**FR-B launcher flags:** `--root` / `JEEVES_AGENT_ROOT`, `jeeves-agent` junction
beside the exe, `--smoke` / `--dry-run`, logs under
`%LOCALAPPDATA%\JeevesAgent\logs\`. Every start uses a **new** grok `--session-id`
(no resume). Release `JeevesAgent.exe` embeds `launcher/jeeves-butler.ico`
(`ApplicationIcon`) for tray/vendor consumers; optional `jeeves-butler.ico`
beside the exe still sets the console window icon.

**FR-H lifecycle:** `AgentLifecycle` tails `inbound-transcript.log` at 1s for
`worker ready` / `DONE` / `!bored` and writes `PUSH …` wakes to session stdin.
Hermetic gate: `JeevesAgent.exe --self-test-lifecycle` (does not start a live
grok child). **Live start (PR #181):** `LaunchWithLifecycle` runs the grok child
in the **same console** and waits for exit; it does not yet compose
`AgentLifecycle` on that path. Each process holds
`Global\JeevesAgent-Monitor-<pid>`; the same mutex name still refuses a second
acquire.

**Replaces (legacy):** `bob-worker --mode monitor` and the ad-hoc `j:` /
`Start-Jeeves-Monitor` launcher — see `docs/legacy-monitor-start.md`.

**MCP:** `https://jeeves-mcp.ntsa.uk` (skill DAG + read-only chair/ops),
`https://plan-mcp.ntsa.uk` (plan / visionary skills), and `https://bob-mcp.ntsa.uk`
(bob skills). All three are registered and doctored at launcher start (FR-C).
Host app: `apps/mcp-host` (see `docs/mcp-tools.md`).

**Intake**

| Kind | Repo |
|------|------|
| Agent bugs, harvest, agent skills | `SimonBarnett/jeeves-mcp` (this repo) |
| Deterministic `ircJeeves` product FRs | `SimonBarnett/bobiverse` |
| Airc console / MSI / shell bugs | `SimonBarnett/bobiverse` (playbook: `.grok/skills/bobiverse-jeeves-agent-airc`) |

**Not in this product:** agent IRC (listening/speaking as nick `Jeeves`).
The deterministic chair owns IRC.

See `docs/vision.md` and `docs/functional-spec.md`.
