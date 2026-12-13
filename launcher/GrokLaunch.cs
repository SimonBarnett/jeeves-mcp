using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace JeevesAgent;

public sealed record GrokLaunchPlan(
    string SessionId,
    string GrokCli,
    string SeatHostExe,
    IReadOnlyList<string> Arguments,
    string CommandLine,
    JeevesWeights? Weights)
{
    /// <summary>Child seat image (agent-host.exe).</summary>
    public string GrokExe => SeatHostExe;
}

/// <summary>Build grok argv with a fresh session id every start (FR-B S9).</summary>
public static class GrokLaunch
{
    public const string MonitorBrief =
        "You are the Jeeves monitoring agent. Load skills from the MCP servers jeeves at https://jeeves-mcp.ntsa.uk/mcp, plan at https://plan-mcp.ntsa.uk/mcp, and bob at https://bob-mcp.ntsa.uk/mcp. Do not read skill files from git or from .grok/skills.";

    public static string BriefFor(IReadOnlyList<string> enabledIds)
    {
        var eps = GrokMcpCatalog.Required(enabledIds);
        string listed = eps.Count == 0
            ? "none"
            : string.Join(", ", eps.Select(ep => ep.Name + " at " + ep.Url));
        return "You are the Jeeves monitoring agent. Load skills from the MCP servers "
            + listed
            + ". Do not read skill files from git or from .grok/skills.";
    }

    public static string NewSessionId() => Guid.NewGuid().ToString("D");

    public static string ResolveMonitorCwd(string workDir)
    {
        foreach (string candidate in new[]
                 {
                     workDir,
                     Environment.GetEnvironmentVariable("JEEVES_HOME") ?? "",
                     @"J:\",
                     @"C:\ai\jeeves",
                 })
        {
            if (string.IsNullOrWhiteSpace(candidate))
                continue;
            string script = Path.Combine(candidate, "scripts", "Invoke-JeevesMonitorCheck.ps1");
            if (File.Exists(script))
                return Path.GetFullPath(candidate);
        }
        string fallback = Path.Combine(AgentPaths.JeevesAgentRoot(), "work");
        Directory.CreateDirectory(fallback);
        return fallback;
    }

    public static GrokLaunchPlan Plan(
        string workDir,
        string? sessionId = null,
        string? grokExe = null,
        JeevesWeights? weights = null,
        string? dotnetHost = null)
    {
        sessionId ??= NewSessionId();
        // Skills are ignored via GROK_CONFIG. cwd must still be the jeeves tree
        // or the monitor script search walks the whole disk and the seat looks hung.
        string work = ResolveMonitorCwd(workDir);
        Directory.CreateDirectory(work);

        string requested = grokExe ?? Environment.GetEnvironmentVariable("JEEVES_AGENT_GROK") ?? "grok";
        string grokCli = SeatHost.ResolveGrokCli(requested);
        string seatHost = SeatHost.ResolveSeat(grokCli, dotnetHost);

        var args = new List<string>
        {
            "--cwd", work,
            "--session-id", sessionId,
            "--trust",
        };
        if (weights is not null)
        {
            args.Add("--model");
            args.Add(weights.Model);
            args.Add("--reasoning-effort");
            args.Add(weights.Effort);
        }
        // Positional prompt keeps the session open. -p is single-turn and exits.
        args.Add(BriefFor(weights?.EnabledMcps ?? Array.Empty<string>()));

        string cmd = QuoteCmd(seatHost, args);
        return new GrokLaunchPlan(sessionId, grokCli, seatHost, args, cmd, weights);
    }

    public static ProcessStartInfo ToStartInfo(GrokLaunchPlan plan, bool redirectStdin)
    {
        var psi = new ProcessStartInfo
        {
            FileName = plan.SeatHostExe,
            WorkingDirectory = plan.Arguments.Count > 1 ? plan.Arguments[1] : Environment.CurrentDirectory,
            UseShellExecute = false,
            RedirectStandardInput = redirectStdin,
            RedirectStandardError = false,
            RedirectStandardOutput = false,
            CreateNoWindow = false,
        };
        foreach (string a in plan.Arguments)
            psi.ArgumentList.Add(a);
        string userProfile = Environment.GetEnvironmentVariable("USERPROFILE")
                             ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
                             ?? "";
        string userSkills = Path.Combine(userProfile, ".grok", "skills").Replace('\\', '/');
        string gitSkills = "C:/ai/jeeves-mcp/.grok/skills";
        psi.Environment["GROK_CONFIG"] = BuildGrokConfig(plan.Weights, userSkills, gitSkills);
        // Keep child on the same interactive profile when parent was LocalSystem.
        if (!string.IsNullOrWhiteSpace(userProfile) && !AgentPaths.IsSystemProfilePath(userProfile))
            AgentInteractiveProfile.ApplyToProcessStartInfo(psi, userProfile);
        return psi;
    }

    public static string BuildGrokConfig(JeevesWeights? weights, string userSkills, string gitSkills)
    {
        var mcp = new Dictionary<string, object>();
<<<<<<< Updated upstream
        foreach (var ep in GrokMcpCatalog.Required(weights?.EnabledMcps))
=======
        foreach (var ep in GrokMcpCatalog.Active())
>>>>>>> Stashed changes
        {
            mcp[ep.Name] = new Dictionary<string, object>
            {
                ["url"] = ep.Url,
            };
        }
        var root = new Dictionary<string, object>
        {
            ["skills"] = new Dictionary<string, object>
            {
                ["ignore"] = new[] { userSkills, gitSkills },
            },
            // Seat must see jeeves/plan/bob even when LocalSystem cannot `mcp add`.
            ["mcp_servers"] = mcp,
        };
        if (weights is not null)
        {
            root["models"] = new Dictionary<string, object>
            {
                ["default"] = weights.Model,
                ["default_reasoning_effort"] = weights.Effort,
            };
            if (weights.ContextTokens > 0)
            {
                root["model"] = new Dictionary<string, object>
                {
                    [weights.Model] = new Dictionary<string, object>
                    {
                        ["context_window"] = weights.ContextTokens,
                    },
                };
            }
        }
        return JsonSerializer.Serialize(root);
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
