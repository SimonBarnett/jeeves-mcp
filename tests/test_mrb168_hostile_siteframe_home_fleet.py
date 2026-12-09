"""MRB #168: fleet nav Home opens https://bob.ntsa.uk/ (FR issue #168)."""
from __future__ import annotations

from agent_skills import product_root

SITE_FRAME = product_root() / "apps" / "mcp-host" / "components" / "SiteFrame.tsx"
HOME_LINK = '<a href="https://bob.ntsa.uk/">Home</a>'
LEGACY_HOME = '<a href="/" aria-current="page">Home</a>'


def test_mrb168_siteframe_home_nav_points_at_bob_fleet():
    text = SITE_FRAME.read_text(encoding="utf-8")
    assert HOME_LINK in text
    assert LEGACY_HOME not in text