using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsEnvironmentsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone project in which this environment is created.
    /// </summary>
    [JsonPropertyName("projectIdentifier")]
    public required string ProjectIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the Amazon DataZone environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The name of the Amazon DataZone environment.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the environment profile that is used to create this Amazon DataZone environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentProfileIdentifier")]
    public string? EnvironmentProfileIdentifier { get; init; }

    /// <summary>
    /// The user parameters of this Amazon DataZone environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userParameters")]
    public IReadOnlyList<EnvironmentParameter>? UserParameters { get; init; }

    /// <summary>
    /// The glossary terms that can be used in this Amazon DataZone environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<string>? GlossaryTerms { get; init; }

    /// <summary>
    /// The ID of the account in which the environment is being created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentAccountIdentifier")]
    public string? EnvironmentAccountIdentifier { get; init; }

    /// <summary>
    /// The region of the account in which the environment is being created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentAccountRegion")]
    public string? EnvironmentAccountRegion { get; init; }

    /// <summary>
    /// The ID of the blueprint with which the environment is being created. This parameter is only valid for V1 domains. If provided for a V2 domain, the service returns a ValidationException.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentBlueprintIdentifier")]
    public string? EnvironmentBlueprintIdentifier { get; init; }

    /// <summary>
    /// The deployment order of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentOrder")]
    public int? DeploymentOrder { get; init; }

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

    public virtual bool Equals(V2DomainsEnvironmentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProjectIdentifier.ValueEquals(other.ProjectIdentifier)
            && Description.ValueEquals(other.Description)
            && Name.ValueEquals(other.Name)
            && EnvironmentProfileIdentifier.ValueEquals(other.EnvironmentProfileIdentifier)
            && UserParameters.ValueEquals(other.UserParameters)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && EnvironmentAccountIdentifier.ValueEquals(other.EnvironmentAccountIdentifier)
            && EnvironmentAccountRegion.ValueEquals(other.EnvironmentAccountRegion)
            && EnvironmentBlueprintIdentifier.ValueEquals(other.EnvironmentBlueprintIdentifier)
            && DeploymentOrder.ValueEquals(other.DeploymentOrder)
            && EnvironmentConfigurationId.ValueEquals(other.EnvironmentConfigurationId)
            && EnvironmentConfigurationName.ValueEquals(other.EnvironmentConfigurationName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProjectIdentifier);
        hash.AddValue(Description);
        hash.AddValue(Name);
        hash.AddValue(EnvironmentProfileIdentifier);
        hash.AddValue(UserParameters);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(EnvironmentAccountIdentifier);
        hash.AddValue(EnvironmentAccountRegion);
        hash.AddValue(EnvironmentBlueprintIdentifier);
        hash.AddValue(DeploymentOrder);
        hash.AddValue(EnvironmentConfigurationId);
        hash.AddValue(EnvironmentConfigurationName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
