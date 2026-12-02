"""MRB #74: bobiverse-jeeves-agent-git-triage synced to catalog and DAG."""
from __future__ import annotations

import json
import re

from agent_skills import list_skill_names, product_root

ROOT = product_root()
SEED = "bobiverse-jeeves-agent-git-triage"
GROK = ROOT / ".grok" / "skills" / SEED / "SKILL.md"
CATALOG = ROOT / "apps" / "mcp-host" / "catalog" / SEED / "SKILL.md"
META = ROOT / "apps" / "mcp-host" / "catalog" / SEED / "meta.json"
DAG = ROOT / "apps" / "mcp-host" / "data" / "dag.json"


def test_mrb74_skill_listed_in_product_root():
    assert SEED in list_skill_names(ROOT)


def test_mrb74_grok_and_catalog_skill_md_identical():
    assert GROK.is_file() and CATALOG.is_file()
    assert GROK.read_text(encoding="utf-8-sig") == CATALOG.read_text(encoding="utf-8-sig")


def test_mrb74_meta_name_matches_skill():
    meta = json.loads(META.read_text(encoding="utf-8"))
    assert meta["name"] == SEED


def test_mrb74_dag_includes_git_triage_node_and_deps():
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    ids = {n["id"] for n in dag.get("nodes", [])}
    assert f"skill:{SEED}" in ids
    edges = dag.get("edges", [])
    for dep in ("skill:harvest-agent-skills", "skill:bobiverse-jeeves-agent-fr-filing"):
        assert any(
            e.get("from") == f"skill:{SEED}"
            and e.get("to") == dep
            and e.get("rel") == "depends_on"
            for e in edges
        ), dep


def test_mrb74_skill_pins_receipt_and_ops_close_rules():
    text = GROK.read_text(encoding="utf-8-sig")
    assert "Do not offer `reap: silent`" in text
    assert "Do not offer `reap: silent` or `seat GIVEUP`" in text
    assert re.search(r"merge-base --is-ancestor", text)
    assert "Do not fast-forward a live product tree" in text
    assert "bobiverse-jeeves-agent-queue-triage" in text