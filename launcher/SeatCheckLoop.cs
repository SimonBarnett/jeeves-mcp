namespace JeevesAgent;

/// <summary>
/// In-process timer owned by JeevesAgent.exe. Writes a non-empty stall
/// message to the Grok session stdin. Never starts a second process.
/// </summary>
public sealed class SeatCheckLoop
{
    public static readonly TimeSpan DefaultPeriod = TimeSpan.FromMinutes(3);
    public static readonly TimeSpan DefaultCooldown = TimeSpan.FromMinutes(15);

    private readonly TextWriter _sessionStdin;
    private readonly Func<SeatCheckInput> _load;
    private readonly TimeSpan _period;
    private readonly TimeSpan _cooldown;
    private Dictionary<string, DateTimeOffset> _lastSent = new(StringComparer.Ordinal);

    public SeatCheckLoop(TextWriter sessionStdin, Func<SeatCheckInput> load, TimeSpan? period = null, TimeSpan? cooldown = null)
    {
        _sessionStdin = sessionStdin;
        _load = load;
        _period = period ?? DefaultPeriod;
        _cooldown = cooldown ?? DefaultCooldown;
    }

    public async Task RunAsync(CancellationToken cancel, Func<TimeSpan, CancellationToken, Task>? delay = null)
    {
        delay ??= Task.Delay;
        while (!cancel.IsCancellationRequested)
        {
            Tick(DateTimeOffset.UtcNow);
            try { await delay(_period, cancel); }
            catch (OperationCanceledException) { break; }
        }
    }

    /// <summary>One check. Returns the text written, or empty when nothing was written.</summary>
    public string Tick(DateTimeOffset now)
    {
        var loaded = _load();
        var input = loaded with { LastSent = _lastSent, Now = now, Cooldown = _cooldown };
        var result = SeatCheck.Evaluate(input);
        _lastSent = new Dictionary<string, DateTimeOffset>(result.LastSent, StringComparer.Ordinal);
        if (result.Message.Length == 0) return "";
        _sessionStdin.WriteLine(result.Message);
        _sessionStdin.Flush();
        return result.Message;
    }
}
