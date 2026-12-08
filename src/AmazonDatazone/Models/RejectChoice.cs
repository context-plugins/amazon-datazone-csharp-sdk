using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record RejectChoice
{
    /// <summary>
    /// Specifies the target (for example, a column name) where a prediction can be rejected.
    /// </summary>
    [JsonPropertyName("predictionTarget")]
    public required string PredictionTarget
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the the automatically generated business metadata that can be rejected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("predictionChoices")]
    public IReadOnlyList<int>? PredictionChoices { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RejectChoice? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PredictionTarget.ValueEquals(other.PredictionTarget)
            && PredictionChoices.ValueEquals(other.PredictionChoices)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PredictionTarget);
        hash.AddValue(PredictionChoices);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
