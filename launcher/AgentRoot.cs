namespace JeevesAgent;

public sealed record RootResolveResult(string Root, string Source);

/// <summary>Resolve skill tree via --root, JEEVES_AGENT_ROOT, or jeeves-agent junction (FR-B).</summary>
public static class AgentRoot
{
    public const string JunctionName = "jeeves-agent";
    public const string AgentsFile = "AGENTS.md";

    public static RootResolveResult Resolve(string? overrideRoot, string? exeDir)
    {
        exeDir = string.IsNullOrWhiteSpace(exeDir) ? AppContext.BaseDirectory : exeDir;
        string? raw = overrideRoot?.Trim();
        if (!string.IsNullOrWhiteSpace(raw))
        {
            string full = Path.GetFullPath(raw!);
            if (File.Exists(Path.Combine(full, AgentsFile)))
                return new RootResolveResult(full, "--root|JEEVES_AGENT_ROOT");
            // Tray --root often points at vendor\jeeves\jeeves-agent before that tree is installed.
            var shipped = JunctionWithAgents(exeDir);
            if (shipped is not null)
                return shipped;
            return new RootResolveResult(full, "--root|JEEVES_AGENT_ROOT");
        }

        string beside = Path.Combine(exeDir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), JunctionName);
        if (Directory.Exists(beside))
            return new RootResolveResult(Path.GetFullPath(beside), $"junction {JunctionName}");

        if (File.Exists(Path.Combine(exeDir, AgentsFile)))
            return new RootResolveResult(Path.GetFullPath(exeDir), "exe-directory");

        throw new RootResolveException(
            $"No Jeeves skill root: set --root or JEEVES_AGENT_ROOT, or place {JunctionName}\\ beside JeevesAgent.exe with {AgentsFile}.");
    }

    static RootResolveResult? JunctionWithAgents(string exeDir)
    {
        string beside = Path.Combine(
            exeDir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
            JunctionName);
        if (!File.Exists(Path.Combine(beside, AgentsFile)))
            return null;
        return new RootResolveResult(Path.GetFullPath(beside), $"junction {JunctionName}");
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