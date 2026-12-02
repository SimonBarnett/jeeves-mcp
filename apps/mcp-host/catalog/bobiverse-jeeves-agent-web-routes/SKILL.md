---
name: bobiverse-jeeves-agent-web-routes
description: >
  Document and check the IIS front door on walrus (site irc-ntsa) rewrite rules
  to 127.0.0.1:7700 for report, digest, git, intake, jira, builds, hours, models
  and the /jeeves appliance; compare local, LAN and public hosts. Use for IIS
  webhook routes, 502/404 on bob.ntsa.uk, or /bobiverse-jeeves-agent-web-routes.
depends_on:
  - bobiverse-jeeves-agent-monitor
---
> Agent-book home: **SimonBarnett/jeeves-mcp**. Chair product FRs stay **SimonBarnett/bobiverse**.
> Intake: agent skills, launcher, MCP catalog, and agent bugs go to SimonBarnett/jeeves-mcp.
> Deterministic ircJeeves behaviour goes to SimonBarnett/bobiverse. No tokens or private hostnames.

# bobiverse-jeeves-agent-web-routes

> **CAST IRON RULE - HARVEST AND FILE EVERYTHING (read this first, every time).**
> 1. File every issue / FR / bug / gap you find in the SAME turn via the intake webhook (`https://bob.ntsa.uk/bob/v1/intake`):
>    `.\scripts\Report-BobiverseIntakeIssue.ps1 -Repo SimonBarnett/jeeves-mcp -Kind issue -Title "short title" -Body "what / where / evidence / fix"`
> 2. Before finishing, run `.\scripts\Invoke-BobiverseHarvest.ps1 -Summary "..." -Lesson "..."` then `-Flush`.
> 3. Never put a token, password, SASL/NickServ secret, oper credential, key or private hostname in a filing, a skill, IRC or a log.

IIS site `irc-ntsa` on walrus binds public hosts `bob.ntsa.uk` and `irc.ntsa.uk`
(and the IRC WebSocket front on port 7999). Rewrite rules target `http://127.0.0.1:7700`.
Source of truth for rule names: `jeeves/scripts/Install-BobWebhooks.ps1`.
IIS changes only via that script with a backup, and **only on Si's go**.
No webhook keys or secrets in checks. No public DNS changes from this skill.

## Route table

| Path | IIS rule | Backend | Expected |
|---|---|---|---|
| `/bob/v1/report` | BobReportWebhook | `127.0.0.1:7700/bob/v1/report` | 200 JSON |
| `/bob/v1/digest` | BobDigestWebhook | redirect to report | 301/200 |
| `/bob/v1/git` | BobGitWebhook | `.../bob/v1/git` | 200/4xx per auth |
| `/bob/v1/intake` | BobIntakeWebhook | `.../bob/v1/intake` | 200/4xx |
| `/bob/v1/jira` | BobJiraWebhook | `.../bob/v1/jira` | 200/4xx |
| `/bob/v1/builds` | BobBuildsWebhook | `.../bob/v1/builds` | 200 JSON array |
| `/bob/v1/hours` | BobHoursWebhook | `.../bob/v1/hours` | 200/4xx |
| `/bob/v1/models` | BobModelsWebhook | `.../bob/v1/models` | 200 (see #8766 if HTML 404) |
| `/jeeves` | BobJeevesAppliance | `.../jeeves` | 200 UI |
| `/bob/v1/gitcust` | BobGitcustWebhook | `.../bob/v1/gitcust` | 200 JSON catalog |
| `/gitlocal` | BobGitlocalWebhook | `.../gitlocal` (+ `/work`, `/notes`) | 200 JSON; 403 off allow-list |
| `/mcp` | BobMcpWebhook | `.../mcp` | 200 GET discover; POST JSON-RPC |
| `/health` | docs: local only | public | 404 is expected |
| IRC WebSocket :7999 | site WS rules | local WS backend | LAN use |

## Public probe (2026-12-02)

`https://bob.ntsa.uk/` homepage and webhook index returned 200.

| Path | Status |
|---|---|
| `GET /bob/v1/report` | 200 JSON |
| `GET /bob/v1/digest` | 301 to `/bob/v1/report` |
| `GET /bob/v1/jira` `/builds` `/models` `/gitcust` | 200 JSON |
| `GET /bob/v1/hours` | 400 `user_required` (`?user=` required) |
| `GET /bob/v1/git` and `GET /bob/v1/intake` | 405 (POST webhooks) |
| `GET /jeeves` and `/docs/webhooks/index.html` | 200 |
| `GET /health` | 404, documented as local-only |
| `GET /mcp` | 502. `GET /mcp/` 404 |
| `GET /gitlocal` and `/gitlocal/` | 404 |

Chair IIS fixes for `/mcp` and `/gitlocal` stay on `SimonBarnett/bobiverse` (`Install-BobWebhooks.ps1`, FR bobiverse #11806). The agent filing is jeeves-mcp #35.

## Off-chair public probe

From the jeeves-mcp product root (off walrus):

```powershell
.\scripts\Invoke-JeevesAgentBobWebProbe.ps1
```

- **Exit 0** — every route matches expectations (close jeeves-mcp #35 after walrus heal).
- **Exit 1** — any mismatch. Lines tagged `gap_rule=BobGitlocalWebhook` or `BobMcpWebhook_or_backend` are expected chair lag until walrus runs merged `Install-BobWebhooks.ps1`; other `FAIL` rows are real regressions.

Check three places: local `http://127.0.0.1:7700/...`, LAN via `irc.ntsa.uk`, public via `https://bob.ntsa.uk/...`.
Never print response bodies that may contain secrets; status + content-type + length are enough.

## Host choice (21 Nov / 24 Nov evidence)

- Prefer **`https://bob.ntsa.uk`** from off the LAN (public).
- `irc.ntsa.uk` may answer on the LAN and can time out from outside (observed 21 Nov ~19:25 GMT off-LAN timeout on report/builds). From flamingo (LAN) on 24 Nov both `bob.ntsa.uk` and `irc.ntsa.uk` `/bob/v1/report` returned 200.
- Document timeouts as DNS / port-forward / edge policy - file only if still reproducible off-LAN; do not change DNS here.

## Missing rule

Report the **exact** rule name (e.g. `BobModelsWebhook`, `BobBuildsWebhook`). Fix path: re-run
`Install-BobWebhooks.ps1` on walrus after backup, Si's go only. Never hand-edit live `web.config`
without the script + ROLLBACK.

## Stop rules

- No secrets in output. No Cloudflare/DNS edits for any jeeves host.
- Stop before any IIS mutate without Si's OK.

## Hard rules

- No secrets. Never print or open tokens, passwords, webhook keys, NSSM env values, `config\oper.cred`, `identity.json`, `_backup-nssm-env-*`, `inbound-transcript.log` or any passwords folder. Placeholders and paths only.
- Never edit the Jeeves ledger, `queue.json`, outbox or digest by hand.
- No `!assign`, no `!focus`, no fake `ACK` / `DONE` / `!bored` / `GIVEUP`, never `!build cancel`.
- Restarts of `ircJeeves`, seats or services only on Si's explicit OK. `ErgoWalrus` needs Si's OK every time. Never restart Jeeves while a build runs.
- One machine at a time, each with a backup and a ROLLBACK.