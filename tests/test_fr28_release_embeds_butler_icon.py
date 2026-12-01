"""FR #28: GitHub release JeevesAgent.exe embeds jeeves-butler.ico (bob tray vendor icon)."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
ICO = ROOT / "launcher" / "jeeves-butler.ico"
MOCK = ROOT / "docs" / "mocks" / "jeeves-butler.ico"
README = (ROOT / "README.md").read_text(encoding="utf-8")
DOC = (ROOT / "docs" / "jeeves-butler-icon-path.md").read_text(encoding="utf-8")
CSPROJ = (ROOT / "launcher" / "JeevesAgent.csproj").read_text(encoding="utf-8")


def test_fr28_launcher_butler_ico_is_canonical_artwork():
    raw = ICO.read_bytes()
    assert raw[:4] == b"\x00\x00\x01\x00"
    assert MOCK.read_bytes() == raw


def test_fr28_csproj_embeds_butler_in_release_exe():
    assert "<ApplicationIcon>jeeves-butler.ico</ApplicationIcon>" in CSPROJ
    assert "launcher/jeeves-butler.ico" in DOC
    assert "ApplicationIcon" in DOC
    assert "vendor" in README.casefold() or "JeevesAgent.exe" in README
    assert "ApplicationIcon" in README or "embed" in README.casefold()