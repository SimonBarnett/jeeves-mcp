using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

public class LauncherSystemProfileGrokTests
{
    [Fact]
    public void ResolveGrokCli_uses_userprofile_grok_bin_when_path_is_empty()
    {
        string profile = Path.Combine(Path.GetTempPath(), "ja-sysgrok-" + Guid.NewGuid().ToString("N"));
        string bin = Path.Combine(profile, ".grok", "bin");
        Directory.CreateDirectory(bin);
        string grok = Path.Combine(bin, "grok.exe");
        File.WriteAllText(grok, "");
        string? prevProfile = Environment.GetEnvironmentVariable("USERPROFILE");
        string? prevPath = Environment.GetEnvironmentVariable("PATH");
        string? prevGrok = Environment.GetEnvironmentVariable("JEEVES_AGENT_GROK");
        try
        {
            Environment.SetEnvironmentVariable("JEEVES_AGENT_GROK", null);
            Environment.SetEnvironmentVariable("USERPROFILE", profile);
            Environment.SetEnvironmentVariable("PATH", "");
            string resolved = SeatHost.ResolveGrokCli(null);
            Assert.Equal(Path.GetFullPath(grok), resolved);
        }
        finally
        {
            Environment.SetEnvironmentVariable("USERPROFILE", prevProfile);
            Environment.SetEnvironmentVariable("PATH", prevPath);
            Environment.SetEnvironmentVariable("JEEVES_AGENT_GROK", prevGrok);
            try { Directory.Delete(profile, true); } catch { /* temp */ }
        }
    }

    [Fact]
    public void ResolveSeat_finds_agent_host_beside_profile_grok()
    {
        string profile = Path.Combine(Path.GetTempPath(), "ja-sysseat-" + Guid.NewGuid().ToString("N"));
        string bin = Path.Combine(profile, ".grok", "bin");
        Directory.CreateDirectory(bin);
        File.WriteAllText(Path.Combine(bin, "grok.exe"), "");
        File.WriteAllText(Path.Combine(bin, "agent-host.exe"), "");
        string? prevProfile = Environment.GetEnvironmentVariable("USERPROFILE");
        string? prevPath = Environment.GetEnvironmentVariable("PATH");
        string? prevGrok = Environment.GetEnvironmentVariable("JEEVES_AGENT_GROK");
        try
        {
            Environment.SetEnvironmentVariable("JEEVES_AGENT_GROK", null);
            Environment.SetEnvironmentVariable("USERPROFILE", profile);
            Environment.SetEnvironmentVariable("PATH", "");
            string resolved = SeatHost.ResolveGrokCli(null);
            string seat = SeatHost.ResolveSeat(resolved, null);
            Assert.Equal(Path.GetFullPath(Path.Combine(bin, "agent-host.exe")), seat);
        }
        finally
        {
            Environment.SetEnvironmentVariable("USERPROFILE", prevProfile);
            Environment.SetEnvironmentVariable("PATH", prevPath);
            Environment.SetEnvironmentVariable("JEEVES_AGENT_GROK", prevGrok);
            try { Directory.Delete(profile, true); } catch { /* temp */ }
        }
    }
}
