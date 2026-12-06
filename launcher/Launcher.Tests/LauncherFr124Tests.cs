using System.Text.Json;
using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

public class LauncherFr124Tests
{
    const string Fixture = """
        {"agents":[
          {"agent":"Plan","model":"grok-4.7","context":"256","effort":"medium"},
          {"agent":"Jeeves","model":"grok-4.7","context":"256","effort":"low"}
        ]}
        """;

    [Fact]
    public void Models_webhook_uses_jeeves_row_not_a_stale_effort()
    {
        var w = ModelsWebhook.Parse(Fixture);
        Assert.Equal("grok-4.7", w.Model);
        Assert.Equal("low", w.Effort);
        Assert.Equal(256_000, w.ContextTokens);
    }

    [Fact]
    public void Models_webhook_rejects_missing_jeeves_row()
    {
        var ex = Assert.Throws<InvalidOperationException>(() =>
            ModelsWebhook.Parse("""{"agents":[{"agent":"Plan","model":"grok-4.7","effort":"low"}]}"""));
        Assert.Contains("no Jeeves", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Launch_plan_passes_model_and_effort_and_is_not_node()
    {
        string root = Path.Combine(Path.GetTempPath(), "ja-124-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var w = ModelsWebhook.Parse(Fixture);
            var plan = GrokLaunch.Plan(root, weights: w);
            Assert.Contains("--model", plan.Arguments);
            Assert.Contains("grok-4.7", plan.Arguments);
            Assert.Contains("--reasoning-effort", plan.Arguments);
            Assert.Contains("low", plan.Arguments);
            Assert.Equal(GrokLaunch.MonitorBrief, plan.Arguments[^1]);
            Assert.DoesNotContain("node.exe", plan.GrokExe, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("xai-grok-agent-host", plan.CommandLine, StringComparison.Ordinal);

            var psi = GrokLaunch.ToStartInfo(plan, redirectStdin: false);
            Assert.True(psi.Environment.TryGetValue("GROK_CONFIG", out string? config));
            using var doc = JsonDocument.Parse(config!);
            Assert.Equal("grok-4.7", doc.RootElement.GetProperty("models").GetProperty("default").GetString());
            Assert.Equal("low", doc.RootElement.GetProperty("models").GetProperty("default_reasoning_effort").GetString());
            Assert.Equal(256_000, doc.RootElement.GetProperty("model").GetProperty("grok-4.7").GetProperty("context_window").GetInt32());
            Assert.True(doc.RootElement.GetProperty("skills").GetProperty("ignore").GetArrayLength() >= 1);
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch { /* temp */ }
        }
    }

    [Fact]
    public void Seat_host_refuses_node()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => SeatHost.Resolve(@"C:\tools\node.exe", dotnetHost: null));
        Assert.Contains("not node", ex.Message, StringComparison.Ordinal);
        Assert.Throws<InvalidOperationException>(() =>
            SeatHost.Resolve("grok", dotnetHost: @"C:\missing\host.exe"));
    }

    [Fact]
    public void Spinner_frames_cycle_pipe_slash_dash_backslash()
    {
        Assert.Equal('|', WaitSpinner.Frame(0));
        Assert.Equal('/', WaitSpinner.Frame(1));
        Assert.Equal('-', WaitSpinner.Frame(2));
        Assert.Equal('\\', WaitSpinner.Frame(3));
        Assert.Equal('|', WaitSpinner.Frame(4));
    }

    [Fact]
    public void Opening_screen_names_agent_version_and_start_params()
    {
        var lines = ConsoleOpening.Lines(
            "--root J:\\",
            @"J:\",
            "session-1",
            "grok",
            ModelsWebhook.Parse(Fixture),
            GrokMcpCatalog.Required());
        string text = string.Join("\n", lines);
        Assert.Contains("Jeeves Agent", text, StringComparison.Ordinal);
        Assert.Contains(ConsoleOpening.VersionText(), text, StringComparison.Ordinal);
        Assert.Contains("runtime: .NET", text, StringComparison.Ordinal);
        Assert.Contains("start: --root J:\\", text, StringComparison.Ordinal);
        Assert.Contains("model: grok-4.7", text, StringComparison.Ordinal);
        Assert.Contains("effort: low", text, StringComparison.Ordinal);
        Assert.False(string.IsNullOrWhiteSpace(ConsoleOpening.VersionText()));
    }
}
