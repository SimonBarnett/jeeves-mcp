using System.Diagnostics;
using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

public class LauncherFrBTests
{
    static string RepoRoot => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    static string LauncherExe =>
        Path.Combine(RepoRoot, "launcher", "bin", "Debug", "net8.0", "JeevesAgent.exe");

    static (int Exit, string StdOut, string StdErr, string LogTail) RunExe(
        string exe,
        string workDir,
        IReadOnlyList<string> extraArgs,
        string? grokCliPath = null)
    {
        string logRoot = Path.Combine(workDir, "localappdata", "JeevesAgent", "logs");
        var psi = new ProcessStartInfo
        {
            FileName = exe,
            WorkingDirectory = workDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            Environment =
            {
                ["LOCALAPPDATA"] = Path.Combine(workDir, "localappdata"),
                ["JEEVES_AGENT_MODELS_JSON"] =
                    """{"agents":[{"agent":"Jeeves","model":"grok-4.7","context":"256","effort":"low"}]}""",
            },
        };
        if (grokCliPath is not null)
            psi.Environment["JEEVES_AGENT_GROK"] = grokCliPath;
        psi.ArgumentList.Add("--skip-repo-sync");
        foreach (string a in extraArgs)
            psi.ArgumentList.Add(a);

        using var p = Process.Start(psi) ?? throw new InvalidOperationException("exe start failed");
        string stdout = p.StandardOutput.ReadToEnd();
        string stderr = p.StandardError.ReadToEnd();
        p.WaitForExit(60_000);
        string logTail = "";
        if (Directory.Exists(logRoot))
        {
            var log = Directory.GetFiles(logRoot, "launcher-*.log").OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault();
            if (log is not null) logTail = File.ReadAllText(log);
        }
        return (p.ExitCode, stdout, stderr, logTail);
    }

    static string WriteTempRoot(bool withAgents = true)
    {
        string dir = Path.Combine(Path.GetTempPath(), "ja-frb-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        if (withAgents)
            File.WriteAllText(Path.Combine(dir, "AGENTS.md"), "# temp jeeves root\n");
        return dir;
    }

    static string WriteFakeGrokBin()
    {
        string bin = Path.Combine(Path.GetTempPath(), "ja-frb-bin-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(bin);
        File.WriteAllText(Path.Combine(bin, "grok.exe"), "");
        File.WriteAllText(Path.Combine(bin, "agent-host.exe"), "");
        return bin;
    }

    [Fact]
    public void GrokLaunch_plan_uses_distinct_session_ids()
    {
        string root = WriteTempRoot();
        string grokBin = WriteFakeGrokBin();
        string grokPath = Path.Combine(grokBin, "grok.exe");
        try
        {
            var a = GrokLaunch.Plan(root, grokExe: grokPath);
            var b = GrokLaunch.Plan(root, grokExe: grokPath);
            Assert.NotEqual(a.SessionId, b.SessionId);
            Assert.Contains("--session-id", a.CommandLine, StringComparison.Ordinal);
            Assert.Contains(a.SessionId, a.CommandLine, StringComparison.Ordinal);
        }
        finally
        {
            TryDelete(root);
            TryDelete(grokBin);
        }
    }

    [Fact]
    public void AgentRoot_fatal_when_agents_missing()
    {
        string dir = WriteTempRoot(withAgents: false);
        try
        {
            var ex = Assert.Throws<RootResolveException>(() =>
            {
                var r = AgentRoot.Resolve(dir, exeDir: dir);
                AgentRoot.RequireAgents(r.Root);
            });
            Assert.Contains("FATAL", ex.Message, StringComparison.Ordinal);
            Assert.Contains("AGENTS.md", ex.Message, StringComparison.Ordinal);
        }
        finally { TryDelete(dir); }
    }

    [Fact]
    public void AgentRoot_empty_tray_root_uses_shipped_agents_beside_exe()
    {
        string exeDir = WriteTempRoot(withAgents: false);
        string emptyRoot = WriteTempRoot(withAgents: false);
        string shipped = Path.Combine(exeDir, AgentRoot.JunctionName);
        Directory.CreateDirectory(shipped);
        File.WriteAllText(Path.Combine(shipped, AgentRoot.AgentsFile), "# shipped\n");
        try
        {
            var r = AgentRoot.Resolve(emptyRoot, exeDir);
            AgentRoot.RequireAgents(r.Root);
            Assert.Equal(Path.GetFullPath(shipped), r.Root);
        }
        finally
        {
            TryDelete(exeDir);
            TryDelete(emptyRoot);
        }
    }

    [Fact]
    public void Smoke_start_exits_zero_with_resolved_root()
    {
        string root = WriteTempRoot();
        string grokBin = WriteFakeGrokBin();
        string grokPath = Path.Combine(grokBin, "grok.exe");
        string exe = LauncherExe;
        Assert.True(File.Exists(exe), "build launcher/JeevesAgent.csproj before tests");
        try
        {
            var (exit, _, _, log) = RunExe(exe, root, ["--root", root, "--smoke"], grokPath);
            Assert.Equal(0, exit);
            Assert.Contains(root, log, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("smoke:", log, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            TryDelete(root);
            TryDelete(grokBin);
        }
    }

    [Fact]
    public void Missing_agents_writes_fatal_in_launcher_log()
    {
        string root = WriteTempRoot(withAgents: false);
        string exe = LauncherExe;
        Assert.True(File.Exists(exe), "build launcher/JeevesAgent.csproj before tests");
        try
        {
            var (exit, _, _, log) = RunExe(exe, root, ["--root", root, "--smoke"]);
            Assert.Equal(1, exit);
            Assert.Contains("FATAL", log, StringComparison.Ordinal);
            Assert.Contains("AGENTS.md", log, StringComparison.Ordinal);
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void Print_launch_twice_emits_different_session_ids_in_log()
    {
        string root = WriteTempRoot();
        string grokBin = WriteFakeGrokBin();
        string grokPath = Path.Combine(grokBin, "grok.exe");
        string exe = LauncherExe;
        Assert.True(File.Exists(exe), "build launcher/JeevesAgent.csproj before tests");
        try
        {
            var first = RunExe(exe, root, ["--root", root, "--print-launch"], grokPath);
            var second = RunExe(exe, root, ["--root", root, "--print-launch"], grokPath);
            Assert.Equal(0, first.Exit);
            Assert.Equal(0, second.Exit);
            var idPattern = new System.Text.RegularExpressions.Regex(
                @"session-id=([0-9a-f-]{36})",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            var ids = idPattern.Matches(first.LogTail + second.LogTail)
                .Select(m => m.Groups[1].Value)
                .ToList();
            Assert.True(ids.Count >= 2, "expected two session-id log lines");
            Assert.NotEqual(ids[^2], ids[^1]);
        }
        finally
        {
            TryDelete(root);
            TryDelete(grokBin);
        }
    }

    static void TryDelete(string dir)
    {
        try { Directory.Delete(dir, recursive: true); } catch { /* temp */ }
    }
}