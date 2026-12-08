"""MRB #138: harvest tip pins offered_to nick must not get !assign for same row."""
from __future__ import annotations

from agent_skills import product_root, skill_path

BOOK = "harvest-agent-skills"
ANCHOR = "harvest-tip:intake-in_c708110adad34842"
NEEDLE = (
    "idle_seats must not !assign a row whose offered_to nick is already doing "
    "that job. Chair bridge is FR #14075. Unauthenticated GitHub 403 is EXIT 2, "
    "not NO_INSTALL."
)
CATALOG = (
    product_root()
    / "apps"
    / "mcp-host"
    / "catalog"
    / BOOK
    / "SKILL.md"
)


def test_mrb138_harvest_lesson_anchor_and_phrase():
    text = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert ANCHOR in text
    assert NEEDLE in text
    assert text.index(ANCHOR) < text.index(NEEDLE) < text.index("<!-- harvest-lessons-eof -->")


def test_mrb138_grok_and_catalog_harvest_skill_identical():
    grok = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert CATALOG.is_file()
    assert grok == CATALOG.read_text(encoding="utf-8-sig")