using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsEnvironmentBlueprintConfigurationsRequest
{
    /// <summary>
    /// The ARN of the provisioning role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisioningRoleArn")]
    public string? ProvisioningRoleArn { get; init; }

    /// <summary>
    /// The ARN of the manage access role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("manageAccessRoleArn")]
    public string? ManageAccessRoleArn { get; init; }

    /// <summary>
    /// The environment role permissions boundary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentRolePermissionBoundary")]
    public string? EnvironmentRolePermissionBoundary { get; init; }

    /// <summary>
    /// Specifies the enabled Amazon Web Services Regions.
    /// </summary>
    [JsonPropertyName("enabledRegions")]
    public required IReadOnlyList<string> EnabledRegions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The regional parameters in the environment blueprint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regionalParameters")]
    public IReadOnlyDictionary<string, string>? RegionalParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The resource configurations of the environment blueprint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceConfigurations")]
    public IReadOnlyList<PutResourceConfiguration>? ResourceConfigurations { get; init; }

    /// <summary>
    /// Specifies whether user-provided resource configurations are allowed for the environment blueprint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowUserProvidedConfigurations")]
    public bool? AllowUserProvidedConfigurations { get; init; }

    /// <summary>
    /// Region-agnostic environment blueprint parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("globalParameters")]
    public IReadOnlyDictionary<string, string>? GlobalParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The provisioning configuration of a blueprint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisioningConfigurations")]
    public IReadOnlyList<ProvisioningConfiguration>? ProvisioningConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsEnvironmentBlueprintConfigurationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProvisioningRoleArn.ValueEquals(other.ProvisioningRoleArn)
            && ManageAccessRoleArn.ValueEquals(other.ManageAccessRoleArn)
            && EnvironmentRolePermissionBoundary.ValueEquals(other.EnvironmentRolePermissionBoundary)
            && EnabledRegions.ValueEquals(other.EnabledRegions)
            && RegionalParameters.ValueEquals(other.RegionalParameters)
            && ResourceConfigurations.ValueEquals(other.ResourceConfigurations)
            && AllowUserProvidedConfigurations.ValueEquals(other.AllowUserProvidedConfigurations)
            && GlobalParameters.ValueEquals(other.GlobalParameters)
            && ProvisioningConfigurations.ValueEquals(other.ProvisioningConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProvisioningRoleArn);
        hash.AddValue(ManageAccessRoleArn);
        hash.AddValue(EnvironmentRolePermissionBoundary);
        hash.AddValue(EnabledRegions);
        hash.AddValue(RegionalParameters);
        hash.AddValue(ResourceConfigurations);
        hash.AddValue(AllowUserProvidedConfigurations);
        hash.AddValue(GlobalParameters);
        hash.AddValue(ProvisioningConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
