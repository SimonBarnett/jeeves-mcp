"""MRB #188: harvest tip pins non-chair shop-wire ghost PID monitor playbook."""
from __future__ import annotations

from agent_skills import product_root, skill_path

BOOK = "harvest-agent-skills"
ANCHOR = "harvest-tip:intake-in_ens_6d05ea631f8e"
NEEDLE = (
    "Non-chair idle_seats may still shop-wire CLOSED ghost PID rows; prefer live "
    "/bob/v1/report Cursor nicks + flamingo ear shop-wire when walrus cmd-trace "
    "is mute; never assign plan-mcp without local checkout; never offer held "
    "fr-digest children."
)
CATALOG = (
    product_root()
    / "apps"
    / "mcp-host"
    / "catalog"
    / BOOK
    / "SKILL.md"
)


def test_mrb188_harvest_lesson_anchor_and_phrase():
    text = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert ANCHOR in text
    assert NEEDLE in text
    assert text.index(ANCHOR) < text.index(NEEDLE) < text.index("<!-- harvest-lessons-eof -->")


def test_mrb188_grok_and_catalog_harvest_skill_identical():
    grok = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert CATALOG.is_file()
    assert grok == CATALOG.read_text(encoding="utf-8-sig")