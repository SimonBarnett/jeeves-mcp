"""FR #93: test-agent-skills CI must run FR93 cursor pins and watch .cursor/**."""
from __future__ import annotations

from pathlib import Path

import pytest

from agent_skills import product_root

ROOT = product_root()
WORKFLOW = ROOT / ".github" / "workflows" / "test-agent-skills.yml"


@pytest.fixture(scope="module")
def workflow_text() -> str:
    assert WORKFLOW.is_file(), "test-agent-skills.yml must exist"
    return WORKFLOW.read_text(encoding="utf-8-sig")


def test_fr93_workflow_includes_cursor_paths(workflow_text: str) -> None:
    assert ".cursor/**" in workflow_text, (
        "workflow paths must include .cursor/** so mcp.json edits trigger CI"
    )


def test_fr93_workflow_runs_cursor_skill_dag_tests(workflow_text: str) -> None:
    lines = [ln.strip() for ln in workflow_text.splitlines() if ln.strip().startswith("- run:")]
    pytest_runs = [ln for ln in lines if "pytest" in ln.lower()]
    assert pytest_runs, "workflow must include a pytest step"
    joint = "\n".join(pytest_runs)
    assert "test_fr93_cursor_skill_dag_mcp.py" in joint.replace("\\", "/"), (
        "CI must run test_fr93_cursor_skill_dag_mcp.py (not only test_fr5)"
    )


def test_fr93_cursor_skill_dag_module_exists() -> None:
    assert (ROOT / "tests" / "test_fr93_cursor_skill_dag_mcp.py").is_file()