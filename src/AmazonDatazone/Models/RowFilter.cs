using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record RowFilter
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expression")]
    public RowFilterExpression? Expression { get; init; }

    /// <summary>
    /// The 'and' clause of the row filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("and")]
    public IReadOnlyList<RowFilter>? And { get; init; }

    /// <summary>
    /// The 'or' clause of the row filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("or")]
    public IReadOnlyList<RowFilter>? Or { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RowFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Expression.ValueEquals(other.Expression)
            && And.ValueEquals(other.And)
            && Or.ValueEquals(other.Or)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Expression);
        hash.AddValue(And);
        hash.AddValue(Or);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
