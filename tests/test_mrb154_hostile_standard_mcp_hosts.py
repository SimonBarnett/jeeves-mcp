"""MRB #154: launcher catalog defaults and AGENTS MCP bullets stay aligned."""
from __future__ import annotations

import re

from agent_skills import product_root

ROOT = product_root()
CATALOG = ROOT / "launcher" / "GrokMcpCatalog.cs"
AGENTS = ROOT / "AGENTS.md"
README = ROOT / "README.md"
FUNCTIONAL = ROOT / "docs" / "functional-spec.md"


def _catalog_urls() -> dict[str, str]:
    text = CATALOG.read_text(encoding="utf-8-sig")
    out: dict[str, str] = {}
    for name in ("Jeeves", "Plan", "Bob"):
        m = re.search(rf'Default{name}Url = "(https://[^"]+)"', text)
        assert m, f"Default{name}Url missing in GrokMcpCatalog.cs"
        out[name.lower()] = m.group(1)
    return out


def test_mrb154_catalog_uses_standard_jeeves_and_plan_hosts() -> None:
    urls = _catalog_urls()
    assert "jeeves-mcp.ntsa.uk" in urls["jeeves"]
    assert "plan-mcp.ntsa.uk" in urls["plan"]
    assert "bob-mcp.ntsa.uk" in urls["bob"]


def test_mrb154_agents_mcp_bullets_match_catalog_defaults() -> None:
    urls = _catalog_urls()
    agents = AGENTS.read_text(encoding="utf-8-sig")
    for url in urls.values():
        assert url in agents, f"AGENTS.md missing launcher default {url}"


def test_mrb154_functional_spec_register_line_lists_standard_hosts() -> None:
    text = FUNCTIONAL.read_text(encoding="utf-8-sig")
    m = re.search(r"Register MCP servers:.*", text)
    assert m, "functional-spec missing Register MCP servers line"
    line = m.group(0)
    for host in ("jeeves-mcp.ntsa.uk", "plan-mcp.ntsa.uk", "bob-mcp.ntsa.uk"):
        assert host in line
    assert "jeeves.ntsa.uk" not in line
    assert "plan.ntsa.uk" not in line


def test_mrb154_readme_mcp_line_uses_standard_hosts() -> None:
    text = README.read_text(encoding="utf-8-sig")
    assert "jeeves-mcp.ntsa.uk" in text
    assert "plan-mcp.ntsa.uk" in text
    assert "bob-mcp.ntsa.uk" in text