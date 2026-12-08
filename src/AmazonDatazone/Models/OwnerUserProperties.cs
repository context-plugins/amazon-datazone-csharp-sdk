using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record OwnerUserProperties
{
    /// <summary>
    /// The ID of the owner user.
    /// </summary>
    [JsonPropertyName("userIdentifier")]
    public required string UserIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
