"""MRB #64: harvest tip pins bob-mcp URL launcher test checklist."""
from __future__ import annotations

from agent_skills import product_root, skill_path

BOOK = "harvest-agent-skills"
ANCHOR = "harvest-tip:intake-in_ens_e7556f3542e7"
NEEDLE = (
    "After bob-mcp URL change, update LauncherFrCTests catalog assertion and "
    "doctor non-fatal tests together before merge."
)
CATALOG = (
    product_root()
    / "apps"
    / "mcp-host"
    / "catalog"
    / BOOK
    / "SKILL.md"
)


def test_mrb64_harvest_lesson_anchor_and_phrase():
    text = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert ANCHOR in text
    assert NEEDLE in text
    assert text.index(ANCHOR) < text.index(NEEDLE) < text.index("<!-- harvest-lessons-eof -->")


def test_mrb64_grok_and_catalog_harvest_skill_identical():
    grok = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert CATALOG.is_file()
    assert grok == CATALOG.read_text(encoding="utf-8-sig")