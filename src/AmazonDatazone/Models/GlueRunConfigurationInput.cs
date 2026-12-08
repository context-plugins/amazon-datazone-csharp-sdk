using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record GlueRunConfigurationInput
{
    /// <summary>
    /// The data access role included in the configuration details of the Amazon Web Services Glue data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataAccessRole")]
    public string? DataAccessRole { get; init; }

    /// <summary>
    /// The relational filter configurations included in the configuration details of the Amazon Web Services Glue data source.
    /// </summary>
    [JsonPropertyName("relationalFilterConfigurations")]
    public required IReadOnlyList<RelationalFilterConfiguration> RelationalFilterConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether to automatically import data quality metrics as part of the data source run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoImportDataQualityResult")]
    public bool? AutoImportDataQualityResult { get; init; }

    /// <summary>
    /// The catalog name in the Amazon Web Services Glue run configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("catalogName")]
    public string? CatalogName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlueRunConfigurationInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataAccessRole.ValueEquals(other.DataAccessRole)
            && RelationalFilterConfigurations.ValueEquals(other.RelationalFilterConfigurations)
            && AutoImportDataQualityResult.ValueEquals(other.AutoImportDataQualityResult)
            && CatalogName.ValueEquals(other.CatalogName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataAccessRole);
        hash.AddValue(RelationalFilterConfigurations);
        hash.AddValue(AutoImportDataQualityResult);
        hash.AddValue(CatalogName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
