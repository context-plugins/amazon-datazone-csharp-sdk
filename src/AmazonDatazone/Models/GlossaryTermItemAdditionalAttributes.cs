using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record GlossaryTermItemAdditionalAttributes
{
    /// <summary>
    /// List of rationales indicating why this item was matched by search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchRationale")]
    public IReadOnlyList<MatchRationaleItem>? MatchRationale { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlossaryTermItemAdditionalAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MatchRationale.ValueEquals(other.MatchRationale)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MatchRationale);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
