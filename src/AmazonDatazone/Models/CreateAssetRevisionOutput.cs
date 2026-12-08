using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record CreateAssetRevisionOutput
{
    /// <summary>
    /// The unique identifier of the asset revision.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revised name of the asset.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the revision type.
    /// </summary>
    [JsonPropertyName("typeIdentifier")]
    public required string TypeIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision type of the asset.
    /// </summary>
    [JsonPropertyName("typeRevision")]
    public required string TypeRevision
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The external identifier of the asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalIdentifier")]
    public string? ExternalIdentifier { get; init; }

    /// <summary>
    /// The revision of the asset.
    /// </summary>
    [JsonPropertyName("revision")]
    public required string Revision
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revised asset description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The timestamp of when the asset revision occured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The Amazon DataZone user who performed the asset revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The timestamp of when the first asset revision occured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstRevisionCreatedAt")]
    public DateTimeOffset? FirstRevisionCreatedAt { get; init; }

    /// <summary>
    /// The Amazon DataZone user who performed the first asset revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstRevisionCreatedBy")]
    public string? FirstRevisionCreatedBy { get; init; }

    /// <summary>
    /// The glossary terms that were attached to the asset as part of asset revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<string>? GlossaryTerms { get; init; }

    /// <summary>
    /// The glossary terms in a restricted glossary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("governedGlossaryTerms")]
    public IReadOnlyList<string>? GovernedGlossaryTerms { get; init; }

    /// <summary>
    /// The unique identifier of the revised project that owns the asset.
    /// </summary>
    [JsonPropertyName("owningProjectId")]
    public required string OwningProjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the Amazon DataZone domain where the asset was revised.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listing")]
    public AssetListingDetails? Listing { get; init; }

    /// <summary>
    /// The metadata forms that were attached to the asset as part of the asset revision.
    /// </summary>
    [JsonPropertyName("formsOutput")]
    public required IReadOnlyList<FormOutput> FormsOutput
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The read-only metadata forms that were attached to the asset as part of the asset revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnlyFormsOutput")]
    public IReadOnlyList<FormOutput>? ReadOnlyFormsOutput { get; init; }

    /// <summary>
    /// The latest data point that was imported into the time series form for the asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestTimeSeriesDataPointFormsOutput")]
    public IReadOnlyList<TimeSeriesDataPointSummaryFormOutput>? LatestTimeSeriesDataPointFormsOutput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("predictionConfiguration")]
    public PredictionConfiguration? PredictionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateAssetRevisionOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && TypeIdentifier.ValueEquals(other.TypeIdentifier)
            && TypeRevision.ValueEquals(other.TypeRevision)
            && ExternalIdentifier.ValueEquals(other.ExternalIdentifier)
            && Revision.ValueEquals(other.Revision)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && FirstRevisionCreatedAt.ValueEquals(other.FirstRevisionCreatedAt)
            && FirstRevisionCreatedBy.ValueEquals(other.FirstRevisionCreatedBy)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && GovernedGlossaryTerms.ValueEquals(other.GovernedGlossaryTerms)
            && OwningProjectId.ValueEquals(other.OwningProjectId)
            && DomainId.ValueEquals(other.DomainId)
            && Listing.ValueEquals(other.Listing)
            && FormsOutput.ValueEquals(other.FormsOutput)
            && ReadOnlyFormsOutput.ValueEquals(other.ReadOnlyFormsOutput)
            && LatestTimeSeriesDataPointFormsOutput.ValueEquals(other.LatestTimeSeriesDataPointFormsOutput)
            && PredictionConfiguration.ValueEquals(other.PredictionConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(TypeIdentifier);
        hash.AddValue(TypeRevision);
        hash.AddValue(ExternalIdentifier);
        hash.AddValue(Revision);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(FirstRevisionCreatedAt);
        hash.AddValue(FirstRevisionCreatedBy);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(GovernedGlossaryTerms);
        hash.AddValue(OwningProjectId);
        hash.AddValue(DomainId);
        hash.AddValue(Listing);
        hash.AddValue(FormsOutput);
        hash.AddValue(ReadOnlyFormsOutput);
        hash.AddValue(LatestTimeSeriesDataPointFormsOutput);
        hash.AddValue(PredictionConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
