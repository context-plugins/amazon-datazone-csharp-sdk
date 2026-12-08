using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsProjectsRequest
{
    /// <summary>
    /// The name of the Amazon DataZone project.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the Amazon DataZone project.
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
    /// The glossary terms that can be used in this Amazon DataZone project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<string>? GlossaryTerms { get; init; }

    /// <summary>
    /// The ID of the domain unit. This parameter is not required and if it is not specified, then the project is created at the root domain unit level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainUnitId")]
    public string? DomainUnitId { get; init; }

    /// <summary>
    /// The ID of the project profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectProfileId")]
    public string? ProjectProfileId { get; init; }

    /// <summary>
    /// The user parameters of the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userParameters")]
    public IReadOnlyList<EnvironmentConfigurationUserParameter>? UserParameters { get; init; }

    /// <summary>
    /// The category of the project. Set to 'ADMIN' designates this as an administrative project for the Amazon DataZone domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectCategory")]
    public string? ProjectCategory { get; init; }

    /// <summary>
    /// The default project IAM role that is used to access project resources and run computes such as Glue and Sagemaker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectExecutionRole")]
    public string? ProjectExecutionRole { get; init; }

    /// <summary>
    /// The members to be assigned to the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("membershipAssignments")]
    public IReadOnlyList<ProjectMembershipAssignment>? MembershipAssignments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsProjectsRequest? other)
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
            && ProjectProfileId.ValueEquals(other.ProjectProfileId)
            && UserParameters.ValueEquals(other.UserParameters)
            && ProjectCategory.ValueEquals(other.ProjectCategory)
            && ProjectExecutionRole.ValueEquals(other.ProjectExecutionRole)
            && MembershipAssignments.ValueEquals(other.MembershipAssignments)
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
        hash.AddValue(ProjectProfileId);
        hash.AddValue(UserParameters);
        hash.AddValue(ProjectCategory);
        hash.AddValue(ProjectExecutionRole);
        hash.AddValue(MembershipAssignments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
