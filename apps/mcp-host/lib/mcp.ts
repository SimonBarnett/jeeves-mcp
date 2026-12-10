import { getSkill, listSkills, requiredSkillIds, type SkillRecord } from './catalog';
import {
  chairHealth,
  digestSnapshot,
  idleSeats,
  isMutateTool,
  mutateRejectedMessage,
  queueSnapshot,
} from './ops-read';
import { catalogPublicOrigin } from './public-origin';

const PROTOCOL = '2024-11-05';
const SERVER = { name: 'Jeeves MCP', version: '0.1.0' };

const CATALOG_TOOLS = [
  {
    name: 'list_catalog',
    description:
      'List Jeeves Agent skills published on jeeves-mcp.ntsa.uk. Skills live under .grok/skills and sync into catalog/. No secrets; markdown only.',
    inputSchema: { type: 'object', properties: {}, additionalProperties: false },
  },
  {
    name: 'get_skill',
    description:
      'Return a catalog skill leaflet plus required[] from the skills DAG. JSON: name, title, version, skillMd, required[], topic. Pass name when more than one skill exists.',
    inputSchema: {
      type: 'object',
      properties: { name: { type: 'string', description: 'Skill folder / meta.name' } },
      additionalProperties: false,
    },
  },
] as const;

const READ_OPS_TOOLS = [
  {
    name: 'chair_health',
    description: 'Read-only chair health summary (Phase 0). No mutate.',
    inputSchema: { type: 'object', properties: {}, additionalProperties: false },
  },
  {
    name: 'queue_snapshot',
    description: 'Read-only job queue snapshot (Phase 0). No secrets.',
    inputSchema: { type: 'object', properties: {}, additionalProperties: false },
  },
  {
    name: 'digest_snapshot',
    description: 'Read-only digest snapshot (Phase 0).',
    inputSchema: { type: 'object', properties: {}, additionalProperties: false },
  },
  {
    name: 'idle_seats',
    description: 'Read-only idle seat counts (Phase 0).',
    inputSchema: { type: 'object', properties: {}, additionalProperties: false },
  },
] as const;

const TOOLS = [...CATALOG_TOOLS, ...READ_OPS_TOOLS];

export const corsHeaders = {
  'Access-Control-Allow-Origin': '*',
  'Access-Control-Allow-Methods': 'GET, POST, OPTIONS',
  'Access-Control-Allow-Headers': 'content-type, authorization, mcp-session-id, mcp-protocol-version',
};

function textResult(text: string) {
  return { content: [{ type: 'text', text }] };
}

function jsonResult(obj: unknown) {
  return textResult(JSON.stringify(obj, null, 2));
}

function needSkill(name?: string): { ok: true; skill: SkillRecord } | { ok: false; error: string } {
  const skill = getSkill(name);
  if (skill) return { ok: true, skill };
  const all = listSkills();
  if (!name && all.length > 1) {
    return { ok: false, error: `name required; catalog has: ${all.map((s) => s.id).join(', ')}` };
  }
  return { ok: false, error: `unknown skill '${name || ''}'` };
}

function hasBearerAuth(authHeader?: string | null): boolean {
  const h = (authHeader || '').trim();
  return /^Bearer\s+\S+/i.test(h);
}

async function callTool(
  name: string,
  args: Record<string, unknown> | undefined,
  origin: string,
  authHeader?: string | null,
) {
  if (isMutateTool(name)) {
    if (!hasBearerAuth(authHeader)) {
      return { isError: true, ...textResult(mutateRejectedMessage()) };
    }
    return { isError: true, ...textResult('authenticated mutate is not enabled on public jeeves-mcp.ntsa.uk Phase 0') };
  }

  const a = args || {};
  const skillName = typeof a.name === 'string' ? a.name : undefined;

  if (name === 'list_catalog') {
    return jsonResult({
      host: origin,
      addSkill: 'add .grok/skills/<name>/SKILL.md then run npm run sync-catalog',
      skills: listSkills().map((s) => ({
        name: s.id,
        title: s.meta.title || s.id,
        description: s.meta.description || '',
        version: s.meta.version || '1.0.0',
        topic: s.meta.topic || null,
      })),
    });
  }

  if (name === 'get_skill') {
    const got = needSkill(skillName);
    if (!got.ok) return { isError: true, ...textResult(got.error) };
    return jsonResult({
      name: got.skill.id,
      title: got.skill.meta.title || got.skill.id,
      version: got.skill.meta.version || '1.0.0',
      skillMd: got.skill.skillMd,
      required: requiredSkillIds(got.skill.id),
      topic: got.skill.meta.topic || null,
    });
  }

  if (name === 'chair_health') return jsonResult(await chairHealth(origin));
  if (name === 'queue_snapshot') return jsonResult(await queueSnapshot(origin));
  if (name === 'digest_snapshot') return jsonResult(await digestSnapshot(origin));
  if (name === 'idle_seats') return jsonResult(await idleSeats(origin));

  return { isError: true, ...textResult(`unknown tool '${name}'`) };
}

export function listedToolNames(): string[] {
  return TOOLS.map((t) => t.name);
}

export function readOpsToolNames(): string[] {
  return READ_OPS_TOOLS.map((t) => t.name);
}

export function catalogToolNames(): string[] {
  return CATALOG_TOOLS.map((t) => t.name);
}

export async function handleMcp(
  body: unknown,
  origin = catalogPublicOrigin(),
  authHeader?: string | null,
): Promise<unknown | null> {
  if (!body || typeof body !== 'object') {
    return { jsonrpc: '2.0', error: { code: -32600, message: 'invalid request' }, id: null };
  }
  const req = body as { jsonrpc?: string; id?: unknown; method?: string; params?: unknown };
  const id = 'id' in req ? req.id : null;
  const method = String(req.method || '');

  if (method === 'initialize') {
    return {
      jsonrpc: '2.0',
      id,
      result: {
        protocolVersion: PROTOCOL,
        capabilities: { tools: {} },
        serverInfo: SERVER,
        instructions:
          'Jeeves Agent MCP: list_catalog / get_skill for .grok skills; chair_health / queue_snapshot / digest_snapshot / idle_seats are read-only Phase 0 ops. No unauthenticated mutate.',
      },
    };
  }
  if (method === 'notifications/initialized' || method === 'initialized') {
    return null;
  }
  if (method === 'tools/list') {
    return {
      jsonrpc: '2.0',
      id,
      result: {
        tools: TOOLS,
        note: 'Read-only Phase 0. Mutate tools are not published.',
      },
    };
  }
  if (method === 'tools/call') {
    const params = (req.params || {}) as { name?: string; arguments?: Record<string, unknown> };
    const name = String(params.name || '');
    const result = await callTool(name, params.arguments, origin, authHeader);
    return { jsonrpc: '2.0', id, result };
  }
  if (method === 'ping') {
    return { jsonrpc: '2.0', id, result: {} };
  }
  return {
    jsonrpc: '2.0',
    id,
    error: { code: -32601, message: `method not found: ${method}` },
  };
}