using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record FilterExpression
{
    /// <summary>
    /// The search filter explresison type.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeAmazonDataZoneDataSourcesApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The search filter expression.
    /// </summary>
    [JsonPropertyName("expression")]
    public required string Expression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
