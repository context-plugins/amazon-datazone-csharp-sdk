using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsProjectsRequestUpdateProject
{
    /// <summary>
    /// The name to be updated as part of the UpdateProject action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description to be updated as part of the UpdateProject action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The resource tags of the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceTags")]
    public IReadOnlyDictionary<string, string>? ResourceTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The glossary terms to be updated as part of the UpdateProject action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<string>? GlossaryTerms { get; init; }

    /// <summary>
    /// The ID of the domain unit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainUnitId")]
    public string? DomainUnitId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentDeploymentDetails")]
    public EnvironmentDeploymentDetails? EnvironmentDeploymentDetails { get; init; }

    /// <summary>
    /// The user parameters of the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userParameters")]
    public IReadOnlyList<EnvironmentConfigurationUserParameter>? UserParameters { get; init; }

    /// <summary>
    /// The project profile version to which the project should be updated. You can only specify the following string for this parameter: latest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectProfileVersion")]
    public string? ProjectProfileVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsProjectsRequestUpdateProject? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ResourceTags.ValueEquals(other.ResourceTags)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && DomainUnitId.ValueEquals(other.DomainUnitId)
            && EnvironmentDeploymentDetails.ValueEquals(other.EnvironmentDeploymentDetails)
            && UserParameters.ValueEquals(other.UserParameters)
            && ProjectProfileVersion.ValueEquals(other.ProjectProfileVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ResourceTags);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(DomainUnitId);
        hash.AddValue(EnvironmentDeploymentDetails);
        hash.AddValue(UserParameters);
        hash.AddValue(ProjectProfileVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
