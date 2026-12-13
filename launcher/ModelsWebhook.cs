using System.Text.Json;

namespace JeevesAgent;

/// <summary>Read the Jeeves weights row. Live source is GET /bob/v1/models.</summary>
public static class ModelsWebhook
{
    public const string DefaultUrl = "https://bob.ntsa.uk/bob/v1/models";
    public const string DefaultEffort = "low";

    public static JeevesWeights Load()
    {
        string? inline = Environment.GetEnvironmentVariable("JEEVES_AGENT_MODELS_JSON");
        if (!string.IsNullOrWhiteSpace(inline))
            return Parse(inline);

        string? url = Environment.GetEnvironmentVariable("JEEVES_AGENT_MODELS_URL");
        if (string.IsNullOrWhiteSpace(url))
            url = DefaultUrl;

        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        string body = http.GetStringAsync(url).GetAwaiter().GetResult();
        return Parse(body);
    }

    public static JeevesWeights Parse(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("agents", out JsonElement agents)
            || agents.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("models webhook has no agents array");

        var found = Bobiverse.AgentBase.BaseAgent.Parse(json, "Jeeves");
        if (found == null)
            throw new InvalidOperationException("models webhook has no Jeeves row");
        {
            string model = found.Model;
            string effort = found.Effort.ToLowerInvariant();
            if (effort.Length == 0)
                effort = "low";
            string context = found.Context;
            // Env overrides (tray ApplyWeightsLaunchEnv). Empty effort on live /models defaults to low.
            string? envModel = Environment.GetEnvironmentVariable("BOB_GROK_MODEL");
            string? envEffort = Environment.GetEnvironmentVariable("BOB_GROK_EFFORT");
            if (!string.IsNullOrWhiteSpace(envModel))
                model = envModel.Trim();
            if (!string.IsNullOrWhiteSpace(envEffort))
                effort = envEffort.Trim().ToLowerInvariant();
            if (effort.Length == 0)
                effort = DefaultEffort;
            if (model.Length == 0)
                throw new InvalidOperationException("Jeeves model is empty");
            if (model.Any(c => char.IsWhiteSpace(c) || c is '"' or '\\'))
                throw new InvalidOperationException("Jeeves model has unsafe characters");
            if (effort is not ("low" or "medium" or "high"))
                throw new InvalidOperationException("Jeeves effort must be low, medium, or high (got '" + effort + "')");
<<<<<<< Updated upstream
            return new JeevesWeights(model, effort, context, ContextTokens(context), found.EnabledMcps);
=======
            if (GrokMcpCatalog.RowHasMcpFlags(row))
                GrokMcpCatalog.SetSession(GrokMcpCatalog.Ticked(row));
            return new JeevesWeights(model, effort, context, ContextTokens(context));
>>>>>>> Stashed changes
        }
    }

    public static int ContextTokens(string label)
    {
        string s = (label ?? "").Trim();
        if (s.Length == 0 || !int.TryParse(s, out int n) || n <= 0)
            return 0;
        if (n < 1000) return n * 1000;
        return n;
    }

    static string StringOf(JsonElement row, string name)
    {
        if (!row.TryGetProperty(name, out JsonElement value)) return "";
        return value.ValueKind == JsonValueKind.String ? (value.GetString() ?? "").Trim() : "";
    }
}
