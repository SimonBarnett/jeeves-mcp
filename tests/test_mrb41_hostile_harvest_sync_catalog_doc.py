"""MRB #41: harvest book documents sync-catalog; committed DAG depends_on edge count."""
from __future__ import annotations

import json
from pathlib import Path

from agent_skills import product_root

ROOT = product_root()
HARVEST = ROOT / ".grok" / "skills" / "harvest-agent-skills" / "SKILL.md"
DAG = ROOT / "apps" / "mcp-host" / "data" / "dag.json"

SYNC_GUIDANCE = (
    "run **`npm run sync-catalog`** in `apps/mcp-host` "
    "(or rely on `npm run build`, which runs it)"
)


def test_mrb41_harvest_skill_documents_sync_catalog_contiguous():
    text = HARVEST.read_text(encoding="utf-8")
    assert SYNC_GUIDANCE in text, "harvest-agent-skills must document sync-catalog workflow"


def test_mrb41_committed_dag_edge_count():
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    # 34 before the fleet/IRC promotion, plus 9 edges from ergo-link, logs,
    # main-red, seat-health, winrm, job-irc, job-fr, job-mrb, and job-uat.
    assert len(dag.get("edges", [])) == 43