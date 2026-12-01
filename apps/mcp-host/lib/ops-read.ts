/**
 * Phase 0 read-only chair/ops tools for public jeeves.ntsa.uk MCP.
 * Live data requires JEEVES_CHAIR_READ_URL (server-side); never expose tokens in responses.
 */

const FETCH_TIMEOUT_MS = 8000;

export type ReadOpsStub = {
  phase: 0;
  live: boolean;
  host: string;
  tool: string;
  message: string;
  data?: unknown;
};

async function fetchJson(path: string): Promise<unknown | null> {
  const base = (process.env.JEEVES_CHAIR_READ_URL || '').trim().replace(/\/+$/, '');
  if (!base) return null;
  const ctrl = new AbortController();
  const timer = setTimeout(() => ctrl.abort(), FETCH_TIMEOUT_MS);
  try {
    const res = await fetch(`${base}${path}`, {
      signal: ctrl.signal,
      headers: { accept: 'application/json' },
    });
    if (!res.ok) return null;
    return await res.json();
  } catch {
    return null;
  } finally {
    clearTimeout(timer);
  }
}

function stub(tool: string, origin: string, hint: string): ReadOpsStub {
  return {
    phase: 0,
    live: false,
    host: origin,
    tool,
    message: hint,
  };
}

export async function chairHealth(origin: string): Promise<ReadOpsStub> {
  const live = await fetchJson('/api/mcp/health');
  if (live !== null) {
    return { phase: 0, live: true, host: origin, tool: 'chair_health', message: 'ok', data: live };
  }
  return stub(
    'chair_health',
    origin,
    'Public read stub. Set JEEVES_CHAIR_READ_URL on the host for live chair health.',
  );
}

export async function queueSnapshot(origin: string): Promise<ReadOpsStub> {
  const live = await fetchJson('/api/mcp/queue');
  if (live !== null) {
    return { phase: 0, live: true, host: origin, tool: 'queue_snapshot', message: 'ok', data: live };
  }
  return stub(
    'queue_snapshot',
    origin,
    'Public read stub. Set JEEVES_CHAIR_READ_URL on the host for a queue snapshot.',
  );
}

export async function digestSnapshot(origin: string): Promise<ReadOpsStub> {
  const live = await fetchJson('/api/mcp/digest');
  if (live !== null) {
    return { phase: 0, live: true, host: origin, tool: 'digest_snapshot', message: 'ok', data: live };
  }
  return stub(
    'digest_snapshot',
    origin,
    'Public read stub. Set JEEVES_CHAIR_READ_URL on the host for digest snapshot.',
  );
}

export async function idleSeats(origin: string): Promise<ReadOpsStub> {
  const live = await fetchJson('/api/mcp/idle-seats');
  if (live !== null) {
    return { phase: 0, live: true, host: origin, tool: 'idle_seats', message: 'ok', data: live };
  }
  return stub(
    'idle_seats',
    origin,
    'Public read stub. Set JEEVES_CHAIR_READ_URL on the host for idle seat counts.',
  );
}

/** Known mutate tool ids — never listed on tools/list; calls reject without auth. */
export const MUTATE_TOOL_NAMES = new Set([
  'chair_intervene',
  'queue_assign',
  'queue_cancel',
  'digest_ack',
  'seat_recycle',
  'intervene_assign',
]);

export function isMutateTool(name: string): boolean {
  const n = name.trim().toLowerCase();
  if (MUTATE_TOOL_NAMES.has(n)) return true;
  if (n.startsWith('mutate_') || n.startsWith('chair_write_')) return true;
  return false;
}

export function mutateRejectedMessage(): string {
  return 'mutate tools require authenticated chair access; not available on public jeeves.ntsa.uk Phase 0';
}