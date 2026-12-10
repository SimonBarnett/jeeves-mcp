namespace JeevesAgent;

/// <summary>The seat child is a native .NET host beside grok, never grok.exe or node (FR #125).</summary>
public static class SeatHost
{
    public static readonly string[] SeatHostLeafNames = { "agent-host.exe", "agent.exe" };

    /// <summary>Resolve grok CLI path for MCP bootstrap (may be grok.exe).</summary>
    public static string ResolveGrokCli(string? requested)
    {
        string name = string.IsNullOrWhiteSpace(requested) ? "grok" : requested.Trim();
        if (Path.IsPathRooted(name) && File.Exists(name))
            return Path.GetFullPath(name);

        string? fromEnv = Environment.GetEnvironmentVariable("JEEVES_AGENT_GROK");
        if (!string.IsNullOrWhiteSpace(fromEnv))
        {
            string env = fromEnv.Trim();
            if (File.Exists(env))
                return Path.GetFullPath(env);
        }

        string? onPath = WhichOnPath(name);
        if (onPath is not null)
            return onPath;

        // LocalSystem PATH has no user grok. After ApplyIfSystemProfile, USERPROFILE
        // is the interactive user; grok lives in that profile's .grok\bin.
        string? inProfile = GrokBesideUserProfile(name);
        if (inProfile is not null)
            return inProfile;

        return name;
    }

    /// <summary>%USERPROFILE%\.grok\bin\&lt;grok&gt;.exe when the process PATH is the system account.</summary>
    public static string? GrokBesideUserProfile(string exe)
    {
        string? profile = Environment.GetEnvironmentVariable("USERPROFILE");
        if (string.IsNullOrWhiteSpace(profile) || AgentPaths.IsSystemProfilePath(profile))
            return null;
        string leaf = exe;
        if (!leaf.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            leaf += ".exe";
        string full = Path.Combine(profile, ".grok", "bin", leaf);
        return File.Exists(full) ? Path.GetFullPath(full) : null;
    }

    /// <summary>Seat process image: JEEVES_AGENT_DOTNET_HOST, else agent-host.exe beside grok.</summary>
    public static string ResolveSeat(string grokCliPath, string? dotnetHostOverride)
    {
        if (!string.IsNullOrWhiteSpace(dotnetHostOverride))
        {
            string host = dotnetHostOverride.Trim();
            if (!File.Exists(host))
                throw new InvalidOperationException("JEEVES_AGENT_DOTNET_HOST not found");
            RejectNode(host);
            return Path.GetFullPath(host);
        }

        string grokFull = Path.IsPathRooted(grokCliPath) && File.Exists(grokCliPath)
            ? Path.GetFullPath(grokCliPath)
            : WhichOnPath(grokCliPath) ?? throw new InvalidOperationException("grok CLI not found for seat host lookup");

        string dir = Path.GetDirectoryName(grokFull)!;
        foreach (string leaf in SeatHostLeafNames)
        {
            string candidate = Path.Combine(dir, leaf);
            if (!File.Exists(candidate))
                continue;
            RejectNode(candidate);
            return Path.GetFullPath(candidate);
        }

        throw new InvalidOperationException(
            "Jeeves agent seat requires agent-host.exe beside grok; grok.exe must not be the seat child. "
            + "Install Grok Build or set JEEVES_AGENT_DOTNET_HOST.");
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

    static string? WhichOnPath(string exe)
    {
        string leaf = exe;
        if (!leaf.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            leaf += ".exe";

        foreach (string dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';'))
        {
            if (string.IsNullOrWhiteSpace(dir))
                continue;
            string full = Path.Combine(dir.Trim(), leaf);
            if (File.Exists(full))
                return Path.GetFullPath(full);
        }

        return null;
    }
}