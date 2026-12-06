using System.Reflection;

namespace JeevesAgent;

public static class ConsoleOpening
{
    public static string VersionText()
    {
        var asm = typeof(ConsoleOpening).Assembly;
        string? info = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrWhiteSpace(info))
        {
            int plus = info.IndexOf('+');
            return plus > 0 ? info[..plus] : info;
        }
        return asm.GetName().Version?.ToString(3) ?? "0.0.0";
    }

    public static string Title() => "Jeeves Agent " + VersionText();

    public static IReadOnlyList<string> Lines(
        string args,
        string root,
        string sessionId,
        string seatHost,
        JeevesWeights weights,
        IReadOnlyList<McpEndpoint> mcp)
    {
        var lines = new List<string>
        {
            "Jeeves Agent " + VersionText(),
            "runtime: .NET",
            "start: " + args,
            "root: " + root,
            "session: " + sessionId,
            "seat: " + seatHost,
            "model: " + weights.Model,
            "effort: " + weights.Effort,
            "context: " + weights.ContextLabel,
        };
        foreach (var ep in mcp)
            lines.Add("mcp: " + ep.Name + "=" + ep.Url);
        return lines;
    }
}
