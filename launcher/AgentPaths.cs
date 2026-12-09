using System.Runtime.InteropServices;
using System.Text;

namespace JeevesAgent;

/// <summary>
/// Writable LocalAppData-equivalent for JeevesAgent (FR #145: refuse systemprofile / LocalSystem).
/// </summary>
public static class AgentPaths
{
    public const string LocalAppDataOverrideVar = "JEEVES_AGENT_LOCALAPPDATA";

    public static bool IsSystemProfilePath(string? path) =>
        !string.IsNullOrEmpty(path)
        && path.Replace('/', '\\').Contains(@"\systemprofile", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// LocalAppData-equivalent directory (not including JeevesAgent leaf). Falls back to CommonApplicationData.
    /// </summary>
    public static string ResolveLocalAppData(string? overridePath = null)
    {
        foreach (string? cand in CandidatePaths(overridePath))
        {
            if (string.IsNullOrWhiteSpace(cand) || IsSystemProfilePath(cand))
                continue;
            return Path.GetFullPath(cand);
        }

        return Path.GetFullPath(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));
    }

    static IEnumerable<string?> CandidatePaths(string? overridePath)
    {
        yield return overridePath;
        yield return Environment.GetEnvironmentVariable(LocalAppDataOverrideVar);
        yield return Environment.GetEnvironmentVariable("LOCALAPPDATA");
        yield return Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        yield return TryWindowsInteractiveLocalAppData();
    }

    static string? TryWindowsInteractiveLocalAppData()
    {
        if (!OperatingSystem.IsWindows())
            return null;

        uint sessionId = WTSGetActiveConsoleSessionId();
        if (sessionId == unchecked((uint)-1))
            return null;
        if (!WTSQueryUserToken(sessionId, out IntPtr token) || token == IntPtr.Zero)
            return null;

        try
        {
            uint size = 0;
            _ = GetUserProfileDirectory(token, null!, ref size);
            if (size == 0)
                return null;
            var sb = new StringBuilder((int)size);
            if (!GetUserProfileDirectory(token, sb, ref size))
                return null;
            return Path.Combine(sb.ToString(), "AppData", "Local");
        }
        catch
        {
            return null;
        }
        finally
        {
            _ = CloseHandle(token);
        }
    }

    public static string JeevesAgentRoot(string? localAppData = null) =>
        Path.Combine(ResolveLocalAppData(localAppData), "JeevesAgent");

    public static void EnsureWritableDirectory(string directory)
    {
        try
        {
            Directory.CreateDirectory(directory);
            string probe = Path.Combine(directory, ".write-probe-" + Guid.NewGuid().ToString("N"));
            try
            {
                File.WriteAllText(probe, "");
            }
            finally
            {
                try { File.Delete(probe); } catch { /* best effort */ }
            }
        }
        catch (Exception ex)
        {
            throw new AgentLogInitializationException(
                $"Cannot create or write JeevesAgent log directory '{directory}': {ex.Message}");
        }
    }

    [DllImport("kernel32.dll")]
    static extern uint WTSGetActiveConsoleSessionId();

    [DllImport("wtsapi32.dll", SetLastError = true)]
    static extern bool WTSQueryUserToken(uint sessionId, out IntPtr token);

    [DllImport("userenv.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    static extern bool GetUserProfileDirectory(IntPtr hToken, StringBuilder lpProfileDir, ref uint lpdwSize);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool CloseHandle(IntPtr handle);
}

public sealed class AgentLogInitializationException : Exception
{
    public AgentLogInitializationException(string message) : base(message) { }
}