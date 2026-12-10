import { handleMcp, listedToolNames } from '../lib/mcp.ts';
import assert from 'node:assert/strict';

const list = await handleMcp({ jsonrpc: '2.0', id: 1, method: 'tools/list' }, 'https://jeeves-mcp.ntsa.uk');
assert.ok(list?.result?.tools?.length >= 6, 'tools/list');
const names = listedToolNames();
assert.ok(names.includes('list_catalog') && names.includes('chair_health'));
const bad = await handleMcp(
  {
    jsonrpc: '2.0',
    id: 2,
    method: 'tools/call',
    params: { name: 'chair_intervene', arguments: {} },
  },
  'https://jeeves-mcp.ntsa.uk',
);
assert.match(JSON.stringify(bad), /mutate/i);
console.log('smoke-mcp: ok tools=' + names.length);