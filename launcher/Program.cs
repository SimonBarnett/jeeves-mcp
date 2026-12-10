using System.Diagnostics;

namespace JeevesAgent;

/// <summary>
/// JeevesAgent.exe entry (FR-B launcher MVP + FR-H lifecycle in-process).
/// </summary>
public static class Program
{
    static MonitorSingleInstance? _monitorInstance;

    public static SeatCheckLoop StartSeatCheck(TextWriter sessionStdin, Func<SeatCheckInput> load, CancellationToken cancel)
    {
        var loop = new SeatCheckLoop(sessionStdin, load);
        _ = loop.RunAsync(cancel);
        return loop;
    }

    public static int Main(string[] args) => Run(args);

    public static int Run(string[] args)
    {
        LaunchCli cli;
        try
        {
            cli = LaunchCli.Parse(args);
        }
        catch (HelpRequestedException)
        {
            PrintHelp();
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("FATAL: " + ex.Message);
            return 2;
        }

        if (cli.SelfTestLifecycle)
            return SelfTestLifecycle.Run();

        string? exeDir = Path.GetDirectoryName(Environment.ProcessPath) ?? AppContext.BaseDirectory;

        AgentLog log;
        try
        {
            log = new AgentLog();
        }
        catch (AgentLogInitializationException ex)
        {
            Console.Error.WriteLine("FATAL: " + ex.Message);
            return 1;
        }

        using (log)
        {
        log.Info("=== JeevesAgent start args: " + string.Join(' ', args));
        // LocalSystem: point USERPROFILE at interactive user so grok MCP / seat use their .grok.
        AgentInteractiveProfile.ApplyIfSystemProfile(log);
        ConsoleBranding.Apply(exeDir);

        if (!cli.Smoke && !cli.DryRun && !cli.PrintLaunchPlan)
        {
            // Own mutex for this process only. Another JeevesAgent is a different
            // name, so it is not refused. Hold until exit so the name stays taken.
            _monitorInstance = MonitorSingleInstance.TryAcquire();
            if (!_monitorInstance.Acquired)
            {
                log.Info(_monitorInstance.Reason);
                return 0;
            }
        }

        string root;
        string rootSource;
        try
        {
            var resolved = AgentRoot.Resolve(cli.RootOverride, exeDir);
            AgentRoot.RequireAgents(resolved.Root);
            root = resolved.Root;
            rootSource = resolved.Source;
            log.Info($"root={root} ({rootSource})");
        }
        catch (RootResolveException ex)
        {
            log.Fatal(ex.Message);
            return 1;
        }

        JeevesWeights weights;
        try
        {
            weights = WaitSpinner.Run("models webhook", ModelsWebhook.Load);
        }
        catch (Exception ex)
        {
            log.Fatal("models webhook: " + ex.Message);
            return 1;
        }

        if (!cli.SkipRepoSync)
        {
            var sync = WaitSpinner.Run("repo-sync", () => RepoSync.TryFastForward(root, log));
            log.Info($"repo-sync: attempted={sync.Attempted} updated={sync.Updated} {sync.Detail}");
        }

        GrokLaunchPlan plan;
        try
        {
            plan = GrokLaunch.Plan(
                root,
                weights: weights,
                dotnetHost: Environment.GetEnvironmentVariable("JEEVES_AGENT_DOTNET_HOST"));
        }
        catch (InvalidOperationException ex)
        {
            log.Fatal(ex.Message);
            return 1;
        }

        log.Info($"session-id={plan.SessionId}");
        log.Info($"grok-plan: {plan.CommandLine}");
        foreach (string line in ConsoleOpening.Lines(
                     string.Join(' ', args),
                     root,
                     plan.SessionId,
                     plan.GrokExe,
                     weights,
                     GrokMcpCatalog.Required(weights.EnabledMcps)))
            log.Info(line);

        if (cli.Smoke)
        {
            log.Info("smoke: resolved root ok");
            return 0;
        }

        if (!GrokMcpBootstrap.EnsureAll(plan.GrokCli, log, dryRun: cli.DryRun || cli.PrintLaunchPlan, enabledIds: weights.EnabledMcps))
            return 1;

        if (cli.PrintLaunchPlan || cli.DryRun)
        {
            if (cli.DryRun)
                log.Info("dry-run: would start seat host with new session");
            if (cli.PrintLaunchPlan)
                log.Info("print-launch: MCP ok; grok plan logged above");
            return 0;
        }

        return LaunchWithLifecycle(plan, log);
        }
    }

    static int LaunchWithLifecycle(GrokLaunchPlan plan, AgentLog log)
    {
        var inbound = Environment.GetEnvironmentVariable("BOB_INBOUND_TRANSCRIPT")
                      ?? Path.Combine(
                          Environment.GetEnvironmentVariable("BOB_HOME") ?? @"C:\ai\bob\home",
                          "inbound-transcript.log");
        var stateBase = Path.Combine(AgentPaths.JeevesAgentRoot(), "monitor");
        Directory.CreateDirectory(stateBase);

        Process? child = null;
        try
        {
            var psi = GrokLaunch.ToStartInfo(plan, redirectStdin: true);
            child = Process.Start(psi);
            if (child is null)
            {
                log.Fatal("failed to start grok child");
                return 1;
            }

            log.Info($"child pid={child.Id}");
            // Leave stdout and stderr on the console so the seat window shows the turn.
            var stdin = child.StandardInput;
            var lifeCts = new CancellationTokenSource();
            var life = new AgentLifecycle(
                stdin,
                () => inbound,
                () => stateBase,
                EmptySeatLoad,
                () => child);
            var lifeTask = life.RunAsync(lifeCts.Token);

            child.WaitForExit();
            lifeCts.Cancel();
            try { lifeTask.Wait(TimeSpan.FromSeconds(5)); } catch { /* shutting down */ }
            return child.ExitCode;
        }
        catch (Exception ex)
        {
            log.Fatal("launch failed: " + ex.Message);
            return 1;
        }
        finally
        {
            try { child?.Dispose(); } catch { /* best effort */ }
        }
    }

    static SeatCheckInput EmptySeatLoad() => new(
        Array.Empty<string>(),
        Array.Empty<WorkItem>(),
        Array.Empty<Seat>(),
        new Dictionary<string, DateTimeOffset>(),
        DateTimeOffset.UtcNow,
        TimeSpan.FromMinutes(15));

    static void PrintHelp()
    {
        Console.WriteLine("""
JeevesAgent.exe — Jeeves MONITORING launcher (FR-B)

  --root <dir>           skill tree (default: JEEVES_AGENT_ROOT or jeeves-agent junction)
  --smoke                resolve root and exit 0 (no grok child)
  --dry-run              log planned grok start; no child
  --print-launch         print planned session-id + argv; exit 0
  --skip-repo-sync       skip git ff-only on main
  --self-test-lifecycle  hermetic FR-H self-test
  -h, --help             this text

Logs: %LOCALAPPDATA%\JeevesAgent\logs\
""");
    }
}