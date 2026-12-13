using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

public class LauncherWeightsMcpTests
{
    [Fact]
    public void Bob_only_weights_registers_bob()
    {
        var w = ModelsWebhook.Parse(
            """{"agents":[{"agent":"Jeeves","model":"grok-4.7","effort":"low","mcps":{"bob-mcp":true,"plan-mcp":false,"jeeves-mcp":false}}]}""");
        var eps = GrokMcpCatalog.Required(w.EnabledMcps);
        Assert.Single(eps);
        Assert.Equal("bob", eps[0].Name);
        Assert.Contains("bob-mcp.ntsa.uk", eps[0].Url);
        Assert.DoesNotContain(eps, ep => ep.Name is "plan" or "jeeves");
    }

    [Fact]
    public void Ticked_mcpInfo_url_outside_the_known_hosts_is_loaded()
    {
        var w = ModelsWebhook.Parse(
            """{"agents":[{"agent":"Jeeves","model":"grok-4.7","effort":"low","mcps":{"hours-mcp":true,"plan-mcp":false},"mcpInfo":{"hours-mcp":{"url":"https://hours-mcp.ntsa.uk/mcp"},"plan-mcp":{"url":"https://plan-mcp.ntsa.uk/mcp"}}}]}""");
        var eps = GrokMcpCatalog.Required(w.EnabledMcps, w.McpInfoUrls);
        Assert.Single(eps);
        Assert.Equal("hours-mcp", eps[0].Name);
        Assert.Equal("https://hours-mcp.ntsa.uk/mcp", eps[0].Url);
    }
}
