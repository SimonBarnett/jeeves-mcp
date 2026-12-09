using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

/// <summary>jeeves-mcp#145: never CreateDirectory under systemprofile LocalAppData.</summary>
public class LauncherIssue145Tests
{
    [Fact]
    public void IsSystemProfilePath_detects_systemprofile()
    {
        Assert.True(AgentPaths.IsSystemProfilePath(@"C:\WINDOWS\system32\config\systemprofile\AppData\Local"));
        Assert.True(AgentPaths.IsSystemProfilePath(@"C:\Windows\System32\config\systemprofile"));
        Assert.False(AgentPaths.IsSystemProfilePath(@"C:\Users\Administrator\AppData\Local"));
        Assert.False(AgentPaths.IsSystemProfilePath(null));
        Assert.False(AgentPaths.IsSystemProfilePath(""));
    }

    [Fact]
    public void ResolveLocalAppData_skips_systemprofile_env()
    {
        string prevLocal = Environment.GetEnvironmentVariable("LOCALAPPDATA");
        string prevOverride = Environment.GetEnvironmentVariable("JEEVES_AGENT_LOCALAPPDATA");
        string work = Path.Combine(Path.GetTempPath(), "ja-145-" + Guid.NewGuid().ToString("N"));
        string safe = Path.Combine(work, "safe-local");
        Directory.CreateDirectory(safe);
        try
        {
            Environment.SetEnvironmentVariable("JEEVES_AGENT_LOCALAPPDATA", null);
            Environment.SetEnvironmentVariable(
                "LOCALAPPDATA",
                @"C:\WINDOWS\system32\config\systemprofile\AppData\Local");
            string resolved = AgentPaths.ResolveLocalAppData();
            Assert.False(AgentPaths.IsSystemProfilePath(resolved));
            Assert.False(string.IsNullOrWhiteSpace(resolved));

            // Explicit override wins when not systemprofile.
            Assert.Equal(safe, AgentPaths.ResolveLocalAppData(safe));

            // Explicit systemprofile override is also skipped → CommonApplicationData or other.
            string skipped = AgentPaths.ResolveLocalAppData(
                @"C:\WINDOWS\system32\config\systemprofile\AppData\Local");
            Assert.False(AgentPaths.IsSystemProfilePath(skipped));
        }
        finally
        {
            Environment.SetEnvironmentVariable("LOCALAPPDATA", prevLocal);
            Environment.SetEnvironmentVariable("JEEVES_AGENT_LOCALAPPDATA", prevOverride);
            try { Directory.Delete(work, recursive: true); } catch { /* temp */ }
        }
    }

    [Fact]
    public void AgentLog_ctor_succeeds_when_LOCALAPPDATA_is_systemprofile()
    {
        string prevLocal = Environment.GetEnvironmentVariable("LOCALAPPDATA");
        string prevOverride = Environment.GetEnvironmentVariable("JEEVES_AGENT_LOCALAPPDATA");
        string work = Path.Combine(Path.GetTempPath(), "ja-145-log-" + Guid.NewGuid().ToString("N"));
        string safe = Path.Combine(work, "safe-local");
        Directory.CreateDirectory(safe);
        try
        {
            Environment.SetEnvironmentVariable("JEEVES_AGENT_LOCALAPPDATA", safe);
            Environment.SetEnvironmentVariable(
                "LOCALAPPDATA",
                @"C:\WINDOWS\system32\config\systemprofile\AppData\Local");
            using var log = new AgentLog();
            Assert.StartsWith(Path.Combine(safe, "JeevesAgent", "logs"), log.LogDirectory, StringComparison.OrdinalIgnoreCase);
            Assert.True(Directory.Exists(log.LogDirectory));
            log.Info("issue-145 ok");
        }
        finally
        {
            Environment.SetEnvironmentVariable("LOCALAPPDATA", prevLocal);
            Environment.SetEnvironmentVariable("JEEVES_AGENT_LOCALAPPDATA", prevOverride);
            try { Directory.Delete(work, recursive: true); } catch { /* temp */ }
        }
    }
}
