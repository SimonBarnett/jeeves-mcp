# jeeves-mcp (Jeeves Agent)

Monitoring agent home for the Bobiverse Jeeves chair.

**Supported start path:** `JeevesAgent.exe` (vendored on fleet boxes as
`C:\ai\bob\vendor\jeeves\JeevesAgent.exe`).

**Replaces:** `bob-worker --mode monitor` and the ad-hoc `j:` /
`Start-Jeeves-Monitor` launcher.

**MCP:** `https://jeeves.ntsa.uk` (skill DAG + read-only chair/ops) and
`https://plan.ntsa.uk` (plan / visionary skills). Both are required at
launcher start.

**Intake**

| Kind | Repo |
|------|------|
| Agent bugs, harvest, agent skills | `SimonBarnett/jeeves-mcp` (this repo) |
| Deterministic `ircJeeves` product FRs | `SimonBarnett/bobiverse` |

**Not in this product:** agent IRC (listening/speaking as nick `Jeeves`).
The deterministic chair owns IRC.

See `docs/vision.md` and `docs/functional-spec.md`.
