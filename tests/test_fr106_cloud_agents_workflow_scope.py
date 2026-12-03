"""FR #106: AGENTS.md documents cloud-seat workflow OAuth limits for test-agent-skills.yml."""
from __future__ import annotations

from pathlib import Path

import pytest

from agent_skills import product_root

ROOT = product_root()
AGENTS = ROOT / "AGENTS.md"
HANDOFF = ROOT / "docs" / "fr-106-test-agent-skills-workflow-fold.md"
WORKFLOW = ROOT / ".github" / "workflows" / "test-agent-skills.yml"


@pytest.fixture(scope="module")
def agents_text() -> str:
    assert AGENTS.is_file()
    return AGENTS.read_text(encoding="utf-8-sig")


def test_fr106_agents_cloud_seat_workflow_scope_section(agents_text: str) -> None:
    assert "## Cloud shop seats" in agents_text
    assert "FR #106" in agents_text
    assert "workflow" in agents_text.lower()
    assert "test-agent-skills.yml" in agents_text
    assert ".github/workflows" in agents_text
    assert "403" in agents_text or "refusing" in agents_text.lower()


def test_fr106_agents_omit_workflow_from_fr_tip(agents_text: str) -> None:
    lower = agents_text.lower()
    assert "omit" in lower
    assert "web editor" in lower or "operator" in lower


def test_fr106_agents_points_at_handoff_doc(agents_text: str) -> None:
    assert "docs/fr-106-test-agent-skills-workflow-fold.md" in agents_text


def test_fr106_handoff_doc_exists_and_names_workflow() -> None:
    assert HANDOFF.is_file(), "operator fold handoff doc required for UI / scoped push"
    text = HANDOFF.read_text(encoding="utf-8-sig")
    assert "test-agent-skills.yml" in text
    assert WORKFLOW.name in text
    assert "workflow scope" in text.lower() or "`workflow`" in text


def test_fr106_ci_runs_docs_or_fr76_full_tree_fallback() -> None:
    """Workflow may omit an explicit fr106 pin until OAuth has workflow scope (FR #97 / #106)."""
    workflow = WORKFLOW.read_text(encoding="utf-8-sig")
    if "test_fr106_cloud_agents_workflow_scope.py" in workflow:
        return
    fr5 = (ROOT / "tests" / "test_fr5_monitor_skills.py").read_text(encoding="utf-8-sig")
    assert "test_fr76_ci_invokes_full_tests_tree" in fr5
    assert "JEEVES_MCP_FR76_CHILD" in fr5