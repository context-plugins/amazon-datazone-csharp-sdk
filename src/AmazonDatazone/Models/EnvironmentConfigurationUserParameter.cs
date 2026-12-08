using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record EnvironmentConfigurationUserParameter
{
    /// <summary>
    /// The ID of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentId")]
    public string? EnvironmentId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentResolvedAccount")]
    public EnvironmentResolvedAccount? EnvironmentResolvedAccount { get; init; }

    /// <summary>
    /// The environment configuration name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentConfigurationName")]
    public string? EnvironmentConfigurationName { get; init; }

    /// <summary>
    /// The environment parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentParameters")]
    public IReadOnlyList<EnvironmentParameter>? EnvironmentParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnvironmentConfigurationUserParameter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EnvironmentId.ValueEquals(other.EnvironmentId)
            && EnvironmentResolvedAccount.ValueEquals(other.EnvironmentResolvedAccount)
            && EnvironmentConfigurationName.ValueEquals(other.EnvironmentConfigurationName)
            && EnvironmentParameters.ValueEquals(other.EnvironmentParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EnvironmentId);
        hash.AddValue(EnvironmentResolvedAccount);
        hash.AddValue(EnvironmentConfigurationName);
        hash.AddValue(EnvironmentParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
