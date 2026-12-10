using System.Text;
using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

/// <summary>MRB #153: post-#152 merge keeps FR #150 fatal register errors.</summary>
[Collection("AgentPathsEnv")]
public class LauncherMrb153Tests
{
    sealed class FakeGrokMcpRunner : IGrokMcpRunner
    {
        public (int ExitCode, string StdOut, string StdErr) Run(IReadOnlyList<string> arguments)
        {
            string key = string.Join(' ', arguments);
            if (key == "mcp list")
                return (0, "", "");
            if (key.StartsWith("mcp add ", StringComparison.Ordinal))
                return (1, "", "grok mcp add: connection refused");
            if (key.StartsWith("mcp doctor ", StringComparison.Ordinal))
                return (0, "handshake OK", "");
            return (0, "", "");
        }
    }

    [Fact]
    public void EnsureAll_mcp_register_non_access_error_still_fatal()
    {
        string dir = Path.Combine(Path.GetTempPath(), "ja-mrb153-reg-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        Environment.SetEnvironmentVariable(
            "LOCALAPPDATA",
            Path.Combine(dir, "localappdata"),
            EnvironmentVariableTarget.Process);
        try
        {
            string logPath;
            using (var log = new AgentLog())
            {
                Assert.False(GrokMcpBootstrap.EnsureAll(
                    "grok",
                    log,
                    runner: new FakeGrokMcpRunner(),
                    enabledIds: new[] { "jeeves-mcp", "plan-mcp", "bob-mcp" }));
                logPath = log.LogFile;
            }

            string logText = File.ReadAllText(logPath, Encoding.UTF8);
            Assert.Contains("FATAL", logText, StringComparison.Ordinal);
            Assert.Contains("mcp register failed", logText, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            try { Directory.Delete(dir, recursive: true); } catch { /* temp */ }
        }
    }
}