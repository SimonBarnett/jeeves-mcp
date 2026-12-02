"""MRB #40: harvest-agent-skills late merged-promote MRB lesson (hostile pin)."""
from __future__ import annotations

from agent_skills import product_root, skill_path

BOOK = "harvest-agent-skills"
ANCHOR = "harvest-tip:intake-in_ens_11896e2353e1"
NEEDLE = (
    "Late MRB on already-merged promote PR: verify on main worktree, "
    "gate exit 2 expected, board @ original head SHA"
)
CATALOG = (
    product_root()
    / "apps"
    / "mcp-host"
    / "catalog"
    / BOOK
    / "SKILL.md"
)


def test_mrb40_harvest_lesson_anchor_and_phrase():
    text = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert ANCHOR in text
    assert NEEDLE in text
    assert text.index(ANCHOR) < text.index(NEEDLE) < text.index("<!-- harvest-lessons-eof -->")


def test_mrb40_grok_and_catalog_harvest_skill_identical():
    grok = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert CATALOG.is_file()
    assert grok == CATALOG.read_text(encoding="utf-8-sig")