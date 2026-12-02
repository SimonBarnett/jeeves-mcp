"""FR #49: bobiverse-jeeves-agent-service-password synced to MCP catalog and DAG."""
from __future__ import annotations

import json
import re
from pathlib import Path

from agent_skills import list_skill_names, product_root

ROOT = product_root()
SKILL = "bobiverse-jeeves-agent-service-password"
GROK = ROOT / ".grok" / "skills" / SKILL / "SKILL.md"
CATALOG = ROOT / "apps" / "mcp-host" / "catalog" / SKILL / "SKILL.md"
META = ROOT / "apps" / "mcp-host" / "catalog" / SKILL / "meta.json"
DAG = ROOT / "apps" / "mcp-host" / "data" / "dag.json"


def test_fr49_skill_listed_in_product_root():
    assert SKILL in list_skill_names(ROOT)


def test_fr49_grok_and_catalog_skill_md_identical():
    assert GROK.is_file() and CATALOG.is_file()
    assert GROK.read_text(encoding="utf-8-sig") == CATALOG.read_text(encoding="utf-8-sig")


def test_fr49_meta_name_matches_skill():
    meta = json.loads(META.read_text(encoding="utf-8"))
    assert meta["name"] == SKILL


def test_fr49_dag_includes_service_password_node():
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    ids = {n["id"] for n in dag.get("nodes", [])}
    assert f"skill:{SKILL}" in ids


def test_fr49_dag_service_password_depends_on_install():
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    edges = dag.get("edges", [])
    assert {
        "from": f"skill:{SKILL}",
        "to": "skill:bobiverse-jeeves-agent-install",
        "rel": "depends_on",
    } in edges


def test_fr49_skill_no_credential_assignment():
    text = GROK.read_text(encoding="utf-8-sig")
    assert not re.search(r"(?i)password\s*=", text)
    assert "Never put a password" in text
    assert "Complete-BobiverseServiceLogon.ps1" in text
    assert "SimonBarnett/jeeves-mcp" in text