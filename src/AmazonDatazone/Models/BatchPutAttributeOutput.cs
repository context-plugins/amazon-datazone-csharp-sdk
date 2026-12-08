using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record BatchPutAttributeOutput
{
    /// <summary>
    /// The attribute ID.
    /// </summary>
    [JsonPropertyName("attributeIdentifier")]
    public required string AttributeIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
