# Jeeves MCP tools (`https://jeeves-mcp.ntsa.uk/mcp`)

Protocol: **JSON-RPC 2.0**, MCP version **2024-11-05**, one POST per request.

## Catalog

| Tool | Purpose |
|------|---------|
| `list_catalog` | List skills synced from `.grok/skills` |
| `get_skill` | Return `SKILL.md` plus `required[]` from the skills DAG (`name` required when multiple skills exist) |

## Read-only chair / ops (Phase 0)

| Tool | Purpose |
|------|---------|
| `chair_health` | Chair health summary (stub when `JEEVES_CHAIR_READ_URL` unset) |
| `queue_snapshot` | Job queue snapshot (read-only) |
| `digest_snapshot` | Digest snapshot (read-only) |
| `idle_seats` | Idle seat counts (read-only) |

No secrets are returned. Live data requires server-side `JEEVES_CHAIR_READ_URL` on the MCP host.

## Mutate (not published)

Mutate tools (`chair_intervene`, `queue_assign`, `digest_ack`, etc.) are **not** listed on `tools/list`. Unauthenticated `tools/call` to mutate names is rejected.

## Smoke

```bash
cd apps/mcp-host && npm run sync-catalog && npm test
```

GET `https://jeeves-mcp.ntsa.uk/mcp` returns the public tool name list for probes.