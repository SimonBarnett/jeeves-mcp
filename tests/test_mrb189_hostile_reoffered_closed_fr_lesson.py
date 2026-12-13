"""MRB #189: harvest tip pins re-offered closed FR verify-main playbook."""
from __future__ import annotations

from agent_skills import product_root, skill_path

BOOK = "harvest-agent-skills"
ANCHOR = "harvest-tip:intake-in_6a6fcf1813d7473a"
NEEDLE = (
    "Re-offered closed FR: verify origin/main and DONE with merged implement PR URL"
)
CATALOG = (
    product_root()
    / "apps"
    / "mcp-host"
    / "catalog"
    / BOOK
    / "SKILL.md"
)


def test_mrb189_harvest_lesson_anchor_and_phrase():
    text = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert ANCHOR in text
    assert NEEDLE in text
    assert text.index(ANCHOR) < text.index(NEEDLE) < text.index("<!-- harvest-lessons-eof -->")


def test_mrb189_grok_and_catalog_harvest_skill_identical():
    grok = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert CATALOG.is_file()
    assert grok == CATALOG.read_text(encoding="utf-8-sig")