"""MRB #122: Pack-JeevesAgentRelease must not reject its own AGENTS sidecar (FR #121)."""
from __future__ import annotations

from pathlib import Path

from agent_skills import product_root

ROOT = product_root()
PACK = ROOT / "scripts" / "Pack-JeevesAgentRelease.ps1"
MARKER = (
    "jeeves-agent-AGENTS.md is intentional pack output; exempt from jeeves- forbidden scan."
)


def test_mrb122_pack_script_exempts_jeeves_agent_agents_md_before_forbidden_scan():
    body = PACK.read_text(encoding="utf-8-sig")
    assert MARKER in body
    assert "allowedPackNames" in body
    assert "'jeeves-agent-AGENTS.md'" in body or '"jeeves-agent-AGENTS.md"' in body
    copy_at = body.index("Copy-Item -LiteralPath $agents")
    forbidden_at = body.index("$forbidden")
    assert copy_at < forbidden_at, "AGENTS copy must run before forbidden scan"


def test_mrb122_single_file_publish_bundles_native_libs_for_self_extract():
    body = PACK.read_text(encoding="utf-8-sig")
    assert "IncludeNativeLibrariesForSelfExtract=true" in body