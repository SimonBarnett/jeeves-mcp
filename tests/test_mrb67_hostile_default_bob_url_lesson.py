"""MRB #67: harvest tip pins DefaultBobUrl / bootstrap fatality launcher checklist."""
from __future__ import annotations

from agent_skills import product_root, skill_path

BOOK = "harvest-agent-skills"
ANCHOR = "harvest-tip:intake-in_ens_fdf28433e2da"
NEEDLE = (
    "When changing DefaultBobUrl or bootstrap fatality, update LauncherFrCTests "
    "and functional-spec in the same PR as the product change."
)
CATALOG = (
    product_root()
    / "apps"
    / "mcp-host"
    / "catalog"
    / BOOK
    / "SKILL.md"
)


def test_mrb67_harvest_lesson_anchor_and_phrase():
    text = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert ANCHOR in text
    assert NEEDLE in text
    assert text.index(ANCHOR) < text.index(NEEDLE) < text.index("<!-- harvest-lessons-eof -->")


def test_mrb67_grok_and_catalog_harvest_skill_identical():
    grok = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert CATALOG.is_file()
    assert grok == CATALOG.read_text(encoding="utf-8-sig")