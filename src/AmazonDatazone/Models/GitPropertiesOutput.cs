using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record GitPropertiesOutput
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

    /// <summary>
    /// The status of the Git connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusGitPropertiesOutput? Status { get; init; }

    /// <summary>
    /// The error message that describes why the Git connection failed. This member is populated when the connection status is CREATE_FAILED or UPDATE_FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
