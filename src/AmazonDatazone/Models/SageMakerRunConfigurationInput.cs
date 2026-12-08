using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record SageMakerRunConfigurationInput
{
    /// <summary>
    /// The tracking assets of the Amazon SageMaker run.
    /// </summary>
    [JsonPropertyName("trackingAssets")]
    public required IReadOnlyDictionary<string, JsonElement> TrackingAssets
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SageMakerRunConfigurationInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrackingAssets.ValueEquals(other.TrackingAssets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrackingAssets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
