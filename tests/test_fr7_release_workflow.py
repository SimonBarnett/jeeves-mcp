"""FR-F #7: GitHub Release ships JeevesAgent.exe + sha256 sidecar (vision S6)."""
from __future__ import annotations

from pathlib import Path

import pytest

from agent_skills import product_root

ROOT = product_root()
WORKFLOW = ROOT / ".github" / "workflows" / "release-jeeves-agent.yml"
FUNCTIONAL = ROOT / "docs" / "functional-spec.md"


@pytest.fixture(scope="module")
def workflow_text() -> str:
    assert WORKFLOW.is_file(), "release-jeeves-agent.yml must exist"
    return WORKFLOW.read_text(encoding="utf-8-sig")


def test_release_workflow_triggers_on_version_tags(workflow_text: str) -> None:
    assert 'tags:' in workflow_text
    assert '"v*"' in workflow_text or "'v*'" in workflow_text


def test_release_workflow_publishes_win_x64_self_contained(workflow_text: str) -> None:
    assert "launcher/JeevesAgent.csproj" in workflow_text
    assert "win-x64" in workflow_text
    assert "--self-contained true" in workflow_text


def test_release_workflow_builds_and_uploads_named_assets(workflow_text: str) -> None:
    assert "release/JeevesAgent.exe" in workflow_text
    assert "JeevesAgent.exe.sha256" in workflow_text
    assert "gh release create" in workflow_text


def test_release_workflow_verifies_sha256_sidecar(workflow_text: str) -> None:
    assert "Get-FileHash" in workflow_text
    assert "SHA-256 sidecar verification failed" in workflow_text
    assert 'JeevesAgent.exe"' in workflow_text or "JeevesAgent.exe" in workflow_text


def test_release_notes_point_at_vision_and_vendor_path(workflow_text: str) -> None:
    assert "docs/vision.md" in workflow_text
    assert r"vendor\jeeves" in workflow_text or "vendor\\jeeves" in workflow_text


def test_functional_spec_documents_vendor_sha256_sidecar() -> None:
    text = FUNCTIONAL.read_text(encoding="utf-8-sig")
    assert "JeevesAgent.exe.sha256" in text