"""MRB #98: harvest tips pin workflow-scope MRB gates and FR76/test_fr5 fallback."""
from __future__ import annotations

from agent_skills import product_root, skill_path

BOOK = "harvest-agent-skills"
ANCHOR_WORKFLOW = "harvest-tip:intake-in_363eb5c2a17a47e3"
NEEDLE_WORKFLOW = (
    "Hostile workflow pins are FAIL until workflow file is pushable; "
    "verify gh pr files includes .github/workflows before trusting CI green"
)
ANCHOR_FR76 = "harvest-tip:intake-in_25d20c3d86174c85"
NEEDLE_FR76 = (
    "When fleet GH_TOKEN lacks workflow scope, fold FR76 into test_fr5 subprocess "
    "with JEEVES_MCP_FR76_CHILD guard; owner still lands pytest tests/ in YAML when scope exists"
)
CATALOG = (
    product_root()
    / "apps"
    / "mcp-host"
    / "catalog"
    / BOOK
    / "SKILL.md"
)
EOF = "<!-- harvest-lessons-eof -->"


def test_mrb98_workflow_pin_lesson_anchor_contiguous():
    text = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert ANCHOR_WORKFLOW in text
    assert NEEDLE_WORKFLOW in text
    assert text.index(ANCHOR_WORKFLOW) < text.index(NEEDLE_WORKFLOW) < text.index(EOF)


def test_mrb98_fr76_fallback_lesson_anchor_contiguous():
    text = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert ANCHOR_FR76 in text
    assert NEEDLE_FR76 in text
    assert text.index(ANCHOR_FR76) < text.index(NEEDLE_FR76) < text.index(EOF)


def test_mrb98_grok_and_catalog_harvest_skill_identical():
    grok = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert CATALOG.is_file()
    assert grok == CATALOG.read_text(encoding="utf-8-sig")