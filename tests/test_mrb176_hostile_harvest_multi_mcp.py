"""MRB #176: /harvest runs every loaded MCP harvest skill; catalog meta matches frontmatter."""
from __future__ import annotations

import json
import re
from pathlib import Path

from agent_skills import product_root

ROOT = product_root()
HARVEST_GROK = ROOT / ".grok" / "skills" / "harvest-agent-skills" / "SKILL.md"
HARVEST_CATALOG = ROOT / "apps" / "mcp-host" / "catalog" / "harvest-agent-skills" / "SKILL.md"
META = ROOT / "apps" / "mcp-host" / "catalog" / "harvest-agent-skills" / "meta.json"

MULTI_MCP_WINDOW = (
    "When bob-mcp, plan-mcp, or priority-mcp is also loaded, run each of those harvest skills "
    "in the same turn. Each filing uses that MCP's own `-Repo`. Do not stop after the first intake."
)


def _frontmatter_description(text: str) -> str:
    m = re.search(
        r"^description:\s*>\s*\n((?:\s+.+\n?)+)",
        text,
        re.MULTILINE,
    )
    assert m, "missing description block in frontmatter"
    folded = re.sub(r"\s+", " ", "".join(m.group(1).splitlines())).strip()
    return folded


def test_mrb176_harvest_grok_and_catalog_skill_identical():
    grok = HARVEST_GROK.read_text(encoding="utf-8")
    catalog = HARVEST_CATALOG.read_text(encoding="utf-8")
    assert grok == catalog, ".grok and catalog harvest SKILL.md must match after sync-catalog"


def test_mrb176_multi_mcp_harvest_section_contiguous():
    text = HARVEST_GROK.read_text(encoding="utf-8")
    assert MULTI_MCP_WINDOW in text
    assert "-Kind fr" in text or "Kind fr" in text
    assert "feature requests" in text.lower() or "feature request" in text.lower()


def test_mrb176_catalog_meta_description_matches_frontmatter():
    skill = HARVEST_GROK.read_text(encoding="utf-8")
    meta = json.loads(META.read_text(encoding="utf-8"))
    assert meta["description"] == _frontmatter_description(skill)