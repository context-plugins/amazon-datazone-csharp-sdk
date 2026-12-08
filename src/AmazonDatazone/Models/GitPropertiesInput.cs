using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record GitPropertiesInput
{
    /// <summary>
    /// The ARN of the CodeConnections connection used to connect to the Git repository.
    /// </summary>
    [JsonPropertyName("codeConnectionArn")]
    public required string CodeConnectionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Git repository. This is the owner and repository name, for example, owner/repo-name.
    /// </summary>
    [JsonPropertyName("repositoryId")]
    public required string RepositoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The default branch of the Git repository.
    /// </summary>
    [JsonPropertyName("defaultBranch")]
    public required string DefaultBranch
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
