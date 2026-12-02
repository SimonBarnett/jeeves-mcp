"""FR #49: bobiverse-jeeves-agent-service-password synced to MCP catalog and DAG."""
from __future__ import annotations

import json
import re
from pathlib import Path

from agent_skills import list_skill_names, product_root

ROOT = product_root()
GROK = ROOT / ".grok" / "skills" / "bobiverse-jeeves-agent-service-password" / "SKILL.md"
CATALOG = (
    ROOT
    / "apps"
    / "mcp-host"
    / "catalog"
    / "bobiverse-jeeves-agent-service-password"
    / "SKILL.md"
)
META = (
    ROOT
    / "apps"
    / "mcp-host"
    / "catalog"
    / "bobiverse-jeeves-agent-service-password"
    / "meta.json"
)
DAG = ROOT / "apps" / "mcp-host" / "data" / "dag.json"


def test_fr49_skill_listed_in_product_root():
    assert "bobiverse-jeeves-agent-service-password" in list_skill_names(ROOT)


def test_fr49_grok_and_catalog_skill_md_identical():
    assert GROK.is_file() and CATALOG.is_file()
    assert GROK.read_text(encoding="utf-8-sig") == CATALOG.read_text(encoding="utf-8-sig")


def test_fr49_meta_name_matches_skill():
    meta = json.loads(META.read_text(encoding="utf-8"))
    assert meta["name"] == "bobiverse-jeeves-agent-service-password"


def test_fr49_dag_includes_service_password_node():
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    ids = {n["id"] for n in dag.get("nodes", [])}
    assert "skill:bobiverse-jeeves-agent-service-password" in ids


def test_fr49_dag_pins_service_password_depends_on_install():
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    edges = dag.get("edges", [])
    assert any(
        e.get("from") == "skill:bobiverse-jeeves-agent-service-password"
        and e.get("to") == "skill:bobiverse-jeeves-agent-install"
        and e.get("rel") == "depends_on"
        for e in edges
    ), f"expected service-password->install edge; got {edges!r}"


def test_fr49_service_password_skill_no_credential_assignment():
    text = GROK.read_text(encoding="utf-8-sig")
    assert not re.search(r"(?i)password\s*=", text)
    assert "Never put a token" in text or "Never put a password" in text
    assert "Complete-BobiverseServiceLogon.ps1" in text
    assert "BOBIVERSE_SERVICE_PASSWORD" in text
    assert "SimonBarnett/jeeves-mcp" in text
    assert "SimonBarnett/bobiverse" in text