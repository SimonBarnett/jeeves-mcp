using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

[Collection("AgentPathsEnv")]
public class LauncherEmptyEffortTests
{
    [Fact]
    public void Parse_defaults_empty_effort_to_low()
    {
        string? prevM = Environment.GetEnvironmentVariable("BOB_GROK_MODEL");
        string? prevE = Environment.GetEnvironmentVariable("BOB_GROK_EFFORT");
        try
        {
            Environment.SetEnvironmentVariable("BOB_GROK_MODEL", null);
            Environment.SetEnvironmentVariable("BOB_GROK_EFFORT", null);
            var w = ModelsWebhook.Parse(
                """{"agents":[{"agent":"Jeeves","model":"grok-4.7","context":"","effort":""}]}""");
            Assert.Equal("grok-4.7", w.Model);
            Assert.Equal("low", w.Effort);
        }
        finally
        {
            Environment.SetEnvironmentVariable("BOB_GROK_MODEL", prevM);
            Environment.SetEnvironmentVariable("BOB_GROK_EFFORT", prevE);
        }
    }

    [Fact]
    public void Parse_honors_BOB_GROK_EFFORT_env()
    {
        string? prevM = Environment.GetEnvironmentVariable("BOB_GROK_MODEL");
        string? prevE = Environment.GetEnvironmentVariable("BOB_GROK_EFFORT");
        try
        {
            Environment.SetEnvironmentVariable("BOB_GROK_MODEL", null);
            Environment.SetEnvironmentVariable("BOB_GROK_EFFORT", "high");
            var w = ModelsWebhook.Parse(
                """{"agents":[{"agent":"Jeeves","model":"grok-4.7","context":"","effort":""}]}""");
            Assert.Equal("high", w.Effort);
        }
        finally
        {
            Environment.SetEnvironmentVariable("BOB_GROK_MODEL", prevM);
            Environment.SetEnvironmentVariable("BOB_GROK_EFFORT", prevE);
        }
    }
}
