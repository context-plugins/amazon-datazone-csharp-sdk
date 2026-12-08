using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record GetIamPortalLoginUrlOutput
{
    /// <summary>
    /// The data portal URL of the specified Amazon DataZone domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authCodeUrl")]
    public string? AuthCodeUrl { get; init; }

    /// <summary>
    /// The ID of the user profile.
    /// </summary>
    [JsonPropertyName("userProfileId")]
    public required string UserProfileId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
