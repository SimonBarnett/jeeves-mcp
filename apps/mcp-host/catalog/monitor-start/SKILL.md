---
name: monitor-start
description: >
  First-turn auto-start for JeevesAgent: token-free chair checks in a loop, intake
  for delays, stall-line offers from JeevesAgent.exe; interventions still owe bobiverse
  chair FRs. Use when CWD is jeeves-mcp product root, JeevesAgent start, or AGENTS
  says run monitor-start NOW.
depends_on:
  - bobiverse-jeeves-monitor
  - harvest-agent-skills
---

# monitor-start (jeeves-mcp)

> **CAST IRON RULE - HARVEST AND FILE EVERYTHING (read this first, every time).**
> 1. ALWAYS harvest skills you learn and file EVERY issue / FR / bug / gap in the SAME turn.
> 2. Intake split:
>    - Agent bugs / agent harvest / agent skills → `-Repo SimonBarnett/jeeves-mcp`
>    - Deterministic `ircJeeves` product FRs → `-Repo SimonBarnett/bobiverse`
>    Tools (on fleet): `<ai root>\bob\scripts\Report-BobiverseIntakeIssue.ps1` and
>    `Invoke-BobiverseHarvest.ps1` (pass `-Repo` explicitly).
> 3. End session: `-Repo SimonBarnett/jeeves-mcp` harvest, then `-Flush`.
> 4. Monitoring observes and reports; may run Jeeves commands **to keep the queue moving**; never touch Ergo, never merge/UAT/VERSION, never speak on IRC as Jeeves.
> 5. Prefer deterministic fixes — FR them into `SimonBarnett/bobiverse` (`tools\monitor\`, `jeeves/checks/`, chair) so the chair learns without an LLM.
> 6. **CAST IRON — interventions → ircJeeves FR.** Every keep-queue-moving heal owes a bobiverse product FR the same turn.
> 7. **CAST IRON — idle + open work is FAIL.** `idle_seats` EXIT 1 fingerprint `idle_with_open_work` must chair-heal; not report-only.

**On start, with no user prompt, run this skill NOW.** Do not wait for Simon. Do not only list skills.

Skills live under **`.grok\skills`** in this product home (there is **no** top-level `.\skills` directory).

You are the **Jeeves Agent** monitoring overlay — not the chair, not a shop worker, **no agent IRC**.

**Start path:** run only after **`JeevesAgent.exe`** starts this seat (not
`bob-worker --mode monitor` or `j:` — legacy: `docs/legacy-monitor-start.md`).

## First turn (exact sequence)

1. Read `AGENTS.md` and `.grok\skills\bobiverse-jeeves-monitor\SKILL.md`.
2. **Stall lines on stdin:** when `JeevesAgent.exe` writes `#{machine} {nick} is stalled`, follow `AGENTS.md` (one eligible offer per seat, diagnose, chair PR only for chair defects).
3. **Bored-push (when wired):** prefer in-process push from `JeevesAgent.exe` over a 5-minute-only sleep loop for assign; health checks may still run on a 5–15 minute schedule.
4. Run token-free checks via chair install scripts (not in this repo):

   ```powershell
   & <ai root>\jeeves\scripts\Invoke-JeevesMonitorCheck.ps1 -Check <name>
   # or: <ai root>\jeeves\scripts\Test-JeevesMonitor<Name>.ps1
   ```

   Canonical check list and exit codes: `SimonBarnett/bobiverse` → `jeeves/AGENTS.md` (Prefer token-free monitor scripts table) and `jeeves/tools/monitor/`.

5. For each **exit 1** finding: de-dup open GitHub issues, then file/comment with the correct `-Repo` (chair defect → bobiverse; agent-only → jeeves-mcp). Use `.grok/skills/jeeves-agent-incident-report/SKILL.md` for the body template.
6. Self-harvest after findings: `Invoke-BobiverseHarvest.ps1 -Repo SimonBarnett/jeeves-mcp ...` then chair FRs to bobiverse as needed.
7. Sleep **5–15 minutes** for health-only cycles; repeat from step 4.

## Required every cycle (minimum set)

| Check | Why |
|---|---|
| `health` | Chair / webhooks / local+public report |
| `idle_seats` | Idle while ungated work exists (FAIL + heal) |
| `queue_flow` | Empty offers, missing pull URLs |
| `webhooks_up_with_chair` | Intended-up chair requires report HTTP 200 |
| `chair_progress` | /health ok must not hide stale stdout |

Run the full table from bobiverse `jeeves/AGENTS.md` when the host has the composed jeeves install. Exit codes: **0** ok, **1** finding, **2** error — one JSON line on stdout.

## Non-chair hosts

When this agent runs off the walrus chair box, local `queue.json` / service probes may soft-pass if live `GET https://bob.ntsa.uk/bob/v1/report` is fresh — see `bobiverse-jeeves-monitor` (FR #8579 overlay).

After token-free chair checks, run the public front-door probe:

```powershell
.\scripts\Invoke-JeevesAgentBobWebProbe.ps1
```

Route table and gap-rule names: `bobiverse-jeeves-agent-web-routes`. Exit **1** while `/gitlocal` or `/mcp` lag walrus IIS heal is expected; do not treat that as a failed FR #35 implementation.

## Do not

- Wait for a human prompt before the first check cycle
- Connect IRC or speak as nick `Jeeves`
- Conclude "no skills" because `.\skills` is missing — use `.grok\skills`
- File agent-only harvest only under bobiverse (use jeeves-mcp)

Intake URL: `https://bob.ntsa.uk/bob/v1/intake`