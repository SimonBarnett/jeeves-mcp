"""FR-G #8: legacy monitor paths documented; JeevesAgent.exe is the supported start."""
from __future__ import annotations

import re
from pathlib import Path

import pytest

from agent_skills import product_root, skill_path

ROOT = product_root()
README = ROOT / "README.md"
LEGACY = ROOT / "docs" / "legacy-monitor-start.md"
FUNCTIONAL = ROOT / "docs" / "functional-spec.md"
MONITOR_START = skill_path(ROOT, "monitor-start")
MONITOR_PLAYBOOK = skill_path(ROOT, "bobiverse-jeeves-monitor")

LEGACY_MARKERS = (
    "bob-worker --mode monitor",
    "j:",
    "Start-Jeeves-Monitor",
)


def test_readme_supported_start_is_jeeves_agent_exe():
    text = README.read_text(encoding="utf-8-sig")
    assert "**Supported start path:**" in text
    assert re.search(r"Supported start path:.*JeevesAgent\.exe", text, re.I | re.S)


def test_legacy_monitor_start_doc_exists_and_redirects():
    assert LEGACY.is_file()
    text = LEGACY.read_text(encoding="utf-8-sig")
    assert "JeevesAgent.exe" in text
    for marker in LEGACY_MARKERS:
        assert marker in text
    assert "legacy" in text.lower()
    assert "vendor" in text.lower() or "release" in text.lower()


def test_readme_and_functional_spec_link_legacy_doc():
    readme = README.read_text(encoding="utf-8-sig")
    assert "legacy-monitor-start.md" in readme
    functional = FUNCTIONAL.read_text(encoding="utf-8-sig")
    assert "legacy-monitor-start.md" in functional


@pytest.mark.parametrize(
    "skill_path_obj",
    [MONITOR_START, MONITOR_PLAYBOOK],
)
def test_monitor_skills_cross_link_legacy_redirect(skill_path_obj: Path):
    text = skill_path_obj.read_text(encoding="utf-8-sig")
    assert "JeevesAgent.exe" in text
    assert "legacy-monitor-start.md" in text