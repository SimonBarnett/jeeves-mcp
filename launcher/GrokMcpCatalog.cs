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
        return Required(enabledIds, null);
    }

    public static IReadOnlyList<McpEndpoint> Required(IReadOnlyList<string>? enabledIds, IReadOnlyDictionary<string, string>? infoUrls)
    {
        if (enabledIds == null || enabledIds.Count == 0) return Array.Empty<McpEndpoint>();
        var picked = new List<McpEndpoint>();
        foreach (string id in enabledIds)
        {
            if (Bobiverse.AgentBase.BaseAgent.TryEndpoint(id, infoUrls, out string name, out string url))
                picked.Add(new McpEndpoint(name, url));
        }
        return picked;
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