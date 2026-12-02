"""MRB #33: bobiverse-gitjobs skill synced to MCP catalog and DAG (no SQL password)."""
from __future__ import annotations

import json
import re
from pathlib import Path

from agent_skills import list_skill_names, product_root

ROOT = product_root()
GROK = ROOT / ".grok" / "skills" / "bobiverse-gitjobs" / "SKILL.md"
CATALOG = ROOT / "apps" / "mcp-host" / "catalog" / "bobiverse-gitjobs" / "SKILL.md"
META = ROOT / "apps" / "mcp-host" / "catalog" / "bobiverse-gitjobs" / "meta.json"
DAG = ROOT / "apps" / "mcp-host" / "data" / "dag.json"


def test_mrb33_skill_listed_in_product_root():
    assert "bobiverse-gitjobs" in list_skill_names(ROOT)


def test_mrb33_grok_and_catalog_skill_md_identical():
    assert GROK.is_file() and CATALOG.is_file()
    assert GROK.read_text(encoding="utf-8-sig") == CATALOG.read_text(encoding="utf-8-sig")


def test_mrb33_meta_name_matches_skill():
    meta = json.loads(META.read_text(encoding="utf-8"))
    assert meta["name"] == "bobiverse-gitjobs"


def test_mrb33_dag_includes_gitjobs_node():
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    ids = {n["id"] for n in dag.get("nodes", [])}
    assert "skill:bobiverse-gitjobs" in ids


def test_mrb33_gitjobs_skill_no_credential_assignment():
    text = GROK.read_text(encoding="utf-8-sig")
    assert not re.search(r"(?i)password\s*=", text)
    assert "No SQL password" in text
    assert "BOB_GITJOBS_SERVER" in text
    assert "Do not store focus as a job" in text
    assert "SimonBarnett/jeeves-mcp" in text
    assert "SimonBarnett/bobiverse" in text