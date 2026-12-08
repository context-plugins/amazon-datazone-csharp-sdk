using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record Region
{
    /// <summary>
    /// The Amazon Web Services Region name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regionName")]
    public string? RegionName { get; init; }

    /// <summary>
    /// The region name path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regionNamePath")]
    public string? RegionNamePath { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
