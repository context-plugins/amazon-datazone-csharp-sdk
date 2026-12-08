using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record AmazonQPropertiesOutput
{
    /// <summary>
    /// Specifies whether Amazon Q is enabled for the connection.
    /// </summary>
    [JsonPropertyName("isEnabled")]
    public required bool IsEnabled { get; init; }

    /// <summary>
    /// The profile ARN of the connection's Amazon Q properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profileArn")]
    public string? ProfileArn { get; init; }

    /// <summary>
    /// The authentication mode of the connection's Amazon Q properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authMode")]
    public string? AuthMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
