using System.Diagnostics;

namespace JeevesAgent;

/// <summary>
/// Worker-class monitor lifecycle host: bored push + seat check + hang (FR-H #9).
/// </summary>
public sealed class AgentLifecycle
{
    private readonly TextWriter _sessionStdin;
    private readonly Func<string> _inboundPath;
    private readonly Func<string> _stateDir;
    private readonly Func<SeatCheckInput> _seatLoad;
    private readonly Func<Process?> _childProcess;
    private DateTimeOffset _lastActivity = DateTimeOffset.UtcNow;

    public AgentLifecycle(
        TextWriter sessionStdin,
        Func<string> inboundPath,
        Func<string> stateDir,
        Func<SeatCheckInput> seatLoad,
        Func<Process?>? childProcess = null)
    {
        _sessionStdin = sessionStdin;
        _inboundPath = inboundPath;
        _stateDir = stateDir;
        _seatLoad = seatLoad;
        _childProcess = childProcess ?? (() => null);
    }

    public void NoteActivity() => _lastActivity = DateTimeOffset.UtcNow;

    public async Task RunAsync(CancellationToken cancel)
    {
        var push = new InboundTranscriptPushLoop(
            _sessionStdin,
            _inboundPath,
            _stateDir,
            onWake: NoteActivity);
        var seat = new SeatCheckLoop(_sessionStdin, _seatLoad);

        var pushTask = push.RunAsync(cancel);
        var seatTask = seat.RunAsync(cancel);
        var hangTask = RunHangAsync(cancel);

        await Task.WhenAll(pushTask, seatTask, hangTask);
    }

    private async Task RunHangAsync(CancellationToken cancel)
    {
        while (!cancel.IsCancellationRequested)
        {
            var child = _childProcess();
            var decision = HangRecovery.Tick(child, _lastActivity);
            if (decision.Action == HangAction.RecycleSeat)
            {
                _sessionStdin.WriteLine($"HANG {decision.Reason}");
                _sessionStdin.Flush();
                Environment.ExitCode = 8;
                return;
            }
            if (decision.Action == HangAction.LogStall)
            {
                _sessionStdin.WriteLine($"STALL {decision.Reason}");
                _sessionStdin.Flush();
                NoteActivity();
            }
            try { await Task.Delay(TimeSpan.FromMinutes(1), cancel); }
            catch (OperationCanceledException) { break; }
        }
    }
}