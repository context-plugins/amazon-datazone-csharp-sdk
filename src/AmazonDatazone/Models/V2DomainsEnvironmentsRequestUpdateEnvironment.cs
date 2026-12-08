using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsEnvironmentsRequestUpdateEnvironment
{
    /// <summary>
    /// The name to be updated as part of the UpdateEnvironment action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description to be updated as part of the UpdateEnvironment action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The glossary terms to be updated as part of the UpdateEnvironment action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<string>? GlossaryTerms { get; init; }

    /// <summary>
    /// The blueprint version to which the environment should be updated. You can only specify the following string for this parameter: latest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blueprintVersion")]
    public string? BlueprintVersion { get; init; }

    /// <summary>
    /// The user parameters of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userParameters")]
    public IReadOnlyList<EnvironmentParameter>? UserParameters { get; init; }

    /// <summary>
    /// The configuration name of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentConfigurationName")]
    public string? EnvironmentConfigurationName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsEnvironmentsRequestUpdateEnvironment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && BlueprintVersion.ValueEquals(other.BlueprintVersion)
            && UserParameters.ValueEquals(other.UserParameters)
            && EnvironmentConfigurationName.ValueEquals(other.EnvironmentConfigurationName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(BlueprintVersion);
        hash.AddValue(UserParameters);
        hash.AddValue(EnvironmentConfigurationName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
