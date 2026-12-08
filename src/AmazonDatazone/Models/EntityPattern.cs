using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record EntityPattern
{
    /// <summary>
    /// The type of entity to be matched during the graph query.
    /// </summary>
    [JsonPropertyName("entityType")]
    public string EntityType { get; } = "LINEAGE_NODE";

    /// <summary>
    /// The identifier of the root entity to start traversal from during the graph query.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public FilterClause? Filters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
