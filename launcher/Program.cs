namespace JeevesAgent;

/// <summary>
/// JeevesAgent.exe entry. The seat check is part of this process: after the
/// Grok session is started with redirected stdin, <see cref="SeatCheckLoop"/>
/// runs on a 3-minute timer and writes stall lines to that stdin.
/// Full launcher MVP (dual MCP, icon, vendor root) is jeeves-mcp#3. This
/// entry always owns the seat-check loop for whatever session stdin it is given.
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
        // The built exe starts the loop on the Grok stdin created by the launcher.
        // With no session yet (headless / CI), do not spawn Grok and do not write.
        Console.Error.WriteLine("JeevesAgent seat check is in-process. Pass a Grok session stdin via StartSeatCheck.");
        return 0;
    }
}
