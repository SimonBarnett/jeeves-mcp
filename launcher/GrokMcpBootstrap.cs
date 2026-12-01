using System.Text;

namespace JeevesAgent;

/// <summary>Idempotent register + doctor for jeeves, plan, and bob MCP (FR-C #4).</summary>
public static class GrokMcpBootstrap
{
    public static bool EnsureAll(
        string grokExe,
        AgentLog log,
        bool dryRun = false,
        IGrokMcpRunner? runner = null)
    {
        var endpoints = GrokMcpCatalog.Required();
        if (dryRun)
            return LogDryRunPlan(endpoints, log);

        runner ??= new GrokMcpProcessRunner(grokExe);

        string listOut;
        if (dryRun)
        {
            listOut = "";
            log.Info("mcp dry-run: would run grok mcp list");
        }
        else
        {
            var (listRc, listOutRaw, listErr) = runner.Run(new[] { "mcp", "list" });
            if (listRc != 0)
            {
                log.Fatal("grok mcp list failed: " + Trunc(listOutRaw + listErr));
                return false;
            }

            listOut = listOutRaw;
        }

        var summary = new StringBuilder();
        foreach (var ep in endpoints)
        {
            if (!EnsureOne(ep, listOut, log, runner))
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
            var (addRc, addOut, addErr) = runner.Run(new[]
            {
                "mcp", "add", "--transport", "http", ep.Name, ep.Url,
            });
            if (addRc != 0)
            {
                log.Fatal($"mcp register failed for {ep.Name}: " + Trunc(addOut + addErr));
                return false;
            }
            log.Info($"mcp register: {ep.Name} -> {ep.Url}");
        }
        else
        {
            log.Info($"mcp kept: {ep.Name} -> {Trunc(current ?? ep.Url)}");
        }

        var (docRc, docOut, docErr) = runner.Run(new[] { "mcp", "doctor", ep.Name });
        string doctor = (docOut + docErr).Trim();
        bool ok = docRc == 0
                  && doctor.Contains("handshake OK", StringComparison.OrdinalIgnoreCase)
                  && !doctor.Contains("handshake failed", StringComparison.OrdinalIgnoreCase);
        if (!ok)
        {
            log.Fatal($"grok mcp doctor {ep.Name} failed: " + Trunc(doctor));
            return false;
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
}