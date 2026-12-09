# Jeeves MCP host (`jeeves-mcp.ntsa.uk`)

Amplify/Next app matching the `priority-mcp.ntsa.uk` pattern: JSON-RPC **POST `/mcp`** (protocol `2024-11-05`).

## Tools (Phase 0)

See repo root [`docs/mcp-tools.md`](../../docs/mcp-tools.md).

## Develop

```bash
cd apps/mcp-host
npm install
npm run sync-catalog
npm test
npm run dev
```

## Build

```bash
npm run build
```

Set **`JEEVES_CHAIR_READ_URL`** on the host (server-side only) to proxy live read ops to the chair HTTP API. Never commit tokens.