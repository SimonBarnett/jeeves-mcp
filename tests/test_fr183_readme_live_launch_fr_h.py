"""FR #183: README must not claim live LaunchWithLifecycle tails inbound-transcript."""
from __future__ import annotations

import re
from pathlib import Path

from agent_skills import product_root

ROOT = product_root()
README = ROOT / "README.md"
PROGRAM = ROOT / "launcher" / "Program.cs"

STALE_LIVE_TAIL = re.compile(
    r"FR-H lifecycle \(in-process\):\*\* tails `inbound-transcript\.log`",
)


def _launch_with_lifecycle_block(source: str) -> str:
    marker = "static int LaunchWithLifecycle"
    start = source.find(marker)
    assert start >= 0, "LaunchWithLifecycle missing from Program.cs"
    next_static = source.find("\n    static ", start + 1)
    assert next_static > start, "could not bound LaunchWithLifecycle"
    return source[start:next_static]


def test_program_live_launch_does_not_compose_agent_lifecycle():
    block = _launch_with_lifecycle_block(PROGRAM.read_text(encoding="utf-8"))
    assert "AgentLifecycle" not in block
    assert "WaitForExit()" in block


def test_readme_fr_h_matches_live_launch_not_in_process_tail():
    readme = README.read_text(encoding="utf-8-sig")
    assert STALE_LIVE_TAIL.search(readme) is None
    assert "--self-test-lifecycle" in readme
    assert "same console" in readme.casefold()