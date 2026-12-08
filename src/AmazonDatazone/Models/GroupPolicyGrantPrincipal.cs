using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record GroupPolicyGrantPrincipal
{
    /// <summary>
    /// The ID Of the group of the group principal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupIdentifier")]
    public string? GroupIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
