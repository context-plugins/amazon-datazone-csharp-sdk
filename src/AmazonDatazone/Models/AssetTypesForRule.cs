using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record AssetTypesForRule
{
    /// <summary>
    /// The selection mode for the rule.
    /// </summary>
    [JsonPropertyName("selectionMode")]
    public required SelectionMode SelectionMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The specific asset types that are included in the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("specificAssetTypes")]
    public IReadOnlyList<string>? SpecificAssetTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssetTypesForRule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SelectionMode.ValueEquals(other.SelectionMode)
            && SpecificAssetTypes.ValueEquals(other.SpecificAssetTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SelectionMode);
        hash.AddValue(SpecificAssetTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
