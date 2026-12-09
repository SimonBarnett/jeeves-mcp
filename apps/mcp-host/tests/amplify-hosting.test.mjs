import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';

const appRoot = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');

test('next app has mcp route and jeeves origin default', async () => {
  const pub = await import('../lib/public-origin.ts');
  assert.equal(pub.catalogPublicOrigin(), 'https://jeeves-mcp.ntsa.uk');
  assert.equal(
    pub.catalogPublicOrigin({ host: 'jeeves-mcp.ntsa.uk', proto: 'https' }),
    'https://jeeves-mcp.ntsa.uk',
  );
  assert.ok(fs.existsSync(path.join(appRoot, 'app', 'mcp', 'route.ts')));
});