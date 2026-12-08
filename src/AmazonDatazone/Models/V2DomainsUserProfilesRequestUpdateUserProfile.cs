using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsUserProfilesRequestUpdateUserProfile
{
    /// <summary>
    /// The type of the user profile that are to be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeV2DomainsUserProfilesRequest? Type { get; init; }

    /// <summary>
    /// The status of the user profile that are to be updated.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusV2DomainsUserProfilesRequest Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The session name for IAM role sessions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionName")]
    public string? SessionName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
