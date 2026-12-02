"""FR #35: public bob.ntsa.uk route probe script and web-routes skill."""
from __future__ import annotations

import re
from pathlib import Path

from agent_skills import list_skill_names, product_root, skill_path

ROOT = product_root()
PROBE = ROOT / "scripts" / "Invoke-JeevesAgentBobWebProbe.ps1"
WEB_ROUTES = skill_path(ROOT, "bobiverse-jeeves-agent-web-routes")
MONITOR_START = skill_path(ROOT, "monitor-start")
MONITOR_PLAYBOOK = skill_path(ROOT, "bobiverse-jeeves-monitor")


def test_fr35_probe_script_exists_with_gap_rules():
    text = PROBE.read_text(encoding="utf-8-sig")
    assert "BobGitlocalWebhook" in text
    assert "BobMcpWebhook_or_backend" in text
    assert "/bob/v1/report" in text
    assert "/gitlocal" in text
    assert "/mcp" in text
    assert re.search(r"exit\s+1", text, re.I)


def test_fr35_web_routes_skill_documents_probe_and_rules():
    text = WEB_ROUTES.read_text(encoding="utf-8-sig")
    assert "Invoke-JeevesAgentBobWebProbe" in text
    assert "BobGitlocalWebhook" in text
    assert "BobMcpWebhook" in text
    assert "/gitlocal" in text
    assert "`/mcp`" in text or "| `/mcp`" in text
    assert "jeeves-mcp #35" in text


def test_fr35_monitor_skills_cross_link_web_probe():
    for path in (MONITOR_START, MONITOR_PLAYBOOK):
        blob = path.read_text(encoding="utf-8-sig")
        assert "bobiverse-jeeves-agent-web-routes" in blob
        assert "Invoke-JeevesAgentBobWebProbe" in blob


def test_fr35_mrb13_skill_list_includes_web_routes():
    names = list_skill_names(ROOT)
    assert "bobiverse-jeeves-agent-web-routes" in names