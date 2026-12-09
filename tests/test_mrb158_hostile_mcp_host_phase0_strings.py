"""MRB #158: mcp-host user-visible strings use canonical jeeves-mcp host."""
from __future__ import annotations

from agent_skills import product_root

ROOT = product_root()
MCP_TS = ROOT / "apps" / "mcp-host" / "lib" / "mcp.ts"
OPS_READ = ROOT / "apps" / "mcp-host" / "lib" / "ops-read.ts"
FUNCTIONAL = ROOT / "docs" / "functional-spec.md"
MCP_TOOLS_DOC = ROOT / "docs" / "mcp-tools.md"


def test_mrb158_mcp_ts_strings_use_jeeves_mcp_host() -> None:
    text = MCP_TS.read_text(encoding="utf-8")
    assert "jeeves-mcp.ntsa.uk" in text
    assert "published on jeeves.ntsa.uk" not in text
    assert "public jeeves.ntsa.uk Phase" not in text


def test_mrb158_ops_read_mutate_copy_uses_jeeves_mcp_host() -> None:
    text = OPS_READ.read_text(encoding="utf-8")
    assert "jeeves-mcp.ntsa.uk" in text
    assert "public jeeves.ntsa.uk" not in text.replace("jeeves-mcp.ntsa.uk", "")


def test_mrb158_docs_mcp_urls_match_functional_spec() -> None:
    spec = FUNCTIONAL.read_text(encoding="utf-8")
    tools = MCP_TOOLS_DOC.read_text(encoding="utf-8")
    for snippet in ("https://jeeves-mcp.ntsa.uk", "https://plan-mcp.ntsa.uk"):
        assert snippet in spec
        assert "jeeves-mcp.ntsa.uk" in tools