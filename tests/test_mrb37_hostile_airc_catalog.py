"""MRB #37: bobiverse-jeeves-agent-airc skill synced to MCP catalog and DAG."""
from __future__ import annotations

import json
import re
from pathlib import Path

from agent_skills import list_skill_names, product_root

ROOT = product_root()
GROK = ROOT / ".grok" / "skills" / "bobiverse-jeeves-agent-airc" / "SKILL.md"
CATALOG = ROOT / "apps" / "mcp-host" / "catalog" / "bobiverse-jeeves-agent-airc" / "SKILL.md"
META = ROOT / "apps" / "mcp-host" / "catalog" / "bobiverse-jeeves-agent-airc" / "meta.json"
DAG = ROOT / "apps" / "mcp-host" / "data" / "dag.json"


def test_mrb37_skill_listed_in_product_root():
    assert "bobiverse-jeeves-agent-airc" in list_skill_names(ROOT)


def test_mrb37_grok_and_catalog_skill_md_identical():
    assert GROK.is_file() and CATALOG.is_file()
    assert GROK.read_text(encoding="utf-8-sig") == CATALOG.read_text(encoding="utf-8-sig")


def test_mrb37_meta_name_matches_skill():
    meta = json.loads(META.read_text(encoding="utf-8"))
    assert meta["name"] == "bobiverse-jeeves-agent-airc"


def test_mrb37_dag_includes_airc_node():
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    ids = {n["id"] for n in dag.get("nodes", [])}
    assert "skill:bobiverse-jeeves-agent-airc" in ids


def test_mrb37_airc_skill_no_credential_assignment():
    text = GROK.read_text(encoding="utf-8-sig")
    assert not re.search(r"(?i)password\s*=", text)
    assert "Never put a token" in text
    assert "Invoke-AircRemote.ps1" in text
    assert "airc-service-net" in text
    assert "SimonBarnett/jeeves-mcp" in text
    assert "SimonBarnett/bobiverse" in text