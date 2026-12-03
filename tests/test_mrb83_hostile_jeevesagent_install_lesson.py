"""MRB #83: harvest tips pin JeevesAgent monitor + vendor AGENTS.md install."""
from __future__ import annotations

from agent_skills import product_root, skill_path

BOOK = "harvest-agent-skills"
ANCHOR_MONITOR = "harvest-tip:intake-in_2813c5560bb246c9"
NEEDLE_MONITOR = (
    "JeevesAgent monitor seat: no grok -p (one turn then exit). Keep stdout on the console. "
    "Install the v* release exe only after the SHA-256 sidecar matches, "
    "at C:\\ai\\bob\\vendor\\jeeves\\JeevesAgent.exe. v1.0.1 is d9976c1."
)
ANCHOR_AGENTS = "harvest-tip:intake-in_55b09a0ccada4f69"
NEEDLE_AGENTS = (
    "Tray --root vendor\\jeeves\\jeeves-agent fatals when AGENTS.md is missing. "
    "An exe-only copy does that. Copy AGENTS.md into that folder in the same step as the exe "
    "(Install-JeevesAgentVendor.ps1)."
)
CATALOG = (
    product_root()
    / "apps"
    / "mcp-host"
    / "catalog"
    / BOOK
    / "SKILL.md"
)


def test_mrb83_harvest_lesson_anchors_and_phrases():
    text = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert ANCHOR_MONITOR in text
    assert NEEDLE_MONITOR in text
    assert ANCHOR_AGENTS in text
    assert NEEDLE_AGENTS in text
    eof = text.index("<!-- harvest-lessons-eof -->")
    assert text.index(ANCHOR_MONITOR) < text.index(NEEDLE_MONITOR) < eof
    assert text.index(ANCHOR_AGENTS) < text.index(NEEDLE_AGENTS) < eof


def test_mrb83_grok_and_catalog_harvest_skill_identical():
    grok = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert CATALOG.is_file()
    assert grok == CATALOG.read_text(encoding="utf-8-sig")