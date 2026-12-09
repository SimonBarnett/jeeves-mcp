using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

/// <summary>MRB #149 hostile gates for FR #148 empty models effort default.</summary>
public class LauncherMrb149Tests
{
    [Fact]
    public void Models_webhook_whitespace_jeeves_effort_defaults_to_low()
    {
        const string json = """
            {"agents":[
              {"agent":"Jeeves","model":"grok-4.7","context":"256","effort":"   "}
            ]}
            """;
        var w = ModelsWebhook.Parse(json);
        Assert.Equal("low", w.Effort);
    }

    [Fact]
    public void Models_webhook_invalid_jeeves_effort_still_fails()
    {
        const string json = """
            {"agents":[
              {"agent":"Jeeves","model":"grok-4.7","context":"256","effort":"turbo"}
            ]}
            """;
        var ex = Assert.Throws<InvalidOperationException>(() => ModelsWebhook.Parse(json));
        Assert.Contains("effort must be low, medium, or high", ex.Message, StringComparison.Ordinal);
    }
}