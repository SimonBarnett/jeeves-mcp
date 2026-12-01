using System.Diagnostics;
using System.Text;

namespace JeevesAgent;

public interface IGrokMcpRunner
{
    (int ExitCode, string StdOut, string StdErr) Run(IReadOnlyList<string> arguments);
}

/// <summary>Runs <c>grok mcp …</c> subprocesses for the launcher.</summary>
public sealed class GrokMcpProcessRunner : IGrokMcpRunner
{
    public string GrokExe { get; }

    public GrokMcpProcessRunner(string grokExe) => GrokExe = grokExe;

    public (int ExitCode, string StdOut, string StdErr) Run(IReadOnlyList<string> arguments)
    {
        var psi = new ProcessStartInfo
        {
            FileName = GrokExe,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        foreach (string a in arguments)
            psi.ArgumentList.Add(a);

        using var p = Process.Start(psi) ?? throw new InvalidOperationException("grok start failed");
        string stdout = p.StandardOutput.ReadToEnd();
        string stderr = p.StandardError.ReadToEnd();
        p.WaitForExit(120_000);
        return (p.ExitCode, stdout, stderr);
    }
}