"""MRB #161: pin LocalSystem grok resolve via USERPROFILE\\.grok\\bin after PATH miss."""
from __future__ import annotations

from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SEAT_HOST = ROOT / "launcher" / "SeatHost.cs"
PROGRAM = ROOT / "launcher" / "Program.cs"


def test_mrb161_resolve_grok_cli_falls_back_to_userprofile_grok_bin():
    text = SEAT_HOST.read_text(encoding="utf-8")
    idx_path = text.index("string? onPath = WhichOnPath(name);")
    chunk = text[idx_path : idx_path + 600]
    assert "GrokBesideUserProfile" in chunk
    assert "ApplyIfSystemProfile" in text
    assert 'Path.Combine(profile, ".grok", "bin", leaf)' in text


def test_mrb161_apply_system_profile_before_grok_launch():
    program = PROGRAM.read_text(encoding="utf-8")
    apply = program.index("AgentInteractiveProfile.ApplyIfSystemProfile")
    grok_launch = program.index("GrokLaunch")
    assert apply < grok_launch
    grok_launch_src = (ROOT / "launcher" / "GrokLaunch.cs").read_text(encoding="utf-8")
    assert "SeatHost.ResolveGrokCli" in grok_launch_src


def test_mrb161_apply_before_grok_launch_plan_call():
    program = PROGRAM.read_text(encoding="utf-8")
    apply = program.index("AgentInteractiveProfile.ApplyIfSystemProfile(log)")
    plan = program.index("GrokLaunch.Plan(")
    assert apply < plan
    dotnet_pin = ROOT / "launcher" / "Launcher.Tests" / "LauncherSystemProfileGrokTests.cs"
    assert dotnet_pin.is_file()
    assert "ResolveGrokCli_uses_userprofile_grok_bin_when_path_is_empty" in dotnet_pin.read_text(
        encoding="utf-8"
    )