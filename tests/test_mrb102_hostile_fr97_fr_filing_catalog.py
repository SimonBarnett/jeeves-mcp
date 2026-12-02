"""MRB #102: FR #97 cloud workflow-scope playbook and grok/catalog parity."""
from __future__ import annotations

from agent_skills import product_root, skill_path

BOOK = "bobiverse-jeeves-agent-fr-filing"
NEEDLE_SCOPE = "workflow scope"
NEEDLE_PATH = ".github/workflows"
CATALOG = (
    product_root()
    / "apps"
    / "mcp-host"
    / "catalog"
    / BOOK
    / "SKILL.md"
)
PIN = product_root() / "tests" / "test_fr97_cloud_workflow_scope.py"


def test_mrb102_fr97_module_pins_workflow_scope_playbook():
    text = PIN.read_text(encoding="utf-8-sig")
    for name in (
        "test_fr97_ci_workflow_may_pin_test_fr5_without_scope",
        "test_fr97_fr_filing_skill_documents_workflow_scope_limit",
        "test_fr97_harvest_lesson_documents_fr76_subprocess_fallback",
    ):
        assert name in text


def test_mrb102_fr_filing_skill_documents_cloud_workflow_scope():
    text = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert NEEDLE_SCOPE in text.lower()
    assert NEEDLE_PATH in text
    assert "JEEVES_MCP_FR76_CHILD" in text


def test_mrb102_grok_and_catalog_fr_filing_skill_identical():
    grok = skill_path(product_root(), BOOK).read_text(encoding="utf-8-sig")
    assert CATALOG.is_file()
    assert grok == CATALOG.read_text(encoding="utf-8-sig")