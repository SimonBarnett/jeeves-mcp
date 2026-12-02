# FR-H: JeevesAgent worker-class lifecycle

Target: `SimonBarnett/jeeves-mcp#9`

## Shipped in launcher

| Piece | Type | Role |
|-------|------|------|
| `BoredPushParser` | parse | READY / DONE / !bored from inbound-transcript |
| `InboundTranscriptPushLoop` | timer 1s | Wake agent stdin; persist offset under `%LOCALAPPDATA%\JeevesAgent\monitor` |
| `MonitorSingleInstance` | mutex | `Global\JeevesAgent-Monitor-<pid>` (one per process) |
| `HangRecovery` | watchdog | Recycle on child exit 8; stall log past 45m idle |
| `AgentLifecycle` | host | Composes push + seat-check + hang |

IRC content is read from the in-service seat relay file (`BOB_INBOUND_TRANSCRIPT` / `BOB_HOME\inbound-transcript.log`). No `AgentIrc.dll`.

## Gates

```text
dotnet test launcher/Lifecycle.Tests
JeevesAgent.exe --self-test-lifecycle
```

Replaces external `watch_bored_push_notify.ps1` once FR-B wires Grok stdin (jeeves-mcp#3).