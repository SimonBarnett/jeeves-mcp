---
name: bobiverse-jeeves-agent-service-password
description: >
  Set the Windows logon password for ircJeeves, ircBob, or Airc when the service
  must run as the fleet user instead of LocalSystem. Use when the service fails
  logon, ObjectName has no password, or /bobiverse-jeeves-agent-service-password.
depends_on:
  - bobiverse-jeeves-agent-install
---

> Agent-book home: **SimonBarnett/jeeves-mcp**. Chair product FRs stay **SimonBarnett/bobiverse**.
> Never put a password, token, or private hostname in a skill, filing, IRC line, or log.

# Set the service logon password

LocalSystem has no password. `ircJeeves`, `ircBob`, and `Airc` stay on LocalSystem until a password is supplied for the fleet Windows user (`Resolve-BobiverseServiceUser`). A user ObjectName with no password fails service logon.

The script is `common\scripts\Complete-BobiverseServiceLogon.ps1`. It calls `Set-BobiverseServiceObjectName`, which stores the secret as DPAPI `config\service.cred` and runs `nssm set <service> ObjectName <user> <password>`.

## Interactive (Si at the console)

Run elevated. The script asks for UAC itself. Cancelling UAC exits 740. The password is not placed on the UAC command line.

```powershell
& C:\ai\bob\common\scripts\Complete-BobiverseServiceLogon.ps1 -Product jeeves
```

`-Product` selects the service: `jeeves` is `ircJeeves`, `bob` is `ircBob`, `airc` is `Airc`. Add `-NoStart` to set the logon without restarting. The script prompts with `Get-Credential`, writes `config\service.cred`, sets NSSM ObjectName, then restarts the service unless `-NoStart` is set.

## Non-interactive (agent or LocalSystem)

`Get-Credential` does not run when the process is LocalSystem, msiexec, or quiet. Do not wait on a prompt in Session 0.

Supply the password to that process only, then run the same script:

1. `BOBIVERSE_SERVICE_PASSWORD` in the process environment, or
2. one line in `BOBIVERSE_SERVICE_PASSWORD_FILE`, or in `<install root>\config\service.password`.

Password order inside `Get-BobiverseServicePasswordSecure` is: the `-Password` SecureString, then `BOBIVERSE_SERVICE_PASSWORD`, then the password file, then `config\service.cred`, then the interactive prompt.

After `config\service.cred` exists, delete the plaintext `service.password` file and clear `BOBIVERSE_SERVICE_PASSWORD` from the process. Do not print the value. Do not commit the file.

## When there is no password

`Set-BobiverseServiceObjectName` leaves LocalSystem, or sets the user without a password and warns that logon will fail. Run `Complete-BobiverseServiceLogon.ps1` for that product. Do not invent a password. Do not read `config\*.password` or `service.cred` back into chat.

## Never

- Echo the password, NSSM ObjectName argument values, or `service.cred`.
- Pass `-ServicePassword` through the UAC relaunch.
- Change Ergo, BobIrcd, or a service logon account without Si's yes.
