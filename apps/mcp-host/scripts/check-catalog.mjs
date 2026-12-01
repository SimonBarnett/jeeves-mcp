import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const appRoot = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const catalogRoot = path.join(appRoot, 'catalog');
const dagPath = path.join(appRoot, 'data', 'dag.json');

function fail(msg) {
  process.stderr.write(`check-catalog: ${msg}\n`);
  process.exit(1);
}

if (!fs.existsSync(catalogRoot)) fail('catalog/ missing — run sync-catalog');
if (!fs.existsSync(dagPath)) fail('data/dag.json missing — run sync-catalog');
const dag = JSON.parse(fs.readFileSync(dagPath, 'utf8'));
if (!Array.isArray(dag.nodes) || dag.nodes.length === 0) fail('dag has no skill nodes');
let skillDirs = 0;
for (const name of fs.readdirSync(catalogRoot)) {
  const dir = path.join(catalogRoot, name);
  if (!fs.statSync(dir).isDirectory()) continue;
  if (!fs.existsSync(path.join(dir, 'meta.json')) || !fs.existsSync(path.join(dir, 'SKILL.md'))) {
    fail(`incomplete catalog entry ${name}`);
  }
  skillDirs += 1;
}
if (skillDirs === 0) fail('catalog has no skills');
process.stdout.write(`check-catalog: ok skills=${skillDirs}\n`);