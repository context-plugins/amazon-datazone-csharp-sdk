using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ConnectionPropertiesOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("athenaProperties")]
    public AthenaPropertiesOutput? AthenaProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glueProperties")]
    public GluePropertiesOutput? GlueProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hyperPodProperties")]
    public HyperPodPropertiesOutput? HyperPodProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamProperties")]
    public IamPropertiesOutput? IamProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redshiftProperties")]
    public RedshiftPropertiesOutput? RedshiftProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sparkEmrProperties")]
    public SparkEmrPropertiesOutput? SparkEmrProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sparkGlueProperties")]
    public SparkGluePropertiesOutput? SparkGlueProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Properties")]
    public S3PropertiesOutput? S3Properties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snowflakeProperties")]
    public SnowflakePropertiesOutput? SnowflakeProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amazonQProperties")]
    public AmazonQPropertiesOutput? AmazonQProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mlflowProperties")]
    public MlflowPropertiesOutput? MlflowProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowsMwaaProperties")]
    public WorkflowsMwaaPropertiesOutput? WorkflowsMwaaProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowsServerlessProperties")]
    public IReadOnlyDictionary<string, JsonElement>? WorkflowsServerlessProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lakehouseProperties")]
    public LakehousePropertiesOutput? LakehouseProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcProperties")]
    public VpcPropertiesOutput? VpcProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gitProperties")]
    public GitPropertiesOutput? GitProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectionPropertiesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AthenaProperties.ValueEquals(other.AthenaProperties)
            && GlueProperties.ValueEquals(other.GlueProperties)
            && HyperPodProperties.ValueEquals(other.HyperPodProperties)
            && IamProperties.ValueEquals(other.IamProperties)
            && RedshiftProperties.ValueEquals(other.RedshiftProperties)
            && SparkEmrProperties.ValueEquals(other.SparkEmrProperties)
            && SparkGlueProperties.ValueEquals(other.SparkGlueProperties)
            && S3Properties.ValueEquals(other.S3Properties)
            && SnowflakeProperties.ValueEquals(other.SnowflakeProperties)
            && AmazonQProperties.ValueEquals(other.AmazonQProperties)
            && MlflowProperties.ValueEquals(other.MlflowProperties)
            && WorkflowsMwaaProperties.ValueEquals(other.WorkflowsMwaaProperties)
            && WorkflowsServerlessProperties.ValueEquals(other.WorkflowsServerlessProperties)
            && LakehouseProperties.ValueEquals(other.LakehouseProperties)
            && VpcProperties.ValueEquals(other.VpcProperties)
            && GitProperties.ValueEquals(other.GitProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AthenaProperties);
        hash.AddValue(GlueProperties);
        hash.AddValue(HyperPodProperties);
        hash.AddValue(IamProperties);
        hash.AddValue(RedshiftProperties);
        hash.AddValue(SparkEmrProperties);
        hash.AddValue(SparkGlueProperties);
        hash.AddValue(S3Properties);
        hash.AddValue(SnowflakeProperties);
        hash.AddValue(AmazonQProperties);
        hash.AddValue(MlflowProperties);
        hash.AddValue(WorkflowsMwaaProperties);
        hash.AddValue(WorkflowsServerlessProperties);
        hash.AddValue(LakehouseProperties);
        hash.AddValue(VpcProperties);
        hash.AddValue(GitProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
