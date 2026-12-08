using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record SnowflakePropertiesInput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectivityProperties")]
    public ConnectivityProperties? ConnectivityProperties { get; init; }

    /// <summary>
    /// The Snowflake role used to access Snowflake resources.
    /// </summary>
    [JsonPropertyName("snowflakeRole")]
    public required string SnowflakeRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("identityMapping")]
    public required IdentityMapping IdentityMapping
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineageSync")]
    public LineageSyncInput? LineageSync { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
