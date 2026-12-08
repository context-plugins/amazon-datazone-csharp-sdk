using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record AddToProjectMemberPoolPolicyGrantDetail
{
    /// <summary>
    /// Specifies whether the policy grant is applied to child domain units.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeChildDomainUnits")]
    public bool? IncludeChildDomainUnits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
