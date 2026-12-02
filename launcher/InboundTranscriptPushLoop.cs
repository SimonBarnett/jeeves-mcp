using System.Text.Json;

namespace JeevesAgent;

/// <summary>
/// Tails inbound-transcript.log at sub-second poll and wakes the agent session stdin.
/// </summary>
public sealed class InboundTranscriptPushLoop
{
    public static readonly TimeSpan DefaultPoll = TimeSpan.FromSeconds(1);

    private readonly TextWriter _sessionStdin;
    private readonly Func<string> _inboundPath;
    private readonly Func<string> _stateDir;
    private readonly TimeSpan _poll;
    private readonly string[] _shops;
    private readonly Action? _onWake;
    private readonly string _instanceId;
    private long _offset;

    public InboundTranscriptPushLoop(
        TextWriter sessionStdin,
        Func<string> inboundPath,
        Func<string> stateDir,
        TimeSpan? poll = null,
        string[]? shops = null,
        Action? onWake = null,
        string? instanceId = null)
    {
        _sessionStdin = sessionStdin;
        _inboundPath = inboundPath;
        _stateDir = stateDir;
        _poll = poll ?? DefaultPoll;
        _shops = shops ?? ["flamingo", "redqueen", "marchhare", "walrus", "wonderland"];
        _onWake = onWake;
        _instanceId = string.IsNullOrWhiteSpace(instanceId)
            ? Environment.ProcessId.ToString(System.Globalization.CultureInfo.InvariantCulture)
            : instanceId!;
        _offset = LoadOffset();
    }

    public async Task RunAsync(CancellationToken cancel, Func<TimeSpan, CancellationToken, Task>? delay = null)
    {
        delay ??= Task.Delay;
        while (!cancel.IsCancellationRequested)
        {
            PollOnce();
            try { await delay(_poll, cancel); }
            catch (OperationCanceledException) { break; }
        }
    }

    /// <summary>Test helper: read from the current offset.</summary>
    public int PollNew() => PollOnce();

    /// <summary>Test helper: process through MaxEvents then stop.</summary>
    public int RunOnceAtEnd(long offsetStart, int maxEvents = 10)
    {
        _offset = offsetStart;
        return PollOnce(maxEvents);
    }

    private int PollOnce(int maxEvents = 0)
    {
        var path = _inboundPath();
        if (!File.Exists(path)) return 0;
        var len = new FileInfo(path).Length;
        if (len < _offset) _offset = 0;
        if (len <= _offset) return 0;

        var emitted = 0;
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        fs.Seek(_offset, SeekOrigin.Begin);
        using var sr = new StreamReader(fs, leaveOpen: true);
        var batch = new List<string>();
        string? line;
        while ((line = sr.ReadLine()) != null)
        {
            _offset = fs.Position;
            batch.Add(line);
        }

        foreach (var ev in BoredPushParser.ParseNewLines(batch, _shops))
        {
            var wake = PushWakeFormatter.Format(ev);
            _sessionStdin.WriteLine(wake);
            _sessionStdin.Flush();
            _onWake?.Invoke();
            AppendEventLog(wake);
            emitted++;
            if (maxEvents > 0 && emitted >= maxEvents) break;
        }

        SaveOffset(_offset);
        return emitted;
    }

    private string StateFile => Path.Combine(_stateDir(), "bored_push_state." + _instanceId + ".json");
    private string EventsFile => Path.Combine(_stateDir(), "bored-push-events.log");

    private long LoadOffset()
    {
        try
        {
            var dir = _stateDir();
            if (!Directory.Exists(dir)) return EndOfInbound();
            if (!File.Exists(StateFile)) return EndOfInbound();
            var json = File.ReadAllText(StateFile);
            var doc = JsonSerializer.Deserialize<BoredOffsetDoc>(json);
            return doc?.offset ?? 0;
        }
        catch { return EndOfInbound(); }
    }

    private long EndOfInbound()
    {
        try
        {
            var path = _inboundPath();
            if (!File.Exists(path)) return 0;
            return new FileInfo(path).Length;
        }
        catch { return 0; }
    }

    private void SaveOffset(long offset)
    {
        try
        {
            var dir = _stateDir();
            Directory.CreateDirectory(dir);
            var json = JsonSerializer.Serialize(new BoredOffsetDoc(offset, DateTimeOffset.UtcNow));
            File.WriteAllText(StateFile, json);
        }
        catch { /* log only in full launcher */ }
    }

    private void AppendEventLog(string line)
    {
        try
        {
            var dir = _stateDir();
            Directory.CreateDirectory(dir);
            File.AppendAllText(EventsFile, line + Environment.NewLine);
        }
        catch { }
    }

    private sealed class BoredOffsetDoc
    {
        public long offset { get; set; }
        public DateTimeOffset updated { get; set; }
        public BoredOffsetDoc() { }
        public BoredOffsetDoc(long offset, DateTimeOffset updated)
        {
            this.offset = offset;
            this.updated = updated;
        }
    }
}