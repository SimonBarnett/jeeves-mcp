using System.Diagnostics;

namespace JeevesAgent;

public enum HangAction
{
    None,
    RecycleSeat,
    LogStall,
}

public readonly record struct HangDecision(HangAction Action, string Reason);

/// <summary>
/// Minimal hang parity with bob-worker: recycle when the child agent exits or stalls past threshold.
/// </summary>
public static class HangRecovery
{
    public static readonly TimeSpan DefaultActivityThreshold = TimeSpan.FromMinutes(45);

    public static HangDecision EvaluateChild(Process? child, DateTimeOffset lastActivity, DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;
        if (child is null) return new HangDecision(HangAction.None, "no-child");
        if (child.HasExited)
            return new HangDecision(HangAction.RecycleSeat, $"child-exit code={child.ExitCode}");
        try
        {
            _ = child.Id;
        }
        catch (InvalidOperationException)
        {
            return new HangDecision(HangAction.RecycleSeat, "child-gone");
        }
        if (now.Value - lastActivity > DefaultActivityThreshold)
            return new HangDecision(HangAction.LogStall, $"stall>{DefaultActivityThreshold.TotalMinutes}m");
        return new HangDecision(HangAction.None, "ok");
    }

    public static HangDecision Tick(Process? child, DateTimeOffset lastActivity, Func<DateTimeOffset, TimeSpan, bool>? sawProgress = null)
    {
        var decision = EvaluateChild(child, lastActivity);
        if (decision.Action == HangAction.RecycleSeat) return decision;
        var idle = DateTimeOffset.UtcNow - lastActivity;
        if (sawProgress is not null && sawProgress(lastActivity, idle))
            return new HangDecision(HangAction.None, "progress");
        return decision;
    }
}