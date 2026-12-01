namespace JeevesAgent;

public sealed record LaunchCli(
    string? RootOverride,
    bool DryRun,
    bool Smoke,
    bool SkipRepoSync,
    bool SelfTestLifecycle,
    bool PrintLaunchPlan)
{
    public static LaunchCli Parse(string[] args)
    {
        string? root = Environment.GetEnvironmentVariable("JEEVES_AGENT_ROOT");
        bool dry = false, smoke = false, skipSync = false, selfTest = false, printPlan = false;

        for (int i = 0; i < args.Length; i++)
        {
            string a = args[i];
            if (a.Equals("--self-test-lifecycle", StringComparison.OrdinalIgnoreCase))
            {
                selfTest = true;
                continue;
            }
            if (a.Equals("--dry-run", StringComparison.OrdinalIgnoreCase))
            {
                dry = true;
                continue;
            }
            if (a.Equals("--smoke", StringComparison.OrdinalIgnoreCase))
            {
                smoke = true;
                continue;
            }
            if (a.Equals("--skip-repo-sync", StringComparison.OrdinalIgnoreCase))
            {
                skipSync = true;
                continue;
            }
            if (a.Equals("--print-launch", StringComparison.OrdinalIgnoreCase))
            {
                printPlan = true;
                continue;
            }
            if (a.Equals("--root", StringComparison.OrdinalIgnoreCase))
            {
                if (i + 1 >= args.Length)
                    throw new ArgumentException("--root needs a directory");
                root = args[++i];
                continue;
            }
            if (a is "-h" or "--help" or "/?")
                throw new HelpRequestedException();

            throw new ArgumentException($"Unknown argument: {args[i]}");
        }

        return new LaunchCli(root, dry, smoke, skipSync, selfTest, printPlan);
    }
}

public sealed class HelpRequestedException : Exception;