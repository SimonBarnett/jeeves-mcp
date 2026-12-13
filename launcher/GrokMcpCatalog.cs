using System.Text.Json;

namespace JeevesAgent;

/// <summary>Required hosted MCP servers for every JeevesAgent start (FR-C #4).</summary>
public static class GrokMcpCatalog
{
    public const string JeevesName = "jeeves";
    public const string PlanName = "plan";
    public const string BobName = "bob";

    public const string DefaultJeevesUrl = "https://jeeves-mcp.ntsa.uk/mcp";
    public const string DefaultPlanUrl = "https://plan-mcp.ntsa.uk/mcp";
    public const string DefaultBobUrl = "https://bob-mcp.ntsa.uk/mcp";

    public static IReadOnlyList<McpEndpoint> Required() => Required(null);

    /// <summary>Only the weights ids that are on. Null or empty registers nothing.</summary>
    public static IReadOnlyList<McpEndpoint> Required(IReadOnlyList<string>? enabledIds)
    {
        var all = new List<McpEndpoint>
        {
            new(JeevesName, ResolveUrl("JEEVES_AGENT_MCP_JEEVES_URL", DefaultJeevesUrl)),
            new(PlanName, ResolveUrl("JEEVES_AGENT_MCP_PLAN_URL", DefaultPlanUrl)),
            new(BobName, ResolveUrl("JEEVES_AGENT_MCP_BOB_URL", DefaultBobUrl)),
        };
        if (enabledIds == null || enabledIds.Count == 0) return Array.Empty<McpEndpoint>();
        var on = new HashSet<string>(enabledIds, StringComparer.OrdinalIgnoreCase);
        var picked = new List<McpEndpoint>();
        if (on.Contains("jeeves-mcp")) picked.Add(all[0]);
        if (on.Contains("plan-mcp")) picked.Add(all[1]);
        if (on.Contains("bob-mcp")) picked.Add(all[2]);
        if (on.Contains("priority-mcp")
            && Bobiverse.AgentBase.BaseAgent.McpHosts.TryGetValue("priority-mcp", out string? priorityUrl))
            picked.Add(new McpEndpoint("priority", priorityUrl));
        return picked;
    }

    static IReadOnlyList<McpEndpoint>? _session;

    /// <summary>When the weights row has an mcps object, only those ticked URLs are loaded.</summary>
    public static void SetSession(IReadOnlyList<McpEndpoint>? endpoints) => _session = endpoints;

    public static IReadOnlyList<McpEndpoint> Active() => _session ?? Required();

    public static List<McpEndpoint> Ticked(JsonElement row)
    {
        var selected = new List<McpEndpoint>();
        if (!row.TryGetProperty("mcps", out var flags) || flags.ValueKind != JsonValueKind.Object)
            return selected;
        if (!row.TryGetProperty("mcpInfo", out var info) || info.ValueKind != JsonValueKind.Object)
            return selected;
        foreach (var pair in flags.EnumerateObject())
        {
            if (!IsOn(pair.Value)) continue;
            if (!info.TryGetProperty(pair.Name, out var meta) || meta.ValueKind != JsonValueKind.Object)
                continue;
            if (!meta.TryGetProperty("url", out var urlEl) || urlEl.ValueKind != JsonValueKind.String)
                continue;
            string url = (urlEl.GetString() ?? "").Trim();
            if (url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                selected.Add(new McpEndpoint(pair.Name, url));
        }
        return selected;
    }

    public static bool RowHasMcpFlags(JsonElement row) =>
        row.TryGetProperty("mcps", out var flags) && flags.ValueKind == JsonValueKind.Object;

    static bool IsOn(JsonElement flag)
    {
        if (flag.ValueKind == JsonValueKind.True) return true;
        if (flag.ValueKind == JsonValueKind.String)
        {
            string text = flag.GetString() ?? "";
            return text.Equals("on", StringComparison.OrdinalIgnoreCase)
                || text.Equals("true", StringComparison.OrdinalIgnoreCase)
                || text == "1";
        }
        return false;
    }

    static string ResolveUrl(string envName, string fallback)
    {
        string? env = Environment.GetEnvironmentVariable(envName);
        return string.IsNullOrWhiteSpace(env) ? fallback : env.Trim();
    }

    public static bool UrlMatches(string? current, string expectedUrl)
    {
        string cur = (current ?? "").Trim();
        string want = expectedUrl.Trim();
        if (cur.Length == 0 || want.Length == 0) return false;
        if (cur.Equals(want, StringComparison.OrdinalIgnoreCase)) return true;
        return cur.Contains(want, StringComparison.OrdinalIgnoreCase);
    }

    public static string? FindRegistrationLine(string listOutput, string name)
    {
        foreach (string raw in (listOutput ?? "").Split('\n', '\r'))
        {
            string line = raw.Trim();
            if (line.Length == 0) continue;
            if (!line.StartsWith(name + ":", StringComparison.OrdinalIgnoreCase)) continue;
            return line[(name.Length + 1)..].Trim();
        }
        return null;
    }
}

public readonly record struct McpEndpoint(string Name, string Url);