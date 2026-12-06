namespace JeevesAgent;

/// <summary>The seat image is never node.exe. A .NET host wins when one is configured (FR #125).</summary>
public static class SeatHost
{
    public static string Resolve(string requested, string? dotnetHost)
    {
        string exe = string.IsNullOrWhiteSpace(dotnetHost) ? (requested ?? "").Trim() : dotnetHost.Trim();
        if (exe.Length == 0)
            throw new InvalidOperationException("Jeeves agent seat host is empty");
        if (!string.IsNullOrWhiteSpace(dotnetHost) && !File.Exists(exe))
            throw new InvalidOperationException("JEEVES_AGENT_DOTNET_HOST not found");
        RejectNode(exe);
        return exe;
    }

    public static void RejectNode(string path)
    {
        string file = Path.GetFileName(path.Replace('/', '\\'));
        if (file.Equals("node.exe", StringComparison.OrdinalIgnoreCase)
            || file.Equals("node", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Jeeves agent seat host must be .NET, not node (" + file + ")");
        if (path.Contains("xai-grok-agent-host", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Jeeves agent seat host must be .NET, not the node agent-host script");
    }
}
