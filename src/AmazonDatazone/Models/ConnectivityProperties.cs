using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record ConnectivityProperties
{
    /// <summary>
    /// The connection properties for this configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionProperties")]
    public IReadOnlyDictionary<string, string>? ConnectionProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("physicalConnectionRequirements")]
    public PhysicalConnectionRequirements? PhysicalConnectionRequirements { get; init; }

    /// <summary>
    /// The name of the connectivity configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the connectivity configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Specifies whether to validate credentials for the connectivity configuration. Defaults to true if not specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validateCredentials")]
    public bool? ValidateCredentials { get; init; }

    /// <summary>
    /// The compute environments to use when validating connectivity. The service validates that the connection is reachable from each specified environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validateForComputeEnvironments")]
    public IReadOnlyList<ValidateForComputeEnvironment>? ValidateForComputeEnvironments { get; init; }

    /// <summary>
    /// The Spark properties for this configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sparkProperties")]
    public IReadOnlyDictionary<string, string>? SparkProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Athena properties for this configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("athenaProperties")]
    public IReadOnlyDictionary<string, string>? AthenaProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Python properties for this configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pythonProperties")]
    public IReadOnlyDictionary<string, string>? PythonProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authenticationConfiguration")]
    public AuthenticationConfigurationInput? AuthenticationConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectivityProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectionProperties.ValueEquals(other.ConnectionProperties)
            && PhysicalConnectionRequirements.ValueEquals(other.PhysicalConnectionRequirements)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ValidateCredentials.ValueEquals(other.ValidateCredentials)
            && ValidateForComputeEnvironments.ValueEquals(other.ValidateForComputeEnvironments)
            && SparkProperties.ValueEquals(other.SparkProperties)
            && AthenaProperties.ValueEquals(other.AthenaProperties)
            && PythonProperties.ValueEquals(other.PythonProperties)
            && AuthenticationConfiguration.ValueEquals(other.AuthenticationConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectionProperties);
        hash.AddValue(PhysicalConnectionRequirements);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ValidateCredentials);
        hash.AddValue(ValidateForComputeEnvironments);
        hash.AddValue(SparkProperties);
        hash.AddValue(AthenaProperties);
        hash.AddValue(PythonProperties);
        hash.AddValue(AuthenticationConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
