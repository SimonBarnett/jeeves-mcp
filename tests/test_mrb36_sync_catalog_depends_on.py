"""MRB #36 / FR #36: sync-catalog emits depends_on edges; no legacy skill:[] targets."""
from __future__ import annotations

import json
import shutil
import subprocess
from pathlib import Path

from agent_skills import product_root

ROOT = product_root()
SYNC = ROOT / "apps" / "mcp-host" / "scripts" / "sync-catalog-from-grok.mjs"
DAG = ROOT / "apps" / "mcp-host" / "data" / "dag.json"


def _run_sync_catalog() -> subprocess.CompletedProcess[str]:
    node = shutil.which("node")
    assert node, "node not on PATH"
    return subprocess.run(
        [node, str(SYNC)],
        cwd=ROOT / "apps" / "mcp-host",
        capture_output=True,
        text=True,
        check=True,
    )


def test_mrb36_sync_catalog_script_exists():
    assert SYNC.is_file()


def test_mrb36_sync_catalog_run_emits_positive_edge_count():
    proc = _run_sync_catalog()
    assert "edges=0" not in proc.stdout, proc.stdout + proc.stderr
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    assert len(dag.get("edges", [])) > 0


def test_mrb36_dag_has_gitjobs_depends_on_harvest():
    _run_sync_catalog()
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    edges = dag.get("edges", [])
    assert any(
        e.get("from") == "skill:bobiverse-gitjobs"
        and e.get("to") == "skill:harvest-agent-skills"
        and e.get("rel") == "depends_on"
        for e in edges
    ), f"expected gitjobs->harvest edge; got {edges!r}"


def test_mrb36_dag_has_no_legacy_empty_skill_targets():
    _run_sync_catalog()
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    for e in dag.get("edges", []):
        assert e.get("to") != "skill:[]", f"legacy empty dep target: {e!r}"