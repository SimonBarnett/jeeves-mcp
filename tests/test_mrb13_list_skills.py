"""MRB #13 hostile pin: list_skill_names exposes FR5 monitor books."""
from agent_skills import list_skill_names, product_root

def test_list_skill_names_includes_fr5_monitor_books():
    names = list_skill_names(product_root())
    for want in (
        "monitor-start",
        "bobiverse-jeeves-monitor",
        "jeeves-agent-incident-report",
        "bobiverse-jeeves-agent-web-routes",
    ):
        assert want in names
