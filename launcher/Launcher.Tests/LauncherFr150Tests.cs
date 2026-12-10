using System.Text;
using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

[Collection("AgentPathsEnv")]
public class LauncherFr150Tests
{
    sealed class FakeGrokMcpRunner : IGrokMcpRunner
    {
        public readonly List<string> Calls = new();
        public readonly Dictionary<string, Func<IReadOnlyList<string>, (int, string, string)>> Handlers = new();

        public (int ExitCode, string StdOut, string StdErr) Run(IReadOnlyList<string> arguments)
        {
            string key = string.Join(' ', arguments);
            Calls.Add(key);
            if (Handlers.TryGetValue(key, out var fn))
                return fn(arguments);
            if (key == "mcp list")
                return (0, "", "");
            if (key.StartsWith("mcp doctor ", StringComparison.Ordinal))
                return (0, "handshake OK", "");
            if (key.StartsWith("mcp add ", StringComparison.Ordinal))
                return (0, "", "");
            return (0, "", "");
        }
    }

    static AgentLog OpenLog(string workDir)
    {
        Environment.SetEnvironmentVariable(
            "LOCALAPPDATA",
            Path.Combine(workDir, "localappdata"),
            EnvironmentVariableTarget.Process);
        return new AgentLog();
    }

    static string ReadClosedLog(string logFilePath) =>
        File.ReadAllText(logFilePath, Encoding.UTF8);

    [Fact]
    public void EnsureAll_mcp_list_access_denied_is_non_fatal()
    {
        string dir = Path.Combine(Path.GetTempPath(), "ja-fr150-list-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var fake = new FakeGrokMcpRunner();
        fake.Handlers["mcp list"] = _ => (1, "", "Error: Access is denied. (os error 5)");
        try
        {
            string logPath;
            using (var log = OpenLog(dir))
            {
                Assert.True(GrokMcpBootstrap.EnsureAll("grok", log, runner: fake, enabledIds: new[] { "jeeves-mcp", "plan-mcp", "bob-mcp" }));
                logPath = log.LogFile;
            }
            string logText = ReadClosedLog(logPath);
            Assert.DoesNotContain("FATAL", logText, StringComparison.Ordinal);
            Assert.Contains("mcp list access denied", logText, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("mcp summary:", logText, StringComparison.Ordinal);
        }
        finally
        {
            try { Directory.Delete(dir, recursive: true); } catch { /* temp */ }
        }
    }

    [Fact]
    public void EnsureAll_mcp_register_access_denied_is_non_fatal()
    {
        string dir = Path.Combine(Path.GetTempPath(), "ja-fr150-reg-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var fake = new FakeGrokMcpRunner();
        foreach (var ep in GrokMcpCatalog.Required(new[] { "jeeves-mcp", "plan-mcp", "bob-mcp" }))
        {
            string addKey = $"mcp add --transport http {ep.Name} {ep.Url}";
            fake.Handlers[addKey] = _ => (1, "", "Error: Access is denied. (os error 5)");
        }
        try
        {
            string logPath;
            using (var log = OpenLog(dir))
            {
                Assert.True(GrokMcpBootstrap.EnsureAll("grok", log, runner: fake, enabledIds: new[] { "jeeves-mcp", "plan-mcp", "bob-mcp" }));
                logPath = log.LogFile;
            }
            string logText = ReadClosedLog(logPath);
            Assert.DoesNotContain("FATAL", logText, StringComparison.Ordinal);
            Assert.Contains("mcp register jeeves skipped", logText, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("mcp summary:", logText, StringComparison.Ordinal);
        }
        finally
        {
            try { Directory.Delete(dir, recursive: true); } catch { /* temp */ }
        }
    }

    [Fact]
    public void LooksLikeAccessDenied_matches_grok_local_system_message()
    {
        Assert.True(GrokMcpBootstrap.LooksLikeAccessDenied("Error: Access is denied. (os error 5)"));
        Assert.False(GrokMcpBootstrap.LooksLikeAccessDenied("handshake failed"));
    }
}