using Bobiverse.AgentBase;
using JeevesAgent;
using Xunit;

namespace Launcher.Tests;

public class LauncherBaseAgentMcpTests
{
    [Fact]
    public void Missing_mcps_object_means_register_all_three_defaults()
    {
        var agent = BaseAgent.Parse(
            """{"agents":[{"agent":"Jeeves","model":"grok-4.7","effort":"low"}]}""",
            "Jeeves");
        Assert.NotNull(agent);
        Assert.Null(agent!.EnabledMcps);
        Assert.Equal(3, GrokMcpCatalog.Required(agent.EnabledMcps).Count);
    }

    [Fact]
    public void Priority_mcp_only_when_weights_row_enables_it()
    {
        var agent = BaseAgent.Parse(
            """{"agents":[{"agent":"Jeeves","model":"grok-4.7","effort":"low","mcps":{"priority-mcp":true,"jeeves-mcp":false,"plan-mcp":false,"bob-mcp":false}}]}""",
            "Jeeves");
        var eps = GrokMcpCatalog.Required(agent!.EnabledMcps);
        Assert.Single(eps);
        Assert.Equal("priority", eps[0].Name);
        Assert.Contains("priority-mcp.ntsa.uk", eps[0].Url);
    }

    [Fact]
    public void ModelsWebhook_reads_mcps_through_base_agent()
    {
        var w = ModelsWebhook.Parse(
            """{"agents":[{"agent":"Jeeves","model":"grok-4.7","effort":"low","mcps":{"bob-mcp":true,"plan-mcp":false,"jeeves-mcp":false}}]}""");
        Assert.NotNull(w.EnabledMcps);
        Assert.Single(w.EnabledMcps!);
        Assert.Equal("bob-mcp", w.EnabledMcps![0]);
    }
}