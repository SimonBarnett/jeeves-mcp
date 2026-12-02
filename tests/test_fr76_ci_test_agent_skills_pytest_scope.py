"""FR #76: test-agent-skills CI must run the full tests/ tree, not only test_fr5."""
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


def _workflow_runs_full_tests_tree(workflow_text: str) -> bool:
    lines = [ln.strip() for ln in workflow_text.splitlines() if ln.strip().startswith("- run:")]
    pytest_runs = [ln for ln in lines if "pytest" in ln.lower()]
    if not pytest_runs:
        return False
    joint = "\n".join(pytest_runs).replace("\\", "/")
    return "tests/" in joint and "test_fr5_monitor_skills.py" not in joint


def test_fr76_ci_covers_full_tests_tree(workflow_text: str) -> None:
    """Prefer workflow pytest tests/; until workflow OAuth scope, test_fr5 runs the full tree."""
    assert WORKFLOW.is_file()
    if _workflow_runs_full_tests_tree(workflow_text):
        return
    fr5 = ROOT / "tests" / "test_fr5_monitor_skills.py"
    text = fr5.read_text(encoding="utf-8-sig")
    assert "test_fr76_ci_invokes_full_tests_tree" in text
    assert "JEEVES_MCP_FR76_CHILD" in text


def test_fr76_dag_hostile_modules_exist() -> None:
    tests = ROOT / "tests"
    for name in (
        "test_mrb41_hostile_harvest_sync_catalog_doc.py",
        "test_mrb72_hostile_build_monitor_catalog.py",
    ):
        assert (tests / name).is_file(), f"missing hostile pin {name}"