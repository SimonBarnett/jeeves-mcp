---
name: bobiverse-jeeves-agent-git-triage
description: >
  Triage open GitHub issues for the Jeeves fleet: bucket receipts versus
  real work, roll duplicate silent-reap tickets into the oldest keeper with
  the command lines that differ, and close an ops ticket only after a live
  check. Use for open-issue triage, reap: silent, or
  /bobiverse-jeeves-agent-git-triage.
github: https://github.com/SimonBarnett/jeeves-mcp
depends_on:
  - harvest-agent-skills
  - bobiverse-jeeves-agent-fr-filing
---

# bobiverse-jeeves-agent-git-triage

> Agent-book home: **SimonBarnett/jeeves-mcp**. Chair product changes stay **SimonBarnett/bobiverse**.

This is the GitHub issue list, not the chair queue. Chair rows stay in `bobiverse-jeeves-agent-queue-triage`.

## Bucket the open list

`gh issue list --repo <owner/repo> --state open --limit 200 --json number,title`. A title search misses newer rows. Bucket by title:

| Bucket | Action |
|---|---|
| `reap: silent` | One receipt class (FR #10487). Do not offer. Roll up, then close the rest. |
| `seat GIVEUP` | Ear-wire receipts. Product auto-close is FR #11880. Do not implement each one. |
| `MRB PASS-nits` | Docs nits. Close when the receipt is recorded. |
| `Digest:` with `hold` and `fr-digest` | Leave children parked. |
| `feature-request` | Offer only if it is not a child of a held digest. |
| Ops (rate limit, install lag, "commit not on main") | Act, then close only when a live check agrees. |

## Roll up `reap: silent`

Keep the oldest open `reap: silent` issue. Comment there. Close every other open `reap: silent` as a duplicate of that keeper.

The shared body is the FR #10487 watchdog template and an empty log tail. Evidence that differs is the `cmdline:` line, plus machine, pid, and time. Group identical command lines. A pile of `Start-Bob.ps1` rows is one group: one shared cmdline and a table of machine, pid, and time. Agent-host `ps-script-*.ps1` rows are one group too. A different `-File` target, a different exe, or a bare `powershell.exe` with no `-File` is its own group and must be quoted on the keeper.

Do not open a new issue per pid.

## Close an ops ticket only after the check

- "Merge commit is not on main": close when `git merge-base --is-ancestor <sha> origin/main` exits 0.
- GitHub `core.remaining=0`: leave the ticket open until `gh api rate_limit` shows the bucket recovered. `digest_ci_gate` and `tip_merge_gate` reporting `state unknown` with `auth=none` or HTTP 403 are this bucket, not open children.
- Install lag: read `behind_n` again. Do not fast-forward a live product tree when `git fetch` cannot write `.git/FETCH_HEAD` or the service process is running. Leave the ticket open.
- A monitor check that exits 1 with empty stdout, or hangs, stays open even if the service is Running.

## Stop

- Do not offer `reap: silent` or `seat GIVEUP` receipts as implement work.
- Do not close an ops ticket because the title sounds transient.
- Never put a token, password, or private hostname in the rollup comment.
