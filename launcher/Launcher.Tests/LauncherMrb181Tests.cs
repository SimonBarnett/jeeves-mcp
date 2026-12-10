using Xunit;

namespace Launcher.Tests;

/// <summary>MRB #181: same-console grok launch keeps stdin attached; console prints MCP lines.</summary>
public class LauncherMrb181Tests
{
    static string ProgramSource()
    {
        string path = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Program.cs"));
        return File.ReadAllText(path);
    }

    [Fact]
    public void LaunchWithLifecycle_uses_same_console_not_redirected_stdin()
    {
        string src = ProgramSource();
        int launch = src.IndexOf("static int LaunchWithLifecycle", StringComparison.Ordinal);
        Assert.True(launch >= 0);
        string chunk = src[launch..];
        Assert.Contains("redirectStdin: false", chunk, StringComparison.Ordinal);
        Assert.Contains("console=same", chunk, StringComparison.Ordinal);
        Assert.DoesNotContain("new AgentLifecycle(", chunk, StringComparison.Ordinal);
    }

    [Fact]
    public void Run_writes_mcp_lines_to_console_before_child()
    {
        string src = ProgramSource();
        Assert.Contains("Console.WriteLine(ConsoleOpening.Title());", src, StringComparison.Ordinal);
        Assert.Contains("Console.WriteLine(\"MCP none\")", src, StringComparison.Ordinal);
        Assert.Contains("Console.WriteLine(\"MCP \" + ep.Name + \" \" + ep.Url);", src, StringComparison.Ordinal);
    }
}