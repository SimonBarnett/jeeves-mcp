namespace JeevesAgent;

/// <summary>
/// One open PR or FR in a monitored repo. Held, fr-digest parent, and Depends-on are
/// already resolved by the caller; this type does not talk to GitHub.
/// </summary>
public sealed record WorkItem(
    string Repo,
    int Number,
    bool Held,
    bool FrDigestParent,
    string Originator,
    IReadOnlyList<string> DependsOn);

public sealed record Seat(string Machine, string Nick, bool Connected, bool Idle);

public sealed record SeatCheckInput(
    IReadOnlyList<string> MonitoredRepos,
    IReadOnlyList<WorkItem> Items,
    IReadOnlyList<Seat> Seats,
    IReadOnlyDictionary<string, DateTimeOffset> LastSent,
    DateTimeOffset Now,
    TimeSpan Cooldown);

public sealed record SeatCheckResult(
    string Message,
    IReadOnlyDictionary<string, DateTimeOffset> LastSent);

/// <summary>
/// Pure stall decision. No process, no IRC, no clock of its own.
/// </summary>
public static class SeatCheck
{
    public const string LineFormat = "#{0} {1} is stalled";

    public static string Key(string repo, int number) => repo + "#" + number.ToString();

    public static string SeatKey(string machine, string nick) => machine + "\n" + nick;

    public static SeatCheckResult Evaluate(SeatCheckInput input)
    {
        var repos = new HashSet<string>(input.MonitoredRepos, StringComparer.OrdinalIgnoreCase);
        var byKey = new Dictionary<string, WorkItem>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in input.Items)
        {
            if (!repos.Contains(item.Repo)) continue;
            byKey[Key(item.Repo, item.Number)] = item;
        }

        var excluded = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        bool IsExcluded(string key, HashSet<string> stack)
        {
            if (excluded.TryGetValue(key, out var known)) return known;
            if (!byKey.TryGetValue(key, out var item))
            {
                excluded[key] = false;
                return false;
            }
            if (!stack.Add(key)) return false;
            var hit = item.Held;
            if (!hit)
            {
                foreach (var dep in item.DependsOn)
                {
                    if (IsExcluded(dep, stack)) { hit = true; break; }
                }
            }
            stack.Remove(key);
            excluded[key] = hit;
            return hit;
        }

        var offerable = new List<WorkItem>();
        foreach (var item in byKey.Values)
        {
            // FR #133: digest chart issues are never implement seat jobs; offer children only.
            if (item.FrDigestParent) continue;
            if (IsExcluded(Key(item.Repo, item.Number), new HashSet<string>(StringComparer.OrdinalIgnoreCase)))
                continue;
            offerable.Add(item);
        }
        offerable.Sort(static (a, b) =>
        {
            var c = string.Compare(a.Repo, b.Repo, StringComparison.OrdinalIgnoreCase);
            return c != 0 ? c : a.Number.CompareTo(b.Number);
        });

        var last = new Dictionary<string, DateTimeOffset>(input.LastSent, StringComparer.Ordinal);
        if (offerable.Count == 0)
            return new SeatCheckResult("", last);

        var lines = new List<string>();
        var seats = input.Seats
            .OrderBy(s => s.Machine, StringComparer.OrdinalIgnoreCase)
            .ThenBy(s => s.Nick, StringComparer.OrdinalIgnoreCase)
            .ToList();
        foreach (var seat in seats)
        {
            if (!seat.Connected || !seat.Idle) continue;
            var eligible = false;
            foreach (var item in offerable)
            {
                if (string.Equals(item.Originator, seat.Nick, StringComparison.OrdinalIgnoreCase))
                    continue;
                eligible = true;
                break;
            }
            if (!eligible) continue;
            var sk = SeatKey(seat.Machine, seat.Nick);
            if (last.TryGetValue(sk, out var sent) && input.Now - sent < input.Cooldown)
                continue;
            lines.Add(string.Format(LineFormat, seat.Machine, seat.Nick));
            last[sk] = input.Now;
        }
        return new SeatCheckResult(string.Join("\n", lines), last);
    }
}
