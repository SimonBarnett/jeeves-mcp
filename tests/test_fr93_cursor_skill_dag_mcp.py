"""FR #93: Cursor cloud seats must register skill-dag MCP for Bob job skills."""
from __future__ import annotations

import json
import re
from pathlib import Path

from agent_skills import product_root

ROOT = product_root()
MCP = ROOT / ".cursor" / "mcp.json"
AGENTS = ROOT / "AGENTS.md"
DAG_URL = "https://bob-mcp.ntsa.uk/mcp"


def test_fr93_project_mcp_json_registers_skill_dag():
    assert MCP.is_file(), "commit .cursor/mcp.json so Cursor loads skill-dag at the git root"
    doc = json.loads(MCP.read_text(encoding="utf-8"))
    assert doc["mcpServers"]["skill-dag"]["url"] == DAG_URL


def test_fr93_agents_documents_cursor_skill_dag_preflight():
    text = AGENTS.read_text(encoding="utf-8-sig")
    assert "skill-dag" in text
    assert DAG_URL in text
    assert re.search(r"(?i)GetDynamicTools", text)
    assert "skill-dag-mcp-down" in text
    assert re.search(r"(?i)cloud.*seat|cloud\s+shop", text)