---
name: harvest-agent-skills
description: >
  CAST IRON: /harvest files issues, feature requests, skills, and tools
  through Bob intake for SimonBarnett/jeeves-mcp in the same turn. When
  other agent MCPs are loaded, /harvest also runs each of their harvest
  skills. Use for harvest, honesty box, or /harvest-agent-skills. Prefer
  scripts. Does not dispatch product builds.
github: https://github.com/SimonBarnett/jeeves-mcp
depends_on: []
---

# harvest-agent-skills (jeeves-mcp)

> **CAST IRON — intake is mandatory.**
> Agents MUST send issues, skills, and tools to Bob intake for repo `SimonBarnett/jeeves-mcp`.
> Same turn. No private notes. No "later". Silence is a breach.
> Never put tokens, passwords, or private hostnames in the filing.

**Intake:** `POST https://bob.ntsa.uk/bob/v1/intake` (no secret).

```powershell
.\scripts\Report-BobiverseIntakeIssue.ps1 -Repo SimonBarnett/jeeves-mcp -Kind issue -Title "short title" -Body "what / where / evidence / fix"
.\scripts\Report-BobiverseIntakeIssue.ps1 -Repo SimonBarnett/jeeves-mcp -Kind fr -Title "short title" -Body "goal / deliverable / test"
.\scripts\Report-BobiverseIntakeIssue.ps1 -Repo SimonBarnett/jeeves-mcp -Kind skill -Title "skill: book name" -Body "trigger, steps, owner"
.\scripts\Report-BobiverseIntakeIssue.ps1 -Repo SimonBarnett/jeeves-mcp -Kind issue -Title "tool: name" -Body "what the tool does, where it lives, gap or fix"
```

## `/harvest` when several MCPs are loaded

`/harvest` runs this skill. When bob-mcp, plan-mcp, or priority-mcp is also loaded, run each of those harvest skills in the same turn. Each filing uses that MCP's own `-Repo`. Do not stop after the first intake. This skill still files only `SimonBarnett/jeeves-mcp`.

Then `.\scripts\Invoke-BobiverseHarvest.ps1 -Repo SimonBarnett/jeeves-mcp -Summary "..." -Lesson "..." -Flush`.

Allowed `-Kind` values are `issue`, `fr`, `skill`, and `harvest`. There is no `tool` kind. File tools as `-Kind issue` with a `tool:` title, or `-Kind skill` when the tool is a playbook.

| What | Kind | Repo |
|------|------|------|
| Issue, bug, gap | `issue` | `SimonBarnett/jeeves-mcp` |
| Feature request for this agent or its MCP | `fr` | `SimonBarnett/jeeves-mcp` |
| Skill book or lesson | `skill` | `SimonBarnett/jeeves-mcp` |
| Tool (MCP tool, script, missing command) | `issue` titled `tool: ...`, or `skill` if it is a playbook | `SimonBarnett/jeeves-mcp` |

A skill or tool that already has a pull request still needs the intake line in the same turn. The PR does not replace intake.

After adding or editing a book under `.grok/skills/`, run **`npm run sync-catalog`** in `apps/mcp-host` (or rely on `npm run build`, which runs it). Do not hand-edit only `data/dag.json` node lists; the sync script copies SKILL.md into `catalog/` and rebuilds `depends_on` edges for `get_skill`.

Deterministic `ircJeeves` chair code stays a product change on `SimonBarnett/bobiverse`. That does not excuse skipping jeeves-mcp intake for the agent issue, skill, or tool that found it.

## Do not

- File agent issues, skills, or tools only to bobiverse
- Skip intake because a PR is open
- Push harvest to `main`
- Stamp UAT from harvest alone

## Harvested lessons (intake)

