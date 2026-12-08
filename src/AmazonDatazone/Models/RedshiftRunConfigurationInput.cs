using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record RedshiftRunConfigurationInput
{
    /// <summary>
    /// The data access role included in the configuration details of the Amazon Redshift data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataAccessRole")]
    public string? DataAccessRole { get; init; }

    /// <summary>
    /// The relational filger configurations included in the configuration details of the Amazon Redshift data source.
    /// </summary>
    [JsonPropertyName("relationalFilterConfigurations")]
    public required IReadOnlyList<RelationalFilterConfiguration> RelationalFilterConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redshiftCredentialConfiguration")]
    public RedshiftCredentialConfiguration? RedshiftCredentialConfiguration { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redshiftStorage")]
    public RedshiftStorage? RedshiftStorage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RedshiftRunConfigurationInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataAccessRole.ValueEquals(other.DataAccessRole)
            && RelationalFilterConfigurations.ValueEquals(other.RelationalFilterConfigurations)
            && RedshiftCredentialConfiguration.ValueEquals(other.RedshiftCredentialConfiguration)
            && RedshiftStorage.ValueEquals(other.RedshiftStorage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataAccessRole);
        hash.AddValue(RelationalFilterConfigurations);
        hash.AddValue(RedshiftCredentialConfiguration);
        hash.AddValue(RedshiftStorage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
