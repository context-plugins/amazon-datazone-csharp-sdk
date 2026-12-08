using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record EnvironmentConfiguration
{
    /// <summary>
    /// The environment name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The environment ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The environment blueprint ID.
    /// </summary>
    [JsonPropertyName("environmentBlueprintId")]
    public required string EnvironmentBlueprintId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The environment description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The deployment mode of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentMode")]
    public DeploymentMode? DeploymentMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationParameters")]
    public EnvironmentConfigurationParametersDetails? ConfigurationParameters { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccount")]
    public AwsAccount? AwsAccount { get; init; }

    /// <summary>
    /// The account pools used by a custom project profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountPools")]
    public IReadOnlyList<string>? AccountPools { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsRegion")]
    public Region? AwsRegion { get; init; }

    /// <summary>
    /// The deployment order of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentOrder")]
    public int? DeploymentOrder { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnvironmentConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Id.ValueEquals(other.Id)
            && EnvironmentBlueprintId.ValueEquals(other.EnvironmentBlueprintId)
            && Description.ValueEquals(other.Description)
            && DeploymentMode.ValueEquals(other.DeploymentMode)
            && ConfigurationParameters.ValueEquals(other.ConfigurationParameters)
            && AwsAccount.ValueEquals(other.AwsAccount)
            && AccountPools.ValueEquals(other.AccountPools)
            && AwsRegion.ValueEquals(other.AwsRegion)
            && DeploymentOrder.ValueEquals(other.DeploymentOrder)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Id);
        hash.AddValue(EnvironmentBlueprintId);
        hash.AddValue(Description);
        hash.AddValue(DeploymentMode);
        hash.AddValue(ConfigurationParameters);
        hash.AddValue(AwsAccount);
        hash.AddValue(AccountPools);
        hash.AddValue(AwsRegion);
        hash.AddValue(DeploymentOrder);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
