using JeevesAgent;
using Xunit;

namespace Lifecycle.Tests;

public class AgentLifecycleHostileTests
{
    [Fact]
    public void InboundTranscriptPushLoop_onWake_fires_once_per_emitted_push()
    {
        var dir = Path.Combine(Path.GetTempPath(), "jeeves-fr9-wake-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var inbound = Path.Combine(dir, "inbound-transcript.log");
        try
        {
            File.WriteAllText(
                inbound,
                "#redqueen redqueen-1 worker ready\n#walrus walrus-2 !bored\n");
            var wakes = 0;
            var sw = new StringWriter();
            var loop = new InboundTranscriptPushLoop(
                sw,
                () => inbound,
                () => Path.Combine(dir, "st"),
                onWake: () => wakes++);
            Assert.Equal(2, loop.RunOnceAtEnd(0));
            Assert.Equal(2, wakes);
        }
        finally
        {
            try { Directory.Delete(dir, recursive: true); } catch { /* best effort */ }
        }
    }

    [Fact]
    public async Task AgentLifecycle_RunAsync_writes_push_from_inbound_tail()
    {
        var dir = Path.Combine(Path.GetTempPath(), "jeeves-fr9-life-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var inbound = Path.Combine(dir, "inbound-transcript.log");
        File.WriteAllText(inbound, "");
        var sw = new StringWriter();
        var life = new AgentLifecycle(
            sw,
            () => inbound,
            () => Path.Combine(dir, "st"),
            () => new SeatCheckInput(
                Array.Empty<string>(),
                Array.Empty<WorkItem>(),
                Array.Empty<Seat>(),
                new Dictionary<string, DateTimeOffset>(),
                DateTimeOffset.UtcNow,
                TimeSpan.FromMinutes(15)));

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        var run = life.RunAsync(cts.Token);
        await Task.Delay(100);
        File.AppendAllText(inbound, "#walrus walrus-9 worker ready\n");
        for (var i = 0; i < 40 && !sw.ToString().Contains("PUSH READY"); i++)
            await Task.Delay(50);
        cts.Cancel();
        try { await run; } catch (OperationCanceledException) { }
        Assert.Contains("PUSH READY", sw.ToString());
        Assert.Contains("walrus-9", sw.ToString());
    }

    [Fact]
    public async Task RunAsync_composes_push_seat_and_hang_without_throw()
    {
        var dir = Path.Combine(Path.GetTempPath(), "jeeves-fr9-run-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var inbound = Path.Combine(dir, "inbound-transcript.log");
        File.WriteAllText(inbound, "");
        var sw = new StringWriter();
        var life = new AgentLifecycle(
            sw,
            () => inbound,
            () => Path.Combine(dir, "st"),
            () => new SeatCheckInput(
                Array.Empty<string>(),
                Array.Empty<WorkItem>(),
                Array.Empty<Seat>(),
                new Dictionary<string, DateTimeOffset>(),
                DateTimeOffset.UtcNow,
                TimeSpan.FromMinutes(15)));

        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));
        await life.RunAsync(cts.Token);
    }
}