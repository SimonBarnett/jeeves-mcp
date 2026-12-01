/**
 * FR-E #6: jeeves.ntsa.uk MCP catalog + read ops; no public mutate.
 */
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';

const appRoot = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');

test('catalog has harvest-agent-skills', () => {
  const meta = JSON.parse(
    fs.readFileSync(path.join(appRoot, 'catalog', 'harvest-agent-skills', 'meta.json'), 'utf8'),
  );
  assert.equal(meta.name, 'harvest-agent-skills');
});

test('mcp exposes catalog + read ops tools', async () => {
  const { listedToolNames, catalogToolNames, readOpsToolNames, handleMcp } = await import(
    '../lib/mcp.ts'
  );
  const all = listedToolNames();
  for (const n of ['list_catalog', 'get_skill']) {
    assert.ok(catalogToolNames().includes(n), n);
    assert.ok(all.includes(n), n);
  }
  for (const n of ['chair_health', 'queue_snapshot', 'digest_snapshot', 'idle_seats']) {
    assert.ok(readOpsToolNames().includes(n), n);
    assert.ok(all.includes(n), n);
  }
  assert.equal(all.length, 6);
});

test('mutate tools are absent from tools/list', async () => {
  const { handleMcp } = await import('../lib/mcp.ts');
  const res = await handleMcp({ jsonrpc: '2.0', id: 1, method: 'tools/list' }, 'https://jeeves.ntsa.uk');
  const names = (res?.result?.tools || []).map((t) => t.name);
  assert.ok(!names.includes('chair_intervene'));
  assert.ok(!names.includes('queue_assign'));
});

test('mutate tool call rejects without auth', async () => {
  const { handleMcp } = await import('../lib/mcp.ts');
  const res = await handleMcp(
    {
      jsonrpc: '2.0',
      id: 2,
      method: 'tools/call',
      params: { name: 'chair_intervene', arguments: {} },
    },
    'https://jeeves.ntsa.uk',
  );
  const text = JSON.stringify(res?.result || res);
  assert.match(text, /mutate/i);
});

test('read ops return Phase 0 stub without JEEVES_CHAIR_READ_URL', async () => {
  const prev = process.env.JEEVES_CHAIR_READ_URL;
  delete process.env.JEEVES_CHAIR_READ_URL;
  const { handleMcp } = await import('../lib/mcp.ts');
  const res = await handleMcp(
    {
      jsonrpc: '2.0',
      id: 3,
      method: 'tools/call',
      params: { name: 'chair_health', arguments: {} },
    },
    'https://jeeves.ntsa.uk',
  );
  if (prev) process.env.JEEVES_CHAIR_READ_URL = prev;
  const payload = JSON.parse(res.result.content[0].text);
  assert.equal(payload.phase, 0);
  assert.equal(payload.live, false);
  assert.equal(payload.tool, 'chair_health');
});

test('GET route documents protocol', () => {
  const route = fs.readFileSync(path.join(appRoot, 'app', 'mcp', 'route.ts'), 'utf8');
  assert.match(route, /2024-11-05/);
  assert.match(route, /listedToolNames/);
});