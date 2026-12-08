using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record GlueConnectionInput
{
    /// <summary>
    /// The connection properties of the Amazon Web Services Glue connection.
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
    /// The name of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The connection type of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionType")]
    public ConnectionType? ConnectionType { get; init; }

    /// <summary>
    /// The match criteria of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchCriteria")]
    public string? MatchCriteria { get; init; }

    /// <summary>
    /// Speciefies whether to validate credentials of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validateCredentials")]
    public bool? ValidateCredentials { get; init; }

    /// <summary>
    /// Speciefies whether to validate for compute environments of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validateForComputeEnvironments")]
    public IReadOnlyList<ValidateForComputeEnvironment>? ValidateForComputeEnvironments { get; init; }

    /// <summary>
    /// The Spark properties of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sparkProperties")]
    public IReadOnlyDictionary<string, string>? SparkProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Amazon Athena properties of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("athenaProperties")]
    public IReadOnlyDictionary<string, string>? AthenaProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Python properties of the Amazon Web Services Glue connection.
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

    public virtual bool Equals(GlueConnectionInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectionProperties.ValueEquals(other.ConnectionProperties)
            && PhysicalConnectionRequirements.ValueEquals(other.PhysicalConnectionRequirements)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ConnectionType.ValueEquals(other.ConnectionType)
            && MatchCriteria.ValueEquals(other.MatchCriteria)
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
        hash.AddValue(ConnectionType);
        hash.AddValue(MatchCriteria);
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
