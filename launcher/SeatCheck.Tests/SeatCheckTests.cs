using JeevesAgent;
using Xunit;

namespace SeatCheck.Tests;

public class SeatCheckTests
{
    static WorkItem Fr(
        string repo,
        int n,
        bool held = false,
        bool frDigestParent = false,
        string originator = "",
        params string[] depends) =>
        new(repo, n, held, frDigestParent, originator, depends);

    static SeatCheckInput Input(
        WorkItem[] items,
        Seat[] seats,
        string[]? monitored = null,
        DateTimeOffset? now = null,
        Dictionary<string, DateTimeOffset>? last = null) =>
        new(
            monitored ?? new[] { "SimonBarnett/bobiverse" },
            items,
            seats,
            last ?? new Dictionary<string, DateTimeOffset>(),
            now ?? DateTimeOffset.Parse("2026-11-28T12:00:00Z"),
            TimeSpan.FromMinutes(15));

    [Fact]
    public void Fr_digest_parent_excludes_itself_even_when_child_is_free()
    {
        var items = new[]
        {
            Fr("SimonBarnett/jeeves-mcp", 123, frDigestParent: true),
            Fr("SimonBarnett/jeeves-mcp", 125, depends: "SimonBarnett/jeeves-mcp#123"),
        };
        var seats = new[] { new Seat("marchhare", "marchhare-cursor2", true, true) };
        var result = JeevesAgent.SeatCheck.Evaluate(
            Input(items, seats, monitored: new[] { "SimonBarnett/jeeves-mcp" }));
        Assert.Equal("#marchhare marchhare-cursor2 is stalled", result.Message);
    }

    [Fact]
    public void Digest_parent_alone_is_not_offerable()
    {
        var items = new[] { Fr("SimonBarnett/jeeves-mcp", 123, frDigestParent: true) };
        var seats = new[] { new Seat("marchhare", "marchhare-cursor2", true, true) };
        Assert.Equal("", JeevesAgent.SeatCheck.Evaluate(
            Input(items, seats, monitored: new[] { "SimonBarnett/jeeves-mcp" })).Message);
    }

    [Fact]
    public void Held_parent_excludes_child_and_writes_nothing()
    {
        var items = new[]
        {
            Fr("SimonBarnett/bobiverse", 2, held: true),
            Fr("SimonBarnett/bobiverse", 3, depends: "SimonBarnett/bobiverse#2"),
        };
        var seats = new[] { new Seat("ionos", "bob-ionos", true, true) };
        var result = JeevesAgent.SeatCheck.Evaluate(Input(items, seats));
        Assert.Equal("", result.Message);
    }

    [Fact]
    public void Free_fr_and_idle_seat_emits_one_line()
    {
        var items = new[] { Fr("SimonBarnett/bobiverse", 10, originator: "other") };
        var seats = new[] { new Seat("ionos", "bob-ionos", true, true) };
        var result = JeevesAgent.SeatCheck.Evaluate(Input(items, seats));
        Assert.Equal("#ionos bob-ionos is stalled", result.Message);
    }

    [Fact]
    public void Busy_seat_is_not_stalled()
    {
        var items = new[] { Fr("SimonBarnett/bobiverse", 10) };
        var seats = new[] { new Seat("ionos", "bob-ionos", true, false) };
        Assert.Equal("", JeevesAgent.SeatCheck.Evaluate(Input(items, seats)).Message);
    }

    [Fact]
    public void Self_originated_work_only_is_not_stalled()
    {
        var items = new[] { Fr("SimonBarnett/bobiverse", 10, originator: "bob-ionos") };
        var seats = new[] { new Seat("ionos", "bob-ionos", true, true) };
        Assert.Equal("", JeevesAgent.SeatCheck.Evaluate(Input(items, seats)).Message);
    }

    [Fact]
    public void Cooldown_suppresses_the_same_seat_for_15_minutes()
    {
        var writer = new StringWriter();
        var now = DateTimeOffset.Parse("2026-11-28T12:00:00Z");
        var loop = new SeatCheckLoop(writer, () => Input(
            new[] { Fr("SimonBarnett/bobiverse", 10) },
            new[] { new Seat("ionos", "bob-ionos", true, true) }),
            period: TimeSpan.FromMinutes(3));
        Assert.Equal("#ionos bob-ionos is stalled", loop.Tick(now));
        writer.GetStringBuilder().Clear();
        Assert.Equal("", loop.Tick(now.AddMinutes(3)));
        Assert.Equal("", writer.ToString());
        Assert.Equal("#ionos bob-ionos is stalled", loop.Tick(now.AddMinutes(15)));
    }

    [Fact]
    public void Empty_result_does_not_write()
    {
        var writer = new StringWriter();
        var loop = new SeatCheckLoop(writer, () => Input(Array.Empty<WorkItem>(), Array.Empty<Seat>()));
        Assert.Equal("", loop.Tick(DateTimeOffset.Parse("2026-11-28T12:00:00Z")));
        Assert.Equal("", writer.ToString());
    }
}
