using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record IamPropertiesInput
{
    /// <summary>
    /// Specifies whether Amazon Web Services Glue lineage sync is enabled for a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glueLineageSyncEnabled")]
    public bool? GlueLineageSyncEnabled { get; init; }

    /// <summary>
    /// The ARN of the IAM role to associate with the connection as the project user role. To use this operation, you must have iam:PassRole permission for this role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
