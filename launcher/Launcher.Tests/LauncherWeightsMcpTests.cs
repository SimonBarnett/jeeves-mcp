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
}
