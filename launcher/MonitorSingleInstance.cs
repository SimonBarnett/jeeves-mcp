namespace JeevesAgent;

/// <summary>Single monitor seat (FR-H). Does not count toward 2-worker cap.</summary>
public sealed class MonitorSingleInstance : IDisposable
{
    public const string MutexName = @"Global\JeevesAgent-Monitor";

    private readonly Mutex? _mutex;
    public bool Acquired { get; }
    public string Reason { get; }

    private MonitorSingleInstance(Mutex? mutex, bool acquired, string reason)
    {
        _mutex = mutex;
        Acquired = acquired;
        Reason = reason;
    }

    public static MonitorSingleInstance TryAcquire(string? mutexName = null)
    {
        var name = string.IsNullOrWhiteSpace(mutexName) ? MutexName : mutexName!;
        try
        {
            var createdNew = false;
            var m = new Mutex(true, name, out createdNew);
            if (createdNew)
                return new MonitorSingleInstance(m, true, "ok");
            m.Dispose();
            return new MonitorSingleInstance(null, false, "ALREADY_RUNNING (FR-H single-instance)");
        }
        catch (UnauthorizedAccessException)
        {
            return new MonitorSingleInstance(null, false, "ALREADY_RUNNING (FR-H single-instance)");
        }
    }

    public void Dispose()
    {
        if (_mutex is null) return;
        try { _mutex.ReleaseMutex(); } catch { /* best effort */ }
        _mutex.Dispose();
    }
}