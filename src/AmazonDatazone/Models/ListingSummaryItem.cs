using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record ListingSummaryItem
{
    /// <summary>
    /// The ID of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listingId")]
    public string? ListingId { get; init; }

    /// <summary>
    /// The revision of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listingRevision")]
    public string? ListingRevision { get; init; }

    /// <summary>
    /// The glossary terms of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<DetailedGlossaryTerm>? GlossaryTerms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListingSummaryItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ListingId.ValueEquals(other.ListingId)
            && ListingRevision.ValueEquals(other.ListingRevision)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ListingId);
        hash.AddValue(ListingRevision);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
