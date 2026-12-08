using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record GlossaryTermEnforcementDetail
{
    /// <summary>
    /// The ID of the required glossary term.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiredGlossaryTermIds")]
    public IReadOnlyList<string>? RequiredGlossaryTermIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlossaryTermEnforcementDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RequiredGlossaryTermIds.ValueEquals(other.RequiredGlossaryTermIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RequiredGlossaryTermIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
