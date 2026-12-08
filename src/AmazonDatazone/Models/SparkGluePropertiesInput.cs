using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record SparkGluePropertiesInput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalArgs")]
    public SparkGlueArgs? AdditionalArgs { get; init; }

    /// <summary>
    /// The Amazon Web Services Glue connection name in the Spark Amazon Web Services Glue properties. Specify either glueConnectionName or glueConnectionNames, but not both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glueConnectionName")]
    public string? GlueConnectionName { get; init; }

    /// <summary>
    /// The Amazon Web Services Glue connection names in the Spark Amazon Web Services Glue properties. Specify either glueConnectionName or glueConnectionNames, but not both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glueConnectionNames")]
    public IReadOnlyList<string>? GlueConnectionNames { get; init; }

    /// <summary>
    /// The Amazon Web Services Glue version in the Spark Amazon Web Services Glue properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glueVersion")]
    public string? GlueVersion { get; init; }

    /// <summary>
    /// The idle timeout in the Spark Amazon Web Services Glue properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idleTimeout")]
    public int? IdleTimeout { get; init; }

    /// <summary>
    /// The Java virtual env in the Spark Amazon Web Services Glue properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("javaVirtualEnv")]
    public string? JavaVirtualEnv { get; init; }

    /// <summary>
    /// The number of workers in the Spark Amazon Web Services Glue properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfWorkers")]
    public int? NumberOfWorkers { get; init; }

    /// <summary>
    /// The Python virtual env in the Spark Amazon Web Services Glue properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pythonVirtualEnv")]
    public string? PythonVirtualEnv { get; init; }

    /// <summary>
    /// The worker type in the Spark Amazon Web Services Glue properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerType")]
    public string? WorkerType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SparkGluePropertiesInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdditionalArgs.ValueEquals(other.AdditionalArgs)
            && GlueConnectionName.ValueEquals(other.GlueConnectionName)
            && GlueConnectionNames.ValueEquals(other.GlueConnectionNames)
            && GlueVersion.ValueEquals(other.GlueVersion)
            && IdleTimeout.ValueEquals(other.IdleTimeout)
            && JavaVirtualEnv.ValueEquals(other.JavaVirtualEnv)
            && NumberOfWorkers.ValueEquals(other.NumberOfWorkers)
            && PythonVirtualEnv.ValueEquals(other.PythonVirtualEnv)
            && WorkerType.ValueEquals(other.WorkerType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdditionalArgs);
        hash.AddValue(GlueConnectionName);
        hash.AddValue(GlueConnectionNames);
        hash.AddValue(GlueVersion);
        hash.AddValue(IdleTimeout);
        hash.AddValue(JavaVirtualEnv);
        hash.AddValue(NumberOfWorkers);
        hash.AddValue(PythonVirtualEnv);
        hash.AddValue(WorkerType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