<!-- harvest-tip:intake-in_ens_11896e2353e1 -->
- Late MRB on already-merged promote PR: verify on main worktree, gate exit 2 expected, board @ original head SHA
<!-- harvest-tip:intake-in_58778d4a6d1c4bb1 -->
- Before PASSing catalog DAG PRs, run sync locally and pin edge count plus gitjobs->harvest depends_on in pytest.
<!-- harvest-tip:intake-in_ens_c69996368aad -->
- Before merge gate, check gh pr view state OPEN; duplicate-close races need chair dequeue.
<!-- harvest-tip:intake-in_ens_b71d264fda52 -->
- Late MRB on merged PR: pytest mrb36+mrb41, npm test after npm install, sync-catalog edges=34; board on PR with DONE MRB line
<!-- harvest-tip:intake-in_ens_e7556f3542e7 -->
- After bob-mcp URL change, update LauncherFrCTests catalog assertion and doctor non-fatal tests together before merge.
<!-- harvest-tip:intake-in_ens_fdf28433e2da -->
- When changing DefaultBobUrl or bootstrap fatality, update LauncherFrCTests and functional-spec in the same PR as the product change.
<!-- harvest-tip:intake-in_2813c5560bb246c9 -->
- JeevesAgent monitor seat: no grok -p (one turn then exit). Keep stdout on the console. Install the v* release exe only after the SHA-256 sidecar matches, at C:\ai\bob\vendor\jeeves\JeevesAgent.exe. v1.0.1 is d9976c1.
<!-- harvest-tip:intake-in_55b09a0ccada4f69 -->
- Tray --root vendor\jeeves\jeeves-agent fatals when AGENTS.md is missing. An exe-only copy does that. Copy AGENTS.md into that folder in the same step as the exe (Install-JeevesAgentVendor.ps1). Covering PR #84.
<!-- harvest-tip:intake-in_ens_a3fe44673a79 -->
- When idle_seats is healthy_idle_empty_offerable, do not !assign even if auto_feed still counts raw offerable rows.
<!-- harvest-tip:intake-in_363eb5c2a17a47e3 -->
- Hostile workflow pins are FAIL until workflow file is pushable; verify gh pr files includes .github/workflows before trusting CI green
<!-- harvest-tip:intake-in_25d20c3d86174c85 -->
- When fleet GH_TOKEN lacks workflow scope, fold FR76 into test_fr5 subprocess with JEEVES_MCP_FR76_CHILD guard; owner still lands pytest tests/ in YAML when scope exists
<!-- harvest-tip:intake-in_0d73168b2caf456f -->
- Cloud MRB: verify main workflow pin vs handoff doc; PASS when docs+tests meet FR and CI green.
<!-- harvest-tip:intake-in_0f95fc77368b463a -->
- JeevesAgent must read the Jeeves row from GET /bob/v1/models on every start and pass --model and --reasoning-effort. Do not replace GROK_CONFIG with a skills-ignore object only, or the seat keeps the previous effort. The opening screen shows Jeeves Agent, the version, runtime .NET, and the start params. Each wait uses spinner frames | / - \. Refuse node.exe as the seat image. grok still forks node.exe for xai-grok-agent-host (jeeves-mcp#125). After copying the exe to vendor\jeeves, confirm the child argv contains --reasoning-effort. Covering PR #128.
<!-- harvest-tip:intake-in_7703212e37b94427 -->
- fr-digest parent seat jobs: check comments and child PRs before coding; DONE with PR that refs digest when bars already landed.
<!-- harvest-tip:intake-in_1474d82f113e4969 -->
- On a non-chair host, prefer live GET /bob/v1/report lastSeen over install-root digest.json before ircbob_ear EXIT 1. Chair intervention bridge is FR #14075 under #9627; outbox pos at EOF is not proof a seat is doing.
<!-- harvest-tip:intake-in_c708110adad34842 -->
- idle_seats must not !assign a row whose offered_to nick is already doing that job. Chair bridge is FR #14075. Unauthenticated GitHub 403 is EXIT 2, not NO_INSTALL.
<!-- harvest-tip:intake-in_8311cf033a22425e -->
- Do not !assign a row labeled fr-digest. Chair assign bridge stays FR #14087.
<!-- harvest-tip:intake-in_71e1e0bb5ea749a6 -->
- Hostile catalog MRB: run mrb36/37/41 pins plus sync edge count; duplicate DAG nodes from sync-catalog are a known nit not introduced solely by new skills.
<!-- harvest-tip:intake-in_ens_f021357c32e5 -->
- Do not !assign a row whose offered_to nick is doing that job (#14087), and do not !assign an fr-digest parent (#14095).
<!-- harvest-tip:intake-in_ens_af483bc0b7ab -->
- Do not !assign a row labeled hold, and do not !assign an fr-digest parent (#14095).
<!-- harvest-tip:intake-in_ens_818dda130e46 -->
- When idle_seats writes !assign for a row labeled fr-digest after #14095 is CLOSED COMPLETED, file a new regression FR. The hold-gate PR #14106 does not cover fr-digest. Do not add label hold to the digest parent. Idempotency idle-seats-fr-digest-14062-20261208 intake in_861bb0b8d46b424a.
<!-- harvest-tip:intake-in_ens_bfadacdade94 -->
- When GrokMcpCatalog hostnames change, pin AGENTS/README/functional-spec register line on the same tip (test_mrb154_hostile_standard_mcp_hosts.py).
<!-- harvest-tip:intake-in_ens_4aa9bec32142 -->
- When GrokMcpCatalog.Required(null) is empty, update EnsureAll hostile tests to pass explicit enabledIds.
<!-- harvest-tip:intake-in_ens_6d05ea631f8e -->
- Non-chair idle_seats may still shop-wire CLOSED ghost PID rows; prefer live /bob/v1/report Cursor nicks + flamingo ear shop-wire when walrus cmd-trace is mute; never assign plan-mcp without local checkout; never offer held fr-digest children.
<!-- harvest-tip:intake-in_6a6fcf1813d7473a -->
- Re-offered closed FR: verify origin/main and DONE with merged implement PR URL
<!-- harvest-tip:intake-in_85b747ae273f4284 -->
- When driving {machine}_console through the bob ear, send one PRIVMSG and wait for DONE. A second line while the shell is still emitting is rejected with busy: prior shell still emitting. Poll for out id= and DONE, not the first early DONE ack. Keep each body at or under 400 bytes.
<!-- harvest-lessons-eof -->
