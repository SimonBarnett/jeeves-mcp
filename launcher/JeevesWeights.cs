namespace JeevesAgent;

/// <summary>Jeeves row from GET /bob/v1/models (model, effort, context).</summary>
public sealed record JeevesWeights(
    string Model,
    string Effort,
    string ContextLabel,
    int ContextTokens,
    IReadOnlyList<string>? EnabledMcps = null,
    IReadOnlyDictionary<string, string>? McpInfoUrls = null);
