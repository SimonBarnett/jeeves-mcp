"""Resolve agent skill paths under the jeeves-mcp product root (FR-D / #5)."""
from __future__ import annotations

from pathlib import Path

def product_root(start: Path | None = None) -> Path:
    """Return repo root (parent of tools/)."""
    if start is not None:
        return start
    return Path(__file__).resolve().parent.parent


def skill_path(root: Path, skill_name: str) -> Path:
    return root / ".grok" / "skills" / skill_name / "SKILL.md"


def resolve_monitor_start(root: Path | None = None) -> Path:
    """Path to monitor-start under product root; raises FileNotFoundError when missing."""
    r = product_root(root)
    path = skill_path(r, "monitor-start")
    if not path.is_file():
        raise FileNotFoundError(f"monitor-start missing under {r / '.grok' / 'skills'}")
    return path


def list_skill_names(root: Path | None = None) -> list[str]:
    base = product_root(root) / ".grok" / "skills"
    if not base.is_dir():
        return []
    return sorted(
        p.name for p in base.iterdir() if p.is_dir() and (p / "SKILL.md").is_file()
    )