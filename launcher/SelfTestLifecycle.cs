using System.Diagnostics;
using System.Text;

namespace JeevesAgent;

/// <summary>Hermetic lifecycle self-test (FR-H acceptance).</summary>
public static class SelfTestLifecycle
{
    public static int Run()
    {
        var failures = new List<string>();

        void Check(string name, Action body)
        {
            try
            {
                body();
                Console.WriteLine($"ok {name}");
            }
            catch (Exception ex)
            {
                failures.Add($"{name}: {ex.Message}");
                Console.Error.WriteLine($"fail {name}: {ex.Message}");
            }
        }

        Check("parse", () =>
        {
            var events = BoredPushParser.ParseNewLines(
                ["#redqueen rq-1 worker ready", "#marchhare mh-2 !bored"],
                ["redqueen", "marchhare"]).ToList();
            if (events.Count != 2) throw new InvalidOperationException("expected 2 events");
        });

        Check("tail", () =>
        {
            var dir = Path.Combine(Path.GetTempPath(), "ja-st-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            var inbound = Path.Combine(dir, "inbound-transcript.log");
            File.WriteAllText(inbound, "#walrus walrus-9 worker ready\n");
            var sw = new StringWriter();
            var loop = new InboundTranscriptPushLoop(sw, () => inbound, () => Path.Combine(dir, "st"));
            if (loop.RunOnceAtEnd(0) != 1) throw new InvalidOperationException("expected 1 wake");
            if (!sw.ToString().Contains("PUSH READY")) throw new InvalidOperationException("missing wake");
            Directory.Delete(dir, true);
        });

        Check("mutex", () =>
        {
            var name = @"Global\JeevesAgent-SelfTest-" + Guid.NewGuid().ToString("N");
            using var a = MonitorSingleInstance.TryAcquire(name);
            using var b = MonitorSingleInstance.TryAcquire(name);
            if (!a.Acquired) throw new InvalidOperationException("first must acquire");
            if (b.Acquired) throw new InvalidOperationException("second must refuse");
            using var other = MonitorSingleInstance.TryAcquire(MonitorSingleInstance.MutexNameForProcess(900000001));
            if (!other.Acquired) throw new InvalidOperationException("a different process name must acquire");
        });

        Check("hang-exit", () =>
        {
            using var p = Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c exit 1",
                CreateNoWindow = true,
                UseShellExecute = false,
            });
            p!.WaitForExit(10_000);
            var d = HangRecovery.EvaluateChild(p, DateTimeOffset.UtcNow);
            if (d.Action != HangAction.RecycleSeat) throw new InvalidOperationException("expected recycle");
        });

        Check("seat-check", () =>
        {
            if (SeatCheckLoop.DefaultPeriod != TimeSpan.FromMinutes(3))
                throw new InvalidOperationException("seat check period must be 3 minutes");
            if (SeatCheckLoop.DefaultCooldown != TimeSpan.FromMinutes(15))
                throw new InvalidOperationException("seat check cooldown must be 15 minutes");
            var writer = new StringWriter();
            var now = DateTimeOffset.Parse("2026-11-28T12:00:00Z");
            var loop = new SeatCheckLoop(writer, () => new SeatCheckInput(
                new[] { "SimonBarnett/bobiverse" },
                new[]
                {
                    new WorkItem("SimonBarnett/bobiverse", 10, false, false, "other", Array.Empty<string>()),
                },
                new[] { new Seat("ionos", "bob-ionos", true, true) },
                new Dictionary<string, DateTimeOffset>(),
                now,
                TimeSpan.FromMinutes(15)));
            var line = loop.Tick(now);
            if (line != "#ionos bob-ionos is stalled")
                throw new InvalidOperationException("unexpected stall line");
            if (writer.ToString().Trim() != line)
                throw new InvalidOperationException("stall line must be written to session stdin");
        });

        if (failures.Count > 0)
        {
            Console.Error.WriteLine(string.Join("; ", failures));
            return 1;
        }

        Console.WriteLine("self-test-lifecycle pass");
        return 0;
    }
}