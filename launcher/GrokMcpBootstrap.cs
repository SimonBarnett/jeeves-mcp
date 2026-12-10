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
        var endpoints = GrokMcpCatalog.Required(enabledIds);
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
        if (listRc != 0)
        {
            // Still soft-fail: GROK_CONFIG mcp_servers on the seat covers register.
            log.Info("grok mcp list not ready: " + Trunc(listOut + listErr));
            log.Info("mcp summary: skipped-register (list failed; seat GROK_CONFIG has mcp_servers)");
            return true;
        }

        var summary = new StringBuilder();
        foreach (var ep in endpoints)
        {
            EnsureOne(ep, listOut, log, runner);
            summary.Append(ep.Name).Append('=').Append(ep.Url).Append(' ');
        }

        log.Info("mcp summary: " + summary.ToString().Trim());
        return true;
    }

    static void EnsureOne(
        McpEndpoint ep,
        string listOutput,
        AgentLog log,
        IGrokMcpRunner runner)
    {
        string? current = GrokMcpCatalog.FindRegistrationLine(listOutput, ep.Name);
        bool registered = current is not null && GrokMcpCatalog.UrlMatches(current, ep.Url);

        if (!registered)
        {
            var (addRc, addOut, addErr) = runner.Run(new[]
            {
                "mcp", "add", "--transport", "http", ep.Name, ep.Url,
            });
            if (addRc != 0)
            {
                // Access Denied under LocalSystem writing .grok config — continue; seat brief still names MCP URLs.
                log.Info($"mcp register {ep.Name} not ready: " + Trunc(addOut + addErr));
            }
            else
            {
                log.Info($"mcp register: {ep.Name} -> {ep.Url}");
            }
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
            return;
        }

        log.Info($"mcp doctor: {ep.Name} OK");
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
}
