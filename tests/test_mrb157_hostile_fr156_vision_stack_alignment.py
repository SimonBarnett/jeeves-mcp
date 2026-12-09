"""MRB #157: FR #156 vision stack lines stay aligned with launcher -mcp hosts."""
from __future__ import annotations

import re

from agent_skills import product_root

VISION = product_root() / "docs" / "vision.md"


def test_mrb157_architecture_mcp_register_lines_use_mcp_hosts() -> None:
    text = VISION.read_text(encoding="utf-8-sig")
    arch = text.split("## Architecture", 1)[-1].split("## Screens", 1)[0]
    assert "register MCP: jeeves-mcp.ntsa.uk" in arch
    assert "register MCP: plan-mcp.ntsa.uk" in arch
    assert "jeeves.ntsa.uk /mcp" not in arch
    assert "plan.ntsa.uk   /mcp" not in arch


def test_mrb157_stack_paragraph_uses_mcp_hosts_not_legacy() -> None:
    text = VISION.read_text(encoding="utf-8-sig")
    stack = text.split("## Stack", 1)[-1].split("## Architecture", 1)[0]
    assert "HTTP MCP on `jeeves-mcp.ntsa.uk`" in stack
    assert "plan-mcp.ntsa.uk" in stack
    assert re.search(r"`jeeves\.ntsa\.uk`", stack) is None
    assert re.search(r"`plan\.ntsa\.uk`", stack) is None