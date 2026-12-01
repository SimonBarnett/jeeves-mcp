using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

/// <summary>MRB seat additive gates (FR-B env + junction paths).</summary>
public class LauncherMrbHostileTests
{
    [Fact]
    public void LaunchCli_parse_honors_JEEVES_AGENT_ROOT_without_cli_flag()
    {
        string dir = Path.Combine(Path.GetTempPath(), "ja-env-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, AgentRoot.AgentsFile), "# env root\n");
        string? prior = Environment.GetEnvironmentVariable("JEEVES_AGENT_ROOT");
        try
        {
            Environment.SetEnvironmentVariable("JEEVES_AGENT_ROOT", dir);
            var cli = LaunchCli.Parse(Array.Empty<string>());
            Assert.Equal(dir, cli.RootOverride);
        }
        finally
        {
            Environment.SetEnvironmentVariable("JEEVES_AGENT_ROOT", prior);
            try { Directory.Delete(dir, recursive: true); } catch { /* temp */ }
        }
    }

    [Fact]
    public void AgentRoot_resolves_jeeves_agent_junction_beside_exe()
    {
        string exeDir = Path.Combine(Path.GetTempPath(), "ja-junc-" + Guid.NewGuid().ToString("N"));
        string junction = Path.Combine(exeDir, AgentRoot.JunctionName);
        Directory.CreateDirectory(junction);
        File.WriteAllText(Path.Combine(junction, AgentRoot.AgentsFile), "# junction\n");
        try
        {
            var r = AgentRoot.Resolve(null, exeDir);
            Assert.Equal(Path.GetFullPath(junction), r.Root);
            Assert.Contains(AgentRoot.JunctionName, r.Source, StringComparison.Ordinal);
        }
        finally
        {
            try { Directory.Delete(exeDir, recursive: true); } catch { /* temp */ }
        }
    }
}