using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

public class LauncherFr148Tests
{
    [Fact]
    public void Models_webhook_empty_jeeves_effort_defaults_to_low()
    {
        const string json = """
            {"agents":[
              {"agent":"Jeeves","model":"grok-4.7","context":"256","effort":""}
            ]}
            """;
        var w = ModelsWebhook.Parse(json);
        Assert.Equal("low", w.Effort);
        Assert.Equal("grok-4.7", w.Model);
    }

    [Fact]
    public void Models_webhook_missing_jeeves_effort_defaults_to_low()
    {
        const string json = """
            {"agents":[
              {"agent":"Jeeves","model":"grok-4.7","context":"256"}
            ]}
            """;
        var w = ModelsWebhook.Parse(json);
        Assert.Equal("low", w.Effort);
    }
}