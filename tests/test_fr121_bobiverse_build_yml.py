"""FR #121: .bobiverse/build.yml packs JeevesAgent release artifacts only."""
from __future__ import annotations

from pathlib import Path

from agent_skills import product_root

ROOT = product_root()
RECIPE = ROOT / ".bobiverse" / "build.yml"
PACK = ROOT / "scripts" / "Pack-JeevesAgentRelease.ps1"


def test_fr121_recipe_exists_and_targets_agent_pack_only():
    assert RECIPE.is_file(), "missing .bobiverse/build.yml on main breaks !build catalog row"
    text = RECIPE.read_text(encoding="utf-8-sig")
    assert "machine: flamingo" in text
    assert "Pack-JeevesAgentRelease.ps1" in text
    assert "JeevesAgent.exe" in text
    assert "JeevesAgent.exe.sha256" in text
    assert "jeeves-agent-AGENTS.md" in text
    assert "github-prerelease" in text
    assert "jeeves-{{version}}.msi" not in text
    assert "bob-{{version}}.msi" not in text
    assert "airc-{{version}}.msi" not in text
    assert "ergo.exe" not in text
    assert "Invoke-BobiverseReleasePack.ps1" not in text


def test_fr121_pack_script_present():
    assert PACK.is_file()
    body = PACK.read_text(encoding="utf-8-sig")
    assert "JeevesAgent.csproj" in body
    assert "dotnet publish" in body
    assert "jeeves-agent-AGENTS.md" in body
    assert "FR #121" in body or "jeeves-mcp#121" in body


def test_fr121_pack_forbidden_patterns_allow_agents_sidecar():
    """Hostile MRB #122: bare jeeves-* prefix blocked the allowed AGENTS sidecar at pack time."""
    body = PACK.read_text(encoding="utf-8-sig")
    assert "jeeves-agent-AGENTS.md" in body
    assert "'jeeves-'," not in body and '"jeeves-",' not in body
    assert "jeeves-*.msi" in body