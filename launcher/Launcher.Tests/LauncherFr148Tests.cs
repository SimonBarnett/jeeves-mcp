using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

[Collection("AgentPathsEnv")]
public class LauncherFr148Tests
{
    static void WithoutBobGrokOverrides(Action body)
    {
        string? prevM = Environment.GetEnvironmentVariable("BOB_GROK_MODEL");
        string? prevE = Environment.GetEnvironmentVariable("BOB_GROK_EFFORT");
        try
        {
            Environment.SetEnvironmentVariable("BOB_GROK_MODEL", null);
            Environment.SetEnvironmentVariable("BOB_GROK_EFFORT", null);
            body();
        }
        finally
        {
            Environment.SetEnvironmentVariable("BOB_GROK_MODEL", prevM);
            Environment.SetEnvironmentVariable("BOB_GROK_EFFORT", prevE);
        }
    }

    [Fact]
    public void Models_webhook_empty_jeeves_effort_defaults_to_low()
    {
        WithoutBobGrokOverrides(() =>
        {
            const string json = """
                {"agents":[
                  {"agent":"Jeeves","model":"grok-4.7","context":"256","effort":""}
                ]}
                """;
            var w = ModelsWebhook.Parse(json);
            Assert.Equal("low", w.Effort);
            Assert.Equal("grok-4.7", w.Model);
        });
    }

    [Fact]
    public void Models_webhook_missing_jeeves_effort_defaults_to_low()
    {
        WithoutBobGrokOverrides(() =>
        {
            const string json = """
                {"agents":[
                  {"agent":"Jeeves","model":"grok-4.7","context":"256"}
                ]}
                """;
            var w = ModelsWebhook.Parse(json);
            Assert.Equal("low", w.Effort);
        });
    }
}