/**
 * Copy .grok/skills into apps/mcp-host/catalog and build data/dag.json (priority-mcp.ntsa.uk pattern).
 */
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const appRoot = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const repoRoot = path.resolve(appRoot, '..', '..');
const skillsRoot = path.join(repoRoot, '.grok', 'skills');
const catalogRoot = path.join(appRoot, 'catalog');
const dataDir = path.join(appRoot, 'data');

function fail(msg) {
  process.stderr.write(`sync-catalog: ${msg}\n`);
  process.exit(1);
}

function flushKey(fm, key, val, mode) {
  if (!key) return;
  if (Array.isArray(fm[key])) return;
  if (mode === 'block') {
    fm[key] = val;
    return;
  }
  const t = val.trim();
  if (t === '[]') {
    fm[key] = [];
    return;
  }
  if (t === '') return;
  fm[key] = t;
}

function dependsOnList(fm) {
  const d = fm.depends_on;
  if (Array.isArray(d)) return d.map((x) => String(x));
  if (d === undefined || d === null || d === '' || d === '[]') return [];
  return [String(d)];
}

function parseFrontmatter(text) {
  const m = text.match(/^---\r?\n([\s\S]*?)\r?\n---/);
  if (!m) return { body: text, fm: {} };
  const block = m[1];
  const fm = {};
  let key = '';
  let val = '';
  let mode = 'key';
  for (const line of block.split(/\r?\n/)) {
    const kv = line.match(/^(\w[\w-]*):\s*(.*)$/);
    if (kv) {
      flushKey(fm, key, val, mode);
      key = kv[1];
      val = kv[2];
      if (val === '>' || val === '|') {
        mode = 'block';
        val = '';
      } else {
        mode = 'key';
      }
      continue;
    }
    if (mode === 'block' && line.startsWith('  ')) {
      val += (val ? '\n' : '') + line.slice(2);
      continue;
    }
    if (line.match(/^\s+-\s+/)) {
      const item = line.replace(/^\s+-\s+/, '').trim();
      if (!Array.isArray(fm[key])) fm[key] = [];
      fm[key].push(item);
    }
  }
  flushKey(fm, key, val, mode);
  return { body: text, fm };
}

if (!fs.existsSync(skillsRoot)) fail(`missing ${skillsRoot}`);

fs.mkdirSync(catalogRoot, { recursive: true });
const nodes = [];
const edges = [];
const built = new Date().toISOString();

for (const name of fs.readdirSync(skillsRoot)) {
  const dir = path.join(skillsRoot, name);
  if (!fs.statSync(dir).isDirectory()) continue;
  const skillPath = path.join(dir, 'SKILL.md');
  if (!fs.existsSync(skillPath)) continue;
  const raw = fs.readFileSync(skillPath, 'utf8');
  const { fm } = parseFrontmatter(raw);
  const id = String(fm.name || name);
  const dest = path.join(catalogRoot, id);
  fs.mkdirSync(dest, { recursive: true });
  fs.copyFileSync(skillPath, path.join(dest, 'SKILL.md'));
  const desc =
    typeof fm.description === 'string'
      ? fm.description.replace(/\s+/g, ' ').trim()
      : `Jeeves Agent skill ${id}`;
  const meta = {
    name: id,
    title: id,
    description: desc.slice(0, 500),
    version: '1.0.0',
  };
  fs.writeFileSync(path.join(dest, 'meta.json'), JSON.stringify(meta, null, 2) + '\n');
  nodes.push({ id: `skill:${id}`, type: 'skill', title: id });
  const deps = dependsOnList(fm);
  for (const dep of deps) {
    const depId = String(dep).replace(/^skill:/, '');
    edges.push({ from: `skill:${id}`, to: `skill:${depId}`, rel: 'depends_on' });
    if (!nodes.find((n) => n.id === `skill:${depId}`)) {
      nodes.push({ id: `skill:${depId}`, type: 'skill', title: depId });
    }
  }
}

fs.mkdirSync(dataDir, { recursive: true });
const dag = { built, nodes, edges };
fs.writeFileSync(path.join(dataDir, 'dag.json'), JSON.stringify(dag, null, 2) + '\n');
fs.writeFileSync(
  path.join(dataDir, 'dag-index.json'),
  JSON.stringify({ built, skillCount: nodes.filter((n) => n.type === 'skill').length }, null, 2) + '\n',
);
process.stdout.write(
  `sync-catalog: ok skills=${nodes.length} edges=${edges.length} built=${built}\n`,
);