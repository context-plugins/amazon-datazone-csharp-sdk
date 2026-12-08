using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record OAuth2ClientApplication
{
    /// <summary>
    /// The user managed client application client ID in the OAuth2Client application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userManagedClientApplicationClientId")]
    public string? UserManagedClientApplicationClientId { get; init; }

    /// <summary>
    /// The Amazon Web Services managed client application reference in the OAuth2Client application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aWSManagedClientApplicationReference")]
    public string? AWsManagedClientApplicationReference { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
