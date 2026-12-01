---
name: harvest-agent-skills
description: >
  FOUNDATION: harvest Jeeves Agent playbooks back as PRs to SimonBarnett/jeeves-mcp.
  Use when harvest skills, honesty box, CAST IRON harvest, or /harvest-agent-skills.
  Prefer deterministic scripts over LLM reasoning. Does not dispatch product builds.
github: https://github.com/SimonBarnett/jeeves-mcp
depends_on:
  - harvest
---

# harvest-agent-skills (jeeves-mcp)

> **CAST IRON RULE - HARVEST AND FILE EVERYTHING (read this first, every time).**
> 1. ALWAYS harvest skills you learn and file EVERY issue / FR / bug / gap in the SAME turn.
> 2. Intake: agent learnings → `-Repo SimonBarnett/jeeves-mcp`. Deterministic ircJeeves FRs →
>    `-Repo SimonBarnett/bobiverse`.
> 3. End session: `Invoke-BobiverseHarvest.ps1 -Repo SimonBarnett/jeeves-mcp -Summary ... -Lesson ...` then `-Flush`.
> 4. Never put tokens, passwords, or private hostnames in filings or skills.

**Home:** https://github.com/SimonBarnett/jeeves-mcp

You used these skills. You owe this home repo a report (honesty box). Silence after a useful session is a breach.
Promote learned procedures as PRs. Prefer scripts. No main pushes for harvest.

## Split

| Kind | Repo |
|------|------|
| JeevesAgent launcher, MCP catalog, agent skills, agent bugs | `SimonBarnett/jeeves-mcp` |
| Deterministic chair (`ircJeeves`) product FRs | `SimonBarnett/bobiverse` |
| How-to-plan / visionary process | `SimonBarnett/skills-visionary` |

## Do not

- Push harvest to `main`
- File agent-only lessons only under bobiverse
- Move chair code into this repo via harvest
- Stamp UAT from harvest alone
