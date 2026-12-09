using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

/// <summary>MRB #149 hostile gates for FR #148 empty models effort default.</summary>
[Collection("AgentPathsEnv")]
public class LauncherMrb149Tests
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
    public void Models_webhook_whitespace_jeeves_effort_defaults_to_low()
    {
        WithoutBobGrokOverrides(() =>
        {
            const string json = """
                {"agents":[
                  {"agent":"Jeeves","model":"grok-4.7","context":"256","effort":"   "}
                ]}
                """;
            var w = ModelsWebhook.Parse(json);
            Assert.Equal("low", w.Effort);
        });
    }

    [Fact]
    public void Models_webhook_invalid_jeeves_effort_still_fails()
    {
        WithoutBobGrokOverrides(() =>
        {
            const string json = """
                {"agents":[
                  {"agent":"Jeeves","model":"grok-4.7","context":"256","effort":"turbo"}
                ]}
                """;
            var ex = Assert.Throws<InvalidOperationException>(() => ModelsWebhook.Parse(json));
            Assert.Contains("effort must be low, medium, or high", ex.Message, StringComparison.Ordinal);
        });
    }
}