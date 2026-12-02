using System.Diagnostics;
using System.Text;

namespace JeevesAgent;

public sealed record GrokLaunchPlan(
    string SessionId,
    string GrokExe,
    IReadOnlyList<string> Arguments,
    string CommandLine);

/// <summary>Build grok argv with a fresh session id every start (FR-B S9).</summary>
public static class GrokLaunch
{
    public const string MonitorBrief =
        "You are the Jeeves monitoring agent. Load skills from the MCP servers jeeves at https://jeeves.ntsa.uk/mcp, plan at https://plan.ntsa.uk/mcp, and bob at https://bob-mcp.ntsa.uk/mcp. Do not read skill files from git or from .grok/skills.";

    public static string NewSessionId() => Guid.NewGuid().ToString("D");

    public static GrokLaunchPlan Plan(string workDir, string? sessionId = null, string? grokExe = null)
    {
        sessionId ??= NewSessionId();
        // workDir is the product checkout. Do not use it as cwd: that loads .grok/skills from git.
        string work = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "JeevesAgent",
            "work");
        Directory.CreateDirectory(work);
        _ = workDir;

        grokExe ??= Environment.GetEnvironmentVariable("JEEVES_AGENT_GROK") ?? "grok";

        var args = new List<string>
        {
            "--cwd", work,
            "--session-id", sessionId,
            "--trust",
            "-p", MonitorBrief,
        };

        string cmd = QuoteCmd(grokExe, args);
        return new GrokLaunchPlan(sessionId, grokExe, args, cmd);
    }

    public static ProcessStartInfo ToStartInfo(GrokLaunchPlan plan, bool redirectStdin)
    {
        var psi = new ProcessStartInfo
        {
            FileName = plan.GrokExe,
            WorkingDirectory = plan.Arguments.Count > 1 ? plan.Arguments[1] : Environment.CurrentDirectory,
            UseShellExecute = false,
            RedirectStandardInput = redirectStdin,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            CreateNoWindow = false,
        };
        foreach (string a in plan.Arguments)
            psi.ArgumentList.Add(a);
        string userSkills = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".grok", "skills").Replace('\\', '/');
        string gitSkills = "C:/ai/jeeves-mcp/.grok/skills";
        psi.Environment["GROK_CONFIG"] =
            "{\"skills\":{\"ignore\":[\"" + userSkills + "\",\"" + gitSkills + "\"]}}";
        return psi;
    }

    static string QuoteCmd(string exe, IEnumerable<string> args)
    {
        var sb = new StringBuilder(exe);
        foreach (string a in args)
        {
            sb.Append(' ');
            sb.Append(QuoteWindowsArgument(a));
        }
        return sb.ToString();
    }

    static string QuoteWindowsArgument(string value)
    {
        if (value.Length > 0 && !value.Any(char.IsWhiteSpace) && !value.Contains('"'))
            return value;
        var result = new StringBuilder("\"");
        int slashes = 0;
        foreach (char c in value)
        {
            if (c == '\\') { slashes++; continue; }
            if (c == '"')
            {
                result.Append('\\', slashes * 2 + 1);
                result.Append(c);
            }
            else
            {
                result.Append('\\', slashes);
                result.Append(c);
            }
            slashes = 0;
        }
        result.Append('\\', slashes);
        result.Append('"');
        return result.ToString();
    }
}
