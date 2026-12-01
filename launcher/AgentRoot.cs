namespace JeevesAgent;

public sealed record RootResolveResult(string Root, string Source);

/// <summary>Resolve skill tree via --root, JEEVES_AGENT_ROOT, or jeeves-agent junction (FR-B).</summary>
public static class AgentRoot
{
    public const string JunctionName = "jeeves-agent";
    public const string AgentsFile = "AGENTS.md";

    public static RootResolveResult Resolve(string? overrideRoot, string? exeDir)
    {
        string? raw = overrideRoot?.Trim();
        if (!string.IsNullOrWhiteSpace(raw))
            return new RootResolveResult(Path.GetFullPath(raw!), "--root|JEEVES_AGENT_ROOT");

        exeDir = string.IsNullOrWhiteSpace(exeDir) ? AppContext.BaseDirectory : exeDir;
        string beside = Path.Combine(exeDir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), JunctionName);
        if (Directory.Exists(beside))
            return new RootResolveResult(Path.GetFullPath(beside), $"junction {JunctionName}");

        if (File.Exists(Path.Combine(exeDir, AgentsFile)))
            return new RootResolveResult(Path.GetFullPath(exeDir), "exe-directory");

        throw new RootResolveException(
            $"No Jeeves skill root: set --root or JEEVES_AGENT_ROOT, or place {JunctionName}\\ beside JeevesAgent.exe with {AgentsFile}.");
    }

    public static void RequireAgents(string root)
    {
        string agents = Path.Combine(root, AgentsFile);
        if (!File.Exists(agents))
            throw new RootResolveException($"FATAL: missing {AgentsFile} at resolved root {root}");
    }
}

public sealed class RootResolveException : Exception
{
    public RootResolveException(string message) : base(message) { }
}