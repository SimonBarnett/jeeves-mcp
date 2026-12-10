"""FR #172: test-agent-skills CI must watch apps/mcp-host and run UI hostile pytest pins."""
from __future__ import annotations

import subprocess
import sys
from pathlib import Path

import pytest

from agent_skills import product_root

ROOT = product_root()
WORKFLOW = ROOT / ".github" / "workflows" / "test-agent-skills.yml"
PIN_TOOL = ROOT / "tools" / "mcp_host_ui_pytest_pins.py"


@pytest.fixture(scope="module")
def workflow_text() -> str:
    assert WORKFLOW.is_file(), "test-agent-skills.yml must exist"
    return WORKFLOW.read_text(encoding="utf-8-sig")


def test_fr172_workflow_watches_mcp_host_paths(workflow_text: str) -> None:
    assert "apps/mcp-host/**" in workflow_text, (
        "workflow paths must include apps/mcp-host/** so SiteFrame edits trigger pytest gates"
    )


def test_fr172_workflow_runs_mcp_host_ui_pytest_pins(workflow_text: str) -> None:
    assert "mcp_host_ui_pytest_pins.py" in workflow_text.replace("\\", "/"), (
        "CI must expand mcp-host UI pytest pins via tools/mcp_host_ui_pytest_pins.py"
    )
    lines = [ln.strip() for ln in workflow_text.splitlines() if ln.strip().startswith("- run:")]
    pytest_runs = [ln for ln in lines if "pytest" in ln.lower()]
    assert pytest_runs, "workflow must include a pytest - run: step"
    joint = "\n".join(pytest_runs).replace("\\", "/")
    assert "test_fr172_ci_test_agent_skills_mcp_host_scope.py" in joint


def test_fr172_mcp_host_ui_pin_tool_lists_regression_modules() -> None:
    assert PIN_TOOL.is_file()
    proc = subprocess.run(
        [sys.executable, str(PIN_TOOL)],
        cwd=ROOT,
        capture_output=True,
        text=True,
        check=True,
    )
    listed = {ln.strip() for ln in proc.stdout.splitlines() if ln.strip()}
    required = {
        "tests/test_mrb166_hostile_mcp_link_readability.py",
        "tests/test_mrb168_hostile_siteframe_home_fleet.py",
    }
    assert required <= listed, f"missing regression pins in tool output: {listed!r}"