using System.Diagnostics;

namespace JeevesAgent;

/// <summary>Fast-forward jeeves-mcp on main when clean (FR-B / vision S1).</summary>
public static class RepoSync
{
    public const string ExpectedOrigin = "SimonBarnett/jeeves-mcp";

    public sealed record SyncResult(bool Attempted, bool Updated, string Detail);

    public static SyncResult TryFastForward(string root, AgentLog log, TimeSpan? timeout = null)
    {
        timeout ??= TimeSpan.FromSeconds(45);
        string gitDir = Path.Combine(root, ".git");
        if (!Directory.Exists(gitDir))
            return new SyncResult(false, false, "not a git clone (skip)");

        string origin = RunGit(root, timeout.Value, "remote", "get-url", "origin");
        if (origin.Length == 0 || !origin.Contains("jeeves-mcp", StringComparison.OrdinalIgnoreCase))
            return new SyncResult(false, false, $"origin not {ExpectedOrigin}");

        string branch = RunGit(root, timeout.Value, "rev-parse", "--abbrev-ref", "HEAD").Trim();
        if (!branch.Equals("main", StringComparison.OrdinalIgnoreCase))
            return new SyncResult(false, false, $"branch {branch} (skip ff on non-main)");

        if (RunGit(root, timeout.Value, "status", "--porcelain").Length > 0)
            return new SyncResult(false, false, "dirty working tree (skip pull)");

        RunGit(root, timeout.Value, "fetch", "origin", "main");
        int ff = RunGitExit(root, timeout.Value, "merge", "--ff-only", "--quiet", "origin/main");
        if (ff != 0)
            return new SyncResult(true, false, $"ff-only merge exit {ff}");

        log.Info("repo-sync: fast-forwarded main from origin");
        return new SyncResult(true, true, "ff-only ok");
    }

    static string RunGit(string cwd, TimeSpan timeout, params string[] args)
    {
        string label = "git " + (args.Length > 0 ? args[0] : "git");
        return WaitSpinner.Run(label, () => RunGitCore(cwd, timeout, args));
    }

    static string RunGitCore(string cwd, TimeSpan timeout, string[] args)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "git",
            WorkingDirectory = cwd,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        foreach (string a in args) psi.ArgumentList.Add(a);
        using var p = Process.Start(psi) ?? throw new InvalidOperationException("git start failed");
        if (!p.WaitForExit((int)timeout.TotalMilliseconds))
        {
            try { p.Kill(entireProcessTree: true); } catch { /* best effort */ }
            return "";
        }
        return (p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd()).Trim();
    }

    static int RunGitExit(string cwd, TimeSpan timeout, params string[] args)
    {
        string label = "git " + (args.Length > 0 ? args[0] : "git");
        return WaitSpinner.Run(label, () => RunGitExitCore(cwd, timeout, args));
    }

    static int RunGitExitCore(string cwd, TimeSpan timeout, string[] args)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "git",
            WorkingDirectory = cwd,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        foreach (string a in args) psi.ArgumentList.Add(a);
        using var p = Process.Start(psi);
        if (p is null) return -1;
        if (!p.WaitForExit((int)timeout.TotalMilliseconds))
        {
            try { p.Kill(entireProcessTree: true); } catch { /* best effort */ }
            return -2;
        }
        return p.ExitCode;
    }
}