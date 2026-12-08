using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record GlueConnection
{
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
    /// The type of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionType")]
    public ConnectionTypeGlueConnection? ConnectionType { get; init; }

    /// <summary>
    /// The match criteria of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchCriteria")]
    public IReadOnlyList<string>? MatchCriteria { get; init; }

    /// <summary>
    /// The properties of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionProperties")]
    public IReadOnlyDictionary<string, string>? ConnectionProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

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
    [JsonPropertyName("physicalConnectionRequirements")]
    public PhysicalConnectionRequirements? PhysicalConnectionRequirements { get; init; }

    /// <summary>
    /// The creation time of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public string? CreationTime { get; init; }

    /// <summary>
    /// The timestamp at which the Amazon Web Services Glue connection was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTime")]
    public string? LastUpdatedTime { get; init; }

    /// <summary>
    /// The user who last updated the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedBy")]
    public string? LastUpdatedBy { get; init; }

    /// <summary>
    /// The status of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusGlueConnection? Status { get; init; }

    /// <summary>
    /// The status reason of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The last validation time of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastConnectionValidationTime")]
    public string? LastConnectionValidationTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authenticationConfiguration")]
    public AuthenticationConfiguration? AuthenticationConfiguration { get; init; }

    /// <summary>
    /// The connection schema version of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionSchemaVersion")]
    public int? ConnectionSchemaVersion { get; init; }

    /// <summary>
    /// The compatible compute environments of the Amazon Web Services Glue connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compatibleComputeEnvironments")]
    public IReadOnlyList<CompatibleComputeEnvironment>? CompatibleComputeEnvironments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlueConnection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ConnectionType.ValueEquals(other.ConnectionType)
            && MatchCriteria.ValueEquals(other.MatchCriteria)
            && ConnectionProperties.ValueEquals(other.ConnectionProperties)
            && SparkProperties.ValueEquals(other.SparkProperties)
            && AthenaProperties.ValueEquals(other.AthenaProperties)
            && PythonProperties.ValueEquals(other.PythonProperties)
            && PhysicalConnectionRequirements.ValueEquals(other.PhysicalConnectionRequirements)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && LastUpdatedBy.ValueEquals(other.LastUpdatedBy)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && LastConnectionValidationTime.ValueEquals(other.LastConnectionValidationTime)
            && AuthenticationConfiguration.ValueEquals(other.AuthenticationConfiguration)
            && ConnectionSchemaVersion.ValueEquals(other.ConnectionSchemaVersion)
            && CompatibleComputeEnvironments.ValueEquals(other.CompatibleComputeEnvironments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ConnectionType);
        hash.AddValue(MatchCriteria);
        hash.AddValue(ConnectionProperties);
        hash.AddValue(SparkProperties);
        hash.AddValue(AthenaProperties);
        hash.AddValue(PythonProperties);
        hash.AddValue(PhysicalConnectionRequirements);
        hash.AddValue(CreationTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(LastUpdatedBy);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(LastConnectionValidationTime);
        hash.AddValue(AuthenticationConfiguration);
        hash.AddValue(ConnectionSchemaVersion);
        hash.AddValue(CompatibleComputeEnvironments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
