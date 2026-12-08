using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record DomainUnitSummary
{
    /// <summary>
    /// The name of the domain unit summary.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the domain unit summary.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
