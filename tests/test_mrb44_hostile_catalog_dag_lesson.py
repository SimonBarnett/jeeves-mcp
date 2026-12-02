"""MRB #44: harvest tip pins catalog DAG MRB playbook before eof."""
from __future__ import annotations

from agent_skills import product_root, skill_path

BOOK = "harvest-agent-skills"
ANCHOR = "harvest-tip:intake-in_58778d4a6d1c4bb1"
NEEDLE = (
    "Before PASSing catalog DAG PRs, run sync locally and pin edge count plus "
    "gitjobs->harvest depends_on in pytest."
)


def test_mrb44_harvest_lesson_anchor_and_phrase():
    text = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert ANCHOR in text
    assert NEEDLE in text
    assert text.index(ANCHOR) < text.index(NEEDLE) < text.index("<!-- harvest-lessons-eof -->")