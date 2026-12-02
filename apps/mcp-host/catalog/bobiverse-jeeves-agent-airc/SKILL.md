---
name: bobiverse-jeeves-agent-airc
description: >
  Remote-control a fleet box through its airc console via the bob ear.
  Use for STATUS, VERSION, or a shell query to {machine}_console,
  or /bobiverse-jeeves-agent-airc.
depends_on:
  - harvest-agent-skills
---

> Agent-book home: **SimonBarnett/jeeves-mcp**. Airc product FRs stay **SimonBarnett/bobiverse**.
> Never put a token, password, SASL secret, key, or password-file contents in a filing, skill, IRC line, or log.

# bobiverse-jeeves-agent-airc

The live console is `airc-service-net.exe` (nick `{machine}_console`). Drive it with the bob ear. Do not speak as nick `Jeeves`. Do not touch Ergo or BobIrcd.

## Ear command

`ircBob` must be Running. Paths on a fleet box:

```powershell
& '<ai root>\bob\scripts\Invoke-AircRemote.ps1' `
  -MachineId <machine> `
  -Action Command `
  -Text '<body>' `
  -Outbox '<ai root>\bob\home\outbox.txt' `
  -ReplyFile '<ai root>\bob\home\airc-replies.jsonl' `
  -TimeoutSec 40
```

`<machine>` is the lowercase sanitized hostname. The script prefixes `id=<8 hex> ` and waits for `DONE id=<that> exit=N`. Read `ExitCode`, `StdOut`, and `StdErr`. A missing DONE is a timeout, not success.

The ear never splits an over-long console PRIVMSG (FR #5539). Keep the body short. A dropped send comes back as `code=too_long`.

## What the live .NET host runs

Proven on airc 3.0.2512 (PR #11803, issue #11799):

| Body | Where it runs | Result |
|------|----------------|--------|
| `STATUS` | console nick | service + VERSION lines, then `DONE exit=0` |
| `VERSION` | console nick | install `VERSION`, then `DONE exit=0` |
| PowerShell text | PRIVMSG **to** `{machine}_console` | `powershell.exe -EncodedCommand`, then `out`/`err` lines and `DONE exit=N` |
| `cmd: <line>` | same query | `cmd.exe /d /s /c`, same reply shape |
| `Write-Output ping` | console nick or the shop | allowlisted smoke; no process; stdout `ping` |
| any other shop text | `#<machine>` | `code=usage shell` exit 2. The shop is not a shell. |

Auth: a `bob-*` ear that is op or half-op on the shop. Anyone else gets `auth-deny`.

Caps on the .NET shell: 20 seconds, 12 lines, 300 characters per line. Extra output is `code=truncated`. The shell blocks the console IRC read loop until it finishes. Do not send a second command until `DONE` returns.

`UPDATE`, `JOB`, `PUT`, `GET`, and `psb64:` are documented on the Python console. They are not the proven path on `airc-service-net`. If a probe returns `code=usage`, file a bobiverse issue. Do not retry the same shape.

## Install rules when you must touch the service

- Stop with `<ai root>\airc\scripts\Invoke-AircServiceControl.ps1 -Action stop` before `msiexec`. Do not use `Stop-Service` / `Restart-Service` / `Start-Service` on `Airc`.
- Quiet install: copy the MSI into `<ai root>\airc` first. `INSTALLDIR` is the directory that contains the MSI. Exit 0 or 3010 is success.
- The SCM hides `Airc` (access denied from an admin `sc query`). A failed MSI can leave a bad ImagePath. Do not invent a new ImagePath. The working shape keeps `--update` off when `airc.json` says `update=off`, and includes `--log-file`.
- Preserve fleet profile, `self_update=false`, and `ConsoleHome`. After an install that flips `update` to `on`, set it back to `off` without printing secrets.
- Do not print `console.password` or `ergo.password`.

## Filing

| Finding | Repo |
|---------|------|
| Console, MSI, ear, or shell bug | `SimonBarnett/bobiverse` |
| This playbook wrong or incomplete | `SimonBarnett/jeeves-mcp` |
