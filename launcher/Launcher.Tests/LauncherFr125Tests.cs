using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

public class LauncherFr125Tests
{
    const string Fixture = """
        {"agents":[{"agent":"Jeeves","model":"grok-4.7","context":"256","effort":"low"}]}
        """;

    static (string GrokBin, string Root) WriteFixture()
    {
        string grokBin = Path.Combine(Path.GetTempPath(), "ja-125-bin-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(grokBin);
        File.WriteAllText(Path.Combine(grokBin, "grok.exe"), "");
        File.WriteAllText(Path.Combine(grokBin, "agent-host.exe"), "");
        string root = Path.Combine(Path.GetTempPath(), "ja-125-root-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return (grokBin, root);
    }

    [Fact]
    public void Launch_plan_uses_agent_host_beside_grok_not_grok_child()
    {
        var (grokBin, root) = WriteFixture();
        try
        {
            string grokPath = Path.Combine(grokBin, "grok.exe");
            var w = ModelsWebhook.Parse(Fixture);
            var plan = GrokLaunch.Plan(root, weights: w, grokExe: grokPath);
            Assert.Equal(Path.GetFullPath(grokPath), Path.GetFullPath(plan.GrokCli));
            Assert.Equal(Path.GetFullPath(Path.Combine(grokBin, "agent-host.exe")), Path.GetFullPath(plan.SeatHostExe));
            Assert.DoesNotContain("grok.exe", plan.CommandLine, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("xai-grok-agent-host", plan.CommandLine, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("node.exe", plan.CommandLine, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            TryDelete(grokBin);
            TryDelete(root);
        }
    }

    [Fact]
    public void Launch_plan_refuses_grok_only_when_no_native_host()
    {
        string grokBin = Path.Combine(Path.GetTempPath(), "ja-125-grokonly-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(grokBin);
        string root = Path.Combine(Path.GetTempPath(), "ja-125-root2-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            string grokPath = Path.Combine(grokBin, "grok.exe");
            File.WriteAllText(grokPath, "");
            var w = ModelsWebhook.Parse(Fixture);
            var ex = Assert.Throws<InvalidOperationException>(() => GrokLaunch.Plan(root, weights: w, grokExe: grokPath));
            Assert.Contains("agent-host.exe", ex.Message, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            TryDelete(grokBin);
            TryDelete(root);
        }
    }

    [Fact]
    public void JEEVES_AGENT_DOTNET_HOST_wins_over_sibling_lookup()
    {
        var (grokBin, root) = WriteFixture();
        string customHost = Path.Combine(grokBin, "custom-seat.exe");
        File.WriteAllText(customHost, "");
        try
        {
            var w = ModelsWebhook.Parse(Fixture);
            var plan = GrokLaunch.Plan(
                root,
                weights: w,
                grokExe: Path.Combine(grokBin, "grok.exe"),
                dotnetHost: customHost);
            Assert.Equal(Path.GetFullPath(customHost), Path.GetFullPath(plan.SeatHostExe));
        }
        finally
        {
            TryDelete(grokBin);
            TryDelete(root);
        }
    }

    static void TryDelete(string dir)
    {
        try { Directory.Delete(dir, recursive: true); } catch { /* temp */ }
    }
}