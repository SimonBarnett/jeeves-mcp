---
name: jeeves-agent-incident-report
description: >
  Turn a monitor finding into one de-duplicated intake issue with a fixed body template.
  Routes chair defects to SimonBarnett/bobiverse and agent issues to SimonBarnett/jeeves-mcp.
depends_on:
  - bobiverse-jeeves-monitor
---

# jeeves-agent-incident-report

> **CAST IRON:** File every finding the same turn. Never put secrets in a filing.

## Pick the repo first

| Finding class | `-Repo` |
|---|---|
| Chair bug, webhook, queue, offer/dispatch, `ircJeeves` | `SimonBarnett/bobiverse` |
| JeevesAgent launcher, MCP catalog, agent skill bug, agent harvest | `SimonBarnett/jeeves-mcp` |
| Uncertain | Default agent symptom → jeeves-mcp; deterministic chair behaviour → bobiverse |

```powershell
<ai root>\bob\scripts\Report-BobiverseIntakeIssue.ps1 `
  -Repo <owner/name> -Kind issue|fr `
  -Title "short title" -Body "what / where / evidence / fix"
```

Intake: `POST https://bob.ntsa.uk/bob/v1/intake`

## De-duplication (before filing)

```powershell
gh search issues --repo SimonBarnett/bobiverse --state open "<fingerprint>"
gh search issues --repo SimonBarnett/jeeves-mcp --state open "<fingerprint>"
```

On match: comment with new evidence only. No twin.

## Body template (every section required)

1. **What** — one-line class
2. **Where** — machine / route / seat (public hosts only)
3. **Evidence** — redacted command output; Europe/London times
4. **Suspected cause**
5. **Related FR numbers**
6. **Suggested fix** — no secrets

Redact tokens, passwords, `identity.json`, oper creds, PATs.

## After filing

Agent session harvest: `Invoke-BobiverseHarvest.ps1 -Repo SimonBarnett/jeeves-mcp -Summary ... -Lesson ...` then `-Flush`. Chair learnings still promote to bobiverse FRs separately.