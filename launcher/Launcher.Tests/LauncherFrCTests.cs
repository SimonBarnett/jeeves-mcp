using System.Text;
using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

public class LauncherFrCTests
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
        Environment.SetEnvironmentVariable("LOCALAPPDATA", Path.Combine(workDir, "localappdata"));
        return new AgentLog();
    }

    static string ReadClosedLog(AgentLog log)
    {
        string path = log.LogFile;
        log.Dispose();
        return File.ReadAllText(path, Encoding.UTF8);
    }

    [Fact]
    public void Catalog_lists_jeeves_plan_and_bob_urls()
  {
    var eps = GrokMcpCatalog.Required();
    Assert.Equal(3, eps.Count);
    Assert.Contains(eps, e => e.Name == "jeeves" && e.Url.Contains("jeeves.ntsa.uk", StringComparison.OrdinalIgnoreCase));
    Assert.Contains(eps, e => e.Name == "plan" && e.Url.Contains("plan.ntsa.uk", StringComparison.OrdinalIgnoreCase));
    Assert.Contains(eps, e => e.Name == "bob" && e.Url.Contains("bob.ntsa.uk", StringComparison.OrdinalIgnoreCase));
  }

    [Fact]
    public void EnsureAll_registers_three_and_logs_summary()
  {
    string dir = Path.Combine(Path.GetTempPath(), "ja-frc-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(dir);
    var fake = new FakeGrokMcpRunner();
    try
    {
      var log = OpenLog(dir);
      try
      {
        Assert.True(GrokMcpBootstrap.EnsureAll("grok", log, dryRun: false, runner: fake));
      }
      finally
      {
        string logText = ReadClosedLog(log);
        Assert.Contains("mcp list", fake.Calls);
        Assert.Equal(3, fake.Calls.Count(c => c.StartsWith("mcp add ", StringComparison.Ordinal)));
        Assert.Equal(3, fake.Calls.Count(c => c.StartsWith("mcp doctor ", StringComparison.Ordinal)));
        Assert.Contains("mcp summary:", logText, StringComparison.Ordinal);
        Assert.Contains("jeeves=", logText, StringComparison.Ordinal);
        Assert.Contains("plan=", logText, StringComparison.Ordinal);
        Assert.Contains("bob=", logText, StringComparison.Ordinal);
      }
    }
    finally
    {
      try { Directory.Delete(dir, recursive: true); } catch { /* temp */ }
    }
  }

    [Fact]
    public void EnsureAll_plan_doctor_failure_is_fatal()
  {
    string dir = Path.Combine(Path.GetTempPath(), "ja-frc-plan-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(dir);
    var fake = new FakeGrokMcpRunner();
    fake.Handlers["mcp doctor plan"] = _ => (1, "handshake failed", "plan.ntsa.uk unreachable");
    try
    {
      var log = OpenLog(dir);
      try
      {
        Assert.False(GrokMcpBootstrap.EnsureAll("grok", log, runner: fake));
      }
      finally
      {
        string logText = ReadClosedLog(log);
        Assert.Contains("FATAL", logText, StringComparison.Ordinal);
        Assert.Contains("mcp doctor plan", logText, StringComparison.OrdinalIgnoreCase);
      }
    }
    finally
    {
      try { Directory.Delete(dir, recursive: true); } catch { /* temp */ }
    }
  }

    [Fact]
    public void EnsureAll_bob_doctor_failure_is_fatal()
  {
    string dir = Path.Combine(Path.GetTempPath(), "ja-frc-bob-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(dir);
    var fake = new FakeGrokMcpRunner();
    fake.Handlers["mcp doctor bob"] = _ => (1, "handshake failed", "bob.ntsa.uk unreachable");
    try
    {
      var log = OpenLog(dir);
      try
      {
        Assert.False(GrokMcpBootstrap.EnsureAll("grok", log, runner: fake));
      }
      finally
      {
        string logText = ReadClosedLog(log);
        Assert.Contains("FATAL", logText, StringComparison.Ordinal);
        Assert.Contains("mcp doctor bob", logText, StringComparison.OrdinalIgnoreCase);
      }
    }
    finally
    {
      try { Directory.Delete(dir, recursive: true); } catch { /* temp */ }
    }
  }

    [Fact]
    public void EnsureAll_dry_run_skips_live_grok_mcp_calls()
  {
    string dir = Path.Combine(Path.GetTempPath(), "ja-frc-dry-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(dir);
    var fake = new FakeGrokMcpRunner();
    try
    {
      var log = OpenLog(dir);
      try
      {
        Assert.True(GrokMcpBootstrap.EnsureAll("grok", log, dryRun: true, runner: fake));
      }
      finally
      {
        string logText = ReadClosedLog(log);
        Assert.Empty(fake.Calls);
        Assert.Contains("mcp dry-run", logText, StringComparison.Ordinal);
        Assert.Contains("mcp summary:", logText, StringComparison.Ordinal);
      }
    }
    finally
    {
      try { Directory.Delete(dir, recursive: true); } catch { /* temp */ }
    }
  }

    [Fact]
    public void EnsureAll_dry_run_logs_summary_without_grok_calls()
    {
        string dir = Path.Combine(Path.GetTempPath(), "ja-frc-dry-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var fake = new FakeGrokMcpRunner();
        try
        {
            using var log = OpenLog(dir);
            Assert.True(GrokMcpBootstrap.EnsureAll("grok", log, dryRun: true, runner: fake));
            Assert.Empty(fake.Calls);
            string logText = File.ReadAllText(log.LogFile, Encoding.UTF8);
            Assert.Contains("mcp summary:", logText, StringComparison.Ordinal);
            Assert.Contains("jeeves=", logText, StringComparison.Ordinal);
            Assert.Contains("plan=", logText, StringComparison.Ordinal);
            Assert.Contains("bob=", logText, StringComparison.Ordinal);
        }
        finally
        {
            try { Directory.Delete(dir, recursive: true); } catch { /* temp */ }
        }
    }

    [Fact]
    public void EnsureAll_keeps_existing_registration_without_add()
  {
    string dir = Path.Combine(Path.GetTempPath(), "ja-frc-keep-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(dir);
    var fake = new FakeGrokMcpRunner();
    var sb = new StringBuilder();
    foreach (var ep in GrokMcpCatalog.Required())
      sb.AppendLine($"{ep.Name}: {ep.Url}");
    fake.Handlers["mcp list"] = _ => (0, sb.ToString(), "");
    try
    {
      using var log = OpenLog(dir);
      Assert.True(GrokMcpBootstrap.EnsureAll("grok", log, runner: fake));
      Assert.DoesNotContain(fake.Calls, c => c.StartsWith("mcp add ", StringComparison.Ordinal));
      Assert.Equal(3, fake.Calls.Count(c => c.StartsWith("mcp doctor ", StringComparison.Ordinal)));
    }
    finally
    {
      try { Directory.Delete(dir, recursive: true); } catch { /* temp */ }
    }
  }
}