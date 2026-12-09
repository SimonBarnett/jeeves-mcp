/**
 * Phase 0 read-only chair/ops tools for public jeeves-mcp.ntsa.uk MCP.
 * Unset JEEVES_CHAIR_READ_URL reads https://bob.ntsa.uk (report + digest).
 * Set it to "off" for the stub. A custom base still uses /api/mcp/*.
 * Never expose tokens in responses.
 */

const FETCH_TIMEOUT_MS = 8000;

export const PUBLIC_CHAIR_BASE = 'https://bob.ntsa.uk';

export type ReadOpsStub = {
  phase: 0;
  live: boolean;
  host: string;
  tool: string;
  message: string;
  data?: unknown;
};

export function chairReadBase(): string {
  const set = (process.env.JEEVES_CHAIR_READ_URL || '').trim().replace(/\/+$/, '');
  if (set === 'off' || set === '0') return '';
  return set || PUBLIC_CHAIR_BASE;
}

function isPublicChair(base: string): boolean {
  try {
    return new URL(base).hostname === 'bob.ntsa.uk';
  } catch {
    return false;
  }
}

async function fetchJson(url: string): Promise<unknown | null> {
  const ctrl = new AbortController();
  const timer = setTimeout(() => ctrl.abort(), FETCH_TIMEOUT_MS);
  try {
    const res = await fetch(url, {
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

async function fetchChair(path: string): Promise<unknown | null> {
  const base = chairReadBase();
  if (!base) return null;
  return fetchJson(`${base}${path}`);
}

function asRecord(value: unknown): Record<string, unknown> | null {
  return value !== null && typeof value === 'object' && !Array.isArray(value)
    ? (value as Record<string, unknown>)
    : null;
}

export function healthSlice(doc: unknown): Record<string, unknown> | null {
  const row = asRecord(doc);
  if (!row) return null;
  return {
    v: row.v,
    ts: row.ts,
    stale: row.stale,
    stale_age_s: row.stale_age_s,
    chairNick: row.chairNick,
  };
}

export function queueSlice(doc: unknown): Record<string, unknown> | null {
  const row = asRecord(doc);
  const queue = asRecord(row?.queue);
  if (!queue) return null;
  return {
    ts: row?.ts,
    unaccepted_count: queue.unaccepted_count,
    needs_human_count: queue.needs_human_count,
    offerable_count: queue.offerable_count,
    accepted_count: queue.accepted_count,
    held_pass_count: queue.held_pass_count,
    queue_needs_human_only: queue.queue_needs_human_only,
  };
}

export function idleSlice(doc: unknown): { count: number; seats: { machine: string; nick: string }[] } | null {
  const row = asRecord(doc);
  const machines = asRecord(row?.machines);
  if (!machines) return null;
  const seats: { machine: string; nick: string }[] = [];
  for (const [machine, raw] of Object.entries(machines)) {
    const workers = asRecord(raw)?.workers;
    if (!Array.isArray(workers)) continue;
    for (const worker of workers) {
      const seat = asRecord(worker);
      if (!seat) continue;
      if (String(seat.state || '').toLowerCase() !== 'idle') continue;
      seats.push({ machine, nick: String(seat.nick || '') });
    }
  }
  return { count: seats.length, seats };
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

async function readTool(
  origin: string,
  tool: string,
  customPath: string,
  publicDoc: () => Promise<unknown | null>,
  slice: (doc: unknown) => unknown | null,
  hint: string,
): Promise<ReadOpsStub> {
  const base = chairReadBase();
  if (!base) return stub(tool, origin, hint);
  const live = isPublicChair(base) ? await publicDoc() : await fetchChair(customPath);
  const data = isPublicChair(base) ? slice(live) : live;
  if (data !== null) {
    return { phase: 0, live: true, host: origin, tool, message: 'ok', data };
  }
  return stub(tool, origin, hint);
}

export async function chairHealth(origin: string): Promise<ReadOpsStub> {
  return readTool(
    origin,
    'chair_health',
    '/api/mcp/health',
    () => fetchChair('/bob/v1/report'),
    healthSlice,
    'Public read stub. Set JEEVES_CHAIR_READ_URL on the host for live chair health.',
  );
}

export async function queueSnapshot(origin: string): Promise<ReadOpsStub> {
  return readTool(
    origin,
    'queue_snapshot',
    '/api/mcp/queue',
    () => fetchChair('/bob/v1/report'),
    queueSlice,
    'Public read stub. Set JEEVES_CHAIR_READ_URL on the host for a queue snapshot.',
  );
}

export async function digestSnapshot(origin: string): Promise<ReadOpsStub> {
  return readTool(
    origin,
    'digest_snapshot',
    '/api/mcp/digest',
    () => fetchChair('/bob/v1/digest'),
    healthSlice,
    'Public read stub. Set JEEVES_CHAIR_READ_URL on the host for digest snapshot.',
  );
}

export async function idleSeats(origin: string): Promise<ReadOpsStub> {
  return readTool(
    origin,
    'idle_seats',
    '/api/mcp/idle-seats',
    () => fetchChair('/bob/v1/report'),
    idleSlice,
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
  return 'mutate tools require authenticated chair access; not available on public jeeves-mcp.ntsa.uk Phase 0';
}