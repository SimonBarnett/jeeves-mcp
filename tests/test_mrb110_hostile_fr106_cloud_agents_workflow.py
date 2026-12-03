"""MRB #110 / FR #106: AGENTS cloud workflow-scope playbook + CI fallback gate."""
from __future__ import annotations

from agent_skills import product_root, skill_path

ROOT = product_root()
AGENTS = ROOT / "AGENTS.md"
HANDOFF = ROOT / "docs" / "fr-106-test-agent-skills-workflow-fold.md"
PIN = ROOT / "tests" / "test_fr106_cloud_agents_workflow_scope.py"
FR_FILING_BOOK = "bobiverse-jeeves-agent-fr-filing"
FR_FILING = skill_path(ROOT, FR_FILING_BOOK)
FR_FILING_CATALOG = (
    ROOT / "apps" / "mcp-host" / "catalog" / FR_FILING_BOOK / "SKILL.md"
)


def test_mrb110_fr106_module_pins_docs_and_ci_gate():
    text = PIN.read_text(encoding="utf-8-sig")
    for name in (
        "test_fr106_agents_cloud_seat_workflow_scope_section",
        "test_fr106_agents_omit_workflow_from_fr_tip",
        "test_fr106_agents_points_at_handoff_doc",
        "test_fr106_handoff_doc_exists_and_names_workflow",
        "test_fr106_ci_runs_docs_or_fr76_full_tree_fallback",
    ):
        assert name in text


def test_mrb110_agents_documents_workflow_scope_without_secrets():
    text = AGENTS.read_text(encoding="utf-8-sig")
    assert "## Cloud shop seats" in text
    assert "docs/fr-106-test-agent-skills-workflow-fold.md" in text
    assert "config/github.token" in text or "GH_TOKEN" in text
    assert "password=" not in text.lower()


def test_mrb110_handoff_names_fr76_until_workflow_fold():
    text = HANDOFF.read_text(encoding="utf-8-sig")
    assert "JEEVES_MCP_FR76_CHILD" in text
    assert "test_fr106_cloud_agents_workflow_scope.py" in text


def test_mrb110_fr_filing_skill_mrb_fail_gate_quoted():
    text = FR_FILING.read_text(encoding="utf-8-sig")
    assert "MRB on workflow-only gaps" in text
    assert "FAIL until" in text


def test_mrb110_grok_and_catalog_fr_filing_skill_identical():
    grok = skill_path(ROOT, FR_FILING_BOOK).read_text(encoding="utf-8-sig")
    assert FR_FILING_CATALOG.is_file()
    assert grok == FR_FILING_CATALOG.read_text(encoding="utf-8-sig")