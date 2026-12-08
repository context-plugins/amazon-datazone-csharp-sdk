using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record EnvironmentDeploymentDetails
{
    /// <summary>
    /// The overall deployment status of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overallDeploymentStatus")]
    public OverallDeploymentStatus? OverallDeploymentStatus { get; init; }

    /// <summary>
    /// Environment failure reasons.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentFailureReasons")]
    public IReadOnlyDictionary<string, JsonElement>? EnvironmentFailureReasons
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnvironmentDeploymentDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OverallDeploymentStatus.ValueEquals(other.OverallDeploymentStatus)
            && EnvironmentFailureReasons.ValueEquals(other.EnvironmentFailureReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OverallDeploymentStatus);
        hash.AddValue(EnvironmentFailureReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
