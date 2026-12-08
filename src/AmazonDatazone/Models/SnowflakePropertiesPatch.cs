using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record SnowflakePropertiesPatch
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectivityPropertiesPatch")]
    public ConnectivityPropertiesPatch? ConnectivityPropertiesPatch { get; init; }

    /// <summary>
    /// The Snowflake role used to access Snowflake resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snowflakeRole")]
    public string? SnowflakeRole { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineageSync")]
    public LineageSyncInput? LineageSync { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
