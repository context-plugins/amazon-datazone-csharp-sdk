using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsProjectProfilesRequestUpdateProjectProfile
{
    /// <summary>
    /// The name of a project profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of a project profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The status of a project profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusVariantIaqrvt? Status { get; init; }

    /// <summary>
    /// The resource tags of the project profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectResourceTags")]
    public IReadOnlyList<ResourceTagParameter>? ProjectResourceTags { get; init; }

    /// <summary>
    /// Specifies whether custom project resource tags are supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowCustomProjectResourceTags")]
    public bool? AllowCustomProjectResourceTags { get; init; }

    /// <summary>
    /// Field viewable through the UI that provides a project user with the allowed resource tag specifications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectResourceTagsDescription")]
    public string? ProjectResourceTagsDescription { get; init; }

    /// <summary>
    /// The environment configurations of a project profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentConfigurations")]
    public IReadOnlyList<EnvironmentConfiguration>? EnvironmentConfigurations { get; init; }

    /// <summary>
    /// The ID of the domain unit where a project profile is to be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainUnitIdentifier")]
    public string? DomainUnitIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsProjectProfilesRequestUpdateProjectProfile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && ProjectResourceTags.ValueEquals(other.ProjectResourceTags)
            && AllowCustomProjectResourceTags.ValueEquals(other.AllowCustomProjectResourceTags)
            && ProjectResourceTagsDescription.ValueEquals(other.ProjectResourceTagsDescription)
            && EnvironmentConfigurations.ValueEquals(other.EnvironmentConfigurations)
            && DomainUnitIdentifier.ValueEquals(other.DomainUnitIdentifier)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(ProjectResourceTags);
        hash.AddValue(AllowCustomProjectResourceTags);
        hash.AddValue(ProjectResourceTagsDescription);
        hash.AddValue(EnvironmentConfigurations);
        hash.AddValue(DomainUnitIdentifier);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
