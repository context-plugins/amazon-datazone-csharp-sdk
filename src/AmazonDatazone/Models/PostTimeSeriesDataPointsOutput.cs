using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record PostTimeSeriesDataPointsOutput
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which you want to post time series data points.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainId")]
    public string? DomainId { get; init; }

    /// <summary>
    /// The ID of the asset for which you want to post time series data points.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityId")]
    public string? EntityId { get; init; }

    /// <summary>
    /// The type of the asset for which you want to post data points.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityType")]
    public EntityTypePostTimeSeriesDataPointsOutput? EntityType { get; init; }

    /// <summary>
    /// The forms that contain the data points that you have posted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forms")]
    public IReadOnlyList<TimeSeriesDataPointFormOutput>? Forms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PostTimeSeriesDataPointsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainId.ValueEquals(other.DomainId)
            && EntityId.ValueEquals(other.EntityId)
            && EntityType.ValueEquals(other.EntityType)
            && Forms.ValueEquals(other.Forms)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainId);
        hash.AddValue(EntityId);
        hash.AddValue(EntityType);
        hash.AddValue(Forms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
