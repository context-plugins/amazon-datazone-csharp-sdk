using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsUserProfilesRequest
{
    /// <summary>
    /// The identifier of the user for which the user profile is created.
    /// </summary>
    [JsonPropertyName("userIdentifier")]
    public required string UserIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user type of the user for which the user profile is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userType")]
    public UserTypeAmazonDataZoneUserProfilesApi? UserType { get; init; }

    /// <summary>
    /// The session name for IAM role sessions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionName")]
    public string? SessionName { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that is provided to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
