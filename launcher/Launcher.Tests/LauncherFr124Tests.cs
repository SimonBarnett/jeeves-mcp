using System.Text.Json;
using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

[Collection("AgentPathsEnv")]
public class LauncherFr124Tests
{
    static void WithoutBobGrokOverrides(Action body)
    {
        string? prevM = Environment.GetEnvironmentVariable("BOB_GROK_MODEL");
        string? prevE = Environment.GetEnvironmentVariable("BOB_GROK_EFFORT");
        try
        {
            Environment.SetEnvironmentVariable("BOB_GROK_MODEL", null);
            Environment.SetEnvironmentVariable("BOB_GROK_EFFORT", null);
            body();
        }
        finally
        {
            Environment.SetEnvironmentVariable("BOB_GROK_MODEL", prevM);
            Environment.SetEnvironmentVariable("BOB_GROK_EFFORT", prevE);
        }
    }

    const string Fixture = """
        {"agents":[
          {"agent":"Plan","model":"grok-4.7","context":"256","effort":"medium"},
          {"agent":"Jeeves","model":"grok-4.7","context":"256","effort":"low"}
        ]}
        """;

    [Fact]
    public void Models_webhook_uses_jeeves_row_not_a_stale_effort()
    {
        WithoutBobGrokOverrides(() =>
        {
            var w = ModelsWebhook.Parse(Fixture);
            Assert.Equal("grok-4.7", w.Model);
            Assert.Equal("low", w.Effort);
            Assert.Equal(256_000, w.ContextTokens);
        });
    }

    [Fact]
    public void Models_webhook_rejects_missing_jeeves_row()
    {
        var ex = Assert.Throws<InvalidOperationException>(() =>
            ModelsWebhook.Parse("""{"agents":[{"agent":"Plan","model":"grok-4.7","effort":"low"}]}"""));
        Assert.Contains("no Jeeves", ex.Message, StringComparison.Ordinal);
    }

    static string WriteFakeGrokBin()
    {
        string bin = Path.Combine(Path.GetTempPath(), "ja-124-bin-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(bin);
        File.WriteAllText(Path.Combine(bin, "grok.exe"), "");
        File.WriteAllText(Path.Combine(bin, "agent-host.exe"), "");
        return bin;
    }

    [Fact]
    public void Launch_plan_passes_model_and_effort_and_is_not_node()
    {
        string root = Path.Combine(Path.GetTempPath(), "ja-124-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        string grokBin = WriteFakeGrokBin();
        try
        {
            var w = ModelsWebhook.Parse(Fixture);
            var plan = GrokLaunch.Plan(root, weights: w, grokExe: Path.Combine(grokBin, "grok.exe"));
            Assert.Contains("--model", plan.Arguments);
            Assert.Contains("grok-4.7", plan.Arguments);
            Assert.Contains("--reasoning-effort", plan.Arguments);
            Assert.Contains("low", plan.Arguments);
            Assert.Equal(GrokLaunch.BriefFor(Array.Empty<string>()), plan.Arguments[^1]);
            Assert.EndsWith("agent-host.exe", plan.SeatHostExe, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("node.exe", plan.SeatHostExe, StringComparison.OrdinalIgnoreCase);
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
            try { Directory.Delete(grokBin, recursive: true); } catch { /* temp */ }
        }
    }

    [Fact]
    public void Seat_host_refuses_node()
    {
        string nodePath = Path.Combine(Path.GetTempPath(), "ja-node-" + Guid.NewGuid().ToString("N"), "node.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(nodePath)!);
        File.WriteAllText(nodePath, "");
        try
        {
            var ex = Assert.Throws<InvalidOperationException>(() =>
                SeatHost.ResolveSeat(@"C:\fake\grok.exe", nodePath));
            Assert.Contains("not node", ex.Message, StringComparison.Ordinal);
        }
        finally
        {
            try { Directory.Delete(Path.GetDirectoryName(nodePath)!, recursive: true); } catch { /* temp */ }
        }

        Assert.Throws<InvalidOperationException>(() =>
            SeatHost.ResolveSeat("grok", @"C:\missing\host.exe"));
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
        WithoutBobGrokOverrides(() =>
        {
            string grokBin = WriteFakeGrokBin();
            try
            {
                var lines = ConsoleOpening.Lines(
                    "--root J:\\",
                    @"J:\",
                    "session-1",
                    Path.Combine(grokBin, "agent-host.exe"),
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
            finally
            {
                try { Directory.Delete(grokBin, recursive: true); } catch { /* temp */ }
            }
        });
    }
}
