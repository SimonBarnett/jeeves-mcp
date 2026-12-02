"""Airc remote-control skill book lives on the Jeeves agent."""

from agent_skills import product_root, skill_path


def test_airc_skill_book_exists_and_names_the_live_contract():
    path = skill_path(product_root(), "bobiverse-jeeves-agent-airc")
    text = path.read_text(encoding="utf-8-sig")
    assert text.startswith("---")
    assert "name: bobiverse-jeeves-agent-airc" in text
    assert "SimonBarnett/jeeves-mcp" in text
    assert "SimonBarnett/bobiverse" in text
    assert "Invoke-AircRemote.ps1" in text
    assert "{machine}_console" in text
    assert "cmd:" in text
    assert "The shop is not a shell." in text
