using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record RedshiftRunConfigurationOutput
{
    /// <summary>
    /// The ID of the Amazon Web Services account included in the configuration details of the Amazon Redshift data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The Amazon Web Services region included in the configuration details of the Amazon Redshift data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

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
    [JsonPropertyName("redshiftStorage")]
    public required RedshiftStorage RedshiftStorage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RedshiftRunConfigurationOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && Region.ValueEquals(other.Region)
            && DataAccessRole.ValueEquals(other.DataAccessRole)
            && RelationalFilterConfigurations.ValueEquals(other.RelationalFilterConfigurations)
            && RedshiftCredentialConfiguration.ValueEquals(other.RedshiftCredentialConfiguration)
            && RedshiftStorage.ValueEquals(other.RedshiftStorage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(Region);
        hash.AddValue(DataAccessRole);
        hash.AddValue(RelationalFilterConfigurations);
        hash.AddValue(RedshiftCredentialConfiguration);
        hash.AddValue(RedshiftStorage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
