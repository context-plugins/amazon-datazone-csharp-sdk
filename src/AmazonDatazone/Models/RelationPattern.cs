using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record RelationPattern
{
    /// <summary>
    /// The type of relation to query.
    /// </summary>
    [JsonPropertyName("relationType")]
    public string RelationType { get; } = "LINEAGE";

    /// <summary>
    /// The direction to query.
    /// </summary>
    [JsonPropertyName("relationDirection")]
    public required RelationDirection RelationDirection
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of hops to query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxPathLength")]
    public int? MaxPathLength { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
