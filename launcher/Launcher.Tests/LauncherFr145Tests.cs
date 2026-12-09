using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

[Collection("AgentPathsEnv")]
public class LauncherFr145Tests
{
    [Fact]
    public void IsSystemProfilePath_detects_systemprofile_segments()
    {
        Assert.True(AgentPaths.IsSystemProfilePath(@"C:\WINDOWS\system32\config\systemprofile\AppData\Local"));
        Assert.True(AgentPaths.IsSystemProfilePath("/windows/System32/config/systemprofile"));
        Assert.False(AgentPaths.IsSystemProfilePath(@"C:\Users\si\AppData\Local"));
        Assert.False(AgentPaths.IsSystemProfilePath(null));
    }

    [Fact]
    public void ResolveLocalAppData_refuses_systemprofile_localappdata()
    {
        string work = Path.Combine(Path.GetTempPath(), "ja-145-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        string good = Path.Combine(work, "good-local");
        Directory.CreateDirectory(good);
        string? priorLocal = Environment.GetEnvironmentVariable("LOCALAPPDATA");
        string? priorOverride = Environment.GetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar);
        try
        {
            Environment.SetEnvironmentVariable(
                "LOCALAPPDATA",
                @"C:\WINDOWS\system32\config\systemprofile\AppData\Local");
            Environment.SetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar, null);
            string resolved = AgentPaths.ResolveLocalAppData();
            Assert.False(AgentPaths.IsSystemProfilePath(resolved));
            Assert.DoesNotContain("systemprofile", resolved, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            Environment.SetEnvironmentVariable("LOCALAPPDATA", priorLocal);
            Environment.SetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar, priorOverride);
            TryDelete(work);
        }
    }

    [Fact]
    public void ResolveLocalAppData_honors_override_before_localsystem_profile()
    {
        string work = Path.Combine(Path.GetTempPath(), "ja-145b-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        string? priorLocal = Environment.GetEnvironmentVariable("LOCALAPPDATA");
        string? priorOverride = Environment.GetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar);
        try
        {
            Environment.SetEnvironmentVariable(
                "LOCALAPPDATA",
                @"C:\WINDOWS\system32\config\systemprofile\AppData\Local");
            Environment.SetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar, work);
            Assert.Equal(Path.GetFullPath(work), AgentPaths.ResolveLocalAppData());
            using var log = new AgentLog(work);
            Assert.StartsWith(Path.Combine(work, "JeevesAgent", "logs"), log.LogDirectory, StringComparison.OrdinalIgnoreCase);
            Assert.True(File.Exists(log.LogFile));
        }
        finally
        {
            Environment.SetEnvironmentVariable("LOCALAPPDATA", priorLocal);
            Environment.SetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar, priorOverride);
            TryDelete(work);
        }
    }

    [Fact]
    public void AgentLog_writes_under_non_systemprofile_base_when_localappdata_is_systemprofile()
    {
        string work = Path.Combine(Path.GetTempPath(), "ja-145c-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        string? priorLocal = Environment.GetEnvironmentVariable("LOCALAPPDATA");
        string? priorOverride = Environment.GetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar);
        try
        {
            Environment.SetEnvironmentVariable(
                "LOCALAPPDATA",
                @"C:\WINDOWS\system32\config\systemprofile\AppData\Local");
            Environment.SetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar, work);
            string tail;
            using (var log = new AgentLog())
            {
                log.Info("fr-145 systemprofile guard");
                Assert.False(AgentPaths.IsSystemProfilePath(log.LogDirectory));
                tail = log.LogFile;
            }
            Assert.Contains("fr-145 systemprofile guard", File.ReadAllText(tail));
        }
        finally
        {
            Environment.SetEnvironmentVariable("LOCALAPPDATA", priorLocal);
            Environment.SetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar, priorOverride);
            TryDelete(work);
        }
    }

    static void TryDelete(string path)
    {
        try
        {
            if (Directory.Exists(path))
                Directory.Delete(path, true);
        }
        catch
        {
            /* temp cleanup best effort */
        }
    }
}