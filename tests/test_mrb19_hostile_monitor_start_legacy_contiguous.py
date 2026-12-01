"""MRB #19: contiguous legacy redirect line in monitor-start skill (hostile pin)."""
from __future__ import annotations

from agent_skills import product_root, skill_path

MONITOR_START = skill_path(product_root(), "monitor-start")

LEGACY_SENTENCE = (
    "`bob-worker --mode monitor` or `j:` — legacy: `docs/legacy-monitor-start.md`"
)


def test_monitor_start_legacy_redirect_phrase_contiguous():
    text = MONITOR_START.read_text(encoding="utf-8-sig")
    assert LEGACY_SENTENCE in text