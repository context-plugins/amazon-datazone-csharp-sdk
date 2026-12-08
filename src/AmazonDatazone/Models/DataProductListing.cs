using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record DataProductListing
{
    /// <summary>
    /// The ID of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataProductId")]
    public string? DataProductId { get; init; }

    /// <summary>
    /// The revision of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataProductRevision")]
    public string? DataProductRevision { get; init; }

    /// <summary>
    /// The timestamp at which the data product listing was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The metadata forms of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forms")]
    public string? Forms { get; init; }

    /// <summary>
    /// The glossary terms of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<DetailedGlossaryTerm>? GlossaryTerms { get; init; }

    /// <summary>
    /// The ID of the owning project of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owningProjectId")]
    public string? OwningProjectId { get; init; }

    /// <summary>
    /// The data assets of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("items")]
    public IReadOnlyList<ListingSummary>? Items { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataProductListing? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataProductId.ValueEquals(other.DataProductId)
            && DataProductRevision.ValueEquals(other.DataProductRevision)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Forms.ValueEquals(other.Forms)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && OwningProjectId.ValueEquals(other.OwningProjectId)
            && Items.ValueEquals(other.Items)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataProductId);
        hash.AddValue(DataProductRevision);
        hash.AddValue(CreatedAt);
        hash.AddValue(Forms);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(OwningProjectId);
        hash.AddValue(Items);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
