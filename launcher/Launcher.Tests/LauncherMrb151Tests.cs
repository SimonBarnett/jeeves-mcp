using System.Text;
using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

/// <summary>MRB #151 hostile gates for FR #150 access-denied non-fatal MCP bootstrap.</summary>
[Collection("AgentPathsEnv")]
public class LauncherMrb151Tests
{
    sealed class FakeGrokMcpRunner : IGrokMcpRunner
    {
        public (int ExitCode, string StdOut, string StdErr) Run(IReadOnlyList<string> arguments)
        {
            string key = string.Join(' ', arguments);
            if (key == "mcp list")
                return (1, "", "grok mcp list: connection refused");
            return (0, "", "");
        }
    }

    static string ReadClosedLog(string logFilePath) =>
        File.ReadAllText(logFilePath, Encoding.UTF8);

    [Fact]
    public void EnsureAll_mcp_list_non_access_error_still_fatal()
    {
        string dir = Path.Combine(Path.GetTempPath(), "ja-mrb151-list-" + Guid.NewGuid().ToString("N"));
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
                Assert.False(GrokMcpBootstrap.EnsureAll("grok", log, runner: new FakeGrokMcpRunner()));
                logPath = log.LogFile;
            }

            string logText = ReadClosedLog(logPath);
            Assert.Contains("FATAL", logText, StringComparison.Ordinal);
            Assert.Contains("grok mcp list failed", logText, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            try { Directory.Delete(dir, recursive: true); } catch { /* temp */ }
        }
    }
}