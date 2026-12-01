import { catalogHealth, listSkills } from '../lib/catalog';

export default function Home() {
  const health = catalogHealth();
  const skills = listSkills();
  return (
    <main>
      <h1>Jeeves MCP</h1>
      <p>
        Public MCP: <a href="/mcp">POST /mcp</a> (JSON-RPC, protocol 2024-11-05)
      </p>
      <p>Catalog health: {health}</p>
      <p>Skills: {skills.length > 0 ? skills.map((s) => s.id).join(', ') : '(none synced)'}</p>
      <p>
        Docs: <a href="https://github.com/SimonBarnett/jeeves-mcp/blob/main/docs/mcp-tools.md">mcp-tools.md</a>
      </p>
    </main>
  );
}