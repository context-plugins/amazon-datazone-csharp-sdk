using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record AssetListingItemAdditionalAttributes
{
    /// <summary>
    /// The metadata forms that form additional attributes of the metadata asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forms")]
    public string? Forms { get; init; }

    /// <summary>
    /// List of rationales indicating why this item was matched by search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchRationale")]
    public IReadOnlyList<MatchRationaleItem>? MatchRationale { get; init; }

    /// <summary>
    /// The latest time series data points forms included in the additional attributes of an asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestTimeSeriesDataPointForms")]
    public IReadOnlyList<TimeSeriesDataPointSummaryFormOutput>? LatestTimeSeriesDataPointForms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssetListingItemAdditionalAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Forms.ValueEquals(other.Forms)
            && MatchRationale.ValueEquals(other.MatchRationale)
            && LatestTimeSeriesDataPointForms.ValueEquals(other.LatestTimeSeriesDataPointForms)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Forms);
        hash.AddValue(MatchRationale);
        hash.AddValue(LatestTimeSeriesDataPointForms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
