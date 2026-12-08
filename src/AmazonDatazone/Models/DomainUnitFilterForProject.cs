using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record DomainUnitFilterForProject
{
    /// <summary>
    /// The domain unit ID to use in the filter.
    /// </summary>
    [JsonPropertyName("domainUnit")]
    public required string DomainUnit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether to include child domain units.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeChildDomainUnits")]
    public bool? IncludeChildDomainUnits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
