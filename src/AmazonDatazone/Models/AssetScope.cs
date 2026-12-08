using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record AssetScope
{
    /// <summary>
    /// The asset ID of the asset scope.
    /// </summary>
    [JsonPropertyName("assetId")]
    public required string AssetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The filter IDs of the asset scope.
    /// </summary>
    [JsonPropertyName("filterIds")]
    public required IReadOnlyList<string> FilterIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the asset scope.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the materialized asset scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopeName")]
    public string? ScopeName { get; init; }

    /// <summary>
    /// The error message of the asset scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssetScope? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetId.ValueEquals(other.AssetId)
            && FilterIds.ValueEquals(other.FilterIds)
            && Status.ValueEquals(other.Status)
            && ScopeName.ValueEquals(other.ScopeName)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetId);
        hash.AddValue(FilterIds);
        hash.AddValue(Status);
        hash.AddValue(ScopeName);
        hash.AddValue(ErrorMessage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
