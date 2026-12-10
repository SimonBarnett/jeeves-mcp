"""FR #172: print pytest modules that gate apps/mcp-host UI (SiteFrame, page, globals)."""
from __future__ import annotations

import sys
from pathlib import Path

from agent_skills import product_root

# Python-only pins; catalog/sync tests belong in test-mcp-host (Node) or full pytest CI.
MCP_HOST_UI_PYTEST_MODULES: tuple[str, ...] = (
    "tests/test_mrb164_hostile_fleet_home.py",
    "tests/test_mrb166_hostile_mcp_link_readability.py",
    "tests/test_mrb168_hostile_siteframe_home_fleet.py",
    "tests/test_mrb170_hostile_icon_nav.py",
)


def mcp_host_ui_pytest_paths(root: Path | None = None) -> list[Path]:
    base = root or product_root()
    paths: list[Path] = []
    for rel in MCP_HOST_UI_PYTEST_MODULES:
        path = base / rel
        if not path.is_file():
            raise FileNotFoundError(f"missing mcp-host UI pytest pin: {rel}")
        paths.append(path)
    return paths


def main() -> int:
    root = product_root()
    for path in mcp_host_ui_pytest_paths(root):
        print(path.relative_to(root).as_posix())
    return 0


if __name__ == "__main__":
    raise SystemExit(main())