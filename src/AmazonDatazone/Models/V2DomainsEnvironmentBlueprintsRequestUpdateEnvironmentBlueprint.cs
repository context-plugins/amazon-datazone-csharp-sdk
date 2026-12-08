using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsEnvironmentBlueprintsRequestUpdateEnvironmentBlueprint
{
    /// <summary>
    /// The description to be updated as part of the UpdateEnvironmentBlueprint action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisioningProperties")]
    public ProvisioningProperties? ProvisioningProperties { get; init; }

    /// <summary>
    /// The user parameters to be updated as part of the UpdateEnvironmentBlueprint action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userParameters")]
    public IReadOnlyList<CustomParameter>? UserParameters { get; init; }

    /// <summary>
    /// The category to update. The only valid value is TOOLING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blueprintCategory")]
    public BlueprintCategoryV2DomainsEnvironmentBlueprintsRequestUpdateEnvironmentBlueprint? BlueprintCategory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsEnvironmentBlueprintsRequestUpdateEnvironmentBlueprint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && ProvisioningProperties.ValueEquals(other.ProvisioningProperties)
            && UserParameters.ValueEquals(other.UserParameters)
            && BlueprintCategory.ValueEquals(other.BlueprintCategory)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(ProvisioningProperties);
        hash.AddValue(UserParameters);
        hash.AddValue(BlueprintCategory);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
