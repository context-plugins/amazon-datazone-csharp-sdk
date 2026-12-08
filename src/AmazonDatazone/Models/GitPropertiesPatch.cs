using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record GitPropertiesPatch
{
    /// <summary>
    /// The ARN of the CodeConnections connection used to connect to the Git repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeConnectionArn")]
    public string? CodeConnectionArn { get; init; }

    /// <summary>
    /// The default branch of the Git repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultBranch")]
    public string? DefaultBranch { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
