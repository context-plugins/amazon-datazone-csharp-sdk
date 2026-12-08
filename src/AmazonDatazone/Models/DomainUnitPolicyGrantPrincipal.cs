using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record DomainUnitPolicyGrantPrincipal
{
    /// <summary>
    /// Specifes the designation of the domain unit users.
    /// </summary>
    [JsonPropertyName("domainUnitDesignation")]
    public string DomainUnitDesignation { get; } = "OWNER";

    /// <summary>
    /// The ID of the domain unit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainUnitIdentifier")]
    public string? DomainUnitIdentifier { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainUnitGrantFilter")]
    public DomainUnitGrantFilter? DomainUnitGrantFilter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
