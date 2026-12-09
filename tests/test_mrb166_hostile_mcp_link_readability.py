"""MRB #166: MCP pre/link contrast and GitHub mark in nav."""
from __future__ import annotations

from pathlib import Path

from agent_skills import product_root

ROOT = product_root()
GLOBALS = ROOT / "apps" / "mcp-host" / "app" / "globals.css"
SITE_FRAME = ROOT / "apps" / "mcp-host" / "components" / "SiteFrame.tsx"


def test_mrb166_pre_blocks_use_ink_on_light_background() -> None:
    text = GLOBALS.read_text(encoding="utf-8-sig")
    assert "color: var(--ink)" in text
    idx = text.index("pre, .mermaid")
    chunk = text[idx : idx + 220]
    assert "background: #f4f6f8" in chunk


def test_mrb166_nav_hover_stays_light_on_dark_header() -> None:
    text = GLOBALS.read_text(encoding="utf-8-sig")
    line = next(l for l in text.splitlines() if l.strip().startswith(".nav a:hover"))
    assert "color: #fff" in line
    assert "var(--gold)" not in line


def test_mrb166_site_frame_uses_github_mark_image() -> None:
    text = SITE_FRAME.read_text(encoding="utf-8-sig")
    assert 'className="git-mark"' in text
    assert "github-mark.png" in text
    assert 'aria-label="Git repository"' in text
    assert ".git-mark img" in GLOBALS.read_text(encoding="utf-8-sig")