namespace JeevesAgent;

/// <summary>
/// Resolve writable LocalAppData for launcher logs/state (jeeves-mcp#145).
/// Never CreateDirectory under LocalSystem systemprofile.
/// </summary>
public static class AgentPaths
{
    public static bool IsSystemProfilePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return false;
        string n = path.Replace('/', '\\');
        return n.Contains("\\systemprofile", StringComparison.OrdinalIgnoreCase)
               || n.EndsWith("\\systemprofile", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Returns a LocalAppData-equivalent directory (not including the JeevesAgent leaf).
    /// Override order: explicit arg, JEEVES_AGENT_LOCALAPPDATA, LOCALAPPDATA, SpecialFolder,
    /// then CommonApplicationData when the only candidates are systemprofile.
    /// </summary>
    public static string ResolveLocalAppData(string? overridePath = null)
    {
        foreach (string? cand in new[]
                 {
                     overridePath,
                     Environment.GetEnvironmentVariable("JEEVES_AGENT_LOCALAPPDATA"),
                     Environment.GetEnvironmentVariable("LOCALAPPDATA"),
                     Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                 })
        {
            if (string.IsNullOrWhiteSpace(cand))
                continue;
            if (IsSystemProfilePath(cand))
                continue;
            return cand;
        }

        return Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
    }
}
