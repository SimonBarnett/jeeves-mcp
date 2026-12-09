using System.Diagnostics;
using Microsoft.Win32;

namespace JeevesAgent;

/// <summary>
/// When running as LocalSystem / systemprofile, resolve the interactive console
/// user profile so grok MCP config and the seat child use that home (not systemprofile).
/// </summary>
public static class AgentInteractiveProfile
{
    /// <summary>
    /// True once <see cref="ApplyIfSystemProfile"/> rewrote env away from systemprofile.
    /// Sticky so later checks still know the process started as LocalSystem.
    /// </summary>
    public static bool StartedAsSystemProfile { get; private set; }

    public static bool IsRunningUnderSystemProfile()
    {
        if (StartedAsSystemProfile)
            return true;
        string local = Environment.GetEnvironmentVariable("LOCALAPPDATA")
                       ?? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
                       ?? "";
        string profile = Environment.GetEnvironmentVariable("USERPROFILE")
                         ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
                         ?? "";
        return AgentPaths.IsSystemProfilePath(local) || AgentPaths.IsSystemProfilePath(profile);
    }

    /// <summary>
    /// Returns an interactive user profile directory (e.g. C:\Users\Administrator), or null.
    /// </summary>
    public static string? TryResolveUserProfile()
    {
        string? env = Environment.GetEnvironmentVariable("JEEVES_AGENT_USERPROFILE");
        if (!string.IsNullOrWhiteSpace(env) && Directory.Exists(env) && !AgentPaths.IsSystemProfilePath(env))
            return Path.GetFullPath(env);

        foreach (string path in EnumerateLoadedUserProfiles())
        {
            if (AgentPaths.IsSystemProfilePath(path))
                continue;
            string grokCfg = Path.Combine(path, ".grok", "config.toml");
            if (File.Exists(grokCfg))
                return path;
        }

        foreach (string path in EnumerateLoadedUserProfiles())
        {
            if (!AgentPaths.IsSystemProfilePath(path) && Directory.Exists(path))
                return path;
        }

        const string fallback = @"C:\Users\Administrator";
        if (Directory.Exists(fallback))
            return fallback;
        return null;
    }

    /// <summary>
    /// When under systemprofile, rewrite USERPROFILE/HOME/LOCALAPPDATA/APPDATA for this
    /// process so grok mcp and the seat child read the interactive user's .grok.
    /// Returns the profile applied, or null when not needed / unavailable.
    /// </summary>
    public static string? ApplyIfSystemProfile(AgentLog? log = null)
    {
        if (!IsRunningUnderSystemProfile())
            return null;

        StartedAsSystemProfile = true;

        string? profile = TryResolveUserProfile();
        if (string.IsNullOrWhiteSpace(profile))
        {
            log?.Info("systemprofile: no interactive user profile found; MCP may Access Denied");
            return null;
        }

        ApplyToEnvironment(profile);
        log?.Info("systemprofile: using interactive profile " + profile);
        return profile;
    }

    public static void ApplyToEnvironment(string profile)
    {
        string local = Path.Combine(profile, "AppData", "Local");
        string roaming = Path.Combine(profile, "AppData", "Roaming");
        Environment.SetEnvironmentVariable("USERPROFILE", profile);
        Environment.SetEnvironmentVariable("HOME", profile);
        string? root = Path.GetPathRoot(profile);
        if (!string.IsNullOrEmpty(root))
        {
            Environment.SetEnvironmentVariable("HOMEDRIVE", root.TrimEnd('\\', '/'));
            string homePath = profile.Length > root.Length
                ? "\\" + profile[root.Length..].TrimStart('\\', '/').Replace('/', '\\')
                : "\\";
            Environment.SetEnvironmentVariable("HOMEPATH", homePath);
        }
        if (Directory.Exists(local))
            Environment.SetEnvironmentVariable("LOCALAPPDATA", local);
        if (Directory.Exists(roaming))
            Environment.SetEnvironmentVariable("APPDATA", roaming);
    }

    public static void ApplyToProcessStartInfo(ProcessStartInfo psi, string profile)
    {
        string local = Path.Combine(profile, "AppData", "Local");
        string roaming = Path.Combine(profile, "AppData", "Roaming");
        psi.Environment["USERPROFILE"] = profile;
        psi.Environment["HOME"] = profile;
        string? root = Path.GetPathRoot(profile);
        if (!string.IsNullOrEmpty(root))
        {
            psi.Environment["HOMEDRIVE"] = root.TrimEnd('\\', '/');
            string homePath = profile.Length > root.Length
                ? "\\" + profile[root.Length..].TrimStart('\\', '/').Replace('/', '\\')
                : "\\";
            psi.Environment["HOMEPATH"] = homePath;
        }
        if (Directory.Exists(local))
            psi.Environment["LOCALAPPDATA"] = local;
        if (Directory.Exists(roaming))
            psi.Environment["APPDATA"] = roaming;
    }

    static IEnumerable<string> EnumerateLoadedUserProfiles()
    {
        var found = new List<string>();
        try
        {
            using var list = Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\ProfileList");
            if (list is null)
                return found;
            foreach (string sid in list.GetSubKeyNames())
            {
                try
                {
                    using var sub = list.OpenSubKey(sid);
                    string? path = sub?.GetValue("ProfileImagePath") as string;
                    if (string.IsNullOrWhiteSpace(path))
                        continue;
                    path = Environment.ExpandEnvironmentVariables(path);
                    if (Directory.Exists(path))
                        found.Add(Path.GetFullPath(path));
                }
                catch
                {
                    /* skip sid */
                }
            }
        }
        catch
        {
            /* registry unavailable */
        }
        return found;
    }
}
