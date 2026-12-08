using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record UpdateAssetFilterOutput
{
    /// <summary>
    /// The ID of the asset filter.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the domain where the asset filter was created.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the data asset.
    /// </summary>
    [JsonPropertyName("assetId")]
    public required string AssetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the asset filter.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the asset filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The status of the asset filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAmazonDataZoneFiltersApi? Status { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("configuration")]
    public required AssetFilterConfiguration Configuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp at which the asset filter was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The error message that is displayed if the action is not completed successfully.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// The column names of the asset filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("effectiveColumnNames")]
    public IReadOnlyList<string>? EffectiveColumnNames { get; init; }

    /// <summary>
    /// The row filter of the asset filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("effectiveRowFilter")]
    public string? EffectiveRowFilter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateAssetFilterOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && DomainId.ValueEquals(other.DomainId)
            && AssetId.ValueEquals(other.AssetId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && Configuration.ValueEquals(other.Configuration)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && EffectiveColumnNames.ValueEquals(other.EffectiveColumnNames)
            && EffectiveRowFilter.ValueEquals(other.EffectiveRowFilter)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(DomainId);
        hash.AddValue(AssetId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(Configuration);
        hash.AddValue(CreatedAt);
        hash.AddValue(ErrorMessage);
        hash.AddValue(EffectiveColumnNames);
        hash.AddValue(EffectiveRowFilter);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
