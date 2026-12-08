using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record DeploymentProperties
{
    /// <summary>
    /// The start timeout of the environment blueprint deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTimeoutMinutes")]
    public int? StartTimeoutMinutes { get; init; }

    /// <summary>
    /// The end timeout of the environment blueprint deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTimeoutMinutes")]
    public int? EndTimeoutMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
