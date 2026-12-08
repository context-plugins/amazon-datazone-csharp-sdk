using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record CreateEnvironmentBlueprintOutput
{
    /// <summary>
    /// The ID of this Amazon DataZone blueprint.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of this Amazon DataZone blueprint.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of this Amazon DataZone blueprint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The provider of this Amazon DataZone blueprint.
    /// </summary>
    [JsonPropertyName("provider")]
    public required string Provider
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("provisioningProperties")]
    public required ProvisioningProperties ProvisioningProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentProperties")]
    public DeploymentProperties? DeploymentProperties { get; init; }

    /// <summary>
    /// The user parameters of this Amazon DataZone blueprint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userParameters")]
    public IReadOnlyList<CustomParameter>? UserParameters { get; init; }

    /// <summary>
    /// The glossary terms attached to this Amazon DataZone blueprint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<string>? GlossaryTerms { get; init; }

    /// <summary>
    /// The category of the Amazon DataZone blueprint. The only valid value is TOOLING, which indicates a blueprint that provisions the tooling resources of a project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blueprintCategory")]
    public BlueprintCategory? BlueprintCategory { get; init; }

    /// <summary>
    /// The timestamp at which the environment blueprint was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when this blueprint was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateEnvironmentBlueprintOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Provider.ValueEquals(other.Provider)
            && ProvisioningProperties.ValueEquals(other.ProvisioningProperties)
            && DeploymentProperties.ValueEquals(other.DeploymentProperties)
            && UserParameters.ValueEquals(other.UserParameters)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && BlueprintCategory.ValueEquals(other.BlueprintCategory)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Provider);
        hash.AddValue(ProvisioningProperties);
        hash.AddValue(DeploymentProperties);
        hash.AddValue(UserParameters);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(BlueprintCategory);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
