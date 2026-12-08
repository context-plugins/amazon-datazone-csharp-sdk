using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsListingsChangeSetRequest
{
    /// <summary>
    /// The ID of the asset.
    /// </summary>
    [JsonPropertyName("entityIdentifier")]
    public required string EntityIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of an entity.
    /// </summary>
    [JsonPropertyName("entityType")]
    public required EntityType EntityType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision of an asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityRevision")]
    public string? EntityRevision { get; init; }

    /// <summary>
    /// Specifies whether to publish or unpublish a listing.
    /// </summary>
    [JsonPropertyName("action")]
    public required ActionEnum Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier that is provided to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
