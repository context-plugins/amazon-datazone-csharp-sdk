using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record UpdateEnvironmentBlueprintOutput
{
    /// <summary>
    /// The identifier of the blueprint to be updated.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name to be updated as part of the UpdateEnvironmentBlueprint action.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description to be updated as part of the UpdateEnvironmentBlueprint action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The provider of the blueprint to be udpated.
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
    /// The user parameters to be updated as part of the UpdateEnvironmentBlueprint action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userParameters")]
    public IReadOnlyList<CustomParameter>? UserParameters { get; init; }

    /// <summary>
    /// The glossary terms to be updated as part of the UpdateEnvironmentBlueprint action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<string>? GlossaryTerms { get; init; }

    /// <summary>
    /// The category of the environment blueprint. The only valid value is TOOLING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blueprintCategory")]
    public BlueprintCategoryVariantXnwlot? BlueprintCategory { get; init; }

    /// <summary>
    /// The timestamp of when the environment blueprint was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when the blueprint was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateEnvironmentBlueprintOutput? other)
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
