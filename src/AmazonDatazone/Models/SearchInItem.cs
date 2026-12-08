using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record SearchInItem
{
    /// <summary>
    /// The search attribute.
    /// </summary>
    [JsonPropertyName("attribute")]
    public required string Attribute
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
