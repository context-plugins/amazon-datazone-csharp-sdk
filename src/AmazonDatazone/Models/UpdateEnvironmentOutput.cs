using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record UpdateEnvironmentOutput
{
    /// <summary>
    /// The project identifier of the environment.
    /// </summary>
    [JsonPropertyName("projectId")]
    public required string ProjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the environment that is to be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The identifier of the domain in which the environment is to be updated.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon DataZone user who created the environment.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the environment was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when the environment was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// The name to be updated as part of the UpdateEnvironment action.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description to be updated as part of the UpdateEnvironment action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The profile identifier of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentProfileId")]
    public string? EnvironmentProfileId { get; init; }

    /// <summary>
    /// The identifier of the Amazon Web Services account in which the environment is to be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountId")]
    public string? AwsAccountId { get; init; }

    /// <summary>
    /// The Amazon Web Services Region in which the environment is updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountRegion")]
    public string? AwsAccountRegion { get; init; }

    /// <summary>
    /// The provider identifier of the environment.
    /// </summary>
    [JsonPropertyName("provider")]
    public required string Provider
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The provisioned resources to be updated as part of the UpdateEnvironment action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisionedResources")]
    public IReadOnlyList<Resource>? ProvisionedResources { get; init; }

    /// <summary>
    /// The status to be updated as part of the UpdateEnvironment action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusUpdateEnvironmentOutput? Status { get; init; }

    /// <summary>
    /// The environment actions to be updated as part of the UpdateEnvironment action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentActions")]
    public IReadOnlyList<ConfigurableEnvironmentAction>? EnvironmentActions { get; init; }

    /// <summary>
    /// The glossary terms to be updated as part of the UpdateEnvironment action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<string>? GlossaryTerms { get; init; }

    /// <summary>
    /// The user parameters to be updated as part of the UpdateEnvironment action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userParameters")]
    public IReadOnlyList<CustomParameter>? UserParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastDeployment")]
    public Deployment? LastDeployment { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisioningProperties")]
    public ProvisioningProperties? ProvisioningProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentProperties")]
    public DeploymentProperties? DeploymentProperties { get; init; }

    /// <summary>
    /// The blueprint identifier of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentBlueprintId")]
    public string? EnvironmentBlueprintId { get; init; }

    /// <summary>
    /// The configuration ID of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentConfigurationId")]
    public string? EnvironmentConfigurationId { get; init; }

    /// <summary>
    /// The configuration name of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentConfigurationName")]
    public string? EnvironmentConfigurationName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateEnvironmentOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProjectId.ValueEquals(other.ProjectId)
            && Id.ValueEquals(other.Id)
            && DomainId.ValueEquals(other.DomainId)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && EnvironmentProfileId.ValueEquals(other.EnvironmentProfileId)
            && AwsAccountId.ValueEquals(other.AwsAccountId)
            && AwsAccountRegion.ValueEquals(other.AwsAccountRegion)
            && Provider.ValueEquals(other.Provider)
            && ProvisionedResources.ValueEquals(other.ProvisionedResources)
            && Status.ValueEquals(other.Status)
            && EnvironmentActions.ValueEquals(other.EnvironmentActions)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && UserParameters.ValueEquals(other.UserParameters)
            && LastDeployment.ValueEquals(other.LastDeployment)
            && ProvisioningProperties.ValueEquals(other.ProvisioningProperties)
            && DeploymentProperties.ValueEquals(other.DeploymentProperties)
            && EnvironmentBlueprintId.ValueEquals(other.EnvironmentBlueprintId)
            && EnvironmentConfigurationId.ValueEquals(other.EnvironmentConfigurationId)
            && EnvironmentConfigurationName.ValueEquals(other.EnvironmentConfigurationName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProjectId);
        hash.AddValue(Id);
        hash.AddValue(DomainId);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(EnvironmentProfileId);
        hash.AddValue(AwsAccountId);
        hash.AddValue(AwsAccountRegion);
        hash.AddValue(Provider);
        hash.AddValue(ProvisionedResources);
        hash.AddValue(Status);
        hash.AddValue(EnvironmentActions);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(UserParameters);
        hash.AddValue(LastDeployment);
        hash.AddValue(ProvisioningProperties);
        hash.AddValue(DeploymentProperties);
        hash.AddValue(EnvironmentBlueprintId);
        hash.AddValue(EnvironmentConfigurationId);
        hash.AddValue(EnvironmentConfigurationName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
