using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record EnvironmentBlueprintConfigurationItem
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which an environment blueprint exists.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the environment blueprint.
    /// </summary>
    [JsonPropertyName("environmentBlueprintId")]
    public required string EnvironmentBlueprintId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the provisioning role specified in the environment blueprint configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisioningRoleArn")]
    public string? ProvisioningRoleArn { get; init; }

    /// <summary>
    /// The environment role permission boundary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentRolePermissionBoundary")]
    public string? EnvironmentRolePermissionBoundary { get; init; }

    /// <summary>
    /// The ARN of the manage access role specified in the environment blueprint configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("manageAccessRoleArn")]
    public string? ManageAccessRoleArn { get; init; }

    /// <summary>
    /// The enabled Amazon Web Services Regions specified in a blueprint configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabledRegions")]
    public IReadOnlyList<string>? EnabledRegions { get; init; }

    /// <summary>
    /// The regional parameters of the environment blueprint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regionalParameters")]
    public IReadOnlyDictionary<string, string>? RegionalParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Specifies whether user-provided resource configurations are allowed for the environment blueprint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowUserProvidedConfigurations")]
    public bool? AllowUserProvidedConfigurations { get; init; }

    /// <summary>
    /// The timestamp of when an environment blueprint was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when the environment blueprint was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// The resource configurations of the environment blueprint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceConfigurations")]
    public IReadOnlyList<ResourceConfiguration>? ResourceConfigurations { get; init; }

    /// <summary>
    /// The provisioning configuration of a blueprint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisioningConfigurations")]
    public IReadOnlyList<ProvisioningConfiguration>? ProvisioningConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnvironmentBlueprintConfigurationItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainId.ValueEquals(other.DomainId)
            && EnvironmentBlueprintId.ValueEquals(other.EnvironmentBlueprintId)
            && ProvisioningRoleArn.ValueEquals(other.ProvisioningRoleArn)
            && EnvironmentRolePermissionBoundary.ValueEquals(other.EnvironmentRolePermissionBoundary)
            && ManageAccessRoleArn.ValueEquals(other.ManageAccessRoleArn)
            && EnabledRegions.ValueEquals(other.EnabledRegions)
            && RegionalParameters.ValueEquals(other.RegionalParameters)
            && AllowUserProvidedConfigurations.ValueEquals(other.AllowUserProvidedConfigurations)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && ResourceConfigurations.ValueEquals(other.ResourceConfigurations)
            && ProvisioningConfigurations.ValueEquals(other.ProvisioningConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainId);
        hash.AddValue(EnvironmentBlueprintId);
        hash.AddValue(ProvisioningRoleArn);
        hash.AddValue(EnvironmentRolePermissionBoundary);
        hash.AddValue(ManageAccessRoleArn);
        hash.AddValue(EnabledRegions);
        hash.AddValue(RegionalParameters);
        hash.AddValue(AllowUserProvidedConfigurations);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(ResourceConfigurations);
        hash.AddValue(ProvisioningConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
