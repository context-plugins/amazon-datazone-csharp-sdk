using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record FilterClause
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public Filter? Filter { get; init; }

    /// <summary>
    /// The 'and' search filter clause in Amazon DataZone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("and")]
    public IReadOnlyList<FilterClause>? And { get; init; }

    /// <summary>
    /// The 'or' search filter clause in Amazon DataZone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("or")]
    public IReadOnlyList<FilterClause>? Or { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FilterClause? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Filter.ValueEquals(other.Filter)
            && And.ValueEquals(other.And)
            && Or.ValueEquals(other.Or)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Filter);
        hash.AddValue(And);
        hash.AddValue(Or);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
