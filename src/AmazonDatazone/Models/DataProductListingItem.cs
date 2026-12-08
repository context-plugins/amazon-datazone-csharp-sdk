using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record DataProductListingItem
{
    /// <summary>
    /// The ID of the listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listingId")]
    public string? ListingId { get; init; }

    /// <summary>
    /// The revision of the listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listingRevision")]
    public string? ListingRevision { get; init; }

    /// <summary>
    /// The name of the asset of the data product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The entity ID of the asset of the asset of the data product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityId")]
    public string? EntityId { get; init; }

    /// <summary>
    /// The revision of the asset of the asset of the data product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityRevision")]
    public string? EntityRevision { get; init; }

    /// <summary>
    /// The description of the asset of the asset of the data product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The timestamp at which the asset of the data product listing was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp at which the listing was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listingCreatedBy")]
    public string? ListingCreatedBy { get; init; }

    /// <summary>
    /// The user who updated the listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listingUpdatedBy")]
    public string? ListingUpdatedBy { get; init; }

    /// <summary>
    /// The glossary terms of the asset of the asset of the data product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<DetailedGlossaryTerm>? GlossaryTerms { get; init; }

    /// <summary>
    /// The ID of the owning project of the asset of the data product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owningProjectId")]
    public string? OwningProjectId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalAttributes")]
    public DataProductListingItemAdditionalAttributes? AdditionalAttributes { get; init; }

    /// <summary>
    /// The data of the asset of the data product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("items")]
    public IReadOnlyList<ListingSummaryItem>? Items { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataProductListingItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ListingId.ValueEquals(other.ListingId)
            && ListingRevision.ValueEquals(other.ListingRevision)
            && Name.ValueEquals(other.Name)
            && EntityId.ValueEquals(other.EntityId)
            && EntityRevision.ValueEquals(other.EntityRevision)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ListingCreatedBy.ValueEquals(other.ListingCreatedBy)
            && ListingUpdatedBy.ValueEquals(other.ListingUpdatedBy)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && OwningProjectId.ValueEquals(other.OwningProjectId)
            && AdditionalAttributes.ValueEquals(other.AdditionalAttributes)
            && Items.ValueEquals(other.Items)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ListingId);
        hash.AddValue(ListingRevision);
        hash.AddValue(Name);
        hash.AddValue(EntityId);
        hash.AddValue(EntityRevision);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(ListingCreatedBy);
        hash.AddValue(ListingUpdatedBy);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(OwningProjectId);
        hash.AddValue(AdditionalAttributes);
        hash.AddValue(Items);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
