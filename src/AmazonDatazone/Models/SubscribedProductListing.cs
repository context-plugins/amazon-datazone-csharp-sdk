using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record SubscribedProductListing
{
    /// <summary>
    /// The ID of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityId")]
    public string? EntityId { get; init; }

    /// <summary>
    /// The revision of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityRevision")]
    public string? EntityRevision { get; init; }

    /// <summary>
    /// The glossary terms of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<DetailedGlossaryTerm>? GlossaryTerms { get; init; }

    /// <summary>
    /// The name of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The data assets of the data product listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetListings")]
    public IReadOnlyList<AssetInDataProductListingItem>? AssetListings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SubscribedProductListing? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EntityId.ValueEquals(other.EntityId)
            && EntityRevision.ValueEquals(other.EntityRevision)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && AssetListings.ValueEquals(other.AssetListings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EntityId);
        hash.AddValue(EntityRevision);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(AssetListings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
