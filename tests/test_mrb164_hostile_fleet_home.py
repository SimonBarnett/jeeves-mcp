"""MRB #164: fleet home pins nav, categories, diagram, downloads, legacy origin."""
from __future__ import annotations

from pathlib import Path

from agent_skills import product_root

ROOT = product_root()
PAGE = ROOT / "apps" / "mcp-host" / "app" / "page.tsx"
SITE_FRAME = ROOT / "apps" / "mcp-host" / "components" / "SiteFrame.tsx"
PUBLIC_ORIGIN = ROOT / "apps" / "mcp-host" / "lib" / "public-origin.ts"


def test_mrb164_home_wires_site_frame_and_skill_groups() -> None:
    text = PAGE.read_text(encoding="utf-8-sig")
    assert "SiteFrame" in text
    assert "SkillGroups" in text
    assert "Mermaid" in text
    assert "catalogPublicOrigin" in text
    assert "jeeves-butler.ico" in text
    assert "bob.ntsa.uk/downloads" in text
    assert "groupOf" in text
    assert "Bob and fleet" in text


def test_mrb164_site_frame_fleet_nav_matches_bob_home() -> None:
    text = SITE_FRAME.read_text(encoding="utf-8-sig")
    assert 'href="https://bob.ntsa.uk/" aria-label="Home"' in text
    assert "bob.ntsa.uk/downloads" in text
    assert "{props.host}" in text
    assert "ntsa-gut-logo.png" in text
    assert "assets/nav/home.svg" in text


def test_mrb164_public_origin_keeps_legacy_jeeves_host() -> None:
    text = PUBLIC_ORIGIN.read_text(encoding="utf-8-sig")
    assert "'jeeves.ntsa.uk'" in text
    assert "jeeves-mcp.ntsa.uk" in text