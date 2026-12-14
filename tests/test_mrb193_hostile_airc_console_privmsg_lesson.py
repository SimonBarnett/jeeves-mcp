"""MRB #193: harvest tip pins airc console ear PRIVMSG pacing playbook."""
from __future__ import annotations

from agent_skills import product_root, skill_path

BOOK = "harvest-agent-skills"
ANCHOR = "harvest-tip:intake-in_85b747ae273f4284"
NEEDLE = (
    "When driving {machine}_console through the bob ear, send one PRIVMSG and wait "
    "for DONE. A second line while the shell is still emitting is rejected with "
    "busy: prior shell still emitting. Poll for out id= and DONE, not the first "
    "early DONE ack. Keep each body at or under 400 bytes."
)
CATALOG = (
    product_root()
    / "apps"
    / "mcp-host"
    / "catalog"
    / BOOK
    / "SKILL.md"
)


def test_mrb193_harvest_lesson_anchor_and_phrase():
    text = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert ANCHOR in text
    assert NEEDLE in text
    assert text.index(ANCHOR) < text.index(NEEDLE) < text.index("<!-- harvest-lessons-eof -->")


def test_mrb193_grok_and_catalog_harvest_skill_identical():
    grok = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert CATALOG.is_file()
    assert grok == CATALOG.read_text(encoding="utf-8-sig")