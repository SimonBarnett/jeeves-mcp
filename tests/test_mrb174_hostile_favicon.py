"""MRB #174: mcp-host tab favicon matches the Jeeves agent butler mark."""
from __future__ import annotations

from agent_skills import product_root

ROOT = product_root()
LAYOUT = ROOT / "apps" / "mcp-host" / "app" / "layout.tsx"
APP_ICON = ROOT / "apps" / "mcp-host" / "app" / "icon.ico"
PUBLIC_FAVICON = ROOT / "apps" / "mcp-host" / "public" / "favicon.ico"
BUTLER = ROOT / "launcher" / "jeeves-butler.ico"


def test_mrb174_layout_declares_public_favicon() -> None:
    text = LAYOUT.read_text(encoding="utf-8")
    assert "icons:" in text
    assert "'/favicon.ico'" in text or '"/favicon.ico"' in text
    assert "image/x-icon" in text


def test_mrb174_favicon_bytes_match_agent_butler_icon() -> None:
    assert APP_ICON.is_file()
    assert PUBLIC_FAVICON.is_file()
    assert BUTLER.is_file()
    app_bytes = APP_ICON.read_bytes()
    pub_bytes = PUBLIC_FAVICON.read_bytes()
    butler_bytes = BUTLER.read_bytes()
    assert app_bytes == pub_bytes == butler_bytes
    assert len(butler_bytes) > 100