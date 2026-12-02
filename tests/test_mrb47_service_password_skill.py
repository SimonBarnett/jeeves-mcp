"""MRB #47 hostile pin: service logon password skill frontmatter and safety rails."""
from __future__ import annotations

import json
import re
from pathlib import Path

from agent_skills import list_skill_names, product_root, skill_path

SKILL = "bobiverse-jeeves-agent-service-password"
ROOT = product_root()
GROK = ROOT / ".grok" / "skills" / SKILL / "SKILL.md"
CATALOG = ROOT / "apps" / "mcp-host" / "catalog" / SKILL / "SKILL.md"
META = ROOT / "apps" / "mcp-host" / "catalog" / SKILL / "meta.json"
DAG = ROOT / "apps" / "mcp-host" / "data" / "dag.json"


def test_skill_file_and_frontmatter_name_matches_folder():
    root = product_root()
    path = skill_path(root, SKILL)
    assert path.is_file()
    folder = path.parent.name
    text = path.read_text(encoding="utf-8-sig")
    assert text.startswith("---")
    m = re.search(r"^name:\s*(\S+)\s*$", text, re.MULTILINE)
    assert m, "missing name: in frontmatter"
    assert m.group(1) == folder == SKILL


def test_skill_lists_password_paths_without_secret_material():
    text = skill_path(product_root(), SKILL).read_text(encoding="utf-8-sig")
    assert "Never put a password" in text or "Never" in text
    assert "Complete-BobiverseServiceLogon.ps1" in text
    assert "BOBIVERSE_SERVICE_PASSWORD" in text
    assert "service.cred" in text
    # No literal assignment of a secret value
    assert not re.search(r"(?i)password\s*[:=]\s*['\"][^'\"]{8,}", text)
    assert "ghp_" not in text and "github_pat_" not in text


def test_list_skill_names_includes_service_password_book():
    names = list_skill_names(product_root())
    assert SKILL in names


def test_mrb47_grok_and_catalog_skill_md_identical():
    assert GROK.is_file() and CATALOG.is_file()
    assert GROK.read_text(encoding="utf-8-sig") == CATALOG.read_text(encoding="utf-8-sig")


def test_mrb47_meta_name_matches_skill():
    meta = json.loads(META.read_text(encoding="utf-8"))
    assert meta["name"] == SKILL


def test_mrb47_dag_includes_service_password_node():
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    ids = {n["id"] for n in dag.get("nodes", [])}
    assert f"skill:{SKILL}" in ids


def test_mrb47_dag_depends_on_install():
    dag = json.loads(DAG.read_text(encoding="utf-8"))
    edges = {
        (e["from"], e["to"])
        for e in dag.get("edges", [])
        if e.get("rel") == "depends_on"
    }
    assert (f"skill:{SKILL}", "skill:bobiverse-jeeves-agent-install") in edges