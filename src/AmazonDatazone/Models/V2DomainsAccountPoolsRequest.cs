using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsAccountPoolsRequest
{
    /// <summary>
    /// The name of the account pool.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the account pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The mechanism used to resolve the account selection from the account pool.
    /// </summary>
    [JsonPropertyName("resolutionStrategy")]
    public string ResolutionStrategy { get; } = "MANUAL";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("accountSource")]
    public required AccountSource AccountSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
