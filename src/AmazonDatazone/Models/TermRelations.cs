using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record TermRelations
{
    /// <summary>
    /// The isA property of the term relations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isA")]
    public IReadOnlyList<string>? IsA { get; init; }

    /// <summary>
    /// The classifies of the term relations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("classifies")]
    public IReadOnlyList<string>? Classifies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TermRelations? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IsA.ValueEquals(other.IsA)
            && Classifies.ValueEquals(other.Classifies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IsA);
        hash.AddValue(Classifies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
