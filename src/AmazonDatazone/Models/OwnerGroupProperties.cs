using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record OwnerGroupProperties
{
    /// <summary>
    /// The ID of the domain unit owners group.
    /// </summary>
    [JsonPropertyName("groupIdentifier")]
    public required string GroupIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
