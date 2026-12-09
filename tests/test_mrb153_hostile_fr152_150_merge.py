"""MRB #153: pin FR #152 systemprofile skip coexists with FR #150 access-denied gates."""
from __future__ import annotations

from agent_skills import product_root

ROOT = product_root()
BOOTSTRAP = ROOT / "launcher" / "GrokMcpBootstrap.cs"
COLLECTION = ROOT / "launcher" / "Launcher.Tests" / "AgentPathsEnvCollection.cs"


def test_mrb153_bootstrap_keeps_systemprofile_and_access_denied() -> None:
    text = BOOTSTRAP.read_text(encoding="utf-8-sig")
    assert "IsRunningUnderSystemProfile()" in text
    assert "skipped-register (systemprofile" in text
    assert "public static bool LooksLikeAccessDenied" in text
    assert "if (!EnsureOne(ep, listOutput, log, runner))" in text


def test_mrb153_env_sensitive_tests_serialized() -> None:
    text = COLLECTION.read_text(encoding="utf-8-sig")
    assert "AgentPathsEnv" in text
    assert "DisableParallelization = true" in text
    fr150 = (ROOT / "launcher" / "Launcher.Tests" / "LauncherFr150Tests.cs").read_text(
        encoding="utf-8-sig"
    )
    assert '[Collection("AgentPathsEnv")]' in fr150