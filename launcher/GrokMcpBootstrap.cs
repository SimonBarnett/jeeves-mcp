using System.Text;

namespace JeevesAgent;

/// <summary>Idempotent register + doctor for jeeves, plan, and bob MCP (FR-C #4).</summary>
public static class GrokMcpBootstrap
{
    public static bool EnsureAll(
        string grokExe,
        AgentLog log,
        bool dryRun = false,
        IGrokMcpRunner? runner = null,
        IReadOnlyList<string>? enabledIds = null)
    {
<<<<<<< Updated upstream
        var endpoints = GrokMcpCatalog.Required(enabledIds);
=======
        var endpoints = GrokMcpCatalog.Active();
>>>>>>> Stashed changes
        if (dryRun)
            return LogDryRunPlan(endpoints, log);

        runner ??= new GrokMcpProcessRunner(grokExe);

        // LocalSystem cannot write ~/.grok MCP config (os error 5). Seat GROK_CONFIG
        // already injects mcp_servers; skip list/add/doctor noise under systemprofile.
        if (AgentInteractiveProfile.IsRunningUnderSystemProfile())
        {
            var skip = new StringBuilder();
            foreach (var ep in endpoints)
                skip.Append(ep.Name).Append('=').Append(ep.Url).Append(' ');
            log.Info("mcp summary: skipped-register (systemprofile; seat GROK_CONFIG has mcp_servers) "
                     + skip.ToString().Trim());
            return true;
        }

        // After ApplyIfSystemProfile, list/add should hit the interactive user's .grok.
        var (listRc, listOut, listErr) = WaitSpinner.Run(
            "mcp list",
            () => runner.Run(new[] { "mcp", "list" }));
        string listOutput = listOut;
        if (listRc != 0)
        {
            string listMsg = listOut + listErr;
            if (LooksLikeAccessDenied(listMsg))
            {
                log.Info("mcp list access denied: " + Trunc(listMsg));
                listOutput = "";
            }
            else
            {
                log.Fatal("grok mcp list failed: " + Trunc(listMsg));
                return false;
            }
        }

        var summary = new StringBuilder();
        foreach (var ep in endpoints)
        {
            if (!EnsureOne(ep, listOutput, log, runner))
                return false;
            summary.Append(ep.Name).Append('=').Append(ep.Url).Append(' ');
        }

        log.Info("mcp summary: " + summary.ToString().Trim());
        return true;
    }

    static bool EnsureOne(
        McpEndpoint ep,
        string listOutput,
        AgentLog log,
        IGrokMcpRunner runner)
    {
        string? current = GrokMcpCatalog.FindRegistrationLine(listOutput, ep.Name);
        bool registered = current is not null && GrokMcpCatalog.UrlMatches(current, ep.Url);

        if (!registered)
        {
            var (addRc, addOut, addErr) = WaitSpinner.Run(
                "mcp " + ep.Name,
                () => runner.Run(new[]
                {
                    "mcp", "add", "--transport", "http", ep.Name, ep.Url,
                }));
            if (addRc != 0)
            {
                string addMsg = addOut + addErr;
                if (LooksLikeAccessDenied(addMsg))
                    log.Info($"mcp register {ep.Name} skipped: " + Trunc(addMsg));
                else
                {
                    log.Fatal($"mcp register failed for {ep.Name}: " + Trunc(addMsg));
                    return false;
                }
            }
            else
                log.Info($"mcp register: {ep.Name} -> {ep.Url}");
        }
        else
        {
            log.Info($"mcp kept: {ep.Name} -> {Trunc(current ?? ep.Url)}");
        }

        var (docRc, docOut, docErr) = WaitSpinner.Run(
            "mcp doctor " + ep.Name,
            () => runner.Run(new[] { "mcp", "doctor", ep.Name }));
        string doctor = (docOut + docErr).Trim();
        bool ok = docRc == 0
                  && doctor.Contains("handshake OK", StringComparison.OrdinalIgnoreCase)
                  && !doctor.Contains("handshake failed", StringComparison.OrdinalIgnoreCase);
        if (!ok)
        {
            log.Info($"mcp doctor {ep.Name} not ready: " + Trunc(doctor));
            return true;
        }

        log.Info($"mcp doctor: {ep.Name} OK");
        return true;
    }

    static bool LogDryRunPlan(IReadOnlyList<McpEndpoint> endpoints, AgentLog log)
    {
        var summary = new StringBuilder();
        foreach (var ep in endpoints)
        {
            log.Info($"mcp dry-run: would register {ep.Name} -> {ep.Url}");
            summary.Append(ep.Name).Append('=').Append(ep.Url).Append(' ');
        }
        log.Info("mcp summary: " + summary.ToString().Trim());
        return true;
    }

    static string Trunc(string text, int max = 400)
    {
        string t = (text ?? "").Replace('\r', ' ').Replace('\n', ' ').Trim();
        return t.Length <= max ? t : t[..max] + "…";
    }

    /// <summary>Detect grok config I/O denied under LocalSystem (FR #150).</summary>
    public static bool LooksLikeAccessDenied(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return false;
        return text.Contains("Access is denied", StringComparison.OrdinalIgnoreCase)
               || text.Contains("Access Denied", StringComparison.OrdinalIgnoreCase)
               || text.Contains("os error 5", StringComparison.OrdinalIgnoreCase);
    }
}