using System.Diagnostics;
using System.Text;
using JeevesAgent;
using Xunit;

namespace Lifecycle.Tests;

public class BoredPushLifecycleTests
{
    private static readonly string[] DefaultShops =
        ["flamingo", "redqueen", "marchhare", "walrus", "wonderland"];

    [Fact]
    public void Parse_fixture_transcript_emits_ready_done_bored()
    {
        var lines = new[]
        {
            "#redqueen redqueen-1234 worker ready",
            "#flamingo flamingo-99 DONE FR SimonBarnett/bobiverse#1 https://example.invalid/1",
            "#marchhare marchhare-7 !bored",
            "#bobiverse Jeeves: noise",
        };
        var events = BoredPushParser.ParseNewLines(lines, DefaultShops).ToList();
        Assert.Equal(3, events.Count);
        Assert.Equal(PushKind.Ready, events[0].Kind);
        Assert.Equal("redqueen-1234", events[0].Nick);
        Assert.Equal("redqueen", events[0].Channel);
        Assert.Equal(PushKind.Done, events[1].Kind);
        Assert.Equal("flamingo-99", events[1].Nick);
        Assert.Equal(PushKind.Bored, events[2].Kind);
        Assert.Equal("marchhare-7", events[2].Nick);
    }

    [Fact]
    public void Tail_loop_writes_wake_lines_within_one_poll()
    {
        var dir = Path.Combine(Path.GetTempPath(), "jeeves-fr9-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var inbound = Path.Combine(dir, "inbound-transcript.log");
        try
        {
            File.WriteAllText(inbound, "#redqueen redqueen-55 worker ready\n", Encoding.UTF8);
            var stateDir = Path.Combine(dir, "state");
            var sw = new StringWriter();
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var loop = new InboundTranscriptPushLoop(
                sw,
                () => inbound,
                () => stateDir,
                poll: TimeSpan.FromMilliseconds(50),
                shops: DefaultShops);
            loop.RunOnceAtEnd(offsetStart: 0);
            var text = sw.ToString();
            Assert.Contains("READY", text, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("redqueen-55", text);
            Assert.Contains("PUSH", text);
        }
        finally
        {
            try { Directory.Delete(dir, recursive: true); } catch { /* best effort */ }
        }
    }

    [Fact]
    public void Distinct_process_mutexes_both_acquire()
    {
        using var first = MonitorSingleInstance.TryAcquire(MonitorSingleInstance.MutexNameForProcess(41001));
        using var second = MonitorSingleInstance.TryAcquire(MonitorSingleInstance.MutexNameForProcess(41002));
        Assert.True(first.Acquired);
        Assert.True(second.Acquired);
    }

    [Fact]
    public void New_agent_does_not_replay_or_share_another_agents_offset()
    {
        var dir = Path.Combine(Path.GetTempPath(), "jeeves-multi-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var inbound = Path.Combine(dir, "inbound-transcript.log");
        var state = Path.Combine(dir, "state");
        try
        {
            File.WriteAllText(inbound, "#redqueen redqueen-1 worker ready\n", Encoding.UTF8);
            var swA = new StringWriter();
            var swB = new StringWriter();
            var a = new InboundTranscriptPushLoop(swA, () => inbound, () => state, instanceId: "agent-a");
            var b = new InboundTranscriptPushLoop(swB, () => inbound, () => state, instanceId: "agent-b");
            Assert.Equal(0, a.PollNew());
            Assert.Equal(0, b.PollNew());
            File.AppendAllText(inbound, "#flamingo flamingo-2 !bored\n", Encoding.UTF8);
            Assert.Equal(1, a.PollNew());
            Assert.Equal(1, b.PollNew());
            Assert.Contains("flamingo-2", swA.ToString());
            Assert.Contains("flamingo-2", swB.ToString());
            Assert.DoesNotContain("redqueen-1", swA.ToString());
            Assert.DoesNotContain("redqueen-1", swB.ToString());
        }
        finally
        {
            try { Directory.Delete(dir, recursive: true); } catch { }
        }
    }

    [Fact]
    public void Single_instance_second_acquire_reports_already_running()
    {
        var name = @"Global\JeevesAgent-Test-" + Guid.NewGuid().ToString("N");
        using var first = MonitorSingleInstance.TryAcquire(name);
        Assert.True(first.Acquired);
        using var second = MonitorSingleInstance.TryAcquire(name);
        Assert.False(second.Acquired);
        Assert.Contains("ALREADY_RUNNING", second.Reason);
    }

    [Fact]
    public void Hang_recovery_exits_when_child_dies()
    {
        using var proc = Process.Start(new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = "/c exit 0",
            CreateNoWindow = true,
            UseShellExecute = false,
        });
        Assert.NotNull(proc);
        proc!.WaitForExit(5000);
        var decision = HangRecovery.EvaluateChild(proc, lastActivity: DateTimeOffset.UtcNow);
        Assert.Equal(HangAction.RecycleSeat, decision.Action);
    }

    [Fact]
    public void Format_wake_line_matches_monitor_skill_contract()
    {
        var ev = new PushEvent(PushKind.Bored, "walrus-1", "walrus");
        var line = PushWakeFormatter.Format(ev);
        Assert.StartsWith("PUSH BORED", line);
        Assert.Contains("nick=walrus-1", line);
        Assert.Contains("channel=#walrus", line);
    }
}