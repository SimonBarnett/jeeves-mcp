using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

/// <summary>MRB #146 hostile gates for FR #145 Program.Run wiring.</summary>
[Collection("AgentPathsEnv")]
public class LauncherMrb146Tests
{
    [Fact]
    public void Program_run_returns_1_when_agent_log_directory_not_creatable()
    {
        string blocker = Path.Combine(Path.GetTempPath(), "ja-mrb146-" + Guid.NewGuid().ToString("N"));
        File.WriteAllText(blocker, "not-a-directory");
        string? priorOverride = Environment.GetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar);
        string? priorRoot = Environment.GetEnvironmentVariable("JEEVES_AGENT_ROOT");
        try
        {
            Environment.SetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar, blocker);
            Environment.SetEnvironmentVariable("JEEVES_AGENT_ROOT", null);
            int exit = Program.Run(new[] { "--smoke" });
            Assert.Equal(1, exit);
        }
        finally
        {
            Environment.SetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar, priorOverride);
            Environment.SetEnvironmentVariable("JEEVES_AGENT_ROOT", priorRoot);
            try { File.Delete(blocker); } catch { /* temp */ }
        }
    }

    [Fact]
    public void JeevesAgentRoot_never_uses_systemprofile_when_only_env_is_systemprofile()
    {
        string? priorLocal = Environment.GetEnvironmentVariable("LOCALAPPDATA");
        string? priorOverride = Environment.GetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar);
        try
        {
            Environment.SetEnvironmentVariable(
                "LOCALAPPDATA",
                @"C:\WINDOWS\system32\config\systemprofile\AppData\Local");
            Environment.SetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar, null);
            string root = AgentPaths.JeevesAgentRoot();
            Assert.False(AgentPaths.IsSystemProfilePath(root));
        }
        finally
        {
            Environment.SetEnvironmentVariable("LOCALAPPDATA", priorLocal);
            Environment.SetEnvironmentVariable(AgentPaths.LocalAppDataOverrideVar, priorOverride);
        }
    }
}