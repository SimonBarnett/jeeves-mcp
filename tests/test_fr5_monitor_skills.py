"""FR-D #5: monitor skills live under jeeves-mcp product root; intake split preserved."""
from __future__ import annotations

import os
import re
import subprocess
import sys
from pathlib import Path

import pytest

from agent_skills import product_root, resolve_monitor_start, skill_path

ROOT = product_root()
AGENTS = ROOT / "AGENTS.md"
MONITOR_START = skill_path(ROOT, "monitor-start")
MONITOR_PLAYBOOK = skill_path(ROOT, "bobiverse-jeeves-monitor")
INCIDENT = skill_path(ROOT, "jeeves-agent-incident-report")
HARVEST = skill_path(ROOT, "harvest-agent-skills")

JEEVES_INSTALL = Path(r"C:\ai\jeeves")
INVOKE_CHECK = JEEVES_INSTALL / "scripts" / "Invoke-JeevesMonitorCheck.ps1"


def test_resolve_monitor_start_under_product_root():
    path = resolve_monitor_start(ROOT)
    assert path == MONITOR_START
    assert path.is_file()
    text = path.read_text(encoding="utf-8-sig")
    assert text.startswith("---")
    assert "name: monitor-start" in text


@pytest.mark.parametrize(
    "rel",
    [
        ".grok/skills/monitor-start/SKILL.md",
        ".grok/skills/bobiverse-jeeves-monitor/SKILL.md",
    ],
)
def test_core_monitor_skill_files_exist(rel: str):
    assert (ROOT / rel).is_file()


def test_agents_first_turn_runs_monitor_start_now():
    text = AGENTS.read_text(encoding="utf-8-sig")
    assert "monitor-start" in text
    assert re.search(r"(?i)on start.*monitor-start|run the `?monitor-start`? skill", text)
    assert ".grok" in text and "skills" in text
    assert "SimonBarnett/jeeves-mcp" in text
    assert "SimonBarnett/bobiverse" in text


def test_intake_split_in_monitor_start_and_incident_skill():
    start = MONITOR_START.read_text(encoding="utf-8-sig")
    incident = INCIDENT.read_text(encoding="utf-8-sig")
    for blob in (start, incident, HARVEST.read_text(encoding="utf-8-sig")):
        assert "SimonBarnett/jeeves-mcp" in blob
        assert "SimonBarnett/bobiverse" in blob


def test_monitor_start_points_at_chair_scripts():
    text = MONITOR_START.read_text(encoding="utf-8-sig")
    assert "Invoke-JeevesMonitorCheck" in text
    assert "Test-JeevesMonitor" in text
    assert "<ai root>\\jeeves" in text or "jeeves\\scripts" in text
    assert "bobiverse-jeeves-monitor" in text


@pytest.mark.skipif(
    not INVOKE_CHECK.is_file(),
    reason="composed jeeves install not present on this host",
)
def test_invoke_jeeves_monitor_check_exists_on_fleet_jeeves_install():
    assert INVOKE_CHECK.is_file()
    probe = JEEVES_INSTALL / "scripts" / "Test-JeevesMonitorHealth.ps1"
    assert probe.is_file()


def test_monitor_playbook_cast_iron_chair_fr():
    text = MONITOR_PLAYBOOK.read_text(encoding="utf-8-sig").lower()
    assert "chair" in text and "not" in text and "worker" in text
    assert "ircjeeves" in text
    assert "monitor-start" in text


def test_no_top_level_skills_folder_claim():
    text = MONITOR_START.read_text(encoding="utf-8-sig").lower()
    assert ".grok" in text
    assert "no top-level" in text or "there is **no** top-level" in text


def test_fr76_ci_invokes_full_tests_tree() -> None:
    """When fleet OAuth lacks workflow scope, CI may pin only this file; still run full tests/."""
    if os.environ.get("JEEVES_MCP_FR76_CHILD") == "1":
        return
    env = {**os.environ, "JEEVES_MCP_FR76_CHILD": "1"}
    proc = subprocess.run(
        [sys.executable, "-m", "pytest", "tests/", "-q"],
        cwd=ROOT,
        env=env,
        capture_output=True,
        text=True,
    )
    assert proc.returncode == 0, proc.stdout + proc.stderr