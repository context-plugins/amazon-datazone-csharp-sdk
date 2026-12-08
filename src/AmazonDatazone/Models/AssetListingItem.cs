using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record AssetListingItem
{
    /// <summary>
    /// The identifier of the listing (asset published in Amazon DataZone catalog).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listingId")]
    public string? ListingId { get; init; }

    /// <summary>
    /// The revision of the listing (asset published in Amazon DataZone catalog).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listingRevision")]
    public string? ListingRevision { get; init; }

    /// <summary>
    /// The name of the inventory asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The identifier of the inventory asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityId")]
    public string? EntityId { get; init; }

    /// <summary>
    /// The revision of the inventory asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityRevision")]
    public string? EntityRevision { get; init; }

    /// <summary>
    /// The type of the inventory asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityType")]
    public string? EntityType { get; init; }

    /// <summary>
    /// The description of an asset published in an Amazon DataZone catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The timestamp of when an asset published in an Amazon DataZone catalog was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The Amazon DataZone user who created the listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listingCreatedBy")]
    public string? ListingCreatedBy { get; init; }

    /// <summary>
    /// The Amazon DataZone user who updated the listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listingUpdatedBy")]
    public string? ListingUpdatedBy { get; init; }

    /// <summary>
    /// Glossary terms attached to the inventory asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<DetailedGlossaryTerm>? GlossaryTerms { get; init; }

    /// <summary>
    /// The restricted glossary terms associated with an asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("governedGlossaryTerms")]
    public IReadOnlyList<DetailedGlossaryTerm>? GovernedGlossaryTerms { get; init; }

    /// <summary>
    /// The identifier of the project that owns the inventory asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owningProjectId")]
    public string? OwningProjectId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalAttributes")]
    public AssetListingItemAdditionalAttributes? AdditionalAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssetListingItem? other)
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
            && EntityType.ValueEquals(other.EntityType)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ListingCreatedBy.ValueEquals(other.ListingCreatedBy)
            && ListingUpdatedBy.ValueEquals(other.ListingUpdatedBy)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && GovernedGlossaryTerms.ValueEquals(other.GovernedGlossaryTerms)
            && OwningProjectId.ValueEquals(other.OwningProjectId)
            && AdditionalAttributes.ValueEquals(other.AdditionalAttributes)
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
        hash.AddValue(EntityType);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(ListingCreatedBy);
        hash.AddValue(ListingUpdatedBy);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(GovernedGlossaryTerms);
        hash.AddValue(OwningProjectId);
        hash.AddValue(AdditionalAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
