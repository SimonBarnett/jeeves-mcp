# Feature request: seat check inside JeevesAgent.exe

Target repo: `SimonBarnett/jeeves-mcp`. Chair fixes the agent opens later stay in `SimonBarnett/bobiverse`.

## Objective

When focused repos still have offerable work and a connected seat is idle, `JeevesAgent.exe` tells this session which seat is stalled. The agent offers that seat one eligible item, then lands a tested chair fix, merges it, and hotpatches `ircJeeves`.

## Success

| id | metric | target | how measured | fail-when |
|----|--------|--------|--------------|-----------|
| S1 | Cadence | `JeevesAgent.exe` runs the check every 3 minutes for the life of that process | Exe log / `SeatCheckLoop.DefaultPeriod` is 3 minutes; no external task | Check is a separate script or scheduled task, or it only runs inside the model |
| S2 | Offer filter | Count includes open PRs/FRs in focused repos and excludes held items and anything that Depends-on a held item | `SeatCheckTests.Held_parent_excludes_child_and_writes_nothing` and `Free_fr_and_idle_seat_emits_one_line` | Held or Depends-on-held work triggers a stall line |
| S3 | Idle + self-MRB | A line is emitted only for a connected idle seat that is not the originator of at least one counted item; format `#{Machine} {nick} is stalled` | Busy and self-origin fixtures | Busy seat, or a seat whose only work is its own, is reported stalled |
| S4 | Stdin | Non-empty message is written to the session stdin; empty result writes nothing; 15 min per-nick cooldown | `SeatCheckLoop` tests | Message goes to IRC, intake, or a file the agent does not read |
| S5 | Offer | For each stalled idle seat the agent offers one eligible item through the chair assign path | `AGENTS.md` stall command | Idle stalled seat gets no offer, or is offered its own item or a held item |
| S6 | Agent fix | The agent states a cause, then either files a non-defect finding or opens one bobiverse PR, merges it when green, and hotpatches ircJeeves only | `AGENTS.md` stall command | Agent opens its own IRC nick, or patches Ergo |

## Shape

App. The check is C# in `launcher/` (`SeatCheck`, `SeatCheckLoop`), started via `Program.StartSeatCheck` on the Grok session stdin. Not a standalone script.

## Gap

Launcher MVP (jeeves-mcp#3) is still open and held under digest #2. This change adds the seat-check function and the timer API the exe calls. It does not replace #3 and it does not spawn Grok by itself.

## Gates

```text
dotnet test launcher/SeatCheck.Tests
dotnet test launcher/Lifecycle.Tests
JeevesAgent.exe --self-test-lifecycle   # includes seat-check cadence + stdin write
```

`AgentLifecycle` composes the seat check with bored push and hang recovery (FR-H #9).
