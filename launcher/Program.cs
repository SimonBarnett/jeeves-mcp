namespace JeevesAgent;

/// <summary>
/// JeevesAgent.exe entry (FR-B launcher MVP + FR-H lifecycle in-process).
/// Push READY/DONE/!bored reads inbound-transcript from the in-service seat; no AgentIrc.dll.
/// </summary>
public static class Program
{
    public static SeatCheckLoop StartSeatCheck(TextWriter sessionStdin, Func<SeatCheckInput> load, CancellationToken cancel)
    {
        var loop = new SeatCheckLoop(sessionStdin, load);
        _ = loop.RunAsync(cancel);
        return loop;
    }

    public static int Main(string[] args)
    {
        if (args.Any(a => a.Equals("--self-test-lifecycle", StringComparison.OrdinalIgnoreCase)))
            return SelfTestLifecycle.Run();

        using var inst = MonitorSingleInstance.TryAcquire();
        if (!inst.Acquired)
        {
            Console.Error.WriteLine(inst.Reason);
            return 0;
        }

        var inbound = Environment.GetEnvironmentVariable("BOB_INBOUND_TRANSCRIPT")
            ?? Path.Combine(
                Environment.GetEnvironmentVariable("BOB_HOME") ?? @"C:\ai\bob\home",
                "inbound-transcript.log");
        var stateBase = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) ?? "",
            "JeevesAgent",
            "monitor");
        Directory.CreateDirectory(stateBase);

        Console.Error.WriteLine(
            "JeevesAgent FR-H: lifecycle host armed (push+seat-check+hang). Grok spawn is FR-B #3.");
        Console.Error.WriteLine($"inbound={inbound} state={stateBase}");

        // Headless until FR-B wires Grok stdin; lifecycle types are exercised via --self-test-lifecycle.
        Console.Error.WriteLine("Pass --self-test-lifecycle for hermetic gates.");
        return 0;
    }
}