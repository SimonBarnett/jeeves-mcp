"""MRB #170: header nav is Home, Downloads, and GitHub icons only."""
from __future__ import annotations

from agent_skills import product_root

SITE_FRAME = product_root() / "apps" / "mcp-host" / "components" / "SiteFrame.tsx"
REMOVED_LABELS = ("Fleet", "Commands", "Jeeves MCP", "Bob MCP", "Plan Agent", "Priority MCP")


def test_mrb170_siteframe_exposes_only_three_icon_nav_links() -> None:
    text = SITE_FRAME.read_text(encoding="utf-8")
    assert "const NAV" not in text
    assert "assets/nav/home.svg" in text
    assert "assets/nav/downloads.svg" in text
    assert "github-mark.png" in text
    for label in REMOVED_LABELS:
        assert label not in text
    nav_chunk = text[text.index('<nav className="nav"') : text.index("</nav>")]
    assert nav_chunk.count("<a ") == 3
    assert nav_chunk.count("<img ") == 3