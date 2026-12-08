using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record AssetListing
{
    /// <summary>
    /// The identifier of an asset published in an Amazon DataZone catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetId")]
    public string? AssetId { get; init; }

    /// <summary>
    /// The revision of an asset published in an Amazon DataZone catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetRevision")]
    public string? AssetRevision { get; init; }

    /// <summary>
    /// The type of an asset published in an Amazon DataZone catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetType")]
    public string? AssetType { get; init; }

    /// <summary>
    /// The timestamp of when an asset published in an Amazon DataZone catalog was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The metadata forms attached to an asset published in an Amazon DataZone catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forms")]
    public string? Forms { get; init; }

    /// <summary>
    /// The latest time series data points forms included in the additional attributes of an asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestTimeSeriesDataPointForms")]
    public IReadOnlyList<TimeSeriesDataPointSummaryFormOutput>? LatestTimeSeriesDataPointForms { get; init; }

    /// <summary>
    /// The glossary terms attached to an asset published in an Amazon DataZone catalog.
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
    /// The identifier of the project where an asset published in an Amazon DataZone catalog exists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owningProjectId")]
    public string? OwningProjectId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssetListing? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetId.ValueEquals(other.AssetId)
            && AssetRevision.ValueEquals(other.AssetRevision)
            && AssetType.ValueEquals(other.AssetType)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Forms.ValueEquals(other.Forms)
            && LatestTimeSeriesDataPointForms.ValueEquals(other.LatestTimeSeriesDataPointForms)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && GovernedGlossaryTerms.ValueEquals(other.GovernedGlossaryTerms)
            && OwningProjectId.ValueEquals(other.OwningProjectId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetId);
        hash.AddValue(AssetRevision);
        hash.AddValue(AssetType);
        hash.AddValue(CreatedAt);
        hash.AddValue(Forms);
        hash.AddValue(LatestTimeSeriesDataPointForms);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(GovernedGlossaryTerms);
        hash.AddValue(OwningProjectId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
