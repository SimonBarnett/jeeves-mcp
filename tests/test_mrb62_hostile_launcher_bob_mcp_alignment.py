"""MRB #62: pin launcher catalog default and functional-spec after #61 bob-mcp URL."""
from __future__ import annotations

from agent_skills import product_root

ROOT = product_root()
CATALOG_CS = ROOT / "launcher" / "GrokMcpCatalog.cs"
FR_C_TESTS = ROOT / "launcher" / "Launcher.Tests" / "LauncherFrCTests.cs"
FUNCTIONAL = ROOT / "docs" / "functional-spec.md"


def test_mrb62_default_bob_url_matches_product_constant() -> None:
    text = CATALOG_CS.read_text(encoding="utf-8-sig")
    assert 'DefaultBobUrl = "https://bob-mcp.ntsa.uk/mcp"' in text


def test_mrb62_fr_c_tests_assert_bob_mcp_catalog_host() -> None:
    text = FR_C_TESTS.read_text(encoding="utf-8-sig")
    assert "bob-mcp.ntsa.uk" in text
    assert "EnsureAll_bob_doctor_failure_is_non_fatal" in text
    assert "EnsureAll_plan_doctor_failure_is_non_fatal" in text


def test_mrb62_functional_spec_bob_mcp_and_non_fatal_doctor() -> None:
    text = FUNCTIONAL.read_text(encoding="utf-8-sig")
    assert "bob-mcp.ntsa.uk" in text
    assert "log and continue if a doctor handshake is not ready" in text