"""MRB #151: pin FR #150 access-denied non-fatal MCP list/register paths."""
from __future__ import annotations

from agent_skills import product_root

ROOT = product_root()
BOOTSTRAP = ROOT / "launcher" / "GrokMcpBootstrap.cs"
FR150_TESTS = ROOT / "launcher" / "Launcher.Tests" / "LauncherFr150Tests.cs"


def test_mrb151_bootstrap_access_denied_helpers_and_non_fatal_paths() -> None:
    text = BOOTSTRAP.read_text(encoding="utf-8-sig")
    assert "LooksLikeAccessDenied" in text
    assert "mcp list access denied" in text
    assert "mcp register" in text and "skipped" in text
    assert "log.Fatal(\"grok mcp list failed" in text


def test_mrb151_fr150_tests_cover_list_and_register_denied() -> None:
    text = FR150_TESTS.read_text(encoding="utf-8-sig")
    assert "EnsureAll_mcp_list_access_denied_is_non_fatal" in text
    assert "EnsureAll_mcp_register_access_denied_is_non_fatal" in text
    assert "EnvironmentVariableTarget.Process" in text