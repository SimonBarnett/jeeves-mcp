"""FR #156: vision, public-origin, and mocks match launcher -mcp hostnames."""
from __future__ import annotations

import re
from pathlib import Path

from agent_skills import product_root

ROOT = product_root()
VISION = ROOT / "docs" / "vision.md"
PUBLIC_ORIGIN = ROOT / "apps" / "mcp-host" / "lib" / "public-origin.ts"
MOCK_HOME = ROOT / "docs" / "mocks" / "home.html"
MOCK_ERROR = ROOT / "docs" / "mocks" / "error.html"

CANONICAL = ("jeeves-mcp.ntsa.uk", "plan-mcp.ntsa.uk", "bob-mcp.ntsa.uk")
LEGACY = ("jeeves.ntsa.uk", "plan.ntsa.uk")


def test_fr156_vision_locked_and_metrics_use_mcp_hosts() -> None:
    text = VISION.read_text(encoding="utf-8-sig")
    for host in CANONICAL[:2]:
        assert host in text, f"vision.md missing canonical host {host}"
    assert "plan-mcp.ntsa.uk" in text
    assert re.search(r"S3.*plan-mcp\.ntsa\.uk", text, re.S)
    assert re.search(r"S5.*jeeves-mcp\.ntsa\.uk", text, re.S)
    locked_m = re.search(r"## LOCKED\s*\n\n(.*?)\n\n## UNKNOWN", text, re.S)
    assert locked_m, "vision LOCKED block before UNKNOWN"
    locked = locked_m.group(1)
    assert "jeeves-mcp.ntsa.uk" in locked
    assert "plan-mcp.ntsa.uk" in locked
    for host in LEGACY:
        assert host not in locked, f"LOCKED still cites legacy {host}"


def test_fr156_vision_documents_legacy_host_aliases() -> None:
    text = VISION.read_text(encoding="utf-8-sig")
    unknown = text.split("## UNKNOWN", 1)[-1]
    assert "jeeves-mcp.ntsa.uk" in unknown
    assert "jeeves.ntsa.uk" in unknown
    assert "plan.ntsa.uk" in unknown


def test_fr156_public_origin_defaults_to_jeeves_mcp() -> None:
    text = PUBLIC_ORIGIN.read_text(encoding="utf-8-sig")
    assert "https://jeeves-mcp.ntsa.uk" in text
    assert "jeeves-mcp.ntsa.uk" in text
    assert "'jeeves.ntsa.uk'" in text, "keep legacy host for dual-DNS requests"
    assert "https://jeeves.ntsa.uk" not in text.replace("jeeves-mcp.ntsa.uk", "")


def test_fr156_mocks_use_mcp_hostnames() -> None:
    for path in (MOCK_HOME, MOCK_ERROR):
        body = path.read_text(encoding="utf-8-sig")
        assert "jeeves-mcp.ntsa.uk" in body
        assert "plan-mcp.ntsa.uk" in body
        assert "bob-mcp.ntsa.uk" in body
        assert "bob.ntsa.uk" not in body