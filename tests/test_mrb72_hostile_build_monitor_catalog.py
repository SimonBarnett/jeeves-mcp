"""MRB #72: bobiverse-jeeves-build-monitor synced to catalog and DAG."""
from __future__ import annotations

import json
import re
from pathlib import Path

from agent_skills import list_skill_names, product_root

ROOT = product_root()
SEED = "bobiverse-jeeves-build-monitor"
GROK = ROOT / ".grok" / "skills" / SEED / "SKILL.md"
CATALOG = ROOT / "apps" / "mcp-host" / "catalog" / SEED / "SKILL.md"
META = ROOT / "apps" / "mcp-host" / "catalog" / SEED / "meta.json"
DAG = ROOT / "apps" / "mcp-host" / "data" / "dag.json"
TOOL = ROOT / "tools" / "watch_build_jeeves.py"


def test_mrb72_skill_listed_in_product_root():
    assert SEED in list_skill_names(ROOT)


def test_mrb72_grok_and_catalog_skill_md_identical():
    assert GROK.is_file() and CATALOG.is_file()
    assert GROK.read_text(encoding="utf-8-sig") == CATALOG.read_text(encoding="utf-8-sig")


def test_mrb72_meta_name_matches_skill():
    meta = json.loads(META.read_text(encoding="utf-8"))
    assert meta["name"] == SEED


def test_mrb72_dag_includes_build_monitor_node_and_deps():
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    ids = {n["id"] for n in dag.get("nodes", [])}
    assert f"skill:{SEED}" in ids
    edges = dag.get("edges", [])
    for dep in ("skill:harvest-agent-skills", "skill:bobiverse-jeeves-agent-build", "skill:bobiverse-jeeves-agent-install"):
        assert any(e.get("from") == f"skill:{SEED}" and e.get("to") == dep and e.get("rel") == "depends_on" for e in edges), dep


def test_mrb72_skill_documents_tool_and_gitjobs_not_gh_run_list():
    text = GROK.read_text(encoding="utf-8-sig")
    assert "watch_build_jeeves.py" in text
    assert "gitjobs.Ci" in text
    assert "not `gh run list`" in text
    assert re.search(r"merge-base --is-ancestor", text)
    assert TOOL.is_file()