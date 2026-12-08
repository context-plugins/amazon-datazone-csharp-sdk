using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record AssetItemAdditionalAttributes
{
    /// <summary>
    /// The forms included in the additional attributes of an inventory asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formsOutput")]
    public IReadOnlyList<FormOutput>? FormsOutput { get; init; }

    /// <summary>
    /// The read-only forms included in the additional attributes of an inventory asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnlyFormsOutput")]
    public IReadOnlyList<FormOutput>? ReadOnlyFormsOutput { get; init; }

    /// <summary>
    /// The latest time series data points forms included in the additional attributes of an asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestTimeSeriesDataPointFormsOutput")]
    public IReadOnlyList<TimeSeriesDataPointSummaryFormOutput>? LatestTimeSeriesDataPointFormsOutput { get; init; }

    /// <summary>
    /// List of rationales indicating why this item was matched by search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchRationale")]
    public IReadOnlyList<MatchRationaleItem>? MatchRationale { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssetItemAdditionalAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FormsOutput.ValueEquals(other.FormsOutput)
            && ReadOnlyFormsOutput.ValueEquals(other.ReadOnlyFormsOutput)
            && LatestTimeSeriesDataPointFormsOutput.ValueEquals(other.LatestTimeSeriesDataPointFormsOutput)
            && MatchRationale.ValueEquals(other.MatchRationale)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FormsOutput);
        hash.AddValue(ReadOnlyFormsOutput);
        hash.AddValue(LatestTimeSeriesDataPointFormsOutput);
        hash.AddValue(MatchRationale);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
