using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsGraphQueryRequest
{
    /// <summary>
    /// List of query match clauses.
    /// </summary>
    [JsonPropertyName("match")]
    public required IReadOnlyList<MatchClause> Match
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalAttributes")]
    public AdditionalAttributes? AdditionalAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsGraphQueryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Match.ValueEquals(other.Match)
            && AdditionalAttributes.ValueEquals(other.AdditionalAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Match);
        hash.AddValue(AdditionalAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
