using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record EnvironmentConfigurationParametersDetails
{
    /// <summary>
    /// Ssm path environment configuration parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ssmPath")]
    public string? SsmPath { get; init; }

    /// <summary>
    /// The parameter overrides.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterOverrides")]
    public IReadOnlyList<EnvironmentConfigurationParameter>? ParameterOverrides { get; init; }

    /// <summary>
    /// The resolved environment configuration parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolvedParameters")]
    public IReadOnlyList<EnvironmentConfigurationParameter>? ResolvedParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnvironmentConfigurationParametersDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SsmPath.ValueEquals(other.SsmPath)
            && ParameterOverrides.ValueEquals(other.ParameterOverrides)
            && ResolvedParameters.ValueEquals(other.ResolvedParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SsmPath);
        hash.AddValue(ParameterOverrides);
        hash.AddValue(ResolvedParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
