using System.Text.RegularExpressions;

namespace JeevesAgent;

public enum PushKind
{
    Ready,
    Done,
    Bored,
}

public readonly record struct PushEvent(PushKind Kind, string Nick, string Channel);

/// <summary>
/// FR-H / bobiverse#9879: parse inbound-transcript shop lines for worker ready / DONE / !bored.
/// IRC text comes from the in-service seat relay; no AgentIrc.dll.
/// </summary>
public static class BoredPushParser
{
    public static IEnumerable<PushEvent> ParseNewLines(IEnumerable<string> lines, IEnumerable<string> shopChannels)
    {
        var rx = BuildRegex(shopChannels);
        foreach (var line in lines)
        {
            var m = rx.Match(line);
            if (!m.Success) continue;
            var channel = m.Groups[1].Value;
            var nick = m.Groups[2].Value;
            var kindTag = m.Groups[3].Value.ToLowerInvariant();
            PushKind kind;
            if (kindTag.Contains("ready")) kind = PushKind.Ready;
            else if (kindTag == "done") kind = PushKind.Done;
            else if (kindTag == "!bored") kind = PushKind.Bored;
            else continue;
            yield return new PushEvent(kind, nick, channel);
        }
    }

    private static Regex BuildRegex(IEnumerable<string> shopChannels)
    {
        var alt = string.Join("|", shopChannels.Select(Regex.Escape));
        var pattern =
            $@"^#({alt})\s+([a-z0-9]+-\d+)\s+(worker\s+ready|DONE|!bored)\b";
        return new Regex(pattern, RegexOptions.CultureInvariant | RegexOptions.Compiled | RegexOptions.IgnoreCase);
    }
}

public static class PushWakeFormatter
{
    public static string Format(PushEvent ev)
    {
        var tag = ev.Kind switch
        {
            PushKind.Ready => "READY",
            PushKind.Done => "DONE",
            PushKind.Bored => "BORED",
            _ => "UNKNOWN",
        };
        var suffix = ev.Kind == PushKind.Bored ? " (fallback)" : "";
        return $"PUSH {tag}{suffix} nick={ev.Nick} channel=#{ev.Channel}";
    }
}