import { headers } from 'next/headers';
import { Mermaid } from '../components/Mermaid';
import { SiteFrame } from '../components/SiteFrame';
import { SkillGroups } from '../components/SkillGroups';
import { catalogHealth, listSkills } from '../lib/catalog';
import { catalogPublicOrigin } from '../lib/public-origin';

export const dynamic = 'force-dynamic';

const FLOW = `flowchart LR
  intake[Intake] --> queue[Chair queue]
  queue --> offer[Offer a seat]
  offer --> done[DONE]`;

function groupOf(id: string): string {
  if (id.includes('job-')) return 'Job wire';
  if (id.includes('jeeves-agent') || id.includes('incident')) return 'Jeeves agent';
  if (id.includes('airc')) return 'Airc';
  if (id.includes('harvest')) return 'Harvest';
  if (id.includes('bob') || id.includes('fleet') || id.includes('worker')) return 'Bob and fleet';
  return 'Chair and monitor';
}

export default function Home() {
  const h = headers();
  const origin = catalogPublicOrigin({
    host: h.get('host'),
    forwardedHost: h.get('x-forwarded-host'),
    proto: h.get('x-forwarded-proto'),
  });
  const health = catalogHealth();
  const skills = listSkills();
  return (
    <SiteFrame host="jeeves-mcp.ntsa.uk" tagline="Jeeves chair skills" github="https://github.com/SimonBarnett/jeeves-mcp">
      <section className="hero">
        <div className="hero-copy">
          <div className="eyebrow">Jeeves MCP</div>
          <div className="with-logo">
            <img src="https://bob.ntsa.uk/assets/agents/jeeves-butler.ico" alt="" width={48} height={48} />
            <h1>Jeeves MCP</h1>
          </div>
          <p className="lede">
            Skills for the token-less chair and the Jeeves agent: queue, seats, installs, and the
            job wire. Read-only ops on this host. The chair itself stays deterministic.
          </p>
          <p>Catalog health: {health}</p>
          <div className="actions">
            <a className="btn btn-gold" href="https://bob.ntsa.uk/downloads">Downloads</a>
            <a className="btn btn-ghost" href="https://github.com/SimonBarnett/jeeves-mcp/blob/main/docs/mcp-tools.md">Tool docs</a>
          </div>
        </div>
        <aside className="hero-panel">
          <h2>MCP</h2>
          <p>Connect an MCP client to:</p>
          <pre>{`${origin}/mcp`}</pre>
          <p>POST /mcp, JSON-RPC, protocol 2024-11-05.</p>
        </aside>
      </section>
      <div className="section-title"><h2>How work moves</h2><span>High level</span></div>
      <Mermaid title="Jeeves queue" chart={FLOW} />
      <div className="section-title"><h2>Skills ({skills.length})</h2><span>By category</span></div>
      <SkillGroups
        skills={skills}
        groupOf={groupOf}
        order={['Chair and monitor', 'Jeeves agent', 'Job wire', 'Bob and fleet', 'Airc', 'Harvest']}
      />
      <div className="section-title"><h2>Downloads</h2></div>
      <p>
        Jeeves, Jeeves Agent, Bob ear, and airc installers are on{' '}
        <a href="https://bob.ntsa.uk/downloads">bob.ntsa.uk/downloads</a>.
      </p>
    </SiteFrame>
  );
}
