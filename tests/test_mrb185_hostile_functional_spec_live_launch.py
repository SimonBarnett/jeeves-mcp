"""MRB #185: functional-spec FR-H item 6 must document live vs hermetic lifecycle split."""
from __future__ import annotations

from pathlib import Path

from agent_skills import product_root

SPEC = product_root() / "docs" / "functional-spec.md"
NEEDLE = (
    "waits for exit without composing `AgentLifecycle` yet"
)


def test_functional_spec_fr_h_live_launch_without_agent_lifecycle():
    text = SPEC.read_text(encoding="utf-8-sig")
    assert NEEDLE in text
    assert "`--self-test-lifecycle`" in text