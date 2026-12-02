"""FR #97: cloud fleet GH_TOKEN may lack GitHub workflow scope (403 on .github/workflows)."""
from __future__ import annotations

from pathlib import Path

import pytest

from agent_skills import product_root, skill_path

ROOT = product_root()
WORKFLOW = ROOT / ".github" / "workflows" / "test-agent-skills.yml"
FR5 = ROOT / "tests" / "test_fr5_monitor_skills.py"
FR76 = ROOT / "tests" / "test_fr76_ci_test_agent_skills_pytest_scope.py"
FR_FILING = skill_path(ROOT, "bobiverse-jeeves-agent-fr-filing")
HARVEST = skill_path(ROOT, "harvest-agent-skills")

NEEDLE_FR97 = "workflow scope"
NEEDLE_CHILD = "JEEVES_MCP_FR76_CHILD"


@pytest.fixture(scope="module")
def workflow_text() -> str:
    assert WORKFLOW.is_file()
    return WORKFLOW.read_text(encoding="utf-8-sig")


def test_fr97_ci_workflow_may_pin_test_fr5_without_scope(workflow_text: str) -> None:
    """Until workflow scope exists, CI may keep test_fr5 only; full-tree coverage is delegated."""
    assert "test_fr5_monitor_skills.py" in workflow_text
    assert FR76.is_file()
    assert FR5.is_file()
    fr5 = FR5.read_text(encoding="utf-8-sig")
    assert "test_fr76_ci_invokes_full_tests_tree" in fr5
    assert NEEDLE_CHILD in fr5


def test_fr97_fr_filing_skill_documents_workflow_scope_limit() -> None:
    text = FR_FILING.read_text(encoding="utf-8-sig")
    assert NEEDLE_FR97 in text.lower()
    assert ".github/workflows" in text


def test_fr97_harvest_lesson_documents_fr76_subprocess_fallback() -> None:
    text = HARVEST.read_text(encoding="utf-8-sig")
    assert NEEDLE_CHILD in text
    assert "test_fr5" in text